using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MafiaCleanCity.Shell;
using MafiaCleanCity.Theme;

namespace MafiaCleanCity.Operational
{
    /// <summary>screen_c6 « Horizon » — squelette généré par Tools/nouvel-ecran.py.
    ///
    /// Patron : `ReputationScreenController` (㊲, `pilote-B` — le seul écran construit ET jugé
    /// par juge-visuel ET juge-données). Ce squelette pose le contrat `IShellTenant`, un fond
    /// CanvasRenderer-safe et un résolveur exhaustif d'exemple ; il NE POSE PAS la géométrie de
    /// la maquette — ça, c'est `// MÉTIER ICI`, une fois la maquette lue.
    ///
    /// GÉOMÉTRIE — deux règles héritées, non négociables (mesurées ailleurs dans ce dépôt) :
    ///  · aucune valeur dérivée de `Screen.*` ni d'un `rect` lu au montage — passer par
    ///    `EchelleMaquette.Px(...)` avec la largeur DÉCLARÉE de LA maquette de cet écran
    ///    (`EchelleMaquette.LargeurEcransBrennar` = 300 par défaut pour les écrans de la famille
    ///    `ecrans-brennar.html` — // MÉTIER ICI : vérifier laquelle des 3 maquettes est la
    ///    source, ou ajouter une constante `Largeur<Nom>` si c'en est une quatrième).
    ///  · `Canvas.scaleFactor` lu la frame de la création rend 1,0 — plausible et faux. Toute
    ///    lecture de géométrie attend `yield return null` après la construction.</summary>
    public class HorizonScreenController : MonoBehaviour, IShellTenant
    {
        [Header("Backend")]
        private string baseUrlPose;   // posée par un appelant (tests, shell) ; sinon la source unique
        private string baseUrl { get => baseUrlPose ?? MafiaCleanCity.AdresseDuBack.Url; set => baseUrlPose = value; }
        // ---- points d'injection du shell (IShellTenant) -----------------------------------
        private Transform mountParent;
        public void SetMountParent(Transform parent) => mountParent = parent;

        private string token;
        public void SetToken(string t) => token = t;

        // ---- crochets de test ---------------------------------------------------------------
        public GetMetaHorizonFeedResponseDto DernierChargement { get; private set; }
        public string DerniereErreur { get; private set; }
        public long DernierCodeErreur { get; private set; }

        private RectTransform racinePleinEcran;
        private HorizonClient client;
        private bool initialise;

        private float Px(float css) =>
            EchelleMaquette.Px(css, racinePleinEcran, EchelleMaquette.LargeurEcransBrennar);
        private int PxTrait(float css) =>
            EchelleMaquette.PxTrait(css, racinePleinEcran, EchelleMaquette.LargeurEcransBrennar);

        // ⛔ `Start`, PAS `Awake` — et c'est le shell qui l'impose. `ConstruireLocataire` fait
        // `host.AddComponent<T>()`, ce qui déclenche `Awake` IMMÉDIATEMENT, puis appelle
        // `SetMountParent` à la ligne suivante. Un écran qui construit dans `Awake` se bâtit donc
        // AVANT de savoir où : il retombe sur sa racine de repli, ses ancres plein écran ne sont
        // jamais posées, et ses textes s'empilent au centre — ce qui RESSEMBLE à un défaut de mise
        // en page. Mesuré sur ㊲, puis reproduit par une autre session sur son propre écran.
        // ⚠️ Le squelette généré met `Awake` : signalé à qui tient le scaffold.
        // ⛔ ÉTAT VIDE FAUX (passe UX 2026-09-26, table 63) : AUCUN appel au montage — le shell pose le jeton et rien ne chargeait,
        // l'écran restait sur son état initial pour tout joueur. Le montage LANCE désormais `Charger()` (mots de l'état vide déjà
        // servis : horizon.bloc.rien_ne_s_ouvre_pour_l_instant / l_horizon_se_remplit_en_jouant). Sauf si un test a imposé un
        // corps (`RendrePourTest`) ; et un `Charger()` explicite pendant ce chargement l'ATTEND au lieu d'en lancer un second.
        private void Start()
        {
            EnsureInitialized();
            if (!corpsImposeParUnTest && !string.IsNullOrEmpty(token)) StartCoroutine(Charger());
        }

        private bool corpsImposeParUnTest;
        private bool chargementEnCours;
        /// <summary>Nombre de chargements RÉELLEMENT lancés (test hook : un seul au montage, même si un test rappelle `Charger`).</summary>
        public int ChargementsLances { get; private set; }

        private void EnsureInitialized()
        {
            if (initialise) return;
            initialise = true;
            client = new HorizonClient { BaseUrl = baseUrl };
            BuildLayout();
        }

        // ═══ Chargement ══════════════════════════════════════════════════════════════════════

        /// <summary>Charge la surface. // MÉTIER ICI si `GetMetaHorizonFeed` a des paramètres
        /// de chemin (id, etc.) — ajouter les arguments correspondants ici et les faire
        /// remonter depuis l'appelant (le shell, ou un `RendrePourTest`).</summary>
        public IEnumerator Charger()
        {
            if (chargementEnCours) { while (chargementEnCours && this != null) yield return null; yield break; }
            chargementEnCours = true;
            ChargementsLances++;
            yield return ChargerCorps();
            chargementEnCours = false;
        }

        private IEnumerator ChargerCorps()
        {
            EnsureInitialized();
            DerniereErreur = null;
            DernierCodeErreur = 0;

            yield return client.GetMetaHorizonFeed(token,
                dto => DernierChargement = dto,
                (code, msg) => { DernierCodeErreur = code; DerniereErreur = msg; });

            // La frame de création rend des rects non résolus : on attend le layout AVANT de
            // rendre quoi que ce soit qui lise une géométrie.
            yield return null;

            if (DernierChargement == null) { RendreEtatIndisponible(); yield break; }
            AppliquerEtat(DernierChargement);
        }

        /// <summary>Rend un corps FABRIQUÉ, sans réseau — réservé aux tests (patron ㊲,
        /// `RendrePourTest`). Ne prouve jamais que le back émet ce corps, seulement ce que
        /// l'écran EN FAIT.</summary>
        public void RendrePourTest(GetMetaHorizonFeedResponseDto dto)
        {
            corpsImposeParUnTest = true;
            EnsureInitialized();
            AppliquerEtat(dto);
        }

