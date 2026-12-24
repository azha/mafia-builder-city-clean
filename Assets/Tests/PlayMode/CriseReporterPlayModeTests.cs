using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text.RegularExpressions;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;
using MafiaCleanCity.CoreLoops.Compression;
using MafiaCleanCity.I18n;
using MafiaCleanCity.Shell;
using Object = UnityEngine.Object;

namespace MafiaCleanCity.CityMap.Tests
{
    // ⑭ REPORTER LA SEMAINE DE CRISE (design crise §6 et §7). Catalogue vide : les textes lus sont les REPLIS (sauf RC-4).
    //   RC-1  quand le geste est offert ; `deferral_state` absent, nul, vide ou inconnu ⇒ l'écran d'OUVRIR, inchangé
    //   RC-2  `running`, `over`, tension trop forte : trois textes, aucun REPORTER, un OUVRIR ; rien hors de la branche « annoncée »
    //   RC-3  l'appui, le succès lu à `deferral_state`, la réponse perdue, le verrou commun aux gestes
    //   RC-4  les deux refus 409 : leur phrase servie survit à la relecture ; relu `running`, aucune note
    [Category("JaugeDeTension")]
    public class CriseReporterPlayModeTests
    {
        private const string M3 = "Vous pouvez attendre. Mais si la tension devient trop forte, la semaine s’ouvrira toute seule, et vos problèmes pourront être plus graves.";
        private const string M6 = "REPORTER";
        private const string M7 = "appui long — une seule fois, et la tension monte";
        private const string M8 = "Vous avez repoussé la semaine.";
        private const string M9 = "Pendant quelques jours, elle ne s’ouvrira pas toute seule. Réglez ce que vous pouvez\u00a0: il y en aura moins sur la table.";
        private const string M10 = "Vous l’avez déjà repoussée. Si la tension reste trop forte, elle s’ouvrira toute seule.";
        private const string M11 = "La tension est trop forte pour la repousser.";
        private const string Montante = "Vos problèmes s’accumulent";
        private const string Echec = "L’action n’a pas abouti.";
        private const string Epuise = "Report épuisé (phrase servie).";
        private const string Force = "Ouverture imposée (phrase servie).";

        private const string RouteEtat = "GET /v1/compression/state";
        private const string RouteTableau = "GET /v1/compression/board";
        private const string RouteOuvrir = "POST /v1/compression/engage";
        private const string RouteReporter = "POST /v1/compression/defer";
        private const int ReponsePerdue = -1;   // aucun octet de réponse avant le délai du client : il abandonne, code 0

        private readonly List<GameObject> montes = new List<GameObject>();
        private HttpListener ecouteur;
        private readonly Dictionary<string, int> appels = new Dictionary<string, int>();   // « MÉTHODE chemin » → compte (fil du serveur : sous `lock`)
        private float hautAvant, basAvant;

        [SetUp]
        public void Preparer()
        {
            hautAvant = ShellChrome.TopInsetPx; basAvant = ShellChrome.BottomInsetPx;
            ShellChrome.PublierInsets(0f, 0f);
            MotsDesEnumeres.OublierLesManquants(); I18nCatalog.Oublier();
            lock (appels) appels.Clear();
        }

        [TearDown]
        public void Demonter()
        {
            foreach (GameObject g in montes) if (g != null) Object.DestroyImmediate(g);
            montes.Clear();
            if (ecouteur != null) { ecouteur.Close(); ecouteur = null; }
            LogAssert.ignoreFailingMessages = false;
            AdresseDuBack.Oublier();
            ShellChrome.PublierInsets(hautAvant, basAvant);
            I18nCatalog.Oublier();
        }

        // ───────────────────────────── le banc ─────────────────────────────

        private CompressionScreenController Monter()
        {
            var hote = new GameObject("Compression", typeof(RectTransform), typeof(Canvas)); montes.Add(hote);
            return hote.AddComponent<CompressionScreenController>();
        }

