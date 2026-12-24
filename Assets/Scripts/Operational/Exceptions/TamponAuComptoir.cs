using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using MafiaCleanCity.Shell;
using MafiaCleanCity.Theme;

namespace MafiaCleanCity.Operational.Exceptions
{
    /// <summary>LE TAMPON DU COMPTOIR — `.tampon` de `ecrans-brennar-4.html`, cadres 14 (⑨) et 15 (⑩) : papier PLEIN #d9cca9
    /// (`RoundedRectMask` teint, jamais un contour teint), rayon 11, bord 2px #93402c, filet intérieur (inset 3px #93402c55,
    /// rayon 7), capitales espacées .22em, graisse 800. ⚠️ LIS-TAMPON (design textes-illisibles §2, écarts VOULUS à la maquette) :
    /// les TEXTES sont en #8a2a18 opaque (bord et filet restent #93402c), la consigne (`small`) est à 9 CSS, et le titre suit
    /// trois paliers (`CalerLeTitre`) — jamais sous 9 CSS, jamais coupé.
    /// DEUX GESTES sur le même objet (patron du jeton de ⑯) : l'APPUI LONG résout ; le TAP fait ce que l'écran demande (⑨ :
    /// ouvrir sa main ; ⑩ : rien). `Button` tire AUSSI au relâchement d'un appui long : le tap est CONSOMMÉ quand l'appui long
    /// a abouti.
    /// ⑩-1e — UN seul code pour ⑨ et ⑩ : ⑨-1 l'avait écrit dans `ExceptionQueueController` ; ⑩ n'avait qu'un bouton générique
    /// à tap (`surfaceRaised`, texte or — écart D08). Déplacé tel quel (mêmes noms d'objets : `TamponBouton`, `Bord`,
    /// `FiletInterieur`, `Libelle`, `SousTexte`) ; chaque écran fournit son échelle et son suivi.</summary>
    public sealed class TamponAuComptoir
    {
        /// <summary>Ce que l'écran garde du tampon rendu (ses gardes le lisent).</summary>
        public sealed class Rendu
        {
            public GameObject Papier;
            public TextMeshProUGUI Libelle, Sous;
            public Button Tap;
            public LongPressButton Appui;
        }

        private const float CssCorpsTitre = 12f;      // `.tampon` : le corps du titre quand il tient
        private const float CssCorpsPlancher = 9f;     // 11,8 dp : le titre ne descend pas sous lui
        private const float CssCorpsConsigne = 9f;     // `.tampon small`, 8,5 à la maquette
        private const float CssLargeurUtile = 256f;    // 300 − 2×10 (marges du comptoir) − 2×12 (padding du tampon)
        private const float CssMargeDeMesure = 1f;     // les paddings sont arrondis à l'unité
        private const float EspacementLarge = 22f;     // `.tampon{letter-spacing:.22em}`
        private const float EspacementSerre = 16f;     // .16em : le palier des titres longs

        private readonly Func<float, float> px;
        private readonly Func<float, int> pxI;
        private readonly Action<TextMeshProUGUI, string> suivre;

        public TamponAuComptoir(Func<float, float> px, Func<float, int> pxI, Action<TextMeshProUGUI, string> suivre)
        {
            this.px = px;
            this.pxI = pxI;
            this.suivre = suivre ?? ((t, s) => { });
        }

        private float Px(float css) => px(css);
        private int PxI(float css) => pxI(css);

        /// <summary>`#93402c` — le bord et le filet du tampon.</summary>
        public static Color Encre => Hex("#93402c");

        /// <summary>`#8a2a18`, opaque — l'encre du titre ET de la consigne : 5,43:1 sur le papier (#93402c : 4,37, et 2,9 à .85).</summary>
        public static Color EncreDuTexte => Hex("#8a2a18");

