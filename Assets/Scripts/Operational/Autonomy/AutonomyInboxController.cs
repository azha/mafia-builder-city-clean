using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
using MafiaCleanCity.CityMap; // REUSE AuthClient (signin → Bearer)
using MafiaCleanCity.Shell;
using MafiaCleanCity.Theme;
using TMPro;

namespace MafiaCleanCity.Operational.Autonomy
{
    // ㉔ `screen_c7` — AUTONOMY INBOX.
    //
    // ⚠️ L'EN-TÊTE PORTAIT LE MAUVAIS IDENTIFIANT : il disait « screen_7 », qui est l'Unconformity
    // Ledger — un AUTRE écran. `front.md` le signalait et demandait la correction « dans le même
    // commit que le premier travail sur cet écran », parce qu'un identifiant faux dans un en-tête
    // VOYAGE : il est recopié dans les commits, les rapports et les mandats avant que quiconque
    // ouvre le fichier.
    //
    // ✅ ATTEIGNABLE DEPUIS LE 2026-09-02 SOIR — et l'énoncé qui disait le contraire tenait ici
    // même jusqu'au 2026-09-03. Son chemin de montage reste le même,
    // `DashboardController.OpenNav(NavTarget.Autonomy)` : ce qui a changé est un cran EN AMONT —
    // le shell monte désormais le Dashboard en surimpression à l'ouverture de session
    // (`AppShell.cs:441` et `:546`), donc le bouton existe à l'écran dès le démarrage.
    // `LocataireJoignabilitePlayModeTests` (catégorie `Joignabilite`) le prouve par fermeture
    // TRANSITIVE : 23 locataires déclarés, 23 atteints depuis `AppShell`, 0 orphelin.
    // ⇒ CE QUE CE RENVERSEMENT ENSEIGNE, et c'est plus utile que le fait : l'énoncé était exact à
    // sa date, il nommait le bon mécanisme, et il est devenu faux sans qu'une seule ligne de CE
    // fichier bouge — parce qu'il décrivait l'état d'un VOISIN. Un commentaire qui parle de ce que
    // quelqu'un d'autre fait se périme sans prévenir, et personne ne revient le lire.
    // ⚠️ Ce qui reste vrai : cet écran n'a PAS d'entrée propre dans le menu « Plus ». Il dépend du
    // Dashboard. Le jour où le Dashboard cesse d'être monté au démarrage, il redevient injoignable
    // — et c'est la garde `Joignabilite` qui rougira, pas ce commentaire.
    //
    // ⛔ NON REVU — jalon 2026-09-05.
    //
    // ㉔ EST UN BIPEUR (juge visuel r-pixel 22/12 ; maquette `ecrans-brennar-6.html` cadres 25-30) : la coque et la marque, l'écran LCD
    // vert à chasse fixe, les trois touches, le clavier. Quatre vues locales (liste, message, options, réponse), aucun geste serveur neuf :
    // 1/2 = `resolve` (A/B), OPTIONS 1/2/3 = les trois décisions de plafond que ⑧ envoie déjà (`SendDecision`). Une touche sans rôle dans
    // la vue courante est un DESSIN (ni `Button` ni raycast).
    //
    // IMPLEMENTS: spec §4-T4 — surface RÉDUITE : the pending report list with
    // per-issue option blocks + Choose A/B buttons, decided state, outcome display, EmptyState. One-way screen (no
    // Back). Honest deferral (M1 Dashboard precedent): budget-band gauge, SendDecision controls, sort/filter, Loading-
    // Partial-Offline-Error rich states are NOT built in this slice — land with canon completion (spec §8).
    // -- session:2026-06-10 (Phase-21 T4) --
    //
    // Scan discipline: every TrackText'ed string is digit-free (closed labels + static captions only).
    // Producer text (lieutenant ids, age counts, label_key, refused_action, outcome, errors) = CHROME (component-
    // tracked only — an i18n key or id may carry digits).
    public class AutonomyInboxController : MonoBehaviour, MafiaCleanCity.Shell.IShellTenant
    {
        [Header("Backend")]
        private string baseUrlPose;   // posée par un appelant (tests, shell) ; sinon la source unique
        private string baseUrl { get => baseUrlPose ?? MafiaCleanCity.AdresseDuBack.Url; set => baseUrlPose = value; }
        // Paire de démo (éditeur seulement, IdentiteDeDemo), semée par Tools/seed_operational_demo.mjs — en COMMENTAIRE, pas en attribut : le texte d'un attribut part dans l'APK (f2 26/09).
        [SerializeField] private string demoIdentifier = MafiaCleanCity.IdentiteDeDemo.Operationnelle;
        [SerializeField] private string demoPassword = MafiaCleanCity.IdentiteDeDemo.MotDePasseOperationnel;

        // ---- Public state (PlayMode test hooks) ----
        public bool IsAuthenticated { get; private set; }
        public string Token { get; private set; }
        public string AuthError { get; private set; }
        public bool ReportsLoaded { get; private set; }
        public string ReportsError { get; private set; }
        public AutonomyReportDto[] Reports { get; private set; } = Array.Empty<AutonomyReportDto>();
        public string LastOutcome { get; private set; }
        public string LastError { get; private set; }
        /// <summary>Garde de classe des refus (f2 2026-09-26) — la phrase MONTRÉE quand le geste échoue : la phrase SERVIE du refus
        /// (`client.DernierePhraseDeRefus`), sinon celle de l'écran. `LastError` reste TECHNIQUE (code + message), jamais affiché.</summary>
        public string PhraseDuRefus { get; private set; }
        /// <summary>Closed-label + static-caption strings shown to the player — the no-raw-scalar scan corpus.</summary>
        public IReadOnlyList<string> RenderedTexts => renderedTexts;

        private readonly List<string> renderedTexts = new List<string>();
        private TMP_FontAsset font;
        private AuthClient auth;
        private AutonomyClient client;
        private bool initialized;
        private bool resolving;

        // House teardown flag (BuildingCardController precedent) — covers coroutines resumed by an external
        // PlayMode runner after an inter-fixture teardown.
        private bool destroyed;
        private void OnDestroy() { destroyed = true; }
        private bool Destroyed => destroyed || this == null;

        private void Start()
        {
            EnsureInitialized();
            StartCoroutine(Boot());
        }

        private void EnsureInitialized()
        {
            if (initialized) return;
            initialized = true;
            font = DesignTokens.Current.primaryFont;
            auth = new AuthClient { BaseUrl = baseUrl };
            client = new AutonomyClient { BaseUrl = baseUrl };
            BuildLayout();
            EnsureEventSystem();
        }

        private IEnumerator Boot()
        {
            yield return SignIn();
            if (!IsAuthenticated) yield break;
            yield return LoadReports();
        }

        public IEnumerator SignIn()
        {
            EnsureInitialized();
            if (IsAuthenticated) yield break;
            string token = null, err = null;
            yield return DemoIdentityResolver.ResolveAndSignIn(auth,
                DemoIdentityResolver.OperationalIdentifierEnvVar, DemoIdentityResolver.OperationalPasswordEnvVar,
                demoIdentifier, demoPassword, t => token = t, e => err = e);
            if (err != null || string.IsNullOrEmpty(token))
            {
                AuthError = err ?? "sign-in returned no token";
                Debug.LogError($"[AutonomyInbox] auth failed: {AuthError}");
                yield break;
            }
            Token = token;
            IsAuthenticated = true;
        }

        /// <summary>TD-938, ruling f2 11/11 (Q1/Q4) : [Lire maintenant] de la carte de tête dont le commit est REFUSÉ ouvre quand même les rapports et y
        /// AFFICHE la phrase SERVIE du refus — dans la ligne `Error` existante de `Render()` (aucun élément neuf). Vide ou null ⇒ RIEN (jamais effacer
        /// une phrase posée, jamais un second repli : celui de `Resolve` est déjà celui de l'écran). Appelé dans la fenêtre synchrone du montage
        /// (avant `Start()`) : le premier `Render()` de `LoadReports` la lit ; si la mise en page existe déjà (`initialized`), on re-rend.</summary>
        public void AnnoncerUnRefus(string phraseServie)
        {
            if (string.IsNullOrWhiteSpace(phraseServie)) return;
            PhraseDuRefus = phraseServie;
            if (initialized) Render();
        }

        /// <summary>IShellTenant token injection (B1, hud-session-arbitrages-design.md §1.2) — set
        /// directly by the shell BEFORE Start() runs (synchronous MountTenant<T> window). Mirrors
        /// DashboardController.SetToken; SignIn()'s own `if (IsAuthenticated) yield break;` guard
        /// then no-ops without further changes.</summary>
        public void SetToken(string token)
        {
            Token = token;
            IsAuthenticated = !string.IsNullOrEmpty(token);
        }

        /// <summary>Crochet de test (patron `RendrePourTest`) : pose des rapports FABRIQUÉS puis appelle le MÊME `Render()` que `LoadReports()`, sans
        /// réseau — la LISTE des messages (cadre 25) ; avec `resultat`, l'état « après votre réponse » (cadre 29) du premier message. Ne prouve jamais
        /// que le back sert ces corps. Synchrone : `Start()` (qui signe) ne tourne pas tant qu'aucune frame ne passe.</summary>
        public void RendrePourTest(AutonomyReportDto[] rapports, string resultat = null)
        {
            EnsureInitialized();
            Reports = rapports ?? Array.Empty<AutonomyReportDto>();
            ReportsLoaded = true;
            LastOutcome = resultat;   // TD-847 : le jeton que `Resolve` poserait
            vue = VueDuBipeur.Liste;
            saisie = null;
            selection = -1;
            var messages = Messages();
            if (!string.IsNullOrEmpty(resultat) && messages.Count > 0) PoserLaReponse(messages[0].Rapport, messages[0].Point, "A");
            Render();
        }

        /// <summary>Fetch pending autonomy reports + render the rows (EmptyState when none). Re-entrancy is SERIALIZED
        /// (the DashboardController.LoadDashboard precedent): a Boot() self-load racing a test-driven load on the
        /// shared Reports/ReportsError fields is the documented intermittent-flake shape — a second caller WAITS for
        /// the in-flight load instead of clobbering it.</summary>
        private bool isLoading;
        public IEnumerator LoadReports()
        {
            EnsureInitialized();

            // ⛔ SANS CETTE LIGNE, LA CONVERSION i18n EST INERTE — `Libelle.De` rend son LITTÉRAL
            // tant que `I18nCatalog` est vide. *Convertir et amorcer sont deux gestes* : le
            // premier se voit dans le diff, le second ne se voit nulle part, et rien ne rougit
            // quand il manque puisque le repli est byte-identique au texte d'origine.
            yield return MafiaCleanCity.I18n.I18nCatalog.Amorcer(
                new MafiaCleanCity.I18n.I18nClient { BaseUrl = baseUrl }, Token);
            if (isLoading)
            {
                while (isLoading && this != null) yield return null;
                yield break;
            }
            isLoading = true;
            ReportsLoaded = false;
            ReportsError = null;
            AutonomyReportDto[] reports = null;
            yield return client.GetReports(Token,
                r => reports = r,
                (code, msg) => ReportsError = $"{code}: {msg}");
            if (Destroyed) { isLoading = false; yield break; }
            if (reports == null)
            {
                Debug.LogError($"[AutonomyInbox] load failed: {ReportsError}");
                RenderError();
                isLoading = false;
                yield break;
            }
            Reports = reports;
            ReportsLoaded = true;
            Render();
            isLoading = false;
        }