        private static string Nu(string riche) => Regex.Replace(riche ?? "", "<[^>]+>", "");

        private static bool Dit(CompressionScreenController e, string bout) =>
            e.GetComponentsInChildren<TextMeshProUGUI>(false).Any(t => Nu(t.text).Contains(bout));

        private static int Gestes(CompressionScreenController e) => e.GetComponentsInChildren<LongPressButton>(false).Length;

        private static TextMeshProUGUI Note(CompressionScreenController e) =>
            e.GetComponentsInChildren<TextMeshProUGUI>(true).Single(t => t.name == "Note");

        private static IEnumerator Rendre(CompressionScreenController e, EtatData etat, BoardData tableau = null)
        {
            e.RendrePourTest(etat, tableau);
            yield return null;
        }

        private static EtatData Etat(string bande, string semaine, bool disponible, string report) =>
            new EtatData { stress_bucket = bande, week_state = semaine, deferral_available = disponible, deferral_state = report };

        private static string Corps(string champs) => "{\"payload\":{\"data\":{" + champs + "}}}";

        /// <summary>L'état SERVI. `report` est le JSON du champ `deferral_state` ; null ⇒ la clé est ABSENTE (back plus ancien).</summary>
        private static (int, string) Servi(string semaine, bool disponible, string report, string bande = "mounting") =>
            (200, Corps("\"stress_bucket\":\"" + bande + "\",\"week_state\":\"" + semaine + "\",\"deferral_available\":" + (disponible ? "true" : "false")
                        + (report == null ? "" : ",\"deferral_state\":" + report)));

        private static (int, string) Offert => Servi("warning", true, "\"none\"");
        private static (int, string) EnCours => Servi("warning", false, "\"running\"");
        private static (int, string) Code(int code) => (code, "");
        private static (int, string) Refus(string code, string cle) =>
            (409, "{\"payload\":{\"error\":{\"code\":\"" + code + "\",\"user_facing_i18n_key\":\"" + cle + "\"}}}");

        /// <summary>Le back local de `CriseOuvrirPlayModeTests` (« MÉTHODE chemin » → SUITE de (code, corps), la dernière se répète ; route
        /// inconnue ⇒ 503 ; les routes `lentes` répondent après 600 ms), plus `ReponsePerdue`. À appeler AVANT `Monter`.</summary>
        private void Servir(Dictionary<string, (int, string)[]> routes, params string[] lentes)
        {
            LogAssert.ignoreFailingMessages = true;
            if (ecouteur != null) ecouteur.Close();
            lock (appels) appels.Clear();
            var libre = new TcpListener(IPAddress.Loopback, 0);
            libre.Start();
            string url = "http://127.0.0.1:" + ((IPEndPoint)libre.LocalEndpoint).Port;
            libre.Stop();
            var l = new HttpListener();
            l.Prefixes.Add(url + "/");
            l.Start();
            ecouteur = l;
            void Suivante() { try { l.BeginGetContext(Repondre, null); } catch (System.Exception) { } }   // écouteur fermé : fin du test
            void Repondre(System.IAsyncResult ar)
            {
                try
                {
                    HttpListenerContext ctx = l.EndGetContext(ar);
                    Suivante();
                    using (var lecteur = new System.IO.StreamReader(ctx.Request.InputStream)) lecteur.ReadToEnd();   // le corps du POST, avant de répondre
                    string cle = ctx.Request.HttpMethod + " " + ctx.Request.Url.AbsolutePath;
                    int rang;
                    lock (appels) { appels.TryGetValue(cle, out rang); appels[cle] = rang + 1; }
                    if (lentes.Contains(cle)) System.Threading.Thread.Sleep(600);   // fil du serveur, déjà réarmé
                    (int code, string corps) = routes.TryGetValue(cle, out (int, string)[] suite) ? suite[System.Math.Min(rang, suite.Length - 1)] : (503, "");
                    if (code == ReponsePerdue)
                    {
                        // `Abort()` seul envoie « 200, corps vide » : on se tait au-delà de `UnityWebRequest.timeout` AVANT d'y toucher
                        System.Threading.Thread.Sleep((ClientHttp.DelaiParDefautS + 2) * 1000);
                        ctx.Response.Abort();
                        return;
                    }
                    byte[] octets = System.Text.Encoding.UTF8.GetBytes(corps);
                    ctx.Response.StatusCode = code;
                    ctx.Response.OutputStream.Write(octets, 0, octets.Length);
                    ctx.Response.Close();
                }
                catch (System.Exception) { }   // une réponse perdue se voit au test : le rendu n'arrive pas
            }
            Suivante();
            AdresseDuBack.PoserPourTest(url);
        }

