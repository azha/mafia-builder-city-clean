using System;
using System.Collections;
using System.Globalization;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using MafiaCleanCity.I18n;
using MafiaCleanCity.Shell;
using TMPro;

namespace MafiaCleanCity.Operational.Lieutenant
{
    /// <summary>⑧ PLANS D'EXÉCUTION (TD-1330) — le palier de décision du joueur ne monte que par des cycles menés à terme, et un cycle n'existe
    /// que si l'écran l'engage. Trois gestes : signer un ordre engage le premier cycle (`SignerOrdre`), « Engager un cycle » les suivants sur
    /// l'ordre en cours, « Monter le palier » quand la régularité est atteinte. L'écran rend toujours la RELECTURE, jamais une supposition.
    /// ⚠️ Les mots passent par `Libelle.De` en clair, pas par `Lib` : `garde-population-cles.py` ne suit un helper que dans SON fichier.</summary>
    public partial class LieutenantScreenController
    {
        /// <summary>Au palier 1 la fenêtre et la règle sont FORCÉES (un cycle, `ABORT`), et elles restent légales aux paliers suivants.</summary>
        private const int FenetreEngagee = 1;
        private const string RegleEngagee = "ABORT";

        /// <summary>Où en est le plan actif d'un lieutenant.</summary>
        public enum EtatDePlan
        {
            Aucun,
            /// <summary>Au moins un cycle est encore à venir : le back refuse d'en engager un autre.</summary>
            CycleAVenir,
            /// <summary>Tous ses cycles sont passés sans être joués (l'horloge du joueur a sauté pendant une absence) : le back déclasse ce
            /// plan à la création suivante. Le geste doit donc rester ARMÉ, sinon plus rien ne débloque le lieutenant.</summary>
            CycleEnjambe,
        }

        private ExecutionPlanClient planClient;
        private HorlogeLegereClient horlogeClient;
        private ExecutionPlanTimelineProjection timeline;
        private string timelineDe;          // le lieutenant dont `timeline` est la timeline
        private double? minuteDeJeu;        // relue AVEC la timeline ; null = inconnue
        private double? secondesParMinuteDeJeu;
        private Coroutine relectureALEcheance;
        private bool enArrierePlan, planEnCours;
        private string decisionAConfirmer;  // PROMOTE_TO_DEFAULT | REVOKE touché sous un cycle engagé, en attente de confirmation
        private string confirmationDe;      // le lieutenant ouvert à ce toucher : la confirmation ne vaut que pour lui

        private RectTransform plansSection, plansRows;
        private TextMeshProUGUI plansTitre, avertissementCycle;
        private Button engagerButton, confirmerInterruptionButton, monterPalierButton;

        /// <summary>La timeline du lieutenant OUVERT ; null tant qu'elle n'est pas lue (jamais celle du précédent).</summary>
        public ExecutionPlanTimelineProjection TimelineCourante => timeline != null && timelineDe == LastRecruitedId ? timeline : null;
        /// <summary>Crochets de test.</summary>
        public ExecutionPlanClient ClientDesPlans { get { EnsureInitialized(); return planClient; } }
        public Button EngagerButton => engagerButton;
        public Button MonterPalierButton => monterPalierButton;
        public Button ConfirmerInterruptionButton => confirmerInterruptionButton;
        public bool EngagerVisible => engagerButton != null && engagerButton.gameObject.activeSelf && SectionOrdreVisible;
        public bool AvertissementCycleVisible => avertissementCycle != null && avertissementCycle.gameObject.activeSelf;
        /// <summary>Crochet de test : les lignes de plan DESSINÉES (celles qu'un re-rendu a condamnées sont déjà inactives).</summary>
        public int LignesDePlanDessinees => plansRows == null ? 0 : plansRows.Cast<Transform>().Count(t => t.gameObject.activeSelf);
        /// <summary>Crochet de test : la phrase du dernier refus d'un geste de plan ; null si le dernier a réussi.</summary>
        public string DernierRefusDePlan { get; private set; }

        // ------------------------------------------------------------------------------------------------ l'état d'un plan

