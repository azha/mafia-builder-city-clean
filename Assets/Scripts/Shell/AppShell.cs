using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
using MafiaCleanCity.CityMap;
using MafiaCleanCity.Operational; // DashboardController + LaunderingController (both live here — see each file's own namespace)
using MafiaCleanCity.Operational.Lieutenant;
using MafiaCleanCity.Operational.Selling;
// ⛔ LES QUATRE ASSEMBLIES AJOUTÉES À `Shell.asmdef` AVEC CES USINGS (chantier joignabilité).
//    Le shell est le point de composition : il monte, donc il dépend. Le sens est SÛR et vérifié
//    avant de l'écrire — `Economy`, `Account`, `CitySim` et `CoreLoops` ne référencent QUE
//    `ShellContracts` (jamais `Shell`), donc aucun cycle possible ; `ShellContracts` existe
//    précisément pour que les écrans parlent au shell sans en dépendre.
using MafiaCleanCity.Economy.Shop;
using MafiaCleanCity.Account.Profile;
using MafiaCleanCity.Account.Settings;
using MafiaCleanCity.Onboarding;
using MafiaCleanCity.CitySim.Inspection;
using MafiaCleanCity.CitySim.Precinct;
using MafiaCleanCity.CoreLoops.Compression;
using MafiaCleanCity.Mouvements;
using MafiaCleanCity.Theme;
using TMPro;

namespace MafiaCleanCity.Shell
{
    // W3.U1 C1 — LE PATRON que les 11 lots d'écrans suivants imitent (design §3 C1).
    //
    // Possède : le Canvas racine, le TabBar (5 onglets persistants), un emplacement de contenu
    // (`ContentSlot`), un emplacement de TopBar réservé (`TopBarSlot`, construit ici VIDE — W3.U1 C2
    // le peuple) — design D2. AUCUNE route consommée : le shell est pur agencement (design §3.0).
    //
    // Mécanisme de confinement (BLOCKING-3 du design) : les 9 contrôleurs d'écran existants
    // DÉCOUVRENT un Canvas (`FindFirstObjectByType<Canvas>`) et étirent un fond plein écran à SA
    // racine. Monté nu dans un shell propriétaire du Canvas, ce comportement recouvre les deux
    // barres (ni détruites ni recréées — simplement cachées). `MountTenant<T>` appelle
    // `IShellTenant.SetMountParent(ContentSlot)` sur le locataire AVANT que son `Start()` (différé
    // d'une frame après `AddComponent`) ne construise sa mise en page — le locataire parente alors
    // sa racine dans `ContentSlot` au lieu de découvrir le Canvas.
    //
    // Ordre des enfants du Canvas (sibling order — c'est ce qui prouve la non-occlusion, design
    // C1-F2, "ordre de frères ou test de raycast") : ContentSlot (index 0, sous les barres) PUIS
    // TopBarSlot PUIS TabBarRoot (indices croissants = rendus AU-DESSUS en uGUI ScreenSpaceOverlay).
    // Un locataire qui étire un fond plein écran DANS ContentSlot reste donc toujours sous les deux
    // barres, quel que soit ce qu'il fait à l'intérieur de son propre parent.
    //
    // Les onglets étaient ceux du canon, recopiés verbatim (`docs/tech/08_ui_screens/
    // global_conventions_core.md:62-68` — Home/City/Org/Pipeline/More) : Home → DashboardController
    // (screen_1) ; City → CityMapController ("carte") ; Org → LieutenantScreenController ; Pipeline
    // → LaunderingController (le MÊME contrôleur que `DashboardController.OpenPipeline()` ouvre déjà,
    // précédent existant REUSE) ; More → sheet vide assumée (screen_12, hors périmètre).
    // AMENDÉ (item 0.4 de `front.md`, Tools/charpente-item0-4-design.md) — implémente désormais
    // AUSSI `IShellNavigator` : les deux sites qui ouvraient un écran en créant une racine de
    // scène nue (`DashboardController.OpenNav`, `ExceptionQueueController.OpenDetail`) montent
    // maintenant PAR CE SHELL, en surimpression, confinés dans `ContentSlot` — voir
    // `MonterLocataireEnSurimpression<T>` plus bas.
    // AMENDÉ DE NOUVEAU (items 0.2/0.3/0.3-bis, ruling user 2026-08-25, Tools/charpente-item0-2-3-
    // design.md) — le dock ratifié est **Empire · Famille · Filière · Plus** : « on est déjà sur la
    // carte, elle sort du dock ». `Tab.Home` et `Tab.City` FUSIONNENT en **`Tab.Empire`**, qui monte
    // `CityMapController` — la branche City d'hier, déplacée, pas réécrite : Empire EST la carte.
    // `DashboardController` n'est plus monté par AUCUN onglet (débranché du DOCK, dit et non
    // masqué). Ceci ferme aussi le cycle fermé mesuré avant ce lot (`City` n'était atteignable QUE
    // depuis un district, lui-même atteignable QUE depuis `City` — `DistrictInteriorScreenController`
    // était donc injoignable depuis un shell en marche) : la première branche du cycle est
    // désormais ouverte par le démarrage lui-même.
    // AMENDÉ ROUND 3 (revue ⊥, BLOQUANT 2, Tools/charpente-item0-2-3-implementation-notes.md
    // § BLOQUANT 2) — débrancher `DashboardController` du dock l'avait aussi débranché de TOUTE
    // production : ses 4 seuls appelants (`BuildingCardController`/`ExceptionQueueController`/
    // `AutonomyInboxController` via `OpenNav`, `ExceptionDetailController` via
    // `ExceptionQueueController.OpenDetail`) devenaient injoignables (forme C du socle). Décision B
    // ratifiée (« l'Accueil devient l'ouverture de session, posée en surimpression au-dessus de
    // l'Empire », front.md §4) branchée MINIMALEMENT dans `AcquireSessionThenActivateHome` : le
    // shell monte désormais `DashboardController` EN SURIMPRESSION (`MonterLocataireEnSurimpression
    // <T>`, item 0.4 — aucun mécanisme nouveau) juste après avoir activé Empire, SEULEMENT sur le
    // chemin qui vient d'activer l'onglet par défaut (même sentinel `(Tab)(-1)` que ci-dessus —
    // jamais sur un joueur qui a déjà navigué ailleurs). Toujours PAS un onglet du dock. CORRIGÉ
    // (item 0.5 §2, C2) — l'énoncé précédent disait que son propre écran (les 4 panneaux orphelins)
    // restait ENTIÈREMENT hors périmètre : FAUX depuis ce chunk — voir `MonterPanneauxAccueil`.
    public class AppShell : MonoBehaviour, IShellSessionSink, IShellNavigator, IOuvreurDeFicheOperationnelle, IFermetureDuCoffre, IEntreeDeDistrict, IRetourDuShell, IAcheteurDeLocal
    {
        public enum Tab { Empire, Org, Pipeline, More }

        [Header("Backend")]
        private string baseUrlPose;   // posée par un appelant (tests, shell) ; sinon la source unique
        private string baseUrl { get => baseUrlPose ?? MafiaCleanCity.AdresseDuBack.Url; set => baseUrlPose = value; }
        // hud-session-arbitrages-design.md §1.2 (B1) — « le SHELL possède la session » : une
        // identité, portée par un [SerializeField] — LA migration déjà payée (un futur écran de
        // login l'écrit, rien d'autre). Défaut = le compte démo operational_demo, celui du premier
        // onglet (Empire) activé par `Start()`. `SetIdentity` permet à un appelant (un test, un futur écran
        // de login) de la remplacer AVANT `Start()` — même fenêtre synchrone que `SetToken`/
        // `SetMountParent` reçus par un locataire.
        //
        // AMENDÉ (revue ⊥ B2, 2026-08-30) — `identityExplicitlySet` distingue « ce champ porte le
        // défaut sérialisé, personne n'a d'opinion » (rang 3 de la précédence documentée dans
        // `DemoIdentityResolver.cs`) de « ce champ porte un appel EXPLICITE » (rang 1). Sans cette
        // distinction, `DemoIdentityResolver.ResolveAndSignIn` ne pouvait pas voir la différence entre
        // les deux et la variable d'ENVIRONNEMENT (rang 2) battait toujours `SetIdentity` — exactement
        // l'inverse de l'intention : `CharpenteOuvertureSessionOverlayPlayModeTests.cs:492` et
        // `NavigationPlayModeTests.cs:225` posent une identité DÉLIBÉRÉMENT invalide pour exercer la
        // branche de repli-échec, et rougissaient dès qu'un éditeur voisin posait
        // `MAFIA_DEMO_IDENTIFIER` — la configuration même que ce lot existe pour permettre.
        [Header("Identité de session (B1 — le shell signe UNE fois)")]
        [SerializeField] private string demoIdentifier = MafiaCleanCity.IdentiteDeDemo.Operationnelle;
        [SerializeField] private string demoPassword = MafiaCleanCity.IdentiteDeDemo.MotDePasseOperationnel;
        private bool identityExplicitlySet;

        // ---- test hooks --------------------------------------------------
        public Tab CurrentTab { get; private set; } = (Tab)(-1); // "no tab activated yet" — a named state, not a magic default

        /// <summary>L'onglet que le DOCK signale — distinct de `CurrentTab`, et c'est le correctif.
        ///
        /// ⛔ MESURÉ le 2026-09-06 : sous l'intérieur de district, `CurrentTab` vaut la sentinelle
        /// `(Tab)(-1)` et **0 indicateur sur 4 est allumé** ; sous un autre écran, 1 sur 4 l'est.
        /// Un juge ⊥ l'avait vu par l'autre bout — « 0 pixel doré dans toute la bande du dock » —
        /// et les planches le confirment : ③ en porte 172, ⑥ 95, ① **zéro**. Les quatre objets
        /// EXISTENT ; c'est l'ÉTAT qui manque. *Avant de corriger un objet absent, vérifier qu'il
        /// est absent* : ici il ne l'était pas.
        /// ⇒ Cause : `EnterDistrict` ne touche pas `CurrentTab`, et le fichier le dit — mais on ne
        ///   peut PAS le lui faire toucher : la sentinelle `(Tab)(-1)` est lue par la garde
        ///   d'acquisition de session (trois sites), qui distingue « aucun onglet activé » de
        ///   « onglet activé ». Lui donner une valeur ici changerait un dispositif qui n'a rien à
        ///   voir avec le dock. *Une garde utile sur un domaine devient un défaut dès qu'on
        ///   l'applique à un autre* — on ne réutilise donc pas sa variable.
        /// ⇒ Deux questions, deux champs : `CurrentTab` reste « quel onglet a été activé », et
        ///   celui-ci répond « quel onglet le dock met en évidence ». Entrer dans un district
        ///   signale l'Empire, parce que le district S'ATTEINT depuis l'Empire.</summary>
        private Tab ongletSignale = (Tab)(-1);
        public GameObject MountedTenantGameObject { get; private set; }
        public System.Type MountedTenantType { get; private set; }
        /// <summary>True only while the 5th tab (More) is current — the EMPTY destination is
        /// asserted BY THIS VALUE (design C1-F1), never by the absence of a mounted component
        /// (a shell that mounts nothing on every tab would otherwise pass vacuously).</summary>
        public bool OnEmptyMoreDestination { get; private set; }

        public RectTransform ContentSlot { get; private set; }
        public RectTransform TopBarSlot { get; private set; }
        public RectTransform TabBarRoot { get; private set; }
        public Canvas ShellCanvas { get; private set; }
        /// <summary>W3.U1 C2 — the persistent TopBar, built ONCE into `TopBarSlot` (never torn down
        /// on a tab switch, unlike a tenant screen). Null until `BuildLayout()` runs.</summary>
        public TopBarController TopBar { get; private set; }

        // nav-hud-design-v1.md §3.3 (chunk 2) — the state a single `MountedTenantGameObject` field
        // can't carry on its own: "are we inside a district, and which one". -1 = "sur la carte", a
        // NAMED state, never a magic default read as "district zero".
        public int CityTabDistrictId { get; private set; } = -1;

        // hud-session-arbitrages-design.md §1.2 (B1, AMENDE nav-hud-design-v1.md §6.1) — LE
        // MAILLON, refondu : le shell acquiert SON PROPRE jeton UNE FOIS dans `Start()` (plus
        // d'`AdoptToken` reçu d'un locataire — cette direction meurt avec la course qu'elle portait,
        // §1.1 : « le sujet n'est pas la course, c'est l'identité »). `Token` est ensuite DONNÉ à
        // chaque locataire monté, dans la fenêtre synchrone de `MountTenant<T>`.
        public string Token { get; private set; }
        public SessionOpenDto LastSessionOpen { get; private set; }

        // B4 (passe UX 2026-09-24, f2-D18) — le cycle de vie de la session : voir `CycleDeSession`. Injectables pour les tests hors
        // réseau ; par défaut, l'heure de sortie vit dans `PlayerPrefs` et les requêtes partent par `SessionClient`.
        public IHorodatageDeSortie HorodatageDeSortie = new HorodatageDeSortiePlayerPrefs();
        public System.Func<System.DateTime> Horloge = () => System.DateTime.UtcNow;
        public ITransportDeSession TransportDeSessionPourTest;
        /// <summary>« La suite » (cadre 4) : sa source d'état. Null ⇒ la source réseau ; un test pose la sienne (hors réseau).</summary>
        public ISourceDeLaSuite SourceDeLaSuitePourTest;
        /// <summary>Ce qui attend un geste au menu « Plus » : sa source. Null ⇒ la source réseau ; un test pose la sienne.</summary>
        public ILecturesDuMenuPlus LecturesDuMenuPlusPourTest;
        // Change à chaque démontage : une réponse partie pour un menu démonté se jette, avant même que `Destroy` soit passé.
        private int generationDuMenuPlus;
        /// <summary>B5 — le compte par appareil : son transport et son stockage (null ⇒ HTTP et PlayerPrefs), et le régime forcé en test
        /// (en éditeur, le régime est l'existant ; un test pose ceci pour exercer le chemin d'un build joueur, hors réseau).</summary>
        public IAuthDuCompte AuthDuComptePourTest;
        public IStockageDeCompte StockageDuComptePourTest;
        public bool RegimeAppareilPourTest;
        /// <summary>B5 — l'issue de la dernière acquisition du compte d'appareil (gardes) ; null en régime existant.</summary>
        public IssueDuCompte DerniereIssueDuCompte { get; private set; }
        /// <summary>B5 — l'écran « La partie n'a pas pu commencer » : au lancement, et quand la session de jeu ne se reprend pas (gardes).</summary>
        public EcranEchecDeDemarrage EchecDeDemarrage { get; private set; }
        // La VÉRITÉ sur « l'écran d'échec est affiché » : détruit par un autre, la référence vaut null alors que les verrous sont pris.
        private bool verrousDEchec;
        // L'échec du lancement, gardé jusqu'à « Réessayer » ou au coffre : c'est lui qui veut l'écran tant qu'il n'y a pas de jeton.
        private bool lancementEchoue;
        private IssueDuCompte echecDuLancement;
        /// <summary>B4 — nombre de retours au premier plan qui ont rouvert une session (test hook).</summary>
        public int SessionsRouvertesAuRetour { get; private set; }
        /// <summary>Une séquence `close`/`open` est en vol (retour au premier plan ou jour servi).</summary>
        private bool retourEnCours;
        // Tout retour au premier plan est DÛ jusqu'à sa séquence (R1) ; `remonteeDue` : une remontée R2 qui l'attend.
        private bool retourDu, remonteeDue;

        // C3-1 — la session renouvelable, en mémoire seulement ; le vol vit dans `VolDeRenouvellement`.
        /// <summary>Le transport du refresh (null ⇒ HTTP).</summary>
        public ITransportDeRenouvellement TransportDeRenouvellementPourTest;
        public const float SondageDuRenouvellementS = 20f;
        /// <summary>Cadence de la minuterie de renouvellement, en secondes RÉELLES.</summary>
        public float CadenceDuRenouvellementS = SondageDuRenouvellementS;
        private readonly SessionRenouvelable sessionRenouvelable = new SessionRenouvelable();
        private VolDeRenouvellement volDeRenouvellement;
        private RepriseDeSession repriseDeSession;
        /// <summary>Ce qui sépare deux essais de reprise, en secondes RÉELLES.</summary>
        public System.Func<float, object> AttenteDeRepriseS = s => new WaitForSecondsRealtime(s);
        /// <summary>Test hooks : écrans remontés par une reprise hors session neuve, boucles de renouvellement parties.</summary>
        public int RemonteesDeReprise { get; private set; }
        public int BouclesDeRenouvellement { get; private set; }
        private System.Func<string, string> substitutionDeLaSession;
        private Coroutine coroutineRenouvellement;
        public SessionRenouvelable SessionRenouvelablePourTest => sessionRenouvelable;
        /// <summary>Ce que le dernier renouvellement a tranché ; null si la session n'en a pas connu.</summary>
        public IssueDeReprise.Etat? DerniereIssueDuRenouvellement => volDeRenouvellement?.DerniereIssue;
        /// <summary>La phrase servie d'un renouvellement sanctionné, sinon null.</summary>
        public string PhraseServieDuRenouvellement => volDeRenouvellement?.PhraseServie;

        /// <summary>F14 — la phase affichée HORS district : celle que `session/open` projette (`day_phase`, figée à
        /// l'ouverture), jamais dérivée côté client (§6.3), jamais celle d'un district quitté. `null` (pas de session, ou
        /// back qui ne la sert pas encore) ⇒ `DayPhaseResolver` rend l'état nommé « — ».</summary>
        public string PhaseHorsDistrict() => LastSessionOpen?.day_phase;

        /// <summary>Le nombre de locataires déjà montés À L'INSTANT où le dictionnaire a été
        /// amorcé — `-1` s'il ne l'a pas été. La garde lit CECI, pas `I18nCatalog.Charge` : un
        /// booléen « chargé » est vrai aussi quand on l'a chargé TROP TARD, c'est-à-dire après
        /// qu'un écran a déjà rendu ses replis pour toute la session. *La propriété qui compte
        /// n'est pas « est-ce chargé ? » mais « était-ce chargé AVANT le premier montage ? ».*</summary>
        public int MontagesAuChargementDuCatalogue { get; private set; } = -1;

        // §6.2 — la valeur citywide_bucket, sondée par CE shell avec SON jeton (voir
        // AcquireSessionThenActivateHome — Deviation notée là : sonde inconditionnelle sous B1,
        // plus simple et sans fenêtre de course que le repli conditionnel du chunk 5). Null tant que
        // rien n'a résolu.
        public string CitywideHeatBucket { get; private set; }
        // Précédent maison DOUBLEMENT attesté (DashboardController.cs:54-55, "Any district id 1..18
        // returns the same citywide_bucket" ; OrgVitalsPanelController.cs:21) — jamais un nombre neuf.
        private const int HeatProbeDistrictId = 16;

        /// <summary>E2a (design-couche-mouvement.md §3) — LA régie de mouvement du client : créée par le shell, PUBLIÉE dans
        /// `RegieMouvement` (sur le précédent de `ShellChrome.PublierInsets`), retirée avec lui. Les contrôleurs n'y touchent jamais
        /// directement : ils passent par les façades de `RegieMouvement`.</summary>
        public Regie RegieDeMouvement { get; private set; }

        private readonly List<GameObject> tabButtons = new List<GameObject>();
        // Item 0.5 §C3 (Tools/charpente-item05-C3-implementation-notes.md) — la bande (yMin/yMax)
        // de CHAQUE panneau posé par `NouveauPanneauAccueil`, mémorisée pour que
        // `RebatirPanneauxAccueilPourResolutionCourante()` puisse la RECUIRE depuis
        // `ContentSlot.rect.height` COURANT plutôt que de rester figée sur celui du montage — voir
        // le docstring de cette méthode pour ce que « figée » a coûté, mesuré par la photo (C2).
        private readonly List<(RectTransform rt, float yMin, float yMax)> panneauxAccueilBandes =
            new List<(RectTransform rt, float yMin, float yMax)>();
        private bool initialized;

        private void Start()
        {
            EnsureInitialized();
            StartCoroutine(AcquireSessionThenActivateHome());
        }

        /// <summary>B1 — remplace `SetIdentity` sérialisé par une valeur d'appel AVANT `Start()`.
        /// Fenêtre synchrone identique à `SetToken`/`SetMountParent` : appelé même-frame que
        /// `AddComponent&lt;AppShell&gt;()`, avant que `Start()` (différé d'une frame) ne lise ces
        /// champs. §1.3 : « le champ sérialisé est la migration déjà payée » — ce setter est son
        /// point d'entrée pour un appelant qui doit poser une AUTRE identité que le défaut Home
        /// (ex. `NavigationPlayModeTests.cs`, identité citymap_demo). AMENDÉ (revue ⊥ B2) : marque
        /// aussi `identityExplicitlySet`, pour que le résolveur ignore une variable d'environnement
        /// concurrente — un appel explicite exprime une intention, il doit battre une configuration
        /// de poste (voir la précédence documentée dans `DemoIdentityResolver.cs`).</summary>
        public void SetIdentity(string identifier, string password)
        {
            demoIdentifier = identifier;
            demoPassword = password;
            identityExplicitlySet = true;
        }

        // Defensive: whenever the SHELL itself is torn down (a test destroying its host GameObject,
        // a scene unload, …), the CURRENT tenant goes with it — regardless of whether the caller
        // remembered to call UnmountCurrentTenant first. The tenant host is ALSO parented under
        // ContentSlot (see MountTenant), so this is normally redundant with Unity's own cascade —
        // this handler is the explicit, no-doubt guarantee.
        private void OnDestroy()
        {
            UnmountCurrentTenant();
            MafiaCleanCity.I18n.I18nCatalog.ApresChargement -= ReappliquerLesMotsDuChrome;
            // Seulement la nôtre : un autre shell a pu poser la sienne depuis.
            if (ReferenceEquals(MafiaCleanCity.ClientHttp.Substitution, substitutionDeLaSession)) MafiaCleanCity.ClientHttp.Substitution = null;
            // La régie vit avec le shell : elle est sur ce GameObject (détruite avec lui, `Regie.OnDestroy` se retire du registre) ;
            // on retire ici la publication explicitement, sans toucher à celle d'un autre (une régie de test).
            if (RegieDeMouvement != null && ReferenceEquals(RegieMouvement.Courante, RegieDeMouvement)) RegieMouvement.Publier(null);
        }

        /// <summary>E2a (design §3, §5) — crée la régie, lit le niveau de mouvement (le réglage du joueur de ⑲ et, sur Android,
        /// l'échelle de durée d'animation du système : `MouvementReduit`), puis la publie. AVANT `BuildLayout()` : le chrome peut
        /// s'y attacher dès sa construction.</summary>
        private void CreerLaRegie()
        {
            RegieDeMouvement = gameObject.AddComponent<Regie>();
            MouvementReduit.Appliquer();
            RegieMouvement.Publier(RegieDeMouvement);
        }

        private void EnsureInitialized()
        {
            if (initialized) return;
            initialized = true;
            CreerLaRegie();
            BuildLayout();
            EnsureEventSystem();
            MafiaCleanCity.I18n.I18nCatalog.ApresChargement += ReappliquerLesMotsDuChrome;   // rendu dans `OnDestroy`
            substitutionDeLaSession = sessionRenouvelable.Substituer;   // les copies du jeton partent avec le courant ; rendu dans `OnDestroy`
            MafiaCleanCity.ClientHttp.Substitution = substitutionDeLaSession;
        }

        /// <summary>Repose les mots du chrome persistant (barre haute et dock) dans la langue du catalogue chargé. Abonnée à
        /// `I18nCatalog.ApresChargement` ; publique pour les gardes.</summary>
        public void ReappliquerLesMotsDuChrome()
        {
            if (TopBar != null) TopBar.ReappliquerLesMots();
            for (int i = 0; i < tabButtons.Count && i < DockRatifie.Length; i++)
            {
                TextMeshProUGUI t = tabButtons[i].GetComponentInChildren<TextMeshProUGUI>();
                if (t != null) t.text = LibelleDuDock(DockRatifie[i].libelle);
            }
        }

        private static string LibelleDuDock(string libelle) =>
            MafiaCleanCity.I18n.Libelle.De("chrome", "onglet", libelle).ToUpperInvariant();

        /// <summary>Les langues du bundle, recopiées de `SUPPORTED_LOCALES` (back, `i18n/string_table.ts`). Toute autre valeur de
        /// compte est ignorée : le back la rabattrait sur « en » et `I18nClient` refuserait ce bundle.</summary>
        private static readonly string[] LanguesDuBundle = { "en", "fr" };

        /// <summary>La langue du COMPTE (`GET /v1/me`) devient la langue voulue, avant l'amorce. Panne, `null` ou valeur hors
        /// domaine : la valeur courante reste — on n'invente pas une préférence.</summary>
        private IEnumerator LireLaLangueDuCompte(string jeton)
        {
            MeDto moi = null;
            yield return new DashboardClient { BaseUrl = baseUrl }.GetMe(jeton, m => moi = m,
                (code, msg) => Debug.LogWarning($"[AppShell] langue du compte non lue ({code} {msg})"));
            if (moi == null || string.IsNullOrEmpty(moi.locale)) yield break;
            if (System.Array.IndexOf(LanguesDuBundle, moi.locale) < 0)
            {
                Debug.LogWarning($"[AppShell] langue du compte hors domaine « {moi.locale} » — ignorée");
                yield break;
            }
            MafiaCleanCity.I18n.I18nCatalog.LocaleVoulue = moi.locale;
        }

        /// <summary>Switch the shell to `tab`: unmount the current tenant (if any), then mount the
        /// new one INTO `ContentSlot` via `IShellTenant.SetMountParent`. Idempotent-ish: re-activating
        /// the SAME tab still remounts (mirrors a real nav-bar re-tap — no special-cased no-op).</summary>
        public void ActivateTab(Tab tab)
        {
            EnsureInitialized();
            UnmountCurrentTenant();
            PoserLaRacine(() => ActivateTab(tab));
            CurrentTab = tab;
            ongletSignale = tab;
            // ⚠️ PLUS AUCUNE destination vide : `Tab.More` monte ㊲ (La réputation) depuis ce
            // commit. Le drapeau est CONSERVÉ plutôt que supprimé — il est la façon dont l'écran
            // vide s'affirme PAR VALEUR et non par l'absence d'un composant monté, et un futur
            // onglet sans destination en aura besoin. Le mettre à `false` ici dit « aucune
            // destination n'est vide aujourd'hui », ce qui est vrai et vérifiable ; le supprimer
            // dirait « la question ne se pose plus », ce qui est faux.
            OnEmptyMoreDestination = false;

            // §3.3 — "re-tap Empire from a district brings back the map, by the ORDINARY remount
            // path — no special-cased no-op" (Empire IS the old City branch, items 0.2/0.3).
            // CityTabDistrictId resets to -1 for EVERY tab activation (not just Empire): the
            // leading action is meaningless outside a district view, so any tab switch clears it
            // defensively — EnterDistrict is the ONLY path that sets it back (§3.3 only names the
            // City case explicitly, before the fusion; this chunk extends the SAME reset to the
            // other 3 tabs so the back-to-map leading action can never survive a jump straight to
            // e.g. Org (round 11, revue ⊥ MINEUR m1 — PARAPHRASÉ, jamais cité : `LabelFor` ne rend
            // qu'une flèche nue depuis round 8, aucun libellé à deux mots) — an obvious-defect
            // guard, not a design reinterpretation, consigned as a Deviation).
            CityTabDistrictId = -1;
            TopBar.SetLeadingAction(TopBarController.LeadingAction.None, null);
            // §6.3 — hors district, jamais la dernière valeur d'un district quitté (MÊME reset défensif
            // que CityTabDistrictId ci-dessus, pour LA MÊME raison : toute activation d'onglet efface ce
            // qui n'a de sens qu'EN district). F14 (23/09) : la valeur hors district est la phase de la
            // SESSION, projetée par le back à l'ouverture — plus « — » par défaut quand elle est servie.
            TopBar.SetDayPhase(PhaseHorsDistrict());
            TopBar.SetDescente(false);   // ①-4 — la descente est celle d'UN district : elle ne sort pas avec le joueur

            switch (tab)
            {
                // Empire EST la carte (items 0.2/0.3, ruling 2026-08-25) — fusion de Tab.Home et
                // Tab.City : la branche City d'hier, déplacée telle quelle, pas réécrite.
                // DashboardController n'est plus monté par aucun onglet (débranché, item 0.5).
                case Tab.Empire:
                    MountTenant<CityMapController>();
                    CityMapController cityMap = MountedTenantGameObject.GetComponent<CityMapController>();
                    if (cityMap != null) cityMap.OnEnterDistrict += EnterDistrict; // §3.3 — subscribed at mount time
                    break;
                case Tab.Org: MountTenant<LieutenantScreenController>(); break;
                case Tab.Pipeline: MountTenant<FiliereScreenController>(); break;   // ㊵ porte la filière (ruling de f2, 2026-09-23) ; ⑪ et ⑫ sortent du chemin joueur
                case Tab.More:
                    // ⇒ 2026-09-02 : `Tab.More` devient un MENU, et c'est une contrainte
                    // d'arithmétique, pas de goût — le dock n'a que QUATRE bulles, et il reste des
                    // écrans à atteindre (㊱ Horizon et la suite) qui n'ont aucune entrée. Un
                    // cinquième onglet n'existe pas ; une liste sous le quatrième, si.
                    // Historique : cet onglet était la destination VIDE assumée, puis ㊲ y a été
                    // monté en direct (premier écran atteignable du programme) — il est désormais
                    // la PREMIÈRE ENTRÉE du menu, joignable en un geste de plus, pas perdue.
                    MonterMenuPlus();
                    break;
            }
            RefreshTabButtonVisuals();
        }

        /// <summary>nav-hud-design-v1.md §3.3 (chunk 2) — enters `districtId`, replacing whatever is
        /// currently mounted (only ever wired to fire while the Empire tab's CityMapController is
        /// mounted — its own OnEnterDistrict subscription, above; Empire is the old City branch,
        /// items 0.2/0.3). CORRIGÉ (revue ⊥ round 2, C7 —
        /// l'énoncé précédent citait un corps et une plage de lignes qui n'existaient déjà plus
        /// après la fusion ci-dessous) : passe désormais par le MÊME corps privé partagé que
        /// `MountTenant&lt;T&gt;` et `MonterLocataireEnSurimpression&lt;T&gt;` — `ConstruireLocataire&lt;T&gt;`,
        /// plus bas — ni une copie ni un second mécanisme de montage. `UnmountCurrentTenant()` is
        /// called here for the SAME reason `ActivateTab` calls it before its own `MountTenant&lt;T&gt;` :
        /// `ConstruireLocataire&lt;T&gt;`'s body never unmounts on its own, that's always the CALLER's
        /// job — "un seul locataire à la fois —
        /// entrer dans un district DÉTRUIT CityMapController" (§3.3 preamble). The bearer token
        /// comes from the CityMapController tenant being replaced (its OWN demo-auth token, §3.2) —
        /// the design's own EnterDistrict(int) signature carries no token parameter and never says
        /// where one comes from; reading it off the outgoing tenant before destroying it is the
        /// only source available in this architecture at chunk 2 (Deviation, consigned).</summary>
        /// <summary>G4 (passe UX, 2026-09-24) — `IEntreeDeDistrict` : le MÊME geste qu'« Entrer » depuis l'onglet Empire, pour ③ monté
        /// en surimpression par l'Accueil.</summary>
        public void EntrerDansLeDistrict(int districtId) => EnterDistrict(districtId);

        public void EnterDistrict(int districtId)
        {
            // MESURÉ 2026-08-21 : ce jeton était pris UNIQUEMENT sur le locataire carte — donc
            // `null` dès qu'on entre dans un district sans venir de l'onglet Ville, et la requête
            // partait sans authentification (401 observé, écran vide sans message). Or B1 a
            // justement établi que LE SHELL possède la session : `Token` est la source, le jeton
            // du locataire n'est qu'un repli pour le cas où le shell n'a pas encore acquis la
            // sienne. La décision n'était appliquée qu'à moitié.
            string token = Token;
            if (string.IsNullOrEmpty(token)
                && MountedTenantType == typeof(CityMapController) && MountedTenantGameObject != null)
            {
                CityMapController cityMap = MountedTenantGameObject.GetComponent<CityMapController>();
                if (cityMap != null) token = cityMap.Token;
            }

            UnmountCurrentTenant();

            // ⛔ LE DOCK DOIT DIRE OÙ L'ON EST, et un district s'atteint depuis l'Empire. Sans cette
            // ligne, entrer dans un district par ce chemin laisse le dock MUET : `CurrentTab` garde
            // sa sentinelle, aucun des quatre indicateurs ne s'allume, et le joueur perd le seul
            // repère qui lui dit dans quelle branche il se trouve. Mesuré : 0 indicateur allumé sur
            // 4 ici contre 1 sur 4 partout ailleurs — et un juge ⊥ l'avait vu par les pixels,
            // « 0 px doré dans toute la bande du dock ».
            // ⚠️ On ne touche PAS `CurrentTab` : sa sentinelle est lue par la garde d'acquisition de
            //   session à trois endroits. C'est `ongletSignale` qui bouge — voir sa déclaration
            //   pour pourquoi ce sont deux questions et non une.
            ongletSignale = Tab.Empire;
            RefreshTabButtonVisuals();

            // FUSIONNÉ (item 0.4, charpente-item0-4-design.md §1.6/§2.2) — n'est plus une copie
            // verbatim du corps de `MountTenant<T>` : les DEUX appellent désormais
            // `ConstruireLocataire<T>`, qui porte les 4 gestes une seule fois. Cette copie était
            // d'ailleurs restée EN RETARD sur son original — ni `PublierInsetsDuChrome()` ni
            // `SetToken` n'y avaient jamais été portés (mesuré : la version précédente de ce
            // fichier ne les appelait pas ici) — la fusion les apporte, sans effet observable :
            // `DistrictInteriorScreenController.SetToken` est un no-op (`IShellTenant.cs:24-28` —
            // ce contrôleur reçoit sa donnée par `SetSession`, via la variable locale `token`
            // ci-dessus, pas par ce canal).
            // ⛔⛔ CE CHEMIN DOIT SE DÉCLARER AU SENTINELLE D'ACQUISITION, EXACTEMENT COMME
            //    `MonterLocataireEnSurimpression` — mesuré le 2026-09-02 (chantier C), capture à
            //    l'appui. Le correctif du même jour a appris au sentinelle à voir les
            //    SURIMPRESSIONS, parce que ce chemin-là ne touche pas `CurrentTab`. Or
            //    `EnterDistrict` ne le touche pas non plus : il pose `CityTabDistrictId`. La garde
            //    `CurrentTab == (Tab)(-1) && !UneSurimpressionAEteMontee` (`:418`, `:523`) le lit
            //    donc encore comme « personne n'a navigué », force le montage d'`Empire` quelques
            //    frames plus tard, et `ActivateTab` remet `CityTabDistrictId` à -1 en détruisant
            //    l'écran. ⇒ Un joueur qui touche un district pendant les 2 à 4 allers-retours de
            //    l'acquisition est ramené sur la carte. Ce n'est pas un artefact de test : c'est le
            //    chemin joueur.
            //    ★ *Le correctif précédent a fermé l'INSTANCE (la surimpression) et pas la CLASSE
            //      (« quelque chose a-t-il été monté ? »).* Le sentinelle observe la bonne grandeur
            //      depuis ce matin ; il ne la recevait simplement pas de tous ceux qui montent.
            //    Mesuré ici : `Capture_VuePrincipale_DistrictAvecBatiments_SousChromeV31` échouait
            //    sur `Expected: 16 · But was: -1`.
            UneSurimpressionAEteMontee = true;
            SurimpressionsMontees++;
            PoserLaRacine(() => EnterDistrict(districtId));   // APRÈS la déclaration au sentinelle : le district est une RACINE, pas une surimpression (Depiler)
            DistrictInteriorScreenController tenant = ConstruireLocataire<DistrictInteriorScreenController>(out GameObject host);
            MountedTenantGameObject = host;
            MountedTenantType = typeof(DistrictInteriorScreenController);
            AnimerEntreeDeLOnglet();   // L1 : shell.entree (un district est une racine d'onglet : l'écran d'avant est démonté)

            CityTabDistrictId = districtId;
            // §3.4 — AMENDÉ (2026-08-21, frontière avec le lot manomètre) : `TopBarSlot.rect.
            // height` seul est la hauteur NOMINALE (56px) — le médaillon pend sous cette hauteur
            // par construction (doctrine, voir `TopBarController.ManometreVerticalOffsetPx`) et
            // `EffectiveBottomOverhangPx` MESURE en live de combien. Sans lui, un titre positionné
            // pour juste dégager 56px se retrouve chevauché par l'anneau/le filet — c'est le rouge
            // que ce correctif ferme (nav-F4).
            // RE-AMENDÉ (2026-08-21, `Screen.safeArea`) : `TopBarSlot`/`TabBarRoot` sont maintenant
            // TRANSLATÉS par leur inset de zone sûre respectif (`BuildLayout`/`BuildTabBar`) — le
            // titre du district doit dégager la MÊME distance depuis le bord du canvas, insets
            // inclus, sinon un appareil à encoche/barre de gestes le chevaucherait quand même.
            (float topSafeInset, float bottomSafeInset) = SafeAreaInsetsLocal();
            float topInset = topSafeInset + TopBarSlot.rect.height + TopBar.EffectiveBottomOverhangPx;
            float bottomInset = bottomSafeInset + TabBarRoot.rect.height;
            tenant.SetSafeInsets(topInset, bottomInset); // §3.4
            // ARBITRAGES-user-2026-09-07 §C.14 (appliqué le 24/09) : plus de flèche dans le bandeau — on revient par l'onglet actif ou par Depiler().
            StartCoroutine(EnterDistrictSequence(tenant, token, districtId));
        }

