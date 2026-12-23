using System;
using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;
using MafiaCleanCity.Theme;
using Object = UnityEngine.Object;

namespace MafiaCleanCity.Shell.Tests
{
    /// <summary>⑤ « la décision du jour » — LA CARTE ET SON FEUTRE (juge d'ensemble r1, 08/10 — F12 + F13). Série 6, cadre 5 de `ecrans-brennar-6.html` :
    /// `.carte-or{width:176px;min-height:212px}`, `.bandes{display:flex;justify-content:space-between;border-top:1px solid #93402c44}`, `.cachet`, `.jeton-or .piece{border:2px dashed #fff6}`,
    /// `.tapis-feutre` qui ÉPOUSE son contenu.
    ///
    /// ⛔ Une garde de PARAMÈTRES n'est pas une garde d'EFFET : le cachet se juge sur les PIXELS rendus (rouge vif > 0), le moletage sur l'alternance de la couronne du sprite, le feutre sur la
    /// part de feutre VIDE au-dessus de la carte, le contenu sur sa position dans la fenêtre. Banc : le Canvas du shell est `ScaleWithScreenSize` 1280 de large ; ici `ConstantPixelSize` à
    /// `largeur / 1280` donne le même repère (1 CSS = 1280/300 unités) sur une cible de 540 px de large. Aucun littéral de couleur (TD-612) : seuils d'octets, jetons lus sur `DesignTokens`.</summary>
    public class DecisionDetailCartePlayModeTests
    {
        private float hautAvant, basAvant;
        private GameObject ecranGo;

        [SetUp]
        public void SetUp()
        {
            hautAvant = ShellChrome.TopInsetPx; basAvant = ShellChrome.BottomInsetPx;
            ShellChrome.PublierInsets(200f, 300f);   // une barre et un dock plausibles, en unités de canvas
        }

        [TearDown]
        public void TearDown()
        {
            ShellChrome.PublierInsets(hautAvant, basAvant);
            MafiaCleanCity.I18n.I18nCatalog.Oublier();
            if (ecranGo != null) Object.DestroyImmediate(ecranGo);
            ecranGo = null;
        }

        // ═══ le banc ═════════════════════════════════════════════════════════════════════════════════════════════════

        private sealed class Banc : IDisposable
        {
            public readonly int W, H;
            public readonly RenderTexture Rt; public readonly Camera Cam; public readonly Canvas Canvas; public readonly RectTransform Racine;
            private readonly GameObject camGo, canGo;
            public Banc(int largeur, int hauteur)
            {
                W = largeur; H = hauteur;
                Rt = new RenderTexture(W, H, 24, RenderTextureFormat.ARGB32);
                camGo = new GameObject("dc_cam"); Cam = camGo.AddComponent<Camera>();
                Cam.targetTexture = Rt; Cam.clearFlags = CameraClearFlags.SolidColor; Cam.backgroundColor = Color.black;
                Cam.orthographic = true; Cam.enabled = false;
                canGo = new GameObject("dc_canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
                Canvas = canGo.GetComponent<Canvas>(); Canvas.renderMode = RenderMode.ScreenSpaceCamera; Canvas.worldCamera = Cam;
                CanvasScaler sc = canGo.GetComponent<CanvasScaler>();
                sc.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
                sc.scaleFactor = W / 1280f;   // le canvas du shell fait 1280 unités de large : K = 1280/300 par px CSS
                var r = new GameObject("Racine", typeof(RectTransform));
                r.transform.SetParent(canGo.transform, false);
                Racine = (RectTransform)r.transform;
                Racine.anchorMin = Vector2.zero; Racine.anchorMax = Vector2.one; Racine.offsetMin = Vector2.zero; Racine.offsetMax = Vector2.zero;
            }
            public Texture2D Rendre()
            {
                Canvas.ForceUpdateCanvases(); Cam.Render();
                RenderTexture avant = RenderTexture.active; RenderTexture.active = Rt;
                var t = new Texture2D(W, H, TextureFormat.RGB24, false);
                t.ReadPixels(new Rect(0, 0, W, H), 0, 0); t.Apply(); RenderTexture.active = avant;
                return t;
            }
            /// <summary>Le pixel (origine en BAS) du point (`fx`, `fy` ∈ [0, 1]) du rect `r`.</summary>
            public Vector2Int Pixel(RectTransform r, float fx, float fy)
            {
                var c = (RectTransform)Canvas.transform;
                Vector3 monde = r.TransformPoint(new Vector3(r.rect.xMin + fx * r.rect.width, r.rect.yMin + fy * r.rect.height, 0f));
                Vector3 p = c.InverseTransformPoint(monde);
                return new Vector2Int(Mathf.FloorToInt((p.x - c.rect.xMin) / c.rect.width * W), Mathf.FloorToInt((p.y - c.rect.yMin) / c.rect.height * H));
            }
            public void Dispose()
            {
                Object.DestroyImmediate(canGo); Object.DestroyImmediate(camGo);
                Rt.Release(); Object.DestroyImmediate(Rt);
            }
        }

        private static float PxCss(float css) => css * 1280f / 300f;

        private static HlCardDto Carte(bool structurelle = false) =>
            new HlCardDto { card_id = "carte-du-banc", decision_type_key = "AUTONOMY_REPORTS_PENDING", impact_bucket = "moderate", urgency_bucket = "elevated", structural = structurelle,
                           options = new[] { new DecisionOptionDto { label = "hl.option.autonomy_reports.review_now", projected_consequence = "hl.option.autonomy_reports.review_now.projected_consequence" } } };

        /// <summary>La carte à DEUX gestes (O21) : la ligne « laisser » entre la note et la plaque.</summary>
        private static HlCardDto CarteADeuxGestes()
        {
            HlCardDto c = Carte();
            c.decision_type_key = "DAMAGED_BUILDING_REPAIR";
            c.options = new[] { new DecisionOptionDto { label = "hl.option.damaged_building.repair_via_queue" }, new DecisionOptionDto { label = "hl.option.damaged_building.leave_damaged" } };
            return c;
        }

        /// <summary>Monte ⑤ sous la racine du banc (le patron de `DecorDeScenePlayModeTests.D4j`), y affiche une carte (ou le sabot si `avecCarte` est faux) et laisse la mise en page se poser.</summary>
        private IEnumerator Monter(Banc banc, Action<DecisionDetailScreenController> pret, bool avecCarte = true, HlCardDto carte = null)
        {
            ecranGo = new GameObject("EcranDecision", typeof(RectTransform));
            ecranGo.transform.SetParent(banc.Racine, false);
            RectTransform rt = (RectTransform)ecranGo.transform;
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            DecisionDetailScreenController ecran = ecranGo.AddComponent<DecisionDetailScreenController>();
            ecran.Afficher(avecCarte ? carte ?? Carte() : null, new StructuralBudgetDto { used = 0, cap_reached = false });
            yield return Stabiliser();
            pret(ecran);
        }

        /// <summary>Quelques images : `PileDeDecision` relit ses insets en `LateUpdate`, la mise en page se rejoue, le support suit — puis on force la dernière passe.</summary>
        private static IEnumerator Stabiliser()
        {
            for (int i = 0; i < 4; i++) { yield return null; Canvas.ForceUpdateCanvases(); }
        }

