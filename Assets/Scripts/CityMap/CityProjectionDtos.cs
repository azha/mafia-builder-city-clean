using System;
using System.Collections.Generic;
using UnityEngine;

namespace MafiaCleanCity.CityMap
{
    // ---------------------------------------------------------------------
    // Wire DTOs for the JWT-gated per-district system projections that feed the
    // district detail panel. Field names are snake_case to match JsonUtility.
    // Each shape was captured verbatim from the live API (no guessing).
    //
    // Endpoints (all require a Bearer token):
    //   flow         GET /v1/city/district/:id/flow         { district_id, backpressure }
    //   throughput   GET /v1/city/district/:id/throughput   { district, exposure_band, network_cleanliness, nodes[] }
    //   stash        GET /v1/city/district/:id/stash        { district, district_blocking_band, any_high_blocking_alert, safehouses[] }
    //   buffer       GET /v1/city/district/:id/buffer       { district, district_load_band, district_tail_band, any_overflow, ... }
    //   unconformity GET /v1/city/district/:id/unconformity { district, audit_pin_presence, buildings[] }
    //   leks         GET /v1/city/district/:id/leks         { district, leks[] }
    //   cohesion     GET /v1/city/district/:id/cohesion     { district, cohesion_state, permanent_marginal }  (404 until nightly tick)
    //   belief       GET /v1/city/precinct/:id/belief       { precinct, belief }   (precinct = ⌊(d-1)/3⌋+1, max 6)
    //   whisper      GET /v1/city/citizens/whisper          { whisper_index, whisper_state_distribution }
    // ---------------------------------------------------------------------

    [Serializable] public class FlowDto { public int district_id; public string backpressure; }
    [Serializable] public class FlowEnvelope { public FlowPayload payload; }
    [Serializable] public class FlowPayload { public FlowDto data; }

    [Serializable] public class ThroughputDto { public string district; public string exposure_band; public string network_cleanliness; }
    [Serializable] public class ThroughputEnvelope { public ThroughputPayload payload; }
    [Serializable] public class ThroughputPayload { public ThroughputDto data; }

    /// <summary>Une planque telle que projetée par `GET /v1/city/district/:id/stash`.
    /// `safehouse_id` est la poignée exigée par les gestes de collecte/blanchiment ; `building_id`
    /// permet de la raccorder à la ville. Les autres champs restent qualitatifs, à l'exception du
    /// nombre structurel de cases du modèle Erlang.</summary>
    [Serializable]
    public class SafehouseDto
    {
        public string safehouse_id;
        public string building_id;
        public int slot_count;
        public string load_bucket;
        /// <summary>L'argent tenu par CETTE planque, en centimes (chaîne BigInt ; prix exacts, 22/12). Vide sur un back antérieur.</summary>
        public string stash_held_cents;
        public string blocking_band;
        public bool high_blocking_alert;
    }

    [Serializable]
    public class StashDto
    {
        public string district;
        public string district_blocking_band;
        public bool any_high_blocking_alert;
        public SafehouseDto[] safehouses;
    }
    [Serializable] public class StashEnvelope { public StashPayload payload; }
    [Serializable] public class StashPayload { public StashDto data; }

    [Serializable] public class BufferDto { public string district; public string district_load_band; public string district_tail_band; public bool any_overflow; }
    [Serializable] public class BufferEnvelope { public BufferPayload payload; }
    [Serializable] public class BufferPayload { public BufferDto data; }

    [Serializable] public class UnconformityDto { public string district; public string audit_pin_presence; }
    [Serializable] public class UnconformityEnvelope { public UnconformityPayload payload; }
    [Serializable] public class UnconformityPayload { public UnconformityDto data; }

    [Serializable] public class LekEntryDto { public int tile; public string control_state; }
    [Serializable] public class LeksDto { public string district; public List<LekEntryDto> leks; }
    [Serializable] public class LeksEnvelope { public LeksPayload payload; }
    [Serializable] public class LeksPayload { public LeksDto data; }

    [Serializable] public class CohesionDto { public string district; public string cohesion_state; public bool permanent_marginal; }
    [Serializable] public class CohesionEnvelope { public CohesionPayload payload; }
    [Serializable] public class CohesionPayload { public CohesionDto data; }

    [Serializable] public class BeliefDto { public string precinct; public string belief; }
    [Serializable] public class BeliefEnvelope { public BeliefPayload payload; }
    [Serializable] public class BeliefPayload { public BeliefDto data; }

    [Serializable] public class WhisperDto { public string whisper_index; }
    [Serializable] public class WhisperEnvelope { public WhisperPayload payload; }
    [Serializable] public class WhisperPayload { public WhisperDto data; }

