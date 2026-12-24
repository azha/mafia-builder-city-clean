using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
using TMPro;
using MafiaCleanCity.Shell;
using MafiaCleanCity.Theme;
using MafiaCleanCity.I18n;

namespace MafiaCleanCity.Operational
{
    /// <summary>ecran_loi « La loi » (㉛) — « le parloir », sur ses données réelles.
    ///
    /// Patron : `DistributionScreenController` (㉘, le voisin construit la veille — même famille
    /// de maquette `Tools/juge-visuel/v6/`, mêmes idiomes : `Libelle.De`, résolveurs nommés,
    /// `TrackText`/`RenderedTexts`, `ShellChrome.TopInsetPx`/`BottomInsetPx`).
    ///
    /// ⛔⛔ CE QUE LES SIX CADRES DE LA MAQUETTE (m-67..m-72) MONTRENT, ET CE QUE CET ÉCRAN NE PEUT
    /// PAS CONSTRUIRE : les six sont TOUS des états d'une affaire ACTIVE (Tomas Verrick, un
    /// coursier arrêté) — jauge de chaleur commune du HUD en haut (chrome du shell, PAS un
    /// `burn_risk_score` propre à cet écran : elle est IDENTIQUE sur les 6 cadres, valeur "tiède"
    /// figée, donc structurellement le bandeau partagé, pas une donnée de cas), `chargeSeverity`
    /// (« lourd »/« mineur »/« un crime »), `daysRemaining` (compte à rebours), `leak` (« SORTI »)
    /// par élément su. AUCUNE de ces clés n'est confirmée par un corps mesuré — `GET /v1/me/legal`
    /// rend `activeCases: []` sur LES DEUX comptes sondés (démo ET un compte fraîchement signé).
    /// ⇒ Cet écran ne rend AUCUN de ces cadres : `RendreAffaires` rend une plaque par affaire avec les seules clés servies
    /// (B3, « dire comment agir »). Voir Tools/loi-implementation-notes.md § Deviations pour le détail complet.
    ///
    /// Ce qui EST construit, sur données réelles mesurées (`rtk proxy curl`, 2026-09-03) :
    /// §1 le roster d'avocats déjà engagés (`lawyerRoster[]`, 5 clés) avec le geste de rétention
    /// (`PUT .../retainer`, mesuré par ce lot — absent du brief) ; §2 le recrutement pour les deux
    /// tiers payants (copie VERBATIM de m-68, `POST .../lawyers`) ; §3 la section affaires, VIDE
    /// honnêtement (aucun geste d'ici n'en crée — une affaire naît d'une descente).
    ///
    /// GÉOMÉTRIE — deux règles héritées, non négociables (mesurées ailleurs dans ce dépôt) :
    ///  · aucune valeur dérivée de `Screen.*` ni d'un `rect` lu au montage — passer par
    ///    `EchelleMaquette.Px(...)`. Maquette source NON confirmée (même trou que ㉘/㉚) :
    ///    `LargeurEcransBrennar` (300) conservé.
    ///  · `Canvas.scaleFactor` lu la frame de la création rend 1,0 — plausible et faux. Toute
    ///    lecture de géométrie attend `yield return null` après la construction.</summary>
    public class LoiScreenController : MonoBehaviour, IShellTenant
    {
        [Header("Backend")]
        private string baseUrlPose;   // posée par un appelant (tests, shell) ; sinon la source unique
        private string baseUrl { get => baseUrlPose ?? MafiaCleanCity.AdresseDuBack.Url; set => baseUrlPose = value; }
        // ---- points d'injection du shell (IShellTenant) -----------------------------------
        private Transform mountParent;

        /// <summary>Construit dès que le parent est connu — patron `DistributionScreenController`
        /// / gabarit corrigé (`Tools/nouvel-ecran.py`) : `Awake()` court dans `AddComponent<T>()`,
        /// AVANT que l'appelant ait pu poser le parent.</summary>
        public void SetMountParent(Transform parent)
        {
            mountParent = parent;

            // ⛔⛔ L'HÔTE N'EST PAS UN `RectTransform` (mesuré : `AppShell.ConstruireLocataire`
            // crée l'hôte par `new GameObject($"Tenant_...")`, `Transform` nu) — demandé
            // EXPLICITEMENT, jamais supposé.
            RectTransform rtHote = transform as RectTransform;
            if (rtHote == null) rtHote = gameObject.AddComponent<RectTransform>();
            rtHote.anchorMin = Vector2.zero;
            rtHote.anchorMax = Vector2.one;
            rtHote.offsetMin = Vector2.zero;
            rtHote.offsetMax = Vector2.zero;

            // Ordre de fratrie — l'HÔTE, pas la racine : c'est lui qui est frère des autres
            // locataires sous `ContentSlot`.
            transform.SetAsLastSibling();
        }

        private string token;
        public void SetToken(string t) => token = t;

        // ---- crochets de test ---------------------------------------------------------------
        public GetLegalResponseDto DernierChargement { get; private set; }
        public string DerniereErreur { get; private set; }
        /// <summary>Garde de classe des refus (f2 2026-09-26) — la phrase SERVIE du refus de la route qui a échoué
        /// (`client.DernierePhraseDeRefus`, lue dans son onErr), montrée au sous-titre de l'état indisponible ; sinon la phrase
        /// de l'écran. `DerniereErreur` reste TECHNIQUE (crochet de test), jamais affiché.</summary>
        public string PhraseDuRefus { get; private set; }
        public long DernierCodeErreur { get; private set; }
        public bool DernierRecrutementOk { get; private set; }
        public bool DernierBasculementRetainerOk { get; private set; }
        /// <summary>Les textes RÉELLEMENT rendus, dans l'ordre — crochet de test (patron
        /// `ExceptionQueueController.RenderedTexts` / ㉘/㉚).</summary>
        public IReadOnlyList<string> RenderedTexts => renderedTexts;
        private readonly List<string> renderedTexts = new List<string>();

        private RectTransform racinePleinEcran;
        private LoiClient client;
        private bool initialise;
        /// <summary>⛔ LA POIGNÉE, PARCE QUE LE DRAPEAU SEUL NE FERME QUE LE DÉMARRAGE — précision
        /// mesurée par la session B, relayée par l'orchestrateur, appliquée ici aux quatre écrans du
        /// chantier C. `Charger()` ne lit `chargementAmorce` qu'AVANT de partir : une coroutine déjà
        /// en vol l'a donc franchi, elle attend le réseau, et elle rendra PAR-DESSUS le rendu du test
        /// quelques frames plus tard. Mon correctif d'hier ne fermait que le cas où `Start()` n'était
        /// pas encore parti — c'est-à-dire pas la fenêtre qui dépend de la latence du back, la seule
        /// qui rougisse vraiment.
        /// ⇒ *Une garde placée à l'entrée d'une coroutine ne protège que de son DÉMARRAGE, jamais de
        ///   son achèvement.* Il faut l'ARRÊTER, pas seulement lui interdire de commencer.</summary>
        private Coroutine coroutineChargement;

        /// <summary>⛔ ET LE DRAPEAU RELU APRÈS CHAQUE `yield`, qui n'est PAS redondant avec le
        /// `StopCoroutine` ci-dessus : celui-ci n'atteint que la coroutine dont on a gardé la poignée.
        /// Une reprise lancée par un autre chemin (bouton « réessayer », rechargement) n'y est pas, et
        /// elle rendrait quand même. Le drapeau, lui, est lu par TOUTE instance de `Charger()` à chaque
        /// reprise. *Deux mécanismes pour deux populations : la coroutine qu'on tient, et celles qu'on
        /// ne tient pas.*</summary>
        private bool renduExpliciteDemande;

        private bool chargementAmorce;

        private float Px(float css) =>
            EchelleMaquette.Px(css, racinePleinEcran, EchelleMaquette.LargeurEcransBrennar);
        private int PxTrait(float css) =>
            EchelleMaquette.PxTrait(css, racinePleinEcran, EchelleMaquette.LargeurEcransBrennar);

        // ⚠️ PAS d'appel depuis `Awake()` : il court dans `AddComponent`, avant tout parentage.
        private void Start()
        {
            if (transform.parent != null) transform.SetAsLastSibling();
            EnsureInitialized();
            EnsureEventSystem();
            // ⛔⛔ L'ÉCRAN SE CHARGE LUI-MÊME AU MONTAGE — sans cette ligne il se construit et
            // reste VIDE POUR TOUJOURS. Le shell monte le locataire et lui passe un jeton ; il
            // n'appelle JAMAIS `Charger()`. Défaut payé sur ㉚ (patron ㉘) : `Charger()` défini,
            // aucun appelant, capture en échec sur « chargement non abouti après 20 s ». Et les
            // tests de CET écran ne peuvent pas voir ce trou : ils appellent `Charger()`
            // eux-mêmes — c'est la capture, et elle seule, qui l'aurait trouvé.
            if (!chargementAmorce) { chargementAmorce = true; coroutineChargement = StartCoroutine(Charger()); }
            transform.SetAsLastSibling();
        }

        private void EnsureInitialized()
        {
            if (initialise) return;
            initialise = true;
            client = new LoiClient { BaseUrl = baseUrl };
            BuildLayout();
        }

        private void EnsureEventSystem()
        {
            if (FindFirstObjectByType<EventSystem>() == null)
            {
                GameObject es = new GameObject("EventSystem", typeof(EventSystem));
                es.AddComponent<InputSystemUIInputModule>();
            }
        }

        // ═══ Chargement ══════════════════════════════════════════════════════════════════════

        public IEnumerator Charger()
        {
            EnsureInitialized();
            DerniereErreur = null;
            PhraseDuRefus = null;
            DernierCodeErreur = 0;

            // ⛔ SANS CETTE LIGNE, LES RÉSOLVEURS SONT MUETS (patron ㉘/㉚/⑨) : `Libelle.De` rend
            // le littéral tant que le dictionnaire est vide — branchement transparent.
            yield return I18nCatalog.Amorcer(new I18nClient { BaseUrl = baseUrl }, token);
            if (renduExpliciteDemande) yield break;   // un test a rendu pendant l'attente : on n'écrase pas

            yield return client.GetLegal(token,
                dto => DernierChargement = dto,
                (code, msg) => { DernierCodeErreur = code; DerniereErreur = msg; PhraseDuRefus = client.DernierePhraseDeRefus; });
            if (renduExpliciteDemande) yield break;   // un test a rendu pendant l'attente : on n'écrase pas

            // La frame de création rend des rects non résolus : on attend le layout AVANT de
            // rendre quoi que ce soit qui lise une géométrie.
            yield return null;
            if (renduExpliciteDemande) yield break;   // un test a rendu pendant l'attente : on n'écrase pas

            if (DernierChargement == null) { RendreEtatIndisponible(); yield break; }
            AppliquerEtat(DernierChargement);
        }

        /// <summary>Rend un corps FABRIQUÉ, sans réseau — réservé aux tests (patron ㉘/㊲,
        /// `RendrePourTest`). Ne prouve jamais que le back émet ce corps, seulement ce que
        /// l'écran EN FAIT.</summary>
        public void RendrePourTest(GetLegalResponseDto dto)
        {
            // ⛔ Arrêter ce qui est DÉJÀ parti, en plus d'interdire un départ — voir `coroutineChargement`.
            renduExpliciteDemande = true;
            if (coroutineChargement != null) { StopCoroutine(coroutineChargement); coroutineChargement = null; }
            chargementAmorce = true;   // ⛔ un rendu EXPLICITE annule l'auto-chargement — sinon
                                       //    `Start()` lance `Charger()` une frame plus tard, la
                                       //    charge échoue, l'état d'erreur fait un `Clear()` et
                                       //    efface ce rendu AVANT les assertions. Mesuré sur ㉚
                                       //    le 2026-09-04 : le test n'était vert que parce que
                                       //    le back répondait plus lentement qu'une frame.
            EnsureInitialized();
            DernierChargement = dto;
            AppliquerEtat(dto);
        }

        // ═══ Rendu — TROIS sections, patron ㉘ (un bloc = une méthode `Rendre<Nom>`) ═══════════

