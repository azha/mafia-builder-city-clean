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
using MafiaCleanCity.Theme;
using Object = UnityEngine.Object;

namespace MafiaCleanCity.CityMap.Tests
{
    // ⑭ OUVRIR LA SEMAINE DE CRISE (spec `2026-12-24-crise-ouvrir-reporter.md` §4). Catalogue vide : les textes lus sont les REPLIS.
    //   HO-1/2/3/4  ce que l'écran montre (état × tableau), rendu imposé par `RendrePourTest`
    //   HO-5        les gestes par genre, M12 et les teintes de palier
    //   HO-6/7/8    la panne, l'appui, la relecture : un back LOCAL (un code et une suite de réponses par route)
    [Category("JaugeDeTension")]
    public class CriseOuvrirPlayModeTests
    {
        private const string M3 = "Vous pouvez attendre. Mais si la tension devient trop forte, la semaine s’ouvrira toute seule, et vos problèmes pourront être plus graves.";
        private const string M4 = "La semaine est ouverte, mais rien n’est sur la table.";
        private const string M5 = "Rien à trancher. Elle se refermera d’elle-même dans quelques jours.";
        private const string Calme = "Rien ne presse — aucune semaine en vue.";
        private const string Montante = "Vos problèmes s’accumulent";
        private const string Panne = "Le tableau n’a pas répondu.";
        private const string Echec = "L’action n’a pas abouti.";

        private static readonly string[] Bandes = { "calm", "mounting", "crushing", "compression_active" };
        private static readonly string[] Semaines = { "none", "warning", "active" };
        private static readonly string[] Genres =
        {
            "flag", "cue_cascade_card", "exception_card", "stressed_leg", "friction_penalty", "severed_route",
            "backpressure_node", "settling_overload", "cue_stack_failed_slot",
        };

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

        private static EtatData Etat(string bande, string semaine) => new EtatData { stress_bucket = bande, week_state = semaine };

        private static ProblemeDto Probleme(string genre, string palier = "moderate", bool traite = false) =>
            new ProblemeDto { id = genre, source_kind = genre, tier = palier, addressed = traite };

        private static BoardData Tableau(int decisions, params ProblemeDto[] entrees) =>
            new BoardData { entries = entrees, decisions_used = 0, decisions_remaining = decisions };

        private static string Nu(string riche) => Regex.Replace(riche ?? "", "<[^>]+>", "");

        private static string[] Textes(CompressionScreenController e) =>
            e.GetComponentsInChildren<TextMeshProUGUI>(false).Select(t => Nu(t.text)).ToArray();

        private static bool Dit(CompressionScreenController e, string bout) => Textes(e).Any(t => t.Contains(bout));

        private static int Ouvrirs(CompressionScreenController e) => e.GetComponentsInChildren<LongPressButton>(false).Length;

        private static string[] Noms(CompressionScreenController e, string prefixe) =>
            e.GetComponentsInChildren<Transform>(false).Where(t => t.name.StartsWith(prefixe)).Select(t => t.name).ToArray();

        private static TextMeshProUGUI Note(CompressionScreenController e) =>
            e.GetComponentsInChildren<TextMeshProUGUI>(true).Single(t => t.name == "Note");

        private static Transform Sous(CompressionScreenController e, string chemin)
        {
            Transform t = e.transform.Find(chemin);
            Assert.IsNotNull(t, "« " + chemin + " » est introuvable sous l'écran ⑭");
            return t;
        }

        /// <summary>Rendu imposé ; une trame pour que les `Destroy` différés du rendu précédent aient eu lieu.</summary>
        private static IEnumerator Rendre(CompressionScreenController e, EtatData etat, BoardData tableau)
        {
            e.RendrePourTest(etat, tableau);
            yield return null;
        }

        // ───────────────────────────── HO-1 à HO-5 ─────────────────────────────

