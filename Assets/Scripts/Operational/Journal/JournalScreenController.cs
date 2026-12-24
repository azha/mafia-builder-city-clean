using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MafiaCleanCity.Shell;
using MafiaCleanCity.Theme;

namespace MafiaCleanCity.Operational
{
    /// <summary>screen_c1 « Journal » — squelette généré par Tools/nouvel-ecran.py.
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
    public class JournalScreenController : MonoBehaviour, IShellTenant
    {
        [Header("Backend")]
        private string baseUrlPose;   // posée par un appelant (tests, shell) ; sinon la source unique
        private string baseUrl { get => baseUrlPose ?? MafiaCleanCity.AdresseDuBack.Url; set => baseUrlPose = value; }
        // ---- points d'injection du shell (IShellTenant) -----------------------------------
        private Transform mountParent;
        /// <summary>⛔ CE POINT D'INJECTION CONSTRUIT — ET C'EST LE CORRECTIF (mesuré 2026-09-02).
        /// Le gabarit appelait <c>EnsureInitialized()</c> depuis <c>Awake()</c>. Or <c>Awake</c>
        /// s'exécute SYNCHRONEMENT DANS <c>AddComponent&lt;T&gt;()</c>, donc AVANT que l'appelant
        /// ait pu poser le parent : la racine n'a pas encore de largeur, et <c>BuildLayout()</c>
        /// mesure zéro. Symptôme observé sur un écran réel : textes empilés au centre, ce qui
        /// ressemble à un défaut de mise en page alors que c'est un défaut d'ORDRE.
        /// ⇒ *Le shell, lui, fait déjà le bon ordre à ses trois sites de montage (parent, puis
        /// géométrie, puis <c>AddComponent</c> en DERNIER) — le défaut n'était pas chez lui, il
        /// était dans ce gabarit, donc dans les 46 écrans qu'il reste à générer.*
        /// La construction se déclenche donc quand le parent est CONNU, pas quand l'objet naît.</summary>
        public void SetMountParent(Transform parent)
        {
            mountParent = parent;

            // ⛔ L'HÔTE SE PARENTE, SE DIMENSIONNE ET PASSE EN DERNIER — correctif de gabarit
            // mesuré par la session F sur SEPT locataires (2026-09-03). Le gabarit bâtissait sa
            // racine sous `mountParent`, ce qui en faisait un FRÈRE de l'hôte au lieu d'un enfant :
            // l'écran se retrouvait hors de la sous-arborescence que le shell croit contrôler, et
            // n'importe quel frère posé après lui le recouvrait.
            // ⚠️ Les quatre gestes vont ENSEMBLE, aucun ne suffit seul :
            //   1. un `RectTransform` EXPLICITE sur l'hôte — `ConstruireLocataire` crée un
            //      GameObject NU, et un `(RectTransform)transform` jetterait ;
            //   2. l'hôte ÉTIRÉ — sans quoi il a une taille nulle et tout ce qu'il contient
            //      mesure zéro, ce qui ressemble à un défaut de mise en page ;
            //   3. `SetAsLastSibling()` ICI **et** dans `Start()` — le montage et la frame
            //      suivante sont deux moments où un frère peut passer devant ;
            //   4. la racine sous `transform` (voir `BuildLayout`), pas sous `mountParent`.
            // ⚠️ ALIGNÉ MOT POUR MOT sur `Tools/nouvel-ecran.py:393-405` — un producteur, N
            // citations. Ma première version appelait en plus `SetParent(parent)` : inutile, car
            // `ConstruireLocataire` a DÉJÀ parenté l'hôte sous `ContentSlot` avant d'appeler
            // ceci. Un geste redondant dans une copie manuelle est le début d'une divergence.
            // ⛔ ET C'EST BIEN AU CONTRÔLEUR DE LE FAIRE — mesuré sur `main` (68f6851) :
            // `AppShell.cs` ne contient AUCUN `AddComponent<RectTransform>`, et
            // `ConstruireLocataire` crée `new GameObject($"Tenant_{T}")`, un objet NU. L'hôte
            // n'a donc ni `RectTransform` ni taille tant que le locataire ne se les donne pas.
            RectTransform rtHote = transform as RectTransform;
            if (rtHote == null) rtHote = gameObject.AddComponent<RectTransform>();
            rtHote.anchorMin = Vector2.zero;
            rtHote.anchorMax = Vector2.one;
            rtHote.offsetMin = Vector2.zero;
            rtHote.offsetMax = Vector2.zero;
            transform.SetAsLastSibling();

            EnsureInitialized();
        }

        private string token;
        public void SetToken(string t) => token = t;

        // ---- crochets de test ---------------------------------------------------------------
        public GetNewsFeedResponseDto DernierChargement { get; private set; }
        /// <summary>Les deux flux SECONDAIRES. `null` y est un ÉTAT NORMAL — leur échec n'est pas
        /// fatal (voir `Charger`), et le confondre avec une anomalie ferait rougir un écran qui
        /// se comporte comme prévu.</summary>
        public GetAmbientFeedResponseDto DernierAmbient { get; private set; }
        public GetRandomWorldActiveResponseDto DernierMonde { get; private set; }
        public string DerniereErreur { get; private set; }
        public long DernierCodeErreur { get; private set; }

        /// <summary>Vrai dès que l'écran a FINI de se rendre — succès ou repli.
        ///
        /// ⛔ POURQUOI CE DRAPEAU EXISTE. `Charger()` enchaîne TROIS requêtes ; la première
        /// renseigne `DernierChargement` et les deux autres sont encore en vol. Un appelant qui
        /// attend « `DernierChargement` non nul » croit donc l'écran prêt alors qu'il n'a pas
        /// encore appelé `AppliquerEtat` — mesuré le 2026-09-03 : la capture sous chrome
        /// photographiait « EN ATTENTE DU MATIN » avec un chargement déjà non nul.
        /// ★ C'est la leçon que j'avais écrite LA VEILLE sur ⑨ — « attendre le drapeau, pas un
        ///   nombre de frames » — et que j'ai répétée en écrivant un test neuf. Une leçon écrite
        ///   ne protège pas le code qu'on écrit après elle : il faut le DRAPEAU, pas la phrase.
        /// ⚠️ « Chargé » ici veut dire « rendu », pas « rendu avec des données » : le repli
        /// d'erreur le lève aussi, parce qu'un écran qui affiche « pas de réponse » a fini de
        /// faire ce qu'il avait à faire.</summary>
        public bool RenduTermine { get; private set; }

        /// <summary>C2 — les quartiers de `GET /v1/world/districts` (null tant qu'ils ne sont pas arrivés, ou en échec).</summary>
        public WorldDistrictDto[] Quartiers { get; private set; }
        /// <summary>Crochet de test : pose les quartiers sans réseau, AVANT `RendrePourTest`.</summary>
        public void PoserQuartiersPourTest(WorldDistrictDto[] quartiers) => Quartiers = quartiers;
        /// <summary>Crochet de test : pose le fil de la rue sans réseau, AVANT `RendrePourTest` (qui ne rend que les brèves du corps qu'on lui donne).</summary>
        public void PoserLaRuePourTest(GetAmbientFeedResponseDto rue) => DernierAmbient = rue;
        /// <summary>Crochet de test : de même pour le fil de la ville.</summary>
        public void PoserLeMondePourTest(GetRandomWorldActiveResponseDto monde) => DernierMonde = monde;

        // ------------------------------------------------------------ « Y PRÊTER ATTENTION » (TD-822, 11/11)
        /// <summary>La route existe (`POST /v1/ambient/attend/:id`, BACK-2) et l'identifiant est SERVI par `GET /v1/ambient/feed` : le geste est rallumé. Il attend
        /// l'événement le plus récent de la rue (le fil arrive « plus récent d'abord ») ; le back refuse un événement déjà attendu ou expiré (409).</summary>
        public AmbientEventDto ProchainAAssister =>
            Rue?.FirstOrDefault(e => e != null && !string.IsNullOrEmpty(e.event_id) && !refuses.Contains(e.event_id));

        // D1 (12/11, f2) — un attend REFUSÉ (404 / 409) ne dit pas que l'événement a quitté le fil. Aujourd'hui l'assistance est GLOBALE (le premier joueur
        // prend l'événement) : le 409 dit « déjà pris » ou « expiré ». Le fil ne filtre que le STATUT : un événement expiré mais pas encore balayé (statut
        // toujours `live`, balayage une fois par nuit de jeu) reste SERVI, et son attend rend 409 (SPECS 12/11). À venir (spec approuvée, BACK-2) : assistance
        // PAR JOUEUR, où 409 dira « vous y avez déjà assisté ». Le client écarte donc lui-même cet identifiant pour la durée de l'écran, puis relit la rue :
        // le bouton vise la brève suivante dans tous ces cas, au lieu de re-viser sans fin le même événement. Un événement ASSISTÉ est écarté de même (le
        // succès est définitif) : si la relecture échoue, la marque ne reste pas dessus. Réseau, 5xx, 401 : rien n'est écarté, le geste peut être retenté.
        private readonly HashSet<string> refuses = new HashSet<string>();
        public static bool EstUnRefusDefinitif(long code) => code == 404 || code == 409;
        /// <summary>Écarte l'événement si le refus est définitif (404 / 409) — SANS re-rendre. Le seul endroit qui décide : `Assister` et le crochet y passent.</summary>
        private bool Ecarter(long code, string eventId)
        {
            if (!EstUnRefusDefinitif(code) || string.IsNullOrEmpty(eventId)) return false;
            refuses.Add(eventId);
            return true;
        }
        /// <summary>Crochet de test (le POST réel se joue contre le back) : écarte par la même décision qu'`Assister` (`Ecarter`), puis re-rend SANS relire la rue (`Assister`, lui, la relit). Rend vrai si écarté.</summary>
        public bool EcarterApresRefus(long code, string eventId)
        {
            if (!Ecarter(code, eventId)) return false;
            if (DernierChargement != null) AppliquerEtat(DernierChargement); else MettreAJourLePied();
            return true;
        }
        /// <summary>La dernière réponse d'attend (null tant qu'aucun geste n'a abouti). Ses MOTS (`residue_band`) passent par f2 : non affichés.</summary>
        public PostAmbientAttendResponseDto DerniereAssistance { get; private set; }
        public bool AssistanceEnCours { get; private set; }
        private Button boutonAssister;
        private TextMeshProUGUI libelleAssister;
        private TextMeshProUGUI noteDuPied;
        private string noteParDefaut;