        private void AppliquerEtat(GetLegalResponseDto dto)
        {
            renderedTexts.Clear();
            RendreTitre();
            RendreRoster(dto.lawyerRoster);
            RendreRecrutement(dto);
            RendreAffaires(dto.activeCases, dto.lawyerRoster);
            RendreMessageErreur();
            RendreBande(dto);
        }

        // ═══ ㉛ B1 — la bande basse : le geste « LUI TROUVER UN AVOCAT » (cause 3, CLIENT-3 ; décision de f2 07/10) ═══════════════════════════

        /// <summary>Le geste du pied (B5) n'est offert que s'il y a AU MOINS UNE affaire (« Lui » a un référent, juste au-dessus) et AUCUN avocat payé.
        /// Sans affaire, les cartes d'embauche restent ; dès qu'un avocat est payé, le geste utile est « Confier » sur l'affaire. Pure.</summary>
        public static bool GesteDeBasOffert(LegalCaseDto[] affaires, LawyerDto[] roster)
        {
            if (affaires == null || affaires.Length == 0) return false;
            foreach (LawyerDto a in roster ?? new LawyerDto[0]) if (EstPaye(a)) return false;
            return true;
        }

        private static bool EstPaye(LawyerDto a) => a != null && a.tier != "public_defender";

        /// <summary>Le bouton du pied, s'il existe (crochet de test).</summary>
        public Button BoutonDuPied { get; private set; }

        /// <summary>La bande basse de la maquette (`.pl-bas`, cadres #67-#72) : la plaque, puis le geste `.geste` — « LUI TROUVER UN AVOCAT », légende « le commis d'office fait ce qu'il peut » (mots
        /// du cadre #67). ⚠️ SANS LA VOIX du lieutenant (`.dit`) : quel lieutenant parle et quelle phrase est une donnée que le back ne sert pas (TD-848) — rien n'est inventé. Le geste NE RECRUTE PAS :
        /// les trois façons de défendre (commis, cabinet, filière) sont les cartes de l'écran, et c'est ELLES qui engagent ; le geste y CONDUIT (le corps défile jusqu'à elles). Un geste qui paierait
        /// un cabinet sans le dire serait un bouton qui ment.</summary>
        private void RendreBande(GetLegalResponseDto dto)
        {
            LawyerDto[] roster = dto?.lawyerRoster;
            ViderEnfants(basRoot, garder: "Filet");
            BoutonDuPied = null;
            RendreLaVoix(dto);   // `.pl-dit` AVANT `.pl-geste` (cadres #67-#72)
            if (!GesteDeBasOffert(dto?.activeCases, roster)) return;

            GameObject bouton = NouveauUI("BoutonDuPied", basRoot);
            AjouterFond(bouton, PiedDEcran.Couleurs(PiedDEcran.Forme.Geste, PiedDEcran.Etat.Allume).fond).raycastTarget = true;
            Button b = Retour.NouveauBouton(bouton);
            b.targetGraphic = bouton.GetComponent<Image>();
            b.onClick.AddListener(AllerAuRecrutement);
            HorizontalLayoutGroup h = bouton.AddComponent<HorizontalLayoutGroup>();
            h.padding = new RectOffset(PxTrait(11f), PxTrait(11f), PxTrait(9f), PxTrait(9f));
            h.spacing = Px(8f);
            h.childAlignment = TextAnchor.MiddleLeft;
            h.childControlWidth = true; h.childControlHeight = true;
            h.childForceExpandWidth = false; h.childForceExpandHeight = false;
            AddLayoutElement(bouton, minHeight: Px(26f), flexibleHeight: 0);

            TextMeshProUGUI lib = NouveauTexteFiche(bouton.transform, "Libelle",
                Libelle.De("loi", "bouton", "LUI TROUVER UN AVOCAT"), 9.5f, DesignTokens.Current.hudMoneyGold, true);
            lib.characterSpacing = 7f;   // `.geste` letter-spacing .7 px sur 9,5 px ≈ .074em
            lib.lineSpacing = -16f;      // `.pl-geste{font:700 9.5px/1}` : interligne 1, DejaVu en TMP en pose 1,16 (juge C6)
            lib.enableWordWrapping = true;
            AddLayoutElement(lib.gameObject, flexibleWidth: 1);
            TrackText(lib.text);

            TextMeshProUGUI legende = NouveauTexteFiche(bouton.transform, "Legende",
                Libelle.De("loi", "bloc", "le commis d’office fait ce qu’il peut"), 6.5f,
                PiedDEcran.Legende(PiedDEcran.Etat.Allume), false);
            legende.alignment = TextAlignmentOptions.MidlineRight;
            legende.enableWordWrapping = true;
            AddLayoutElement(legende.gameObject, flexibleWidth: 1);
            TrackText(legende.text);

            PiedDEcran.StylerLeBouton(bouton, lib, PiedDEcran.Forme.Geste);
            BoutonDuPied = b;
        }

        /// <summary>La réplique RENDUE de la voix (crochet de test) : le texte visible, sans balise ; null si rien n'est dit.</summary>
        public string RepliqueRendue { get; private set; }

        // `.pl-dit{font:italic 8.6px/1.4 'DejaVu Serif';color:#cdd6e0}` · `.pl-dit b{font-style:normal;color:#eef3f9;font-weight:700}`
        private static Color EncreDuDit => new Color32(0xcd, 0xd6, 0xe0, 255);
        private static Color EncreDuNomDuDit => new Color32(0xee, 0xf3, 0xf9, 255);

        /// <summary>TD-823 (f2 11/11 ; design BACK-2 dette/b2 @949e5613 §6.2, §9) — LA VOIX DU LIEUTENANT (`.pl-dit`) : « <b>{nom} :</b> « … » »,
        /// le nom SERVI (`speaker`, à la racine de `GET /v1/me/legal`) en gras DROIT, la phrase en italique, choisie sur le `leak` de la PIRE
        /// affaire active (`LoiResolvers.RepliqueDeFuite`). Rien n'est dit si `speaker` est null, s'il n'y a aucune affaire active, ou si la bande
        /// est hors domaine — jamais un nom de repli, jamais une phrase sans nom. Le gabarit est rendu ENTIER avec un marqueur à la place du nom,
        /// puis coupé autour (patron `DemolitionScreenController.Dit`) ; EXIGEANT : une valeur servie sans `{nom}` compte comme non servie.</summary>
        private void RendreLaVoix(GetLegalResponseDto dto)
        {
            RepliqueRendue = null;
            string nom = LoiResolvers.NomDuLocuteur(dto?.speaker);
            string fuite = LoiResolvers.PireFuite(dto?.activeCases);
            if (nom == null || fuite == null) return;
            var replique = LoiResolvers.RepliqueDeFuite(fuite);
            if (replique == null) return;
            const string Marque = "\u241E";
            // Noms des TROUS du gabarit (`{nom}`, `{element}`) : des identifiants de paramètre, jamais un texte affiché.
            // ⛔ TD-1324 : N3 ne voit pas un ternaire de constantes — ce site l'emprunte légitimement (décision f2 12/11) ; jamais pour un texte joueur.
            const string TrouNom = "nom", TrouElement = "element";
            var parametres = new System.Collections.Generic.Dictionary<string, string> { { TrouNom, Marque } };
            (string cle, string repli) dite = replique.Value;
            // LB-1 : l'élément fuité SERVI (texte du catalogue) ⇒ la phrase qui le nomme remplace l'appauvrie ; sinon rien ne change.
            string element = LoiResolvers.ElementDonne(dto?.activeCases, fuite);
            if (element != null) { dite = LoiResolvers.RepliqueQuiNommeLElement; parametres[TrouElement] = element; }
            // EXIGEANT sur le trou propre à la phrase : une valeur servie du n°9 sans `{element}` tairait l'élément ⇒ elle compte comme non servie (revue ⊥ m1).
            string t = Libelle.GabaritExigeant(dite.cle, dite.repli, parametres, element != null ? TrouElement : TrouNom);
            int i = t.IndexOf(Marque, System.StringComparison.Ordinal);
            string avant = i < 0 ? t : t.Substring(0, i), apres = i < 0 ? "" : t.Substring(i + Marque.Length), gras = i < 0 ? "" : nom;
            TextMeshProUGUI dit = NouveauTexteFiche(basRoot, "Dit",
                (avant.Length > 0 ? "<i>" + avant + "</i>" : "")
                + (gras.Length > 0 ? "<b><color=#" + ColorUtility.ToHtmlStringRGB(EncreDuNomDuDit) + ">" + gras + "</color></b>" : "")
                + (apres.Length > 0 ? "<i>" + apres + "</i>" : ""),
                8.6f, EncreDuDit, false);
            dit.font = DesignTokens.Current.hudSerifFont;
            dit.richText = true;
            dit.enableWordWrapping = true;
            dit.lineSpacing = 0f;
            AddLayoutElement(dit.gameObject, flexibleHeight: 0);
            RepliqueRendue = avant + gras + apres;
            TrackText(RepliqueRendue);
        }

        /// <summary>Le geste du pied : fait défiler le corps jusqu'aux trois façons de défendre. Sans défilement possible (tout tient), il ne fait rien — les cartes sont déjà là.</summary>
        public void AllerAuRecrutement() => DefilerJusqua(recruteRoot as RectTransform);

        /// <summary>Fait défiler le corps pour amener le haut de `cible` en haut de la fenêtre (borné à la fin du contenu).</summary>
        private void DefilerJusqua(RectTransform cible)
        {
            if (listeDefilante == null || listeDefilante.Defilement == null || cible == null) return;
            ScrollRect sr = listeDefilante.Defilement;
            Canvas.ForceUpdateCanvases();
            RectTransform contenu = sr.content;
            float yHaut = contenu.InverseTransformPoint(cible.TransformPoint(new Vector3(0f, cible.rect.yMax, 0f))).y;   // le pivot du contenu est EN HAUT : 0 en haut, négatif en bas
            float maxDecalage = Mathf.Max(0f, contenu.rect.height - sr.viewport.rect.height);
            sr.verticalNormalizedPosition = maxDecalage <= 0f ? 1f : 1f - Mathf.Clamp01((-yHaut - Px(6f)) / maxDecalage);
        }

        /// <summary>Titre : le mot du menu (nommer-pareil §5, ligne ㉛). Sous-titre : une synthèse d'interface.</summary>
        private void RendreTitre()
        {
            titreTexte.text = Libelle.Gabarit("plus.entree.la_loi", "La loi");
            sousTitreTexte.text = Libelle.De("loi", "sous_titre",
                "Vos avocats, et ce qu'ils peuvent faire pour vous.");
            TrackText(titreTexte.text);
            TrackText(sousTitreTexte.text);
        }

