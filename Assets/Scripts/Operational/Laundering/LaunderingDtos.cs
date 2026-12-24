using System;
using UnityEngine;

namespace MafiaCleanCity.Operational
{
    // ---------------------------------------------------------------------
    // Wire DTOs for the Phase-2 operational Laundering Pipeline surface
    // (screen_6 / screen_6a — the Stage-1 front-shop node). Field names are
    // snake_case to match JsonUtility. Every shape was captured verbatim from
    // the live dev stack (Tools/OPERATIONAL_CONTRACTS.md §7 laundering node +
    // §8 inject action) — no guessing (the T14 lesson).
    //
    // R2.2 (information asymmetry): the laundering projection returns ONLY a
    // qualitative cleanliness band STRING, a BOOLEAN deviation flag, and a uuid
    // identity STRING — NEVER a raw gauge scalar (no dwell ticks / cleanliness float). The held amount
    // is exact (prix exacts) : `occupancy_cents`, BigInt cents as a STRING.
    // ---------------------------------------------------------------------

    // GET /v1/operational/laundering/:nodeId
    //   { node, cleanliness_band, deviation_active }
    [Serializable]
    public class LaunderingNodeDto
    {
        /// <summary>PRIX EXACTS (back p8) — les centimes tenus là, en chaîne ; absent ⇒ aucun montant.</summary>
        public string occupancy_cents;
        public string node;              // uuid identity (the Stage-1 laundering node)
        public string cleanliness_band;  // DIRTY | PARTIAL | MOSTLY_CLEAN | CLEAN (System 8's CleanlinessBucket)
        public bool deviation_active;    // the host front-shop's AUDIT_PIN_ACTIVE (deviation/audit badge)
    }

    [Serializable] public class LaunderingNodeEnvelope { public LaunderingNodePayload payload; }
    [Serializable] public class LaunderingNodePayload { public LaunderingNodeDto data; }

    // GET /v1/operational/laundering/:nodeId/pipeline  (Phase-2b MULTI-NODE overview, screen_6)
    //   { stages: [ { node, building_id, stage_index, cleanliness_band, clean_enough_to_release, terminal, has_cash, occupancy_cents }, … ],
    //     next_stage_candidates: [ building_id, … ], next_stage_blocked: [ { building_id, blocked_reason, blocked_reason_i18n }, … ] }
    // (lot « filière-étage », C1 — HUIT clés par étape, DEUX clés de pipeline ; recopiées de `laundering.projection.service.ts`, V15.)
    // The ordered chain head→tail (Stage1→2→3→4). Each stage carries a stage_index-derived cleanliness
    // BAND that RISES per stage (PARTIAL→MOSTLY_CLEAN→…→CLEAN), a terminal flag, and a has_cash presence
    // flag — qualitative bands + booleans + uuid identity + the stage's ordinal, plus the exact held amount (R2.2; no float/length-int leaks).
    [Serializable]
    public class LaunderingStageDto
    {
        /// <summary>PRIX EXACTS (back p8) — les centimes tenus là, en chaîne ; absent ⇒ aucun montant.</summary>
        public string occupancy_cents;
        public string node;             // uuid identity (this stage's laundering node)
        public string building_id;      // le bâtiment qui porte cette étape (`laundering_node.building_id`, jamais vide côté back)
        public int stage_index;         // le rang de l'étape (1 = Stage-1) — un ordinal, jamais un scalaire de simulation (R2.2)
        public string cleanliness_band; // DIRTY | PARTIAL | MOSTLY_CLEAN | CLEAN (stage_index-derived; rises per stage)
        /// <summary>Le rang de cette étape suffit-il à libérer l'argent (condition d'ÉTAGE de la garde de sortie, lue au même symbole que la garde) ? Un booléen ;
        /// la sortie exige aussi `terminal`, donc l'écran compose `terminal && clean_enough_to_release` et ne promet jamais une minute. ABSENT du corps d'un back
        /// antérieur à B1 : `false` (JsonUtility ne dit pas l'absence).</summary>
        public bool clean_enough_to_release;
        public bool terminal;           // true for the chain's terminal/release stage (no outgoing edge → credits the wallet)
        public bool has_cash;           // presence flag — whether cash is buffered at this stage (never the raw cents)
    }

    /// <summary>Un bâtiment que `POST …/laundering/stage` REFUSERAIT comme hôte, et pourquoi — sur un corps de SUCCÈS (`/pipeline`), rien à voir avec le `details`
    /// d'un refus (que ce lot ne lit pas : TD-1299). Contrat FIXÉ à 3 clés (`name-pending-interfaces.ts`).</summary>
    [Serializable]
    public class NextStageBlockedDto
    {
        public string building_id;
        public string blocked_reason;       // NOT_OWNED_OR_NOT_OPERATIONAL | ALREADY_HOSTS_NODE
        public string blocked_reason_i18n;  // la clé `filiere.refus.*` de la phrase
    }

    [Serializable]
    public class LaunderingPipelineDto
    {
        public LaunderingStageDto[] stages; // ordered head→tail (by stage_index)
        /// <summary>Les bâtiments du joueur que `POST …/laundering/stage` ACCEPTERAIT comme hôte de l'étape suivante (`[]` est une valeur, jamais une clé absente).</summary>
        public string[] next_stage_candidates;
        public NextStageBlockedDto[] next_stage_blocked;
    }

