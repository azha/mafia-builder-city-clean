using System.Collections;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;
using MafiaCleanCity.CoreLoops.Compression;
using MafiaCleanCity.I18n;
using MafiaCleanCity.Shell;
using MafiaCleanCity.Theme;
using Object = UnityEngine.Object;

namespace MafiaCleanCity.CityMap.Tests
{
    // ⑭ LA SEMAINE — LA JAUGE DE TENSION (juge visuel r1 du 08/10, F3 BLOQUANT : « l'élément héros est absent »). Maquette : série 6, `.cadran-fer`
    // (`ecrans-brennar-6.html:289-292`, cadres 14-19). HORS RÉSEAU : `RendrePourTest` impose l'état et le tableau d'un compte fabriqué.
    //   J1  la jauge existe en vue calme ET en vue vide : 3 arcs, une aiguille, un moyeu, un onglet « TENSION », une légende — enfants NOMMÉS, en tête de la pile, aux cotes de la maquette
    //   J2  l'angle de l'aiguille par cran, épinglé EN DUR sur les `rotate()` MESURÉS des cadres (calm −60 · mounting +12 · crushing +64 · compression_active +64) ; un cran inconnu RETIRE l'aiguille
    //   J3  l'EFFET, pas les paramètres : l'écran est RENDU dans un banc et on COMPTE / LIT les pixels — le bord laiton, la couleur de chaque arc à son milieu (le mélange sRGB du navigateur,
    //       pas le linéaire d'Unity), l'aiguille, le moyeu, l'encre de l'onglet
    //   J4  aucun texte du corps de ⑭ n'est écrasé sous sa hauteur préférée (la forme exacte de F1 de ㊴ : le texte sort de sa boîte)
    //   J5  la primitive `ProceduralUI.BoiteArrondieRadiale` (coins 100/100/14/14, foyer au bas) : coins évidés, bords pleins, foyer = premier arrêt
    [Category("JaugeDeTension")]
    public class JaugeDeTensionPlayModeTests
    {
        private GameObject hote;

        private float hautAvant, basAvant;

        // TD-950 (détecteur) : le dernier test passé par ce TearDown, pour situer une fuite d'inset publié.
        private static string testPrecedent = "(aucun : premier test de la classe, la fuite vient d'une autre classe)";

        /// <summary>⛔ HERMÉTIQUE AUX INSETS (11/11) : `CompressionScreenController` lit `ShellChrome.BottomInsetPx` (STATIQUE) pour la marge basse de sa pile. Seule, la catégorie part d'un process neuf (insets à 0) et
        /// passe 9/9 ; dans un run complet, la valeur laissée par un test précédent peut écraser la fenêtre de la pile et la jauge ne dessine plus rien (J3 : 0 pixel d'or, J6 : aucun filet). Le banc pose donc
        /// ses insets (0, 0) — la condition sous laquelle ses cotes ont été mesurées — et rend ceux qu'il a trouvés.
        /// TD-950 : AVANT de les remettre à 0, un inset trouvé non nul est NOMMÉ au journal avec le test qui l'a laissé (il ne rougit pas : l'hermétique le neutralise, ce serait défaire le correctif).</summary>
        [SetUp]
        public void SetUp()
        {
            hautAvant = ShellChrome.TopInsetPx; basAvant = ShellChrome.BottomInsetPx;
            if (basAvant != 0f)
                Debug.Log($"TD-950 : ShellChrome.BottomInsetPx={basAvant:F1} trouvé non nul au début de « {TestContext.CurrentContext.Test.Name} » — dernier test de la classe passé : {testPrecedent} (le TearDown restitue la valeur trouvée : le PREMIER message du process désigne la fuite, venue d'une autre classe si « aucun »)");
            else
                // TÉMOIN (f2 11/11, socle §5) : un dispositif conditionnel imprime qu'il s'est ACTIVÉ ; sans cette ligne, « 0 fuite » ne se distingue pas de « jamais exécuté ».
                Debug.Log($"TD-950 vérifié : inset=0 au début de {TestContext.CurrentContext.Test.Name}");
            ShellChrome.PublierInsets(0f, 0f);
            MotsDesEnumeres.OublierLesManquants(); I18nCatalog.Oublier();
        }

        [TearDown]
        public void TearDown()
        {
            testPrecedent = TestContext.CurrentContext.Test.FullName;
            ShellChrome.PublierInsets(hautAvant, basAvant);
            if (hote != null) Object.DestroyImmediate(hote);
            hote = null;
            I18nCatalog.Oublier();
        }