        /// <summary>§1 — Le roster déjà engagé (`lawyerRoster[]`, 5 clés MESURÉES). Chaque ligne :
        /// `lawyerLabel` AFFICHÉ TEL QUEL (prose anglaise servie par le back, TD-452 — ne JAMAIS
        /// le traduire côté client), un tag de tier COURT (résolveur `TierLabelCourt`), l'état de
        /// rétention (résolveur `TexteRetainer`), le nombre d'affaires (`activeCaseCount`, brut —
        /// ce n'est pas une correspondance domaine→apparence, juste un nombre), et le geste de
        /// rétention (`PUT .../retainer`, brief §2 : « c'est le SEUL geste qui reste au joueur une
        /// fois l'avocat recruté, donc il porte l'écran »).</summary>
        private void RendreRoster(LawyerDto[] roster)
        {
            ViderEnfants(rosterRoot);

            TrackText(NouveauTitron(rosterRoot, "RosterLabel", Libelle.De("loi", "bloc", "VOS AVOCATS")).text);

            if (roster == null || roster.Length == 0)
            {
                TextMeshProUGUI vide = NouveauTexteFiche(rosterRoot, "RosterVide",
                    MessageRosterVide, 9f,
                    EncreSourde, false);
                TrackText(vide.text);
                return;
            }

            foreach (LawyerDto avocat in roster)
            {
                GameObject bloc = NouveauUI("Avocat_" + avocat.lawyerId, rosterRoot);
                AjouterFond(bloc, DesignTokens.Current.surfaceRow);
                VerticalLayoutGroup vc = bloc.AddComponent<VerticalLayoutGroup>();
                vc.padding = new RectOffset(PxTrait(8f), PxTrait(8f), PxTrait(6f), PxTrait(6f));
                vc.spacing = Px(3f);
                vc.childControlWidth = true; vc.childControlHeight = true;
                vc.childForceExpandWidth = true; vc.childForceExpandHeight = false;
                AddLayoutElement(bloc, flexibleHeight: 0);

                GameObject ligneNom = NouveauUI("Ligne", bloc.transform);
                HorizontalLayoutGroup h = ligneNom.AddComponent<HorizontalLayoutGroup>();
                h.spacing = Px(6f);
                h.childControlWidth = true; h.childControlHeight = true;
                h.childForceExpandWidth = true; h.childForceExpandHeight = false;
                AddLayoutElement(ligneNom, minHeight: Px(16f), flexibleHeight: 0);

                // `avocat.lawyerLabel` = prose SERVIE, jamais `Libelle.De` (ce n'est pas une
                // phrase fermée d'interface — TD-452, voir le commentaire de méthode).
                TextMeshProUGUI nom = NouveauTexteFiche(ligneNom.transform, "Nom",
                    avocat.lawyerLabel ?? "?", 9.5f, DesignTokens.Current.onSurfacePrimary, true);
                AddLayoutElement(nom.gameObject, flexibleWidth: 1);
                TrackText(nom.text);

                TextMeshProUGUI tag = NouveauTexteFiche(ligneNom.transform, "Tier",
                    LoiResolvers.TierLabelCourt(avocat.tier), 7.5f,
                    DesignTokens.Current.onSurfaceMuted, false);
                tag.alignment = TextAlignmentOptions.Right;
                TrackText(tag.text);

                TextMeshProUGUI etat = NouveauTexteFiche(bloc.transform, "Retainer",
                    TexteDeRetenue(avocat), 8f,
                    avocat.retainer ? VertBon : DesignTokens.Current.onSurfaceMuted, false);
                TrackText(etat.text);

                TextMeshProUGUI affaires = NouveauTexteFiche(bloc.transform, "Affaires",
                    TexteCompteAffaires(avocat.activeCaseCount), 8f,
                    DesignTokens.Current.onSurfaceMuted, false);
                TrackText(affaires.text);

                // TD-2601 : le commis d'office n'a pas de rétention, le back refuse toujours (400) — pas de bouton.
                if (!EstPaye(avocat)) continue;
                string lawyerId = avocat.lawyerId;
                bool nouvelEtat = !avocat.retainer;
                BoutonDeBloc(bloc.transform, "BoutonRetainer",
                    LoiResolvers.MotDuBoutonRetainer(avocat.retainer),
                    () => BasculerRetainer(lawyerId, nouvelEtat));
            }
        }

        /// <summary>Le bouton d'une plaque (rétention, « Confier ») — un seul site `Retour.NouveauBouton` pour les deux.</summary>
        private Button BoutonDeBloc(Transform parent, string nom, string texte, UnityEngine.Events.UnityAction geste)
        {
            GameObject bouton = NouveauUI(nom, parent);
            AjouterFond(bouton, DesignTokens.Current.surfaceRaised).raycastTarget = true;
            Button b = Retour.NouveauBouton(bouton);
            b.targetGraphic = bouton.GetComponent<Image>();
            b.onClick.AddListener(geste);
            HorizontalLayoutGroup hb = bouton.AddComponent<HorizontalLayoutGroup>();
            hb.padding = new RectOffset(PxTrait(10f), PxTrait(10f), PxTrait(6f), PxTrait(6f));
            hb.childAlignment = TextAnchor.MiddleCenter;
            hb.childControlWidth = true; hb.childControlHeight = true;
            AddLayoutElement(bouton, preferredHeight: Px(22f), flexibleHeight: 0);

            TextMeshProUGUI libBouton = NouveauTexteFiche(bouton.transform, "Libelle", texte, 8f, DesignTokens.Current.onSurfacePrimary, true);
            TrackText(libBouton.text);
            return b;
        }

        /// <summary>L'état de rétention, suivi du tarif CONTRACTÉ quand il est servi. ⛔ Rien ne le prélève : aucun mot de débit.</summary>
        private static string TexteDeRetenue(LawyerDto avocat)
        {
            string etat = LoiResolvers.TexteRetainer(avocat.retainer);
            string montant = Argent.Servi(avocat.TarifContracteCents);
            return montant == null ? etat : etat + " · " + Libelle.Gabarit("loi.bloc.tarif_contracte_montant", "tarif contracté\u00A0: {montant}",
                new System.Collections.Generic.Dictionary<string, string> { { "montant", montant } });
        }

        /// <summary>Le compte d'affaires, par avocat comme pour la section : une seule source.</summary>
        private static string TexteCompteAffaires(int n) =>
            Libelle.Gabarit("loi.bloc.affaires_en_cours_compte",
                "{n, plural, =0 {0 affaire en cours} one {# affaire en cours} other {# affaires en cours}}",
                new Dictionary<string, string> { { "n", n.ToString(System.Globalization.CultureInfo.InvariantCulture) } });

        /// <summary>PRIX EXACTS — le devis d'embauche d'un palier : la carte servie par palier (roster vide compris), sinon l'avocat de ce palier
        /// au roster. Ni l'un ni l'autre ⇒ null ⇒ aucun montant sur la carte.</summary>
        private static string PrixDuPalier(GetLegalResponseDto dto, string tier)
        {
            if (dto.PrixParPalierCents != null && dto.PrixParPalierCents.TryGetValue(tier, out string servi) && !string.IsNullOrEmpty(servi))
                return servi;
            foreach (LawyerDto a in dto.lawyerRoster ?? new LawyerDto[0])
                if (a != null && a.tier == tier && !string.IsNullOrEmpty(a.PrixDEmbaucheCents)) return a.PrixDEmbaucheCents;
            return null;
        }

        /// <summary>§2 — Recrutement, copie VERBATIM de m-68 (« Lui trouver un avocat » /
        /// « Trois façons de le défendre. Aucune n'est sans revers. » — ce COUPLE-là reste
        /// PROPRE à une affaire active et n'est donc PAS repris ici, voir `RendreTitre`) : les
        /// TROIS cartes « Commis d'office » (informative, pas de route — badge « EN PLACE »),
        /// « Un cabinet » (`tier=boutique`, badge « DISPONIBLE ») et « La filière »
        /// (`tier=corruption_pipeline`, badge « À VOS RISQUES »), plus le paragraphe
        /// d'avertissement sur la filière. Les deux dernières sont CLIQUABLES —
        /// `POST /v1/me/legal/lawyers`.
        /// ⚠️ L'EYEBROW « QUI PEUT VOUS DÉFENDRE » (adapté depuis « QUI PEUT LE DÉFENDRE » — cet
        /// écran n'a personne de spécifique « à défendre ») N'EST PAS une citation exacte, voir
        /// Tools/loi-implementation-notes.md § Deviations.</summary>
        private void RendreRecrutement(GetLegalResponseDto dto)
        {
            ViderEnfants(recruteRoot);

            TrackText(NouveauTitron(recruteRoot, "RecruteLabel", Libelle.De("loi", "bloc", "QUI PEUT VOUS DÉFENDRE")).text);

            // ㉛ A3 / B2 (juge du 07/10) : la PASTILLE est encadrée (`.tag{border:1px solid currentColor}`) et sa couleur, comme son cadre,
            // vient de la recette mesurée du cadre 68 — « EN PLACE » est le vert #7fc99a (`Tag`), plus le turquoise du jeton de succès.
            ConstruireCarteAvocat(recruteRoot, "commis_d_office", "Commis d’office",
                "gratuit — il fait ce qu'il peut", "EN PLACE", DecorsDeScene.Filets.Loi.Tag, null);
            ConstruireCarteAvocat(recruteRoot, "un_cabinet", "Un cabinet",
                "ça coûte — il connaît les juges", "DISPONIBLE", DecorsDeScene.Filets.Loi.Tag_2,
                "boutique", PrixDuPalier(dto, "boutique"));
            ConstruireCarteAvocat(recruteRoot, "la_filiere", "La filière",
                "ça coûte cher — et ça peut se retourner", "À VOS RISQUES",
                DecorsDeScene.Filets.Loi.Tag_3, "corruption_pipeline", PrixDuPalier(dto, "corruption_pipeline"));

            // ㉛ B3 : `.pl-rien{margin-top:10px;padding:8px 10px;border-left:2px solid #3b4650;font:6.9px/1.35}` et `b{font-weight:600}` sur « filière »
            GameObject avert = NouveauUI("AvertissementFiliere", recruteRoot);
            VerticalLayoutGroup va = avert.AddComponent<VerticalLayoutGroup>();
            va.padding = new RectOffset(PxTrait(2f) + PxTrait(10f), PxTrait(10f), PxTrait(8f), PxTrait(8f));   // filet 2 + padding 10 (juge C5)
            va.childControlWidth = true; va.childControlHeight = true;
            va.childForceExpandWidth = true; va.childForceExpandHeight = false;
            AddLayoutElement(avert, flexibleHeight: 0);
            Filets.Poser((RectTransform)avert.transform, DecorsDeScene.Filets.Loi.PlRien);
            TextMeshProUGUI info = NouveauTexteFiche(avert.transform, "InfoFiliere",
                MettreEnGras(Libelle.De("loi", "bloc",
                    "La filière fait classer une affaire sans procès — mais elle se sert de gens " +
                    "qui, un jour, peuvent parler à leur tour."), Libelle.De("loi", "bloc", "filière"))
                    .Replace("<b>", "<color=#" + ColorUtility.ToHtmlStringRGB(EncreDuDit) + "><b>").Replace("</b>", "</b></color>"),   // `.pl-rien b{color:#cdd6e0}`
                6.9f, EncreSourde, false);
            info.enableWordWrapping = true;
            TrackText(info.text.Replace("<color=#" + ColorUtility.ToHtmlStringRGB(EncreDuDit) + ">", "").Replace("</color>", "")
                               .Replace("<b>", "").Replace("</b>", ""));   // le corpus scanné reste le texte SERVI, sans balise
            // La limite du passe-droit se dit AVANT de payer, toujours, avec ou sans affaire.
            TextMeshProUGUI limite = NouveauTexteFiche(avert.transform, "InfoLimite",
                Libelle.De("loi", "bloc", "Le passe-droit ne fait classer que les charges légères."), 6.9f, EncreSourde, false);
            limite.enableWordWrapping = true;
            TrackText(limite.text);
        }

        /// <summary>Le mot nommé, en gras, dans la phrase SERVIE (sa première occurrence, sans égard à la casse) ; la phrase telle quelle s'il n'y est pas.</summary>
        private static string MettreEnGras(string phrase, string mot)
        {
            if (string.IsNullOrEmpty(phrase) || string.IsNullOrEmpty(mot)) return phrase;
            int i = phrase.IndexOf(mot, System.StringComparison.OrdinalIgnoreCase);
            if (i < 0) return phrase;
            return phrase.Substring(0, i) + "<b>" + phrase.Substring(i, mot.Length) + "</b>" + phrase.Substring(i + mot.Length);
        }

        /// <summary>Les trois messages de l'état vide — UNE source : l'écran les rend, les tests les lisent ICI. Mesuré le
        /// 2026-09-22 (gate client, partie 1) : `EcranLoiE1` recopiait la troisième phrase et a rougi quand l'atelier l'a
        /// réécrite (ebf97d1e) ; une seconde copie du texte diverge au premier lot de copie.</summary>
        public static string MessageRosterVide => Libelle.De("loi", "bloc", "Vous n’avez encore engagé personne.");
        public static string MessageAffairesVide => Libelle.De("loi", "bloc", "Aucune affaire en cours.");
        public static string NoteAffaires => Libelle.De("loi", "bloc", "Une affaire naît d'une descente — rien ici n'en crée.");