        private int Compte(string route)
        {
            lock (appels) return appels.TryGetValue(route, out int n) ? n : 0;
        }

        private static IEnumerator Attendre(System.Func<bool> pret, string quoi)
        {
            float fin = Time.realtimeSinceStartup + 20f;
            while (!pret() && Time.realtimeSinceStartup < fin) yield return null;
            Assert.IsTrue(pret(), quoi);
            yield return null;   // les `Destroy` différés
        }

        private IEnumerator Charger(CompressionScreenController e)
        {
            int avant = e.RendusEffectues;
            e.SetToken("jeton");
            yield return Attendre(() => e.RendusEffectues > avant, "l'écran n'a pas été rendu");
        }

        private static IEnumerator AttendreUnRendu(CompressionScreenController e, int avant) =>
            Attendre(() => e.RendusEffectues > avant, "pas de relecture rendue");

        // ───────────────────────────── RC-1 ─────────────────────────────

        [UnityTest]
        public IEnumerator RC1_Offert_DeuxGestes_EtLaLegendeDitLeCout()
        {
            CompressionScreenController e = Monter();
            foreach (string bande in new[] { "calm", "mounting", "crushing" })
            {
                yield return Rendre(e, Etat(bande, "warning", true, "none"));
                Assert.AreEqual(2, Gestes(e), bande);
                Assert.IsNotNull(e.BoutonOuvrir, bande);
                Assert.IsNotNull(e.BoutonReporter, bande);
                Assert.Less(e.BoutonOuvrir.transform.GetSiblingIndex(), e.BoutonReporter.transform.GetSiblingIndex(), bande + " : REPORTER sous OUVRIR");
                Assert.IsTrue(Dit(e, M6) && Dit(e, M7), bande + " : libellé et coût");
                Assert.IsTrue(Dit(e, M3), bande);
                Assert.IsFalse(Dit(e, M8) || Dit(e, M10) || Dit(e, M11), bande);
                foreach (Graphic g in e.BoutonReporter.GetComponentsInChildren<Graphic>(true))
                {
                    Assert.IsTrue(g is MaskableGraphic, g.name + " : sous un Mask");
                    Assert.IsNotNull(g.GetComponent<CanvasRenderer>(), g.name + " : sans CanvasRenderer, rien ne dessine");
                }
            }
        }

        [UnityTest]
        public IEnumerator RC1_CleAbsenteOuInconnue_LEcranDOuvrirInchange()
        {
            foreach (string report in new[] { null, "null", "\"\"", "\"paused\"", "\"NONE\"" })
                foreach (bool disponible in new[] { true, false })
                {
                    string cas = (report ?? "clé absente") + " / " + disponible;
                    Servir(new Dictionary<string, (int, string)[]> { [RouteEtat] = new[] { Servi("warning", disponible, report) }, [RouteTableau] = new[] { Code(404) } });
                    CompressionScreenController e = Monter();
                    yield return Charger(e);
                    Assert.AreEqual(1, Gestes(e), cas + " : OUVRIR seul");
                    Assert.IsNull(e.BoutonReporter, cas);
                    Assert.IsTrue(Dit(e, Montante) && Dit(e, M3), cas);
                    Assert.IsFalse(Dit(e, M6) || Dit(e, M8) || Dit(e, M10) || Dit(e, M11), cas);
                }
        }