        private static Transform Sous(DecisionDetailScreenController e, string chemin)
        {
            Transform t = e.transform.Find(chemin);
            Assert.IsNotNull(t, "absent de ⑤ : " + chemin);
            return t;
        }

        /// <summary>Le rect de `r` dans le repère LOCAL de `repere` (la carte, inclinée, sert de repère à tout ce qu'elle porte : la rotation s'annule).</summary>
        private static Rect Dans(RectTransform repere, RectTransform r)
        {
            var c = new Vector3[4]; r.GetWorldCorners(c);
            float x0 = float.MaxValue, y0 = float.MaxValue, x1 = float.MinValue, y1 = float.MinValue;
            foreach (Vector3 w in c)
            {
                Vector3 l = repere.InverseTransformPoint(w);
                x0 = Mathf.Min(x0, l.x); y0 = Mathf.Min(y0, l.y); x1 = Mathf.Max(x1, l.x); y1 = Mathf.Max(y1, l.y);
            }
            return new Rect(x0, y0, x1 - x0, y1 - y0);
        }

        private static Rect Monde(RectTransform r)
        {
            var c = new Vector3[4]; r.GetWorldCorners(c);
            return new Rect(c[0].x, c[0].y, c[2].x - c[0].x, c[2].y - c[0].y);
        }

        // ═══ F13 (a) + (b) + (e) — la géométrie de la carte ══════════════════════════════════════════════════════════

        [UnityTest]
        [Category("DecisionCarte")]
        public IEnumerator F13a_LaCarteEstUnPortrait_176Css_PlancherDe212()
        {
            var banc = new Banc(540, 960);
            try
            {
                DecisionDetailScreenController e = null;
                yield return Monter(banc, x => e = x);
                RectTransform carte = e.CarteRect;
                Assert.AreEqual(PxCss(176f), carte.rect.width, 1.5f, "la carte a SA largeur : 176 CSS (`.carte-or{width:176px}`), pas toute la largeur que le jeton laisse");
                Assert.GreaterOrEqual(carte.rect.height, PxCss(212f) - 1f, "le plancher `min-height:212px`");
                Assert.Less(carte.rect.width / carte.rect.height, 1f, $"PORTRAIT (L/H < 1) : {carte.rect.width:0}×{carte.rect.height:0} — le jeu la rendait en paysage 702×330 (L/H = 2,13)");
                // la table est CENTRÉE : la carte + le jeton (64 CSS) + l'écart (14 CSS) tiennent au milieu de la pile
                RectTransform table = (RectTransform)Sous(e, "Fenetre/Defile/Pile/TableDeJeu");
                RectTransform jeton = (RectTransform)Sous(e, "Fenetre/Defile/Pile/TableDeJeu/JetonStruct");
                Rect rt = Dans(table, table), rc = Dans(table, carte), rj = Dans(table, jeton);
                float gaucheLibre = Mathf.Min(rc.xMin, rj.xMin) - rt.xMin, droiteLibre = rt.xMax - Mathf.Max(rc.xMax, rj.xMax);
                Assert.AreEqual(gaucheLibre, droiteLibre, PxCss(6f), $"la table de jeu est centrée (marge gauche {gaucheLibre:0}, droite {droiteLibre:0})");
            }
            finally { banc.Dispose(); }
        }

        [UnityTest]
        [Category("DecisionCarte")]
        public IEnumerator F13b_PorteeEtUrgence_SontDesColonnes_AuxDeuxBords_SousUnFiletPose()
        {
            var banc = new Banc(540, 960);
            try
            {
                DecisionDetailScreenController e = null;
                yield return Monter(banc, x => e = x);
                RectTransform carte = e.CarteRect;
                const string bandes = "Fenetre/Defile/Pile/TableDeJeu/CarteDuJour/Bandes";
                RectTransform portee = (RectTransform)Sous(e, bandes + "/BandePortée"), urgence = (RectTransform)Sous(e, bandes + "/BandeUrgence");
                foreach (RectTransform col in new[] { portee, urgence })
                {
                    Rect lib = Dans(carte, (RectTransform)col.Find("Lib")), pips = Dans(carte, (RectTransform)col.Find("Pips")), val = Dans(carte, (RectTransform)col.Find("Val"));
                    Assert.Greater(lib.center.y, pips.center.y + 1f, col.name + " : le libellé est AU-DESSUS des pips (colonne), pas à leur gauche");
                    Assert.Greater(pips.center.y, val.center.y + 1f, col.name + " : les pips sont AU-DESSUS de la valeur");
                    Assert.AreEqual(lib.center.x, pips.center.x, 2f, col.name + " : libellé et pips sont centrés l'un sur l'autre");
                    Assert.AreEqual(val.center.x, pips.center.x, 2f, col.name + " : valeur et pips sont centrés l'un sur l'autre");
                }
                Rect rp = Dans(carte, portee), ru = Dans(carte, urgence), rb = Dans(carte, (RectTransform)Sous(e, bandes));
                Assert.Less(rp.xMax, ru.xMin, "PORTÉE à gauche, URGENCE à droite : côte à côte, pas empilées");
                Assert.AreEqual(rp.center.y, ru.center.y, PxCss(3f), "les deux colonnes sont sur la même rangée");
                Assert.AreEqual(rb.xMin, rp.xMin, 2f, "`justify-content:space-between` : la 1ʳᵉ colonne touche le bord gauche de la rangée…");
                Assert.AreEqual(rb.xMax, ru.xMax, 2f, "… la 2ᵉ le bord droit");
                // le filet haut est POSÉ par `Filets` (garde D6b : jamais un Image à la main), sur le bord HAUT de la rangée
                Transform filets = Sous(e, bandes + "/" + Filets.NomConteneur);
                Assert.IsNotNull(filets.GetComponent<FiletsPoses>(), "le conteneur de filets est celui de `Filets.Poser`");
                RectTransform haut = (RectTransform)filets.Find("Haut");
                Assert.IsNotNull(haut, "le filet `border-top` de `.bandes`");
                Assert.AreEqual(rb.yMax, Dans(carte, haut).yMax, 1.5f, "le filet est au HAUT de la rangée");
            }
            finally { banc.Dispose(); }
        }

        [UnityTest]
        [Category("DecisionCarte")]
        public IEnumerator F13e_LeTitre_EstEnGras_CentreDansLaCarte()
        {
            var banc = new Banc(540, 960);
            try
            {
                DecisionDetailScreenController e = null;
                yield return Monter(banc, x => e = x);
                TextMeshProUGUI titre = Sous(e, "Fenetre/Defile/Pile/TableDeJeu/CarteDuJour/Titre").GetComponent<TextMeshProUGUI>();
                Assert.IsTrue((titre.fontStyle & FontStyles.Bold) != 0, "`font-weight:700`");
                Assert.AreEqual(TextAlignmentOptions.Center, titre.alignment, "centré horizontalement ET verticalement dans sa boîte élastique");
                RectTransform carte = e.CarteRect;
                Rect rt = Dans(carte, titre.rectTransform);
                Assert.AreEqual(carte.rect.center.x, rt.center.x, PxCss(4f), "le titre est centré en largeur dans la carte");
                Assert.Greater(rt.height, PxCss(30f), "la boîte du titre est ÉLASTIQUE (`margin:auto`) : elle prend ce que le plancher de la carte laisse");
            }
            finally { banc.Dispose(); }
        }