        /// <summary>Resolve one issue (chosen = "A" or "B"). Serialized via the resolving guard (one at a time).
        /// On ok: LastOutcome set + re-render via LoadReports (decided state). On err: LastError set + Render().</summary>
        public IEnumerator Resolve(AutonomyReportDto report, AutonomyIssueDto issue, string chosen)
        {
            if (resolving) yield break;
            resolving = true;
            LastError = null;
            PhraseDuRefus = null;
            ResolveIssueResponse dto = null;
            string err = null;
            yield return client.ResolveIssue(report.report_id, issue.issue_id, chosen, Token,
                r => dto = r,
                (code, msg) => err = $"{code}: {msg}");
            if (Destroyed) { resolving = false; yield break; }
            if (err != null)
            {
                LastError = err;
                PhraseDuRefus = client.DernierePhraseDeRefus
                    ?? MafiaCleanCity.I18n.Libelle.Gabarit("autonomie.refus.votre_choix_n_a_pas_ete_enregistre_reessayez",
                                                          "Votre choix n\u2019a pas été enregistré. Réessayez.");   // table 70
                Render();
                resolving = false;
                yield break;
            }
            LastOutcome = dto != null ? dto.outcome : "";
            PoserLaReponse(report, issue, chosen);
            resolving = false;
            yield return LoadReports();
        }

        // ---- les quatre vues du bipeur ----

        /// <summary>La liste (cadres 25/27/30), le message ouvert (26), OPTIONS (28), après la réponse (29). Locales : aucune n'est servie.</summary>
        public enum VueDuBipeur { Liste, Message, Options, Reponse }
        public VueDuBipeur Vue => vue;

        /// <summary>Un message = UN point d'un rapport ouvert.</summary>
        private struct MessageRecu
        {
            public AutonomyReportDto Rapport;
            public AutonomyIssueDto Point;
        }

        private VueDuBipeur vue = VueDuBipeur.Liste;
        private VueDuBipeur vueAvantOptions = VueDuBipeur.Liste;
        private AutonomyReportDto rapportOuvert;   // les DTO du geste : relus par identifiant après un rechargement
        private AutonomyIssueDto pointOuvert;
        private string saisie;                     // "A"/"B" (message) ou "1".."3" (options) — tapé, pas encore envoyé
        private string choixEnvoye;
        private int selection = -1;                // message choisi à la liste ; -1 = le premier, sans liseré
        private bool optionFaite;                  // la dernière décision de plafond a été acceptée
        private readonly Dictionary<string, List<KeyValuePair<string, string>>> marges = new Dictionary<string, List<KeyValuePair<string, string>>>();

        private List<MessageRecu> Messages()
        {
            var liste = new List<MessageRecu>();
            foreach (AutonomyReportDto r in Reports)
            {
                if (r == null || r.issues == null) continue;
                foreach (AutonomyIssueDto i in r.issues) liste.Add(new MessageRecu { Rapport = r, Point = i });
            }
            return liste;
        }

        private static bool EstDecide(AutonomyIssueDto i) => !string.IsNullOrEmpty(i.decided);

        /// <summary>Toucher un message de la liste (ou OK / LIRE) : l'ouvre, et lit la marge du lieutenant.</summary>
        public void OuvrirLeMessage(AutonomyReportDto rapport, AutonomyIssueDto point)
        {
            rapportOuvert = rapport;
            pointOuvert = point;
            Aller(VueDuBipeur.Message);
            if (Application.isPlaying && IsAuthenticated && rapport != null && !string.IsNullOrEmpty(rapport.lieutenant_id))
                StartCoroutine(LireLaMarge(rapport.lieutenant_id));
        }

        public void AfficherLaListe() => Aller(VueDuBipeur.Liste);

        /// <summary>OPTIONS : « traiter la cause » (cadre 28), pour le lieutenant du message.</summary>
        public void OuvrirLesOptions(AutonomyReportDto rapport, AutonomyIssueDto point)
        {
            rapportOuvert = rapport;
            pointOuvert = point;
            vueAvantOptions = vue;
            Aller(VueDuBipeur.Options);
        }

        /// <summary>Crochet de test : la marge telle que `GetBudgetBands` la rendrait (captures sans réseau).</summary>
        public void PoserLaMargePourTest(string lieutenantId, List<KeyValuePair<string, string>> bandes)
        {
            marges[lieutenantId] = bandes;
            Render();
        }

        private void Aller(VueDuBipeur v)
        {
            vue = v;
            saisie = null;
            optionFaite = false;
            PhraseDuRefus = null;
            LastError = null;
            Render();
        }

        private void Taper(string valeur)
        {
            saisie = valeur;
            Render();
        }

        private void PoserLaReponse(AutonomyReportDto rapport, AutonomyIssueDto point, string choix)
        {
            vue = VueDuBipeur.Reponse;
            rapportOuvert = rapport;
            pointOuvert = point;
            choixEnvoye = choix;
            saisie = null;
        }

        private void Envoyer()
        {
            if (string.IsNullOrEmpty(saisie) || pointOuvert == null) return;
            StartCoroutine(Resolve(rapportOuvert, pointOuvert, saisie));
        }

        private IEnumerator LireLaMarge(string lieutenantId)
        {
            List<KeyValuePair<string, string>> bandes = null;
            yield return client.GetBudgetBands(lieutenantId, Token, b => bandes = b,
                (code, msg) => Debug.LogWarning($"[AutonomyInbox] marge non lue : {code} {msg}"));
            if (Destroyed || bandes == null) yield break;
            marges[lieutenantId] = bandes;
            if (vue == VueDuBipeur.Message) Render();
        }

        /// <summary>OPTIONS 1/2/3 : les trois décisions de plafond que ⑧ envoie déjà (`reset_budget`, `raise_ceiling`, `override_one_shot`).</summary>
        public IEnumerator Decider(string genre)
        {
            if (resolving || rapportOuvert == null) yield break;
            resolving = true;
            LastError = null;
            PhraseDuRefus = null;
            string lieutenant = rapportOuvert.lieutenant_id;
            bool fait = false;
            string err = null;
            yield return client.SendDecision(lieutenant, genre, Token, () => fait = true, (code, msg) => err = $"{code}: {msg}");
            resolving = false;
            if (Destroyed) yield break;
            saisie = null;
            if (!fait)
            {
                LastError = err;
                PhraseDuRefus = client.DernierePhraseDeRefus
                    ?? MafiaCleanCity.I18n.Libelle.Gabarit("autonomie.refus.votre_choix_n_a_pas_ete_enregistre_reessayez",
                                                          "Votre choix n\u2019a pas été enregistré. Réessayez.");
                Render();
                yield break;
            }
            optionFaite = true;
            Render();
            yield return LireLaMarge(lieutenant);
        }

        // ---- les mots ----

        /// <summary>« De {nom} · {âge} » n'a plus de ligne : le nom titre le message, l'âge coiffe la bulle. Nom absent ⇒ « votre lieutenant », JAMAIS l'identifiant.</summary>
        public static string NomDuLieutenant(AutonomyReportDto report)
        {
            string nom = report != null && report.lieutenant != null && !string.IsNullOrWhiteSpace(report.lieutenant.name)
                ? report.lieutenant.name : null;
            return nom ?? MafiaCleanCity.I18n.Libelle.De("autonomie", "entete", "votre lieutenant");
        }

        /// <summary>L'âge d'un rapport en cycles : « Ce cycle » (0), « 1 cycle », « {n} cycles ».</summary>
        public static string AgeDuRapport(int cycles) =>
            MafiaCleanCity.I18n.Libelle.Gabarit("autonomie.age.cycles", "{n, plural, =0 {Ce cycle} one {# cycle} other {# cycles}}",
                new Dictionary<string, string> { { "n", cycles.ToString(System.Globalization.CultureInfo.InvariantCulture) } });

        /// <summary>RD-T4 : ce que le serveur appliquera sans réponse (`applied_if_unanswered`), dit avec le CHIFFRE de l'option ; toute autre
        /// valeur ("" : null servi ou clé absente) ⇒ null, l'écran ne promet rien. Clé EXPLICITE : dérivée du texte, elle ne serait pas celle du back.</summary>
        private static string PhraseSansReponse(AutonomyIssueDto point)
        {
            string n = point.applied_if_unanswered == "A" ? "1" : point.applied_if_unanswered == "B" ? "2" : null;
            return n == null ? null : MafiaCleanCity.I18n.Libelle.Gabarit("autonomie.bipeur.sans_reponse_n_s_appliquera", "Sans réponse, {n} s’appliquera seule",
                new Dictionary<string, string> { { "n", n } });
        }

        /// <summary>`refused_action` est l'ARCHÉTYPE du lieutenant (producteur du back) : la phrase dit ce qu'il n'a pas fait, jamais le jeton.</summary>
        public static string PhraseDuRefusDAgir(string archetype)
        {
            switch (archetype)
            {
                case "COOK": return MafiaCleanCity.I18n.Libelle.De("autonomie", "bipeur", "A refusé de cuisiner.");
                case "LOGISTICS": return MafiaCleanCity.I18n.Libelle.De("autonomie", "bipeur", "A refusé d’expédier.");
                case "DISTRIBUTION": return MafiaCleanCity.I18n.Libelle.De("autonomie", "bipeur", "A refusé de ramasser.");
                case "LAUNDERING": return MafiaCleanCity.I18n.Libelle.De("autonomie", "bipeur", "A refusé de blanchir.");
                case "BOOKKEEPER": return MafiaCleanCity.I18n.Libelle.De("autonomie", "bipeur", "A refusé de déposer.");
                case "SECURITY": return MafiaCleanCity.I18n.Libelle.De("autonomie", "bipeur", "A refusé de réparer.");
                default: return MafiaCleanCity.I18n.Libelle.De("autonomie", "bipeur", "A refusé d’agir.");
            }
        }