        // ───────────────────────────── RC-2 ─────────────────────────────

        [UnityTest]
        public IEnumerator RC2_EnCours_Passe_TropHaute_TroisTextes_UnSeulGeste()
        {
            CompressionScreenController e = Monter();
            foreach (string bande in new[] { "calm", "mounting" })
                foreach (bool disponible in new[] { false, true })   // `running` et `over` l'emportent sur `deferral_available`
                {
                    yield return Rendre(e, Etat(bande, "warning", disponible, "running"));
                    Assert.AreEqual(1, Gestes(e), bande + " running");
                    Assert.IsNull(e.BoutonReporter);
                    Assert.IsTrue(Dit(e, M8) && Dit(e, M9), bande);
                    Assert.IsFalse(Dit(e, M3) || Dit(e, Montante), bande + " : M8 et M9 remplacent la plaque et M3");
                    Assert.IsFalse(Dit(e, M10) || Dit(e, M11), bande);

                    yield return Rendre(e, Etat(bande, "warning", disponible, "over"));
                    Assert.AreEqual(1, Gestes(e), bande + " over");
                    Assert.IsTrue(Dit(e, M10), bande);
                    Assert.AreEqual(bande != "calm", Dit(e, Montante), bande + " : la plaque reste, sauf au calme");
                    Assert.IsFalse(Dit(e, M3) || Dit(e, M8) || Dit(e, M11), bande);
                }
            foreach (string bande in new[] { "calm", "crushing" })
            {
                yield return Rendre(e, Etat(bande, "warning", false, "none"));
                Assert.AreEqual(1, Gestes(e), bande + " trop haute");
                Assert.IsNull(e.BoutonReporter);
                Assert.IsTrue(Dit(e, M3) && Dit(e, M11), bande);
                Assert.IsFalse(Dit(e, M8) || Dit(e, M10), bande);
            }
        }

        [UnityTest]
        public IEnumerator RC2_HorsDeLaSemaineAnnoncee_NiTexteNiGesteDeReport()
        {
            var tableau = new BoardData
            {
                entries = new[] { new ProblemeDto { id = "p1", source_kind = "flag", tier = "moderate" } }, decisions_remaining = 3,
            };
            var vide = new BoardData { entries = new ProblemeDto[0], decisions_remaining = 3 };
            CompressionScreenController e = Monter();
            foreach (string report in new[] { "none", "running", "over" })
                foreach (bool disponible in new[] { false, true })
                    foreach ((string semaine, BoardData t) in new[] { ("none", (BoardData)null), ("active", null), ("active", vide), ("warning", vide),
                                                                      ("warning", tableau), ("active", tableau) })
                    {
                        string cas = semaine + " / " + report + " / " + disponible;
                        yield return Rendre(e, Etat("mounting", semaine, disponible, report), t);
                        Assert.IsNull(e.BoutonReporter, cas);
                        Assert.IsFalse(Dit(e, M6) || Dit(e, M8) || Dit(e, M10) || Dit(e, M11), cas);
                    }
        }

        // ───────────────────────────── RC-3 ─────────────────────────────

        [UnityTest]
        public IEnumerator RC3_AppuiCourtRienNePart_AppuiLong_UneRequete_PuisLEtatReporte()
        {
            Servir(new Dictionary<string, (int, string)[]>
            {
                [RouteEtat] = new[] { Offert, EnCours }, [RouteTableau] = new[] { Code(404) }, [RouteReporter] = new[] { (200, Corps("\"deferred\":true")) },
            });
            CompressionScreenController e = Monter();
            yield return Charger(e);

            e.BoutonReporter.SimulateShortTap();
            yield return new WaitForSecondsRealtime(0.5f);
            Assert.AreEqual(0, Compte(RouteReporter), "un appui court n'envoie rien");
            Assert.AreEqual("appui long", Note(e).text);

            int avant = e.RendusEffectues;
            e.BoutonReporter.SimulateCompletedLongPress();
            yield return AttendreUnRendu(e, avant);
            Assert.AreEqual(1, Compte(RouteReporter));
            Assert.AreEqual(2, Compte(RouteEtat), "on relit toujours");
            Assert.IsTrue(Dit(e, M8) && Dit(e, M9));
            Assert.IsNull(e.BoutonReporter);
            Assert.AreEqual(1, Gestes(e), "OUVRIR reste");
            Assert.IsFalse(Note(e).gameObject.activeSelf, "la semaine reste annoncée : ce n'est pas un échec");
        }