        // ═══ F13 (c) — le cachet de cire : l'EFFET, sur les pixels ══════════════════════════════════════════════════

        private static int RougeVif(Texture2D t, int x0, int y0, int x1, int y1)
        {
            int n = 0;
            for (int x = Mathf.Max(0, x0); x <= Mathf.Min(t.width - 1, x1); x++)
                for (int y = Mathf.Max(0, y0); y <= Mathf.Min(t.height - 1, y1); y++)
                {
                    Color32 c = t.GetPixel(x, y);
                    if (c.r > 170 && c.g < 70 && c.b < 60) n++;   // la définition du juge : R > 170, G < 70, B < 60 (maquette : 307 px)
                }
            return n;
        }

        [UnityTest]
        [Category("DecisionCarte")]
        public IEnumerator F13c_LeCachetDeCire_RougeVif_RendeSurLesPixels_ADeborderDuCoin()
        {
            var banc = new Banc(540, 960);
            Texture2D t = null;
            try
            {
                DecisionDetailScreenController e = null;
                yield return Monter(banc, x => e = x);
                t = banc.Rendre();
                RectTransform cachet = (RectTransform)Sous(e, "Fenetre/Defile/Pile/TableDeJeu/CarteDuJour/CachetDeCire");
                Vector2Int[] coins = { banc.Pixel(cachet, 0f, 0f), banc.Pixel(cachet, 1f, 0f), banc.Pixel(cachet, 0f, 1f), banc.Pixel(cachet, 1f, 1f) };
                int x0 = int.MaxValue, y0 = int.MaxValue, x1 = int.MinValue, y1 = int.MinValue;
                foreach (Vector2Int c in coins) { x0 = Mathf.Min(x0, c.x); y0 = Mathf.Min(y0, c.y); x1 = Mathf.Max(x1, c.x); y1 = Mathf.Max(y1, c.y); }
                int rouge = RougeVif(t, x0, y0, x1, y1);
                Assert.GreaterOrEqual(rouge, 150, $"le cachet rendu a du rouge vif ({rouge} px ; 0 avant F13 : « un réglage valide et non nul peut ne produire AUCUN pixel »)");

                // contrôle négatif : le reste de la carte (encre rouge brique, crème, or) n'a PAS de rouge vif — le seuil discrimine
                RectTransform titre = (RectTransform)Sous(e, "Fenetre/Defile/Pile/TableDeJeu/CarteDuJour/Titre");
                Vector2Int a = banc.Pixel(titre, 0f, 0f), b = banc.Pixel(titre, 1f, 1f);
                Assert.AreEqual(0, RougeVif(t, Mathf.Min(a.x, b.x), Mathf.Min(a.y, b.y), Mathf.Max(a.x, b.x), Mathf.Max(a.y, b.y)), "contrôle : aucun rouge vif dans la boîte du titre");

                // il DÉBORDE du coin : son centre est à 8 CSS DEDANS du bord droit, à 4 CSS SOUS le bord haut, et sa moitié extérieure dépasse du haut
                RectTransform carte = e.CarteRect;
                Rect rc = Dans(carte, cachet);
                Assert.AreEqual(carte.rect.xMax - PxCss(8f), rc.center.x, PxCss(2f), "centre à 8 CSS du bord droit");
                Assert.AreEqual(carte.rect.yMax - PxCss(4f), rc.center.y, PxCss(2f), "centre à 4 CSS sous le bord haut");
                Assert.Greater(rc.yMax, carte.rect.yMax + PxCss(10f), "il se pose à cheval sur le bord : son haut dépasse la carte (`top:-14px`)");
                // le glyphe « ♦ » or est posé sur le cachet
                TextMeshProUGUI glyphe = cachet.Find("Glyphe").GetComponent<TextMeshProUGUI>();
                Assert.AreEqual(DesignTokens.Current.hudMoneyGold, glyphe.color, "le « ♦ » est d'or vif (jeton hudMoneyGold)");
            }
            finally { if (t != null) Object.DestroyImmediate(t); banc.Dispose(); }
        }

        // ═══ F13 (d) — le jeton moleté : l'alternance de la couronne ════════════════════════════════════════════════

        /// <summary>Le nombre de FRANCHISSEMENTS (tiret ↔ vide) d'une couronne de rayon `rayon` du sprite `s` : un SAUT local de luminance (> 0,03 entre deux échantillons à 1,5 px d'arc), les pixels
        /// consécutifs d'un même bord comptés pour un. Un dégradé lisse ne saute pas ; un bord de tiret saute de 0,14 à 0,5. (Un seuil à mi-course des extrêmes serait faussé par le dégradé du fond.)</summary>
        private static int Franchissements(Sprite s, float rayon)
        {
            Texture2D tex = s.texture;
            float c = tex.width / 2f;
            int pas = Mathf.Max(8, Mathf.RoundToInt(2f * Mathf.PI * rayon / 1.5f));
            float precedent = 0f;
            int n = 0;
            bool enSaut = false;
            for (int i = 0; i <= pas; i++)
            {
                float a = 2f * Mathf.PI * i / pas;
                float lum = tex.GetPixel(Mathf.FloorToInt(c + rayon * Mathf.Cos(a)), Mathf.FloorToInt(c + rayon * Mathf.Sin(a))).grayscale;
                bool saut = i > 0 && Mathf.Abs(lum - precedent) > 0.03f;
                if (saut && !enSaut) n++;
                enSaut = saut;
                precedent = lum;
            }
            return n;
        }

        [Test]
        [Category("DecisionCarte")]
        public void F13d_DisqueMolete_LaCouronneAlterneTiretEtVide_UnDisquePlatNon()
        {
            const int d = 180;
            const float bordure = 8f, periode = 40f, fraction = 0.6f;
            var arrets = new[] { (0f, Color.white), (1f, Color.white) };   // un fond UNI : seule l'alternance des tirets fait varier la couronne
            Sprite molete = ProceduralUI.DisqueMolete(d, new Vector2(0.4f, 0.32f), arrets, 12f, Color.yellow, bordure, periode, fraction, Color.black, 0.5f);
            Sprite sansTiret = ProceduralUI.DisqueMolete(d, new Vector2(0.4f, 0.32f), arrets, 12f, Color.yellow, bordure, periode, fraction, Color.black, 0f);
            float rayonDesTirets = d / 2f - bordure / 2f;
            int n = ProceduralUI.NombreDeTirets(d, bordure, periode);
            Assert.GreaterOrEqual(n, 10, "assez de tirets pour que le test discrimine");
            int vus = Franchissements(molete, rayonDesTirets);
            Assert.That(vus, Is.InRange(2 * n - 2, 2 * n + 2), $"la couronne alterne {n} tirets ⇒ ≈ {2 * n} franchissements (vus : {vus})");
            Assert.AreEqual(0, Franchissements(sansTiret, rayonDesTirets), "CONTRÔLE : à opacité nulle le bord est lisse — un disque plat n'alterne pas (le défaut mesuré : 1,25 d'écart-type)");
            Assert.AreEqual(0, Franchissements(molete, d / 2f - bordure - 4f), "en deçà de la bordure (sur la tranche) il n'y a pas de moletage");
        }