        private static string MetierDe(string archetype)
        {
            switch (archetype)
            {
                case "COOK": return MafiaCleanCity.I18n.Libelle.De("famille", "archetype", "Cuisinier");
                case "LOGISTICS": return MafiaCleanCity.I18n.Libelle.De("famille", "archetype", "Logistique");
                case "DISTRIBUTION": return MafiaCleanCity.I18n.Libelle.De("famille", "archetype", "Distribution");
                case "LAUNDERING": return MafiaCleanCity.I18n.Libelle.De("famille", "archetype", "Blanchiment");
                case "BOOKKEEPER": return MafiaCleanCity.I18n.Libelle.De("famille", "archetype", "Comptable");
                case "SECURITY": return MafiaCleanCity.I18n.Libelle.De("famille", "archetype", "Sécurité");
                case "MUSCLE": return MafiaCleanCity.I18n.Libelle.De("famille", "archetype", "Gros bras");
                case "FACILITY_MANAGER": return MafiaCleanCity.I18n.Libelle.De("famille", "archetype", "Intendant");
                default: return MafiaCleanCity.I18n.Libelle.De("famille", "archetype", "Inconnu");
            }
        }

        private static string CategorieEnMots(string categorie)
        {
            switch (categorie)
            {
                case "PRODUCTION_OPS": return MafiaCleanCity.I18n.Libelle.De("autonomie", "categorie", "Production.");
                case "LOGISTICS_ROUTING": return MafiaCleanCity.I18n.Libelle.De("autonomie", "categorie", "Logistique.");
                case "DISTRIBUTION_DISPATCH": return MafiaCleanCity.I18n.Libelle.De("autonomie", "categorie", "Distribution.");
                case "LAUNDERING_FLOW": return MafiaCleanCity.I18n.Libelle.De("autonomie", "categorie", "Blanchiment.");
                case "SECURITY_RESPONSE": return MafiaCleanCity.I18n.Libelle.De("autonomie", "categorie", "Sécurité.");
                case "BOOKKEEPING_AUDIT": return MafiaCleanCity.I18n.Libelle.De("autonomie", "categorie", "Comptes.");
                case "CROSS_CATEGORY_INCIDENT": return MafiaCleanCity.I18n.Libelle.De("autonomie", "categorie", "Incident.");
                default: return null;
            }
        }

        private static string CaseDeMarge(string categorie)
        {
            switch (categorie)
            {
                case "PRODUCTION_OPS": return MafiaCleanCity.I18n.Libelle.De("autonomie", "marge", "Prod");
                case "LOGISTICS_ROUTING": return MafiaCleanCity.I18n.Libelle.De("autonomie", "marge", "Logi");
                case "DISTRIBUTION_DISPATCH": return MafiaCleanCity.I18n.Libelle.De("autonomie", "marge", "Dist");
                case "LAUNDERING_FLOW": return MafiaCleanCity.I18n.Libelle.De("autonomie", "marge", "Blan");
                case "SECURITY_RESPONSE": return MafiaCleanCity.I18n.Libelle.De("autonomie", "marge", "Secu");
                case "BOOKKEEPING_AUDIT": return MafiaCleanCity.I18n.Libelle.De("autonomie", "marge", "Cpte");
                default: return MafiaCleanCity.I18n.Libelle.De("autonomie", "marge", "Inci");
            }
        }

        public static string PhraseDuResultat(string jeton)
        {
            switch (jeton)
            {
                case "NOOP": return MafiaCleanCity.I18n.Libelle.De("autonomie", "resultat", "Rien n’a changé.");
                case "COOK_STARTED": return MafiaCleanCity.I18n.Libelle.De("autonomie", "resultat", "Cuisson lancée.");
                case "COOK_REFINED": return MafiaCleanCity.I18n.Libelle.De("autonomie", "resultat", "Cuisson affinée.");
                case "COLLECTED": return MafiaCleanCity.I18n.Libelle.De("autonomie", "resultat", "Ramassage fait.");
                case "DISPATCHED": return MafiaCleanCity.I18n.Libelle.De("autonomie", "resultat", "Envoi parti.");
                case "INJECTED": return MafiaCleanCity.I18n.Libelle.De("autonomie", "resultat", "Argent injecté.");
                case "INJECTED_CONSERVATIVE": return MafiaCleanCity.I18n.Libelle.De("autonomie", "resultat", "Argent injecté, prudemment.");
                case "DEPOSITED": return MafiaCleanCity.I18n.Libelle.De("autonomie", "resultat", "Déposé.");
                case "DEPOSITED_RESERVE": return MafiaCleanCity.I18n.Libelle.De("autonomie", "resultat", "Déposé en réserve.");
                case "REPAIRED": return MafiaCleanCity.I18n.Libelle.De("autonomie", "resultat", "Réparé.");
                case "HELD": return MafiaCleanCity.I18n.Libelle.De("autonomie", "resultat", "Mis en attente.");
                case "DEFERRED": return MafiaCleanCity.I18n.Libelle.De("autonomie", "resultat", "Reporté.");
                case "LEFT_TO_RIDE": return MafiaCleanCity.I18n.Libelle.De("autonomie", "resultat", "Laissé tel quel.");
                default: return MafiaCleanCity.I18n.Libelle.De("autonomie", "resultat", "C’est fait.");
            }
        }

        // Closed outcome band → mot (digit-free — TRACKED).
        private static string OutcomeLabel(string b)
        {
            switch (b) {
                case "MINIMAL": return MafiaCleanCity.I18n.Libelle.De("autonomie", "etat", "conséquence minime");
                case "TRADEOFF": return MafiaCleanCity.I18n.Libelle.De("autonomie", "etat", "un compromis");
                case "ELEVATED_EXPOSURE": return MafiaCleanCity.I18n.Libelle.De("autonomie", "etat", "on s'expose");
                case "OPPORTUNITY_COST": return MafiaCleanCity.I18n.Libelle.De("autonomie", "etat", "on laisse passer quelque chose");
                default: return MafiaCleanCity.I18n.Libelle.De("autonomie", "etat", "Inconnu");   // D11 : même clé, sans la jauge (back 7330eaad)
            }
        }

        private static string LibelleDOption(AutonomyOptionDto option) =>
            // ㉔:338 (atelier ④) — la clé d'option se résout par le BUNDLE quand il la sert, sinon elle se montre nue.
            MafiaCleanCity.I18n.I18nCatalog.Connait(option.label_key)
                ? MafiaCleanCity.I18n.I18nCatalog.Traduire(option.label_key) : option.label_key;

        /// <summary>L'écran LCD n'a pas d'accents (maquette : « EPUISEE », « D EXPEDIER ») — un style de l'objet, pas du texte servi.</summary>
        public static string Lcd(string texte)
        {
            if (string.IsNullOrEmpty(texte)) return texte;
            var sb = new System.Text.StringBuilder(texte.Length);
            foreach (char c in texte.Normalize(System.Text.NormalizationForm.FormD))
            {
                if (System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c) == System.Globalization.UnicodeCategory.NonSpacingMark) continue;
                sb.Append(c == '\u2019' || c == '\'' ? ' ' : c);
            }
            return sb.ToString().Normalize(System.Text.NormalizationForm.FormC);
        }

        // W3.U1 C1 (design D2) — optional parent-of-mount the AppShell renseigne BEFORE Start() runs.
        // See DashboardController.mountParent for the full rationale (byte-identical mechanism here).
        private Transform mountParent;
        public void SetMountParent(Transform parent) => mountParent = parent;

        // --------------------------------------------------------------- la coque (montée une fois)

        // Les teintes de la maquette (`.burner`, `.lcd` et leurs enfants, `ecrans-brennar-6.html`). Propres à cet objet : aucun jeton ne les porte.
        private static Color Teinte6(string hex) => ColorUtility.TryParseHtmlString(hex, out Color c) ? c : Color.magenta;
        private static Color Plein(Color c) { c.a = 1f; return c; }
        private static Color LcdHaut => Teinte6("#16260f");
        private static Color LcdBas => Teinte6("#101c0b");
        private static Color LcdCase => Teinte6("#0f1c0a");
        private static Color LcdTrait => Teinte6("#2c4a1e");
        private static Color LcdEteint => Teinte6("#3f6b28");
        private static Color LcdSourd => Teinte6("#5f9a3a");
        private static Color LcdMoyen => Teinte6("#6fae44");
        private static Color LcdVert => Teinte6("#9fd44e");
        private static Color LcdTitre => Teinte6("#b9e87a");
        private static Color LcdVif => Teinte6("#d4f08a");
        private static Color LcdEnvoye => Teinte6("#1c3312");
        private static Color CoqueEncre => Plein(DesignTokens.Current.scrimBackdrop);   // à d < 4 du littéral de la maquette : par le jeton (TD-612)
        private static Color CoqueMarque => Teinte6("#6a7078");
        private static Color CoqueHaut => Teinte6("#3a3f47");     // le dégradé de `.burner`, là où les ombres se posent
        private static Color CoqueBasse => Plein(DesignTokens.Current.autonomyBlockBg);   // à d < 4 du littéral de la maquette (#1b1e22) : par le jeton (TD-612)
        private static Color ToucheHaut => Teinte6("#3a3f47");
        private static Color ToucheBas => Plein(DesignTokens.Current.surfaceRow);   // à d < 4 du littéral de la maquette : par le jeton (TD-612)
        private static Color ToucheMot => Teinte6("#8a9099");
        private static Color SoftHaut => Teinte6("#4a5057");
        private static Color SoftBas => Plein(DesignTokens.Current.surfaceRaised);   // à d < 4 du littéral de la maquette : par le jeton (TD-612)
        private static Color SoftMot => Teinte6("#b3b8bf");
        private static Color OkCentre => Teinte6("#5a616a");
        private static Color OkBord => Plein(DesignTokens.Current.surfaceRow);   // à d < 4 du littéral de la maquette : par le jeton (TD-612)

        private MafiaCleanCity.Shell.DecorPose decorDuBipeur;

        /// <summary>Le boîtier commence sous max(barre, bande), comme le bipeur lui-même : à 1080×1920 la bande (10 %) finit AU-DESSUS de
        /// la barre et le boîtier laissait une bande grise entre les deux (juge r2-pixel 22/12, B5 ; même règle que ⑰).</summary>
        private void LateUpdate()
        {
            if (decorDuBipeur == null || decorDuBipeur.Spec == null) return;
            float h = ((RectTransform)decorDuBipeur.transform).rect.height, e = decorDuBipeur.Echelle;
            if (h < 1f || e <= 1e-4f) return;
            float haut = Mathf.Max(MafiaCleanCity.Shell.ShellChrome.TopInsetPx, decorDuBipeur.Spec.Bande * h);
            decorDuBipeur.FixerLaHauteurDuSupport((h - haut) / e);
        }

        private RectTransform racine;       // le bipeur, entre le bandeau et les onglets : la mesure de toutes les tailles
        private RectTransform rowsArea;     // le corps de l'écran LCD (défile)
        private RectTransform corps;
        private RectTransform tete;
        private RectTransform pied;
        private RectTransform touches;
        private RectTransform commandes;
        private RectTransform bip;
        private ContentSizeFitter ajusteur;
        private static TMP_FontAsset chasseFixe, chasseFixeGrasse;

