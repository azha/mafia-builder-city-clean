using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using MafiaCleanCity.Shell;
using MafiaCleanCity.Theme;

namespace MafiaCleanCity.Operational.Exceptions
{
    /// <summary>CELUI QUI PARLE, AU COMPTOIR — `.parle` de `ecrans-brennar-4.html`, cadres 14 (⑨) et 15 (⑩) : le médaillon 60 /
    /// r18 au buste (ou le « B » de la ville), la bulle de verre masquée (rayon 14, `linear-gradient(160deg, rgba(28,40,60,.9),
    /// rgba(12,18,30,.96))`, bord 1px #ffffff2a), sa QUEUE, le nom en serif or-vif, la ligne « · rôle · lieu », les pastilles
    /// (`.chip`), la réplique en serif crème.
    /// ⑩-1 — UN seul code pour ⑨ et ⑩ : la maquette dessine la même bulle sur les deux cadres ; ⑨-4 l'avait écrite dans
    /// `ExceptionQueueController` (juge r1 M4, M5), ⑩ montrait « Votre lieutenant » et une ligne de bandes. Déplacé tel quel
    /// (mêmes noms d'objets : les gardes R13ter les lisent) ; chaque écran fournit son échelle (`px`, `pxI` — la série 4
    /// mesurée sur SA racine) et son suivi de textes.
    /// ⚠️ Ce qui VARIE entre les écrans est passé en argument, jamais recalculé ici : le contexte (le rôle vient de la jointure
    /// du roster, que ⑨ seul possède), la réplique (⑩ y ajoute « Je fais quoi ? »), les pastilles (⑩ ajoute la confiance).</summary>
    public sealed class ParleurAuComptoir
    {
        private readonly Func<float, float> px;
        private readonly Func<float, int> pxI;
        private readonly Action<TextMeshProUGUI, string> suivre;

        /// <summary>S03 — le contexte entre-t-il au corpus suivi ? Non quand il porte une ENSEIGNE servie : un nom propre peut porter
        /// un chiffre (« Remise du 3 », atelier §3.11 §5) qui n'est pas un scalaire (R2.2) — même statut que le compte d'escalades.</summary>
        public bool ContexteSuivi { get; set; } = true;

        /// <summary>O13 — une JAUGE reçoit une échelle, jamais un chiffre : un titre, des crans (`Rang` + 1 pleins sur `Crans`), puis
        /// la pastille. `Rang` −1 (hors domaine) ⇒ aucun cran, le mot reste. Les noms sont ceux de l'arbre lu par les gardes.</summary>
        public struct Jauge
        {
            public string Nom, Titre, Mot;
            public int Rang, Crans;
        }

        public static Jauge JaugeDeGravite(string bande) => new Jauge
        {
            Nom = "Gravite", Titre = I18n.Libelle.Gabarit("exceptions.jauge.gravite", "gravité"), Mot = ExceptionBandes.Gravite(bande),
            Rang = ExceptionBandes.RangGravite(bande), Crans = ExceptionBandes.DomaineGravite.Length,
        };

        public static Jauge JaugeDePriorite(string bande) => new Jauge
        {
            Nom = "Priorite", Titre = I18n.Libelle.Gabarit("exceptions.jauge.priorite", "priorité"), Mot = ExceptionBandes.Priorite(bande),
            Rang = ExceptionBandes.RangPriorite(bande), Crans = ExceptionBandes.DomainePriorite.Length,
        };

        public static Jauge JaugeDeConfiance(string bande) => new Jauge
        {
            Nom = "Confiance", Titre = I18n.Libelle.Gabarit("exceptions.jauge.certitude", "sa certitude"), Mot = ExceptionBandes.Confiance(bande),
            Rang = ExceptionBandes.RangConfiance(bande), Crans = ExceptionBandes.DomaineConfiance.Length,
        };

        public ParleurAuComptoir(Func<float, float> px, Func<float, int> pxI, Action<TextMeshProUGUI, string> suivre)
        {
            this.px = px;
            this.pxI = pxI;
            this.suivre = suivre ?? ((t, s) => { });
        }

        private float Px(float css) => px(css);
        private int PxI(float css) => pxI(css);

        private static Color Creme => DesignTokens.Current.hudCreme;
        private static Color Creme2 => DesignTokens.Current.hudCremeSecondary;
        private static Color OrVif => DesignTokens.Current.hudMoneyGold;