        /// <summary>Un banc comme celui des gardes d'écran (`ForensicScreenPlayModeTests.BancEcran`) : Canvas `ScreenSpaceCamera` sur une cible 640×1280, à l'échelle du shell
        /// (`referenceResolution.x` = 1280 ⇒ 1 unité de canvas = 0,5 px) pour que `Px()` du contrôleur rende ses vraies cotes.</summary>
        private sealed class Banc : System.IDisposable
        {
            public const int W = 640, H = 1280;
            public readonly RenderTexture Rt; public readonly Camera Cam; public readonly Canvas Canvas;
            private readonly GameObject camGo, canGo;
            public Banc()
            {
                Rt = new RenderTexture(W, H, 24, RenderTextureFormat.ARGB32);
                camGo = new GameObject("jauge_cam"); Cam = camGo.AddComponent<Camera>();
                Cam.targetTexture = Rt; Cam.clearFlags = CameraClearFlags.SolidColor; Cam.backgroundColor = Color.black;
                Cam.orthographic = true; Cam.enabled = false;
                canGo = new GameObject("jauge_canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
                Canvas = canGo.GetComponent<Canvas>(); Canvas.renderMode = RenderMode.ScreenSpaceCamera; Canvas.worldCamera = Cam;
                CanvasScaler cs = canGo.GetComponent<CanvasScaler>();
                cs.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
                cs.scaleFactor = W / 1280f;
            }
            public Transform Racine => canGo.transform;
            public Texture2D Rendre()
            {
                Canvas.ForceUpdateCanvases(); Cam.Render();
                RenderTexture avant = RenderTexture.active; RenderTexture.active = Rt;
                var t = new Texture2D(W, H, TextureFormat.RGB24, false);
                t.ReadPixels(new Rect(0, 0, W, H), 0, 0); t.Apply(); RenderTexture.active = avant;
                return t;
            }
            /// <summary>Le pixel (x, y ; origine en BAS) du point (`fx`, `fy` ∈ [0, 1], origine en bas à gauche) du rect `r`.</summary>
            public Vector2Int Pixel(RectTransform r, float fx, float fy)
            {
                var c = (RectTransform)canGo.transform;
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

        private static float Px(float css) => css * 1280f / 300f;   // la même règle que le contrôleur (K = 1280/300), écrite ICI : le test ne la lit pas dans le code qu'il juge

        private static Color Css(string hex)
        {
            ColorUtility.TryParseHtmlString(hex, out Color c);
            return c;
        }

        private static float Ecart(Color a, Color b) =>
            Mathf.Max(Mathf.Abs(a.r - b.r), Mathf.Max(Mathf.Abs(a.g - b.g), Mathf.Abs(a.b - b.b))) * 255f;

        private static BoardData Tableau(bool vide) => new BoardData
        {
            entries = vide ? new ProblemeDto[0] : new[] { new ProblemeDto { id = "p1", source_kind = "exception", tier = "MODERATE", addressed = false } },
            decisions_used = 0,
            decisions_remaining = vide ? 0 : 3,
        };

        private CompressionScreenController Monter(Banc banc, string cran, bool vide)
        {
            // le banc est HORS shell : des insets republiés après le SetUp (275 / 294) seraient capturés par `Construire`
            ShellChrome.PublierInsets(0f, 0f);
            hote = new GameObject("Compression", typeof(RectTransform));
            hote.transform.SetParent(banc.Racine, false);
            CompressionScreenController ecran = hote.AddComponent<CompressionScreenController>();
            ecran.SetMountParent(banc.Racine);
            ecran.RendrePourTest(new EtatData { stress_bucket = cran, week_state = "none" }, Tableau(vide));
            return ecran;
        }

        private Transform Sous(string chemin)
        {
            Transform t = hote.transform.Find(chemin);
            Assert.IsNotNull(t, $"« {chemin} » est introuvable sous l'écran ⑭");
            return t;
        }

        private IEnumerator Poser()
        {
            yield return null; yield return null;
            Canvas.ForceUpdateCanvases();
            LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)hote.transform);
            Canvas.ForceUpdateCanvases();
        }

        // ═══ J1 — la jauge est là, en vue calme ET en vue vide ═══════════════════════════════════════════════════════════

