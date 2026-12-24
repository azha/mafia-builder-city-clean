using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;
using MafiaCleanCity.I18n;
using MafiaCleanCity.Operational.Exceptions;
using MafiaCleanCity.Shell;
using Object = UnityEngine.Object;

namespace MafiaCleanCity.Operational.Tests
{
    // LIS-TAMPON (design textes-illisibles §2 et §7, T-1 et T-2) — le tampon du comptoir de ⑨ et ⑩ se LIT : titre et consigne
    // ≥ 4,5:1 sur le papier et ≥ 11,7 dp, jamais coupés, et le contenu tient dans les 58 CSS du cadre. La mesure porte sur ce qui
    // est POSÉ (couleur, corps, rects), sous un canvas de 1280 unités de large au ratio 1080×1920.
    //   L1  les 102 libellés servis (EN + FR) et l'enseigne de 32 signes, sur le châssis
    //   L2  ⑩ réel, FR puis EN : consigne de réparation, puis une autre issue ; talon REPLIÉ, rien ne sort par le BAS,
    //       celui qui parle garde sa hauteur
    //   L5  ⑩ talon DÉPLIÉ : le débord est MESURÉ (TD-2182), seul le centre du tampon est gardé
    //   L3  ⑨ réel, EN : le sous-titre le plus long
    //   L4  contrôles des instruments : les anciennes encres et l'ancien cadre échouent
    [Category("EcranFile")]
    public class TamponLisiblePlayModeTests
    {
        private const float PlancherDp = 11.7f;
        private const float LargeurDpEcran = 392f;
        private const float K = 1280f / 300f;           // unités de canvas par px CSS (maquette à 300)
        private const string Papier = "#d9cca9";

