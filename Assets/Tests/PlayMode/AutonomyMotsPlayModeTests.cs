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

        // Mots comparés à du français : la classe épingle `fr`.
        [SetUp] public void EpinglerLeFrancais() => I18nCatalog.EpinglerLaLangue("fr");

        [TearDown]
        public void TearDown()
        {
            if (go != null) Object.DestroyImmediate(go);
            go = null;
            foreach (Canvas c in Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (c != null && c.name.StartsWith("AutonomyInbox")) Object.DestroyImmediate(c.gameObject);
            I18nCatalog.Oublier();
            I18nCatalog.LeverLEpingle();
            I18nCatalog.LocaleVoulue = "en";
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

        // ---- RD-T4 : l'option appliquée sans réponse, lue depuis un CORPS JSON (c'est le DTO qui est éprouvé avec l'écran)
        // Les mots passent par le LCD (`Lcd` : sans accents, apostrophe en espace).
        private const string Annonce1 = "Sans reponse, 1 s appliquera seule";
        private const string Annonce2 = "Sans reponse, 2 s appliquera seule";
        private const string Expire = "! Sans reponse, ce message expire";

        // `valeur` est du JSON brut : "\"A\"", "null" ; null en C# ⇒ la clé est ABSENTE du corps.
        private static string Point(string id, string valeur, string decide = null) =>
            "{\"issue_id\":\"" + id + "\",\"category\":\"PRODUCTION_OPS\",\"refused_action\":\"COOK\",\"decided\":" + (decide == null ? "null" : "\"" + decide + "\"")
            + ",\"option_a\":{\"label_key\":\"autonomy.cook.now\",\"effect_kind\":\"a\",\"projected_outcome\":\"TRADEOFF\"}"
            + ",\"option_b\":{\"label_key\":\"autonomy.cook.refine\",\"effect_kind\":\"b\",\"projected_outcome\":\"MINIMAL\"}"
            + (valeur == null ? "" : ",\"applied_if_unanswered\":" + valeur) + "}";

        private static AutonomyReportDto[] Lus(string bande, params string[] points) =>
            JsonUtility.FromJson<AutonomyReportsEnvelope>(
                "{\"payload\":{\"data\":{\"reports\":[{\"report_id\":\"r-1\",\"lieutenant_id\":\"" + Uuid + "\",\"backlog_age_cycles\":2,\"backlog_band\":\"" + bande
                + "\",\"issues\":[" + string.Join(",", points) + "]}]}}}").payload.data.reports;

        private AutonomyInboxController Boite(AutonomyReportDto[] rapports)
        {
            go = new GameObject("AutonomyInbox_SansReponse");
            var ecran = go.AddComponent<AutonomyInboxController>();
            ecran.RendrePourTest(rapports);
            return ecran;
        }

        private static List<string> Alertes() =>
            Object.FindObjectsByType<TextMeshProUGUI>(FindObjectsInactive.Exclude, FindObjectsSortMode.None)
                .Where(t => t.gameObject.name == "AlerteMot").Select(t => t.text).ToList();

        [UnityTest]
        public IEnumerator S1_MessageOuvert_A_EnBandeNormale_DitLeChiffre1_SousLesDeuxChoix()
        {
            AutonomyReportDto[] r = Lus("NORMAL", Point("i-1", "\"A\""));
            AutonomyInboxController ecran = Boite(r);
            ecran.OuvrirLeMessage(r[0], r[0].issues[0]);
            yield return null;
            Assert.AreEqual(Annonce1, TexteDe("SansReponse"));
            Transform phrase = Object.FindObjectsByType<TextMeshProUGUI>(FindObjectsInactive.Exclude, FindObjectsSortMode.None)
                .First(t => t.gameObject.name == "SansReponse").transform;
            Transform choixB = phrase.parent.Find("Btn_B");
            Assert.IsNotNull(choixB, "la phrase et les choix partagent la même colonne");
            Assert.Greater(phrase.GetSiblingIndex(), choixB.GetSiblingIndex(), "la phrase est SOUS les deux choix");
        }

        [UnityTest]
        public IEnumerator S2_MessageOuvert_B_DitLeChiffre2()
        {
            AutonomyReportDto[] r = Lus("OVERDUE", Point("i-1", "\"B\""));
            AutonomyInboxController ecran = Boite(r);
            ecran.OuvrirLeMessage(r[0], r[0].issues[0]);
            yield return null;
            Assert.AreEqual(Annonce2, TexteDe("SansReponse"));
        }

        [UnityTest]
        public IEnumerator S3_MessageOuvert_Null_OuCleAbsente_NePrometRien([Values("null", null)] string valeur)
        {
            AutonomyReportDto[] r = Lus("WARNING", Point("i-1", valeur));
            AutonomyInboxController ecran = Boite(r);
            ecran.OuvrirLeMessage(r[0], r[0].issues[0]);
            yield return null;
            Assert.AreEqual("1", TexteDe("Chiffre_A"), "ancrage : le message est bien ouvert");
            Assert.IsNull(TexteDe("SansReponse"));
        }

        [UnityTest]
        public IEnumerator S4_ListeEnAlerte_AvecOption_DitLaPhrase()
        {
            Boite(Lus("WARNING", Point("i-1", "\"A\"")));
            yield return null;
            CollectionAssert.AreEqual(new[] { "! " + Annonce1 }, Alertes());
        }

        [UnityTest]
        public IEnumerator S5_ListeEnAlerte_SansOption_DitQueLeMessageExpire([Values("null", null)] string valeur)
        {
            Boite(Lus("WARNING", Point("i-1", valeur)));
            yield return null;
            CollectionAssert.AreEqual(new[] { Expire }, Alertes());
        }

        [UnityTest]
        public IEnumerator S6_Liste_ChaqueCarteDitSonPoint_LeDecideNAlertePas()
        {
            Boite(Lus("WARNING", Point("i-1", "\"A\"", "A"), Point("i-2", "\"B\""), Point("i-3", "null")));
            yield return null;
            CollectionAssert.AreEquivalent(new[] { "! " + Annonce2, Expire }, Alertes());
        }

        [UnityTest]
        public IEnumerator S7_ListeHorsAlerte_NeDitRien_MemeAvecUneOption()
        {
            Boite(Lus("NORMAL", Point("i-1", "\"A\"")));
            yield return null;
            Assert.AreEqual("2 cycles", TexteDe("Age"), "ancrage : la carte est bien rendue");
            CollectionAssert.IsEmpty(Alertes());
        }

        [UnityTest]
        public IEnumerator S8_LaValeurServie_SousLaCleExacte_L_Emporte()
        {
            I18nCatalog.ChargerPourTest("fr", new Dictionary<string, string> { { "autonomie.bipeur.sans_reponse_n_s_appliquera", "SERVI {n}" } });
            AutonomyReportDto[] r = Lus("NORMAL", Point("i-1", "\"A\""));
            AutonomyInboxController ecran = Boite(r);
            ecran.OuvrirLeMessage(r[0], r[0].issues[0]);
            yield return null;
            Assert.AreEqual("SERVI 1", TexteDe("SansReponse"));
        }

        // ---- LQ-C : en vue Réponse, la RÈGLE de la marge, sous la bulle de réponse, quel que soit l'état de la marge
        private const string Regle = "Quand sa marge est épuisée, il attend qu’elle revienne.";

        private static List<TextMeshProUGUI> Regles(string attendu) =>
            Object.FindObjectsByType<TextMeshProUGUI>(FindObjectsInactive.Exclude, FindObjectsSortMode.None)
                .Where(t => t.gameObject.name == "RegleDeLaMarge" || t.text == attendu).ToList();

        [UnityTest]
        public IEnumerator R1_Reponse_MargePartoutPleine_DitLaRegle_SousLaBulleDeReponse()
        {
            AutonomyReportDto[] r = { Rapport("Tony Ferro", 2) };
            AutonomyInboxController ecran = Boite(r);
            ecran.RendrePourTest(r, "DEFERRED");
            ecran.PoserLaMargePourTest(Uuid, new[] { "PRODUCTION_OPS", "LOGISTICS_ROUTING", "DISTRIBUTION_DISPATCH", "LAUNDERING_FLOW", "SECURITY_RESPONSE", "BOOKKEEPING_AUDIT", "INCIDENT_RESPONSE" }
                .Select(c => new KeyValuePair<string, string>(c, "full")).ToList());
            yield return null;
            Assert.AreEqual("Reporte.", TexteDe("Outcome"), "ancrage : la vue Réponse, sa phrase de résultat intacte");
            Assert.AreEqual(AutonomyInboxController.Lcd(Regle), TexteDe("RegleDeLaMarge"));
            Transform regle = Regles(AutonomyInboxController.Lcd(Regle)).Single().transform;
            Transform bulle = regle.parent.Find("Reponse");
            Assert.IsNotNull(bulle, "la règle et la bulle de réponse partagent la même colonne");
            Assert.AreEqual(bulle.GetSiblingIndex() + 1, regle.GetSiblingIndex(), "la règle est juste SOUS la bulle de réponse");
        }

        [UnityTest]
        public IEnumerator R2_HorsDeLaReponse_ListeMessageOptions_LaRegleNeParaitPas()
        {
            AutonomyReportDto[] r = { Rapport("Tony Ferro", 2) };
            AutonomyInboxController ecran = Boite(r);
            yield return null;
            Assert.AreEqual("2 cycles", TexteDe("Age"), "ancrage : la liste est rendue");
            CollectionAssert.IsEmpty(Regles(AutonomyInboxController.Lcd(Regle)), "liste");
            ecran.OuvrirLeMessage(r[0], r[0].issues[0]);
            yield return null;
            Assert.AreEqual("1", TexteDe("Chiffre_A"), "ancrage : le message est ouvert");
            CollectionAssert.IsEmpty(Regles(AutonomyInboxController.Lcd(Regle)), "message");
            ecran.OuvrirLesOptions(r[0], r[0].issues[0]);
            yield return null;
            Assert.IsNotNull(GameObject.Find("Option_1"), "ancrage : les options sont rendues");
            CollectionAssert.IsEmpty(Regles(AutonomyInboxController.Lcd(Regle)), "options");
        }

        [UnityTest]
        public IEnumerator R3_LaRegle_LaValeurServie_SousLaCleExacte_L_Emporte()
        {
            I18nCatalog.ChargerPourTest("fr", new Dictionary<string, string> { { "autonomie.bipeur.quand_sa_marge_est_epuisee_il_attend_qu_elle_revienne", "REGLE SERVIE" } });
            AutonomyReportDto[] r = { Rapport("Tony Ferro", 2) };
            AutonomyInboxController ecran = Boite(r);
            ecran.RendrePourTest(r, "DEFERRED");
            yield return null;
            Assert.AreEqual("REGLE SERVIE", TexteDe("RegleDeLaMarge"));
        }
    }
}