        /// <summary>La rangée `.parle{display:flex; gap:10px; align-items:flex-end}` — chaque écran règle ensuite l'expansion verticale
        /// (⑨ : coupée après construction ; ⑩ : `EpouserLeTexte`).</summary>
        public RectTransform ConstruireRangee(Transform parent, float ecartCss)
        {
            RectTransform rangee = (RectTransform)NewUI("Parle", parent).transform;
            HorizontalLayoutGroup hp = rangee.gameObject.AddComponent<HorizontalLayoutGroup>();
            hp.spacing = Px(ecartCss);
            hp.childControlWidth = true; hp.childControlHeight = true;
            hp.childForceExpandWidth = false; hp.childForceExpandHeight = true;
            hp.childAlignment = TextAnchor.LowerLeft;
            return rangee;
        }

        /// <summary>⑩ (relecture f1 §I.6, planche A2 de 20260926-044215) : la bulle ÉPOUSE son texte au lieu d'être étirée sur la
        /// hauteur de la rangée — « un grand vide sous la réplique ». ⑨ garde la bulle en bas (`.parle{align-items:flex-end}`,
        /// cadre 14) ; ⑩ n'est pas un comptoir : le haut de la carte porte la parole, les options suivent. Pur sur la rangée.</summary>
        public static void EpouserLeTexte(RectTransform rangee)
        {
            HorizontalLayoutGroup hp = rangee != null ? rangee.GetComponent<HorizontalLayoutGroup>() : null;
            if (hp == null) return;
            hp.childForceExpandHeight = false;
            hp.childAlignment = TextAnchor.UpperLeft;
        }

        /// <summary>Le médaillon et la bulle de `c`, dans `rangee` (vidée d'abord par l'appelant). Rend la bulle.</summary>
        public GameObject Construire(Transform rangee, ExceptionCardDto c, string contexte, string replique, params Jauge[] jauges)
        {
            bool ville = !ExceptionBandes.ParleUnLieutenant(c);
            GameObject med = MedaillonAuComptoir.Construire(rangee, "MedaillonParleur", Px(60f), Px(18f),
                Mathf.Max(1f, Px(1f)), ville ? null : Resources.Load<Sprite>(MedaillonAuComptoir.CheminBusteLieutenant));
            if (ville) LettreDeLaVille(med.transform, 20f);

            GameObject bulle = NewUI("Bulle", rangee);
            LayoutElement leBulle = bulle.AddComponent<LayoutElement>();
            leBulle.flexibleWidth = 1;
            Image forme = bulle.AddComponent<Image>();
            forme.sprite = ProceduralUI.RoundedRectMask(PxI(14f));
            forme.type = Image.Type.Sliced;
            forme.color = Color.white;
            bulle.AddComponent<Mask>().showMaskGraphic = false;
            GameObject verre = NewUI("Verre", bulle.transform);
            Etirer((RectTransform)verre.transform, 0f);
            verre.AddComponent<LayoutElement>().ignoreLayout = true;
            Image verreImg = verre.AddComponent<Image>();
            verreImg.sprite = ProceduralUI.LinearGradient(64, 160f, VerreBulleHaut, VerreBulleBas);
            verreImg.raycastTarget = false;
            Filet(bulle.transform, "Bord", 0f, PxI(14f), Mathf.Max(1f, Px(1f)), BordBulle);
            Queue(rangee);

            VerticalLayoutGroup v = bulle.AddComponent<VerticalLayoutGroup>();
            v.padding = new RectOffset(PxI(12f), PxI(12f), PxI(9f), PxI(9f));
            v.spacing = Px(3f);
            v.childControlWidth = true; v.childControlHeight = true;
            v.childForceExpandWidth = true; v.childForceExpandHeight = false;

            TextMeshProUGUI nom = Texte(bulle.transform, "QuiNom", ExceptionBandes.Locuteur(c), 12f, OrVif);
            nom.font = DesignTokens.Current.hudSerifFont;
            nom.fontStyle = FontStyles.Bold;
            suivre(nom, nom.text);

            if (!string.IsNullOrEmpty(contexte))
            {
                TextMeshProUGUI ctx = Texte(bulle.transform, "QuiContexte", contexte, 8f, Creme2);
                ctx.fontStyle = FontStyles.UpperCase;
                ctx.characterSpacing = 14f;                      // `.bulle .qui{letter-spacing:.14em}`
                ctx.enableWordWrapping = true;
                if (ContexteSuivi) suivre(ctx, ctx.text);
            }

            GameObject rangPastilles = NewUI("Pastilles", bulle.transform);
            HorizontalLayoutGroup hp = rangPastilles.AddComponent<HorizontalLayoutGroup>();
            hp.spacing = Px(5f);
            hp.childControlWidth = true; hp.childControlHeight = true;
            hp.childForceExpandWidth = false; hp.childForceExpandHeight = false;
            hp.childAlignment = TextAnchor.MiddleLeft;
            LayoutElement lePastilles = rangPastilles.AddComponent<LayoutElement>();
            lePastilles.flexibleHeight = 0f;   // ⑩ : la rangée ne prend jamais la hauteur libre de la bulle
            foreach (Jauge j in jauges) Colonne(rangPastilles.transform, j);

            TextMeshProUGUI dit = Texte(bulle.transform, "Replique", replique, 13f, Creme);
            dit.font = DesignTokens.Current.hudSerifFont;
            dit.enableWordWrapping = true;
            // `.bulle p{line-height:1.3}` : TMP AJOUTE des centièmes de cadratin à l'interligne naturel de la police (juge r2 C5).
            dit.lineSpacing = (1.3f - dit.font.faceInfo.lineHeight / dit.font.faceInfo.pointSize) * 100f;
            // ⚠️ Texte du PRODUCTEUR : chrome, suivi au composant et pas au corpus (il peut porter des chiffres — en-tête R2.2).
            return bulle;
        }