        private IEnumerator EnterDistrictSequence(DistrictInteriorScreenController tenant, string token, int districtId)
        {
            yield return tenant.SetSession(token, districtId);
            if (tenant == null) yield break; // torn down mid-fetch (e.g. ExitToCityMap raced the request)
            // MESURÉ 2026-08-21 (capture de la vue principale) : `Render(null)` lève une
            // NullReferenceException à la première ligne qui lit le payload — l'écran principal
            // plantait dès que la récupération échouait (réseau, 404, session expirée). Le défaut
            // était visible dans le code même : la ligne SUIVANTE se protège déjà d'un payload
            // absent, celle-ci non. Un échec de fetch doit donner un état NOMMÉ, jamais une
            // exception : le contrôleur porte déjà ce repli déclaré pour un palier inconnu.
            if (tenant.LastFetch == null)
            {
                Debug.LogWarning($"[AppShell] district {districtId} : payload absent " +
                                 $"(code={tenant.LastErrorCode}) — repli déclaré affiché.");
                tenant.Render(new DistrictInteriorDto { day_phase = "UNAVAILABLE" });
                TopBar.SetDayPhase(PhaseHorsDistrict());   // F14 : le district n'a rien rendu — la phase de session
                TopBar.SetDescente(false);                 // ①-4 — rien de rendu, rien d'annoncé
                yield break;
            }
            tenant.Render(tenant.LastFetch);
            // §6.3 — le manomètre affiche day_phase SEULEMENT en district, valeur du DTO déjà
            // récupéré (JAMAIS dérivée côté client — §6.3 : "la donnée day_phase... est déjà
            // projetée par le back").
            TopBar.SetDayPhase(tenant.LastFetch?.day_phase);
            // ①-3 — dans un district, la descente est la SIENNE (`heat.escalated` du district, `SetSession` l'a attendue).
            bool descente = tenant.LastHeat != null && tenant.LastHeat.escalated;
            TopBar.SetDescente(descente);   // ①-4 — « DESCENTE », braise, pouls, tremblement ; le gyrophare est posé par le rendu
            tenant.CederLaPlaceAuBandeau(TopBar.Bandeau.Visible);
            AnnoncerAuBandeau(descente, "district-" + districtId);
        }

        /// <summary>§3.3 — "→ ActivateTab(Tab.Empire)" verbatim (Empire is the old City branch,
        /// items 0.2/0.3) : no special branch, the ordinary remount path resets CityTabDistrictId
        /// to -1 and clears the leading action.</summary>
        public void ExitToCityMap() => ActivateTab(Tab.Empire);

        // ─────────────────────────── « Revenir » en série 6 (ARBITRAGES-user-2026-09-07 §C.14, appliqué le 2026-09-24)
        // La flèche est RETIRÉE du bandeau (« pas de domicile en série 6 » ; l'ARGENT revient au bord, `RepositionMoneyCluster`).
        // Le « revenir » vit dans DEUX gestes, sans chrome ni mot :
        //   (1) toucher l'onglet ACTIF du dock ramène à sa racine — déjà vrai : chaque bouton d'onglet appelle `ActivateTab`, qui démonte
        //       tout (district, surimpressions, fiche) et remonte la racine ; dans un district, l'onglet signalé est l'Empire (la carte) ;
        //   (2) le retour du SYSTÈME (Android ; `Escape` dans l'éditeur) DÉPILE, un niveau par appui, dans cet ordre :
        //       surimpression → la RACINE du contexte, remontée par le geste qui l'avait montée (l'onglet, le district, ou l'entrée du
        //       menu Plus ; l'Accueil se ferme donc sur la carte) ; fiche du district → fermée ; district → la carte ; entrée du menu
        //       Plus → le menu ; racine d'un autre onglet → la carte. Sur la carte : rien (`racine`).
        //   ⇒ Depuis tout écran monté par le shell, des appuis successifs mènent à la carte (garde `RetourSerie6PlayModeTests`).
        // ⚠️ Limites dites : (a) les surimpressions IMBRIQUÉES (Conflit › Recruter ouvre la Famille) se dépilent ENSEMBLE vers la
        //    racine — le contenu d'une surimpression est bâti dans `ContentSlot` au `Start()` suivant, mêlé à celui de la racine ; un
        //    dépilage fin exigerait que chaque locataire range son contenu sous son hôte ; (b) la racine est REMONTÉE, pas conservée :
        //    un district re-demande son intérieur, un écran du menu recharge.

        /// <summary>Le compteur de surimpressions au dernier montage de RACINE : au-delà, une surimpression est ouverte.</summary>
        private int surimpressionsALaRacine;
        /// <summary>Le geste qui a monté la racine courante (onglet, district, entrée du menu Plus) — rejoué pour dépiler une surimpression.</summary>
        private System.Action remonterLaRacine;

        /// <summary>Vrai si une surimpression est ouverte au-dessus de la racine courante.</summary>
        public bool SurimpressionOuverte => SurimpressionsMontees > surimpressionsALaRacine;

        /// <summary>Appelé par CHAQUE montage de racine (`ActivateTab`, `EnterDistrict`, `MonterUneEntreeDuMenu`), après son propre
        /// compte de surimpressions : ce qui se monte ensuite par `MonterLocataireEnSurimpression` est au-dessus d'elle.</summary>
        private void PoserLaRacine(System.Action remonter)
        {
            surimpressionsALaRacine = SurimpressionsMontees;
            remonterLaRacine = remonter;
        }

        /// <summary>Une entrée du menu Plus devient la racine du contexte (le menu la remplace, elle ne s'y superpose pas).</summary>
        private void MonterUneEntreeDuMenu(System.Action monter)
        {
            monter();
            PoserLaRacine(() => MonterUneEntreeDuMenu(monter));
        }

        /// <summary>G1 (2026-09-26, maquette PROPOSÉE atelier 7380e10, cadres 0-1) — le geste d'une bulle du dock. L'Accueil n'était
        /// montré qu'UNE fois (à l'ouverture de session) ; sur la carte, sans rien par-dessus, toucher EMPIRE (l'onglet actif) le
        /// ROUVRE en surimpression. Partout ailleurs, la bulle remonte sa racine (`ActivateTab`, geste (1)). Le retour du système
        /// referme l'Accueil sur la carte (geste (2), déjà codé).
        /// ⚠️ Décidé (reco, 26/09) : le geste vit sur la BULLE, pas dans `ActivateTab` — sinon les remontées internes (retour du
        ///    système, sortie de district, remontée d'une racine) rouvriraient l'Accueil à chaque passage sur la carte.</summary>
        public void ToucherLOnglet(Tab tab)
        {
            if (tab == Tab.Empire && SurLaCarteSansRienDessus) { RouvrirLAccueil(); return; }
            ActivateTab(tab);
        }

        /// <summary>La carte, racine d'Empire, sans district, sans surimpression, coffre ouvert.</summary>
        public bool SurLaCarteSansRienDessus =>
            !CoffreFermeAffiche && CurrentTab == Tab.Empire && MountedTenantType == typeof(CityMapController)
            && CityTabDistrictId == -1 && !SurimpressionOuverte;

        /// <summary>L'Accueil ④ — UNE seule mise en page (passe UX du 26/09, §G P1 ; canon `ecrans-brennar-accueil.html`, cadres 0-2) :
        /// le `DashboardController` est monté en surimpression pour son FOND (qui cache la carte) et ses chemins de navigation, mais sa
        /// FEUILLE (« ACCUEIL · Portefeuille · Chaleur · Alertes ») est éteinte ; la zone de tête et la file sont posées par
        /// `MonterPanneauxAccueil`. Les trois sites qui montent l'Accueil passent ici.</summary>
        private DashboardController MonterLAccueil()
        {
            DashboardController accueil = MonterLocataireEnSurimpression<DashboardController>();
            accueil.MasquerLaFeuille();
            return accueil;
        }

        private void RouvrirLAccueil()
        {
            MonterLAccueil();
            StartCoroutine(PanneauxDeLAccueilRouvert(MontagesEffectues));
        }

        /// <summary>La tête et la file de l'Accueil rouvert, une frame APRÈS son fond (même marge et mêmes gardes que l'acquisition :
        /// sinon `DashboardBackdrop`, bâti au `Start()` suivant, les recouvre).
        /// ⛔ G1, suivi ⊥ de la passe UX (§I, 26/09) : elles étaient nourries de `LastSessionOpen`, la réponse du LANCEMENT — une carte
        ///    réglée depuis revenait « en attente ». Elles sont désormais RELUES : `POST session/open` recalcule `hl_card` et `queue` à
        ///    chaque appel (`session-open-sequence.service.ts`, `getCurrentCardProjection` dans le `Promise.all`), seule la ligne de session
        ///    est figée — par le même transport que le retour au premier plan (B4). Échec de la relecture ⇒ les panneaux SANS donnée
        ///    (leurs états vides nommés), jamais la réponse périmée. Décidé (reco, 26/09).</summary>
        private IEnumerator PanneauxDeLAccueilRouvert(int generation)
        {
            yield return null;
            SessionOpenDto frais = null;
            if (!string.IsNullOrEmpty(Token))
                yield return Transport().Ouvrir(Token, d => frais = d, (code, msg) => Debug.LogWarning($"[AppShell] Accueil rouvert : relecture impossible ({code} {msg})"));
            if (this == null) yield break;
            if (MontagesEffectues != generation || !SurimpressionOuverte) yield break;   // le joueur est déjà parti : ne pas l'enterrer
            if (frais != null) RetenirOuverture(frais);
            AccueilRelu = frais != null;
            MonterPanneauxAccueil(frais);
        }

        /// <summary>Vrai si le dernier Accueil rouvert a été nourri d'une relecture fraîche (G1) ; faux s'il a été monté sans donnée.</summary>
        public bool AccueilRelu { get; private set; }

        /// <summary>⛔ GESTE MORT fermé (f2 08/10 nuit, instruit par CLIENT-1) : une décision ACCEPTÉE depuis la carte de tête ou depuis ⑤
        /// (`OnDecisionTranchee`) laissait l'écran tel quel. Le shell referme ce qui est ouvert (⑤ et l'Accueil se dépilent ENSEMBLE vers la
        /// carte) puis ROUVRE l'Accueil comme le toucher d'EMPIRE (`RouvrirLAccueil` : relecture de `session/open`, qui ne sert
        /// plus la carte tranchée — terminale côté back). Une frame d'écart : la coroutine du locataire qui annonce finit avant le démontage.</summary>
        public void RelireLAccueilApresUneDecision() { if (this != null) StartCoroutine(RelireLAccueilApresUneDecisionCo()); }

        /// <summary>Crochet de test : combien de relectures de l'Accueil une décision tranchée a déclenchées.</summary>
        public int RelecturesApresDecision { get; private set; }

        private IEnumerator RelireLAccueilApresUneDecisionCo()
        {
            yield return null;
            if (this == null) yield break;
            RelecturesApresDecision++;
            if (SurimpressionOuverte) DemonterLesSurimpressions();
            yield return null;
            if (SurLaCarteSansRienDessus) RouvrirLAccueil();
        }

        /// <summary>TD-938 (a) — un AGIR que le back a répondu `navigate` (④ ou ⑤ lèvent `OnNavigate`) : le shell referme ④/⑤ et MÈNE à l'écran
        /// servi (`NavigationApresGeste`). Aucun `session/open` ici : toute réouverture de l'Accueil le relit déjà, la carte tranchée n'y sera plus.
        /// Écran INCONNU (null, vide, hors table ; `supply_chain_trace` mène à ㉚ depuis TD-981 fermée) : comportement d'avant — l'Accueil relu — compté et journalisé, jamais un
        /// écran deviné. Les `ids` ne sont lus par aucun écran mené (TD-982).</summary>
        public void SuivreLaNavigation(string ecranServi, string[] ids) { if (this != null) StartCoroutine(SuivreLaNavigationCo(ecranServi)); }

        /// <summary>Crochet de test : combien de navigations servies sont tombées dans la branche INCONNUE.</summary>
        public int NavigationsInconnues { get; private set; }

        private IEnumerator SuivreLaNavigationCo(string ecranServi)
        {
            yield return null;   // la coroutine du locataire qui annonce finit avant le démontage (patron de `RelireLAccueilApresUneDecisionCo`)
            if (this == null) yield break;
            if (SurimpressionOuverte) DemonterLesSurimpressions();   // ④ et ⑤ se dépilent ENSEMBLE vers la carte
            yield return null;
            if (this == null) yield break;
            switch (NavigationApresGeste.Pour(ecranServi))
            {
                case NavigationApresGeste.Cible.FileDesExceptions:
                    MonterLocataireEnSurimpression<MafiaCleanCity.Operational.Exceptions.ExceptionQueueController>();
                    break;
                case NavigationApresGeste.Cible.BoiteDesRapports:
                    MonterLocataireEnSurimpression<MafiaCleanCity.Operational.Autonomy.AutonomyInboxController>();
                    break;
                case NavigationApresGeste.Cible.ChaineDAppro:   // 106 `supply_chain_trace` (TD-981 fermée) : ㉚ découvre son propre bâtiment (TD-1015)
                    MonterLocataireEnSurimpression<MafiaCleanCity.Operational.ChaineDApproScreenController>();
                    break;
                default:
                    NavigationsInconnues++;
                    Debug.LogWarning($"[AppShell] navigate_screen « {ecranServi ?? "null"} » : aucun écran client ne le montre — l'Accueil est relu (TD-938)");
                    RelireLAccueilApresUneDecision();
                    break;
            }
        }

        /// <summary>⑤ en surimpression, ses DEUX annonces câblées en UN site (comme `MonterLAccueil` : pas de dérive entre les lambdas qui le montent).</summary>
        private DecisionDetailScreenController MonterLeDetail()
        {
            DecisionDetailScreenController detail = MonterLocataireEnSurimpression<DecisionDetailScreenController>();
            detail.OnDecisionTranchee += RelireLAccueilApresUneDecision;
            detail.OnNavigate += SuivreLaNavigation;
            return detail;
        }

        /// <summary>Geste (2) : dépile UN niveau. Rend ce qui a été dépilé — `lecon`, `surimpression`, `achat`, `fiche`, `district`,
        /// `entree` (du menu Plus), `onglet`, `quartier` — ou `racine` quand il n'y a rien à quitter (et rien n'est fait).
        /// ⛔ AUCUNE condition d'état ici : `ProchainRetour` décide seule, sinon le retour visible et le retour fait divergent.</summary>
        public string Depiler()
        {
            EnsureInitialized();
            string r = ProchainRetour();
            switch (r)
            {
                case "lecon":
                    TutorialScreenController lecon = tutorielAuto.GetComponent<TutorialScreenController>();
                    tutorielAuto = null;   // `Destroy` est différé : un second appui dans la même image ne doit pas la revoir
                    lecon.ALaFermeture?.Invoke();
                    break;
                case "surimpression": DemonterLesSurimpressions(); break;
                case "achat": DistrictMonte().FermerAchat(); break;
                case "fiche": DistrictMonte().FermerFiche(); break;
                case "district": ExitToCityMap(); break;
                case "entree": ActivateTab(Tab.More); break;   // le menu lui-même ne monte aucun locataire
                case "onglet": ExitToCityMap(); break;
                case "quartier": CarteMontee().HideDetail(); break;
            }
            return r;
        }

        /// <summary>Le nom du niveau que `Depiler` va dépiler, SANS effet (appelée à chaque image par `SynchroniserLeRetour`).</summary>
        public string ProchainRetour()
        {
            // Barre d'onglets éteinte (coffre fermé, écran d'échec) : ni le système, ni le clavier, ni le chevron ne quittent cet écran.
            if (CoffreFermeAffiche || verrousDEchec) return "racine";
            // La leçon ouverte d'office, tant que rien n'a été monté au-dessus d'elle : elle se ferme seule, l'Accueil reste.
            // `SurimpressionOuverte` : après un changement d'onglet, `Destroy` est différé et l'hôte vit encore une image.
            if (SurimpressionOuverte && tutorielAuto != null && SurimpressionsMontees == rangDuTutorielAuto) return "lecon";
            if (SurimpressionOuverte) return "surimpression";
            DistrictInteriorScreenController district = DistrictMonte();
            if (district != null && district.AchatOuvert) return "achat";
            if (district != null && district.FicheOuverte) return "fiche";
            if (district != null || CityTabDistrictId >= 0) return "district";
            if (CurrentTab == Tab.More && MountedTenantType != null) return "entree";
            // Sentinelle `(Tab)(-1)` : rien n'est encore activé (acquisition en cours) — le retour n'y monte rien, sinon il
            // court-circuiterait la garde d'acquisition (l'Accueil ne se poserait plus).
            if (CurrentTab != Tab.Empire && CurrentTab != (Tab)(-1)) return "onglet";
            CityMapController carte = CarteMontee();
            if (carte != null && carte.QuartierOuvert) return "quartier";
            return "racine";
        }

        private DistrictInteriorScreenController DistrictMonte() =>
            MountedTenantType == typeof(DistrictInteriorScreenController) && MountedTenantGameObject != null
                ? MountedTenantGameObject.GetComponent<DistrictInteriorScreenController>() : null;

        private CityMapController CarteMontee() =>
            MountedTenantType == typeof(CityMapController) && MountedTenantGameObject != null
                ? MountedTenantGameObject.GetComponent<CityMapController>() : null;

        private void DemonterLesSurimpressions()
        {
            if (remonterLaRacine != null) remonterLaRacine(); else ExitToCityMap();
        }

        /// <summary>Le retour dessiné dans la coque n'est montré que s'il ferait quelque chose. Publique pour les gardes.</summary>
        public void SynchroniserLeRetour()
        {
            if (TopBar != null) TopBar.MontrerRetour(ProchainRetour() != "racine");
        }

        /// <summary>Le pied de la carte (bascule « Chaleur ») n'est montré que sur la carte NUE : une surimpression (l'Accueil, un détail) le recouvre sans le
        /// remplacer — actif, ni visible ni atteignable (revue ⊥ du lot, 11/11 : le masquer à l'ouverture de l'onglet le retirait aussi de la carte nue).</summary>
        private void SynchroniserLePiedDeLaCarte()
        {
            if (MountedTenantType != typeof(CityMapController) || MountedTenantGameObject == null) return;
            CityMapController carte = MountedTenantGameObject.GetComponent<CityMapController>();
            if (carte != null) carte.MontrerLePied(!SurimpressionOuverte);
        }

        private void Update()
        {
            SynchroniserLePiedDeLaCarte();
            SynchroniserLEcranDEchec();   // avant le retour : ses verrous décident du chevron et d'Escape
            SynchroniserLeRetour();
            // TD-956, le filet : la piste de `shell.entree` a disparu par un autre chemin (détachée, libérée hors champ) sans `quandFini` ⇒ ContentSlot ne reste JAMAIS sourd.
            if (appuisBloques && !RegieMouvement.EstVivant(entreeOnglet)) RendreLesAppuisAuContenu();
            // Le retour du système Android arrive en `Escape` (Input System) ; `Escape` au clavier dans l'éditeur.
            var clavier = UnityEngine.InputSystem.Keyboard.current;
            if (clavier != null && clavier.escapeKey.wasPressedThisFrame) Depiler();
        }

        /// <summary>nav-hud-design-v1.md §6.1 — reçoit un jeton d'un locataire (DashboardController
        /// ou CityMapController) et ouvre la session côté shell si ce n'est pas déjà fait POUR CE
        /// JETON (idempotent — §6.1 : "un second appel avec le même jeton ne rejoue pas
        /// session/open").</summary>
        /// <summary>§6.2 — reçoit citywide_bucket d'un tenant qui vient de le récupérer lui-même
        /// (Dashboard, REUSE de son propre appel :225) et le pousse vers le TopBar. Sous B1 le shell
        /// sonde aussi lui-même (voir `AcquireSessionThenActivateHome`) — Dashboard qui publie
        /// ENSUITE la même donnée écrase sans dommage (même compte, même valeur).</summary>
        public void PublishCitywideHeat(string citywideBucket)
        {
            CitywideHeatBucket = citywideBucket;
            if (TopBar != null) TopBar.SetCitywideHeatBucket(citywideBucket);
        }

        /// <summary>①-3 — ce que le bandeau éphémère dit maintenant (`AnnonceDuBandeau.Choisir` : descente > la ville chauffe >
        /// la 1ʳᵉ carte de `session/open.queue` > un rapport). Rien de neuf ⇒ rien ne s'affiche (une annonce ne se répète pas
        /// dans la session). Le toucher d'une carte ouvre la file (« trancher ») ; les autres s'effacent au toucher.
        /// Le rapport reçoit `null` : aucune source servie ne dit « non lu » ni le nom du lieutenant (`AutonomyReportDto`).
        /// Rend vrai si un bandeau s'est affiché.</summary>
        public bool AnnoncerAuBandeau(bool descente, string ouDescente)
        {
            if (verrousDEchec) return false;   // avant toute signature : l'annonce refusée pourra se redire
            if (TopBar == null || TopBar.Bandeau == null) return false;
            MafiaCleanCity.Operational.Exceptions.ExceptionCardDto premiere =
                LastSessionOpen != null && LastSessionOpen.queue != null && LastSessionOpen.queue.Length > 0
                    ? LastSessionOpen.queue[0] : null;
            // ④ (26/09, planche c4889d71) : « Lt. Wend attend vos ordres » s'affichait DEUX fois — au bandeau et sur la ligne de file.
            // La maquette (cadres 1 et 4) ne l'a qu'au-dessus du dock : quand la ligne de l'Accueil porte la carte, le bandeau ne
            // l'annonce pas (ni ne la marque dite — hors de l'Accueil, elle s'annoncera). Descente, ville et rapport parlent toujours.
            if (premiere != null && LaLigneDeFileEstALEcran()) premiere = null;
            // La première annonce PAS ENCORE DITE, jamais moins prioritaire que celle à l'écran (`Suivante`) : une carte
            // déjà annoncée ne masque plus le rapport qui vient derrière elle.
            AnnonceDuBandeau a = AnnonceDuBandeau.Suivante(
                AnnonceDuBandeau.ParPriorite(descente, ouDescente, CitywideHeatBucket, premiere, nomDuRapport, idDuRapport),
                TopBar.Bandeau.DejaAnnoncee, TopBar.Bandeau.Visible ? TopBar.Bandeau.Courante : null);
            System.Action geste = null;
            if (a != null && a.Quoi == AnnonceDuBandeau.Etat.Carte) geste = OuvrirLaFileDepuisLeBandeau;
            else if (a != null && a.Quoi == AnnonceDuBandeau.Etat.Rapport) geste = OuvrirLesRapportsDepuisLeBandeau;
            return TopBar.Bandeau.Annoncer(a, geste);
        }

        /// <summary>La ligne de file de l'Accueil est montée et porte au moins une carte (elle dit déjà « {nom} attend vos ordres »).</summary>
        public bool LaLigneDeFileEstALEcran() =>
            ContentSlot != null && ContentSlot.GetComponentsInChildren<ExceptionQueuePanelController>(false)
                .Any(p => p.LigneDeLAccueil && p.RenderedCardCount > 0);

        public const string NomPastilleFamille = "PastilleFamille";
        private int rapportsOuverts;

        /// <summary>F7 — la pastille de FAMILLE, réglée sur la valeur SERVIE : allumée si au moins un rapport ouvert est servi, éteinte
        /// sinon (null, vide, entrées nulles). Public : la garde la pilote hors réseau.</summary>
        public void PoserPastilleFamille(MafiaCleanCity.Operational.Autonomy.AutonomyReportDto[] rapports)
        {
            rapportsOuverts = rapports == null ? 0 : rapports.Count(r => r != null);
            Transform disc = TabBarRoot != null ? TabBarRoot.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == NomPastilleFamille) : null;
            if (disc != null) disc.gameObject.SetActive(rapportsOuverts > 0);
        }

        /// <summary>La pastille de FAMILLE est-elle allumée (garde) ?</summary>
        public bool PastilleFamilleAllumee =>
            TabBarRoot != null && TabBarRoot.GetComponentsInChildren<Transform>(true).Any(t => t.name == NomPastilleFamille && t.gameObject.activeSelf);

        // ①-3 (lot F) — le 1ᵉʳ rapport ouvert de la session : son lieutenant (garde de VALEUR, `NomDuPremierRapport`) et son id.
        private string nomDuRapport, idDuRapport;

        private void OuvrirLaFileDepuisLeBandeau() =>
            MonterLocataireEnSurimpression<MafiaCleanCity.Operational.Exceptions.ExceptionQueueController>();

        // « lire » : la boîte des rapports, par le même geste de surimpression que la file.
        private void OuvrirLesRapportsDepuisLeBandeau() =>
            MonterLocataireEnSurimpression<MafiaCleanCity.Operational.Autonomy.AutonomyInboxController>();

        /// <summary>①-3 (r9 M11) — le titre de ① occupe le créneau du bandeau : il se tait tant que le bandeau parle.</summary>
        private void CederLeTitreDuDistrict(bool bandeauVisible)
        {
            if (MountedTenantGameObject == null) return;
            var district = MountedTenantGameObject.GetComponent<DistrictInteriorScreenController>();
            if (district != null) district.CederLaPlaceAuBandeau(bandeauVisible);
        }

        /// <summary>Ce qu'une ouverture de session publie : le corps, le jeton de structure, le bandeau. Au lancement ET au retour
        /// au premier plan (B4) — un seul site, deux appelants.</summary>
        private IEnumerator PublierOuverture(string t, SessionOpenDto dto)
        {
            RetenirOuverture(dto);
            yield return TopBar.Load(t, dto.backlog_badge, dto.opened_game_day);
        }

        /// <summary>Ce qu'une réponse de `session/open` laisse dans le client : le corps, la phase, le jeton de structure. Le SEUL écrivain de `LastSessionOpen`
        /// — une relecture (Accueil rouvert) qui remplacerait le corps sans publier le jeton le laisserait mentir.</summary>
        private void RetenirOuverture(SessionOpenDto dto)
        {
            LastSessionOpen = dto;
            PhaseDeSession.Publier(dto != null ? dto.day_phase : null);   // classe « moment en dur » (26/09) : la phase publiée aux locataires
            // ⛔ LE JETON DE STRUCTURE D'UNE OUVERTURE SE PUBLIE ICI (les écrans publient aussi le refus du plafond qu'ils reçoivent). Trois écrans du
            // canon (㉜ le tableau de service, ㉝ raser un site, et toute graduation) partagent
            // le plafond « une décision de structure par journée » : ils doivent en donner la
            // MÊME lecture, sinon le joueur croit avoir trois budgets et découvre la contrainte
            // par un 409. Ils ne peuvent pas lire `LastSessionOpen` — `StructuralBudgetDto` vit
            // dans CETTE assembly, et `Shell` référence déjà `Operational` : la lecture inverse
            // serait un cycle qu'asmdef refuse (mesuré, CS0246). `JetonDeStructure` vit donc
            // dans `ShellContracts`, la seule assembly que le shell et ses locataires voient
            // tous les deux — même patron et même raison que `ShellChrome.PublierInsets`.
            // ⚠️ Publié seulement quand le corps le porte : sans lui, `Connu` reste faux et les
            // écrans se rendent comme avant que ce champ existe, plutôt que de supposer un zéro.
            if (dto != null && dto.structural_budget != null)
                JetonDeStructure.Publier(dto.structural_budget.used, dto.structural_budget.cap_reached);
        }

        /// <summary>B5 — « La partie n'a pas pu commencer » à la place de l'Accueil : l'échec est mémorisé, l'écran suit.</summary>
        private void MonterEchecDeDemarrage(IssueDuCompte issue)
        {
            lancementEchoue = true;
            echecDuLancement = issue;
            SynchroniserLEcranDEchec();
        }

        // ── L'écran d'échec est une FONCTION DE L'ÉTAT : un seul poseur, un seul retireur ─────────────────────────────────────

        // Sans jeton : le lancement a échoué. Avec : la session est arrêtée, ou l'accès est mort pendant qu'on le reprend ; une fois
        // affiché, l'écran tient jusqu'au succès.
        private bool EcranDEchecVoulu()
        {
            if (CoffreFermeAffiche) return false;
            if (string.IsNullOrEmpty(Token)) return lancementEchoue;
            return repriseDeSession != null
                && (repriseDeSession.Arretee || (repriseDeSession.EnCours && (verrousDEchec || repriseDeSession.EnS2Echue)));
        }

        /// <summary>Pose, garde au premier rang ou retire l'écran d'échec selon l'état ; jouée à chaque image. Coffre fermé : rien.
        /// Une sanction (403) montre la phrase servie, sans « Réessayer ».</summary>
        public void SynchroniserLEcranDEchec()
        {
            if (CoffreFermeAffiche || ContentSlot == null) return;
            if (!EcranDEchecVoulu()) { RetirerLEcranDEchec(); return; }
            bool auLancement = string.IsNullOrEmpty(Token);
            bool sanction = auLancement
                ? echecDuLancement != null && echecDuLancement.Quoi == IssueDuCompte.Etat.Sanctionne
                : volDeRenouvellement.DerniereIssue == IssueDeReprise.Etat.Sanctionne;
            if (EchecDeDemarrage == null || (EchecDeDemarrage.BoutonReessayer == null) != sanction)
            {
                string phrase = !sanction ? null : auLancement ? echecDuLancement.PhraseServie : volDeRenouvellement.PhraseServie;
                PoserLEcranDEchec(phrase, sanction ? null : (System.Action)ReessayerDepuisLEcranDEchec);
            }
            else if (EchecDeDemarrage.transform.GetSiblingIndex() != ContentSlot.childCount - 1)
                EchecDeDemarrage.transform.SetAsLastSibling();   // rien ne le recouvre
            // Un canvas trié (la feuille de la Filière) passerait devant quel que soit son rang. Rien à rendre : toute sortie de
            // l'écran remonte l'écran courant ou rejoue le lancement.
            foreach (Canvas c in ContentSlot.GetComponentsInChildren<Canvas>(true))
                if (c.overrideSorting) c.overrideSorting = false;
        }

        // Les trois verrous : le retour (`ProchainRetour`), le bandeau (action de tête et annonce), la barre d'onglets.
        private void PoserLEcranDEchec(string phraseServie, System.Action reessayer)
        {
            DetacherLEcranDEchec();
            EchecDeDemarrage = EcranEchecDeDemarrage.Construire(ContentSlot, phraseServie, reessayer);
            verrousDEchec = true;
            if (TopBar != null)
            {
                TopBar.SetLeadingAction(TopBarController.LeadingAction.None, null);
                if (TopBar.Bandeau != null) TopBar.Bandeau.Effacer();
            }
            ActiverBarreDOnglets(false);
        }

        private void RetirerLEcranDEchec()
        {
            if (!verrousDEchec) return;   // ne rallume pas une barre éteinte par le coffre
            DetacherLEcranDEchec();
            verrousDEchec = false;
            ActiverBarreDOnglets(true);
        }

        private void DetacherLEcranDEchec()
        {
            if (EchecDeDemarrage != null)
            {
                EchecDeDemarrage.transform.SetParent(null, false);   // `Destroy` est différé
                Destroy(EchecDeDemarrage.gameObject);
            }
            EchecDeDemarrage = null;
        }

        // Lu AU TOUCHER : ce que « Réessayer » rejoue dépend de l'état de cet instant.
        private void ReessayerDepuisLEcranDEchec()
        {
            IssueDeReprise.Etat? issue = volDeRenouvellement?.DerniereIssue;
            if (string.IsNullOrEmpty(Token) || issue == IssueDeReprise.Etat.Refuse || issue == IssueDeReprise.Etat.SansPaire)
                RejouerLeLancement();
            else repriseDeSession?.Reessayer();
        }

        // Le compte ne se reprend pas en silence : la session est oubliée et le chemin du lancement rejoué (inscription comprise).
        // La dette « retour dû » reste : le lancement l'éteint là où il consomme l'heure.
        private void RejouerLeLancement()
        {
            if (!verrousDEchec) return;   // second toucher
            RetirerLEcranDEchec();
            OublierLaSession();
            relanceApresFermeture = true;
            premierMontageFait = false;
            StartCoroutine(AcquireSessionThenActivateHome());
        }

        // « Rien d'activé », comme avant le lancement : commun au coffre et au lancement rejoué.
        private void OublierLaSession()
        {
            lancementEchoue = false;
            echecDuLancement = null;
            Token = null;
            sessionRenouvelable.JeterTout();              // ni refresh_token ni échéance ; une réponse en vol sera jetée
            repriseDeSession?.Oublier();
            UnmountCurrentTenant();                       // l'onglet ET les surimpressions : tous sont enfants de ContentSlot
            CurrentTab = (Tab)(-1);                       // « rien d'activé » : c'est ce que le lancement rejoué attend
            remonterLaRacine = null;                      // et rien à remonter : une reprise tardive rebâtirait l'écran fermé
            surimpressionsALaRacine = SurimpressionsMontees;   // ni rien à dépiler : le retour monterait la carte sans jeton
            CityTabDistrictId = -1;
        }

        /// <summary>B4 — le transport des deux requêtes du cycle : le double de test s'il est posé, sinon HTTP.</summary>
        private ITransportDeSession Transport() =>
            TransportDeSessionPourTest ?? new TransportDeSessionHttp(new SessionClient { BaseUrl = baseUrl });

