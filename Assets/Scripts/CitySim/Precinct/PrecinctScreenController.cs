using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.UI;
using MafiaCleanCity.Shell;
using MafiaCleanCity.Theme;
using MafiaCleanCity.CityMap;
using MafiaCleanCity.CitySim.Inspection;
using MafiaCleanCity.I18n;
using TMPro;

namespace MafiaCleanCity.CitySim.Precinct
{
    // ⑰ LES COMMISSARIATS — le tableau d'observation (cadre 31) : une fiche punaisée par commissariat servi, ce qu'il croit, à
    // quel point il patrouille, et vos bâtiments dans son ressort. Design : `2026-12-23-dire-comment-agir.md` §3.
    //
    // MATIÈRE — `world/districts` (les `precinct_id` distincts et les noms des quartiers), puis en parallèle, par commissariat,
    // `city/precinct/:id/belief` et `…/patrol`, plus `me/buildings`. Aucune correspondance district → commissariat n'est calculée ici.
    //
    // ⛔ ERREUR ≠ REPOS. Un 404 = ligne absente = au repos (DORMANT, QUIET : ce que le back servira lui-même). Toute autre
    // erreur laisse la fiche avec son titre et ses quartiers, tampon « — » (croyance) ou aucune pastille pleine (patrouille) ;
    // la moitié bien lue reste affichée. Une fiche dont UNE des deux lectures a échoué, ou rend une valeur hors domaine
    // (croyance comme patrouille), est « en erreur » : le pied ne peut plus affirmer « aucun ne dort » sur un savoir incomplet.
    public class PrecinctScreenController : MonoBehaviour, IShellTenant
    {
        [Header("Backend")]
        private string baseUrlPose;   // posée par un appelant (tests, shell) ; sinon la source unique
        private string baseUrl { get => baseUrlPose ?? MafiaCleanCity.AdresseDuBack.Url; set => baseUrlPose = value; }

        /// <summary>⛔ LE SEUL PRÉDICAT HONNÊTE POUR UNE CAPTURE. Attendre qu'un CHAMP arrive
        /// n'est pas attendre que l'écran soit DESSINÉ. Ce compteur monte à la FIN de chaque `Rendre()`, panne comprise : une
        /// propriété structurelle, qui ne dépend d'aucun champ ni d'aucun ordre de requêtes.</summary>
        public int RendusEffectues { get; private set; }

        private const float K = 1280f / 300f;
        private static float Px(float cssPx) => cssPx * K;

        // Les couleurs du cadre 31 (`.fiche-p`, `.etat-p`, `.pat-p`, `.note-p`, `.pied-cork`), une fois.
        private static Color PapierHaut => new Color32(0xe8, 0xdc, 0xc0, 255);
        private static Color PapierBas => new Color32(0xd6, 0xc8, 0xa4, 255);
        private static Color Encre => new Color32(0x2b, 0x26, 0x22, 255);
        private static Color EncreFaible => new Color32(0x5a, 0x46, 0x29, 255);
        private static Color FondDeLaVignette => new Color32(0x1f, 0x2a, 0x3a, 255);
        private static Color TraitDeLaMaison => new Color32(0x7a, 0x8a, 0x9a, 255);
        private static Color RougeChasse => new Color32(0x8a, 0x2a, 0x18, 255);
        private static Color OcreSoupcon => new Color32(0x8a, 0x5a, 0x12, 255);
        private static Color BleuVeille => new Color32(0x1f, 0x6f, 0x74, 255);
        private static Color CremeDuPied => new Color32(0xf3, 0xea, 0xd6, 255);
        // ⛔ Les alphas de la maquette (#2b262233, #2b262244, #8a2a180d) sont mélangés ICI en sRGB, comme le navigateur, sur le
        // papier à la hauteur de l'élément : Unity compose en linéaire, une opacité recopiée ne rendrait pas la même teinte.
        private static Color Papier(float hauteur) => Color.Lerp(PapierHaut, PapierBas, hauteur);
        private static Color BordDeLaVignette => Color.Lerp(FondDeLaVignette, Encre, 0x44 / 255f);
        private static Color FondDuTamponDeChasse => Color.Lerp(Papier(0.65f), RougeChasse, 0x0d / 255f);
        private static Color PastilleVide => Color.Lerp(Papier(0.75f), Encre, 0x33 / 255f);
        private static Color FiletDeLaNote => Color.Lerp(Papier(0.9f), Encre, 0x44 / 255f);