        /// <summary>« Courier New » de la maquette, rendu par Liberation Mono (`fc-match`) ; ce qu'elle n'a pas (✓) retombe sur la police du thème.</summary>
        private TMP_FontAsset Mono(bool gras)
        {
            TMP_FontAsset a = gras ? chasseFixeGrasse : chasseFixe;
            if (a != null) return a;
            Font source = Resources.Load<Font>(gras ? CheminGras : CheminMaigre);
            a = source != null ? TMP_FontAsset.CreateFontAsset(source) : null;
            if (a == null) { Debug.LogError("[AutonomyInbox] police à chasse fixe introuvable"); return font; }
            if (a.fallbackFontAssetTable == null) a.fallbackFontAssetTable = new List<TMP_FontAsset>();
            a.fallbackFontAssetTable.Add(font);
            if (gras) chasseFixeGrasse = a; else chasseFixe = a;
            return a;
        }

        private const string CheminMaigre = "Fonts/LiberationMono-Regular";
        private const string CheminGras = "Fonts/LiberationMono-Bold";

        /// <summary>Un px CSS de la maquette, en unités de canvas.</summary>
        private float Px(float css) => EchelleMaquette.Px(css, racine, EchelleMaquette.LargeurEcransBrennar6);
        private int PxEntier(float css) => Mathf.Max(1, Mathf.RoundToInt(Px(css)));

        private void BuildLayout()
        {
            Canvas canvas = MafiaCleanCity.Shell.CanvasRacine.Resoudre(transform, mountParent);
            Transform root = mountParent != null ? mountParent : canvas.transform; // W3.U1 D2

            // Full-screen ardoise backdrop.
            GameObject backdrop = NewUI("AutonomyInboxBackdrop", root);
            Stretch((RectTransform)backdrop.transform, Vector2.zero, Vector2.zero);
            // LE DÉCOR DE SCÈNE (CLIENT-2, design `Tools/decor-de-scene-2026-10-07/DESIGN.md`) : la scène du district à 0,45, le voile,
            // et le support B du `burner` (#3a3f47 → #22262b 40 % → #15181c) — DÉCLARÉS au catalogue, à la place de l'aplat
            // `surfaceBase` ; `Decor/Capteur` garde le bloqueur de raycast que portait cet aplat.
            decorDuBipeur = MafiaCleanCity.Shell.DecorDeScene.Poser(backdrop.transform, MafiaCleanCity.Shell.DecorsDeScene.AutonomyInbox);

            // Le bipeur : ce que le bandeau et les onglets laissent (le FOND, lui, garde son plein écran — contrat `ShellChrome`).
            racine = (RectTransform)NewUI("AutonomyInboxSheet", root).transform;
            float haut = MafiaCleanCity.Shell.ShellChrome.TopInsetPx, bas = MafiaCleanCity.Shell.ShellChrome.BottomInsetPx;
            Stretch(racine, new Vector2(0f, bas), new Vector2(0f, -haut));
            Canvas.ForceUpdateCanvases();
            Filets.Poser(racine, DecorsDeScene.Filets.AutonomyInbox.Burner);
            Colonne(racine.gameObject, 8f, 12f, 12f, 14f, 12f);   // haut : 4 px de bord + 10 de marge

            // La coque : BIP (quand un message attend) et la marque.
            GameObject coque = NewUI("Coque", racine);
            Hauteur(coque, HauteurDeCoqueCss);
            hauteurDeCoque = coque.GetComponent<LayoutElement>();
            Image voyant = NewImage("Bip", coque.transform, LcdVert);
            Arrondir(voyant, 2f);
            Ombre(voyant.transform, LcdVert, CoqueHaut, 0x88 / 255f, 2f, 10f, 0f);   // la diode éclaire la coque
            bip = voyant.rectTransform;
            bip.anchorMin = bip.anchorMax = bip.pivot = new Vector2(0f, 1f);
            bip.anchoredPosition = new Vector2(Px(2f), 0f);
            bip.sizeDelta = new Vector2(Px(29.3f), Px(14.8f));
            TextMeshProUGUI bipMot = Texte("Mot", bip, MafiaCleanCity.I18n.Libelle.De("autonomie", "bipeur", "Bip"), 7f, CoqueEncre, TextAlignmentOptions.Center, true, false);
            bipMot.characterSpacing = 20f;
            Stretch(bipMot.rectTransform, Vector2.zero, Vector2.zero);
            TextMeshProUGUI marque = Texte("Marque", coque.transform, "B R E N N A R · G S M", 6f, CoqueMarque, TextAlignmentOptions.MidlineRight, false, false);
            marque.characterSpacing = 24f;
            Stretch(marque.rectTransform, new Vector2(0f, Px(2f)), new Vector2(-Px(2f), 0f));

            MonterLEcran();

            commandes = (RectTransform)NewUI("Softs", racine).transform;
            Hauteur(commandes.gameObject, 26f);
            touches = (RectTransform)NewUI("Clavier", racine).transform;
            Hauteur(touches.gameObject, 4 * HauteurDeToucheCss + 3 * 4f);
        }

        private const float HauteurDeToucheCss = 23f;
        private const float HauteurDeCoqueCss = 16.8f, HauteurDeCoqueSansBipCss = 11.3f;   // la coque se resserre quand BIP est éteint
        private LayoutElement hauteurDeCoque;

        private void MontrerLeBip(bool allume)
        {
            bip.gameObject.SetActive(allume);
            hauteurDeCoque.minHeight = hauteurDeCoque.preferredHeight = Px(allume ? HauteurDeCoqueCss : HauteurDeCoqueSansBipCss);
        }

        private void MonterLEcran()
        {
            Image lcd = NewImage("Lcd", racine, LcdBas);
            Arrondir(lcd, 4f);
            Extensible(lcd.gameObject);
            Filets.Poser(lcd.rectTransform, DecorsDeScene.Filets.AutonomyInbox.Lcd);
            Ombre(lcd.transform, Color.black, CoqueBasse, 0x88 / 255f, 4f, 4f, 2f);
            Image teinte = NewImage("Degrade", lcd.transform, Color.white);
            teinte.sprite = ProceduralUI.VerticalGradient(64, LcdHaut, LcdBas);
            teinte.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            Stretch(teinte.rectTransform, Vector2.one * Px(2f), Vector2.one * -Px(2f));

            // Les lignes de balayage (`.scan`) : 1 px sur 3, sous le contenu ; l'alpha CSS est traduit pour le mélange linéaire.
            Image scan = NewImage("Balayage", lcd.transform, Color.white);
            Color encre = Color.black;
            encre.a = ProceduralUI.AlphaSrgbVersLineaire(Color.black, LcdHaut, 0x22 / 255f);
            scan.sprite = ProceduralUI.TuileRayures(180f, 3f, 1f, encre);
            scan.type = Image.Type.Tiled;
            scan.pixelsPerUnitMultiplier = 12f / Px(3f);   // 12 texels par tuile ⇒ 3 px CSS
            scan.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            Stretch(scan.rectTransform, Vector2.one * Px(2f), Vector2.one * -Px(2f));

            GameObject dedans = NewUI("Dedans", lcd.transform);
            Stretch((RectTransform)dedans.transform, Vector2.zero, Vector2.zero);
            Colonne(dedans, 6f, 11f, 11f, 10f, 12f);

            tete = (RectTransform)NewUI("Tete", dedans.transform).transform;
            Hauteur(tete.gameObject, 18.2f);

            GameObject cadre = NewUI("Corps", dedans.transform);
            corps = (RectTransform)cadre.transform;
            Extensible(cadre);
            cadre.AddComponent<RectMask2D>().padding = new Vector4(-Px(8f), 0f, -Px(8f), 0f);   // la lueur d’un message déborde sur les côtés
            GameObject rows = NewUI("RowsArea", cadre.transform);
            rowsArea = (RectTransform)rows.transform;
            VerticalLayoutGroup v = Colonne(rows, 5f, 0f, 0f, 0f, 0f);
            v.childAlignment = TextAnchor.UpperCenter;
            ajusteur = rows.AddComponent<ContentSizeFitter>();
            ListeDefilante.Equiper(corps, rowsArea, LcdBas);

            pied = (RectTransform)NewUI("Pied", dedans.transform).transform;
            Colonne(pied.gameObject, 4f, 0f, 0f, 0f, 0f);
        }

        // ---- render ----

        private void Render()
        {
            if (rowsArea == null) return;
            ClearRows();
            Relire();
            List<MessageRecu> messages = Messages();
            int attente = 0;
            foreach (MessageRecu m in messages) if (!EstDecide(m.Point)) attente++;
            MontrerLeBip(vue == VueDuBipeur.Liste && attente > 0);

            bool vide = vue == VueDuBipeur.Liste && messages.Count == 0;
            Cadrer(vide);
            if (!string.IsNullOrEmpty(PhraseDuRefus)) LigneDeRefus(PhraseDuRefus);

            switch (vue)
            {
                case VueDuBipeur.Message: RendreLeMessage(); break;
                case VueDuBipeur.Options: RendreLesOptions(); break;
                case VueDuBipeur.Reponse: RendreLaReponse(messages); break;
                default: RendreLaListe(messages, attente); break;
            }
        }

        /// <summary>Après un rechargement les DTO sont neufs : le message ouvert se retrouve par ses identifiants ; disparu ⇒ la liste.
        /// (La réponse, elle, garde ce qu'on a envoyé : un rapport entièrement tranché quitte la boîte.)</summary>
        private void Relire()
        {
            if (vue != VueDuBipeur.Message && vue != VueDuBipeur.Options) return;
            foreach (MessageRecu m in Messages())
            {
                if (pointOuvert == null || m.Point.issue_id != pointOuvert.issue_id || m.Rapport.report_id != rapportOuvert.report_id) continue;
                rapportOuvert = m.Rapport;
                pointOuvert = m.Point;
                return;
            }
            vue = VueDuBipeur.Liste;
        }

        /// <summary>L'état vide est CENTRÉ dans l'écran (cadre 30) ; les autres se lisent depuis le haut et défilent.</summary>
        private void Cadrer(bool vide)
        {
            ajusteur.verticalFit = vide ? ContentSizeFitter.FitMode.Unconstrained : ContentSizeFitter.FitMode.PreferredSize;
            rowsArea.anchorMin = vide ? Vector2.zero : new Vector2(0f, 1f);
            rowsArea.anchorMax = Vector2.one;
            rowsArea.pivot = new Vector2(0.5f, 1f);
            rowsArea.offsetMin = Vector2.zero;
            rowsArea.offsetMax = Vector2.zero;
            VerticalLayoutGroup v = rowsArea.GetComponent<VerticalLayoutGroup>();
            v.childAlignment = vide ? TextAnchor.MiddleCenter : TextAnchor.UpperCenter;
            v.spacing = Px(vide ? 8f : 5f);
        }