    // inspection  GET /v1/city/district/:id/inspection { district, queue_load, dispatcher_regime, ... }  (back servi au 2026-11-11 : 404 until 12h tick ; back TD-879 de BACK-2 : 200 queue_load EMPTY)
    [Serializable] public class InspectionDto { public string district; public string queue_load; public string dispatcher_regime; }
    [Serializable] public class InspectionEnvelope { public InspectionPayload payload; }
    [Serializable] public class InspectionPayload { public InspectionDto data; }

    // interior  GET /v1/city/district/:id/interior — W3.U2 C7 (design D1/D2, U-7): the district-
    // interior diorama's own payload. { district, district_id, profile, name_canonical, bank_side,
    // grid, blocks[], day_phase, buildings[] }. R2.2: every building-level field is a closed band
    // string or a boolean EXCEPT block_id/building (geography/identity, D1 §1.4 — hors P5). Binding 5
    // here carries ONLY lapse_phase_bucket + maintenance_in_progress (district-interior.controller.ts's
    // DistrictInteriorBuildingResponse) — the THIRD maintenance key, days_until_maintenance_due, lives
    // on the SEPARATE building-card route/DTO only (D7, U-8 — BuildingCardDtos.cs, not this file).
    //
    // ⛔ MESURÉ EN DIRECT LE 2026-09-02 : le corps rend désormais 11 clés de premier niveau, pas 10 —
    // `name` (le nom de fiction du district, ex. "La Lisière" pour d16) s'ajoute à `name_canonical`
    // (l'identifiant/slug, ex. "Verge-A") — et 13 clés par bâtiment, pas 12 — `name_i18n` s'ajoute
    // (clé i18n + params, hors P5 au même titre que block_id/building : c'est de l'identité, pas
    // une bande). Les deux étaient absents plus haut, donc jetés en silence par JsonUtility — jamais
    // une erreur. Le corpus porte aussi `lieutenants` (liste des lieutenants du district, forme
    // mesurée : voir DistrictLieutenantDto) — le DTO est porté ici, mais NON consommé à
    // l'affichage (aucun emplacement d'écran existant sans décision de mise en page — voir
    // Tools/district-interior-name-i18n-implementation-notes.md § Deviations).
    [Serializable]
    public class DistrictInteriorBlockDto
    {
        public int block_id;
        public int x;
        public int y;
        /// <summary>Le NOM de la parcelle (`game.fiction.block.name`, « Sille 12 ») — ADDITIF, servi par `lot/nom-parcelle-2026-12-23`
        /// (b5731504, non fusionné au 23/12). Absent ou `null` ⇒ la puce dit le numéro d'îlot (`block_id`).</summary>
        public BlockNameI18nDto name_i18n;
    }

    /// <summary>`rue` et `lot` en CHAÎNES (le back sert les params ainsi ; un `int` serait rejeté en silence par JsonUtility).</summary>
    [Serializable]
    public class BlockNameParamsDto
    {
        public string rue;
        public string lot;
    }

    [Serializable]
    public class BlockNameI18nDto
    {
        public string key;
        public BlockNameParamsDto @params;
    }

    [Serializable]
    public class DistrictInteriorGridDto
    {
        public int width;
        public int height;
    }

    /// <summary>Les paramètres de `name_i18n`, DÉCLARÉS un par un (JsonUtility ne lit pas un objet à
    /// clés arbitraires) — MÊME FORME que `BuildingCardDtos.BuildingNameI18nDto/ParamsDto`
    /// (`Assets/Scripts/Operational/BuildingCard/BuildingCardDtos.cs:29-42`), NON réutilisée
    /// littéralement : `CityMap.asmdef` ne référence pas `Operational`, et l'ajouter sort du
    /// périmètre de ce chunk (Tools/district-interior-name-i18n-implementation-notes.md
    /// § Deviations). Champs MESURÉS en direct sur
    /// `…/interior` (pas ceux, différents, de `…/building/:id` — un précédent lu pour une route reste
    /// déduit sur une autre), sur les 13 bâtiments du compte de démo, avec les DEUX motifs
    /// réellement servis par le bundle (`GET /v1/i18n/bundle?locale=fr`) :
    ///   game.fiction.building.name       → {enseigne} — {district}, îlot {block}
    ///   game.fiction.building.name.rang  → {enseigne} — {district}, îlot {block}, n° {rang}
    /// `enseigne`/`district`/`block` : 13/13 bâtiments. `rang` : présent seulement sur certains
    /// (1/13 sur le compte mesuré, un compte plus riche en porte plus) — TOUS EN CHAÎNES dans le
    /// corps réel (`"block":"1501"`, `"rang":"2"`), jamais des entiers : les déclarer `int` les
    /// ferait REJETER par JsonUtility (le champ resterait toujours à sa valeur par défaut).
    /// ⚠️ Un défaut sans `rang` déclaré ici afficherait « … n° {rang} » accolades comprises — le
    /// comportement correct et documenté d'I18nCatalog.Traduire (un paramètre absent ressort tel
    /// quel), mais visible et évitable une fois le champ mesuré.</summary>
    [Serializable]
    public class DistrictBuildingNameParamsDto
    {
        public string enseigne;
        public string district;
        public string block;
        public string rang;
    }

