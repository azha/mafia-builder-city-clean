using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MafiaCleanCity.Shell;
using MafiaCleanCity.Theme;

namespace MafiaCleanCity.Operational
{
    /// <summary>㉜ « Ce que vous avez confié » — le tableau de service.
    ///
    /// MAQUETTE : `ecrans-brennar-6.html` (300 px CSS de large, `.tel{width:min(300px,88vw)}`),
    /// générateur `atelier/generateur-service.py`, cadres `Tools/juge-visuel/v6/m-73..78.png`.
    /// Six cadres = CINQ états, et l'écran les porte tous les cinq :
    ///   m-73  tableau, rien de confié          m-76  reprendre — l'aperçu en six lignes
    ///   m-74  confier — une plaque visée       m-77  épuisé — le jeton est dépensé
    ///   m-75  tableau, deux charges confiées   m-78  la réserve — huit charges sans surface
    ///
    /// ⛔⛔ CE QUE CET ÉCRAN NE DESSINE PAS, ET POURQUOI. La maquette écrit « depuis 6 jours »
    /// sous chaque charge confiée. **Aucune route de cet écran ne sert l'ancienneté d'une
    /// délégation.** `GET /v1/lieutenants` sert bien un `tenure_bucket`, mais c'est l'ancienneté
    /// DU LIEUTENANT dans la maison — un nombre juste qui répond à une autre question, exactement
    /// la faute d'unités que ce dépôt a déjà payée (un compteur d'étapes de quête comparé à un
    /// seuil d'interactions). L'écran n'affiche donc aucune durée, et met à cette place ce qui EST
    /// servi : `recovery` (« il rattrape encore ») et `recall_scar` (« déjà repris une fois »).
    /// *Un slot de maquette se remplit avec la donnée qui existe, ou il se vide — jamais avec la
    /// donnée voisine qui a la bonne forme.*
    ///
    /// ⛔ ET CE QU'IL AJOUTE À LA MAQUETTE, SUR UNE MESURE. La maquette montre les quatre plaques
    /// toutes identiques (« vous / vous la faites ») et le geste « EN CONFIER UNE » toujours vif.
    /// Or un compte neuf est `NASCENT` sur les quatre, et le serveur refuse alors **toute**
    /// graduation (422, « raw &lt; threshold »). Rendue telle quelle, la maquette donnerait un
    /// bouton qui ne peut RIEN faire, sans dire pourquoi. Le champ `mastery_bucket` est le
    /// prédicat d'éligibilité LUI-MÊME (même fonction des deux côtés, cf. `TaskCategoryRowDto`) :
    /// la sous-ligne de droite d'une plaque tenue par le joueur porte donc son état réel — « pas
    /// encore prête » / « prête à confier » — au lieu du texte constant « vous la faites », et le
    /// geste passe au style ÉTEINT que la maquette possède déjà (m-77) quand aucune ne l'est.
    /// Même emplacement, même géométrie, même palette : seule la source change, d'un littéral
    /// vers une mesure.
    ///
    /// GÉOMÉTRIE — deux règles héritées, non négociables :
    ///  · aucune valeur dérivée de `Screen.*` : tout passe par `EchelleMaquette.Px(...)` contre
    ///    `LargeurEcransBrennar6`, la largeur DÉCLARÉE de CETTE maquette.
    ///  · `Canvas.scaleFactor` lu la frame de la création rend 1,0 — plausible et faux. Toute
    ///    lecture de géométrie attend `yield return null` après la construction.</summary>
    public class DelegationScreenController : MonoBehaviour, IShellTenant
    {
        [Header("Backend")]
        private string baseUrlPose;   // posée par un appelant (tests, shell) ; sinon la source unique
        private string baseUrl { get => baseUrlPose ?? MafiaCleanCity.AdresseDuBack.Url; set => baseUrlPose = value; }
        /// <summary>Pointe l'écran sur une autre pile (un test sans réseau : un port fermé). Re-pointe le client déjà construit.</summary>
        public void SetBaseUrl(string url)
        {
            baseUrl = url;
            if (client != null) client.BaseUrl = url;
        }

        /// <summary>㉜ lot 1 — le code de charge de la DERNIÈRE requête partie (confier, reprendre, aperçu) : le code SERVI de la
        /// ligne, jamais une copie client. Posé AVANT l'envoi.</summary>
        public int DerniereCategorieDemandee { get; private set; }

        // ═══ Contrat de locataire ════════════════════════════════════════════════════════════

        private Transform mountParent;

        /// <summary>⛔ CE POINT D'INJECTION CONSTRUIT. `Awake()` s'exécute SYNCHRONEMENT DANS
        /// `AddComponent<T>()`, donc AVANT que l'appelant ait posé le parent : la racine n'a pas
        /// encore de largeur et toute la mise en page mesure zéro. La construction se déclenche
        /// quand le parent est CONNU, pas quand l'objet naît.
        ///
        /// ⛔⛔ ET LES DEUX GESTES QUI SUIVENT SONT UN CORRECTIF MESURÉ, PAS UNE PRÉCAUTION.
        /// Le gabarit `Tools/nouvel-ecran.py` faisait construire la racine sous `mountParent`
        /// (= `ContentSlot`) : elle devenait alors un FRÈRE de l'hôte du locataire, et non son
        /// enfant. La garde d'ordre de fratrie de la planche l'a dit au premier montage réel —
        /// « ce_que_vous_avez_confie : frère 18 sur 20 — ce qui se dessine PAR DESSUS : [19]
        /// DelegationRoot graphics=52 ». L'écran était complet (52 Graphic) et se recouvrait
        /// LUI-MÊME : la mesure portait sur l'hôte, le dessin sur la racine, et les deux
        /// n'étaient plus le même objet.
        /// ⇒ Les huit écrans qui passent déjà sous le shell font tous l'inverse, et c'est la
        ///   convention RÉELLE de ce dépôt : la racine vit sous `transform` (l'hôte), l'hôte
        ///   s'étire au conteneur, et l'hôte se met DERNIER. `Shop`/`Settings` portent les mêmes
        ///   trois gestes, avec leur propre mesure à l'appui.
        /// ⚠️ Le défaut vient du GABARIT, donc il attend les 46 écrans qui restent à générer.
        ///   Signalé au chantier ; corrigé ici pour cet écran.</summary>
        public void SetMountParent(Transform parent)
        {
            mountParent = parent;

            // (1) L'hôte remplit son conteneur. Sans ça son rect reste à 100×100 — la taille par
            // défaut d'un RectTransform neuf — et tout ce qu'on bâtit dessous se retrouve dans une
            // boîte de 100 px, sans la moindre erreur console.
            // ⛔⛔ L'HÔTE N'EST PAS UN `RectTransform` — ET LA RÈGLE EXACTE A ÉTÉ MESURÉE.
            // `AppShell.ConstruireLocataire` crée l'hôte par `new GameObject($"Tenant_{…}")`,
            // donc avec un `Transform` NU. Les écrans qui en ont quand même un ne l'ont pas
            // reçu : ils l'ont PROVOQUÉ, en posant un `Graphic` directement sur l'hôte — Unity
            // convertit alors le Transform toute seule.
            // ⇒ **L'hôte est un `RectTransform` si et seulement si l'écran dessine dessus.**
            //   Cet écran-ci dessine dans un ENFANT de l'hôte, donc la conversion n'arriverait
            //   jamais : le harnais de capture rendrait « n'est pas un RectTransform », et un
            //   cast dur rendrait une `InvalidCastException` nue (mesuré, run r2 et run 3).
            // ⇒ On la demande donc EXPLICITEMENT, plutôt que de compter sur un effet de bord de
            //   quelqu'un d'autre. Un `RectTransform` ajouté ici remplace le `Transform` — c'est
            //   l'opération prévue par Unity pour exactement ce cas.
            RectTransform rtHote = transform as RectTransform;
            if (rtHote == null) rtHote = gameObject.AddComponent<RectTransform>();
            if (rtHote != null)
            {
                rtHote.anchorMin = Vector2.zero;
                rtHote.anchorMax = Vector2.one;
                rtHote.offsetMin = Vector2.zero;
                rtHote.offsetMax = Vector2.zero;
            }

            // (2) Un locataire monté en surimpression doit être le DERNIER enfant, sinon il est
            // rendu SOUS ses frères. Propriété STRUCTURELLE : aucun pixel, aucune résolution.
            transform.SetAsLastSibling();

            EnsureInitialized();
        }

        private string token;
        public void SetToken(string t) => token = t;

        // ═══ Crochets de test ════════════════════════════════════════════════════════════════

        public GetMetaTaskCategoriesResponseDto DernierChargement { get; private set; }
        public GetLieutenantsResponseDto DernierRoster { get; private set; }
        public string DerniereErreur { get; private set; }
        public long DernierCodeErreur { get; private set; }
        public EtatEcran EtatCourant { get; private set; } = EtatEcran.Tableau;

        /// <summary>Le compte de rendus ABOUTIS — incrémenté à la toute fin d'`AppliquerEtat`,
        /// jamais à l'arrivée d'un champ.
        /// ⛔ C'est le prédicat que la planche de captures attend, et sa forme est un correctif
        /// mesuré : guetter l'arrivée d'une donnée est satisfait AU MILIEU de la coroutine, donc
        /// la capture part trop tôt et le test est VERT sur une image vide. Une propriété qui ne
        /// monte qu'après le dernier `Construire…` ne dépend ni du nombre de requêtes ni de leur
        /// ordre, et elle reste juste le jour où cet écran en ajoute une.</summary>
        public int RendusEffectues { get; private set; }

        /// <summary>Le jeton de structure, tel que le SHELL l'a publié après `POST /v1/session/open`.
        /// ⛔ Jamais une supposition, jamais un compteur local : `structural_budget.{used,
        /// cap_reached}` est une clé RÉELLE de la réponse d'ouverture (mesurée le 2026-09-03), et
        /// c'est le shell qui la reçoit. L'écran la lit via `JetonDeStructure` (`ShellContracts`) —
        /// pas via `AppShell` : `Shell` référence `Operational`, donc la lecture inverse serait un
        /// cycle d'assemblies (mesuré, CS0246 sur `StructuralBudgetDto`).
        /// ⚠️ Hors shell (test isolé), `JetonDeStructure.Connu` est faux et l'écran se rend comme
        /// avant que cette information existe. Un test peut forcer l'état par
        /// <see cref="RendrePourTest"/>.</summary>
        public bool JetonDepenseConnu { get; private set; }
        public bool JetonDepense { get; private set; }

        public enum EtatEcran { Tableau, Confier, Reprendre, Reserve }

        // ═══ État interne ════════════════════════════════════════════════════════════════════

        private RectTransform racinePleinEcran;
        private RectTransform corps;
        private RectTransform tete;
        private RectTransform zoneCentrale;
        private RectTransform pied;
        private DecorPose decorPose;
        private LayoutGroup pileCorps;
        private TextMeshProUGUI titreTete;
        private TextMeshProUGUI sousTitreTete;
        private DelegationClient client;
        private bool initialise;

        /// <summary>La catégorie visée par l'état `Confier` ou `Reprendre` — jamais un index de
        /// tableau : une CLÉ, pour qu'un rechargement qui réordonne la liste ne déplace pas la
        /// cible en silence.</summary>
        private string cleVisee;

        private int candidatIndex;
        private GetMetaRecallPreviewResponseDto apercuCourant;

        // ── « Reprendre » : ses DEUX lectures (l'aperçu, les règles maison) ──
        public enum LectureDesRegles { PasDemandee, EnCours, Lue, Echec }
        public LectureDesRegles EtatDesRegles { get; private set; }
        private RegleMaisonDeRepriseDto[] reglesLues;
        private bool apercuEnCours;
        private int numeroDeReprise;   // toute réponse d'un autre numéro est jetée, sans rien écrire ni rendre

        /// <summary>⛔ Réservées aux tests : remplacent les deux lectures, pour choisir l'ordre des réponses. null = le client HTTP.</summary>
        public System.Func<string, int, System.Action<GetMetaRecallPreviewResponseDto>, System.Action<DelegationClient.Refus>, IEnumerator> LireApercuPourTest;
        public System.Func<string, System.Action<ReglesMaisonDeRepriseDto>, System.Action<DelegationClient.Refus>, IEnumerator> LireReglesPourTest;

        /// <summary>Périme les lectures parties et oublie ce qu'elles disaient.</summary>
        private int OublierLaReprise()
        {
            apercuEnCours = false;
            EtatDesRegles = LectureDesRegles.PasDemandee;
            reglesLues = null;
            return ++numeroDeReprise;
        }

        private void OnDisable() => OublierLaReprise();   // une coroutine arrêtée ne rappelle pas
        private string refusAffiche;
        private string phraseIndisponible;

        private float Px(float css) =>
            EchelleMaquette.Px(css, racinePleinEcran, EchelleMaquette.LargeurEcransBrennar6);
        private int PxTrait(float css) =>
            EchelleMaquette.PxTrait(css, racinePleinEcran, EchelleMaquette.LargeurEcransBrennar6);

        // ── Géométrie de la maquette, en px CSS — lue dans `generateur-service.py`, jamais à l'œil.
        // ⚠️ CONSERVÉE POUR CE QU'ELLE DOCUMENTE, PLUS EMPLOYÉE POUR FIGER : `service(..., H=462)`
        // est le RESTE sous le chrome dans le téléphone de la maquette (583 − 121), pas une hauteur
        // de carte. Voir `BuildLayout` — la recopier telle quelle laissait une bande morte de 11,9 %
        // au-dessus du dock à 20:9. *Un nombre qui décrit un reste ne se transporte pas d'un rapport
        // d'aspect à un autre.*
        private const float CssHauteurCadreMaquette = 462f;
        private const float CssMargeH        = 13f;   // .sv-tete / .sv-body / .sv-bas padding-x
        private const float CssBordTel       = 1f;    // liseré du cadre du téléphone : il rentre tête, corps et pied d'1 px de chaque côté
        private const float CssTetePadHaut   = 11f;   // .sv-tete{padding:11px 13px 9px}
        private const float CssTetePadBas    = 9f;
        private const float CssTeteTitre     = 12f;   // .sv-tete h3  — DejaVu Serif 700
        private const float CssTeteSous      = 7f;    // .sv-tete p
        private const float CssTeteEcart     = 4f;    // .sv-tete p{margin-top:4px}
        private const float CssBodyPadHaut   = 10f;   // .sv-body{padding:10px 13px 0}
        private const float CssTitron        = 6.6f;  // .sv-titron
        private const float CssTitronBas     = 7f;
        private const float CssJetonPadY     = 8f;    // .sv-jeton{padding:8px 10px}
        private const float CssJetonPadX     = 10f;
        private const float CssJetonEcart    = 9f;    // .sv-jeton{gap:9px}
        private const float CssJetonBas      = 10f;   // .sv-jeton{margin-bottom:10px}
        private const float CssJetonRond     = 16f;   // .sv-jeton .rond{width:16px;height:16px}
        private const float CssJetonTitre    = 8.4f;  // .sv-jeton b
        private const float CssJetonSous     = 6.4f;  // .sv-jeton i
        private const float CssPlaquePadY    = 8f;    // .sv-plaque{padding:8px 10px}
        private const float CssPlaquePadX    = 10f;
        private const float CssPlaqueEcart   = 9f;    // .sv-plaque{gap:9px}
        private const float CssPlaqueBas     = 5f;    // .sv-plaque{margin-bottom:5px}
        private const float CssPlaqueHaut    = 37.9f; // 8+8 de padding, nom 9,9, écart 2, sous-titre 8, bord 1+1 (136 px à 3,6×)
        private const float CssCroLarg       = 9f;    // .sv-plaque .cro{width:9px;height:20px}
        private const float CssCroHaut       = 20f;
        private const float CssPlaqueTitre   = 9f;    // .sv-plaque .q b — DejaVu Serif 700
        private const float CssPlaqueSous    = 6.4f;  // .sv-plaque .q i
        private const float CssTenuTitre     = 8f;    // .sv-plaque .tenu b
        private const float CssTenuSous      = 6.2f;  // .sv-plaque .tenu i
        private const float CssApercuPadY    = 10f;   // .sv-apercu{padding:10px 11px}
        private const float CssApercuPadX    = 11f;
        private const float CssApercuTitre   = 9f;    // .sv-apercu h4 — Serif 700
        private const float CssApercuTitreBas = 8f;
        private const float CssApercuLignePad = 4.5f; // .sv-apercu .l{padding:4.5px 0}
        private const float CssApercuLibelle = 6.5f;  // .sv-apercu .l u
        private const float CssApercuValeur  = 8.2f;  // .sv-apercu .l b
        private const float CssNoteHaut      = 8f;    // .sv-note{margin-top:8px}
        private const float CssNote          = 6.8f;
        private const float CssBasPadHaut    = 9f;    // .sv-bas{padding:9px 13px 15px}
        private const float CssBasPadBas     = 15f;
        private const float CssDit           = 8.6f;  // .sv-dit
        private const float CssGesteHaut     = 9f;    // .sv-geste{margin-top:9px}
        private const float CssGestePadY     = 9f;    // .sv-geste{padding:9px 11px}
        private const float CssGestePadX     = 11f;
        private const float CssGeste         = 9.5f;
        private const float InterligneJetonTitre = 1.2f;   // .sv-jeton b{line-height:1.2}
        private const float InterligneDit        = 1.4f;   // .sv-dit{line-height:1.4}
        private const float InterligneNote       = 1.35f;  // .sv-note{line-height:1.35}
        private const float InterligneTeteSous   = 1.35f;  // .sv-tete p{line-height:1.35}
        // Le serif italique de TMP chasse 2 à 3 px de plus que celui du navigateur (crénage) : sans ce jeu, « rien » passe à la
        // ligne suivante alors qu'il tient sur la première de la maquette (juge r-pixel r2, E9).
        private const float CssDitJeuDroit       = 1.5f;
        // La paire « L’ » de DejaVu Serif Bold : la maquette la crène (−0,24 em), l'atlas TMP non (juge r-pixel r2, E15).
        private const string CrenageLApostropheEm = "-0.24em";
        private const float CssGesteSous     = 6.5f;  // .sv-geste small
        private const float CssRienHaut      = 9f;    // .sv-rien{margin-top:9px}
        private const float CssRienPadY      = 8f;    // .sv-rien{padding:8px 10px}
        private const float CssRienPadX      = 10f;
        private const float CssRien          = 6.9f;
        private const float CssRayonPetit    = 2f;    // .sv-plaque{border-radius:2px}
        private const float CssRayonMoyen    = 3f;    // .sv-jeton/.sv-apercu/.sv-geste{border-radius:3px}
        private const float CssFilet         = 1f;
        private const float CssFiletEpais    = 2f;    // .sv-bas{border-top:2px} / .sv-rien{border-left:2px}

