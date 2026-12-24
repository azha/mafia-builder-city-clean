using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Text.RegularExpressions;
using MafiaCleanCity.I18n;
using MafiaCleanCity.Operational;
using MafiaCleanCity.Shell;
using MafiaCleanCity.Account.Settings;
using MafiaCleanCity.Tests;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace MafiaCleanCity.CityMap.Tests
{
    // « L'anglais est la langue du jeu » (spec 2026-11-12-locale-reglages, falsifiables §8.1 à §8.5) :
    //   G1/G2  le producteur unique de la langue demandée (statique)
    //   D1     la déconnexion rend le catalogue APRÈS avoir bâti le panneau de sortie
    //   C1-C4  le dock par `Libelle`, le garde de la descente contourné, l'abonnement rendu, le succès TARDIF (back réel)
    //   M1     l'argent reposé sans réseau
    //   P1     le parcours de ⑲ en → fr → en (back réel, compte neuf)
    //   R1-R5  la langue change après ou pendant un chargement (revue ⊥ r1 ; écouteur HTTP local)
    // ⚠️ C4 et P1 demandent les 4 clés `chrome.onglet.*` SERVIES (et P1 le défaut `en` au signup) : ils rougissent tant que le
    // back qui les porte n'est pas déployé.
    [Category("LangueDuJeu")]
    public class LangueDuJeuPlayModeTests
    {
        private readonly List<GameObject> montes = new List<GameObject>();
        private readonly List<AppShell> shells = new List<AppShell>();
        private static int seq;

        [SetUp]
        public void SetUp()
        {
            I18nCatalog.Oublier();
            I18nCatalog.LeverLEpingle();
            I18nCatalog.LocaleVoulue = "en";
            Libelle.RemettreLesCompteurs();
        }

        [TearDown]
        public void TearDown()
        {
            LogAssert.ignoreFailingMessages = false;
            foreach (AppShell s in shells) if (s != null && s.ShellCanvas != null) Object.DestroyImmediate(s.ShellCanvas.gameObject);
            shells.Clear();
            foreach (GameObject g in montes) if (g != null) Object.DestroyImmediate(g);
            montes.Clear();
            I18nCatalog.Oublier();
            I18nCatalog.LeverLEpingle();
            I18nCatalog.LocaleVoulue = "en";
            Libelle.RemettreLesCompteurs();
            if (ecouteur != null) { try { ecouteur.Close(); } catch (ObjectDisposedException) { } ecouteur = null; }
            lock (demandes) demandes.Clear();
            langueEnPanne = null;
        }

        // ── G : le producteur unique (§8.1) ─────────────────────────────────────────────────────

        // ⚠️ Ce fichier est EXCLU de son propre balayage : ses contrôles portent les formes interdites en dur.
        private const string CeFichier = "LangueDuJeuPlayModeTests.cs";

        private static readonly Regex Appel = new Regex(@"\.GetBundle\s*\(");
        private static readonly Regex Pointee = new Regex(@"\.Locale\s*=(?!=)");
        private static readonly Regex Initialiseur = new Regex(@"new\s+(?:\w+\.)*I18nClient\s*\{[^}]*\bLocale\s*=");
        private static readonly Regex Champ = new Regex(@"^\s*public\s+string\s+Locale\s*=", RegexOptions.Multiline);

        [Test]
        public void G1_LInstrumentVoitLesTroisFormes()
        {
            Assert.AreEqual(1, Pointee.Matches("client.Locale = \"en\";").Count, "positif : l'affectation pointée");
            Assert.AreEqual(0, Initialiseur.Matches("client.Locale = \"en\";").Count);
            Assert.AreEqual(1, Initialiseur.Matches("new I18nClient { BaseUrl = u, Locale = \"en\" };").Count, "positif : l'initialiseur d'objet");
            Assert.AreEqual(0, Pointee.Matches("new I18nClient { BaseUrl = u, Locale = \"en\" };").Count);
            const string comparaison = "if (I18nCatalog.Locale == \"en\") return \"en\";";
            Assert.AreEqual(0, Pointee.Matches(comparaison).Count, "négatif : une comparaison");
            Assert.AreEqual(0, Initialiseur.Matches(comparaison).Count);
            Assert.AreEqual(1, Champ.Matches("        public string Locale = \"fr\";").Count, "positif : l'initialiseur de champ");
            Assert.AreEqual(0, Champ.Matches("        public string Locale;").Count, "négatif : une déclaration sans valeur");
            Assert.AreEqual(0, Champ.Matches("        public string LocaleVoulue = \"fr\";").Count);
            Assert.AreEqual(0, Appel.Matches("public IEnumerator GetBundle(string token)").Count, "négatif : la déclaration");
            Assert.AreEqual(0, Pointee.Matches("I18nCatalog.LocaleVoulue = x; y.LangueEpinglee = z;").Count);
        }

        [Test]
        public void G2_UnSeulEcrivainDeLaLangueDemandee()
        {
            var appels = new List<string>();
            var pointees = new List<string>();
            var initialiseurs = new List<string>();
            var champs = new List<string>();
            int lus = 0;
            foreach (string f in Directory.GetFiles(Application.dataPath, "*.cs", SearchOption.AllDirectories))
            {
                string nom = Path.GetFileName(f);
                if (nom == CeFichier) continue;
                lus++;
                string t = File.ReadAllText(f);
                appels.AddRange(Appel.Matches(t).Cast<Match>().Select(_ => nom));
                pointees.AddRange(Pointee.Matches(t).Cast<Match>().Select(_ => nom));
                initialiseurs.AddRange(Initialiseur.Matches(t).Cast<Match>().Select(_ => nom));
                if (nom == "I18nClient.cs") champs.AddRange(Champ.Matches(t).Cast<Match>().Select(_ => nom));
            }
            Assert.Greater(lus, 400, "anti-vacuité : le balayage voit tout `Assets`, tests compris");
            CollectionAssert.AreEqual(new[] { "I18nCatalog.cs" }, appels, "un seul appel de chargement, dans le catalogue");
            CollectionAssert.AreEqual(new[] { "I18nCatalog.cs" }, pointees, "une seule affectation de la langue demandée, dans `Amorcer`");
            CollectionAssert.IsEmpty(initialiseurs, "aucun client construit avec sa propre langue");
            CollectionAssert.IsEmpty(champs, "le champ n'a pas de défaut à lui");
        }

        // ── Le shell hors réseau : initialisé sans `Start()` (composant désactivé) ──────────────

        private AppShell ShellSansDemarrage()
        {
            var go = new GameObject("ShellLangue");
            montes.Add(go);
            var shell = go.AddComponent<AppShell>();
            shell.enabled = false;   // pas de `Start()`, donc aucune session : seul le chrome est bâti
            typeof(AppShell).GetMethod("EnsureInitialized", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(shell, null);
            shells.Add(shell);
            return shell;
        }

        private static string Dock(AppShell s, AppShell.Tab onglet) =>
            s.TabBarRoot.Find($"Tab_{onglet}").GetComponentInChildren<TextMeshProUGUI>().text;

        private static string[] LeDock(AppShell s) => new[]
            { Dock(s, AppShell.Tab.Empire), Dock(s, AppShell.Tab.Org), Dock(s, AppShell.Tab.Pipeline), Dock(s, AppShell.Tab.More) };

        private static Dictionary<string, string> MotsDuDock(string empire, string famille, string filiere, string plus) =>
            new Dictionary<string, string>
            {
                [Libelle.CleDe("chrome", "onglet", "Empire")] = empire,
                [Libelle.CleDe("chrome", "onglet", "Famille")] = famille,
                [Libelle.CleDe("chrome", "onglet", "Filière")] = filiere,
                [Libelle.CleDe("chrome", "onglet", "Plus")] = plus,
            };

        // ── D : la déconnexion (§8.3) ───────────────────────────────────────────────────────────

        [Test]
        public void D1_LaDeconnexionRendLeCatalogue_ApresAvoirBatiLePanneau()
        {
            AppShell shell = ShellSansDemarrage();
            I18nCatalog.ChargerPourTest("fr", new Dictionary<string, string>
            {
                [Libelle.CleDe("reglages", "bloc", "Le coffre est fermé.")] = "SENTINELLE fermé",
                [Libelle.CleDe("reglages", "bloc", "Rouvrir le coffre")] = "SENTINELLE rouvrir",
            });
            I18nCatalog.LocaleVoulue = "fr";

            shell.CoffreFerme();

            string[] textes = shell.ContentSlot.GetComponentsInChildren<TextMeshProUGUI>(true).Select(t => t.text).ToArray();
            CollectionAssert.IsSubsetOf(new[] { "SENTINELLE fermé", "SENTINELLE rouvrir" }, textes,
                "le panneau de sortie parle la langue du joueur sortant : il est bâti AVANT que le catalogue soit rendu");
            Assert.IsFalse(I18nCatalog.Charge, "le catalogue du joueur sortant est rendu");
            Assert.AreEqual("en", I18nCatalog.LocaleVoulue, "le compte suivant repart du défaut");
        }

        // ── C : le chrome et l'événement (§8.4) ─────────────────────────────────────────────────

        [Test]
        public void C1_LeDockPasseParLibelle_ALaConstructionCommeALaRepose()
        {
            I18nCatalog.ChargerPourTest("en", MotsDuDock("uno", "due", "tre", "quattro"));
            AppShell shell = ShellSansDemarrage();
            CollectionAssert.AreEqual(new[] { "UNO", "DUE", "TRE", "QUATTRO" }, LeDock(shell), "construction");

            I18nCatalog.ChargerPourTest("en", MotsDuDock("Empire", "Family", "Pipeline", "More"));
            shell.ReappliquerLesMotsDuChrome();
            CollectionAssert.AreEqual(new[] { "EMPIRE", "FAMILY", "PIPELINE", "MORE" }, LeDock(shell), "repose");
        }

        [Test]
        public void C2_LaReposeContourneLeGardeDeLaDescente_EtRetraduitPhaseEtCadran()
        {
            var parent = new GameObject("BarreLangue", typeof(RectTransform));
            montes.Add(parent);
            var barre = parent.AddComponent<TopBarController>();
            Dictionary<string, string> Mots(string phase, string chaleur, string descente) => new Dictionary<string, string>
            {
                [Libelle.CleDe("chrome", "phase", "Aube")] = phase,
                ["heat.bucket.hot"] = chaleur,
                [Libelle.CleDe("chrome", "medaillon", "Descente")] = descente,
            };
            TextMeshProUGUI Cadran() => parent.GetComponentsInChildren<TextMeshProUGUI>(true).Single(t => t.name == "GaugeValue");

            I18nCatalog.ChargerPourTest("en", Mots("Dawn", "Hot", "Raid"));
            barre.SetDayPhase("DAWN");
            barre.SetCitywideHeatBucket("HOT");
            barre.SetDescente(true);
            CollectionAssert.AreEqual(new[] { "Dawn", "Hot", "RAID" }, new[] { barre.DayPhaseText, Cadran().text, barre.GaugeCaptionText });

            I18nCatalog.ChargerPourTest("fr", Mots("Aube", "Chaud", "Razzia"));
            barre.SetDescente(true);
            Assert.AreEqual("RAID", barre.GaugeCaptionText, "prémisse : la même valeur sort par le garde, rien n'est reposé");
            barre.ReappliquerLesMots();
            CollectionAssert.AreEqual(new[] { "Aube", "Chaud", "RAZZIA" }, new[] { barre.DayPhaseText, Cadran().text, barre.GaugeCaptionText });
        }

        private static int Abonnements(AppShell shell)
        {
            var d = (Delegate)typeof(I18nCatalog).GetField("ApresChargement", BindingFlags.NonPublic | BindingFlags.Static).GetValue(null);
            return d == null ? 0 : d.GetInvocationList().Count(x => ReferenceEquals(x.Target, shell));
        }

        [Test]
        public void C3_LeShellDetruitRendSonAbonnement()
        {
            AppShell shell = ShellSansDemarrage();
            Assert.AreEqual(1, Abonnements(shell), "prémisse : le shell initialisé est abonné, une fois");
            GameObject canvas = shell.ShellCanvas.gameObject;
            Object.DestroyImmediate(shell.gameObject);
            Assert.AreEqual(0, Abonnements(shell), "un abonné détruit fuirait d'un test à l'autre (TD-576)");
            Object.DestroyImmediate(canvas);
        }

        [UnityTest]
        public IEnumerator C4_SuccesTardif_LeDockSuitLeSecondChargement()
        {
            LogAssert.ignoreFailingMessages = true;
            AppShell shell = ShellSansDemarrage();
            Assert.AreEqual("FILIÈRE", Dock(shell, AppShell.Tab.Pipeline), "prémisse : catalogue vide, le repli");

            yield return I18nCatalog.Amorcer(new I18nClient { BaseUrl = MafiaCleanCity.AdresseDuBack.Url + "/route-absente" }, null);
            Assert.IsFalse(I18nCatalog.Charge, "prémisse : le premier chargement échoue");
            Assert.AreEqual("FILIÈRE", Dock(shell, AppShell.Tab.Pipeline));

            yield return I18nCatalog.Amorcer(new I18nClient { BaseUrl = MafiaCleanCity.AdresseDuBack.Url }, null);
            Assert.IsTrue(I18nCatalog.Charge, "la pile répond-elle ?");
            Assert.AreEqual("PIPELINE", Dock(shell, AppShell.Tab.Pipeline), "le succès tardif repose le chrome, sans geste");
        }

        // ── R : la langue change (revue ⊥ r1) ───────────────────────────────────────────────────
        // Un écouteur local tient lieu de route `/v1/i18n/bundle?locale=X` : il rend le mot `mot` = X, ou 500 pour la langue en panne.

        private HttpListener ecouteur;
        private readonly List<string> demandes = new List<string>();
        private string langueEnPanne;

        private sealed class Porteur : MonoBehaviour { }

        private I18nClient ServirLeBundle()
        {
            var l = new TcpListener(IPAddress.Loopback, 0);
            l.Start();
            int port = ((IPEndPoint)l.LocalEndpoint).Port;
            l.Stop();
            ecouteur = new HttpListener();
            ecouteur.Prefixes.Add("http://127.0.0.1:" + port + "/");
            ecouteur.Start();
            Ecouter();
            return new I18nClient { BaseUrl = "http://127.0.0.1:" + port };
        }

        private void Ecouter()
        {
            if (ecouteur == null || !ecouteur.IsListening) return;
            try { ecouteur.BeginGetContext(Recu, null); } catch (Exception) { }
        }

        private void Recu(IAsyncResult ar)
        {
            try
            {
                HttpListenerContext ctx = ecouteur.EndGetContext(ar);
                Ecouter();
                string langue = ctx.Request.QueryString["locale"];
                lock (demandes) demandes.Add(langue);
                byte[] octets = System.Text.Encoding.UTF8.GetBytes("{\"locale\":\"" + langue + "\",\"messages\":{\"mot\":\"" + langue + "\"}}");
                ctx.Response.StatusCode = langue == langueEnPanne ? 500 : 200;
                ctx.Response.ContentType = "application/json";
                ctx.Response.OutputStream.Write(octets, 0, octets.Length);
                ctx.Response.Close();
            }
            catch (Exception) { }
        }

        private string[] Demandes() { lock (demandes) return demandes.ToArray(); }

        private static IEnumerator Suivre(IEnumerator amorce, Action fin) { yield return amorce; fin(); }

        /// <summary>Lance `Amorcer` sans l'attendre : au retour, la requête est partie et aucune réponse n'est encore lue.</summary>
        private Func<bool> Lancer(I18nClient client)
        {
            var go = new GameObject("PorteurDAmorce");
            montes.Add(go);
            bool fini = false;
            go.AddComponent<Porteur>().StartCoroutine(Suivre(I18nCatalog.Amorcer(client, null), () => fini = true));
            return () => fini;
        }

        private static IEnumerator Attendre(Func<bool> fini)
        {
            float t0 = Time.realtimeSinceStartup;
            while (!fini() && Time.realtimeSinceStartup - t0 < 45f) yield return null;
            Assert.IsTrue(fini(), "le chargement n'a pas rendu la main");
        }

        [UnityTest]
        public IEnumerator R1_BundleDejaCharge_LaLangueVoulueChange_IlEstRedemande()
        {
            I18nClient client = ServirLeBundle();
            yield return I18nCatalog.Amorcer(client, null);
            Assert.AreEqual("en", I18nCatalog.Locale, "prémisse");

            I18nCatalog.LocaleVoulue = "fr";
            yield return I18nCatalog.Amorcer(client, null);
            Assert.AreEqual("fr", I18nCatalog.Locale);
            Assert.AreEqual("fr", I18nCatalog.Traduire("mot"));

            yield return I18nCatalog.Amorcer(client, null);
            CollectionAssert.AreEqual(new[] { "en", "fr" }, Demandes(), "la langue déjà chargée n'est pas redemandée");
        }

        [UnityTest]
        public IEnumerator R2_LaLangueChangePendantLeVol_LeBundlePerimeEstJete()
        {
            I18nClient client = ServirLeBundle();
            Func<bool> fini = Lancer(client);
            Assert.IsFalse(fini(), "prémisse : le bundle « en » est en vol");
            Assert.IsFalse(I18nCatalog.Charge);
            var chargees = new List<string>();
            Action noter = () => chargees.Add(I18nCatalog.Locale);
            I18nCatalog.ApresChargement += noter;
            try
            {
                I18nCatalog.LocaleVoulue = "fr";
                yield return Attendre(fini);
            }
            finally { I18nCatalog.ApresChargement -= noter; }
            Assert.AreEqual("fr", I18nCatalog.Locale);
            CollectionAssert.AreEqual(new[] { "fr" }, chargees, "le bundle périmé n'a jamais été posé");
            CollectionAssert.AreEqual(new[] { "en", "fr" }, Demandes());
        }

        [UnityTest]
        public IEnumerator R3_LeNouveauBundleEchoue_LAncienResteEnPlace()
        {
            I18nClient client = ServirLeBundle();
            yield return I18nCatalog.Amorcer(client, null);
            Assert.AreEqual("en", I18nCatalog.Locale, "prémisse");

            langueEnPanne = "fr";
            I18nCatalog.LocaleVoulue = "fr";
            yield return I18nCatalog.Amorcer(client, null);
            Assert.IsTrue(I18nCatalog.Charge, "rien n'est vidé");
            Assert.AreEqual("en", I18nCatalog.Locale);
            Assert.AreEqual("en", I18nCatalog.Traduire("mot"));
            CollectionAssert.AreEqual(new[] { "en", "fr" }, Demandes(), "un échec sort sans boucler");
        }

        [UnityTest]
        public IEnumerator R4_UneInjectionNEstJamaisRechargee()
        {
            I18nClient client = ServirLeBundle();
            I18nCatalog.ChargerPourTest("fr", new Dictionary<string, string> { ["mot"] = "injecté" });
            I18nCatalog.LocaleVoulue = "en";
            yield return I18nCatalog.Amorcer(client, null);
            Assert.AreEqual("fr", I18nCatalog.Locale);
            Assert.AreEqual("injecté", I18nCatalog.Traduire("mot"));
            CollectionAssert.IsEmpty(Demandes());
        }

        [UnityTest]
        public IEnumerator R5_UneInjectionPendantLeVol_NEstPasEcrasee()
        {
            I18nClient client = ServirLeBundle();
            Func<bool> fini = Lancer(client);
            I18nCatalog.ChargerPourTest("fr", new Dictionary<string, string> { ["mot"] = "injecté" });
            yield return Attendre(fini);
            Assert.AreEqual("injecté", I18nCatalog.Traduire("mot"));
            CollectionAssert.AreEqual(new[] { "en" }, Demandes());
        }

        // ── M : l'argent (§8.5) ─────────────────────────────────────────────────────────────────

        [Test]
        public void M1_LArgentEstReposeSansReseau_DansLaLangueAffichee()
        {
            var go = new GameObject("BarreArgent", typeof(RectTransform));
            montes.Add(go);
            var barre = go.AddComponent<TopBarController>();
            // le solde en main, posé par réflexion : la garde n'ajoute aucune couture à la production
            typeof(TopBarController).GetProperty(nameof(TopBarController.CurrentWallet))
                .SetValue(barre, new WalletDto { cash_cents = "2485000" });

            I18nCatalog.ChargerPourTest("fr", null);
            barre.ReappliquerLesMots();
            string fr = barre.RenderedCashText;
            I18nCatalog.ChargerPourTest("en", null);
            barre.ReappliquerLesMots();

            Assert.AreEqual(Argent.DepuisCentimes("2485000", "fr"), fr);
            StringAssert.EndsWith("\u202F€", fr);
            Assert.AreEqual(Argent.DepuisCentimes("2485000", "en"), barre.RenderedCashText);
            StringAssert.Contains("$", barre.RenderedCashText);
        }

        // ── P : le parcours de ⑲ (§8.2) ─────────────────────────────────────────────────────────

        private static readonly Dictionary<string, string[]> Phases = new Dictionary<string, string[]>
        {
            ["en"] = new[] { "Dawn", "Day", "Evening", "Night" },
            ["fr"] = new[] { "Aube", "Plein jour", "Soirée", "Nuit" },
        };
        private static readonly Dictionary<string, string> ChaleurEn = new Dictionary<string, string>
            { ["COLD"] = "Cold", ["WARM"] = "Warm", ["HOT"] = "Hot", ["BURNING"] = "Burning" };
        private static readonly Dictionary<string, string> ChaleurFr = new Dictionary<string, string>
            { ["COLD"] = "Froid", ["WARM"] = "Tiède", ["HOT"] = "Chaud", ["BURNING"] = "Brûlant" };

        private static void AsserterLesSix(AppShell shell, SettingsScreenController ecran, string langue,
                                           string corps, string titre, string filiere, string etape)
        {
            var textes = ecran.GetComponentsInChildren<TextMeshProUGUI>(true);
            CollectionAssert.Contains(textes.Select(t => t.text).ToArray(), corps, $"{etape} : corps de ⑲");
            Assert.AreEqual(titre, textes.Single(t => t.name == "Titre").text, $"{etape} : titre");
            Assert.AreEqual(filiere, Dock(shell, AppShell.Tab.Pipeline), $"{etape} : dock");

            TopBarController barre = shell.TopBar;
            Assert.AreNotEqual("—", barre.DayPhaseText, $"{etape} : anti-vacuité, la phase est servie");
            CollectionAssert.Contains(Phases[langue], barre.DayPhaseText, $"{etape} : phase");
            string cadran = barre.GetComponentsInChildren<TextMeshProUGUI>(true).Single(t => t.name == "GaugeValue").text;
            Assert.AreNotEqual("—", cadran, $"{etape} : anti-vacuité, la chaleur est servie");
            Assert.AreEqual((langue == "en" ? ChaleurEn : ChaleurFr)[barre.CitywideHeatBucket], cadran, $"{etape} : cadran");
            Assert.IsNotNull(barre.CurrentWallet, $"{etape} : anti-vacuité, le solde est servi");
            Assert.AreEqual(Argent.DepuisCentimes(barre.CurrentWallet.cash_cents, langue), barre.RenderedCashText, $"{etape} : argent");
        }

        private static IEnumerator Toucher(SettingsScreenController ecran, string code)
        {
            int rendus = ecran.RendusEffectues;
            ecran.GetComponentsInChildren<Transform>(true).First(t => t.name == "L_" + code).GetComponent<Button>().onClick.Invoke();
            float t0 = Time.realtimeSinceStartup;
            while ((ecran.RendusEffectues == rendus || I18nCatalog.Locale != code) && Time.realtimeSinceStartup - t0 < 45f) yield return null;
            Assert.AreEqual(code, I18nCatalog.Locale, $"après « {code} » : le bundle demandé est servi ({ecran.DerniereErreur})");
            Assert.Greater(ecran.RendusEffectues, rendus, "⑲ a re-rendu");
            yield return null;   // les objets détruits par `Rendre()` partent à la frame suivante
        }

        [UnityTest]
        public IEnumerator P1_Reglages_AnglaisPuisFrancaisPuisAnglais()
        {
            LogAssert.ignoreFailingMessages = true;
            string nom = SeederSupport.SafeCallsign("langue", ref seq);
            const string secret = "langue-du-jeu-pw";
            string erreur = null;
            yield return new AuthClient { BaseUrl = MafiaCleanCity.AdresseDuBack.Url }.SignUp(nom, secret, _ => { }, e => erreur = e);
            Assert.IsNull(erreur, $"inscription du compte neuf échouée ({erreur}) — la pile répond-elle ?");

            var go = new GameObject("ShellParcoursLangue");
            montes.Add(go);
            var shell = go.AddComponent<AppShell>();
            shells.Add(shell);
            shell.SetIdentity(nom, secret);
            float t0 = Time.realtimeSinceStartup;
            while ((shell.TopBar == null || !shell.TopBar.Loaded || shell.CurrentTab != AppShell.Tab.Empire
                    || string.IsNullOrEmpty(shell.TopBar.CitywideHeatBucket)) && Time.realtimeSinceStartup - t0 < 45f)
                yield return null;
            Assert.IsTrue(shell.TopBar != null && shell.TopBar.Loaded, "le shell n'a pas chargé sa barre en 45 s");

            var ecran = shell.MonterLocataireEnSurimpression<SettingsScreenController>();
            t0 = Time.realtimeSinceStartup;
            while (ecran.RendusEffectues == 0 && Time.realtimeSinceStartup - t0 < 30f) yield return null;
            yield return null;

            AsserterLesSix(shell, ecran, "en", "The house language", "SETTINGS", "PIPELINE", "boot");
            yield return Toucher(ecran, "fr");
            AsserterLesSix(shell, ecran, "fr", "La langue de la maison", "LES RÉGLAGES", "FILIÈRE", "geste");
            yield return Toucher(ecran, "en");
            AsserterLesSix(shell, ecran, "en", "The house language", "SETTINGS", "PIPELINE", "retour");
        }
    }
}