        [UnityTest]
        [Category("DecisionCarte")]
        public IEnumerator F13d_LeJetonDeCinq_EstMolete_LaTrancheDoreEstLa()
        {
            var banc = new Banc(540, 960);
            try
            {
                DecisionDetailScreenController e = null;
                yield return Monter(banc, x => e = x);
                Image piece = Sous(e, "Fenetre/Defile/Pile/TableDeJeu/JetonStruct/Jeton/Piece").GetComponent<Image>();
                Assert.IsNotNull(piece.sprite, "la pièce a son sprite");
                float d = piece.sprite.texture.width, bordure = PxCss(2f);
                int n = ProceduralUI.NombreDeTirets(d, bordure, PxCss(10f));
                int vus = Franchissements(piece.sprite, d / 2f - bordure / 2f);
                Assert.That(vus, Is.InRange(2 * n - 2, 2 * n + 2), $"le jeton de ⑤ est moleté : {n} tirets ⇒ ≈ {2 * n} franchissements (vus : {vus})");
                Assert.Greater(vus, 20, "au moins une vingtaine de crans — pas un contour continu");
                // la tranche dorée (`inset 0 0 0 3px #b08d3e`) est sous le moletage : le pixel à mi-épaisseur de la tranche est de ce laiton
                Texture2D tex = piece.sprite.texture;
                float rt = d / 2f - bordure - PxCss(1.5f);
                Color c = tex.GetPixel(Mathf.FloorToInt(d / 2f + rt), Mathf.FloorToInt(d / 2f));
                Color laiton = DesignTokens.Current.hudHairlineGold;
                Assert.LessOrEqual(Mathf.Max(Mathf.Abs(c.r - laiton.r), Mathf.Abs(c.g - laiton.g), Mathf.Abs(c.b - laiton.b)) * 255f, 4f,
                    $"la tranche est le laiton du jeton (vu {c})");
            }
            finally { banc.Dispose(); }
        }

        // ═══ F12 — le feutre épouse le contenu ; ce qui dépasse défile ════════════════════════════════════════════

        /// <summary>La part de feutre VIDE au-dessus du contenu : (haut du feutre − haut du contenu) / hauteur du feutre, dans le repère du banc. Le contenu le plus haut est l'EYEBROW (`.grave`, posé
        /// SUR le feutre au-dessus de la table depuis ⑤ F4) quand il est actif, sinon la carte (inclinée : son coin le plus haut). Mesurer jusqu'à la carte comptait l'eyebrow — du contenu — comme du
        /// vide (run du 09/10 : 8,5 % contre 2 % avant que l'eyebrow ne quitte la carte). Maquette : 3 (filet) + 10 (padding) + 4 (marge de `.grave`) = 17 CSS sur ≈ 262 ⇒ ≈ 6,5 % jusqu'à l'eyebrow.</summary>
        private static float PartDeFeutreVide(Banc banc, DecisionDetailScreenController e, out float hauteurFeutre)
        {
            DecorPose pose = e.GetComponentInChildren<DecorPose>(true);
            Rect feutre = Dans(banc.Racine, pose.Support), carte = Dans(banc.Racine, e.CarteRect);
            hauteurFeutre = feutre.height;
            float hautDuContenu = carte.yMax;
            Transform grave = e.transform.Find("Fenetre/Defile/Pile/Grave");
            if (grave != null && grave.gameObject.activeInHierarchy) hautDuContenu = Mathf.Max(hautDuContenu, Dans(banc.Racine, (RectTransform)grave).yMax);
            return (feutre.yMax - hautDuContenu) / feutre.height;
        }

        [UnityTest]
        [Category("DecisionCarte")]
        public IEnumerator F12_LeFeutreEpouseLeContenu_AuxHauteursDeBanc_LeVideAuDessusDeLaCarteEstPetit()
        {
            foreach (int hauteur in new[] { 960, 1200 })   // 9:16 (≈ 1080×1920) et 9:20 (≈ 1080×2400)
            {
                var banc = new Banc(540, hauteur);
                try
                {
                    DecisionDetailScreenController e = null;
                    yield return Monter(banc, x => e = x);
                    PileDeDecision pile = e.LaPile;
                    Assert.IsFalse(pile.Deborde, $"{hauteur} : prémisse — le contenu TIENT dans la fenêtre ({pile.HauteurPreferee:0} pour {pile.HauteurDeLaFenetre:0})");
                    float vide = PartDeFeutreVide(banc, e, out float hFeutre);
                    Assert.Less(vide, 0.08f, $"{hauteur} : {vide:P1} de feutre vide au-dessus du contenu (maquette ≈ 6,5 % jusqu'à l'eyebrow ; le jeu : 55 % avec le support ancré à 34 %)");
                    Assert.Greater(vide, -0.001f, $"{hauteur} : la carte ne dépasse pas le haut du feutre ({vide:P1})");
                    // le haut du feutre calculé EST le haut de la pile mesurée
                    RectTransform pileRt = (RectTransform)Sous(e, "Fenetre/Defile/Pile");
                    float hautPile = banc.Racine.rect.yMax - Dans(banc.Racine, pileRt).yMax;
                    Assert.AreEqual(hautPile, pile.HautDuFeutre, 2f, $"{hauteur} : le feutre commence où la pile commence");
                    // ancré par des OFFSETS : pleine hauteur d'ancres, jamais `1 − Bande` (une fraction)
                    DecorPose pose = e.GetComponentInChildren<DecorPose>(true);
                    Assert.AreEqual(1f, pose.Support.anchorMax.y, 1e-4f, $"{hauteur} : le support n'est plus ancré à une fraction de la hauteur");
                    Assert.AreEqual(0f, pose.Support.anchorMin.y, 1e-4f);
                    Assert.Less(hFeutre, banc.Racine.rect.height, $"{hauteur} : le feutre ne couvre pas tout l'écran (la scène reste visible en haut)");
                }
                finally { banc.Dispose(); }
                if (ecranGo != null) { Object.DestroyImmediate(ecranGo); ecranGo = null; }
            }
        }

        [UnityTest]
        [Category("DecisionCarte")]
        public IEnumerator F12_LeHautDuFeutreSuitLaHauteurDuContenu_PasUneFraction()
        {
            var banc = new Banc(540, 960);
            try
            {
                DecisionDetailScreenController e = null;
                yield return Monter(banc, x => e = x);
                float avecCarte = e.LaPile.HautDuFeutre, prefAvec = e.LaPile.HauteurPreferee;
                // la carte se retire (le sabot) : le contenu rétrécit, le feutre se RABAISSE de la différence — une fraction fixe ne bougerait pas
                e.Afficher(null, new StructuralBudgetDto { used = 0, cap_reached = false });
                yield return Stabiliser();
                float sansCarte = e.LaPile.HautDuFeutre, prefSans = e.LaPile.HauteurPreferee;
                Assert.Less(prefSans, prefAvec - PxCss(100f), "prémisse : le contenu a rétréci");
                Assert.AreEqual(prefAvec - prefSans, sansCarte - avecCarte, 2f, "le haut du feutre descend exactement de ce que le contenu a perdu");
            }
            finally { banc.Dispose(); }
        }