        // TD-822 — LES MOTS de `residue_band` (ratifiés par f2 le 11/11, une phrase par bande, FR ici / EN servi par BACK-2) : la phrase REMPLACE la note sous le bouton après un geste RÉUSSI,
        // jusqu'au prochain geste réussi ou à la sortie de l'écran. 404/409 : rien ne change. Bande inconnue (le back élargirait le domaine) : la note reste — jamais une phrase inventée.
        // LA CLÉ : celle que le back SERT (`residue_i18n_key`) quand elle est là ; sinon, en repli, dérivée de la bande (`ambient.apres_assister.<bande>`, ruling f2 11/11) — le repli FR se COMPTE.
        private static string PhraseDeLaBande(PostAmbientAttendResponseDto reponse)
        {
            string repli;
            switch (reponse.residue_band)
            {
                case "full": repli = "On vous a vu. La rue s’en souviendra."; break;
                case "reduced": repli = "On vous a vu, mais vous étiez déjà passé aujourd’hui."; break;
                case "minimal": repli = "Encore vous\u202F? La rue n’y prête plus guère attention aujourd’hui."; break;
                case "none": repli = "Vous étiez là. Personne ici ne se connaît encore assez pour que ça compte."; break;
                default: return null;
            }
            if (!string.IsNullOrEmpty(reponse.residue_i18n_key) && MafiaCleanCity.I18n.I18nCatalog.Connait(reponse.residue_i18n_key))
                return MafiaCleanCity.I18n.I18nCatalog.Traduire(reponse.residue_i18n_key);
            return MafiaCleanCity.I18n.Libelle.ParValeur("ambient", "apres_assister", reponse.residue_band, repli);
        }

        /// <summary>La note du pied (passe UX v3, O10) : la réponse de la dernière assistance réussie puis la brève visée SUIVANTE ; sinon la brève visée ;
        /// sinon « rien dans vos rues » (le bouton est éteint et la note dit pourquoi) ; sinon la note de la maquette.</summary>
        private void RendreLaNote()
        {
            if (noteDuPied == null) return;
            string phrase = DerniereAssistance == null ? null : PhraseDeLaBande(DerniereAssistance);
            string cible = LigneCible();
            if (phrase != null) noteDuPied.text = cible == null ? phrase : phrase + "\n" + cible;
            else noteDuPied.text = cible ?? (RueVide() ? NoteRueVide() : noteParDefaut);
        }

        /// <summary>« À {district} : {breve}. » — null sans jeton, sans cible, sans descripteur servi ou sans nom de quartier servi : jamais « À quartier 16 ».</summary>
        private string LigneCible()
        {
            AmbientEventDto a = ProchainAAssister;
            if (a == null || string.IsNullOrEmpty(token)) return null;
            string breve = MafiaCleanCity.I18n.Libelle.Gabarit(a.descriptor_i18n_key, null);   // sans capitale : il s'insère dans la phrase
            string quartier = NomServiDuQuartier(a.district, Quartiers);
            if (string.IsNullOrEmpty(breve) || string.IsNullOrEmpty(quartier)) return null;
            return MafiaCleanCity.I18n.Libelle.Gabarit("journal.pied.cible", "À {district}\u00A0: {breve}.",
                new Dictionary<string, string> { { "district", quartier }, { "breve", breve } });
        }

        /// <summary>Le fil de la rue est ARRIVÉ et il est vide. Lu sur le fil lui-même : un fil en panne, ou un journal indisponible, n'est pas une rue vide.</summary>
        private bool RueVide() =>
            !indisponible && !string.IsNullOrEmpty(token) && DernierAmbient != null && (DernierAmbient.events == null || DernierAmbient.events.Length == 0);

        private bool indisponible;   // le journal n'est pas arrivé : on ne sait pas ce qu'il se passe, la note ne dit donc pas « rien »

        private static string NoteRueVide() => MafiaCleanCity.I18n.Libelle.Gabarit("journal.pied.rue_vide",
            "Rien dans vos rues pour l’instant. On n’y entend que les quartiers où vous avez un bâtiment.");

        private void OnDisable() { DerniereAssistance = null; refuses.Clear(); RendreLaNote(); }

        /// <summary>Crochet de test : pose la réponse d'une assistance réussie SANS réseau et rend la note (le POST réel se joue contre le back).</summary>
        public void PoserAssistancePourTest(PostAmbientAttendResponseDto reponse) { DerniereAssistance = reponse; RendreLaNote(); }

        /// <summary>Le pied suit l'état : allumé et pressable s'il y a un événement à attendre ET un jeton ET pas de geste en vol ; éteint sinon.</summary>
        private void MettreAJourLePied()
        {
            if (boutonAssister == null) return;
            bool peut = !string.IsNullOrEmpty(token) && !AssistanceEnCours && ProchainAAssister != null;
            boutonAssister.interactable = peut;
            PiedDEcran.StylerLeBouton(boutonAssister.gameObject, libelleAssister, PiedDEcran.Forme.Cta6, peut ? PiedDEcran.Etat.Allume : PiedDEcran.Etat.Eteint);
            RendreLaNote();
        }

        /// <summary>Attend l'événement `ProchainAAssister`, puis relit la rue (l'événement attendu n'est plus `live`). Un échec laisse l'écran tel quel.</summary>
        public IEnumerator Assister()
        {
            AmbientEventDto cible = ProchainAAssister;
            if (cible == null || AssistanceEnCours || string.IsNullOrEmpty(token)) yield break;
            AssistanceEnCours = true;
            MettreAJourLePied();
            PostAmbientAttendResponseDto reponse = null;
            long codeDuRefus = 0;
            yield return client.PostAmbientAttend(token, cible.event_id, new PostAmbientAttendBody(), d => reponse = d,
                (code, msg) => { codeDuRefus = code; Debug.LogWarning($"[Journal] attend {cible.event_id} refusé ({code}) : {msg}"); });
            if (this == null) yield break;
            // D1 — la rue se relit après un succès ET après un refus définitif (404 / 409) ; dans les deux cas l'événement est écarté (voir `refuses`).
            bool ecarte = reponse == null && Ecarter(codeDuRefus, cible.event_id);
            if (reponse != null) { DerniereAssistance = reponse; refuses.Add(cible.event_id); }
            if (reponse != null || ecarte)
            {
                yield return client.GetAmbientFeed(token, dto => DernierAmbient = dto, (code, msg) => { });
                if (this == null) yield break;
            }
            AssistanceEnCours = false;
            if (DernierChargement != null) AppliquerEtat(DernierChargement); else MettreAJourLePied();
        }
        /// <summary>C2 — combien de lignes rendues n'ont PAS de texte servi (leur clé est montrée à la place).</summary>
        public int LignesSansTexte { get; private set; }

        private RectTransform racinePleinEcran;
        private JournalClient client;
        private bool initialise;

        private float Px(float css) =>
            EchelleMaquette.Px(css, racinePleinEcran, EchelleMaquette.LargeurEcransBrennar);
        private int PxTrait(float css) =>
            EchelleMaquette.PxTrait(css, racinePleinEcran, EchelleMaquette.LargeurEcransBrennar);

        // ⚠️ PAS d'appel depuis `Awake()` : il court dans `AddComponent`, avant tout parentage.
        // `Start()` est le filet — il s'exécute après que l'appelant a eu sa frame pour injecter le
        // parent, et `EnsureInitialized` est idempotent, donc le premier des deux qui arrive gagne
        // sans que le second ne reconstruise. Sans ce filet, un écran monté sans `SetMountParent`
        // ni `Charger()` ne se construirait JAMAIS — un vert par absence, pas une économie.
        private void Start()
        {
            EnsureInitialized();
            // ⛔ SECOND `SetAsLastSibling` — non redondant. Celui de `SetMountParent` s'applique au
            // montage ; celui-ci à la frame suivante, quand tous les frères de ce parent ont eu le
            // temps d'être posés. Un seul des deux laisse une fenêtre où l'écran passe dessous.
            if (mountParent != null) transform.SetAsLastSibling();
            amorce = StartCoroutine(Amorcer());
        }

        /// <summary>Charger dès le montage — sans quoi l'écran reste un squelette. ㊴ portait ce
        /// défaut : `Charger()` existait et n'était appelé par personne, et l'image ne pouvait pas
        /// le dire (un écran non chargé et un compte vide donnent la même photo).</summary>
        private IEnumerator Amorcer()
        {
            if (string.IsNullOrEmpty(token)) yield break;   // hors session : état vide NOMMÉ
            if (corpsImposeParUnTest) yield break;          // un test tient l'écran
            yield return Charger();
        }

        private void EnsureInitialized()
        {
            if (initialise) return;
            initialise = true;
            client = new JournalClient { BaseUrl = baseUrl };
            BuildLayout();
        }

        // ═══ Chargement ══════════════════════════════════════════════════════════════════════

        /// <summary>Charge la surface. // MÉTIER ICI si `GetNewsFeed` a des paramètres
        /// de chemin (id, etc.) — ajouter les arguments correspondants ici et les faire
        /// remonter depuis l'appelant (le shell, ou un `RendrePourTest`).</summary>
        public IEnumerator Charger()
        {
            EnsureInitialized();
            DerniereErreur = null;
            DernierCodeErreur = 0;

            // ⛔ SANS CETTE LIGNE, LA CONVERSION i18n EST INERTE. `Libelle.De` rend son LITTÉRAL
            // tant que `I18nCatalog` est vide, donc un écran « converti » qui n'amorce jamais le
            // dictionnaire affiche exactement ce qu'il affichait avant — et ses captures sont
            // belles, françaises, et ne prouvent rien.
            // ★ *Convertir et amorcer sont deux gestes.* Le premier est visible dans le diff, le
            //   second ne l'est nulle part : rien ne rougit quand il manque, puisque le repli est
            //   byte-identique au texte d'origine. C'est la même famille que « deux populations
            //   disjointes » — la garantie qui rendait la conversion sûre est ce qui a caché
            //   qu'elle ne servait à rien. Mesuré le 2026-09-04 : AUCUN de mes 7 écrans convertis
            //   n'amorçait, sur les 6 du dépôt qui le font.
            yield return MafiaCleanCity.I18n.I18nCatalog.Amorcer(
                new MafiaCleanCity.I18n.I18nClient { BaseUrl = baseUrl }, token);
            // ⚠️ ABAISSÉ AU DÉBUT : un drapeau qui reste levé d'un chargement à l'autre ferait
            // croire prêt un écran qui recharge. Il dit « ce rendu-ci est fini », pas « un
            // rendu a eu lieu un jour ».
            RenduTermine = false;

            // ⛔ TROIS FLUX, PAS UN. Les trois compteurs de la maquette comptent trois listes
            // DIFFÉRENTES — « à la une » (news), « dans la rue » (ambient), « en cours »
            // (random-world) — et ne charger que la première rendrait deux compteurs à zéro
            // qui ressembleraient à un monde calme.
            // ⚠️ Seul le premier flux est FATAL : les deux autres, en échec, laissent leur
            // compteur à zéro et leur liste vide, ce que l'écran sait dire. Un écran noir parce
            // que la troisième route tousse serait pire que trois lignes manquantes.
            yield return client.GetNewsFeed(token,
                dto => DernierChargement = dto,
                (code, msg) => { DernierCodeErreur = code; DerniereErreur = msg; });

            yield return client.GetAmbientFeed(token,
                dto => DernierAmbient = dto, (code, msg) => DernierAmbient = null);

            yield return client.GetRandomWorldActive(token,
                dto => DernierMonde = dto, (code, msg) => DernierMonde = null);

            // C2 (passe UX 2026-09-24) — les noms de fiction des quartiers. NON fatal : en échec, la ligne dit « quartier 16 »
            // plutôt que le slug, et le reste de l'écran ne dépend pas d'elle.
            yield return client.GetWorldDistricts(token,
                dto => Quartiers = dto.districts, (code, msg) => Quartiers = null);

            // La frame de création rend des rects non résolus : on attend le layout AVANT de
            // rendre quoi que ce soit qui lise une géométrie.
            yield return null;

            if (DernierChargement == null) { RendreEtatIndisponible(); RenduTermine = true; yield break; }
            AppliquerEtat(DernierChargement);
            RenduTermine = true;
        }