        /// <summary>L'ordre des règles CSS : `-1deg`, puis pairs `1.2deg`, puis multiples de 3 `-.4deg`. CSS tourne en sens horaire,
        /// Unity en anti-horaire : les signes sont inversés ici. `rang` compte à partir de 1.</summary>
        private static float InclinaisonDeLaFiche(int rang) => rang % 3 == 0 ? 0.4f : rang % 2 == 0 ? -1.2f : 1f;
        private const float InclinaisonDuTampon = 2f;   // `rotate(-2deg)`, en plus de sa fiche

        private PrecinctClient client;
        private bool initialise;
        private RectTransform contenu;
        private TextMeshProUGUI titreDuLiege, sousTitre;
        private DecorPose decorPose;

        // ce que `Rendre()` dessine : posé par `Charger` (ou par le crochet de test), jamais écrit par les coroutines de lecture
        private List<DistrictDto> districts;
        private Dictionary<int, LecturesDuCommissariat> lectures;
        private BatimentPossedeDto[] batiments;
        private int chargement;   // le numéro du chargement courant : la réponse d'un ancien `SetToken` ne rend rien

        private void Awake() => Init();

        private void Init()
        {
            if (initialise) return;
            initialise = true;
            client = new PrecinctClient { BaseUrl = baseUrl };
            Construire();
        }

        public void SetMountParent(Transform parent)
        {
            Init();
            // ⛔ Sans ces quatre lignes le rect reste à 100x100 et l'écran ne dessine RIEN.
            RectTransform rt = (RectTransform)transform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            // ⛔⛔ ET L'ORDRE DE FRATRIE DÉCIDE DE CE QU'ON VOIT. Mesuré le 2026-09-02 sur deux
            // captures : `rect=1280x960`, `frere=1/8` — l'écran était de la BONNE taille, au BON
            // endroit, sous le BON canvas, et SIX frères se dessinaient par-dessus. La capture
            // montrait la carte de la ville, l'autonomie et le dock ; l'écran, nulle part.
            // ⇒ Un locataire monté en surimpression doit être le DERNIER enfant, sinon il est
            // rendu dessous. C'est une propriété STRUCTURELLE — elle ne dépend d'aucun pixel,
            // d'aucune résolution, d'aucune couleur — et c'est la seule classe de garde qui ait
            // fermé ce genre de défaut ici.
            transform.SetAsLastSibling();
        }


        /// <summary>⛔⛔ CE HOOK-CI EST LE BON, ET LES DEUX PRÉCÉDENTS ÉTAIENT DÉCORATIFS.
        /// Lu dans le corps du shell (`AppShell.ConstruireLocataire`), pas déduit :
        ///   1. `host = new GameObject(...)`      — créé à la racine, SANS parent
        ///   2. `host.transform.SetParent(slot)`  — le parent change ICI
        ///   3. `host.AddComponent&lt;T&gt;()`         — le composant naît APRÈS
        ///   4. `tenant.SetMountParent(slot)`     — puis `SetToken`, même frame
        /// ⇒ `OnTransformParentChanged` ne pouvait JAMAIS tirer : au moment du re-parentage,
        /// ce composant n'existait pas. Un dispositif qui nomme un mécanisme réel et ne
        /// s'exécute jamais — et il a survécu deux runs en passant pour un correctif, parce que
        /// six écrans sur sept étaient déjà derniers SANS lui.
        /// ⇒ Et poser l'ordre en (4) ne suffit pas non plus : la mesure dit `frère 6 sur 11`,
        /// donc des frères s'ajoutent APRÈS la fenêtre synchrone du montage.
        /// ⇒ `Start()` s'exécute à la frame SUIVANTE — après tout ce que le shell fait en
        /// synchrone. C'est le premier instant où « être dernier » est stable.
        /// ★ La leçon vaut plus que la ligne : *avant d'écrire un hook, lire le CORPS de ce qui
        /// l'appelle, et se demander si l'événement qu'il observe peut seulement se produire.*</summary>
        private void Start()
        {
            if (transform.parent != null) transform.SetAsLastSibling();
        }


        public void SetToken(string bearer)
        {
            Init();
            if (!string.IsNullOrEmpty(bearer)) StartCoroutine(Charger(bearer, ++chargement));
        }

        // ═══ CHARGEMENT — 1 appel, puis 12 + 1 en parallèle, puis UN rendu ═════════════════════════

        private sealed class Attente { public int EnCours; }