        [UnityTest]
        public IEnumerator RC3_LInstrument_CoupeVraiment()
        {
            foreach (int code in new[] { ReponsePerdue, 200 })
            {
                Servir(new Dictionary<string, (int, string)[]> { [RouteReporter] = new[] { Code(code) } });
                var client = new CompressionClient { TimeoutSeconds = 1 };
                bool succes = false;
                long? erreur = null;
                Monter().StartCoroutine(client.Reporter("jeton", () => succes = true, (c, m) => erreur = c));
                yield return Attendre(() => succes || erreur != null, "le client n'a rien conclu");
                Assert.AreEqual(code == 200, succes, "code " + code);
                Assert.AreEqual(code == 200 ? (long?)null : 0L, erreur, "réponse perdue ⇒ échec réseau, code 0 ; contrôle : 200 ⇒ succès");
            }
        }

        [UnityTest]
        public IEnumerator RC3_ReponsePerdueOuRefus_LeSuccesSeLitALEtatRelu()
        {
            // (code du geste, état relu, note attendue ou null)
            var cas = new[]
            {
                (ReponsePerdue, EnCours, (string)null), (500, EnCours, null), (200, EnCours, null),
                (ReponsePerdue, Offert, Echec), (500, Offert, Echec), (404, Offert, Echec), (404, Servi("none", false, "\"none\""), null),
            };
            foreach ((int code, (int, string) relu, string note) in cas)
            {
                string nom = code + " puis " + relu.Item2;
                Servir(new Dictionary<string, (int, string)[]> { [RouteEtat] = new[] { Offert, relu }, [RouteTableau] = new[] { Code(404) }, [RouteReporter] = new[] { Code(code) } });
                CompressionScreenController e = Monter();
                yield return Charger(e);
                int avant = e.RendusEffectues;
                float depart = Time.realtimeSinceStartup;
                e.BoutonReporter.SimulateCompletedLongPress();
                yield return AttendreUnRendu(e, avant);
                if (code == ReponsePerdue)
                {
                    Assert.GreaterOrEqual(Time.realtimeSinceStartup - depart, ClientHttp.DelaiParDefautS - 1f, nom + " : le client a attendu son délai");
                    TestContext.WriteLine(nom + " : " + Compte(RouteReporter) + " POST defer reçu(s)");
                }
                Assert.GreaterOrEqual(Compte(RouteReporter), 1, nom);
                Assert.AreEqual(note != null, Note(e).gameObject.activeSelf, nom);
                if (note != null) Assert.AreEqual(note, Note(e).text, nom);
                if (relu == EnCours) Assert.IsTrue(Dit(e, M8) && Dit(e, M9), nom);
            }
        }