        /// <summary>Une carte de m-68 — verbatim (titre/sous-titre/badge). `tier == null` ⇒
        /// carte informative sans bouton (« Commis d'office » : aucune route ne le recrute, il
        /// est le repli par défaut). `tier != null` ⇒ bouton câblé sur `RecruterAvocat(tier)`.</summary>
        /// <summary>L'état de chaque carte d'avocat (cadre 68, correspondance de CLIENT-1 du 08/10) : FIXE par carte.</summary>
        private static EtatDeBloc EtatDeLaCarte(string idStable)
        {
            switch (idStable)
            {
                case "commis_d_office": return DecorsDeScene.Etats.Loi.Pris;
                case "la_filiere": return DecorsDeScene.Etats.Loi.Risque;
                default: return DecorsDeScene.Etats.Loi.Neutre;
            }
        }

        private void ConstruireCarteAvocat(Transform parent, string idStable, string titreLitteral,
            string sousTitreLitteral, string badgeLitteral, SpecFilet[] recettePastille, string tier, string prixCents = null)
        {
            GameObject carte = NouveauUI("Carte_" + idStable, parent);
            // `.pl-choix` : l'ÉTAT de la carte (fond ET bord ensemble, `Filets.Etat` refuse un bord égal au fond — le A du juge sur ㉛).
            Image fondCarte = AjouterFond(carte, DesignTokens.Current.surfaceRow);
            Filets.Etat((RectTransform)carte.transform, fondCarte, EtatDeLaCarte(idStable));
            // `.pl-choix{display:flex;align-items:center;gap:9px;padding:8px 10px}` : le bloc nom + sous-ligne à gauche, la pastille à droite, CENTRÉE
            HorizontalLayoutGroup h = carte.AddComponent<HorizontalLayoutGroup>();
            h.padding = new RectOffset(PxTrait(11f), PxTrait(11f), PxTrait(9f), PxTrait(9f));   // `.pl-choix` padding 8/10 + border 1 (juge C2)
            h.spacing = Px(9f);
            h.childAlignment = TextAnchor.MiddleLeft;
            h.childControlWidth = true; h.childControlHeight = true;
            h.childForceExpandWidth = false; h.childForceExpandHeight = false;
            AddLayoutElement(carte, flexibleHeight: 0);

            GameObject nom = NouveauUI("Nom", carte.transform);   // `.n{flex:1;min-width:0}`
            VerticalLayoutGroup v = nom.AddComponent<VerticalLayoutGroup>();
            v.spacing = Px(2f);
            v.childControlWidth = true; v.childControlHeight = true;
            v.childForceExpandWidth = true; v.childForceExpandHeight = false;
            AddLayoutElement(nom, flexibleWidth: 1);

            TextMeshProUGUI titre = NouveauTexteFiche(nom.transform, "Titre",
                Argent.Suivi(Libelle.De("loi", "bloc", titreLitteral), prixCents), 9f, DesignTokens.Current.onSurfacePrimary, true);
            titre.font = DesignTokens.Current.hudSerifFont;   // `.n b{font:700 9px 'DejaVu Serif'}`
            TrackText(titre.text);

            TextMeshProUGUI sous = NouveauTexteFiche(nom.transform, "SousTitre",
                Libelle.De("loi", "bloc", sousTitreLitteral), 6.4f, EncreSourde, false);
            sous.enableWordWrapping = true;
            TrackText(sous.text);

            // `.tag{font:700 6.6px;letter-spacing:.8px;border:1px solid currentColor;border-radius:2px;padding:3px 5px}` : le cadre ET l'encre sont
            // celles de la recette mesurée (`currentColor` = la couleur du texte).
            GameObject pastille = NouveauUI("Pastille", carte.transform);
            HorizontalLayoutGroup hp = pastille.AddComponent<HorizontalLayoutGroup>();
            hp.padding = new RectOffset(PxTrait(6f), PxTrait(6f), PxTrait(3f), PxTrait(3f));   // padding 3/5 + trait 1 en largeur (juge C3)
            hp.childControlWidth = true; hp.childControlHeight = true;
            hp.childForceExpandWidth = false; hp.childForceExpandHeight = false;
            AddLayoutElement(pastille, flexibleWidth: 0);
            Filets.Poser((RectTransform)pastille.transform, recettePastille);
            TextMeshProUGUI badge = NouveauTexteFiche(pastille.transform, "Badge",
                Libelle.De("loi", "badge", badgeLitteral), 6.6f, recettePastille[0].Couleur.Resoudre(), true);
            badge.characterSpacing = 12f;   // .8px sur 6,6px ≈ .12em
            badge.enableWordWrapping = false;
            TrackText(badge.text);

            if (tier == null) return;   // « Commis d'office » — informatif seul, aucune route.

            fondCarte.raycastTarget = true;   // seule une carte qui recrute se touche
            Button b = Retour.NouveauBouton(carte);
            b.targetGraphic = carte.GetComponent<Image>();
            b.onClick.AddListener(() => RecruterAvocat(tier));
        }

        /// <summary>§3 — Affaires en cours. Vide : deux phrases. Sinon le compte, puis une plaque par affaire (B3, « dire comment agir ») :
        /// le prévenu et les jours restants, qui la défend, et « Confier à … » pour chaque avocat payé qui ne l'a pas. Jamais `defendantLabel`
        /// (il porte un identifiant). « LE FAIRE PLAIDER » et « FAIRE CLASSER L’AFFAIRE » si leur bande est offerte.</summary>
        private void RendreAffaires(LegalCaseDto[] cases, LawyerDto[] roster)
        {
            ViderEnfants(affairesRoot);
            boutonsConfier.Clear();

            TrackText(NouveauTitron(affairesRoot, "AffairesLabel", Libelle.De("loi", "bloc", "AFFAIRES EN COURS")).text);

            int n = cases?.Length ?? 0;
            if (n == 0)
            {
                TextMeshProUGUI vide = NouveauTexteFiche(affairesRoot, "AffairesVide",
                    MessageAffairesVide, 9f,
                    EncreSourde, false);
                TrackText(vide.text);

                TextMeshProUGUI note = NouveauTexteFiche(affairesRoot, "AffairesNote",
                    NoteAffaires, 7.5f,
                    EncreSourde, false);
                note.enableWordWrapping = true;
                TrackText(note.text);
                return;
            }

            TextMeshProUGUI compte = NouveauTexteFiche(affairesRoot, "AffairesCompte",
                TexteCompteAffaires(n),
                9f, DesignTokens.Current.onSurfacePrimary, true);
            TrackText(compte.text);

            foreach (LegalCaseDto affaire in cases)
                if (affaire != null) RendreUneAffaire(affaire, roster ?? new LawyerDto[0]);
        }

        private void RendreUneAffaire(LegalCaseDto affaire, LawyerDto[] roster)
        {
            GameObject bloc = NouveauUI("Affaire_" + affaire.caseId, affairesRoot);
            AjouterFond(bloc, DesignTokens.Current.surfaceRow);
            VerticalLayoutGroup v = bloc.AddComponent<VerticalLayoutGroup>();
            v.padding = new RectOffset(PxTrait(8f), PxTrait(8f), PxTrait(6f), PxTrait(6f));
            v.spacing = Px(3f);
            v.childControlWidth = true; v.childControlHeight = true;
            v.childForceExpandWidth = true; v.childForceExpandHeight = false;
            AddLayoutElement(bloc, flexibleHeight: 0);

            GameObject ligne = NouveauUI("Ligne", bloc.transform);
            HorizontalLayoutGroup h = ligne.AddComponent<HorizontalLayoutGroup>();
            h.spacing = Px(6f);
            h.childControlWidth = true; h.childControlHeight = true;
            h.childForceExpandWidth = false; h.childForceExpandHeight = false;
            AddLayoutElement(ligne, minHeight: Px(16f), flexibleHeight: 0);

            TextMeshProUGUI prevenu = NouveauTexteFiche(ligne.transform, "Prevenu",
                LoiResolvers.MotDuPrevenu(affaire) ?? "", 9.5f, DesignTokens.Current.onSurfacePrimary, true);
            AddLayoutElement(prevenu.gameObject, flexibleWidth: 1);
            TrackText(prevenu.text);

            TextMeshProUGUI jours = NouveauTexteFiche(ligne.transform, "Jours",
                Libelle.Gabarit("loi.bloc.encore_n_jours", "{n, plural, one {encore # jour} other {encore # jours}}",
                    new Dictionary<string, string> { { "n", affaire.daysRemaining.ToString(System.Globalization.CultureInfo.InvariantCulture) } }),
                8f, DesignTokens.Current.onSurfaceMuted, false);
            jours.alignment = TextAlignmentOptions.Right;
            TrackText(jours.text);

            // Back d'avant le lot (`defendantI18n.key` vide) : il ne dit ni qui défend ni n'accepte de « Confier » — ni ligne ni bouton.
            if (!string.IsNullOrEmpty(affaire.defendantI18n?.key)) RendreLaDefense(bloc.transform, affaire, roster);
            // « Faire plaider » ne dépend que de la bande servie ; bande absente (back plus ancien) ⇒ pas de geste.
            if (affaire.pleaOffer == "offered") BoutonPlaider(bloc.transform, affaire);
            // « Faire classer » DÉBITE : la bande ouvre le geste, et il ne s'offre pas sans son montant.
            if (OffreLeClassement(affaire)) BoutonClasser(bloc.transform, affaire);
        }

        private static bool OffreLeClassement(LegalCaseDto affaire) =>
            affaire.payoffOffer == "offered" && Argent.Servi(affaire.PrixDuClassementCents) != null;

        private void RendreLaDefense(Transform bloc, LegalCaseDto affaire, LawyerDto[] roster)
        {
            LawyerDto defenseur = null;
            foreach (LawyerDto a in roster)
                if (a != null && !string.IsNullOrEmpty(affaire.lawyerId) && a.lawyerId == affaire.lawyerId) defenseur = a;
            TextMeshProUGUI defense = NouveauTexteFiche(bloc, "Defense",
                Libelle.Gabarit("loi.bloc.defendue_par", "Défense\u00A0: {nom}",
                    new Dictionary<string, string> { { "nom", LoiResolvers.NomDeLAvocat(defenseur) } }),
                8f, DesignTokens.Current.onSurfaceMuted, false);
            TrackText(defense.text);

            foreach (LawyerDto a in roster)
            {
                // Un avocat brûlé garde son bouton : le client ne connaît pas cet état (TD-1067), le refus le dit.
                if (!EstPaye(a) || a.lawyerId == affaire.lawyerId) continue;
                string caseId = affaire.caseId, lawyerId = a.lawyerId;
                Button b = BoutonDeBloc(bloc, "BoutonConfier",
                    Libelle.Gabarit("loi.bouton.confier_a", "CONFIER L\u2019AFFAIRE À {nom}",
                        new Dictionary<string, string> { { "nom", LoiResolvers.NomDeLAvocat(a) } }),
                    () => Confier(caseId, lawyerId));
                b.interactable = !envoiEnCours;
                boutonsConfier.Add(b);
            }
        }

        // ═══ Le geste « Confier l'affaire » (`POST .../cases/:id/lawyer`) ═══════════════════════════════════════════════════════════

        /// <summary>« Plaider coûte » L2a : bande `full` ⇒ l'avertissement REMPLACE « il plaide, et c’est fini » sous le geste. La bande renvoyée
        /// (`vue`) est figée ICI, au rendu, avec la phrase montrée — jamais relue à l'envoi ; `full` seulement si la phrase est à l'écran.
        /// Bande absente ou hors domaine ⇒ rien n'est renvoyé.</summary>
        private void BoutonPlaider(Transform parent, LegalCaseDto affaire)
        {
            string caseId = affaire.caseId, sousTexte = null, vue = null;
            bool avertit = false;
            if (affaire.pleaDisclosure == BandeFull)
            {
                sousTexte = Libelle.Gabarit("loi.bloc.s_il_plaide_il_livre_tout_ce_qu_il_sait_encore",
                    "S\u2019il plaide, il livre à la police tout ce qu\u2019il sait encore, à commencer par l\u2019endroit d\u2019où il travaillait.");
                avertit = !string.IsNullOrWhiteSpace(sousTexte);
                if (avertit) vue = BandeFull;
            }
            else if (affaire.pleaDisclosure == BandeNone) vue = BandeNone;
            if (!avertit) sousTexte = Libelle.De("loi", "bloc", "il plaide, et c’est fini");
            BoutonIrreversible(parent, "BoutonPlaider", Libelle.De("loi", "bouton", "LE FAIRE PLAIDER"), sousTexte,
                () => Plaider(caseId, vue), garderLeSousTexte: avertit);
        }