        /// <summary>// MÉTIER ICI — TOUT le rendu métier de cet écran part d'ici. Vide à
        /// dessein : remplir depuis la maquette RATIFIÉE et le corps RÉEL mesuré, jamais depuis
        /// une supposition sur ce que l'interface TypeScript back "devrait" rendre.</summary>
        private void AppliquerEtat(GetMetaHorizonFeedResponseDto dto)
        {
            HorizonCardDto[] cartes = dto != null && dto.cards != null
                ? dto.cards : new HorizonCardDto[0];
            Cartes = cartes;

            int aPortee = 0, reculees = 0, prises = 0;
            foreach (HorizonCardDto c in cartes)
            {
                if (c == null) continue;
                if (c.view_status == "adopted") { prises++; continue; }
                if (c.predicate_regressed) reculees++;
                else if (c.affordable) aPortee++;
            }

            // ⛔⛔ LE SOUS-TITRE VENAIT DU CADRE DE DIAGNOSTIC — ㊱ B1 du r1, et la mesure est
            //    indépendante du juge : « CE QUE LE SERVEUR NE DIT PAS » rend **0 occurrence** dans
            //    `ecrans-brennar-6.html`, la maquette ratifiée. Le texte affiché au joueur
            //    n'existait NULLE PART dans le canon.
            //    ⇒ Le commentaire d'à côté disait « c'est la maquette qui l'exige » : **la chaîne
            //      qu'il prétendait exigée n'y est pas.** *Une justification écrite n'est pas une
            //      mesure, et celle-ci pointait vers un cadre d'ATELIER* — le #116, étiqueté
            //      « Sans les textes — l'écran tel qu'il s'affiche AUJOURD'HUI », c'est-à-dire de
            //      la copie de diagnostic écrite POUR NOUS. Le cadre qui porte le contenu est le
            //      #117, et ses deux textes rendent 1 occurrence chacun dans le générateur ET dans
            //      le HTML.
            //    ⇒ Et ça violait le ruling user sur le vide — « ça plafonne et ça BLOQUE, rien
            //      n'est perdu » : quatre fois « serveur », plus « panne » et « capacité ».
            //      *L'écran ne plafonnait pas, il s'excusait.*
            // « Rien à PRENDRE » (sous-titre, panneau) n'est pas « rien à DESSINER » (`RendreCartes`) : des cartes prises seules se dessinent.
            HorizonCardDto cible = CarteDuPied(cartes);
            // Dénominateur : `feed_slots` servi ; absent (0) ⇒ pas de barre ; liste vide ⇒ /0 (cadre 117).
            int emplacements = dto != null ? dto.feed_slots : 0;
            int total;
            if (emplacements <= 0) total = -1;
            else if (cartes.Length == 0) total = 0;
            else total = emplacements;

            sousTitre.text = cible == null ? Lib("rien à l'horizon") : Lib("ce qui s’ouvre, et à quel prix");
            MajCompteur(0, aPortee, total, Lib("À PORTÉE"));
            // « Déjà prises » : les `adopted` du flux. Zéro prise SANS `feed_slots` ⇒ « — » : un back sans cette clé peut ne pas servir les prises, « 00 » serait un faux.
            MajCompteur(1, prises == 0 && emplacements <= 0 ? -1 : prises, -1, Lib("DÉJÀ PRISES"));
            MajCompteur(2, reculees, -1, Lib("ONT RECULÉ"));

            RendreCartes(cartes);
            RendrePied(cartes);
            // ⛔ LE PANNEAU (lot HORIZON, contrat §2, 21/12) : plus aucun littéral nu dans le panneau des cartes ni dans l'état vide (le chemin d'erreur `RendreEtatIndisponible` garde les siens, TD-1411) — chaque phrase passe par sa clé FIXÉE
            //    (`horizon.bloc.*`, `horizon.geste.*`), repli FR = la valeur du contrat, comptée par `Libelle.Gabarit`.
            //    Une carte à prendre : le titre dit ce que le bloc est, les phrases disent ce que chaque geste ENGAGE (coût de « La prendre »,
            //    retour de « Plus tard »). Rien à prendre : l'explication de l'état vide, aucune phrase de geste.
            if (cible == null)
            {
                string surTitre = "";
                string phrase = PhraseDeLEtatVide();
                if (cartes.Length == 0) surTitre = Lib("pourquoi c'est vide");
                else if (miseDeCote) phrase = PhraseDeRetour();   // des prises dessinées ⇒ pas de `MessageVide` : le panneau dit que la carte reportée revient
                MajPanneau(surTitre, Lib("Les cartes viennent du monde, pas du menu"), phrase);
            }
            else
            {
                // `.pann i` (#115) : le surtitre NOMME la carte que le panneau explique ; nom non servi ⇒ fente masquée.
                MajPanneau(NomServi(cible) ?? "", PhraseDuBlocDesCartes(), PhrasesDesGestes(cible));
            }
        }

        // Les quatre phrases d'écran du contrat HORIZON §2 — clés FIXÉES, EN + FR, apostrophe U+2019.
        // ⚠️ Les clés sont écrites EN LITTÉRAL à chaque appel : la garde de population (`Tools/garde-population-cles.py`) ne voit pas un 1er argument NON littéral (voir son en-tête).

        private static string PhraseDuBlocDesCartes() =>
            MafiaCleanCity.I18n.Libelle.Gabarit("horizon.bloc.ce_qui_s_ouvre_et_pourquoi", "Ce qui s’ouvre, et pourquoi");

        /// <summary>D1 (juge données 21/12) : l'état vide dit POURQUOI il est vide, par sa clé.</summary>
        private static string PhraseDeLEtatVide() =>
            MafiaCleanCity.I18n.Libelle.Gabarit("horizon.bloc.une_possibilite_apparait_quand_ce_que_vous_faites_remplit_ses_conditions",
                "Une possibilité apparaît quand ce que vous faites remplit ses conditions. Rien ici ne s’achète directement.");

        private static string PhraseDeRetour() =>
            MafiaCleanCity.I18n.Libelle.Gabarit("horizon.geste.mise_de_cote_elle_revient_demain", "Mise de côté, elle revient demain.");

        /// <summary>Ce que les deux gestes du pied engagent. Pas de carte à prendre ⇒ "" ; carte déjà reportée ⇒ « Plus tard » n'est plus
        /// offert, sa phrase non plus.</summary>
        private static string PhrasesDesGestes(HorizonCardDto cible)
        {
            if (cible == null) return "";
            string prendre = MafiaCleanCity.I18n.Libelle.Gabarit("horizon.geste.prendre_une_carte_engage_votre_decision_de_structure_du_jour",
                "Prendre une carte engage votre décision de structure du jour.");
            if (cible.view_status == "deferred") return prendre;
            return prendre + "\n" + PhraseDeRetour();
        }

        /// <summary>Un texte SERVI pour une clé SERVIE (`….key`) : la valeur du catalogue, ou `null`. Jamais la clé nue (`Traduire` rend la
        /// clé quand elle manque — ici c'est un manque, pas un texte). Les trois appelants passent leur référence en ligne : la garde de
        /// classe `I18nHorsLibelle` exige une référence servie, jamais une variable locale.</summary>
        private static string NomServi(HorizonCardDto c) =>
            c != null && MafiaCleanCity.I18n.I18nCatalog.Connait(c.name_i18n_key)
                ? NonVide(MafiaCleanCity.I18n.I18nCatalog.Traduire(c.name_i18n_key), c.name_i18n_key) : null;

        private static string DescServie(HorizonCardDto c) =>
            c != null && MafiaCleanCity.I18n.I18nCatalog.Connait(c.desc_i18n_key)
                ? NonVide(MafiaCleanCity.I18n.I18nCatalog.Traduire(c.desc_i18n_key), c.desc_i18n_key) : null;

        private static string PredicatServi(HorizonPredicateDto pr) =>
            pr != null && MafiaCleanCity.I18n.I18nCatalog.Connait(pr.desc_i18n_key)
                ? NonVide(MafiaCleanCity.I18n.I18nCatalog.Traduire(pr.desc_i18n_key), pr.desc_i18n_key) : null;

        /// <summary>Un texte vide, ou égal à SA CLÉ (`Traduire` rend la clé quand la valeur du catalogue est null), n'est pas un texte servi.</summary>
        private static string NonVide(string t, string cle) => string.IsNullOrWhiteSpace(t) || t == cle ? null : t;

