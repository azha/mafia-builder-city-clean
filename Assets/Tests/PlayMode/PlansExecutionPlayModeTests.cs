using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using MafiaCleanCity.I18n;
using MafiaCleanCity.Operational.Lieutenant;
using MafiaCleanCity.Tests;   // SeederSupport
using Object = UnityEngine.Object;

namespace MafiaCleanCity.Operational.Tests
{
    /// <summary>⑧ PLANS D'EXÉCUTION (TD-1330) — sans plan, le palier de décision ne monte jamais. Ce que ces gardes tiennent :
    ///   P1  la table d'armement d'« Engager un cycle », ligne à ligne, sur l'ÉTAT du bouton — dont le cycle ENJAMBÉ, qui doit rester armé
    ///       (clé sur `plan_status` seul, elle le désarmait et plus aucun geste ne débloquait le lieutenant)
    ///   P2  l'avertissement avant « Retirer » / « En faire la règle », et sa confirmation
    ///   P3  « Monter le palier » suit la BANDE ; le palier s'affiche sans entrer dans le corpus « pas de scalaire brut »
    ///   P4  les domaines des trois résolveurs ; les deux 409 dits par deux mots différents
    ///   P5  RÉEL : signer crée UN plan (l'effet relu, pas la requête partie), un second est refusé en mots, retirer l'interrompt
    /// P5 exige une pile qui sert `current_standing_order_id` (back c8dc0f01 ou plus récent). ÉCRITES SANS ÊTRE JOUÉES (22/12/2026).</summary>
    [Category("PlansExecution")]
    public class PlansExecutionPlayModeTests
    {
        private const long Echeance = 1440;
        private const string Ordre = "11111111-1111-4111-8111-111111111111";
        private GameObject hote;
        private static string lieutenantId;

        [TearDown]
        public void TearDown()
        {
            if (hote != null) Object.DestroyImmediate(hote);
            hote = null;
            I18nCatalog.Oublier();
        }

        private LieutenantScreenController Monter()
        {
            hote = new GameObject("LieutenantScreen");
            return hote.AddComponent<LieutenantScreenController>();
        }

        private static LieutenantBands Bandes(string fraicheur, bool promouvoir = false) => new LieutenantBands
        {
            name = "Lt. Test", archetype = "COOK", granted_role = "executor", mode = "delegated", op_state_band = "ACTIVE",
            rule_count_band = "NONE", tenure_bucket = "FRESH", drift_phase = "DIRECT_ALIGNED",
            standing_order = new StandingOrderBandDto { freshness = fraicheur, promotion_suggested = promouvoir },
        };

        private static ExecutionPlanProjection Plan(string statut, string slot = "PENDING", long echeance = Echeance) => new ExecutionPlanProjection
        {
            plan_id = "p", standing_order_id = Ordre, execution_window = 1, deviation_rule = "ABORT", plan_status = statut,
            slots = new[] { new ExecutionCycleSlotProjection { slot_id = "s", cycle_tick = echeance, slot_status = slot } },
        };

        private static ExecutionPlanTimelineProjection Timeline(string ordre, string bande, params ExecutionPlanProjection[] plans) =>
            new ExecutionPlanTimelineProjection
            { plans = plans, stability_bucket = bande, decision_horizon_tier = 1, cycles_ahead = 1, current_standing_order_id = ordre };

        // ═══ P1 — la table d'armement ═════════════════════════════════════════════════════════════════════════════════

