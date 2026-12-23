using System;
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace MafiaCleanCity.Shell.Tests
{
    /// <summary>⑤ en mode « APRÈS-GESTE » (cadres 6-7 de `ecrans-brennar-accueil.html`) : la MÊME table feutre, la carte tranchée (ou qui reste), le tampon `.tampon-diag`
    /// « TRANCHÉE », le mot-or, la ligne-or « Retour à l’accueil », le jeton à trois états sans chiffre. La vue est celle d'`ApresGesteHl.Vue` (pure, testée dans
    /// `CommitResponseDtoPlayModeTests`) : ici on la pose À LA MAIN, donc aucun catalogue ni réseau n'entre en jeu.
    ///
    /// ⛔ Une garde de PARAMÈTRES n'est pas une garde d'EFFET : le tampon se juge aussi sur les PIXELS rendus (le rouge brique `#93402c` du trait et des lettres apparaît dans la
    /// carte quand `Tampon` est vrai, et pas quand il est faux), pas seulement sur `activeSelf`.</summary>
    [Category("DecisionCarte")]
    public class ApresGesteDecisionPlayModeTests
    {
        private float hautAvant, basAvant;
        private GameObject ecranGo, camGo, canGo;
        private RenderTexture rt;

        [SetUp]
        public void SetUp()
        {
            hautAvant = ShellChrome.TopInsetPx; basAvant = ShellChrome.BottomInsetPx;
            ShellChrome.PublierInsets(200f, 300f);
        }

        [TearDown]
        public void TearDown()
        {
            ShellChrome.PublierInsets(hautAvant, basAvant);
            MafiaCleanCity.I18n.I18nCatalog.Oublier();
            if (ecranGo != null) Object.DestroyImmediate(ecranGo);
            if (canGo != null) Object.DestroyImmediate(canGo);
            if (camGo != null) Object.DestroyImmediate(camGo);
            if (rt != null) { rt.Release(); Object.DestroyImmediate(rt); }
            ecranGo = canGo = camGo = null; rt = null;
        }

        private int W = 540, H = 960;   // un test de PIXELS fins ou de géométrie pose 1080×1920 (ou ×2400)
        private Camera cam;

        private DecisionDetailScreenController Monter()
        {
            rt = new RenderTexture(W, H, 24, RenderTextureFormat.ARGB32);
            camGo = new GameObject("ag_cam"); cam = camGo.AddComponent<Camera>();
            cam.targetTexture = rt; cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = Color.black; cam.orthographic = true; cam.enabled = false;
            canGo = new GameObject("ag_canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas c = canGo.GetComponent<Canvas>(); c.renderMode = RenderMode.ScreenSpaceCamera; c.worldCamera = cam;
            CanvasScaler sc = canGo.GetComponent<CanvasScaler>(); sc.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize; sc.scaleFactor = W / 1280f;
            ecranGo = new GameObject("EcranDecision", typeof(RectTransform));
            ecranGo.transform.SetParent(canGo.transform, false);
            RectTransform r = (RectTransform)ecranGo.transform;
            r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = Vector2.zero; r.offsetMax = Vector2.zero;
            var e = ecranGo.AddComponent<DecisionDetailScreenController>();
            e.Afficher(Carte(), new StructuralBudgetDto { used = 0, cap_reached = false });
            return e;
        }

        private static HlCardDto Carte() => new HlCardDto
        {
            card_id = "c1", decision_type_key = "DAMAGED_BUILDING", impact_bucket = "major", urgency_bucket = "pressing", structural = false, target_count = 2,
        };

        private static IEnumerator Stabiliser()
        {
            for (int i = 0; i < 4; i++) { yield return null; Canvas.ForceUpdateCanvases(); }
        }

        private static ApresGesteHl.VueApres Tranchee(bool tampon = true) => new ApresGesteHl.VueApres
        {
            Issue = ApresGesteHl.Issue.Executee, Grave = "Vous avez tranché", Mot = "Les travaux sont lancés et payés pour 2 locaux.",
            CarteTranchee = true, Tampon = tampon, Action = "Retour à l’accueil", SousLigne = "Rien d’autre à trancher pour l’instant.", Jeton = ApresGesteHl.EtatDuJeton.Libre,
        };

        private static ApresGesteHl.VueApres CarteReste() => new ApresGesteHl.VueApres
        {
            Issue = ApresGesteHl.Issue.CarteReste, Grave = "La carte reste sur la table", Mot = "Votre décision du jour est déjà prise.", MotRouge = true,
            Action = "Retour à l’accueil", SousLigne = "La carte vous attend encore.", Jeton = ApresGesteHl.EtatDuJeton.Pris,
        };

        [UnityTest]
        public IEnumerator CadreSix_LaCarteTranchee_Tampon_MotOr_LigneOr_JetonSansChiffre()
        {
            DecisionDetailScreenController e = Monter();
            yield return Stabiliser();
            Assert.IsFalse(e.EnApres, "avant le geste");
            Assert.IsTrue(e.TamponLaitonVisible, "avant le geste : la plaque « LES LIRE MAINTENANT »");
            Assert.IsNull(e.MotOrRendu); Assert.IsNull(e.LigneOrRendue); Assert.IsFalse(e.TamponDiagVisible);

            e.AfficherApresGeste(Carte(), Tranchee());
            yield return Stabiliser();
            Assert.IsTrue(e.EnApres);
            Assert.AreEqual("Vous avez tranché", e.GraveRendu);
            Assert.AreEqual("Les travaux sont lancés et payés pour 2 locaux.", e.MotOrRendu);
            Assert.IsFalse(e.MotOrRouge);
            Assert.AreEqual("Retour à l’accueil", e.LigneOrRendue);
            Assert.AreEqual("Rien d’autre à trancher pour l’instant.", e.SousLigneRendue);
            Assert.IsTrue(e.TamponDiagVisible, "le tampon TRANCHÉE");
            Assert.IsFalse(e.DejaVisible);
            Assert.IsFalse(e.TamponLaitonVisible, "la plaque laiton s'efface : un geste irréversible déjà fait ne se re-propose pas");
            Assert.AreEqual("libre", e.JetonEtatRendu);
            Assert.IsFalse(e.JetonChiffreVisible, "le jeton n'a plus de chiffre (N6)");
            Assert.AreEqual("votre grande décision du jour", e.JetonSousRendu);
        }

        [UnityTest]
        public IEnumerator CadreSept_LaCarteReste_MotRouge_SansTampon()
        {
            DecisionDetailScreenController e = Monter();
            yield return Stabiliser();
            e.AfficherApresGeste(Carte(), CarteReste());
            yield return Stabiliser();
            Assert.AreEqual("La carte reste sur la table", e.GraveRendu);
            Assert.AreEqual("Votre décision du jour est déjà prise.", e.MotOrRendu);
            Assert.IsTrue(e.MotOrRouge, "`.mot-or.rouge`");
            Assert.IsFalse(e.TamponDiagVisible, "la carte n'est PAS tranchée : aucun tampon");
            Assert.AreEqual("La carte vous attend encore.", e.SousLigneRendue);
            Assert.AreEqual("pris", e.JetonEtatRendu);
        }

        [UnityTest]
        public IEnumerator DejaTranchee_LaPastille_AucunMotOr_PasDeTamponNeuf_Et404SansGrave()
        {
            DecisionDetailScreenController e = Monter();
            yield return Stabiliser();
            e.AfficherApresGeste(Carte(), new ApresGesteHl.VueApres
            {
                Issue = ApresGesteHl.Issue.DejaTranchee, Grave = "C’était déjà tranché", Mot = null, CarteTranchee = true, Tampon = false, Deja = true,
                Action = "Retour à l’accueil", SousLigne = "Plusieurs attendent encore", Jeton = ApresGesteHl.EtatDuJeton.Libre,
            });
            yield return Stabiliser();
            Assert.AreEqual("C’était déjà tranché", e.GraveRendu);
            Assert.IsNull(e.MotOrRendu, "rien n'a été exécuté : aucun mot-or");
            Assert.IsTrue(e.DejaVisible); Assert.IsFalse(e.TamponDiagVisible, "pas de tampon NEUF");

            e.AfficherApresGeste(Carte(), new ApresGesteHl.VueApres
            {
                Issue = ApresGesteHl.Issue.Disparue, Grave = null, Mot = "Cette carte n’est plus là.", Action = "Retour à l’accueil", SousLigne = "Rien d’autre à trancher pour l’instant.",
                Jeton = ApresGesteHl.EtatDuJeton.FermeeAujourdhui,
            });
            yield return Stabiliser();
            Assert.IsNull(e.GraveRendu, "404 : aucun grave");
            Assert.AreEqual("Cette carte n’est plus là.", e.MotOrRendu);
            Assert.IsFalse(e.DejaVisible, "la pastille ne survit pas à l'issue suivante");
            Assert.AreEqual("fermée aujourd’hui", e.JetonEtatRendu);
        }

        [UnityTest]
        public IEnumerator Retour_AnnonceAuShell_UneDecisionTranchee_SeulementSiLaCarteEstTranchee()
        {
            DecisionDetailScreenController e = Monter();
            int annonces = 0; e.OnDecisionTranchee += () => annonces++;
            yield return Stabiliser();
            Assert.IsNotNull(e.BoutonRetour);
            e.AfficherApresGeste(Carte(), CarteReste());
            yield return Stabiliser();
            e.BoutonRetour.onClick.Invoke();
            Assert.AreEqual(1, annonces, "« Retour » relit l'Accueil (OnDecisionTranchee) même quand la carte reste");
            Assert.AreEqual(0, e.DecisionsTranchees, "…mais ne compte PAS une décision tranchée");
            e.AfficherApresGeste(Carte(), Tranchee());
            yield return Stabiliser();
            e.BoutonRetour.onClick.Invoke();
            Assert.AreEqual(2, annonces);
            Assert.AreEqual(1, e.DecisionsTranchees);
        }

        [UnityTest]
        public IEnumerator LaRelectureALOuverture_NEcrasePasLApres_EtAfficherLeRepose()
        {
            DecisionDetailScreenController e = Monter();
            yield return Stabiliser();
            e.AfficherApresGeste(Carte(), Tranchee());
            e.SetToken("jeton");   // le shell appelle `SetToken` à chaque montage : l'après posé avant ne doit pas être écrasé
            yield return Stabiliser();
            Assert.IsTrue(e.EnApres, "SetToken n'écrase pas l'après-geste");
            Assert.AreEqual("Vous avez tranché", e.GraveRendu);

            e.Afficher(Carte(), new StructuralBudgetDto { used = 0, cap_reached = false });
            yield return Stabiliser();
            Assert.IsFalse(e.EnApres);
            Assert.IsTrue(e.TamponLaitonVisible, "l'écran « avant » est reposé");
            Assert.IsNull(e.MotOrRendu); Assert.IsNull(e.LigneOrRendue); Assert.IsFalse(e.TamponDiagVisible); Assert.IsFalse(e.DejaVisible);
            Assert.IsTrue(e.JetonChiffreVisible);
            Assert.AreEqual("libre", e.JetonEtatRendu);
        }

        [UnityTest]
        public IEnumerator Structure_ToutGraphicDeLApresPorteSonCanvasRenderer()
        {
            DecisionDetailScreenController e = Monter();
            yield return Stabiliser();
            e.AfficherApresGeste(Carte(), Tranchee());
            yield return Stabiliser();
            int graphics = 0;
            foreach (Graphic g in e.GetComponentsInChildren<Graphic>(true))
            {
                graphics++;
                Assert.IsNotNull(g.GetComponent<CanvasRenderer>(), "sans CanvasRenderer rien ne dessine et la console est muette : " + g.name);
            }
            Assert.Greater(graphics, 20, "garde non vacue : l'écran porte ses graphics");
        }

        /// <summary>L'EFFET, pas le paramètre : le tampon pose du rouge brique (`#93402c`) DANS la carte. Sans tampon, la carte rend (presque) moins de pixels de cette teinte
        /// qu'avec ; l'écart est compté, et le CONTRÔLE POSITIF (même vue, `Tampon` faux) ne le produit pas.</summary>
        [UnityTest]
        public IEnumerator Effet_LeTamponPoseDuRougeBriqueDansLaCarte()
        {
            DecisionDetailScreenController e = Monter();
            yield return Stabiliser();
            e.AfficherApresGeste(Carte(), Tranchee(tampon: false));
            yield return Stabiliser();
            int sans = Brique(e);
            e.AfficherApresGeste(Carte(), Tranchee(tampon: true));
            yield return Stabiliser();
            int avec = Brique(e);
            e.AfficherApresGeste(Carte(), Tranchee(tampon: false));
            yield return Stabiliser();
            int sansDeNouveau = Brique(e);
            Assert.Greater(avec, sans + 150, $"le tampon doit poser du rouge brique dans la carte (sans {sans}, avec {avec})");
            Assert.AreEqual(sans, sansDeNouveau, 5, "contrôle positif : retiré, l'écart disparaît");
        }

        // ══════════ Juge visuel ⊥ du 11/11 (F1-F9) : des gardes d'EFFET — des PIXELS rendus, jamais seulement des paramètres ══════════

        private Texture2D Rendre()
        {
            Canvas.ForceUpdateCanvases(); cam.Render();
            RenderTexture avant = RenderTexture.active; RenderTexture.active = rt;
            var t = new Texture2D(W, H, TextureFormat.RGB24, false);
            t.ReadPixels(new Rect(0, 0, W, H), 0, 0); t.Apply(); RenderTexture.active = avant;
            return t;
        }

        /// <summary>Le rectangle PIXEL d'un RectTransform sous la caméra du banc (bas-gauche).</summary>
        private RectInt Fenetre(RectTransform r)
        {
            var c = (RectTransform)canGo.transform;
            var coins = new Vector3[4]; r.GetWorldCorners(coins);
            int x0 = int.MaxValue, y0 = int.MaxValue, x1 = int.MinValue, y1 = int.MinValue;
            foreach (Vector3 w in coins)
            {
                Vector3 p = c.InverseTransformPoint(w);
                int px = Mathf.FloorToInt((p.x - c.rect.xMin) / c.rect.width * W), py = Mathf.FloorToInt((p.y - c.rect.yMin) / c.rect.height * H);
                x0 = Mathf.Min(x0, px); x1 = Mathf.Max(x1, px); y0 = Mathf.Min(y0, py); y1 = Mathf.Max(y1, py);
            }
            x0 = Mathf.Clamp(x0, 0, W - 1); x1 = Mathf.Clamp(x1, 0, W - 1); y0 = Mathf.Clamp(y0, 0, H - 1); y1 = Mathf.Clamp(y1, 0, H - 1);
            return new RectInt(x0, y0, Mathf.Max(1, x1 - x0), Mathf.Max(1, y1 - y0));
        }

        private static float Lum(Color32 c)
        {
            float F(byte v) { float s = v / 255f; return s <= 0.03928f ? s / 12.92f : Mathf.Pow((s + 0.055f) / 1.055f, 2.4f); }
            return 0.2126f * F(c.r) + 0.7152f * F(c.g) + 0.0722f * F(c.b);
        }

        private static float Contraste(Color32 a, Color32 b)
        {
            float la = Lum(a), lb = Lum(b);
            return (Mathf.Max(la, lb) + 0.05f) / (Mathf.Min(la, lb) + 0.05f);
        }

        private TMPro.TextMeshProUGUI Texte(DecisionDetailScreenController e, string chemin) =>
            e.GetComponentsInChildren<TMPro.TextMeshProUGUI>(true).First(t => t.transform.parent != null && (t.transform.parent.name + "/" + t.name) == chemin);

        /// <summary>Les titres `decision.type.*` (cle, FR, EN) et le mot du tampon TELS QUE LE BACK LES SERT — recopiés à l'octet de `string_table.ts` @6bcd38c6, pas réécrits.</summary>
        private static readonly (string cle, string fr, string en)[] TitresDeDecision =
        {
            ("DAMAGED_BUILDING_REPAIR", "{n, plural, one {Un local à remettre en état} other {Des locaux à remettre en état}}", "{n, plural, one {A building needs repair} other {Buildings need repair}}"),
            ("SEVERED_ROUTE_REBUILD", "{n, plural, one {Une route coupée} other {Des routes coupées}}", "{n, plural, one {A route is cut} other {Routes are cut}}"),
            ("ESCALATION_BACKLOG_REVIEW", "Des remontées en attente", "Escalations are waiting"),
            ("AUTONOMY_REPORTS_PENDING", "Des rapports à lire", "Reports are waiting to be read"),
            ("LEGAL_CASE_DECISION", "Une affaire chez le juge", "A case before the judge"),
            ("BACKPRESSURE_CRITICAL_TRACE", "Un engorgement critique", "A critical bottleneck"),
            ("MYCELIAL_STRESSED_LEG", "{n, plural, one {Un maillon sous tension} other {Des maillons sous tension}}", "{n, plural, one {A link under strain} other {Links under strain}}"),
            ("CUE_CASCADE_FALLOUT", "Une cascade de signaux", "A cascade of signals"),
            ("BUILDING_ACQUISITION", "Acquisition d’un local", "Acquiring a building"),
            ("BUILDING_CONVERT", "Reconversion d’un local", "Converting a building"),
            ("LIEUTENANT_RECRUIT", "Recrutement d’un lieutenant", "Recruiting a lieutenant"),
            ("LIEUTENANT_ROLE_REASSIGN", "Changement de poste", "Reassigning a post"),
            ("BEHAVIOR_SCRIPT_REPLACE", "Nouvelles consignes permanentes", "New standing orders"),
            ("AUTONOMY_TIER_CHANGE", "Relèvement du plafond d’autonomie", "Raising the autonomy ceiling"),
            ("TASK_RETIREMENT", "Passation définitive d’une tâche", "Handing over a task for good"),
            ("TASK_RECALL", "Reprise en main d’une tâche", "Taking a task back"),
            ("ORG_TOPOLOGY_CHANGE", "Remaniement de l’organigramme", "Reshaping the org chart"),
            ("SINUOSITY_FULL_RESET", "Refonte complète d’un tracé", "Rebuilding a route from scratch"),
            ("MYCELIAL_STRUCTURAL_REINFORCE", "Renforcement de fond du réseau", "Reinforcing the network"),
            ("NODE_DECOMMISSION", "Mise hors service d’un point", "Decommissioning a node"),
            ("SUBSTANCE_UNLOCK", "Ouverture d’un nouveau produit", "Opening a new line"),
            ("RECRUITMENT_FINALIZE", "Embauche définitive", "Confirming a hire"),
            ("NAMED_SEQUENCE_SAVE", "Enregistrement d’une séquence", "Saving a named sequence"),
            ("CAPABILITY_ADOPT", "Adoption d’un savoir-faire", "Adopting a capability"),
        };
        private const string TamponFr = "TRANCHÉE", TamponEn = "DECIDED";

        private static void ChargerLaLangue(string langue)
        {
            var d = new System.Collections.Generic.Dictionary<string, string> { { "accueil.carte.tranchee", langue == "fr" ? TamponFr : TamponEn } };
            foreach (var t in TitresDeDecision) d["decision.type." + t.cle] = langue == "fr" ? t.fr : t.en;
            MafiaCleanCity.I18n.I18nCatalog.ChargerPourTest(langue, d);
        }

        /// <summary>Les quatre coins d'un rectangle tourné, dans le repère de `repere`.</summary>
        private static Vector2[] Coins(RectTransform r, RectTransform repere)
        {
            var monde = new Vector3[4]; r.GetWorldCorners(monde);
            return monde.Select(w => (Vector2)repere.InverseTransformPoint(w)).ToArray();
        }

        /// <summary>L'encre RENDUE du titre (`textBounds`, pas la boîte élastique), dans le repère de `repere`.</summary>
        private static Vector2[] CoinsDeLEncre(TMPro.TextMeshProUGUI t, RectTransform repere)
        {
            t.ForceMeshUpdate();
            Bounds b = t.textBounds;
            Assert.Greater(b.size.x * b.size.y, 1f, "anti-vacuité : le titre a de l'encre — " + t.text);
            return new[] { new Vector3(b.min.x, b.min.y), new Vector3(b.min.x, b.max.y), new Vector3(b.max.x, b.max.y), new Vector3(b.max.x, b.min.y) }
                .Select(p => (Vector2)repere.InverseTransformPoint(t.transform.TransformPoint(p))).ToArray();
        }

        /// <summary>Séparation d'axes sur deux quadrilatères convexes : ils se coupent si AUCUNE des normales de leurs côtés ne les sépare.</summary>
        private static bool SeCoupent(Vector2[] a, Vector2[] b)
        {
            foreach (Vector2[] poly in new[] { a, b })
                for (int i = 0; i < poly.Length; i++)
                {
                    Vector2 cote = poly[(i + 1) % poly.Length] - poly[i];
                    var axe = new Vector2(-cote.y, cote.x);
                    if (a.Max(p => Vector2.Dot(p, axe)) <= b.Min(p => Vector2.Dot(p, axe)) || b.Max(p => Vector2.Dot(p, axe)) <= a.Min(p => Vector2.Dot(p, axe))) return false;
                }
            return true;
        }

        /// <summary>E-1 (`geste-visible`, lot E) — écart VOULU au cadre 6 : le tampon ne couvre plus le titre. Sur les 24 titres servis (les 3 pluriels dans leurs DEUX branches), FR et EN,
        /// 1080×1920 et 1080×2400. Rouge avant le lot à la lecture : le tampon était au CENTRE de la carte, là où est le titre. Contrôle : remis au centre, il coupe.</summary>
        [UnityTest]
        public IEnumerator E1_LeTamponNeCouvrePasLeTitre_VingtQuatreTitres_DeuxLangues_DeuxTailles()
        {
            int cas = 0, coupesAuCentre = 0;
            var fautes = new System.Collections.Generic.List<string>();
            foreach (int hauteur in new[] { 1920, 2400 })
            {
                W = 1080; H = hauteur;
                ChargerLaLangue("fr");
                DecisionDetailScreenController e = Monter();
                foreach (string langue in new[] { "fr", "en" })
                    foreach (var t in TitresDeDecision)
                        foreach (int cibles in t.fr.StartsWith("{", StringComparison.Ordinal) ? new[] { 1, 2 } : new[] { 2 })
                        {
                            ChargerLaLangue(langue);
                            HlCardDto carte = Carte(); carte.decision_type_key = t.cle; carte.target_count = cibles;
                            e.AfficherApresGeste(carte, Tranchee());
                            yield return Stabiliser();
                            string ou = $"{t.cle} {langue} n={cibles} {W}x{H}";
                            Assert.IsTrue(e.TamponDiagVisible, ou);
                            RectTransform repere = e.CarteRect;
                            TMPro.TextMeshProUGUI titre = repere.Find("Titre").GetComponent<TMPro.TextMeshProUGUI>();
                            var tampon = (RectTransform)repere.Find("TamponDiag");
                            Assert.AreEqual(LibellesDecision.Type(t.cle, cibles), titre.text, ou);
                            Assert.IsNotEmpty(titre.text, ou);
                            Assert.IsNotEmpty(tampon.GetComponentInChildren<TMPro.TextMeshProUGUI>().text, ou);
                            Vector2[] encre = CoinsDeLEncre(titre, repere);
                            if (SeCoupent(Coins(tampon, repere), encre)) fautes.Add(ou);

                            Vector2 min = tampon.anchorMin, max = tampon.anchorMax, pos = tampon.anchoredPosition;
                            tampon.anchorMin = tampon.anchorMax = new Vector2(0.5f, 0.5f); tampon.anchoredPosition = Vector2.zero;
                            if (SeCoupent(Coins(tampon, repere), encre)) coupesAuCentre++;
                            tampon.anchorMin = min; tampon.anchorMax = max; tampon.anchoredPosition = pos;
                            cas++;
                        }
                Object.DestroyImmediate(ecranGo); Object.DestroyImmediate(canGo); Object.DestroyImmediate(camGo);
                rt.Release(); Object.DestroyImmediate(rt);
                ecranGo = canGo = camGo = null; rt = null;
            }
            Debug.Log($"[E-1] {cas} cas · coupés au centre (contrôle) : {coupesAuCentre} · coupés en place : {fautes.Count}");
            Assert.AreEqual(24, TitresDeDecision.Length, "24 titres servis");
            Assert.AreEqual((24 + 3) * 2 * 2, cas, "anti-vacuité : (24 titres + 3 branches `one`) × 2 langues × 2 tailles");
            Assert.Greater(coupesAuCentre, 0, "CONTRÔLE POSITIF : remis au centre, le tampon coupe le titre");
            Assert.IsEmpty(fautes, "le tampon coupe le titre :\n" + string.Join("\n", fautes));
        }

        /// <summary>La plus grande largeur admise du tampon, avant rotation, halo compris : les deux tiers de la carte (176 px CSS). Le design donnait ≈ 106 par CALCUL, sans le halo ; le rendu fait 113 en
        /// français. Ce plafond n'est pas la garde du titre (c'est E-1) : il dit qu'un mot plus long, dans une autre langue, ne doit pas barrer toute la carte.</summary>
        private const float LargeurMaxDuTamponCss = 176f * 2f / 3f;

        /// <summary>E-2 — le mot du tampon tient sur UNE ligne, dans les deux langues (mot servi), DANS la largeur prévue. Le compte de lignes seul ne suffit pas : le retour à la ligne est éteint et la
        /// boîte s'élargit avec le mot, un mot trop long ferait donc un tampon trop large, jamais deux lignes. Contrôle : un mot deux fois plus long dépasse.</summary>
        [UnityTest]
        public IEnumerator E2_LeMotDuTamponTientSurUneLigne()
        {
            DecisionDetailScreenController e = Monter();
            foreach (string langue in new[] { "fr", "en" })
            {
                ChargerLaLangue(langue);
                e.AfficherApresGeste(Carte(), Tranchee());
                yield return Stabiliser();
                TMPro.TextMeshProUGUI mot = e.CarteRect.Find("TamponDiag").GetComponentInChildren<TMPro.TextMeshProUGUI>();
                mot.ForceMeshUpdate();
                Assert.AreEqual(langue == "fr" ? TamponFr : TamponEn, mot.text, "le mot servi de la langue");
                Assert.AreEqual(1, mot.textInfo.lineCount, langue);
                RectTransform boite = (RectTransform)e.CarteRect.Find("TamponDiag");
                float LargeurCss() { LayoutRebuilder.ForceRebuildLayoutImmediate(boite); return boite.rect.width * 300f / 1280f; }
                float servie = LargeurCss();
                Assert.Greater(servie, 40f, langue + " : la boîte est mise en page (anti-vacuité)");
                Assert.LessOrEqual(servie, LargeurMaxDuTamponCss, langue + " : le mot servi tient dans la largeur prévue");
                mot.text = mot.text + mot.text;
                Assert.Greater(LargeurCss(), LargeurMaxDuTamponCss, langue + " : CONTRÔLE, un mot trop long doit dépasser");
            }
        }

        /// <summary>F2-F4 — le disque rouge est le CACHET DE CIRE de l'écran avant le geste ; les cadres 6-7 ne le dessinent pas. Structure ET pixels (rouge vif `#c9432c`, absent du tampon `#93402c`).</summary>
        [UnityTest]
        public IEnumerator F2_LeCachetDeCire_EstAbsentDesCadres6Et7_PresentAvant_Pixels()
        {
            DecisionDetailScreenController e = Monter();
            yield return Stabiliser();
            Transform Cachet() => e.GetComponentsInChildren<Transform>(true).First(t => t.name == "CachetDeCire");
            int Vifs()
            {
                Texture2D t = Rendre(); RectInt r = Fenetre((RectTransform)Cachet()); int n = 0;
                for (int y = r.yMin; y <= r.yMax; y++) for (int x = r.xMin; x <= r.xMax; x++) { Color32 c = t.GetPixel(x, y); if (c.r >= 170 && c.g <= 90 && c.b <= 70) n++; }
                Object.DestroyImmediate(t); return n;
            }
            Assert.IsTrue(Cachet().gameObject.activeInHierarchy, "avant le geste le cachet est là (F13c)");
            int avant = Vifs();
            Assert.Greater(avant, 30, "CONTRÔLE POSITIF : le détecteur voit le cachet avant le geste");
            foreach (ApresGesteHl.VueApres v in new[] { Tranchee(), CarteReste() })
            {
                e.AfficherApresGeste(Carte(), v);
                yield return Stabiliser();
                Assert.IsFalse(Cachet().gameObject.activeInHierarchy, "aucun cachet dans l'après-geste (cadres 6-7)");
                Assert.AreEqual(0, Vifs(), "aucun pixel rouge vif du cachet dans l'après-geste");
            }
            e.Afficher(Carte(), new StructuralBudgetDto { used = 0, cap_reached = false });
            yield return Stabiliser();
            Assert.IsTrue(Cachet().gameObject.activeInHierarchy, "l'écran « avant » repose le cachet");
        }

        /// <summary>F5/F6 — le papier est le DÉGRADÉ de la maquette (clair en haut, plus sombre en bas), pas l'aplat (219,206,171) ; et les petits textes de la carte tiennent ≥ 4,5:1 sur le papier RENDU
        /// (PORTÉE/URGENCE, TACTIQUE, pastille DÉJÀ TRANCHÉE). Mesuré sur les pixels, au pire du papier (le bas).</summary>
        [UnityTest]
        public IEnumerator F5F6_LePapierEstUnDegrade_EtLesPetitsTextesTiennentQuatreCinq()
        {
            W = 1080; H = 1920;
            DecisionDetailScreenController e = Monter();
            yield return Stabiliser();
            Texture2D t = Rendre();
            RectInt carte = Fenetre(e.CarteRect);
            Color32 Haut() => t.GetPixel(carte.xMin + carte.width / 2, carte.yMax - carte.height * 6 / 100);
            Color32 Bas() => t.GetPixel(carte.xMin + carte.width / 2, carte.yMin + carte.height * 5 / 100);
            Color32 hautPx = Haut(), basPx = Bas();
            Object.DestroyImmediate(t);
            Assert.GreaterOrEqual(hautPx.r, 238, $"le haut du papier est CLAIR (maquette 244,234,206) : lu {hautPx}");
            Assert.LessOrEqual(basPx.b, 195, $"le bas du papier est plus SOMBRE (maquette 231,217,180) : lu {basPx}");
            Assert.Greater(Lum(hautPx) - Lum(basPx), 0.03f, "un DÉGRADÉ, pas un aplat (l'aplat (219,206,171) du jeu avant correction n'a aucun écart haut/bas)");
            foreach (string chemin in new[] { "BandePortée/Lib", "BandeUrgence/Lib" })
                Assert.GreaterOrEqual(Contraste(Texte(e, chemin).color, basPx), 4.5f, $"{chemin} sur le papier le plus sombre ({basPx}) : maquette 6,02:1, jeu avant 3,91:1");
            TMPro.TextMeshProUGUI nature = e.GetComponentsInChildren<TMPro.TextMeshProUGUI>(true).First(x => x.name == "Nature");
            Assert.GreaterOrEqual(Contraste(nature.color, hautPx), 4.5f, "TACTIQUE sur le papier : maquette 6,14:1, jeu avant 4,47:1");
            e.AfficherApresGeste(Carte(), new ApresGesteHl.VueApres { Issue = ApresGesteHl.Issue.DejaTranchee, Grave = "C’était déjà tranché", CarteTranchee = true, Deja = true, Action = "Retour à l’accueil", SousLigne = "x", Jeton = ApresGesteHl.EtatDuJeton.Libre });
            yield return Stabiliser();
            Texture2D d = Rendre();
            RectInt dj = Fenetre((RectTransform)e.GetComponentsInChildren<Transform>(true).First(x => x.name == "Deja"));
            // le PAPIER sous la pastille = la MÉDIANE par canal de l'intérieur de sa boîte (le filet pointillé et le texte y sont minoritaires ; un pixel unique tombait sur le trait brique)
            var rs = new System.Collections.Generic.List<int>(); var gs = new System.Collections.Generic.List<int>(); var bs = new System.Collections.Generic.List<int>();
            for (int y = dj.yMin + 2; y < dj.yMax - 2; y++) for (int x = dj.xMin + 2; x < dj.xMax - 2; x++) { Color32 p = d.GetPixel(x, y); rs.Add(p.r); gs.Add(p.g); bs.Add(p.b); }
            Assert.Greater(rs.Count, 100, "fenêtre de la pastille non vide (anti-vacuité)");
            rs.Sort(); gs.Sort(); bs.Sort();
            Color32 sous = new Color32((byte)rs[rs.Count / 2], (byte)gs[gs.Count / 2], (byte)bs[bs.Count / 2], 255);
            Object.DestroyImmediate(d);
            TMPro.TextMeshProUGUI mot = Texte(e, "Deja/Mot");
            Assert.GreaterOrEqual(Contraste(mot.color, sous), 4.5f, $"pastille DÉJÀ TRANCHÉE sur le papier désaturé ({sous}) : jeu avant correction 4,45:1 (la maquette désature papier ET encre : `.carte-or.tranchee{{filter:saturate(.8)}}`)");
            // la désaturation touche les TEXTES de la carte tranchée (pas seulement son papier), et se rend quand la carte ne l'est plus
            Color32 brique = new Color32(0x93, 0x40, 0x2c, 255), desat = nature.color;
            Assert.AreNotEqual((brique.r, brique.g, brique.b), (((Color32)desat).r, ((Color32)desat).g, ((Color32)desat).b), "TACTIQUE est désaturé sur une carte tranchée");
            e.Afficher(Carte(), new StructuralBudgetDto { used = 0, cap_reached = false });
            yield return Stabiliser();
            Assert.AreEqual((brique.r, brique.g, brique.b), (((Color32)nature.color).r, ((Color32)nature.color).g, ((Color32)nature.color).b), "l'écran « avant » rend la couleur d'origine de TACTIQUE");
        }

        /// <summary>F9 — les VALEURS de la carte (modérée, majeure, faible…) sont en SÉRIF (`.bande em{font-family:Georgia}`), les libellés (PORTÉE, URGENCE) en linéale : lu sur la référence.</summary>
        [UnityTest]
        public IEnumerator F9_LesValeursDeLaCarte_SontEnSerif_LesLibellesEnLineale()
        {
            DecisionDetailScreenController e = Monter();
            yield return Stabiliser();
            var serif = MafiaCleanCity.Theme.DesignTokens.Current.hudSerifFont;
            var lineale = MafiaCleanCity.Theme.DesignTokens.Current.primaryFont;
            Assert.AreNotSame(serif, lineale, "anti-vacuité : deux polices distinctes");
            foreach (string chemin in new[] { "BandePortée/Val", "BandeUrgence/Val" }) Assert.AreSame(serif, Texte(e, chemin).font, chemin + " : sérif");
            foreach (string chemin in new[] { "BandePortée/Lib", "BandeUrgence/Lib" }) Assert.AreSame(lineale, Texte(e, chemin).font, chemin + " : linéale");
        }

        /// <summary>Les pixels « brique » (`#93402c` = 147,64,44, à ±40) dans le rect de la carte.</summary>
        private int Brique(DecisionDetailScreenController e)
        {
            Canvas.ForceUpdateCanvases(); cam.Render();
            RenderTexture avant = RenderTexture.active; RenderTexture.active = rt;
            var t = new Texture2D(W, H, TextureFormat.RGB24, false);
            t.ReadPixels(new Rect(0, 0, W, H), 0, 0); t.Apply(); RenderTexture.active = avant;
            var c = (RectTransform)canGo.transform;
            var coins = new Vector3[4]; e.CarteRect.GetWorldCorners(coins);
            int x0 = int.MaxValue, y0 = int.MaxValue, x1 = int.MinValue, y1 = int.MinValue;
            foreach (Vector3 w in coins)
            {
                Vector3 p = c.InverseTransformPoint(w);
                int px = Mathf.FloorToInt((p.x - c.rect.xMin) / c.rect.width * W), py = Mathf.FloorToInt((p.y - c.rect.yMin) / c.rect.height * H);
                x0 = Mathf.Min(x0, px); x1 = Mathf.Max(x1, px); y0 = Mathf.Min(y0, py); y1 = Mathf.Max(y1, py);
            }
            x0 = Mathf.Clamp(x0, 0, W - 1); x1 = Mathf.Clamp(x1, 0, W - 1); y0 = Mathf.Clamp(y0, 0, H - 1); y1 = Mathf.Clamp(y1, 0, H - 1);
            int n = 0;
            for (int y = y0; y <= y1; y++)
                for (int x = x0; x <= x1; x++)
                {
                    Color32 p = t.GetPixel(x, y);
                    if (Mathf.Abs(p.r - 147) <= 40 && Mathf.Abs(p.g - 64) <= 40 && Mathf.Abs(p.b - 44) <= 40) n++;
                }
            Object.DestroyImmediate(t);
            return n;
        }
    }
}