        [UnityTest]
        [Category("DecisionCarte")]
        public IEnumerator F12_ContenuDansSonPanneau_JamaisTranche_NiImprimeSurLeReste_ADefilementAtteignable()
        {
            // le patron de `ScreenB7G1` (㊴) : (a) une fenêtre DÉFILANTE sur un contenu qui épouse ses enfants, (b) aucun texte écrasé sous sa hauteur préférée, (c) rien n'est imprimé sur autre
            // chose, (d) sous une fenêtre volontairement trop BASSE, le contenu défile et sa dernière ligne est ATTEIGNABLE.
            MafiaCleanCity.I18n.I18nCatalog.ChargerPourTest("fr", new Dictionary<string, string>
                { { "hl.option.autonomy_reports.review_now.projected_consequence", "Vous ouvrez les rapports : chaque point attend votre choix, rien n’est tranché à votre place." } });
            foreach (var (hauteur, deux) in new[] { (960, false), (480, false), (960, true) })   // 480 px ≈ 1138 unités : plus bas que la pile
            {
                var banc = new Banc(540, hauteur);
                try
                {
                    DecisionDetailScreenController e = null;
                    yield return Monter(banc, x => e = x, carte: deux ? CarteADeuxGestes() : null);
                    string ou = $"{hauteur} px{(deux ? ", deux gestes" : "")} : ";
                    ListeDefilante fen = e.FenetreDefilante;
                    RectTransform fenetre = (RectTransform)Sous(e, "Fenetre"), defile = (RectTransform)Sous(e, "Fenetre/Defile"), pile = (RectTransform)Sous(e, "Fenetre/Defile/Pile");
                    Assert.IsNotNull(fen, ou + "⑤ n'a pas de ListeDefilante");
                    Assert.AreSame(fenetre, fen.Defilement.viewport, ou + "la fenêtre est `Fenetre`");
                    Assert.AreSame(defile, fen.Defilement.content, ou + "le contenu défilant est `Defile`");
                    Assert.IsNotNull(fenetre.GetComponent<RectMask2D>(), ou + "la fenêtre est masquée (RectMask2D) — sous ListeDefilante, donc dans la garde de classe");

                    // (b) aucun texte écrasé sous sa hauteur préférée
                    foreach (TextMeshProUGUI tx in pile.GetComponentsInChildren<TextMeshProUGUI>(false))
                    {
                        tx.ForceMeshUpdate();
                        Assert.LessOrEqual(tx.preferredHeight, tx.rectTransform.rect.height + 1f,
                            ou + $"« {tx.text} » ({tx.name}) est écrasé : il lui faut {tx.preferredHeight:0.#}, il a {tx.rectTransform.rect.height:0.#}");
                    }
                    // (c) la pile est DANS son contenu défilant, et chaque bloc est dans la pile et SOUS le précédent
                    Rect rd = Monde(defile), rp = Monde(pile);
                    Assert.GreaterOrEqual(rp.yMin, rd.yMin - 0.5f, ou + "la pile sort sous son contenu défilant");
                    Assert.LessOrEqual(rp.yMax, rd.yMax + 0.5f, ou + "la pile sort au-dessus de son contenu défilant");
                    Rect table = Monde((RectTransform)pile.Find("TableDeJeu")), note = Monde((RectTransform)pile.Find("NoteZinc")), tampon = Monde((RectTransform)pile.Find("Tampon"));
                    if (pile.Find("NoteZinc").gameObject.activeSelf)   // série 6 : la note ne se montre que pour une structurelle ou un refus
                    {
                        Assert.LessOrEqual(note.yMax, table.yMin + 0.5f, ou + "la note recouvre la table de jeu");
                        Assert.LessOrEqual(tampon.yMax, note.yMin + 0.5f, ou + "le tampon recouvre la note");
                    }
                    else Assert.LessOrEqual(tampon.yMax, table.yMin + 0.5f, ou + "le tampon recouvre la table de jeu");
                    Assert.AreEqual(deux, pile.Find("Laisser").gameObject.activeSelf, ou + "prémisse : « laisser » ne se montre qu'à deux gestes");
                    if (deux)
                    {
                        Rect laisser = Monde((RectTransform)pile.Find("Laisser"));
                        Assert.LessOrEqual(laisser.yMax, table.yMin + 0.5f, ou + "« laisser » recouvre la table de jeu");
                        Assert.LessOrEqual(tampon.yMax, laisser.yMin + 0.5f, ou + "la plaque recouvre « laisser »");
                    }
                    foreach (RectTransform enfant in pile)
                        if (enfant.gameObject.activeSelf && !(enfant.TryGetComponent(out LayoutElement hors) && hors.ignoreLayout))   // l'ombre du tapis déborde par construction
                        {
                            Rect re = Monde(enfant);
                            Assert.GreaterOrEqual(re.yMin, rp.yMin - 0.5f, ou + enfant.name + " sort sous la pile");
                            Assert.LessOrEqual(re.yMax, rp.yMax + 0.5f, ou + enfant.name + " sort au-dessus de la pile");
                        }

                    if (hauteur == 960)
                    {
                        Assert.IsFalse(e.LaPile.Deborde, ou + "prémisse : à 9:16 le contenu tient — rien ne défile");
                        continue;
                    }

                    // (d) fenêtre trop BASSE : le contenu défile, le fondu le dit, la dernière ligne est atteignable, le haut aussi
                    fen.Rafraichir();
                    Assert.IsTrue(e.LaPile.Deborde, ou + "prémisse : la pile dépasse la fenêtre");
                    Assert.IsTrue(fen.ContenuDepasse, ou + "le contenu doit se dire « il y a une suite »");
                    DecorPose pose = e.GetComponentInChildren<DecorPose>(true);
                    Assert.AreEqual(ShellChrome.TopInsetPx, e.LaPile.HautDuFeutre, 1f, ou + "le feutre couvre toute la fenêtre quand le contenu déborde");
                    Assert.AreEqual(0f, pose.Support.anchorMin.y, 1e-4f);
                    TextMeshProUGUI derniere = Sous(e, "Fenetre/Defile/Pile/Tampon/Sous").GetComponent<TextMeshProUGUI>();
                    fen.Defilement.verticalNormalizedPosition = 0f;
                    Canvas.ForceUpdateCanvases(); fen.Rafraichir();
                    Assert.GreaterOrEqual(Monde(derniere.rectTransform).yMin, Monde(fenetre).yMin - 1f, ou + "la dernière ligne reste sous la fenêtre au bout de la course (inatteignable)");
                    fen.Defilement.verticalNormalizedPosition = 1f;
                    Canvas.ForceUpdateCanvases(); fen.Rafraichir();
                    Assert.LessOrEqual(Monde(pile).yMax, Monde(fenetre).yMax + 1f, ou + "le HAUT de la pile (la carte) est atteignable aussi");
                    Assert.IsTrue(fen.Defilement.GetComponent<Image>().raycastTarget, ou + "la fenêtre reçoit le geste quand le contenu défile");
                }
                finally { banc.Dispose(); }
                if (ecranGo != null) { Object.DestroyImmediate(ecranGo); ecranGo = null; }
            }
        }