        [UnityTest]
        public IEnumerator HO1_Annoncee_UnGesteOuvrirEtCeQuOnRisque()
        {
            CompressionScreenController e = Monter();
            foreach (string bande in new[] { "crushing", "mounting" })
            {
                yield return Rendre(e, Etat(bande, "warning"), null);
                Assert.AreEqual(1, Ouvrirs(e), bande + " : un geste OUVRIR");
                Assert.IsTrue(Dit(e, "OUVRIR LA SEMAINE"), bande + " : libellé");
                Assert.IsTrue(Dit(e, "appui long — on ne referme pas une semaine ouverte"), bande + " : légende");
                Assert.IsTrue(Dit(e, Montante), bande + " : le texte du cadre 14");
                Assert.IsTrue(Dit(e, M3), bande + " : M3");
                foreach (Graphic g in e.BoutonOuvrir.GetComponentsInChildren<Graphic>(true))
                {
                    Assert.IsTrue(g is MaskableGraphic, g.name + " : sous un Mask");
                    Assert.IsNotNull(g.GetComponent<CanvasRenderer>(), g.name + " : sans CanvasRenderer, rien ne dessine");
                }
            }
            // contrôle positif : sans semaine annoncée, la plaque actuelle et aucun geste
            yield return Rendre(e, Etat("mounting", "none"), null);
            Assert.AreEqual(0, Ouvrirs(e));
            Assert.IsTrue(Dit(e, Montante));
            Assert.IsFalse(Dit(e, M3));
        }

        [UnityTest]
        public IEnumerator HO2_AnnonceeAuCalme_LeGesteSansDireQueRienNeVient()
        {
            CompressionScreenController e = Monter();
            yield return Rendre(e, Etat("calm", "warning"), null);
            Assert.AreEqual(1, Ouvrirs(e));
            Assert.IsTrue(Dit(e, M3));
            Assert.IsFalse(Dit(e, "aucune semaine en vue"));
            Assert.IsFalse(Dit(e, Montante), "« vos problèmes s'accumulent » serait faux au calme");
            yield return Rendre(e, Etat("calm", "none"), null);
            Assert.AreEqual(0, Ouvrirs(e));
            Assert.IsTrue(Dit(e, Calme), "contrôle positif");
        }

        [UnityTest]
        public IEnumerator HO3_Ouverte_PasDeGesteOuvrir_EtLeTableauVideLeDit()
        {
            CompressionScreenController e = Monter();
            yield return Rendre(e, Etat("compression_active", "active"), Tableau(5));
            Assert.AreEqual(0, Ouvrirs(e));
            Assert.IsTrue(Dit(e, M4)); Assert.IsTrue(Dit(e, M5));
            Assert.IsEmpty(Noms(e, "Libre"), "tableau vide : jetons masqués");
            yield return Rendre(e, Etat("mounting", "warning"), Tableau(5));
            Assert.IsTrue(Dit(e, M4), "tableau servi vide en `warning`");
            Assert.AreEqual(0, Ouvrirs(e));

            // contrôle positif : tableau garni, en `active` ET en `none`
            foreach (string semaine in new[] { "active", "none" })
            {
                yield return Rendre(e, Etat("compression_active", semaine), Tableau(3, Probleme("flag")));
                Assert.AreEqual(1, Noms(e, "Pb_").Length, semaine + " : la ligne");
                Assert.AreEqual(3, Noms(e, "G_").Length, semaine + " : ses gestes");
                Assert.AreEqual(3, Noms(e, "Libre").Length, semaine + " : les jetons");
                Assert.AreEqual(0, Ouvrirs(e));
                Assert.IsFalse(Dit(e, M4), semaine);
                Assert.IsFalse(Sous(e, "Corps/Contenu/Plaque").gameObject.activeSelf, semaine + " : aucune plaque");
            }
        }

        /// <summary>Une valeur servie brute (mot entier, en casse d'origine ou en capitales) ou un `_`, dans un texte rendu.</summary>
        private static string[] Fuites(IEnumerable<string> textes, IEnumerable<string> servies) =>
            textes.Where(t => t.Contains("_") || servies.Any(v =>
                Regex.IsMatch(t, @"(?<![\p{L}_])(" + Regex.Escape(v) + "|" + Regex.Escape(v.ToUpperInvariant()) + @")(?![\p{L}_])"))).ToArray();