        // ⚠️ PAS d'appel depuis `Awake()` : il court dans `AddComponent`, avant tout parentage.
        // `Start()` est le filet, et `EnsureInitialized` est idempotent : le premier des deux qui
        // arrive gagne. Sans ce filet, un écran monté sans `SetMountParent` ne se construirait
        // JAMAIS — un vert par absence, pas une économie.
        private void Start()
        {
            // ⛔ RÉPÉTÉ ICI, ET CE N'EST PAS UNE REDONDANCE. Le shell ajoute des enfants à
            // `ContentSlot` APRÈS la fenêtre synchrone du montage (mesuré ailleurs dans ce dépôt :
            // « frère 6 sur 11 » restait inchangé quand l'ordre n'était posé qu'au montage).
            // `Start()` court à la frame SUIVANTE : c'est le premier instant où « être dernier »
            // est stable. Les deux écrans qui passent déjà la garde de fratrie portent exactement
            // ces deux appels, au même endroit.
            if (transform.parent != null) transform.SetAsLastSibling();
            EnsureInitialized();
            coroutineAmorce = StartCoroutine(Amorcer());
        }

        /// <summary>⛔ L'ÉCRAN SE CHARGE LUI-MÊME AU MONTAGE, ET C'EST OBLIGATOIRE. Le contrat
        /// `IShellTenant` ne porte que `SetMountParent` et `SetToken` : le shell monte le
        /// locataire et lui passe un jeton, **il n'appelle jamais `Charger`**. Sans cette amorce
        /// l'écran se construit et reste vide — charpente complète, tous les textes issus des
        /// données absents. C'est un défaut mesuré sur l'écran voisin, et il avait traversé huit
        /// tours de juge sans être vu : *un test qui déclenche lui-même ce qu'il vérifie ne
        /// prouve rien du déclencheur.*
        ///
        /// Monté hors session (tout test PlayMode isolé), le jeton est vide : on ne tente aucune
        /// requête et l'écran reste sur sa charpente — l'état d'avant que cette amorce existe.</summary>
        /// <summary>⛔ UN RENDU EXPLICITE ANNULE L'AUTO-CHARGEMENT — course mesurée par la session C
        /// le 2026-09-04 sur ㉚, et cet écran réunit les deux conditions.
        /// `AddComponent` → `RendrePourTest(corps fabriqué)` dans la MÊME frame → puis `Start()`
        /// lance `Amorcer()`, dont l'échec appelle `RendreEtatIndisponible()` et EFFACE ce que le
        /// test venait de rendre. *Le test n'est vert que si le réseau est plus LENT qu'une frame* —
        /// vert chez qui a un back lent, rouge chez le voisin, et pris pour la régression d'un
        /// autre. Un vert obtenu par la lenteur d'un tiers tombe le jour où le tiers est absent.
        /// ⚠️ Aucun changement pour le chemin joueur : il ne passe jamais par `RendrePourTest`.</summary>
        private bool renduExpliciteDemande;

        /// <summary>⛔ LA POIGNÉE, PARCE QUE LE DRAPEAU SEUL NE SUFFIT PAS — précision mesurée par
        /// la session B. `Amorcer()` lit le drapeau à sa PREMIÈRE ligne : une coroutine déjà en
        /// vol l'a donc franchi, elle attend le réseau, et elle rendra PAR-DESSUS le rendu du test
        /// quelques frames plus tard. Le drapeau ne ferme que le cas où `Start()` n'est pas encore
        /// parti.
        /// ⇒ *Une garde placée à l'entrée d'une coroutine ne protège que de son DÉMARRAGE, jamais
        ///   de son achèvement.* Il faut l'arrêter, pas seulement lui interdire de commencer.</summary>
        /// ⚠️ CONTRÔLE DE C (relais 2026-09-04) — POURQUOI LE COMPTE DE `yield` NE S'APPLIQUE PAS ICI.
        /// Sa garde compte les `yield return` du chemin de chargement et exige AUTANT de
        /// relectures du drapeau, parce qu'un drapeau lu à l'entrée d'une coroutine ne protège
        /// plus après le premier point de reprise.
        /// ⇒ Mesuré sur cet écran : `Amorcer` 1 `yield`, `Charger` 3, **0 `StartCoroutine`** dans
        ///   tout le chemin. Les `yield return Charger()` sont IMBRIQUÉS : ils s'exécutent dans la
        ///   MÊME coroutine, celle dont on retient la poignée.
        /// ⇒ Le correctif posé ici n'est pas une relecture de drapeau mais un `StopCoroutine` sur
        ///   cette poignée : il coupe la chaîne entière à quelque point de reprise qu'elle soit
        ///   parquée. *Un arrêt couvre tous les yields d'un coup ; une relecture n'en couvre qu'un.*
        /// ⇒ Les deux trous que C signale n'existent donc pas ici : pas de `yield` multiligne à
        ///   rater (on ne relit rien) et pas de sous-coroutine à orpheliner (aucune n'est lancée).
        ///   Le compte a été FAIT, et c'est lui qui autorise à ne rien changer.
        private Coroutine coroutineAmorce;

        private IEnumerator Amorcer()
        {
            if (renduExpliciteDemande) yield break;   // un test a déjà rendu : on n'écrase pas
            if (string.IsNullOrEmpty(token)) yield break;
            yield return Charger();
        }

        private void EnsureInitialized()
        {
            if (initialise) return;
            initialise = true;
            client = new DelegationClient { BaseUrl = baseUrl };
            BuildLayout();
        }

        // ═══ La bande de scène cède avant que la liste ne soit coupée ═════════════════════════

        private void LateUpdate() => CederLaScene();

        /// <summary>La maquette montre les quatre plaques ENTIÈRES ; sa feuille n'a ni barre d'onglets ni écran plus court que
        /// 9:19. En 1080×1920 il manque quelques dizaines de pixels à la zone centrale : la bande de SCÈNE (un décor) les rend,
        /// jamais plus haut que la barre du haut. Si elle ne suffit pas à tout montrer, on garde la mise en page de la maquette et
        /// la liste défile. Calcul indépendant du retrait courant (aucune oscillation).</summary>
        private void CederLaScene()
        {
            if (pileCorps == null || decorPose == null || zoneCentrale == null) return;
            float bande = ((RectTransform)decorPose.transform).rect.height * Mathf.Clamp01(decorPose.Bande);
            float place = Mathf.Max(0f, bande - ShellChrome.TopInsetPx);
            float vueSansCession = corps.rect.height - tete.rect.height - pied.rect.height - Mathf.Max(ShellChrome.TopInsetPx, bande);
            float manque = zoneCentrale.rect.height - vueSansCession;
            float cede = manque > 0f && manque <= place ? Mathf.Ceil(manque) : 0f;
            DecorDeScene.ReserverLaBande(pileCorps, decorPose, -cede);
        }

        // ═══ Chargement ══════════════════════════════════════════════════════════════════════

        /// <summary>Deux routes, l'une après l'autre et non en parallèle : la seconde n'existe que
        /// pour donner un NOM à ce que la première rend en UUID. Un roster manquant n'empêche donc
        /// pas l'écran de se rendre — il le rend seulement moins bavard, ce que le repli nommé de
        /// `NomDuLieutenant` dit explicitement.</summary>
        public IEnumerator Charger()
        {
            EnsureInitialized();
            DerniereErreur = null;
            DernierCodeErreur = 0;
            refusAffiche = null;

            LireJetonDepuisLeShell();

            yield return client.GetMetaTaskCategories(token,
                dto => DernierChargement = dto,
                refus => { DernierCodeErreur = refus.statut; DerniereErreur = refus.message; phraseIndisponible = PhraseDeRefus(refus); });
            PrendreLeBudgetServi(DernierChargement);

            if (DernierChargement != null)
            {
                yield return client.GetLieutenants(token,
                    dto => DernierRoster = dto,
                    // Un roster indisponible n'est PAS une erreur d'écran : on le consigne sans
                    // écraser un éventuel succès de la route principale, et le rendu continue.
                    refus => Debug.LogWarning($"[㉜] roster indisponible : {refus.message}"));
            }

            // La frame de création rend des rects non résolus : on attend le layout AVANT de
            // rendre quoi que ce soit qui lise une géométrie.
            yield return null;

            if (DernierChargement == null) { RendreEtatIndisponible(); yield break; }
            AppliquerEtat(DernierChargement);
        }

        /// <summary>Le jeton vient du shell, qui l'a reçu à l'ouverture de session. On ne rouvre
        /// PAS de session ici : une seconde ouverture consommerait de l'idempotence et pourrait
        /// rendre un budget différent de celui que le reste du shell affiche — deux vérités pour
        /// un même jeton, sur les trois écrans qui le partagent.</summary>
        private void LireJetonDepuisLeShell()
        {
            if (!JetonDeStructure.Connu) return;
            JetonDepenseConnu = true;
            JetonDepense = JetonDeStructure.PlafondAtteint;
        }

        /// <summary>Rend un corps FABRIQUÉ, sans réseau — réservé aux tests. Ne prouve jamais que
        /// le back émet ce corps, seulement ce que l'écran EN FAIT.</summary>
        /// <param name="jetonDepense">`null` = « personne n'a mesuré » (l'état hors shell, où
        /// l'écran se rend comme avant que ce champ existe) ; `true`/`false` = l'état publié.
        /// ⛔ Les deux se distinguent : replier « non connu » sur « dépensé » éteindrait tous les
        /// gestes de tout écran monté hors shell.</param>
        public void RendrePourTest(GetMetaTaskCategoriesResponseDto dto,
                                   GetLieutenantsResponseDto roster = null,
                                   bool? jetonDepense = null)
        {
            renduExpliciteDemande = true;
            // Arrêter ce qui est DÉJÀ parti — voir la note de `coroutineAmorce`.
            if (coroutineAmorce != null) { StopCoroutine(coroutineAmorce); coroutineAmorce = null; }
            EnsureInitialized();
            DernierChargement = dto;
            DernierRoster = roster;
            OublierLaReprise();
            JetonDepenseConnu = jetonDepense.HasValue;
            JetonDepense = jetonDepense.GetValueOrDefault();
            PrendreLeBudgetServi(dto);   // même chemin que `Charger` : un budget servi l'emporte sur l'état passé au test
            AppliquerEtat(dto);
        }

        /// <summary>Change d'état sans réseau (les quatre cadres de la planche sont des vues du
        /// MÊME corps déjà chargé — sauf l'aperçu de reprise, qui a sa propre route).</summary>
        public void AllerA(EtatEcran etat, string cleCategorie = null)
        {
            EtatCourant = etat;
            cleVisee = cleCategorie ?? cleVisee;
            refusAffiche = null;
            OublierLaReprise();
            if (DernierChargement != null) AppliquerEtat(DernierChargement);
        }

        // ═══ Rendu ═══════════════════════════════════════════════════════════════════════════

        private void AppliquerEtat(GetMetaTaskCategoriesResponseDto dto)
        {
            if (dto == null) { RendreEtatIndisponible(); return; }

            Vider(zoneCentrale);
            Vider(pied);

            TaskCategoryRowDto[] rangs = dto.task_categories ?? new TaskCategoryRowDto[0];
            int confiees = 0;
            foreach (TaskCategoryRowDto r in rangs)
                if (r != null && r.delegation_state != "SELF") confiees++;

            switch (EtatCourant)
            {
                case EtatEcran.Tableau:   RendreTableau(rangs, confiees); break;
                case EtatEcran.Confier:   RendreConfier(rangs); break;
                case EtatEcran.Reprendre: RendreReprendre(rangs); break;
                case EtatEcran.Reserve:   RendreReserve(); break;
                default:
                    // Un état neuf doit être BRUYANT : un repli silencieux rendrait un écran vide
                    // qui ressemble à un écran qui charge.
                    throw new System.ArgumentOutOfRangeException(nameof(EtatCourant), EtatCourant,
                        "DelegationScreenController : état d’écran non résolu.");
            }

            // ⛔ ICI, ET NULLE PART AVANT. Placé plus haut, ce compteur dirait « rendu » d'un
            // écran dont les blocs ne sont pas encore construits — et la capture qui l'attend
            // photographierait le chrome du shell sur un cadre vide.
            Canvas.ForceUpdateCanvases();
            CederLaScene();   // AVANT le compteur : qui l'attend photographie déjà la bande cédée
            RendusEffectues++;
        }

        // ── m-73 / m-75 / m-77 — le tableau, et sa variante « déjà tranché » ──────────────────