        /// <summary>Rend un corps FABRIQUÉ, sans réseau — réservé aux tests (patron ㊲,
        /// `RendrePourTest`). Ne prouve jamais que le back émet ce corps, seulement ce que
        /// l'écran EN FAIT.</summary>
        /// <summary>⛔ FERME LA COURSE ENTRE `Start()` ET LE RENDU DE TEST. Une suite qui pose un
        /// VRAI jeton puis appelle `RendrePourTest` laisse `Amorcer()` partir en parallèle :
        /// l'auto-chargement va chercher les données réelles et ÉCRASE le corps fabriqué, à une
        /// frame près. *Un test qui perd cette course lit une vérité — celle d'un autre monde que
        /// le sien*, et son rouge accuse alors le résolveur au lieu de l'ordonnancement.
        /// ⚠️ Le garde-fou `IsNullOrEmpty(token)` NE COUVRE PAS ce cas : il protège l'écran monté
        /// hors session, pas celui à qui un test donne une identité PUIS impose un corps.
        /// ⚠️ Relu APRÈS CHAQUE `yield`, jamais seulement à l'entrée : la coroutine peut être déjà
        /// partie quand le test pose le drapeau. Mesuré sur ⑨ (patron `2efdf2e`).</summary>
        private bool corpsImposeParUnTest;
        private Coroutine amorce;

        public void RendrePourTest(GetNewsFeedResponseDto dto)
        {
            corpsImposeParUnTest = true;
            // ⛔ ON ARRÊTE L'AUTO-CHARGEMENT, on ne se contente pas de le décourager. Le drapeau
            // seul ne ferme que le cas facile (le test rend AVANT que la coroutine ne parte) :
            // si elle est déjà dans son appel réseau, elle rendra son résultat PAR-DESSUS le corps
            // du test quelques frames plus tard, et `Charger()` applique son état dans plusieurs
            // branches — y semer des gardes serait fragile et incomplet.
            // ★ *Fermer une course en demandant poliment à l'autre de renoncer suppose qu'il
            //   repasse par un point où on peut le lui dire.* `StopCoroutine` ne le suppose pas.
            if (amorce != null) { StopCoroutine(amorce); amorce = null; }
            EnsureInitialized();
            DernierChargement = dto;   // comme `Charger` : tout re-rendu (après un geste, après un refus) repart du dernier corps — sans quoi il ne se ferait pas sous test
            AppliquerEtat(dto);
        }

        /// <summary>// MÉTIER ICI — TOUT le rendu métier de cet écran part d'ici. Vide à
        /// dessein : remplir depuis la maquette RATIFIÉE et le corps RÉEL mesuré, jamais depuis
        /// une supposition sur ce que l'interface TypeScript back "devrait" rendre.</summary>
        private void AppliquerEtat(GetNewsFeedResponseDto dto)
        {
            NewsBeatDto[] breves = dto != null && dto.beats != null ? dto.beats : new NewsBeatDto[0];
            AmbientEventDto[] rue = DernierAmbient != null && DernierAmbient.events != null
                ? DernierAmbient.events : new AmbientEventDto[0];
            RandomWorldEventDto[] monde = DernierMonde != null && DernierMonde.events != null
                ? DernierMonde.events : new RandomWorldEventDto[0];

            Breves = breves; Rue = rue; Monde = monde;
            indisponible = false;
            MettreAJourLePied();

            bool rienNeBouge = breves.Length == 0 && rue.Length == 0 && monde.Length == 0;

            // ⛔ LE SOUS-TITRE PORTE LE MODE — cadre 125 « ce qui se dit ce matin », cadre 129
            // « rien ne bouge ». Les six cadres ratifiés ne diffèrent que par lui.
            // classe « moment en dur » (f2 26/09, table 78) : le surtitre suit day_phase SERVI ; capitales par le style
            sousTitre.fontStyle |= FontStyles.UpperCase;
            sousTitre.text = rienNeBouge ? Lib("RIEN NE BOUGE") : MafiaCleanCity.I18n.Moment.Dire("journal.moment.titre",
                MafiaCleanCity.Shell.PhaseDeSession.DayPhase, new Dictionary<string, string>
                {
                    { "DAWN", "Ce qui se dit ce matin" }, { "DAY", "Ce qui se dit aujourd\u2019hui" },
                    { "DUSK", "Ce qui se dit ce soir" }, { "NIGHT", "Ce qui se dit cette nuit" },
                }, "Ce qui se dit");

            MajCompteur(0, CompteDeLaRue(DernierAmbient, rue.Length), Lib("DANS LA RUE"));
            MajCompteur(1, Mathf.Max(dto != null ? dto.total : 0, breves.Length), Lib("À LA UNE"));
            MajCompteur(2, monde.Length,  Lib("EN COURS"));

            RendreListe(breves, rue, monde, rienNeBouge);

            if (rienNeBouge)
            {
                // ⛔ CE QUE LE CADRE 129 DIT, ET QUI N'EST PAS « TOUT VA BIEN » : ces trois listes
                // se remplissent avec ce que LA VILLE fait, pas avec ce que le joueur fait. Un
                // journal vide n'est donc pas un reproche au joueur — et le dire évite qu'il
                // cherche ce qu'il a mal fait.
                MajPanneau(Lib("POURQUOI C'EST VIDE"),
                    Lib("Le journal suit le monde, pas vous"),
                    Lib("ces trois listes se remplissent avec ce que la ville fait. Aucune ne "
                        + "dépend de vos gestes."));
            }
            else if (LignesSansTexte > 0)
            {
                // ⛔ LE PANNEAU DIT LE TROU PLUTÔT QUE DE LE MASQUER — et il le COMPTE. Jusqu'au 24/09 il affirmait
                // « aucune de ces brèves n'a de texte » quoi qu'il arrive : vrai à sa date (cadre 135, L1), faux depuis que le
                // bundle fr porte les 25 clés servies (passe UX, C2). Un énoncé daté qui désarme : il n'est plus écrit que
                // quand une ligne, CE matin, montre réellement sa clé.
                MajPanneau(Lib("CE QU'ON SAIT VRAIMENT"),
                    LignesSansTexte == 1 ? Lib("Une brève est arrivée sans son texte")
                                         : string.Format(Lib("{0} brèves sont arrivées sans leur texte"), LignesSansTexte),
                    Lib("leur clé est montrée à la place du titre. Le reste du journal est écrit."));
            }
            else
            {
                // Tout est écrit : le panneau n'a rien à dire, il se tait (le cadre 130 y met un geste que rien ne câble).
                MajPanneau("", "", "");
            }
        }

        /// <summary>L'état AVANT tout chargement — le troisième, et celui qu'on oublie.
        ///
        /// ⛔ MESURÉ sur la première capture de ㊳ (2026-09-03) : montée sans jeton, la coquille
        /// se dessinait NUE — enseigne sans sous-titre, trois « 00 » sans libellé, panneau vide —
        /// et le test PASSAIT. C'est exactement ce que ㊴ m'a montré ce matin, à ceci près que
        /// ㊴ ne chargeait jamais, tandis qu'ici l'écran n'a simplement pas ENCORE chargé.
        /// ★ TROIS états donnent trois compteurs à zéro, et rien ne les distingue à l'image :
        ///     « pas encore chargé »  ← ICI, l'écran ne sait pas encore
        ///     « rien ne bouge »        chargé, et la ville a été calme (cadre 129)
        ///     « pas de réponse »       la route a échoué
        ///   Les confondre, c'est faire passer une panne pour une nuit tranquille. Chacun a donc
        ///   son texte, et aucun ne laisse l'écran muet.
        /// ⇒ Un écran monté sans session n'est plus une coquille : il DIT qu'il attend.</summary>
        private void RendreEtatInitial()
        {
            sousTitre.text = Lib("EN ATTENTE DU MATIN");
            MajCompteur(0, 0, Lib("DANS LA RUE"));
            MajCompteur(1, 0, Lib("À LA UNE"));
            MajCompteur(2, 0, Lib("EN COURS"));
            MajPanneau(Lib("CE QU'ON SAIT POUR L'INSTANT"),
                Lib("Le journal n'a pas encore été ouvert"),
                Lib("les trois listes n'ont pas été demandées — ce n'est ni « rien ne bouge » ni "
                    + "« pas de réponse », c'est « pas encore »."));
        }

        /// <summary>E5 (juge données 11/11) — « dans la rue » compte le fil ENTIER : `total` est SERVI par `GET /v1/ambient/feed` (le compte avant pagination,
        /// défaut 20 par page). Compter la page disait « 20 » pour une rue de 35. Jamais moins que ce qui est rendu (un `total` absent se lit 0).</summary>
        public static int CompteDeLaRue(GetAmbientFeedResponseDto fil, int rendues) =>
            fil != null && fil.total > rendues ? fil.total : rendues;

        private void MajCompteur(int i, int valeur, string libelle)
        {
            if (compteurNombre[i] == null) return;
            // Deux chiffres comme la maquette : « 01 », « 04 ». Un compteur qui passe de « 9 » à
            // « 10 » ferait bouger toute la ligne.
            compteurNombre[i].text = valeur < 100 ? valeur.ToString("00") : valeur.ToString();
            compteurLibelle[i].text = libelle;
        }

        private void MajPanneau(string sur, string titre, string texte)
        {
            if (pannSur == null) return;
            pannSur.text = sur; pannTitre.text = titre; pannTexte.text = texte;
            if (panneauGo != null) panneauGo.SetActive(!string.IsNullOrEmpty(titre));
        }

        /// <summary>Les trois listes, chacune sous son intertitre : la rue (le seul fil encore vivant, et la cible du geste), la une, puis ce
        /// qui arrive à la ville. Écart DÉCLARÉ au cadre 125 (passe UX v3, O10) : aucun tri global n'est possible, aucune date n'est servie.
        /// ⚠️ CHAQUE LIGNE MONTRE SA CLÉ SOUS SON TITRE — c'est ce que la maquette dessine
        /// (`news.beat.body_found · Stack-2`), et ce n'est pas un débogage laissé traîner : tant
        /// que les textes ne sont pas écrits, la clé est la seule chose vraie à afficher.</summary>
        private void RendreListe(NewsBeatDto[] breves, AmbientEventDto[] rue,
                                 RandomWorldEventDto[] monde, bool rienNeBouge)
        {
            for (int i = listeRoot.childCount - 1; i >= 0; i--)
                UnityEngine.Object.Destroy(listeRoot.GetChild(i).gameObject);
            LignesSansTexte = 0;
            sectionsPosees = 0;

            if (rienNeBouge)
            {
                TextMeshProUGUI vide = NouveauTexte(listeRoot, "RienCeMatin",
                    // classe « moment en dur » (f2 26/09, table 78) : la nuit tranquille ne se dit plus qu'au matin
                    MafiaCleanCity.I18n.Moment.Dire("journal.moment.vide", MafiaCleanCity.Shell.PhaseDeSession.DayPhase,
                        new Dictionary<string, string>
                        {
                            { "DAWN", "Rien ce matin.\nLa ville a passé une nuit tranquille." },
                            { "DAY", "Rien aujourd\u2019hui.\nLa ville est calme." },
                            { "DUSK", "Rien ce soir.\nLa journée a été tranquille." },
                            { "NIGHT", "Rien cette nuit.\nLa ville se tient tranquille." },
                        }, "Rien pour l\u2019instant.\nLa ville est calme."),
                    Px(10f), TexteFaible, DesignTokens.Current.hudSerifFont);
                vide.alignment = TextAlignmentOptions.Center;
                return;
            }

            if (rue.Any(a => a != null)) Intertitre(Lib("DANS LA RUE"));
            foreach (AmbientEventDto a in rue)
            {
                if (a == null) continue;
                Breve(a);
                Espace(listeRoot, Px(3f));
            }
            if (breves.Any(b => b != null)) Intertitre(Lib("À LA UNE"));
            foreach (NewsBeatDto b in breves)
            {
                if (b == null) continue;
                Une(b);
                Espace(listeRoot, Px(4f));
            }
            if (monde.Any(m => m != null)) Intertitre(Lib("EN COURS"));
            foreach (RandomWorldEventDto m in monde)
            {
                if (m == null) continue;
                // ⛔ `permanent` A SON CADRE (127) : c'est le seul cran qui ne s'en va pas, et
                // c'est toute la thèse de ce bloc. Il se signale ici par son contour, jamais par
                // la couleur seule (a11y) — la phase est aussi écrite en toutes lettres.
                bool acquis = m.phase_band == "permanent";
                Ligne(PhaseEnMots(m.phase_band), m.template_i18n_key, null, m.district,
                      m.recency_band, acquis);
                Espace(listeRoot, Px(3f));
            }
        }

