using System.Collections;
using System.Collections.Generic;
using MafiaCleanCity.Shell;
using MafiaCleanCity.Shell.Tests;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using MafiaCleanCity.I18n;
using MafiaCleanCity.Operational.Autonomy;
using MafiaCleanCity.Tests;

namespace MafiaCleanCity.Operational.Tests
{
    // ㉔ LE BIPEUR (juge visuel r-pixel 22/12) — les PLANCHES des cadres 25-30 aux deux résolutions portrait, sous le vrai shell (compte NEUF).
    // L'état vide est celui que le serveur rend à ce compte ; les états garnis sont FABRIQUÉS (`RendrePourTest`), leur nom de fichier le dit :
    // ils montrent le dessin, ils ne prouvent rien du serveur. Sortie : `Logs/planches-bipeur/`.
    [Category("ClicheBipeur")]
    public class AutonomyBipeurCapturePlayModeTests
    {
        private static int callsignSeq;
        private GameObject shellGo;
        private AppShell shell;

        [TearDown]
        public void TearDown()
        {
            MafiaCleanCity.CityMap.DemoIdentityResolver.SortirModeCapture(GetType().Name);
            if (shell != null && shell.ShellCanvas != null) Object.DestroyImmediate(shell.ShellCanvas.gameObject);
            if (shellGo != null) Object.DestroyImmediate(shellGo);
            shell = null; shellGo = null;
            LogAssert.ignoreFailingMessages = false;
            I18nCatalog.Oublier();
            I18nCatalog.LeverLEpingle();
            I18nCatalog.LocaleVoulue = "en";
        }

        // Captures sur le vrai bundle, déclarées `Fr` : la classe épingle `fr` (lue dans `Amorcer`, l'épingle survit au boot).
        [SetUp] public void EpinglerLeFrancais() => MafiaCleanCity.I18n.I18nCatalog.EpinglerLaLangue("fr");