        // Le même plan, à UNE minute près, passe de désarmé à armé : c'est l'horloge qui décide, pas `plan_status`.
        [TestCase("NONE", false, "ACTIVE", 1440.0, false, false, TestName = "P1_SansOrdre_Cache")]
        [TestCase("FRESH", true, null, 100.0, true, true, TestName = "P1_Ordre_SansPlan_Arme")]
        [TestCase("FRESH", true, "COMPLETED", 100.0, true, true, TestName = "P1_Ordre_PlanTermine_Arme")]
        [TestCase("FRESH", true, "ACTIVE", 1440.0, true, false, TestName = "P1_Ordre_CycleAVenir_Desarme")]
        [TestCase("FRESH", true, "ACTIVE", 1440.9, true, false, TestName = "P1_Ordre_MinuteEntamee_EncoreDesarme")]
        [TestCase("FRESH", true, "ACTIVE", 1441.0, true, true, TestName = "P1_Ordre_CycleEnjambe_Arme")]
        [TestCase("EXPIRED", true, null, 100.0, true, true, TestName = "P1_OrdreEchu_SansPlan_Arme")]
        [TestCase("EXPIRED", true, "ACTIVE", 1440.0, true, false, TestName = "P1_OrdreEchu_CycleAVenir_Desarme")]
        [TestCase("EXPIRED", true, "ACTIVE", 1441.0, true, true, TestName = "P1_OrdreEchu_CycleEnjambe_Arme")]
        [TestCase("FRESH", true, "ACTIVE", -1.0, true, true, TestName = "P1_HorlogeInconnue_DansLeDouteArme")]
        public void P1_Armement(string fraicheur, bool ordre, string statut, double minute, bool visible, bool arme)
        {
            var ctl = Monter();
            ctl.RendreBandesPourTest(Bandes(fraicheur));
            Assert.IsFalse(ctl.EngagerVisible, "timeline non lue : aucun geste de plan");
            ctl.RendreTimelinePourTest(
                Timeline(ordre ? Ordre : "", "LOW", statut == null ? new ExecutionPlanProjection[0] : new[] { Plan(statut) }),
                minute < 0 ? (double?)null : minute);
            Assert.AreEqual(visible, ctl.EngagerVisible, "« Engager un cycle » est offert ssi un ordre est en cours");
            Assert.AreEqual(!visible, ctl.DonnerOrdreVisible, "les deux gestes s'excluent");
            if (visible) Assert.AreEqual(arme, ctl.EngagerButton.interactable, "l'état du bouton suit le prédicat du back");
        }

        // ═══ P2 — prévenir avant d'interrompre ════════════════════════════════════════════════════════════════════════

        [Test]
        public void P2_RetirerSousUnCycleEngage_DemandeConfirmation_SousUnCycleEnjambe_Non()
        {
            var ctl = Monter();
            ctl.RendreBandesPourTest(Bandes("FRESH", promouvoir: true));
            ctl.RendreTimelinePourTest(Timeline(Ordre, "LOW", Plan("ACTIVE")), 100);
            Assert.IsTrue(ctl.AvertissementCycleVisible, "un cycle est à venir : l'écran prévient");
            Assert.IsFalse(ctl.ConfirmerInterruptionButton.gameObject.activeSelf, "rien à confirmer tant que rien n'est touché");
            foreach (string kind in new[] { "REVOKE", "PROMOTE_TO_DEFAULT" })
            {
                ctl.ToucherDecisionQuiTueLOrdre(kind);
                Assert.IsTrue(ctl.ConfirmerInterruptionButton.gameObject.activeSelf, $"{kind} : la confirmation paraît");
                Assert.IsNull(ctl.DerniereDecisionTouchee, $"{kind} : rien n'est envoyé avant la confirmation");
                ctl.ToucherDecisionQuiTueLOrdre(kind);
                Assert.IsFalse(ctl.ConfirmerInterruptionButton.gameObject.activeSelf, $"{kind} : un second toucher la referme");
            }

            ctl.ToucherDecisionQuiTueLOrdre("REVOKE");
            ctl.RendreTimelinePourTest(Timeline(Ordre, "LOW", Plan("ACTIVE")), Echeance + 1);
            Assert.IsFalse(ctl.AvertissementCycleVisible, "cycle enjambé : annoncer un cycle engagé serait faux");
            Assert.IsFalse(ctl.ConfirmerInterruptionButton.gameObject.activeSelf, "et la confirmation en attente tombe avec lui");

            ctl.RendreTimelinePourTest(Timeline(Ordre, "LOW", Plan("ACTIVE")), null);
            Assert.IsTrue(ctl.AvertissementCycleVisible, "horloge inconnue sous un plan actif : l'écran prévient");
            ctl.RendreTimelinePourTest(Timeline(Ordre, "LOW"), null);
            Assert.IsFalse(ctl.AvertissementCycleVisible, "aucun plan actif : rien à annoncer, même sans horloge");
        }

        // Revue ⊥ r1 : la confirmation touchée sur un lieutenant ne doit jamais retirer l'ordre d'un AUTRE.
        [Test]
        public void P2bis_LaConfirmationNeSuitPasUnAutreLieutenant()
        {
            var ctl = Monter();
            ctl.OpenLieutenant("lt-a");   // non authentifié : rien ne part
            ctl.RendreBandesPourTest(Bandes("FRESH"));
            ctl.RendreTimelinePourTest(Timeline(Ordre, "LOW", Plan("ACTIVE")), 100);
            ctl.ToucherDecisionQuiTueLOrdre("REVOKE");
            Assert.IsTrue(ctl.ConfirmerInterruptionButton.gameObject.activeSelf, "contrôle : la confirmation est ouverte sur lt-a");
            ctl.OpenLieutenant("lt-b");
            ctl.RendreTimelinePourTest(Timeline(Ordre, "LOW", Plan("ACTIVE")), 100);
            Assert.IsTrue(ctl.AvertissementCycleVisible, "contrôle : lt-b a aussi un cycle engagé");
            Assert.IsFalse(ctl.ConfirmerInterruptionButton.gameObject.activeSelf, "rien n'a été touché sur lt-b : rien à confirmer");
        }