        /// <summary>L'intertitre d'une section non vide : 9 px CSS (≈ 12 dp), 6 px au-dessus (sauf le premier de la liste), 4 au-dessous.
        /// « Premier » se compte sur les sections posées à CE rendu : les enfants du rendu précédent ne sont détruits qu'à la fin de l'image.</summary>
        private void Intertitre(string texte)
        {
            if (sectionsPosees++ > 0) Espace(listeRoot, Px(6f));
            Etiquette(listeRoot, "Section", texte, 9f, AccentOr, DesignTokens.Current.primaryFont, true, 16f, false);
            Espace(listeRoot, Px(4f));
        }
        private int sectionsPosees;

        /// <summary>Une ligne : le titre (le TEXTE servi de la clé, ses trous remplis ; la clé seulement si le bundle ne la porte
        /// pas), et sous lui le quartier par son nom + la fraîcheur.</summary>
        private void Ligne(string sur, string cle, IDictionary<string, string> parametres, string quartier, string fraicheur,
                           bool acquis)
        {
            // par `Libelle` (garde I18nHorsLibelle L2, créneau du 26/09) : une clé du client se lit là, et son repli se COMPTE
            string servi = MafiaCleanCity.I18n.Libelle.Gabarit(cle, null, parametres);
            bool ecrit = servi != null;
            if (!ecrit) LignesSansTexte++;
            string titreEcrit = ecrit ? Capitale(servi) : null;
            quartier = NomDuQuartier(quartier, Quartiers);
            GameObject go = NouveauUI("Ligne", listeRoot);
            AjouterFond(go, FondBloc);
            // ⛔ HAUTEUR PLANCHER, PAS FIGÉE — TROISIÈME fois aujourd'hui que ce défaut se
            // présente (le panneau de ㊴ ce matin, puis celui-ci deux fois). Un titre qui passe
            // sur deux lignes dans un cadre de hauteur fixe CHEVAUCHE la ligne du dessous.
            // ★ Ici les titres sont des CLÉS, donc longues par nature
            //   (`news_beat.digest.ambient_micro.free_weekly.headline`) : la hauteur variable
            //   n'est pas un cas limite, c'est le cas NORMAL de cet écran.
            var leLigne = go.AddComponent<LayoutElement>();
            leLigne.minHeight = Px(CssHBreve);
            leLigne.preferredHeight = -1f;
            leLigne.flexibleHeight = 0f;
            if (acquis) Contour(go, AccentVif);
            // `.evt` (et `.une`/`.brv`/`.angle`, même recette) : 1 px #2a3648 mesuré — le juge en comptait 0 sur 9 blocs. L'acquise
            // (`permanent`) garde son Contour (CLIENT-1).
            else Filets.Poser((RectTransform)go.transform, DecorsDeScene.Filets.Journal.Evt);

            var v = go.AddComponent<VerticalLayoutGroup>();
            v.padding = new RectOffset((int)Px(9f), (int)Px(9f), (int)Px(7f), (int)Px(7f));
            v.spacing = Px(2f);
            v.childControlWidth = true; v.childControlHeight = true;
            v.childForceExpandWidth = true; v.childForceExpandHeight = false;

            if (!string.IsNullOrEmpty(sur))
                NouveauTexte(go.transform, "Sur", sur, Px(7f),
                    acquis ? AccentVif : AccentOr, DesignTokens.Current.primaryFont);

            // Le repli reste un ARGUMENT de l'appel : l'extracteur des chaînes joueur (`Tools/chaines-joueur.py`) le voit là.
            NouveauTexte(go.transform, "Titre", titreEcrit ?? cle ?? Lib("(sans clé)"), Px(11f), TexteFort,
                DesignTokens.Current.hudSerifFont);

            string dessous = quartier ?? "";
            fraicheur = FraicheurEnMots(fraicheur);
            if (!string.IsNullOrEmpty(fraicheur))
                dessous = string.IsNullOrEmpty(dessous) ? fraicheur : dessous + " · " + fraicheur;
            NouveauTexte(go.transform, "Cle", dessous, Px(7f), TexteDiscret,
                DesignTokens.Current.primaryFont);
        }

        // ═══ ㊳ A3 / B2 (juge du 07/10) — la carte « à la une » (`.une`) et la brève de la rue (`.brv`) du cadre 125 ═══════════════════════
        // `.une{bg #111823;border 1px #2a3648;padding 8px 9px 9px}` : l'EN-TÊTE `.jrn` (nom du journal en capitales sérif 7,4 px gras .2em or,
        // horodatage à DROITE en sans 5,4 px gras .13em capitales), son filet laiton 1 px (`padding-bottom 4px`, `margin-bottom 6px`), le titre
        // `h5` sérif gras 11,5 px, la ligne `.cle` 5,6 px et l'étiquette d'angle `.angle` (cerne 1 px, capitales 5,4 px .11em) ;
        // `.brv{flex;gap 7px;padding 5px 8px}` : le point 5 px (`margin-top 3px`), le titre sans gras 7,6 px, `.cle` 5,8 px, et `.qd` à droite,
        // centré, de la couleur du point. ⚠️ Écarts DITS : (1) la ligne `.cle` de la maquette montre la CLÉ i18n (`news.beat.body_found ·
        // Dépôt-Est`), le client montre le seul quartier — jamais un identifiant à l'écran ; (2) `.angle` ne se pose que si l'étiquette de cadre
        // est SERVIE (`frame_tag_i18n_key`, nul sur tout le corps mesuré) — rien n'est inventé ; (3) les encres `.cle` (#7a838d) n'ont pas de
        // jeton à moins de 4 : `TexteDiscret`.

        /// <summary>L'encre de l'horodatage ET du point d'une brève : l'or pour ce qui vient de se passer (`ce matin`, #f2c96b), la crème
        /// secondaire pour le reste (`hier`, #b9ad92) — fonction nommée, jamais une chaîne de ternaires.</summary>
        private static Color CouleurDeFraicheur(string bande)
        {
            switch (bande)
            {
                case "fresh": return AccentOr;
                default:      return TexteFaible;
            }
        }

        /// <summary>Le titre d'une carte : le TEXTE servi de la clé (ses trous remplis), sinon la clé elle-même — et la carte est COMPTÉE
        /// « sans texte » (le panneau le dit).</summary>
        private string TitreDeLaCarte(string cle, IDictionary<string, string> parametres)
        {
            string servi = MafiaCleanCity.I18n.Libelle.Gabarit(cle, null, parametres);
            if (servi == null) LignesSansTexte++;
            return servi != null ? Capitale(servi) : cle ?? Lib("(sans clé)");
        }

        private TextMeshProUGUI Etiquette(Transform parent, string nom, string texte, float corpsCss, Color couleur,
                                          TMP_FontAsset police, bool gras, float espacement, bool capitales)
        {
            TextMeshProUGUI t = NouveauTexte(parent, nom, texte, Px(corpsCss), couleur, police);
            FontStyles style = FontStyles.Normal;
            if (gras) style |= FontStyles.Bold;
            if (capitales) style |= FontStyles.UpperCase;
            t.fontStyle = style;
            t.characterSpacing = espacement;
            return t;
        }

        private static void Espace(Transform parent, float hauteur)
        {
            GameObject g = NouveauUI("Espace", parent);
            LayoutElement le = g.AddComponent<LayoutElement>();
            le.minHeight = hauteur; le.preferredHeight = hauteur; le.flexibleHeight = 0f;
        }

        private static VerticalLayoutGroup PileDeCarte(GameObject go, RectOffset marges)
        {
            VerticalLayoutGroup v = go.AddComponent<VerticalLayoutGroup>();
            v.padding = marges;
            v.spacing = 0f;
            v.childControlWidth = true; v.childControlHeight = true;
            v.childForceExpandWidth = true; v.childForceExpandHeight = false;
            return v;
        }