        private IEnumerator Charger(string bearer, int numero)
        {
            List<DistrictDto> monde = null;
            yield return new WorldApiClient { BaseUrl = baseUrl }.GetDistricts(d => monde = d, _ => { });
            if (numero != chargement) yield break;

            var lus = new Dictionary<int, LecturesDuCommissariat>();
            BatimentPossedeDto[] possedes = null;
            var attente = new Attente();   // propre à CE chargement : un ancien ne décompte jamais celui-ci
            foreach (int id in TableauDesCommissariats.Commissariats(monde))
            {
                var l = lus[id] = new LecturesDuCommissariat();
                string precinct = id.ToString(CultureInfo.InvariantCulture);
                Lancer(attente, client.LireCroyance(precinct, bearer, c => l.Croyance = Releve.Lu(c.belief), (code, _) => l.Croyance = Releve.Rate(code)));
                Lancer(attente, client.LirePatrouille(precinct, bearer, p => l.Patrouille = Releve.Lu(p.patrol_heat), (code, _) => l.Patrouille = Releve.Rate(code)));
            }
            // en échec : les fiches s'affichent, sans note
            if (lus.Count > 0) Lancer(attente, new MesBatimentsClient { BaseUrl = baseUrl }.Lire(bearer, b => possedes = b, (_, __) => { }));
            while (attente.EnCours > 0) yield return null;
            if (numero != chargement) yield break;

            districts = monde;
            lectures = lus;
            batiments = possedes;
            Rendre();
        }

        private void Lancer(Attente attente, IEnumerator lecture)
        {
            attente.EnCours++;
            StartCoroutine(Suivre(attente, lecture));
        }

        private static IEnumerator Suivre(Attente attente, IEnumerator lecture)
        {
            yield return lecture;
            attente.EnCours--;
        }

        /// <summary>Crochet de test (patron `RendrePourTest` de ⑮) : pose les corps FABRIQUÉS (districts, les deux lectures de chaque
        /// commissariat avec leur code d'erreur, les bâtiments), puis appelle le MÊME `Rendre()`, sans réseau.
        /// Ne prouve jamais que le back sert ces corps.</summary>
        public void RendrePourTest(List<DistrictDto> monde, Dictionary<int, LecturesDuCommissariat> lus, BatimentPossedeDto[] possedes)
        {
            Init();
            chargement++;
            districts = monde;
            lectures = lus;
            batiments = possedes;
            Rendre();
        }

        /// <summary>Le liège (et son liseré) commence sous max(barre, bande) comme la pile : sans cela, sur un écran haut, la barre et la bande
        /// coïncident ou non selon le format et le titre se colle au liseré.</summary>
        private void LateUpdate()
        {
            if (RendusEffectues == 0 || decorPose == null || decorPose.Spec == null) return;
            float h = ((RectTransform)decorPose.transform).rect.height, e = decorPose.Echelle;
            if (h < 1f || e <= 1e-4f) return;
            float haut = Mathf.Max(ShellChrome.TopInsetPx, decorPose.Spec.Bande * h);
            decorPose.FixerLaHauteurDuSupport((h - haut) / e);
        }

        // ═══ RENDU ══════════════════════════════════════════════════════════════════════════════════

        private void Rendre()
        {
            for (int i = contenu.childCount - 1; i >= 0; i--)
            {
                GameObject ancien = contenu.GetChild(i).gameObject;
                ancien.SetActive(false);   // la destruction est différée : un objet éteint ne pèse plus dans la mise en page
                UnityEngine.Object.Destroy(ancien);
            }

            List<int> ids = TableauDesCommissariats.Commissariats(districts);
            titreDuLiege.text = Libelle.Gabarit("plus.entree.le_commissariat", "Le commissariat");   // le mot du menu (NOMMER ⑰)
            sousTitre.text = ids.Count == 0 ? "" : Libelle.Gabarit("police.bloc.combien_commissariats_releve_de_nos_guetteurs",
                "{combien} commissariats · relevé de nos guetteurs", Params("combien", ids.Count));

            var fiches = new List<LecturesDuCommissariat>(ids.Count);
            foreach (int id in ids)
                fiches.Add(lectures != null && lectures.TryGetValue(id, out LecturesDuCommissariat l) ? l : new LecturesDuCommissariat());

            if (TableauDesCommissariats.RienNaRepondu(fiches))
            {
                Panne();
                RendusEffectues++;
                return;
            }

            Dictionary<int, int> chezVous = TableauDesCommissariats.BatimentsParCommissariat(batiments, districts);
            GameObject grille = Bloc("Grille", contenu, false, Px(8f));
            Transform rangee = null;
            for (int i = 0; i < ids.Count; i++)
            {
                if (i % 2 == 0)
                {
                    GameObject r = Bloc("Rang_" + (i / 2), grille.transform, true, Px(8f));
                    r.GetComponent<HorizontalLayoutGroup>().childForceExpandHeight = true;   // deux fiches d'une rangée : la même hauteur
                    rangee = r.transform;
                }
                chezVous.TryGetValue(ids[i], out int n);
                Fiche(rangee, i + 1, ids[i], fiches[i], n);
            }
            // un nombre impair : la dernière fiche garde sa demi-largeur
            if (ids.Count % 2 == 1) DemiColonne(Objet("Vide", rangee));

            Pied(fiches);
            RendusEffectues++;
        }

