using System.Collections;
using MafiaCleanCity.Shell;
using MafiaCleanCity.Shell.Tests;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.TestTools;
using MafiaCleanCity.I18n;
using MafiaCleanCity.Operational.Autonomy;

namespace MafiaCleanCity.Operational.Tests
{
    // TD-847 (design Tools/autonomie-td847/design-td847.md, ratifié f2 12/11) — ㉔ la boîte d'autonomie : le NOM servi à la place de l'UUID, des mots par le catalogue, jamais le jeton brut du back.
    // Sans réseau : les rapports sont FABRIQUÉS (`RendrePourTest`). Catégorie propre : son nom ne CONTIENT et n'est contenu dans aucune autre (K0).
    [Category("MotsAutonomie")]
    public class AutonomyMotsPlayModeTests
    {
        private const string Uuid = "5f3c8a1e-0b2d-4c7a-9e11-aa22bb33cc44";
        private static readonly string[] Jetons =
        {
            "NOOP", "COOK_STARTED", "COOK_REFINED", "COLLECTED", "DISPATCHED", "INJECTED", "INJECTED_CONSERVATIVE",
            "DEPOSITED", "DEPOSITED_RESERVE", "REPAIRED", "HELD", "DEFERRED", "LEFT_TO_RIDE",
        };

        private GameObject go;