        /// <summary>Pure. Le prédicat est CELUI du back (`cycle_tick >= game_minute`, minutes entières), jamais plus strict. Horloge
        /// inconnue ⇒ `CycleEnjambe`, donc geste armé : un armement à tort coûte un refus que l'écran dit, un désarmement à tort bloque
        /// le joueur.</summary>
        public static EtatDePlan EtatDuPlan(ExecutionPlanTimelineProjection t, double? minute)
        {
            ExecutionPlanProjection[] actifs = (t?.plans ?? Array.Empty<ExecutionPlanProjection>())
                .Where(p => p != null && p.plan_status == "ACTIVE").ToArray();
            if (actifs.Length == 0) return EtatDePlan.Aucun;
            return minute.HasValue && actifs.Any(p => ProchainCycle(p, minute.Value).HasValue) ? EtatDePlan.CycleAVenir : EtatDePlan.CycleEnjambe;
        }

        private static long? ProchainCycle(ExecutionPlanProjection p, double minute)
        {
            long maintenant = (long)Math.Floor(minute);
            return (p.slots ?? Array.Empty<ExecutionCycleSlotProjection>())
                .Where(s => s != null && s.cycle_tick >= maintenant).Select(s => (long?)s.cycle_tick).Min();
        }

        private EtatDePlan EtatCourant => EtatDuPlan(TimelineCourante, minuteDeJeu);

        // ------------------------------------------------------------------------------------------------ la lecture

        private void InitialiserLesPlans()
        {
            planClient = new ExecutionPlanClient { BaseUrl = baseUrl };
            horlogeClient = new HorlogeLegereClient { BaseUrl = baseUrl, EnArrierePlan = () => enArrierePlan };
        }

        /// <summary>Relit la timeline du lieutenant ouvert, PUIS l'horloge (la plus fraîche en dernier : une minute en retard ferait croire à
        /// venir un cycle déjà passé), et rend. Un échec garde la timeline connue mais oublie la minute ⇒ dans le doute, armé.</summary>
        public IEnumerator RefreshPlans()
        {
            EnsureInitialized();
            string id = LastRecruitedId;
            if (!IsAuthenticated || string.IsNullOrEmpty(id)) yield break;

            ExecutionPlanTimelineProjection lue = null;
            yield return planClient.LireTimeline(id, Token, t => lue = t,
                (c, m) => Debug.LogWarning($"[Lieutenant] timeline des plans indisponible ({c}) : {m}"));
            if (Destroyed || id != LastRecruitedId) yield break;

            HorlogeLegereDto horloge = null;
            yield return horlogeClient.Lire(Token, h => horloge = h,
                (c, m) => Debug.LogWarning($"[Lieutenant] horloge indisponible ({c}) : {m}"));
            if (Destroyed || id != LastRecruitedId) yield break;

            if (lue != null) { timeline = lue; timelineDe = id; }
            minuteDeJeu = lue != null ? horloge?.GameMinute : null;
            secondesParMinuteDeJeu = horloge?.SecondesParMinuteDeJeu;
            RenderBands();
            ProgrammerLaRelecture(id);
        }

        /// <summary>Quand le prochain cycle passe, l'écran relit : sinon le bouton resterait éteint sur un cycle terminé. La durée réelle ne
        /// sert qu'à choisir QUAND relire ; le prédicat, lui, ne compare que des minutes de jeu.</summary>
        private void ProgrammerLaRelecture(string id)
        {
            if (relectureALEcheance != null) { StopCoroutine(relectureALEcheance); relectureALEcheance = null; }
            if (EtatCourant != EtatDePlan.CycleAVenir || !(secondesParMinuteDeJeu > 0) || !isActiveAndEnabled) return;
            long prochain = TimelineCourante.plans.Where(p => p != null && p.plan_status == "ACTIVE")
                .Select(p => ProchainCycle(p, minuteDeJeu.Value)).Where(c => c.HasValue).Min().Value;
            double secondes = (prochain - minuteDeJeu.Value + 1) * secondesParMinuteDeJeu.Value;
            relectureALEcheance = StartCoroutine(RelireALEcheance(id, (float)secondes));
        }

        private IEnumerator RelireALEcheance(string id, float secondes)
        {
            yield return new WaitForSecondsRealtime(secondes);
            relectureALEcheance = null;
            // En arrière-plan : rien. Le retour au premier plan relit.
            if (!Destroyed && !enArrierePlan && id == LastRecruitedId) StartCoroutine(RefreshBands());
        }