        private void RendreTableau(TaskCategoryRowDto[] rangs, int confiees)
        {
            bool jetonDispo = JetonDisponible;

            if (!jetonDispo)
            {
                // m-77 : le titre change AVANT tout le reste — c'est lui qui explique le gris.
                EcrireTete(Lib("Vous avez déjà tranché aujourd’hui"),
                           Lib("On ne redessine pas la maison deux fois dans la même journée."));
            }
            else if (confiees > 0)
            {
                // m-75 : le titre SUIT l'état réel du tableau (generateur-service.py:107-110).
                EcrireTete(Lib("Ce que vous avez confié"),
                           MafiaCleanCity.I18n.Libelle.Gabarit("delegation.bloc.charges_tenues_ailleurs",
                               "{n, plural, one {# charge tenue par quelqu’un d’autre. Vous pouvez la reprendre, à un prix.} "
                               + "other {# charges tenues par quelqu’un d’autre. Vous pouvez les reprendre, à un prix.}}",
                               new System.Collections.Generic.Dictionary<string, string>
                               { ["n"] = confiees.ToString(System.Globalization.CultureInfo.InvariantCulture) }));
            }
            else
            {
                // m-73
                bool certaines = false;   // « quatre choses peuvent » serait faux
                foreach (TaskCategoryRowDto r in rangs) certaines |= r != null && r.not_delegable;
                // Une seule des deux clés est demandée : le repli d'un mot non affiché se compterait.
                string sous = certaines
                    ? MafiaCleanCity.I18n.Libelle.Gabarit("delegation.bloc.certaines_peuvent_etre_confiees_et_reprises_a_un_prix",
                                                          "Certaines peuvent être confiées — et reprises, à un prix.")
                    : MafiaCleanCity.I18n.Libelle.Gabarit("delegation.bloc.quatre_choses_chacune_peut_etre_confiee_et_reprise_a_un_prix",
                                                          "Rien encore. Quatre choses peuvent être confiées — et reprises, à un prix.");
                EcrireTete(Lib("Ce que vous tenez encore vous-même"), sous);
            }

            ConstruireJeton(zoneCentrale, jetonDispo);
            foreach (TaskCategoryRowDto r in rangs) ConstruirePlaqueDeCharge(zoneCentrale, r, false);

            // Cadre 78 (la réserve) : RETIRÉ du client par l'atelier (0564998, « pas un écran joueur ») — plus aucun lien joueur
            // n'y mène. L'état `Reserve` reste construit (tests) tant que son retrait n'est pas fait.

            if (!jetonDispo)
            {
                // ㉜ lot 4 (cadre 77 honnête) : plus de « Vous avez déjà confié une charge ce matin. » — « ce matin » n'avait aucune
                // source, et « confié » était AFFIRMÉ alors que le plafond couvre aussi la reprise et tous les sites structurels du
                // gouverneur. La phrase ne se dit que si la décision de la session est SERVIE (`taken`) ; sinon, rien.
                string decisionDuJour = DitDeLaDecisionDuJour(DernierChargement);
                if (decisionDuJour != null) EcrireDit(pied, decisionDuJour, "", "");
                ConstruireGeste(pied, Lib("En confier une"), DecisionDejaPrise(), true, null);
                ConstruireRien(pied, "", Gras(Lib("{Une seule décision de structure par journée}, confier et reprendre comprises. Ce n’est pas une limite d’énergie\u00a0: c’est pour qu’une maison ne se redessine pas entièrement en un après-midi.")));
                return;
            }

            EcrireDitServi(pied, MafiaCleanCity.I18n.Libelle.Gabarit(
                "delegation.bloc.tant_que_vous_tenez_tout_rien_ne_se_fait_sans_vous_et_rien_ne_se_fait_pendant_que_vous_dormez",
                "Tant que vous tenez les quatre charges, {c’est à vous de trancher}."));

            TaskCategoryRowDto prete = PremierePrete(rangs);
            if (prete != null)
            {
                ConstruireGeste(pied, Lib("En confier une"), Lib("vous ne la ferez plus vous-même"), false,
                                () => AllerA(EtatEcran.Confier, prete.category_key));
            }
            else
            {
                // Le style ÉTEINT existe déjà dans la planche (m-77) : on le réemploie pour un
                // refus DIFFÉRENT, et on écrit lequel — un bouton gris sans raison est pire qu'un
                // bouton absent.
                ConstruireGeste(pied, Lib("En confier une"), Lib("aucune n’est encore prête"), true, null);
            }

            if (refusAffiche != null) ConstruireRien(pied, "", refusAffiche);   // ㉜ lot 3 : la phrase servie, sans « Refusé : » en dur
        }

        // ── m-74 — confier ───────────────────────────────────────────────────────────────────

        private void RendreConfier(TaskCategoryRowDto[] rangs)
        {
            EcrireTete(Lib("Confier une de vos charges"),
                       Lib("Vous ne la ferez plus. Quelqu’un d’autre la fera, à sa façon."));

            ConstruireJeton(zoneCentrale, JetonDisponible);
            foreach (TaskCategoryRowDto r in rangs) ConstruirePlaqueDeCharge(zoneCentrale, r, true);

            LieutenantRowDto candidat = CandidatCourant();
            TaskCategoryRowDto visee = Trouver(rangs, cleVisee);

            if (candidat == null)
            {
                // Le kit de départ en donne deux ; zéro reste possible et se dit.
                EcrireDitServi(pied, Lib("{Personne à qui la confier} — la maison n’a aucun lieutenant."));
                ConstruireGeste(pied, Lib("La lui confier"), Lib("aucun candidat"), true, null);
                return;
            }

            // La réplique de la maquette est de Salvatore ; le NOM vient du roster réel, jamais
            // d'un personnage écrit en dur. Toucher la réplique fait défiler les candidats — c'est
            // le seul choix de lieutenant que la planche laisse la place d'exprimer.
            EcrireDitNomme(pied, MafiaCleanCity.I18n.Libelle.Gabarit("delegation.bloc.donnez_moi_charge_je_m_en_occupe",
                    "{nom}\u00a0: «\u00a0Donnez-moi {charge}. Je m’en occupe, et vous ne verrez plus passer les commandes.\u00a0»   ▸ un autre",
                    new System.Collections.Generic.Dictionary<string, string>
                    { ["nom"] = candidat.name, ["charge"] = ChargeDansLaPhrase(visee) }),
                () => { candidatIndex++; AppliquerEtat(DernierChargement); });

            bool possible = visee != null && EstPrete(visee) && JetonDisponible && CodeServi(visee) && !visee.promotion_lock;
            ConstruireGeste(pied, Lib("La lui confier"),
                            possible ? VotreDecisionDuJour() : RaisonDuRefus(visee),
                            !possible,
                            possible ? (System.Action)(() => StartCoroutine(Confier(visee, candidat))) : null);

            if (refusAffiche != null) ConstruireRien(pied, "", refusAffiche);
        }

        // ── m-76 — reprendre ─────────────────────────────────────────────────────────────────

        private void RendreReprendre(TaskCategoryRowDto[] rangs)
        {
            TaskCategoryRowDto visee = Trouver(rangs, cleVisee);
            EcrireTete(Lib("Reprendre ") + ChargeDansLaPhrase(visee),
                       Lib("Voilà ce que ça coûterait. On vous le dit avant, pas après."));

            if (visee != null) ConstruirePlaqueDeCharge(zoneCentrale, visee, false);

            ConstruirePaveDesRegles(zoneCentrale);   // AVANT l'aperçu : la conséquence sans retour reste dans l'écran
            if (apercuCourant != null) ConstruireApercu(zoneCentrale, apercuCourant);
            else ConstruireNote(zoneCentrale, refusAffiche ?? Lib("On demande ce que ça coûterait…"));   // ㉜ lot 3 : le refus en mots

            ConstruireNote(zoneCentrale,
                Lib("Ceci est un avertissement, pas un mur\u00a0: le jeu vous laissera le faire."));

            EcrireDitNomme(pied, MafiaCleanCity.I18n.Libelle.Gabarit(
                "delegation.bloc.vous_pouvez_la_reprendre_il_ne_le_prendra_pas_bien_et_ce_qu_il_savait_faire_vous_devrez_le_reapprendre",
                "{nom}\u00a0: «\u00a0Vous pouvez la reprendre. Ce sera mal pris, et tout ce qui s’y était appris, il faudra le réapprendre.\u00a0»",
                new System.Collections.Generic.Dictionary<string, string> { ["nom"] = NomDuLieutenant(visee) }));

            bool verrou = visee != null && visee.promotion_lock;
            bool attente = apercuEnCours || EtatDesRegles == LectureDesRegles.EnCours;
            bool possible = visee != null && visee.delegation_state != "SELF" && JetonDisponible && CodeServi(visee) && !verrou && !attente;
            string precision;
            if (possible) precision = VotreDecisionDuJour();
            else if (verrou && JetonDisponible) precision = PhraseDeRaison("promotion_lock_active");
            else if (attente && JetonDisponible) precision = Lib("On demande ce que ça coûterait…");
            else precision = DecisionDejaPrise();
            ConstruireGeste(pied, Lib("La reprendre quand même"), precision, !possible,
                            possible ? (System.Action)(() => StartCoroutine(Reprendre(visee))) : null);
        }

        /// <summary>TD-2148 — les règles maison que la reprise rompra, dites avant le geste. Aucune règle rompue : aucun pavé. Lecture en
        /// échec, ou un `broken_by` hors contrat : on le DIT (la tête promet « avant, pas après »), et le geste reste possible.</summary>
        private void ConstruirePaveDesRegles(Transform parent)
        {
            bool echec = EtatDesRegles == LectureDesRegles.Echec;
            var noms = new System.Collections.Generic.List<string>();
            foreach (RegleMaisonDeRepriseDto r in reglesLues ?? new RegleMaisonDeRepriseDto[0])
            {
                if (r == null || !r.declared) continue;
                if (r.broken_by == "recall")
                    noms.Add(MafiaCleanCity.I18n.Libelle.Gabarit(r.name_i18n_key, null) ?? MafiaCleanCity.I18n.Repli.Etat(r.name_i18n_key));
                else if (r.broken_by != "nothing") echec = true;
            }
            if (noms.Count > 0)
            {
                // Deux clés LITTÉRALES, une phrase dite une fois : le serveur n'écrit qu'une violation, quel que soit le nombre de règles.
                string phrase;
                if (noms.Count == 1)
                    phrase = MafiaCleanCity.I18n.Libelle.Gabarit("reputation.regle.reprise_la_rompt",
                        "Reprendre une charge confiée va contre cette règle, à chaque fois. Qui la tenait vous en voudra pour de bon, et retirer la règle ensuite n’y changera rien.");
                else
                    phrase = MafiaCleanCity.I18n.Libelle.Gabarit("reputation.regle.reprise_les_rompt",
                        "Reprendre une charge confiée va contre ces règles, à chaque fois. Qui la tenait vous en voudra pour de bon, et retirer les règles ensuite n’y changera rien.");
                ConstruireRien(parent, string.Join("\n", noms), "\n" + phrase);
            }
            if (echec)
                ConstruireRien(parent, MafiaCleanCity.I18n.Libelle.De("reputation", "bloc", "règles données"),
                               " — " + MafiaCleanCity.I18n.Libelle.De("carnet", "bloc", "Pas de réponse"));
        }

        // ── m-78 — la réserve ────────────────────────────────────────────────────────────────

        private void RendreReserve()
        {
            EcrireTete("Ce qui n’est pas encore à confier",
                       "Huit autres charges existent dans le jeu. Personne ne les tient encore.");

            ConstruireTitronCliquable(zoneCentrale, "◂  EXISTENT, MAIS PERSONNE N’Y TOUCHE",
                                      () => AllerA(EtatEcran.Tableau));

            // ⛔ CES HUIT NE VIENNENT D'AUCUNE ROUTE, ET C'EST MESURÉ, PAS SUPPOSÉ.
            // `taskCategoryProjection` itère `TASK_CATEGORY_CATALOGUE.filter(e => e.live)` — les
            // RESERVED ne sont donc JAMAIS projetées, sur aucun compte. Les afficher exige une
            // copie côté client ; elle est déclarée comme telle dans `DelegationCatalogue`, avec
            // son ancre, et la maquette dit elle-même en toutes lettres que rien n'est derrière.
            // La planche n'en montre que six : on montre les huit, parce que le texte du bas parle
            // de huit et qu'un écran qui se contredit lui-même est pire qu'un écran qui déborde.
            foreach (var r in DelegationCatalogue.Reserve)
                ConstruirePlaqueGrise(zoneCentrale, r.cle, r.libelle, r.sous);

            EcrireDit(pied, "Huit charges existent dans le jeu et ", "personne n’y touche encore", ".");
            ConstruireRien(pied, "Elles existent, mais il n’y a rien derrière",
                " — ni pour les confier, ni même pour les voir bouger. Tant que c’est le cas, la "
                + "délégation ne porte que sur quatre choses.");
        }

        private void RendreEtatIndisponible()
        {
            Vider(zoneCentrale);
            Vider(pied);
            EcrireTete(Lib("Le tableau de service n’a pas répondu"),
                       Lib("On n’a pas pu lire ce que vous tenez. Rien n’a été changé."));
            // ㉜ lot 3 : la phrase servie du refus — `DerniereErreur` (anglais, diagnostic) reste un crochet de test, jamais un texte.
            ConstruireNote(zoneCentrale, phraseIndisponible ?? PhraseDeRefus(default));
        }

        // ═══ Gestes ══════════════════════════════════════════════════════════════════════════

        private IEnumerator Confier(TaskCategoryRowDto visee, LieutenantRowDto candidat)
        {
            refusAffiche = null;
            plafondAtteintParRefus = false;
            if (!CodeServi(visee)) yield break;
            int code = visee.category_id;
            DerniereCategorieDemandee = code;
            yield return client.PostMetaGraduation(token,
                new PostMetaGraduationBody { category_id = code, lieutenant_id = candidat.lieutenant_id },
                _ => { },
                PrendreLeRefus);
            yield return ApresLeGeste();
        }

        private IEnumerator Reprendre(TaskCategoryRowDto visee)
        {
            refusAffiche = null;
            plafondAtteintParRefus = false;
            if (!CodeServi(visee)) yield break;
            int code = visee.category_id;
            DerniereCategorieDemandee = code;
            yield return client.PostMetaRecall(token,
                new PostMetaRecallBody { category_id = code },
                _ => { },
                PrendreLeRefus);
            yield return ApresLeGeste();
        }

        /// <summary>Ouvre l'aperçu de reprise : c'est la SEULE transition d'état qui appelle le
        /// réseau, parce que les six lignes de m-76 ne sont dans aucun corps déjà chargé. L'aperçu et les règles maison partent
        /// ENSEMBLE (un seul délai d'attente) ; le geste reste éteint tant que l'une des deux est en cours.</summary>
        public IEnumerator OuvrirReprise(string cleCategorie)
        {
            cleVisee = cleCategorie;
            apercuCourant = null;
            refusAffiche = null;
            int numero = OublierLaReprise();
            EtatCourant = EtatEcran.Reprendre;

            // Décidé AVANT le premier rendu : le bouton naît éteint, sinon un appui pendant l'attente reprend sans l'avertissement.
            TaskCategoryRowDto ligne = Trouver(DernierChargement?.task_categories, cleCategorie);
            bool part = CodeServi(ligne);
            if (part) { apercuEnCours = true; EtatDesRegles = LectureDesRegles.EnCours; }
            AppliquerEtat(DernierChargement);
            if (!part) yield break;

            DerniereCategorieDemandee = ligne.category_id;
            StartCoroutine(LireLApercu(ligne.category_id, numero));
            StartCoroutine(LireLesRegles(numero));
            while (numero == numeroDeReprise && (apercuEnCours || EtatDesRegles == LectureDesRegles.EnCours)) yield return null;
        }

        private IEnumerator LireLApercu(int categoryId, int numero)
        {
            System.Func<string, int, System.Action<GetMetaRecallPreviewResponseDto>, System.Action<DelegationClient.Refus>, IEnumerator>
                lecture = client.GetMetaRecallPreview;
            yield return (LireApercuPourTest ?? lecture)(token, categoryId,
                dto =>
                {
                    if (numero != numeroDeReprise) return;
                    apercuCourant = dto; apercuEnCours = false; AppliquerEtat(DernierChargement);
                },
                refus =>
                {
                    if (numero != numeroDeReprise) return;   // AVANT `PrendreLeRefus`, qui publie le jeton partagé
                    PrendreLeRefus(refus); apercuEnCours = false; AppliquerEtat(DernierChargement);
                });
        }

        private IEnumerator LireLesRegles(int numero)
        {
            System.Func<string, System.Action<ReglesMaisonDeRepriseDto>, System.Action<DelegationClient.Refus>, IEnumerator>
                lecture = client.GetReglesMaison;
            yield return (LireReglesPourTest ?? lecture)(token,
                dto =>
                {
                    if (numero != numeroDeReprise) return;
                    reglesLues = dto.rules; EtatDesRegles = LectureDesRegles.Lue; AppliquerEtat(DernierChargement);
                },
                _ =>
                {
                    if (numero != numeroDeReprise) return;   // ni `refusAffiche` ni le jeton : seul le pavé le dit
                    EtatDesRegles = LectureDesRegles.Echec; AppliquerEtat(DernierChargement);
                });
        }

        /// <summary>㉜ lot 3 — après confier ou reprendre : relire le tableau, puis dire le refus s'il y en a eu un.
        /// ⛔ LE REFUS EST GARDÉ À TRAVERS LE RECHARGEMENT. `Charger()` remet `refusAffiche` à null dès sa première ligne : avant ce
        /// lot, un refus était donc EFFACÉ par le rechargement même qui suivait le geste, et l'écran repartait au tableau comme après
        /// un SUCCÈS — tout refus du serveur était avalé en silence (mesuré à la relecture, 23/09).
        /// Le plafond (409 STRUCTURAL_CAP_EXHAUSTED) mène au tableau « déjà tranché » (cadre 77), qui le dit lui-même.</summary>
        private IEnumerator ApresLeGeste()
        {
            string refus = refusAffiche;
            bool plafond = plafondAtteintParRefus;
            yield return Charger();
            // ㉜ lot 3b : après CHAQUE décision, le reste ENFORCÉ relu (`GET /v1/meta/pressure`, orchestrateur 23/09) — le plafond se
            // dit AVANT l'appui suivant, plus seulement par le 409. Une lecture en échec ne change rien (le serveur reste juge).
            yield return client.GetMetaPressure(token, PrendreLaPression, _ => { });
            refusAffiche = refus;
            // Succès, ou plafond : le tableau (le plafond s'y dit par le jeton éteint et le titre du cadre 77, pas par un pavé).
            if (refus == null || plafond) { refusAffiche = null; AllerA(EtatEcran.Tableau); yield break; }
            AppliquerEtat(DernierChargement);
        }