        /// <summary>Les cartes du flux. Chacune porte son titre (une CLÉ), son statut, son prix servi « N jetons » (planche de référence, f2 22/12),
        /// ses conditions — et, si elle a reculé, son cadre rouge et sa phrase.
        ///
        /// ⚠️ Les conditions sont des PHRASES, jamais des jauges : le service back interdit
        /// explicitement de projeter un seuil ou une valeur atteinte. Dessiner « 7 sur 10 »
        /// inventerait la seule chose que le serveur refuse de dire.</summary>
        private void RendreCartes(HorizonCardDto[] cartes)
        {
            for (int i = listeRoot.childCount - 1; i >= 0; i--)
                UnityEngine.Object.Destroy(listeRoot.GetChild(i).gameObject);

            // ⛔⛔ LE MESSAGE DE L'ÉTAT VIDE — ㊱ B3/B4. Sans lui, la liste vide laissait
            //    **753 px (209 CSS) strictement sans encre**, soit 66 % de la boîte et 37 % du rect
            //    libre, pendant qu'un bloc coiffé d'un en-tête sans aucune source dans l'atelier
            //    occupait la place du message (cet en-tête est depuis retiré).
            //    ⇒ *Deux écrans voisins ont fourni le vocabulaire ; personne n'a vérifié qu'il
            //      appartenait à celui-ci.* Les deux phrases ci-dessous sont, elles, dans le cadre
            //      #117 : 1 occurrence chacune dans le générateur ET dans le HTML ratifié.
            // Vide : le message est CENTRÉ dans la boîte (`.rien`) ; avec des cartes, la pile part du haut.
            listeRoot.GetComponent<VerticalLayoutGroup>().childAlignment = cartes.Length == 0 ? TextAnchor.MiddleCenter : TextAnchor.UpperCenter;
            if (cartes.Length == 0)
            {
                GameObject vide = NouveauUI("MessageVide", listeRoot);
                VerticalLayoutGroup pv = vide.AddComponent<VerticalLayoutGroup>();
                pv.childAlignment = TextAnchor.MiddleCenter;
                pv.spacing = Px(4f);
                pv.childControlWidth = true; pv.childControlHeight = true;
                pv.childForceExpandWidth = true; pv.childForceExpandHeight = false;
                // `.rien` : italique sérif 8 px, #7a838d, centré dans la boîte.
                // Après « Plus tard », la carte sort du flux jusqu'au lendemain : l'écran vide le DIT, au lieu de « se remplit en jouant » (juge données 22/12, D3).
                string suite = miseDeCote ? PhraseDeRetour() : Lib("L'horizon se remplit en jouant.");
                foreach ((string nom, string phrase) in new[] { ("Ligne1", Lib("Rien ne s'ouvre pour l'instant.")), ("Ligne2", suite) })
                {
                    TextMeshProUGUI ligne = NouveauTexte(vide.transform, nom, phrase, 8f, EncreEteinte);
                    ligne.font = DesignTokens.Current.hudSerifFont;
                    ligne.fontStyle = TMPro.FontStyles.Italic;
                    ligne.alignment = TMPro.TextAlignmentOptions.Center;
                }
                return;
            }

            foreach (HorizonCardDto c in cartes)
            {
                if (c == null) continue;
                GameObject carte = NouveauUI("Carte_" + c.card_id, listeRoot);
                if (carte.GetComponent<CanvasRenderer>() == null) carte.AddComponent<CanvasRenderer>();
                Image fond = carte.AddComponent<Image>();
                // `.ct` / `.ct.recule` : fond ET bord posés ensemble (`Filets.Etat`) — le bord mesuré, `#2a3648` ou accentDanger.
                Filets.Etat((RectTransform)carte.transform, fond,
                            c.predicate_regressed ? DecorsDeScene.Etats.Horizon.Recule : DecorsDeScene.Etats.Horizon.Carte);

                VerticalLayoutGroup v = carte.AddComponent<VerticalLayoutGroup>();
                v.padding = new RectOffset(PxI(9f), PxI(9f), PxI(6f), PxI(7f));   // `.ct`
                v.spacing = Px(3f);
                v.childControlWidth = true; v.childControlHeight = true;
                v.childForceExpandWidth = true; v.childForceExpandHeight = false;

                // LOT HORIZON (21/12) : le titre, la description et les conditions viennent de leur clé SERVIE. Clé non servie ⇒ jamais la
                // clé nue : le titre se replie sur un mot déjà servi (« L'horizon »), la description et la condition sont ABSENTES, et la ligne
                // « Cle » (`capability_key`) n'existe plus.
                TextMeshProUGUI titre = NouveauTexte(carte.transform, "Titre", NomServi(c) ?? Lib("L'horizon"), 9.4f, TexteFort);   // `.tt6 b`
                titre.fontStyle = TMPro.FontStyles.Bold;
                titre.font = DesignTokens.Current.hudSerifFont;
                // Une carte PRISE garde son titre crème : éteint par `affordable` PUIS atténué, le nom de ce que le joueur possède serait illisible.
                if (!c.affordable && c.view_status != "adopted") titre.color = EncreEteinte;   // `.ct.non .tt6 b`
                if (c.view_status == "adopted") carte.AddComponent<CanvasGroup>().alpha = AlphaCartePrise;   // `.ct.hs`
                float bas = PoserLEtiquette(carte.transform, titre, c.view_status);
                if (c.adoption_cost > 0) PoserLePrix(carte.transform, titre, c.adoption_cost, c.affordable, bas);

                string desc = DescServie(c);
                if (desc != null) NouveauTexte(carte.transform, "Desc", desc, 6.3f, TexteFaible);   // `.cnd6 span`

                foreach (HorizonPredicateDto pr in c.visible_predicates ?? new HorizonPredicateDto[0])
                {
                    string phrase = PredicatServi(pr);
                    if (phrase == null) continue;
                    // `visible_predicates` = conditions TENUES (juge données 22/12, D2) : jamais de « × » ni de teinte d'échec sur elles, même sur une carte qui a
                    // reculé — le recul se dit par le bord et la phrase ci-dessous. Les manquantes (`missing_predicates`) ne sont pas dessinées (TD-1460).
                    // `.cnd6 span` : puce grasse à 2 px, texte à 9 px (les lignes repliées s'alignent sur le texte).
                    TextMeshProUGUI cond = NouveauTexte(carte.transform, "Pred",
                        $"<color=#{ColorUtility.ToHtmlStringRGB(DesignTokens.Current.hudMoneyUnderlineGold)}><b>·</b></color><indent={Px(7f).ToString("0.##", System.Globalization.CultureInfo.InvariantCulture)}px>{phrase}", 6.3f, TexteFaible);
                    cond.margin = new Vector4(Px(2f), 0f, 0f, 0f);
                }

                if (c.predicate_regressed)
                {
                    TextMeshProUGUI perte = NouveauTexte(carte.transform, "Perte",
                        Lib("C'était à portée. Ça s'est éloigné."), 6.2f, AccentRecule);   // `.recul`
                    perte.fontStyle = TMPro.FontStyles.Bold;
                }
            }
        }

        /// <summary>Atténuation d'une carte `adopted` (`.ct.hs{opacity:.46}`). PAS 0,46 : Unity compose en linéaire, la maquette en sRGB
        /// (précédent `ForensicScreenController` : .45 ⇒ 0,2). Calculé, NON rendu.</summary>
        public const float AlphaCartePrise = 0.2f;

        /// <summary>`.etiq` : l'état de la carte, en haut à droite (`neuf` / `vu` / `mis de côté` / `pris`, couleurs de la maquette). Le titre lui laisse sa colonne.
        /// Un état inconnu ne montre rien : jamais la valeur de domaine à l'écran.</summary>
        private float PoserLEtiquette(Transform carte, TextMeshProUGUI titre, string etat)
        {
            string mot; Color encre;
            switch (etat)
            {
                case "unseen":   mot = Lib("neuf");        encre = DesignTokens.Current.hudMoneyGold; break;
                case "seen":     mot = Lib("vu");          encre = DesignTokens.Current.onSurfaceSecondary; break;
                case "deferred": mot = Lib("mis de côté"); encre = TexteFaible;  break;
                case "adopted":  mot = Lib("pris");        encre = DesignTokens.Current.accentCalm; break;
                default: return PxI(6f);
            }
            TextMeshProUGUI t = NouveauTexte(carte, "Etiquette", mot.ToUpperInvariant(), 5.6f, encre);
            t.fontStyle = TMPro.FontStyles.Bold;
            t.characterSpacing = 13f;
            t.alignment = TextAlignmentOptions.TopRight;
            t.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            Vector2 taille = t.GetPreferredValues(t.text);
            var rt = t.rectTransform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(1f, 1f);
            rt.sizeDelta = new Vector2(Mathf.Ceil(taille.x) + 1f, Mathf.Ceil(taille.y) + 1f);
            rt.anchoredPosition = new Vector2(-PxI(9f), -PxI(6f));
            titre.margin = new Vector4(0f, 0f, rt.sizeDelta.x + Px(7f), 0f);
            return PxI(6f) + rt.sizeDelta.y + Px(3f);
        }

        /// <summary>`.cout` : le prix servi (`adoption_cost`), sous l'étiquette, « 3 jetons » (chiffre or, mot gris ; carte non abordable : éteint).
        /// La rangée du titre prend la hauteur de cette colonne (`.tt6` est un flex) : la description ne passe pas dessous.</summary>
        private void PoserLePrix(Transform carte, TextMeshProUGUI titre, int cout, bool abordable, float haut)
        {
            string unite;
            if (cout == 1) unite = Lib("jeton");
            else unite = Lib("jetons");
            string mot = $"{cout}<space=0.2em><size=65%><color=#{ColorUtility.ToHtmlStringRGB(DesignTokens.Current.onSurfaceSecondary)}><cspace=0.14em>{unite}</cspace></color></size>";
            TextMeshProUGUI t = NouveauTexte(carte, "Prix", mot, 8.6f, abordable ? DesignTokens.Current.hudMoneyGold : (Color)EncreEteinte);
            t.fontStyle = TMPro.FontStyles.Bold;
            t.alignment = TextAlignmentOptions.TopRight;
            t.enableWordWrapping = false;
            t.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            Vector2 taille = t.GetPreferredValues(t.text);
            var rt = t.rectTransform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(1f, 1f);
            rt.sizeDelta = new Vector2(Mathf.Ceil(taille.x) + 1f, Mathf.Ceil(taille.y) + 1f);
            rt.anchoredPosition = new Vector2(-PxI(9f), -haut);
            titre.margin = new Vector4(0f, 0f, Mathf.Max(titre.margin.z, rt.sizeDelta.x + Px(7f)), 0f);
            titre.gameObject.AddComponent<LayoutElement>().minHeight = haut + rt.sizeDelta.y - PxI(6f);
        }

        /// <summary>Les cartes du dernier chargement — crochet de test.</summary>
        public HorizonCardDto[] Cartes { get; private set; } = new HorizonCardDto[0];

        /// <summary>Repli NOMMÉ sur échec réseau — jamais une exception, jamais un écran noir
        /// (patron ㊲ : `Render(null)` a fait planter un autre écran de ce dépôt à la première
        /// ligne qui lisait le payload).</summary>
        private void RendreEtatIndisponible()
        {
            // ⛔ VIDER D'ABORD. Laisser les cartes du chargement précédent afficherait un
            // horizon périmé sous un message d'erreur — le joueur lirait des capacités qui ne
            // sont peut-être plus là. ㊲ a payé exactement ce défaut sur sa liste de règles.
            RendreCartes(new HorizonCardDto[0]);
            RendrePied(new HorizonCardDto[0]);
            Cartes = new HorizonCardDto[0];
            // ⚠️ Le chemin d'ERREUR n'a pas de cadre ratifié — la maquette n'en dessine pas. On
            //    dit donc l'ÉTAT, pas le diagnostic : « CE QUE LE SERVEUR NE DIT PAS » était de la
            //    copie d'équipe ici aussi, et elle n'est nulle part dans le canon.
            sousTitre.text = Lib("indisponible");
            MajCompteur(0, -1, -1, "À PORTÉE");
            MajCompteur(1, -1, -1, "DÉJÀ PRISES");
            MajCompteur(2, -1, -1, "ONT RECULÉ");
            // ⛔ La fente `i` est un LIBELLÉ DE SECTION — 19 des 20 `MajPanneau` du client en
            //    portent un, en capitales. Y remettre l'énoncé (« L'HORIZON N'A PAS RÉPONDU »)
            //    le répéterait mot pour mot dans la fente suivante : c'est ce que le lot de
            //    vocabulaire avait laissé, et aucune des trois gardes de ce lot ne pouvait le
            //    voir — elles vérifiaient chaque champ, jamais si deux fentes VOISINES disent
            //    la même chose. Le libellé retenu existe déjà ailleurs dans ce client (REUSE),
            //    et il ne double ni le sous-titre ni l'énoncé.
            MajPanneau("POURQUOI C'EST VIDE",
                
                "L'horizon n'a pas répondu",
                "on préfère ne rien montrer qu'un horizon périmé — ce qui était à "
                + "portée il y a une minute ne l'est peut-être plus.");
        }

        // ═══ Le pied et les deux gestes — « La prendre » / « Plus tard » (㊱, `.hrz6 .pied`) ═══════════════════════════════════

        /// <summary>La phrase du DERNIER refus d'un geste (servie par `HorizonClient.DernierePhraseDeRefus`, sinon le repli d'écran) — crochet de test.
        /// ⛔ C'est elle qui se montre au joueur, jamais `DerniereErreur` (chaîne technique) : patron `LoiScreenController`.</summary>
        public string PhraseDuRefus { get; private set; }

        private Transform corpsRoot;
        private GameObject piedRoot;
        private TextMeshProUGUI messageDuPied;

        /// <summary>Une carte `adopted` ou `dismissed` n'offre plus de geste.</summary>
        private static bool EstTerminale(HorizonCardDto c) => c.view_status == "adopted" || c.view_status == "dismissed";

        /// <summary>La carte que le pied sert : la première non terminale du flux (le catalogue n'en surface qu'une à la fois, TD-408). PÉREMPTION : dès que le flux peut servir plusieurs cartes à la fois, viser la première ABORDABLE, pas la première non terminale (TD-1394).</summary>
        private static HorizonCardDto CarteDuPied(HorizonCardDto[] cartes)
        {
            foreach (HorizonCardDto c in cartes)
                if (c != null && !EstTerminale(c)) return c;
            return null;
        }

        /// <summary>Le pied : ENFANT DE `Corps` (jamais frère), sous la liste et APRÈS le panneau (dernier enfant, maquette `.hrz6`), hors des cartes — deux boutons, « La prendre »
        /// (primaire, `.cta6`) et « Plus tard » (secondaire, en texte, dessous). Construit SEULEMENT si une carte non terminale est rendue : 0 carte ⇒ 0 bouton.
        /// ⛔ Éteint par `PiedDEcran` (fond, cerne, libellé) ET par `interactable` : `Transition.None` du guichet fait qu'`interactable` seul n'éteint RIEN à l'écran.
        /// ⛔ Aucun `Filets.Poser` ici (recette `Cta6Eteint` absente : TD-1339) ; aucun objet du pied ne se nomme `Carte_*` (le compte des cartes filtre sur ce préfixe).</summary>
        private void RendrePied(HorizonCardDto[] cartes)
        {
            if (piedRoot != null) { piedRoot.SetActive(false); UnityEngine.Object.Destroy(piedRoot); piedRoot = null; }
            messageDuPied = null;
            HorizonCardDto cible = CarteDuPied(cartes);
            AjusterLaListe(cible != null);
            if (cible == null) return;

            GameObject pied = NouveauUI("Pied", corpsRoot);
            piedRoot = pied;
            pied.transform.SetAsLastSibling();   // maquette `.hrz6` : le pied est TOUJOURS le dernier enfant (après le panneau), comme ㊳
            VerticalLayoutGroup v = pied.AddComponent<VerticalLayoutGroup>();
            v.spacing = Px(4f);
            v.childControlWidth = true; v.childControlHeight = true;
            v.childForceExpandWidth = true; v.childForceExpandHeight = false;
            pied.AddComponent<LayoutElement>().flexibleHeight = 0f;

            string id = cible.card_id;
            bool affordable = cible.affordable;
            Button prendre = NouveauBoutonDuPied(pied.transform, "Prendre", Lib("La prendre"), 8.5f, Color.white, Color.white,
                                                 () => Prendre(id), out TextMeshProUGUI libellePrendre, 8f);
            libellePrendre.fontStyle |= TMPro.FontStyles.UpperCase;   // `.cta6` text-transform (le texte, lui, ne change pas)
            prendre.interactable = affordable;
            PiedDEcran.StylerLeBouton(prendre.gameObject, libellePrendre, PiedDEcran.Forme.Cta6, affordable ? PiedDEcran.Etat.Allume : PiedDEcran.Etat.Eteint);

            // ⛔ « Plus tard » sur une carte DÉJÀ reportée (`deferred`, non terminale côté back) serait un geste sans effet : le flux recharge, la même carte revient, et le 2ᵉ appui est
            // refusé (409 RESOURCE_STATE_CONFLICT, clé générique). Juge données 21/12 (D3 = TD-1396) : une carte reportée n'offre plus que « La prendre » — le report SE VOIT.
            if (cible.view_status != "deferred")
            {
                Color invisible = Color.white; invisible.a = 0f;
                NouveauBoutonDuPied(pied.transform, "PlusTard", Lib("Plus tard"), 8f, TexteFaible, invisible,
                                    () => PlusTard(id), out TextMeshProUGUI _);
            }

            messageDuPied = NouveauTexte(pied.transform, "Message", "", 8f, AccentRecule);
            messageDuPied.alignment = TextAlignmentOptions.Center;
            messageDuPied.gameObject.SetActive(false);
        }

        /// <summary>Le pied prend sa place SUR LA LISTE, le seul bloc élastique de `Corps` (enseigne, compteurs et panneau ont une hauteur fixe). Sans ça, à 1080×1920 la somme des
        /// minima dépassait `Corps` : le pied, seul à pouvoir céder, était écrasé à ses minima (« La prendre » à 50 px au lieu de 86, ses deux gestes sous le bas de `Corps`, « Plus
        /// tard » à 1 px de la pastille d'onglet). Pied présent ⇒ plancher de la liste abaissé (`CssListeMinAvecPied`) ; sans pied, l'écran est INCHANGÉ (`CssListeMin`).</summary>
        private void AjusterLaListe(bool avecPied)
        {
            if (listeLayout != null) listeLayout.minHeight = Px(avecPied ? CssListeMinAvecPied : CssListeMin);
        }

        /// <summary>LE SEUL point de naissance d'un bouton du pied : les deux gestes ne diffèrent que par leur libellé, leur encre et leur action.
        /// Le `targetGraphic` est la zone du bouton (dans son sous-arbre) ; le libellé est un enfant.</summary>
        private Button NouveauBoutonDuPied(Transform parent, string nom, string libelle, float corpsCss, Color encre, Color fond,
                                           UnityEngine.Events.UnityAction geste, out TextMeshProUGUI texte, float margeHautBasCss = 7f)
        {
            GameObject go = NouveauUI(nom, parent);
            Image zone = AjouterImage(go);
            zone.color = fond;
            zone.raycastTarget = true;
            Button b = Retour.NouveauBouton(go, zone);
            b.targetGraphic = zone;
            b.onClick.AddListener(geste);
            HorizontalLayoutGroup h = go.AddComponent<HorizontalLayoutGroup>();
            h.padding = new RectOffset(PxI(8f), PxI(8f), PxI(margeHautBasCss), PxI(margeHautBasCss));   // `.cta6{padding:8px}`
            h.childAlignment = TextAnchor.MiddleCenter;
            h.childControlWidth = true; h.childControlHeight = true;
            h.childForceExpandWidth = false; h.childForceExpandHeight = false;
            LayoutElement le = go.AddComponent<LayoutElement>();
            le.flexibleHeight = 0f;
            texte = NouveauTexte(go.transform, "Libelle", libelle, corpsCss, encre);
            texte.fontStyle = TMPro.FontStyles.Bold;
            texte.characterSpacing = 11f;   // `.cta6` letter-spacing .11em
            texte.alignment = TextAlignmentOptions.Center;
            texte.enableWordWrapping = false;
            // Un geste ne s'ÉCRASE pas : son minimum est sa hauteur naturelle (le texte d'une ligne + les deux marges). Un TMP a un minimum de 0 : sans ça, `Corps` comprime le
            // pied jusqu'à ses marges seules quand la place manque.
            le.minHeight = texte.GetPreferredValues(libelle).y + 2f * PxI(margeHautBasCss);
            return b;
        }

        /// <summary>La phrase du refus, dans le pied (vide si pas de refus, ou pas de pied).</summary>
        private void RendreMessageErreur()
        {
            if (messageDuPied == null) return;
            messageDuPied.text = PhraseDuRefus ?? "";
            messageDuPied.gameObject.SetActive(!string.IsNullOrEmpty(PhraseDuRefus));
        }

        public void Prendre(string cardId) => StartCoroutine(PrendreCoroutine(cardId));
        /// <summary>Crochet de test : awaitable, contrairement à `Prendre()`. Il ATTEND — jamais le déclencheur du câblage (c'est le bouton).</summary>
        public IEnumerator PrendreEtRecharger(string cardId) => PrendreCoroutine(cardId);

        public void PlusTard(string cardId) => StartCoroutine(PlusTardCoroutine(cardId));
        /// <summary>Crochet de test : awaitable, contrairement à `PlusTard()`.</summary>
        public IEnumerator PlusTardEtRecharger(string cardId) => PlusTardCoroutine(cardId);

        // ⛔ L'écran RECHARGE après un geste réussi (`yield return Charger()`, JAMAIS `StartCoroutine(Charger())` : deux chargements concurrents
        // sont interdits, HorizonAuMontage) — il ne patche pas son état local depuis la réponse (DTO vides à dessein).
        // ⛔ LE REPLI N'EST PAS OPTIONNEL : `DernierePhraseDeRefus` est null sur une clé d'erreur GÉNÉRIQUE (4 des 6 codes d'adopt, 2 sur 2 pour defer) —
        // sans lui le geste refusé serait muet.
        private IEnumerator PrendreCoroutine(string cardId)
        {
            EnsureInitialized();
            DerniereErreur = null; PhraseDuRefus = null; DernierCodeErreur = 0;
            bool echec = false;
            yield return client.PostMetaHorizonAdopt(token, new PostMetaHorizonAdoptBody { card_id = cardId }, _ => { },
                (code, msg) => { echec = true; DernierCodeErreur = code; DerniereErreur = msg; });
            if (this == null) yield break;
            if (echec)
            {
                PhraseDuRefus = client.DernierePhraseDeRefus
                    ?? MafiaCleanCity.I18n.Libelle.Gabarit("horizon.refus.la_carte_n_a_pas_ete_prise_reessayez", "La carte n’a pas été prise. Réessayez.");
                RendreMessageErreur();
                yield break;
            }
            yield return Charger();
        }

        private IEnumerator PlusTardCoroutine(string cardId)
        {
            EnsureInitialized();
            DerniereErreur = null; PhraseDuRefus = null; DernierCodeErreur = 0;
            bool echec = false;
            yield return client.PostMetaHorizonFeedDefer(token, cardId, new PostMetaHorizonFeedDeferBody(), _ => { },
                (code, msg) => { echec = true; DernierCodeErreur = code; DerniereErreur = msg; });
            if (this == null) yield break;
            if (echec)
            {
                PhraseDuRefus = client.DernierePhraseDeRefus
                    ?? MafiaCleanCity.I18n.Libelle.Gabarit("horizon.refus.impossible_de_la_mettre_de_cote_pour_l_instant", "Impossible de la mettre de côté pour l’instant.");
                RendreMessageErreur();
                yield break;
            }
            miseDeCote = true;
            yield return Charger();
        }

        // ═══ Construction de la mise en page ═════════════════════════════════════════════════

        // ── les mesures de `generateur-horizon.py`, qui importe `chassis6.py`.
        // ⚠️ La largeur vient donc de LargeurEcransBrennar6 : même CHÂSSIS, donc même source, et
        // c'est la source qui fonde une constante — pas l'écran. Emprunter la constante d'un
        // voisin qui n'a pas la même source serait le défaut ; ici c'est le même fichier.
        private const float CssMargeH        = 13f;
        private const float CssEcartBloc     =  9f;
        private const float CssHautEnseigne  = 46f;   // 166 px mesurés sur #113 (H_FIXE['enseigne'] = 51 n'est pas ce qui est rendu)
        private const float CssHautCompteurs = 31.7f; // 114 px mesurés sur #113
        private const float CssHautPann      = 54f;   // plancher : au-dessus du contenu à deux lignes, le panneau n'a pas de blanc en trop
        private const float CssListeMin      = 120f;  // plancher de la Liste (le SEUL bloc élastique) sans pied
        private const float CssListeMinAvecPied = 40f; // … avec le pied : il cède la place des deux gestes (voir `AjusterLaListe`)
        private const float CssTitreCorps    = 17f;
        private const float CssSousTitre     = 6.4f;
        private const float CssCompteurNb    = 14f;
        private const float CssCompteurLib   = 5.4f;

        // ⛔⛔ LES COULEURS DE CET ÉCRAN VIENNENT DU CHÂSSIS DE LA SÉRIE 6, PAS DE `DesignTokens`
        //    — et ce n'est pas un choix, c'est ce que la planche mesure. Confrontation
        //    `screen_c6/reference-1080x2102.png` ↔ `screen_c6_horizon_etat-vide_…_1080x2400.png`,
        //    distances sur les FLOATS de l'asset (jamais sur un hex de commentaire) :
        //
        //        cerne des boîtes   canon (42,54,72)     posé `hudHairlineGold` (176,141,62)  ⇒ 232
        //        titres             canon (242,201,107)  posé `accentGold`      (255,210,63)  ⇒  66
        //        fond des cartes    canon (17,24,35)     posé `surfaceCard`     (22,25,27)    ⇒  18
        //        fond des compteurs canon (10,14,22)     posé `surfaceCard`                   ⇒  27
        //
        //    ⇒ L'OR DU CANON EST CELUI DU CADRE EXTÉRIEUR, et il avait été posé sur les boîtes
        //      INTÉRIEURES. Mesuré sur la planche : à x=21 le filet doré (176,141,62) est le cadre
        //      de l'écran ; à x=50, le cerne du conteneur vaut (42,54,72). *Un jeton juste employé
        //      au mauvais rang produit un écran entièrement doré là où le canon n'a qu'un liseré.*
        //    ⚠️ CONSÉQUENCE À DÉCLARER : ce cadre extérieur doré n'existe PAS dans le jeu (mesuré :
        //      bord gauche à plat sur (13,13,13) au-dessus de l'enseigne). Après ce lot, l'écran
        //      n'a donc plus d'or que sur ses deux titres. *Ce n'est pas une régression, c'est le
        //      cadre manquant qui devient visible* — il est déclaré, pas corrigé ici.
        //
        // ⛔ POURQUOI `ReputationResolvers` ET PAS UN JETON. Trois de ces valeurs (`--encre`,
        //    `--panneau`, `--lisere`) N'EXISTENT PAS dans `DesignTokens.asset`, et elles ne peuvent
        //    pas y être ajoutées par ce lot : `CanonPaletteBridgePlayModeTests` exige une BIJECTION
        //    et épingle l'arité en dur. C'est un arbitrage de DA, remonté à l'user le 2026-08-30.
        //    Un producteur unique existe déjà pour ces trois-là — ㊲ les a payées avant nous, avec
        //    leurs voisins trompeurs mesurés. ⇒ On le LIT, on ne recopie rien.
        //    ⚠️ Le nom ment : ce ne sont pas les couleurs de ㊲, ce sont celles du châssis que les
        //      deux écrans partagent. **Le renommage est dû**, et il attend que les verdicts de ㊲
        //      soient rendus — toucher ce fichier pendant qu'un juge le regarde déplacerait sa
        //      cible. *Une seconde copie « en attendant » ferait deux producteurs d'une même
        //      grandeur, qui ne s'accordent qu'aujourd'hui.*
        //
        // ⚠️ UNE CINQUIÈME VALEUR RESTE NON APPARIÉE, et c'est la plus dangereuse des cinq : le fond
        //    de l'enseigne vaut (13,19,29) au canon, et son plus proche jeton est `hudBarGlassBottom`
        //    à **1/255**. ⇒ Assez proche pour qu'on le substitue de bonne foi, et c'est le fond du
        //    BANDEAU du shell : le jeton pris pour ce qu'il n'est pas. **Non substitué, déclaré.**
        private static Color FondCarte   => ReputationResolvers.Panneau;
        private static Color FondRecule   => ReputationResolvers.Panneau;
        private static Color AccentRecule => HeatBucketResolver.SeverityColor(HeatBucketResolver.Severity.Severe);
        private static Color TexteFort   => DesignTokens.Current.hudCreme;
        private static Color TexteFaible => DesignTokens.Current.hudCremeSecondary;
        /// <summary>`.rien` (#7a838d). `.etiq` neuf vaut #ffd23f dans la maquette, qui EST `accentGold`, réservé aux CTA (C5F2) : l'or `hudMoneyGold` le remplace (nuance).</summary>
        private static readonly Color32 EncreEteinte = new Color32(0x7A, 0x83, 0x8D, 0xFF);

        private RectTransform listeRoot;
        private LayoutElement listeLayout;
        private TextMeshProUGUI sousTitre;
        private bool miseDeCote;   // un « Plus tard » a réussi pendant que cet écran est monté
        private readonly TextMeshProUGUI[] compteurNb = new TextMeshProUGUI[3];
        private readonly TextMeshProUGUI[] compteurLib = new TextMeshProUGUI[3];
        private TextMeshProUGUI pannSurTitre, pannTitre, pannTexte;

        private int PxI(float css) => PxTrait(css);

        private TextMeshProUGUI NouveauTexte(Transform parent, string nom, string texte,
                                             float corpsCss, Color couleur)
        {
            GameObject go = NouveauUI(nom, parent);
            TextMeshProUGUI t = go.AddComponent<TextMeshProUGUI>();
            t.text = texte; t.color = couleur;
            t.fontSize = Px(corpsCss);
            t.font = DesignTokens.Current.primaryFont;
            t.raycastTarget = false;
            t.enableWordWrapping = true;
            return t;
        }

        // Le liseré des blocs (anciennement `Contour` : quatre arêtes de 1 px) est désormais posé par `Filets` (décor de scène,
        // CLIENT-2, 08/10), avec la recette MESURÉE de chaque bloc. La leçon qu'il portait tient toujours : une version antérieure
        // posait un enfant plein cadre (82,5 % de l'écran en or plein) — un enfant est toujours rendu APRÈS le graphique de son
        // parent, et une garde qui vérifie qu'un élément EXISTE ne dit rien de ce qu'il RECOUVRE.

        /// <summary>Un compteur. `valeur < 0` ⇒ « — » : le trou se montre, il ne se comble pas
        /// par un zéro. Un « 0 » dirait « mesuré à zéro », un tiret dit « pas de source » —
        /// distinction payée sur ㊲, où la garde a refusé un zéro déduit.</summary>
        private void MajCompteur(int i, int valeur, int total, string libelle)
        {
            if (compteurNb[i] == null) return;
            compteurNb[i].text = valeur < 0 ? "—"
                : (total >= 0 ? $"{valeur:00}<size=64%><color=#{ColorUtility.ToHtmlStringRGB(ReputationResolvers.Muet)}>/{total}</color></size>" : $"{valeur:00}");
            compteurLib[i].text = libelle;
        }

        private void MajPanneau(string surTitre, string titre, string texte)
        {
            if (pannSurTitre == null) return;
            pannSurTitre.text = surTitre; pannTitre.text = titre; pannTexte.text = texte;
            // Un champ vide ne tient pas de place (un TMP vide garde sa hauteur de ligne) : ni sur-titre, ni texte fantôme.
            pannSurTitre.gameObject.SetActive(!string.IsNullOrEmpty(surTitre));
            pannTexte.gameObject.SetActive(!string.IsNullOrEmpty(texte));
        }

        private void BuildLayout()
        {
            Canvas canvas = MafiaCleanCity.Shell.CanvasRacine.Resoudre(transform, mountParent);
            Transform root = mountParent != null ? mountParent : canvas.transform;

            // La racine PLEIN ÉCRAN — jamais un panneau intermédiaire : c'est elle qui sert de
            // référence d'échelle à `Px()`/`PxTrait()` (un conteneur plus étroit fausserait
            // TOUTE la mise à l'échelle par un facteur muet).
            GameObject racine = NouveauUI("HorizonRoot", root);
            racinePleinEcran = (RectTransform)racine.transform;
            Etirer(racinePleinEcran);
            // LE DÉCOR DE SCÈNE (CLIENT-2, design `Tools/decor-de-scene-2026-10-07/DESIGN.md`) : la scène du district à 0,24, le voile,
            // le support A de `.hrz6` (halos or et cyan sur le 178°) et le cerne d'or — DÉCLARÉS au catalogue, plus de fond plat ici.
            DecorPose decor = DecorDeScene.Poser(racine.transform, DecorsDeScene.Horizon);

            // ⛔ L'ÉCHELLE AVANT TOUTE CONVERSION. Un RectTransform qui vient d'être étiré n'a
            // pas encore son `rect` résolu, et `Px()` le lit dès la première constante. Payé sur
            // ㊲ : tout l'écran converti à la MOITIÉ de son échelle, invisible parce qu'un écran
            // deux fois trop petit ressemble à un écran sobre.
            Canvas.ForceUpdateCanvases();

            GameObject corps = NouveauUI("Corps", racine.transform);
            corpsRoot = corps.transform;
            RectTransform crt = (RectTransform)corps.transform;
            crt.anchorMin = new Vector2(0f, 0f); crt.anchorMax = new Vector2(1f, 1f);
            // ⛔ LE CHROME MANGE SA PART, EN HAUT ET EN BAS. ㊱ est un écran PLEIN : contrairement
            // à ⑨ et ② qui sont des panneaux bas, il collisionne aux DEUX bouts. Mesuré sous
            // chrome le 2026-09-02 : son enseigne passait derrière la jauge de chaleur et sous le
            // bandeau, et son panneau bas derrière les quatre boutons du dock.
            // ⚠️ ET MES GARDES ÉTAIENT VERTES PENDANT CE TEMPS. Elles vérifiaient que les insets
            // sont PUBLIÉS (`> 0`), pas que cet écran les RESPECTE — elles mesuraient le chrome,
            // pas l'écran. Même famille que la garde qui comptait le slot au lieu de l'écran.
            // Hors shell les deux insets valent 0 et ㊱ remplit tout, comme avant.
            crt.offsetMin = new Vector2(Px(CssMargeH), Px(CssMargeH) + ShellChrome.BottomInsetPx);
            crt.offsetMax = new Vector2(-Px(CssMargeH), -Px(CssMargeH));   // le haut : ReserverLaBande, ci-dessous

            VerticalLayoutGroup pile = corps.AddComponent<VerticalLayoutGroup>();
            pile.spacing = Px(CssEcartBloc);
            pile.childControlWidth = true; pile.childControlHeight = true;
            pile.childForceExpandWidth = true; pile.childForceExpandHeight = false;
            // §5.6 du design : la pile commence SOUS max(barre, bande de scène 21 %), comme le panneau de la maquette.
            DecorDeScene.ReserverLaBande(pile, decor, 0f);

            ConstruireEnseigne(corps.transform);
            ConstruireCompteurs(corps.transform);
            ConstruireListe(corps.transform);
            ConstruirePanneau(corps.transform);
        }

        private void ConstruireEnseigne(Transform parent)
        {
            GameObject go = NouveauUI("Enseigne", parent);
            // `.enseigne` : plaque 178° translucide, bord 1 px #2a3648, filet bas 2 px laiton, liseré blanc — recette MESURÉE de ㊱.
            DecorDeScene.HabillerEnseigne((RectTransform)go.transform, DecorsDeScene.Filets.Horizon.Enseigne, DecorsDeScene.Horizon);
            AjouterLayout(go, Px(CssHautEnseigne));

            VerticalLayoutGroup v = go.AddComponent<VerticalLayoutGroup>();
            v.padding = new RectOffset(PxI(11f), PxI(11f), PxI(7f), PxI(8f));
            v.childControlWidth = true; v.childControlHeight = true;
            v.childForceExpandWidth = true; v.childForceExpandHeight = false;
            v.childAlignment = TextAnchor.MiddleCenter;

            TextMeshProUGUI titre = NouveauTexte(go.transform, "Titre", Lib("L'horizon"),
                                                 CssTitreCorps, DesignTokens.Current.hudMoneyGold);
            titre.alignment = TextAlignmentOptions.Center;
            titre.characterSpacing = 17f;
            titre.fontStyle = TMPro.FontStyles.Bold;
            titre.font = DesignTokens.Current.hudSerifFont;
            Remonter(titre, 2.8f);   // ligne TMP (≈ 1,16 em) contre `line-height:1` : 10 px trop bas, sous-titre juste (juge r6, E3)

            sousTitre = NouveauTexte(go.transform, "SousTitre", "", CssSousTitre, TexteFaible);   // `.enseigne i` : #b9ad92, capitales
            sousTitre.alignment = TextAlignmentOptions.Center;
            sousTitre.characterSpacing = 34f;
            sousTitre.fontStyle = TMPro.FontStyles.Bold | TMPro.FontStyles.UpperCase;
        }

        private static Color LueurCyan { get { Color c = ReputationResolvers.Cyan; c.a = 0x1F / 255f; return c; } }

        /// <summary>`box-shadow: inset 0 0 <paramref name="flouCss"/>px` : un calque « Lueur » plein cadre, hors mise en page, PREMIER enfant (sous le contenu).</summary>
        private void PoserLueurInterne(Transform hote, float flouCss, Color teinte, Color fond)
        {
            GameObject go = NouveauUI("Lueur", hote);
            Image img = AjouterFond(go, Color.white);
            img.sprite = ProceduralUI.LueurInterne(Mathf.Max(1, Mathf.RoundToInt(Px(flouCss))), teinte, fond);
            img.type = Image.Type.Sliced;
            go.AddComponent<LayoutElement>().ignoreLayout = true;
            Etirer((RectTransform)go.transform);
            go.transform.SetAsFirstSibling();
        }

        // Alpha au CENTRE du halo, estimé sur la référence (#113) puis recoupé par le juge r6 (profil à ≤ 9/255) : le `99` du CSS est l'opacité de l'encre floutée, pas celle du nuage.
        private const float HaloAlphaCentre = 0.18f;

        /// <summary>Un calque « Halo » SOUS le chiffre, hors mise en page, qui suit son encre (<see cref="SuiveurDeHalo"/>).</summary>
        private void PoserHaloFlou(Transform hote, TextMeshProUGUI chiffre, float flouCss)
        {
            GameObject go = NouveauUI("Halo", hote);
            Image img = AjouterFond(go, Color.white);
            Color teinte = ReputationResolvers.Cyan; teinte.a = HaloAlphaCentre;
            img.sprite = ProceduralUI.HaloEllipse(teinte, ReputationResolvers.Encre);
            go.AddComponent<LayoutElement>().ignoreLayout = true;
            go.transform.SetSiblingIndex(chiffre.transform.GetSiblingIndex());
            SuiveurDeHalo suiveur = go.AddComponent<SuiveurDeHalo>();
            suiveur.chiffre = chiffre;
            suiveur.debord = Px(flouCss);
        }

        /// <summary>Cale le halo sur l'encre du chiffre : elle n'est connue qu'après la mise en page, et change avec la valeur.</summary>
        private sealed class SuiveurDeHalo : MonoBehaviour
        {
            public TextMeshProUGUI chiffre;
            public float debord;

            private void LateUpdate()
            {
                if (chiffre == null) return;
                Bounds encre = chiffre.textBounds;
                if (encre.size.x <= 0f || encre.size.y <= 0f) return;
                var rt = (RectTransform)transform;
                rt.position = chiffre.rectTransform.TransformPoint(encre.center);
                rt.sizeDelta = new Vector2(encre.size.x + 2f * debord, encre.size.y + 2f * debord);
            }
        }

        private void ConstruireCompteurs(Transform parent)
        {
            GameObject go = NouveauUI("Compteurs", parent);
            AjouterLayout(go, Px(CssHautCompteurs));
            HorizontalLayoutGroup h = go.AddComponent<HorizontalLayoutGroup>();
            h.spacing = Px(6f);
            h.childControlWidth = true; h.childControlHeight = true;
            h.childForceExpandWidth = true;

            for (int i = 0; i < 3; i++)
            {
                GameObject fen = NouveauUI("Fenetre" + i, go.transform);
                AjouterFond(fen, ReputationResolvers.Encre);
                Filets.Poser((RectTransform)fen.transform, DecorsDeScene.Filets.Horizon.Fen);   // `.fen` : 1 px #2a3648 mesuré
                // Trois tiers ÉGAUX : sans `preferredWidth = 0`, la largeur vient du CONTENU et
                // « DÉJÀ PRISES » écraserait « À PORTÉE ». Payé sur ㊲.
                LayoutElement le = fen.AddComponent<LayoutElement>();
                le.minWidth = 0f; le.preferredWidth = 0f; le.flexibleWidth = 1f;

                VerticalLayoutGroup v = fen.AddComponent<VerticalLayoutGroup>();
                v.padding = new RectOffset(0, 0, PxI(4f), PxI(3f));
                v.childControlWidth = true; v.childControlHeight = true;
                v.childForceExpandWidth = true; v.childForceExpandHeight = false;
                v.childAlignment = TextAnchor.MiddleCenter;

                PoserLueurInterne(fen.transform, 10f, LueurCyan, ReputationResolvers.Encre);   // `inset 0 0 10px #7fd4d91f`

                compteurNb[i] = NouveauTexte(fen.transform, "Nombre", "—",
                                             CssCompteurNb, DesignTokens.Current.hudGaugeArcCold);
                compteurNb[i].alignment = TextAlignmentOptions.Center;
                compteurNb[i].fontStyle = TMPro.FontStyles.Bold;
                Remonter(compteurNb[i], 1.5f);   // même cause : chiffres 5 px trop bas dans la fenêtre (juge r6, E4)
                PoserHaloFlou(fen.transform, compteurNb[i], 8f);   // `text-shadow: 0 0 8px #7fd4d999`

                compteurLib[i] = NouveauTexte(fen.transform, "Libelle", "",
                                              CssCompteurLib, DesignTokens.Current.onSurfaceSecondary);   // `.fen>span` : #8a979c
                compteurLib[i].alignment = TextAlignmentOptions.Center;
                compteurLib[i].characterSpacing = 16f;
                compteurLib[i].fontStyle = TMPro.FontStyles.Bold;
            }
        }

        /// <summary>Dessine un texte <paramref name="css"/> px plus haut SANS changer sa place dans la mise en page. Marge haute NÉGATIVE seule (le texte centré
        /// monte de la moitié, d'où le 2×) : TMP n'ajoute à sa hauteur préférée que les marges positives — une marge basse grossirait le bloc et pousserait les voisins.</summary>
        private void Remonter(TextMeshProUGUI t, float css) => t.margin = new Vector4(0f, -2f * Px(css), 0f, 0f);

        /// <summary>La liste des cartes — le SEUL bloc élastique : c'est lui qui absorbe la
        /// hauteur restante, les autres ont la leur. (`.elast{flex:1}` du châssis.)</summary>
        private void ConstruireListe(Transform parent)
        {
            GameObject go = NouveauUI("Liste", parent);
            AjouterFond(go, DesignTokens.Current.surfaceBase);
            Filets.Poser((RectTransform)go.transform, DecorsDeScene.Filets.Horizon.Elast);   // `.elast` : 1 px #2a3648 mesuré
            LayoutElement le = go.AddComponent<LayoutElement>();
            le.minHeight = Px(CssListeMin); le.flexibleHeight = 1f;
            listeLayout = le;

            PoserLueurInterne(go.transform, 22f, new Color(0f, 0f, 0f, 0x99 / 255f), DesignTokens.Current.surfaceBase);   // `inset 0 0 22px #00000099`

            GameObject inner = NouveauUI("Cartes", go.transform);
            listeRoot = (RectTransform)inner.transform;
            listeRoot.anchorMin = new Vector2(0f, 1f); listeRoot.anchorMax = new Vector2(1f, 1f);
            listeRoot.pivot = new Vector2(0.5f, 1f);
            listeRoot.offsetMin = Vector2.zero; listeRoot.offsetMax = Vector2.zero;
            VerticalLayoutGroup v = inner.AddComponent<VerticalLayoutGroup>();
            v.padding = new RectOffset(PxI(8f), PxI(8f), PxI(8f), PxI(8f));
            v.spacing = Px(6f);
            v.childControlWidth = true; v.childControlHeight = true;
            v.childForceExpandWidth = true; v.childForceExpandHeight = false;
            v.childAlignment = TextAnchor.UpperCenter;
            // La liste DÉFILE : son contenu prend sa hauteur naturelle. Étiré à la fenêtre, une carte plus haute qu'elle était comprimée et ses textes (minimum 0 en TMP)
            // se recouvraient à 1080×1920, description sur condition. Garde : HorizonMots M5.
            inner.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            go.AddComponent<RectMask2D>();
            go.AddComponent<PlancherDeLaFenetre>().contenu = inner.AddComponent<LayoutElement>();
            MafiaCleanCity.Shell.ListeDefilante.Equiper((RectTransform)go.transform, listeRoot, DesignTokens.Current.surfaceBase);
        }

        private void ConstruirePanneau(Transform parent)
        {
            GameObject go = NouveauUI("Panneau", parent);
            AjouterFond(go, ReputationResolvers.Panneau);
            Filets.Poser((RectTransform)go.transform, DecorsDeScene.Filets.Horizon.Pann);   // `.pann` : 1 px #2a3648 mesuré
            // ㊱-1 (TD-1406) : la hauteur SUIT LE CONTENU, `CssHautPann` n'est plus que son plancher. Fixe (min = preferred), un titre qui
            // passe à 2 lignes écrasait ses voisins à leur minimum (un TMP a un minimum de 0) et recouvrait son paragraphe à 1080×1920.
            LayoutElement hauteurPann = go.AddComponent<LayoutElement>();
            hauteurPann.minHeight = Px(CssHautPann); hauteurPann.preferredHeight = -1f; hauteurPann.flexibleHeight = 0f;

            VerticalLayoutGroup v = go.AddComponent<VerticalLayoutGroup>();
            v.padding = new RectOffset(PxI(10f), PxI(10f), PxI(8f), PxI(9f));
            v.spacing = Px(3f);
            v.childControlWidth = true; v.childControlHeight = true;
            v.childForceExpandWidth = true; v.childForceExpandHeight = false;

            pannSurTitre = NouveauTexte(go.transform, "SurTitre", "", 5.6f, DesignTokens.Current.onSurfaceSecondary);   // `.pann i` : #8a979c, capitales
            pannSurTitre.characterSpacing = 19f;
            pannSurTitre.fontStyle = TMPro.FontStyles.Bold | TMPro.FontStyles.UpperCase;
            pannTitre = NouveauTexte(go.transform, "Titre", "", 13f, TexteFort);   // `.pann b` : #eae0c8
            pannTitre.fontStyle = TMPro.FontStyles.Bold;
            pannTitre.font = DesignTokens.Current.hudSerifFont;
            pannTexte = NouveauTexte(go.transform, "Texte", "", 8f, TexteFaible);
        }

        /// <summary>Hauteur FIXE : `min` autant que `preferred`. Un `preferredHeight` seul n'est
        /// pas une taille, c'est une préférence — le layout comprime jusqu'à un `minHeight`
        /// implicite de zéro dès qu'un voisin réclame la place. Payé deux fois sur ㊲.</summary>
        private void AjouterLayout(GameObject go, float hauteur)
        {
            LayoutElement le = go.AddComponent<LayoutElement>();
            le.minHeight = hauteur; le.preferredHeight = hauteur; le.flexibleHeight = 0f;
        }

        // ═══ Primitives — dupliquées par convention (aucun fichier du dépôt ne les partage,
        // mesuré sur `main` le 2026-09-02) ═════════════════════════════════════════════════════

        private static GameObject NouveauUI(string nom, Transform parent)
        {
            GameObject go = new GameObject(nom, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return go;
        }

        /// <summary>⛔ TOUTE Image passe par ici. `AddComponent&lt;T&gt;()` à l'exécution
        /// n'honore PAS le `[RequireComponent(CanvasRenderer)]` d'une classe de base — sans
        /// `CanvasRenderer`, un `Graphic` ne dessine RIEN, sans la moindre erreur console
        /// (mesuré sur ce dépôt : `VerticalGradientImage`, deux panneaux jamais visibles).
        /// Et un `Image` standard `UnityEngine.UI.Image` (utilisée ici) EST déjà `MaskableGraphic`
        /// — elle passe donc sous un `Mask` parent sans rien de plus à faire ; seul un `Graphic`
        /// personnalisé dérivé directement de `Graphic` (pas `MaskableGraphic`) aurait besoin
        /// d'un correctif de base en plus de ce `CanvasRenderer` explicite.</summary>
        private static Image AjouterImage(GameObject go)
        {
            if (go.GetComponent<CanvasRenderer>() == null) go.AddComponent<CanvasRenderer>();
            return go.AddComponent<Image>();
        }

        private static Image AjouterFond(GameObject go, Color couleur)
        {
            Image img = AjouterImage(go);
            img.color = couleur;
            img.raycastTarget = false;
            return img;
        }

        /// <summary>Item 0.6 — un littéral STATIQUE de ㊱ passe par `horizon.bloc.<slug>`,
        /// repli sur le littéral.
        /// ⛔ N'Y PASSENT PAS : les phrases du panneau (clés FIXÉES du contrat HORIZON, par `Libelle.Gabarit`), les textes d'une carte
        /// (clés SERVIES par le back : `name_i18n_key`, `desc_i18n_key`, `desc_i18n_key` d'un prédicat), ni `view_status` /
        /// `predicate_type` (valeurs de domaine).
        /// ★ Une clé serveur NON servie ne s'affiche JAMAIS à l'écran (lot HORIZON, 21/12) : `capability_key` n'est plus rendue, et
        ///   le titre se replie sur un mot déjà servi. C'est l'inverse de la règle d'avant, et c'est voulu : les mots existent désormais.</summary>
        private static string Lib(string litteral) =>
            MafiaCleanCity.I18n.Libelle.De("horizon", "bloc", litteral);

        private static TextMeshProUGUI NouveauTexte(Transform parent, string nom, string texte,
                                                     float corpsPx, Color couleur, TMP_FontAsset police)
        {
            GameObject go = NouveauUI(nom, parent);
            if (go.GetComponent<CanvasRenderer>() == null) go.AddComponent<CanvasRenderer>();
            TextMeshProUGUI t = go.AddComponent<TextMeshProUGUI>();
            t.font = police;
            t.text = texte;
            t.fontSize = corpsPx;   // un corps de texte à 0 est un défaut de rendu
            t.color = couleur;
            t.raycastTarget = false;
            return t;
        }

        private static void Etirer(RectTransform rt, float marge = 0f)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(marge, marge);
            rt.offsetMax = new Vector2(-marge, -marge);
        }
    }