        [UnityTest]
        public IEnumerator J1_LaJauge_ExisteEnVueCalmeEtEnVueVide_EnTeteDeLaPile_AuxCotesDeLaMaquette()
        {
            using (var banc = new Banc())
            {
                foreach (bool vide in new[] { false, true })
                {
                    if (hote != null) Object.DestroyImmediate(hote);
                    CompressionScreenController ecran = Monter(banc, "calm", vide);
                    yield return Poser();
                    string vue = vide ? "vue vide" : "vue calme";
                    Assert.AreEqual(vide, ecran.EtatVide, vue + " : l'état de la vue fabriquée");

                    foreach (string nom in new[] { "ArcFroid", "ArcOr", "ArcChaud", "Piste", "Aiguille", "Moyeu", "MoyeuBord", "Face", "Bord", "Vis1", "Vis2", "Vis3", "Vis4", "Onglet", "Ombre" })
                        Assert.IsTrue(Sous("Corps/Contenu/Jauge/Cadran/" + nom).gameObject.activeInHierarchy, $"{vue} : « {nom} » est absent ou éteint");

                    // en TÊTE du corps : juste après le décor
                    Transform jauge = Sous("Corps/Contenu/Jauge"), decor = Sous("Decor");
                    Assert.AreEqual(0, jauge.GetSiblingIndex(), vue + " : la jauge ouvre le contenu du corps");
                    Assert.AreEqual(decor.GetSiblingIndex() + 1, Sous("Corps").GetSiblingIndex(), vue + " : le corps (la fenêtre défilante) suit le décor");

                    // les cotes de la maquette : 200 × 118 px CSS
                    RectTransform cadran = (RectTransform)Sous("Corps/Contenu/Jauge/Cadran");
                    Assert.AreEqual(Px(200f), cadran.rect.width, 1f, vue + " : largeur du cadran (200 px CSS)");
                    Assert.AreEqual(Px(118f), cadran.rect.height, 1f, vue + " : hauteur du cadran (118 px CSS)");

                    // l'onglet et la légende disent leurs mots
                    Assert.AreEqual("TENSION", Sous("Corps/Contenu/Jauge/Cadran/Onglet/Mot").GetComponent<TextMeshProUGUI>().text, vue + " : l'onglet");
                    Assert.AreEqual("CALME — VOS AFFAIRES RESPIRENT", Sous("Corps/Contenu/Jauge/Legende/Mot").GetComponent<TextMeshProUGUI>().text, vue + " : la légende du cadre « au calme »");

                    // la structure : tout Graphic de la jauge porte son CanvasRenderer (sans lui, rien ne dessine et la console est muette)
                    foreach (Graphic g in jauge.GetComponentsInChildren<Graphic>(true))
                        Assert.IsNotNull(g.GetComponent<CanvasRenderer>(), $"{vue} : {g.name} sans CanvasRenderer");
                }
            }
        }

        [Test]
        public void J1b_LaLegende_DitLeMotDuCran_EtAuCalmeLaPhraseDuCadre()
        {
            Assert.AreEqual("CALME — VOS AFFAIRES RESPIRENT", CompressionScreenController.LegendeDeTension("calm"));
            Assert.AreEqual("MONTANTE", CompressionScreenController.LegendeDeTension("mounting"));
            Assert.AreEqual("ÉCRASANTE", CompressionScreenController.LegendeDeTension("crushing"));
            Assert.AreEqual("SOUS COMPRESSION", CompressionScreenController.LegendeDeTension("compression_active"));
        }

        // ═══ J2 — l'angle de l'aiguille, épinglé EN DUR sur les `rotate()` MESURÉS ═════════════════════════════════════════

        [Test]
        public void J2a_LesAnglesMesures_SontEnDur()
        {
            // `transform:rotate(θ)` des cadres de la série 6 (CSS : degrés, sens horaire depuis la verticale) : cadre 18 « au calme » −60 · cadre 14 « s'annonce » +12 · cadres 15 et 19 (semaine ouverte) +64
            float d;
            Assert.IsTrue(CompressionScreenController.AngleDeLAiguilleCss("calm", out d)); Assert.AreEqual(-60f, d);
            Assert.IsTrue(CompressionScreenController.AngleDeLAiguilleCss("mounting", out d)); Assert.AreEqual(12f, d);
            Assert.IsTrue(CompressionScreenController.AngleDeLAiguilleCss("crushing", out d)); Assert.AreEqual(64f, d);
            Assert.IsTrue(CompressionScreenController.AngleDeLAiguilleCss("compression_active", out d)); Assert.AreEqual(64f, d);
            Assert.IsFalse(CompressionScreenController.AngleDeLAiguilleCss("severe", out d), "un cran que le back ne sert pas n'a pas d'angle inventé");
            Assert.IsFalse(CompressionScreenController.AngleDeLAiguilleCss(null, out d));
        }