        private void RenderError()
        {
            if (rowsArea == null) return;
            ClearRows();
            vue = VueDuBipeur.Liste;
            MontrerLeBip(false);
            Cadrer(true);
            Entete(MafiaCleanCity.I18n.Libelle.De("autonomie", "bipeur", "Messages"), false);
            TextMeshProUGUI err = Texte("Error", rowsArea, MafiaCleanCity.I18n.Libelle.De("autonomie", "refus", "La boîte n’a pas répondu."), 9f, LcdVif, TextAlignmentOptions.Center, true, true);
            Envelopper(err);
            // CHROME: error text not TrackText'd (carries variable content)
            Commandes(null, null, null, null);
            Clavier();
        }

        private void RendreLaListe(List<MessageRecu> messages, int attente)
        {
            Entete(MafiaCleanCity.I18n.Libelle.Gabarit("autonomie.bipeur.messages_n", "Messages {n}",
                new Dictionary<string, string> { { "n", attente.ToString(System.Globalization.CultureInfo.InvariantCulture) } }), false);

            if (messages.Count == 0)
            {
                string titre = MafiaCleanCity.I18n.Libelle.De("autonomie", "bipeur", "Aucun message");
                TextMeshProUGUI vide = Texte("Empty", rowsArea, Lcd(titre), 13f, LcdVif, TextAlignmentOptions.Center, true, true);
                vide.characterSpacing = 20f;
                Envelopper(vide);
                TrackText(vide, titre);
                string sous = MafiaCleanCity.I18n.Libelle.De("autonomie", "bipeur", "Vos lieutenants agissent dans leur marge");
                TextMeshProUGUI petit = Texte("EmptySous", rowsArea, Lcd(sous), 8f, LcdSourd, TextAlignmentOptions.Center, false, true);
                petit.characterSpacing = 10f;
                petit.margin = new Vector4(Px(53f), 0f, Px(53f), 0f);   // la coupe de la maquette tombe après « agissent »
                Ligne(petit, 1.6f);
                Envelopper(petit);
                TrackText(petit, sous);
                Commandes(null, null, null, null);
                Clavier();
                return;
            }

            int choisi = Mathf.Clamp(selection, 0, messages.Count - 1);
            bool toutDeLui = messages.Count > 1;
            for (int k = 0; k < messages.Count; k++)
            {
                toutDeLui &= messages[k].Rapport.lieutenant_id == messages[0].Rapport.lieutenant_id;
                Carte(messages[k], selection >= 0 && k == choisi);
            }

            if (toutDeLui)
                Indication(MafiaCleanCity.I18n.Libelle.De("autonomie", "bipeur", "La même personne, chaque cycle"));
            else
                IndicationDeChoix(messages.Count, choisi);

            MessageRecu s = messages[choisi];
            System.Action lire = () => OuvrirLeMessage(s.Rapport, s.Point);
            Commandes(MafiaCleanCity.I18n.Libelle.De("autonomie", "bipeur", "Lire"), lire, lire, () => OuvrirLesOptions(s.Rapport, s.Point));
            Clavier();
        }

        /// <summary>Un message de la liste (`.msg`) : enveloppe, nom, âge, ce qu'il n'a pas fait ; sans réponse au bord du délai, `.msg.vieux`.</summary>
        private void Carte(MessageRecu m, bool choisie)
        {
            bool decide = EstDecide(m.Point);
            bool presse = !decide && (m.Rapport.backlog_band == "WARNING" || m.Rapport.backlog_band == "OVERDUE");
            Image fond = Case("Msg_" + m.Rapport.report_id + "_" + m.Point.issue_id, rowsArea, LcdCase,
                presse || choisie ? DecorsDeScene.Filets.AutonomyInbox.MsgVieux : DecorsDeScene.Filets.AutonomyInbox.Msg);
            Colonne(fond.gameObject, 2f, 7f, 7f, 6f, 6f);   // marge + 1 px de bord, comme partout ci-dessous
            if (presse || choisie) Ombre(fond.transform, LcdVert, LcdHaut, 0x44 / 255f, 1f, 8f, 0f);
            AutonomyReportDto r = m.Rapport;
            AutonomyIssueDto i = m.Point;
            Toucher(fond.gameObject, fond, () => OuvrirLeMessage(r, i));

            RectTransform haut = Rangee("Haut", fond.transform, 5f);
            Hauteur(haut.gameObject, 13.95f);
            Enveloppe(haut, decide ? Voilee(LcdVif) : LcdVif);
            TextMeshProUGUI de = Texte("De", haut, Lcd(NomDuLieutenant(r)), 9f, decide ? Voilee(LcdVif) : LcdVif, TextAlignmentOptions.MidlineLeft, true, true);
            de.characterSpacing = 12f;
            Flexible(de.gameObject);
            TextMeshProUGUI age = Texte("Age", haut, Lcd(AgeDuRapport(r.backlog_age_cycles)), 7f, decide ? Voilee(LcdMoyen) : LcdMoyen, TextAlignmentOptions.MidlineRight, false, true);
            age.characterSpacing = 10f;

            string marge = MafiaCleanCity.I18n.Libelle.De("autonomie", "bipeur", "Marge épuisée.");
            TextMeshProUGUI dit = Texte("Refus", fond.transform, Lcd(PhraseDuRefusDAgir(i.refused_action) + " " + marge), 8.5f, decide ? Voilee(LcdVert) : LcdVert, TextAlignmentOptions.Left, false, true);
            dit.characterSpacing = 4f;
            Ligne(dit, 1.4f);
            Envelopper(dit);
            if (decide)
            {
                string tranche = "✓ " + MafiaCleanCity.I18n.Libelle.De("autonomie", "etat", "Décidé");
                TextMeshProUGUI d = Texte("Decided", fond.transform, Lcd(tranche), 7f, LcdSourd, TextAlignmentOptions.Right, false, true);
                TrackText(d, tranche);
            }
            else if (presse)
            {
                Image alerte = NewImage("Alerte", rowsArea, LcdVif);
                Colonne(alerte.gameObject, 0f, 6f, 6f, 3f, 3f);
                // Une carte = UN point : elle dit ce qui arrivera à CE point (RD-T4), jamais à ses voisins du même rapport.
                string sort = PhraseSansReponse(m.Point);
                string mot = sort != null ? "! " + sort : MafiaCleanCity.I18n.Libelle.De("autonomie", "bipeur", "! Sans réponse, ce message expire");
                TextMeshProUGUI a = Texte("AlerteMot", alerte.transform, Lcd(mot), 7.5f, LcdCase, TextAlignmentOptions.Center, true, true);
                a.characterSpacing = 8f;
                Envelopper(a);
            }
        }

        private void RendreLeMessage()
        {
            AutonomyReportDto r = rapportOuvert;
            AutonomyIssueDto i = pointOuvert;
            TitreDuMessage(r);

            var lignes = new List<string>();
            string categorie = CategorieEnMots(i.category);
            if (categorie != null) lignes.Add(categorie);
            lignes.Add(PhraseDuRefusDAgir(i.refused_action));
            lignes.Add(MafiaCleanCity.I18n.Libelle.De("autonomie", "bipeur", "Marge épuisée."));
            lignes.Add(MafiaCleanCity.I18n.Libelle.De("autonomie", "bipeur", "Que dois-je faire ?"));
            Bulle("Bulle", AgeDuRapport(r.backlog_age_cycles), string.Join("\n", lignes), "Refus", LcdCase, DecorsDeScene.Filets.AutonomyInbox.BulleLcd);

            RendreLaMarge(r.lieutenant_id);

            if (EstDecide(i))
            {
                string tranche = "✓ " + MafiaCleanCity.I18n.Libelle.De("autonomie", "etat", "Décidé");
                TextMeshProUGUI d = Texte("Decided", rowsArea, Lcd(tranche), 9f, LcdVif, TextAlignmentOptions.Center, true, true);
                TrackText(d, tranche);
                Commandes(null, null, null, () => OuvrirLesOptions(r, i));
                Clavier(("0", AfficherLaListe));
                return;
            }

            if (i.option_a != null) Choix(i.option_a, "A", "1");
            if (i.option_b != null) Choix(i.option_b, "B", "2");

            // RD-T4 : sous les deux choix, quelle que soit la bande d'alerte. Pas de `TrackText` : la phrase porte un chiffre.
            string sansReponse = PhraseSansReponse(i);
            if (sansReponse != null)
                Envelopper(Texte("SansReponse", rowsArea, Lcd(sansReponse), 7.5f, LcdVif, TextAlignmentOptions.Center, false, true));

            // La ligne de saisie et son curseur.
            string tape = saisie == "A" ? "1" : saisie == "B" ? "2" : string.Empty;
            Image saisieBloc = Case("Saisie", pied, Color.clear, DecorsDeScene.Filets.AutonomyInbox.Saisie);
            HorizontalLayoutGroup h = saisieBloc.gameObject.AddComponent<HorizontalLayoutGroup>();
            Regler(h, 5f, TextAnchor.MiddleCenter);
            h.padding = new RectOffset(0, 0, PxEntier(6f), PxEntier(5f));
            Hauteur(saisieBloc.gameObject, 29.6f);
            TextMeshProUGUI invite = Texte("Invite", saisieBloc.transform,
                ChiffresEnGrand(Lcd(MafiaCleanCity.I18n.Libelle.De("autonomie", "bipeur", "Tapez 1 ou 2"))) + (tape.Length == 0 ? string.Empty : "  " + tape), 9f, LcdVif, TextAlignmentOptions.Center, false, true);
            invite.characterSpacing = 12f;
            Image curseur = NewImage("Curseur", saisieBloc.transform, LcdVert);
            Taille(curseur.gameObject, 7f, 11f);

            System.Action envoyer = null;
            if (!string.IsNullOrEmpty(saisie)) envoyer = Envoyer;
            Commandes(MafiaCleanCity.I18n.Libelle.De("autonomie", "bipeur", "Envoyer"), envoyer, envoyer, () => OuvrirLesOptions(r, i));
            Clavier(("1", () => Taper("A")), ("2", () => Taper("B")), ("0", AfficherLaListe));
        }