        // ═══ F7 + F8 — le geste principal est la `.plaque-laiton`, le tapis a son liseré d'or : l'EFFET, sur les pixels ═══════════════════

        /// <summary>La médiane (par canal) des pixels du rect `r` entre (`fx0`, `fy0`) et (`fx1`, `fy1`) — fractions du rect, origine en BAS.</summary>
        private static (int r, int g, int b) Mediane(Banc banc, Texture2D t, RectTransform r, float fx0, float fx1, float fy0, float fy1)
        {
            Vector2Int a = banc.Pixel(r, fx0, fy0), b = banc.Pixel(r, fx1, fy1);
            var rs = new List<int>(); var gs = new List<int>(); var bs = new List<int>();
            for (int x = Mathf.Min(a.x, b.x); x <= Mathf.Max(a.x, b.x); x++)
                for (int y = Mathf.Min(a.y, b.y); y <= Mathf.Max(a.y, b.y); y++)
                {
                    Color32 c = t.GetPixel(x, y);
                    rs.Add(c.r); gs.Add(c.g); bs.Add(c.b);
                }
            Assert.Greater(rs.Count, 0, "la fenêtre d'échantillonnage est vide");
            rs.Sort(); gs.Sort(); bs.Sort();
            return (rs[rs.Count / 2], gs[gs.Count / 2], bs[bs.Count / 2]);
        }

        private static float Ecart((int r, int g, int b) c, int r, int g, int b) =>
            Mathf.Max(Mathf.Abs(c.r - r), Mathf.Max(Mathf.Abs(c.g - g), Mathf.Abs(c.b - b)));

        [UnityTest]
        [Category("DecisionCarte")]
        public IEnumerator F7_LeGestePrincipal_EstLaPlaqueLaiton_OrAuMilieu_EncreSombre_RenduSurLesPixels()
        {
            // la plaque à DEUX lignes, comme en jeu : sans conséquence servie elle n'en aurait qu'une, et les bandes mesurées plus bas viseraient autre chose
            MafiaCleanCity.I18n.I18nCatalog.ChargerPourTest("fr", new Dictionary<string, string>
                { { "hl.option.autonomy_reports.review_now.projected_consequence", "Vous ouvrez les rapports : chaque point attend votre choix, rien n’est tranché à votre place." } });
            var banc = new Banc(540, 960);
            Texture2D t = null;
            try
            {
                DecisionDetailScreenController e = null;
                yield return Monter(banc, x => e = x);
                Assert.IsFalse(e.LaPile.Deborde, "prémisse : à 9:16 le geste est dans la fenêtre");
                t = banc.Rendre();
                RectTransform plaque = (RectTransform)Sous(e, "Fenetre/Defile/Pile/Tampon");
                // le remplissage médian : la bande GAUCHE de la plaque (hors texte), à la hauteur du palier médian (55 % depuis le haut) — la maquette : (173,138,60), le palier #b08d3e = (176,141,62)
                var med = Mediane(banc, t, plaque, 0.03f, 0.08f, 0.40f, 0.50f);
                Assert.LessOrEqual(Ecart(med, 173, 138, 60), 8f, $"le remplissage médian du geste est de l'OR (173,138,60) ± 8 : vu {med}");
                // le dégradé a ses trois paliers : plus clair en haut, plus sombre en bas
                var haut = Mediane(banc, t, plaque, 0.03f, 0.08f, 0.78f, 0.85f);
                var bas = Mediane(banc, t, plaque, 0.03f, 0.08f, 0.15f, 0.22f);
                Assert.Greater(haut.r, med.r + 15, $"le haut de la plaque est plus clair (#e8c87a → #b08d3e) : haut {haut}, milieu {med}");
                Assert.Less(bas.r, med.r - 10, $"le bas de la plaque est plus sombre (#b08d3e → #8a6a22) : bas {bas}, milieu {med}");
                // CONTRÔLE POSITIF de l'instrument : sur le papier de la carte (dégradé, ici ≈ (234,221,187)) la même médiane lit du CRÈME — et la plaque n'en est pas (la plaque crème de la série 4 : (216,202,167))
                var creme = Mediane(banc, t, e.CarteRect, 0.035f, 0.055f, 0.40f, 0.50f);
                Assert.LessOrEqual(Ecart(creme, 234, 221, 187), 8f, $"contrôle positif : la médiane lit le papier de la carte (dégradé `#fbf3dc → #e6d8b3 60 %`, t≈0,485 à ce point : 234,221,187 ; vu {creme})");
                Assert.Greater(Ecart(med, 216, 202, 167), 40f, "le geste n'est PLUS la plaque crème de la série 4");
                // l'encre sombre : des pixels d'encre (#3a2a0a) dans le libellé ; aucun dans la bande de fond
                RectTransform lib = (RectTransform)Sous(e, "Fenetre/Defile/Pile/Tampon/Lib");
                Vector2Int a = banc.Pixel(lib, 0f, 0f), b = banc.Pixel(lib, 1f, 1f);
                int Sombres(int x0, int y0, int x1, int y1)
                {
                    int n = 0;
                    for (int x = Mathf.Min(x0, x1); x <= Mathf.Max(x0, x1); x++)
                        for (int y = Mathf.Min(y0, y1); y <= Mathf.Max(y0, y1); y++)
                        {
                            Color32 c = t.GetPixel(x, y);
                            if (Mathf.Max(c.r, Mathf.Max(c.g, c.b)) < 100) n++;
                        }
                    return n;
                }
                Assert.GreaterOrEqual(Sombres(a.x, a.y, b.x, b.y), 40, "le libellé est d'encre SOMBRE (#3a2a0a) sur l'or");
                Vector2Int ba = banc.Pixel(plaque, 0.30f, 0.04f), bb = banc.Pixel(plaque, 0.70f, 0.12f);   // bande HAUTE de la plaque : sous le bord (1 px #6b4a12), au-dessus du libellé (centré en hauteur, espacé : il occupe toute la largeur)
                Assert.AreEqual(0, Sombres(ba.x, ba.y, bb.x, bb.y), "contrôle négatif : la bande de fond, sans texte, n'a aucun pixel d'encre");
                // la structure : le bord 1 px est POSÉ par Filets (recette PlaqueLaiton), AU-DESSUS du dégradé et SOUS les textes ; la plaque masque, le dégradé est maskable
                Transform filets = plaque.Find(Filets.NomConteneur);
                Assert.IsNotNull(filets, "le bord de la plaque est posé par Filets.Poser");
                Assert.IsNotNull(filets.GetComponent<FiletsPoses>());
                Assert.Greater(filets.GetSiblingIndex(), plaque.Find("Degrade").GetSiblingIndex(), "le bord est AU-DESSUS du dégradé");
                Assert.Less(filets.GetSiblingIndex(), lib.GetSiblingIndex(), "le bord est SOUS les textes");
                Assert.IsNotNull(plaque.GetComponent<Mask>(), "les coins vifs du dégradé sont coupés par le rayon 6");
                Assert.IsNotNull(filets.Find("Contour"), "le bord est un contour arrondi (rayon 6)");
            }
            finally { if (t != null) Object.DestroyImmediate(t); banc.Dispose(); }
        }