        private bool plafondAtteintParRefus;

        /// <summary>㉜ lot 3 — un refus du serveur, EN MOTS. La phrase vient de la clé SERVIE du refus (`user_facing_i18n_key`) ; le
        /// `message` anglais du serveur ne s'affiche plus jamais. Le 409 du PLAFOND (`STRUCTURAL_CAP_EXHAUSTED`, gouverneur de
        /// structure) publie le jeton DÉPENSÉ (`JetonDeStructure`, partagé avec ㉝ ㉞) : il s'éteint dès le refus, d'après le refus
        /// SERVI, jamais d'après un compteur local.
        /// Les trois `delegation.refus.*` de la table 44 se choisissent par `payload_vars.reason` (annoncé par le back le 23/09, déclaré
        /// ici) ; sans raison servie — c'est le cas aujourd'hui : le verrou et les deux autres sortent en `RESOURCE_STATE_CONFLICT` avec
        /// la même clé —, la phrase GÉNÉRIQUE servie de la clé du refus.</summary>
        private void PrendreLeRefus(DelegationClient.Refus refus)
        {
            if (EstLePlafond(refus))
            {
                plafondAtteintParRefus = true;
                JetonDeStructure.Publier(JetonDeStructure.Utilises, true);
                JetonDepenseConnu = true;
                JetonDepense = true;
            }
            refusAffiche = PhraseDeRefus(refus);
        }

        public static bool EstLePlafond(DelegationClient.Refus refus) => refus.code == "STRUCTURAL_CAP_EXHAUSTED";

        /// <summary>La phrase d'un refus : la clé servie du refus, sinon (pas de corps d'erreur : une panne de transport) la phrase de
        /// repli du client. Jamais `refus.message`, jamais une URL.</summary>
        public static string PhraseDeRefus(DelegationClient.Refus refus)
        {
            string parRaison = PhraseDeRaison(refus.raison);
            if (parRaison != null) return parRaison;
            string repli = Lib("Rien n’a été changé.");
            return string.IsNullOrEmpty(refus.cle) ? repli : MafiaCleanCity.I18n.Libelle.Gabarit(refus.cle, repli, refus.variables);
        }

        /// <summary>La raison SERVIE d'un 409 de la délégation → son mot (table 44, `delegation.refus.*`, servis). Raison absente ou
        /// inconnue ⇒ null : l'appelant dit la phrase générique servie, jamais la raison brute.</summary>
        public static string PhraseDeRaison(string raison)
        {
            switch (raison)
            {
                case "not_self": return MafiaCleanCity.I18n.Libelle.De("delegation", "refus", "la charge n’est plus à vous");
                case "not_delegated": return MafiaCleanCity.I18n.Libelle.De("delegation", "refus", "la charge n’est plus confiée");
                case "promotion_lock_active": return MafiaCleanCity.I18n.Libelle.De("delegation", "refus", "un changement est déjà en cours sur cette charge");
                case "no_actor": return MafiaCleanCity.I18n.Libelle.De("delegation", "refus", "personne ne peut encore la tenir à votre place");
                default: return null;
            }
        }

        /// <summary>⛔ Réservé aux tests (㉜ lot 3) : applique un refus FABRIQUÉ, exactement comme le chemin d'un geste.</summary>
        public void RefuserPourTest(DelegationClient.Refus refus)
        {
            refusAffiche = null;
            plafondAtteintParRefus = false;
            PrendreLeRefus(refus);
            if (plafondAtteintParRefus) { refusAffiche = null; AllerA(EtatEcran.Tableau); return; }
            if (DernierChargement != null) AppliquerEtat(DernierChargement);
        }

        // ═══ Lectures dérivées — chacune NOMMÉE, aucune ligne de logique dans le rendu ═══════

        /// <summary>⛔ « Pas connu » se rend DISPONIBLE, jamais épuisé. Un écran monté hors shell
        /// n'a aucune raison d'éteindre ses gestes, et le serveur reste le seul juge : s'il refuse,
        /// c'est son 409 qui l'écrit, pas une supposition du client.</summary>
        private bool JetonDisponible => !JetonDepenseConnu || !JetonDepense;

        /// <summary>`mastery_bucket == "ELIGIBLE"` — le prédicat du serveur, pas une approximation :
        /// la garde de `graduation.service.ts:225` évalue la MÊME fonction sur le MÊME score. Une charge `not_delegable` n'est
        /// jamais prête : personne ne la prendrait.</summary>
        private static bool EstPrete(TaskCategoryRowDto r) =>
            r != null && r.delegation_state == "SELF" && r.mastery_bucket == "ELIGIBLE" && !r.not_delegable;

        private static TaskCategoryRowDto PremierePrete(TaskCategoryRowDto[] rangs)
        {
            foreach (TaskCategoryRowDto r in rangs) if (EstPrete(r) && !r.promotion_lock) return r;
            return null;
        }

        /// <summary>㉜ lot 3b — le budget de structure SERVI par `task-categories` (déclaré, annoncé par le back) : relu à chaque
        /// chargement, il publie le jeton PARTAGÉ. Absent du corps (c'est le cas aujourd'hui) ⇒ rien ne change : le jeton reste celui
        /// de l'ouverture de session.</summary>
        private void PrendreLeBudgetServi(GetMetaTaskCategoriesResponseDto dto)
        {
            if (dto == null || !dto.StructuralDecisionsServi || dto.structural_decisions == null) return;
            // `used` n'est pas servi (R2.2, forme corrigée le 24/09) : le compte publié reste celui déjà connu, seul `cap_reached` décide.
            JetonDeStructure.Publier(JetonDeStructure.Utilises, dto.structural_decisions.cap_reached);
            JetonDepenseConnu = true;
            JetonDepense = dto.structural_decisions.cap_reached;
        }

        /// <summary>㉜ lot 3b — `GET /v1/meta/pressure` après une décision : `decisions_remaining == 0` ⇒ jeton DÉPENSÉ, publié pour
        /// ㉝ ㉞. ⛔ `decisions_this_session_display` n'est JAMAIS lu : c'est une cadence d'affichage, pas le budget enforcé.</summary>
        /// <summary>㉜ lot 4 — « Vous avez déjà confié {charge} aujourd’hui. » : seulement si le budget SERVI de `task-categories`
        /// (déclaré, annoncé par le back) porte une décision CONFIER (`TASK_RETIREMENT`, structural-decision-catalogue.ts:73) sur une
        /// charge nommée — la dernière de la session. Une reprise, un autre site structurel, ou un budget non servi ⇒ null : la table
        /// 44 n'a de phrase que pour « confié », et on n'affirme pas une décision qu'on n'a pas lue.</summary>
        public static string DitDeLaDecisionDuJour(GetMetaTaskCategoriesResponseDto dto)
        {
            if (dto == null || !dto.StructuralDecisionsServi || dto.structural_decisions?.taken == null) return null;
            DecisionDeSessionDto derniere = null;
            foreach (DecisionDeSessionDto d in dto.structural_decisions.taken)
                if (d != null) derniere = d;
            if (derniere == null || derniere.decision_type_key != "TASK_RETIREMENT" || string.IsNullOrEmpty(derniere.category_key)) return null;
            string charge = ChargeEnPhrase(derniere.category_key);
            if (charge == null) return null;
            var p = new System.Collections.Generic.Dictionary<string, string> { ["charge"] = charge };
            return MafiaCleanCity.I18n.Libelle.Gabarit("delegation.bloc.vous_avez_deja_confie_charge_aujourd_hui",
                "Vous avez déjà confié {charge} aujourd’hui.", p);
        }

        /// <summary>{charge} au milieu d'une phrase : la famille `delegation.charge_phrase.*` (table 56, tranché (d) : la casse est
        /// un MOT, rien n'est mis en minuscules dans le code). Hors domaine ⇒ null (l'appelant ne dit rien plutôt qu'une clé brute).</summary>
        public static string ChargeEnPhrase(string cle)
        {
            switch (cle)
            {
                case "ROUTE_ASSIGNMENT": return MafiaCleanCity.I18n.Libelle.ParValeur("delegation", "charge_phrase", "ROUTE_ASSIGNMENT", "les tournées");
                case "LIEUTENANT_HIRING": return MafiaCleanCity.I18n.Libelle.ParValeur("delegation", "charge_phrase", "LIEUTENANT_HIRING", "l’embauche");
                case "SUPPLY_SOURCING": return MafiaCleanCity.I18n.Libelle.ParValeur("delegation", "charge_phrase", "SUPPLY_SOURCING", "l’approvisionnement");
                case "HEAT_MANAGEMENT": return MafiaCleanCity.I18n.Libelle.ParValeur("delegation", "charge_phrase", "HEAT_MANAGEMENT", "la chaleur");
                default: return null;
            }
        }

        public void PrendreLaPression(GetMetaPressureResponseDto p)
        {
            if (p == null) return;
            bool depense = p.decisions_remaining <= 0;
            JetonDeStructure.Publier(JetonDeStructure.Utilises, depense);
            JetonDepenseConnu = true;
            JetonDepense = depense;
        }

        /// <summary>㉜ lot 1 — une ligne porte-t-elle un code SERVI ? (`category_id` > 0 : `JsonUtility` rend 0 pour un champ absent.)
        /// Sans code, aucune action ne part : envoyer 0, ou deviner un code, ferait agir le serveur sur la MAUVAISE charge.</summary>
        public static bool CodeServi(TaskCategoryRowDto r) => r != null && r.category_id > 0;

        private static TaskCategoryRowDto Trouver(TaskCategoryRowDto[] rangs, string cle)
        {
            if (rangs == null || cle == null) return null;
            foreach (TaskCategoryRowDto r in rangs) if (r != null && r.category_key == cle) return r;
            return null;
        }

        private string RaisonDuRefus(TaskCategoryRowDto visee)
        {
            if (!JetonDisponible) return DecisionDejaPrise();
            if (visee == null) return Lib("aucune charge visée");
            if (visee.delegation_state != "SELF") return Lib("déjà confiée");
            if (visee.not_delegable) return Lib("vous la faites");   // avant le verrou : lui passera, pas ceci
            if (visee.promotion_lock) return PhraseDeRaison("promotion_lock_active");   // ㉜ lot 3b : le verrou, dit AVANT l'appui
            return DelegationResolvers.PhraseDeMaitrise(visee.mastery_bucket);
        }

        private LieutenantRowDto CandidatCourant()
        {
            LieutenantRowDto[] l = DernierRoster != null ? DernierRoster.lieutenants : null;
            if (l == null || l.Length == 0) return null;
            return l[((candidatIndex % l.Length) + l.Length) % l.Length];
        }

        /// <summary>Le nom lisible derrière un `delegated_lieutenant_ref`, qui est un UUID.
        /// Repli NOMMÉ (« quelqu'un ») quand le roster ne le contient pas : on n'affiche jamais un
        /// UUID à un joueur, et on n'invente jamais un nom qu'aucune route n'a servi.</summary>
        private string NomDuLieutenant(TaskCategoryRowDto r)
        {
            if (r == null || string.IsNullOrEmpty(r.delegated_lieutenant_ref)) return Lib("Quelqu’un");
            LieutenantRowDto[] l = DernierRoster != null ? DernierRoster.lieutenants : null;
            if (l != null)
                foreach (LieutenantRowDto x in l)
                    if (x != null && x.lieutenant_id == r.delegated_lieutenant_ref) return x.name;
            return Lib("Quelqu’un");
        }

        private static string DecisionDejaPrise() =>
            MafiaCleanCity.I18n.Libelle.Gabarit("delegation.bloc.plus_de_decision_aujourd_hui", "décision de structure déjà prise");

        private static string VotreDecisionDuJour() =>
            MafiaCleanCity.I18n.Libelle.Gabarit("delegation.bloc.c_est_votre_decision_du_jour", "votre décision de structure du jour");

        /// <summary>La charge visée au milieu d'une phrase : la famille servie, jamais un titre mis en minuscules.</summary>
        private static string ChargeDansLaPhrase(TaskCategoryRowDto visee) =>
            (visee != null ? ChargeEnPhrase(visee.category_key) : null) ?? Lib("cette charge");

        private static string LibelleDeCharge(string cle) => DelegationCatalogue.LibellePour(cle);

        // ═══ Construction de la mise en page ═════════════════════════════════════════════════

        private void BuildLayout()
        {
            Canvas canvas = MafiaCleanCity.Shell.CanvasRacine.Resoudre(transform, mountParent);
            // ⛔ SOUS L'HÔTE, PAS SOUS `mountParent` — voir `SetMountParent`. Monté dans le shell,
            // `transform` EST déjà l'enfant de `ContentSlot` que le shell gouverne : y bâtir garde
            // l'écran d'un seul tenant, mesurable et déplaçable en un geste. Hors shell (test
            // isolé), l'hôte n'est sous aucun canvas : on retombe alors sur le canvas découvert,
            // comportement identique à celui d'avant ce correctif.
            Transform root = mountParent != null ? transform : canvas.transform;

            // La racine PLEIN ÉCRAN — jamais un panneau intermédiaire : c'est elle qui sert de
            // référence d'échelle à `Px()` (un conteneur plus étroit diviserait TOUTE la mise à
            // l'échelle par un facteur muet).
            GameObject racine = NouveauUI("DelegationRoot", root);
            racinePleinEcran = (RectTransform)racine.transform;
            Etirer(racinePleinEcran);
            // LE DÉCOR DE SCÈNE (CLIENT-2, design `Tools/decor-de-scene-2026-10-07/DESIGN.md`) : la scène du district à 0,25, le voile,
            // et le support B de `.serv6` — `linear-gradient(180deg,#1d2229,#161a20 58%,#121519)`, UN dégradé à 3 arrêts, le genou à
            // 58 % exact (les deux bandes `FondHaut`/`FondBas` qui le peignaient à la main sont retirées) — DÉCLARÉS au catalogue.
            DecorPose decor = DecorDeScene.Poser(racine.transform, DecorsDeScene.Delegation);


            // ⛔ L'ÉCHELLE AVANT TOUT — un RectTransform qui vient d'être étiré n'a PAS encore son
            // `rect` résolu, et `Px()` le lit dès la première constante convertie. Une largeur de
            // canvas de 640 au lieu de 1280 ne ressemble pas à un bug : elle ressemble à un écran
            // sobre. On le DIT plutôt que de le corriger en silence.
            Canvas.ForceUpdateCanvases();
            float largeurLue = racinePleinEcran.rect.width;
            if (largeurLue < EchelleMaquette.LargeurCanvasParDefaut * 0.9f)
            {
                Debug.LogWarning($"[ECHELLE ㉜] racine non résolue : rect.width={largeurLue:F0} < "
                                 + $"{EchelleMaquette.LargeurCanvasParDefaut:F0} attendu. Toutes les "
                                 + "conversions px CSS de cet écran seront proportionnellement fausses.");
            }

            // ⛔⛔ LE CADRE REMPLIT L'ESPACE ENTRE LES DEUX BARRES — il n'est PAS une carte de
            // hauteur fixe, et la première capture a tranché entre les deux lectures.
            // La maquette écrit `service(..., H=462)`, ce qui invite à figer 462 px CSS. Mais 462
            // n'est pas une hauteur CHOISIE : c'est TOUT ce qui reste sous le chrome dans le
            // téléphone de la maquette (300 × 17,5/9 = 583 CSS, moins 121 de chrome = 462). Le
            // nombre décrit un RESTE, pas une carte — et un reste ne se recopie pas d'un rapport
            // d'aspect à un autre.
            // ⇒ Figé, il laissait **285 px de fond NU entre le pied et le dock** sur 2400 (11,9 %
            //   de la hauteur, mesuré sur la capture). Dans la maquette il n'y a AUCUNE bande de
            //   ce genre : le pied touche le bas du cadre. Un bandeau mort au-dessus du dock ne se
            //   lit pas comme une respiration, il se lit comme un écran qui n'a pas fini.
            // ⇒ La CSS le disait déjà : `.serv6{height:100%}` et `.sv-body{flex:1}`. Le bloc qui
            //   absorbe la différence est le CORPS, jamais le cadre. On étire donc entre les deux
            //   insets publiés par le shell, et le `flexibleHeight` de la zone centrale fait le
            //   reste — c'est exactement le mécanisme du flex de la maquette.
            // ⚠️ Hors shell, les insets valent 0 et le cadre remplit tout : le comportement d'avant
            //   que ces champs existent.
            GameObject corpsGo = NouveauUI("Corps", racine.transform);
            corps = (RectTransform)corpsGo.transform;
            corps.anchorMin = Vector2.zero;
            corps.anchorMax = Vector2.one;
            corps.pivot = new Vector2(0.5f, 0.5f);
            corps.offsetMin = new Vector2(0f, ShellChrome.BottomInsetPx);
            corps.offsetMax = Vector2.zero;   // le haut : la pile commence sous la bande de scène (ReserverLaBande, §5.6 du design)

            // `.serv6{display:flex;flex-direction:column}` — tête et bas à leur hauteur de
            // contenu, le corps prend le reste. `childForceExpandHeight=false` + un
            // `flexibleHeight=1` sur la seule zone centrale reproduit exactement `flex:1`.
            VerticalLayoutGroup pile = corpsGo.AddComponent<VerticalLayoutGroup>();
            pile.spacing = 0f;
            pile.padding = new RectOffset(0, 0, 0, 0);
            pile.childControlWidth = true;  pile.childControlHeight = true;
            pile.childForceExpandWidth = true; pile.childForceExpandHeight = false;
            // §5.6 du design : la tête commence SOUS max(barre, bande de scène 21 %), comme `.serv6` sous la scène de la maquette.
            DecorDeScene.ReserverLaBande(pile, decor, 0f);
            decorPose = decor;
            pileCorps = pile;

            tete = ConstruireTete(corpsGo.transform);
            zoneCentrale = ConstruireZoneCentrale(corpsGo.transform);
            pied = ConstruirePied(corpsGo.transform);
        }