        // ── C4 — l'horloge légère (la route légère de L1, appel de FOND `X-Mafia-Background: 1`) ───────────────────────────────────
        // Toutes les 30 à 60 s AU PREMIER PLAN, jamais en arrière-plan (« pas de minuteur en arrière-plan », B4). Elle lit les deux jours
        // de la famille ; différents ⇒ `SurLectureDuJourServi` (close puis open) ; l'un des deux null ⇒ rien. En batchmode (les gates), la
        // boucle ne part PAS d'elle-même : un test qui l'exerce pose son transport.
        public ITransportDeLHorloge TransportDeLHorlogePourTest;
        /// <summary>Cadence de la boucle, en secondes RÉELLES (30 à 60 s — `HorlogeLegereBoucle.CadenceParDefautS`).</summary>
        public float CadenceDeLHorlogeS = HorlogeLegereBoucle.CadenceParDefautS;
        /// <summary>C4 — nombre de lectures de l'horloge qui ont abouti (test hook).</summary>
        public int LecturesDeLHorloge => boucleHorloge != null ? boucleHorloge.Lectures : 0;
        /// <summary>C4 — la dernière horloge lue ; null tant qu'aucune lecture n'a abouti.</summary>
        public HorlogeLegereDto DerniereHorloge => boucleHorloge != null ? boucleHorloge.Derniere : null;
        /// <summary>C4 — la dernière lecture de la route légère a reçu un 404 : la boucle espace ses réessais (10 min), elle ne s'arrête jamais.</summary>
        public bool HorlogeLegereIndisponible => boucleHorloge != null && boucleHorloge.Indisponible;
        private bool enArrierePlan;
        private HorlogeLegereBoucle boucleHorloge;
        private Coroutine coroutineHorloge;

        // Le transport réel comme celui d'un test passent par l'écoute du 401.
        private ITransportDeLHorloge TransportDeLHorloge() => new HorlogeSousSurveillance(
            TransportDeLHorlogePourTest ?? new TransportDeLHorlogeHttp(new HorlogeLegereClient { BaseUrl = baseUrl, EnArrierePlan = () => enArrierePlan }),
            sessionRenouvelable, () => Token, StockageDeLAppareil, () => Reprise().Refuser401(), () => Reprise().LectureReussie());

        private HorlogeLegereBoucle BoucleDeLHorloge() =>
            boucleHorloge ?? (boucleHorloge = new HorlogeLegereBoucle(TransportDeLHorloge(), () => Token, () => enArrierePlan,
                SurLectureDuJourServi, s => new WaitForSecondsRealtime(s), () => CadenceDeLHorlogeS));

        /// <summary>C4 — UNE lecture de l'horloge légère, puis la décision de session sur ses deux jours. Sans jeton, ou en arrière-plan : rien.
        /// Public : le test hors réseau la joue sans attendre la cadence.</summary>
        public IEnumerator UneLectureDeLHorloge() => BoucleDeLHorloge().UneLecture();

        private void DemarrerLaBoucleDeLHorloge()
        {
            if (coroutineHorloge != null) return;
            if (Application.isBatchMode && TransportDeLHorlogePourTest == null) return;
            coroutineHorloge = StartCoroutine(BoucleDeLHorloge().Executer());
        }

        // ── C3-1 — la minuterie de renouvellement : au premier plan seulement ; en batchmode, elle ne part qu'avec un transport de test ───

        private IAuthDuCompte AuthDeLAppareil() => AuthDuComptePourTest ?? new AuthDuCompteHttp { BaseUrl = baseUrl };
        private IStockageDeCompte StockageDeLAppareil() => StockageDuComptePourTest ?? new StockagePlayerPrefs();

        private VolDeRenouvellement Vol() =>
            volDeRenouvellement ?? (volDeRenouvellement = new VolDeRenouvellement(sessionRenouvelable,
                () => TransportDeRenouvellementPourTest ?? new AuthDuCompteHttp { BaseUrl = baseUrl },
                AuthDeLAppareil, StockageDeLAppareil, () => Horloge(), () => this != null, jeton => Token = jeton));

        private RepriseDeSession Reprise() =>
            repriseDeSession ?? (repriseDeSession = new RepriseDeSession(sessionRenouvelable, Vol(), c => StartCoroutine(c),
                () => enArrierePlan, () => Horloge(), s => AttenteDeRepriseS(s), AuSuccesDeLaReprise));

        private void AuSuccesDeLaReprise(bool aRemonter)
        {
            RetirerLEcranDEchec();   // en premier : la séquence et la remontée ne se jouent pas sous lui
            if (retourDu)
            {
                remonteeDue |= aRemonter;
                StartCoroutine(SolderLeRetour());
            }
            else if (aRemonter) RemonterApresLaReprise();
        }

        private void RemonterApresLaReprise()
        {
            if (verrousDEchec || EcranDEchecVoulu()) return;   // on ne compte que ce qui remonte
            RemonteesDeReprise++;
            RemonterLEcranCourant();
        }

        /// <summary>L'essai de reprise en attente part tout de suite (S2) ; sinon rien.</summary>
        public void RelancerLaReprise() => repriseDeSession?.Relancer();

        /// <summary>C3-1 — UN contrôle : seuil atteint ⇒ la reprise ; sinon rien. Public : les tests le jouent sans attendre la cadence.</summary>
        public IEnumerator UnControleDeRenouvellement()
        {
            System.DateTime? seuil = sessionRenouvelable.Seuil;
            if (enArrierePlan || string.IsNullOrEmpty(Token) || !seuil.HasValue || Horloge() < seuil.Value) yield break;
            // La reprise part sur le shell ; on n'attend que son premier vol. Pendant S2, ses paliers sont seuls à essayer.
            RepriseDeSession.Episode episode = Reprise().Declencher(false);
            while (episode != null && !episode.PremierVolFini) yield return null;
        }

        private void DemarrerLaBoucleDeRenouvellement()
        {
            if (coroutineRenouvellement != null) return;
            if (Application.isBatchMode && TransportDeRenouvellementPourTest == null) return;
            coroutineRenouvellement = StartCoroutine(BoucleDeRenouvellement());
            BouclesDeRenouvellement++;
        }

        private IEnumerator BoucleDeRenouvellement()
        {
            while (true)
            {
                yield return new WaitForSecondsRealtime(CadenceDuRenouvellementS);
                yield return UnControleDeRenouvellement();
            }
        }

        // ── B4 — arrière-plan et retour ───────────────────────────────────────────────────────────────────────────────
        // En arrière-plan on NE FERME PAS (un close pose `ended_at`, et `open` ne réutilise jamais une session fermée) : on note
        // l'heure, persistée. Au retour : `CycleDeSession`, APRÈS la reprise de session s'il en faut une. Android signale aussi la
        // perte de FOCUS (et les deux arrivent au retour) : le second signal retrouve la même dette. Pas de minuteur en arrière-plan.
        private void OnApplicationPause(bool enPause)
        {
            enArrierePlan = enPause;
            if (enPause) NoterSortie();
            else
            {
                MouvementReduit.Appliquer();   // design §5 : l'échelle de durée d'animation d'Android est relue à chaque retour au premier plan
                StartCoroutine(AuRetourAuPremierPlan());
            }
        }

        private void OnApplicationFocus(bool focus)
        {
            if (Application.platform != RuntimePlatform.Android) return;   // l'éditeur perd le focus à chaque clic ailleurs
            enArrierePlan = !focus;
            if (!focus) NoterSortie();
            else StartCoroutine(AuRetourAuPremierPlan());
        }

        private void NoterSortie()
        {
            if (string.IsNullOrEmpty(Token)) return;   // pas de session : rien à reprendre
            if (retourDu && HorodatageDeSortie.Lire().HasValue) return;   // l'absence qu'on doit encore n'est pas écrasée
            HorodatageDeSortie.Ecrire(Horloge());
        }

        /// <summary>B4 — au retour au premier plan : le retour est dû, avant toute garde, et S2 essaie tout de suite. Public et
        /// attendable : accès vivant ⇒ la main est rendue séquence finie. Le test hors réseau le joue sans mettre l'app en pause.</summary>
        public IEnumerator AuRetourAuPremierPlan()
        {
            if (string.IsNullOrEmpty(Token)) yield break;
            retourDu = true;
            RelancerLaReprise();
            yield return SolderLeRetour();
        }

        /// <summary>LE solde d'un retour dû, et le seul : la séquence (le jour servi décide, relu par `open`, sinon le repli
        /// d'absence), au premier plan et une fois la session reprise. Hors lancement, l'heure de sortie n'est consommée qu'ici.</summary>
        private IEnumerator SolderLeRetour()
        {
            if (enArrierePlan) yield break;   // jouée en fond, elle mangerait l'heure d'une absence qui commence : le retour rappellera
            if (!retourDu || retourEnCours || string.IsNullOrEmpty(Token)) yield break;
            if (repriseDeSession != null && repriseDeSession.EnCours) yield break;            // son succès rappellera
            if (repriseDeSession != null && repriseDeSession.Arretee) yield break;            // la dette reste
            System.DateTime? seuil = sessionRenouvelable.Seuil;
            if (seuil.HasValue && Horloge() >= seuil.Value)
            {
                Reprise().Declencher(false);
                yield break;   // rien à relire ici : des transports synchrones ont pu solder DANS `Declencher`
            }
            retourEnCours = true;
            int epoque = sessionRenouvelable.Epoque;
            string t = Token;
            System.DateTime? sortie = HorodatageDeSortie.Lire();
            HorodatageDeSortie.Effacer();
            bool jourServi = CycleDeSession.JoursServis(LastSessionOpen);   // « servi null » compte comme servi : il dit « rien », pas « repli »
            SessionOpenDto neuve = null; string err = null;
            yield return CycleDeSession.AuRetour(t, Transport(), jourServi, sortie, Horloge(), x => neuve = x, e => err = e,
                DerniereHorloge != null ? DerniereHorloge.SeuilDeRepliMinutes : null);   // m4 : la durée servie remplace les 48 min si l'horloge a été lue
            if (this == null) yield break;
            retourEnCours = false;
            if (sessionRenouvelable.Epoque != epoque)
            {
                yield return SolderLeRetour();   // coffre fermé : la réponse est jetée ; un retour de la session rouverte reste à solder
                yield break;
            }
            bool aRemonter = remonteeDue;   // lu APRÈS la séquence : une reprise a pu aboutir pendant elle
            // Une heure écrite PENDANT la séquence : le joueur est ressorti, ce retour-là reste dû. Sinon c'était un second signal.
            bool autre = HorodatageDeSortie.Lire().HasValue;
            remonteeDue = false; retourDu = autre;   // avant toute remontée : si elle lève, rien ne reste pris
            yield return ApresNouvelleSession(t, neuve, err);
            if (neuve == null && aRemonter) RemonterApresLaReprise();
            if (autre) yield return SolderLeRetour();
        }

        /// <summary>B4 — à chaque lecture de l'horloge légère au premier plan (30 à 60 s) : ses deux jours servis. Différents ⇒ close
        /// puis open, bandeau et écran courant. L'horloge légère (C4, `UneLectureDeLHorloge`) l'appelle avec ses deux jours servis.
        /// Un retour dû passe devant : sa séquence relit le jour.</summary>
        public IEnumerator SurLectureDuJourServi(int? jourServi, int? jourDOuverture)
        {
            if (verrousDEchec || retourDu || retourEnCours || string.IsNullOrEmpty(Token)) yield break;
            retourEnCours = true;
            int epoque = sessionRenouvelable.Epoque;
            SessionOpenDto neuve = null; string err = null;
            string t = Token;
            yield return CycleDeSession.SurLecture(t, Transport(), jourServi, jourDOuverture, x => neuve = x, e => err = e);
            if (this == null) yield break;
            retourEnCours = false;
            if (sessionRenouvelable.Epoque == epoque) yield return ApresNouvelleSession(t, neuve, err);
            yield return SolderLeRetour();   // un retour arrivé pendant la séquence
        }

        private IEnumerator ApresNouvelleSession(string t, SessionOpenDto neuve, string err)
        {
            if (this == null) yield break;
            if (neuve == null) { if (err != null) Debug.LogError($"[AppShell] session (B4) : {err}"); yield break; }
            SessionsRouvertesAuRetour++;
            boucleHorloge?.Rearmer();   // une nouvelle session : la route légère est relue à la cadence normale, sans attendre les 10 min d'un 404
            int epoque = sessionRenouvelable.Epoque;
            yield return PublierOuverture(t, neuve);
            if (this == null || sessionRenouvelable.Epoque != epoque) yield break;   // coffre fermé : aucun écran dessous
            remonteeDue = false;   // cette remontée-ci vaut celle qu'un retour attendait : jamais deux
            RemonterLEcranCourant();
        }

        /// <summary>L'écran courant, REMONTÉ par le geste qui l'avait monté (`remonterLaRacine`, posé par `PoserLaRacine`) : le district
        /// où l'on était, la racine de l'onglet, OU l'entrée du menu Plus ouverte — « la racine de l'onglet » ramenait une entrée de
        /// Plus au MENU (fusion du 26/09, reco CLIENT-1 validée par l'orchestrateur). Les surimpressions partent avec, comme avant.
        /// Public pour la garde `RetourSerie6.F1` (le retour au premier plan passe par le réseau).</summary>
        public void RemonterLEcranCourant()
        {
            if (verrousDEchec || EcranDEchecVoulu()) return;   // il serait rebâti sous l'écran d'échec, et le détruirait
            if (remonterLaRacine != null) remonterLaRacine();
            else if (CityTabDistrictId >= 0) EnterDistrict(CityTabDistrictId);
            else if (CurrentTab != (Tab)(-1)) ActivateTab(CurrentTab);
        }

        /// <summary>B1 (hud-session-arbitrages-design.md §1.2) — LE shell signe UNE fois (son
        /// identité, `demoIdentifier`/`demoPassword`, remplaçable via `SetIdentity` avant `Start()`),
        /// ouvre SA session (`SessionClient.OpenSession` → `TopBar.Load`), sonde citywide_bucket avec
        /// SON jeton, PUIS active Empire (items 0.2/0.3 — l'ancien Home, fusionné avec City) — dans
        /// cet ordre, pour que le premier montage trouve déjà `Token` renseigné (`MountTenant<T>`
        /// l'injecte dans la MÊME fenêtre que `SetMountParent`). Échec à N'IMPORTE quelle étape ⇒
        /// Empire est monté quand même : repli inchangé (`IShellTenant.cs` — un locataire sans
        /// jeton signe lui-même, comme avant ce chunk). AMENDÉ (revue ⊥ B2) : `allowEnvironmentOverride:
        /// !identityExplicitlySet` — quand `SetIdentity` a été appelé, la variable d'environnement de
        /// l'identité "operational" est IGNORÉE, l'appel explicite gagne toujours (rang 1 > rang 2 de
        /// la précédence documentée dans `DemoIdentityResolver.cs`).</summary>
        private IEnumerator AcquireSessionThenActivateHome()
        {
            string t = null, authErr = null;
            // B5 — dans un BUILD JOUEUR (et sans identité posée), le compte de l'APPAREIL ; jamais le compte de démo. Un échec monte
            // « La partie n'a pas pu commencer » À LA PLACE de l'Accueil — jamais un Accueil vide, jamais un repli sur la démo.
            bool regimeAppareil = RegimeDIdentite.Choisir(Application.isEditor && !RegimeAppareilPourTest, identityExplicitlySet) == RegimeDIdentite.Regime.Appareil;
            IssueDuCompte issue = null;
            System.DateTime envoiDuCompte = default;
            if (regimeAppareil)
            {
                envoiDuCompte = Horloge();   // AVANT l'envoi : l'échéance tombe un peu tôt, jamais trop tard
                int epoque = sessionRenouvelable.Epoque;
                yield return CompteDeLAppareil.Acquerir(AuthDeLAppareil(), StockageDeLAppareil(),
                    CompteDeLAppareil.GraineNeuve, CompteDeLAppareil.SecretNeuf, () => System.Guid.NewGuid().ToString(), x => issue = x);
                if (this == null || sessionRenouvelable.Epoque != epoque) yield break;   // détruit, ou coffre fermé pendant l'acquisition
                DerniereIssueDuCompte = issue;
                if (issue == null || issue.Quoi != IssueDuCompte.Etat.Connecte)
                {
                    MonterEchecDeDemarrage(issue);
                    yield break;
                }
                t = issue.Jeton;
            }
            else
            {
                // Le régime existant (éditeur, tests, capture). Boot.unity ne sérialise plus la paire (B5 point 7) : un champ vide
                // retombe sur `IdentiteDeDemo`, qui n'existe qu'en éditeur.
                var auth = new AuthClient { BaseUrl = baseUrl };
                yield return DemoIdentityResolver.ResolveAndSignIn(auth,
                    DemoIdentityResolver.OperationalIdentifierEnvVar, DemoIdentityResolver.OperationalPasswordEnvVar,
                    string.IsNullOrEmpty(demoIdentifier) ? MafiaCleanCity.IdentiteDeDemo.Operationnelle : demoIdentifier,
                    string.IsNullOrEmpty(demoPassword) ? MafiaCleanCity.IdentiteDeDemo.MotDePasseOperationnel : demoPassword,
                    x => t = x, e => authErr = e,
                    allowEnvironmentOverride: !identityExplicitlySet);
                if (this == null) yield break; // shell torn down mid-fetch
            }

            if (string.IsNullOrEmpty(t))
            {
                Debug.LogError($"[AppShell] sign-in failed: {authErr}");
                // IMPORTANT-1 (verdict ⊥ HUD v3.1) — fermé en PRODUCTION, pas seulement côté tests :
                // la TabBar est cliquable dès EnsureInitialized (Start()), donc un joueur peut avoir
                // DÉJÀ touché un autre onglet pendant les 2-4 allers-retours réseau de cette
                // acquisition. Un `ActivateTab(Tab.Empire)` inconditionnel ici le RAMÈNERAIT de force,
                // détruisant le locataire qu'il vient d'ouvrir — motif 6/6 pour la 2e fois dans ce
                // chunk (round 1 : course à 2 comptes fermée par isolation ; round 2 : montage tardif
                // fermé par attente ; les deux fois le mécanisme restait vivant EN PRODUCTION, fermé
                // seulement côté test). Le remède est le sentinel `(Tab)(-1)` (`CurrentTab`, "a named
                // state, not a magic default") : ne forcer Empire que si RIEN n'a encore été activé —
                // CETTE GARDE NE DOIT PAS SE PERDRE en changeant l'onglet par défaut (items 0.2/0.3) :
                // payée deux fois, elle reste posée sur les DEUX branches, ici et ci-dessous.
                //
                // ROUND 3 (revue ⊥, BLOQUANT 2, Tools/charpente-item0-2-3-implementation-notes.md
                // § BLOQUANT 2) — décision B ratifiée (« l'Accueil devient l'ouverture de session,
                // posée en surimpression au-dessus de l'Empire », front.md §4) branchée MINIMALEMENT :
                // `DashboardController` était débranché de TOUT onglet par ce lot (§3.2 du design),
                // ce qui a rendu injoignables ses 4 seuls appelants de production
                // (`BuildingCardController`/`ExceptionQueueController`/`AutonomyInboxController` via
                // `OpenNav`, et `ExceptionDetailController` via `ExceptionQueueController.OpenDetail`)
                // — forme C du socle (les écrivains existent, l'APPELANT manque). Le mécanisme est
                // celui DÉJÀ livré par l'item 0.4 (`MonterLocataireEnSurimpression<T>`, ci-dessous) —
                // rien de plus. Gardé par LE MÊME sentinel que `ActivateTab(Tab.Empire)` (capturé
                // AVANT l'activation, puisqu'après ActivateTab CurrentTab n'est plus le sentinel) :
                // un joueur qui a DÉJÀ navigué pendant l'acquisition ne doit pas se voir recouvrir
                // d'un écran d'accueil qu'il n'a pas demandé — même raison motif 6/6 qu'au-dessus.
                // CORRIGÉ (item 0.5 §2, C2) — l'énoncé précédent ici disait que les 4 panneaux
                // orphelins de l'écran ④ restaient ENTIÈREMENT hors périmètre : FAUX depuis ce
                // chunk. `MonterPanneauxAccueil` (plus bas) les instancie désormais SANS donnée de
                // session (le sign-in lui-même a échoué ⇒ aucun `SessionOpenDto` n'a jamais été
                // obtenu) : chacun rend son état vide NOMMÉ (§2, point (c)) — jamais "atteint et
                // blanc". BuildingCard/ExceptionQueue(plein écran)/Autonomy/ExceptionDetail restent
                // hors périmètre (ce ne sont pas des panneaux de l'Accueil).
                // ⑲ (23/09) : après « Rouvrir le coffre », le lancement est REJOUÉ — `MontagesEffectues` n'est plus nul, mais personne n'a
                // navigué depuis la fermeture (le coffre démonte tout et remet l'onglet au sentinel) : la relance vaut « pas encore activé ».
                bool pasEncoreActiveEchec = CurrentTab == (Tab)(-1) && (MontagesEffectues == 0 || relanceApresFermeture);
                relanceApresFermeture = false;
                if (pasEncoreActiveEchec)
                {
                    ActivateTab(Tab.Empire); // repli : le locataire signera lui-même
                    MonterLAccueil();
                    int generationEchec = MontagesEffectues; // capturée APRÈS la nôtre — garde plus bas
                    // ROUND 7 (revue ⊥, BLOQUANT 2 — je change de décision, la mesure me le fait
                    // faire) — la seconde moitié du ruling (« puis on tombe sur la ville ») livrée
                    // avec le mécanisme DÉJÀ câblé pour le district (`EnterDistrict`, plus haut) :
                    // AUCUN mécanisme neuf. `ActivateTab` (ci-dessus) a DÉJÀ remis l'action de tête à
                    // `None` (son propre corps, § reset défensif) — cette ligne DOIT donc venir
                    // APRÈS `ActivateTab`, jamais avant, sur les DEUX branches (même ordre ici et
                    // ci-dessous). `ExitToCityMap` désigne EXACTEMENT la destination de cette action
                    // de tête — round 9 (revue ⊥, MAJEUR 2) : ce commentaire attribuait ici un
                    // libellé à deux mots au bandeau ; PARAPHRASÉ, jamais cité. Voir
                    // `TopBarController.LabelFor` (round 8) : la flèche rendue N'A PAS de texte de
                    // destination — la découvrabilité tient au fait que c'est le seul contrôle du
                    // coin gauche, pas à un mot affiché.
                    // ARBITRAGES-user-2026-09-07 §C.14 (appliqué le 24/09) : plus de flèche dans le bandeau — on revient par l'onglet actif ou par Depiler().
                    // ITEM 0.5 §2 (C2) — CORRIGÉ (mesuré, pas supposé — garde de RAYCAST du
                    // C2_AccueilMonteLes4Panneaux..., rouge à sa première version) : `DashboardController.
                    // BuildLayout()` est différé d'une frame (`Start()`, IShellTenant) et parente SON
                    // PROPRE fond plein écran opaque (`DashboardBackdrop`) DIRECTEMENT sous `ContentSlot`
                    // (comme tout tenant hors confinement de son propre host). Monter les 4 panneaux
                    // AVANT cette frame les rend PLUS TÔT dans l'ordre de fratrie de `ContentSlot` —
                    // `DashboardBackdrop`, créé APRÈS eux, les recouvre TOUS au raycast ET au rendu, un
                    // défaut invisible à toute assertion qui ne lit que l'état C# (RenderedTexts, etc.),
                    // exactement le trou que §5 (la note Raycast) nomme. ⇒ Un seul frame de marge (même
                    // patron que `CharpenteOuvertureSessionOverlayPlayModeTests.cs` : "le montage EN
                    // SURIMPRESSION du Dashboard est SYNCHRONE ... un seul frame de marge suffit") suffit
                    // pour que `DashboardBackdrop`/`DashboardSheet` existent déjà quand les panneaux sont
                    // montés À LEUR TOUR — ils deviennent alors les frères CADETS, rendus PAR-DESSUS.
                    yield return null;
                    // I1 (revue ⊥ item05-C2, IMPORTANT-PRODUCTION) — des 5 reprises intérieures de
                    // cette coroutine, les 2 `yield return null;` neufs de ce chunk étaient les
                    // SEULES à n'avoir ni la garde de destruction ni une re-vérification de sentinel.
                    // (a) shell détruit pendant l'attente ⇒ `MonterPanneauxAccueil` parenterait sur un
                    // `ContentSlot` détruit — même invariant que `:330`/`:409`/`:415` ("shell torn
                    // down mid-fetch"). (b) joueur qui touche un AUTRE onglet PENDANT cette frame ⇒
                    // `ActivateTab` (ci-dessus) a déjà vidé `ContentSlot` et monté l'écran demandé ;
                    // sans re-vérification, les 4 panneaux de l'Accueil se poseraient PAR-DESSUS lui —
                    // nommément la classe "IMPORTANT-1 (verdict ⊥ HUD v3.1)" citée 24 lignes plus haut
                    // ("payée deux fois"), ici une TROISIÈME. La sentinelle `(Tab)(-1)` ne peut plus
                    // être relue telle quelle : `ActivateTab` vient de la remplacer par `Tab.Empire`.
                    // ⛔⛔ LA GÉNÉRATION, PAS SEULEMENT L'ONGLET — défaut de PRODUCTION mesuré le
                    //    2026-09-02 (vu sur une capture par la session f1, caractérisé ici sur le
                    //    code). `CurrentTab` ne change QUE dans `ActivateTab` : une SURIMPRESSION ne
                    //    le touche jamais. Or NEUF sites de production en montent une
                    //    (`DashboardController` ×5, `ExceptionQueueController`, `LaunderingController`,
                    //    `ExceptionQueuePanelController`, `HomeChromeController`). Un joueur qui en
                    //    ouvre une PENDANT la frame de marge ci-dessus laisse donc `CurrentTab ==
                    //    Empire` : la garde d'onglet PASSE, et les quatre panneaux de l'Accueil se
                    //    posent en DERNIERS FRÈRES — par-dessus l'écran qu'il vient d'ouvrir. Il
                    //    reste actif, à la bonne taille, sous le bon canvas, et INVISIBLE.
                    //    ⇒ La garde d'onglet demandait « le joueur a-t-il changé d'ONGLET ? ». La
                    //      question utile est « le monde a-t-il bougé sous moi ? ». Ce ne sont pas
                    //      les mêmes, et la première est VRAIE dans le cas exact qu'on veut exclure.
                    //    ⚠️ `UneSurimpressionAEteMontee` ne pouvait pas servir : le shell vient de le
                    //      mettre à vrai en montant l'Accueil. D'où la génération.
                    if (this == null) yield break; // shell torn down mid-fetch
                    if (CurrentTab != Tab.Empire) yield break; // parti vers un autre onglet pendant ce frame
                    if (MontagesEffectues != generationEchec) yield break; // a ouvert un écran : ne pas l'enterrer
                    MonterPanneauxAccueil(null); // aucune session obtenue — les 4 rendent leur état vide NOMMÉ
                }
                yield break;
            }

            Token = t;
            if (issue != null)
            {
                if (issue.CompteNeuf) sessionRenouvelable.JeterTout();   // un compte neuf : aucun ancien jeton ne mène à lui
                sessionRenouvelable.Poser(t, issue.Refresh, issue.SessionId, issue.ExpiresInS, envoiDuCompte);
                issue.Refresh = null;   // l'issue survit dans `DerniereIssueDuCompte` : le refresh_token n'y reste pas
                repriseDeSession?.Oublier();
            }
            // La fin du lancement appartient à SA session : coffre fermé ou lancement rejoué pendant une attente ⇒ elle s'arrête là, sans
            // consommer `relanceApresFermeture`. Lue APRÈS la pose : un compte neuf jette tout, et change l'époque.
            int epoqueDuLancement = sessionRenouvelable.Epoque;
            bool Perime() => this == null || sessionRenouvelable.Epoque != epoqueDuLancement;
            SessionOpenDto dto = null;
            string sessionErr = null;
            // B4 — au démarrage à froid : l'ouverture habituelle, puis, si le jour de la famille a changé (ou, en repli, si l'absence
            // notée atteint une journée de jeu), close PUIS open. L'heure de sortie est consommée ici, une fois.
            System.DateTime? sortie = HorodatageDeSortie.Lire();
            HorodatageDeSortie.Effacer();
            retourDu = remonteeDue = false;   // le lancement joue la séquence d'un retour qui l'attendait
            yield return CycleDeSession.AuDemarrage(t, Transport(), sortie, Horloge(), d => dto = d, e => sessionErr = e);
            if (Perime()) yield break;

            // ⛔⛔ LE DICTIONNAIRE S'AMORCE ICI, UNE FOIS, AVANT TOUT RENDU — et c'est une mesure du
            // chantier B, pas une préférence : sur SEPT écrans convertis à `Libelle`, **ZÉRO**
            // n'amorçait `I18nCatalog`. La conversion était donc INERTE, et invisible : le repli
            // rendu est le littéral, byte-identique à l'avant — la garantie qui rendait la
            // conversion sûre est exactement ce qui a caché qu'elle ne servait à rien.
            // ⇒ Le catalogue est un global de SESSION. L'amorcer par écran, c'est onze appels qui
            //   peuvent tous manquer ; l'amorcer ici, c'est un endroit qu'aucun écran ne contourne
            //   — les appels par écran deviennent des no-op (`Amorcer` ne demande rien si la langue voulue est déjà chargée).
            // ⚠️ AVANT `TopBar.Load` et avant le premier `MountTenant` : la barre haute rend du
            // texte elle aussi, et un écran monté avant l'amorçage afficherait ses replis pour
            // toute la session (un écran ne se re-rend pas au chargement ; seul le chrome le fait, par `ApresChargement`).
            // ⚠️ Sur les DEUX branches, y compris quand `session/open` échoue : le jeton existe
            // dans les deux cas, et un écran d'erreur mérite d'être lisible.
            if (!string.IsNullOrEmpty(t))
            {
                yield return LireLaLangueDuCompte(t);   // avant l'amorce : la langue du compte choisit le bundle
                if (Perime()) yield break;
                yield return MafiaCleanCity.I18n.I18nCatalog.Amorcer(
                    new MafiaCleanCity.I18n.I18nClient { BaseUrl = baseUrl }, t);
                if (Perime()) yield break;
                // La GÉNÉRATION au moment de l'amorçage — la grandeur qu'une garde peut lire pour
                // savoir si un écran a été monté AVANT. Un booléen « chargé » ne le dirait pas :
                // il est vrai aussi quand on l'amorce trop tard. Même patron que
                // `SurimpressionsMontees`, pour la même raison.
                MontagesAuChargementDuCatalogue = MontagesEffectues;
            }

            if (dto != null)
            {
                yield return PublierOuverture(t, dto);
                if (Perime()) yield break;
            }
            else
            {
                Debug.LogError($"[AppShell] session/open failed: {sessionErr}");
            }
            DemarrerLaBoucleDeLHorloge();   // C4 — l'horloge légère, au premier plan
            DemarrerLaBoucleDeRenouvellement();

            // ActivateTab(Empire) juste APRÈS TopBar.Load — mesuré (pas supposé) : un appelant qui
            // attend `TopBar.Loaded` (poll par frame) doit trouver `MountedTenantGameObject` déjà
            // renseigné dès que `Loaded` devient vrai ; la sonde heat ci-dessous est un aller-retour
            // réseau SUPPLÉMENTAIRE — la placer AVANT ce montage aurait laissé une fenêtre où
            // `TopBar.Loaded==true` mais `MountedTenantGameObject==null` (rougi une première fois,
            // corrigé ici).
            // IMPORTANT-1 (verdict ⊥ HUD v3.1) — MÊME garde que la branche d'échec ci-dessus : la
            // TabBar est cliquable dès `Start()` (`EnsureInitialized`), donc les 2-4 allers-retours
            // réseau de CETTE branche (signin + session/open + TopBar.Load) laissent, EN
            // PRODUCTION, une fenêtre réelle où un joueur peut avoir déjà touché un AUTRE onglet.
            // `ActivateTab(Tab.Empire)` inconditionnel le ramènerait de force et détruirait le
            // locataire qu'il vient d'ouvrir. `TopBar.Load` ci-dessus reste inconditionnel (le
            // TopBar est persistant, affiche l'identité du shell quel que soit l'onglet actif) —
            // seul le MONTAGE forcé d'Empire est gardé par le sentinel.
            //
            // ROUND 3 (BLOQUANT 2) — MÊME branchement que la branche d'échec ci-dessus, MÊME
            // garde : `DashboardController` monte EN SURIMPRESSION au-dessus d'Empire fraîchement
            // monté, uniquement si c'est CE montage-ci qui vient d'activer l'onglet par défaut
            // (jamais un joueur qui a déjà navigué ailleurs pendant l'acquisition). Capturé AVANT
            // `ActivateTab` : après lui, `CurrentTab` n'est plus le sentinel `(Tab)(-1)`.
            bool pasEncoreActive = CurrentTab == (Tab)(-1) && (MontagesEffectues == 0 || relanceApresFermeture);   // ⑲ : voir la branche d'échec
            relanceApresFermeture = false;
            if (pasEncoreActive)
            {
                ActivateTab(Tab.Empire);
                MonterLAccueil();
                int generation = MontagesEffectues; // capturée APRÈS la nôtre — garde plus bas
                // ROUND 7 (revue ⊥, BLOQUANT 2) — même geste, même ordre, même raison que la branche
                // d'échec ci-dessus : `ActivateTab` a déjà remis l'action de tête à `None`, cette
                // ligne vient donc APRÈS lui et après le montage de l'overlay.
                // ARBITRAGES-user-2026-09-07 §C.14 (appliqué le 24/09) : plus de flèche dans le bandeau — on revient par l'onglet actif ou par Depiler().
                // ITEM 0.5 §2 (C2) — les 4 panneaux orphelins de l'Accueil, nourris de LA MÊME
                // réponse `session/open` que ce shell vient d'obtenir (`dto`, peut être null si
                // cette étape a échoué alors que le sign-in a réussi — `MonterPanneauxAccueil` gère
                // les deux : I5, revue ⊥ v4, "la source unique des quatre est CETTE réponse").
                // CORRIGÉ (mesuré, même défaut et même correctif que la branche d'échec ci-dessus,
                // voir son commentaire) : un frame de marge AVANT de monter les panneaux, pour qu'ils
                // deviennent les frères CADETS de `DashboardBackdrop`/`DashboardSheet` (différés d'une
                // frame par le cycle de vie `IShellTenant`), jamais recouverts par eux.
                yield return null;
                // I1 (revue ⊥ item05-C2, IMPORTANT-PRODUCTION) — mêmes DEUX modes d'échec que la
                // branche d'échec ci-dessus (shell détruit / joueur déjà parti vers un autre onglet
                // pendant cette frame), mais fermés ICI d'une forme légèrement différente et DÉLIBÉRÉE
                // (déviation consignée, implementation-notes) : la branche d'échec `yield break`
                // directement parce qu'un `yield break` inconditionnel la suit de toute façon (rien
                // à préserver après). ICI, la sonde heat citywide (juste en dessous, §6.2) est
                // délibérément INCONDITIONNELLE — elle ne doit PAS être sautée par un simple aléa de
                // navigation vers un autre onglet. `this == null` reste un `yield break` immédiat
                // (objet détruit ⇒ toucher `PublishCitywideHeat`/`t` plus bas serait unsafe) ; le
                // sentinel de navigation, lui, ne garde QUE le montage des panneaux.
                // ⛔⛔ LA GÉNÉRATION, PAS SEULEMENT L'ONGLET — défaut de PRODUCTION mesuré le
                //    2026-09-02 (vu sur une capture par la session f1, caractérisé ici sur le
                //    code). `CurrentTab` ne change QUE dans `ActivateTab` : une SURIMPRESSION ne
                //    le touche jamais. Or NEUF sites de production en montent une
                //    (`DashboardController` ×5, `ExceptionQueueController`, `LaunderingController`,
                //    `ExceptionQueuePanelController`, `HomeChromeController`). Un joueur qui en
                //    ouvre une PENDANT la frame de marge ci-dessus laisse donc `CurrentTab ==
                //    Empire` : la garde d'onglet PASSE, et les quatre panneaux de l'Accueil se
                //    posent en DERNIERS FRÈRES — par-dessus l'écran qu'il vient d'ouvrir. Il
                //    reste actif, à la bonne taille, sous le bon canvas, et INVISIBLE.
                //    ⇒ La garde d'onglet demandait « le joueur a-t-il changé d'ONGLET ? ». La
                //      question utile est « le monde a-t-il bougé sous moi ? ». Ce ne sont pas
                //      les mêmes, et la première est VRAIE dans le cas exact qu'on veut exclure.
                //    ⚠️ `UneSurimpressionAEteMontee` ne pouvait pas servir : le shell vient de le
                //      mettre à vrai en montant l'Accueil. D'où la génération.
                if (Perime()) yield break; // shell torn down mid-fetch
                if (CurrentTab == Tab.Empire && MontagesEffectues == generation) MonterPanneauxAccueil(dto);
                // ㉕ (spec 2026-11-12-tutoriel-ouverture-auto) — le tutoriel s'ouvre SEUL, une fois par exécution du lancement : D1 régime
                // Appareil seulement (le compte de démo a un `next_tutorial_id` non nul et poserait un voile opaque sur 36 suites), D2 le
                // prédicat `LeconMontrable` (jamais `next_tutorial_id` : il est null pour un joueur neuf), D3 sous le MÊME sentinelle que
                // l'Accueil, lecture best-effort (un échec laisse l'overlay fermé), D3-bis l'état lu est TRANSMIS au locataire.
                if (regimeAppareil && CurrentTab == Tab.Empire && MontagesEffectues == generation)
                {
                    TutorielData etatTuto = null;
                    yield return (SourceDuTutorielPourTest ?? new SourceDuTutorielReseau { BaseUrl = baseUrl }).Lire(t, e => etatTuto = e);
                    if (Perime()) yield break;
                    // le monde a-t-il bougé pendant l'aller-retour ? (même question que la garde des panneaux, plus haut)
                    if (etatTuto != null && CurrentTab == Tab.Empire && MontagesEffectues == generation
                        && TutorialScreenController.LeconMontrable(etatTuto, out _) != null)
                        MonterLeTutorielAuto(etatTuto);
                }
            }

            // §6.2, AMENDÉ (B1, Deviation) — le chunk 5 sondait CONDITIONNELLEMENT ("seulement si le
            // tenant monté n'est pas Dashboard"), un mécanisme conçu pour départager DEUX locataires
            // qui publiaient chacun à un moment ARBITRAIRE (la course que B1 supprime). Sous B1 il
            // n'y a plus qu'UNE identité, acquise ICI avant tout montage : la sonder directement,
            // inconditionnellement, est plus SIMPLE et sans fenêtre de course. Best-effort, APRÈS le
            // montage d'Empire — ne bloque pas l'affichage du TopBar/onglet sur ce round-trip de plus.
            var world = new WorldApiClient { BaseUrl = baseUrl };
            yield return world.GetDistrictHeat(HeatProbeDistrictId, t,
                heat => PublishCitywideHeat(heat.citywide_bucket),
                errMsg => Debug.LogWarning($"[AppShell] sonde heat (best-effort) échouée : {errMsg}"));
            if (Perime()) yield break;
            // ①-3 (lot F) — le 1ᵉʳ rapport OUVERT, UNE fois par session : la route ne sert que les ouverts. Best-effort,
            // comme la sonde : un échec laisse le rapport muet, jamais un bandeau inventé.
            yield return new MafiaCleanCity.Operational.Autonomy.AutonomyClient { BaseUrl = baseUrl }.GetReports(t,
                rapports => { nomDuRapport = AnnonceDuBandeau.NomDuPremierRapport(rapports, out idDuRapport); PoserPastilleFamille(rapports); },
                (code, msg) => Debug.LogWarning($"[AppShell] rapports d'autonomie (best-effort) : {code} {msg}"));
            if (Perime()) yield break;
            // ①-3 — le premier bandeau de la session : la ville si elle chauffe, sinon la 1ʳᵉ carte de la file, sinon le
            // rapport. Jamais la descente ici : l'`escalated` de la sonde est celui d'un district que le joueur ne regarde pas.
            AnnoncerAuBandeau(false, null);
        }