        [UnityTest]
        [Timeout(600000)]
        public IEnumerator Planches_DuBipeur_VideEtGarni_DeuxResolutions()
        {
            const string motDePasse = "planche-bipeur-pw";
            string dossier = System.IO.Path.Combine("Logs", "planches-bipeur");
            System.IO.Directory.CreateDirectory(dossier);

            string callsign = MafiaCleanCity.Tests.SeederSupport.SafeCallsign("bipeur", ref callsignSeq);
            string erreur = null;
            yield return new MafiaCleanCity.CityMap.AuthClient().SignUp(callsign, motDePasse, _ => { }, e => erreur = e);
            Assert.IsNull(erreur, $"inscription du compte neuf échouée ({erreur}) — la pile répond-elle ?");

            LogAssert.ignoreFailingMessages = true;
            // Le shell ADOPTE le premier Canvas de la scène : un Canvas laissé par un test précédent lui donnerait une autre échelle
            // (chrome rendu à 1,16× sur la planche, mesuré le 22/12).
            foreach (Canvas reste in Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (reste != null) Object.DestroyImmediate(reste.gameObject);
            yield return null;
            shellGo = new GameObject("BipeurShell");
            shell = shellGo.AddComponent<AppShell>();
            shell.SetIdentity(callsign, motDePasse);   // AVANT Start()
            float fin = Time.realtimeSinceStartup + 45f;
            while (string.IsNullOrEmpty(shell.Token) && Time.realtimeSinceStartup < fin) yield return null;
            Assert.IsFalse(string.IsNullOrEmpty(shell.Token), "le shell n'a pas ouvert de session avec le compte neuf");
            yield return CaptureSousShell.ShellConnecteOuEchoue(shell, callsign, "cliche_bipeur");
            yield return CaptureSousShell.AlignerLaLangueDuCompte(shell, "fr");   // compte signé par le banc (§5.3 c)
            var echecs = new List<string>();
            yield return CaptureSousShell.AttendreUnShellCalme(shell, echecs);
            Assert.IsEmpty(echecs, string.Join(" · ", echecs));

            AutonomyInboxController ecran = shell.MonterLocataireEnSurimpression<AutonomyInboxController>();
            fin = Time.realtimeSinceStartup + 20f;
            while (!ecran.ReportsLoaded && Time.realtimeSinceStartup < fin) yield return null;
            Assert.IsTrue(ecran.ReportsLoaded, ecran.ReportsError);
            Assert.IsEmpty(ecran.Reports, "un compte neuf n'a aucun rapport : la planche « vide » est celle du serveur");
            yield return Photographier(Langue.Fr, dossier, "cadre30_vide_servi");

            AutonomyReportDto kane = Fabrique("r-1", "lt-1", "Lt. Kane", "COOK", 0, "NORMAL");
            AutonomyReportDto marr = Fabrique("r-2", "lt-2", "Lt. Marr", "LOGISTICS", 0, "NORMAL");
            ecran.RendrePourTest(new[] { kane, marr });
            yield return Photographier(Langue.Fr, dossier, "cadre25_liste_fabrique");
            ecran.RendrePourTest(new[] { Fabrique("r-3", "lt-1", "Lt. Kane", "COOK", 3, "OVERDUE"), Fabrique("r-4", "lt-1", "Lt. Kane", "COOK", 2, "WARNING"), Fabrique("r-5", "lt-1", "Lt. Kane", "COOK", 1, "NORMAL") });
            yield return Photographier(Langue.Fr, dossier, "cadre27_meme_personne_fabrique");
            ecran.RendrePourTest(new[] { kane, marr });
            ecran.OuvrirLeMessage(kane, kane.issues[0]);
            ecran.PoserLaMargePourTest("lt-1", new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>("PRODUCTION_OPS", "depleted"), new KeyValuePair<string, string>("LOGISTICS_ROUTING", "full"),
                new KeyValuePair<string, string>("SECURITY_RESPONSE", "nominal"), new KeyValuePair<string, string>("BOOKKEEPING_AUDIT", "full"),
            });
            yield return Photographier(Langue.Fr, dossier, "cadre26_message_fabrique");
            ecran.OuvrirLesOptions(kane, kane.issues[0]);
            yield return Photographier(Langue.Fr, dossier, "cadre28_options_fabrique");
            ecran.RendrePourTest(new[] { marr }, "HELD");
            yield return Photographier(Langue.Fr, dossier, "cadre29_reponse_fabrique");
        }

        private IEnumerator Photographier(Langue langue, string dossier, string nom)
        {
            foreach (BandeauEphemere b in Object.FindObjectsByType<BandeauEphemere>(FindObjectsSortMode.None)) b.Effacer();
            for (int i = 0; i < 6; i++) yield return null;
            foreach ((int largeur, int hauteur) in new[] { (1080, 2400), (1080, 1920) })
                yield return CaptureSousShell.CapturerLeShell(shell, largeur, hauteur,
                    System.IO.Path.Combine(dossier, $"{nom}_{largeur}x{hauteur}.png"), langue, false, null);
        }

        private static AutonomyReportDto Fabrique(string rapport, string lieutenant, string nom, string archetype, int age, string bande) => new AutonomyReportDto
        {
            report_id = rapport, lieutenant_id = lieutenant, backlog_age_cycles = age, backlog_band = bande,
            lieutenant = new AutonomyLieutenantDto { id = lieutenant, name = nom },
            issues = new[]
            {
                new AutonomyIssueDto
                {
                    issue_id = "i-1", category = archetype == "COOK" ? "PRODUCTION_OPS" : "LOGISTICS_ROUTING", refused_action = archetype, decided = "",
                    option_a = new AutonomyOptionDto { label_key = archetype == "COOK" ? "autonomy.cook.now" : "autonomy.log.dispatch", projected_outcome = "MINIMAL" },
                    option_b = new AutonomyOptionDto { label_key = archetype == "COOK" ? "autonomy.cook.refine" : "autonomy.log.hold", projected_outcome = "TRADEOFF" },
                },
            },
        };
    }
}