    [Serializable]
    public class DistrictBuildingNameI18nDto
    {
        public string key;
        public DistrictBuildingNameParamsDto @params;
    }

    [Serializable]
    public class DistrictInteriorBuildingDto
    {
        public string building;              // uuid identity
        public int block_id;                 // jointure vers blocks[] — géographie
        public string operational_type;      // 12 membres back, "" si non converti
        public string conversion_band;       // NOT_CONVERTED | IN_SETUP | OPERATIONAL
        public string shell_state;           // STANDING | GONE
        public string condition_band;        // SOUND | DAMAGED | REPAIRING | FAILED
        public string revenue_band;          // IDLE | EARNING
        public string revenue_chain;         // WIRED | UNWIRED
        public string activity_band;         // IDLE | ACTIVE
        // ⛔ FORME G, deux instances de plus. Ces deux bandes sont SERVIES et n'étaient déclarées
        // nulle part ⇒ `JsonUtility` les jetait en silence.
        // ⚠️ PROVENANCE DIFFÉRENTE DE `name_i18n`, et je la déclare : celles-ci viennent d'une
        //    mesure de la session voisine (2026-09-07, compte de démo, les 3 valeurs de
        //    `relance_band` et 2 des 3 de `harvest_band` observées), PAS d'un corps que je tiens.
        //    Je n'ai pas de corps figé qui les porte — les miens datent du 2026-08-25 et du
        //    2026-09-04. Déclarer un champ non servi ne coûte rien (il reste `""`) ; ne pas
        //    déclarer un champ servi coûte la donnée. L'asymétrie tranche, la mesure reste datée.
        public string relance_band;          // RUNNING | RELAUNCHABLE | NOT_APPLICABLE
        public string harvest_band;          // NOTHING | AVAILABLE | FULL
        public string lapse_phase_bucket;    // WITHIN_WINDOW | SOFT | HARD | CRITICAL — binding 5
        public bool maintenance_in_progress; // binding 5
        // D10/§C2-bis (B-7, W3.U2 C10 amendé) — poignées de ressources possédées (JAMAIS un scalaire
        // brut, R2.2), [] si aucun lieutenant affecté, jamais null côté back. REUSE du patron
        // `string[]` déjà établi par BuildingCardDtos.available_vehicles (même fichier de famille,
        // JsonUtility gère un tableau de primitives EN CHAMP d'une classe — seul un tableau EN RACINE
        // exigerait un wrapper).
        public string[] lieutenant_ids;      // trié par lieutenant_id côté back — ordre stable
        // 2026-09-02 — le nom propre du bâtiment (clé i18n + params), hors P5 (identité, comme
        // block_id/building juste au-dessus) : voir DistrictBuildingNameI18nDto.
        public DistrictBuildingNameI18nDto name_i18n;
    }

    // Action de fiche : formes minimales de l'injection, gardées dans CityMap afin que la couche
    // basse n'ait pas à référencer l'assembly Operational (qui dépend déjà de CityMap).
    [Serializable]
    public class DistrictLaunderRequestDto
    {
        public string front_shop_id;
        public string safehouse_id;   // SANS montant (TD-765) : le back décide ce qui part de la planque
    }

    [Serializable] public class DistrictLaunderResultDto { public string node_id; public string injected_cents; }
    [Serializable] public class DistrictLaunderResultPayload { public DistrictLaunderResultDto data; }
    [Serializable] public class DistrictLaunderEnvelope { public DistrictLaunderResultPayload payload; }

    public class DistrictLaunderOutcome
    {
        public bool Ok;
        public long HttpStatus;
        public string NodeId;
        public string Message;
        /// <summary>Ce qui est PARTI de la planque, en centimes, lu du 2xx ; null si le back ne le sert pas. Pas un débit du compte.</summary>
        public string InjectedCents;
    }