        /// <summary>« SA MARGE » : les bandes SERVIES du lieutenant ; rien de servi ⇒ rien de montré. Épuisée en inverse, pleine éteinte.</summary>
        private void RendreLaMarge(string lieutenantId)
        {
            if (lieutenantId == null || !marges.TryGetValue(lieutenantId, out List<KeyValuePair<string, string>> bandes) || bandes.Count == 0) return;
            RectTransform rang = Rangee("Marge", rowsArea, 4f);
            TextMeshProUGUI mot = Texte("SaMarge", rang, Lcd(MafiaCleanCity.I18n.Libelle.De("autonomie", "bipeur", "Sa marge")), 6.5f, LcdSourd, TextAlignmentOptions.MidlineLeft, false, true);
            mot.characterSpacing = 10f;
            foreach (KeyValuePair<string, string> b in bandes)
            {
                bool epuisee = b.Value == "depleted";
                bool pleine = b.Value == "full";
                SpecFilet[] bord = epuisee ? DecorsDeScene.Filets.AutonomyInbox.D
                    : pleine ? DecorsDeScene.Filets.AutonomyInbox.F_Bloc : DecorsDeScene.Filets.AutonomyInbox.N;
                Image fond = Case("Bande_" + b.Key, rang, epuisee ? LcdVif : Color.clear, bord);
                HorizontalLayoutGroup h = fond.gameObject.AddComponent<HorizontalLayoutGroup>();
                Regler(h, 0f, TextAnchor.MiddleCenter);
                h.padding = new RectOffset(PxEntier(5f), PxEntier(5f), PxEntier(2f), PxEntier(2f));
                TextMeshProUGUI nom = Texte("Nom", fond.transform, Lcd(CaseDeMarge(b.Key)), 6.5f, epuisee ? LcdCase : pleine ? LcdSourd : LcdVert, TextAlignmentOptions.Center, true, true);
                nom.characterSpacing = 10f;
            }
        }

        /// <summary>Une réponse possible (`.ch`) : son chiffre, ses mots, sa conséquence. La toucher TAPE le chiffre ; ENVOYER / OK l'envoie.</summary>
        private void Choix(AutonomyOptionDto option, string choix, string chiffre)
        {
            Image fond = Case("Btn_" + choix, rowsArea, saisie == choix ? LcdEnvoye : LcdCase,
                saisie == choix ? DecorsDeScene.Filets.AutonomyInbox.D : DecorsDeScene.Filets.AutonomyInbox.Ch);
            Regler(fond.gameObject.AddComponent<HorizontalLayoutGroup>(), 7f, TextAnchor.MiddleLeft, 7f, 5f);
            fond.gameObject.AddComponent<LayoutElement>().minHeight = Px(25.9f);
            Toucher(fond.gameObject, fond, () => Taper(choix));
            Texte("Chiffre_" + choix, fond.transform, chiffre, 13f, LcdVif, TextAlignmentOptions.MidlineLeft, true, true);
            TextMeshProUGUI label = Texte("LabelKey_" + choix, fond.transform, Lcd(LibelleDOption(option)), 9f, LcdVert, TextAlignmentOptions.MidlineLeft, true, true);
            label.characterSpacing = 8f;
            Flexible(label.gameObject);
            Envelopper(label);
            string consequence = OutcomeLabel(option.projected_outcome);
            TextMeshProUGUI em = Texte("Outcome_" + choix, fond.transform, Lcd(consequence), 6.5f, LcdSourd, TextAlignmentOptions.MidlineRight, false, false);
            em.font = Mono(false);
            Large(em, 80f);
            TrackText(em, consequence);
        }

        private void RendreLesOptions()
        {
            AutonomyReportDto r = rapportOuvert;
            AutonomyIssueDto i = pointOuvert;
            rowsArea.GetComponent<VerticalLayoutGroup>().spacing = Px(4f);   // `.menu-lcd`
            Entete(MafiaCleanCity.I18n.Libelle.Gabarit("autonomie.bipeur.options_de", "Options · {qui}",
                new Dictionary<string, string> { { "qui", MetierDe(i.refused_action) } }), false);

            Option("1", MafiaCleanCity.I18n.Libelle.De("famille", "ecran", "Lui rendre sa marge"),
                MafiaCleanCity.I18n.Libelle.De("autonomie", "bipeur", "il repart la fenêtre pleine"), DecorsDeScene.Filets.AutonomyInbox.Mi);
            Option("2", MafiaCleanCity.I18n.Libelle.De("famille", "ecran", "Lui élargir sa marge"),
                MafiaCleanCity.I18n.Libelle.De("autonomie", "bipeur", "pour de bon · DÉCISION STRUCTURELLE"), DecorsDeScene.Filets.AutonomyInbox.MiStruct);
            Option("3", MafiaCleanCity.I18n.Libelle.De("famille", "ecran", "Laisser passer celle-ci"),
                MafiaCleanCity.I18n.Libelle.De("autonomie", "bipeur", "une fois, sans toucher la règle"), DecorsDeScene.Filets.AutonomyInbox.Mi);

            // `.mi.ret` s'écarte de 4 px de plus : une ligne nulle entre deux écarts de 4.
            Hauteur(NewUI("EcartRetour", rowsArea), 0f);

            VueDuBipeur retour = vueAvantOptions == VueDuBipeur.Options ? VueDuBipeur.Liste : vueAvantOptions;
            Image ligne = Case("Retour", rowsArea, Voilee(LcdCase), DecorsDeScene.Filets.AutonomyInbox.MiRet);
            Regler(ligne.gameObject.AddComponent<HorizontalLayoutGroup>(), 7f, TextAnchor.MiddleLeft, 7f, 6f);
            Toucher(ligne.gameObject, ligne, () => Aller(retour));
            Texte("Chiffre", ligne.transform, "0", 12f, Voilee(LcdVif), TextAlignmentOptions.MidlineLeft, true, true);
            TextMeshProUGUI mot = Texte("Mot", ligne.transform, Lcd(MafiaCleanCity.I18n.Libelle.De("autonomie", "bipeur", "Retour au message")), 9f, Voilee(LcdVert), TextAlignmentOptions.MidlineLeft, true, true);
            Flexible(mot.gameObject);

            if (optionFaite)
            {
                TextMeshProUGUI fait = Texte("Fait", rowsArea, Lcd(PhraseDuResultat(null)), 9f, LcdVif, TextAlignmentOptions.Center, true, true);
                Envelopper(fait);
            }

            System.Action choisir = null;
            if (!string.IsNullOrEmpty(saisie))
            {
                string genre = saisie == "1" ? "reset_budget" : saisie == "2" ? "raise_ceiling" : "override_one_shot";
                choisir = () => StartCoroutine(Decider(genre));
            }
            Commandes(MafiaCleanCity.I18n.Libelle.De("autonomie", "bipeur", "Choisir"), choisir, choisir, () => Aller(retour),
                MafiaCleanCity.I18n.Libelle.De("autonomie", "bipeur", "Retour"));
            Clavier(("1", () => Taper("1")), ("2", () => Taper("2")), ("3", () => Taper("3")), ("0", () => Aller(retour)));
        }

        private void Option(string chiffre, string quoi, string detail, SpecFilet[] bord)
        {
            Image fond = Case("Option_" + chiffre, rowsArea, saisie == chiffre ? LcdEnvoye : LcdCase, bord);
            Regler(fond.gameObject.AddComponent<HorizontalLayoutGroup>(), 7f, TextAnchor.MiddleLeft, 7f, 6f);
            Toucher(fond.gameObject, fond, () => Taper(chiffre));
            Texte("Chiffre", fond.transform, chiffre, 12f, LcdVif, TextAlignmentOptions.MidlineLeft, true, true);
            TextMeshProUGUI mot = Texte("Mot", fond.transform, Lcd(quoi), 9f, LcdVert, TextAlignmentOptions.MidlineLeft, true, true);
            mot.characterSpacing = 8f;
            Flexible(mot.gameObject);
            Envelopper(mot);
            TextMeshProUGUI em = Texte("Detail", fond.transform, Lcd(detail), 6.5f, LcdSourd, TextAlignmentOptions.MidlineRight, false, false);
            em.font = Mono(false);
            Large(em, 105f);
        }

        private void RendreLaReponse(List<MessageRecu> messages)
        {
            AutonomyReportDto r = rapportOuvert;
            AutonomyIssueDto i = pointOuvert;
            TitreDuMessage(r);
            Bulle("Bulle", AgeDuRapport(r.backlog_age_cycles),
                PhraseDuRefusDAgir(i.refused_action) + "\n" + MafiaCleanCity.I18n.Libelle.De("autonomie", "bipeur", "Que dois-je faire ?"),
                "Refus", LcdCase, DecorsDeScene.Filets.AutonomyInbox.BulleLcd);

            // « ENVOYÉ » : à droite, 44 % de large, le chiffre en grand (`.bulle-lcd.moi`).
            RectTransform rang = Rangee("Envoye", rowsArea, 0f);
            Flexible(NewUI("Vide", rang).gameObject, 56f);
            Image moi = Case("Moi", rang, LcdEnvoye, DecorsDeScene.Filets.AutonomyInbox.BulleLcdMoi);
            Colonne(moi.gameObject, 2f, 8f, 8f, 6f, 6f);
            Flexible(moi.gameObject, 44f);
            Texte("Quand", moi.transform, Lcd(MafiaCleanCity.I18n.Libelle.De("autonomie", "bipeur", "Envoyé")), 6.5f, LcdSourd, TextAlignmentOptions.Right, false, true);
            string chiffre = choixEnvoye == "B" ? "2" : "1";
            Texte("Chiffre", moi.transform, chiffre, 14f, LcdVif, TextAlignmentOptions.Right, true, true);

            Bulle("Reponse", MafiaCleanCity.I18n.Libelle.De("autonomie", "bipeur", "Réponse"), PhraseDuResultat(LastOutcome), "Outcome",
                LcdHaut, DecorsDeScene.Filets.AutonomyInbox.BulleLcdRep);
            // Lot LQ-C : une RÈGLE, jamais l'état de la marge (elle a pu revenir entre la question et la réponse), donc sans condition.
            // Exception connue : le logisticien d'un centre de distribution, dont la marge ne revient pas (TD-2196).
            Envelopper(Texte("RegleDeLaMarge", rowsArea,
                Lcd(MafiaCleanCity.I18n.Libelle.De("autonomie", "bipeur", "Quand sa marge est épuisée, il attend qu’elle revienne.")),
                7.5f, LcdVif, TextAlignmentOptions.Center, false, true));

            MessageRecu suivant = default;
            foreach (MessageRecu m in messages)
                if (!EstDecide(m.Point) && m.Point.issue_id != i.issue_id) { suivant = m; break; }
            System.Action avancer = AfficherLaListe;
            if (suivant.Point != null) avancer = () => OuvrirLeMessage(suivant.Rapport, suivant.Point);

            Image indication = Case("Suivant", pied, Color.clear, DecorsDeScene.Filets.AutonomyInbox.Hint);
            Colonne(indication.gameObject, 0f, 0f, 0f, 5f, 0f);
            Toucher(indication.gameObject, indication, avancer);
            MotDIndication(indication.transform, MafiaCleanCity.I18n.Libelle.De("autonomie", "bipeur", "Message suivant ▼"));
            Commandes(MafiaCleanCity.I18n.Libelle.De("autonomie", "bipeur", "Suivant"), avancer, avancer, () => OuvrirLesOptions(r, i));
            Clavier(("0", AfficherLaListe));
        }

        // ---- les morceaux de l'écran ----

        private void TitreDuMessage(AutonomyReportDto r) =>
            Entete(MafiaCleanCity.I18n.Libelle.Gabarit("autonomie.bipeur.de_nom", "De {nom}",
                new Dictionary<string, string> { { "nom", NomDuLieutenant(r) } }), true);