        [UnityTest]
        public IEnumerator HO4_AucunIdentifiantBrut()
        {
            string[] servies = Bandes.Concat(Semaines).Concat(new[] { "severe", "frozen", "minor", "moderate", "critical" }).Concat(Genres).ToArray();
            CompressionScreenController e = Monter();
            foreach (string bande in Bandes.Concat(new[] { "severe" }))
                foreach (string semaine in Semaines.Concat(new[] { "frozen" }))
                    foreach (BoardData tableau in new[] { null, Tableau(3), Tableau(3, Genres.Select(g => Probleme(g)).ToArray()) })
                    {
                        yield return Rendre(e, Etat(bande, semaine), tableau);
                        Assert.IsEmpty(Fuites(Textes(e), servies), bande + " / " + semaine);
                    }
            yield return Rendre(e, Etat("severe", "warning"), null);
            Assert.IsTrue(Dit(e, "pression inconnue"));
            Assert.AreEqual(1, Ouvrirs(e), "bande inconnue, semaine annoncée : OUVRIR");
            yield return Rendre(e, Etat("compression_active", "none"), null);
            Assert.IsTrue(Dit(e, "pression inconnue"));
            Assert.AreEqual(0, Ouvrirs(e));
            // contrôle positif de l'instrument
            Assert.AreEqual(1, Fuites(new[] { "compression_active" }, servies).Length);
            Assert.AreEqual(1, Fuites(new[] { "Pression : CRUSHING" }, servies).Length);
        }

        [UnityTest]
        public IEnumerator HO5_LesGestesParGenre_EtCeQuiSeRegleAilleurs()
        {
            var lieux = new Dictionary<string, string>
            {
                ["exception_card"] = "Les exceptions", ["stressed_leg"] = "La chaîne d’appro", ["severed_route"] = "La chaîne d’appro",
            };
            CompressionScreenController e = Monter();
            foreach (string genre in Genres)
            {
                yield return Rendre(e, Etat("compression_active", "active"), Tableau(3, Probleme(genre)));
                string[] attendus = genre == "flag" ? new[] { "G_resolve", "G_dismiss", "G_skip" }
                    : genre == "cue_cascade_card" ? new[] { "G_resolve", "G_skip" } : new[] { "G_skip" };
                CollectionAssert.AreEqual(attendus, Noms(e, "G_"), genre);
                string[] ailleurs = e.GetComponentsInChildren<TextMeshProUGUI>(false).Where(t => t.name == "Ailleurs").Select(t => t.text).ToArray();
                if (lieux.TryGetValue(genre, out string lieu))
                    CollectionAssert.AreEqual(new[] { "À régler ailleurs : " + lieu + ". Ensuite, passez cette ligne." }, ailleurs, genre);
                else
                    Assert.IsEmpty(ailleurs, genre);
            }
            yield return Rendre(e, Etat("compression_active", "active"), Tableau(3, Probleme("stressed_leg", traite: true)));
            Assert.IsEmpty(Noms(e, "Ailleurs"), "ligne traitée : sans M12");
            yield return Rendre(e, Etat("compression_active", "active"), Tableau(0, Probleme("stressed_leg")));
            Assert.IsEmpty(Noms(e, "Ailleurs"), "plus de décision : sans M12");

            var teintes = new Dictionary<string, Color>();
            foreach (string palier in new[] { "critical", "moderate", "minor" })
            {
                yield return Rendre(e, Etat("compression_active", "active"), Tableau(3, Probleme("flag", palier)));
                teintes[palier] = e.GetComponentsInChildren<TextMeshProUGUI>(false).Single(t => t.name == "Palier").color;
            }
            Assert.AreEqual(DesignTokens.Current.hudGaugeArcHot, teintes["critical"]);
            Assert.AreEqual(DesignTokens.Current.hudMoneyUnderlineGold, teintes["moderate"]);
            Assert.AreEqual(DesignTokens.Current.hudCremeSecondary, teintes["minor"]);
        }

        // ───────────────────────────── le back local (patron `Servir` de PrixExacts, étendu) ─────────────────────────────