        // `services/game-back/src/i18n/string_table.ts` @615fb033, les `exception.*.*.label` (EN puis FR)
        private static readonly (string cle, string valeur)[] Libelles =
        {
            ("exception.heat_pressure.acknowledge.label", "Acknowledge the pressure"),
            ("exception.heat_pressure.escalate.label", "Escalate for review"),
            ("exception.heat_pressure.lay_low.label", "Lay low across all operations"),
            ("exception.onboarding_preseed.acknowledge.label", "Acknowledge the lab status"),
            ("exception.onboarding_preseed.order.label", "Order more"),
            ("exception.onboarding_preseed.escalate.label", "Escalate for review"),
            ("exception.cue_cascade.acknowledge_recover.label", "Acknowledge the setback"),
            ("exception.cue_cascade.escalate.label", "Escalate for review"),
            ("exception.backpressure_critical.acknowledge_and_trace.label", "Acknowledge and trace the blockage"),
            ("exception.backpressure_critical.escalate.label", "Escalate for review"),
            ("exception.ambient_drift.acknowledge.label", "Acknowledge the pattern"),
            ("exception.ambient_drift.escalate.label", "Escalate for review"),
            ("exception.compression_residue.acknowledge.label", "Acknowledge the unresolved compression residue"),
            ("exception.compression_residue.escalate.label", "Escalate for review"),
            ("exception.degraded_category_pressure.acknowledge.label", "Acknowledge the degraded coverage"),
            ("exception.degraded_category_pressure.escalate.label", "Escalate for review"),
            ("exception.equipment_failure.defer.label", "Defer repair"),
            ("exception.equipment_failure.demolish_replace.label", "Demolish and replace"),
            ("exception.equipment_failure.repair_immediate.label", "Repair immediately"),
            ("exception.equipment_failure.repair_slow.label", "Repair slowly (cheaper)"),
            ("exception.execution_plan_deviation.acknowledge.label", "Acknowledge the deviated execution plan"),
            ("exception.execution_plan_deviation.escalate.label", "Escalate for review"),
            ("exception.flag_exhaustion.acknowledge.label", "Acknowledge the exhaustion"),
            ("exception.flag_exhaustion.escalate.label", "Escalate for review"),
            ("exception.friction_threshold.acknowledge.label", "Acknowledge the friction load"),
            ("exception.friction_threshold.escalate.label", "Escalate for review"),
            ("exception.lieutenant_cook.keep.label", "Keep cooking"),
            ("exception.lieutenant_cook.pause.label", "Pause operations when heat is high"),
            ("exception.lieutenant_cook.pause_hard.label", "Pause only on extreme heat"),
            ("exception.lieutenant_distribution.acknowledge.label", "Leave it for now"),
            ("exception.lieutenant_distribution.collect.label", "Collect the float automatically"),
            ("exception.lieutenant_distribution.collect_high.label", "Collect only above a high threshold"),
            ("exception.lieutenant_intelligence.observe_anyway.label", "Gather intel even when rival is silent"),
            ("exception.lieutenant_intelligence.wait.label", "Wait for rival to become active"),
            ("exception.lieutenant_logistics.acknowledge.label", "Leave it for now"),
            ("exception.lieutenant_logistics.dispatch.label", "Dispatch product automatically"),
            ("exception.lieutenant_logistics.dispatch_high.label", "Dispatch only when the stock is high"),
            ("exception.lieutenant_muscle.block_when_silent.label", "Pause operations while rival is silent"),
            ("exception.lieutenant_muscle.wait.label", "Wait for pressure to mount"),
            ("exception.mycelial_stress.acknowledge.label", "Acknowledge the stress"),
            ("exception.mycelial_stress.escalate.label", "Escalate for review"),
            ("exception.raid.acknowledge.label", "Acknowledge"),
            ("exception.raid.add_rule.label", "Handle a raid on their own"),
            ("exception.raid.bribe.label", "Bribe an official"),
            ("exception.raid.escalate.label", "Escalate"),
            ("exception.raid.lay_low.label", "Lay low (risky)"),
            ("exception.raid.repair.label", "Repair the building"),
            ("exception.random_world.acknowledge.label", "Acknowledge the coupling"),
            ("exception.random_world.escalate.label", "Escalate for review"),
            ("exception.route_collapse.acknowledge.label", "Acknowledge the collapse"),
            ("exception.route_collapse.escalate.label", "Escalate for review"),
            ("exception.heat_pressure.acknowledge.label", "Prendre acte de la pression"),
            ("exception.heat_pressure.escalate.label", "Escalader pour relecture"),
            ("exception.heat_pressure.lay_low.label", "Se faire oublier sur toutes les opérations"),
            ("exception.onboarding_preseed.acknowledge.label", "Prendre acte de l’état du labo"),
            ("exception.onboarding_preseed.order.label", "En commander"),
            ("exception.onboarding_preseed.escalate.label", "Escalader pour relecture"),
            ("exception.cue_cascade.acknowledge_recover.label", "Prendre acte du revers"),
            ("exception.cue_cascade.escalate.label", "Escalader pour relecture"),
            ("exception.backpressure_critical.acknowledge_and_trace.label", "Prendre acte et remonter le blocage"),
            ("exception.backpressure_critical.escalate.label", "Escalader pour relecture"),
            ("exception.ambient_drift.acknowledge.label", "Prendre acte du schéma"),
            ("exception.ambient_drift.escalate.label", "Escalader pour relecture"),
            ("exception.compression_residue.acknowledge.label", "Prendre acte du résidu de compression non traité"),
            ("exception.compression_residue.escalate.label", "Escalader pour relecture"),
            ("exception.degraded_category_pressure.acknowledge.label", "Prendre acte de la couverture dégradée"),
            ("exception.degraded_category_pressure.escalate.label", "Escalader pour relecture"),
            ("exception.equipment_failure.defer.label", "Reporter la réparation"),
            ("exception.equipment_failure.demolish_replace.label", "Démolir et reconstruire"),
            ("exception.equipment_failure.repair_immediate.label", "Réparer tout de suite"),
            ("exception.equipment_failure.repair_slow.label", "Réparer lentement (moins cher)"),
            ("exception.execution_plan_deviation.acknowledge.label", "Prendre acte du plan d’exécution dévié"),
            ("exception.execution_plan_deviation.escalate.label", "Escalader pour relecture"),
            ("exception.flag_exhaustion.acknowledge.label", "Prendre acte de l’épuisement"),
            ("exception.flag_exhaustion.escalate.label", "Escalader pour relecture"),
            ("exception.friction_threshold.acknowledge.label", "Prendre acte de la charge de friction"),
            ("exception.friction_threshold.escalate.label", "Escalader pour relecture"),
            ("exception.lieutenant_cook.keep.label", "Continuer la cuisson"),
            ("exception.lieutenant_cook.pause.label", "Suspendre les opérations quand la chaleur est élevée"),
            ("exception.lieutenant_cook.pause_hard.label", "Ne suspendre qu’en chaleur extrême"),
            ("exception.lieutenant_distribution.acknowledge.label", "Laisser pour l’instant"),
            ("exception.lieutenant_distribution.collect.label", "Collecter la caisse automatiquement"),
            ("exception.lieutenant_distribution.collect_high.label", "Ne collecter qu’au-dessus d’un seuil élevé"),
            ("exception.lieutenant_intelligence.observe_anyway.label", "Collecter du renseignement même quand le rival est silencieux"),
            ("exception.lieutenant_intelligence.wait.label", "Attendre que le rival redevienne actif"),
            ("exception.lieutenant_logistics.acknowledge.label", "Laisser pour l’instant"),
            ("exception.lieutenant_logistics.dispatch.label", "Expédier la marchandise automatiquement"),
            ("exception.lieutenant_logistics.dispatch_high.label", "N’expédier que lorsque le stock est élevé"),
            ("exception.lieutenant_muscle.block_when_silent.label", "Suspendre les opérations tant que le rival est silencieux"),
            ("exception.lieutenant_muscle.wait.label", "Attendre que la pression monte"),
            ("exception.mycelial_stress.acknowledge.label", "Prendre acte de la tension"),
            ("exception.mycelial_stress.escalate.label", "Escalader pour relecture"),
            ("exception.raid.acknowledge.label", "Prendre acte"),
            ("exception.raid.add_rule.label", "Gérer seul une descente"),
            ("exception.raid.bribe.label", "Soudoyer un fonctionnaire"),
            ("exception.raid.escalate.label", "Escalader"),
            ("exception.raid.lay_low.label", "Se faire oublier (risqué)"),
            ("exception.raid.repair.label", "Réparer le bâtiment"),
            ("exception.random_world.acknowledge.label", "Prendre acte du couplage"),
            ("exception.random_world.escalate.label", "Escalader pour relecture"),
            ("exception.route_collapse.acknowledge.label", "Prendre acte de la rupture"),
            ("exception.route_collapse.escalate.label", "Escalader pour relecture"),
        };