        [TearDown]
        public void TearDown()
        {
            if (go != null) Object.DestroyImmediate(go);
            go = null;
            foreach (Canvas c in Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (c != null && c.name.StartsWith("AutonomyInbox")) Object.DestroyImmediate(c.gameObject);
            I18nCatalog.Oublier();
            Libelle.RemettreLesCompteurs();
        }

        private static AutonomyReportDto Rapport(string nom, int age, bool lieutenantNul = false) => new AutonomyReportDto
        {
            report_id = "r-1", lieutenant_id = Uuid, backlog_age_cycles = age,
            lieutenant = lieutenantNul ? null : new AutonomyLieutenantDto { id = Uuid, name = nom },
            issues = new[]
            {
                new AutonomyIssueDto
                {
                    issue_id = "i-1", category = "cook", refused_action = "COOK", decided = "",
                    option_a = new AutonomyOptionDto { label_key = "autonomy.cook.now", effect_kind = "a", projected_outcome = "TRADEOFF" },
                    option_b = new AutonomyOptionDto { label_key = "autonomy.cook.refine", effect_kind = "b", projected_outcome = "MINIMAL" },
                },
            },
        };

        private static string TexteDe(string nomDuGo) =>
            Object.FindObjectsByType<TextMeshProUGUI>(FindObjectsInactive.Exclude, FindObjectsSortMode.None)
                .Where(t => t.gameObject.name == nomDuGo).Select(t => t.text).FirstOrDefault();

        // ---- l'en-tête dit le NOM servi, jamais l'identifiant
        [Test]
        public void M1_LeNomDuMessage_EstLeNomServi_JamaisLUuid() =>
            Assert.AreEqual("Tony Ferro", AutonomyInboxController.NomDuLieutenant(Rapport("Tony Ferro", 3)));

        [Test]
        public void M2_NomAbsent_OuVide_OuInstanceVide_DitVotreLieutenant_JamaisLUuid()
        {
            foreach (AutonomyReportDto r in new[] { Rapport("", 1), Rapport("   ", 1), Rapport(null, 1), Rapport("x", 1, lieutenantNul: true), new AutonomyReportDto { lieutenant_id = Uuid } })
                Assert.AreEqual("votre lieutenant", AutonomyInboxController.NomDuLieutenant(r));
        }

        [Test]
        public void M3_LAge_CeCycle_UnCycle_NCycles()
        {
            Assert.AreEqual("Ce cycle", AutonomyInboxController.AgeDuRapport(0));
            Assert.AreEqual("1 cycle", AutonomyInboxController.AgeDuRapport(1));
            Assert.AreEqual("2 cycles", AutonomyInboxController.AgeDuRapport(2));
            Assert.AreEqual("12 cycles", AutonomyInboxController.AgeDuRapport(12));
        }

        [Test]
        public void M4_LaValeurServie_L_Emporte_EtLeReplisEstCompte()
        {
            I18nCatalog.ChargerPourTest("fr", new Dictionary<string, string>
            {
                { "autonomie.age.cycles", "{n, plural, =0 {à l’instant} one {# cycle} other {# cycles}}" },
                { "autonomie.entete.votre_lieutenant", "votre homme de confiance" },
            });
            Assert.AreEqual("à l’instant", AutonomyInboxController.AgeDuRapport(0));
            Assert.AreEqual("votre homme de confiance", AutonomyInboxController.NomDuLieutenant(Rapport("", 2)));
            I18nCatalog.Oublier();
            Libelle.RemettreLesCompteurs();
            Assert.AreEqual("2 cycles", AutonomyInboxController.AgeDuRapport(2), "valeur non servie ⇒ le repli ratifié");
            CollectionAssert.Contains(Libelle.ClesEnRepli, "autonomie.age.cycles", "le repli est COMPTÉ sous la clé de la table (la garde zéro-repli le voit)");
        }

        // ---- le résultat : jamais le jeton brut
        [Test]
        public void M6_ChaqueJetonFerme_SeDitEnMots_JamaisBrut_EtUnInconnuDitCEstFait()
        {
            var vus = new HashSet<string>();
            foreach (string j in Jetons)
            {
                string phrase = AutonomyInboxController.PhraseDuResultat(j);
                Assert.IsNotEmpty(phrase, j);
                StringAssert.DoesNotContain(j, phrase, "le jeton brut n'atteint jamais le joueur : " + j);
                StringAssert.DoesNotContain("'", phrase, "typographie : l'apostrophe est ’ (U+2019) : " + j);
                Assert.IsFalse(phrase.Any(char.IsDigit), "sans chiffre : " + j);
                Assert.IsTrue(vus.Add(phrase), "deux jetons ne se disent pas pareil : " + phrase);
                Assert.AreNotEqual("C’est fait.", phrase, "un jeton connu a SA phrase : " + j);
            }
            foreach (string inconnu in new[] { "ZZZ_NOUVEAU", "", null, "noop" })
                Assert.AreEqual("C’est fait.", AutonomyInboxController.PhraseDuResultat(inconnu), "jeton inconnu : " + (inconnu ?? "null"));
            Assert.AreEqual("Rien n’a changé.", AutonomyInboxController.PhraseDuResultat("NOOP"));
        }

        [Test]
        public void M7_LEcranLcd_SansAccentsNiApostrophes_EtLArchetypeEnMots()
        {
            Assert.AreEqual("A refuse d expedier.", AutonomyInboxController.Lcd(AutonomyInboxController.PhraseDuRefusDAgir("LOGISTICS")));
            Assert.AreEqual("A refusé d’agir.", AutonomyInboxController.PhraseDuRefusDAgir("ZZZ_NOUVEAU"), "archétype inconnu : jamais le jeton");
            Assert.AreEqual("La boîte n’a pas répondu.", Libelle.De("autonomie", "refus", "La boîte n’a pas répondu."));
        }

        // ---- l'écran réel : le MÊME Render()
        [UnityTest]
        public IEnumerator M8_LEcran_MontreLeNom_LesChiffres_LaReponse_JamaisLUuidNiLeJeton()
        {
            go = new GameObject("AutonomyInbox_Mots");
            var ecran = go.AddComponent<AutonomyInboxController>();
            AutonomyReportDto r = Rapport("Tony Ferro", 2);
            ecran.RendrePourTest(new[] { r });
            yield return null;
            Assert.AreEqual("Tony Ferro", TexteDe("De"), "la liste nomme l'expéditeur");
            Assert.AreEqual("2 cycles", TexteDe("Age"));
            ecran.OuvrirLeMessage(r, r.issues[0]);
            yield return null;
            Assert.AreEqual("De Tony Ferro", TexteDe("Titre"));
            Assert.AreEqual("1", TexteDe("Chiffre_A"));
            Assert.AreEqual("2", TexteDe("Chiffre_B"));
            Assert.AreEqual("un compromis", TexteDe("Outcome_A"));
            SansFuite(ecran);
            ecran.RendrePourTest(new[] { r }, "DEFERRED");
            yield return null;
            Assert.AreEqual("Reporte.", TexteDe("Outcome"), "la réponse, sur l'écran sans accents");
            SansFuite(ecran);
        }

        private static void SansFuite(AutonomyInboxController ecran)
        {
            foreach (TextMeshProUGUI t in Object.FindObjectsByType<TextMeshProUGUI>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
            {
                StringAssert.DoesNotContain(Uuid, t.text, "aucun identifiant technique à l'écran : " + t.gameObject.name);
                StringAssert.DoesNotContain("DEFERRED", t.text, t.gameObject.name);
                StringAssert.DoesNotContain("COOK", t.text, t.gameObject.name);
            }
            CollectionAssert.DoesNotContain(ecran.RenderedTexts, Uuid);
        }

        [UnityTest]
        public IEnumerator M9_LEcran_SansNomServi_DitVotreLieutenant_PasLUuid()
        {
            go = new GameObject("AutonomyInbox_SansNom");
            var ecran = go.AddComponent<AutonomyInboxController>();
            ecran.RendrePourTest(new[] { Rapport("", 0) });
            yield return null;
            Assert.AreEqual("votre lieutenant", TexteDe("De"));
            Assert.AreEqual("Ce cycle", TexteDe("Age"));
            Assert.IsNull(TexteDe("Outcome"), "pas de résultat tant qu'aucun choix n'a été fait");
        }
    }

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
        }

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
            var echecs = new List<string>();
            yield return CaptureSousShell.AttendreUnShellCalme(shell, echecs);
            Assert.IsEmpty(echecs, string.Join(" · ", echecs));

