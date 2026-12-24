using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using MafiaCleanCity.Onboarding;
using MafiaCleanCity.Shell;
using MafiaCleanCity.Shell.Tests;
using Object = UnityEngine.Object;

namespace MafiaCleanCity.CityMap.Tests
{
    // ㉕ L'OUVERTURE AUTOMATIQUE (spec 2026-11-12-tutoriel-ouverture-auto, §5) — le shell monte SEUL l'overlay au lancement.
    //   F1  le montage EXISTE : régime Appareil, vrai back, compte NEUF (signup réel) ⇒ 1 overlay, dernier frère, texte servi
    //   F2  il est CONDITIONNÉ : régime existant ⇒ 0 ; régime Appareil + état SANS leçon montrable ⇒ 0 (le monde qui isole le prédicat)
    //   F6  (hors spec, hermétique) le même montage SANS back : auth factice + source injectée + port mort ⇒ 1, puis « Compris » le retire
    // F1 et le monde 1 de F2 exigent un back vivant ; F2 monde 2 et F6 n'en exigent aucun.
    [Category("Tutoriel")]
    public class TutorielOuvertureAutoPlayModeTests
    {
        private const string CorpsNeuf = @"{""payload"":{""data"":{""tutorials_opt_out"":false,""shown_tutorial_ids"":[],"
            + @"""eligible_tutorial_ids"":[""tutorial.exception_card.onboarding_preseed""],""next_tutorial_id"":null,"
            + @"""onboarding_preseed_params"":{""nom"":""Lt. Marr""}}}}";
        private const string CorpsToutVu = @"{""payload"":{""data"":{""tutorials_opt_out"":false,"
            + @"""shown_tutorial_ids"":[""tutorial.exception_card.onboarding_preseed""],""eligible_tutorial_ids"":[],""next_tutorial_id"":null}}}";

        private sealed class Stockage : IStockageDeCompte
        {
            private readonly Dictionary<string, string> d = new Dictionary<string, string>();
            public string Lire(string cle) => d.TryGetValue(cle, out string v) ? v : null;
            public void Ecrire(string cle, string valeur) => d[cle] = valeur;
        }

        private sealed class AuthFactice : IAuthDuCompte
        {
            public IEnumerator SeConnecter(string id, string secret, System.Action<ReponseDAuth> fin) { fin(new ReponseDAuth { Http = 401, Code = "AUTH_INVALID_CREDENTIALS" }); yield break; }
            public IEnumerator SInscrire(string nom, string secret, string cle, System.Action<ReponseDAuth> fin) { fin(new ReponseDAuth { Http = 201, Jeton = "jwt-factice" }); yield break; }
        }

        private sealed class SourceFixe : ISourceDuTutoriel
        {
            public int Appels;
            public string Corps;
            public IEnumerator Lire(string jeton, System.Action<TutorielData> ok) { Appels++; ok(TutorialClient.Lire(Corps)); yield break; }
        }

        private GameObject go;

        // F1 photographie le vrai bundle, déclaré `Fr` : la classe épingle `fr` (lue dans `Amorcer`, l'épingle survit au boot).
        [SetUp] public void EpinglerLeFrancais() => MafiaCleanCity.I18n.I18nCatalog.EpinglerLaLangue("fr");

        [TearDown]
        public void TearDown()
        {
            if (go != null)
            {
                var shell = go.GetComponent<AppShell>();
                if (shell != null && shell.ShellCanvas != null) Object.DestroyImmediate(shell.ShellCanvas.gameObject);
                Object.DestroyImmediate(go);
            }
            MafiaCleanCity.AdresseDuBack.Oublier();
            MafiaCleanCity.I18n.I18nCatalog.Oublier();
            MafiaCleanCity.I18n.I18nCatalog.LeverLEpingle();
            MafiaCleanCity.I18n.I18nCatalog.LocaleVoulue = "en";
            LogAssert.ignoreFailingMessages = false;
        }

        private static IEnumerator Attendre(System.Func<bool> fait, float secondes)
        {
            float t0 = Time.realtimeSinceStartup;
            while (!fait() && Time.realtimeSinceStartup - t0 < secondes) yield return null;
        }

        private static TutorialScreenController[] Overlays(AppShell s) => s.ContentSlot.GetComponentsInChildren<TutorialScreenController>(false);

        // F1 — contre le vrai back. Les trois réglages du monde, EXACTS (§5) : régime Appareil · AdresseDuBack RÉELLE (pas de PoserPourTest) ·
        // AuthDuComptePourTest laissé null (vrai signup) · seul un stockage NEUF posé.
        [UnityTest]
        public IEnumerator F1_LeMontageAutomatiqueExiste_ContreLeVraiBack()
        {
            LogAssert.ignoreFailingMessages = true;
            go = new GameObject("AppShell_TutoAuto");
            var shell = go.AddComponent<AppShell>();
            shell.RegimeAppareilPourTest = true;
            shell.StockageDuComptePourTest = new Stockage();
            yield return Attendre(() => shell.OuverturesAutoDuTutoriel > 0, 30f);
            Assert.AreEqual(1, shell.OuverturesAutoDuTutoriel, "compte neuf, vrai back : l'overlay s'ouvre seul, une fois");
            TutorialScreenController[] o = Overlays(shell);
            Assert.AreEqual(1, o.Length, "exactement UN écran du tutoriel sous ContentSlot");
            yield return null; yield return null;
            Assert.AreEqual(o[0].transform.parent.childCount - 1, o[0].transform.GetSiblingIndex(), "dernier frère");
            TMPro.TextMeshProUGUI[] tous = o[0].GetComponentsInChildren<TMPro.TextMeshProUGUI>(true);
            TMPro.TextMeshProUGUI leconne = tous.FirstOrDefault(t => t.gameObject.name == "Texte");
            Assert.IsNotNull(leconne, "le nœud « Texte » de la leçon est posé");
            Assert.IsTrue(leconne.text.Length > 20 && leconne.text != "—", "le texte SERVI de la leçon est rendu, non « — » : " + leconne.text);
            Assert.IsFalse(tous.Any(t => t.text.Contains("tutorial.")), "jamais l'identifiant");
            // la planche des juges, seulement quand un dossier de sortie est demandé : la leçon d'office au-dessus du vrai Accueil
            string sortie = System.Environment.GetEnvironmentVariable("MAFIA_PLANCHES_SORTIE");
            if (string.IsNullOrWhiteSpace(sortie)) yield break;
            for (float f = Time.realtimeSinceStartup + 5f; Time.realtimeSinceStartup < f;) yield return null;   // l'Accueil finit de charger ses panneaux dessous
            Assert.IsNotNull(o[0], "la leçon est toujours ouverte au moment du cliché");
            foreach ((int largeur, int hauteur) in new[] { (1080, 2400), (1080, 1920) })
                yield return CaptureSousShell.CapturerLeShell(shell, largeur, hauteur, System.IO.Path.Combine(sortie, $"L01_LeconDOffice_{largeur}x{hauteur}.png"), MafiaCleanCity.Tests.Langue.Fr);
        }

        // F2 monde 1 — régime existant (défaut éditeur, compte de démo) ⇒ 0. Back vivant requis (il faut que le lancement ABOUTISSE).
        [UnityTest]
        public IEnumerator F2_RegimeExistant_ZeroOverlay()
        {
            LogAssert.ignoreFailingMessages = true;
            go = new GameObject("AppShell_TutoAutoDemo");
            var shell = go.AddComponent<AppShell>();
            var src = new SourceFixe { Corps = CorpsNeuf };   // même une leçon montrable : la PORTE (D1) l'arrête, pas le prédicat
            shell.SourceDuTutorielPourTest = src;
            yield return Attendre(() => shell.TopBar != null && shell.TopBar.Loaded, 30f);
            Assert.IsTrue(shell.TopBar != null && shell.TopBar.Loaded, "le lancement a ABOUTI (back vivant) : sinon les zéros ci-dessous seraient triviaux");
            Assert.IsTrue(shell.SurimpressionOuverte, "l'Accueil est monté : le chemin du lancement est allé jusqu'au bloc");
            for (int i = 0; i < 90; i++) yield return null;
            Assert.AreEqual(0, shell.OuverturesAutoDuTutoriel);
            Assert.AreEqual(0, src.Appels, "la porte D1 ferme AVANT la lecture");
            Assert.AreEqual(0, Overlays(shell).Length);
        }

        // F2 monde 2 — régime Appareil + état sans leçon montrable ⇒ 0 : seul monde qui ISOLE `LeconMontrable` dans un shell réel.
        // Hermétique : auth factice, source injectée, port mort.
        [UnityTest]
        public IEnumerator F2_RegimeAppareil_EtatSansLecon_ZeroOverlay()
        {
            LogAssert.ignoreFailingMessages = true;
            MafiaCleanCity.AdresseDuBack.PoserPourTest("http://127.0.0.1:9");
            go = new GameObject("AppShell_TutoAutoSans");
            var shell = go.AddComponent<AppShell>();
            shell.RegimeAppareilPourTest = true;
            shell.AuthDuComptePourTest = new AuthFactice();
            shell.StockageDuComptePourTest = new Stockage();
            var src = new SourceFixe { Corps = CorpsToutVu };
            shell.SourceDuTutorielPourTest = src;
            yield return Attendre(() => src.Appels > 0, 20f);
            Assert.AreEqual(1, src.Appels, "la lecture a bien eu lieu (la porte D1 est passée) : sinon ce monde ne prouverait rien");
            for (int i = 0; i < 30; i++) yield return null;
            Assert.AreEqual(0, shell.OuverturesAutoDuTutoriel, "aucune leçon montrable ⇒ aucune ouverture");
            Assert.AreEqual(0, Overlays(shell).Length);
        }

        // F6 — le même monde, avec une leçon montrable : 1 ouverture ; puis la fermeture (D4) retire le host SANS toucher aux compteurs.
        [UnityTest]
        public IEnumerator F6_Hermetique_Monte_PuisLaFermetureLeRetire()
        {
            LogAssert.ignoreFailingMessages = true;
            MafiaCleanCity.AdresseDuBack.PoserPourTest("http://127.0.0.1:9");
            go = new GameObject("AppShell_TutoAutoMonte");
            var shell = go.AddComponent<AppShell>();
            shell.RegimeAppareilPourTest = true;
            shell.AuthDuComptePourTest = new AuthFactice();
            shell.StockageDuComptePourTest = new Stockage();
            shell.SourceDuTutorielPourTest = new SourceFixe { Corps = CorpsNeuf };
            yield return Attendre(() => shell.OuverturesAutoDuTutoriel > 0, 20f);
            Assert.AreEqual(1, shell.OuverturesAutoDuTutoriel);
            TutorialScreenController[] o = Overlays(shell);
            Assert.AreEqual(1, o.Length);
            yield return null; yield return null;
            Assert.AreEqual(o[0].transform.parent.childCount - 1, o[0].transform.GetSiblingIndex(), "dernier frère");
            Assert.IsFalse(o[0].EtatVide, "l'état lu est TRANSMIS au locataire (D3-bis) : jamais le voile vide");
            Assert.IsNotNull(o[0].ALaFermeture, "le rappel de fermeture est posé");
            Assert.IsTrue(o[0].GetComponentsInChildren<Transform>(true).Any(x => x.name == "B_Compris"));
            // D-1 (lot D de `geste-visible`) : sur l'Accueil, le voile est translucide et la plaque opaque. Rouge avant le lot à la lecture : voile `surfaceBase` plein, pas de `Plaque`.
            var voile = o[0].GetComponent<UnityEngine.UI.Image>();
            Assert.That(voile.color.a, Is.GreaterThan(0f).And.LessThan(1f), "D-1 : le voile laisse voir l'Accueil");
            var plaque = o[0].transform.Find("Plaque");
            Assert.IsNotNull(plaque, "D-1 : la plaque");
            Assert.IsNotNull(plaque.GetComponent<UnityEngine.UI.Image>(), "D-1 : la plaque a un fond");
            Assert.AreEqual(1f, plaque.GetComponent<UnityEngine.UI.Image>().color.a, "D-1 : ce fond est opaque");
            Assert.IsTrue(o[0].GetComponentsInChildren<Transform>(true).First(x => x.name == "B_Compris").IsChildOf(plaque), "D-3 : « Compris » est sur la plaque");
            int montees = shell.SurimpressionsMontees;
            o[0].ALaFermeture();
            yield return null;
            Assert.AreEqual(0, Overlays(shell).Length, "« Compris » RETIRE l'overlay auto-ouvert");
            Assert.AreEqual(montees, shell.SurimpressionsMontees, "aucun compteur décrémenté");
            Assert.IsTrue(shell.SurimpressionOuverte, "l'Accueil reste ouvert dessous");
        }

        // S2 (c, d) du retour de la coque — la leçon ouverte d'office se ferme SEULE ; sous une surimpression montée après elle, non.
        [UnityTest]
        public IEnumerator F7_LeRetourFermeLaLeconSeule_PuisLAccueil()
        {
            AppShell shell = null;
            yield return MonterAvecLecon(x => shell = x);
            Assert.AreEqual("lecon", shell.Depiler());
            yield return null;
            Assert.AreEqual(0, Overlays(shell).Length, "la leçon est partie");
            Assert.IsTrue(shell.SurimpressionOuverte, "l'Accueil reste");
            Assert.AreEqual("surimpression", shell.Depiler());
            yield return null;
            Assert.AreEqual("racine", shell.Depiler());
        }

        [UnityTest]
        public IEnumerator F8_UneSurimpressionAuDessusDeLaLecon_JamaisLecon()
        {
            AppShell shell = null;
            yield return MonterAvecLecon(x => shell = x);
            shell.MonterLocataireEnSurimpression<DailyReviewScreenController>();
            yield return null;
            Assert.AreEqual("surimpression", shell.Depiler());
        }

        private IEnumerator MonterAvecLecon(System.Action<AppShell> rendre)
        {
            LogAssert.ignoreFailingMessages = true;
            MafiaCleanCity.AdresseDuBack.PoserPourTest("http://127.0.0.1:9");
            go = new GameObject("AppShell_TutoRetour");
            var shell = go.AddComponent<AppShell>();
            shell.RegimeAppareilPourTest = true;
            shell.AuthDuComptePourTest = new AuthFactice();
            shell.StockageDuComptePourTest = new Stockage();
            shell.SourceDuTutorielPourTest = new SourceFixe { Corps = CorpsNeuf };
            yield return Attendre(() => shell.OuverturesAutoDuTutoriel > 0, 20f);
            Assert.AreEqual(1, shell.OuverturesAutoDuTutoriel, "précondition : la leçon s'est ouverte d'office");
            yield return null;
            rendre(shell);
        }
    }
}