        /// <summary>`.lcd-tete` : barres de signal, titre, batterie, filet. Signal et batterie sont des DESSINS de l'objet (rien de servi).
        /// Depuis un message, toucher le titre (ou « 0 ») revient à la liste.</summary>
        private void Entete(string titre, bool revient)
        {
            Image fond = Case("Bandeau", tete, Color.clear, DecorsDeScene.Filets.AutonomyInbox.LcdTete);
            Stretch(fond.rectTransform, Vector2.zero, Vector2.zero);
            for (int k = 0; k < 4; k++)
                {
                    float hauteur = 3f + 2f * k;   // une seule base, à 11,1 px : les barres MONTENT
                    Poser(NewImage("Signal_" + k, fond.transform, k < 2 ? LcdEteint : LcdVert), 0f, k * 3.5f, 11.1f - hauteur, 2f, hauteur);
                }
            Poser(NewImage("Batterie", fond.transform, LcdMoyen), 1f, -16f, 3.1f, 13f, 7f);
            Poser(NewImage("BatterieCreux", fond.transform, LcdHaut), 1f, -15f, 4.1f, 11f, 5f);
            Poser(NewImage("BatterieCharge", fond.transform, LcdVert), 1f, -15f, 4.1f, 6f, 5f);
            Poser(NewImage("BatterieBorne", fond.transform, LcdMoyen), 1f, -3f, 4.6f, 2f, 4f);
            TextMeshProUGUI t = Texte("Titre", fond.transform, Lcd(titre), 8.5f, LcdTitre, TextAlignmentOptions.Center, true, true);
            t.characterSpacing = 16f;
            Stretch(t.rectTransform, new Vector2(Px(18f), Px(5f)), new Vector2(-Px(18f), 0f));
            if (revient) Toucher(t.gameObject, t, AfficherLaListe);
        }

        private void Bulle(string nom, string quand, string dit, string nomDuTexte, Color couleur, SpecFilet[] bord)
        {
            Image fond = Case(nom, rowsArea, couleur, bord);
            Colonne(fond.gameObject, 2f, bord == DecorsDeScene.Filets.AutonomyInbox.BulleLcdRep ? 11f : 8f, 8f, 6f, 6f);   // `.rep` : bord gauche de 4 px
            TextMeshProUGUI h = Texte("Quand", fond.transform, Lcd(quand), 6.5f, LcdSourd, TextAlignmentOptions.Left, false, true);
            h.characterSpacing = 14f;
            TextMeshProUGUI p = Texte(nomDuTexte, fond.transform, Lcd(dit), 9f, LcdVert, TextAlignmentOptions.Left, false, true);
            p.characterSpacing = 5f;
            Ligne(p, 1.45f);
            Envelopper(p);
        }

        private void LigneDeRefus(string phrase)
        {
            Image fond = NewImage("Refus", rowsArea, LcdVif);
            Colonne(fond.gameObject, 0f, 6f, 6f, 3f, 3f);
            // La phrase du refus telle quelle (servie, sinon celle de l'écran), jamais `LastError`. CHROME : non TrackText'd.
            TextMeshProUGUI t = Texte("Error", fond.transform, phrase, 8f, LcdCase, TextAlignmentOptions.Center, true, true);
            t.fontStyle = FontStyles.UpperCase;
            Envelopper(t);
        }

        private void Indication(string mots)
        {
            Image fond = Case("Indication", pied, Color.clear, DecorsDeScene.Filets.AutonomyInbox.Hint);
            Colonne(fond.gameObject, 0f, 0f, 0f, 5f, 0f);
            MotDIndication(fond.transform, mots);
        }

        /// <summary>« ▲▼ CHOISIR · OK LIRE » : les deux flèches déplacent le message choisi (geste local).</summary>
        private void IndicationDeChoix(int combien, int choisi)
        {
            Image fond = Case("Indication", pied, Color.clear, DecorsDeScene.Filets.AutonomyInbox.Hint);
            HorizontalLayoutGroup rang = fond.gameObject.AddComponent<HorizontalLayoutGroup>();
            Regler(rang, 0f, TextAnchor.MiddleCenter);
            rang.padding.top = PxEntier(5f);
            System.Action monter = null, descendre = null;
            if (combien > 1)   // un seul message : les flèches sont un dessin, pas un bouton sans effet
            {
                monter = () => { selection = (choisi + combien - 1) % combien; Render(); };
                descendre = () => { selection = (choisi + 1) % combien; Render(); };
            }
            Fleche("▲", fond.transform, monter);
            Fleche("▼", fond.transform, descendre);
            Taille(NewUI("Espace", fond.transform), 5.3f, 0f);   // les flèches sont accolées, le mot suit d'une espace
            MotDIndication(fond.transform, MafiaCleanCity.I18n.Libelle.De("autonomie", "bipeur", "Choisir · OK lire"));
        }

        private void Fleche(string signe, Transform parent, System.Action geste)
        {
            TextMeshProUGUI t = Texte("Fleche_" + signe, parent, signe, 7f, LcdSourd, TextAlignmentOptions.Center, false, true);
            t.characterSpacing = 16f;
            // Le doigt a plus large que le glyphe : chaque flèche s'étend vers son côté libre.
            bool haute = signe == "▲";
            t.raycastPadding = new Vector4(haute ? -Px(10f) : 0f, -Px(7f), haute ? 0f : -Px(10f), -Px(7f));
            if (geste != null) Toucher(t.gameObject, t, geste);
        }

        private void MotDIndication(Transform parent, string mots)
        {
            TextMeshProUGUI t = Texte("IndicationMot", parent, Lcd(mots), 7f, LcdSourd, TextAlignmentOptions.Center, false, true);
            t.characterSpacing = 16f;
        }

        // ---- les touches ----

        /// <summary>`.softs` : la touche gauche (son mot selon la vue), OK ronde, la touche droite. Sans geste, la touche reste un DESSIN.</summary>
        private void Commandes(string motGauche, System.Action gauche, System.Action ok, System.Action droite, string motDroit = null)
        {
            Soft("Soft_Gauche", motGauche, gauche, 0f);
            Image rond = NewImage("Soft_OK", commandes, Color.white);
            rond.sprite = ProceduralUI.RadialDisc(PxEntier(26f), OkCentre, OkBord);
            Poser(rond, 0.5f, -13f, 1f, 26f, 26f);
            Filets.Poser(rond.rectTransform, DecorsDeScene.Filets.AutonomyInbox.Ok);
            Ombre(rond.transform, Color.black, CoqueBasse, 0xaa / 255f, 13f, 3f, 2f);
            TextMeshProUGUI mot = Texte("Mot", rond.transform, MafiaCleanCity.I18n.Libelle.De("autonomie", "bipeur", "OK"), 7f, SoftMot, TextAlignmentOptions.Center, true, false);
            Stretch(mot.rectTransform, Vector2.zero, Vector2.zero);
            if (ok != null) Toucher(rond.gameObject, rond, ok);
            Soft("Soft_Droite", motDroit ?? MafiaCleanCity.I18n.Libelle.De("autonomie", "bipeur", "Options"), droite, 1f);
        }

        private void Soft(string nom, string mot, System.Action geste, float cote)
        {
            float large = string.IsNullOrEmpty(mot) ? 17f : Mathf.Max(30f, 16f + 5.6f * mot.Length);
            Image fond = Plastique(nom, commandes, SoftHaut, SoftBas, DecorsDeScene.Filets.AutonomyInbox.Span, 3f, 0x22 / 255f);
            Poser(fond, cote, cote > 0.5f ? -large - 4f : 4f, string.IsNullOrEmpty(mot) ? 9f : 2.6f, large, string.IsNullOrEmpty(mot) ? 9f : 20.8f);
            Ombre(fond.transform, Color.black, CoqueBasse, 0xaa / 255f, 3f, 3f, 2f);
            fond.transform.Find("Ombre").SetSiblingIndex(1);   // après les filets, sous le reflet, qui couvre ce qui rentre dans la touche
            if (!string.IsNullOrEmpty(mot))
            {
                TextMeshProUGUI t = Texte("Mot", fond.transform, mot, 7f, SoftMot, TextAlignmentOptions.Center, true, false);
                t.characterSpacing = 16f;
                Stretch(t.rectTransform, Vector2.zero, Vector2.zero);
            }
            if (geste != null) Toucher(fond.gameObject, fond, geste);
        }

        /// <summary>Le clavier à 12 touches. Seules celles de `vives` ont un geste ; les autres sont du plastique.</summary>
        private void Clavier(params (string touche, System.Action geste)[] vives)
        {
            string[] signes = { "1", "2", "3", "4", "5", "6", "7", "8", "9", "*", "0", "#" };
            const float marge = 10f, ecartX = 6f, ecartY = 4f;
            for (int k = 0; k < signes.Length; k++)
            {
                Image fond = Plastique("Touche_" + signes[k], touches, ToucheHaut, ToucheBas, DecorsDeScene.Filets.AutonomyInbox.I, 4f, 0x16 / 255f);
                int col = k % 3, lig = k / 3;
                RectTransform rt = fond.rectTransform;
                // Trois colonnes ÉGALES : (large - 2 marges - 2 écarts) / 3, dites en ancres de tiers.
                rt.anchorMin = new Vector2(col / 3f, 1f);
                rt.anchorMax = new Vector2((col + 1) / 3f, 1f);
                float gauche = marge - col * (2f * marge - ecartX) / 3f;
                float droite = 2f * marge * (col + 1) / 3f - marge + ecartX * (2 - col) / 3f;
                float y = lig * (HauteurDeToucheCss + ecartY);
                rt.offsetMin = new Vector2(Px(gauche), -Px(y + HauteurDeToucheCss));
                rt.offsetMax = new Vector2(-Px(droite), -Px(y));
                TextMeshProUGUI t = Texte("Signe", fond.transform, signes[k], 8f, ToucheMot, TextAlignmentOptions.Center, true, false);
                Stretch(t.rectTransform, Vector2.zero, Vector2.zero);
                foreach ((string touche, System.Action geste) in vives)
                    if (touche == signes[k]) Toucher(fond.gameObject, fond, geste);
            }
        }

        /// <summary>L'UNIQUE site de création des boutons de l'écran (retour d'appui). Le graphique du bouton reçoit le doigt.</summary>
        private void Toucher(GameObject hote, Graphic surface, System.Action geste)
        {
            surface.raycastTarget = true;
            Button b = Retour.NouveauBouton(hote);
            b.targetGraphic = surface;
            b.onClick.AddListener(() => geste());
        }

        // --------------------------------------------------------------- briques