        /// <summary>LES QUATRE GESTES DE MONTAGE D'UN LOCATAIRE (design D2 ; item 0.4,
        /// charpente-item0-4-design.md §1.6/§2.2), en un SEUL corps désormais partagé par les
        /// TROIS appelants — `MountTenant<T>` (onglets), `EnterDistrict` (qui en portait une copie
        /// verbatim, EN RETARD sur celle-ci), et `MonterLocataireEnSurimpression<T>`
        /// (`IShellNavigator`, item 0.4 — un troisième site qui serait sinon né avec sa propre
        /// copie). Ne s'occupe PAS de `MountedTenantGameObject`/`MountedTenantType` : ces deux
        /// champs désignent l'écran de l'ONGLET courant, et seuls les appelants pour qui c'est vrai
        /// les renseignent — un locataire monté EN SURIMPRESSION ne remplace pas l'onglet actif.</summary>
        private T ConstruireLocataire<T>(out GameObject host) where T : MonoBehaviour, IShellTenant
        {
            // ⛔⛔ LE COMPTEUR EST ICI, AU POINT DE PASSAGE OBLIGÉ — pas chez les appelants.
            //    Le 2026-09-02, trois chemins montent un locataire : `MountTenant`, `EnterDistrict`,
            //    `MonterLocataireEnSurimpression`. Mon correctif du matin a appris au sentinelle
            //    d'acquisition à voir les SURIMPRESSIONS ; la session C a mesuré ensuite qu'
            //    `EnterDistrict` ne se déclarait pas non plus, et un joueur qui touchait un district
            //    pendant l'acquisition était ramené sur la carte (`Expected: 16 · But was: -1`).
            //    ⇒ *J'avais fermé l'INSTANCE (la surimpression) et pas la CLASSE (« quelque chose
            //      a-t-il été monté ? »).* Le sentinelle observait déjà la bonne grandeur — il ne la
            //      RECEVAIT pas de tout le monde.
            //    ⇒ Corriger le troisième appelant aurait rouvert le trou au quatrième. Compter ici
            //      rend l'oubli IMPOSSIBLE : aucun locataire ne se construit sans passer par cette
            //      ligne. C'est la garde structurelle qui remplace trois gardes de discipline.
            MontagesEffectues++;
            host = new GameObject($"Tenant_{typeof(T).Name}");
            // Parent the HOST itself under ContentSlot (lifecycle only — the tenant's OWN UI is a
            // SEPARATE set of GameObjects it builds and parents there itself, see IShellTenant's own
            // header). Without this, the host was an independent scene-root object: destroying the
            // shell (or even calling UnmountCurrentTenant from outside a full shell teardown) never
            // reached it, and its background coroutines (a screen's own Boot()/Load(), e.g.
            // CityMapController's demo sign-in) kept running into LATER, unrelated tests/fixtures —
            // measured: an orphaned CityMapController's failed sign-in attributed a `Debug.LogError`
            // to an unconnected exceptions-panel test three fixtures later in the SAME PlayMode domain.
            host.transform.SetParent(ContentSlot, false);
            // Le chrome publie ce qu'il MANGE avant que le locataire ne construise quoi que ce
            // soit. Sans ça, un locataire qui veut poser du texte lisible n'a aucun moyen de savoir
            // où commence la zone libre : `ContentSlot` couvre tout le canvas par conception (pour
            // qu'un fond plein écran passe SOUS les barres), donc s'y étirer met le titre derrière
            // le bandeau. Mesuré sur capture : « LA FAMILLE » chevauchait le filet du bandeau.
            PublierInsetsDuChrome();
            T tenant = host.AddComponent<T>();
            // Synchronous, same frame as AddComponent — Start() (and therefore BuildLayout()) is
            // deferred to the NEXT frame, so this is always visible in time (design D2).
            tenant.SetMountParent(ContentSlot);
            // ㉒ le jour de la plaque : le shell est le seul lecteur de l'horloge (garde de classe H4) ; il le prête au profil.
            if (tenant is ProfileScreenController profil) profil.JourServi = () => DerniereHorloge?.GameDay ?? TopBar?.OpenedGameDay;   // tant que l'horloge légère n'a rien lu : le jour que le bandeau affiche
            if (tenant is InspectionScreenController registre) registre.JourServi = () => DerniereHorloge?.GameDay;   // ⑮ le jour du registre
            // B1 (hud-session-arbitrages-design.md §1.2) — le shell DONNE son jeton, MÊME fenêtre
            // synchrone que `SetMountParent` (vérifiée par le ⊥ : AVANT tout Boot()/SignIn() du
            // locataire, différé d'une frame). Distinction à retenir : cette fenêtre même-frame est
            // SÛRE EN ÉCRITURE sur les champs du composant qu'on vient de créer (ce qu'on fait ici) —
            // elle serait DANGEREUSE EN LECTURE d'un état initialisé par Unity (ex. Canvas.scaleFactor
            // avant un premier layout pass, round P3 du pivot fond). Rien à donner (le signin du
            // shell n'a pas encore résolu, ou a échoué) ⇒ repli inchangé — le locataire signe
            // lui-même (`IShellTenant.cs`).
            if (!string.IsNullOrEmpty(Token)) tenant.SetToken(Token);
            // Le changement de langue de ⑲ court sur ⑲, qu'un onglet détruit : le shell, qui survit, le reprend au montage suivant.
            if (MafiaCleanCity.I18n.I18nCatalog.ChargeDansUneAutreLangue && !string.IsNullOrEmpty(Token))
                StartCoroutine(MafiaCleanCity.I18n.I18nCatalog.Amorcer(
                    new MafiaCleanCity.I18n.I18nClient { BaseUrl = baseUrl }, Token));
            return tenant;
        }

        /// <summary>Les destinations du menu « Plus » — libellé + le geste qui monte l'écran.
        ///
        /// ⚠️ UNE TABLE D'ACTIONS, PAS DE `Type` : `MountTenant&lt;T&gt;` est générique, donc une
        /// table de `System.Type` obligerait à passer par la réflexion et ferait perdre la
        /// vérification à la COMPILATION. Une entrée dont l'écran est renommé ou retiré doit être
        /// une erreur de build, pas un menu qui s'ouvre sur un bouton mort. *Un dispositif qui
        /// échoue au build vaut mieux qu'un dispositif qui échoue devant le joueur.*
        ///
        /// ⚠️ LIBELLÉS LITTÉRAUX, ET C'EST LA CONVENTION MESURÉE : ce dépôt n'a AUCUN helper i18n
        /// (balayage de `Assets/Scripts` : zéro `I18n.`/`Traduire`/`Localise`), tous les libellés
        /// d'interface sont des littéraux. Introduire ici un mécanisme de traduction serait une
        /// décision d'architecture, pas l'ajout d'un menu — consigné plutôt que pris.
        ///
        /// ⛔ N'Y ENTRE QU'UN ÉCRAN QUI EXISTE. ㊱ Horizon n'a pas encore de contrôleur : une entrée
        /// pour lui serait une destination morte, exactement ce que le dock a mis des semaines à
        /// cesser d'avoir. Il s'ajoute ici LE JOUR où son contrôleur existe, en une ligne.</summary>
        // ⛔⛔ CETTE TABLE SE FUSIONNE EN UNION — ET L'UNION A SON PROPRE MODE D'ÉCHEC, payé le
        // 2026-09-03 : deux branches ont ajouté la MÊME entrée (㉞ « LES ORDRES DU SOIR », que
        // j'avais posée après un rouge de la garde, et que `pilote-F` a posée de son côté). Une
        // union littérale des deux côtés d'un conflit produit alors DEUX lignes pour un écran, et
        // le joueur voit la destination en double. ㊳ l'était déjà, sans que personne le voie.
        // ⇒ La règle complète tient en deux temps : UNION des lignes, puis DÉDUPLICATION PAR
        //   CONTRÔLEUR (le libellé peut différer, l'écran non). *Une règle de fusion qui ne dit
        //   rien des doublons n'est pas une règle de fusion.*
        // ⚠️ La garde de joignabilité ne peut PAS le voir : elle demande « chaque locataire a-t-il
        //   un chemin ? », et deux chemins valent un. Le doublon est une propriété du MENU, et le
        //   contrôle qui mord est un compte de contrôleurs DISTINCTS.
        private (string idStable, string libelle, System.Action monter)[] DestinationsPlus() => new (string, string, System.Action)[]
        {
            ("la_reputation", MafiaCleanCity.I18n.Libelle.De("plus", "entree", "La réputation"), () => MountTenant<ReputationScreenController>()),
            // ⑯ arrivée par `pilote-F`, qui la montait comme HANDLER de `Tab.More`. Ce contrat a
            // changé le 2026-09-02 (l'onglet est devenu un MENU) : elle descend donc d'un cran, en
            // ENTRÉE. Résoudre le conflit en gardant simplement le menu aurait supprimé en silence
            // le seul chemin joueur de cet écran — *un conflit se résout sur les deux INTENTIONS,
            // pas sur le côté le plus récent.*
            ("la_revue_du_jour", MafiaCleanCity.I18n.Libelle.De("plus", "entree", "La revue du jour"), () => MountTenant<DailyReviewScreenController>()),

            // ⛔⛔ LES NEUF SANS PORTE (chantier joignabilité, 2026-09-02). Mesuré sur la POPULATION
            // — les 22 `IShellTenant` du client, obtenus par réflexion, pas par une liste — puis
            // fermeture transitive du graphe de montage depuis ce fichier : NEUF locataires
            // n'étaient atteints par rien. Construits, testés, capturés, invisibles au joueur.
            // Le dock n'a que quatre bulles ; ce menu est le seul endroit qui ait de la place.
            //
            // ⚠️ Les libellés viennent des planches (`Assets/Screenshots/planche_*.png`), pas de mon
            // invention — sauf deux, signalés plus bas. Littéraux et non traduits : ce dépôt n'a
            // AUCUN helper i18n (balayage : zéro `I18n.`/`Traduire`/`Localise` dans les écrans), et
            // en introduire un ici serait une décision d'architecture déguisée en ajout de menu.
            ("la_vente", MafiaCleanCity.I18n.Libelle.De("plus", "entree", "La vente"), () => MountTenant<SellingScreenController>()),      // ㉟
            ("le_marche", MafiaCleanCity.I18n.Libelle.De("plus", "entree", "Le marché"), () => MountTenant<MafiaCleanCity.Operational.Marche.MarcheScreenController>()),   // ㉑ l'ardoise du courtier
            ("la_vitrine", MafiaCleanCity.I18n.Libelle.De("plus", "entree", "La vitrine"), () => MountTenant<ShopScreenController>()),         // ㉓
            ("les_inspections", MafiaCleanCity.I18n.Libelle.De("plus", "entree", "Les inspections"), () => MountTenant<InspectionScreenController>()),   // ⑮
            ("le_commissariat", MafiaCleanCity.I18n.Libelle.De("plus", "entree", "Le commissariat"), () => MountTenant<PrecinctScreenController>()),     // ⑰
            ("la_semaine", MafiaCleanCity.I18n.Libelle.De("plus", "entree", "La semaine"), () => MountTenant<CompressionScreenController>()),  // ⑭
            ("le_dossier", MafiaCleanCity.I18n.Libelle.De("plus", "entree", "Le dossier"), () => MountTenant<ForensicScreenController>()),     // ㊴
            // ⚠️ Libellé pris de la maquette ratifiée (cadres 125-130, « Le journal — ce qui se
            // dit ce matin ») et non inventé. « & LA RUE » parce que l'écran porte DEUX flux que
            // le joueur ne distingue pas par leur route : la une (`news/feed`) et les brèves de
            // la rue (`ambient/feed`). Un libellé « LE JOURNAL » seul cacherait la moitié.
            ("le_journal_la_rue", MafiaCleanCity.I18n.Libelle.De("plus", "entree", "Le journal & la rue"), () => MountTenant<JournalScreenController>()),      // ㊳
            // ⛔ « LA FILIÈRE » (㊵) SORT DU MENU (G5, 2026-09-26, maquette atelier 7380e10) : le dock la monte déjà (`Tab.Pipeline`,
            //    ruling de f2 du 23/09) — deux portes pour un écran. Joignabilité inchangée : l'onglet reste son chemin.
            ("la_premiere_fois", MafiaCleanCity.I18n.Libelle.De("plus", "entree", "La première fois"), () => MountTenant<TutorialScreenController>()),     // ㉕

            // ⚠️ ㉒ — sa planche s'appelle `planche_le_coffre` et l'écran écrit « LE COFFRE » dans
            // son propre corps, MAIS `front.md` donne déjà ce nom à ⑪ Pipeline. Deux écrans pour un
            // nom : c'est une collision du CANON, pas un choix de menu, et je ne la tranche pas en
            // douce. Le menu dit donc « VOTRE PROFIL », sans ambiguïté ; l'arbitrage remonte.
            ("votre_profil", MafiaCleanCity.I18n.Libelle.De("plus", "entree", "Votre profil"), () => MountTenant<ProfileScreenController>()),      // ㉒

            // ⑲ — ARRIVÉ SANS PORTE PAR `pilote-F`, ET C'EST LA GARDE QUI L'A DIT. Le matin même,
            // `SettingsScreenController` n'existait pas : je l'avais compté parmi les trois écrans
            // du canon sans aucun contrôleur. Il est né dans la journée, mergé le soir, et
            // `LocataireJoignabilitePlayModeTests` l'a immédiatement classé orphelin — le DIXIÈME,
            // exactement le cas pour lequel elle a été écrite. *Une garde de classe ne prouve sa
            // valeur qu'en attrapant le membre qu'on n'a pas vu arriver.*
            ("les_reglages", MafiaCleanCity.I18n.Libelle.De("plus", "entree", "Les réglages"), () => MountTenant<SettingsScreenController>()),     // ⑲

            // ⚠️ ㊱ — sa liste est VIDE PAR CONSTRUCTION sur le compte de démo : TD-408 mesure
            // qu'au plus UNE carte peut être surfacée pour un joueur. Un écran vide ici n'est donc
            // pas un défaut de montage, et il ne faut pas partir le chercher comme tel.
            ("l_horizon_des_possibles", MafiaCleanCity.I18n.Libelle.De("plus", "entree", "L’horizon des possibles"), () => MountTenant<HorizonScreenController>()),   // ㊱

            // ㉜ — le tableau de service. Le libellé est le TITRE DE LA PLANCHE (m-75), pas le
            // nom de la classe : c'est l'état que le joueur vient consulter (« ce que vous avez
            // confié »), et c'est aussi celui que l'écran affiche quand quelque chose est confié.
            // ⚠️ Cet écran partage son jeton — une décision de structure par journée — avec ㉝ et
            // ㉞ : les trois doivent en donner la MÊME lecture, sinon le joueur croit avoir trois
            // budgets. La source unique est `structural_budget` de `session/open`, que le shell
            // tient déjà (`LastSessionOpen`) ; aucun des trois ne rouvre de session pour le lire.
            ("ce_que_vous_avez_confie", MafiaCleanCity.I18n.Libelle.De("plus", "entree", "Ce que vous avez confié"), () => MountTenant<DelegationScreenController>()), // ㉜

            ("la_chaine_d_appro", MafiaCleanCity.I18n.Libelle.De("plus", "entree", "La chaîne d’appro"), () => MountTenant<ChaineDApproScreenController>()), // ㉚

            // ㊳ — AJOUTÉE AU MERGE DU 2026-09-03 PAR LA GARDE, PAS PAR LECTURE. `pilote-B` a livré
            // `JournalScreenController` sans sa ligne ici : `LocataireJoignabilitePlayModeTests` l'a
            // classé orphelin au premier run post-merge (« 1 locataire(s) sans AUCUN chemin :
            // [JournalScreenController] »). Vérifié avant d'accuser mon propre merge — la branche
            // `pilote-B` ne mentionne le type nulle part dans ce fichier (0 occurrence) : l'entrée
            // n'a jamais existé, elle n'a pas été perdue par une résolution de conflit.
            // ★ C'est le TROISIÈME écran que cette garde rattrape à l'arrivée (⑲, puis ㊳ ici) —
            //   *une garde de classe ne prouve sa valeur qu'en attrapant le membre qu'on n'a pas vu
            //   arriver*, et elle l'a fait sur un écran qui n'est pas de mon chantier.
            // ⚠️ Le libellé n'est pas de mon invention : c'est le titre que le chantier donne à cet
            // écran (« Le journal & la rue »), et le dossier de juge livré avec lui déclare déjà
            // « chemin joueur : onglet More » — l'intention était là, la ligne manquait.

            // ㉘ — « la ficelle sur le liège ». Aucune planche de menu ne nomme cet écran (il
            // n'existe pas encore au moment où les planches `Assets/Screenshots/planche_*.png`
            // ont été prises) : le libellé est le TITRE DU BANDEAU de la maquette de repos
            // (m-54, « L'envoi de ce soir » aurait été trop long pour une entrée de menu — REUSE
            // du nom court déjà porté par le brief et par `Tools/juge-visuel/ecran_distribution/`).
            ("la_distribution", MafiaCleanCity.I18n.Libelle.De("plus", "entree", "La distribution"), () => MountTenant<DistributionScreenController>()), // ㉘

            // ㉛ — « le parloir ». Libellé en CAPITALES, patron des entrées voisines (aucune
            // planche de menu ne nomme cet écran — même situation que ㉘, ajoutée le même jour).
            ("la_loi", MafiaCleanCity.I18n.Libelle.De("plus", "entree", "La loi"), () => MountTenant<LoiScreenController>()), // ㉛

            // ㉝ — raser un site. Deuxième des trois écrans qui partagent le jeton de structure,
            // et le seul qui le DÉPENSE de façon irréversible : une démolition ne se rejoue pas.
            // Mesuré le 2026-09-03 : après un `decommission` réussi, `structural_budget` passe à
            // `{used:1, cap_reached:true}` — donc ㉜ doit éteindre son geste dans la même session,
            // et il le fait, en lisant la même source (`JetonDeStructure`).
            ("raser_un_site", MafiaCleanCity.I18n.Libelle.De("plus", "entree", "Raser un site"), () => MountTenant<DemolitionScreenController>()),           // ㉝

            // ㉞ — « les ordres du soir ». AJOUTÉE PAR LA GARDE, deuxième fois de la journée après
            // ㊳ : `pilote-B` a livré `CarnetScreenController` sans sa ligne ici, et
            // `LocataireJoignabilitePlayModeTests` l'a classé orphelin au premier run post-merge
            // (« 1 locataire sans AUCUN chemin : [CarnetScreenController] », population 31).
            // ⚠️ L'écran est un SQUELETTE, et je ne l'inscris pas pour autant dans
            // `ExceptionsDeclarees` : cette allowlist dit d'elle-même qu'elle n'est PAS pour « un
            // écran qu'on n'a pas eu le temps de brancher », mais pour un locataire dont on AFFIRME
            // qu'il ne doit pas avoir de porte. Ce n'est pas le cas ici — il en aura une, autant
            // que ce soit maintenant. Un écran titré et vide est ce que ce régime livre déjà
            // (⑪ et ⑫ sont capturés sans données et consignés) ; un écran sans porte, non.
            ("les_ordres_du_soir", MafiaCleanCity.I18n.Libelle.De("plus", "entree", "Les ordres du soir"), () => MountTenant<CarnetScreenController>()),         // ㉞

            // ㉞ — les ordres du soir. ⚠️ CET ÉCRAN N'EST PAS DE MOI : il est arrivé par `main`
            // (session B, à qui ㉞ a été réattribué) SANS entrée, et la garde de joignabilité l'a
            // immédiatement classé orphelin — le seul des 31 locataires dans ce cas.
            // ⇒ Je pose la porte plutôt que de contourner la garde : un écran construit, testé et
            //   invisible au joueur est exactement ce que ce chantier a trouvé neuf fois, et
            //   l'inscrire en exception aurait demandé une raison que je n'ai pas. Le libellé vient
            //   de la planche (`front.md` ㉞) ; si B en veut un autre, c'est UNE chaîne à changer.

            // ㉙ — « la table du fond », version 2 dite lisible. Même situation que ㉘/㉛ : aucune
            // planche de menu ne nomme cet écran, le libellé vient du chantier lui-même.
            ("le_conflit", MafiaCleanCity.I18n.Libelle.De("plus", "entree", "Le conflit"), () => MountTenant<ConflitScreenController>()), // ㉙
        };

        /// <summary>Monte le menu « Plus » : une entrée par destination, chacune montant son écran.
        /// Le retour au menu passe par le geste standard (`ActivateTab(Tab.More)`), donc aucun
        /// mécanisme de navigation neuf — le menu se reconstruit comme n'importe quel onglet.</summary>
        /// <summary>⛔⛔ DEUX DÉFAUTS ONT VÉCU ICI, ET ILS PRODUISAIENT LA MÊME IMAGE — un juge ⊥ à
        /// contexte vierge les a rapportés comme deux BLOQUANT distincts (2026-09-06), et aucun des
        /// deux ne se soignait en corrigeant l'autre.
        ///
        /// (1) L'INSET ÉTAIT LU, ET SA VALEUR ÉTAIT PÉRIMÉE. La ligne `offsetMax = -TopInsetPx`
        ///     existait déjà, et c'est exactement ce qui a fait passer le défaut : un relecteur qui
        ///     l'ouvre la trouve juste et va chercher ailleurs. *La ligne existe ; personne n'a
        ///     demandé si elle pouvait être VRAIE.* `Tab.More` est la SEULE branche d'`ActivateTab`
        ///     qui ne construit pas un locataire — donc la seule qui ne passe jamais par
        ///     `ConstruireLocataire`, donc jamais par `PublierInsetsDuChrome()` ni par le
        ///     `Canvas.ForceUpdateCanvases()` qui rend les hauteurs valides avant la mesure. Le menu
        ///     lisait donc l'inset publié par un montage PRÉCÉDENT — ou **0** si « Plus » est la
        ///     première destination, ce que `ShellChrome` documente comme le repli légitime du
        ///     hors-shell. *Un repli correct dans son contexte, appliqué dans un contexte où il ne
        ///     l'est pas : la valeur est plausible, et c'est pour ça qu'elle passe.*
        ///     ⇒ On publie AVANT de poser les offsets. Une ligne, et le menu revient sur le même
        ///       contrat que les quatre autres branches.
        ///
        /// (2) LA LISTE N'AVAIT AUCUNE FENÊTRE, et elle sortait par le bas SOUS le dock opaque.
        ///     Mesuré par le juge : rect libre 2 039 px pour un pas de 122,6 ⇒ 16,6 rangées, et le
        ///     menu en pose DIX-NEUF — la 19ᵉ à 45 % de sa hauteur, invisible et injoignable. Ce
        ///     défaut-ci **survit au correctif (1)** : dix-neuf bandes ne rentrent pas, quel que
        ///     soit l'inset. ⇒ REUSE du patron de ㉝ (`DemolitionScreenController.
        ///     ConstruireZoneCentrale`), qui a payé exactement cette classe : `RectMask2D` coupe ce
        ///     qui dépasse, `ScrollRect` rend joignable ce qui est coupé (sans lui, couper rend des
        ///     destinations INATTEIGNABLES — le contraire du but de ce menu), `ContentSizeFitter`
        ///     donne au défilement une course à parcourir.
        ///     ★ Et la docstring de ㉝ porte la leçon qui vaut ici mot pour mot : *« la maquette ne
        ///       le montre pas parce qu'elle n'a jamais eu que quatre rangées ; le monde réel en a
        ///       dix-sept. Une maquette dessine un CAS, pas une BORNE. »* Ce menu en a dix-neuf.
        ///
        /// ⚠️ LES DEUX SE VÉRIFIENT SÉPARÉMENT, et c'est délibéré : corriger (1) « remonte » la
        /// liste et donne l'illusion que le débordement est réglé. Le haut de la première bande se
        /// mesure contre le bandeau ; le nombre de rangées entièrement visibles se compte.</summary>
        private void MonterMenuPlus()
        {
            UnmountCurrentTenant();
            MenuPlusEntrees = 0;

            // (1) — AVANT tout calcul de géométrie. Voir la docstring : sans cet appel, la ligne
            // `-TopInsetPx` ci-dessous lit ce qu'un autre montage a laissé, ou zéro.
            PublierInsetsDuChrome();

            GameObject menu = new GameObject("MenuPlus", typeof(RectTransform));
            menu.transform.SetParent(ContentSlot, false);
            RectTransform rt = (RectTransform)menu.transform;
            // Le menu respecte ce que le chrome MANGE — même contrat que tout locataire, sinon la
            // première entrée passe sous le bandeau (défaut déjà payé sur « LA FAMILLE »).
            rt.anchorMin = new Vector2(0f, 0f); rt.anchorMax = new Vector2(1f, 1f);
            rt.offsetMin = new Vector2(0f, ShellChrome.BottomInsetPx);
            rt.offsetMax = new Vector2(0f, -ShellChrome.TopInsetPx);
            // LE DÉCOR DE SCÈNE (CLIENT-2, design `Tools/decor-de-scene-2026-10-07/DESIGN.md` §5.1) : ⑱ le bureau — la scène du bar à
            // 0,55, le voile, le support `bureau` (#5a2e16 → #3a1c0e à 18 px, arrêt DUR, #2b120c) — DÉCLARÉS au catalogue. Posé sur la
            // FENÊTRE `MenuPlus` (premier enfant, hors du contenu qui défile, coupé par son RectMask2D) ; `ContentSlot` n'est pas touché.
            // `Decor/Capteur` est un AJOUT assumé (§5.2) : `MenuPlus` n'avait aucun fond, un menu plein cadre ne laisse plus cliquer
            // à travers.
            DecorPose decorMenu = DecorDeScene.Poser(menu.transform, DecorsDeScene.MenuPlus);
            // Le plateau du bureau (liseré, bois, lumière de la lampe) : frère de la pile, sous elle, jamais enfant de `Decor/*`. Au repos il
            // coïncide avec le support ; au défilement il monte avec la liste (juge ⑱ r3 C8 : sinon le mur reste dans les marges du sous-main).
            RectTransform plateau = ConstruireLePlateau(menu.transform, DecorsDeScene.Filets.MenuPlus.Bureau);

            // (2) — `menu` devient la FENÊTRE (elle coupe et fait défiler) ; la pile d'entrées
            // descend d'un cran dans `MenuPlus_Contenu`, qui se dimensionne sur ses enfants.
            menu.AddComponent<RectMask2D>();
            ScrollRect defilement = menu.AddComponent<ScrollRect>();
            defilement.horizontal = false;
            defilement.vertical = true;
            defilement.movementType = ScrollRect.MovementType.Clamped;
            defilement.scrollSensitivity = 40f;

            GameObject contenu = new GameObject("MenuPlus_Contenu", typeof(RectTransform));
            contenu.transform.SetParent(menu.transform, false);
            RectTransform rtc = (RectTransform)contenu.transform;
            // Ancré en HAUT sur toute la largeur : la course de défilement se déploie vers le bas,
            // et la première entrée reste collée sous le bandeau quelle que soit la hauteur totale.
            rtc.anchorMin = new Vector2(0f, 1f);
            rtc.anchorMax = new Vector2(1f, 1f);
            rtc.pivot = new Vector2(0.5f, 1f);
            rtc.offsetMin = Vector2.zero;
            rtc.offsetMax = Vector2.zero;
            defilement.viewport = rt;
            defilement.content = rtc;
            defilement.onValueChanged.AddListener(_ => plateau.anchoredPosition =
                new Vector2(0f, Mathf.Clamp(rtc.anchoredPosition.y, 0f, rt.rect.height * DecorsDeScene.MenuPlus.Bande + Pm(6f + 18f))));
            ListeDefilante.Indiquer(defilement, DecorsDeScene.MenuPlus.Support.CouleurDuBas);   // cause 7 (f2) : fondu en fin de course + ascenseur — un ScrollRect sans indice cache du contenu ; il se fond dans le BAS du bureau (D4n)

            VerticalLayoutGroup pile = contenu.AddComponent<VerticalLayoutGroup>();
            pile.childAlignment = TextAnchor.UpperCenter;
            pile.spacing = Px(TabDockGapCss);
            pile.childControlWidth = true; pile.childControlHeight = true;
            pile.childForceExpandWidth = true; pile.childForceExpandHeight = false;
            // Sans lui, la fenêtre couperait et il n'y aurait rien à faire défiler.
            ContentSizeFitter ajuste = contenu.AddComponent<ContentSizeFitter>();
            ajuste.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            // LA MISE EN PAGE « LE BUREAU DU PATRON » (maquette `ecrans-brennar-6.html`, cadres 20-21 ; juge visuel ⑱ r2, 22/12) : plaque de
            // laiton et lampe, sous-main bordé, objets de papier crème sur UNE colonne (`.objet`). Les cinq groupes titrés de G5 et les 21
            // entrées restent (tranché). La plaque porte son titre ; trois rangées disent ce qui les attend (`MenuPlusAttentes`).
            pile.padding = new RectOffset(Mathf.RoundToInt(Pm(19f)), Mathf.RoundToInt(Pm(19f)), 0, Mathf.RoundToInt(Pm(16f)));
            pile.spacing = Pm(5f);
            // §5.6 du design : la pile sous la bande de scène de ⑱ (12 % de CE rect, déjà sous la barre : pas de plancher). La marge
            // haute du bureau (`border-top:6px` + `padding:12px`) est DANS la tête, qui se replie avec elle.
            DecorDeScene.ReserverLaBande(pile, decorMenu, 0f, plancherBarre: false);
            // Le sous-main court de sous la plaque au bas de la dernière rangée : toutes les hauteurs de la pile sont fixes, la sienne
            // se calcule (il est enfant de la tête, hors layout : les titres et les rangées restent enfants directs de la pile).
            float hauteurSousLaTete = 0f;
            foreach ((string _, string _, string[] ids) in GroupesPlus())
            {
                hauteurSousLaTete += pile.spacing + Pm(HauteurTitrePlusCss);
                foreach (string id in ids) hauteurSousLaTete += pile.spacing + Pm(HauteurEntreeCss(id));
            }
            PlaqueDuBureau plaque = ConstruireTeteDuBureau(contenu.transform, hauteurSousLaTete + Pm(10f),
                DecorsDeScene.Filets.MenuPlus.PlaqueBureau, DecorsDeScene.Filets.MenuPlus.SousMain);
            var parId = new Dictionary<string, (string libelle, System.Action monter)>();
            foreach ((string idStable, string libelle, System.Action monter) in DestinationsPlus()) parId[idStable] = (libelle, monter);
            int enfantDuSousMain = 0;   // `.objet:nth-child(even)` : les titres et les papiers se comptent ensemble
            var marquables = new Dictionary<string, Transform>();
            foreach ((string idGroupe, string titre, string[] ids) in GroupesPlus())
            {
                enfantDuSousMain++;
                GameObject titreGo = new GameObject($"MenuPlusGroupe_{idGroupe}", typeof(RectTransform));
                titreGo.transform.SetParent(contenu.transform, false);
                AddLayoutElementLocal(titreGo, Pm(HauteurTitrePlusCss));
                TextMeshProUGUI tt = titreGo.AddComponent<TextMeshProUGUI>();
                tt.font = DesignTokens.Current.primaryFont;
                tt.text = titre;
                tt.fontSize = Pm(7f);
                tt.fontStyle = FontStyles.UpperCase;
                tt.characterSpacing = 24f;   // `.24em` (100 = 1 em)
                tt.alignment = TextAlignmentOptions.BottomLeft;
                tt.margin = new Vector4(Pm(2f), 0f, Pm(2f), Pm(2.6f));
                // `.section-b{color:#e8c87a99}` sur le cuir : on garde l'opacité du CSS et on déplace la couleur (Unity compose en linéaire).
                tt.color = ProceduralUI.CouleurPourMelangeLineaire(CouleurCss("#e8c87a"), CouleurCss("#35130f"), 0.6f, out _);
                tt.raycastTarget = false;

                foreach (string id in ids)
                {
                    // Une entrée par rangée : la maquette n'a qu'UNE colonne.
                    GameObject rang = new GameObject("MenuPlusRang", typeof(RectTransform));
                    rang.transform.SetParent(contenu.transform, false);
                    HorizontalLayoutGroup h = rang.AddComponent<HorizontalLayoutGroup>();
                    h.childControlWidth = true; h.childControlHeight = true;
                    h.childForceExpandWidth = true; h.childForceExpandHeight = true;
                    AddLayoutElementLocal(rang, Pm(HauteurEntreeCss(id)));
                    (string libelle, System.Action monter) = parId[id];
                    // `rotate(∓.3deg)` : le CSS tourne en sens horaire, uGUI en sens inverse.
                    float inclinaison = ++enfantDuSousMain % 2 == 0 ? -0.3f : 0.3f;
                    Transform entree = ConstruireEntreeDuMenu(rang.transform, id, libelle, monter, DecorsDeScene.Filets.MenuPlus.Picto, inclinaison);
                    if (MenuPlusAttentes.EstMarquable(id)) marquables[id] = entree;
                }
            }
            AnimerEntreeDeLOnglet();   // L1 : shell.entree

            // En dernier : une source qui répond tout de suite pose ses marques dans cet appel.
            if (string.IsNullOrEmpty(Token)) return;
            int generation = generationDuMenuPlus, epoque = sessionRenouvelable.Epoque;
            bool Perime() => this == null || menu == null || generation != generationDuMenuPlus || sessionRenouvelable.Epoque != epoque;
            StartCoroutine(MenuPlusAttentes.Lire(LecturesDuMenuPlusPourTest ?? new LecturesDuMenuPlusReseau { BaseUrl = baseUrl },
                Token, Perime, (id, marque) => PoserLaMarque(marquables[id], marque), plaque.Dire));
        }