    /// <summary>screen_c6 — les correspondances « valeur du domaine → apparence », chacune en
    /// FONCTION NOMMÉE prenant la valeur du domaine (patron `HeatBucketResolver.SeverityColor` —
    /// jamais un tableau positionnel ni une chaîne de ternaires : mesuré sur ce dépôt, un
    /// balayage anti-régression écrit pour traquer ces correspondances rend ZÉRO sur un fichier
    /// qui les porte par l'ordre d'un tableau — la garde ne peut voir sa cible qu'APRÈS ce
    /// passage en fonction nommée).
    ///
    /// // MÉTIER ICI — `EtatDomaine` est un PLACEHOLDER : remplacer par l'enum réel du domaine
    /// (ex. `Severity`, `Posture`…) une fois le corps back mesuré, PUIS écrire le switch
    /// EXHAUSTIF sans `default` silencieux (un `default: throw` rend une 5ᵉ valeur BRUYANTE
    /// plutôt que collisionner avec un repli connu — patron `HeatBucketResolver`, note M2 :
    /// un `switch` STATEMENT C# sans `default` est une erreur de compilation CS0161, donc
    /// "exhaustif sans default" n'existe PAS ici — le détecteur d'un membre neuf est un TEST sur
    /// `Enum.GetValues(typeof(EtatDomaine))`, jamais le compilateur).</summary>
    public static class HorizonResolvers
    {
        public enum EtatDomaine
        {
            // MÉTIER ICI — remplacer par les valeurs RÉELLES du domaine.
            Inconnu = 0,
        }

        public static Color CouleurPour(EtatDomaine etat)
        {
            switch (etat)
            {
                case EtatDomaine.Inconnu: return DesignTokens.Current.onSurfaceMuted;
                default: throw new System.ArgumentOutOfRangeException(nameof(etat), etat,
                    "HorizonResolvers.CouleurPour : membre de EtatDomaine non résolu.");
            }
        }
    }

    /// <summary>Tient la hauteur minimale du contenu défilant égale à sa fenêtre : sans quoi un contenu court ne peut pas se centrer dedans.</summary>
    internal sealed class PlancherDeLaFenetre : MonoBehaviour
    {
        public LayoutElement contenu;
        private void OnRectTransformDimensionsChange() => Poser();
        private void Start() => Poser();
        private void Poser()
        {
            if (contenu != null) contenu.minHeight = ((RectTransform)transform).rect.height;
        }
    }
}