        /// <summary>`.une` — une brève de presse : l'en-tête (journal à gauche, horodatage à droite), le filet laiton, le titre, le quartier, et
        /// l'étiquette d'angle quand elle est servie.</summary>
        private void Une(NewsBeatDto b)
        {
            string titre = TitreDeLaCarte(b.headline_i18n_key, ParametresDuTitre(b.headline_params, Quartiers));
            string journal = Texte(b.outlet_i18n_key);
            string quand = FraicheurEnMots(b.recency_band);
            string quartier = NomDuQuartier(b.district, Quartiers);
            string angle = string.IsNullOrEmpty(b.frame_tag_i18n_key) ? null : MafiaCleanCity.I18n.Libelle.Gabarit(b.frame_tag_i18n_key, null);

            GameObject go = NouveauUI("Une", listeRoot);
            AjouterFond(go, FondBloc);
            Filets.Poser((RectTransform)go.transform, DecorsDeScene.Filets.Journal.Evt);   // `.une` : même recette que `.evt` (1 px #2a3648)
            PileDeCarte(go, new RectOffset((int)Px(9f) + PxTrait(1f), (int)Px(9f) + PxTrait(1f), (int)Px(8f) + PxTrait(1f), (int)Px(9f) + PxTrait(1f)));   // + le bord CSS de 1 px

            if (!string.IsNullOrEmpty(journal) || !string.IsNullOrEmpty(quand))
            {
                GameObject jrn = NouveauUI("Jrn", go.transform);
                HorizontalLayoutGroup h = jrn.AddComponent<HorizontalLayoutGroup>();
                h.spacing = Px(8f);
                h.padding = new RectOffset(0, 0, 0, (int)Px(4f));   // `padding-bottom:4px`, avant le filet
                h.childAlignment = TextAnchor.LowerLeft;            // `align-items:baseline`
                h.childControlWidth = true; h.childControlHeight = true;
                h.childForceExpandWidth = false; h.childForceExpandHeight = false;
                TextMeshProUGUI nom = Etiquette(jrn.transform, "Journal", journal ?? "", 7.4f, AccentOr, DesignTokens.Current.hudSerifFont, true, 20f, true);
                nom.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;   // reste ACTIF même vide : c'est lui qui pousse l'horodatage à droite
                TextMeshProUGUI horo = Etiquette(jrn.transform, "Quand", quand ?? "", 5.4f, CouleurDeFraicheur(b.recency_band),
                                                 DesignTokens.Current.primaryFont, true, 13f, true);
                horo.enableWordWrapping = false;
                horo.gameObject.SetActive(!string.IsNullOrEmpty(quand));

                GameObject filet = NouveauUI("FiletOr", go.transform);   // `border-bottom:1px solid #b08d3e` = le jeton hudHairlineGold
                AjouterFond(filet, DesignTokens.Current.hudHairlineGold);
                LayoutElement lf = filet.AddComponent<LayoutElement>();
                lf.minHeight = PxTrait(1f); lf.preferredHeight = PxTrait(1f); lf.flexibleHeight = 0f;
                Espace(go.transform, Px(6f));                           // `margin-bottom:6px`
            }

            Etiquette(go.transform, "Titre", titre, 11.5f, TexteFort, DesignTokens.Current.hudSerifFont, true, 0f, false);

            if (!string.IsNullOrEmpty(quartier))
            {
                Espace(go.transform, Px(3f));
                Etiquette(go.transform, "Cle", quartier, 5.6f, TexteDiscret, DesignTokens.Current.primaryFont, false, 0f, false);
            }

            if (!string.IsNullOrEmpty(angle))
            {
                Espace(go.transform, Px(5f));
                GameObject rangee = NouveauUI("AngleRangee", go.transform);   // l'étiquette est `inline-block` : elle ne s'étire pas
                HorizontalLayoutGroup hr = rangee.AddComponent<HorizontalLayoutGroup>();
                hr.childAlignment = TextAnchor.UpperLeft;
                hr.childControlWidth = true; hr.childControlHeight = true;
                hr.childForceExpandWidth = false; hr.childForceExpandHeight = false;
                GameObject tag = NouveauUI("Angle", rangee.transform);
                HorizontalLayoutGroup ht = tag.AddComponent<HorizontalLayoutGroup>();
                ht.padding = new RectOffset((int)Px(5f), (int)Px(5f), (int)Px(3f), (int)Px(3f));
                ht.childControlWidth = true; ht.childControlHeight = true;
                ht.childForceExpandWidth = false; ht.childForceExpandHeight = false;
                Filets.Poser((RectTransform)tag.transform, DecorsDeScene.Filets.Journal.Evt);   // `.angle` : cerne 1 px #2a3648
                Etiquette(tag.transform, "Texte", angle, 5.4f, TexteFaible, DesignTokens.Current.primaryFont, true, 11f, true);
            }
        }

        /// <summary>`.brv` — une brève de la rue : le point et l'horodatage portent la même encre (l'or ce matin, la crème secondaire sinon).</summary>
        private void Breve(AmbientEventDto a)
        {
            string titre = TitreDeLaCarte(a.descriptor_i18n_key, null);
            string quand = FraicheurEnMots(a.recency_band);
            string quartier = NomDuQuartier(a.district, Quartiers);
            Color encre = CouleurDeFraicheur(a.recency_band);
            // E8 (f2 12/11, atelier cadre 125 `.brv.visee`) — le geste du pied est GLOBAL : la brève qu'il vise est MARQUÉE, sinon le joueur ne sait pas à quoi
            // il prête attention. Marquée seulement quand le geste peut partir (un jeton) : pas de cible sans bouton.
            bool visee = !string.IsNullOrEmpty(token) && ReferenceEquals(a, ProchainAAssister);

            GameObject go = NouveauUI("Breve", listeRoot);   // même nom, visée ou non : la marque se lit à son enfant « Lisere »
            AjouterFond(go, FondBloc);
            if (visee) MarquerLaVisee(go);
            else Filets.Poser((RectTransform)go.transform, DecorsDeScene.Filets.Journal.Evt);   // `.brv` : 1 px #2a3648
            HorizontalLayoutGroup h = go.AddComponent<HorizontalLayoutGroup>();
            h.padding = new RectOffset((int)Px(8f) + PxTrait(1f), (int)Px(8f) + PxTrait(1f), (int)Px(5f) + PxTrait(1f), (int)Px(5f) + PxTrait(1f));   // + le bord CSS de 1 px
            h.spacing = Px(7f);
            h.childAlignment = TextAnchor.UpperLeft;
            h.childControlWidth = true; h.childControlHeight = true;
            h.childForceExpandWidth = false; h.childForceExpandHeight = true;   // chaque colonne porte SON alignement vertical

            GameObject colPoint = NouveauUI("PointCol", go.transform);
            PileDeCarte(colPoint, new RectOffset(0, 0, (int)Px(3f), 0));          // `margin-top:3px`
            LayoutElement lc = colPoint.AddComponent<LayoutElement>();
            lc.minWidth = Px(5f); lc.preferredWidth = Px(5f); lc.flexibleWidth = 0f;
            GameObject point = NouveauUI("Point", colPoint.transform);
            Image disque = AjouterImage(point);
            disque.sprite = ProceduralUI.RadialDisc(Mathf.Max(4, Mathf.RoundToInt(Px(5f))), Color.white, Color.white);
            disque.color = encre;
            disque.raycastTarget = false;
            LayoutElement lp = point.AddComponent<LayoutElement>();
            lp.minWidth = Px(5f); lp.preferredWidth = Px(5f); lp.minHeight = Px(5f); lp.preferredHeight = Px(5f);

            GameObject corps = NouveauUI("Corps", go.transform);
            PileDeCarte(corps, new RectOffset(0, 0, 0, 0));
            corps.AddComponent<LayoutElement>().flexibleWidth = 1f;
            Etiquette(corps.transform, "Titre", titre, 7.6f, TexteFort, DesignTokens.Current.primaryFont, true, 0f, false);
            if (!string.IsNullOrEmpty(quartier))
            {
                Espace(corps.transform, Px(2f));
                Etiquette(corps.transform, "Cle", quartier, 5.8f, TexteDiscret, DesignTokens.Current.primaryFont, false, 0f, false);
            }

            if (!string.IsNullOrEmpty(quand))
            {
                GameObject colQuand = NouveauUI("QuandCol", go.transform);          // `align-self:center`
                VerticalLayoutGroup vq = PileDeCarte(colQuand, new RectOffset(0, 0, 0, 0));
                vq.childAlignment = TextAnchor.MiddleRight;
                TextMeshProUGUI horo = Etiquette(colQuand.transform, "Quand", quand, 5.4f, encre, DesignTokens.Current.primaryFont, true, 10f, true);
                horo.enableWordWrapping = false;
                // `.brv .qd{flex:none}` : la colonne garde la largeur de son texte (un `TMP_Text` n'a pas de largeur minimale : sans cela le
                // groupe la rétrécirait avec le titre et l'horodatage, sans retour à la ligne, déborderait du rect). `.brv div{flex:1;min-width:0}`
                // reste au titre.
                LayoutElement lq = colQuand.AddComponent<LayoutElement>();
                float largeur = horo.GetPreferredValues().x;
                lq.minWidth = largeur; lq.preferredWidth = largeur; lq.flexibleWidth = 0f;
            }
        }

        /// <summary>`.jrn6 .brv.visee{border-color:#b08d3e;box-shadow:inset 2px 0 0 #f2c96b}` — le cerne laiton du bouton allumé (jeton `hudHairlineGold`) et un
        /// liseré or de 2 px à gauche (jeton `hudMoneyGold`) : une FORME, pas la couleur seule. Le liseré est posé APRÈS le cerne (il le recouvre à gauche).</summary>
        private void MarquerLaVisee(GameObject go)
        {
            Contour(go, DesignTokens.Current.hudHairlineGold);
            GameObject lisere = NouveauUI("Lisere", go.transform);
            AjouterFond(lisere, DesignTokens.Current.hudMoneyGold);
            lisere.AddComponent<LayoutElement>().ignoreLayout = true;
            RectTransform rt = (RectTransform)lisere.transform;
            rt.anchorMin = Vector2.zero; rt.anchorMax = new Vector2(0f, 1f);
            rt.offsetMin = Vector2.zero; rt.offsetMax = new Vector2(PxTrait(2f), 0f);
        }

        /// <summary>La phase, en mots — cadre 126 : « quatre passent, une seule reste ».
        /// ⛔ Une phase INCONNUE s'affiche TELLE QUELLE. Le seul cran qui compte vraiment est
        /// celui qui ne s'en va pas ; rabattre l'inconnu sur « ça traîne » effacerait la seule
        /// distinction que cet écran existe pour montrer — même règle que la bande de ㊴.</summary>
        /// <summary>`phase_band` — le domaine du back est `onset | unfolding | receding | lingering | permanent`
        /// (`random-world.projection.service.ts:47`). ⛔ Corrigé le 22/09 (classe « le client compare une valeur que le back ne sert
        /// pas », mesurée par CLIENT-2) : le client testait `starting` et `settling` — `settling` est une valeur de RÉCENCE
        /// (`RandomWorldRecencyBand`), pas une phase — donc `onset` et `receding` sortaient BRUTS. Mots : atelier ca69012c §4,
        /// cadre 145, en capitales comme les autres phases de cet écran.</summary>
        /// <summary>C2 — le texte servi d'une clé, ou `null` si elle est vide ; la clé elle-même si le bundle ne la porte pas.</summary>
        private static string Texte(string cle) =>
            string.IsNullOrEmpty(cle) ? null : MafiaCleanCity.I18n.Libelle.Gabarit(cle, cle);   // repli = la clé (compté)

        /// <summary>C2 — les trous d'un titre de brève : `outlet` et `subject` sont des CLÉS servies (résolues à leur tour),
        /// `district` un slug, rendu par son nom de fiction.</summary>
        public static IDictionary<string, string> ParametresDuTitre(HeadlineParamsDto p, WorldDistrictDto[] quartiers)
        {
            var d = new Dictionary<string, string>();
            if (p == null) return d;
            if (!string.IsNullOrEmpty(p.outlet)) d["outlet"] = Texte(p.outlet);
            if (!string.IsNullOrEmpty(p.subject)) d["subject"] = Texte(p.subject);
            if (!string.IsNullOrEmpty(p.district)) d["district"] = NomDuQuartier(p.district, quartiers);
            if (!string.IsNullOrEmpty(p.frame)) d["frame"] = p.frame;
            return d;
        }

        /// <summary>C2 — `district-16` → « La Lisière » (nom de fiction de `world/districts`), sinon son nom de code, sinon
        /// « quartier 16 ». Un texte qui n'est pas un slug est rendu tel quel.</summary>
        public static string NomDuQuartier(string slug, WorldDistrictDto[] quartiers) =>
            NomServiDuQuartier(slug, quartiers) ?? (string.IsNullOrEmpty(slug) ? slug : string.Format(Lib("quartier {0}"), int.Parse(
                slug.Substring("district-".Length), System.Globalization.CultureInfo.InvariantCulture)));