        // ═══ P3 — le palier et la pile ════════════════════════════════════════════════════════════════════════════════

        [Test]
        public void P3_LePalierSuitLaBande_LaPileDessineTousLesPlansServis()
        {
            var ctl = Monter();
            ctl.RendreBandesPourTest(Bandes("FRESH"));
            foreach (string bande in new[] { "LOW", "BUILDING", "READY_TO_ADVANCE" })
            {
                ExecutionPlanTimelineProjection t = Timeline(Ordre, bande, Plan("ABORTED", "ABORTED"), Plan("COMPLETED", "EXECUTED_ON_PLAN"), Plan("ACTIVE"));
                ctl.RendreTimelinePourTest(t, 100);
                Assert.AreEqual(bande == "READY_TO_ADVANCE", ctl.MonterPalierButton.interactable, $"{bande} : armé sur READY_TO_ADVANCE seul");
                Assert.IsTrue(ctl.RenderedTexts.Contains(LieutenantScreenController.StabilityBucketLabel(bande)), $"{bande} : la bande est dite en mots");
                Assert.AreEqual(t.plans.Length, ctl.LignesDePlanDessinees, "une ligne par plan servi, sans doublon au re-rendu");
            }
            Assert.IsFalse(ctl.RenderedTexts.Any(x => x.Any(char.IsDigit)), "aucun chiffre dans le corpus : " + string.Join(" · ", ctl.RenderedTexts));
            string[] affiches = ctl.GetComponentsInChildren<Transform>(true).Concat(Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                .Where(x => x.name == "Row_palier_de_decision").Select(x => x.Find("Value").GetComponent<TMPro.TextMeshProUGUI>().text).ToArray();
            CollectionAssert.Contains(affiches, "1", "le palier servi est AFFICHÉ, même hors du corpus");
        }

        // ═══ P4 — les mots ════════════════════════════════════════════════════════════════════════════════════════════

        [Test]
        public void P4_DomainesCouverts_EtLesDeux409SeDistinguent()
        {
            CityMap.Tests.ReplisPlayModeTests.Couvre("StabilityBucketLabel", new[] { "LOW", "BUILDING", "READY_TO_ADVANCE" },
                LieutenantScreenController.StabilityBucketLabel, "Inconnu");                                             // stability-bucket.ts:27
            CityMap.Tests.ReplisPlayModeTests.Couvre("PlanStatusLabel", new[] { "ACTIVE", "ESCALATED", "ABORTED", "COMPLETED", "ADAPTED" },
                LieutenantScreenController.PlanStatusLabel, "Inconnu");                                                  // 0141_vertical_horizon.sql:131-136
            CityMap.Tests.ReplisPlayModeTests.Couvre("SlotStatusLabel", new[] { "PENDING", "EXECUTED_ON_PLAN", "DEVIATED", "ADAPTED", "ABORTED", "SKIPPED" },
                LieutenantScreenController.SlotStatusLabel, "Inconnu");                                                  // 0141_vertical_horizon.sql:196-203

            string[] mots =
            {
                LieutenantScreenController.MotDuRefusDePlan(409, "FRESH"), LieutenantScreenController.MotDuRefusDePlan(409, "EXPIRED"),
                LieutenantScreenController.MotDuRefusDePlan(409, "NONE"), LieutenantScreenController.MotDuRefusDePlan(500, "FRESH"),
            };
            Assert.AreEqual(4, mots.Distinct().Count(), "quatre causes, quatre mots : " + string.Join(" · ", mots));
            Assert.AreEqual("Renouveler l’ordre pour engager un cycle", mots[1], "ordre échu : le mot dit le geste qui débloque");
        }

        // ═══ P5 — CORPS RÉEL ══════════════════════════════════════════════════════════════════════════════════════════

        [UnityTest]
        public IEnumerator P5_Reel_SignerEngageUnCycle_LeSecondEstRefuse_RetirerLInterrompt()
        {
            if (lieutenantId == null)
            {
                string json = SeederSupport.RunSeeder("Tools/seed_operational_demo.mjs", "=== OPERATIONAL DEMO SEEDED ===");
                lieutenantId = SeederSupport.ExtractString(json, "exception_lieutenant_id");
            }
            Assert.IsTrue(SeederSupport.IsUuid(lieutenantId), $"lieutenant semé (lu : '{lieutenantId}')");

            var ctl = Monter();
            yield return ctl.SignIn();
            Assert.IsTrue(ctl.IsAuthenticated, ctl.AuthError);
            ctl.OpenLieutenant(lieutenantId);
            float fin = Time.realtimeSinceStartup + 15f;
            while (ctl.TimelineCourante == null && Time.realtimeSinceStartup < fin) yield return null;
            Assert.IsNotNull(ctl.CurrentBands, "les bandes du lieutenant semé n'ont pas chargé");
            Assert.IsNotNull(ctl.TimelineCourante, "la timeline des plans n'a pas chargé");
            Assert.AreEqual("NONE", ctl.CurrentBands.standing_order.freshness, "précondition : le lieutenant semé n'a pas d'ordre");
            int avant = ctl.TimelineCourante.plans.Length;

            // Cible inerte : sans ordre, le geste n'envoie RIEN.
            yield return ctl.EngagerUnCycle();
            Assert.IsNull(ctl.ClientDesPlans.DerniereRequetePlan, "sans ordre, aucun plan ne part");

            ctl.OuvrirModeOrdre();
            yield return ctl.SignerOrdre();
            Assert.IsNull(ctl.DerniereClasseDeRefus, $"l'ordre a été refusé : {ctl.LastOutcome}");
            Assert.IsNull(ctl.DernierRefusDePlan, "le plan a été refusé");
            string ordreId = ctl.TimelineCourante.current_standing_order_id;
            Assert.IsTrue(SeederSupport.IsUuid(ordreId), $"l'ordre courant est SERVI (lu : '{ordreId}') — sinon la pile est antérieure à c8dc0f01");
            StringAssert.EndsWith(JsonUtility.ToJson(new ExecutionPlanCreateRequest { standing_order_id = ordreId, execution_window = 1, deviation_rule = "ABORT" }),
                ctl.ClientDesPlans.DerniereRequetePlan, "le corps engage CET ordre, un cycle, ABORT");
            Assert.AreEqual(avant + 1, ctl.TimelineCourante.plans.Length, "la timeline RELUE porte un plan de plus");
            ExecutionPlanProjection plan = ctl.TimelineCourante.plans.Last();
            Assert.AreEqual("ACTIVE", plan.plan_status);
            Assert.AreEqual(1, plan.execution_window);
            Assert.AreEqual("ABORT", plan.deviation_rule);
            Assert.AreEqual(1, plan.slots.Length);
            Assert.AreEqual(ctl.TimelineCourante.plans.Length, ctl.LignesDePlanDessinees, "autant de lignes que de plans servis");
            Assert.IsTrue(ctl.RenderedTexts.Contains(LieutenantScreenController.StabilityBucketLabel(ctl.TimelineCourante.stability_bucket)));
            Assert.IsTrue(ctl.EngagerVisible);
            Assert.IsFalse(ctl.EngagerButton.interactable, "un cycle est à venir, l'horloge est lue : désarmé");

            // Forcé, le back refuse (409, clé générique) et l'écran dit SON mot ; aucun plan de plus.
            yield return ctl.EngagerUnCycle();
            Assert.AreEqual(LieutenantScreenController.MotDuRefusDePlan(409, "FRESH"), ctl.DernierRefusDePlan);
            Assert.AreEqual(avant + 1, ctl.TimelineCourante.plans.Length);

            // Monter le palier sans régularité : 422, la phrase SERVIE est rendue.
            Assert.IsFalse(ctl.MonterPalierButton.interactable, "pas encore régulier : éteint");
            yield return ctl.MonterLePalier();
            Assert.IsNotNull(ctl.DernierRefusDePlan, "le refus est dit, jamais avalé");
            Assert.AreEqual(1, ctl.TimelineCourante.decision_horizon_tier, "le palier n'a pas bougé");

            yield return ctl.DecideOrdre("REVOKE");
            Assert.IsNull(ctl.DerniereClasseDeRefus, $"REVOKE refusé : {ctl.LastOutcome}");
            Assert.AreEqual("ABORTED", ctl.TimelineCourante.plans.Last().plan_status, "retirer l'ordre interrompt le cycle tout de suite");
            Assert.IsFalse(ctl.EngagerVisible, "plus d'ordre : « Donner un ordre » reprend la place");
            Assert.IsTrue(ctl.DonnerOrdreVisible);
        }
    }
}