        [UnityTest]
        public IEnumerator J2b_LAiguille_EstTourneeDeSonAngle_EtSeRetireSurUnCranInconnu()
        {
            using (var banc = new Banc())
            {
                CompressionScreenController ecran = Monter(banc, "calm", true);
                yield return Poser();
                RectTransform ai = (RectTransform)Sous("Corps/Contenu/Jauge/Cadran/Aiguille");
                // Unity tourne vers la GAUCHE pour un z positif ; le CSS vers la droite : z = −θ
                var attendus = new (string cran, float z)[] { ("calm", 60f), ("mounting", -12f), ("crushing", -64f), ("compression_active", -64f) };
                foreach (var (cran, z) in attendus)
                {
                    ecran.RendrePourTest(new EtatData { stress_bucket = cran, week_state = "none" }, Tableau(true));
                    Assert.IsTrue(ai.gameObject.activeSelf, cran + " : l'aiguille est posée");
                    Assert.AreEqual(0f, Mathf.DeltaAngle(ai.localEulerAngles.z, z), 0.01f, $"{cran} : z de l'aiguille ({ai.localEulerAngles.z}) au lieu de {z}");
                }
                ecran.RendrePourTest(new EtatData { stress_bucket = "severe", week_state = "none" }, Tableau(true));
                Assert.IsFalse(ai.gameObject.activeSelf, "un cran inconnu : l'aiguille se retire");
                ecran.RendrePourTest(null, Tableau(true));
                Assert.IsTrue(ai.gameObject.activeSelf, "un état absent se lit « au calme », comme la plaque");
                Assert.AreEqual(0f, Mathf.DeltaAngle(ai.localEulerAngles.z, 60f), 0.01f);
            }
        }

        // ═══ J3 — l'EFFET : l'écran rendu, les pixels comptés ══════════════════════════════════════════════════════════════