        [UnityTest]
        public IEnumerator RC3_UnSeulVerrou_PendantReporter_OuvrirEstInerte()
        {
            Servir(new Dictionary<string, (int, string)[]>
            {
                [RouteEtat] = new[] { Offert, EnCours }, [RouteTableau] = new[] { Code(404) },
                [RouteReporter] = new[] { Code(200) }, [RouteOuvrir] = new[] { Code(200) },
            }, RouteReporter, RouteEtat);
            CompressionScreenController e = Monter();
            yield return Charger(e);

            int avant = e.RendusEffectues;
            LongPressButton ouvrir = e.BoutonOuvrir, reporter = e.BoutonReporter;
            reporter.SimulateCompletedLongPress();
            yield return null;
            ouvrir.SimulateCompletedLongPress();   // pendant le POST
            reporter.SimulateCompletedLongPress();
            yield return Attendre(() => Compte(RouteEtat) == 2, "la relecture a commencé");
            Assert.AreEqual(avant, e.RendusEffectues, "précondition : la relecture n'est pas finie");
            ouvrir.SimulateCompletedLongPress();   // pendant la RELECTURE
            yield return AttendreUnRendu(e, avant);
            Assert.AreEqual(1, Compte(RouteReporter));
            Assert.AreEqual(0, Compte(RouteOuvrir), "aucune ouverture pendant un report");

            avant = e.RendusEffectues;
            e.BoutonOuvrir.SimulateCompletedLongPress();
            yield return AttendreUnRendu(e, avant);
            Assert.AreEqual(1, Compte(RouteOuvrir), "contrôle positif : après la relecture, un appui compte");
        }

        [UnityTest]
        public IEnumerator RC3_UnSeulVerrou_PendantOuvrir_ReporterEstInerte()
        {
            Servir(new Dictionary<string, (int, string)[]>
            {
                [RouteEtat] = new[] { Offert }, [RouteTableau] = new[] { Code(404) },
                [RouteReporter] = new[] { Code(200) }, [RouteOuvrir] = new[] { Code(409) },
            }, RouteOuvrir);
            CompressionScreenController e = Monter();
            yield return Charger(e);

            int avant = e.RendusEffectues;
            LongPressButton reporter = e.BoutonReporter;
            e.BoutonOuvrir.SimulateCompletedLongPress();
            yield return null;
            reporter.SimulateCompletedLongPress();
            yield return AttendreUnRendu(e, avant);
            Assert.AreEqual(0, Compte(RouteReporter));

            avant = e.RendusEffectues;
            e.BoutonReporter.SimulateCompletedLongPress();
            yield return AttendreUnRendu(e, avant);
            Assert.AreEqual(1, Compte(RouteReporter), "contrôle positif : après la relecture, un appui compte");
        }

        // ───────────────────────────── RC-4 ─────────────────────────────

        [UnityTest]
        public IEnumerator RC4_LesDeux409_LeurPhraseServieSurvitALaRelecture()
        {
            var cas = new[]
            {
                (Refus("DEFERRAL_EXHAUSTED", "error.compression.deferral_exhausted"), Servi("warning", false, "\"over\""), Epuise, M10),
                (Refus("DEFERRAL_EXHAUSTED", "error.compression.deferral_exhausted"), EnCours, null, M8),
                (Refus("FORCED_ENGAGEMENT", "error.compression.forced_engagement"), Servi("warning", false, "\"none\""), Force, M11),
            };
            foreach (((int, string) refus, (int, string) relu, string phrase, string texte) in cas)
            {
                I18nCatalog.ChargerPourTest("fr", new Dictionary<string, string>
                {
                    { "error.compression.deferral_exhausted", Epuise }, { "error.compression.forced_engagement", Force },
                });
                Servir(new Dictionary<string, (int, string)[]> { [RouteEtat] = new[] { Offert, relu }, [RouteTableau] = new[] { Code(404) }, [RouteReporter] = new[] { refus } });
                CompressionScreenController e = Monter();
                yield return Charger(e);
                int avant = e.RendusEffectues;
                e.BoutonReporter.SimulateCompletedLongPress();
                yield return AttendreUnRendu(e, avant);
                Assert.AreEqual(2, Compte(RouteEtat), texte + " : l'état est relu");
                Assert.AreEqual(phrase != null, Note(e).gameObject.activeSelf, texte);
                if (phrase != null) Assert.AreEqual(phrase, Note(e).text, texte);
                Assert.IsTrue(Dit(e, texte), "l'état relu : " + texte);
                Assert.IsNull(e.BoutonReporter, texte);
            }
        }
    }
}