        /// <summary>`.sv-tete{flex:none;padding:11px 13px 9px;border-bottom:1px solid #333c46;
        /// background:#1b2027}`.</summary>
        private RectTransform ConstruireTete(Transform parent)
        {
            GameObject go = NouveauUI("Tete", parent);
            AjouterFond(go, DelegationResolvers.TeteFond);
            AjouterFiletBas(go, DelegationResolvers.TeteFilet, CssFilet);

            VerticalLayoutGroup v = go.AddComponent<VerticalLayoutGroup>();
            v.padding = new RectOffset(PxTrait(CssMargeH + CssBordTel), PxTrait(CssMargeH + CssBordTel),
                                       PxTrait(CssTetePadHaut), PxTrait(CssTetePadBas + CssFilet));   // + border-bottom
            v.spacing = Px(CssTeteEcart);
            v.childControlWidth = true;  v.childControlHeight = true;
            v.childForceExpandWidth = true; v.childForceExpandHeight = false;

            titreTete = NouveauTexte(go.transform, "Titre", "", Px(CssTeteTitre),
                                     DelegationResolvers.TitreVif, DesignTokens.Current.hudSerifFont);
            titreTete.fontStyle = FontStyles.Bold;
            titreTete.characterSpacing = 2.5f;   // .sv-tete h3{letter-spacing:.3px} sur 12px
            sousTitreTete = NouveauTexte(go.transform, "SousTitre", "", Px(CssTeteSous),
                                         DelegationResolvers.Muet, DesignTokens.Current.primaryFont);
            Interligne(sousTitreTete, InterligneTeteSous);
            float demi = DemiInterligne(sousTitreTete, InterligneTeteSous);
            sousTitreTete.margin = new Vector4(0f, demi, 0f, demi);
            return (RectTransform)go.transform;
        }

        /// <summary>`.dm-body{flex:1;min-height:0;overflow:hidden}` — et les TROIS morceaux comptent.
        ///
        /// ⛔⛔ `overflow:hidden` N'ÉTAIT PAS IMPLÉMENTÉ, ET LA CAPTURE L'A DIT. Avec 17 sites, la
        /// liste réclamait sa hauteur de contenu : le groupe vertical parent la lui accordait,
        /// l'écran DÉBORDAIT sous le dock, et la tête se faisait écraser — titre et sous-titre
        /// superposés. Rien dans le code ne bornait la zone ; `min-height:0` seul ne borne pas,
        /// il autorise seulement à rétrécir.
        /// ⇒ Trois gestes, un par morceau de la CSS, et aucun n'est facultatif :
        ///   · `preferredHeight = 0` — la zone ne RÉCLAME rien. Sans ça elle demande la hauteur de
        ///     ses 17 enfants et le parent la sert avant de servir la tête et le pied.
        ///   · `flexibleHeight = 1` — elle prend ce qui RESTE, et rien de plus. C'est `flex:1`.
        ///   · `RectMask2D` — elle COUPE ce qui dépasse. C'est `overflow:hidden`, et c'est la seule
        ///     des trois qui empêche un enfant de dessiner par-dessus le dock.
        /// ⚠️ Et comme couper sans donner accès au reste rendrait des sites INJOIGNABLES, la zone
        ///   est aussi un `ScrollRect` vertical. La maquette ne le montre pas parce qu'elle n'a
        ///   jamais eu que quatre rangées ; le monde réel en a dix-sept. *Une maquette dessine un
        ///   cas, pas une borne.*
        /// ⇒ `zoneCentrale` est le CONTENU (ce qui défile), pas la fenêtre : tous les blocs
        ///   continuent de s'y parenter sans rien savoir du défilement.</summary>
        private RectTransform ConstruireZoneCentrale(Transform parent)
        {
            GameObject fenetre = NouveauUI("Corps", parent);
            LayoutElement le = fenetre.AddComponent<LayoutElement>();
            le.flexibleHeight = 1f;
            le.minHeight = 0f;
            le.preferredHeight = 0f;
            fenetre.AddComponent<RectMask2D>();
            ScrollRect sr = fenetre.AddComponent<ScrollRect>();
            sr.horizontal = false;
            sr.vertical = true;
            sr.movementType = ScrollRect.MovementType.Clamped;
            sr.scrollSensitivity = 40f;

            GameObject contenu = NouveauUI("Contenu", fenetre.transform);
            RectTransform rtc = (RectTransform)contenu.transform;
            rtc.anchorMin = new Vector2(0f, 1f);
            rtc.anchorMax = new Vector2(1f, 1f);
            rtc.pivot = new Vector2(0.5f, 1f);
            rtc.offsetMin = Vector2.zero;
            rtc.offsetMax = Vector2.zero;
            sr.viewport = (RectTransform)fenetre.transform;
            sr.content = rtc;
            ListeDefilante.Indiquer(sr, DesignTokens.Current.surfaceBase);   // cause 7 (f2) : fondu en fin de course + ascenseur — un ScrollRect sans indice cache du contenu

            VerticalLayoutGroup v = contenu.AddComponent<VerticalLayoutGroup>();
            v.padding = new RectOffset(PxTrait(CssMargeH + CssBordTel), PxTrait(CssMargeH + CssBordTel), PxTrait(CssBodyPadHaut),
                                       PxTrait(CssPlaqueBas));   // .sv-plaque{margin-bottom} : la dernière aussi
            v.spacing = Px(CssPlaqueBas);
            v.childAlignment = TextAnchor.UpperCenter;
            v.childControlWidth = true; v.childControlHeight = true;
            v.childForceExpandWidth = true; v.childForceExpandHeight = false;
            // Le contenu se dimensionne sur ses enfants — c'est ce qui donne au ScrollRect une
            // course à parcourir. Sans lui, la zone couperait et il n'y aurait rien à faire défiler.
            ContentSizeFitter csf = contenu.AddComponent<ContentSizeFitter>();
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            return rtc;
        }

        /// <summary>`.sv-bas{flex:none;background:#141a21;border-top:2px solid #2c3640;
        /// padding:9px 13px 15px}`.</summary>
        private RectTransform ConstruirePied(Transform parent)
        {
            GameObject go = NouveauUI("Bas", parent);
            AjouterFond(go, DelegationResolvers.BasFond);
            AjouterFiletHaut(go, DelegationResolvers.BasFilet, CssFiletEpais);

            VerticalLayoutGroup v = go.AddComponent<VerticalLayoutGroup>();
            v.padding = new RectOffset(PxTrait(CssMargeH + CssBordTel), PxTrait(CssMargeH + CssBordTel),
                                       PxTrait(CssBasPadHaut) + Mathf.FloorToInt(Px(CssFiletEpais)),   // + border-top
                                       PxTrait(CssBasPadBas));
            v.spacing = Px(CssGesteHaut);
            v.childControlWidth = true;  v.childControlHeight = true;
            v.childForceExpandWidth = true; v.childForceExpandHeight = false;
            return (RectTransform)go.transform;
        }

        // ═══ Les blocs de la planche ═════════════════════════════════════════════════════════

        private void EcrireTete(string titre, string sous)
        {
            if (titreTete != null) titreTete.text = titre;
            if (sousTitreTete != null) sousTitreTete.text = sous;
        }

        /// <summary>`.sv-jeton` — le rond, la phrase, et la précision à droite. Deux styles :
        /// disponible (or sur brun) et dépensé (`.use`, brun éteint sur rouge sombre).</summary>
        private void ConstruireJeton(Transform parent, bool disponible)
        {
            GameObject go = NouveauUI("Jeton", parent);
            AjouterPlaqueArrondie(go, disponible ? DelegationResolvers.JetonFond : DelegationResolvers.JetonFondUse,
                                  disponible ? DelegationResolvers.JetonBord : DelegationResolvers.JetonBordUse,
                                  CssRayonMoyen);

            HorizontalLayoutGroup h = go.AddComponent<HorizontalLayoutGroup>();
            h.padding = new RectOffset(PxTrait(CssJetonPadX + CssFilet), PxTrait(CssJetonPadX + CssFilet),
                                       PxTrait(CssJetonPadY + CssFilet), PxTrait(CssJetonPadY + CssFilet));
            h.spacing = Px(CssJetonEcart);
            h.childAlignment = TextAnchor.MiddleLeft;
            h.childControlWidth = true;  h.childControlHeight = true;
            h.childForceExpandWidth = false; h.childForceExpandHeight = false;

            GameObject rond = NouveauUI("Rond", go.transform);
            Image disque = AjouterImage(rond);
            disque.sprite = ProceduralUI.RadialDisc(32, Color.white, Color.white);
            disque.color = disponible ? DelegationResolvers.Or : DelegationResolvers.JetonRondUse;
            disque.raycastTarget = false;
            // ⛔⛔ `preferredWidth` NE SUFFIT PAS — MESURÉ SUR LA PREMIÈRE CAPTURE : le rond rendait
            // **39 × 54 px** là où 16 px CSS à 3,6× en imposent 58 × 58. Ratio h/l = 1,385 : une
            // ELLIPSE d'or, exactement la classe que ⑲ a déjà payée sur ses pastilles.
            // Le mécanisme : un `HorizontalLayoutGroup` dont la somme des largeurs préférées
            // dépasse sa propre largeur RÉTRÉCIT ses enfants vers leur `minWidth` — qui vaut ZÉRO
            // par défaut. `preferredWidth` est un SOUHAIT, `minWidth` est un PLANCHER, et seul le
            // plancher tient quand la place manque. La hauteur, elle, n'était disputée par
            // personne : d'où une compression sur UN SEUL AXE, et donc un cercle devenu ovale.
            // ⇒ *Un défaut qui n'apparaît que sur un axe désigne une contrainte de layout, pas une
            //   erreur de valeur* — les deux nombres écrits étaient justes.
            LayoutElement leRond = rond.AddComponent<LayoutElement>();
            leRond.preferredWidth = Px(CssJetonRond); leRond.preferredHeight = Px(CssJetonRond);
            leRond.minWidth = Px(CssJetonRond); leRond.minHeight = Px(CssJetonRond);
            leRond.flexibleWidth = 0f; leRond.flexibleHeight = 0f;
            GameObject anneau = NouveauUI("Anneau", rond.transform);
            Etirer((RectTransform)anneau.transform);
            Image bord = AjouterImage(anneau);
            bord.sprite = ProceduralUI.Ring(32, 4f, Color.white);
            bord.color = disponible ? DelegationResolvers.OrSombre : DelegationResolvers.JetonBordUse;
            bord.raycastTarget = false;

            TextMeshProUGUI titre = NouveauTexte(go.transform, "Phrase",
                disponible ? Lib("Une décision de structure aujourd’hui")
                    : MafiaCleanCity.I18n.Libelle.Gabarit("delegation.bloc.decision_deja_prise_aujourd_hui", "Décision de structure déjà prise"),
                Px(CssJetonTitre),
                disponible ? DelegationResolvers.Or : DelegationResolvers.JetonEncreUse,
                DesignTokens.Current.primaryFont);
            titre.fontStyle = FontStyles.Bold;
            Interligne(titre, InterligneJetonTitre);
            // `flex:1` = base 0 : le titre prend ce que la précision laisse, il ne le lui dispute pas.
            LayoutElement leTitre = titre.GetComponent<LayoutElement>();
            leTitre.preferredWidth = 0f;
            leTitre.flexibleWidth = 1f;

            TextMeshProUGUI sous = NouveauTexte(go.transform, "Precision",
                disponible ? Lib("confier ou reprendre — pas les deux") : Lib("la prochaine sera pour demain"),
                Px(CssJetonSous), DelegationResolvers.OrMuet, DesignTokens.Current.primaryFont);
            sous.alignment = TextAlignmentOptions.Right;
            // `.sv-jeton i{flex:none;max-width:52%}` — sa largeur NATURELLE, plafonnée à 52 % du contenu du jeton, et jamais
            // rétrécie (`minWidth`) : sans plancher le groupe la comprime et la coupe en deux lignes.
            LayoutElement leSous = sous.GetComponent<LayoutElement>();
            float contenuJeton = Px(EchelleMaquette.LargeurEcransBrennar6 - 2f * (CssMargeH + CssBordTel))
                                 - 2f * PxTrait(CssJetonPadX + CssFilet);
            float largeurSous = Mathf.Min(Mathf.Ceil(sous.GetPreferredValues(sous.text).x), contenuJeton * 0.52f);
            leSous.flexibleWidth = 0f;
            leSous.minWidth = largeurSous;
            leSous.preferredWidth = largeurSous;

            // `.sv-jeton{margin-bottom:10px}` — l'espaceur est lui-même un élément de la pile : elle pose son écart (5, celui
            // des plaques) AVANT et APRÈS lui.
            Espaceur(parent, CssJetonBas - 2f * CssPlaqueBas);
        }