        private static Dictionary<string, string> Params(string nom, int valeur) =>
            new Dictionary<string, string> { { nom, valeur.ToString(CultureInfo.InvariantCulture) } };

        private static void DemiColonne(GameObject go)
        {
            LayoutElement le = go.AddComponent<LayoutElement>();
            le.minWidth = 0f; le.preferredWidth = 0f; le.flexibleWidth = 1f;
        }

        private void Fiche(Transform rangee, int rang, int id, LecturesDuCommissariat lu, int chezVous)
        {
            GameObject fiche = Bloc("Fiche_" + id, rangee, false, 0f);
            DemiColonne(fiche);
            fiche.GetComponent<VerticalLayoutGroup>().padding = new RectOffset((int)Px(8f), (int)Px(8f), (int)Px(16f), (int)Px(7f));
            Image papier = fiche.AddComponent<Image>();
            papier.sprite = ProceduralUI.DegradeLineaire(170f, new[] { (0f, PapierHaut), (1f, PapierBas) }, Px(136f), Px(170f));
            PapiersDePolice.Epingler(fiche, InclinaisonDeLaFiche(rang), Px);   // avant le contenu

            Vignette(fiche.transform);
            Espace(fiche.transform, Px(4f));

            TextMeshProUGUI numero = Ecrit(fiche.transform, "Numero",
                Libelle.Gabarit("police.bloc.precinct_n", "Commissariat {n}", Params("n", id)), Px(8.5f), Encre, PapiersDePolice.Mono(true));
            numero.characterSpacing = 14f;
            numero.fontStyle = FontStyles.UpperCase;

            // chaque nom reste entier : la ligne ne casse qu'entre deux quartiers
            var noms = TableauDesCommissariats.Quartiers(districts, id);
            Ecrit(fiche.transform, "Quartiers", "<nobr>" + string.Join(" ·</nobr> <nobr>", noms) + "</nobr>", Px(7.5f), EncreFaible,
                  PapiersDePolice.Italique());

            Espace(fiche.transform, Px(4f));
            Tampon(fiche.transform, TableauDesCommissariats.Croyance(lu.Croyance));
            Espace(fiche.transform, Px(5f));
            Patrouilles(fiche.transform, TableauDesCommissariats.RangDePatrouille(TableauDesCommissariats.Patrouille(lu.Patrouille)));
            if (chezVous > 0) Note(fiche.transform, chezVous);
        }

        /// <summary>`.photo` : l'aplat de nuit, son liseré, la maison au trait (SVG 24×24 dessiné à 20 px CSS, trait 1,4).</summary>
        private static void Vignette(Transform fiche)
        {
            GameObject photo = Objet("Photo", fiche);
            photo.AddComponent<Image>().color = FondDeLaVignette;
            LayoutElement le = photo.AddComponent<LayoutElement>();
            le.minHeight = le.preferredHeight = Px(34f);
            Cadre(photo.transform, Px(1f), BordDeLaVignette);

            GameObject maison = Objet("Maison", photo.transform);
            int cote = (int)Px(20f);
            float u = cote / 24f;
            Vector2 P(float x, float y) => new Vector2(x * u, y * u);
            var traces = new List<IList<Vector2>>
            {
                new List<Vector2> { P(4f, 20f), P(20f, 20f) },
                new List<Vector2> { P(6f, 20f), P(6f, 9f), P(12f, 5f), P(18f, 9f), P(18f, 20f) },
                new List<Vector2> { P(10f, 20f), P(10f, 15f), P(14f, 15f), P(14f, 20f) },
            };
            Image im = maison.AddComponent<Image>();
            im.sprite = ProceduralUI.Chemin(cote, cote, traces, 1.4f * u, TraitDeLaMaison);
            im.raycastTarget = false;
            RectTransform rt = (RectTransform)maison.transform;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(cote, cote);
        }