        /// <summary>`Jauge{Nom}/{Tete/{Titre, CranPlein|CranVide × n}, {Nom}/Lib}` : la ligne titre + crans, puis la pastille.
        /// La couleur ne porte rien : un cran plein est un disque, un cran vide son contour, tous deux crème-2.</summary>
        private void Colonne(Transform parent, Jauge j)
        {
            GameObject col = NewUI("Jauge" + j.Nom, parent);
            VerticalLayoutGroup v = col.AddComponent<VerticalLayoutGroup>();
            v.spacing = Px(2f);
            v.childControlWidth = true; v.childControlHeight = true;
            v.childForceExpandWidth = false; v.childForceExpandHeight = false;

            GameObject tete = NewUI("Tete", col.transform);
            HorizontalLayoutGroup h = tete.AddComponent<HorizontalLayoutGroup>();
            h.spacing = Px(2f);
            h.childControlWidth = true; h.childControlHeight = true;
            h.childForceExpandWidth = false; h.childForceExpandHeight = false;
            h.childAlignment = TextAnchor.MiddleLeft;
            TextMeshProUGUI titre = Texte(tete.transform, "Titre", j.Titre, 6.5f, Creme2);
            titre.fontStyle = FontStyles.UpperCase;
            suivre(titre, titre.text);
            if (j.Rang >= 0)
                for (int i = 0; i < j.Crans; i++) Cran(tete.transform, i <= j.Rang);

            Pastille(col.transform, j.Nom, j.Mot);
        }

        private void Cran(Transform parent, bool plein)
        {
            string nom = "CranVide";
            if (plein) nom = "CranPlein";
            GameObject go = NewUI(nom, parent);
            LayoutElement le = go.AddComponent<LayoutElement>();
            le.minWidth = le.preferredWidth = Px(4f);
            le.minHeight = le.preferredHeight = Px(4f);
            if (go.GetComponent<CanvasRenderer>() == null) go.AddComponent<CanvasRenderer>();   // sans lui rien ne dessine, et la console se tait
            Image img = go.AddComponent<Image>();
            if (plein) img.sprite = ProceduralUI.RadialDisc(PxI(4f), Creme2, Creme2);
            else img.sprite = ProceduralUI.Ring(PxI(4f), Mathf.Max(1f, Px(1f)), Creme2);
            img.raycastTarget = false;
        }

        private void Pastille(Transform parent, string nom, string texte)
        {
            GameObject go = NewUI(nom, parent);
            Image bord = go.AddComponent<Image>();
            bord.sprite = ProceduralUI.RoundedRectOutline(PxI(7f), Mathf.Max(1f, Px(1f)), Creme2);
            bord.type = Image.Type.Sliced;
            bord.raycastTarget = false;
            HorizontalLayoutGroup h = go.AddComponent<HorizontalLayoutGroup>();
            h.padding = new RectOffset(PxI(5f), PxI(5f), PxI(1f), PxI(1f));
            h.childControlWidth = true; h.childControlHeight = true;
            // ⑩ (§G de la passe UX, planche A2) : « LÉGÈRE · À SURVEILLER · IL EST SÛR » étirées en GRANDS CADRES VIDES. Le groupe gardait
            // `childForceExpandHeight` par défaut (vrai) : Unity lui donne alors une hauteur FLEXIBLE de 1, qui remonte à la rangée des
            // pastilles, et la bulle étirée par la rangée `.parle` leur versait toute sa hauteur libre. ⇒ ni expansion, ni flexible.
            h.childForceExpandWidth = false; h.childForceExpandHeight = false;
            TextMeshProUGUI t = Texte(go.transform, "Lib", texte, 6.5f, Creme2);
            t.fontStyle = FontStyles.UpperCase;
            t.characterSpacing = 8f;                              // `.chip{letter-spacing:.08em}`
            suivre(t, t.text);
        }