        /// <summary>Une plaque du tableau : filet vertical, nom + sous-titre, et à droite qui la
        /// tient. `viseeActive` allume le liseret `.viser` sur la charge ciblée (m-74).</summary>
        private void ConstruirePlaqueDeCharge(Transform parent, TaskCategoryRowDto r, bool viseeActive)
        {
            if (r == null) return;
            bool confiee = r.delegation_state != "SELF";
            bool visee = viseeActive && r.category_key == cleVisee;

            GameObject go = NouveauUI("Plaque_" + r.category_key, parent);
            Color bordure = visee ? DelegationResolvers.OrSombre
                          : confiee ? DelegationResolvers.JetonBord : DelegationResolvers.PlaqueBord;
            AjouterPlaqueArrondie(go, Color.white, bordure, CssRayonPetit);
            DegradeDePlaque degrade = go.AddComponent<DegradeDePlaque>();
            degrade.haut = confiee ? DelegationResolvers.PlaqueConfieeHaut : DelegationResolvers.PlaqueHaut;
            degrade.bas  = confiee ? DelegationResolvers.PlaqueConfieeBas  : DelegationResolvers.PlaqueBas;

            LayoutElement le = go.AddComponent<LayoutElement>();
            le.preferredHeight = Px(CssPlaqueHaut);
            le.minHeight = Px(CssPlaqueHaut);

            HorizontalLayoutGroup h = go.AddComponent<HorizontalLayoutGroup>();
            h.padding = new RectOffset(PxTrait(CssPlaquePadX + CssFilet), PxTrait(CssPlaquePadX + CssFilet),
                                       PxTrait(CssPlaquePadY), PxTrait(CssPlaquePadY));
            h.spacing = Px(CssPlaqueEcart);
            h.childAlignment = TextAnchor.MiddleLeft;
            h.childControlWidth = true;  h.childControlHeight = true;
            h.childForceExpandWidth = false; h.childForceExpandHeight = false;

            GameObject cro = NouveauUI("Cro", go.transform);
            Image croImg = AjouterImage(cro);
            croImg.sprite = ProceduralUI.RoundedRectMask(PxTrait(CssRayonPetit));
            croImg.type = Image.Type.Sliced;
            croImg.color = confiee ? DelegationResolvers.OrSombre : DelegationResolvers.CroLibre;
            croImg.raycastTarget = false;
            LayoutElement leCro = cro.AddComponent<LayoutElement>();
            leCro.preferredWidth = Px(CssCroLarg); leCro.preferredHeight = Px(CssCroHaut);
            // Même plancher que le rond du jeton, et pour le même mécanisme : sans `minWidth`,
            // ce filet se fait rétrécir dès que la ligne est serrée. Ici il ne l'était pas encore —
            // on ferme la CLASSE plutôt que l'instance qu'on a vue.
            leCro.minWidth = Px(CssCroLarg); leCro.minHeight = Px(CssCroHaut);
            leCro.flexibleWidth = 0f; leCro.flexibleHeight = 0f;

            GameObject q = NouveauUI("Q", go.transform);
            VerticalLayoutGroup vq = q.AddComponent<VerticalLayoutGroup>();
            vq.spacing = Px(2f);
            vq.childAlignment = TextAnchor.MiddleLeft;
            vq.childControlWidth = true;  vq.childControlHeight = true;
            vq.childForceExpandWidth = true; vq.childForceExpandHeight = false;
            q.AddComponent<LayoutElement>().flexibleWidth = 1f;
            TextMeshProUGUI nom = NouveauTexte(q.transform, "Nom", LibelleDeCharge(r.category_key), Px(CssPlaqueTitre),
                                               DelegationResolvers.TitreVif, DesignTokens.Current.hudSerifFont);
            nom.fontStyle = FontStyles.Bold;
            nom.textPreprocessor = CrenageDeLApostrophe.Instance;
            NouveauTexte(q.transform, "Sous", DelegationCatalogue.SousTitrePour(r.category_key),
                         Px(CssPlaqueSous), DelegationResolvers.Muet, DesignTokens.Current.primaryFont);

            GameObject tenu = NouveauUI("Tenu", go.transform);
            VerticalLayoutGroup vt = tenu.AddComponent<VerticalLayoutGroup>();
            vt.spacing = Px(2f);
            vt.childAlignment = TextAnchor.MiddleRight;
            vt.childControlWidth = true;  vt.childControlHeight = true;
            vt.childForceExpandWidth = true; vt.childForceExpandHeight = false;
            tenu.AddComponent<LayoutElement>().flexibleWidth = 0f;

            TextMeshProUGUI qui = NouveauTexte(tenu.transform, "Qui",
                confiee ? NomDuLieutenant(r) : Lib("vous"), Px(CssTenuTitre),
                confiee ? DelegationResolvers.OrPale : DelegationResolvers.Cyan,
                DesignTokens.Current.primaryFont);
            qui.fontStyle = FontStyles.Bold;
            qui.alignment = TextAlignmentOptions.Right;

            // ⛔ ICI VIT LE SEUL ÉCART ASSUMÉ AVEC LA PLANCHE — voir l'en-tête de la classe.
            // La maquette écrit « depuis 6 jours » (confiée) et « vous la faites » (libre) : deux
            // constantes. On y met ce que le corps SERT réellement.
            TextMeshProUGUI etat = NouveauTexte(tenu.transform, "Etat", SousLigneDePlaque(r),
                Px(CssTenuSous), DelegationResolvers.Muet, DesignTokens.Current.primaryFont);
            etat.alignment = TextAlignmentOptions.Right;

            // Une plaque se touche : confiée elle ouvre l'aperçu de reprise (m-76), prête elle
            // ouvre le cadre « confier » (m-74). Une plaque ni l'une ni l'autre reste inerte —
            // un bouton qui ne fait rien apprend au joueur à ne plus appuyer.
            if (confiee) RendreCliquable(go, () => StartCoroutine(OuvrirReprise(r.category_key)));
            else if (EstPrete(r) && JetonDisponible) RendreCliquable(go, () => AllerA(EtatEcran.Confier, r.category_key));
        }

        /// <summary>La sous-ligne de droite, entièrement dérivée du corps servi.</summary>
        private static string SousLigneDePlaque(TaskCategoryRowDto r)
        {
            if (r.delegation_state != "SELF")
            {
                if (r.recovery) return Lib("il rattrape encore");
                if (r.recall_scar) return MafiaCleanCity.I18n.Libelle.Gabarit("delegation.bloc.repris_une_fois_deja", "reprise une fois déjà");
                return Lib("il la tient");
            }
            if (r.not_delegable) return Lib("vous la faites");   // ni maîtrise ni cicatrice : rien à annoncer
            if (r.recall_scar) return Lib("vous l’avez reprise");
            if (r.recovery) return Lib("vous rattrapez encore");
            return DelegationResolvers.PhraseDeMaitrise(r.mastery_bucket);
        }

        /// <summary>`.sv-plaque.gris{opacity:.5}` — une charge de la réserve : pas de tenant, pas
        /// de geste, et le texte le dit.</summary>
        private void ConstruirePlaqueGrise(Transform parent, string idStable, string libelle, string sous)
        {
            GameObject go = NouveauUI("Reserve_" + idStable, parent);
            AjouterPlaqueArrondie(go, DelegationResolvers.PlaqueFondGrise,
                                  DelegationResolvers.PlaqueBordGrise, CssRayonPetit);
            LayoutElement le = go.AddComponent<LayoutElement>();
            le.preferredHeight = Px(CssPlaqueHaut); le.minHeight = Px(CssPlaqueHaut);

            HorizontalLayoutGroup h = go.AddComponent<HorizontalLayoutGroup>();
            h.padding = new RectOffset(PxTrait(CssPlaquePadX), PxTrait(CssPlaquePadX),
                                       PxTrait(CssPlaquePadY), PxTrait(CssPlaquePadY));
            h.spacing = Px(CssPlaqueEcart);
            h.childAlignment = TextAnchor.MiddleLeft;
            h.childControlWidth = true;  h.childControlHeight = true;
            h.childForceExpandWidth = false; h.childForceExpandHeight = false;

            GameObject cro = NouveauUI("Cro", go.transform);
            Image croImg = AjouterImage(cro);
            croImg.sprite = ProceduralUI.RoundedRectMask(PxTrait(CssRayonPetit));
            croImg.type = Image.Type.Sliced;
            croImg.color = DelegationResolvers.CroGris;
            croImg.raycastTarget = false;
            LayoutElement leCro = cro.AddComponent<LayoutElement>();
            leCro.preferredWidth = Px(CssCroLarg); leCro.preferredHeight = Px(CssCroHaut);
            // Même plancher que le rond du jeton, et pour le même mécanisme : sans `minWidth`,
            // ce filet se fait rétrécir dès que la ligne est serrée. Ici il ne l'était pas encore —
            // on ferme la CLASSE plutôt que l'instance qu'on a vue.
            leCro.minWidth = Px(CssCroLarg); leCro.minHeight = Px(CssCroHaut);
            leCro.flexibleWidth = 0f; leCro.flexibleHeight = 0f;

            GameObject q = NouveauUI("Q", go.transform);
            VerticalLayoutGroup vq = q.AddComponent<VerticalLayoutGroup>();
            vq.spacing = Px(2f);
            vq.childAlignment = TextAnchor.MiddleLeft;
            vq.childControlWidth = true; vq.childControlHeight = true;
            vq.childForceExpandWidth = true; vq.childForceExpandHeight = false;
            q.AddComponent<LayoutElement>().flexibleWidth = 1f;
            NouveauTexte(q.transform, "Nom", libelle, Px(CssPlaqueTitre),
                         DelegationResolvers.TitreEteint, DesignTokens.Current.hudSerifFont)
                .fontStyle = FontStyles.Bold;
            NouveauTexte(q.transform, "Sous", sous, Px(CssPlaqueSous),
                         DelegationResolvers.MuetEteint, DesignTokens.Current.primaryFont);

            GameObject tenu = NouveauUI("Tenu", go.transform);
            VerticalLayoutGroup vt = tenu.AddComponent<VerticalLayoutGroup>();
            vt.spacing = Px(2f);
            vt.childAlignment = TextAnchor.MiddleRight;
            vt.childControlWidth = true; vt.childControlHeight = true;
            vt.childForceExpandWidth = true; vt.childForceExpandHeight = false;
            tenu.AddComponent<LayoutElement>().flexibleWidth = 0f;
            TextMeshProUGUI tiret = NouveauTexte(tenu.transform, "Tiret", "—", Px(CssTenuTitre),
                                                 DelegationResolvers.OrMuet, DesignTokens.Current.primaryFont);
            tiret.alignment = TextAlignmentOptions.Right;
            TextMeshProUGUI rien = NouveauTexte(tenu.transform, "Rien", Lib("rien derrière"), Px(CssTenuSous),
                                                DelegationResolvers.MuetEteint, DesignTokens.Current.primaryFont);
            rien.alignment = TextAlignmentOptions.Right;
        }

        /// <summary>`.sv-apercu` — les six lignes de l'aperçu de reprise, dans l'ordre exact de
        /// la maquette. Chaque libellé est fixe ; chaque valeur vient d'un champ du corps.</summary>
        private void ConstruireApercu(Transform parent, GetMetaRecallPreviewResponseDto p)
        {
            GameObject go = NouveauUI("Apercu", parent);
            AjouterPlaqueArrondie(go, DelegationResolvers.ApercuFond,
                                  DelegationResolvers.ApercuBord, CssRayonMoyen);
            VerticalLayoutGroup v = go.AddComponent<VerticalLayoutGroup>();
            v.padding = new RectOffset(PxTrait(CssApercuPadX), PxTrait(CssApercuPadX),
                                       PxTrait(CssApercuPadY), PxTrait(CssApercuPadY));
            v.spacing = 0f;
            v.childControlWidth = true;  v.childControlHeight = true;
            v.childForceExpandWidth = true; v.childForceExpandHeight = false;

            TextMeshProUGUI h4 = NouveauTexte(go.transform, "Titre", Lib("Si vous reprenez maintenant"),
                Px(CssApercuTitre), DelegationResolvers.TitreVif, DesignTokens.Current.hudSerifFont);
            h4.fontStyle = FontStyles.Bold;
            h4.margin = new Vector4(0f, 0f, 0f, Px(CssApercuTitreBas));

            LigneApercu(go.transform, "ce_qu_il_a_appris",
                        MafiaCleanCity.I18n.Libelle.Gabarit("delegation.bloc.ce_qu_il_a_appris", "Ce qui a été appris"),
                        DelegationResolvers.PhraseDeChute(p.drop_bucket),
                        DelegationResolvers.CouleurDeChute(p.drop_bucket));
            LigneApercu(go.transform, "pour_tout_regagner", Lib("Pour tout regagner"),
                        DelegationResolvers.PhraseDeRecuperation(p.recovery_bucket),
                        DelegationResolvers.TexteVif);
            LigneApercu(go.transform, "ce_qu_on_lui_doit",
                        MafiaCleanCity.I18n.Libelle.Gabarit("delegation.bloc.ce_qu_on_lui_doit", "L’indemnité"),
                        DelegationResolvers.PhraseDIndemnite(p.severance_bucket),
                        DelegationResolvers.CouleurDIndemnite(p.severance_bucket));
            // `window_days_band` est la durée du VERROU de la charge, pas celle d'une rancune.
            LigneApercu(go.transform, "impossible_a_reconfier", Lib("Impossible à reconfier"),
                        DelegationResolvers.PhraseDeFenetre(p.window_days_band),
                        DelegationResolvers.TexteVif);
            // ⚠️ Ces deux lignes sont CONDITIONNELLES dans la maquette (`if successeur` / `if
            // penalite`) : absentes, elles ne laissent pas de ligne vide. Une ligne « — » à leur
            // place ferait croire à une valeur nulle là où il n'y a pas de sujet.
            if (!string.IsNullOrEmpty(p.suspended_successor_key))
                LigneApercu(go.transform, "celui_qu_il_formait",
                            MafiaCleanCity.I18n.Libelle.Gabarit("delegation.bloc.celui_qu_il_formait", "Sa relève"),
                            Lib("s’arrête aussi"), DelegationResolvers.Rouge);
            if (p.re_delegation_penalty)
                LigneApercu(go.transform, "si_vous_reconfiez_plus_tard",
                            MafiaCleanCity.I18n.Libelle.Gabarit("delegation.bloc.si_vous_reconfiez_plus_tard", "Déjà reprise une fois"),
                            MafiaCleanCity.I18n.Libelle.Gabarit("delegation.bloc.ca_coutera_plus", "ça coûte plus"),
                            DelegationResolvers.Rouge);
        }

        /// <summary>`.sv-apercu .l{display:flex;justify-content:space-between;padding:4.5px 0;
        /// border-top:1px dotted #3b4650}` — le filet du HAUT, sauf sur la première.</summary>
        private void LigneApercu(Transform parent, string idStable, string libelle, string valeur, Color couleur)
        {
            GameObject go = NouveauUI("Ligne_" + idStable, parent);
            if (parent.childCount > 2) AjouterFiletHaut(go, DelegationResolvers.ApercuBord, CssFilet);
            HorizontalLayoutGroup h = go.AddComponent<HorizontalLayoutGroup>();
            h.padding = new RectOffset(0, 0, PxTrait(CssApercuLignePad), PxTrait(CssApercuLignePad));
            h.spacing = Px(CssJetonEcart);
            h.childAlignment = TextAnchor.MiddleLeft;
            h.childControlWidth = true;  h.childControlHeight = true;
            h.childForceExpandWidth = false; h.childForceExpandHeight = false;

            TextMeshProUGUI u = NouveauTexte(go.transform, "Libelle", libelle, Px(CssApercuLibelle),
                                             DelegationResolvers.Muet, DesignTokens.Current.primaryFont);
            u.fontStyle = FontStyles.UpperCase;   // .l u{text-transform:uppercase} : un mot servi n'est pas écrit en capitales
            u.characterSpacing = 13f;   // .l u{letter-spacing:.9px} sur 6,5px
            u.GetComponent<LayoutElement>().flexibleWidth = 1f;

            TextMeshProUGUI b = NouveauTexte(go.transform, "Valeur", valeur, Px(CssApercuValeur),
                                             couleur, DesignTokens.Current.primaryFont);
            b.fontStyle = FontStyles.Bold;
            b.alignment = TextAlignmentOptions.Right;
            b.GetComponent<LayoutElement>().flexibleWidth = 0f;
        }

        private void ConstruireNote(Transform parent, string texte)
        {
            TextMeshProUGUI t = NouveauTexte(parent, "Note", texte, Px(CssNote),
                                             DelegationResolvers.NoteEncre, SerifItalique());
            Interligne(t, InterligneNote);
            t.margin = new Vector4(0f, Px(CssNoteHaut), 0f, 0f);
        }

        private void ConstruireTitronCliquable(Transform parent, string texte, System.Action action)
        {
            GameObject go = NouveauUI("Titron", parent);
            VerticalLayoutGroup v = go.AddComponent<VerticalLayoutGroup>();
            v.padding = new RectOffset(0, 0, PxTrait(CssTitronBas), PxTrait(CssTitronBas));
            v.childControlWidth = true; v.childControlHeight = true;
            v.childForceExpandWidth = true; v.childForceExpandHeight = false;
            TextMeshProUGUI t = NouveauTexte(go.transform, "Texte", texte, Px(CssTitron),
                                             DelegationResolvers.Titron, DesignTokens.Current.primaryFont);
            t.characterSpacing = 22f;   // .sv-titron{letter-spacing:1.5px} sur 6,6px
            t.fontStyle = FontStyles.Bold;
            RendreCliquable(go, action);
        }

        /// <summary>`.sv-dit` — la phrase du bas, italique serif, avec sa portion en gras droit.
        /// Un `action` non nul la rend touchable (le défilement des candidats de m-74).</summary>
        private void EcrireDit(Transform parent, string avant, string gras, string apres,
                               System.Action action = null)
        {
            GameObject go = NouveauUI("Dit", parent);
            VerticalLayoutGroup v = go.AddComponent<VerticalLayoutGroup>();
            v.childControlWidth = true; v.childControlHeight = true;
            v.childForceExpandWidth = true; v.childForceExpandHeight = false;
            // `.sv-dit b{font-style:normal;color:#eef3f9}` — le champ est composé dans la VRAIE italique, dont la table de
            // graisses renvoie `<b>` vers le serif gras DROIT : aucun `<i>` (TMP ne ferait que pencher le romain).
            TextMeshProUGUI t = NouveauTexte(go.transform, "Texte",
                avant + "<b><color=#" + ColorUtility.ToHtmlStringRGB(DelegationResolvers.TitreVif) + ">" + gras + "</color></b>" + apres,
                Px(CssDit), DelegationResolvers.DitEncre, SerifItalique());
            Interligne(t, InterligneDit);
            float demi = DemiInterligne(t, InterligneDit);   // la boîte de ligne CSS déborde l'encre en haut et en bas
            t.margin = new Vector4(0f, demi, -Px(CssDitJeuDroit), demi);
            if (action != null) RendreCliquable(go, action);
        }