        private static void Tampon(Transform fiche, string croyance)
        {
            Color teinte = croyance == "HUNTING" ? RougeChasse : croyance == "SUSPICIOUS" ? OcreSoupcon
                         : croyance == "WATCHFUL" || croyance == "DORMANT" ? BleuVeille : Encre;
            GameObject t = Bloc("Tampon", fiche, false, 0f);
            // `border:2px` + `padding:2px 0` : 2 px CSS sur les côtés, 4 en haut et en bas
            t.GetComponent<VerticalLayoutGroup>().padding = new RectOffset((int)Px(2f), (int)Px(2f), (int)Px(4f), (int)Px(4f));
            if (croyance == "HUNTING") t.AddComponent<Image>().color = FondDuTamponDeChasse;
            Cadre(t.transform, Px(2f), teinte);
            TextMeshProUGUI mot = Ecrit(t.transform, "Mot", CroyanceMot(croyance), Px(8f), teinte, PapiersDePolice.Mono(true));
            mot.characterSpacing = 16f;
            mot.alignment = TextAlignmentOptions.Center;
            t.transform.localRotation = Quaternion.Euler(0f, 0f, InclinaisonDuTampon);
        }

        private static void Patrouilles(Transform fiche, int pleines)
        {
            GameObject g = Bloc("Patrouilles", fiche, true, Px(3f));
            var h = g.GetComponent<HorizontalLayoutGroup>();
            h.childForceExpandWidth = false;
            h.childAlignment = TextAnchor.MiddleLeft;
            Sprite disque = ProceduralUI.DisqueAFoyer((int)Px(6f), new Vector2(0.5f, 0.5f), new[] { (0f, Color.white), (1f, Color.white) }, 0f, Color.clear);
            for (int i = 0; i < 4; i++)
            {
                GameObject p = Objet("Pastille_" + i, g.transform);
                Image im = p.AddComponent<Image>();
                im.sprite = disque;
                im.color = i < pleines ? Encre : PastilleVide;
                im.raycastTarget = false;
                LayoutElement le = p.AddComponent<LayoutElement>();
                le.minWidth = le.preferredWidth = Px(6f);
                le.minHeight = le.preferredHeight = Px(6f);
            }
            TextMeshProUGUI mot = Ecrit(g.transform, "Legende", Libelle.Gabarit("police.bloc.patrouilles", "patrouilles"), Px(6f),
                                        EncreFaible, DesignTokens.Current.primaryFont);
            mot.characterSpacing = 10f;
            mot.fontStyle = FontStyles.UpperCase;
            mot.alignment = TextAlignmentOptions.Right;
            mot.enableWordWrapping = false;
            LayoutElement lm = mot.gameObject.AddComponent<LayoutElement>();
            lm.preferredWidth = 0f; lm.flexibleWidth = 1f;
        }

        /// <summary>`.note-p` : un filet pointillé, puis « vos n bâtiments sont ici ».</summary>
        private static void Note(Transform fiche, int combien)
        {
            Espace(fiche, Px(5f));
            GameObject filet = Objet("Filet", fiche);
            Image im = filet.AddComponent<Image>();
            im.sprite = ProceduralUI.TuileTirets((int)Px(3f), (int)Px(3f), (int)Px(1f), FiletDeLaNote, false);
            im.type = Image.Type.Tiled;
            im.raycastTarget = false;
            LayoutElement le = filet.AddComponent<LayoutElement>();
            le.minHeight = le.preferredHeight = Px(1f);
            Espace(fiche, Px(4f));
            Ecrit(fiche, "Note", Libelle.Gabarit("police.bloc.vos_n_batiments_sont_ici",
                "{n, plural, one {votre bâtiment est ici} other {vos # bâtiments sont ici}}", Params("n", combien)),
                Px(7.5f), EncreFaible, PapiersDePolice.Italique());
        }