        [UnityTest]
        [Category("DecisionCarte")]
        public IEnumerator F8_LeTapisDeFeutre_PorteSonLisereDOr_AuDessusDuRadial_RenduSurLesPixels()
        {
            var banc = new Banc(540, 960);
            Texture2D t = null;
            try
            {
                DecisionDetailScreenController e = null;
                yield return Monter(banc, x => e = x);
                t = banc.Rendre();
                RectTransform support = e.GetComponentInChildren<DecorPose>(true).Support;
                // la structure : le conteneur de filets (recette TapisFeutre) est le DERNIER enfant du support — `Filets.Poser` le met en premier, SOUS le radial opaque (invisible)
                Transform filets = support.Find(Filets.NomConteneur);
                Assert.IsNotNull(filets, "le liseré d'or est posé par Filets.Poser sur le support");
                Assert.AreEqual(support.childCount - 1, filets.GetSiblingIndex(), "le liseré est au-dessus du radial : dernier enfant du support");
                Assert.IsNotNull(filets.Find("Haut"), "`border-top` : un trait en HAUT");
                // l'EFFET : « or sur 28/28 colonnes » dans la maquette (176,141,62) — ici, ≥ 20 colonnes sur 28 à 2 px sous le bord haut du feutre
                Color32 laiton = DesignTokens.Current.hudHairlineGold;
                int enOr = 0, enOrLoin = 0;
                for (int i = 0; i < 28; i++)
                {
                    Vector2Int p = banc.Pixel(support, 0.12f + 0.76f * i / 27f, 1f);
                    Color32 c = t.GetPixel(p.x, p.y - 2), loin = t.GetPixel(p.x, p.y - 22);
                    if (Mathf.Max(Mathf.Abs(c.r - laiton.r), Mathf.Max(Mathf.Abs(c.g - laiton.g), Mathf.Abs(c.b - laiton.b))) <= 12) enOr++;
                    if (Mathf.Max(Mathf.Abs(loin.r - laiton.r), Mathf.Max(Mathf.Abs(loin.g - laiton.g), Mathf.Abs(loin.b - laiton.b))) <= 12) enOrLoin++;
                }
                Assert.GreaterOrEqual(enOr, 20, $"le liseré d'or (176,141,62) est RENDU : {enOr}/28 colonnes (le jeu : 1/28 à 2400, 0/28 à 1920 avant F8)");
                Assert.AreEqual(0, enOrLoin, "contrôle négatif : 22 px plus bas c'est le feutre vert, pas de l'or — le seuil discrimine");
            }
            finally { if (t != null) Object.DestroyImmediate(t); banc.Dispose(); }
        }

        // ═══ structurel — la leçon de ㊴ ═════════════════════════════════════════════════════════════════════════════

        /// <summary>« Un `HorizontalLayoutGroup` à `childForceExpandHeight` dans une pile verticale sans `LayoutElement.flexibleHeight = 0` » rend sa hauteur flexible à la pile (la boîte prend tout).</summary>
        private static bool RendSaHauteurALaPile(HorizontalLayoutGroup h)
        {
            if (!h.childForceExpandHeight) return false;
            LayoutElement le = h.GetComponent<LayoutElement>();
            return le == null || le.flexibleHeight != 0f;
        }

        [UnityTest]
        [Category("DecisionCarte")]
        public IEnumerator F12_Structure_LesGraphiquesSontMaskables_ArmesDeLeurCanvasRenderer_AucuneHauteurParFraction()
        {
            var banc = new Banc(540, 960);
            try
            {
                DecisionDetailScreenController e = null;
                yield return Monter(banc, x => e = x);
                Transform fenetre = Sous(e, "Fenetre");
                foreach (Graphic g in fenetre.GetComponentsInChildren<Graphic>(true))
                {
                    Assert.IsNotNull(g.GetComponent<CanvasRenderer>(), g.name + " : un Graphic sans CanvasRenderer ne dessine rien et la console reste muette");
                    Assert.IsInstanceOf<MaskableGraphic>(g, g.name + " : sous un masque, uniquement des MaskableGraphic");
                }
                foreach (HorizontalLayoutGroup h in fenetre.GetComponentsInChildren<HorizontalLayoutGroup>(true))
                    Assert.IsFalse(RendSaHauteurALaPile(h), h.name + " : un groupe horizontal à childForceExpandHeight rend sa hauteur flexible à la pile — LayoutElement.flexibleHeight = 0 l'en empêche");
                // CONTRÔLE POSITIF du prédicat : un groupe qui force sa hauteur, sans LayoutElement, EST vu
                var go = new GameObject("faute", typeof(RectTransform));
                try
                {
                    HorizontalLayoutGroup faute = go.AddComponent<HorizontalLayoutGroup>();
                    faute.childForceExpandHeight = true;
                    Assert.IsTrue(RendSaHauteurALaPile(faute), "contrôle positif : la faute est vue");
                    go.AddComponent<LayoutElement>().flexibleHeight = 0f;
                    Assert.IsFalse(RendSaHauteurALaPile(faute), "contrôle : flexibleHeight = 0 la lève");
                }
                finally { Object.DestroyImmediate(go); }
                // la pile ne se pose pas par une hauteur FIXE : ses hauteurs sont celles de son contenu
                LayoutElement tableLe = Sous(e, "Fenetre/Defile/Pile/TableDeJeu").GetComponent<LayoutElement>();
                Assert.AreEqual(0f, tableLe.flexibleHeight, "la table de jeu ne prend pas de hauteur à la pile");
            }
            finally { banc.Dispose(); }
        }

        // ═══ juge d'ensemble r3 (08/10) — F4 : l'eyebrow sur le feutre ; F5 : le liseré de la carte est or ═══════════════