        /// <summary>Le gras est porté par les `{…}` de la phrase SERVIE, dans chaque langue. Sans accolade, aucun gras.</summary>
        private void EcrireDitServi(Transform parent, string phrase)
        {
            int o = phrase.IndexOf('{');
            int f = o < 0 ? -1 : phrase.IndexOf('}', o);
            if (f < 0) EcrireDit(parent, phrase, "", "");
            else EcrireDit(parent, phrase.Substring(0, o), phrase.Substring(o + 1, f - o - 1), phrase.Substring(f + 1));
        }

        /// <summary>Une réplique « Nom : « … » » : le gras s'arrête à la première guillemet ouvrante (« ou “), la ponctuation
        /// venant de la langue servie (les cinq lignes de `CarnetScreenController.MettreEnForme`, qui est privé).</summary>
        private void EcrireDitNomme(Transform parent, string phrase, System.Action action = null)
        {
            int g = phrase.IndexOfAny(new[] { '«', '\u201C' });
            if (g <= 0) EcrireDit(parent, phrase, "", "", action);
            else EcrireDit(parent, "", phrase.Substring(0, g).TrimEnd(), " " + phrase.Substring(g), action);
        }

        private static string Gras(string phrase) => phrase.Replace("{", "<b>").Replace("}", "</b>");

        /// <summary>`.sv-geste` — le grand bouton d'action, et son style `.mort`.</summary>
        private void ConstruireGeste(Transform parent, string libelle, string precision,
                                     bool mort, System.Action action)
        {
            GameObject go = NouveauUI("Geste", parent);
            AjouterPlaqueArrondie(go,
                mort ? DelegationResolvers.JetonFondUse : DelegationResolvers.JetonFond,
                mort ? DelegationResolvers.JetonBordUse : DelegationResolvers.JetonBord, CssRayonMoyen);

            HorizontalLayoutGroup h = go.AddComponent<HorizontalLayoutGroup>();
            h.padding = new RectOffset(PxTrait(CssGestePadX + CssFilet), PxTrait(CssGestePadX + CssFilet),
                                       PxTrait(CssGestePadY), PxTrait(CssGestePadY));
            h.spacing = Px(8f);
            h.childAlignment = TextAnchor.MiddleLeft;
            h.childControlWidth = true;  h.childControlHeight = true;
            h.childForceExpandWidth = false; h.childForceExpandHeight = false;

            TextMeshProUGUI t = NouveauTexte(go.transform, "Libelle", libelle, Px(CssGeste),
                mort ? DelegationResolvers.JetonEncreUse : DelegationResolvers.Or,
                DesignTokens.Current.primaryFont);
            t.fontStyle = FontStyles.Bold | FontStyles.UpperCase;   // les capitales par le style : le mot servi est en casse normale
            t.characterSpacing = 7f;    // .sv-geste{letter-spacing:.7px} sur 9,5px
            t.GetComponent<LayoutElement>().flexibleWidth = 1f;

            TextMeshProUGUI s = NouveauTexte(go.transform, "Precision", precision, Px(CssGesteSous),
                mort ? DelegationResolvers.GesteMortSous : DelegationResolvers.OrMuet,
                DesignTokens.Current.primaryFont);
            s.alignment = TextAlignmentOptions.Right;
            s.GetComponent<LayoutElement>().flexibleWidth = 0f;

            // ⛔ Un geste MORT ne reçoit AUCUN gestionnaire — pas un gestionnaire qui ne fait
            // rien. Une zone qui absorbe le toucher sans effet est indiscernable d'une panne.
            if (!mort && action != null) RendreCliquable(go, action);
        }

        /// <summary>`.sv-rien` — le pavé explicatif à filet gauche.</summary>
        private void ConstruireRien(Transform parent, string gras, string reste)
        {
            GameObject go = NouveauUI("Rien", parent);
            AjouterFiletGauche(go, DelegationResolvers.ApercuBord, CssFiletEpais);
            VerticalLayoutGroup v = go.AddComponent<VerticalLayoutGroup>();
            v.padding = new RectOffset(PxTrait(CssRienPadX), PxTrait(CssRienPadX),
                                       PxTrait(CssRienPadY), PxTrait(CssRienPadY));
            v.childControlWidth = true; v.childControlHeight = true;
            v.childForceExpandWidth = true; v.childForceExpandHeight = false;
            NouveauTexte(go.transform, "Texte", "<b>" + gras + "</b>" + reste, Px(CssRien),
                         DelegationResolvers.Muet, DesignTokens.Current.primaryFont);
        }

        // ═══ Primitives — dupliquées par convention (mesuré : aucun fichier du dépôt ne les
        // partage) ════════════════════════════════════════════════════════════════════════════

        /// <summary>⛔ DÉ-PARENTER AVANT `Destroy`, ET C'EST LE CORRECTIF, PAS UN DÉTAIL.
        /// `Destroy` est DIFFÉRÉ à la fin de la frame : un `Vider` suivi d'une reconstruction
        /// immédiate laisse les anciens enfants DANS le groupe de mise en page le temps d'une
        /// frame — le layout les compte, la pile déborde, et une capture prise à cet instant
        /// montre l'écran doublé. `SetParent(null)` les sort du calcul TOUT DE SUITE ; `Destroy`
        /// ne fait plus que libérer la mémoire.</summary>
        private static void Vider(RectTransform zone)
        {
            if (zone == null) return;
            for (int i = zone.childCount - 1; i >= 0; i--)
            {
                Transform enfant = zone.GetChild(i);
                // Le filet du pied appartient à la CHARPENTE (posé par `ConstruirePied`), pas au contenu d'un état.
                if (enfant.name == NomFilet) continue;
                enfant.SetParent(null, false);
                Destroy(enfant.gameObject);
            }
        }

        private const string NomFilet = "Filet";

        /// <summary>`line-height` CSS (multiple du corps) → `lineSpacing` TMP (centièmes de corps AJOUTÉS à l'interligne de la police).</summary>
        private static void Interligne(TextMeshProUGUI t, float rapportCss) =>
            t.lineSpacing = (rapportCss - t.font.faceInfo.lineHeight / t.font.faceInfo.pointSize) * 100f;

        /// <summary>La moitié de ce que `line-height` CSS ajoute à la hauteur naturelle de la police : TMP ne la pose ni au-dessus
        /// de la première ligne ni sous la dernière.</summary>
        private static float DemiInterligne(TextMeshProUGUI t, float rapportCss) =>
            Mathf.Max(0f, (rapportCss - t.font.faceInfo.lineHeight / t.font.faceInfo.pointSize) * t.fontSize * 0.5f);

        /// <summary>Resserre « L’ » au rendu seulement : `text` reste le libellé servi, sans balise.</summary>
        private sealed class CrenageDeLApostrophe : ITextPreprocessor
        {
            public static readonly CrenageDeLApostrophe Instance = new CrenageDeLApostrophe();

            public string PreprocessText(string texte) =>
                texte != null && texte.StartsWith("L’", System.StringComparison.Ordinal)
                    ? "<cspace=" + CrenageLApostropheEm + ">L</cspace>" + texte.Substring(1)
                    : texte;
        }

        private static TMP_FontAsset serifItalique;

        /// <summary>DejaVu Serif Italic, l'italique de la maquette. L'atlas est créé à l'exécution (police dynamique) ; sa graisse
        /// 700 pointe le serif gras droit du thème (`.sv-dit b{font-style:normal}`).</summary>
        private static TMP_FontAsset SerifItalique()
        {
            if (serifItalique != null) return serifItalique;
            TMP_FontAsset droit = DesignTokens.Current.hudSerifFont;
            Font source = Resources.Load<Font>("Fonts/DejaVuSerif-Italic");
            TMP_FontAsset italique = source != null ? TMP_FontAsset.CreateFontAsset(source) : null;
            if (italique == null)
            {
                Debug.LogError("[㉜] police « Fonts/DejaVuSerif-Italic » introuvable : la phrase se dit en romain.");
                return droit;
            }
            italique.name = "DejaVuSerif-Italic";
            italique.fontWeightTable[7] = droit.fontWeightTable[7];   // index 7 = graisse 700
            return serifItalique = italique;
        }

        private void Espaceur(Transform parent, float hauteurCss)
        {
            GameObject go = NouveauUI("Espaceur", parent);
            LayoutElement le = go.AddComponent<LayoutElement>();
            le.preferredHeight = Px(hauteurCss);
            le.minHeight = Px(hauteurCss);
        }

        private static GameObject NouveauUI(string nom, Transform parent)
        {
            GameObject go = new GameObject(nom, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return go;
        }

        /// <summary>⛔ TOUTE Image passe par ici. `AddComponent<T>()` à l'exécution n'honore PAS
        /// le `[RequireComponent(CanvasRenderer)]` d'une classe de base — sans `CanvasRenderer`,
        /// un `Graphic` ne dessine RIEN, sans la moindre erreur console (mesuré sur ce dépôt :
        /// deux panneaux jamais visibles pendant des semaines).</summary>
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

        /// <summary>Un bloc peint : fond arrondi + liseret d'un pixel, le couple que `.sv-jeton`,
        /// `.sv-plaque`, `.sv-apercu` et `.sv-geste` emploient tous les quatre.</summary>
        private void AjouterPlaqueArrondie(GameObject go, Color fond, Color bord, float rayonCss)
        {
            Image f = AjouterImage(go);
            f.sprite = ProceduralUI.RoundedRectMask(PxTrait(rayonCss));
            f.type = Image.Type.Sliced;
            f.color = fond;
            f.raycastTarget = false;

            GameObject liseret = NouveauUI("Bord", go.transform);
            liseret.AddComponent<LayoutElement>().ignoreLayout = true;
            Etirer((RectTransform)liseret.transform);
            Image b = AjouterImage(liseret);
            b.sprite = ProceduralUI.RoundedRectOutline(PxTrait(rayonCss), PxTrait(CssFilet), Color.white);
            b.type = Image.Type.Sliced;
            b.color = bord;
            b.raycastTarget = false;
        }

        private void AjouterFiletHaut(GameObject go, Color couleur, float epaisseurCss) =>
            Filet(go, couleur, epaisseurCss, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f));

        private void AjouterFiletBas(GameObject go, Color couleur, float epaisseurCss) =>
            Filet(go, couleur, epaisseurCss, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f));