        /// <summary>`.pied-cork` : combien vous chassent. « aucun ne dort » seulement quand TOUTES les fiches sont lues et éveillées.</summary>
        private void Pied(List<LecturesDuCommissariat> fiches)
        {
            CasDuPied cas = TableauDesCommissariats.Pied(fiches, out int n);
            if (cas == CasDuPied.Rien) return;
            // `.pied-cork b{font-style:normal}` : la fonte du pied est une italique, « aucun ne dort » passe par la serif DROITE, inscrite au
            // registre de TMP pour que la balise la trouve sans asset rangé dans `Resources`.
            TMP_FontAsset droite = DesignTokens.Current.hudSerifFont;
            MaterialReferenceManager.AddFontAsset(droite);
            string texte = cas == CasDuPied.AucunNeDort
                ? Libelle.Gabarit("police.bloc.n_d_entre_eux_vous_chassent",
                      "{n, plural, one {Un d’entre eux vous chasse} other {# d’entre eux vous chassent}} —", Params("n", n))
                  + " <font=\"" + droite.name + "\"><color=#ff8a70><b>" + Libelle.Gabarit("police.bloc.aucun_ne_dort", "aucun ne dort") + "</b></color></font>"
                : Libelle.Gabarit("police.bloc.n_vous_chassent",
                      "{n, plural, one {Un d’entre eux vous chasse.} other {# d’entre eux vous chassent.}}", Params("n", n));
            TextMeshProUGUI t = Ecrit(contenu, "Pied", texte, Px(10f), CremeDuPied, PapiersDePolice.Italique());
            t.margin = new Vector4(0f, Px(2f), 0f, 0f);   // `padding-top:2px`, en plus de l'écart de la pile
            t.alignment = TextAlignmentOptions.Center;
        }

        /// <summary>Rien n'a répondu : une fiche punaisée le dit (le texte clair posé sur le liège se lit mal).</summary>
        private void Panne()
        {
            GameObject fiche = Bloc("FichePanne", contenu, false, 0f);
            fiche.AddComponent<Image>().color = new Color32(0xe0, 0xd4, 0xb4, 255);
            fiche.GetComponent<VerticalLayoutGroup>().padding = new RectOffset((int)Px(12f), (int)Px(12f), (int)Px(20f), (int)Px(14f));
            PapiersDePolice.Epingler(fiche, 0.5f, Px);   // penchée du même côté que la première fiche
            TextMeshProUGUI t = Ecrit(fiche.transform, "Panne",
                Libelle.Gabarit("police.bloc.le_commissariat_n_a_pas_repondu", "Le commissariat n’a pas répondu."),
                Px(10.5f), Encre, DesignTokens.Current.hudSerifFont);
            t.alignment = TextAlignmentOptions.Center;
        }

        private static string CroyanceMot(string b) =>
            b == "HUNTING" ? MafiaCleanCity.I18n.Libelle.De("police", "bloc", "EN CHASSE") : b == "SUSPICIOUS" ? MafiaCleanCity.I18n.Libelle.De("police", "bloc", "SOUPÇON")
            : b == "WATCHFUL" ? MafiaCleanCity.I18n.Libelle.De("police", "bloc", "EN VEILLE") : b == "DORMANT" ? MafiaCleanCity.I18n.Libelle.De("police", "bloc", "EN SOMMEIL") : "—";

        // ═══ CONSTRUCTION ═══════════════════════════════════════════════════════════════════════════

        private void Construire()
        {
            RectTransform selfRt = GetComponent<RectTransform>();
            if (selfRt == null) selfRt = gameObject.AddComponent<RectTransform>();

            // LE DÉCOR DE SCÈNE (CLIENT-2, design `Tools/decor-de-scene-2026-10-07/DESIGN.md`) : ⑰ partage le cadre de ⑮ — la scène du
            // district à 0,45, le voile, le LIÈGE (`circle farthest-corner at 30% 20%`) — DÉCLARÉS au catalogue. Il remplace l'aplat
            // `surfaceBase` ; son `Decor/Capteur` garde le bloqueur de raycast que portait cet aplat.
            DecorPose decor = DecorDeScene.Poser(transform, DecorsDeScene.Precinct);
            PapiersDePolice.Bords(decor);

            VerticalLayoutGroup v = gameObject.AddComponent<VerticalLayoutGroup>();
            v.padding = new RectOffset(0, 0,
                                       0,   // le haut : sous la bande de scène (ReserverLaBande, juste dessous)
                                       (int)ShellChrome.BottomInsetPx);
            v.spacing = Px(2f);
            v.childControlWidth = true;
            v.childControlHeight = true;
            v.childForceExpandWidth = true;
            v.childForceExpandHeight = false;
            v.childAlignment = TextAnchor.UpperCenter;
            // §5.6 du design : la pile commence SOUS max(barre, bande de scène 10 %), comme le liège de la maquette.
            decorPose = decor;
            DecorDeScene.ReserverLaBande(v, decor, Px(DecorsDeScene.MargeDuTitreSousLeLisereCss));

            // le liseré haut du tableau est posé par `Bords`, au bord du liège
            GameObject tete = Bloc("Tete", transform, false, 0f);
            tete.GetComponent<VerticalLayoutGroup>().padding = new RectOffset((int)Px(10f), (int)Px(10f), 0, 0);
            sousTitre = PapiersDePolice.EnTeteDeLiege(tete.transform, "Entete", "", "", 140f, Px);   // « COMMISSARIAT » reste entier (~134 px CSS)
            titreDuLiege = sousTitre.transform.parent.Find("Titre").GetComponent<TextMeshProUGUI>();
            titreDuLiege.fontStyle |= FontStyles.UpperCase;

            // La grille et le pied DÉFILENT. Les marges sont DANS le contenu : le masque ne rogne ni l'ombre ni l'angle d'une fiche.
            GameObject defile = Objet("Defile", transform);
            RectTransform fenetre = (RectTransform)defile.transform;
            LayoutElement le = defile.AddComponent<LayoutElement>();
            le.preferredHeight = 0f; le.flexibleHeight = 1f;
            defile.AddComponent<RectMask2D>();
            GameObject page = Bloc("Contenu", defile.transform, false, Px(8f));
            contenu = (RectTransform)page.transform;
            contenu.anchorMin = new Vector2(0f, 1f); contenu.anchorMax = new Vector2(1f, 1f); contenu.pivot = new Vector2(0.5f, 1f);
            contenu.offsetMin = Vector2.zero; contenu.offsetMax = Vector2.zero;
            page.GetComponent<VerticalLayoutGroup>().padding = new RectOffset((int)Px(10f), (int)Px(10f), (int)Px(6f), (int)Px(10f));
            page.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            ListeDefilante.Equiper(fenetre, contenu, new Color32(0x5f, 0x46, 0x23, 255));
        }