        // Les deux valeurs de `pleaDisclosure` / `plea_disclosure_seen`.
        private const string BandeFull = "full", BandeNone = "none";

        private void BoutonClasser(Transform parent, LegalCaseDto affaire)
        {
            string caseId = affaire.caseId;
            BoutonIrreversible(parent, "BoutonClasser",
                Argent.Suivi(Libelle.De("loi", "bouton", "FAIRE CLASSER L’AFFAIRE"), affaire.PrixDuClassementCents),
                Libelle.De("revue", "bloc", "appui long"), () => FaireClasser(caseId));
        }

        /// <summary>Un geste irréversible de la ligne : un APPUI LONG (`LongPressButton`), jamais un `Button`. Un appui court n'envoie rien et dit
        /// « appui long » en légende — sous le sous-texte, qui reste, quand c'est un avertissement (`garderLeSousTexte`).</summary>
        private void BoutonIrreversible(Transform parent, string nom, string texte, string sousTexte, System.Action geste,
                                        bool garderLeSousTexte = false)
        {
            GameObject bouton = NouveauUI(nom, parent);
            AjouterFond(bouton, DesignTokens.Current.surfaceRaised).raycastTarget = true;
            VerticalLayoutGroup v = bouton.AddComponent<VerticalLayoutGroup>();
            v.padding = new RectOffset(PxTrait(10f), PxTrait(10f), PxTrait(6f), PxTrait(6f));
            v.spacing = Px(2f);
            v.childAlignment = TextAnchor.MiddleCenter;
            v.childControlWidth = true; v.childControlHeight = true;
            v.childForceExpandWidth = true; v.childForceExpandHeight = false;
            AddLayoutElement(bouton, minHeight: Px(22f), flexibleHeight: 0);

            TextMeshProUGUI libelle = NouveauTexteFiche(bouton.transform, "Libelle", texte, 8f, DesignTokens.Current.onSurfacePrimary, true);
            libelle.alignment = TextAlignmentOptions.Center;
            libelle.enableWordWrapping = true;
            TrackText(libelle.text);

            TextMeshProUGUI legende = NouveauTexteFiche(bouton.transform, "Legende", sousTexte, 6.4f, EncreSourde, false);
            legende.alignment = TextAlignmentOptions.Center;
            legende.enableWordWrapping = true;
            TrackText(legende.text);

            LongPressButton appui = bouton.AddComponent<LongPressButton>();
            appui.OnLongPressCompleted += geste;
            appui.OnShortTap += () =>
            {
                string indice = Libelle.De("revue", "bloc", "appui long");
                legende.text = garderLeSousTexte ? sousTexte + "\n" + indice : indice;
                TrackText(legende.text);
            };
        }

        // ═══ Un envoi à la fois sur l'écran : « Confier », plaider, faire classer, embauche, rétention ══════════════════════════════════════════════

        private bool envoiEnCours;

        /// <summary>false : un envoi est en vol, l'appui est ignoré SANS rien effacer. true : le verrou est pris, et la phrase du geste
        /// précédent (résultat, refus, solde) s'efface.</summary>
        private bool PrendreLeVerrou()
        {
            if (envoiEnCours) return false;
            envoiEnCours = true;
            ActiverLesBoutonsConfier(false);
            PhraseDuResultat = null;
            PhraseDuRefus = null;
            soldeApresCents = null;
            RendreMessageErreur();
            return true;
        }

        private void RendreLeVerrou()
        {
            envoiEnCours = false;
            ActiverLesBoutonsConfier(true);
        }

        // ═══ Le geste « faire plaider » (`POST .../cases/:id/plea`) ═════════════════════════════════════════════════════════════════

        /// <summary>La phrase du dernier geste réussi : elle vit HORS de la ligne d'affaire, qui disparaît avec l'affaire.</summary>
        public string PhraseDuResultat { get; private set; }
        public bool DernierPlaidoyerOk { get; private set; }

        public void Plaider(string caseId, string bandeVue) => StartCoroutine(PlaiderEtRecharger(caseId, bandeVue));

        /// <summary>Crochet de test : awaitable, contrairement à `Plaider()`. `bandeVue` = ce qui était à l'écran à l'appui (null ⇒ champ omis).
        /// Sur 409 : relecture, texte à jour, nouvel appui long exigé ; aucun renvoi, et la clé d'idempotence est neuve à chaque envoi.</summary>
        public IEnumerator PlaiderEtRecharger(string caseId, string bandeVue)
        {
            if (!PrendreLeVerrou()) yield break;
            try
            {
                DernierPlaidoyerOk = false;
                string erreur = null;
                PostLegalCasesPleaResponseDto rep = null;
                yield return client.PostLegalCasesPlea(token, caseId, new PostLegalCasesPleaBody { plea_disclosure_seen = bandeVue },
                    dto => rep = dto,
                    (code, msg) => erreur = $"{code}: {msg}");
                if (erreur != null)
                {
                    DerniereErreur = erreur;
                    yield return DireLeRefusPuisRelire();
                    yield break;
                }
                DernierPlaidoyerOk = true;
                DerniereErreur = null;
                if (bandeVue == BandeFull)
                    PhraseDuResultat = Libelle.Gabarit("hl.outcome.legal_case.executed_full",
                        "Il a plaidé, et il a tout dit à la police. L\u2019affaire est close.");
                else
                    PhraseDuResultat = Libelle.Gabarit("hl.outcome.legal_case.executed",
                        "L\u2019avocat a négocié un arrangement. L\u2019affaire se solde à moindre peine.");
                Adopter(rep.activeCases, rep.lawyerRoster, rep.PrixParPalierCents, rep.speaker);
                yield return null;   // les anciennes lignes ne sont détruites qu'en fin de frame
                DefilerJusqua((RectTransform)erreurRoot);
            }
            finally { RendreLeVerrou(); }
        }

        /// <summary>Le refus d'un geste de clôture : la phrase (lue AVANT la relecture, qui l'écrase), puis le panneau RELU sans passer par
        /// `Charger()` (il efface la phrase) — sinon un 409 laisse une ligne fantôme. Relecture en échec ⇒ l'écran reste tel quel.</summary>
        private IEnumerator DireLeRefusPuisRelire()
        {
            PhraseDuRefus = client.DernierePhraseDeRefus
                ?? Libelle.Gabarit("autonomie.resultat.l_action_n_a_pas_abouti", "L\u2019action n\u2019a pas abouti.");
            RendreMessageErreur();
            GetLegalResponseDto relu = null;
            yield return client.GetLegal(token, dto => relu = dto, (c, msg) => { });
            if (relu != null) Adopter(relu.activeCases, relu.lawyerRoster, relu.PrixParPalierCents, relu.speaker);
        }

        // ═══ Le geste « faire classer » (`POST .../cases/:id/payoff`) — il DÉBITE ══════════════════════════════════════════════════

        // La clé d'un envoi dont on ne sait pas s'il est parti, PAR AFFAIRE (jamais celle d'une autre), réémise au prochain essai.
        private readonly Dictionary<string, string> clesDeClassement = new Dictionary<string, string>();
        public bool DernierClassementOk { get; private set; }
        // Les affaires dont un classement est resté à issue INCONNUE. Distincte de la clé (oubliée sur un 409) : tant qu'une affaire y est,
        // TOUT refus peut suivre le débit du premier envoi (409 d'état, 4xx sans code d'un proxy). Levée sur un 200 ou un refus
        // `INSUFFICIENT_FUNDS` (409 : l'affaire était encore active, rien débité).
        private readonly HashSet<string> classementsEnDoute = new HashSet<string>();

        public void FaireClasser(string caseId) => StartCoroutine(ClasserEtRecharger(caseId));

        /// <summary>Crochet de test : awaitable, contrairement à `FaireClasser()`.</summary>
        public IEnumerator ClasserEtRecharger(string caseId)
        {
            if (!PrendreLeVerrou()) yield break;
            try
            {
                DernierClassementOk = false;
                bool reemise = clesDeClassement.TryGetValue(caseId, out string cle);
                if (!reemise) cle = System.Guid.NewGuid().ToString();
                clesDeClassement[caseId] = cle;   // AVANT l'envoi : un écran désactivé en plein vol la garde
                DerniereCleDIdempotence = cle;
                string erreur = null;
                long code = 0;
                PostLegalCasesPayoffResponseDto rep = null;
                yield return client.PostLegalCasesPayoff(token, caseId, new PostLegalCasesPayoffBody(),
                    dto => rep = dto,
                    (c, msg) => { code = c; erreur = $"{c}: {msg}"; }, cle);
                bool inconnue = erreur != null && IssueInconnue(code);
                if (!inconnue) clesDeClassement.Remove(caseId);
                if (inconnue || reemise) classementsEnDoute.Add(caseId);   // `reemise` : un envoi resté sans réponse (écran désactivé en plein vol)
                if (erreur == null || client.DernierCodeApi == "INSUFFICIENT_FUNDS") classementsEnDoute.Remove(caseId);
                if (erreur != null)
                {
                    DerniereErreur = erreur;
                    if (classementsEnDoute.Contains(caseId))
                    {
                        RelectureDuPortefeuille.Demander();   // le débit a pu avoir lieu
                        yield return DireQuOnNeSaitPasPuisRelire(caseId);
                    }
                    else yield return DireLeRefusPuisRelire();
                    yield break;
                }
                DernierClassementOk = true;
                DerniereErreur = null;
                PhraseDuResultat = Libelle.Gabarit("loi.resultat.l_affaire_est_classee_sans_proces", "L\u2019affaire est classée, sans procès.");
                RelectureDuPortefeuille.Demander();
                GetLegalResponseDto relu = null;
                // Clé réémise : la réponse peut être l'instantané mémorisé. Le panneau se RELIT, le solde rejoué ne s'affiche pas.
                if (reemise) yield return client.GetLegal(token, dto => relu = dto, (c, msg) => { });
                else soldeApresCents = rep.SoldeApresCents;
                if (relu != null) Adopter(relu.activeCases, relu.lawyerRoster, relu.PrixParPalierCents, relu.speaker);
                else Adopter(rep.activeCases, rep.lawyerRoster, rep.PrixParPalierCents, rep.speaker);
                yield return null;   // les anciennes lignes ne sont détruites qu'en fin de frame
                DefilerJusqua((RectTransform)erreurRoot);
            }
            finally { RendreLeVerrou(); }
        }

        /// <summary>Issue INCONNUE d'un classement (TD-1915), ou tout refus autre que « fonds insuffisants » tant que l'affaire est en doute : ni « n'a pas abouti » ni la phrase servie, l'argent a pu partir. « Réessayez »
        /// ne s'ajoute que si le panneau offre ENCORE le geste sur cette affaire (relu, ou resté tel quel si la relecture échoue). Affaire
        /// close : le back refuse sans débiter (`closeActiveCase`, une transaction), même à clé neuve après avoir quitté l'écran.</summary>
        private IEnumerator DireQuOnNeSaitPasPuisRelire(string caseId)
        {
            PhraseDuRefus = Libelle.Gabarit("loi.refus.la_ligne_a_coupe_on_ne_sait_pas_si_l_affaire_est_classee",
                "La ligne a coupé\u00A0: on ne sait pas si l\u2019affaire est classée.");
            RendreMessageErreur();
            GetLegalResponseDto relu = null;
            yield return client.GetLegal(token, dto => relu = dto, (c, msg) => { });
            if (relu == null || System.Array.Exists(relu.activeCases ?? new LegalCaseDto[0],
                    a => a != null && a.caseId == caseId && OffreLeClassement(a)))
                PhraseDuRefus = Libelle.Gabarit(
                    "loi.refus.la_ligne_a_coupe_on_ne_sait_pas_si_l_affaire_est_classee_reessayez_vous_ne_paierez_pas_deux_fois",
                    "La ligne a coupé\u00A0: on ne sait pas si l\u2019affaire est classée. Réessayez, vous ne paierez pas deux fois.");
            else RelectureDuPortefeuille.Demander();   // le débit a pu tomber entre la première demande et la relecture
            if (relu != null) Adopter(relu.activeCases, relu.lawyerRoster, relu.PrixParPalierCents, relu.speaker);
            else RendreMessageErreur();
            yield return null;   // les anciennes lignes ne sont détruites qu'en fin de frame
            DefilerJusqua((RectTransform)erreurRoot);   // l'affaire a pu disparaître : la phrase reste sous les yeux
        }

