using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace MafiaCleanCity.Shell.Tests
{
    /// <summary>Lot O21 — « la décision du jour fait ce que son bouton dit » (design 2026-12-23 `decision-deux-gestes`, falsifiables D-1, D-2, D-5 à D-9 ; D-3 et D-4 sont dans
    /// `NavigationApresGestePlayModeTests`, sous le vrai shell). Ces D-n sont ceux d'O21, pas ceux du tutoriel. HORS RÉSEAU : `HlCardClient.ReponsePourTest`
    /// ne remplace que le transport ; les textes servis sont recopiés du back (`string_table.ts` @6bcd38c6).</summary>
    [Category("DecisionCarte")]
    public class DecisionDeuxGestesPlayModeTests
    {
        private float hautAvant, basAvant;
        private readonly List<Object> aDetruire = new List<Object>();
        private RenderTexture rt;

        private static readonly (string type, string agir, string laisser)[] Types =
        {
            ("DAMAGED_BUILDING_REPAIR", "hl.option.damaged_building.repair_via_queue", "hl.option.damaged_building.leave_damaged"),
            ("SEVERED_ROUTE_REBUILD", "hl.option.severed_route.reroute_now", "hl.option.severed_route.leave_severed"),
            ("ESCALATION_BACKLOG_REVIEW", "hl.option.escalation_backlog.review_now", "hl.option.escalation_backlog.leave_pending"),
            ("AUTONOMY_REPORTS_PENDING", "hl.option.autonomy_reports.review_now", "hl.option.autonomy_reports.leave_pending"),
            ("LEGAL_CASE_DECISION", "hl.option.legal_case.accept_plea_deal", "hl.option.legal_case.let_ride"),
            ("BACKPRESSURE_CRITICAL_TRACE", "hl.option.backpressure_critical_trace.trace_now", "hl.option.backpressure_critical_trace.leave_pending"),
            ("MYCELIAL_STRESSED_LEG", "hl.option.mycelial_stressed_leg.maintain_now", "hl.option.mycelial_stressed_leg.leave_stressed"),
            ("CUE_CASCADE_FALLOUT", "hl.option.cue_cascade_fallout.review_now", "hl.option.cue_cascade_fallout.leave_pending"),
        };

        [SetUp]
        public void SetUp()
        {
            hautAvant = ShellChrome.TopInsetPx; basAvant = ShellChrome.BottomInsetPx;
            ShellChrome.PublierInsets(200f, 300f);
            MafiaCleanCity.I18n.I18nCatalog.Oublier();
        }

        [TearDown]
        public void TearDown()
        {
            ShellChrome.PublierInsets(hautAvant, basAvant);
            MafiaCleanCity.I18n.I18nCatalog.Oublier();
            Liberer();
        }

        private void Liberer()
        {
            foreach (Object o in aDetruire) if (o != null) Object.DestroyImmediate(o);
            aDetruire.Clear();
            if (rt != null) { rt.Release(); Object.DestroyImmediate(rt); rt = null; }
        }

        // ── bancs ────────────────────────────────────────────────────────────────────────────────────────

        /// <summary>⑤ seul sous un canvas de 1280 unités de large, aux dimensions `w`×`h` ; le client ne peut joindre aucun back (port fermé).</summary>
        private DecisionDetailScreenController Monter(HlCardDto carte, bool plafond = false, int w = 1080, int h = 1920)
        {
            rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32);
            var camGo = new GameObject("o21_cam"); aDetruire.Add(camGo);
            Camera cam = camGo.AddComponent<Camera>(); cam.targetTexture = rt; cam.orthographic = true; cam.enabled = false;
            var canGo = new GameObject("o21_canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster)); aDetruire.Insert(0, canGo);
            Canvas c = canGo.GetComponent<Canvas>(); c.renderMode = RenderMode.ScreenSpaceCamera; c.worldCamera = cam;
            CanvasScaler sc = canGo.GetComponent<CanvasScaler>(); sc.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize; sc.scaleFactor = w / 1280f;
            var go = new GameObject("EcranDecision", typeof(RectTransform));
            go.transform.SetParent(canGo.transform, false);
            RectTransform r = (RectTransform)go.transform;
            r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = Vector2.zero; r.offsetMax = Vector2.zero;
            var e = go.AddComponent<DecisionDetailScreenController>();
            e.ClientPourTest.BaseUrl = "http://127.0.0.1:9";   // port FERMÉ
            e.Afficher(carte, new StructuralBudgetDto { used = plafond ? 1 : 0, cap_reached = plafond });
            return e;
        }

        private HighestLeverageCardController MonterLaTete(HlCardDto carte)
        {
            var go = new GameObject("HlCard", typeof(RectTransform)); aDetruire.Add(go);
            var t = go.AddComponent<HighestLeverageCardController>();
            t.SetPayload(null, carte, new StructuralBudgetDto { used = 0, cap_reached = false });
            return t;
        }

        private static IEnumerator Stabiliser()
        {
            for (int i = 0; i < 4; i++) { yield return null; Canvas.ForceUpdateCanvases(); }
        }

        private static DecisionOptionDto Option(string label) => new DecisionOptionDto { label = label, projected_consequence = label + ".projected_consequence" };

        private static HlCardDto Carte(string type, params DecisionOptionDto[] options) => new HlCardDto
        {
            card_id = "c-o21", decision_type_key = type, impact_bucket = "major", urgency_bucket = "pressing", structural = false, target_count = 3, options = options,
        };

        private static HlCardDto Servie(string type)
        {
            var t = Types.Single(x => x.type == type);
            return Carte(type, Option(t.agir), Option(t.laisser));
        }

        private static Transform Noeud(DecisionDetailScreenController e, string nom)
        {
            Transform t = e.transform.Find("Fenetre/Defile/Pile/" + nom);
            Assert.IsNotNull(t, "absent de ⑤ : " + nom);
            return t;
        }

        private static string Lu(DecisionDetailScreenController e, string chemin) => Noeud(e, chemin).GetComponent<TextMeshProUGUI>().text;

        /// <summary>Les libellés des gestes MONTRÉS par ⑤, plaque puis ligne d'or.</summary>
        private static List<string> LibellesDeCinq(DecisionDetailScreenController e)
        {
            var l = new List<string>();
            if (Noeud(e, "Tampon").gameObject.activeSelf) l.Add(Lu(e, "Tampon/Lib"));
            if (Noeud(e, "Laisser").gameObject.activeSelf) l.Add(Lu(e, "Laisser/Libelle"));
            return l;
        }

        private static List<string> LibellesDeQuatre(HighestLeverageCardController t) =>
            t.EstCarteDesRapports ? new List<string> { t.LibelleLire } : t.LibellesDesBoutons.ToList();

        /// <summary>Appui long, réponse servie par `ReponsePourTest` (500 sans clé : l'écran reste « avant »), et le corps posté.</summary>
        private static IEnumerator Poster(DecisionDetailScreenController e, LongPressButton bouton, Action<string> corps)
        {
            e.ClientPourTest.ReponsePourTest = _ => (500, "{}");
            int avant = e.CommitCount;
            bouton.SimulateCompletedLongPress();
            yield return Stabiliser();
            Assert.AreEqual(avant + 1, e.CommitCount, "anti-vacuité : l'appui long a envoyé un commit");
            corps(e.ClientPourTest.DernierCorpsPourTest);
        }

        // ═══ D-1 — l'option du geste est postée ══════════════════════════════════════════════════════════

        [UnityTest]
        public IEnumerator O21_D1_LaPlaquePosteZero_LaLigneDOrPosteUn()
        {
            MafiaCleanCity.I18n.I18nCatalog.ChargerPourTest("fr", BundleFr());
            DecisionDetailScreenController e = Monter(Servie("SEVERED_ROUTE_REBUILD"));
            yield return Stabiliser();
            string corps = null;
            yield return Poster(e, e.BoutonLire, c => corps = c);
            Assert.AreEqual("{\"chosen_option\":0}", corps, "la plaque de laiton agit");
            yield return Poster(e, e.BoutonLaisser, c => corps = c);
            Assert.AreEqual("{\"chosen_option\":1}", corps, "la ligne d'or laisse");
        }

        // ═══ D-2 — ④ et ⑤ offrent les mêmes gestes ═══════════════════════════════════════════════════════

        [UnityTest]
        public IEnumerator O21_D2_LesHuitCartes_MemesLibellesMemeOrdre_QuatreEtCinq()
        {
            MafiaCleanCity.I18n.I18nCatalog.ChargerPourTest("fr", BundleFr());
            foreach (var t in Types)
            {
                HlCardDto carte = Servie(t.type);
                DecisionDetailScreenController e = Monter(carte);
                HighestLeverageCardController tete = MonterLaTete(carte);
                yield return Stabiliser();
                List<string> cinq = LibellesDeCinq(e), quatre = LibellesDeQuatre(tete);
                Assert.AreEqual(t.type == "AUTONOMY_REPORTS_PENDING" ? 1 : 2, cinq.Count, t.type + " : compte de gestes de ⑤");
                CollectionAssert.AreEqual(quatre, cinq, t.type + " : ⑤ et ④ divergent");
                Assert.IsTrue(cinq.All(x => !string.IsNullOrWhiteSpace(x) && x != "—" && !x.StartsWith("hl.")), t.type + " : libellé vide ou non traduit : " + string.Join(" · ", cinq));
                Liberer();
            }
        }

        [UnityTest]
        public IEnumerator O21_D2_Controle_InverserLesOptionsServies_InverseLesDeuxEcrans()
        {
            MafiaCleanCity.I18n.I18nCatalog.ChargerPourTest("fr", BundleFr());
            HlCardDto carte = Servie("DAMAGED_BUILDING_REPAIR");
            HlCardDto inversee = Carte(carte.decision_type_key, carte.options[1], carte.options[0]);
            DecisionDetailScreenController e = Monter(carte);
            HighestLeverageCardController tete = MonterLaTete(carte);
            yield return Stabiliser();
            List<string> avant = LibellesDeCinq(e);
            Assert.AreNotEqual(avant[0], avant[1], "prémisse : deux libellés distincts");
            e.Afficher(inversee, null);
            tete.SetPayload(null, inversee, null);
            yield return Stabiliser();
            avant.Reverse();
            CollectionAssert.AreEqual(avant, LibellesDeCinq(e), "⑤ suit l'ordre servi");
            CollectionAssert.AreEqual(avant, LibellesDeQuatre(tete), "④ suit l'ordre servi");
        }

        // ═══ D-5 — sans deux options, « Prendre acte » ═══════════════════════════════════════════════════

        [UnityTest]
        public IEnumerator O21_D5_SansDeuxOptions_UnSeulGeste_PrendreActe_OptionUn()
        {
            var cas = new[]
            {
                ("options absentes", (DecisionOptionDto[])null),
                ("une seule", new[] { Option("hl.option.legal_case.accept_plea_deal") }),
                ("deux dont une nulle", new DecisionOptionDto[] { Option("hl.option.legal_case.accept_plea_deal"), null }),
            };
            foreach (var (nom, options) in cas)
            {
                HlCardDto carte = Carte("LEGAL_CASE_DECISION");
                carte.options = options;
                DecisionDetailScreenController e = Monter(carte);
                yield return Stabiliser();
                CollectionAssert.AreEqual(new[] { "Prendre acte" }, LibellesDeCinq(e), nom);
                string corps = null;
                yield return Poster(e, e.BoutonLire, c => corps = c);
                Assert.AreEqual("{\"chosen_option\":1}", corps, nom);
                Liberer();
            }
        }

        [Test]
        public void O21_SansCarte_LeJetonResteDit()
        {
            DecisionDetailScreenController e = Monter(null);
            Assert.IsEmpty(LibellesDeCinq(e), "aucun geste sans carte");
            Assert.AreEqual("libre", e.JetonEtatRendu);
            Assert.AreEqual("votre grande décision du jour", e.JetonSousRendu);
        }

        // ═══ D-6 — le plafond de structure ═══════════════════════════════════════════════════════════════

        [UnityTest]
        public IEnumerator O21_D6_StructurelleSousPlafond_AucunGeste_LaNoteLeDit()
        {
            MafiaCleanCity.I18n.I18nCatalog.ChargerPourTest("fr", BundleFr());
            HlCardDto carte = Servie("LEGAL_CASE_DECISION");
            carte.structural = true;
            DecisionDetailScreenController e = Monter(carte, plafond: true);
            yield return Stabiliser();
            Assert.IsEmpty(LibellesDeCinq(e), "aucun geste montré");
            e.BoutonLire.SimulateCompletedLongPress();
            e.BoutonLaisser.SimulateCompletedLongPress();
            yield return Stabiliser();
            Assert.AreEqual(0, e.CommitCount, "aucun geste actif : rien ne part");
            Assert.IsTrue(Noeud(e, "NoteZinc").gameObject.activeSelf, "la note est montrée");
            Assert.AreEqual(BundleFr()["accueil.carte.limite_de_structure_atteinte"], Lu(e, "NoteZinc"));

            // CONTRÔLE : la même carte tactique, sous le même plafond, garde ses deux gestes
            carte.structural = false;
            e.Afficher(carte, new StructuralBudgetDto { used = 1, cap_reached = true });
            yield return Stabiliser();
            Assert.AreEqual(2, LibellesDeCinq(e).Count);
        }

        // ═══ D-7 — un envoi à la fois ════════════════════════════════════════════════════════════════════

        [UnityTest]
        public IEnumerator O21_D7_DeuxCommitDansLaMemeImage_UnSeulEnvoi_PuisLeVerrouEstRendu()
        {
            DecisionDetailScreenController e = Monter(Servie("DAMAGED_BUILDING_REPAIR"));
            yield return Stabiliser();
            e.StartCoroutine(e.Commit(HlCardClient.OptionAgir));
            e.StartCoroutine(e.Commit(HlCardClient.OptionLaisser));
            Assert.AreEqual(1, e.CommitCount, "le second appel de la même image ne part pas");
            float fin = Time.realtimeSinceStartup + 15f;
            while (e.DerniereErreur == null && Time.realtimeSinceStartup < fin) yield return null;
            Assert.IsNotNull(e.DerniereErreur, "prémisse : le port fermé a échoué");
            // CONTRÔLE : après l'échec, un nouvel appel compte. L'erreur est posée par la coroutine fille ; la mère rend le verrou quelques images plus tard au plus.
            for (int i = 0; i < 10 && e.CommitCount < 2; i++) { yield return null; e.StartCoroutine(e.Commit(HlCardClient.OptionAgir)); }
            Assert.AreEqual(2, e.CommitCount);
        }

        // ═══ D-8 — l'appui court ═════════════════════════════════════════════════════════════════════════

        [UnityTest]
        public IEnumerator O21_D8_AppuiCourt_AucuneRequete_LaNoteDitAppuiLong_JamaisSurUnRefus()
        {
            MafiaCleanCity.I18n.I18nCatalog.ChargerPourTest("fr", BundleFr());
            DecisionDetailScreenController e = Monter(Servie("DAMAGED_BUILDING_REPAIR"));
            yield return Stabiliser();
            Assert.IsFalse(Noeud(e, "NoteZinc").gameObject.activeSelf, "prémisse : tactique, note masquée");
            int envois = 0;
            e.ClientPourTest.ReponsePourTest = _ => { envois++; return (500, "{}"); };
            foreach (LongPressButton b in new[] { e.BoutonLire, e.BoutonLaisser })
            {
                b.SimulateShortTap();
                yield return Stabiliser();
                Assert.AreEqual(0, envois, "un appui court n'envoie rien");
                Assert.IsTrue(Noeud(e, "NoteZinc").gameObject.activeSelf);
                Assert.AreEqual("appui long", Lu(e, "NoteZinc"));
            }

            string corps = null;
            yield return Poster(e, e.BoutonLire, c => corps = c);
            Assert.IsNotEmpty(e.RefusRendu, "prémisse : un refus sans clé servie");
            Assert.AreEqual(e.RefusRendu, Lu(e, "NoteZinc"), "prémisse : la note le porte");
            e.BoutonLire.SimulateShortTap();
            yield return Stabiliser();
            Assert.AreEqual(e.RefusRendu, Lu(e, "NoteZinc"), "la phrase du refus reste");
        }

        // ═══ D-9 — les deux gestes tiennent sans défiler ═════════════════════════════════════════════════

        private static Rect Monde(Transform t)
        {
            var c = new Vector3[4]; ((RectTransform)t).GetWorldCorners(c);
            return new Rect(c[0].x, c[0].y, c[2].x - c[0].x, c[2].y - c[0].y);
        }

        [UnityTest]
        public IEnumerator O21_D9_LesSeptCartesADeuxGestes_TiennentSansDefiler_RienNEstEcrase()
        {
            var cas = Types.Where(t => t.type != "AUTONOMY_REPORTS_PENDING").ToList();
            Assert.AreEqual(7, cas.Count, "anti-vacuité");
            var ecarts = new List<string>();
            foreach (var (langue, bundle) in new[] { ("fr", BundleFr()), ("en", BundleEn()) })
            {
                MafiaCleanCity.I18n.I18nCatalog.Oublier();
                MafiaCleanCity.I18n.I18nCatalog.ChargerPourTest(langue, bundle);
                foreach (int h in new[] { 1920, 2400 })
                    foreach (var t in cas)
                    {
                        DecisionDetailScreenController e = Monter(Servie(t.type), h: h);
                        yield return Stabiliser();
                        string ou = $"{t.type} {langue} 1080×{h} : ";
                        Assert.AreEqual(2, LibellesDeCinq(e).Count, ou + "prémisse : deux gestes");
                        Assert.IsNotEmpty(Lu(e, "Tampon/Sous"), ou + "prémisse : conséquence servie");
                        if (e.LaPile.Deborde) ecarts.Add(ou + $"déborde ({e.LaPile.HauteurPreferee:0} > {e.LaPile.HauteurDeLaFenetre:0})");
                        foreach (TextMeshProUGUI tx in e.transform.Find("Fenetre/Defile/Pile").GetComponentsInChildren<TextMeshProUGUI>(false))
                        {
                            tx.ForceMeshUpdate();
                            if (tx.preferredHeight > tx.rectTransform.rect.height + 1f) ecarts.Add(ou + $"« {tx.text} » écrasé");
                        }
                        Rect laisser = Monde(Noeud(e, "Laisser")), table = Monde(Noeud(e, "TableDeJeu")), tampon = Monde(Noeud(e, "Tampon"));
                        if (laisser.yMax > table.yMin + 0.5f) ecarts.Add(ou + "« laisser » recouvre la table");
                        if (tampon.yMax > laisser.yMin + 0.5f) ecarts.Add(ou + "la plaque recouvre « laisser »");
                        Liberer();
                    }
            }
            Assert.IsEmpty(ecarts, string.Join(" ‖ ", ecarts));
        }

        [UnityTest]
        public IEnumerator O21_D9_Controle_UneConsequenceDeDixLignes_Deborde()
        {
            MafiaCleanCity.I18n.I18nCatalog.ChargerPourTest("fr", BundleFr());
            DecisionDetailScreenController e = Monter(Servie("DAMAGED_BUILDING_REPAIR"));
            yield return Stabiliser();
            Noeud(e, "Tampon/Sous").GetComponent<TextMeshProUGUI>().text = string.Join("\n", Enumerable.Repeat("ligne", 10));
            yield return Stabiliser();
            Assert.IsTrue(e.LaPile.Deborde, "le mesureur voit un contenu qui ne tient pas");
        }

        // ── textes servis, recopiés de `string_table.ts` @6bcd38c6 ───────────────────────────────────────

        private static Dictionary<string, string> BundleEn() => new Dictionary<string, string>
        {
            { "decision.type.DAMAGED_BUILDING_REPAIR", "{n, plural, one {A building needs repair} other {Buildings need repair}}" },
            { "hl.option.damaged_building.repair_via_queue", "Queue for repair" },
            { "hl.option.damaged_building.repair_via_queue.projected_consequence", "Each repair is paid for on the spot, as long as the money holds out; once the work is done, business picks up again." },
            { "hl.option.damaged_building.leave_damaged", "Leave as is" },
            { "hl.option.damaged_building.leave_damaged.projected_consequence", "Nothing is paid, but what’s damaged stays shut down, and the lost earnings keep adding up." },
            { "decision.type.SEVERED_ROUTE_REBUILD", "{n, plural, one {A route is cut} other {Routes are cut}}" },
            { "hl.option.severed_route.reroute_now", "Reroute now" },
            { "hl.option.severed_route.reroute_now.projected_consequence", "A detour is laid out for each route and paid for on the spot, as long as the money holds out; the way reopens once the work is done." },
            { "hl.option.severed_route.leave_severed", "Leave the route cut" },
            { "hl.option.severed_route.leave_severed.projected_consequence", "Nothing is paid, but what’s cut stays cut: nothing gets through." },
            { "decision.type.ESCALATION_BACKLOG_REVIEW", "Escalations are waiting" },
            { "hl.option.escalation_backlog.review_now", "Go and read them" },
            { "hl.option.escalation_backlog.review_now.projected_consequence", "You go and read the escalations. What’s been escalated stays escalated: nothing in them will change." },
            { "hl.option.escalation_backlog.leave_pending", "Leave pending" },
            { "hl.option.escalation_backlog.leave_pending.projected_consequence", "The escalations stay as they are; as long as they keep piling up, the card will keep coming back." },
            { "decision.type.AUTONOMY_REPORTS_PENDING", "Reports are waiting to be read" },
            { "hl.option.autonomy_reports.review_now", "Read now" },
            { "hl.option.autonomy_reports.review_now.projected_consequence", "You open the reports: each point waits for your call, and nothing is decided for you." },
            { "hl.option.autonomy_reports.leave_pending", "Leave pending" },
            { "hl.option.autonomy_reports.leave_pending.projected_consequence", "The reports stay unread; they’ll still be waiting tomorrow." },
            { "decision.type.LEGAL_CASE_DECISION", "A case before the judge" },
            { "hl.option.legal_case.accept_plea_deal", "Take the deal" },
            { "hl.option.legal_case.accept_plea_deal.projected_consequence", "The case closes right away, on negotiated terms: no verdict to wait for, or to dread." },
            { "hl.option.legal_case.let_ride", "Let it go to trial" },
            { "hl.option.legal_case.let_ride.projected_consequence", "The case runs its course to a verdict: it may go your way, or it may go badly." },
            { "decision.type.BACKPRESSURE_CRITICAL_TRACE", "A critical bottleneck" },
            { "hl.option.backpressure_critical_trace.trace_now", "Trace it back" },
            { "hl.option.backpressure_critical_trace.trace_now.projected_consequence", "You go and see where the bottleneck starts: nothing is touched, nothing is paid." },
            { "hl.option.backpressure_critical_trace.leave_pending", "Leave pending" },
            { "hl.option.backpressure_critical_trace.leave_pending.projected_consequence", "The bottleneck stays where it is, and slows everything that passes through." },
            { "decision.type.MYCELIAL_STRESSED_LEG", "{n, plural, one {A link under strain} other {Links under strain}}" },
            { "hl.option.mycelial_stressed_leg.maintain_now", "Service it now" },
            { "hl.option.mycelial_stressed_leg.maintain_now.projected_consequence", "A quick, inexpensive service, paid for on the spot for each link, as long as the money holds out: the strain eases without halting deliveries." },
            { "hl.option.mycelial_stressed_leg.leave_stressed", "Leave it strained" },
            { "hl.option.mycelial_stressed_leg.leave_stressed.projected_consequence", "Nothing is paid, but every run adds to the wear: the break draws closer." },
            { "decision.type.CUE_CASCADE_FALLOUT", "A cascade of signals" },
            { "hl.option.cue_cascade_fallout.review_now", "Review now" },
            { "hl.option.cue_cascade_fallout.review_now.projected_consequence", "You open the queue: what the cascade left behind is waiting for you, and nothing is settled on your behalf." },
            { "hl.option.cue_cascade_fallout.leave_pending", "Leave pending" },
            { "hl.option.cue_cascade_fallout.leave_pending.projected_consequence", "What the cascade left behind stays in the queue, and adds to your load." },
            { "accueil.jeton.libre", "free" },
            { "accueil.jeton.pris", "taken" },
            { "accueil.jeton.votre_grande_decision_du_jour", "today’s structural decision" },
            { "revue.bloc.appui_long", "long press" },
            { "accueil.carte.lire_maintenant", "Read now" },
            { "accueil.carte.prendre_acte", "Noted" },
            { "accueil.carte.limite_de_structure_atteinte", "Structural decision already made" },
        };

        private static Dictionary<string, string> BundleFr() => new Dictionary<string, string>
        {
            { "decision.type.DAMAGED_BUILDING_REPAIR", "{n, plural, one {Un local à remettre en état} other {Des locaux à remettre en état}}" },
            { "hl.option.damaged_building.repair_via_queue", "Mettre en réparation" },
            { "hl.option.damaged_building.repair_via_queue.projected_consequence", "Chaque réparation se paie tout de suite, tant que l’argent suit ; les travaux finis, l’activité reprend." },
            { "hl.option.damaged_building.leave_damaged", "Laisser en l’état" },
            { "hl.option.damaged_building.leave_damaged.projected_consequence", "Rien n’est payé, mais ce qui est endommagé reste à l’arrêt, et le manque à gagner court." },
            { "decision.type.SEVERED_ROUTE_REBUILD", "{n, plural, one {Une route coupée} other {Des routes coupées}}" },
            { "hl.option.severed_route.reroute_now", "Détourner maintenant" },
            { "hl.option.severed_route.reroute_now.projected_consequence", "Un détour est tracé pour chaque route et payé tout de suite, tant que l’argent suit ; le passage rouvre une fois les travaux finis." },
            { "hl.option.severed_route.leave_severed", "Laisser la route coupée" },
            { "hl.option.severed_route.leave_severed.projected_consequence", "Rien n’est payé, mais ce qui est coupé le reste : plus rien n’y passe." },
            { "decision.type.ESCALATION_BACKLOG_REVIEW", "Des remontées en attente" },
            { "hl.option.escalation_backlog.review_now", "Aller les lire" },
            { "hl.option.escalation_backlog.review_now.projected_consequence", "Vous allez lire les remontées. Ce qui est remonté ne redescend pas : rien n’y sera changé." },
            { "hl.option.escalation_backlog.leave_pending", "Laisser en attente" },
            { "hl.option.escalation_backlog.leave_pending.projected_consequence", "Les remontées restent telles quelles ; tant qu’elles s’accumulent, la carte reviendra." },
            { "decision.type.AUTONOMY_REPORTS_PENDING", "Des rapports à lire" },
            { "hl.option.autonomy_reports.review_now", "Lire maintenant" },
            { "hl.option.autonomy_reports.review_now.projected_consequence", "Vous ouvrez les rapports : chaque point attend votre choix, rien n’est tranché à votre place." },
            { "hl.option.autonomy_reports.leave_pending", "Laisser en attente" },
            { "hl.option.autonomy_reports.leave_pending.projected_consequence", "Les rapports restent à lire ; ils vous attendront demain." },
            { "decision.type.LEGAL_CASE_DECISION", "Une affaire chez le juge" },
            { "hl.option.legal_case.accept_plea_deal", "Accepter l’arrangement" },
            { "hl.option.legal_case.accept_plea_deal.projected_consequence", "L’affaire se referme tout de suite, à des conditions négociées : plus de verdict à attendre, ni à redouter." },
            { "hl.option.legal_case.let_ride", "Laisser aller au procès" },
            { "hl.option.legal_case.let_ride.projected_consequence", "L’affaire suit son cours jusqu’au verdict : il peut vous être favorable, ou tourner mal." },
            { "decision.type.BACKPRESSURE_CRITICAL_TRACE", "Un engorgement critique" },
            { "hl.option.backpressure_critical_trace.trace_now", "Remonter la piste" },
            { "hl.option.backpressure_critical_trace.trace_now.projected_consequence", "Vous allez voir d’où vient l’engorgement : rien n’y est touché, rien n’est payé." },
            { "hl.option.backpressure_critical_trace.leave_pending", "Laisser en attente" },
            { "hl.option.backpressure_critical_trace.leave_pending.projected_consequence", "L’engorgement reste où il est, et freine tout ce qui passe par là." },
            { "decision.type.MYCELIAL_STRESSED_LEG", "{n, plural, one {Un maillon sous tension} other {Des maillons sous tension}}" },
            { "hl.option.mycelial_stressed_leg.maintain_now", "Entretenir maintenant" },
            { "hl.option.mycelial_stressed_leg.maintain_now.projected_consequence", "Un entretien rapide et peu coûteux, payé tout de suite pour chaque maillon, tant que l’argent suit : la tension retombe sans arrêter les livraisons." },
            { "hl.option.mycelial_stressed_leg.leave_stressed", "Laisser sous tension" },
            { "hl.option.mycelial_stressed_leg.leave_stressed.projected_consequence", "Rien n’est payé, mais chaque passage ajoute à l’usure : la rupture se rapproche." },
            { "decision.type.CUE_CASCADE_FALLOUT", "Une cascade de signaux" },
            { "hl.option.cue_cascade_fallout.review_now", "Examiner maintenant" },
            { "hl.option.cue_cascade_fallout.review_now.projected_consequence", "Vous ouvrez la file : ce que la cascade a laissé vous attend, rien n’est réglé à votre place." },
            { "hl.option.cue_cascade_fallout.leave_pending", "Laisser en attente" },
            { "hl.option.cue_cascade_fallout.leave_pending.projected_consequence", "Ce que la cascade a laissé reste dans la file, et alourdit votre charge." },
            { "accueil.jeton.libre", "libre" },
            { "accueil.jeton.pris", "pris" },
            { "accueil.jeton.votre_grande_decision_du_jour", "votre décision de structure du jour" },
            { "revue.bloc.appui_long", "appui long" },
            { "accueil.carte.lire_maintenant", "Lire maintenant" },
            { "accueil.carte.prendre_acte", "Prendre acte" },
            { "accueil.carte.limite_de_structure_atteinte", "Décision de structure déjà prise" },
        };
    }
}