        private static GameObject Objet(string nom, Transform parent)
        {
            GameObject go = new GameObject(nom, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return go;
        }

        private static GameObject Bloc(string nom, Transform parent, bool horizontal, float espace)
        {
            GameObject go = Objet(nom, parent);
            HorizontalOrVerticalLayoutGroup g = horizontal
                ? (HorizontalOrVerticalLayoutGroup)go.AddComponent<HorizontalLayoutGroup>()
                : go.AddComponent<VerticalLayoutGroup>();
            g.spacing = espace;
            g.childControlWidth = true;
            g.childControlHeight = true;
            g.childForceExpandWidth = true;
            g.childForceExpandHeight = false;
            return go;
        }

        private static void Espace(Transform parent, float hauteur)
        {
            LayoutElement le = Objet("Espace", parent).AddComponent<LayoutElement>();
            le.minHeight = le.preferredHeight = hauteur;
        }

        /// <summary>Une bordure CSS droite : quatre barres posées sur les bords, hors de la mise en page.</summary>
        private static void Cadre(Transform parent, float epaisseur, Color teinte)
        {
            for (int cote = 0; cote < 4; cote++)
            {
                GameObject b = Objet("Bord_" + cote, parent);
                b.AddComponent<LayoutElement>().ignoreLayout = true;
                Image im = b.AddComponent<Image>();
                im.color = teinte;
                im.raycastTarget = false;
                RectTransform r = (RectTransform)b.transform;
                bool horizontal = cote < 2;
                float bord = cote % 2;
                r.anchorMin = horizontal ? new Vector2(0f, bord) : new Vector2(bord, 0f);
                r.anchorMax = horizontal ? new Vector2(1f, bord) : new Vector2(bord, 1f);
                r.pivot = horizontal ? new Vector2(0.5f, bord) : new Vector2(bord, 0.5f);
                r.sizeDelta = horizontal ? new Vector2(0f, epaisseur) : new Vector2(epaisseur, 0f);
                r.anchoredPosition = Vector2.zero;
            }
        }

        private static TextMeshProUGUI Ecrit(Transform parent, string nom, string valeur, float taille, Color couleur, TMP_FontAsset police)
        {
            TextMeshProUGUI t = Objet(nom, parent).AddComponent<TextMeshProUGUI>();
            t.font = police;
            t.fontSize = taille;
            t.color = couleur;
            t.text = valeur;
            t.enableWordWrapping = true;
            t.raycastTarget = false;
            return t;
        }
    }

    /// <summary>Une lecture d'un palier : la valeur servie, ou le code de l'erreur (0 = réseau ; 200 = corps illisible).</summary>
    public readonly struct Releve
    {
        public readonly string Valeur;
        public readonly long? CodeDErreur;
        private Releve(string valeur, long? code) { Valeur = valeur; CodeDErreur = code; }
        public static Releve Lu(string valeur) => new Releve(valeur, null);
        public static Releve Rate(long code) => new Releve(null, code);
        /// <summary>404 = ligne absente = au repos : ce n'est pas une panne.</summary>
        public bool EnPanne => CodeDErreur.HasValue && CodeDErreur.Value != 404;
        public bool AuRepos => CodeDErreur == 404;
    }