        /// <summary>Le tampon, étiré dans `parent`. `suivreSous` : le sous-titre entre-t-il au corpus suivi (⑨ : non quand il
        /// porte le compte des issues, R2.2). `surTap` null ⇒ pas de tap ; `surAppuiLong` null ⇒ pas d'appui long.</summary>
        public Rendu Construire(Transform parent, string libelle, string sousTitre, bool suivreSous, Action surTap, Action surAppuiLong,
                                bool suivreLibelle = true)
        {
            var r = new Rendu();
            GameObject t = NewUI("TamponBouton", parent);
            Etirer((RectTransform)t.transform, 0f);
            r.Papier = t;
            Image papier = t.AddComponent<Image>();
            papier.sprite = ProceduralUI.RoundedRectMask(PxI(11f));
            papier.type = Image.Type.Sliced;
            papier.color = Hex("#d9cca9");
            Filet(t.transform, "Bord", 0f, PxI(11f), Px(2f), Encre);
            Filet(t.transform, "FiletInterieur", Px(3f), PxI(7f), Px(1f), Hex("#93402c55"));

            VerticalLayoutGroup v = t.AddComponent<VerticalLayoutGroup>();
            v.padding = new RectOffset(PxI(12f), PxI(12f), PxI(10f), PxI(10f));
            v.spacing = Px(2f);
            v.childControlWidth = true; v.childControlHeight = true;
            v.childForceExpandWidth = true; v.childForceExpandHeight = false;
            v.childAlignment = TextAnchor.MiddleCenter;

            r.Libelle = Texte(t.transform, "Libelle", libelle, CssCorpsTitre, EncreDuTexte);
            r.Libelle.alignment = TextAlignmentOptions.Center;
            r.Libelle.fontStyle = FontStyles.Bold;        // `.tampon{font-weight:800}`
            r.Libelle.overflowMode = TextOverflowModes.Overflow;
            CalerLeTitre(r.Libelle);                      // après la police et la graisse : il les mesure
            if (suivreLibelle) suivre(r.Libelle, r.Libelle.text);

            r.Sous = Texte(t.transform, "SousTexte", sousTitre, CssCorpsConsigne, EncreDuTexte);
            r.Sous.alignment = TextAlignmentOptions.Center;
            r.Sous.enableWordWrapping = true;
            if (suivreSous) suivre(r.Sous, r.Sous.text);

            bool consomme = false;
            if (surTap != null)
            {
                r.Tap = Retour.NouveauBouton(t);
                r.Tap.targetGraphic = papier;
                r.Tap.onClick.AddListener(() =>
                {
                    if (consomme) { consomme = false; return; }
                    surTap();
                });
            }
            if (surAppuiLong != null)
            {
                r.Appui = t.AddComponent<LongPressButton>();
                r.Appui.OnLongPressCompleted += () =>
                {
                    consomme = true;
                    surAppuiLong();
                };
            }
            return r;
        }

        /// <summary>S03 — le texte n'est JAMAIS coupé (« RÉPARER TRAITEMENT DES EAUX DORN », 32 signes). Trois paliers, dans
        /// cet ordre : une ligne de 12 à 9 CSS à .22em ; une ligne à 9 CSS à .16em ; deux lignes à 9 CSS à .16em. Pas
        /// d'auto-size TMP : avec le repli il passerait à deux lignes avant de réduire. La largeur utile est celle du châssis
        /// (⑨ et ⑩), pas celle du rect, qui n'est pas encore mis en page ici.</summary>
        private void CalerLeTitre(TextMeshProUGUI t)
        {
            float utile = Px(CssLargeurUtile - CssMargeDeMesure);
            t.enableAutoSizing = false;
            t.enableWordWrapping = false;
            t.characterSpacing = EspacementLarge;
            float large = LargeurDUneLigne(t);
            if (large <= utile) return;
            float reduit = t.fontSize * utile / large;    // la largeur est proportionnelle au corps
            if (reduit >= Px(CssCorpsPlancher)) { t.fontSize = reduit; return; }
            t.fontSize = Px(CssCorpsPlancher);
            t.characterSpacing = EspacementSerre;
            t.enableWordWrapping = LargeurDUneLigne(t) > utile;
        }

        private static float LargeurDUneLigne(TextMeshProUGUI t) =>
            t.GetPreferredValues(t.text, Mathf.Infinity, Mathf.Infinity).x;

        private TextMeshProUGUI Texte(Transform parent, string nom, string texte, float corpsCss, Color couleur)
        {
            GameObject go = NewUI(nom, parent);
            TextMeshProUGUI t = go.AddComponent<TextMeshProUGUI>();
            t.text = texte;
            t.color = couleur;
            t.fontSize = Px(corpsCss);
            t.font = DesignTokens.Current.primaryFont;
            t.raycastTarget = false;
            return t;
        }

        private static void Filet(Transform parent, string nom, float retrait, int rayon, float epaisseur, Color couleur)
        {
            GameObject go = NewUI(nom, parent);
            Etirer((RectTransform)go.transform, retrait);
            Image img = go.AddComponent<Image>();
            img.sprite = ProceduralUI.RoundedRectOutline(rayon, epaisseur, couleur);
            img.type = Image.Type.Sliced;
            img.raycastTarget = false;
            go.AddComponent<LayoutElement>().ignoreLayout = true;
        }

        private static GameObject NewUI(string nom, Transform parent)
        {
            GameObject go = new GameObject(nom, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return go;
        }

        private static void Etirer(RectTransform rt, float retrait)
        {
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(retrait, retrait); rt.offsetMax = new Vector2(-retrait, -retrait);
        }

        private static Color Hex(string h)
        {
            ColorUtility.TryParseHtmlString(h, out Color c);
            return c;
        }
    }
}