        private const string RouteEtat = "GET /v1/compression/state";
        private const string RouteTableau = "GET /v1/compression/board";
        private const string RouteOuvrir = "POST /v1/compression/engage";

        private static string Corps(string champs) => "{\"payload\":{\"data\":{" + champs + "}}}";
        private static (int, string) EtatServi(string bande, string semaine) =>
            (200, Corps("\"stress_bucket\":\"" + bande + "\",\"week_state\":\"" + semaine + "\",\"deferral_available\":false"));
        private static (int, string) TableauVide => (200, Corps("\"entries\":[],\"decisions_used\":0,\"decisions_remaining\":3"));
        private static (int, string) TableauGarni => (200, Corps(
            "\"entries\":[{\"id\":\"p1\",\"source_kind\":\"flag\",\"tier\":\"moderate\",\"addressed\":false}],\"decisions_used\":0,\"decisions_remaining\":3"));
        private static (int, string) Code(int code) => (code, "");

        /// <summary>Un « back » local : « MÉTHODE chemin » → SUITE de (code, corps), la dernière se répète ; route inconnue ⇒ 503.
        /// Les routes `lentes` répondent après 600 ms. Pose l'adresse : à appeler AVANT `Monter` (le client la fige à la naissance).</summary>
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

        // ───────────────────────────── HO-6 à HO-8 ─────────────────────────────

        [UnityTest]
        public IEnumerator HO6_EtatEnPanne_JaugeNeutre_JamaisLeCalme()
        {
            Servir(new Dictionary<string, (int, string)[]> { [RouteEtat] = new[] { Code(500) }, [RouteTableau] = new[] { Code(404) } });
            CompressionScreenController e = Monter();
            Image lampe = Sous(e, "Corps/Contenu/Jauge/Legende/Lampe").GetComponent<Image>();
            yield return Rendre(e, Etat("calm", "none"), null);
            Sprite eteinte = lampe.sprite;
            yield return Rendre(e, Etat("crushing", "none"), null);
            Assert.AreNotSame(eteinte, lampe.sprite, "précondition : la lampe est allumée avant la panne");

            yield return Charger(e);
            Assert.IsTrue(Dit(e, Panne));
            Assert.AreEqual("", Sous(e, "Corps/Contenu/Jauge/Legende/Mot").GetComponent<TextMeshProUGUI>().text);
            Assert.AreSame(eteinte, lampe.sprite);
            Assert.IsFalse(Sous(e, "Corps/Contenu/Jauge/Cadran/Aiguille").gameObject.activeSelf);
            Assert.IsFalse(Dit(e, "Rien ne presse"));
            Assert.AreEqual(0, Ouvrirs(e));
            Assert.IsNull(e.ErreurTableau, "un 404 du tableau n'est pas une panne");

            Servir(new Dictionary<string, (int, string)[]> { [RouteEtat] = new[] { EtatServi("calm", "none") }, [RouteTableau] = new[] { Code(404) } });
            CompressionScreenController temoin = Monter();
            yield return Charger(temoin);
            Assert.IsTrue(Dit(temoin, "Rien ne presse"), "contrôle positif");
            Assert.IsTrue(Dit(temoin, "VOS AFFAIRES RESPIRENT"), "contrôle positif");
            Assert.IsFalse(Dit(temoin, Panne));
        }

        [UnityTest]
        public IEnumerator HO6_TableauEnPanne_NeRetirePasLeGesteDUneSemaineAnnoncee()
        {
            Servir(new Dictionary<string, (int, string)[]> { [RouteEtat] = new[] { EtatServi("mounting", "warning") }, [RouteTableau] = new[] { Code(500) } });
            CompressionScreenController e = Monter();
            yield return Charger(e);
            Assert.AreEqual(1, Ouvrirs(e), "§4.1 : seuls l'échec de `state` et `active` sans tableau retirent le geste");
            Assert.IsFalse(Dit(e, Panne));

            // contrôle : semaine ouverte et tableau en 500 ⇒ la panne, aucun geste
            Servir(new Dictionary<string, (int, string)[]> { [RouteEtat] = new[] { EtatServi("compression_active", "active") }, [RouteTableau] = new[] { Code(500) } });
            CompressionScreenController temoin = Monter();
            yield return Charger(temoin);
            Assert.IsTrue(Dit(temoin, Panne));
            Assert.AreEqual(0, Ouvrirs(temoin));
        }