        private readonly List<Button> boutonsConfier = new List<Button>();
        public bool DerniereConfianceOk { get; private set; }

        public void Confier(string caseId, string lawyerId) => StartCoroutine(ConfierEtRecharger(caseId, lawyerId));

        /// <summary>Crochet de test : awaitable, contrairement à `Confier()`.</summary>
        public IEnumerator ConfierEtRecharger(string caseId, string lawyerId)
        {
            if (!PrendreLeVerrou()) yield break;
            try
            {
                DerniereConfianceOk = false;
                string erreur = null;
                GetLegalResponseDto rep = null;
                yield return client.ConfierAffaire(token, caseId, new PostLegalCaseLawyerBody { lawyer_id = lawyerId },
                    dto => rep = dto,
                    (code, msg) => erreur = $"{code}: {msg}");
                if (erreur != null)
                {
                    DerniereErreur = erreur;
                    PhraseDuRefus = client.DernierePhraseDeRefus
                        ?? Libelle.Gabarit("autonomie.resultat.l_action_n_a_pas_abouti", "L\u2019action n\u2019a pas abouti.");
                    RendreMessageErreur();
                    yield break;
                }
                DerniereConfianceOk = true;
                DerniereErreur = null;
                PhraseDuRefus = null;
                Adopter(rep.activeCases, rep.lawyerRoster, rep.PrixParPalierCents, rep.speaker);
            }
            finally { RendreLeVerrou(); }
        }

        private void ActiverLesBoutonsConfier(bool actifs)
        {
            foreach (Button b in boutonsConfier) if (b != null) b.interactable = actifs;
        }

        private void RendreMessageErreur()
        {
            ViderEnfants(erreurRoot);
            // La phrase du geste réussi, et — PRIX EXACTS — le solde servi après une embauche débitée (« Il vous reste … ») : composés ICI SEULEMENT.
            string reste = Argent.AvecLeReste(PhraseDuResultat, soldeApresCents);
            if (reste != null)
            {
                TextMeshProUGUI resultat = NouveauTexteFiche(erreurRoot, "SoldeApres", reste, 7.5f, VertBon, false);
                if (PhraseDuResultat != null) resultat.name = "Resultat";
                resultat.enableWordWrapping = true;
                TrackText(resultat.text);
            }
            // la phrase du refus (servie, sinon celle de l'écran), jamais `DerniereErreur` (garde de classe des refus)
            if (string.IsNullOrEmpty(PhraseDuRefus)) return;
            TextMeshProUGUI msg = NouveauTexteFiche(erreurRoot, "Erreur", PhraseDuRefus, 7.5f,
                RougeMauvais, false);
            msg.enableWordWrapping = true;
            TrackText(msg.text);
        }

        /// <summary>Repli NOMMÉ sur échec réseau — jamais une exception, jamais un écran noir
        /// (patron ㊲/㉘ : `Render(null)` a fait planter un autre écran de ce dépôt à la première
        /// ligne qui lisait le payload).</summary>
        private void RendreEtatIndisponible()
        {
            ViderEnfants(rosterRoot);
            ViderEnfants(recruteRoot);
            ViderEnfants(affairesRoot);
            ViderEnfants(erreurRoot);
            titreTexte.text = Libelle.De("loi", "titre", "Le parloir n'a pas répondu");
            // la phrase SERVIE du refus, sinon celle de l'écran — jamais `DerniereErreur` (garde de classe des refus)
            sousTitreTexte.text = PhraseDuRefus ?? Libelle.De("loi", "sous_titre", "Réessayez dans un instant.");
            TrackText(titreTexte.text);
            TrackText(sousTitreTexte.text);
        }

        // ═══ Le geste « recruter un avocat » ═══════════════════════════════════════════════════

        public void RecruterAvocat(string tier)
        {
            StartCoroutine(RecruterAvocatCoroutine(tier));
        }

        /// <summary>Crochet de test : awaitable, contrairement à `RecruterAvocat()`.</summary>
        public IEnumerator RecruterAvocatEtRecharger(string tier) => RecruterAvocatCoroutine(tier);

        // Issue inconnue d'un envoi qui DÉBITE (embauche, classement) : aucune réponse (ou un 2xx illisible), le même envoi encore en vol, un 5xx
        // ou un 401. Lit `DernierCodeApi` : à appeler avant toute autre requête.
        private bool IssueInconnue(long code) =>
            code == 0 || (code >= 200 && code < 300) || code >= 500 || code == 401 || client.DernierCodeApi == "IDEMPOTENCY_REQUEST_IN_FLIGHT";

        // C2-4b — embaucher DÉBITE. Deux gardes (trouvaille A-5-2) : le verrou d'envoi (un double appui n'envoie qu'une fois), et la
        // clé d'idempotence d'un envoi dont on ne sait pas s'il est parti, RÉÉMISE au prochain essai DU MÊME RANG (le back rejoue, il ne
        // redébite pas). Issue inconnue : aucune réponse, le même envoi encore en vol, un 5xx (passerelle : le back a pu débiter ; il efface lui-même
        // la clé sur ses 5xx) ou un 401 (le garde passe AVANT l'intercepteur : il ne dit rien du premier envoi). Toute autre réponse oublie la clé de
        // CE rang (un 4xx de la route est MÉMORISÉ et rejoué par le back : garder la clé bloquerait l'embauche).
        private readonly Dictionary<string, string> clesEnSuspens = new Dictionary<string, string>();
        /// <summary>L'Idempotency-Key émise au dernier envoi qui débite (embauche, classement) — crochet de test (elle ne s'affiche jamais).</summary>
        public string DerniereCleDIdempotence { get; private set; }

        // Unity n'exécute pas le `finally` d'une coroutine arrêtée : un écran désactivé ne garde pas son verrou.
        private void OnDisable() => RendreLeVerrou();

        private IEnumerator RecruterAvocatCoroutine(string tier)
        {
            if (!PrendreLeVerrou()) yield break;   // AVANT le premier yield et toute écriture d'état : un appui ignoré n'efface rien
            try
            {
                DernierRecrutementOk = false;
                var body = new PostLegalLawyersBody { tier = tier };
                bool reemise = clesEnSuspens.TryGetValue(tier, out string cle);
                if (!reemise) cle = System.Guid.NewGuid().ToString();
                clesEnSuspens[tier] = cle;
                DerniereCleDIdempotence = cle;
                string erreur = null;
                long code = 0;
                PostLegalLawyersResponseDto rep = null;
                yield return client.PostLegalLawyers(token, body,
                    dto => rep = dto,
                    (c, msg) => { code = c; erreur = $"{c}: {msg}"; }, cle);
                // Un 2xx en échec de transport (réponse coupée après les en-têtes) est lui aussi une issue inconnue.
                bool inconnue = erreur != null && IssueInconnue(code);
                if (!inconnue) clesEnSuspens.Remove(tier);
                if (erreur != null)
                {
                    DerniereErreur = erreur;
                    string servie = client.DernierePhraseDeRefus;   // table 70 — lue AVANT la relecture, qui l'écrase
                    if (client.DernierCodeApi == "RESOURCE_STATE_CONFLICT")
                    {
                        // Un avocat libre de ce rang existe déjà (le seul 409 de ce code sur la route ; « encore en vol » a le sien) : le premier envoi
                        // avait sans doute réussi (et débité). On le DIT — la clé servie du code est générique, donc muette — et on RELIT.
                        servie = Libelle.Gabarit("loi.resultat.vous_avez_deja_un_avocat_libre", "Vous avez déjà un avocat libre de ce rang.");
                        GetLegalResponseDto relu = null;
                        yield return client.GetLegal(token, dto => relu = dto, (c, msg) => { });
                        RelectureDuPortefeuille.Demander();
                        if (relu != null)
                        {
                            PhraseDuRefus = servie;
                            Adopter(relu.activeCases, relu.lawyerRoster, relu.PrixParPalierCents, relu.speaker);
                            yield break;
                        }
                    }
                    PhraseDuRefus = servie
                        ?? Libelle.Gabarit("loi.refus.l_embauche_n_a_pas_abouti_reessayez_plus_tard", "L\u2019embauche n\u2019a pas abouti. Réessayez plus tard.");
                    RendreMessageErreur();
                    yield break;
                }
                DernierRecrutementOk = true;
                DerniereErreur = null;
                PhraseDuRefus = null;
                if (Argent.Servi(rep.SoldeApresCents) != null) RelectureDuPortefeuille.Demander();
                if (reemise)
                {
                    // Clé réémise : la réponse peut être l'instantané mémorisé (jusqu'à 24 h). Le panneau se RELIT, le solde rejoué ne s'affiche pas.
                    GetLegalResponseDto relu = null;
                    yield return client.GetLegal(token, dto => relu = dto, (c, msg) => { });
                    if (relu != null) { Adopter(relu.activeCases, relu.lawyerRoster, relu.PrixParPalierCents, relu.speaker); yield break; }
                }
                else soldeApresCents = rep.SoldeApresCents;
                Adopter(rep.activeCases, rep.lawyerRoster, rep.PrixParPalierCents, rep.speaker);
            }
            finally { RendreLeVerrou(); }
        }

        /// <summary>Le panneau reçu d'un geste devient le chargement courant, puis se rend. TD-1890 : les réponses de POST/PUT ne déclarent pas
        /// toujours un `speaker` — sans valeur neuve, celui d'avant reste ; de même les prix par palier quand la réponse n'en porte aucun.</summary>
        private void Adopter(LegalCaseDto[] affaires, LawyerDto[] roster, Dictionary<string, string> prix, LocuteurServiDto locuteur = null)
        {
            GetLegalResponseDto avant = DernierChargement;
            DernierChargement = new GetLegalResponseDto
            {
                activeCases = affaires,
                lawyerRoster = roster,
                speaker = LoiResolvers.NomDuLocuteur(locuteur) != null ? locuteur : avant?.speaker,
                PrixParPalierCents = prix != null && prix.Count > 0 ? prix : avant?.PrixParPalierCents,
            };
            AppliquerEtat(DernierChargement);
        }

        // ═══ Le geste « rétention » (PUT .../retainer) — brief §2, le SEUL geste qui reste au
        // joueur une fois l'avocat recruté ═══════════════════════════════════════════════════════

        public void BasculerRetainer(string lawyerId, bool nouvelEtat)
        {
            StartCoroutine(BasculerRetainerCoroutine(lawyerId, nouvelEtat));
        }

        public IEnumerator BasculerRetainerEtRecharger(string lawyerId, bool nouvelEtat) =>
            BasculerRetainerCoroutine(lawyerId, nouvelEtat);

        private IEnumerator BasculerRetainerCoroutine(string lawyerId, bool nouvelEtat)
        {
            if (!PrendreLeVerrou()) yield break;
            try
            {
                DernierBasculementRetainerOk = false;
                var body = new PutLegalLawyersRetainerBody { active = nouvelEtat };
                string erreur = null;
                PutLegalLawyersRetainerResponseDto rep = null;
                yield return client.PutLegalLawyersRetainer(token, lawyerId, body,
                    dto => rep = dto,
                    (code, msg) => erreur = $"{code}: {msg}");
                if (erreur != null)
                {
                    DerniereErreur = erreur;
                    PhraseDuRefus = client.DernierePhraseDeRefus   // table 70
                        ?? Libelle.Gabarit("loi.refus.la_retention_n_a_pas_change_reessayez_plus_tard", "La rétention n\u2019a pas changé. Réessayez plus tard.");
                    RendreMessageErreur();
                    yield break;
                }
                DernierBasculementRetainerOk = true;
                DerniereErreur = null;
                PhraseDuRefus = null;
                Adopter(rep.activeCases, rep.lawyerRoster, rep.PrixParPalierCents, rep.speaker);
            }
            finally { RendreLeVerrou(); }
        }