        /// <summary>Comme `NomDuQuartier`, mais `null` quand le slug n'a pas de nom servi — pour une phrase qui ne doit pas dire « quartier 16 ».</summary>
        public static string NomServiDuQuartier(string slug, WorldDistrictDto[] quartiers)
        {
            if (string.IsNullOrEmpty(slug)) return slug;
            const string prefixe = "district-";
            int id;
            if (!slug.StartsWith(prefixe, System.StringComparison.Ordinal)
                || !int.TryParse(slug.Substring(prefixe.Length), System.Globalization.NumberStyles.None,
                                 System.Globalization.CultureInfo.InvariantCulture, out id))
                return slug;
            if (quartiers != null)
                foreach (WorldDistrictDto q in quartiers)
                    if (q != null && q.id == id)
                        return !string.IsNullOrEmpty(q.name) ? q.name
                             : !string.IsNullOrEmpty(q.name_canonical) ? q.name_canonical
                             : null;
            return null;
        }

        /// <summary>Un titre commence par une capitale : les descripteurs servis sont écrits pour s'insérer dans une phrase
        /// (« un pâté de maisons bruyant »).</summary>
        private static string Capitale(string t) =>
            string.IsNullOrEmpty(t) ? t : char.ToUpper(t[0], System.Globalization.CultureInfo.GetCultureInfo("fr-FR")) + t.Substring(1);

        public static string PhaseEnMots(string bande)
        {
            switch (bande)
            {
                case "onset":     return Lib("ÇA COMMENCE");
                case "unfolding": return Lib("ÇA SE DÉPLOIE");
                case "receding":  return Lib("ÇA RETOMBE");
                case "lingering": return Lib("ÇA TRAÎNE");
                case "permanent": return Lib("ÇA NE PARTIRA PAS");
                default: return string.IsNullOrEmpty(bande) ? Lib("PHASE INCONNUE") : bande;
            }
        }

        /// <summary>㊳ (§G de la passe UX, 26/09) : la fraîcheur servie (`recency_band`) en MOTS — table 49 (`journal.fraicheur.*`),
        /// repli à l'octet. « fresh » brut était montré au joueur (la note de la 49 le gardait exprès : décision close).
        /// Une bande inconnue ne s'écrit PAS : jamais l'identifiant à l'écran.</summary>
        public static string FraicheurEnMots(string bande)
        {
            switch (bande)
            {
                case "fresh":    return MafiaCleanCity.I18n.Libelle.Gabarit("journal.fraicheur.fresh", "tout frais");
                case "settling": return MafiaCleanCity.I18n.Libelle.Gabarit("journal.fraicheur.settling", "récent");
                case "fading":   return MafiaCleanCity.I18n.Libelle.Gabarit("journal.fraicheur.fading", "déjà ancien");
                default: return null;
            }
        }

        /// <summary>Les listes du dernier chargement — crochets de test.</summary>
        public NewsBeatDto[] Breves { get; private set; } = new NewsBeatDto[0];
        public AmbientEventDto[] Rue { get; private set; } = new AmbientEventDto[0];
        public RandomWorldEventDto[] Monde { get; private set; } = new RandomWorldEventDto[0];

        /// <summary>Repli NOMMÉ sur échec réseau — jamais une exception, jamais un écran noir
        /// (patron ㊲ : `Render(null)` a fait planter un autre écran de ce dépôt à la première
        /// ligne qui lisait le payload).</summary>
        private void RendreEtatIndisponible()
        {
            // ⛔ VIDER D'ABORD. Laisser les brèves du chargement précédent afficherait un journal
            // PÉRIMÉ sous un message d'erreur — et un journal périmé se lit exactement comme un
            // journal frais. ㊲ a payé ce défaut sur sa liste de règles.
            Breves = new NewsBeatDto[0];
            Rue = new AmbientEventDto[0];
            Monde = new RandomWorldEventDto[0];
            indisponible = true;
            MettreAJourLePied();   // la note ne garde pas la cible d'une rue qui n'est plus affichée

            for (int i = listeRoot.childCount - 1; i >= 0; i--)
                UnityEngine.Object.Destroy(listeRoot.GetChild(i).gameObject);

            sousTitre.text = Lib("LE JOURNAL N'EST PAS ARRIVÉ");
            MajCompteur(0, 0, Lib("DANS LA RUE"));
            MajCompteur(1, 0, Lib("À LA UNE"));
            MajCompteur(2, 0, Lib("EN COURS"));

            // ⚠️ « Pas de réponse » N'EST PAS « rien ne bouge » — et c'est toute la différence
            // que ce repli existe pour dire. Les compteurs à zéro sont identiques dans les deux
            // cas ; seul ce texte les sépare. Sans lui, une panne de route se lirait comme une
            // nuit tranquille.
            MajPanneau(Lib("CE QU'ON SAIT VRAIMENT"),
                Lib("Pas de réponse"),
                // table 80 @20ceeca0 : version NEUTRE (sans « cette nuit »), clé gardée
                MafiaCleanCity.I18n.Libelle.Gabarit("journal.bloc.on_n_a_pas_eu_de_reponse_ce_n_est_pas_la_ville_est_calme_c_est_on_ne_sait_pas_ce_qu_elle_a_fait_cette_nuit", "on n\u2019a pas eu de réponse. Ce n\u2019est pas \u00AB\u00A0la ville est calme\u00A0\u00BB\u00A0: c\u2019est \u00AB\u00A0on ne sait pas ce qu\u2019elle a fait\u00A0\u00BB."));
        }

        // ═══ Géométrie — conventions du châssis de la série 6, PAS une maquette mesurée au pixel
        // ⚠️ Les six cadres ratifiés (m-125..130) fixent la COMPOSITION — enseigne, trois
        // compteurs, liste, panneau — pas des cotes. Les hauteurs ci-dessous reprennent celles
        // du châssis déjà en place sur ㊴/㊲ ; elles sont assumées comme conventions, et c'est
        // dit ici plutôt que présenté comme une mesure. ⇒ Ce qui EST opposable à la maquette :
        // l'ordre des blocs, les trois compteurs, les libellés, et le fait que les clés i18n
        // s'affichent SOUS les titres.
        private const float CssMargeX    = 13f;
        private const float CssMargeHaut = 13f;   // `.enseigne{margin:13px 13px 0}`
        private const float CssEcart     =  9f;
        private const float CssHBreve    = 52f;
        private const float CssHPanneau  = 92f;

        // `#111823` (`.une`, `.brv`, `.evt`, `.pann`) est à 3/255 de ce jeton (même choix que `PiedDEcran`).
        private static Color FondBloc    => DesignTokens.Current.lieutenantMedallionOuter;
        private static Color TexteFort   => DesignTokens.Current.hudCreme;
        private static Color TexteFaible => DesignTokens.Current.hudCremeSecondary;
        /// <summary>L'ardoise des métadonnées (`.cle`, `.brv span` : #7a838d) — aucun jeton à moins de 4/255 (même littéral que `PiedDEcran`).</summary>
        private static Color TexteDiscret => new Color32(0x7a, 0x83, 0x8d, 255);
        // Référence screen_c1 : #f2c96b. accentGold (#ffd23f) est plus jaune de
        // (+13,+9,-43) et a été refusé par le juge visuel sur les trois planches.
        private static Color AccentOr    => DesignTokens.Current.hudMoneyGold;
        private static Color AccentVif   => HeatBucketResolver.SeverityColor(
                                                HeatBucketResolver.Severity.Severe);

        private RectTransform listeRoot;
        private TextMeshProUGUI sousTitre;
        private readonly TextMeshProUGUI[] compteurNombre = new TextMeshProUGUI[3];
        private readonly TextMeshProUGUI[] compteurLibelle = new TextMeshProUGUI[3];
        private TextMeshProUGUI pannSur, pannTitre, pannTexte;
        private GameObject panneauGo;

        /// <summary>L'enseigne : « Le journal » et, dessous, CE QUE CE CADRE MONTRE. Les six
        /// cadres ratifiés ne diffèrent que par ce sous-titre — « ce qui se dit ce matin »,
        /// « ce qui arrive à la ville », « ce qui ne partira pas »… C'est donc lui qui porte le
        /// MODE de lecture, et il n'est pas décoratif.</summary>
        private void ConstruireEnseigne(Transform parent)
        {
            GameObject go = NouveauUI("Enseigne", parent);
            // `.enseigne` : plaque 178° translucide, bord 1 px #2a3648, filet bas 2 px laiton, liseré blanc — recette MESURÉE de ㊳,
            // posée par le décor ; le texte reste ici.
            DecorDeScene.HabillerEnseigne((RectTransform)go.transform, DecorsDeScene.Filets.Journal.Enseigne, DecorsDeScene.Journal);
            go.AddComponent<LayoutElement>().flexibleHeight = 0f;   // la hauteur SUIT le texte (`margin:13px 13px 0`, padding 7/8, bords 1/2)
            var v = go.AddComponent<VerticalLayoutGroup>();
            v.padding = new RectOffset((int)Px(11f), (int)Px(11f), (int)Px(7f) + PxTrait(1f), (int)Px(8f) + PxTrait(2f));
            v.spacing = Px(5f);
            v.childControlWidth = true; v.childControlHeight = true;
            v.childForceExpandWidth = true; v.childForceExpandHeight = false;

            TextMeshProUGUI titre = NouveauTexte(go.transform, "Titre", MafiaCleanCity.I18n.Libelle.Gabarit("plus.entree.le_journal_la_rue", "Le journal & la rue"),
                Px(17f), AccentOr, DesignTokens.Current.hudSerifFont);
            titre.alignment = TextAlignmentOptions.Center;
            titre.fontStyle = FontStyles.Bold;
            titre.characterSpacing = 20f;   // `.enseigne b{font:700 17px/1;letter-spacing:.2em}`
            Ligne1(titre, Px(17f));
            // UNE ligne : le corps ne se réduit que si le mot servi déborde de la plaque (EN « The paper & the street ») ; plancher 10 px CSS.
            titre.enableAutoSizing = true;
            titre.fontSizeMax = Px(17f);
            titre.fontSizeMin = Px(10f);

            sousTitre = NouveauTexte(go.transform, "SousTitre", "", Px(6.4f), TexteFaible,
                DesignTokens.Current.primaryFont);
            sousTitre.alignment = TextAlignmentOptions.Center;
            sousTitre.fontStyle = FontStyles.Bold;
            sousTitre.characterSpacing = 34f;   // `.enseigne i{font:700 6.4px/1;letter-spacing:.34em}`
            Ligne1(sousTitre, Px(6.4f));
        }