        [UnityTest]
        public IEnumerator HO7_AppuiCourtRienNePart_DeuxAppuisLongsUneSeuleRequete()
        {
            Servir(new Dictionary<string, (int, string)[]>
            {
                [RouteEtat] = new[] { EtatServi("mounting", "warning") }, [RouteTableau] = new[] { Code(404) }, [RouteOuvrir] = new[] { Code(200) },
            }, RouteOuvrir, RouteEtat);
            CompressionScreenController e = Monter();
            yield return Charger(e);

            e.BoutonOuvrir.SimulateShortTap();
            yield return new WaitForSecondsRealtime(0.5f);
            Assert.AreEqual(0, Compte(RouteOuvrir), "un appui court n'envoie rien");
            Assert.AreEqual("appui long", Note(e).text);

            int avant = e.RendusEffectues;
            LongPressButton bouton = e.BoutonOuvrir;
            bouton.SimulateCompletedLongPress();
            yield return null;
            bouton.SimulateCompletedLongPress();   // pendant le POST
            yield return Attendre(() => Compte(RouteEtat) == 2, "la relecture a commencé");
            Assert.AreEqual(avant, e.RendusEffectues, "précondition : la relecture n'est pas finie");
            bouton.SimulateCompletedLongPress();   // pendant la RELECTURE
            yield return AttendreUnRendu(e, avant);
            Assert.AreEqual(1, Compte(RouteOuvrir), "appuis pendant le POST puis pendant la relecture : une requête");
            Assert.AreEqual(2, Compte(RouteEtat), "on relit toujours");

            avant = e.RendusEffectues;
            e.BoutonOuvrir.SimulateCompletedLongPress();
            yield return AttendreUnRendu(e, avant);
            Assert.AreEqual(2, Compte(RouteOuvrir), "contrôle positif : après la relecture, un appui compte");
        }

        private IEnumerator OuvrirContre(int codeDuGeste, string semaineRelue, System.Action<CompressionScreenController> verifier)
        {
            Servir(new Dictionary<string, (int, string)[]>
            {
                [RouteEtat] = new[] { EtatServi("mounting", "warning"), EtatServi(semaineRelue == "active" ? "compression_active" : "mounting", semaineRelue) },
                [RouteTableau] = new[] { Code(404), semaineRelue == "active" ? TableauGarni : Code(404) },
                [RouteOuvrir] = new[] { Code(codeDuGeste) },
            });
            CompressionScreenController e = Monter();
            yield return Charger(e);
            Assert.AreEqual(1, Ouvrirs(e), "précondition");
            int avant = e.RendusEffectues;
            e.BoutonOuvrir.SimulateCompletedLongPress();
            yield return AttendreUnRendu(e, avant);
            verifier(e);
        }

        [UnityTest]
        public IEnumerator HO8_LOuverture_LeResultatEstLeTableau()
        {
            foreach (int code in new[] { 200, 404 })
                yield return OuvrirContre(code, "active", e =>
                {
                    Assert.AreEqual(1, Noms(e, "Pb_").Length, code + " : le tableau");
                    Assert.AreEqual(0, Ouvrirs(e));
                    Assert.IsFalse(Note(e).gameObject.activeSelf, code + " : aucune erreur");
                });
            yield return OuvrirContre(404, "warning", e =>
            {
                Assert.IsTrue(Note(e).gameObject.activeSelf, "404 et semaine toujours annoncée");
                Assert.AreEqual(Echec, Note(e).text);
                Assert.AreEqual(1, Ouvrirs(e));
            });
            yield return OuvrirContre(409, "warning", e => Assert.AreEqual(Echec, Note(e).text, "tout autre refus se dit"));
        }