    /// <summary>La liste des nœuds du joueur.
    ///
    /// ★★ CE BLOC PORTAIT, JUSQU'AU 2026-09-04, UN AVERTISSEMENT QUI DISAIT EXACTEMENT LE
    ///    CONTRAIRE DU CODE SOUS LUI : « je n'ai vu que le tableau vide, donc je ne connais pas la
    ///    forme d'un nœud dans CETTE réponse » — et le champ était déclaré `string[]`.
    ///    *Écrire qu'on ne sait pas ne dispense pas de choisir : le code, lui, choisit toujours.*
    ///    Déclarer `string[]` EST une affirmation sur la forme, si prudente que soit la prose
    ///    au-dessus. La prudence était dans le commentaire, l'affirmation dans le type, et c'est
    ///    le type que le serveur a lu — d'où `422 nodeId must be a UUID (got "pipeline")`.
    ///    ⇒ Quand on ne sait pas, on ne déclare pas : on mesure sur un monde SERVI, ou on
    ///      s'arrête là. Un type est une décision, jamais un espace réservé.</summary>
    /// <summary>⛔⛔ `nodes` EST UN TABLEAU D'OBJETS, PAS DE CHAÎNES — mesuré le 2026-09-04 sur
    /// `operational_demo` :
    ///     {"nodes":[{"node":"a1415fe2-…","stage_index":1,"cleanliness_band":"PARTIAL",
    ///                "terminal":false,"has_cash":false}, …]}
    ///
    /// ★ CE CHAMP ÉTAIT DÉCLARÉ `string[]`, ET JE SAIS POURQUOI. J'avais « mesuré » cette route
    ///   le 2026-09-03 — sur un compte FRAIS, qui rend `{"nodes":[]}`. J'en ai conclu la forme des
    ///   éléments. *Un tableau vide ne dit RIEN de la forme de ses éléments* : il confirme que la
    ///   route existe et que la clé s'appelle `nodes`, rien de plus. J'ai pris une absence pour
    ///   une observation, et l'écran envoyait ensuite `nodeId = "pipeline"` au serveur, qui
    ///   répondait `422 nodeId must be a UUID`.
    /// ⇒ Corollaire à retenir : **mesurer une route sur un monde vide ne renseigne que son
    ///   enveloppe**. Toute forme d'élément exige un monde SERVI.</summary>
    [Serializable]
    public class LaunderingNodeRefDto
    {
        /// <summary>PRIX EXACTS (back p8) — les centimes tenus là, en chaîne ; absent ⇒ aucun montant.</summary>
        public string occupancy_cents;
        public string node;               // l'UUID — c'est LUI que `GetLaunderingPipeline` attend
        public int stage_index;
        public string cleanliness_band;   // DIRTY | PARTIAL | MOSTLY_CLEAN | CLEAN
        public bool terminal;
        public bool has_cash;
    }

    [Serializable]
    public class LaunderingNodesDto
    {
        public LaunderingNodeRefDto[] nodes;
    }

    [Serializable] public class LaunderingNodesPayload { public LaunderingNodesDto data; }
    [Serializable] public class LaunderingNodesEnvelope { public LaunderingNodesPayload payload; }

    [Serializable] public class LaunderingPipelineEnvelope { public LaunderingPipelinePayload payload; }
    [Serializable] public class LaunderingPipelinePayload { public LaunderingPipelineDto data; }

    // ----- AddStage action (lot « filière-étage », C2) : accroche une étape au bout de la chaîne. -----

    // POST /v1/operational/laundering/stage  { from_node_id, building_id }
    // Le back REJETTE tout autre champ (`rejectUnknownFields`, allowlist de 2) : ce DTO n'en porte pas d'autre.
    [Serializable]
    public class AddStageRequestDto
    {
        public string from_node_id;
        public string building_id;
    }

    // addStage → 201 { from_node_id, node_id, building_id, stage_index } (`laundering.controller.ts`, ids + l'ordinal du nouveau rang)
    [Serializable]
    public class AddStageResultDto
    {
        public string from_node_id;
        public string node_id;
        public string building_id;
        public int stage_index;
    }
    [Serializable] public class AddStageResultPayload { public AddStageResultDto data; }
    [Serializable] public class AddStageResultEnvelope { public AddStageResultPayload payload; }

    // ----- Collect action: ferries a dealer float into the cash-safehouse so the
    //       front-shop has dirty cash to launder. Used by the screen's E2E to put a
    //       genuine balance into the safehouse before an Inject (the terminal seed
    //       state leaves the safehouse empty). -----

    // POST /v1/operational/dealer/:id/collect  { safehouse_id }
    [Serializable]
    public class CollectRequestDto
    {
        public string safehouse_id;
    }

    // collect → { dealer_id, safehouse_id } (ids only — never the raw cents moved; R2.2)
    [Serializable]
    public class CollectResultDto
    {
        public string dealer_id;
        public string safehouse_id;
    }
    [Serializable] public class CollectEnvelope { public CollectResultPayload payload; }
    [Serializable] public class CollectResultPayload { public CollectResultDto data; }

    // NOTE: the InjectRequestDto + InjectResultDto / InjectEnvelope are already declared
    // alongside the Building Card DTOs (BuildingCardDtos.cs) — the front-shop Inject action
    // is shared across the Building Card and the Laundering Pipeline screens. This file does
    // NOT re-declare them (one canonical shape per the contract).
}