    // GET …/laundering/inject/quote : ce que le geste ferait partir de la planque (ne réserve rien).
    [Serializable] public class DevisBlanchimentDto { public string injected_cents; }
    [Serializable] public class DevisBlanchimentPayload { public DevisBlanchimentDto data; }
    [Serializable] public class DevisBlanchimentEnvelope { public DevisBlanchimentPayload payload; }

    // Action de fiche COLLECTER : projection volontairement minimale. Le serveur sert d'autres
    // bandes au panneau ㉟, mais la fiche n'a besoin que des deux identités qui réalisent la
    // jointure bâtiment → dealer et de la bande de caisse utile au diagnostic.
    [Serializable]
    public class DistrictDealerDto
    {
        public string dealer;
        public string dealer_spot_id;
        public string cash_band;
        /// <summary>TD-757 : le nom SERVI est un objet `{key, params:{prenom}}` (corps réel du 22/09), jamais une chaîne.</summary>
        public DistrictCollectNomI18nDto name_i18n;
        public string Prenom => name_i18n != null && name_i18n.@params != null && !string.IsNullOrWhiteSpace(name_i18n.@params.prenom)
            ? name_i18n.@params.prenom : null;
    }

    [Serializable] public class DistrictDealerListData { public DistrictDealerDto[] dealers; }
    [Serializable] public class DistrictDealerListPayload { public DistrictDealerListData data; }
    [Serializable] public class DistrictDealerListEnvelope { public DistrictDealerListPayload payload; }

    [Serializable] public class DistrictCollectRequestDto { public string safehouse_id; }
    /// <summary>COLLECTE — les clés de la RÉPONSE de la collecte (BACK-1, 07/10, `selling.controller.ts:125-131`, PAS déployé) : `dealer_id`,
    /// `safehouse_id`, `collected_band` / `remaining_band` (`DealerCashBand`, fractions du plafond du dealer), `collected_cents` / `remaining_cents` (P6, centimes en chaînes),
    /// `dealer_name_i18n` (`{key, params:{prenom}}`). Déclarées AVANT d'être servies (forme G) : un back antérieur ne sert que
    /// `safehouse_id`, les bandes restent null et l'écran garde sa phrase d'avant.</summary>
    [Serializable] public class DistrictCollectNomParamsDto { public string prenom; }
    [Serializable] public class DistrictCollectNomI18nDto { public string key; public DistrictCollectNomParamsDto @params; }
    [Serializable] public class DistrictCollectResultDto
    {
        public string dealer_id;
        public string safehouse_id;
        public string collected_band;
        public string remaining_band;
        public string collected_cents;
        public string remaining_cents;
        public DistrictCollectNomI18nDto dealer_name_i18n;
    }
    [Serializable] public class DistrictCollectResultPayload { public DistrictCollectResultDto data; }
    [Serializable] public class DistrictCollectEnvelope { public DistrictCollectResultPayload payload; }

    public class DistrictCollectOutcome
    {
        public bool Ok;
        public long HttpStatus;
        public string SafehouseId;
        public string Message;
        /// <summary>COLLECTE — les bandes servies de la réponse (null : back antérieur au lot) et le prénom du dealer (null : non servi).</summary>
        public string CollectedBand;
        public string RemainingBand;
        /// <summary>Les montants servis (centimes, chaînes) ; null : back antérieur à P6.</summary>
        public string CollectedCents;
        public string RemainingCents;
        public string Prenom;
        /// <summary>`payload.error.code` du refus (null sur un succès, ou sans code servi) — trois codes partagent le 409.</summary>
        public string Code;
    }

    /// <summary>Un lieutenant du district, tel que servi par `…/interior`. Mesuré en direct le
    /// 2026-09-02 (compte de démo, district 16) : deux clés, DEUX CHAÎNES — `lieutenant_id` (uuid,
    /// jointure vers `DistrictInteriorBuildingDto.lieutenant_ids`) et `name` (ex. "Lt. Wend").
    /// ⛔ `name` est un LITTÉRAL FRANÇAIS servi par le back, PAS une clé i18n — même régime que
    /// `DistrictInteriorDto.name`, à l'opposé de `buildings[].name_i18n`. Ne PAS le passer par
    /// I18nCatalog.Traduire.</summary>
    [Serializable]
    public class DistrictLieutenantDto
    {
        public string lieutenant_id;
        public string name;
    }

