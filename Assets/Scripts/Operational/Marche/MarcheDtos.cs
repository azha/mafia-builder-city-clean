using System;

namespace MafiaCleanCity.Operational.Marche
{
    /// <summary>㉑ — `GET /v1/me/market/lanes` → `payload.data` = `{lanes, prices}`, RECOPIÉ (V15) de `market.controller.ts` @2ef113bb (lot back
    /// du marché). Chaque ligne a cinq clés ; `JsonUtility` jette en silence toute clé non déclarée (forme G), et une clé de plus serait un bug
    /// de protocole — le mur R2.2 du contrôleur dit qu'aucun `p_cents`, `c`, `t_refractory`, `w_cents` ne sort. La bijection corps ↔ DTO est
    /// gardée (`MarchePlayModeTests.G1`). Domaines fermés : `substance_type` ∈ brindle | crick | hush | ash ; `lane_confidence_bucket` ∈
    /// LOW | MODERATE | HIGH. Ordre servi des lignes : `district_id ASC, substance_type ASC` ; une ligne jamais « ensured » est ABSENTE
    /// (omission), jamais un bucket neutre. Les montants sont des chaînes de centimes, `null` pour une substance de luxe (lu "" par `JsonUtility`).</summary>
    [Serializable]
    public class LaneConfidenceRowDto
    {
        public int district_id;
        public string substance_type;
        public string lane_confidence_bucket;
        public string price_per_gram_min_cents;
        public string price_per_gram_max_cents;
    }

    /// <summary>`payload.data.prices[]` : le prix d'une première vente, un élément par substance ; absent d'un back antérieur.</summary>
    [Serializable]
    public class PrixDuGrammeDto
    {
        public string substance_type;
        public string price_per_gram_cents;
    }

    [Serializable] public class LanesResponseDto { public LaneConfidenceRowDto[] lanes; public PrixDuGrammeDto[] prices; }
    [Serializable] public class LanesPayload { public LanesResponseDto data; }
    [Serializable] public class LanesEnvelope { public LanesPayload payload; }
}