        private void ClearRows()
        {
            renderedTexts.Clear();
            foreach (RectTransform zone in new[] { tete, rowsArea, pied, commandes, touches })
                if (zone != null)
                    for (int i = zone.childCount - 1; i >= 0; i--)
                    {
                        GameObject vieux = zone.GetChild(i).gameObject;
                        vieux.SetActive(false);   // détruit en fin d'image : éteint tout de suite, il ne se lit plus
                        UnityEngine.Object.Destroy(vieux);
                    }
        }

        private void TrackText(TextMeshProUGUI comp, string text)
        {
            if (!string.IsNullOrEmpty(text)) renderedTexts.Add(text);
        }

        private void EnsureEventSystem()
        {
            if (FindFirstObjectByType<EventSystem>() == null)
            {
                GameObject es = new GameObject("EventSystem", typeof(EventSystem));
                es.AddComponent<InputSystemUIInputModule>();
            }
        }

        private static Color Voilee(Color encre) => Color.Lerp(LcdBas, encre, 0.62f);   // `.msg.lu` / `.mi.ret` : opacité composée en sRGB

        private static GameObject NewUI(string name, Transform parent)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return go;
        }

        private static Image NewImage(string name, Transform parent, Color couleur)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer));
            go.transform.SetParent(parent, false);
            Image img = go.AddComponent<Image>();
            img.color = couleur;
            img.raycastTarget = false;
            return img;
        }

        /// <summary>Un bloc à bord : fond + filet MESURÉ de la maquette (`DecorsDeScene.Filets.AutonomyInbox`).</summary>
        private static Image Case(string nom, Transform parent, Color fond, SpecFilet[] bord)
        {
            Image img = NewImage(nom, parent, fond);
            Filets.Poser(img.rectTransform, bord);
            return img;
        }

        /// <summary>Une touche de plastique : coins arrondis, dégradé vertical, bord.</summary>
        private Image Plastique(string nom, Transform parent, Color haut, Color bas, SpecFilet[] bord, float rayonCss, float eclat)
        {
            Image img = NewImage(nom, parent, Color.Lerp(haut, bas, 0.5f));
            img.sprite = ProceduralUI.RoundedRectMask(16);
            img.type = Image.Type.Sliced;
            img.pixelsPerUnitMultiplier = 16f / Px(rayonCss);
            Image reflet = NewImage("Reflet", img.transform, Color.white);
            reflet.sprite = ProceduralUI.VerticalGradient(32, haut, bas);
            Stretch(reflet.rectTransform, Vector2.one * Px(1.2f), Vector2.one * -Px(1.2f));   // à l'intérieur du bord de 1 px, coins sous l'arc
            // `inset 0 1px 0` : l'arête haute prend la lumière.
            Color blanc = Color.white;
            blanc.a = ProceduralUI.AlphaSrgbVersLineaire(Color.white, haut, eclat);
            RectTransform arete = NewImage("Arete", img.transform, blanc).rectTransform;
            arete.anchorMin = new Vector2(0f, 1f);
            arete.anchorMax = Vector2.one;
            arete.offsetMin = new Vector2(Px(rayonCss), -Px(2f));
            arete.offsetMax = new Vector2(-Px(rayonCss), -Px(1f));
            Filets.Poser(img.rectTransform, bord);
            return img;
        }

        private void Arrondir(Image img, float rayonCss)
        {
            img.sprite = ProceduralUI.RoundedRectMask(16);
            img.type = Image.Type.Sliced;
            img.pixelsPerUnitMultiplier = 16f / Px(rayonCss);
        }

        /// <summary>`box-shadow: 0 dy flou` (ombre portée, ou lueur à dy = 0) : peinte HORS de la forme seulement, l'alpha CSS traduit
        /// pour le mélange linéaire sur `fond`.</summary>
        private void Ombre(Transform hote, Color teinte, Color fond, float alphaCss, float rayonCss, float flouCss, float dyCss)
        {
            teinte.a = ProceduralUI.AlphaSrgbVersLineaire(teinte, fond, alphaCss);
            Image img = NewImage("Ombre", hote, Color.white);
            img.sprite = ProceduralUI.RoundedRectShadow(PxEntier(rayonCss), PxEntier(flouCss), teinte);
            img.type = Image.Type.Sliced;
            img.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            float f = PxEntier(flouCss), dy = Px(dyCss);
            Stretch(img.rectTransform, new Vector2(-f, -f - dy), new Vector2(f, f - dy));
        }

        /// <summary>La boîte de ligne CSS (`line-height` en multiple du corps) : TMP avance de `lineHeight` et ne mesure une ligne seule que
        /// de la montante à la descendante — l'interligne et les deux demi-marges rendent ce que la maquette réserve.</summary>
        private static void Ligne(TextMeshProUGUI t, float ratio)
        {
            UnityEngine.TextCore.FaceInfo face = t.font.faceInfo;
            t.lineSpacing = (ratio - face.lineHeight / face.pointSize) * 100f;
            float demi = Mathf.Max(0f, (ratio - (face.ascentLine - face.descentLine) / face.pointSize) * t.fontSize * 0.5f);
            t.margin = new Vector4(t.margin.x, demi, t.margin.z, demi);
        }

        /// <summary>`.saisie b` : les deux chiffres qui disent le geste, 12 px gras dans une ligne de 9.</summary>
        private static string ChiffresEnGrand(string phrase) =>
            System.Text.RegularExpressions.Regex.Replace(phrase, "[12]", "<b><size=133%>$0</size></b>");

        private TextMeshProUGUI Texte(string nom, Transform parent, string valeur, float css, Color couleur, TextAlignmentOptions ancre, bool gras, bool mono)
        {
            GameObject go = new GameObject(nom, typeof(RectTransform), typeof(CanvasRenderer));
            go.transform.SetParent(parent, false);
            TextMeshProUGUI t = go.AddComponent<TextMeshProUGUI>();
            t.font = mono ? Mono(gras) : font;
            if (!mono && gras) t.fontStyle = FontStyles.Bold | FontStyles.UpperCase;   // touches et BIP : capitales en STYLE, casse de phrase en donnée
            if (mono) t.fontStyle = FontStyles.UpperCase;
            t.text = valeur;
            t.fontSize = Px(css);
            t.alignment = ancre;
            t.color = couleur;
            t.textWrappingMode = TextWrappingModes.NoWrap;
            t.overflowMode = TextOverflowModes.Overflow;
            t.raycastTarget = false;
            if (mono) Ligne(t, LigneCss);
            return t;
        }

        private const float LigneCss = 1.55f;   // `body` de la maquette, hérité par tout l'écran LCD

        private static void Envelopper(TextMeshProUGUI t) => t.textWrappingMode = TextWrappingModes.Normal;

        /// <summary>La conséquence d'un choix : minuscules (`em`), à droite, largeur bornée.</summary>
        private void Large(TextMeshProUGUI t, float css)
        {
            t.fontStyle = FontStyles.Normal;
            Envelopper(t);
            LayoutElement le = t.gameObject.AddComponent<LayoutElement>();
            le.preferredWidth = Px(css);
            le.minWidth = Px(css);
        }

        /// <summary>`.env` : l'enveloppe est TRACÉE (la police à chasse fixe n'a pas « ✉ »).</summary>
        private void Enveloppe(Transform parent, Color couleur)
        {
            const int l = 44, h = 32;
            var traits = new List<IList<Vector2>>
            {
                new[] { new Vector2(3, 3), new Vector2(41, 3), new Vector2(41, 29), new Vector2(3, 29), new Vector2(3, 3) },
                new[] { new Vector2(3, 3), new Vector2(22, 18), new Vector2(41, 3) },
            };
            Image img = NewImage("Enveloppe", parent, Color.white);
            img.sprite = ProceduralUI.Chemin(l, h, traits, 3.5f, couleur);
            Taille(img.gameObject, 5.4f, 4f);
        }

        private RectTransform Rangee(string nom, Transform parent, float ecartCss)
        {
            GameObject go = NewUI(nom, parent);
            Regler(go.AddComponent<HorizontalLayoutGroup>(), ecartCss, TextAnchor.MiddleLeft);
            return (RectTransform)go.transform;
        }

        private void Regler(HorizontalLayoutGroup h, float ecartCss, TextAnchor ancre, float margeXCss = 0f, float margeYCss = 0f)
        {
            h.spacing = Px(ecartCss);
            h.childAlignment = ancre;
            h.padding = new RectOffset(Mathf.RoundToInt(Px(margeXCss)), Mathf.RoundToInt(Px(margeXCss)), Mathf.RoundToInt(Px(margeYCss)), Mathf.RoundToInt(Px(margeYCss)));
            h.childControlWidth = true; h.childControlHeight = true;
            h.childForceExpandWidth = false; h.childForceExpandHeight = false;
        }

        private VerticalLayoutGroup Colonne(GameObject go, float ecartCss, float gauche, float droite, float haut, float bas)
        {
            VerticalLayoutGroup v = go.AddComponent<VerticalLayoutGroup>();
            v.spacing = Px(ecartCss);
            v.padding = new RectOffset(Mathf.RoundToInt(Px(gauche)), Mathf.RoundToInt(Px(droite)), Mathf.RoundToInt(Px(haut)), Mathf.RoundToInt(Px(bas)));
            v.childControlWidth = true; v.childControlHeight = true;
            v.childForceExpandWidth = true; v.childForceExpandHeight = false;
            return v;
        }

        private void Hauteur(GameObject go, float css)
        {
            LayoutElement le = go.AddComponent<LayoutElement>();
            le.minHeight = le.preferredHeight = Px(css);
            le.flexibleHeight = 0f;
        }

        /// <summary>Prend ce qui reste, sans rien exiger : le contenu défile, la coque et le clavier ne bougent pas.</summary>
        private static void Extensible(GameObject go)
        {
            LayoutElement le = go.AddComponent<LayoutElement>();
            le.minHeight = 0f;
            le.preferredHeight = 0f;
            le.flexibleHeight = 1f;
        }

        private static void Flexible(GameObject go, float part = 1f)
        {
            LayoutElement le = go.AddComponent<LayoutElement>();
            le.preferredWidth = 0f;
            le.flexibleWidth = part;
        }

        private void Taille(GameObject go, float largeurCss, float hauteurCss)
        {
            LayoutElement le = go.AddComponent<LayoutElement>();
            le.minWidth = le.preferredWidth = Px(largeurCss);
            le.minHeight = le.preferredHeight = Px(hauteurCss);
        }

        /// <summary>Pose au px CSS près : ancre horizontale `ax` (0 gauche, 1 droite), x depuis l'ancre, y depuis le HAUT.</summary>
        private void Poser(Image img, float ax, float x, float y, float largeur, float hauteur)
        {
            RectTransform rt = img.rectTransform;
            rt.anchorMin = rt.anchorMax = new Vector2(ax, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = new Vector2(Px(x), -Px(y));
            rt.sizeDelta = new Vector2(Px(largeur), Px(hauteur));
        }

        private static void Stretch(RectTransform rt, Vector2 offMin, Vector2 offMax)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = offMin;
            rt.offsetMax = offMax;
        }
    }
}