        /// <summary>« Une garde sur les PARAMÈTRES d'un effet n'est pas une garde sur son EFFET » : un arc valide et non nul peut ne produire aucun pixel. On rend ⑭ et on lit :
        /// le bord laiton (des centaines de pixels or), la couleur de chaque arc en son MILIEU contre le mélange sRGB du navigateur (piste blanche 10 %, puis l'arc, sur le fond radial du cadran),
        /// l'aiguille (crème) sur sa hauteur, le moyeu (laiton) et l'encre brune de l'onglet.</summary>
        [UnityTest]
        public IEnumerator J3_LesPixels_BordArcsAiguilleMoyeuOnglet()
        {
            using (var banc = new Banc())
            {
                Monter(banc, "calm", true);
                yield return Poser();
                Texture2D t = banc.Rendre();
                try
                {
                    // (1) le bord laiton : des pixels or dans le rect du cadran
                    RectTransform cadran = (RectTransform)Sous("Corps/Contenu/Jauge/Cadran");
                    Color laiton = DesignTokens.Current.hudHairlineGold;
                    Vector2Int a = banc.Pixel(cadran, 0f, 0f), b = banc.Pixel(cadran, 1f, 1f);
                    int or = 0;
                    for (int x = Mathf.Max(0, Mathf.Min(a.x, b.x)); x <= Mathf.Min(Banc.W - 1, Mathf.Max(a.x, b.x)); x++)
                        for (int y = Mathf.Max(0, Mathf.Min(a.y, b.y)); y <= Mathf.Min(Banc.H - 1, Mathf.Max(a.y, b.y)); y++)
                            if (Ecart(t.GetPixel(x, y), laiton) <= 12f) or++;
                    Assert.Greater(or, 300, "le bord laiton du cadran n'a (presque) aucun pixel or : la jauge ne dessine pas");

                    // (2) les arcs, à leur milieu : le mélange sRGB du navigateur (`stroke-opacity` sur la piste `#ffffff1a`, sur le fond radial)
                    RectTransform face = (RectTransform)Sous("Corps/Contenu/Jauge/Cadran/Face");
                    Color fond0 = Css("#3a3f47"), fond1 = Css("#15181c");
                    float rayonSurDiametre = 70f / (2f * (70f + 4.5f));   // rayon de la LIGNE MÉDIANE d'un arc de rayon 70 et de trait 9, sur le diamètre extérieur du rect
                    var arcs = new (string nom, float angle, string encre, float alpha)[]
                    {
                        ("ArcFroid", 150.13f, "#7fd4d9", 0x77 / 255f),
                        ("ArcOr", 90f, "#d9ab4e", 0x99 / 255f),
                        ("ArcChaud", 29.87f, "#e0402a", 0xcc / 255f),
                    };
                    foreach (var (nom, angle, encre, alpha) in arcs)
                    {
                        RectTransform arc = (RectTransform)Sous("Corps/Contenu/Jauge/Cadran/" + nom);
                        float fx = 0.5f + Mathf.Cos(angle * Mathf.Deg2Rad) * rayonSurDiametre, fy = 0.5f + Mathf.Sin(angle * Mathf.Deg2Rad) * rayonSurDiametre;
                        Vector3 monde = arc.TransformPoint(new Vector3(arc.rect.xMin + fx * arc.rect.width, arc.rect.yMin + fy * arc.rect.height, 0f));
                        Vector3 lp = face.InverseTransformPoint(monde);
                        float u = (lp.x - face.rect.xMin) / face.rect.width, depuisLeHaut = 1f - (lp.y - face.rect.yMin) / face.rect.height;
                        float nx = (u - 0.5f) / 1.2f, ny = (depuisLeHaut - 1f) / 1f;
                        float tt = Mathf.Sqrt(nx * nx + ny * ny);
                        Color fond = tt >= 0.7f ? fond1 : Color.Lerp(fond0, fond1, tt / 0.7f);
                        Color sousLArc = Color.Lerp(fond, Color.white, 0x1a / 255f);
                        Color attendu = Color.Lerp(sousLArc, Css(encre), alpha);
                        Vector2Int px = banc.Pixel(arc, fx, fy);
                        Color vu = t.GetPixel(px.x, px.y);
                        Assert.LessOrEqual(Ecart(vu, attendu), 18f, $"{nom} au milieu : pixel {vu} au lieu de {attendu} (mélange sRGB du navigateur sur {fond})");
                        Assert.Greater(Ecart(vu, fond), 12f, $"{nom} au milieu : le pixel est celui du FOND — l'arc ne produit aucun pixel");
                    }

                    // (3) l'aiguille (crème) aux deux tiers de sa hauteur, le moyeu (laiton) en son centre
                    RectTransform ai = (RectTransform)Sous("Corps/Contenu/Jauge/Cadran/Aiguille");
                    Vector2Int pn = banc.Pixel(ai, 0.5f, 0.6f);
                    Assert.LessOrEqual(Ecart(t.GetPixel(pn.x, pn.y), DesignTokens.Current.hudCreme), 24f, "l'aiguille n'a pas sa couleur crème sur sa hauteur");
                    RectTransform moyeu = (RectTransform)Sous("Corps/Contenu/Jauge/Cadran/Moyeu");
                    Vector2Int pm = banc.Pixel(moyeu, 0.5f, 0.5f);
                    Assert.LessOrEqual(Ecart(t.GetPixel(pm.x, pm.y), laiton), 12f, "le moyeu n'est pas laiton en son centre");

                    // (4) l'onglet : de l'encre brune (`#2b1d0e`) sur son fond or
                    RectTransform onglet = (RectTransform)Sous("Corps/Contenu/Jauge/Cadran/Onglet");
                    Color encreOnglet = Css("#2b1d0e");
                    Vector2Int oa = banc.Pixel(onglet, 0f, 0f), ob = banc.Pixel(onglet, 1f, 1f);
                    int brun = 0;
                    for (int x = Mathf.Max(0, Mathf.Min(oa.x, ob.x)); x <= Mathf.Min(Banc.W - 1, Mathf.Max(oa.x, ob.x)); x++)
                        for (int y = Mathf.Max(0, Mathf.Min(oa.y, ob.y)); y <= Mathf.Min(Banc.H - 1, Mathf.Max(oa.y, ob.y)); y++)
                            if (Ecart(t.GetPixel(x, y), encreOnglet) <= 40f) brun++;
                    Assert.Greater(brun, 10, "l'onglet « TENSION » n'a pas d'encre brune");
                }
                finally { Object.DestroyImmediate(t); }
            }
        }

        // ═══ J6 — le FILET D'OR de la tôle (juge d'ensemble r3, F3) ═══════════════════════════════════════════════════════

