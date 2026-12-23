using System.Collections.Generic;
using System.Text.RegularExpressions;
using MafiaCleanCity.Account.Profile;
using MafiaCleanCity.Account.Settings;
using MafiaCleanCity.I18n;
using MafiaCleanCity.Onboarding;
using MafiaCleanCity.Operational;
using MafiaCleanCity.Shell;
using MafiaCleanCity.Shell.Tests;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace MafiaCleanCity.Tests
{
    // Les contrôles positifs de K5 (spec 2026-11-12-locale-reglages §5.3), hors réseau : pour chacun des trois points (bundle,
    // argent, compte), un cas REFUSÉ par ce point-là (préfixe du message) et un cas admis. Aucune image n'est écrite.
    [Category("VerificateurDeLangue")]
    public class LangueDeCapturePlayModeTests
    {
        private readonly List<GameObject> montes = new List<GameObject>();

        [SetUp]
        public void SetUp() => Rendre();

        [TearDown]
        public void TearDown()
        {
            foreach (GameObject g in montes) if (g != null) Object.DestroyImmediate(g);
            montes.Clear();
            Rendre();
        }

        private static void Rendre()
        {
            I18nCatalog.Oublier();
            I18nCatalog.LeverLEpingle();
            I18nCatalog.LocaleVoulue = "en";
            CaptureSousShell.LocaleDuCompteLue = null;
            CaptureSousShell.JetonDeLaLocaleLue = null;
        }

        private static void Refuse(Langue declaree, string point)
        {
            var refus = Assert.Throws<AssertionException>(() => LangueDeCapture.VerifierLaLangue(declaree, "contrôle"));
            StringAssert.Contains(point, refus.Message, "c'est CE point qui doit refuser");
        }

        private static void Admet(Langue declaree) => LangueDeCapture.VerifierLaLangue(declaree, "contrôle");

        [Test]
        public void K5_Bundle()
        {
            Admet(Langue.RepliLitteral);
            Refuse(Langue.Fr, "[bundle]");

            I18nCatalog.ChargerPourTest("en", null);
            Refuse(Langue.Fr, "[bundle]");
            Refuse(Langue.RepliLitteral, "[bundle]");
            Admet(Langue.En);

            I18nCatalog.ChargerPourTest("fr", null);
            Admet(Langue.Fr);
            Refuse(Langue.En, "[bundle]");
        }

        private TopBarController Barre()
        {
            var go = new GameObject("BarreLangueDeCapture", typeof(RectTransform));
            montes.Add(go);
            return go.AddComponent<TopBarController>();
        }

        private static void Poser(TopBarController barre, string propriete, object valeur) =>
            typeof(TopBarController).GetProperty(propriete).SetValue(barre, valeur);

        [Test]
        public void K5_Argent()
        {
            TopBarController barre = Barre();
            Poser(barre, nameof(TopBarController.CurrentWallet), new WalletDto { cash_cents = "2485000" });

            I18nCatalog.ChargerPourTest("en", null);
            barre.ReappliquerLesMots();
            Admet(Langue.En);
            // le catalogue passe en français SANS reposer la barre : le point 1 est satisfait, seul l'argent peut refuser
            I18nCatalog.ChargerPourTest("fr", null);
            StringAssert.Contains("$", barre.RenderedCashText, "prémisse : le solde est resté au format anglais");
            Refuse(Langue.Fr, "[argent]");

            barre.ReappliquerLesMots();
            Admet(Langue.Fr);
            I18nCatalog.ChargerPourTest("en", null);
            Refuse(Langue.En, "[argent]");

            Poser(barre, nameof(TopBarController.RenderedCashText), "($850)");
            Admet(Langue.En);
        }

        [Test]
        public void K5_ArgentSansSolde_NonJuge_Imprime()
        {
            TopBarController barre = Barre();
            Poser(barre, nameof(TopBarController.RenderedCashText), "$850");
            I18nCatalog.ChargerPourTest("fr", null);
            LogAssert.Expect(LogType.Log, new Regex("argent NON JUGÉ"));
            Admet(Langue.Fr);
        }

        [Test]
        public void K5_ArgentAbsent_NonJuge_Imprime()
        {
            // portefeuille reçu, montant illisible : la barre dit « — », qui ne porte aucune langue
            TopBarController barre = Barre();
            Poser(barre, nameof(TopBarController.CurrentWallet), new WalletDto { cash_cents = null });
            Poser(barre, nameof(TopBarController.RenderedCashText), Argent.DepuisCentimes(null, "fr"));
            Assert.AreEqual(Argent.Absent, barre.RenderedCashText, "prémisse : un montant absent se rend « — »");
            I18nCatalog.ChargerPourTest("fr", null);
            LogAssert.Expect(LogType.Log, new Regex("argent NON JUGÉ \\(montant absent"));
            Admet(Langue.Fr);
        }

        private void Reglages(ProfilData profil)
        {
            var go = new GameObject("ReglagesLangueDeCapture", typeof(RectTransform));
            montes.Add(go);
            go.AddComponent<SettingsScreenController>().RendrePourTest(profil, new TutorielData());
        }

        [Test]
        public void K5_Compte_Refuse()
        {
            I18nCatalog.ChargerPourTest("fr", null);
            Reglages(new ProfilData { locale = "en" });
            Refuse(Langue.Fr, "[compte]");
        }

        [Test]
        public void K5_Compte_Admis()
        {
            I18nCatalog.ChargerPourTest("fr", null);
            Reglages(new ProfilData { locale = "fr" });
            Admet(Langue.Fr);
        }

        // La langue lue sur `GET /v1/me` (déposée par `IdentiteConnecteeOuEchoue`) est confrontée quand un locataire MONTRE une langue
        // et qu'elle a été lue pour le jeton du shell capturé : un écran reposé sur une valeur périmée ne suffit pas à blanchir l'image.
        [Test]
        public void K5_Compte_LaLangueLueSurLeCompte_EstConfrontee_PourCeJetonSeulement()
        {
            I18nCatalog.ChargerPourTest("fr", null);
            Reglages(new ProfilData { locale = "fr" });
            CaptureSousShell.LocaleDuCompteLue = "en";
            CaptureSousShell.JetonDeLaLocaleLue = "jeton-du-shell";

            var refus = Assert.Throws<AssertionException>(
                () => LangueDeCapture.VerifierLaLanguePourLeJeton(Langue.Fr, "contrôle", "jeton-du-shell"));
            StringAssert.Contains("[compte]", refus.Message);
            StringAssert.Contains("GET /v1/me", refus.Message, "c'est la valeur LUE qui refuse, pas le locataire (il expose « fr »)");

            // lue pour un AUTRE jeton, ou hors shell : elle ne dit rien de ce compte-ci
            LangueDeCapture.VerifierLaLanguePourLeJeton(Langue.Fr, "contrôle", "autre-jeton");
            Admet(Langue.Fr);

            CaptureSousShell.LocaleDuCompteLue = "fr";
            LangueDeCapture.VerifierLaLanguePourLeJeton(Langue.Fr, "contrôle", "jeton-du-shell");
        }

        [Test]
        public void K5_CompteNul_NonJuge_Imprime()
        {
            I18nCatalog.ChargerPourTest("fr", null);
            Reglages(null);
            LogAssert.Expect(LogType.Log, new Regex("langue du compte NON JUGÉE \\(locataire SettingsScreenController"));
            Admet(Langue.Fr);
        }
    }
}