            AutonomyInboxController ecran = shell.MonterLocataireEnSurimpression<AutonomyInboxController>();
            fin = Time.realtimeSinceStartup + 20f;
            while (!ecran.ReportsLoaded && Time.realtimeSinceStartup < fin) yield return null;
            Assert.IsTrue(ecran.ReportsLoaded, ecran.ReportsError);
            Assert.IsEmpty(ecran.Reports, "un compte neuf n'a aucun rapport : la planche « vide » est celle du serveur");
            yield return Photographier(dossier, "cadre30_vide_servi");

            AutonomyReportDto kane = Fabrique("r-1", "lt-1", "Lt. Kane", "COOK", 0, "NORMAL");
            AutonomyReportDto marr = Fabrique("r-2", "lt-2", "Lt. Marr", "LOGISTICS", 0, "NORMAL");
            ecran.RendrePourTest(new[] { kane, marr });
            yield return Photographier(dossier, "cadre25_liste_fabrique");
            ecran.RendrePourTest(new[] { Fabrique("r-3", "lt-1", "Lt. Kane", "COOK", 3, "OVERDUE"), Fabrique("r-4", "lt-1", "Lt. Kane", "COOK", 2, "WARNING"), Fabrique("r-5", "lt-1", "Lt. Kane", "COOK", 1, "NORMAL") });
            yield return Photographier(dossier, "cadre27_meme_personne_fabrique");
            ecran.RendrePourTest(new[] { kane, marr });
            ecran.OuvrirLeMessage(kane, kane.issues[0]);
            ecran.PoserLaMargePourTest("lt-1", new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>("PRODUCTION_OPS", "depleted"), new KeyValuePair<string, string>("LOGISTICS_ROUTING", "full"),
                new KeyValuePair<string, string>("SECURITY_RESPONSE", "nominal"), new KeyValuePair<string, string>("BOOKKEEPING_AUDIT", "full"),
            });
            yield return Photographier(dossier, "cadre26_message_fabrique");
            ecran.OuvrirLesOptions(kane, kane.issues[0]);
            yield return Photographier(dossier, "cadre28_options_fabrique");
            ecran.RendrePourTest(new[] { marr }, "HELD");
            yield return Photographier(dossier, "cadre29_reponse_fabrique");
        }

        private IEnumerator Photographier(string dossier, string nom)
        {
            foreach (BandeauEphemere b in Object.FindObjectsByType<BandeauEphemere>(FindObjectsSortMode.None)) b.Effacer();
            for (int i = 0; i < 6; i++) yield return null;
            foreach ((int largeur, int hauteur) in new[] { (1080, 2400), (1080, 1920) })
                yield return CaptureSousShell.CapturerLeShell(shell, largeur, hauteur,
                    System.IO.Path.Combine(dossier, $"{nom}_{largeur}x{hauteur}.png"), false, null);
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