        [UnityTest]
        public IEnumerator HO8_Decision_LeRefusSeDit_EtLaSemaineCloseRetireLAncienTableau()
        {
            const string route = "POST /v1/compression/board/problems/p1/decide";
            Servir(new Dictionary<string, (int, string)[]>
            {
                [RouteEtat] = new[] { EtatServi("compression_active", "active"), EtatServi("compression_active", "active"), EtatServi("mounting", "none") },
                [RouteTableau] = new[] { TableauGarni, TableauGarni, Code(404) },
                [route] = new[] { Code(422), (200, Corps("\"choice\":\"skip\",\"decisions_used\":1,\"decisions_remaining\":0,\"revealed_secondary\":false,\"finalized\":true")) },
            });
            CompressionScreenController e = Monter();
            yield return Charger(e);

            int avant = e.RendusEffectues;
            e.GetComponentsInChildren<Button>(false).Single(b => b.name == "G_skip").onClick.Invoke();
            yield return AttendreUnRendu(e, avant);
            Assert.AreEqual(Echec, Note(e).text, "le refus d'une décision s'affiche");

            avant = e.RendusEffectues;
            e.GetComponentsInChildren<Button>(false).Single(b => b.name == "G_skip").onClick.Invoke();
            yield return AttendreUnRendu(e, avant);
            Assert.IsNull(e.Tableau);
            Assert.IsEmpty(Noms(e, "Pb_"), "semaine close : l'ancien tableau disparaît");
            Assert.IsFalse(Note(e).gameObject.activeSelf);
        }

        [UnityTest]
        public IEnumerator HO7_Decision_DoubleToucher_UneSeuleRequete()
        {
            const string route = "POST /v1/compression/board/problems/p1/decide";
            Servir(new Dictionary<string, (int, string)[]>
            {
                [RouteEtat] = new[] { EtatServi("compression_active", "active") }, [RouteTableau] = new[] { TableauGarni },
                [route] = new[] { (200, Corps("\"choice\":\"skip\",\"decisions_used\":1,\"decisions_remaining\":2,\"revealed_secondary\":false,\"finalized\":false")) },
            }, route);
            CompressionScreenController e = Monter();
            yield return Charger(e);

            int avant = e.RendusEffectues;
            Button passer = e.GetComponentsInChildren<Button>(false).Single(b => b.name == "G_skip");
            passer.onClick.Invoke();
            yield return null;
            passer.onClick.Invoke();
            yield return AttendreUnRendu(e, avant);
            Assert.AreEqual(1, Compte(route), "le back consomme la décision avant de refuser : un double toucher n'en envoie qu'une");

            avant = e.RendusEffectues;
            e.GetComponentsInChildren<Button>(false).Single(b => b.name == "G_skip").onClick.Invoke();
            yield return AttendreUnRendu(e, avant);
            Assert.AreEqual(2, Compte(route), "contrôle positif : après la relecture, un toucher compte");
        }

        [UnityTest]
        public IEnumerator HO8_TableauVideLuTropTot_JamaisM4()
        {
            Servir(new Dictionary<string, (int, string)[]>
            {
                [RouteEtat] = new[] { EtatServi("compression_active", "active") }, [RouteTableau] = new[] { TableauVide, TableauGarni },
            });
            CompressionScreenController e = Monter();
            e.SetToken("jeton");
            float fin = Time.realtimeSinceStartup + 20f;
            while (e.RendusEffectues == 0 && Time.realtimeSinceStartup < fin)
            {
                Assert.IsFalse(Dit(e, M4), "M4 ne s'affiche à aucune trame");
                yield return null;
            }
            yield return null;
            Assert.AreEqual(1, Noms(e, "Pb_").Length);
            Assert.IsFalse(Dit(e, M4));
            Assert.AreEqual(2, Compte(RouteTableau));

            // contrôle positif : un tableau qui reste vide, lui, le dit — après UNE relecture
            Servir(new Dictionary<string, (int, string)[]>
            {
                [RouteEtat] = new[] { EtatServi("compression_active", "active") }, [RouteTableau] = new[] { TableauVide },
            });
            CompressionScreenController temoin = Monter();
            yield return Charger(temoin);
            Assert.IsTrue(Dit(temoin, M4));
            Assert.AreEqual(2, Compte(RouteTableau));
        }
    }
}