    [Serializable]
    public class DistrictInteriorDto
    {
        public string district;       // "district-N" — REUSE heat.projection.service.ts's convention
        public int district_id;
        public string profile;        // 6 membres — la clé de jointure des sous-teintes (DA)
        public string name;           // 2026-09-02 — nom de fiction du district (ex. "La Lisière").
        public string name_canonical; // identifiant/slug ("Verge-A") — PAS un nom d'affichage.
        public string bank_side;
        public DistrictInteriorGridDto grid;
        public DistrictInteriorBlockDto[] blocks;
        public string day_phase;      // DAWN | DAY | DUSK | NIGHT — D8, engagement 1
        public DistrictInteriorBuildingDto[] buildings;
        // 2026-09-02 — les lieutenants du district (voir DistrictLieutenantDto). NON encore
        // consommés à l'affichage : `buildings[].lieutenant_ids` s'y joint (Q5 du rapport
        // juge-données), mais aucun emplacement d'écran existant ne peut porter un nom sans une
        // décision de mise en page (fiche déjà pleine à la mesure canon, marqueurs sans emplacement
        // de texte) — hors budget de ce lot, voir
        // Tools/district-interior-name-i18n-implementation-notes.md § Deviations.
        public DistrictLieutenantDto[] lieutenants;
        /// <summary>Lot 2 « acheter le local de son choix » (B2) — les types qui peuvent s'ouvrir dans ce district (la MÊME liste que `purchase_options`,
        /// une seule source côté back), et ce que l'achat de chacun coûte en BANDE. Forme G : lire `TypesOuvrablesServis` / `PurchaseOptionsServies`
        /// avant de conclure « rien » d'un tableau null ou vide.</summary>
        public string[] openable_types;
        public PurchaseOptionDto[] purchase_options;
        /// <summary>`openable_types` est-il dans le corps SERVI ? Posé par `CityProjectionsClient.LireInterieur` (corps brut). Pas un champ JsonUtility.</summary>
        public bool TypesOuvrablesServis { get; set; }
        /// <summary>`purchase_options` est-il dans le corps SERVI ? Absent ⇒ le geste d'achat n'est pas offert (le comportement d'avant) ; servi `[]` ⇒
        /// « rien ne s'ouvre dans ce quartier ».</summary>
        public bool PurchaseOptionsServies { get; set; }
    }

    /// <summary>Une entrée de `purchase_options` — champs DÉCLARÉS un par un (JsonUtility ne lit pas un objet à clés arbitraires). Que des chaînes :
    /// `acquisition_price_band` est `MINOR` | `MODERATE` | `MAJOR` ; `acquisition_price_cents` est le prix EXACT en centimes (BigInt, ruling 22/12),
    /// celui que l'achat débite. Vide sur un back antérieur ⇒ la bande seule.</summary>
    [Serializable]
    public class PurchaseOptionDto
    {
        public string building_type;
        public string acquisition_price_band;
        public string acquisition_price_cents;
    }

    [Serializable] public class DistrictInteriorPayload { public DistrictInteriorDto data; }
    [Serializable] public class DistrictInteriorEnvelope { public DistrictInteriorPayload payload; }

    // patrol  GET /v1/city/precinct/:id/patrol { precinct, patrol_heat }  (404 until ticked)
    [Serializable] public class PatrolDto { public string precinct; public string patrol_heat; }
    [Serializable] public class PatrolEnvelope { public PatrolPayload payload; }
    [Serializable] public class PatrolPayload { public PatrolDto data; }

    // ---------------------------------------------------------------------
    // Detail-panel view model. Each projection contributes one or more rows;
    // a gated projection (HTTP 404 — "sim has not ticked …") contributes a row
    // with available=false so the panel honestly shows it's not yet computed.
    // ---------------------------------------------------------------------

    public class DetailRow
    {
        public string label;
        public string value;
        /// <summary>Table 68 (2026-09-26) — la VALEUR servie derrière le mot affiché (`value`) ; null pour une rangée sans valeur servie.
        /// C'est la donnée que les gardes lisent ; l'écran ne la montre jamais.</summary>
        public string valeurServie;
        /// <summary>Table 68 — la clé de l'étiquette (`carte.panneau.*`) : l'identité STABLE de la rangée, que les gardes lisent.</summary>
        public string champ;
        public bool available;
        public bool useAccent;
        public Color accent;

        public DetailRow(string label, string value, bool available = true, bool useAccent = false, Color accent = default)
        {
            this.label = label;
            this.value = value;
            this.available = available;
            this.useAccent = useAccent;
            this.accent = accent;
        }
    }

    public class DistrictDetail
    {
        public int districtId;
        public string title;
        public readonly List<DetailRow> rows = new List<DetailRow>();
    }
}