        /// <summary>`.bulle::before{left:-7px; bottom:10px; 12×12; rotate(45deg)}` — la queue qui pointe vers le médaillon, de la
        /// couleur du bas du verre. Elle DÉBORDE de la bulle (qui masque ses enfants) : elle vit donc dans la rangée `.parle`,
        /// hors mise en page, JUSTE APRÈS la bulle — un `::before` se peint PAR-DESSUS le bord de son porteur : dessous, le liseré
        /// barrait la jonction (juge r2 B7). Elle porte ses deux bords sortants, placée par ancres depuis la CSS — médaillon 60 + écart 10 − 7 px de
        /// débord, 10 px du bas (la bulle est posée au bas de la rangée : leurs bas coïncident).</summary>
        private void Queue(Transform rangee)
        {
            GameObject q = NewUI("QueueBulle", rangee);
            q.AddComponent<LayoutElement>().ignoreLayout = true;
            RectTransform rt = (RectTransform)q.transform;
            rt.anchorMin = rt.anchorMax = new Vector2(0f, 0f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(Px(12f), Px(12f));
            rt.anchoredPosition = new Vector2(Px(60f + 10f - 7f + 6f), Px(10f + 6f));
            rt.localRotation = Quaternion.Euler(0f, 0f, 45f);
            Image img = q.AddComponent<Image>();
            img.color = VerreBulleBas;
            img.raycastTarget = false;
            // CSS `border-left` + `border-bottom` sous `rotate(45deg)` horaire ; ici la rotation est ANTI-horaire : gauche + HAUT.
            float trait = Mathf.Max(1f, Px(1f));
            BordDeQueue(q.transform, "FiletGauche", Vector2.zero, new Vector2(0f, 1f), new Vector2(trait, 0f));
            BordDeQueue(q.transform, "FiletHaut", new Vector2(0f, 1f), Vector2.one, new Vector2(0f, trait));
        }

        private static void BordDeQueue(Transform queue, string nom, Vector2 ancreMin, Vector2 ancreMax, Vector2 taille)
        {
            GameObject go = NewUI(nom, queue);
            RectTransform rt = (RectTransform)go.transform;
            rt.anchorMin = ancreMin; rt.anchorMax = ancreMax;
            rt.pivot = ancreMin;                                       // gauche : pivot en bas à gauche ; haut : en haut à gauche
            if (ancreMin.y > 0f) rt.pivot = new Vector2(0f, 1f);
            rt.sizeDelta = taille;
            rt.anchoredPosition = Vector2.zero;
            Image img = go.AddComponent<Image>();
            img.color = BordBulle;
            img.raycastTarget = false;
        }

        /// <summary>`border:1px solid #ffffff2a` sur le verre de la bulle : l'opacité CSS est en sRGB, Unity compose en linéaire
        /// (juge r2 B6 : recopiée, elle sortait 1,7× trop claire). Fond : le milieu du dégradé du verre.</summary>
        private static Color BordBulle
        {
            get
            {
                Color fond = Color.Lerp(Hex("#1c283c"), DesignTokens.Current.hudBarGlassBottom, 0.5f);
                return new Color(1f, 1f, 1f, ProceduralUI.AlphaSrgbVersLineaire(Color.white, fond, 0x2a / 255f));
            }
        }

        /// <summary>Le « B » or-vif de la ville (`.ville-b`, Georgia gras), dans un médaillon sans buste.</summary>
        public void LettreDeLaVille(Transform medaillon, float corps)
        {
            TextMeshProUGUI b = Texte(medaillon, "VilleB", "B", corps, OrVif);
            b.font = DesignTokens.Current.hudSerifFont;
            b.fontStyle = FontStyles.Bold;
            b.alignment = TextAlignmentOptions.Center;
            b.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            var brt = (RectTransform)b.transform;
            brt.anchorMin = Vector2.zero; brt.anchorMax = Vector2.one;
            brt.offsetMin = Vector2.zero; brt.offsetMax = Vector2.zero;
        }

        // `rgba(28,40,60,.9)` / `rgba(12,18,30,.96)` : le haut sans jeton proche (d = 7,3), le bas par `hudBarGlassBottom`
        // (d = 1,4, TD-612). Opacités CSS passées par l'ajustement linéaire (la bulle flotte sur le décor).
        private static Color VerreBulleHaut
        {
            get { Color c = Hex("#1c283c"); c.a = ProceduralUI.AlphaVoileSurFondQuelconque(c, 0.90f, out _); return c; }
        }
        private static Color VerreBulleBas
        {
            get
            {
                Color t = DesignTokens.Current.hudBarGlassBottom;
                Color c = new Color(t.r, t.g, t.b, 1f);
                c.a = ProceduralUI.AlphaVoileSurFondQuelconque(c, 0.96f, out _);
                return c;
            }
        }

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