        // ═══ Construction de la mise en page ═════════════════════════════════════════════════

        private void BuildLayout()
        {
            Canvas canvas = MafiaCleanCity.Shell.CanvasRacine.Resoudre(transform, mountParent);
            // ⛔ SOUS L'HÔTE, PAS SOUS `mountParent` (patron ㉘/gabarit corrigé) : bâtir sous
            // `mountParent` fait naître la feuille en FRÈRE de l'hôte — toute garde en
            // `GetComponentsInChildren` mesurerait alors un sous-arbre VIDE.
            Transform root = mountParent != null ? transform : canvas.transform;

            GameObject racine = NouveauUI("LoiRoot", root);
            racinePleinEcran = (RectTransform)racine.transform;
            Etirer(racinePleinEcran);
            // LE DÉCOR DE SCÈNE (CLIENT-2, design `Tools/decor-de-scene-2026-10-07/DESIGN.md`) : la scène du district à 0,18, le voile,
            // le support B de `.parl6` (#1b1f24 → #14181d 58 % → #101317) — DÉCLARÉS au catalogue, plus de fond plat ici.
            DecorPose decor = DecorDeScene.Poser(racine.transform, DecorsDeScene.Loi);
            racinePleinEcran.SetAsLastSibling();

            // ⛔ L'ÉCHELLE AVANT TOUTE CONVERSION — un RectTransform qui vient d'être étiré n'a
            // pas encore son `rect` résolu.
            Canvas.ForceUpdateCanvases();

            // ㉛ B1 + cause 7 (CLIENT-3, 07/10) : la racine est une PILE — le CORPS (masque + défilement : `ListeDefilante`, un fondu et un ascenseur quand le contenu déborde) puis la
            // BANDE BASSE `.bas` de la maquette (plaque #141a21, filet 2 px #2c3640, le geste), qui reste en PIED quoi que le corps contienne. Les marges d'écran (haut, bas) sont celles
            // de la pile ; l'ancien « PAS de ScrollRect » (écran jamais lancé) est levé par la classe : la garde ListeDefilante le sait.
            VerticalLayoutGroup pilePage = racine.AddComponent<VerticalLayoutGroup>();
            pilePage.padding = new RectOffset(0, 0, 0, (int)ShellChrome.BottomInsetPx);   // le haut : ReserverLaBande, ci-dessous
            pilePage.spacing = 0f;
            pilePage.childControlWidth = true; pilePage.childControlHeight = true;
            pilePage.childForceExpandWidth = true; pilePage.childForceExpandHeight = false;
            // §5.6 du design : l'en-tête commence SOUS max(barre, bande de scène 21 %), comme `.parl6` sous la scène de la maquette.
            DecorDeScene.ReserverLaBande(pilePage, decor, 0f);

            // C-a + C-b (juge groupé du 07/10, f2) : le BANDEAU DE TITRE de la maquette (`.pl-tete`, `EnteteDEcran`) est le premier élément de la pile, pleine largeur, et NE DÉFILE PAS (`flex:none` : B1, le fragment de titre coupé)
            var (titreDuBandeau, sousTitreDuBandeau) = EnteteDEcran.Construire(racine.transform, EnteteDEcran.Loi, Px,
                DesignTokens.Current.hudSerifFont, DesignTokens.Current.primaryFont, DesignTokens.Current.onSurfaceSecondary, 7f);
            // `.pl-tete{padding:11px 13px 9px;border-bottom:1px}` + `p{margin-top:4px}` (juge C4) — propre à ㉛, le bandeau partagé n'est pas touché
            VerticalLayoutGroup plaque = titreDuBandeau.transform.parent.GetComponent<VerticalLayoutGroup>();
            plaque.padding = new RectOffset(plaque.padding.left, plaque.padding.right, PxTrait(11f), PxTrait(9f) + PxTrait(1f));
            plaque.spacing = Px(4f);
            GameObject corpsGo = NouveauUI("Corps", racine.transform);
            corpsGo.AddComponent<RectMask2D>();
            LayoutElement corpsLe = corpsGo.AddComponent<LayoutElement>();
            corpsLe.flexibleHeight = 1f; corpsLe.minHeight = 0f;

            GameObject contenuGo = NouveauUI("Contenu", corpsGo.transform);
            RectTransform contenuRt = (RectTransform)contenuGo.transform;
            contenuRt.anchorMin = new Vector2(0f, 1f); contenuRt.anchorMax = new Vector2(1f, 1f);
            contenuRt.pivot = new Vector2(0.5f, 1f);
            contenuRt.offsetMin = Vector2.zero; contenuRt.offsetMax = Vector2.zero;
            VerticalLayoutGroup pile = contenuGo.AddComponent<VerticalLayoutGroup>();
            pile.padding = new RectOffset(PxTrait(14f), PxTrait(14f), PxTrait(CssCorpsHaut), PxTrait(14f));   // `.pl-body{padding:10px 13px 0}`, + 1 CSS mesuré sur la référence (juge C1)
            pile.spacing = Px(CssEcartDesBlocs);
            pileDuContenu = pile;
            pile.childControlWidth = true; pile.childControlHeight = true;
            pile.childForceExpandWidth = true; pile.childForceExpandHeight = false;
            pile.childAlignment = TextAnchor.UpperCenter;
            ContentSizeFitter ajuste = contenuGo.AddComponent<ContentSizeFitter>();
            ajuste.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            listeDefilante = ListeDefilante.Equiper((RectTransform)corpsGo.transform, contenuRt, DesignTokens.Current.surfaceBase);

            titreTexte = titreDuBandeau;
            sousTitreTexte = sousTitreDuBandeau;

            GameObject rosterGo = NouveauUI("Roster", contenuGo.transform);
            VerticalLayoutGroup vr = rosterGo.AddComponent<VerticalLayoutGroup>();
            vr.spacing = Px(4f);
            vr.childControlWidth = true; vr.childControlHeight = true;
            vr.childForceExpandWidth = true; vr.childForceExpandHeight = false;
            AddLayoutElement(rosterGo, flexibleHeight: 0);
            rosterRoot = rosterGo.transform;

            GameObject recruteGo = NouveauUI("Recrutement", contenuGo.transform);
            VerticalLayoutGroup vc2 = recruteGo.AddComponent<VerticalLayoutGroup>();
            vc2.spacing = Px(5f);   // `.pl-choix{margin-bottom:5px}` (juge C2)
            vc2.childControlWidth = true; vc2.childControlHeight = true;
            vc2.childForceExpandWidth = true; vc2.childForceExpandHeight = false;
            AddLayoutElement(recruteGo, flexibleHeight: 0);
            recruteRoot = recruteGo.transform;

            GameObject affairesGo = NouveauUI("Affaires", contenuGo.transform);
            VerticalLayoutGroup va = affairesGo.AddComponent<VerticalLayoutGroup>();
            va.spacing = Px(4f);
            va.childControlWidth = true; va.childControlHeight = true;
            va.childForceExpandWidth = true; va.childForceExpandHeight = false;
            AddLayoutElement(affairesGo, flexibleHeight: 0);
            affairesRoot = affairesGo.transform;

            GameObject erreurGo = NouveauUI("Erreur", contenuGo.transform);
            VerticalLayoutGroup ve = erreurGo.AddComponent<VerticalLayoutGroup>();
            ve.childControlWidth = true; ve.childControlHeight = true;
            ve.childForceExpandWidth = true; ve.childForceExpandHeight = false;
            AddLayoutElement(erreurGo, flexibleHeight: 0);
            erreurRoot = erreurGo.transform;

            // ㉛ B1 — la bande basse `.bas` : filet haut 2 px #2c3640, plaque #141a21, padding 9/13/15 CSS ; le geste y est posé par `RendreBande` (état servi)
            GameObject basGo = NouveauUI("Bas", racine.transform);
            AjouterFond(basGo, PiedDEcran.PlaqueDuBas);
            VerticalLayoutGroup bas = basGo.AddComponent<VerticalLayoutGroup>();
            bas.padding = new RectOffset(PxTrait(13f), PxTrait(13f), PxTrait(9f) + PxTrait(2f), PxTrait(15f));
            bas.spacing = Px(9f);   // `.pl-geste{margin-top:9px}` sous la voix
            bas.childControlWidth = true; bas.childControlHeight = true;
            bas.childForceExpandWidth = true; bas.childForceExpandHeight = false;
            AddLayoutElement(basGo, flexibleHeight: 0);
            GameObject filet = NouveauUI("Filet", basGo.transform);
            filet.AddComponent<LayoutElement>().ignoreLayout = true;
            RectTransform filetRt = (RectTransform)filet.transform;
            filetRt.anchorMin = new Vector2(0f, 1f); filetRt.anchorMax = new Vector2(1f, 1f);
            filetRt.pivot = new Vector2(0.5f, 1f); filetRt.sizeDelta = new Vector2(0f, Px(2f));
            filetRt.anchoredPosition = Vector2.zero;
            filet.AddComponent<Image>().color = PiedDEcran.FiletDuBas;
            basRoot = basGo.transform;

            racine.AddComponent<RappelAuRedimensionnement>().Quand = PoserLesMargesDOuverture;
            PoserLesMargesDOuverture();
        }

        // ═══ L'ouverture à 1080×1920 (design `2026-12-24-coupe-ouverture.md` §5) ════════════════════════════════════════════════════

        private const float CssCorpsHaut = 10f, CssCorpsHautCourt = 6f;
        private const float CssEcartDesBlocs = 12f, CssEcartDesBlocsCourt = 8f;
        private VerticalLayoutGroup pileDuContenu;

        /// <summary>Sous le shell et à 16:9 ou plus court, la marge haute du contenu et l'écart des blocs se resserrent : « AFFAIRES EN
        /// COURS » reste au-dessus du pli. Au-dessus du seuil, et hors shell, rien ne change. Le seuil est recopié (TD-2174).</summary>
        private void PoserLesMargesDOuverture()
        {
            if (pileDuContenu == null) return;
            Rect r = racinePleinEcran.rect;
            bool court = ShellChrome.TopInsetPx > 0f && r.width >= 1f && r.height >= 1f && r.height <= r.width * 16f / 9f + 0.5f;
            int haut = PxTrait(court ? CssCorpsHautCourt : CssCorpsHaut);
            float ecart = Px(court ? CssEcartDesBlocsCourt : CssEcartDesBlocs);
            if (pileDuContenu.padding.top == haut && pileDuContenu.spacing == ecart) return;
            pileDuContenu.padding.top = haut;
            pileDuContenu.spacing = ecart;
            LayoutRebuilder.MarkLayoutForRebuild((RectTransform)pileDuContenu.transform);
        }

        private string soldeApresCents;
        private Transform rosterRoot, recruteRoot, affairesRoot, erreurRoot, basRoot;
        private ListeDefilante listeDefilante;
        private TextMeshProUGUI titreTexte, sousTitreTexte;

        // ═══ Palette — locale, patron ㉘ (aucun token `DesignTokens` dédié n'existe pour ce
        // consommateur précis). ═══════════════════════════════════════════════════════════════
        private static Color VertBon => DesignTokens.Current.accentSuccess;
        // `.pl-choix .n i`, `.pl-rien` : #8d99a6 · `.pl-titron` : #7e8b98
        private static Color EncreSourde => new Color32(0x8d, 0x99, 0xa6, 255);
        private static Color EncreDuTitron => new Color32(0x7e, 0x8b, 0x98, 255);
        private static Color RougeMauvais => DesignTokens.Current.accentDanger;

        // ═══ Primitives — dupliquées par convention (aucun fichier du dépôt ne les partage,
        // mesuré sur `main` le 2026-09-02) ═════════════════════════════════════════════════════