        /// <summary>Les TROIS compteurs. Chacun compte une LISTE différente — c'est pour ça que
        /// l'écran charge trois flux et pas un.
        /// ⚠️ Les nombres sont posés à deux chiffres (« 01 », « 04 ») comme la maquette : un
        /// compteur qui saute de « 9 » à « 10 » fait bouger toute la ligne.</summary>
        private void ConstruireCompteurs(Transform parent)
        {
            GameObject bande = NouveauUI("Compteurs", parent);
            bande.AddComponent<LayoutElement>().flexibleHeight = 0f;   // la hauteur SUIT les deux lignes de la boîte
            var h = bande.AddComponent<HorizontalLayoutGroup>();
            h.spacing = Px(6f);
            h.childControlWidth = true; h.childControlHeight = true;
            h.childForceExpandWidth = false; h.childForceExpandHeight = true;
            TMPro.ShaderUtilities.GetShaderPropertyIDs();   // avant tout `SetFloat` sur l'underlay (patron ㊲)

            for (int i = 0; i < 3; i++)
            {
                GameObject c = NouveauUI("Compteur" + i, bande.transform);
                AjouterFond(c, DesignTokens.Current.hudGaugeFaceOuter);   // `.fen` : #0a0e16
                // `.fen{flex:1}` : trois boîtes ÉGALES, quelle que soit la longueur du libellé (largeur préférée nulle, part égale du reste)
                var boite = c.AddComponent<LayoutElement>();
                boite.minWidth = 0f; boite.preferredWidth = 0f; boite.flexibleWidth = 1f;
                LueurInterne(c.transform);
                Filets.Poser((RectTransform)c.transform, DecorsDeScene.Filets.Journal.Fen);   // `.fen` : 1 px #2a3648 mesuré
                var v = c.AddComponent<VerticalLayoutGroup>();
                v.padding = new RectOffset((int)Px(4f), (int)Px(4f), (int)Px(4f) + PxTrait(1f), (int)Px(3f) + PxTrait(1f));
                v.spacing = Px(3f);
                v.childControlWidth = true; v.childControlHeight = true;
                v.childForceExpandWidth = true; v.childForceExpandHeight = false;

                // `.fen b{font:700 14px/1 'DejaVu Sans';letter-spacing:.06em;text-shadow:0 0 8px #7fd4d999}`
                compteurNombre[i] = NouveauTexte(c.transform, "Nombre", "00", Px(14f),
                    DesignTokens.Current.hudGaugeArcCold, DesignTokens.Current.primaryFont);
                compteurNombre[i].alignment = TextAlignmentOptions.Center;
                compteurNombre[i].fontStyle = FontStyles.Bold;
                compteurNombre[i].characterSpacing = 6f;
                Ligne1(compteurNombre[i], Px(14f));
                Halo(compteurNombre[i]);

                // `.fen>span{font:700 5.4px/1.1;letter-spacing:.16em;color:#8a979c;text-transform:uppercase}`
                compteurLibelle[i] = NouveauTexte(c.transform, "Libelle", "", Px(5.4f),
                    DesignTokens.Current.onSurfaceSecondary, DesignTokens.Current.primaryFont);
                compteurLibelle[i].alignment = TextAlignmentOptions.Center;
                compteurLibelle[i].fontStyle = FontStyles.Bold | FontStyles.UpperCase;
                compteurLibelle[i].characterSpacing = 16f;
                Ligne1(compteurLibelle[i], Px(5.4f * 1.1f));
            }
        }

        /// <summary>`line-height` de la maquette : la boîte d'un texte d'UNE ligne mesure la hauteur du CSS, pas l'interligne de la fonte.</summary>
        private static void Ligne1(TextMeshProUGUI t, float hauteur)
        {
            t.enableWordWrapping = false;
            var le = t.gameObject.AddComponent<LayoutElement>();
            le.minHeight = hauteur; le.preferredHeight = hauteur;
        }

        // Le `text-shadow` du chiffre : un underlay du GLYPHE, aux valeurs que ㊲ a mesurées contre la même règle (`ReputationScreenController`,
        // `HaloDilatation` / `HaloDouceur` / correction d'amplitude : le composage linéaire et le flou gaussien ne se recopient pas).
        private const float HaloOpacite = 0x99 / 255f / 2.13f;
        private const float HaloDilatation = 0.12f, HaloDouceur = 0.55f;

        private static void Halo(TextMeshProUGUI t)
        {
            Material m = t.fontMaterial;   // INSTANCE, jamais le matériau partagé
            m.EnableKeyword(TMPro.ShaderUtilities.Keyword_Underlay);
            Color teinte = DesignTokens.Current.hudGaugeArcCold;
            teinte.a = HaloOpacite;
            m.SetColor(TMPro.ShaderUtilities.ID_UnderlayColor, teinte);
            m.SetFloat(TMPro.ShaderUtilities.ID_UnderlayOffsetX, 0f);
            m.SetFloat(TMPro.ShaderUtilities.ID_UnderlayOffsetY, 0f);
            m.SetFloat(TMPro.ShaderUtilities.ID_UnderlayDilate, HaloDilatation);
            m.SetFloat(TMPro.ShaderUtilities.ID_UnderlaySoftness, HaloDouceur);
            t.UpdateMeshPadding();
        }

        /// <summary>`.fen{box-shadow:inset 0 0 10px #7fd4d91f}` — la lueur cyan à l'intérieur de la boîte, sous son bord.</summary>
        private void LueurInterne(Transform boite)
        {
            GameObject go = NouveauUI("Lueur", boite);
            go.AddComponent<LayoutElement>().ignoreLayout = true;
            Etirer((RectTransform)go.transform, PxTrait(1f));
            const int texels = 2;   // texels par px CSS du sprite
            Color teinte = ProceduralUI.CouleurPourMelangeLineaire(DesignTokens.Current.hudGaugeArcCold,
                DesignTokens.Current.hudGaugeFaceOuter, 0x1f / 255f, out _);
            Image img = AjouterFond(go, Color.white);
            img.sprite = ProceduralUI.LueurInterneAlpha(10 * texels, teinte);
            img.type = Image.Type.Sliced;
            img.pixelsPerUnitMultiplier = texels / Mathf.Max(1e-3f, Px(1f));   // 1 px CSS du sprite = 1 px CSS à l'écran
        }

        /// <summary>Le cadre de la liste — un CADRE borné, et dedans un CONTENU libre d'être haut.
        /// ⛔ CAUSE 7 (CLIENT-3, 07/10, ㊳ B2) : « liste coupée au pixel par le bas (à 1920 : 3 cartes, la 3ᵉ tranchée) ; aucun défilement » — le manque « ASSUMÉ » ci-dessous n'était pas une
        /// décision de f2. Le cadre est maintenant une FENÊTRE défilante (`ListeDefilante.Equiper` : ScrollRect + fondu en fin de course + ascenseur) : les brèves du bas sont atteignables et le
        /// joueur voit qu'il y a une suite.
        ///
        /// ⛔ MESURÉ le 2026-09-03, et les deux symptômes n'avaient QU'UNE cause. Ma première
        /// version mettait le `VerticalLayoutGroup` directement sur le cadre : sa hauteur
        /// MINIMALE devenait alors la somme des vingt lignes. Le parent ne pouvant pas descendre
        /// sous ce minimum, tout retombait aux hauteurs minimales — d'où les titres écrasés sur
        /// leur ligne de quartier — et le cadre lui-même débordait sous le dock, ce qui rendait
        /// le masque inutile puisqu'il découpait un rectangle déjà trop grand.
        /// ★ J'ai d'abord corrigé les DEUX symptômes séparément (hauteur des lignes, puis masque)
        ///   et l'image est revenue IDENTIQUE. Deux correctifs qui ne changent rien disent qu'on
        ///   n'a pas trouvé la cause — pas qu'il en faut un troisième.
        /// ⇒ CADRE : `minHeight = 0`, aucun layout group, un `RectMask2D`. Il prend l'espace qui
        ///   reste et ne peut jamais le dépasser.
        ///   CONTENU : ancré en haut, sa propre pile, libre de mesurer ce qu'il veut — il déborde
        ///   du cadre, et c'est le masque qui décide de ce qui se voit.
        /// (Historique : ce n'était PAS un défilement — « manque ASSUMÉ », la maquette ne dessine aucune barre. Remplacé : une liste qu'on ne peut pas atteindre n'est pas assumable.)</summary>
        private RectTransform ConstruireListe(Transform parent)
        {
            // `.elast` : la boîte de la liste (#0d0f10, 1 px #2a3648, 7/8) autour du cadre masqué — elle porte l'élasticité, le masque
            // garde son contenu à l'intérieur du padding.
            GameObject boite = NouveauUI("Elast", parent);
            AjouterFond(boite, DesignTokens.Current.surfaceBase);
            Filets.Poser((RectTransform)boite.transform, DecorsDeScene.Filets.Journal.Elast);
            var bv = boite.AddComponent<VerticalLayoutGroup>();
            // padding 7/8 À L'INTÉRIEUR du bord de 1 px. À DROITE, la fenêtre va jusqu'au bord et c'est son contenu qui se retire : l'ascenseur tombe
            // dans la gouttière, plus SUR la carte (C9).
            bv.padding = new RectOffset((int)Px(8f) + PxTrait(1f), PxTrait(1f), (int)Px(7f) + PxTrait(1f), (int)Px(7f) + PxTrait(1f));
            bv.childControlWidth = true; bv.childControlHeight = true;
            bv.childForceExpandWidth = true; bv.childForceExpandHeight = false;
            var be = boite.AddComponent<LayoutElement>();
            be.minHeight = 0f; be.preferredHeight = 0f; be.flexibleHeight = 1f;

            GameObject cadre = NouveauUI("Liste", boite.transform);
            var le = cadre.AddComponent<LayoutElement>();
            le.minHeight = 0f;          // ⇐ LA ligne qui manquait
            le.preferredHeight = 0f;
            le.flexibleHeight = 1f;     // prend ce qui reste, jamais plus
            cadre.AddComponent<RectMask2D>();

            GameObject contenu = NouveauUI("Contenu", cadre.transform);
            var rt = (RectTransform)contenu.transform;
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.offsetMin = Vector2.zero; rt.offsetMax = new Vector2(-(int)Px(8f), 0f);

            var v = contenu.AddComponent<VerticalLayoutGroup>();
            v.spacing = 0f;   // chaque carte porte SA marge basse (`.une` 4 px, `.brv`/`.evt` 3 px), posée par `RendreListe`
            v.childControlWidth = true; v.childControlHeight = true;
            v.childForceExpandWidth = true; v.childForceExpandHeight = false;
            v.childAlignment = TextAnchor.UpperCenter;
            var fit = contenu.AddComponent<ContentSizeFitter>();
            fit.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            ListeDefilante.Equiper((RectTransform)cadre.transform, rt, DesignTokens.Current.surfaceBase);   // cause 7 : défilement + fondu + ascenseur
            return rt;
        }

        /// <summary>Le panneau bas — ce que l'écran ne peut pas dire. Hauteur PLANCHER, pas
        /// figée : ㊴ a montré hier qu'un cadre de hauteur fixe recevant une PHRASE fait
        /// chevaucher son titre et déborder son corps.</summary>
        private void ConstruirePanneau(Transform parent)
        {
            GameObject go = NouveauUI("Panneau", parent);
            panneauGo = go;
            AjouterFond(go, FondBloc);
            Filets.Poser((RectTransform)go.transform, DecorsDeScene.Filets.Journal.Pann);   // `.pann` : 1 px #2a3648 mesuré
            var le = go.GetComponent<LayoutElement>() ?? go.AddComponent<LayoutElement>();
            le.minHeight = Px(CssHPanneau);
            le.preferredHeight = -1f;
            le.flexibleHeight = 0f;

            var v = go.AddComponent<VerticalLayoutGroup>();
            v.padding = new RectOffset((int)Px(10f), (int)Px(10f), (int)Px(9f), (int)Px(9f));
            v.spacing = Px(3f);
            v.childControlWidth = true; v.childControlHeight = true;
            v.childForceExpandWidth = true; v.childForceExpandHeight = false;

            pannSur = NouveauTexte(go.transform, "SurTitre", "", Px(7.5f), DesignTokens.Current.onSurfaceSecondary,
                DesignTokens.Current.primaryFont);
            pannTitre = NouveauTexte(go.transform, "Titre", "", Px(13f), AccentOr,
                DesignTokens.Current.hudSerifFont);
            pannTexte = NouveauTexte(go.transform, "Texte", "", Px(9f), TexteFaible,
                DesignTokens.Current.primaryFont);
        }