        /// <summary>Un écran désactivé perd ses coroutines en route : sans cette remise à zéro, les gestes de plan resteraient muets au retour.</summary>
        private void OnDisable() { planEnCours = false; relectureALEcheance = null; gesteDeRegleEnCours = false; }   // coroutine arrêtée : pas de `finally`

        private void OnApplicationPause(bool enPause) => ChangerDePlan(enPause);

        private void OnApplicationFocus(bool focus)
        {
            if (Application.platform == RuntimePlatform.Android) ChangerDePlan(!focus);   // même règle qu'AppShell : l'éditeur perd le focus à chaque clic ailleurs
        }

        private void ChangerDePlan(bool fond)
        {
            bool retour = enArrierePlan && !fond;
            enArrierePlan = fond;
            if (retour && initialized && IsAuthenticated && isActiveAndEnabled && !string.IsNullOrEmpty(LastRecruitedId))
                StartCoroutine(RefreshBands());   // l'horloge a pu sauter pendant l'absence
        }

        // ------------------------------------------------------------------------------------------------ les gestes

        /// <summary>« Engager un cycle » : un plan de plus sur l'ordre EN COURS, sans le ré-émettre. Sans ordre servi, rien ne part. PUBLIC :
        /// la garde le pilote.</summary>
        public IEnumerator EngagerUnCycle()
        {
            EnsureInitialized();
            string ordreId = TimelineCourante?.current_standing_order_id;
            if (!IsAuthenticated || planEnCours || string.IsNullOrEmpty(ordreId)) yield break;
            yield return CreerLePlan(ordreId, apresSignature: false);
        }

        /// <summary>Crée le plan, relit l'écran, et dit le refus s'il y en a un. Le mot du refus se choisit APRÈS la relecture : les deux 409
        /// (ordre échu, cycle déjà engagé) portent le même code, et c'est la fraîcheur servie de l'ordre qui les sépare.
        /// `apresSignature` : l'ordre vient d'être signé ; un plan refusé ne l'annule pas, le bilan dit donc l'ordre, et le refus s'ajoute.</summary>
        private IEnumerator CreerLePlan(string ordreId, bool apresSignature)
        {
            string id = LastRecruitedId;
            planEnCours = true;
            try   // tenu jusqu'à la fin de la relecture : le bouton est encore armé tant que la timeline n'est pas relue
            {
                bool ok = false; long code = 0; string servie = null;
                yield return planClient.CreerPlan(ordreId, FenetreEngagee, RegleEngagee, Token, _ => ok = true, (c, m) =>
                {
                    code = c;
                    servie = planClient.DernierePhraseDeRefus;
                    Debug.LogWarning($"[Lieutenant] création de plan refusée ({c}) : {m}");
                });
                if (Destroyed || id != LastRecruitedId) yield break;
                DernierRefusDePlan = null;
                if (decisionsRefusText != null) decisionsRefusText.text = "";
                yield return RefreshBands();
                if (Destroyed || id != LastRecruitedId) yield break;
                if (!ok) DireLeRefus(servie, MotDuRefusDePlan(code, CurrentBands?.standing_order?.freshness));
                if (ok || apresSignature) SetOutcome(Libelle.De("famille", "ecran", "Décision appliquée ✓"), AccentMild);
            }
            finally { planEnCours = false; }
        }

        /// <summary>Pure. Le mot de l'écran pour un plan refusé, quand le back ne sert pas de phrase.</summary>
        public static string MotDuRefusDePlan(long code, string fraicheur)
        {
            if (code != 409) return MotDuRefus("autre");
            switch (fraicheur)
            {
                case "NONE": return MotDuRefus("aucun_ordre");
                case "EXPIRED": return Libelle.De("famille", "ecran", "Renouveler l’ordre pour engager un cycle");
                default: return Libelle.De("famille", "ecran", "Refus\u00A0: un plan est déjà en cours sur ce lieutenant.");
            }
        }