        /// <summary>F4 — `.grave` (`ecrans-brennar-6.html:243`) est AU-DESSUS de la table, sur le feutre, CENTRÉ, en or vif, en capitales à l'affichage. Le jeu le logeait dans la carte (rouge, calé à gauche).
        /// Mesure du juge (`m10b`) : maquette (241,200,105) x=162..909 centre 535,5 ; jeu (147,64,42) dans la carte, x=136..696.</summary>
        [UnityTest]
        [Category("DecisionCarte")]
        public IEnumerator F4_LEyebrow_EstSurLeFeutre_AuDessusDeLaCarte_Centre_EnOrVif_EnCapitales()
        {
            var banc = new Banc(540, 960);
            Texture2D t = null;
            try
            {
                DecisionDetailScreenController e = null;
                yield return Monter(banc, x => e = x);
                RectTransform carte = e.CarteRect;
                Assert.IsNull(carte.Find("Kicker"), "l'eyebrow n'est plus DANS la carte (rouge brique, 4,47:1 sur la crème)");
                RectTransform pile = (RectTransform)Sous(e, "Fenetre/Defile/Pile");
                TextMeshProUGUI grave = Sous(e, "Fenetre/Defile/Pile/Grave").GetComponent<TextMeshProUGUI>();
                Assert.IsTrue(grave.gameObject.activeInHierarchy, "l'eyebrow se montre quand il y a une carte");
                Assert.IsFalse(grave.transform.IsChildOf(carte), "l'eyebrow est un enfant du feutre, pas de la carte");
                Rect rg = Dans(pile, grave.rectTransform), rt = Dans(pile, (RectTransform)Sous(e, "Fenetre/Defile/Pile/TableDeJeu"));
                Assert.GreaterOrEqual(rg.yMin, rt.yMax - 1f, "il est AU-DESSUS de la table (donc de la carte)");
                Assert.AreEqual(pile.rect.center.x, rg.center.x, PxCss(4f), "CENTRÉ (`text-align:center`) : maquette centre 535,5 pour 540");
                Assert.AreEqual(TextAlignmentOptions.Center, grave.alignment, "alignement centré");
                Assert.AreEqual(DesignTokens.Current.hudMoneyGold, grave.color, "or vif `#f2c96b` (maquette (241,200,105) mesuré), jeton hudMoneyGold");
                Assert.IsTrue((grave.fontStyle & FontStyles.UpperCase) != 0, "capitales À L'AFFICHAGE (`text-transform:uppercase`)");

                // L'EFFET : de l'or sur le feutre, dans la boîte du texte (le feutre est vert sombre : tout pixel doré est de l'encre) — et pas de rouge brique à cet endroit
                t = banc.Rendre();
                Vector2Int a = banc.Pixel(grave.rectTransform, 0f, 0f), b = banc.Pixel(grave.rectTransform, 1f, 1f);
                int x0 = Mathf.Min(a.x, b.x), x1 = Mathf.Max(a.x, b.x), y0 = Mathf.Min(a.y, b.y), y1 = Mathf.Max(a.y, b.y);
                // Le CACHET DE CIRE (brique, `.cachet{right:-10px;top:-14px}`) déborde de 14 CSS au-dessus de la carte, donc dans la boîte de l'eyebrow : c'est du rouge brique LÉGITIME, d'un autre objet
                // (run du 09/10 : le compte de « brique » le prenait pour l'eyebrow). On ne compte pas ce qui est dans son rect (marge de 3 px pour le halo).
                RectTransform cachet = (RectTransform)carte.Find("CachetDeCire");
                Assert.IsNotNull(cachet, "prémisse : le cachet de cire est dans la carte");
                Vector2Int pa = banc.Pixel(cachet, 0f, 0f), pb = banc.Pixel(cachet, 1f, 1f);
                int cx0 = Mathf.Min(pa.x, pb.x) - 3, cx1 = Mathf.Max(pa.x, pb.x) + 3, cy0 = Mathf.Min(pa.y, pb.y) - 3, cy1 = Mathf.Max(pa.y, pb.y) + 3;
                int dore = 0, brique = 0, gauche = int.MaxValue, droite = int.MinValue;
                for (int x = Mathf.Max(0, x0); x <= Mathf.Min(t.width - 1, x1); x++)
                    for (int y = Mathf.Max(0, y0); y <= Mathf.Min(t.height - 1, y1); y++)
                    {
                        Color32 c = t.GetPixel(x, y);
                        if (c.r > 180 && c.g > 140 && c.b < 150 && c.r > c.b + 60) { dore++; gauche = Mathf.Min(gauche, x); droite = Mathf.Max(droite, x); }
                        bool surLeCachet = x >= cx0 && x <= cx1 && y >= cy0 && y <= cy1;
                        if (!surLeCachet && c.r > 120 && c.r < 175 && c.g < 90 && c.b < 70) brique++;
                    }
                Assert.GreaterOrEqual(dore, 30, $"l'eyebrow rendu a de l'or ({dore} px) — « un réglage valide et non nul peut ne produire AUCUN pixel »");
                Assert.AreEqual(0, brique, "aucun rouge brique à la place de l'eyebrow");
                float centreEncre = (gauche + droite) / 2f;
                Assert.AreEqual(t.width / 2f, centreEncre, t.width * 0.03f, $"l'ENCRE est centrée sur l'écran (x={gauche}..{droite}, centre {centreEncre:0} pour {t.width / 2f:0})");
            }
            finally { if (t != null) Object.DestroyImmediate(t); banc.Dispose(); }
        }

        /// <summary>F5 — le liseré INTÉRIEUR de la carte est le laiton `#b08d3e` (`inset 0 0 0 5px #b08d3e`) ; aucun état de la maquette ne le fait rouge. Mesure du juge (`m05d`) : maquette (176,141,62), jeu (147,64,44).
        /// Le trait est un sprite dont la couleur est CUITE : on en lit les pixels opaques (× la teinte de l'Image).</summary>
        [UnityTest]
        [Category("DecisionCarte")]
        public IEnumerator F5_LeLisereInterieurDeLaCarte_EstOr_PasRouge()
        {
            var banc = new Banc(540, 960);
            try
            {
                DecisionDetailScreenController e = null;
                yield return Monter(banc, x => e = x);
                Image filet = e.CarteRect.Find("FiletCarte").GetComponent<Image>();
                Texture2D tex = filet.sprite.texture;
                var r = new List<float>(); var g = new List<float>(); var bl = new List<float>();
                Color32[] px = tex.GetPixels32();
                foreach (Color32 c in px)
                    if (c.a > 230) { r.Add(c.r / 255f * filet.color.r); g.Add(c.g / 255f * filet.color.g); bl.Add(c.b / 255f * filet.color.b); }
                Assert.Greater(r.Count, 20, "le sprite du liseré a des pixels opaques");
                r.Sort(); g.Sort(); bl.Sort();
                var med = new Color32((byte)Mathf.RoundToInt(r[r.Count / 2] * 255f), (byte)Mathf.RoundToInt(g[g.Count / 2] * 255f), (byte)Mathf.RoundToInt(bl[bl.Count / 2] * 255f), 255);
                Color32 laiton = DesignTokens.Current.hudHairlineGold;
                Assert.AreEqual(laiton.r, med.r, 6, $"R du liseré rendu : {med.r} (or {laiton.r}) — le rouge brique avait R=147");
                Assert.AreEqual(laiton.g, med.g, 6, $"G du liseré rendu : {med.g} (or {laiton.g}) — le rouge brique avait G=64");
                Assert.AreEqual(laiton.b, med.b, 6, $"B du liseré rendu : {med.b} (or {laiton.b})");
                Assert.Greater(med.g, 120, "contrôle : le rouge brique (G=64) ferait rougir cette garde");
            }
            finally { banc.Dispose(); }
        }
    }
}