        /// <summary>F3 (r3) : maquette série 6, `.tole{border-top:4px solid #b08d3e}` — un filet d'or PLEINE LARGEUR, 4 px CSS (cadre 18 : 14 lignes d'image, (176,141,62), ≥ 880 px de large), entre la scène et le
        /// corps. Il manquait entièrement. Garde d'EFFET : on rend ⑭ et on lit les lignes de pixels sous le bord haut du `Decor/Support` — des lignes dont (presque) tous les pixels sont de l'or du jeton
        /// `hudHairlineGold`, au nombre de l'épaisseur de la maquette (4 px CSS ≈ 8,5 px du banc), contiguës et collées au bord haut du support. CONTRÔLE NÉGATIF : plus bas dans la tôle, AUCUNE ligne d'or
        /// (sinon l'instrument verrait de l'or partout). Structure : un Graphic sous le `RectMask2D` du support est un `MaskableGraphic` et porte son `CanvasRenderer`.</summary>
        [UnityTest]
        public IEnumerator J6_LeFiletDOr_SeparePleineLargeurLaSceneDuCorps_PixelsRendus()
        {
            using (var banc = new Banc())
            {
                Monter(banc, "calm", true);
                yield return Poser();
                Texture2D t = banc.Rendre();
                try
                {
                    RectTransform support = (RectTransform)Sous("Decor/Support");
                    Transform tole = support.Find("Tole");
                    Assert.IsNotNull(tole, "le filet d'or (`Filets.Compression.Tole`) est posé sur un hôte du Support");
                    Assert.AreEqual(support.childCount - 1, tole.GetSiblingIndex(), "l'hôte du filet est le DERNIER enfant du Support : sous les couches (dégradé opaque) il serait recouvert");
                    foreach (Graphic g in tole.GetComponentsInChildren<Graphic>(true))
                    {
                        Assert.IsTrue(g is MaskableGraphic, $"{g.name} : un Graphic sous le RectMask2D du Support est un MaskableGraphic");
                        Assert.IsNotNull(g.GetComponent<CanvasRenderer>(), $"{g.name} : tout Graphic porte son CanvasRenderer");
                    }

                    Color laiton = DesignTokens.Current.hudHairlineGold;
                    int haut = banc.Pixel(support, 0.5f, 1f).y;   // la rangée du bord haut du support (origine en BAS)
                    System.Func<int, float> partOr = y =>
                    {
                        if (y < 0 || y >= Banc.H) return 0f;
                        int or = 0;
                        for (int x = 0; x < Banc.W; x++) if (Ecart(t.GetPixel(x, y), laiton) <= 14f) or++;
                        return or / (float)Banc.W;
                    };
                    var rangees = new System.Collections.Generic.List<int>();
                    for (int y = haut + 2; y >= haut - 16; y--) if (partOr(y) >= 0.95f) rangees.Add(y);
                    float attendu = Px(4f) * 0.5f;   // 4 px CSS en pixels du banc : Px() rend des unités de canvas (1 unité = 0,5 px)
                    Assert.IsNotEmpty(rangees, "aucune rangée d'or PLEINE LARGEUR sous le bord haut de la tôle : le filet d'or de ⑭ est absent (F3 du juge r3)");
                    int plus = rangees[0], moins = rangees[rangees.Count - 1];   // balayage de haut en bas : décroissant
                    Assert.AreEqual(plus - moins + 1, rangees.Count, "le filet est d'un seul tenant (contigu)");
                    Assert.AreEqual(attendu, rangees.Count, 2.0f, $"épaisseur : {rangees.Count} rangées, la maquette en demande ≈ {attendu:F1} (4 px CSS)");
                    Assert.GreaterOrEqual(plus, haut - 2, "le filet est COLLÉ au bord haut de la tôle (c'est son `border-top`)");
                    // le BORD LAITON du cadran (`--laiton`, même jeton que le filet) affleure dans cette bande : c'est de l'or LÉGITIME, d'une corde étroite (≈ 16 % de la rangée au run du 09/10). Le contrôle négatif
                    // vise « de l'or PLEINE LARGEUR ailleurs que dans le filet » : on ne compte donc pas ce qui est dans la largeur du cadran (halo compris).
                    RectTransform cadran = (RectTransform)Sous("Corps/Contenu/Jauge/Cadran");
                    Vector2Int ca = banc.Pixel(cadran, 0f, 0f), cb = banc.Pixel(cadran, 1f, 1f);
                    int marge = Mathf.CeilToInt(Px(8f) * 0.5f);
                    int cx0 = Mathf.Min(ca.x, cb.x) - marge, cx1 = Mathf.Max(ca.x, cb.x) + marge;
                    System.Func<int, float> partOrHorsCadran = y =>
                    {
                        int or = 0;
                        for (int x = 0; x < Banc.W; x++) if ((x < cx0 || x > cx1) && Ecart(t.GetPixel(x, y), laiton) <= 14f) or++;
                        return or / (float)Banc.W;
                    };
                    for (int y = haut - 24; y >= haut - 40; y--)
                        Assert.Less(partOrHorsCadran(y), 0.05f, $"contrôle négatif : la rangée {y} (sous le filet), hors du cadran, n'est pas de l'or (cadran x={cx0}..{cx1}, or total {partOr(y):P1})");
                }
                finally { Object.DestroyImmediate(t); }
            }
        }