        private static GameObject NouveauUI(string nom, Transform parent)
        {
            GameObject go = new GameObject(nom, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return go;
        }

        /// <summary>⛔ TOUTE Image passe par ici — `AddComponent<T>()` à l'exécution n'honore PAS
        /// le `[RequireComponent(CanvasRenderer)]` d'une classe de base (mesuré sur ce dépôt :
        /// `VerticalGradientImage`, deux panneaux jamais visibles, sans erreur console).</summary>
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

        private TextMeshProUGUI NouveauTexteFiche(Transform parent, string nom, string texte,
                                                   float corpsCss, Color couleur, bool gras)
        {
            GameObject go = NouveauUI(nom, parent);
            if (go.GetComponent<CanvasRenderer>() == null) go.AddComponent<CanvasRenderer>();
            TextMeshProUGUI t = go.AddComponent<TextMeshProUGUI>();
            t.font = DesignTokens.Current.primaryFont;
            t.text = texte;
            t.fontSize = Px(corpsCss);   // un corps de texte à 0 est un défaut de rendu
            t.color = couleur;
            t.fontStyle = gras ? FontStyles.Bold : FontStyles.Normal;
            t.raycastTarget = false;
            return t;
        }

        /// <summary>`.pl-titron{font:600 6.6px/1;letter-spacing:1.5px;color:#7e8b98;text-transform:uppercase}`.</summary>
        private TextMeshProUGUI NouveauTitron(Transform parent, string nom, string texte)
        {
            TextMeshProUGUI t = NouveauTexteFiche(parent, nom, texte, 6.6f, EncreDuTitron, true);
            t.characterSpacing = 23f;   // 1,5 px sur 6,6 px ≈ .23em
            return t;
        }

        private void TrackText(string texte)
        {
            if (!string.IsNullOrEmpty(texte)) renderedTexts.Add(texte);
        }

        private static void ViderEnfants(Transform parent, string garder = null)
        {
            if (parent == null) return;
            for (int i = parent.childCount - 1; i >= 0; i--)
                if (garder == null || parent.GetChild(i).name != garder)
                    UnityEngine.Object.Destroy(parent.GetChild(i).gameObject);
        }

        private static void AddLayoutElement(GameObject go, float minHeight = -1, float preferredHeight = -1,
            float flexibleHeight = -1, float flexibleWidth = -1, float minWidth = -1, float preferredWidth = -1)
        {
            LayoutElement le = go.AddComponent<LayoutElement>();
            if (minHeight >= 0) le.minHeight = minHeight;
            if (preferredHeight >= 0) le.preferredHeight = preferredHeight;
            if (flexibleHeight >= 0) le.flexibleHeight = flexibleHeight;
            if (flexibleWidth >= 0) le.flexibleWidth = flexibleWidth;
            if (minWidth >= 0) le.minWidth = minWidth;
            if (preferredWidth >= 0) le.preferredWidth = preferredWidth;
        }

        private static void Etirer(RectTransform rt, float marge = 0f)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(marge, marge);
            rt.offsetMax = new Vector2(-marge, -marge);
        }
    }

    /// <summary>ecran_loi — les correspondances « valeur du domaine → apparence », chacune en
    /// FONCTION NOMMÉE prenant la valeur du domaine (patron `HeatBucketResolver`/
    /// `DistributionResolvers`) — jamais un switch recopié deux fois, jamais une correspondance
    /// portée par l'ordre d'un tableau ou par un commentaire.</summary>
    public static class LoiResolvers
    {
        /// <summary>TD-823 — le rang d'une bande de fuite, dans l'ordre RECOPIÉ de `LeakBandBucket` (`legal.types.ts:63`, back main) :
        /// silent < low < significant < full_dump. Hors domaine ⇒ -1 (ignorée).</summary>
        public static int RangDeFuite(string leak)
        {
            switch (leak)
            {
                case "silent": return 0;
                case "low": return 1;
                case "significant": return 2;
                case "full_dump": return 3;
                default: return -1;
            }
        }

        /// <summary>TD-823 — la PIRE bande de fuite parmi les affaires actives ; null si aucune affaire (ou aucune bande connue). Pure.</summary>
        public static string PireFuite(LegalCaseDto[] affaires)
        {
            if (affaires == null) return null;
            string pire = null;
            foreach (LegalCaseDto a in affaires)
                if (a != null && RangDeFuite(a.leak) >= 0 && (pire == null || RangDeFuite(a.leak) > RangDeFuite(pire))) pire = a.leak;
            return pire;
        }

        /// <summary>TD-823 — la réplique d'une bande (design BACK-2 §6.2, mots RATIFIÉS) : clé `loi.dit.*` et repli FR, gabarit `{nom}` + U+00A0 +
        /// « : « » + U+00A0 + phrase + U+00A0 + « » » (recette §6.1, 3 × U+00A0). `low` et `significant` disent la même phrase (la variante qui
        /// nomme l'élément fuité : `RepliqueQuiNommeLElement`, LB-1). null hors domaine. Pure.</summary>
        public static (string cle, string repli)? RepliqueDeFuite(string leak)
        {
            switch (leak)
            {
                case "silent":
                    return ("loi.dit.pour_l_instant_il_n_a_rien_dit_ca_ne_durera_pas_tout_seul",
                            "{nom}\u00A0: «\u00A0Pour l’instant il n’a rien dit. Ça ne durera pas tout seul.\u00A0»");
                case "low":
                case "significant":
                    return ("loi.dit.il_a_commence_a_parler_ce_qui_est_sorti_ne_rentrera_pas",
                            "{nom}\u00A0: «\u00A0Il a commencé à parler. Ce qui est sorti ne rentrera pas.\u00A0»");
                case "full_dump":
                    return ("loi.dit.il_a_tout_vide_il_n_y_a_plus_rien_a_sauver_de_ce_cote",
                            "{nom}\u00A0: «\u00A0Il a tout vidé. Il n’y a plus rien à sauver de ce côté.\u00A0»");
                default:
                    return null;
            }
        }

        /// <summary>LB-1 (spec back `loi-31-lots` §4 n°9, mots RATIFIÉS, FR recopié à l'octet de `string_table.ts` @70ea6e07 : 3 × U+00A0) — la phrase
        /// qui NOMME l'élément fuité. Elle remplace celle de `low`/`significant` (« Il a commencé à parler… ») quand un élément est servi, et elle seule.</summary>
        public static (string cle, string repli) RepliqueQuiNommeLElement =>
            ("loi.dit.il_a_donne_ce_qui_est_sorti_ne_rentrera_pas",
             "{nom}\u00A0: «\u00A0Il a donné {element}. Ce qui est sorti ne rentrera pas.\u00A0»");

        /// <summary>LB-1 — le TEXTE servi de l'élément que la voix nomme, ou null. Seulement quand la pire bande est `low` ou `significant` (`silent`
        /// et `full_dump` gardent leur phrase) ; parmi les affaires À CETTE BANDE, la première (ordre servi) dont `leakedItemI18n.key` est connue du
        /// catalogue. La clé est une RÉFÉRENCE SERVIE : aucun `switch` sur les 8 types, aucun repli client — une clé absente du bundle ⇒ null (la phrase
        /// appauvrie reste), jamais une clé affichée ni un mot inventé.
        /// ÉNONCÉ DATÉ (spec back §4 recos (9), revue ⊥ m2) : `silent` avec un élément fuité n'existe que si le tunable `lawyer.leak_band_cut_silent`
        /// dépasse 0,2 (défaut 0,10, plage ratifiée jusqu'à 0,30) ; ce jour-là la voix dirait « il n'a rien dit » sur une affaire qui a donné un élément :
        /// la règle se revoit alors. Plusieurs affaires à la pire bande : UN élément est nommé, celui de la première (la phrase est au singulier).</summary>
        public static string ElementDonne(LegalCaseDto[] affaires, string pire)
        {
            if (affaires == null || (pire != "low" && pire != "significant")) return null;
            foreach (LegalCaseDto a in affaires)
            {
                if (a == null || a.leak != pire || a.leakedItemI18n == null || string.IsNullOrEmpty(a.leakedItemI18n.key)) continue;
                if (!I18nCatalog.Connait(a.leakedItemI18n.key)) continue;
                string texte = I18nCatalog.Traduire(a.leakedItemI18n.key);
                if (!string.IsNullOrWhiteSpace(texte)) return texte;
            }
            return null;
        }

        /// <summary>B3 — le mot SERVI du type de prévenu (`defendantI18n.key`, référence du back : aucun `switch` client), ou null. Jamais la clé
        /// affichée, jamais `defendantLabel`.</summary>
        public static string MotDuPrevenu(LegalCaseDto a)
        {
            if (a?.defendantI18n == null || string.IsNullOrEmpty(a.defendantI18n.key) || !I18nCatalog.Connait(a.defendantI18n.key)) return null;
            return I18nCatalog.Traduire(a.defendantI18n.key);
        }

        /// <summary>B3 — le nom de la personne ; sans avocat (commis d'office), sans nom ou sentinelle `unknown_lawyer`, le mot de son rang.</summary>
        public static string NomDeLAvocat(LawyerDto avocat)
        {
            string nom = avocat?.lawyerNameI18n?.@params?.nom;
            if (!string.IsNullOrWhiteSpace(nom) && nom != "unknown_lawyer") return nom;
            return TierLabelCourt(avocat == null ? "public_defender" : avocat.tier);
        }

        /// <summary>TD-823 — le nom SERVI du locuteur (`speaker.name`, « Lt. » compris) ; null si `speaker` est null (JsonUtility : instance vide). Pure.</summary>
        public static string NomDuLocuteur(LocuteurServiDto speaker) =>
            speaker == null || string.IsNullOrWhiteSpace(speaker.name) ? null : speaker.name;

        /// <summary>`tier` — domaine ANNONCÉ FERMÉ par le 422 de `POST /v1/me/legal/lawyers`
        /// (mesuré : "tier must be 'boutique' or 'corruption_pipeline'.") — mais CE message
        /// ferme le corps ENVOYÉ à la création, pas la valeur SERVIE dans `lawyerRoster[].tier`
        /// (observée UNE fois : "boutique"). Repli GRACIEUX (patron
        /// `DistributionResolvers.TexteVehicule`, qui garde le même repli malgré un domaine de
        /// BODY confirmé fermé par un 422 sœur) — jamais de throw sur une valeur SERVIE.</summary>
        public static string TierLabelCourt(string tier)
        {
            switch (tier)
            {
                case "public_defender": return MafiaCleanCity.I18n.Libelle.De("loi", "bloc", "Commis d’office");   // atelier 29 : clé DÉJÀ servie
                case "boutique": return MafiaCleanCity.I18n.Libelle.De("loi", "bloc", "cabinet");
                case "corruption_pipeline": return MafiaCleanCity.I18n.Libelle.De("loi", "bloc", "filière");
                default: return MafiaCleanCity.I18n.Repli.Type(tier);   // plus « tier inconnu » (un mot anglais) ni le palier brut — atelier 28
            }
        }

        public static string TexteRetainer(bool retainer) => retainer
            ? MafiaCleanCity.I18n.Libelle.Gabarit("loi.bloc.sous_retention", "sous contrat")   // clé FIXÉE : le mot dit « contrat », la clé garde « rétention »
            : MafiaCleanCity.I18n.Libelle.De("accueil", "jeton", "libre");

        /// <summary>Le littéral dont NAÎT la clé du bouton — pas le mot affiché (`MotDuBoutonRetainer`).</summary>
        public static string TexteBoutonRetainer(bool retainer) => retainer ? "LIBÉRER" : "METTRE SOUS RÉTENTION";

        /// <summary>Le mot AFFICHÉ sur le bouton. La clé reste `loi.bouton.mettre_sous_retention` (mot servi : « METTRE SOUS CONTRAT ») : changer
        /// le littéral changerait la clé demandée.</summary>
        public static string MotDuBoutonRetainer(bool retainer)
        {
            if (retainer) return MafiaCleanCity.I18n.Libelle.De("loi", "bouton", TexteBoutonRetainer(true));
            return MafiaCleanCity.I18n.Libelle.Gabarit("loi.bouton.mettre_sous_retention", "METTRE SOUS CONTRAT");
        }
    }
}