        /// <summary>« Monter le palier ». Le refus reste possible bouton allumé (un cycle a pu échouer depuis la lecture) : il est dit.
        /// PUBLIC : la garde le pilote.</summary>
        public IEnumerator MonterLePalier()
        {
            EnsureInitialized();
            string id = LastRecruitedId;
            if (!IsAuthenticated || planEnCours || string.IsNullOrEmpty(id)) yield break;
            planEnCours = true;
            bool ok = false; string servie = null;
            yield return planClient.MonterLePalier(id, Token, _ => ok = true, (c, m) =>
            {
                servie = planClient.DernierePhraseDeRefus;
                Debug.LogWarning($"[Lieutenant] montée de palier refusée ({c}) : {m}");
            });
            planEnCours = false;
            if (Destroyed || id != LastRecruitedId) yield break;
            DernierRefusDePlan = null;
            if (decisionsRefusText != null) decisionsRefusText.text = "";
            yield return RefreshBands();
            if (Destroyed || id != LastRecruitedId) yield break;
            if (ok) SetOutcome(Libelle.De("famille", "ecran", "Décision appliquée ✓"), AccentMild);
            else DireLeRefus(servie, MotDuRefus("autre"));
        }

        private void DireLeRefus(string servie, string mot)
        {
            DernierRefusDePlan = servie ?? mot;
            SetOutcome(mot, AccentSevere);   // le mot de l'écran, sans chiffre ; la phrase servie peut en porter (palier) : hors du corpus
            if (decisionsRefusText != null) decisionsRefusText.text = DernierRefusDePlan;
        }

        /// <summary>« Retirer » et « En faire la règle » tuent l'ordre, donc interrompent le cycle engagé et remettent la régularité à zéro. Sous un
        /// cycle à venir, le premier toucher demande confirmation (un second la referme) ; sinon la décision part. On prévient, on n'interdit pas.</summary>
        public void ToucherDecisionQuiTueLOrdre(string kind)
        {
            if (!AvertissementCycleVisible) { StartCoroutine(DecideOrdre(kind)); return; }
            decisionAConfirmer = decisionAConfirmer == kind && confirmationDe == LastRecruitedId ? null : kind;
            confirmationDe = LastRecruitedId;
            RenderPlans();
        }

        private void ConfirmerInterruption()
        {
            string kind = confirmationDe == LastRecruitedId ? decisionAConfirmer : null;   // un autre lieutenant a pu être ouvert depuis
            decisionAConfirmer = null;
            RenderPlans();
            if (!string.IsNullOrEmpty(kind)) StartCoroutine(DecideOrdre(kind));
        }

        // ------------------------------------------------------------------------------------------------ la construction

        /// <summary>Au pied de la section de l'ordre : le geste, l'avertissement et sa confirmation.</summary>
        private void AjouterLesGestesDePlan(RectTransform section)
        {
            engagerButton = AddActionButton(section, "engager_un_cycle", Libelle.De("famille", "ecran", "Engager un cycle"), () => StartCoroutine(EngagerUnCycle()));
            avertissementCycle = NewText("AvertissementCycle", section, Libelle.De("famille", "ecran", "Un cycle est engagé\u00A0: le retirer l’interrompt."), 13, TextAlignmentOptions.Left);
            avertissementCycle.color = AccentModerate;
            avertissementCycle.textWrappingMode = TextWrappingModes.Normal;
            confirmerInterruptionButton = AddActionButton(section, "interrompre_le_cycle_engage", Libelle.De("famille", "ecran", "Interrompre le cycle engagé"), ConfirmerInterruption);
            engagerButton.gameObject.SetActive(false);
            avertissementCycle.gameObject.SetActive(false);
            confirmerInterruptionButton.gameObject.SetActive(false);
        }

        /// <summary>La pile des plans du lieutenant et « Monter le palier ».</summary>
        private void BuildPlansSection(Transform parent)
        {
            GameObject sec = NewUI("PlansSection", parent);
            ConfigurerPile(sec);
            plansSection = (RectTransform)sec.transform;
            NewSectionLabel(plansSection, Libelle.De("famille", "ecran", "Cycles engagés"));
            plansTitre = plansSection.GetChild(plansSection.childCount - 1).GetComponent<TextMeshProUGUI>();
            GameObject rows = NewUI("PlansRows", plansSection);
            ConfigurerPile(rows);
            plansRows = (RectTransform)rows.transform;
            monterPalierButton = AddActionButton(plansSection, "monter_le_palier", Libelle.De("famille", "ecran", "Monter le palier"), () => StartCoroutine(MonterLePalier()));
            sec.SetActive(false);
            sectionsDetail.Add(plansSection);
        }