        // ═══ J7 — la phase de la tôle perforée ════════════════════════════════════════════════════════════════════════════

        /// <summary>`background:… 0 0/26px 26px` part du HAUT de la tôle, sous son filet de 4 px : sinon une rangée de trous passe derrière la ligne de lecture.</summary>
        [UnityTest]
        public IEnumerator J7_LesTrous_PartentDuHautSousLeFilet()
        {
            using (var banc = new Banc())
            {
                Monter(banc, "calm", true);
                yield return Poser();
                DecorPose decor = Sous("Decor").GetComponent<DecorPose>();
                RectTransform points = (RectTransform)Sous("Decor/Support/Points0");
                float s = decor.Echelle;
                Assert.AreEqual(-4f * s, points.offsetMax.y, 0.01f, "l'origine de la grille est sous le filet");
                float pas = points.rect.height / (26f * s);
                Assert.AreEqual(Mathf.Round(pas), pas, 0.01f, "la tuile part du bas du rect : il mesure un nombre entier de pas");
            }
        }

        // ═══ J4 — aucun texte écrasé sous sa hauteur préférée ═════════════════════════════════════════════════════════════

        [UnityTest]
        public IEnumerator J4_AucunTexteDeLEcran_EstEcraseSousSaHauteurPreferee()
        {
            using (var banc = new Banc())
            {
                foreach (var (cran, vide) in new[] { ("calm", true), ("calm", false), ("compression_active", false) })
                {
                    if (hote != null) Object.DestroyImmediate(hote);
                    Monter(banc, cran, vide);
                    yield return Poser();
                    int vus = 0;
                    foreach (TextMeshProUGUI t in hote.GetComponentsInChildren<TextMeshProUGUI>(false))
                    {
                        t.ForceMeshUpdate();
                        vus++;
                        Assert.LessOrEqual(t.preferredHeight, t.rectTransform.rect.height + 1f,
                            $"{cran}/{(vide ? "vide" : "tableau")} : « {t.text} » ({t.name}) est écrasé : il lui faut {t.preferredHeight:0.#}, il a {t.rectTransform.rect.height:0.#}");
                    }
                    Assert.GreaterOrEqual(vus, 3, "anti-vacuité : le balayage a vu les textes de l'écran (onglet, légende, plaque…)");
                }
            }
        }

        // ═══ J5 — la primitive ═══════════════════════════════════════════════════════════════════════════════════════════

        [Test]
        public void J5_BoiteArrondieRadiale_CoinsEvidesBordsPleinsFoyerAuBas()
        {
            Color premier = Css("#3a3f47"), dernier = Css("#15181c");
            Sprite sp = ProceduralUI.BoiteArrondieRadiale(200, 118, 100, 14, 0.5f, 1f, 1.2f, 1f, new[] { (0f, premier), (0.7f, dernier) });
            Texture2D tex = sp.texture;
            Assert.AreEqual(200, tex.width); Assert.AreEqual(118, tex.height);
            // texture : y = 0 en BAS. Coin haut-gauche (rayon 100) : évidé ; coin bas-gauche (rayon 14) : évidé ; milieu du bord gauche et centre : pleins.
            Assert.Less(tex.GetPixel(1, 116).a, 0.05f, "le coin haut-gauche (rayon 100) est évidé");
            Assert.Less(tex.GetPixel(198, 116).a, 0.05f, "le coin haut-droit (rayon 100) est évidé");
            Assert.Less(tex.GetPixel(0, 0).a, 0.05f, "le coin bas-gauche (rayon 14) est évidé");
            Assert.Greater(tex.GetPixel(20, 0).a, 0.95f, "le bas, passé l'arrondi de 14, est plein");
            Assert.Greater(tex.GetPixel(0, 19).a, 0.95f, "le bord gauche est plein là où l'arrondi haut (rayon 100) s'arrête");
            Assert.Greater(tex.GetPixel(100, 117).a, 0.95f, "le haut, au milieu, est plein");
            // le foyer est AU MILIEU DU BAS : premier arrêt ; et à 70 % de l'ellipse (120 % × 100 %) le dernier — ici en haut au centre, ny = 1 ⇒ t = 1 > 0,7
            Assert.LessOrEqual(Ecart(tex.GetPixel(100, 0), premier), 3f, "le foyer (bas, milieu) porte le premier arrêt");
            Assert.LessOrEqual(Ecart(tex.GetPixel(100, 117), dernier), 3f, "le haut est au-delà de 70 % : dernier arrêt");
        }