        // ---- L1 (design Tools/anim-l1/design-l1.md, ratifié f2 11/11) : `shell.entree`, le fondu d'entrée d'un écran d'ONGLET.
        // Cible = `ContentSlot` (le locataire est un hôte sans RectTransform, son UI naît au `Start()` suivant). Appelée à la fin des TROIS chemins qui
        // démontent d'abord (`MountTenant<T>`, `EnterDistrict`, `MonterMenuPlus`) : une SURIMPRESSION monte par-dessus l'écran visible sans le détruire,
        // un fondu de `ContentSlot` le ferait repartir de 0 (hors L1, dette). Le PREMIER montage est sauté (F4 : pas d'animation au cold-open) ; le
        // cold-open monte Empire (sauté) puis l'Accueil EN SURIMPRESSION (non animé). Sans régie, ou refus de quota : handle nul, comportement d'avant.
        private bool premierMontageFait;
        private Handle entreeOnglet = Handle.Nul;
        /// <summary>Test hook : la piste de `shell.entree` du dernier montage d'onglet (nul si sautée, refusée ou sans régie).</summary>
        public Handle EntreeOngletPourTest => entreeOnglet;

        private void AnimerEntreeDeLOnglet()
        {
            RegieMouvement.Detacher(entreeOnglet);   // un onglet ouvert pendant le fondu du précédent : la piste périmée rend l'opacité avant la nouvelle
            entreeOnglet = Handle.Nul;
            RendreLesAppuisAuContenu();               // TD-956 : le montage suivant ne reçoit jamais le « sourd » de l'ancien
            if (!premierMontageFait) { premierMontageFait = true; return; }
            if (ContentSlot == null) return;
            entreeOnglet = RegieMouvement.Attacher(CatalogueHud.ShellEntree, ContentSlot, Reglage.Defaut, FinDeLEntreeDeLOnglet);
            BloquerLesAppuisPendantLEntree();
        }

        // ---- TD-956 (design Tools/anim-l1/design-td956.md) : pendant `shell.entree`, ContentSlot est à α ≈ 0 mais touchable — la régie n'écrit jamais `blocksRaycasts` (G8). Le shell, propriétaire de la piste,
        // le coupe tant que la piste vit, SOUS `Plein` seulement (sous `Reduit` le canal est gelé, l'écran visible reste touchable : inchangé). Pas de seuil d'α : la fenêtre (160 ms) est sous `AnimMaxBlockMs`.
        private bool appuisBloques;

        private void BloquerLesAppuisPendantLEntree()
        {
            if (!RegieMouvement.EstVivant(entreeOnglet)) return;   // refusée / sans régie : rien n'est fondu, rien n'est bloqué
            if (RegieMouvement.Courante == null || RegieMouvement.Courante.Politique != PolitiqueMouvement.Plein) return;
            CanvasGroup g = ContentSlot.GetComponent<CanvasGroup>();   // posé par la régie à l'attache
            if (g == null) return;
            g.blocksRaycasts = false;
            appuisBloques = true;
        }

        private void RendreLesAppuisAuContenu()
        {
            if (!appuisBloques) return;
            appuisBloques = false;
            if (ContentSlot == null) return;
            CanvasGroup g = ContentSlot.GetComponent<CanvasGroup>();
            if (g != null) g.blocksRaycasts = true;
        }

        /// <summary>`quandFini` de `shell.entree` : rend les appuis. Pas de comparaison de handle (un `Equals` sur ce struct boxe, et ce rappel part DANS le `Tick` : « 0 octet alloué par `Tick` ») : la régie ne notifie que
        /// les pistes vivantes de leur génération (`NotifierFins`), et la piste précédente est détachée AVANT l'attache suivante ; une piste périmée ne notifie donc jamais.</summary>
        private void FinDeLEntreeDeLOnglet(Handle fini)
        {
            RendreLesAppuisAuContenu();
        }

        /// <summary>Test hook : `ContentSlot` est-il sourd aux appuis à cause de `shell.entree` ?</summary>
        public bool AppuisBloquesParLEntreeDeLOnglet => appuisBloques;

        // ---- ⑱ « le bureau du patron » : les pièces de la maquette (cadres 20-21, 300 px CSS de large — PAS les 392 du chrome).
        private const float HauteurEntreePlusCss = 36f;     // `.objet` : picto 26 + 2 × 5
        private const float HauteurTitrePlusCss = 15.2f;    // `.section-b` : marge 4 + ligne ; air mesuré sur la référence (C6)
        private const float HauteurPlaqueCss = 23.6f;
        private const float LargeurPlaqueCss = 247f;       // la largeur MINIMALE : la plaque suit son texte
        private const float MargeTexteDeLaPlaqueCss = 14f;  // `.plaque-bureau{padding:4px 14px}`
        private const float HauteurEntreeMarquableCss = 42.5f;   // nom et sous-ligne : 153 px dans la référence
        // Corps des textes, et la borne sous laquelle un texte trop long ne rétrécit plus (il ne passe jamais à la ligne).
        private const float CorpsNomCss = 11f, CorpsSousLigneCss = 7.6f, CorpsPlaqueCss = 9f;
        private const float CorpsMiniNomCss = 8f, CorpsMiniSousLigneCss = 5f, CorpsMiniPlaqueCss = 6f;
        private const float BordGaucheDuTexteCss = 8f + 26f + 8f, BordDroitDuTexteCss = 8f + 6f + 8f;   // picto ; chevron

        private static float HauteurEntreeCss(string idStable) =>
            MenuPlusAttentes.EstMarquable(idStable) ? HauteurEntreeMarquableCss : HauteurEntreePlusCss;

        /// <summary>Px CSS de `ecrans-brennar-6.html` → unités de canvas (constante : le menu se monte avant tout layout).</summary>
        private static float Pm(float css) => css * (ReferenceResolutionWidth / EchelleMaquette.LargeurEcransBrennar6);
        private static int Pmi(float css) => Mathf.Max(1, Mathf.RoundToInt(Pm(css)));
        private static Color CouleurCss(string hex, float opacite = 1f) => Teinte.Hex(hex, opacite).Resoudre();

        private static RectTransform NouveauBloc(string nom, Transform parent)
        {
            GameObject go = new GameObject(nom, typeof(RectTransform), typeof(CanvasRenderer));   // tout Graphic porte le sien
            go.transform.SetParent(parent, false);
            return (RectTransform)go.transform;
        }

        /// <summary>Un bloc étiré au parent, débordé de `debord` de chaque côté et descendu de `chute`.</summary>
        private static RectTransform Etire(string nom, Transform parent, float debord = 0f, float chute = 0f)
        {
            RectTransform rt = NouveauBloc(nom, parent);
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(-debord, -debord - chute); rt.offsetMax = new Vector2(debord, debord - chute);
            return rt;
        }

        private static RectTransform BlocFixe(string nom, Transform parent, Vector2 ancre, Vector2 pivot, Vector2 position, Vector2 taille)
        {
            RectTransform rt = NouveauBloc(nom, parent);
            rt.anchorMin = ancre; rt.anchorMax = ancre; rt.pivot = pivot;
            rt.anchoredPosition = position; rt.sizeDelta = taille;
            return rt;
        }

        private static Image Peindre(RectTransform rt, Sprite sprite, Color couleur, Image.Type type = Image.Type.Simple)
        {
            Image img = rt.gameObject.AddComponent<Image>();
            img.sprite = sprite;
            img.type = type;
            img.color = couleur;
            img.raycastTarget = false;
            return img;
        }

        /// <summary>`box-shadow:0 chute flou #000` d'un élément opaque, posé sur <paramref name="fond"/>.</summary>
        private static void Ombrer(Transform parent, float flouCss, float chuteCss, float opacite, Color fond)
        {
            RectTransform rt = Etire("Ombre", parent, Pmi(flouCss), Pm(chuteCss));
            Peindre(rt, ProceduralUI.OmbrePortee(Pmi(flouCss), opacite, fond), Color.white, Image.Type.Sliced);
        }

        /// <summary>`.bureau` : `border-top:6px` (recette MESURÉE), `linear-gradient(180deg,#5a2e16,#3a1c0e 18px,#2b120c 18px)` sous la
        /// bordure (le support du catalogue le compte du haut de la bordure, 6 px trop haut) et `.lumiere{inset:0;radial-gradient(70% 55% at
        /// 78% 0%,#e8c87a33,transparent 70%)}` — sous la plaque et le sous-main (`z-index:2`). Haut = haut du support (bande du catalogue).</summary>
        private static RectTransform ConstruireLePlateau(Transform menu, SpecFilet[] bordBureau)
        {
            float haut = 1f - DecorsDeScene.MenuPlus.Bande;
            RectTransform plateau = Etire("MenuPlusPlateau", menu);
            // le bois uni, débordé vers le bas : ce qu'il découvre en montant
            RectTransform fond = NouveauBloc("Fond", plateau);
            fond.anchorMin = new Vector2(0f, -DecorsDeScene.MenuPlus.Bande - 0.1f); fond.anchorMax = new Vector2(1f, haut);
            fond.offsetMin = fond.offsetMax = Vector2.zero;
            Peindre(fond, null, CouleurCss("#2b120c"));

            RectTransform bois = NouveauBloc("MenuPlusBois", plateau);
            bois.anchorMin = new Vector2(0f, haut); bois.anchorMax = new Vector2(1f, haut); bois.pivot = new Vector2(0.5f, 1f);
            bois.anchoredPosition = new Vector2(0f, -Pm(6f)); bois.sizeDelta = new Vector2(0f, Pm(18f));
            Peindre(bois, ProceduralUI.DegradeLineaire(180f, new[] { (0f, CouleurCss("#5a2e16")), (1f, CouleurCss("#3a1c0e")) },
                Pm(EchelleMaquette.LargeurEcransBrennar6), Pm(18f)), Color.white);

            RectTransform lumiere = NouveauBloc("MenuPlusLumiere", plateau);
            lumiere.anchorMin = Vector2.zero; lumiere.anchorMax = new Vector2(1f, haut);
            lumiere.offsetMin = Vector2.zero; lumiere.offsetMax = new Vector2(0f, -Pm(6f));
            Peindre(lumiere, ProceduralUI.LueurRadiale(0.78f, 0f, 0.7f * 0.7f, 0.55f * 0.7f, CouleurCss("#e8c87a", 0x33 / 255f),
                CouleurCss("#2b120c")), Color.white);

            RectTransform lisere = NouveauBloc("MenuPlusLisere", plateau);
            lisere.anchorMin = new Vector2(0f, haut); lisere.anchorMax = new Vector2(1f, haut);
            lisere.pivot = new Vector2(0.5f, 1f);
            lisere.sizeDelta = new Vector2(0f, Pm(6f));
            Filets.Poser(lisere, bordBureau);
            return plateau;
        }

        /// <summary>La tête du bureau : le sous-main (sous les rangées), la plaque de laiton et son titre, la lampe de banquier,
        /// par-dessus. Rend la plaque : son titre change avec la semaine.</summary>
        private PlaqueDuBureau ConstruireTeteDuBureau(Transform contenu, float hauteurSousLaTete, SpecFilet[] bordPlaque, SpecFilet[] bordSousMain)
        {
            const float ecartCss = 8f, retraitCss = 5.4f;   // `.plaque-bureau{margin:0 0 8px}`, puis le haut du sous-main avant son 1er titre (60 px mesurés)
            const float margeCss = 18f;                     // `.bureau{border-top:6px;padding:12px}` au-dessus de la plaque
            float hauteur = Pm(margeCss + HauteurPlaqueCss + ecartCss + retraitCss);
            RectTransform tete = NouveauBloc("MenuPlusBureau", contenu);
            AddLayoutElementLocal(tete.gameObject, hauteur);
            // Fenêtre trop basse (paysage, 4:3) : la tête se replie, sinon le premier papier n'est pas entier à l'ouverture.
            contenu.parent.gameObject.AddComponent<RepliDeLaTete>().Lier(tete.gameObject, (1f - DecorsDeScene.MenuPlus.Bande),
                hauteur + Pm(HauteurTitrePlusCss + 2f * 5f + HauteurEntreeCss(GroupesPlus()[0].ids[0]) + 11f));

            // `.sous-main` : bords à 9 px CSS de l'écran (la pile est rentrée de 19).
            RectTransform sm = NouveauBloc("MenuPlusSousMain", tete);
            sm.anchorMin = new Vector2(0f, 1f); sm.anchorMax = Vector2.one; sm.pivot = new Vector2(0.5f, 1f);
            float hSousMain = Pm(retraitCss) + hauteurSousLaTete;
            sm.offsetMin = new Vector2(-Pm(10f), -Pm(margeCss + HauteurPlaqueCss + ecartCss) - hSousMain);
            sm.offsetMax = new Vector2(Pm(10f), -Pm(margeCss + HauteurPlaqueCss + ecartCss));
            RectTransform cuir = Etire("Cuir", sm);
            Peindre(cuir, ProceduralUI.RoundedRectMask(Pmi(8f)), CouleurCss("#2e120f"), Image.Type.Sliced);
            cuir.gameObject.AddComponent<Mask>().showMaskGraphic = true;
            // `radial-gradient(120% 90% at 50% 0%,#4a1f1a,#2e120f 70%)` sur un sous-main haut d'un écran (452 px CSS), pas de la liste entière.
            float ry = 0.9f * Mathf.Min(1f, Pm(452f) / hSousMain);
            Peindre(Etire("Lueur", cuir), ProceduralUI.DegradeRadial(0.5f, 0f, 1.2f, ry,
                new[] { (0f, CouleurCss("#4a1f1a")), (0.7f, CouleurCss("#2e120f")) }), Color.white);
            // `inset 0 0 0 5px #8a3a2a66` : le second trait, à 6 px CSS du bord extérieur.
            Color trait = ProceduralUI.CouleurPourMelangeLineaire(CouleurCss("#8a3a2a"), CouleurCss("#2e120f"), 0.4f, out _);
            Peindre(Etire("Filet", sm, -Pm(6f)), ProceduralUI.RoundedRectOutline(Pmi(3f), Pmi(1f), trait), Color.white, Image.Type.Sliced);
            Filets.Poser(Etire("Cadre", sm), bordSousMain);

            Vector2 taillePlaque = new Vector2(Pm(LargeurPlaqueCss), Pm(HauteurPlaqueCss));
            RectTransform plaque = BlocFixe("MenuPlusPlaque", tete, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -Pm(margeCss)), taillePlaque);
            Ombrer(plaque, 5f, 2f, 0.67f, CouleurCss("#2b120c"));
            RectTransform laiton = Etire("Laiton", plaque);
            Peindre(laiton, ProceduralUI.RoundedRectMask(Pmi(3f)), Color.white, Image.Type.Sliced);   // `border-radius:3px`
            laiton.gameObject.AddComponent<Mask>().showMaskGraphic = false;
            Peindre(Etire("Degrade", laiton), ProceduralUI.DegradeLineaire(180f,
                new[] { (0f, CouleurCss("#e8c87a")), (0.6f, DesignTokens.Current.hudHairlineGold), (1f, CouleurCss("#8a6a22")) },
                taillePlaque.x, taillePlaque.y), Color.white);
            Filets.Poser(Etire("Cadre", plaque), bordPlaque);
            TextMeshProUGUI titre = NouveauTexte("Texte", plaque, DesignTokens.Current.hudSerifFont,
                CorpsPlaqueCss, CorpsMiniPlaqueCss, CouleurCss("#3a2a0a"), TextAlignmentOptions.Midline);
            titre.fontStyle = FontStyles.Bold | FontStyles.UpperCase;
            titre.characterSpacing = 26f;   // `.26em`
            PlaqueDuBureau laPlaque = tete.gameObject.AddComponent<PlaqueDuBureau>();
            laPlaque.Lier(plaque, titre, taillePlaque.x, Pm(MargeTexteDeLaPlaqueCss), Pm(10f));
            laPlaque.Dire(MenuPlusAttentes.TitreDeLaPlaque(null));