        /// <summary>Dans le bloc « Signer l'ordre » : ce que la signature engage. Au palier 1 les deux valeurs sont forcées ⇒ dites, pas choisies.</summary>
        private void AjouterCeQueLaSignatureEngage(Transform bloc)
        {
            LigneDEngagement(bloc, "EngagementFenetre", Libelle.De("famille", "ecran", "Cycles engagés"), Libelle.De("famille", "ecran", "Un cycle par jour"));
            LigneDEngagement(bloc, "EngagementRegle", Libelle.De("famille", "ecran", "Si ça dérape"), Libelle.De("famille", "ecran", "On arrête tout"));
        }

        private void LigneDEngagement(Transform bloc, string nom, string libelle, string valeur)
        {
            TextMeshProUGUI t = NewText(nom, bloc, libelle + " · " + valeur, 12, TextAlignmentOptions.Left);
            if (!textComponents.Contains(t)) textComponents.Add(t);
        }

        // ------------------------------------------------------------------------------------------------ le rendu

        /// <summary>Les trois lignes d'état, à côté de « Ordre permanent » ; aucune tant que la timeline n'est pas lue.</summary>
        private void AjouterLesLignesDuPalier()
        {
            ExecutionPlanTimelineProjection t = TimelineCourante;
            if (t == null) return;
            AddStatusRow("regularite", Libelle.De("famille", "ecran", "Régularité"), StabilityBucketLabel(t.stability_bucket),
                t.stability_bucket == "READY_TO_ADVANCE" ? AccentMild : AccentModerate);
            // Le palier et les cycles permis sont les deux SEULS nombres que le back donne au joueur ici ; hors du corpus « pas de scalaire brut ».
            AddStatusRow("palier_de_decision", Libelle.De("famille", "ecran", "Palier de décision"), Nombre(t.decision_horizon_tier), TextPrimary, horsCorpus: true);
            AddStatusRow("cycles_permis", Libelle.De("famille", "ecran", "Cycles permis"), Nombre(t.cycles_ahead), TextPrimary, horsCorpus: true);
        }

        private static string Nombre(int n) => n > 0 ? n.ToString(CultureInfo.InvariantCulture) : "—";

        /// <summary>L'armement suit la timeline RELUE et l'horloge (voir `EtatDuPlan`) ; appelé par `RenderDecisions` à chaque rendu.</summary>
        private void RenderPlans()
        {
            if (Destroyed || plansSection == null) return;
            ExecutionPlanTimelineProjection t = TimelineCourante;
            EtatDePlan etat = EtatCourant;

            engagerButton.gameObject.SetActive(!string.IsNullOrEmpty(t?.current_standing_order_id));
            GriserBouton(engagerButton, etat == EtatDePlan.CycleAVenir);
            // Un plan actif dont l'horloge ne dit pas l'état : prévenir à tort coûte un mot, se taire à tort coûte un cycle.
            bool prevenir = etat == EtatDePlan.CycleAVenir || (etat == EtatDePlan.CycleEnjambe && !minuteDeJeu.HasValue);
            avertissementCycle.gameObject.SetActive(prevenir);
            if (!prevenir || confirmationDe != LastRecruitedId) decisionAConfirmer = null;
            confirmerInterruptionButton.gameObject.SetActive(decisionAConfirmer != null);

            for (int i = plansRows.childCount - 1; i >= 0; i--)
            {
                GameObject vieille = plansRows.GetChild(i).gameObject;
                vieille.SetActive(false);   // `Destroy` n'agit qu'en fin de frame
                Destroy(vieille);
            }
            plansSection.gameObject.SetActive(t != null);
            if (t == null) return;
            GriserBouton(monterPalierButton, t.stability_bucket != "READY_TO_ADVANCE");
            ExecutionPlanProjection[] plans = (t.plans ?? Array.Empty<ExecutionPlanProjection>()).Where(p => p != null).Reverse().ToArray();
            plansTitre.gameObject.SetActive(plans.Length > 0);
            foreach (ExecutionPlanProjection p in plans)   // le plus récent d'abord
                AddStatusRow("plan_" + p.plan_id, PlanStatusLabel(p.plan_status),
                    string.Join(" · ", (p.slots ?? Array.Empty<ExecutionCycleSlotProjection>()).Where(s => s != null).Select(s => SlotStatusLabel(s.slot_status))),
                    p.plan_status == "ACTIVE" || p.plan_status == "COMPLETED" ? AccentMild : AccentModerate, parent: plansRows);
        }