        // ═══ G — le CONTENU dans son panneau (f2, 08/10 : « un débordement ne part pas en dette » ; même classe que ㊴ r1 F1/F2) ═════════════════════

        private static Rect Monde(RectTransform r)
        {
            var c = new Vector3[4]; r.GetWorldCorners(c);
            return new Rect(c[0].x, c[0].y, c[2].x - c[0].x, c[2].y - c[0].y);
        }

        [UnityTest]
        public IEnumerator G1_LeCorps_EstUneFenetreDefilante_AucunTexteEcrase_LaDerniereLigneAtteignable()
        {
            using (var banc = new Banc())
            {
                foreach (bool vide in new[] { false, true })
                {
                    if (hote != null) Object.DestroyImmediate(hote);
                    CompressionScreenController ecran = Monter(banc, "calm", vide);
                    yield return Poser();
                    string vue = vide ? "vue vide" : "vue calme";
                    ListeDefilante fen = ecran.FenetreDefilante;
                    Assert.IsNotNull(fen, vue + " : le corps n'est pas une ListeDefilante");
                    RectTransform corps = (RectTransform)Sous("Corps"), contenu = (RectTransform)Sous("Corps/Contenu");
                    Assert.AreSame(corps, fen.Defilement.viewport, vue + " : la fenêtre est le corps");
                    Assert.AreSame(contenu, fen.Defilement.content, vue + " : le contenu défilant");
                    // aucun texte écrasé sous sa hauteur préférée (la forme exacte du débordement : le texte sort de sa boîte)
                    Transform cadranFixe = Sous("Corps/Contenu/Jauge/Cadran");   // le dessin du cadran (onglet compris) est posé en cotes ABSOLUES de la maquette : hors de la règle
                    foreach (TextMeshProUGUI tx in contenu.GetComponentsInChildren<TextMeshProUGUI>(false))
                    {
                        if (tx.transform.IsChildOf(cadranFixe)) continue;
                        tx.ForceMeshUpdate();
                        Assert.LessOrEqual(tx.preferredHeight, tx.rectTransform.rect.height + 1f, $"{vue} : « {tx.text} » ({tx.name}) est écrasé : il lui faut {tx.preferredHeight:0.#}, il a {tx.rectTransform.rect.height:0.#}");
                    }
                    // fenêtre volontairement BASSE : le contenu défile et sa dernière ligne est atteignable
                    LayoutElement le = corps.GetComponent<LayoutElement>();
                    float basse = Mathf.Max(8f, contenu.rect.height * 0.5f);
                    le.flexibleHeight = 0f; le.minHeight = basse; le.preferredHeight = basse;
                    LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)hote.transform);
                    yield return null; Canvas.ForceUpdateCanvases();
                    fen.Rafraichir();
                    Assert.IsTrue(fen.ContenuDepasse, vue + " : la fenêtre est basse, le contenu doit se dire « il y a une suite »");
                    fen.Defilement.verticalNormalizedPosition = 0f;
                    Canvas.ForceUpdateCanvases(); fen.Rafraichir();
                    Transform derniere = null;
                    for (int k = contenu.childCount - 1; k >= 0 && derniere == null; k--) if (contenu.GetChild(k).gameObject.activeSelf) derniere = contenu.GetChild(k);
                    Assert.IsNotNull(derniere, vue + " : un contenu");
                    Assert.GreaterOrEqual(Monde((RectTransform)derniere).yMin, Monde(corps).yMin - 1f, vue + " : la dernière ligne (" + derniere.name + ") reste hors de la fenêtre au bout de la course");
                }
            }
        }
    }
}