        private void AjouterFiletGauche(GameObject go, Color couleur, float epaisseurCss)
        {
            GameObject f = NouveauUI("FiletG", go.transform);
            f.AddComponent<LayoutElement>().ignoreLayout = true;
            RectTransform rt = (RectTransform)f.transform;
            rt.anchorMin = new Vector2(0f, 0f); rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 0.5f);
            rt.sizeDelta = new Vector2(Px(epaisseurCss), 0f);
            rt.anchoredPosition = Vector2.zero;
            AjouterFond(f, couleur);
        }

        private void Filet(GameObject go, Color couleur, float epaisseurCss,
                           Vector2 min, Vector2 max, Vector2 pivot)
        {
            GameObject f = NouveauUI(NomFilet, go.transform);
            f.AddComponent<LayoutElement>().ignoreLayout = true;
            RectTransform rt = (RectTransform)f.transform;
            rt.anchorMin = min; rt.anchorMax = max; rt.pivot = pivot;
            rt.sizeDelta = new Vector2(0f, Mathf.Floor(Px(epaisseurCss)));   // le navigateur arrondit une bordure vers le bas
            rt.anchoredPosition = Vector2.zero;
            AjouterFond(f, couleur);
        }

        /// <summary>Rend un bloc touchable. La cible de rayon est une image TRANSPARENTE dédiée,
        /// jamais le fond peint : les fonds de cet écran sont posés avec `raycastTarget = false`
        /// (sinon le premier fond plein écran avalerait tous les touchers de la page).</summary>
        private static void RendreCliquable(GameObject go, System.Action action)
        {
            if (action == null) return;
            GameObject zone = NouveauUI("Touche", go.transform);
            zone.AddComponent<LayoutElement>().ignoreLayout = true;
            Etirer((RectTransform)zone.transform);
            Image cible = AjouterImage(zone);
            cible.color = new Color(0f, 0f, 0f, 0f);
            cible.raycastTarget = true;
            Button b = Retour.NouveauBouton(zone);
            b.transition = Selectable.Transition.None;
            b.onClick.AddListener(() => action());
        }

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
            t.textWrappingMode = TextWrappingModes.Normal;
            go.AddComponent<LayoutElement>();
            return t;
        }

        private static void Etirer(RectTransform rt, float marge = 0f)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(marge, marge);
            rt.offsetMax = new Vector2(-marge, -marge);
        }

        private static void AjouterBande(GameObject parent, string nom, float yMin, float yMax, Sprite sprite)
        {
            GameObject go = NouveauUI(nom, parent.transform);
            RectTransform rt = (RectTransform)go.transform;
            rt.anchorMin = new Vector2(0f, yMin); rt.anchorMax = new Vector2(1f, yMax);
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            Image img = AjouterImage(go);
            img.sprite = sprite;
            img.color = Color.white;   // la couleur vit dans le sprite, jamais dans les deux
            img.raycastTarget = false;
        }

        /// <summary>Item 0.6 — les littéraux STATIQUES passent par `delegation.bloc.<slug>`,
        /// repli sur le littéral (affichage byte-identique tant que la clé n'est pas servie).</summary>
        private static string Lib(string litteral) =>
            MafiaCleanCity.I18n.Libelle.De("delegation", "bloc", litteral);

    }

    /// <summary>Le `linear-gradient(180deg, haut, bas)` d'une plaque, porté par les SOMMETS de son image 9-slice : les coins
    /// arrondis et le masquage restent ceux de l'`Image`.</summary>
    public sealed class DegradeDePlaque : BaseMeshEffect
    {
        public Color haut;
        public Color bas;

        public override void ModifyMesh(VertexHelper vh)
        {
            Rect rect = ((RectTransform)transform).rect;
            var sommet = new UIVertex();
            for (int i = 0; i < vh.currentVertCount; i++)
            {
                vh.PopulateUIVertex(ref sommet, i);
                sommet.color = Color.Lerp(bas, haut, Mathf.InverseLerp(rect.yMin, rect.yMax, sommet.position.y));
                vh.SetUIVertex(sommet, i);
            }
        }
    }

    /// <summary>㉜ — les TEXTES des charges, côté client. ✅ Ce n'est PLUS une copie du catalogue du back : les CODES en sont retirés
    /// (lot 1, 2026-09-23) — `category_id` est SERVI par `GET /v1/meta/task-categories` depuis TD-530
    /// (`meta-progression.projection.service.ts:70`), et c'est lui qui part vers les trois routes d'action. Cette table portait
    /// `CodePour`, qui JETAIT sur une charge inconnue : une cinquième charge LIVE aurait fait tomber l'écran, là où le code servi
    /// la fait simplement fonctionner.
    /// Les textes des 4 LIVE passent par les clés servies `delegation.charge.*` / `delegation.bloc.*` ; ceux de la réserve (cadre 78)
    /// restent en dur : elle attend son retrait (tranché (a) du 23/09).</summary>
    public static class DelegationCatalogue
    {
        public struct Charge
        {
            public string cle;
            public string libelle;
            public string sous;
        }

        /// <summary>Les 8 RESERVED. Elles ne sont projetées par AUCUNE route (la projection filtre
        /// sur `live`), donc elles ne peuvent venir que d'ici. La planche n'en dessine que six ;
        /// la huitième y est même un bouche-trou (« Le huitième, réservé, sans surface ») — on lui
        /// rend son vrai sujet, `HEAT_POSTURE_DOCTRINE`, plutôt que de recopier un placeholder
        /// dans un écran que le joueur va lire.</summary>
        public static readonly Charge[] Reserve =
        {
            new Charge { cle = "LEK_CONTEST",             libelle = "Le Lek",                       sous = "les contestations de coin" },
            new Charge { cle = "CASH_LAUNDERING",         libelle = "Le blanchiment",               sous = "faire rentrer l’argent" },
            new Charge { cle = "NODE_RETOOLING",          libelle = "Le réoutillage",               sous = "changer ce que produit un site" },
            new Charge { cle = "ROUTE_NETWORK_TOPOLOGY",  libelle = "La topologie du réseau",       sous = "redessiner les routes" },
            new Charge { cle = "DELEGATION_ARCHITECTURE", libelle = "L’architecture de délégation", sous = "déléguer la délégation elle-même" },
            new Charge { cle = "LEK_NETWORK_DESIGN",      libelle = "Le dessin du réseau Lek",      sous = "où poser les coins" },
            new Charge { cle = "SUPPLY_WEB_DESIGN",       libelle = "La toile d’appro",             sous = "plusieurs fournisseurs à la fois" },
            new Charge { cle = "HEAT_POSTURE_DOCTRINE",   libelle = "La doctrine de chaleur",       sous = "la posture, pas le geste du jour" },
        };

        /// <summary>Les 4 LIVE. Résolus À LA LECTURE : un tableau `static readonly` figerait la langue de l'initialisation.</summary>
        public static Charge[] Live => System.Array.ConvertAll(
            new[] { "ROUTE_ASSIGNMENT", "LIEUTENANT_HIRING", "SUPPLY_SOURCING", "HEAT_MANAGEMENT" },
            cle => new Charge { cle = cle, libelle = LibellePour(cle), sous = SousTitrePour(cle) });

        public static string LibellePour(string cle)
        {
            switch (cle)
            {
                case "ROUTE_ASSIGNMENT": return MafiaCleanCity.I18n.Libelle.ParValeur("delegation", "charge", "ROUTE_ASSIGNMENT", "Les tournées");
                case "LIEUTENANT_HIRING": return MafiaCleanCity.I18n.Libelle.ParValeur("delegation", "charge", "LIEUTENANT_HIRING", "L’embauche");
                case "SUPPLY_SOURCING": return MafiaCleanCity.I18n.Libelle.ParValeur("delegation", "charge", "SUPPLY_SOURCING", "L’approvisionnement");
                case "HEAT_MANAGEMENT": return MafiaCleanCity.I18n.Libelle.ParValeur("delegation", "charge", "HEAT_MANAGEMENT", "La chaleur");
            }
            foreach (Charge c in Reserve) if (c.cle == cle) return c.libelle;
            return cle;   // un libellé inconnu se montre BRUT plutôt que masqué : on voit le trou.
        }

        public static string SousTitrePour(string cle)
        {
            switch (cle)
            {
                case "ROUTE_ASSIGNMENT": return MafiaCleanCity.I18n.Libelle.Gabarit("delegation.bloc.qui_livre_quoi_et_par_ou", "qui livre quoi, et par où");
                case "LIEUTENANT_HIRING": return MafiaCleanCity.I18n.Libelle.Gabarit("delegation.bloc.qui_entre_dans_la_maison", "qui entre dans la maison");
                case "SUPPLY_SOURCING": return MafiaCleanCity.I18n.Libelle.Gabarit("delegation.bloc.ce_qu_on_commande_et_a_qui", "ce qu’on commande, et à qui");
                case "HEAT_MANAGEMENT": return MafiaCleanCity.I18n.Libelle.Gabarit("delegation.bloc.ce_qu_on_fait_quand_la_ville_s_echauffe", "ce qu’on fait quand la ville s’échauffe");
            }
            foreach (Charge c in Reserve) if (c.cle == cle) return c.sous;
            return "";
        }

    }

    /// <summary>㉜ — les correspondances « valeur du domaine → apparence / phrase », chacune en
    /// FONCTION NOMMÉE prenant la valeur du domaine. Jamais un tableau positionnel, jamais une
    /// chaîne de ternaires : mesuré sur ce dépôt, un balayage anti-régression écrit pour traquer
    /// ces correspondances rend ZÉRO sur un fichier qui les porte par l'ordre d'un tableau — la
    /// garde ne peut voir sa cible qu'APRÈS ce passage en fonction nommée.
    ///
    /// Les couleurs sont les hexadécimaux de `generateur-service.py`, convertis une fois. Ce sont
    /// tous des APLATS OPAQUES : la conversion sRGB→linéaire ne s'applique PAS (elle ne concerne
    /// que les alphas, où le navigateur mélange en sRGB et Unity en linéaire). L'appliquer ici
    /// serait l'erreur symétrique de ne pas l'appliquer là-bas.</summary>
    public static class DelegationResolvers
    {
        private static Color Hex(int r, int g, int b) => new Color(r / 255f, g / 255f, b / 255f, 1f);

        // ── fond de `.serv6` : linear-gradient(180deg,#1d2229,#161a20 58%,#121519) ──
        public static readonly Color FondHaut   = Hex(0x1d, 0x22, 0x29);
        public static readonly Color FondMilieu = Hex(0x16, 0x1a, 0x20);
        public static readonly Color FondBas    = Hex(0x12, 0x15, 0x19);

        public static readonly Color TeteFond   = Hex(0x1b, 0x20, 0x27);   // .sv-tete
        public static readonly Color TeteFilet  = Hex(0x33, 0x3c, 0x46);
        public static readonly Color BasFond    = Hex(0x14, 0x1a, 0x21);   // .sv-bas
        public static readonly Color BasFilet   = Hex(0x2c, 0x36, 0x40);

        public static readonly Color TitreVif   = Hex(0xee, 0xf3, 0xf9);   // h3 / .q b / h4
        public static readonly Color TexteVif   = Hex(0xe7, 0xec, 0xf3);   // .serv6 color / .l b
        public static readonly Color Muet       = Hex(0x8d, 0x99, 0xa6);   // p / .q i / .l u
        public static readonly Color DitEncre   = Hex(0xcd, 0xd6, 0xe0);   // .sv-dit
        public static readonly Color NoteEncre  = Hex(0x9a, 0xa6, 0xb3);   // .sv-note
        public static readonly Color Titron     = Hex(0x7e, 0x8b, 0x98);   // .sv-titron

        public static readonly Color Or         = Hex(0xd9, 0xab, 0x4e);   // .rond / .sv-geste
        public static readonly Color OrSombre   = Hex(0x8a, 0x6a, 0x22);   // .rond border / .viser
        public static readonly Color OrMuet     = Hex(0x9a, 0x8a, 0x6a);   // .sv-jeton i / small
        public static readonly Color OrPale     = Hex(0xc9, 0xa8, 0x6a);   // .tenu b
        public static readonly Color Cyan       = Hex(0x8f, 0xdf, 0xe4);   // .tenu.vous b
        public static readonly Color Rouge      = Hex(0xd9, 0x7a, 0x6a);   // ELEVE / RUINOUS

        public static readonly Color JetonFond     = Hex(0x24, 0x1c, 0x11);
        public static readonly Color JetonBord     = Hex(0x5a, 0x4a, 0x2a);
        public static readonly Color JetonFondUse  = Hex(0x1c, 0x14, 0x14);
        public static readonly Color JetonBordUse  = Hex(0x4a, 0x3a, 0x3a);
        public static readonly Color JetonRondUse  = Hex(0x2a, 0x23, 0x20);
        public static readonly Color JetonEncreUse = Hex(0x98, 0x79, 0x79);   // .sv-jeton.use b / .sv-geste.mort
        public static readonly Color GesteMortSous = Hex(0x96, 0x7a, 0x7a);   // .sv-geste.mort small

        public static readonly Color PlaqueHaut        = Hex(0x24, 0x2c, 0x34);   // .sv-plaque : #242c34→#1b222a
        public static readonly Color PlaqueBas         = Hex(0x1b, 0x22, 0x2a);
        public static readonly Color PlaqueBord        = Hex(0x38, 0x43, 0x4e);
        public static readonly Color PlaqueConfieeHaut = Hex(0x2a, 0x24, 0x18);   // .sv-plaque.confiee : #2a2418→#201b12
        public static readonly Color PlaqueConfieeBas  = Hex(0x20, 0x1b, 0x12);
        public static readonly Color CroLibre          = Hex(0x46, 0x51, 0x5c);
        public static readonly Color ApercuFond        = Hex(0x22, 0x26, 0x2c);
        public static readonly Color ApercuBord        = Hex(0x3b, 0x46, 0x50);

        // `.sv-plaque.gris{opacity:.5}` — l'opacité CSS s'applique au bloc ENTIER, sous-arbre
        // compris. La reproduire par un alpha sur chaque enfant donnerait un résultat différent
        // (les recouvrements se composeraient) : on pré-mélange donc chaque couleur avec le fond,
        // ce qui est exactement ce que fait un `opacity` sur un bloc opaque posé sur un aplat.
        public static readonly Color PlaqueFondGrise = Hex(0x1b, 0x1f, 0x25);
        public static readonly Color PlaqueBordGrise = Hex(0x27, 0x2d, 0x35);
        public static readonly Color CroGris         = Hex(0x2e, 0x35, 0x3c);
        public static readonly Color TitreEteint     = Hex(0x81, 0x87, 0x8d);
        public static readonly Color MuetEteint      = Hex(0x51, 0x59, 0x61);

        // ── `mastery_bucket` : la seule correspondance de cet écran qui décide d'un GESTE ──

        public enum Maitrise { Nascent, Learning, Practiced, Eligible }

        /// <summary>⛔ Le repli est un JET, pas une valeur par défaut. Une 5ᵉ valeur de
        /// `mastery_bucket` doit être BRUYANTE : repliée en silence sur « pas encore prête », elle
        /// éteindrait le bouton pour une raison fausse, et personne ne le saurait jamais.
        /// (M2 : un `switch` C# sans `default` est CS0161 — « exhaustif sans default » n'existe
        /// pas ici. Le détecteur d'un membre neuf est un TEST sur `Enum.GetValues`, jamais le
        /// compilateur.)</summary>
        public static Maitrise LireMaitrise(string bucket)
        {
            switch (bucket)
            {
                case "NASCENT":   return Maitrise.Nascent;
                case "LEARNING":  return Maitrise.Learning;
                case "PRACTICED": return Maitrise.Practiced;
                case "ELIGIBLE":  return Maitrise.Eligible;
                default: throw new System.ArgumentOutOfRangeException(nameof(bucket), bucket,
                    "DelegationResolvers.LireMaitrise : bande de maîtrise non résolue.");
            }
        }

        public static string PhraseDeMaitrise(string bucket)
        {
            switch (LireMaitrise(bucket))
            {
                case Maitrise.Nascent:   return MafiaCleanCity.I18n.Libelle.ParValeur("delegation", "maitrise", "NASCENT", "vous apprenez encore");
                case Maitrise.Learning:  return MafiaCleanCity.I18n.Libelle.ParValeur("delegation", "maitrise", "LEARNING", "pas encore prête");
                case Maitrise.Practiced: return MafiaCleanCity.I18n.Libelle.ParValeur("delegation", "maitrise", "PRACTICED", "presque prête");
                case Maitrise.Eligible:  return MafiaCleanCity.I18n.Libelle.ParValeur("delegation", "maitrise", "ELIGIBLE", "prête à confier");
                default: throw new System.ArgumentOutOfRangeException(nameof(bucket), bucket,
                    "DelegationResolvers.PhraseDeMaitrise : membre non résolu.");
            }
        }

        // ── les quatre bandes de l'aperçu de reprise ──

        public enum Chute { Faible, Moyen, Eleve }

        public static Chute LireChute(string b)
        {
            switch (b)
            {
                case "FAIBLE": return Chute.Faible;
                case "MOYEN":  return Chute.Moyen;
                case "ELEVE":  return Chute.Eleve;
                default: throw new System.ArgumentOutOfRangeException(nameof(b), b,
                    "DelegationResolvers.LireChute : bande non résolue.");
            }
        }

        public static string PhraseDeChute(string b)
        {
            switch (LireChute(b))
            {
                case Chute.Faible: return MafiaCleanCity.I18n.Libelle.ParValeur("delegation", "chute", "FAIBLE", "baisse un peu");
                case Chute.Moyen:  return MafiaCleanCity.I18n.Libelle.ParValeur("delegation", "chute", "MOYEN", "baisse nettement");
                case Chute.Eleve:  return MafiaCleanCity.I18n.Libelle.ParValeur("delegation", "chute", "ELEVE", "retombe brutalement");
                default: throw new System.ArgumentOutOfRangeException(nameof(b), b, "PhraseDeChute");
            }
        }

        public static Color CouleurDeChute(string b)
        {
            switch (LireChute(b))
            {
                case Chute.Faible: return Hex(0x7f, 0xc9, 0x9a);
                case Chute.Moyen:  return Or;
                case Chute.Eleve:  return Rouge;
                default: throw new System.ArgumentOutOfRangeException(nameof(b), b, "CouleurDeChute");
            }
        }

        public enum Recuperation { Court, Moyen, Long }

        public static Recuperation LireRecuperation(string b)
        {
            switch (b)
            {
                case "COURT": return Recuperation.Court;
                case "MOYEN": return Recuperation.Moyen;
                case "LONG":  return Recuperation.Long;
                default: throw new System.ArgumentOutOfRangeException(nameof(b), b,
                    "DelegationResolvers.LireRecuperation : bande non résolue.");
            }
        }

        public static string PhraseDeRecuperation(string b)
        {
            switch (LireRecuperation(b))
            {
                case Recuperation.Court: return MafiaCleanCity.I18n.Libelle.ParValeur("delegation", "regain", "COURT", "peu de temps");
                case Recuperation.Moyen: return MafiaCleanCity.I18n.Libelle.ParValeur("delegation", "regain", "MOYEN", "un bon moment");
                case Recuperation.Long:  return MafiaCleanCity.I18n.Libelle.ParValeur("delegation", "regain", "LONG", "très longtemps");
                default: throw new System.ArgumentOutOfRangeException(nameof(b), b, "PhraseDeRecuperation");
            }
        }

        public enum Indemnite { Low, Medium, High, Ruinous }

        public static Indemnite LireIndemnite(string b)
        {
            switch (b)
            {
                case "LOW":     return Indemnite.Low;
                case "MEDIUM":  return Indemnite.Medium;
                case "HIGH":    return Indemnite.High;
                case "RUINOUS": return Indemnite.Ruinous;
                default: throw new System.ArgumentOutOfRangeException(nameof(b), b,
                    "DelegationResolvers.LireIndemnite : bande non résolue.");
            }
        }

        public static string PhraseDIndemnite(string b)
        {
            switch (LireIndemnite(b))
            {
                case Indemnite.Low:     return MafiaCleanCity.I18n.Libelle.ParValeur("delegation", "indemnite", "LOW", "peu");
                case Indemnite.Medium:  return MafiaCleanCity.I18n.Libelle.ParValeur("delegation", "indemnite", "MEDIUM", "une somme");
                case Indemnite.High:    return MafiaCleanCity.I18n.Libelle.ParValeur("delegation", "indemnite", "HIGH", "cher");
                case Indemnite.Ruinous: return MafiaCleanCity.I18n.Libelle.ParValeur("delegation", "indemnite", "RUINOUS", "ruineux");
                default: throw new System.ArgumentOutOfRangeException(nameof(b), b, "PhraseDIndemnite");
            }
        }

        public static Color CouleurDIndemnite(string b)
        {
            switch (LireIndemnite(b))
            {
                case Indemnite.Low:     return Hex(0x7f, 0xc9, 0x9a);
                case Indemnite.Medium:  return Or;
                case Indemnite.High:    return Hex(0xe0, 0x8a, 0x5a);
                case Indemnite.Ruinous: return Rouge;
                default: throw new System.ArgumentOutOfRangeException(nameof(b), b, "CouleurDIndemnite");
            }
        }

        public enum Fenetre { Short, Standard, Extended }

        public static Fenetre LireFenetre(string b)
        {
            switch (b)
            {
                case "SHORT":    return Fenetre.Short;
                case "STANDARD": return Fenetre.Standard;
                case "EXTENDED": return Fenetre.Extended;
                default: throw new System.ArgumentOutOfRangeException(nameof(b), b,
                    "DelegationResolvers.LireFenetre : bande non résolue.");
            }
        }

        public static string PhraseDeFenetre(string b)
        {
            switch (LireFenetre(b))
            {
                case Fenetre.Short:    return MafiaCleanCity.I18n.Libelle.ParValeur("delegation", "fenetre", "SHORT", "pendant peu de temps");
                case Fenetre.Standard: return MafiaCleanCity.I18n.Libelle.ParValeur("delegation", "fenetre", "STANDARD", "pendant un temps");
                case Fenetre.Extended: return MafiaCleanCity.I18n.Libelle.ParValeur("delegation", "fenetre", "EXTENDED", "pendant longtemps");
                default: throw new System.ArgumentOutOfRangeException(nameof(b), b, "PhraseDeFenetre");
            }
        }
    }
}