        /// <summary>Crochet de test : rend une timeline FABRIQUÉE sur le lieutenant ouvert, à une minute de jeu donnée (null = horloge inconnue).
        /// Ne prouve jamais ce que le back sert.</summary>
        public void RendreTimelinePourTest(ExecutionPlanTimelineProjection fabriquee, double? minute)
        {
            EnsureInitialized();
            timeline = fabriquee;
            timelineDe = LastRecruitedId;
            minuteDeJeu = minute;
            RenderBands();
        }

        // ------------------------------------------------------------------------------------------------ les mots

        /// <summary>`stability-bucket.ts:27` — LOW | BUILDING | READY_TO_ADVANCE.</summary>
        public static string StabilityBucketLabel(string b)
        {
            switch (b)
            {
                case "LOW": return Libelle.De("famille", "stabilitybucket", "Pas encore régulier");
                case "BUILDING": return Libelle.De("famille", "stabilitybucket", "La régularité s’installe");
                case "READY_TO_ADVANCE": return Libelle.De("famille", "stabilitybucket", "Prêt à monter");
                default: return string.IsNullOrWhiteSpace(b) ? "—" : Libelle.De("famille", "stabilitybucket", "Inconnu");
            }
        }

        /// <summary>`execution_plan_status` (`0141_vertical_horizon.sql:131-136`).</summary>
        public static string PlanStatusLabel(string s)
        {
            switch (s)
            {
                case "ACTIVE": return Libelle.De("famille", "planstatus", "En cours");
                case "ESCALATED": return Libelle.De("famille", "planstatus", "Escaladé");
                case "ABORTED": return Libelle.De("famille", "planstatus", "Interrompu");
                case "COMPLETED": return Libelle.De("famille", "planstatus", "Terminé");
                case "ADAPTED": return Libelle.De("famille", "planstatus", "Réadapté");
                default: return string.IsNullOrWhiteSpace(s) ? "—" : Libelle.De("famille", "planstatus", "Inconnu");
            }
        }

        /// <summary>`cycle_slot_status` (`0141_vertical_horizon.sql:196-203`).</summary>
        public static string SlotStatusLabel(string s)
        {
            switch (s)
            {
                case "PENDING": return Libelle.De("famille", "slotstatus", "Prévu");
                case "EXECUTED_ON_PLAN": return Libelle.De("famille", "slotstatus", "Exécuté");
                case "DEVIATED": return Libelle.De("famille", "slotstatus", "Dévié");
                case "ADAPTED": return Libelle.De("famille", "slotstatus", "Réadapté");
                case "ABORTED": return Libelle.De("famille", "slotstatus", "Interrompu");
                case "SKIPPED": return Libelle.De("famille", "slotstatus", "Sauté");
                default: return string.IsNullOrWhiteSpace(s) ? "—" : Libelle.De("famille", "slotstatus", "Inconnu");
            }
        }

        /// <summary>Le volet « plans » de `RendreTousLesLibelles` : les mots qu'un compte neuf n'affiche pas à la construction.</summary>
        private static void RejouerLesMotsDesPlans()
        {
            foreach (string b in new[] { "LOW", "BUILDING", "READY_TO_ADVANCE", "__inconnu__" }) StabilityBucketLabel(b);
            foreach (string s in new[] { "ACTIVE", "ESCALATED", "ABORTED", "COMPLETED", "ADAPTED", "__inconnu__" }) PlanStatusLabel(s);
            foreach (string s in new[] { "PENDING", "EXECUTED_ON_PLAN", "DEVIATED", "ADAPTED", "ABORTED", "SKIPPED", "__inconnu__" }) SlotStatusLabel(s);
            Libelle.De("famille", "ecran", "Régularité"); Libelle.De("famille", "ecran", "Palier de décision"); Libelle.De("famille", "ecran", "Cycles permis");
            MotDuRefusDePlan(409, "EXPIRED"); MotDuRefusDePlan(409, "FRESH");
        }
    }
}