            // `.lampe-banquier{right:22px;top:-46px;width:86px;height:60px}` : 58 px CSS au-dessus de la plaque, dans la bande de scène.
            RectTransform lampe = BlocFixe("MenuPlusLampe", tete, Vector2.one, Vector2.one, new Vector2(-Pm(3f), Pm(58f - margeCss)),
                new Vector2(Pm(86f), Pm(60f)));
            RectTransform pied = BlocFixe("Pied", lampe, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -Pm(26f)),
                new Vector2(Pm(6f), Pm(36f)));
            Peindre(pied, ProceduralUI.DegradeLineaire(90f,
                new[] { (0f, CouleurCss("#8a6a22")), (0.5f, CouleurCss("#e8c87a")), (1f, CouleurCss("#8a6a22")) },
                pied.sizeDelta.x, pied.sizeDelta.y, 16), Color.white);
            RectTransform abatJour = BlocFixe("AbatJour", lampe, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), Vector2.zero,
                new Vector2(Pm(86f), Pm(30f)));
            // Dôme : rayons CSS 43/43/6/6 ramenés à la hauteur de 30. La forme est d'or, le vert la couvre sauf 3 px en bas (`inset 0 -3px`).
            Peindre(abatJour, ProceduralUI.Polygone(344, 120, ContourDeLAbatJour(344f, 120f, 105f, 15f), CouleurCss("#e8c87a")), Color.white);
            abatJour.gameObject.AddComponent<Mask>().showMaskGraphic = true;
            RectTransform vert = Etire("Vert", abatJour);
            vert.offsetMin = new Vector2(0f, Pm(3f));
            vert.gameObject.AddComponent<VerticalGradientImage>().SetColors(CouleurCss("#2f7a4a"), CouleurCss("#14472a"));
            vert.GetComponent<VerticalGradientImage>().raycastTarget = false;
            return laPlaque;
        }

        /// <summary>La plaque prend la largeur de son titre et ses marges : jamais sous <see cref="LargeurPlaqueCss"/>, jamais au-delà
        /// du sous-main (là, le titre rétrécit). La largeur du sous-main n'est connue qu'après la mise en page : d'où le rappel.</summary>
        private sealed class PlaqueDuBureau : MonoBehaviour
        {
            private RectTransform plaque;
            private TextMeshProUGUI titre;
            private float minimum, marge, debordDuSousMain;

            public void Lier(RectTransform p, TextMeshProUGUI t, float largeurMinimale, float margeDuTitre, float debord)
            { plaque = p; titre = t; minimum = largeurMinimale; marge = margeDuTitre; debordDuSousMain = debord; }

            public void Dire(string texte) { titre.text = texte; Ajuster(); }

            private void OnRectTransformDimensionsChange() => Ajuster();

            private void Ajuster()
            {
                if (titre == null) return;
                float voulue = Mathf.Max(minimum, Mathf.Ceil(titre.GetPreferredValues(titre.text).x) + 2f * marge);
                float tete = ((RectTransform)transform).rect.width;
                if (tete > 0f) voulue = Mathf.Min(voulue, tete + 2f * debordDuSousMain);
                plaque.sizeDelta = new Vector2(voulue, plaque.sizeDelta.y);
                titre.rectTransform.offsetMin = new Vector2(marge, 0f);
                titre.rectTransform.offsetMax = new Vector2(-marge, 0f);
            }
        }

        /// <summary>Un texte d'une seule ligne, qui rétrécit jusqu'à sa borne basse et ne capte aucun appui.</summary>
        private static TextMeshProUGUI NouveauTexte(string nom, Transform parent, TMP_FontAsset police, float corpsCss, float miniCss,
            Color couleur, TextAlignmentOptions alignement)
        {
            RectTransform rt = Etire(nom, parent);
            TextMeshProUGUI t = rt.gameObject.AddComponent<TextMeshProUGUI>();
            t.font = police;
            t.color = couleur;
            t.alignment = alignement;
            t.raycastTarget = false;
            UneLigne(t, corpsCss, miniCss);
            return t;
        }

        private static void UneLigne(TextMeshProUGUI t, float corpsCss, float miniCss)
        {
            t.textWrappingMode = TextWrappingModes.NoWrap;
            t.overflowMode = TextOverflowModes.Overflow;
            t.fontSizeMax = Pm(corpsCss);
            t.fontSizeMin = Pm(miniCss);
            t.enableAutoSizing = true;
        }

        private sealed class RepliDeLaTete : MonoBehaviour
        {
            private GameObject tete;
            private float part, requis;

            public void Lier(GameObject t, float partSousLaBande, float hauteurRequise) { tete = t; part = partSousLaBande; requis = hauteurRequise; }

            private void LateUpdate()
            {
                if (tete == null) return;
                bool tient = ((RectTransform)transform).rect.height * part >= requis;
                if (tete.activeSelf != tient) tete.SetActive(tient);
            }
        }

        private static List<Vector2> ContourDeLAbatJour(float l, float h, float rHaut, float rBas)
        {
            var pts = new List<Vector2>();
            AjouterArc(pts, rHaut, rHaut, rHaut, 180f, 270f);
            AjouterArc(pts, l - rHaut, rHaut, rHaut, 270f, 360f);
            AjouterArc(pts, l - rBas, h - rBas, rBas, 0f, 90f);
            AjouterArc(pts, rBas, h - rBas, rBas, 90f, 180f);
            return pts;
        }

        /// <summary>Un arc en convention SVG (y descend, angles horaires).</summary>
        private static void AjouterArc(List<Vector2> pts, float cx, float cy, float r, float de, float a)
        {
            const int pas = 16;
            for (int i = 0; i <= pas; i++)
            {
                float t = Mathf.Lerp(de, a, i / (float)pas) * Mathf.Deg2Rad;
                pts.Add(new Vector2(cx + r * Mathf.Cos(t), cy + r * Mathf.Sin(t)));
            }
        }

        private static List<Vector2> Traits(params float[] xy)
        {
            var pts = new List<Vector2>();
            for (int i = 0; i + 1 < xy.Length; i += 2) pts.Add(new Vector2(xy[i], xy[i + 1]));
            return pts;
        }

        private static List<Vector2> Rond(float cx, float cy, float r, float de = 0f, float a = 360f)
        {
            var pts = new List<Vector2>();
            AjouterArc(pts, cx, cy, r, de, a);
            return pts;
        }

        /// <summary>Le picto d'une entrée, tracé de la maquette (boîte 24 × 24). SEULES les entrées qui y ont un homologue en ont un ;
        /// les autres n'ont pas de picto (aucun dessin inventé).</summary>
        private static List<Vector2>[] PictoDuMenu(string idStable)
        {
            switch (idStable)
            {
                case "la_revue_du_jour": return new[] { Traits(6, 4, 6, 20), Traits(6, 4, 17, 4, 14, 8, 17, 12, 6, 12) };
                case "les_ordres_du_soir": return new[] { Traits(5, 7, 19, 7), Traits(5, 12, 19, 12), Traits(5, 17, 19, 17) };
                case "ce_que_vous_avez_confie": return new[] { Traits(4, 6, 20, 6, 20, 18, 4, 18, 4, 6), Traits(4, 6, 12, 12, 20, 6) };
                case "la_semaine": return new[] { Rond(12, 18, 8, 180f, 360f), Traits(12, 18, 16, 12), Rond(12, 18, 1.5f) };
                case "les_inspections": return new[] { Rond(11, 11, 6), Traits(16, 16, 20, 20) };
                case "le_commissariat": return new[] { Traits(4, 20, 20, 20), Traits(6, 20, 6, 9, 12, 5, 18, 9, 18, 20), Traits(10, 20, 10, 15, 14, 15, 14, 20) };
                case "les_reglages": return new[] { Traits(4, 5, 20, 5, 20, 19, 4, 19, 4, 5), Rond(12, 12, 3), Traits(12, 9, 12, 12, 14, 13) };
                default: return null;
            }
        }

        private static void Tracer(RectTransform rt, int largeur, int hauteur, float epaisseur, Color couleur, params List<Vector2>[] traits)
        {
            const float texelsParUnite = 64f / 24f;
            var mis = new List<IList<Vector2>>();
            foreach (List<Vector2> t in traits) mis.Add(t.Select(v => v * texelsParUnite).ToList());
            Peindre(rt, ProceduralUI.Chemin(largeur, hauteur, mis, epaisseur * texelsParUnite, couleur), Color.white);
        }

        /// <summary>Un objet de papier (`.objet`) : ombre, papier crème (la surface du bouton), picto rond, nom en serif, chevron.</summary>
        private Transform ConstruireEntreeDuMenu(Transform rang, string idStable, string libelle, System.Action monter, SpecFilet[] bordPicto, float inclinaison)
        {
            GameObject entree = new GameObject($"MenuPlus_{idStable}", typeof(RectTransform));
            entree.transform.SetParent(rang, false);
            LayoutElement le = entree.AddComponent<LayoutElement>();
            le.flexibleWidth = 1f;
            entree.transform.localEulerAngles = new Vector3(0f, 0f, inclinaison);

            Ombrer(entree.transform, 8f, 3f, 0.6f, CouleurCss("#35130f"));
            RectTransform papier = Etire("Papier", entree.transform);
            Image fond = Peindre(papier, ProceduralUI.RoundedRectMask(Pmi(4f)), CouleurCss("#efe4c6"), Image.Type.Sliced);
            fond.raycastTarget = true;
            papier.gameObject.AddComponent<Mask>().showMaskGraphic = true;
            // Le dégradé est la SURFACE du bouton (ce que l'œil voit, donc ce que le retour d'appui teinte) ; le papier n'en est que
            // la découpe arrondie et le receveur du geste.
            Image grain = Peindre(Etire("Degrade", papier), ProceduralUI.DegradeLineaire(170f,
                new[] { (0f, CouleurCss("#efe4c6")), (1f, CouleurCss("#dccfa9")) },   // `linear-gradient(170deg,#efe4c6,#dccfa9)`
                Pm(262f), Pm(HauteurEntreeCss(idStable))), Color.white);

            Button b = Retour.NouveauBouton(entree, grain);
            b.targetGraphic = grain;
            System.Action geste = monter;   // capture par valeur : sinon les N entrées montent la DERNIÈRE
            b.onClick.AddListener(() => MonterUneEntreeDuMenu(geste));

            Color encre = CouleurCss("#1f2a3a");
            List<Vector2>[] picto = PictoDuMenu(idStable);
            if (picto != null)
            {
                Vector2 gauche = new Vector2(0f, 0.5f);
                RectTransform rond = BlocFixe("Picto", entree.transform, gauche, gauche, new Vector2(Pm(8f), 0f), new Vector2(Pm(26f), Pm(26f)));
                Color papierClair = CouleurCss("#f7eed6");
                Peindre(rond, ProceduralUI.RadialDisc(Pmi(26f), papierClair, papierClair), Color.white);
                Filets.Poser(Etire("Cadre", rond), bordPicto);
                RectTransform dessin = BlocFixe("Dessin", rond, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero,
                    new Vector2(Pm(16f), Pm(16f)));
                Tracer(dessin, 64, 64, 1.8f, encre, picto);
            }

            RectTransform trt = Etire("Libelle", entree.transform);
            trt.offsetMin = new Vector2(Pm(BordGaucheDuTexteCss), 0f); trt.offsetMax = new Vector2(-Pm(BordDroitDuTexteCss), 0f);
            TextMeshProUGUI txt = trt.gameObject.AddComponent<TextMeshProUGUI>();
            txt.font = DesignTokens.Current.hudSerifFont;
            txt.text = libelle;
            txt.fontSize = Pm(CorpsNomCss);
            txt.fontStyle = FontStyles.Bold;
            txt.alignment = TextAlignmentOptions.MidlineLeft;
            txt.color = CouleurCss("#2b1d0e");
            txt.raycastTarget = false;

            Vector2 droite = new Vector2(1f, 0.5f);
            RectTransform chevron = BlocFixe("Chevron", entree.transform, droite, droite, new Vector2(-Pm(7.4f), -Pm(1.3f)), new Vector2(Pm(6f), Pm(10f)));
            Tracer(chevron, 24, 40, 1.9f, CouleurCss("#93402c"), Traits(2.95f, 4.1f, 6.05f, 7.5f, 2.95f, 10.9f));   // encre 12 × 21 px de la référence
            MenuPlusEntrees++;
            return entree.transform;
        }

        /// <summary>Une rangée marquée (cadres 20-21) : nom et sous-ligne centrés ensemble, compteur de laiton à gauche du chevron,
        /// liseré autour du papier. Rien de tout cela ne capte un appui : la rangée entière reste le bouton.</summary>
        private void PoserLaMarque(Transform entree, MarqueDuMenuPlus marque)
        {
            if (entree == null || marque == null) return;
            float droite = Pm(BordDroitDuTexteCss);
            if (marque.Compteur > 0) droite += PoserLeCompteur(entree, marque.Compteur, marque.Lisere == LisereDuMenu.Rouge) + Pm(8f);

            // `.nom` (11 × 1,15) puis `small` (1 + 7,6 × 1,25), centrés ensemble ; les boîtes sont plus hautes que leurs lignes, sinon
            // c'est la hauteur qui ferait rétrécir le texte.
            TextMeshProUGUI nom = entree.Find("Libelle").GetComponent<TextMeshProUGUI>();
            UneLigne(nom, CorpsNomCss, CorpsMiniNomCss);
            PoserSurSaLigne(nom.rectTransform, 5.25f, 15f, droite);
            TextMeshProUGUI sous = NouveauTexte("SousLigne", entree, DesignTokens.Current.primaryFont, CorpsSousLigneCss,
                CorpsMiniSousLigneCss, CouleurCss("#5a4629"), TextAlignmentOptions.MidlineLeft);
            sous.text = marque.Decisions ? AvecLesDecisionsEnGras(marque.SousLigne) : marque.SousLigne;
            PoserSurSaLigne(sous.rectTransform, -6.8f, 12f, droite);

            if (marque.Lisere == LisereDuMenu.Aucun) return;
            // `box-shadow:0 0 0 2px` : sous le papier opaque, qui n'en laisse voir que l'anneau ; devant l'ombre.
            RectTransform lisere = Etire("Lisere", entree, Pm(2f));
            Color teinte = CouleurCss("#e8c87a");
            if (marque.Lisere == LisereDuMenu.Rouge) teinte = CouleurCss("#e0402a");
            Peindre(lisere, ProceduralUI.RoundedRectMask(Pmi(4f + 2f)), teinte, Image.Type.Sliced);
            lisere.SetSiblingIndex(entree.Find("Papier").GetSiblingIndex());
        }

        private static void PoserSurSaLigne(RectTransform rt, float centreCss, float hauteurCss, float droite)
        {
            rt.anchorMin = new Vector2(0f, 0.5f); rt.anchorMax = new Vector2(1f, 0.5f);
            rt.offsetMin = new Vector2(Pm(BordGaucheDuTexteCss), Pm(centreCss - hauteurCss / 2f));
            rt.offsetMax = new Vector2(-droite, Pm(centreCss + hauteurCss / 2f));
        }

        /// <summary>`.objet small b` : ce qui suit le premier « : » est en gras, à l'encre rouge.</summary>
        private static string AvecLesDecisionsEnGras(string sousLigne)
        {
            int i = sousLigne.IndexOf(':');
            if (i < 0) return sousLigne;
            i++;
            while (i < sousLigne.Length && char.IsWhiteSpace(sousLigne[i])) i++;
            return sousLigne.Substring(0, i) + "<b><color=#93402c>" + sousLigne.Substring(i) + "</color></b>";
        }

        /// <summary>`.tag-laiton` (et `.objet.alerte .tag-laiton`), à gauche du chevron. Rend sa largeur, celle de son chiffre.</summary>
        private float PoserLeCompteur(Transform entree, int n, bool alerte)
        {
            Vector2 aDroite = new Vector2(1f, 0.5f);
            RectTransform tag = BlocFixe("Compteur", entree, aDroite, aDroite, new Vector2(-Pm(BordDroitDuTexteCss), 0f), Vector2.zero);
            Color haut = CouleurCss("#e8c87a"), bas = DesignTokens.Current.hudHairlineGold, encre = CouleurCss("#2b1d0e");
            SpecFilet[] bord = DecorsDeScene.Filets.MenuPlus.TagLaiton;
            if (alerte)
            {
                haut = CouleurCss("#e0402a"); bas = CouleurCss("#8a2a18"); encre = CouleurCss("#ffe9e2");
                bord = DecorsDeScene.Filets.MenuPlus.TagLaiton_2;
            }
            Ombrer(tag, 3f, 1f, 0x88 / 255f, CouleurCss("#e6d8b6"));   // `0 1px 3px #0008`, sur le papier
            RectTransform laiton = Etire("Laiton", tag);
            Peindre(laiton, ProceduralUI.RoundedRectMask(Pmi(3f)), Color.white, Image.Type.Sliced);
            laiton.gameObject.AddComponent<Mask>().showMaskGraphic = false;
            RectTransform degrade = Etire("Degrade", laiton);
            RectTransform reflet = Etire("Reflet", laiton);   // `inset 0 1px 0 #fff6`, sous la bordure d'un px
            reflet.anchorMin = new Vector2(0f, 1f);
            reflet.offsetMin = new Vector2(0f, -Pm(2f)); reflet.offsetMax = new Vector2(0f, -Pm(1f));
            Peindre(reflet, null, ProceduralUI.CouleurPourMelangeLineaire(Color.white, haut, 0x66 / 255f, out _));
            Filets.Poser(Etire("Cadre", tag), bord);
            TextMeshProUGUI chiffre = NouveauTexte("Chiffre", tag, DesignTokens.Current.hudSerifFont, CorpsNomCss, CorpsMiniNomCss,
                encre, TextAlignmentOptions.Midline);
            chiffre.fontStyle = FontStyles.Bold;
            chiffre.text = n.ToString(System.Globalization.CultureInfo.InvariantCulture);
            // `padding:2px 7px` et 1 px de bordure.
            tag.sizeDelta = new Vector2(Mathf.Ceil(chiffre.GetPreferredValues(chiffre.text).x) + Pm(2f * (7f + 1f)), Pm(18.8f));
            Peindre(degrade, ProceduralUI.DegradeLineaire(180f, new[] { (0f, haut), (1f, bas) }, tag.sizeDelta.x, tag.sizeDelta.y),
                Color.white);
            return tag.sizeDelta.x;
        }

        /// <summary>G5 — les cinq groupes du menu Plus (maquette atelier 7380e10, table 60), par `idStable` de `DestinationsPlus`.
        /// Chaque entrée de la table est dans UN groupe exactement (garde `RetourSerie6.G5_*`).</summary>
        private (string idGroupe, string titre, string[] ids)[] GroupesPlus() => new (string, string, string[])[]
        {
            ("vos_journees", MafiaCleanCity.I18n.Libelle.De("plus", "groupe", "Vos journées"),
                new[] { "la_revue_du_jour", "les_ordres_du_soir", "ce_que_vous_avez_confie", "la_semaine" }),
            ("vos_affaires", MafiaCleanCity.I18n.Libelle.De("plus", "groupe", "Vos affaires"),
                new[] { "la_chaine_d_appro", "la_distribution", "la_vente", "le_marche", "raser_un_site" }),
            ("ce_qui_se_dit", MafiaCleanCity.I18n.Libelle.De("plus", "groupe", "Ce qui se dit"),
                new[] { "le_journal_la_rue", "la_reputation", "le_conflit" }),
            ("ce_qui_vous_guette", MafiaCleanCity.I18n.Libelle.De("plus", "groupe", "Ce qui vous guette"),
                new[] { "la_loi", "les_inspections", "le_commissariat", "le_dossier" }),
            ("vous", MafiaCleanCity.I18n.Libelle.De("plus", "groupe", "Vous"),
                new[] { "l_horizon_des_possibles", "votre_profil", "la_vitrine", "la_premiere_fois", "les_reglages" }),
        };

        /// <summary>Crochet de test (G5) : les `idStable` des groupes, dans l'ordre, et ceux de la table des destinations.</summary>
        public (string[] groupes, string[] destinations) IdsDuMenuPlusPourTest() =>
            (GroupesPlus().SelectMany(g => g.ids).ToArray(), DestinationsPlus().Select(d => d.idStable).ToArray());

        /// <summary>Nombre d'entrées réellement construites au dernier montage du menu « Plus ».
        /// Crochet de test : une garde qui ne lit que « le menu existe » resterait verte sur un
        /// menu VIDE — le monde dégénéré exact d'une table de destinations mal remplie.</summary>
        public int MenuPlusEntrees { get; private set; }

        private void MountTenant<T>() where T : MonoBehaviour, IShellTenant
        {
            // ⛔⛔⛔ MESURÉ SUR CAPTURE LE 2026-09-06 — LES VINGT-ET-UNE DESTINATIONS DU MENU
            //    « PLUS » SE DESSINAIENT PAR-DESSUS LE MENU. La planche de ⑯ montre l'écran rendu
            //    et, DERRIÈRE lui, la liste entière : LA RÉPUTATION, LA REVUE DU JOUR, LA VENTE…
            //    Cause : `ActivateTab` démonte AVANT d'appeler cette méthode, mais une entrée du
            //    menu l'appelle DIRECTEMENT (`() => MountTenant<X>()`), et rien ne démontait alors.
            //    ⇒ Le démontage vivait chez UN appelant sur deux. Le remettre ici le rend vrai pour
            //      TOUS — y compris le vingt-deuxième écran que personne n'a encore écrit.
            //    ⚠️ Et aucune garde ne pouvait le voir : le parcours du menu rouvre `Tab.More` entre
            //      deux clics (donc il passe par `ActivateTab`, qui démonte), `MountedTenantType`
            //      était correctement renseigné, l'ordre de fratrie était bon — le locataire EST le
            //      dernier enfant, il se dessine simplement sur un fond qui n'aurait pas dû exister.
            //      *Toutes les grandeurs mesurées étaient justes ; celle qui manquait est le NOMBRE
            //      d'enfants de `ContentSlot`.* C'est une capture regardée qui l'a trouvée, pas un
            //      test — d'où la falsifiable structurelle posée avec ce correctif.
            //    Appelé deux fois sur le chemin des onglets (`ActivateTab` puis ici) : le second
            //    passage est un no-op — `ContentSlot` est déjà vide et la référence déjà nulle.
            UnmountCurrentTenant();
            T tenant = ConstruireLocataire<T>(out GameObject host);
            MountedTenantGameObject = host;
            MountedTenantType = typeof(T);
            AnimerEntreeDeLOnglet();   // L1 : shell.entree
        }

        /// <summary>`IShellNavigator` (item 0.4, charpente-item0-4-design.md §2.1/§2.2) — monte `T`
        /// en surimpression, PAR CE SHELL : mêmes 4 gestes que `MountTenant<T>`/`EnterDistrict`, via
        /// `ConstruireLocataire`, rien de plus. « En surimpression » n'est pas de la décoration :
        /// c'est la sémantique EXACTE d'aujourd'hui pour les deux appelants visés
        /// (`DashboardController.OpenNav`, `ExceptionQueueController.OpenDetail`) — un écran ouvert
        /// PAR-DESSUS le locataire courant, SANS le détruire (le détail d'exception doit retrouver
        /// sa file encore vivante au retour). `MountedTenantGameObject`/`MountedTenantType` restent
        /// donc INTOUCHÉS ici : 6 assertions existantes d'`AppShellPlayModeTests` les lisent avec
        /// le sens précis « ce que l'ONGLET courant a monté ».</summary>
        /// <summary>⛔ MESURÉ 2026-09-02 — LE SENTINELLE D'ACQUISITION OBSERVAIT LA MAUVAISE
        /// GRANDEUR. Les deux montages forcés d'`Empire` en fin d'acquisition asynchrone sont gardés
        /// par <c>CurrentTab == (Tab)(-1)</c> : « personne n'a encore navigué ». La garde est juste
        /// pour un joueur qui change d'ONGLET — et aveugle à un joueur qui ouvre une SURIMPRESSION,
        /// parce que ce chemin-ci ne touche jamais <c>CurrentTab</c>. Résultat : un écran ouvert par
        /// un geste (⑨ via « voir tout », ⑯ idem) pendant les 2 à 4 allers-retours de l'acquisition
        /// est écrasé par le montage d'`Empire` quelques frames plus tard — `UnmountCurrentTenant`
        /// vidant tout `ContentSlot`, ce qui est son contrat et n'est PAS le défaut.
        /// ⇒ *Durcir la garde n'aurait rien donné : elle mesurait la navigation par ONGLET quand la
        /// propriété en jeu est « quelque chose a-t-il été monté ». Une autre force sur la même
        /// grandeur ne peut pas atteindre un défaut qui vit dans une autre grandeur.*
        /// ⇒ Ce chemin déclare donc son propre montage, et le sentinel lit les DEUX.</summary>
        public T MonterLocataireEnSurimpression<T>() where T : MonoBehaviour, IShellTenant
        {
            UneSurimpressionAEteMontee = true;
            // ⛔⛔ UN COMPTEUR EN PLUS DU BOOLÉEN, et ce n'est pas une redondance (2026-09-02).
            //    Le booléen répond « une surimpression a-t-elle été montée DEPUIS LE DÉBUT ? ».
            //    `AcquireSessionThenActivateHome` a besoin d'une AUTRE question : « une surimpression
            //    a-t-elle été montée DEPUIS LA MIENNE ? » — et le booléen ne peut pas y répondre,
            //    puisque c'est le shell lui-même qui vient de le mettre à vrai en montant l'Accueil.
            //    *Un drapeau déjà armé ne discrimine plus rien ; seule une GÉNÉRATION le peut.*
            SurimpressionsMontees++;
            return ConstruireLocataire<T>(out _);
        }

        /// <summary>㉕ — monte le tutoriel en surimpression (au-dessus de l'Accueil), lui pose l'état déjà lu (D3-bis) et le rappel de
        /// fermeture (D4). ⛔ Détruire le host est sûr ICI : l'écran vit tout entier sur son propre GameObject (contrairement à
        /// `DashboardController`, qui parente son fond sous `ContentSlot`). Aucun compteur décrémenté : l'Accueil reste ouvert dessous.</summary>
        private void MonterLeTutorielAuto(TutorielData etat)
        {
            TutorialScreenController ctrl = MonterLocataireEnSurimpression<TutorialScreenController>();
            GameObject host = ctrl.gameObject;
            ctrl.PoserSurLAccueil();
            ctrl.PoserEtatServi(etat);
            ctrl.ALaFermeture = () => { if (host != null) Destroy(host); };
            OuverturesAutoDuTutoriel++;
            tutorielAuto = host;
            rangDuTutorielAuto = SurimpressionsMontees;   // APRÈS le montage, qui l'a incrémenté
        }

        private GameObject tutorielAuto;
        private int rangDuTutorielAuto;

        /// <summary>Test hook (patron `SurimpressionsMontees`) : nombre d'ouvertures automatiques du tutoriel au lancement.</summary>
        public int OuverturesAutoDuTutoriel { get; private set; }
        /// <summary>㉕ — la source de l'état du tutoriel au lancement. Null ⇒ la source réseau ; un test pose la sienne (hors réseau).</summary>
        public ISourceDuTutoriel SourceDuTutorielPourTest;

        /// <summary>①-0 (additif, 2026-09-23) — la fiche opérationnelle d'un bâtiment, AVEC ce bâtiment (`IOuvreurDeFicheOperationnelle`).
        /// La fiche de ① y passe pour AMÉLIORER ; c'est le seul geste qui monte la fiche opérationnelle (le bouton « La fiche » de
        /// l'Accueil, qui la montait vide, est retiré — ruling A du 25/08).</summary>
        // ───────────────────────────────────────────── ⑲ « Fermer le coffre » (23/09, décision f2)
        // Aucune maquette ne dessine l'entrée (atelier : séries 1 à 6 balayées). Forme minimale : après une sortie CONFIRMÉE
        // (`signed_out: true`), le shell démonte ses locataires, dit « Le coffre est fermé. » et n'offre qu'UN geste, « Rouvrir le
        // coffre », qui REJOUE le chemin du lancement tel quel (`AcquireSessionThenActivateHome` : même source d'identité, puis
        // `session/open`, puis l'Accueil). Aucun écran de saisie inventé.
        // ⛔ GARDE DE VALEUR : entre les deux, AUCUN appel authentifié — le jeton est oublié, aucun locataire ne vit, et la barre
        //    d'onglets est éteinte (un onglet monterait un locataire qui, sans jeton, signerait lui-même : `IShellTenant`).
        //    La barre du haut est masquée : elle porterait l'argent et le jour de la session fermée.

        /// <summary>Vrai tant que le coffre est fermé (entre la sortie et le geste).</summary>
        public bool CoffreFermeAffiche { get; private set; }
        /// <summary>Garde : le jeton de la session FERMÉE — le jeton rouvert doit en différer.</summary>
        public string JetonAvantFermeture { get; private set; }
        private bool relanceApresFermeture;
        private GameObject panneauCoffreFerme;

        public void CoffreFerme()
        {
            EnsureInitialized();
            if (CoffreFermeAffiche) return;               // un second appel oublierait le jeton d'avant et rebâtirait le panneau, catalogue rendu
            RetirerLEcranDEchec();                        // une déconnexion peut être en vol quand l'écran d'échec arrive
            JetonAvantFermeture = Token;
            retourDu = remonteeDue = false;               // la dette de la session fermée ne passe pas à la suivante
            OublierLaSession();
            if (TopBar != null) TopBar.SetLeadingAction(TopBarController.LeadingAction.None, null);
            ActiverBarreDOnglets(false);
            AfficherBarreDuHaut(false);
            CoffreFermeAffiche = true;

            panneauCoffreFerme = new GameObject("CoffreFerme", typeof(RectTransform));
            panneauCoffreFerme.transform.SetParent(ContentSlot, false);
            var rt = (RectTransform)panneauCoffreFerme.transform;
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
            Image voile = panneauCoffreFerme.AddComponent<Image>();
            voile.color = DesignTokens.Current.surfaceBase;
            VerticalLayoutGroup v = panneauCoffreFerme.AddComponent<VerticalLayoutGroup>();
            v.childAlignment = TextAnchor.MiddleCenter;
            v.spacing = 24f;
            v.padding = new RectOffset(48, 48, 0, 0);
            v.childControlWidth = true; v.childControlHeight = true;
            v.childForceExpandWidth = false; v.childForceExpandHeight = false;
            TexteDuCoffre("Phrase", MafiaCleanCity.I18n.Libelle.De("reglages", "bloc", "Le coffre est fermé."), 44f,
                          DesignTokens.Current.hudCremeSecondary);
            TexteDuCoffre("PartieGardee", MafiaCleanCity.I18n.Libelle.Gabarit("reglages.bloc.deconnecte_partie_gardee",
                              "La session est fermée. Votre partie est gardée sur cet appareil\u00A0: rouvrir le coffre la reprend."),
                          32f, DesignTokens.Current.hudCremeSecondary).enableWordWrapping = true;
            GameObject geste = new GameObject("RouvrirLeCoffre", typeof(RectTransform));
            geste.transform.SetParent(panneauCoffreFerme.transform, false);
            Image cadre = geste.AddComponent<Image>();
            cadre.sprite = ProceduralUI.RoundedRectOutline(36, 4f, DesignTokens.Current.hudMoneyUnderlineGold);
            cadre.type = Image.Type.Sliced;
            HorizontalLayoutGroup h = geste.AddComponent<HorizontalLayoutGroup>();
            h.padding = new RectOffset(48, 48, 24, 24);
            h.childControlWidth = true; h.childControlHeight = true;
            // Sans ces deux faux, le groupe se déclare FLEXIBLE : le bouton prenait tout l'écran et poussait la phrase sous le bandeau.
            h.childForceExpandWidth = false; h.childForceExpandHeight = false;
            TextMeshProUGUI l = TexteDuCoffre("L", MafiaCleanCity.I18n.Libelle.De("reglages", "bloc", "Rouvrir le coffre"), 36f,
                                              DesignTokens.Current.hudMoneyUnderlineGold, geste.transform);
            l.fontStyle = FontStyles.UpperCase;
            l.characterSpacing = 10f;
            Button b = Retour.NouveauBouton(geste);
            b.targetGraphic = cadre;
            b.onClick.AddListener(RouvrirLeCoffre);
            // ⛔ EN DERNIER : le panneau ci-dessus est bâti dans la langue du joueur SORTANT. Puis le catalogue est rendu — le processus
            // survit à la déconnexion, un second compte hériterait sinon de la langue du premier.
            MafiaCleanCity.I18n.I18nCatalog.Oublier();
            MafiaCleanCity.I18n.I18nCatalog.LocaleVoulue = "en";
        }

        /// <summary>« Rouvrir le coffre » : le lancement REJOUÉ tel quel. Le jeton obtenu est NEUF (différent de `JetonAvantFermeture`).</summary>
        public void RouvrirLeCoffre()
        {
            if (!CoffreFermeAffiche) return;
            CoffreFermeAffiche = false;
            if (panneauCoffreFerme != null) { panneauCoffreFerme.transform.SetParent(null, false); Destroy(panneauCoffreFerme); }
            panneauCoffreFerme = null;
            ActiverBarreDOnglets(true);
            AfficherBarreDuHaut(true);                    // AVANT la relance : rendue même si elle échoue
            relanceApresFermeture = true;
            premierMontageFait = false;   // L1 : la relance après fermeture est un cold-open (F4) — son premier onglet ne s'anime pas
            StartCoroutine(AcquireSessionThenActivateHome());
        }

        private void ActiverBarreDOnglets(bool active)
        {
            if (TabBarRoot == null) return;
            CanvasGroup g = TabBarRoot.GetComponent<CanvasGroup>();
            if (g == null) g = TabBarRoot.gameObject.AddComponent<CanvasGroup>();
            g.interactable = active;
            g.blocksRaycasts = active;
        }

        private void AfficherBarreDuHaut(bool visible)
        {
            if (TopBarSlot == null) return;
            CanvasGroup g = TopBarSlot.GetComponent<CanvasGroup>();
            if (g == null) g = TopBarSlot.gameObject.AddComponent<CanvasGroup>();
            g.alpha = visible ? 1f : 0f;
            g.interactable = visible;
            g.blocksRaycasts = visible;
        }

        private TextMeshProUGUI TexteDuCoffre(string nom, string texte, float taille, Color couleur, Transform parent = null)
        {
            var go = new GameObject(nom, typeof(RectTransform));
            go.transform.SetParent(parent != null ? parent : panneauCoffreFerme.transform, false);
            TextMeshProUGUI t = go.AddComponent<TextMeshProUGUI>();
            t.font = DesignTokens.Current.hudSerifFont;
            t.text = texte;
            t.fontSize = taille;
            t.color = couleur;
            t.alignment = TextAlignmentOptions.Center;
            t.raycastTarget = false;
            return t;
        }

        public bool OuvrirFicheOperationnelle(string buildingId) =>
            OuvertureFicheOperationnelle.Ouvrir(this, buildingId) != null;

        /// <summary>Lot 2 « acheter le local de son choix » (B1) — `IAcheteurDeLocal` : le shell POSSÈDE la session (`Token`) et lance lui-même
        /// `BuildingCardClient.AcheterBatiment` ; `ActionOutcome` (Operational) est mappé vers `ResultatDAchat` (ShellContracts), le seul type qui traverse
        /// vers ① (CityMap). `fini` est appelé SUR TOUT CHEMIN : sans session, c'est un refus sans clé (l'écran dit sa phrase d'échec), jamais un silence.</summary>
        public void AcheterLocal(int blockId, string buildingTypeTarget, System.Action<ResultatDAchat> fini)
        {
            if (string.IsNullOrEmpty(Token) || blockId < 0 || string.IsNullOrEmpty(buildingTypeTarget))
            {
                fini?.Invoke(new ResultatDAchat { Reussi = false, Message = "no session or no target" });
                return;
            }
            StartCoroutine(AcheterLocalCoroutine(blockId, buildingTypeTarget, fini));
        }

        private IEnumerator AcheterLocalCoroutine(int blockId, string buildingTypeTarget, System.Action<ResultatDAchat> fini)
        {
            ActionOutcome outcome = null;
            yield return new BuildingCardClient { BaseUrl = baseUrl }.AcheterBatiment(blockId, buildingTypeTarget, Token, o => outcome = o);
            if (outcome != null && outcome.Ok) RelectureDuPortefeuille.Demander();   // l'achat vient de débiter
            fini?.Invoke(DepuisLeResultat(outcome));
        }

        /// <summary>`ActionOutcome` → `ResultatDAchat` : un succès porte l'id du bâtiment ; un refus porte la clé servie et ses variables résolues. Pur.</summary>
        public static ResultatDAchat DepuisLeResultat(ActionOutcome outcome) => new ResultatDAchat
        {
            Reussi = outcome != null && outcome.Ok,
            BuildingId = outcome != null && outcome.Ok ? outcome.ResultId : null,
            CleI18n = outcome?.CleI18n,
            Message = outcome?.Message,
            Variables = outcome?.Variables,
            DebitCents = outcome != null && outcome.Ok ? outcome.DebitCents : null,
            SoldeApresCents = outcome != null && outcome.Ok ? outcome.SoldeApresCents : null,
        };

        /// <summary>Vrai dès qu'une surimpression a été montée par un geste du joueur. Lu par le
        /// sentinel d'acquisition, qui sans lui ne voit que la navigation par onglet.</summary>
        public bool UneSurimpressionAEteMontee { get; private set; }

        /// <summary>Nombre de locataires montés EN SURIMPRESSION depuis le démarrage. Sert de
        /// GÉNÉRATION : un appelant capture la valeur, laisse passer des frames, et sait ensuite si
        /// quelqu'un d'autre a ouvert un écran entre-temps — ce qu'un booléen déjà armé ne peut pas
        /// dire. Crochet de test autant que garde de production : sans lui, « rien n'a bougé sous
        /// moi » n'est pas une propriété observable.</summary>
        public int SurimpressionsMontees { get; private set; }

        /// <summary>Nombre de locataires montés par N'IMPORTE QUEL chemin depuis le démarrage —
        /// incrémenté dans `ConstruireLocataire`, le point de passage obligé des trois monteurs.
        /// C'est la grandeur que le sentinelle d'acquisition doit lire : sa question n'est pas
        /// « une surimpression a-t-elle été montée ? » mais « quelque chose a-t-il été monté ? ».
        /// Les deux ne coïncident que tant que personne n'ajoute un quatrième chemin.</summary>
        public int MontagesEffectues { get; private set; }

        /// <summary>Item 0.5 §2 (Tools/charpente-item05-design.md) — les 4 panneaux orphelins de
        /// l'Accueil (`HighestLeverageCardController`/`ExceptionQueuePanelController`/
        /// `OrgVitalsPanelController`/`HomeChromeController`). Ce ne sont PAS des `IShellTenant`
        /// (des panneaux DANS un écran, pas des locataires) : `MountTenant<T>`/`ConstruireLocataire<T>`
        /// (tous deux `where T : IShellTenant`) ne s'appliquent pas — un `AddComponent<T>()` nu
        /// suffit, et ce shell peut le faire directement (les 4 panneaux vivent dans CET assembly,
        /// `Shell.asmdef` — mesuré, design §2 : aucun cycle).
        /// I5 (revue ⊥ v4) — 3 des 4 ne consomment AUCUNE route : la source unique est `dto`, LA
        /// réponse `session/open` que CE shell vient d'obtenir (ou `null` si l'acquisition a échoué
        /// — voir les DEUX appelants). Seul `OrgVitalsPanelController` fait ses deux propres
        /// requêtes (Heat + Cohesion, C6-F3/F4) — déclenchées ici avec le jeton du shell, jamais
        /// attendues (best-effort, comme la sonde heat de ce shell juste en dessous).
        /// Chaque panneau vit sur son PROPRE host GameObject (chacun pose sa propre
        /// `VerticalLayoutGroup` etc. directement sur `gameObject` — deux panneaux sur le même hôte
        /// entreraient en collision de composants), parenté directement sous `ContentSlot` — comme
        /// tout host de locataire, donc recyclé GRATUITEMENT par `UnmountCurrentTenant` (qui vide
        /// TOUT `ContentSlot` au prochain changement d'onglet) sans mécanisme de teardown dédié.</summary>
        /// <summary>Les bandes de l'Accueil canon, en fraction de la ZONE SÛRE (du bas du dock au haut du bandeau), MESURÉES par l'UX
        /// sur la maquette `ecrans-brennar-accueil.html` @ d4b0379 rendue dans Chromium (§I.5, instrument `mesure-maquette-accueil.js` ;
        /// écran 298×581, zone sûre 98 → 504) — transposées en pourcentages, jamais en pixels (aspects 0,51 contre 0,45) :
        ///   · la LIGNE DE FILE, juste au-dessus du dock, dans TOUS les états : 452 → 494 ⇒ (0,025 ; 0,128) ;
        ///   · la CARTE DE TÊTE (cadre 1) : 239 → 442 ⇒ (0,153 ; 0,653) ;
        ///   · « LA SUITE » (cadre 4, joueur neuf sans carte) : 201 → 442 ⇒ (0,153 ; 0,746) ;
        ///   · le CALME (cadre 0, ni carte ni file) : UN bloc 394 → 494 ⇒ (0,025 ; 0,271), mesuré par l'instrument de l'UX. Il n'y a pas
        ///     de ligne de file dans ce cadre : la tête vide (« Rien à signaler · Aucune décision en attente ») et la file vide
        ///     (« Aucune exception en attente », l'ambiance SERVIE de la table 63 v2) se TOUCHENT et couvrent ensemble ce bloc.
        /// ⛔ Corrige la « mise en page par état » du 26/09 (file seule EN HAUT) : un écart à la maquette, où la file ne remonte jamais
        ///    (mesure de l'UX, ordre de l'orchestrateur du 26/09) ; elle chevauchait aussi le bandeau. Garde : `AccueilCanonPlayModeTests`
        ///    (file au-dessus du dock et sous tout le reste, rien hors de la zone sûre, vide borné entre la tête ou la suite et la file).
        /// ⛔ LA LIGNE HAUTE (f2 08/10, ④ A du créneau groupé : la ligne à 2 cartes DÉBORDAIT — colonne « qui » voulue 208,9 u, offerte 198 u à
        ///    2400 et 139,7 u à 1920, nom et « Plusieurs attendent encore » effacés). Depuis l'atelier 0dd516e, le cadre 4 porte la RAISON et
        ///    « Plusieurs attendent encore » dans la ligne, et la ligne GRANDIT. Re-mesuré au même instrument sur master 7d88a65 (zone sûre
        ///    110 → 516, même hauteur de 406) :
        ///   · cadres 1-3 (ligne sans raison ni pluriel) : 464 → 506 ⇒ (0,025 ; 0,128), INCHANGÉ ; la carte de tête 252 → 454 ⇒ (0,153 ; 0,650) ;
        ///   · cadre 4 (raison + pluriel) : la ligne 424 → 506 ⇒ (0,025 ; 0,227) ; « LA SUITE » REMONTE avec elle, 187 → 414 ⇒ (0,251 ; 0,810).
        ///   La ligne est HAUTE quand elle porte la raison ou le pluriel (`ExceptionQueuePanelController.LigneHaute`, la règle même du rendu),
        ///   et alors la suite prend la bande du cadre 4.
        /// ⛔ L'ANCRAGE SUR LE HAUT RÉEL DE LA LIGNE (DÉCISION f2 08/10 soir ; atelier master 5240cec, cadre 5 « une carte de tête AU-DESSUS d'une
        ///    ligne de file haute », mesuré au même instrument : zone sûre 110 → 516 ; ligne 424 → 506 ⇒ (0,0246 ; 0,2266) ; tête 212 → 414 ⇒
        ///    (0,2512 ; 0,7488)). Les cinq cadres obéissent à UNE règle : ce qui est au-dessus de la ligne (la tête, la suite) commence 10 px (0,025)
        ///    au-dessus de son haut, et la tête garde sa hauteur (202 px, 0,5). La ligne, elle, change de hauteur (raison sur 1 ou 2 lignes,
        ///    pluriel ou non) : son haut n'est PLUS une constante — c'est le plus haut de sa bande MESURÉE pour son état (`BandeFile`,
        ///    `BandeFileHaute`) et de la hauteur que son contenu VEUT (`ExceptionQueuePanelController.HauteurVoulueDeLaLigne`) ; la tête et la
        ///    suite s'ANCRENT dessus (`AncrerSurLaLigne`, au montage et à chaque reconstruction par résolution). L'ancienne bande assumée
        ///    (0,252 ; 0,752) est retirée : le cadre 5 la confirme à 0,001 près, et la règle la produit.</summary>
        public static readonly (float min, float max) BandeFile = (0.025f, 0.128f),
                                                         BandeFileHaute = (0.025f, 0.227f),
                                                         BandeTete = (0.153f, 0.653f),
                                                         BandeSuite = (0.153f, 0.746f),
                                                         BandeSuiteSurLigneHaute = (0.251f, 0.810f),
                                                         BandeTeteVide = (0.128f, 0.271f);

        /// <summary>L'écart entre le haut RÉEL de la ligne de file et le bas de ce qui est au-dessus (tête, suite) : 10 px sur 406 aux cadres 1-5 (0,0246 mesuré).</summary>
        public const float MargeAuDessusDeLaLigne = 0.025f;

        /// <summary>La zone sûre DE LA MAQUETTE en u de canvas : 406 px CSS (110 → 516, l'instrument de l'UX) × 1280/300 u par px CSS = 1 732,3 u. Les bandes (`BandeFile`, `BandeFileHaute`) sont des
        /// fractions de CETTE zone-là ; sur une zone plus haute (1080×2400 : 2 275 u) la fraction étire la ligne alors que la maquette la pose à hauteur d'encre (F3, juge r6 : 388 px contre 294).</summary>
        public const float ZoneSureDeLaMaquetteU = 406f * ReferenceResolutionWidth / 300f;

        /// <summary>Le haut de la ligne de file, en fraction de la zone sûre : la bande MESURÉE pour son état (`bandeFile.max`) — mais jamais plus HAUTE, en u, que dans la maquette
        /// (F3, juge r6 08/10 : la bande est une fraction, donc à 2400 la ligne gonflait de 32 % et son contenu centré laissait ×2,9 de marge ; à 1920 la zone est de 1 707 u, sous les
        /// 1 732 de la maquette, le plafond ne mord pas et la ligne est inchangée) —, plus haut quand son contenu veut plus (`voulueU` u, sur une zone sûre de `zoneU` u) : le contenu
        /// GAGNE toujours sur le plafond. Pure.</summary>
        public static float HautDeLaLigne((float min, float max) bandeFile, float voulueU, float zoneU)
        {
            if (zoneU <= 0f) return bandeFile.max;
            float plafond = Mathf.Min(bandeFile.max, bandeFile.min + (bandeFile.max - bandeFile.min) * ZoneSureDeLaMaquetteU / zoneU);
            return Mathf.Max(plafond, bandeFile.min + voulueU / zoneU);
        }

        /// <summary>La bande de la carte de tête posée sur une ligne dont le haut est `hautDeLaLigne` : la marge, puis la hauteur de la tête des cadres (0,5),
        /// BORNÉE au haut de la zone sûre (1) — mesuré au créneau du 08/10 nuit (A12c, zone de 391 u du banc) : une ligne qui grandit (raison sur deux
        /// lignes) poussait la tête de 0,5 AU-DESSUS du bandeau (272 > 205 u). Aux résolutions de jeu (zone ≈ 1 700 u) la ligne ne grandit pas et la
        /// borne ne mord pas : la tête garde ses 0,5. Pure.</summary>
        public static (float min, float max) BandeTeteSur(float hautDeLaLigne) =>
            (hautDeLaLigne + MargeAuDessusDeLaLigne, Mathf.Min(1f, hautDeLaLigne + MargeAuDessusDeLaLigne + (BandeTete.max - BandeTete.min)));

        /// <summary>La bande de « LA SUITE » posée sur cette ligne : son bas s'ancre (la marge), son haut reste celui MESURÉ pour l'état (`haut`). Pure.</summary>
        public static (float min, float max) BandeSuiteSur(float hautDeLaLigne, float haut) =>
            (hautDeLaLigne + MargeAuDessusDeLaLigne, Mathf.Min(1f, Mathf.Max(haut, hautDeLaLigne + MargeAuDessusDeLaLigne)));

        // L'ancrage de l'Accueil COURANT : la ligne (et la bande mesurée de son état), ce qui s'y ancre (tête ou suite, et le haut mesuré de la suite).
        private ExceptionQueuePanelController ligneDeLAccueil;
        private (float min, float max) bandeDeLaLigne;
        private RectTransform teteAncree, suiteAncree;
        private float hautDeLaSuite;

        /// <summary>Ancre la tête et la suite sur le haut RÉEL de la ligne (voir `BandeFile`) : la ligne reprend la bande de son état, la mise en page
        /// est forcée (la largeur décide du retour à la ligne de la raison), la hauteur VOULUE est lue, puis la ligne grandit s'il le faut et ce qui
        /// est au-dessus se pose à la marge. Rejouée par `RebatirPanneauxAccueilPourResolutionCourante` : la hauteur voulue est en u, la zone sûre change.</summary>
        private void AncrerSurLaLigne()
        {
            if (ligneDeLAccueil == null) return;
            RectTransform ligneRt = (RectTransform)ligneDeLAccueil.transform;
            PoserBandeAccueil(ligneRt, bandeDeLaLigne.min, bandeDeLaLigne.max);
            Canvas.ForceUpdateCanvases();
            float haut = HautDeLaLigne(bandeDeLaLigne, ligneDeLAccueil.HauteurVoulueDeLaLigne(), ZoneSureHauteur());
            ReposerBandeAccueil(ligneRt, bandeDeLaLigne.min, haut);
            if (teteAncree != null) { (float min, float max) t = BandeTeteSur(haut); ReposerBandeAccueil(teteAncree, t.min, t.max); }
            if (suiteAncree != null) { (float min, float max) b = BandeSuiteSur(haut, hautDeLaSuite); ReposerBandeAccueil(suiteAncree, b.min, b.max); }
        }

        /// <summary>Pose la bande ET la mémorise pour la reconstruction (même entrée de `panneauxAccueilBandes`).</summary>
        private void ReposerBandeAccueil(RectTransform rt, float yMin, float yMax)
        {
            PoserBandeAccueil(rt, yMin, yMax);
            for (int i = 0; i < panneauxAccueilBandes.Count; i++)
                if (panneauxAccueilBandes[i].rt == rt) panneauxAccueilBandes[i] = (rt, yMin, yMax);
        }

        private void MonterPanneauxAccueil(SessionOpenDto dto)
        {
            // Défensif (jamais exercé en production — `MonterPanneauxAccueil` n'est appelée
            // qu'UNE fois par vie de shell, gardée par le sentinel `(Tab)(-1)` des deux appelants) :
            // si jamais elle l'était deux fois sur LA MÊME instance, la liste ne doit pas
            // accumuler des bandes d'un montage précédent déjà détruit.
            panneauxAccueilBandes.Clear();

            // Chaque panneau reçoit une BANDE fractionnaire distincte (sans anchors explicites, `new GameObject(nom,
            // typeof(RectTransform))` les superposerait tous dans le coin bas-gauche de `ContentSlot`).
            bool avecCarte = dto?.hl_card != null && !string.IsNullOrEmpty(dto.hl_card.card_id);
            bool avecFile = dto?.queue != null && dto.queue.Length > 0;
            // La ligne HAUTE du cadre 4 (raison ou pluriel) : la file grandit, la tête et la suite montent avec elle (voir `BandeFileHaute`).
            bool ligneHaute = ExceptionQueuePanelController.LigneHaute(dto?.queue);
            (float min, float max) bandeSuite = ligneHaute ? BandeSuiteSurLigneHaute : BandeSuite,
                                   bandeFile = ligneHaute ? BandeFileHaute : BandeFile,
                                   bandeTete = BandeTeteSur(bandeFile.max);   // provisoire : `AncrerSurLaLigne` la repose sur le haut RÉEL de la ligne
            ligneDeLAccueil = null; teteAncree = null; suiteAncree = null;
            bandeDeLaLigne = bandeFile; hautDeLaSuite = bandeSuite.max;
            if (avecCarte)
            {
                HighestLeverageCardController hlCard = NouveauPanneauAccueil<HighestLeverageCardController>("AccueilHlCard", bandeTete.min, bandeTete.max);
                teteAncree = (RectTransform)hlCard.transform;
                // ⑤ `screen_1a` — le DÉTAIL de la carte, en surimpression. L'écran existe (maquette ratifiée « ok top on garde comme
                // ça »), et sans ce fil il ne serait montable par personne : *un écran construit que rien ne monte est un écran que le
                // joueur ne voit jamais* — c'est le défaut exact qui laissait la Revue du jour invisible depuis W3.U1.
                hlCard.OnOuvrirDetail += () => MonterLeDetail();
                hlCard.OnDecisionTranchee += RelireLAccueilApresUneDecision;   // f2 08/10 nuit : plus de geste mort
                hlCard.OnNavigate += SuivreLaNavigation;                       // TD-938 (a) : l'AGIR mène à l'écran servi
                // L'APRÈS-GESTE (cadres 6-7) : ④ lève l'issue (vue d'`ApresGesteHl`), ⑤ la rend sur sa table feutre ; son « Retour à l'accueil » relit l'Accueil comme tout le reste.
                hlCard.FileEnAttente = dto.queue != null ? dto.queue.Length : 0;
                hlCard.OnApresGeste += (carte, vue) =>
                {
                    DecisionDetailScreenController detail = MonterLeDetail();
                    detail.AfficherApresGeste(carte, vue);
                };
                hlCard.SetPayload(Token, dto.hl_card, dto.structural_budget);
            }
            else
            {
                // Sans carte, une file : pas de tête vide — elle dirait « Rien à signaler » contre la file (suivi ⊥ UX §I, 26/09).
                HighestLeverageCardController calme = null;
                if (!avecFile)
                {
                    calme = NouveauPanneauAccueil<HighestLeverageCardController>("AccueilHlCard", BandeTeteVide.min, BandeTeteVide.max);
                    calme.OnOuvrirDetail += () => MonterLeDetail();
                    calme.SetPayload(Token, null, dto?.structural_budget);
                }
                // « LA SUITE » (cadre 4, table 72) : le vide du joueur neuf rempli par ses objectifs. Elle lit son état ; si une ligne est
                // vraie, elle PREND le milieu et le calme s'efface (le bloc de la maquette remplace « Rien à signaler ») ; sinon rien ne
                // change.
                LaSuitePanelController suite = NouveauPanneauAccueil<LaSuitePanelController>("AccueilLaSuite", bandeSuite.min, bandeSuite.max);
                suiteAncree = (RectTransform)suite.transform;
                HighestLeverageCardController calmeVu = calme;
                suite.Rendue += visible => { if (calmeVu != null) calmeVu.gameObject.SetActive(!visible); };
                suite.Charger(Token, SourceDeLaSuitePourTest ?? new SourceDeLaSuiteReseau { BaseUrl = baseUrl }, carteDeTete: false);
            }

            ExceptionQueuePanelController exceptions = NouveauPanneauAccueil<ExceptionQueuePanelController>("AccueilExceptionQueue", bandeFile.min, bandeFile.max);
            exceptions.PoserEnLigneDeLAccueil();
            exceptions.SetQueue(Token, dto?.queue);
            ligneDeLAccueil = exceptions;
            AncrerSurLaLigne();   // décision f2 08/10 soir : la tête et la suite sur le haut RÉEL de la ligne, plus sur une bande fixe
            // ⛔ PASSE UX 26/09 (§G P1, « deux mises en page superposées ») — les VITAUX (OrgVitals : « Friction: Light · Tension: Calm »,
            //    cohésion) et le CHROME (HomeChrome : bandeau de chaufferie, raccourcis, machine à 5 états « [LoadingState] ») ne sont plus
            //    montés sur l'Accueil : le canon ④ n'a qu'une zone de tête et la ligne de file. Leurs contrôleurs restent (tests W3U1) ; « La
            //    revue du jour » reste joignable par le menu Plus, l'ardoise par la ligne de file et le bandeau.
        }

        private T NouveauPanneauAccueil<T>(string nom, float yMin, float yMax) where T : Component
        {
            GameObject host = new GameObject(nom, typeof(RectTransform));
            host.transform.SetParent(ContentSlot, false);
            RectTransform rt = (RectTransform)host.transform;
            PoserBandeAccueil(rt, yMin, yMax);
            // C3 (Tools/charpente-item05-C3-implementation-notes.md) — mémorisée pour que
            // `RebatirPanneauxAccueilPourResolutionCourante()` puisse rejouer CETTE formule quand
            // `ContentSlot.rect.height` a changé depuis ce montage (voir son docstring) — jamais
            // une seconde copie de `yMin`/`yMax`, la même paire que celle passée ci-dessus.
            panneauxAccueilBandes.Add((rt, yMin, yMax));
            return host.AddComponent<T>();
        }

        /// <summary>La géométrie d'UNE bande — PARTAGÉE entre le montage initial
        /// (`NouveauPanneauAccueil`) et la reconstruction (`RebatirPanneauxAccueilPourResolutionCourante`).
        /// UNE seule formule : c'est ce qui empêche les deux chemins de diverger silencieusement
        /// (même patron que `DockRatifie`, items 0.2/0.3 — « deux copies qui doivent rester
        /// parallèles sont une dette »).
        ///
        /// B2 (revue ⊥ item05-C2, BLOQUANT-PRODUCTION) — `ContentSlot` couvre TOUT le canvas PAR
        /// CONCEPTION (un fond plein écran de tenant doit s'y étirer, voir le commentaire de
        /// `ConstruireLocataire` plus haut). Un panneau qui pose du TEXTE doit au contraire
        /// respecter ce que le chrome MANGE — le MÊME contrat que `ConstruireLocataire` publie
        /// pour tout `IShellTenant` (`ShellChrome.TopInsetPx`/`BottomInsetPx`), déjà consommé par
        /// `LieutenantScreenController`/`DistrictInteriorScreenController`. AVANT ce correctif,
        /// les 4 bandes fractionnaires (yMin/yMax) étaient réparties sur TOUTE la hauteur de
        /// `ContentSlot`, barres comprises — mesuré (revue ⊥, arithmétique sur les constantes du
        /// dépôt) : jusqu'à 100 % de HomeChrome sous le dock en 640×480 (le batchmode du juge),
        /// 51,8 % en 1080×1920, 41,4 % en 1080×2400. Les insets SONT déjà publiés au moment où
        /// `NouveauPanneauAccueil` appelle ceci (les DEUX appelants de `MonterPanneauxAccueil`
        /// passent par `MonterLocataireEnSurimpression<DashboardController>()` → `ConstruireLocataire`
        /// → `PublierInsetsDuChrome()` avant le `yield return null;` qui précède ce montage), et à
        /// nouveau au moment où `RebatirPanneauxAccueilPourResolutionCourante()` la rappelle (elle
        /// n'est appelée qu'APRÈS `RebatirChromePourResolutionCourante()`, qui republie les deux
        /// insets à sa toute fin — voir son propre docstring). Hors shell (tenu par le repli
        /// documenté sur `ShellChrome`), les deux insets valent 0 : la bande retombe sur
        /// `ContentSlot` entier, comportement inchangé pour tout test qui construit ce panneau seul.</summary>
        private float ZoneSureHauteur() =>
            Mathf.Max(ShellChrome.BottomInsetPx, ContentSlot.rect.height - ShellChrome.TopInsetPx) - ShellChrome.BottomInsetPx;

        private void PoserBandeAccueil(RectTransform rt, float yMin, float yMax)
        {
            float zoneSureBas = ShellChrome.BottomInsetPx;
            float zoneSureHauteur = ZoneSureHauteur();
            float yBas = zoneSureBas + yMin * zoneSureHauteur;
            float yHaut = zoneSureBas + yMax * zoneSureHauteur;
            rt.anchorMin = new Vector2(0f, 0f);
            rt.anchorMax = new Vector2(1f, 0f); // point-anchor en Y : offsetMin/offsetMax mesurent alors TOUS DEUX depuis le bas de ContentSlot
            rt.offsetMin = new Vector2(0f, yBas);
            rt.offsetMax = new Vector2(0f, yHaut);
        }

        /// <summary>Refait la géométrie des 4 panneaux de l'Accueil pour la résolution COURANTE —
        /// le PENDANT, pour ces panneaux, de
        /// `DistrictInteriorScreenController.RebatirPourResolutionCourante()` (lire SON docstring
        /// d'abord : même classe de défaut, même origine — un `rect` lu une seule fois au montage).
        ///
        /// ⛔⛔ POURQUOI ÇA EXISTE — un défaut de MESURE, pas un bug joueur d'aujourd'hui.
        /// `PoserBandeAccueil` cuit chaque bande comme un DÉCALAGE ABSOLU (`offsetMin`/`offsetMax`,
        /// point-anchor en Y) dérivé de `ContentSlot.rect.height` LU au moment de l'appel. En
        /// montage NATIF (le chemin joueur : le canvas est déjà à sa taille finale dès la frame 1,
        /// et ce montage a lieu à l'ouverture de session — `Screen.width` ne change plus jamais
        /// ensuite, portrait verrouillé), cette valeur est la bonne pour toujours : MESURÉ, 0,00 %
        /// de débordement aux deux résolutions natives testées
        /// (`Tools/charpente-item05-C2-photo-implementation-notes.md`). Le défaut ne mord QUE si
        /// `ContentSlot.rect.height` change APRÈS ce montage sans que rien ne recuise la bande —
        /// ce qu'aucun joueur ne provoque, mais ce que le patron de capture `CapturerA`/
        /// `MesurerEtCapturer` FAIT systématiquement (montage à 640×480 en batchmode, PUIS
        /// bascule du canvas vers la cible) : MESURÉ sur la même photo,
        /// `HighestLeverageCardController` **+18,8 %**, `ExceptionQueuePanelController` **+73,1 %**
        /// de débordement, texte superposé et illisible. Cette méthode répare l'INSTRUMENT et
        /// supprime un décalage LATENT ; elle ne ferme aucune régression jouée aujourd'hui.
        ///
        /// ⚠️ CE QUE ÇA NE FAIT PAS, ET POURQUOI PAS — option conservatrice, pas une omission.
        /// Le précédent du district DÉTRUIT et REBÂTIT tout son arbre, parce que `Render(dto)`
        /// relit `root.rect.width` à PLUSIEURS endroits de sa construction. Ici, la SEULE grandeur
        /// dépendante de la résolution est la bande externe de chaque panneau (yMin/yMax →
        /// offsets) : le CONTENU des 4 panneaux vient de setters (`SetPayload`/`SetQueue`/
        /// `SetFrictionStress`/`SetCompressionGlance`/`SetPressureBand`/`SetLoadCircumstances`) qui
        /// ne dépendent d'AUCUNE géométrie de canvas. Détruire/recréer rejouerait ces setters ET
        /// redéclencherait `OrgVitalsPanelController.FetchHeatAndCohesion` — un VRAI aller-retour
        /// réseau — pour un correctif qui n'a besoin de toucher QUE la position. ⇒ repositionnement
        /// SEUL (`PoserBandeAccueil`, la MÊME formule qu'au montage) : la `VerticalLayoutGroup`
        /// interne de chaque panneau se recale toute seule sur son nouveau `rect` via
        /// `Canvas.ForceUpdateCanvases()` — aucune destruction en jeu, donc pas besoin du double
        /// `yield` que la destruction DIFFÉRÉE impose côté district (son propre commentaire,
        /// « la destruction différée de l'ancienne racine »).
        ///
        /// ⚠️ ORDRE D'APPEL, OBLIGATOIRE — après `RebatirChromePourResolutionCourante()`, jamais
        /// avant : celui-ci republie `ShellChrome.Top/BottomInsetPx` (`PublierInsetsDuChrome()`, à
        /// sa toute fin) dont `PoserBandeAccueil` dépend — exactement le même ordre qu'au montage
        /// initial (`ConstruireLocataire` publie les insets AVANT que `MonterPanneauxAccueil` ne
        /// les lise).
        ///
        /// Sans appelant de production — comme son précédent district, et pour la MÊME raison :
        /// la production ne change jamais de résolution après montage (voir plus haut). Un hook
        /// sans appelant de production N'EST décoratif que s'il PRÉTEND fermer un défaut qui mord
        /// en production ; celui-ci ne le prétend pas (docstring ci-dessus) — il ferme un défaut
        /// de MESURE, et son seul consommateur légitime est le chemin qui refait cette mesure :
        /// `AccueilPanneauxGeometriePhotoPlayModeTests.MesurerEtCapturer` (MÊME patron que
        /// `VuePrincipaleCapturePlayModeTests.CapturerA`, qui n'a lui-même jamais mesuré l'Accueil
        /// — `EnterDistrict`/`ActivateTab` y détruisent ces panneaux avant toute capture).</summary>
        public void RebatirPanneauxAccueilPourResolutionCourante()
        {
            if (ContentSlot == null) return;
            for (int i = 0; i < panneauxAccueilBandes.Count; i++)
            {
                (RectTransform rt, float yMin, float yMax) bande = panneauxAccueilBandes[i];
                if (bande.rt == null) continue; // démonté depuis (changement d'onglet) — rien à refaire
                PoserBandeAccueil(bande.rt, bande.yMin, bande.yMax);
            }
            AncrerSurLaLigne();   // la hauteur voulue de la ligne est en u : à une autre zone sûre, une autre fraction
        }

        private void UnmountCurrentTenant()
        {
            generationDuMenuPlus++;
            // Two DISTINCT things to tear down: (a) the host GameObject carrying the tenant's
            // MonoBehaviour (its coroutines/state — e.g. DashboardController.Boot()), and (b)
            // whatever UI that tenant's BuildLayout() actually parented INTO ContentSlot (a
            // SEPARATE set of GameObjects — the host itself carries no visual children; every
            // controller creates fresh UI objects and parents them to the injected `root`). Clearing
            // only (a) would leave the previous tenant's screen visually stacked underneath the
            // next one forever — ContentSlot is the single source of truth for "what's shown now".
            if (MountedTenantGameObject != null) Object.Destroy(MountedTenantGameObject);
            MountedTenantGameObject = null;
            MountedTenantType = null;
            if (ContentSlot != null)
                for (int i = ContentSlot.childCount - 1; i >= 0; i--)
                    Object.Destroy(ContentSlot.GetChild(i).gameObject);
        }

        // --------------------------------------------------------------- UI build

        // Retour user relayé par le contrôleur (2026-08-21) : « `Screen.safeArea`, ta trouvaille…
        // traite-la maintenant ». MESURÉ (ce même lot) : 0 occurrence de `safeArea` dans tout
        // `Assets/Scripts/` avant ce correctif — le chrome (TopBar en haut, TabBar en bas) était
        // ancré ABSOLUMENT aux bords du canvas, sans réserver l'espace d'une encoche caméra ou
        // d'une barre de gestes système sur un téléphone réel.
        //
        // `Screen.safeArea` est EN LECTURE SEULE sur un vrai appareil/build — un test PlayMode ne
        // peut PAS le forcer directement. Seam testable : ce délégué, par défaut la valeur réelle,
        // qu'un test peut remplacer AVANT que le shell ne construise son layout pour prouver que
        // les marges s'appliquent MÉCANIQUEMENT, sans dépendre d'un simulateur/appareil physique
        // (voir `ChromeSafeAreaPlayModeTests.cs`, contrôle positif — monde dégénéré à tuer : un
        // test qui passe seulement parce que la zone sûre vaut zéro dans l'éditeur). Remis à son
        // défaut par le `TearDown` de CE test — jamais laissé fuiter vers un test SANS RAPPORT.
        public static System.Func<Rect> SafeAreaProvider = () => Screen.safeArea;

        /// <summary>Insets HAUT/BAS de `Screen.safeArea`, convertis en unités CANVAS LOCALES.
        /// `CanvasScaler.ScaleWithScreenSize` + `matchWidthOrHeight=0` (défaut Unity, JAMAIS changé
        /// dans ce dépôt — vérifié `execute_code` sur un `CanvasScaler` frais) ⇒ le facteur
        /// d'échelle est TOUJOURS `Screen.width / referenceResolution.x`, calculé DIRECTEMENT
        /// plutôt que lu sur `canvas.scaleFactor` (qui peut ne pas être encore à jour dans LA MÊME
        /// frame que la construction du Canvas — pas de dépendance de timing implicite).</summary>
        /// <summary>Recalcule et publie les insets du chrome dans `ShellChrome`.
        ///
        /// ⚠️ LES HAUTEURS DE `rect` NE SONT VALIDES QU'APRÈS UNE PASSE DE LAYOUT. On force donc la
        /// passe avant de lire — une valeur lue dans la frame de création rendrait un zéro
        /// parfaitement plausible, exactement le piège du `Canvas.scaleFactor` lu trop tôt.</summary>
        private void PublierInsetsDuChrome()
        {
            if (TopBarSlot == null || TabBarRoot == null) return;
            Canvas.ForceUpdateCanvases();
            (float topSafe, float bottomSafe) = SafeAreaInsetsLocal();
            // ⛔⛔⛔ CORRIGÉ round 17 (revue ⊥ round 16, BLOQUANT) — cette ligne affirmait
            // « `EffectiveBottomOverhangPx` sort désormais en unités d'ÉCRAN » : FAUX, et c'était
            // l'énoncé qui a fait passer le défaut (le docstring de la propriété exige, lui, la
            // même unité que `rect.height` — les deux moitiés étaient vraies séparément et
            // incompatibles ensemble). `EffectiveBottomOverhangPx` sort en unités de CANVAS (la
            // conversion vit chez le bandeau, qui connaît son échelle ET divise par
            // `canvas.scaleFactor`) — donc additionnable tel quel avec `rect.height`, sans
            // qu'aucun appelant ait à s'en souvenir.
            float debord = TopBar != null ? TopBar.EffectiveBottomOverhangPx : 0f;
            // ⛔⛔⛔ LE DIAGNOSTIC QUI VIVAIT ICI EST RETIRÉ — il est le SUSPECT du SIGSEGV que le
            //    plan factoriel d'unity a isolé (2026-09-07), et sa mesure est acquise.
            //    Il appelait `RectTransformUtility.CalculateRelativeRectTransformBounds(barreRt)`
            //    — un parcours NATIF de toute la hiérarchie du bandeau — **à chaque montage de
            //    locataire**, donc sur le chemin chaud du shell.
            // ⇒ CE QUE LE PLAN FACTORIEL DIT, et il ne dit pas « ton code est faux » :
            //       ScreenB3 seul, AVANT et APRÈS : 13/13   · CaptureReputation seul, APRÈS : 1/1
            //       les DEUX ensemble, AVANT : 14/14        · les DEUX, APRÈS : **SIGNAL 11**
            //   Chaque catégorie passe seule des deux côtés ; seule leur CO-TENANCE plante, et
            //   seulement après le merge. Ni la catégorie `Capture` seule (elle passe), ni les
            //   lignes ajoutées seules (elles passent) n'expliquent quoi que ce soit.
            // ⇒ La question n'était donc pas « ma modification est-elle fausse » — elle ne l'est pas
            //   prise seule — mais **qu'est-ce qui ne survit pas à un SECOND montage de shell dans
            //   le MÊME processus ?** Un parcours natif de hiérarchie est le candidat le plus
            //   plausible : au second montage, les objets du locataire précédent sont en cours de
            //   destruction, et une marche native sur des `RectTransform` à moitié détruits est
            //   exactement ce qui produit un signal 11 plutôt qu'une exception managée.
            // ★ Famille « un lot change le régime d'exécution d'un autre sans toucher une de ses
            //   lignes » — sauf qu'ici les deux lots sont deux CATÉGORIES du même run, et la
            //   ressource partagée est **le processus Unity lui-même**.
            // ⇒ CE QUE LA MESURE A RENDU, et pourquoi le diagnostic peut partir : `debordLocal` est
            //   CONSTANT à 32,21 sur les cinq passes, et c'est `lossyScale` qui s'effondre de 1,633
            //   à 0,011. La géométrie est hors de cause ; la réparation porte sur l'échelle, et le
            //   journal qui le prouve vit désormais dans le getter du bandeau, hors du chemin de
            //   montage.
            ShellChrome.PublierInsets(topSafe + TopBarSlot.rect.height + debord,
                                      bottomSafe + TabBarRoot.rect.height);
        }

        /// <summary>R4 — le facteur d'échelle vient du CANVAS, plus de <c>Screen</c>.
        ///
        /// ⛔⛔ CE QUE CETTE MÉTHODE FAISAIT DE FAUX, ET POURQUOI C'ÉTAIT INVISIBLE (mesuré 2026-09-01).
        ///    Elle RECALCULAIT son propre facteur — <c>Screen.width / ReferenceResolutionWidth</c> —
        ///    au lieu de lire celui du canvas. Tant que le canvas suit l'écran, les deux coïncident
        ///    et rien ne se voit. Ils DIVERGENT dès que le canvas vise autre chose que l'écran :
        ///    c'est le cas de la seule voie de rendu multi-résolution que ce dépôt possède (caméra →
        ///    <c>RenderTexture</c> ; <c>Screen.SetResolution</c> = 0 occurrence, <c>GameViewSizes</c>
        ///    refusé par écrit dans les tests). Le canvas suit alors la texture cible pendant que
        ///    <c>Screen.width</c> reste celui du Game View — bloqué à 640 en batchmode. ⇒ **Le canvas
        ///    se redimensionne, le chrome NON**, et toute capture « à telle résolution » montre une
        ///    géométrie HYBRIDE que le joueur n'a jamais.
        ///
        /// ⚠️ POURQUOI <c>renderingDisplaySize</c> ET NON <c>scaleFactor</c> : <c>Canvas.scaleFactor</c>
        ///    lu dans la frame de création rend <b>1,000000</b> — une valeur PLAUSIBLE, pas une erreur,
        ///    et légitime à 1280 de large, donc aucune garde de seuil ne peut la distinguer du cas
        ///    juste (les 4 précédents maison gardent <c>&gt; 0.0001f</c> : 1,0 les satisfait tous).
        ///    <c>renderingDisplaySize</c> est la grandeur d'ENTRÉE du <c>CanvasScaler</c>, disponible
        ///    sans attendre une frame, et elle suit la RenderTexture. Sous
        ///    <c>matchWidthOrHeight = 0</c> — le réglage de ce shell — le scaler calcule exactement
        ///    <c>renderingDisplaySize.x / referenceResolution.x</c> : on lit donc la MÊME formule sur
        ///    la MÊME source, au lieu d'en recalculer une seconde depuis <c>Screen</c>.
        ///
        /// ⛔ AUCUN REPLI SILENCIEUX VERS <c>Screen</c> : un repli rétablirait le défaut exactement
        ///    dans le monde où il mord, et le rendrait invisible. Canvas absent ou dégénéré ⇒ (0,0),
        ///    la même issue que la garde d'anti-vacuité qui existait déjà pour un écran nul.</summary>
        private (float top, float bottom) SafeAreaInsetsLocal()
        {
            Rect safeArea = SafeAreaProvider();
            if (ShellCanvas == null) return (0f, 0f);
            float largeurRendu = ShellCanvas.renderingDisplaySize.x;
            float hauteurEcran = Screen.height; // la zone sûre est EXPRIMÉE en pixels d'écran : c'est
                                                // son propre référentiel, pas celui de la conversion
            if (largeurRendu <= 0f || hauteurEcran <= 0f) return (0f, 0f); // jamais une division par 0
            float scaleFactor = largeurRendu / ReferenceResolutionWidth;
            if (scaleFactor <= 0f) return (0f, 0f);
            float topPx = Mathf.Max(0f, hauteurEcran - safeArea.yMax);
            float bottomPx = Mathf.Max(0f, safeArea.yMin);
            return (topPx / scaleFactor, bottomPx / scaleFactor);
        }

        private const float ReferenceResolutionWidth = 1280f; // REUSE — CanvasScaler.referenceResolution.x ci-dessous

        private void BuildLayout()
        {
            ShellCanvas = FindFirstObjectByType<Canvas>();
            if (ShellCanvas == null)
            {
                GameObject canvasGo = new GameObject("Canvas",
                    typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
                ShellCanvas = canvasGo.GetComponent<Canvas>();
                ShellCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
                CanvasScaler scaler = canvasGo.GetComponent<CanvasScaler>();
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(ReferenceResolutionWidth, 720);
            }
            else
            {
                // Défensif — MESURÉ (Tools/district-v2-reimport-implementation-notes.md § FILE
                // D'ATTENTE, défaut 1) : un Canvas trouvé peut déjà porter les 3 slots d'un AppShell
                // ANTÉRIEUR dont le host n'a jamais été détruit (test/capture qui a omis son
                // teardown — cf. le commentaire de TearDown d'AppShellPlayModeTests.cs, « silently
                // DOUBLING its slot count »). Sans ce nettoyage, le code ci-dessous empilait un
                // second jeu de ContentSlot/TopBarSlot/TabBarRoot en SIBLING des anciens — jamais
                // atteints par UnmountCurrentTenant (qui ne connaît que L'INSTANCE COURANTE de
                // ContentSlot) — laissant le contenu de l'ANCIEN locataire visible pour toujours
                // sous ce Canvas. Un seul shell possède un Canvas donné à la fois (design C1) : on
                // détruit tout jeu de slots préexistant avant d'y bâtir le sien.
                DestroyExistingSlot(ShellCanvas.transform, "ContentSlot");
                DestroyExistingSlot(ShellCanvas.transform, "TopBarSlot");
                DestroyExistingSlot(ShellCanvas.transform, "TabBarRoot");
            }

            // 1) ContentSlot FIRST (lowest sibling index → rendered BENEATH the two bars below,
            //    regardless of what a tenant stretches inside it — design C1-F2).
            GameObject contentGo = new GameObject("ContentSlot", typeof(RectTransform));
            contentGo.transform.SetParent(ShellCanvas.transform, false);
            ContentSlot = (RectTransform)contentGo.transform;
            Stretch(ContentSlot, Vector2.zero, Vector2.zero);

            // 2) TopBarSlot — a reserved top strip, built EMPTY here (W3.U1 C2 populates it via the
            //    SAME mount-point-injection idiom: it parents its own UI into this RectTransform).
            GameObject topBarGo = new GameObject("TopBarSlot", typeof(RectTransform));
            topBarGo.transform.SetParent(ShellCanvas.transform, false);
            TopBarSlot = (RectTransform)topBarGo.transform;
            TopBarSlot.anchorMin = new Vector2(0f, 1f);
            TopBarSlot.anchorMax = new Vector2(1f, 1f);
            TopBarSlot.pivot = new Vector2(0.5f, 1f);
            // ⛔⛔ LE BANDEAU ÉTAIT 3,27× TROP PETIT, POUR LA MÊME RAISON QUE LE DOCK : ses ~40
            // constantes sont des px CSS de la maquette, posées telles quelles en unités de canvas.
            // Mesuré au canon : `.medaillon` fait 64 px CSS sur un téléphone de 392 — soit 16,3 %
            // de la largeur. Le manomètre livré en faisait 68 unités sur 1280, soit 5,3 %.
            //
            // ⇒ LE CORRECTIF N'ÉDITE AUCUNE DE CES 40 CONSTANTES, et c'est délibéré. Les retoucher
            // une à une, c'est quarante occasions de casser un rapport interne — et le manomètre
            // en porte plusieurs, déjà payés (l'arc échantillonné à un ratio périmé, la ligne de
            // base sous le libellé). La forme retenue est STRUCTURELLE : le bandeau continue de
            // vivre en COORDONNÉES DE MAQUETTE (392 de large), et un seul `localScale` le porte à
            // l'écran. Toutes ses proportions internes sont préservées PAR CONSTRUCTION, et une
            // seule variable change.
            TopBarSlot.sizeDelta = new Vector2(0, Px(TopBarHauteurCss));
            // Zone sûre — décale la barre SOUS une encoche/caméra perforée (Screen.safeArea.yMax <
            // Screen.height). 0 sur tout appareil/éditeur SANS encoche (safeArea == plein écran) —
            // additif, jamais une refonte d'ancrage.
            (float topSafeInset, _) = SafeAreaInsetsLocal();
            TopBarSlot.anchoredPosition = new Vector2(0f, -topSafeInset);
            // ⛔ TRANSPARENT. `surfaceCard` posait un aplat OPAQUE sous le bandeau, et il
            // annulait exactement ce que le bandeau est : `.barre{background:linear-gradient(
            // 180deg,#0b111be8,#0d131ed8)}` — un VERRE à 0,91/0,85 d'opacité, à travers lequel
            // l'art se devine. Les tokens `hudBarGlassTop/Bottom` portaient déjà les bonnes
            // valeurs : c'est l'aplat du dessous qui les rendait inopérantes.
            // *Un dispositif correct peut être annulé par un voisin qui n'a rien à voir avec lui.*
            Color fondBandeau = DesignTokens.Current.surfaceCard; fondBandeau.a = 0f;
            topBarGo.AddComponent<Image>().color = fondBandeau;
            // W3.U1 C2 — TopBarController lives on a CHILD GameObject (never directly on TopBarSlot
            // itself): its own BuildLayout() stretches ITS OWN RectTransform to fill its parent
            // (design: "no Canvas discovery, builds into whatever RectTransform it's parented under")
            // — attaching it straight to TopBarSlot would have that self-stretch OVERWRITE the
            // top-strip anchors/size just set above. Built ONCE here, never touched by
            // ActivateTab/UnmountCurrentTenant (it is NOT a tenant — it survives every tab switch).
            // Le nœud d'échelle : large de `TopBarLargeurCss` unités (la largeur du téléphone de la
            // maquette), donc `TopBarController` — qui étire SA PROPRE rect pour remplir son parent
            // — se retrouve à bâtir dans le repère exact où ses constantes ont un sens.
            GameObject echelleGo = new GameObject("TopBarEchelle", typeof(RectTransform));
            echelleGo.transform.SetParent(TopBarSlot, false);
            RectTransform echelleRt = (RectTransform)echelleGo.transform;
            echelleRt.anchorMin = new Vector2(0.5f, 0.5f);
            echelleRt.anchorMax = new Vector2(0.5f, 0.5f);
            echelleRt.pivot = new Vector2(0.5f, 0.5f);
            echelleRt.sizeDelta = new Vector2(TopBarLargeurCss, TopBarHauteurCss);
            echelleRt.anchoredPosition = Vector2.zero;
            float k = FacteurEchelle();
            echelleRt.localScale = new Vector3(k, k, 1f);

            GameObject topBarContentGo = new GameObject("TopBarContent", typeof(RectTransform));
            topBarContentGo.transform.SetParent(echelleGo.transform, false);
            TopBar = topBarContentGo.AddComponent<TopBarController>();
            TopBar.Bandeau.VisibiliteChangee += CederLeTitreDuDistrict;   // ①-3 (r9 M11)
            TopBar.RetourTouche += () => Depiler();   // le geste d'Android, rien d'autre

            // 3) TabBarRoot — the bottom nav strip, LAST sibling (topmost render order).
            BuildTabBar();
        }

        // HUD v3.1 cohérence de chrome (2026-08-21, demandé NOMMÉMENT par le contrôleur — la
        // TabBar n'avait jamais été touchée par la doctrine du restyle TopBar : verre gris plat,
        // aucun filet, onglet actif signalé par un APLAT `chromeTabActive` = `accentGold` #ffd23f,
        // « l'ancien or vif » que le restyle TopBar avait précisément quitté). ⚠️ AUCUNE référence
        // pixel n'existe pour cette barre — vérifié : 0 mention d'une barre d'onglets dans les
        // maquettes DA disponibles à ce lot (elles montrent un téléphone SANS chrome de navigation
        // bas). Cette section est donc dérivée par COHÉRENCE avec `TopBarController` (même verre
        // fumé bleu nuit `hudBarGlassTop/Bottom`, même laiton `hudHairlineGold` — UN SEUL or dans
        // tout le chrome, les deux barres partagent le token), jamais comparée à un artefact pixel
        // fabriqué — un juge inventé serait pire que pas de juge (leçon payée ailleurs dans ce
        // dépôt). `chromeTabActive` reste un champ scellé de `DesignTokens` (canon gdd/14, ne pas
        // retirer — un token sans consommateur peut redevenir un consommateur légitime demain) mais
        // n'est plus RÉFÉRENCÉ ici : l'onglet actif se signale par le laiton (filet haut + libellé
        // teinté), jamais par un pavé de couleur pleine (doctrine « l'or jamais en aplat »).
        /// <summary>Largeur du repère dans lequel `TopBarController` est autoré : la largeur du
        /// téléphone de la maquette. REUSE — c'est la même référence que `EchelleMaquette`.</summary>
        private const float TopBarLargeurCss = EchelleMaquette.LargeurMaquetteCss;

        /// <summary>Hauteur du bandeau, MESURÉE au canon : le filet laiton tombe à 51,0 px CSS
        /// (`Tools/juge-visuel/ecran-principal/`, détection du laiton sur le rendu de référence).
        /// Le manomètre DÉBORDE sous cette limite — c'est voulu, et c'est ce que
        /// `EffectiveBottomOverhangPx` mesure.</summary>
        private const float TopBarHauteurCss = 52f;   // `.barre{height:52px}` (mon relevé du filet : 51,0 — d'accord à 1 px près)

        /// <summary>Le facteur unique px CSS de maquette → unités de canvas.</summary>
        private float FacteurEchelle() => Px(1f);

        private const float TabBarCornerRadiusPx = 10f; // REUSE — même rayon que TopBarController.BarCornerRadiusPx
        private const float TabBarHairlineThicknessPx = 2f; // REUSE — même épaisseur que le filet du TopBar
        private const float TabActiveIndicatorThicknessPx = 3f;

        private void BuildTabBar()
        {
            GameObject tabBarGo = new GameObject("TabBarRoot", typeof(RectTransform));
            tabBarGo.transform.SetParent(ShellCanvas.transform, false);
            TabBarRoot = (RectTransform)tabBarGo.transform;
            TabBarRoot.anchorMin = new Vector2(0f, 0f);
            TabBarRoot.anchorMax = new Vector2(1f, 0f);
            TabBarRoot.pivot = new Vector2(0.5f, 0f);
            // 76 et non 64 : le dock de la maquette empile un ROND et son libellé, là où l'ancien
            // bouton n'avait qu'un texte centré. Les insets du chrome suivent tout seuls — ils sont
            // dérivés de `TabBarRoot.rect.height`, jamais d'une constante recopiée.
            TabBarRoot.sizeDelta = new Vector2(0, Px(TabDockHauteurCss));
            // Zone sûre — décale la barre AU-DESSUS d'une barre de gestes système (Screen.safeArea
            // .yMin > 0). Même mécanisme que TopBarSlot ci-dessus, même provider.
            (_, float bottomSafeInset) = SafeAreaInsetsLocal();
            TabBarRoot.anchoredPosition = new Vector2(0f, bottomSafeInset);

            // ⚠️⚠️ CE N'EST PLUS UNE BARRE — RULING USER (2026-08-25) : « tu vois bien que ce sont
            // des BULLES et pas une barre ». Le canon le dit aussi, et je ne l'avais pas lu :
            // `hud-brennar.html` l.107-108 donne au dock `background: linear-gradient(180deg,
            // transparent, #070b12d8 40%)` — un simple assombrissement vers le bas. **Pas d'assise
            // opaque, pas de verre à coins arrondis, pas de filet laiton.** Les ronds FLOTTENT
            // au-dessus de la ville.
            //
            // Ce qui part, et pourquoi c'est justifié de le retirer :
            //   · `TabBarAssise` — un panneau opaque posé après qu'un juge a mesuré l'art du
            //     district fuyant par les 6 dernières lignes. Le dégradé du canon règle le même
            //     problème autrement : il ne CACHE pas la ville, il l'assombrit. La fuite était un
            //     liseré teal dont la couleur changeait selon le décor ; sous un dégradé qui va
            //     jusqu'au bord, il n'y a plus d'interstice à faire fuir.
            //   · `TabBarMask` + `TabBarBackground` + `Hairline` — la « symétrie avec le bandeau
            //     haut » était NOTRE doctrine, écrite quand nous croyions que la maquette n'avait
            //     aucune barre d'onglets. Elle en a une, et ce n'est pas une barre.
            // *Un choix pris faute de canon se rouvre le jour où le canon apparaît.*
            GameObject fonduGo = new GameObject("DockFondu", typeof(RectTransform), typeof(CanvasRenderer));
            fonduGo.transform.SetParent(tabBarGo.transform, false);
            RectTransform fonduRt = (RectTransform)fonduGo.transform;
            fonduRt.anchorMin = new Vector2(0f, 0f);
            fonduRt.anchorMax = new Vector2(1f, 1f);
            // Jusqu'au bord BAS de l'écran, zone sûre comprise : un dégradé qui s'arrête avant le
            // bord rouvrirait exactement l'interstice que l'assise fermait.
            fonduRt.offsetMin = new Vector2(0f, -(bottomSafeInset + 2f));
            fonduRt.offsetMax = Vector2.zero;
            Image fonduImg = fonduGo.AddComponent<Image>();
            // `linear-gradient(180deg, transparent, #070b12d8 40%)` : transparent en haut, opaque à
            // 84,7 % dès 40 % de la hauteur — donc un plateau sur les 60 % du bas.
            // ⛔⛔ CE VOILE ÉTAIT DEUX FOIS TROP FAIBLE, ET C'EST UN BLOQUANT DE LISIBILITÉ.
            // Mesuré par un juge visuel ⊥ à 1080×1920 : les libellés du dock tombaient à
            // **3,49:1** de contraste, sous le plancher de 4,5:1 (le canon en donne 8,48:1), et
            // le dock — bande la PLUS SOMBRE de la maquette — devenait la plus CLAIRE de la moitié
            // basse de l'écran (L moyenne 29,7 → 82,1). Hiérarchie de valeurs verticale inversée.
            //   Même cause que les voiles de la fiche : le navigateur compose en sRGB, le client en
            //   linéaire, et l'écart croît avec le contraste encre/fond — ici une encre quasi noire
            //   sur l'eau claire du port, donc le pire cas.
            //   Le dock flotte sur l'ART ⇒ fond inconnu ⇒ ajustement d'opacité déclaré, avec son
            //   résidu (mesuré 46,43 → 4,11 /255 sur les sept fonds de référence).
            Color sombre = DesignTokens.Current.hudBarGlassBottom;
            float residuDock;
            sombre.a = ProceduralUI.AlphaVoileSurFondQuelconque(sombre, sombre.a, out residuDock);
            // ⛔⛔ CE N'EST PAS L'OPACITÉ QUI MANQUAIT — mesuré, et le contraire a été essayé.
            // L'hypothèse évidente devant des libellés à 4,29:1 est « le voile est trop faible ».
            // Elle est FAUSSE, et le dispositif qui la réfute a été écrit puis retiré : l'opacité
            // minimale garantissant 4,5:1 sur le fond de référence le plus clair vaut **0,9174**,
            // et celle déjà posée ci-dessus vaut **0,9583**. Elle était donc déjà suffisante, et
            // prendre le maximum des deux ne changeait pas un pixel. *Un correctif qui ne supprime
            // rien n'a rien corrigé.*
            // ⇒ LE DÉFAUT ÉTAIT LA FORME DU DÉGRADÉ, pas sa valeur terminale. Le canon demande
            //   `linear-gradient(180deg, transparent, #070b12d8 40%)` — un PALIER dès 40 % — et le
            //   commentaire ci-dessus le décrivait mot pour mot ; `VerticalGradient` interpolait
            //   d'un bout à l'autre, sans palier. Les libellés vivent au tiers supérieur du dock,
            //   là où une rampe ne vaut qu'un tiers de son opacité finale. Aucune valeur d'alpha ne
            //   pouvait le corriger : monter l'opacité du bas n'assombrit pas le haut d'une rampe.
            Color clair = sombre; clair.a = 0f;
            fonduImg.sprite = ProceduralUI.VerticalGradientAvecPalier(64, clair, sombre, 0.40f);
            fonduImg.type = Image.Type.Simple;
            fonduImg.color = Color.white;
            fonduImg.raycastTarget = false;
            fonduGo.AddComponent<LayoutElement>().ignoreLayout = true;
            fonduGo.transform.SetAsFirstSibling();

            HorizontalLayoutGroup hlg = tabBarGo.AddComponent<HorizontalLayoutGroup>();
            hlg.padding = new RectOffset(0, 0,
                Mathf.RoundToInt(Px(TabDockPadHautCss)), Mathf.RoundToInt(Px(TabDockPadBasCss)));
            hlg.spacing = Px(TabDockEcartCss);            // `.dock{gap:22px}`
            hlg.childAlignment = TextAnchor.UpperCenter;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            // `.dock{justify-content:center}` — les bulles se GROUPENT au centre, elles ne se
            // partagent pas la largeur. Étirées, ce ne sont plus des bulles mais des colonnes.
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = false;

            // ⚠️ QUATRE BULLES, PAS CINQ — canon §6 : « Dock — 4 ronds gravés, SANS la Carte. On est
            // déjà sur la carte : elle sort du dock. » `Tab.Empire` EST cette carte (items 0.2/0.3,
            // ruling 2026-08-25 — fusion de l'ancien `Home` et de l'ancien `City`, la branche City
            // déplacée telle quelle) ; l'écran de district porte déjà, dans le bandeau PARTAGÉ du
            // shell (round 7), une action de sortie dédiée — round 9 (revue ⊥, MAJEUR 2) : ce
            // commentaire attribuait ici un libellé à deux mots à ce bandeau ; PARAPHRASÉ, jamais
            // cité (`TopBarController.LabelFor`, round 8, ne rend qu'une flèche nue) — et F0.3
            // (Tools/charpente-item0-2-3-design.md) PROUVE cette porte atteignable par un
            // geste de production plutôt que de l'affirmer en prose.
            // Les libellés sont désormais ceux du canon EXACTEMENT (décision A tranchée) : Empire ·
            // Famille · Filière · Plus. ⚠️ Le sort de l'onglet Filière au jalon 4 est décrit à
            // l'ANCRE UNIQUE `DockRatifie` ci-dessous — il y en avait DEUX exemplaires, tous deux
            // faux de la même façon, et corriger l'un laissait l'autre en vie. Le principe qui
            // motivait le report tient toujours : un bouton qui ment est pire qu'un bouton absent.
            //
            // UNE seule liste ordonnée (`DockRatifie`, design §3.1) : les TROIS sites qui en
            // dépendaient — cette construction, `RebatirChromePourResolutionCourante`, et l'ordre
            // que lit `RefreshTabButtonVisuals` — la LISENT désormais au lieu de la recopier chacun.
            // « Deux listes qui doivent rester parallèles sont une dette » : il y en avait TROIS, et
            // c'est ce qui rendait la 3e (`RefreshTabButtonVisuals`) capable de décaler tous les
            // indices et de poser l'indicateur d'actif sur la mauvaise bulle si on en oubliait une.
            foreach ((Tab onglet, string libelle) in DockRatifie) AddTabButton(onglet, libelle);
        }

        /// <summary>L'ORDRE du dock, défini UNE FOIS (items 0.2/0.3, design §3.1). Les TROIS sites
        /// qui en dépendaient — `BuildTabBar`, `RebatirChromePourResolutionCourante`, et l'ordre que
        /// lit `RefreshTabButtonVisuals` — le LISENT, ils ne le recopient plus.
        /// ⚠️ Jalon 4 : l'onglet Filière doit être RÉAFFECTÉ au marché des substances (㉑), pas
        /// seulement renommé. Il monte encore `LaunderingController` : changer le mot seul ferait
        /// pointer un nom de marché sur un autre écran. Déclencheur = ㉑ monté dans ce client.</summary>
        private static readonly (Tab onglet, string libelle)[] DockRatifie =
        {
            (Tab.Empire,   "Empire"),
            (Tab.Org,      "Famille"),
            (Tab.Pipeline, "Filière"),
            (Tab.More,     "Plus"),
        };

        // Le dock de `hud-brennar.html` (l.107-117), ramené à la hauteur de barre de ce client.
        // La maquette donne rond 46 · gap 5 · libellé 8,5 · paddings 10/16, soit ~88 de haut ; la
        // barre d'onglets d'ici en fait 76. Facteur unique 76/88 = 0,864, appliqué à TOUT.
        // ⚠️ LA SOMME DOIT TENIR DANS LA BARRE, sinon le layout COMPRIME et le rond devient une
        // ellipse — mesuré sur capture, deux fois de suite. Le compte est explicite :
        //   7 (padding haut) + 36 (rond) + 7 (écart) + 11 (libellé) + 10 (padding bas) = 71 ≤ 72.
        // Un rond n'est un cercle que si RIEN ne le comprime : sa hauteur est la première victime
        // d'un conteneur trop court, et le défaut se lit comme un choix de forme.
        // ⛔⛔ CES VALEURS SONT EN PX CSS DE LA MAQUETTE, ET ELLES NE SONT PLUS RECOPIÉES
        // TELLES QUELLES EN UNITÉS DE CANVAS. C'était le défaut, et il était systématique :
        // `36f` était posé comme unité de canvas, donc rendu sur un écran de 1280 unités — soit
        // 2,8 % de la largeur, là où le canon donne 46/392 = 11,7 %. **Le dock sortait 4,2× trop
        // petit**, et c'est ce que l'user a vu (« ce sont des bulles et pas une barre » : à cette
        // taille, une bulle est une pastille). Les valeurs ci-dessous sont désormais les valeurs
        // EXACTES du canon, converties par `EchelleMaquette.Px` au moment de bâtir.
        //   `hud-brennar.html` : `.dockb .rond{width:46px;height:46px}` · `.dockb{gap:5px;
        //   font-size:8.5px}` · `.dockb .pointe{width:14px;height:2px;bottom:-4px}` ·
        //   `.dock{gap:22px;padding:10px 0 16px}` · `.dockb .rond img{width:20px;height:20px}`
        private const float TabDockRondCss = 46f;
        private const float TabDockGapCss = 5f;            // `.dockb{gap:5px}` — rond → libellé
        private const float TabDockLabelSizeCss = 8.5f;
        // 13,17 et non 11 : la SOMME des termes doit rendre la hauteur MESURÉE du dock
        // (`.dock` = 390 × 90,17 px CSS au navigateur). 90,17 − 10 − 46 − 5 − 16 = 13,17.
        private const float TabDockLabelHeightCss = 13.17f;
        private const float TabDockPointeWidthCss = 14f;
        private const float TabDockPointeHeightCss = 2f;
        private const float TabDockPointeBasCss = 4f;      // `bottom:-4px`
        private const float TabDockEcartCss = 22f;         // `.dock{gap:22px}`
        private const float TabDockPadHautCss = 10f;
        private const float TabDockPadBasCss = 16f;
        /// <summary>10 + 46 + 5 + 11 + 16 = 88 px CSS. Écrit comme une SOMME de ses termes plutôt
        /// que comme un nombre : un rond comprimé devient une ellipse, et le premier symptôme
        /// d'un conteneur trop court est une forme, pas une erreur.</summary>
        private const float TabDockHauteurCss =
            TabDockPadHautCss + TabDockRondCss + TabDockGapCss + TabDockLabelHeightCss + TabDockPadBasCss;

        /// <summary>Px CSS de la maquette → unités de canvas, POUR LE CHROME que ce shell construit
        /// lui-même (bandeau + dock).
        ///
        /// ⛔⛔ CORRIGÉ round 15 (revue ⊥ round 14, BLOQUANT — RÉEL EN PRODUCTION, mesuré, pas un
        /// artefact de batchmode). Cette méthode LISAIT `ShellCanvas.transform.rect.width` via
        /// `EchelleMaquette.Px` — MÊME DÉFAUT DE TIMING QUE `SafeAreaInsetsLocal` (docstring
        /// juste au-dessus d'elle dans ce fichier), et il MORDAIT : `BuildLayout()` CRÉE le Canvas
        /// (le bloc `if (ShellCanvas == null) { … new GameObject("Canvas", …) … }`) puis appelle
        /// CETTE méthode dans LE MÊME appel synchrone (la pose de `TopBarSlot.sizeDelta`,
        /// `FacteurEchelle()`, et tout `BuildTabBar`/`AddTabButton`) — AVANT tout `Canvas.
        /// ForceUpdateCanvases()` ou toute frame écoulée. Le `CanvasScaler` n'a donc pas encore
        /// tourné : `rect.width` rend `Screen.width` EN PIXELS D'ÉCRAN BRUTS, pas `1280`. Mesuré :
        /// `TopBarEchelle.localScale.x = Screen.width/392` à la 6ᵉ décimale, au lieu de `1280/392` —
        /// le chrome ENTIER (bandeau ET dock, tout passe par CETTE méthode) rendu à
        /// `Screen.width/1280` de sa taille sur TOUT appareil (56 % à 720, 84 % à 1080, DÉBORDE à
        /// 1440). La garde `> 100f` d'`EchelleMaquette.LargeurCanvas` ne l'attrape jamais : ces
        /// valeurs sont toutes PLAUSIBLES, pas un `0`.
        ///
        /// Ce shell CONFIGURE lui-même `referenceResolution = (ReferenceResolutionWidth, 720)`
        /// (dans `BuildLayout()`, sur le `CanvasScaler` neuf) sous `ScaleWithScreenSize` — la
        /// largeur LOCALE du canvas, une fois stabilisée,
        /// vaut donc TOUJOURS `ReferenceResolutionWidth`, quel que soit `Screen.width`
        /// (`ChromeMultiResolutionPlayModeTests` l'assert déjà comme invariant). ⇒ calculer le
        /// facteur DIRECTEMENT depuis cette constante — jamais lu sur le rect d'un Canvas qui peut
        /// ne pas être à jour dans LA MÊME frame que sa construction — supprime la dépendance de
        /// timing PLUTÔT que de la déplacer (un `Canvas.ForceUpdateCanvases()` isolé, sans frame
        /// écoulée, n'est PAS garanti de suffire : le chemin de capture, lui, en pose DEUX avec un
        /// `yield` entre les deux). Même patron que `SafeAreaInsetsLocal` — 3ᵉ fois sur ce lot que
        /// ce patron existait déjà, dans ce même fichier, avant d'être appliqué ici.
        ///
        /// Passer autre chose que cette référence fixe (un panneau, une barre) diviserait toute
        /// l'échelle par un facteur muet — c'est la faute du « spacing corrigé sur le mauvais
        /// conteneur » ; ce n'est plus possible ici, il n'y a plus de racine à se tromper.</summary>
        private float Px(float css) => css * (ReferenceResolutionWidth / TopBarLargeurCss);

        /// <summary>Un `LayoutElement` de hauteur fixe — le pendant local de l'helper des écrans
        /// opérationnels, que le shell ne peut pas atteindre (il ne référence pas leurs assemblies).</summary>
        private static void AddLayoutElementLocal(GameObject go, float hauteur)
        {
            LayoutElement le = go.AddComponent<LayoutElement>();
            le.minHeight = hauteur;
            le.preferredHeight = hauteur;
            le.flexibleHeight = 0f;
        }

        private void AddTabButton(Tab tab, string label)
        {
            GameObject btn = new GameObject($"Tab_{tab}", typeof(RectTransform));
            btn.transform.SetParent(TabBarRoot, false);
            // ⚠️ FOND TRANSPARENT, PAS UN PAVÉ. La maquette (`hud-brennar.html` l.107-117) ne
            // dessine AUCUN rectangle d'onglet : chaque bouton est un ROND de 46 sur un dégradé
            // radial bleu nuit, avec son libellé DESSOUS. J'avais construit cinq rectangles pleine
            // largeur en `surfaceRow` — un gris-vert plat, mesuré (34,42,46) sur capture — et un
            // soulignement doré. L'user l'a relevé : « les menus sont toujours mal faits, ils
            // devraient être bleus ».
            // L'Image reste (transparente) parce que c'est elle qui reçoit les clics et que la
            // garde `ActiveTab_NeverFlatFill` lit sa couleur : un bouton sans Image la ferait
            // tomber sur un null au lieu de mesurer.
            Image img = btn.AddComponent<Image>();
            Color invisible = DesignTokens.Current.surfaceRow;
            invisible.a = 0f;
            img.color = invisible;
            VerticalLayoutGroup pile = btn.AddComponent<VerticalLayoutGroup>();
            pile.spacing = Px(TabDockGapCss);
            pile.padding = new RectOffset(0, 0, 0, 0);
            pile.childAlignment = TextAnchor.UpperCenter;
            // ⚠️ PAS D'EXPANSION HORIZONTALE — sinon le rond devient une ELLIPSE. Mesuré sur
            // capture : les cinq « ronds » s'étiraient sur toute la largeur de leur onglet.
            // `.dockb{align-items:center}` : les enfants gardent leur largeur et se centrent.
            pile.childControlWidth = true; pile.childControlHeight = true;
            pile.childForceExpandWidth = false; pile.childForceExpandHeight = false;

            Button b = Retour.NouveauBouton(btn);
            b.targetGraphic = img;
            b.onClick.AddListener(() => ToucherLOnglet(tab));   // G1 : sur la carte, EMPIRE rouvre l'Accueil

            // ⚠️ L'INDICATEUR N'EST PLUS UN SOULIGNEMENT PLEINE LARGEUR. Il l'était, déplacé du
            // bord haut au bord bas du bouton après un verdict de juge visuel — mais c'était encore
            // notre invention : la maquette du HUD ne contenait AUCUNE barre d'onglets quand ce
            // choix a été fait, et je l'avais écrit ici même. Elle en contient une (`hud-brennar.html`
            // l.107-117, `.dock`), et elle désigne l'actif par un TIRET de 14×2 sous le rond.
            // *Un choix pris faute de canon doit être rouvert le jour où le canon apparaît.*

            // ── LE ROND (`.dockb .rond`) ────────────────────────────────────────────────────
            // `width:46;border-radius:50%;background:radial-gradient(circle at 38% 30%,#1d2635,#0d1420 65%);
            //  border:1px solid #ffffff22; box-shadow: inset 0 1px 0 #ffffff1c, 0 4px 10px #000a`
            GameObject rondGo = new GameObject("Rond", typeof(RectTransform));
            rondGo.transform.SetParent(btn.transform, false);
            LayoutElement leRond = rondGo.AddComponent<LayoutElement>();
            float rondPx = Px(TabDockRondCss);
            leRond.preferredWidth = rondPx;
            leRond.preferredHeight = rondPx;
            leRond.flexibleWidth = 0f;
            Image rondImg = rondGo.AddComponent<Image>();
            rondImg.sprite = ProceduralUI.RadialDisc(128,
                DesignTokens.Current.dockRondInner, DesignTokens.Current.dockRondOuter);
            rondImg.color = Color.white;
            rondImg.raycastTarget = false;

            // ⛔ CINQUIÈME SITE DE LA MÊME CLASSE (voir `TopBarController.TeinteSurCadran`) : une
            // opacité CSS recopiée telle quelle rend PLUS CLAIR dans un projet en linéaire que dans
            // le navigateur, et l'écart croît avec le contraste. Ici le fond est CONNU — le jonc
            // longe le BORD du rond, et `RadialDisc` y vaut sa couleur de bord — donc la solution
            // est exacte : on garde l'opacité de la CSS et on déplace la couleur.
            // ⚠️ Si elle sort du gamut, on garde le blanc et le log le dit : un dispositif inerte
            // ressemble trait pour trait à un dispositif appliqué.
            bool joncAtteignable;
            Color jonc = MafiaCleanCity.Shell.ProceduralUI.CouleurPourMelangeLineaire(
                Color.white, DesignTokens.Current.dockRondOuter, 0.133f, out joncAtteignable);
            if (!joncAtteignable)
            {
                Debug.LogWarning("[DOCK-sRGB] le jonc du rond : aucune couleur ne reproduit le " +
                                 "mélange sRGB sur ce fond — blanc conservé, l'écart demeure.");
                jonc = Color.white;
            }
            jonc.a = 0.133f;                                           // #ffffff22
            GameObject joncGo = new GameObject("Jonc", typeof(RectTransform));
            joncGo.transform.SetParent(rondGo.transform, false);
            Stretch((RectTransform)joncGo.transform, Vector2.zero, Vector2.zero);
            Image joncImg = joncGo.AddComponent<Image>();
            // `border:1px solid #ffffff22` — UN px CSS, donc mis à l'échelle comme le reste.
            joncImg.sprite = ProceduralUI.Ring(128, 128f * (Px(1f) / rondPx), jonc);
            joncImg.color = Color.white;
            joncImg.raycastTarget = false;

            // ── LA PASTILLE DE PRÉSENCE (`.dockb .disc`, hud-brennar.html:117/199) — FAMILLE seulement ────────────────────────
            // `top:-2px;right:-2px;width:8px;height:8px;border-radius:50%;background:var(--or);border:1.5px solid #0a0f17` : un POINT or,
            // SANS nombre (« pas de badge rouge »). Juge ⊥ r1 de ④, F7 (arbitrage f2, 26/09) : allumé quand `GET /v1/autonomy-reports`
            // sert au moins un rapport ouvert (un lieutenant a « un rapport pour vous »), jamais sur la file d'exceptions (sa carte
            // TRANCHER est déjà sur ④). Éteint par défaut ; `PoserPastilleFamille` le règle sur la valeur servie.
            if (tab == Tab.Org)
            {
                GameObject disc = new GameObject(NomPastilleFamille, typeof(RectTransform));
                disc.transform.SetParent(rondGo.transform, false);
                disc.AddComponent<LayoutElement>().ignoreLayout = true;
                RectTransform drt = (RectTransform)disc.transform;
                drt.anchorMin = drt.anchorMax = new Vector2(1f, 1f);
                drt.pivot = new Vector2(1f, 1f);
                drt.sizeDelta = new Vector2(Px(8f + 2f * 1.5f), Px(8f + 2f * 1.5f));   // le point et son bord de 1,5
                drt.anchoredPosition = new Vector2(Px(2f), Px(2f));                       // top:-2 ; right:-2
                Image bord = disc.AddComponent<Image>();
                bord.sprite = ProceduralUI.RadialDisc(64, DesignTokens.Current.dockRondOuter, DesignTokens.Current.dockRondOuter);
                bord.raycastTarget = false;
                GameObject point = new GameObject("Point", typeof(RectTransform));
                point.transform.SetParent(disc.transform, false);
                Stretch((RectTransform)point.transform, new Vector2(Px(1.5f), Px(1.5f)), new Vector2(-Px(1.5f), -Px(1.5f)));
                Image or = point.AddComponent<Image>();
                or.sprite = ProceduralUI.RadialDisc(64, DesignTokens.Current.hudMoneyUnderlineGold, DesignTokens.Current.hudMoneyUnderlineGold);
                or.raycastTarget = false;
                disc.SetActive(rapportsOuverts > 0);
            }

            // ── L'INDICATEUR D'ACTIF (`.dockb .pointe`) ─────────────────────────────────────
            // `width:14px;height:2px;background:var(--laiton);bottom:-4px` — un TIRET sous le rond,
            // pas un soulignement pleine largeur. Enfant du ROND (donc centré sur lui), hors layout.
            // ⚠️ Le nom `ActiveIndicator` est un CONTRAT : `RefreshTabButtonVisuals` et la garde
            // `ActiveTab_NeverFlatFill_OnlyThinIndicator` le cherchent par ce nom sur le BOUTON.
            GameObject indicatorGo = new GameObject("ActiveIndicator", typeof(RectTransform));
            indicatorGo.transform.SetParent(btn.transform, false);
            indicatorGo.AddComponent<LayoutElement>().ignoreLayout = true;
            RectTransform indicatorRect = (RectTransform)indicatorGo.transform;
            indicatorRect.anchorMin = new Vector2(0.5f, 1f);
            indicatorRect.anchorMax = new Vector2(0.5f, 1f);
            indicatorRect.pivot = new Vector2(0.5f, 1f);
            indicatorRect.sizeDelta = new Vector2(Px(TabDockPointeWidthCss), Px(TabDockPointeHeightCss));
            // `.pointe{bottom:-4px}` — 3 sous le rond, DANS l'écart qui le sépare du libellé.
            // À 4 avec un écart de 4, il traversait le texte (mesuré sur capture : une barre d'or
            // au milieu de « ACCUEIL »).
            // `.pointe{position:absolute;bottom:-4px}` est posé sur `.rond` (qui est
            // `position:relative`) : « bottom:-4 » veut dire que le BAS du tiret est 4 px sous le
            // bas du rond, donc le tiret occupe [rond+2 ; rond+4]. Le libellé, lui, commence à
            // rond+5 (`.dockb{gap:5px}`) — les deux ne se touchent pas.
            // ⛔ En posant le HAUT du tiret à rond+4, il empiétait sur le libellé : mesuré sur
            // capture, une barre d'or au travers de « ACCUEIL ». C'est la même faute que le filet
            // qui traversait le disque et coupait le texte en deux.
            indicatorRect.anchoredPosition = new Vector2(0f,
                -(rondPx + Px(TabDockPointeBasCss - TabDockPointeHeightCss)));
            Image indicatorImg = indicatorGo.AddComponent<Image>();
            indicatorImg.color = DesignTokens.Current.hudHairlineGold;
            indicatorImg.raycastTarget = false;
            indicatorGo.SetActive(false);

            // ── LE LIBELLÉ, SOUS LE ROND (`.dockb`) ────────────────────────────────────────
            // `font-size:8.5px;letter-spacing:.16em;text-transform:uppercase;color:var(--creme-2)`
            GameObject textGo = new GameObject("Label", typeof(RectTransform));
            textGo.transform.SetParent(btn.transform, false);
            AddLayoutElementLocal(textGo, Px(TabDockLabelHeightCss));
            TextMeshProUGUI t = textGo.AddComponent<TextMeshProUGUI>();
            t.font = DesignTokens.Current.primaryFont;
            t.text = LibelleDuDock(label);
            t.fontSize = Px(TabDockLabelSizeCss);
            t.characterSpacing = 16f;                                  // .16em
            t.alignment = TextAlignmentOptions.Top;
            t.color = DesignTokens.Current.hudCremeSecondary;           // --creme-2 #b9ad92
            t.raycastTarget = false;

            tabButtons.Add(btn);
        }

        /// <summary>Refait la mise à l'échelle du CHROME (bandeau + dock) pour la taille de canvas
        /// courante, et reconstruit les bulles.
        ///
        /// ⛔⛔ MÊME DÉFAUT QUE LE FOND DE DISTRICT, ET IL A PRODUIT QUATRE FINDINGS POUR UNE SEULE
        /// CAUSE. `Px()` lit la largeur du canvas au moment de BÂTIR. Une capture hors écran qui
        /// bascule ensuite sur une cible d'une autre taille laisse tout le chrome à l'échelle
        /// d'avant. Un juge visuel ⊥ a mesuré, sans savoir d'où ça venait : barre 367,7 pour 392
        /// (0,938) · rond du dock 42,8 pour 46,0 (0,930) · chasse de « ARGENT » −16 % · position de
        /// l'aile gauche. **0,9375 = 1080/1152**, le rapport des `scaleFactor` entre la cible et la
        /// vue de jeu — pas quatre défauts de dessin, un seul défaut de MESURE.
        ///   ★ Et le juge avait donné le signe qui le désigne : l'écart de chasse était SÉLECTIF —
        ///     −16 % sur « ARGENT » dans le bandeau, −2 % sur « FAMILLE » dans le dock, même fonte,
        ///     même écran. *Un défaut sélectif désigne son conteneur*, et les deux conteneurs
        ///     n'avaient pas été bâtis au même moment.
        ///
        /// ⛔⛔ ROUND 15 — CE QUE CETTE MÉTHODE FAIT ENCORE, ET CE QU'ELLE NE FAIT PLUS. `Px()` ne
        /// lit plus AUCUNE géométrie de Canvas (voir son docstring) : elle rend désormais la MÊME
        /// constante à CHAQUE appel, qu'on soit à la construction ou ici. ⇒ pour le CHROME
        /// (`TopBarSlot`/`TabBarRoot`.sizeDelta, `echelleRt.localScale`, tous les paddings/tailles
        /// du dock), cette méthode est devenue un NO-OP GÉOMÉTRIQUE — elle réécrit EXACTEMENT ce
        /// que `BuildLayout()`/`BuildTabBar()` avaient déjà posé, jamais autre chose. Ce qu'elle
        /// fait ENCORE réellement : republier `SafeAreaInsetsLocal()` (dépend de
        /// `Screen.safeArea`/`Screen.height`, PAS de `Px()` — légitimement différent si l'appelant a
        /// changé la cible de rendu depuis `BuildLayout()`) et RECONSTRUIRE les 4 bulles du dock
        /// (utile si `CurrentTab` a changé entre-temps, via `RefreshTabButtonVisuals`). Un appelant
        /// qui n'a besoin QUE de ça (le cas des deux sites de test connus, §0.4/`ce fichier`) peut
        /// continuer à l'appeler sans risque : elle ne peut plus DIVERGER de `BuildLayout()`, elle
        /// ne peut que la RÉPÉTER. ⇒ Se déclare à l'exécution (ligne ci-dessous) : un dispositif qui
        /// continue de tourner sans plus rien réparer doit le DIRE, pas rester silencieusement
        /// invoqué comme s'il réparait encore quelque chose (socle CLAUDE.md, « un dispositif
        /// conditionnel doit imprimer s'il s'est activé »).</summary>
        public void RebatirChromePourResolutionCourante()
        {
            if (ShellCanvas == null || TopBarSlot == null || TabBarRoot == null) return;
            Debug.Log("[Charpente] RebatirChromePourResolutionCourante() a tourné — depuis round 15, " +
                       "Px() ne lit plus la géométrie du Canvas : la re-pose du chrome (bandeau/dock) " +
                       "ci-dessous est un NO-OP géométrique (mêmes valeurs qu'à BuildLayout()). Ce qui " +
                       "change réellement ici : les insets de zone sûre et l'état visuel des onglets.");
            Canvas.ForceUpdateCanvases();

            float k = FacteurEchelle();
            TopBarSlot.sizeDelta = new Vector2(0, Px(TopBarHauteurCss));
            Transform echelle = TopBarSlot.Find("TopBarEchelle");
            if (echelle != null)
            {
                var echelleRt = (RectTransform)echelle;
                echelleRt.sizeDelta = new Vector2(TopBarLargeurCss, TopBarHauteurCss);
                echelleRt.localScale = new Vector3(k, k, 1f);
            }

            (float topSafe, float bottomSafe) = SafeAreaInsetsLocal();
            TopBarSlot.anchoredPosition = new Vector2(0f, -topSafe);
            TabBarRoot.sizeDelta = new Vector2(0, Px(TabDockHauteurCss));
            TabBarRoot.anchoredPosition = new Vector2(0f, bottomSafe);

            HorizontalLayoutGroup hlg = TabBarRoot.GetComponent<HorizontalLayoutGroup>();
            if (hlg != null)
            {
                hlg.padding = new RectOffset(0, 0,
                    Mathf.RoundToInt(Px(TabDockPadHautCss)), Mathf.RoundToInt(Px(TabDockPadBasCss)));
                hlg.spacing = Px(TabDockEcartCss);
            }

            // Les bulles se reconstruisent : leurs tailles sont posées à la construction (rond,
            // écart, corps du libellé, tiret) et aucune ne se recalcule toute seule.
            Transform fondu = TabBarRoot.Find("DockFondu");
            for (int i = TabBarRoot.childCount - 1; i >= 0; i--)
            {
                Transform enf = TabBarRoot.GetChild(i);
                if (fondu != null && enf == fondu) continue;
                DestroyImmediate(enf.gameObject);
            }
            tabButtons.Clear();
            // MÊME source que `BuildTabBar` (design §3.1) — jamais recopiée : c'est ce chemin de
            // reconstruction (le second des deux que F0.2 doit couvrir) qui, avant la fusion en
            // liste unique, pouvait diverger silencieusement de la construction initiale.
            foreach ((Tab onglet, string libelle) in DockRatifie) AddTabButton(onglet, libelle);
            if (fondu != null) fondu.SetAsFirstSibling();
            RefreshTabButtonVisuals();

            Canvas.ForceUpdateCanvases();
            PublierInsetsDuChrome();
        }

        private void RefreshTabButtonVisuals()
        {
            // ⚠️ MÊME ORDRE QUE `BuildTabBar`, LU À LA MÊME SOURCE (`DockRatifie`, design §3.1) —
            // plus recopié. C'était la 3e des trois listes parallèles que ce fichier dénonçait
            // lui-même comme une dette : un membre laissé ici décalait tous les indices et posait
            // l'indicateur d'actif sur la mauvaise bulle. Une seule liste, trois lecteurs.
            for (int i = 0; i < tabButtons.Count && i < DockRatifie.Length; i++)
            {
                bool active = DockRatifie[i].onglet == ongletSignale;
                // HUD v3.1 cohérence (2026-08-21, demandé par le contrôleur — voir BuildTabBar) :
                // le fond du bouton reste `surfaceRow` dans LES DEUX états (jamais d'aplat coloré
                // pour signaler l'actif — doctrine « l'or jamais en aplat », W3.U2/C5). L'actif se
                // signale par le filet `ActiveIndicator` (laiton, `hudHairlineGold` — MÊME token que
                // TopBarController, un seul or dans tout le chrome) + le libellé teinté. Remplace le
                // repointage sur `chromeTabActive` (W3.U2/C5, D5) : ce token reste défini (canon
                // gdd/14, scellé) mais n'est plus référencé ici — ChromeTabAccentAllowlistPlayModeTests
                // .C5F2 ne le trackait de toute façon jamais (son motif porte sur l'accès au token DE
                // L'AUTRE nom — PARAPHRASE délibérée, socle CLAUDE.md : citer verbatim ce littéral ici
                // le compterait dans le SCAN LUI-MÊME que cette phrase décrit, faussant l'allowlist de
                // C5F2 — vu 2026-08-21, régression mesurée puis retirée dans le même lot).
                Transform indicator = tabButtons[i].transform.Find("ActiveIndicator");
                if (indicator != null) indicator.gameObject.SetActive(active);
                // ⚠️ LE LIBELLÉ NE CHANGE PLUS DE COULEUR. La maquette (`hud-brennar.html` l.109-116)
                // met TOUS les libellés en `--creme-2` et ne distingue l'actif QUE par `.pointe` —
                // le tiret laiton sous le rond. Je teintais le libellé en plus : deux signaux d'or
                // pour une seule information, et la doctrine « un seul or dans le chrome » s'en
                // trouvait diluée.
                // ★ Et c'est le bon choix d'accessibilité : l'état est porté par une FORME qui
                // apparaît, pas par une teinte — un daltonien lit le tiret, pas la nuance.
                TextMeshProUGUI t = tabButtons[i].GetComponentInChildren<TextMeshProUGUI>();
                if (t != null) t.color = DesignTokens.Current.hudCremeSecondary;   // --creme-2
            }
        }

        private void EnsureEventSystem()
        {
            if (FindFirstObjectByType<EventSystem>() == null)
            {
                GameObject es = new GameObject("EventSystem", typeof(EventSystem));
                es.AddComponent<InputSystemUIInputModule>();
            }
        }

        private static void Stretch(RectTransform rt, Vector2 offMin, Vector2 offMax)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = offMin;
            rt.offsetMax = offMax;
        }

        // BuildLayout (Canvas réutilisé) — détruit un slot NOMMÉ laissé par un AppShell antérieur
        // jamais démonté, s'il existe. `Find` ne cherche que les enfants DIRECTS de `canvasTransform`
        // (les 3 slots sont toujours des enfants directs du Canvas, jamais nichés) — suffisant ici,
        // contrairement à la garde de test qui doit rester insensible à la profondeur pour le
        // CONTENU d'un locataire (elle balaie par type de composant, pas par nom direct).
        private static void DestroyExistingSlot(Transform canvasTransform, string childName)
        {
            Transform existing = canvasTransform.Find(childName);
            if (existing != null) Object.Destroy(existing.gameObject);
        }
    }
}