        /// <summary>Le pied de la maquette (`.jrn6 .pied` : cadres du Journal, « Y PRÊTER ATTENTION » + sa note) — cause 3, ㊳ B4 (CLIENT-3, 07/10). Grammaire `.cta6` (`PiedDEcran.Forme.Cta6`), ÉTEINT à la pose, ALLUMÉ par `MettreAJourLePied` quand la rue sert un événement à attendre :
        /// la route `POST /v1/ambient/attend/:id` existe (TD-822, 11/11 ; elle manquait au 07/10, TD-848 : le pied était alors posé fidèle au cadre et SANS MENTIR, éteint).</summary>
        private void ConstruirePied(Transform parent)
        {
            GameObject pied = NouveauUI("Pied", parent);
            var v = pied.AddComponent<VerticalLayoutGroup>();
            // la colonne porte DÉJÀ les 13 px de côté, et son écart de 9 px EST le `padding-top` du pied : ni l'un ni l'autre ne se paie deux fois
            v.padding = new RectOffset(0, 0, 0, (int)Px(14f));
            v.spacing = Px(5f);
            v.childControlWidth = true; v.childControlHeight = true;
            v.childForceExpandWidth = true; v.childForceExpandHeight = false;
            pied.AddComponent<LayoutElement>().flexibleHeight = 0f;

            GameObject bouton = NouveauUI("BoutonAssister", pied.transform);
            AjouterImage(bouton);
            Button b = Retour.NouveauBouton(bouton);
            b.targetGraphic = bouton.GetComponent<Image>();
            b.interactable = false;   // éteint tant qu'aucun événement n'est servi (`MettreAJourLePied`)
            b.onClick.AddListener(() => StartCoroutine(Assister()));
            boutonAssister = b;
            var h = bouton.AddComponent<HorizontalLayoutGroup>();
            h.padding = new RectOffset((int)Px(8f), (int)Px(8f), (int)Px(8f), (int)Px(8f));
            h.childAlignment = TextAnchor.MiddleCenter;
            h.childControlWidth = true; h.childControlHeight = true;
            h.childForceExpandWidth = false; h.childForceExpandHeight = false;
            bouton.AddComponent<LayoutElement>().flexibleHeight = 0f;
            TextMeshProUGUI lib = NouveauTexte(bouton.transform, "Libelle",
                MafiaCleanCity.I18n.Libelle.De("journal", "bouton", "Y PRÊTER ATTENTION"), Px(8.5f), Color.white, DesignTokens.Current.primaryFont);
            lib.fontStyle = FontStyles.Bold;
            lib.characterSpacing = 11f;   // `.cta6` letter-spacing .11em
            lib.alignment = TextAlignmentOptions.Center;
            lib.enableWordWrapping = false;
            libelleAssister = lib;
            PiedDEcran.StylerLeBouton(bouton, lib, PiedDEcran.Forme.Cta6, PiedDEcran.Etat.Eteint);

            // `.note6` : 6,4 px, centrée, #8a979c ; les mots « prêter attention » en or vif gras
            string phrase = MafiaCleanCity.I18n.Libelle.De("journal", "bloc", "on peut assister à ce qui se passe — c’est le seul geste que la rue accepte");
            // `#f2c96b` EST hudMoneyGold et `#8a979c` EST onSurfaceSecondary (garde Palette) : les jetons, dans la balise aussi
            // la valeur d'AVANT le déploiement dit encore « assister » : le mot en or suit la phrase réellement servie
            string mot = Lib("assister");
            if (phrase.Contains("prêter attention")) mot = "prêter attention";
            noteParDefaut = phrase.Replace(mot, "<b><color=#" + ColorUtility.ToHtmlStringRGB(DesignTokens.Current.hudMoneyGold) + ">" + mot + "</color></b>");
            TextMeshProUGUI note = NouveauTexte(pied.transform, "Note",
                noteParDefaut, Px(6.4f),
                DesignTokens.Current.onSurfaceSecondary, DesignTokens.Current.primaryFont);
            note.alignment = TextAlignmentOptions.Center;
            note.enableWordWrapping = true;
            noteDuPied = note;
        }

        /// <summary>Un contour, en QUATRE BANDES d'un pixel — jamais un enfant plein rect.
        ///
        /// ⛔ MESURÉ sur ㊱ le 2026-09-02 : un enfant qui couvre tout le rect de son parent est
        /// dessiné APRÈS le graphique du parent, donc il le RECOUVRE — 82,5 % de l'écran était
        /// passé en doré. `SetAsFirstSibling` n'y change rien : il ordonne les FRÈRES, pas un
        /// enfant vis-à-vis de son parent.
        /// ⇒ Quatre bandes de bord, qui ne couvrent que ce qu'elles doivent peindre.
        /// ⚠️ `ignoreLayout` sur chacune : sans lui, le `VerticalLayoutGroup` du parent les
        /// empilerait comme du contenu et pousserait le vrai contenu hors du cadre.</summary>
        private void Contour(GameObject cible, Color couleur)
        {
            float e = PxTrait(1f);
            var bords = new (Vector2 min, Vector2 max, Vector2 oMin, Vector2 oMax)[]
            {
                (new Vector2(0f, 1f), Vector2.one,        new Vector2(0f, -e),  Vector2.zero),   // haut
                (Vector2.zero,        new Vector2(1f, 0f), Vector2.zero,        new Vector2(0f, e)), // bas
                (Vector2.zero,        new Vector2(0f, 1f), Vector2.zero,        new Vector2(e, 0f)), // gauche
                (new Vector2(1f, 0f), Vector2.one,        new Vector2(-e, 0f),  Vector2.zero),   // droite
            };
            foreach (var b in bords)
            {
                GameObject bord = NouveauUI("Bord", cible.transform);
                AjouterFond(bord, couleur);
                var le = bord.AddComponent<LayoutElement>();
                le.ignoreLayout = true;
                var rt = (RectTransform)bord.transform;
                rt.anchorMin = b.min; rt.anchorMax = b.max;
                rt.offsetMin = b.oMin; rt.offsetMax = b.oMax;
            }
        }

        private static void AjouterHauteur(GameObject go, float hauteur)
        {
            var le = go.GetComponent<LayoutElement>() ?? go.AddComponent<LayoutElement>();
            le.minHeight = hauteur; le.preferredHeight = hauteur; le.flexibleHeight = 0f;
        }

        /// <summary>Item 0.6 — les littéraux STATIQUES de ㊳ passent par `journal.bloc.<slug>`,
        /// repli sur le littéral.
        /// ⛔ N'Y PASSENT PAS : les CLÉS servies par le serveur (`headline_i18n_key`,
        /// `descriptor_i18n_key`, `template_i18n_key`). Elles s'affichent TELLES QUELLES —
        /// c'est ce que la maquette dessine, et c'est le maillon L1 que le cadre 130 déclare :
        /// « écrire les titres et les brèves ». Les faire passer par un traducteur qui ne les
        /// connaît pas rendrait la même chaîne en prétendant l'avoir traduite.</summary>
        private static string Lib(string litteral) =>
            MafiaCleanCity.I18n.Libelle.De("journal", "bloc", litteral);

        // ═══ Construction de la mise en page ═════════════════════════════════════════════════

        private void BuildLayout()
        {
            Canvas canvas = MafiaCleanCity.Shell.CanvasRacine.Resoudre(transform, mountParent);
            // ⛔ LA RACINE SOUS `transform`, PAS SOUS `mountParent` — 4e geste du correctif de
            // gabarit (voir `SetMountParent`). Sous `mountParent`, `JournalRoot` naîtrait FRÈRE
            // de l'hôte : le shell croirait contrôler une sous-arborescence qui ne contient pas
            // l'écran. Hors shell (`mountParent == null`), on retombe sur le canvas comme avant.
            Transform root = mountParent != null ? transform : canvas.transform;

            // La racine PLEIN ÉCRAN — jamais un panneau intermédiaire : c'est elle qui sert de
            // référence d'échelle à `Px()`/`PxTrait()` (un conteneur plus étroit fausserait
            // TOUTE la mise à l'échelle par un facteur muet).
            GameObject racine = NouveauUI("JournalRoot", root);
            racinePleinEcran = (RectTransform)racine.transform;
            Etirer(racinePleinEcran);
            // LE DÉCOR DE SCÈNE (CLIENT-2, design `Tools/decor-de-scene-2026-10-07/DESIGN.md`) : la scène du district à 0,24, le voile,
            // le support A (halos or et cyan sur le 178°) et le cerne d'or — DÉCLARÉS au catalogue, plus de fond plat ici.
            DecorPose decor = DecorDeScene.Poser(racine.transform, DecorsDeScene.Journal);

            // ⛔ LE CHROME MANGE SA PART, EN HAUT ET EN BAS — posé AVANT toute capture sous
            // chrome. Quatre écrans sur quatre portaient ce défaut le même jour (⑨ et ② en bas,
            // ㊱ aux deux bouts, ㊴ non mesuré jusqu'à hier). Hors shell les insets valent 0 et
            // l'écran remplit tout, ce qui est le comportement voulu.
            VerticalLayoutGroup pile = racine.AddComponent<VerticalLayoutGroup>();
            pile.padding = new RectOffset(
                (int)Px(CssMargeX), (int)Px(CssMargeX),
                0,   // le haut : sous la bande de scène, posé (et recalculé à chaque rect) par ReserverLaBande juste dessous
                (int)MafiaCleanCity.Shell.ShellChrome.BottomInsetPx);   // le bas : la marge est celle du pied (`padding-bottom:14px`)
            pile.spacing = Px(CssEcart);
            pile.childControlWidth = true; pile.childControlHeight = true;
            pile.childForceExpandWidth = true; pile.childForceExpandHeight = false;

            // §5.6 du design : la pile commence SOUS max(barre, bande de scène 21 %), comme le panneau de la maquette.
            DecorDeScene.ReserverLaBande(pile, decor, Px(CssMargeHaut));
            // B9 : le cerne FERME l'écran AU-DESSUS de la barre d'onglets du shell (sans cela son filet bas et ses montants passent dessous).
            if (decor.Cerne != null) decor.Cerne.offsetMin = new Vector2(0f, MafiaCleanCity.Shell.ShellChrome.BottomInsetPx);

            ConstruireEnseigne(racine.transform);
            ConstruireCompteurs(racine.transform);
            listeRoot = ConstruireListe(racine.transform);
            ConstruirePanneau(racine.transform);
            ConstruirePied(racine.transform);
            RendreEtatInitial();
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

    /// <summary>screen_c1 — les correspondances « valeur du domaine → apparence », chacune en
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
    public static class JournalResolvers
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
                    "JournalResolvers.CouleurPour : membre de EtatDomaine non résolu.");
            }
        }
    }
}
