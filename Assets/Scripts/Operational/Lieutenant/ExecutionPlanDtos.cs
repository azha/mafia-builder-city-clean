using System;

namespace MafiaCleanCity.Operational.Lieutenant
{
    // ⑧ PLANS D'EXÉCUTION (TD-1330) — les corps de `execution-plan.service.ts` et `horizon-tier-advancement.controller.ts`, relevés dans le
    // code du back @c8dc0f01. Noms en snake_case, et TOUTES les clés servies déclarées : `JsonUtility` jette sans rien dire celles que le
    // DTO ne nomme pas. Les champs murés côté back (`expected_constraints`, `committed_action_ref`, `deviation_record`) ne sont pas servis.

    /// <summary>`GET /v1/meta/horizon/execution-plans?lieutenant_id=` — cinq clés.</summary>
    [Serializable]
    public class ExecutionPlanTimelineProjection
    {
        /// <summary>Tous les plans du lieutenant, du plus ANCIEN au plus récent.</summary>
        public ExecutionPlanProjection[] plans;
        public string stability_bucket;            // LOW | BUILDING | READY_TO_ADVANCE — une bande, jamais le compteur
        public int decision_horizon_tier;          // 1..3, commun à tous les lieutenants du joueur
        public int cycles_ahead;
        /// <summary>L'ordre courant, engageable ; null (lu « » par JsonUtility) sans ordre, ou si le lieutenant n'est pas au joueur.</summary>
        public string current_standing_order_id;
    }

    [Serializable]
    public class ExecutionPlanProjection
    {
        public string plan_id;
        public string lieutenant_id;
        public string standing_order_id;
        public int execution_window;
        public string deviation_rule;              // ABORT | ESCALATE | ADAPT
        public string plan_status;                 // ACTIVE | ESCALATED | ABORTED | COMPLETED | ADAPTED
        public long created_at_tick;
        public ExecutionCycleSlotProjection[] slots;
    }

    [Serializable]
    public class ExecutionCycleSlotProjection
    {
        public string slot_id;
        public int slot_index;
        public long cycle_tick;                    // la minute de JEU à laquelle le cycle s'exécute
        public string slot_status;                 // PENDING | EXECUTED_ON_PLAN | DEVIATED | ADAPTED | ABORTED | SKIPPED
    }

    [Serializable] public class ExecutionPlanTimelineEnvelope { public ExecutionPlanTimelinePayload payload; }
    [Serializable] public class ExecutionPlanTimelinePayload { public ExecutionPlanTimelineProjection data; }

    /// <summary>`POST /v1/meta/horizon/execution-plans` — trois champs, tout autre est refusé par le back.</summary>
    [Serializable]
    public class ExecutionPlanCreateRequest
    {
        public string standing_order_id;
        public int execution_window;
        public string deviation_rule;
    }

    [Serializable] public class ExecutionPlanEnvelope { public ExecutionPlanPayload payload; }
    [Serializable] public class ExecutionPlanPayload { public ExecutionPlanProjection data; }

    /// <summary>`POST /v1/meta/horizon/advance-tier`. Le palier visé est dérivé par le serveur : le client ne le propose jamais.</summary>
    [Serializable] public class AdvanceTierRequest { public string lieutenant_id; }
    [Serializable] public class AdvanceTierResult { public int tier; }
    [Serializable] public class AdvanceTierEnvelope { public AdvanceTierPayload payload; }
    [Serializable] public class AdvanceTierPayload { public AdvanceTierResult data; }
}