        private static Dictionary<string, string> Anglais() => new Dictionary<string, string>
        {
            { "exception_detail.bloc.appui_long_la_carte_se_ferme", "long press — the card closes" },
            { "exception_detail.bloc.appui_long_la_carte_se_ferme_le_batiment_lui_se_repare_avec_le_temps", "long press — the card closes; the building mends in its own time" },
            { "exceptions.bloc.suggere_appui_long_sa_main", "suggested · long press — their hand" },
            { "exceptions.bloc.autres_issues", "other options" },
            { "exceptions.bloc.reparer_enseigne", "Repair {enseigne}" },
        };

        private RenderTexture rt;
        private GameObject camGo, canvasGo, hoteGo;
        private RectTransform racine;
        private float hautAvant, basAvant;

        [SetUp]
        public void SetUp()
        {
            hautAvant = ShellChrome.TopInsetPx; basAvant = ShellChrome.BottomInsetPx;
            ShellChrome.PublierInsets(200f, 264f);      // barre et dock : 108,8 CSS
            rt = new RenderTexture(1080, 1920, 24, RenderTextureFormat.ARGB32);
            camGo = new GameObject("tl_cam");
            Camera cam = camGo.AddComponent<Camera>();
            cam.targetTexture = rt; cam.orthographic = true; cam.enabled = false;
            canvasGo = new GameObject("tl_canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera; canvas.worldCamera = cam;
            CanvasScaler sc = canvasGo.GetComponent<CanvasScaler>();
            sc.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
            sc.scaleFactor = 1080f / 1280f;
            racine = (RectTransform)new GameObject("Racine", typeof(RectTransform)).transform;
            racine.SetParent(canvasGo.transform, false);
            racine.anchorMin = Vector2.zero; racine.anchorMax = Vector2.one; racine.offsetMin = racine.offsetMax = Vector2.zero;
            Canvas.ForceUpdateCanvases();
            // l'échelle non appliquée ferait un canvas de 1080 et des dp flatteurs
            Assert.AreEqual(1280f, racine.rect.width, 1f, "banc : canvas de 1280 unités de large");
        }

        [TearDown]
        public void TearDown()
        {
            I18nCatalog.Oublier();
            ShellChrome.PublierInsets(hautAvant, basAvant);
            if (hoteGo != null) Object.DestroyImmediate(hoteGo);
            if (canvasGo != null) Object.DestroyImmediate(canvasGo);
            if (camGo != null) Object.DestroyImmediate(camGo);
            if (rt != null) { rt.Release(); Object.DestroyImmediate(rt); }
            hoteGo = canvasGo = camGo = null; rt = null;
        }

        // ═══ les instruments ═════════════════════════════════════════════════════════════════════════════════════════

        private static Color Hex(string h) { ColorUtility.TryParseHtmlString(h, out Color c); return c; }

        /// <summary>Le contraste WCAG d'une encre POSÉE sur `fond` ; une encre translucide est d'abord composée en LINÉAIRE.</summary>
        private static float Contraste(Color encre, Color fond)
        {
            Color posee = Color.Lerp(fond.linear, encre.linear, encre.a).gamma;
            posee.a = 1f;
            return ProceduralUI.ContrasteApresVoile(posee, fond, fond, 0f);
        }

        private static float Dp(float corps, Transform porteur)
        {
            var c = (RectTransform)porteur.GetComponentInParent<Canvas>().rootCanvas.transform;
            return corps * porteur.lossyScale.y / c.lossyScale.y / c.rect.width * LargeurDpEcran;
        }

        /// <summary>Le bord bas MONDE d'un rect.</summary>
        private static float Bas(Transform t)
        {
            var coins = new Vector3[4];
            ((RectTransform)t).GetWorldCorners(coins);
            return coins[0].y;
        }

        private static void MiseEnPage(Transform depuis)
        {
            Canvas.ForceUpdateCanvases();
            foreach (var g in depuis.GetComponentsInChildren<LayoutGroup>(false).Reverse())
                LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)g.transform);
            LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)depuis);
            Canvas.ForceUpdateCanvases();
        }

        /// <summary>Tout ce que T-1 et T-2 demandent d'un tampon posé dans `cadre`.</summary>
        private static void Juger(Transform cadre, string cas)
        {
            var tampon = (RectTransform)cadre.Find("TamponBouton");
            Assert.IsNotNull(tampon, cas + " : pas de tampon");
            foreach (string nom in new[] { "Libelle", "SousTexte" })
            {
                TextMeshProUGUI t = tampon.Find(nom).GetComponent<TextMeshProUGUI>();
                t.ForceMeshUpdate();
                string ici = $"{cas} · {nom} « {t.text} »";
                Assert.IsNotEmpty(t.text, ici);
                Assert.Greater(t.rectTransform.rect.width, 0f, ici + " : pas mis en page");
                Assert.GreaterOrEqual(Contraste(t.color, Hex(Papier)), 4.5f, ici);
                Assert.GreaterOrEqual(Dp(t.fontSize, t.transform), PlancherDp, ici);
                // `Overflow` ne tronque jamais : « non coupé » se lit sur l'encre, qui doit rester dans le rect
                Assert.LessOrEqual(t.textInfo.lineCount, 2, ici);
                Assert.LessOrEqual(t.textBounds.size.x, t.rectTransform.rect.width + 1f, ici + " : sort du tampon");
            }
            Assert.LessOrEqual(LayoutUtility.GetPreferredHeight(tampon), ((RectTransform)cadre).rect.height + 0.5f,
                cas + " : les textes et les marges dépassent le tampon");
        }

        private RectTransform CadreDuChassis()
        {
            var cadre = (RectTransform)new GameObject("Tampon", typeof(RectTransform)).transform;
            cadre.SetParent(racine, false);
            cadre.sizeDelta = new Vector2(280f * K, 58f * K);   // 300 − 2×10, et la hauteur de ⑨ et ⑩
            return cadre;
        }

        private static TamponAuComptoir.Rendu Poser(Transform cadre, string titre, string sous) =>
            new TamponAuComptoir(css => css * K, css => Mathf.Max(1, Mathf.RoundToInt(css * K)), null)
                .Construire(cadre, titre, sous, suivreSous: false, surTap: null, surAppuiLong: null, suivreLibelle: false);

        private static ExceptionCardDto Raid()
        {
            var reparer = new CandidateActionDto
            {
                id = "repair", label = "Repair the building", method = "REPAIR",
                label_i18n = new I18nRefDto { key = ExceptionBandes.CleReparerLeBatiment },
                effect = new ExceptionEffectDto { type = "REPAIR", target_building_id = "b-1" },
            };
            return new ExceptionCardDto
            {
                exception_id = "r", lieutenant_id = "lt-kane", lieutenant = new ExceptionLieutenantDto { id = "lt-kane", name = "Lt. Kane" },
                event_descriptor = "They turned the building over last night.",
                severity_band = "SEVERE", priority_band = "critical", confidence_band = "confident",
                candidate_actions = new[] { new CandidateActionDto { id = "bribe", label = "Bribe an official", method = "BRIBE" }, reparer },
                suggested_action = reparer,
                building = new ExceptionBatimentDto
                {
                    id = "b-1",
                    name_i18n = new NomDeBatimentI18nDto
                    {
                        key = "game.fiction.building.name",
                        @params = new NomDeBatimentParamsDto { enseigne = "Traitement des eaux Dorn", district = "Les Bassins", block = "1" },
                    },
                },
            };
        }

        // ═══ les gardes ══════════════════════════════════════════════════════════════════════════════════════════════

        [Test]
        public void L1_LesLibellesServis_EtLEnseigneDe32Signes_SeLisent()
        {
            Assert.AreEqual(102, Libelles.Length);
            string courte = "appui long — la carte se ferme";
            string reparation = courte + " ; le bâtiment, lui, se répare avec le temps";
            var cas = Libelles.Select(l => (l.cle, l.valeur, sous: l.cle.Contains("repair") || l.cle.Contains("defer") ? reparation : courte)).ToList();
            cas.Add(("enseigne", "Réparer Traitement des eaux Dorn", reparation));
            // ⑨ porte TOUJOURS son sous-titre, sous n'importe quel titre (deux lignes comprises)
            foreach (string neuf in new[] { "suggested · long press — their hand : 12 other options ›", "suggéré · appui long — sa main : 12 autres issues ›" })
                cas.AddRange(Libelles.Select(l => (l.cle + " (⑨)", l.valeur, sous: neuf)));
            foreach (var (cle, valeur, sous) in cas)
            {
                RectTransform cadre = CadreDuChassis();
                Poser(cadre, valeur.ToUpperInvariant(), sous);
                MiseEnPage(cadre);
                Juger(cadre, cle);
                Object.DestroyImmediate(cadre.gameObject);
            }

            RectTransform dorn = CadreDuChassis();
            TamponAuComptoir.Rendu r = Poser(dorn, "RÉPARER TRAITEMENT DES EAUX DORN", reparation);
            MiseEnPage(dorn);
            r.Libelle.ForceMeshUpdate();
            Assert.AreEqual(1, r.Libelle.textInfo.lineCount, "l'enseigne la plus longue tient sur une ligne");
        }

        [UnityTest]
        public IEnumerator L2_Dix_ConsigneDeReparation_PuisUneAutreIssue([Values("fr", "en")] string langue)
        {
            if (langue == "en") I18nCatalog.ChargerPourTest("en", Anglais());
            hoteGo = new GameObject("Nav_ExceptionDetail");
            var d = hoteGo.AddComponent<ExceptionDetailController>();
            d.SetMountParent(racine);
            d.Init(Raid(), "t", null, onBack: () => { });
            for (int tour = 0; tour < 2; tour++)
            {
                yield return null;
                yield return null;   // `Start` re-rend, puis les objets détruits disparaissent
                Transform feuille = d.FeuillePourTest.transform;
                MiseEnPage(feuille);
                var corps = (RectTransform)feuille.Find("BodyArea");
                Transform cadre = corps.Find("Tampon");
                Assert.IsNotNull(cadre, $"{langue} : ⑩ sans tampon");
                Juger(cadre, $"⑩ {langue} tour {tour}");

                if (langue == "en" && tour == 0)
                    StringAssert.StartsWith("REPAIR ", cadre.Find("TamponBouton/Libelle").GetComponent<TextMeshProUGUI>().text);

                Assert.IsNull(corps.Find("TalonDeplie"), "le talon reste replié (déplié : L5)");
                // Un `VerticalLayoutGroup` trop plein comprime, puis déborde par le BAS, quel que soit son alignement
                float basFeuille = Bas(feuille);
                Assert.GreaterOrEqual(Bas(cadre), basFeuille - 1f, $"⑩ {langue} : le tampon sort de la feuille par le bas");
                var parle = (RectTransform)corps.Find("Parle");
                Assert.IsNotNull(parle, "pas de « Parle »");
                Assert.GreaterOrEqual(parle.rect.height, LayoutUtility.GetPreferredHeight(parle) - 1f,
                    $"⑩ {langue} : celui qui parle est comprimé");

                if (tour == 0)   // contrôle positif : un cadre surdimensionné DOIT sortir par le bas
                {
                    LayoutElement le = cadre.GetComponent<LayoutElement>();
                    float min = le.minHeight, pref = le.preferredHeight;
                    le.minHeight = le.preferredHeight = 600f * K;
                    MiseEnPage(feuille);
                    Assert.Less(Bas(cadre), basFeuille - 1f, "l'instrument ne voit pas un débord");
                    le.minHeight = min; le.preferredHeight = pref;
                    MiseEnPage(feuille);
                }

                if (tour == 0)
                    d.CartesPourTest.First(c => !c.Escalade && c.Action != null && c.Action.id == "bribe").Bouton.onClick.Invoke();
            }
        }

        /// <summary>⑩ talon déplié à 1080×1920 : le contenu déborde par le bas (TD-2182), ce lot l'aggrave (cadre 46 → 58).
        /// NON GARDÉ : que le tampon reste entier au-dessus du dock, ni que rien ne soit comprimé. Gardé : son CENTRE reste dans
        /// la feuille (l'appui long reste atteignable). Le débord est écrit au journal du run.</summary>
        [UnityTest]
        public IEnumerator L5_Dix_TalonDeplie_LeDebordEstMesure()
        {
            hoteGo = new GameObject("Nav_ExceptionDetail");
            var d = hoteGo.AddComponent<ExceptionDetailController>();
            d.SetMountParent(racine);
            ExceptionCardDto carte = Raid();
            carte.candidate_actions = carte.candidate_actions
                .Append(new CandidateActionDto { id = "lay_low", label = "Se faire oublier (risqué)", method = "LAY_LOW" }).ToArray();
            d.Init(carte, "t", null, onBack: () => { });
            yield return null;
            yield return null;
            d.TalonPourTest.onClick.Invoke();
            yield return null;
            yield return null;

            Transform feuille = d.FeuillePourTest.transform;
            MiseEnPage(feuille);
            Transform corps = feuille.Find("BodyArea");
            Assert.IsNotNull(corps.Find("TalonDeplie"), "le talon est déplié");
            Transform cadre = corps.Find("Tampon");
            Assert.IsNotNull(cadre, "⑩ sans tampon");
            Juger(cadre, "⑩ talon déplié");
            float debordCss = (Bas(feuille) - Bas(cadre)) / (feuille.lossyScale.y * K);
            Debug.Log($"[TD-2182] ⑩ talon déplié 1080×1920 : bas du tampon sous la feuille de {debordCss:0.0} CSS (négatif : dedans)");
            var coins = new Vector3[4];
            ((RectTransform)cadre).GetWorldCorners(coins);
            Assert.GreaterOrEqual((coins[0].y + coins[1].y) / 2f, Bas(feuille), "le centre du tampon passe sous la feuille");
        }

        [UnityTest]
        public IEnumerator L3_Neuf_LeSousTitreAnglaisLePlusLong()
        {
            I18nCatalog.ChargerPourTest("en", Anglais());
            hoteGo = new GameObject("ExceptionQueue", typeof(RectTransform));
            var ecran = hoteGo.AddComponent<ExceptionQueueController>();
            ecran.SetMountParent(racine);
            ExceptionCardDto carte = Raid();
            carte.candidate_actions = new[] { carte.suggested_action }
                .Concat(Enumerable.Range(0, 5).Select(i => new CandidateActionDto { id = "a" + i, label = "a" + i, method = "ONE_TIME" })).ToArray();
            ecran.RendrePourTest(new[] { carte });
            ecran.ClientPourTest.SubstitutFilePourTest = () => new[] { carte };
            yield return null;
            MiseEnPage(ecran.TamponPourTest.transform.parent);
            StringAssert.Contains("other options", ecran.TamponPourTest.transform.Find("TamponBouton/SousTexte").GetComponent<TextMeshProUGUI>().text);
            Juger(ecran.TamponPourTest.transform, "⑨ en");
        }

        [Test]
        public void L4_LesInstruments_RefusentLesAnciennesValeurs()
        {
            Color ancienne = Hex("#93402c");
            Assert.Less(Contraste(ancienne, Hex(Papier)), 4.5f, "#93402c opaque");
            ancienne.a = 0.85f;
            Assert.Less(Contraste(ancienne, Hex(Papier)), 4.5f, "#93402c à .85");

            RectTransform cadre = CadreDuChassis();
            Poser(cadre, "RÉPARER LE BÂTIMENT", "appui long — la carte se ferme ; le bâtiment, lui, se répare avec le temps");
            MiseEnPage(cadre);
            Assert.Greater(LayoutUtility.GetPreferredHeight((RectTransform)cadre.Find("TamponBouton")), 46f * K,
                "l'ancien cadre de ⑩ (46) était trop court pour la consigne de réparation");
        }
    }
}