    /// <summary>Les deux lectures d'un commissariat.</summary>
    public sealed class LecturesDuCommissariat
    {
        public Releve Croyance, Patrouille;
    }

    public enum CasDuPied { Rien, AucunNeDort, NVousChassent }

    /// <summary>⑰ — le tableau, depuis les données SERVIES. Pur, testé hors réseau.</summary>
    public static class TableauDesCommissariats
    {
        /// <summary>Les `precinct_id` distincts que `world/districts` sert, triés.</summary>
        public static List<int> Commissariats(List<DistrictDto> districts)
        {
            var ids = new SortedSet<int>();
            if (districts != null) foreach (DistrictDto d in districts) if (d != null && d.precinct_id > 0) ids.Add(d.precinct_id);
            return new List<int>(ids);
        }

        /// <summary>Les noms affichés des quartiers d'un commissariat, dans l'ordre des districts.</summary>
        public static List<string> Quartiers(List<DistrictDto> districts, int precinct)
        {
            var siens = new List<DistrictDto>();
            if (districts != null) foreach (DistrictDto d in districts) if (d != null && d.precinct_id == precinct) siens.Add(d);
            siens.Sort((a, b) => a.id.CompareTo(b.id));
            return siens.ConvertAll(CityMapEnums.DisplayName);
        }

        /// <summary>Commissariat → nombre de bâtiments du joueur. Un district non servi ne compte nulle part.</summary>
        public static Dictionary<int, int> BatimentsParCommissariat(BatimentPossedeDto[] possedes, List<DistrictDto> districts)
        {
            var parDistrict = new Dictionary<int, int>();
            if (districts != null) foreach (DistrictDto d in districts) if (d != null && d.precinct_id > 0) parDistrict[d.id] = d.precinct_id;
            var compte = new Dictionary<int, int>();
            if (possedes == null) return compte;
            foreach (BatimentPossedeDto b in possedes)
            {
                if (b == null || !parDistrict.TryGetValue(b.district_id, out int precinct)) continue;
                compte.TryGetValue(precinct, out int n);
                compte[precinct] = n + 1;
            }
            return compte;
        }

        /// <summary>La croyance à afficher ; null = « — » (panne, ou valeur hors du domaine servi).</summary>
        public static string Croyance(Releve r)
        {
            if (r.AuRepos) return "DORMANT";
            string v = r.Valeur;
            return v == "DORMANT" || v == "WATCHFUL" || v == "SUSPICIOUS" || v == "HUNTING" ? v : null;
        }

        /// <summary>La pression de patrouille à afficher ; null = aucune pastille pleine.</summary>
        public static string Patrouille(Releve r)
        {
            if (r.AuRepos) return "QUIET";
            string v = r.Valeur;
            return v == "QUIET" || v == "LOW" || v == "MEDIUM" || v == "HIGH" ? v : null;
        }

        public static int RangDePatrouille(string b) =>
            b == "HIGH" ? 4 : b == "MEDIUM" ? 3 : b == "LOW" ? 2 : b == "QUIET" ? 1 : 0;

        /// <summary>Aucun commissariat, ou les deux lectures de CHACUN en panne : l'écran n'a rien à montrer.</summary>
        public static bool RienNaRepondu(List<LecturesDuCommissariat> fiches)
        {
            foreach (LecturesDuCommissariat f in fiches) if (!f.Croyance.EnPanne || !f.Patrouille.EnPanne) return false;
            return true;
        }

        /// <summary>`n` = les commissariats en chasse.</summary>
        public static CasDuPied Pied(List<LecturesDuCommissariat> fiches, out int n)
        {
            n = 0;
            bool toutEveilleEtLu = true;
            foreach (LecturesDuCommissariat f in fiches)
            {
                string c = Croyance(f.Croyance);
                if (c == "HUNTING") n++;
                // null = panne ou hors domaine, d'un côté comme de l'autre
                if (c == null || c == "DORMANT" || Patrouille(f.Patrouille) == null) toutEveilleEtLu = false;
            }
            return n == 0 ? CasDuPied.Rien : toutEveilleEtLu ? CasDuPied.AucunNeDort : CasDuPied.NVousChassent;
        }
    }
}
