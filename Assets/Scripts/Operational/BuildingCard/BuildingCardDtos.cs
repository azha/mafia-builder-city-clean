using System;
using UnityEngine;

namespace MafiaCleanCity.Operational
{
    // ---------------------------------------------------------------------
    // Wire DTOs for the Phase-2 operational Building Card surface and its
    // per-type action endpoints. Field names are snake_case to match
    // JsonUtility. Every shape was captured verbatim from the live dev stack
    // (Tools/OPERATIONAL_CONTRACTS.md §1 + §8) — no guessing (the T14 lesson).
    //
    // R2.2 (information asymmetry): every projection leaf the player sees is a
    // qualitative band STRING, a BOOLEAN, or a uuid identity STRING — NEVER a
    // raw gauge scalar (no grams / ticks / heat float / purity). Prices and amounts
    // are EXACT (user ruling 22/12, socle back §1) : BigInt cents as STRINGS.
    // ---------------------------------------------------------------------

    // GET /v1/operational/building/:id
    //   { building, setup_state, cover_band, operational, operational_type,
    //     structural_state, recently_raided, seized_amount, repair_cost, raid_risk }   (Phase-2b raid surface)
    // Captured verbatim from the live stack — see Tools/OPERATIONAL_CONTRACTS.md §1 + §13 (the DAMAGED / REPAIRING
    // shapes + the repair endpoint). Every Phase-2b leaf is a qualitative band STRING or a BOOLEAN (R2.2 — no raw
    // grams/cents/heat/ticks leaks).
    /// <summary>Les paramètres du nom sont DÉCLARÉS un par un, pas génériques : `JsonUtility`
    /// ne lit pas un objet à clés arbitraires. Les quatre ci-dessous sont ceux que le serveur
    /// envoie aujourd'hui (mesuré) ; un cinquième apparaîtrait silencieusement comme `{nom}`
    /// dans le texte rendu, ce qui est le comportement voulu : visible, jamais deviné.</summary>
    [Serializable]
    public class BuildingNameI18nDto
    {
        public string key;
        public BuildingNameParamsDto @params;
    }

    /// <summary>Les paramètres du nom, sous LES NOMS QUE LE BUNDLE RÉCLAME.
    ///
    /// ⛔ MESURÉ le 2026-09-02, à l'image puis sur cinq routes : ces champs s'appelaient
    /// `type` et `rank`, et le serveur ne les émet plus sous ces noms-là. La fiche affichait
    /// donc, littéralement, `{enseigne} — La Lisière, îlot 1501, n° {rang}` — `district` et
    /// `block` substitués, les deux autres laissés en accolades à l'écran.
    /// ★ La décision produit ratifiée le 2026-09-02 a changé les deux À LA FOIS : l'enseigne a
    ///   remplacé le type (les bâtiments portent des enseignes inventées depuis P4), et le rang
    ///   n'est plus émis QUE s'il désambiguïse. Ce n'était pas un détail de nommage.
    ///
    /// ⚠️ `rang` EST ABSENT QUAND IL VAUT 1 — et c'est le SERVEUR qui choisit alors l'autre clé
    /// (`game.fiction.building.name`, sans le segment `, n° {rang}`). Ne complétez JAMAIS un
    /// paramètre manquant côté client : un client qui envoie toujours quatre paramètres écrirait
    /// `n° 1` sur tous les bâtiments uniques, que la clé servie ne demande même pas.
    /// ⇒ On passe les paramètres TELS QU'ON LES REÇOIT. Le champ vide reste vide.</summary>
    [Serializable]
    public class BuildingNameParamsDto
    {
        public string enseigne;
        public string district;
        public string block;
        public string rang;
    }

    [Serializable]
    public class BuildingCardDto
    {
        public string building;          // uuid identity

        /// <summary>Le NOM du bâtiment, en clé i18n + paramètres — projeté depuis toujours et
        /// jamais lu par cet écran. Mesuré le 2026-09-02 :
        /// `{"key":"game.fiction.building.name.rang","params":{"enseigne":…,"district":"La Lisière",
        ///   "block":"1501","rang":…}}` — et `game.fiction.building.name` SANS `rang` au rang 1.
        /// ⚠️ Le bundle porte ces deux clés depuis le 2026-09-02 (386 clés servies). Il n'en a
        /// longtemps porté aucune, et l'écran affichait alors la clé nue : c'est CETTE clé nue,
        /// laissée visible au lieu d'être maquillée, qui a rendu le désaccord de noms lisible
        /// à l'image et permis de le trancher en cinq minutes.</summary>
        public BuildingNameI18nDto name_i18n;
        public string setup_state;       // NOT_CONVERTED | IN_SETUP | OPERATIONAL
        public string cover_band;        // NONE | WEAK | STANDARD | STRONG
        public bool operational;         // setup_state == OPERATIONAL (function-enable gate)
        public string operational_type;  // front_shop | cash_safehouse | stash | lab | dealer_spot_front | ... ("" when not converted)
        /// <summary>Lot back « achat-ouvrable » (lot/achat-ouvrable 6b6d7a5a, additif ; f2 26/09) — le type M1 ACHETÉ (toujours
        /// présent, dérivé de buildings.building_type), et les types en lesquels le bâtiment peut ENCORE s'ouvrir (le MÊME prédicat
        /// que les gardes de convert : district pour distribution_hub, gate grow_house ; `[]` une fois converti).</summary>
        public string purchased_type;
        public string[] convertible_types;
        /// <summary>Forme G : `convertible_types` est-il dans le corps SERVI ? Lu dans le corps brut (un back antérieur ne le sert
        /// pas, et JsonUtility ne dit pas l'absence). Pas un champ : JsonUtility ne le touche pas.</summary>
        public bool TypesOuvrablesServis { get; set; }
        /// <summary>Le devis d'ouverture par type : `conversion_cost_cents_by_type` (jeton M1 → centimes en chaîne). Lu du corps brut
        /// (`BuildingCardClient.LireFiche`) : une carte à clés ouvertes reste VIDE sous JsonUtility, sans erreur ⇒ une propriété, jamais un champ.
        /// Clé pas encore servie (lot J du back) ⇒ dictionnaire vide ⇒ aucun montant.</summary>
        public System.Collections.Generic.Dictionary<string, string> CoutsDOuverture { get; set; }

        /// <summary>Le devis servi pour ce type, ou null.</summary>
        public string CoutDOuverture(string type)
        {
            string centimes = null;
            if (CoutsDOuverture != null && !string.IsNullOrEmpty(type)) CoutsDOuverture.TryGetValue(type, out centimes);
            return centimes;
        }

        // ----- Phase-2b raid / repair / risk surface (present on EVERY building-card response) -----
        public string structural_state;  // OPERATIONAL | DAMAGED | REPAIRING | FAILED — the raid/repair band (DAMAGED gates Repair)
        public bool recently_raided;     // a building_raid row exists (raided ≥ once) — a flag, never a count
        public string seized_amount;     // NONE | LOW | MODERATE | HIGH — the latest raid's seizure band (never raw grams)
        public string repair_cost;       // NONE | MINOR | MODERATE | MAJOR — the repair cash cost band (NONE unless DAMAGED)
        public string raid_risk;         // LOW | ELEVATED | HIGH | IMMINENT — the telegraphed raid-risk band (heat+pin)

        // ----- Phase-2c vector #2c (Ash — T5) lab-tier surface (present on EVERY building-card response) -----
        // The specialized_lab lab-tier band: NONE (any non-specialized_lab building) | BASIC (tier 1) | REFINED (tier 2)
        // | MASTER (tier 3). The raw lab_tier int NEVER escapes (R2.2 — captured verbatim via curl, OPERATIONAL_CONTRACTS.md
        // §16). A higher band → a purer Ash batch. The upgrade-tier button gates on this (BASIC/REFINED → upgradable).
        public string lab_tier_band;     // NONE | BASIC | REFINED | MASTER (NONE for non-specialized_lab)

        /// <summary>PRIX EXACTS — les devis de la fiche, centimes en chaîne (back p4) : `repair_cost_cents` servi seulement si DAMAGED,
        /// `next_tier_upgrade_cost_cents` absent au dernier palier. Clé absente ⇒ aucun montant.</summary>
        public string repair_cost_cents;
        public string next_tier_upgrade_cost_cents;

        // ----- Phase-4 vector #4 (distribution_hub — T6) hub-dispatch surface (present on EVERY building-card response) -----
        // Captured verbatim via curl against the live stack (OPERATIONAL_CONTRACTS.md §18). Every leaf is a closed band
        // STRING or a categorical-label array — NEVER a raw scalar (no hub_tier int / shift count / cap number / vehicle
        // speed; R2.2). NONE / foot-only is the neutral convention for a NON-distribution_hub building card (the SAME
        // convention lab_tier_band uses), so a non-hub card is byte-identical to the pre-T6 shape but for the new keys.
        public string hub_tier_band;     // NONE | SMALL | MEDIUM | LARGE | MAJOR | MAX (NONE for non-distribution_hub)
        public string roster_band;       // NONE | OPEN | BUSY | FULL (NONE for non-distribution_hub; FULL ⇒ dispatch 409 OVER_CAPACITY)
        public string[] available_vehicles; // unlocked vehicle labels: ["FOOT"] (no operational hub) | ["FOOT","BIKE","CAR"] (hub owned)

        // ----- Phase-5 vector #5a (money_holding — T6) clean-cash holding surface (present on EVERY building-card response) -----
        // Captured verbatim via curl against the live stack (OPERATIONAL_CONTRACTS.md §19). Every leaf is a CLOSED band STRING
        // — NEVER a raw gauge scalar (no money_holding_tier int / yield rate / tick / forfeiture_scheduled_at_tick;
        // R2.2 ; the held and capacity amounts below are exact). NONE is the neutral convention for a NON-money_holding building card (the SAME convention hub_tier_band /
        // lab_tier_band use), so a non-money_holding card is byte-identical to the pre-T6 shape but for these new keys.
        public string money_holding_tier_band; // NONE | SMALL | MEDIUM | LARGE | MAJOR | MAX (NONE for non-money_holding) — the tier lever as a band
        public string held_band;          // NONE | LOW | MODERATE | HIGH | MASSIVE — the EFFECTIVE held clean-cash magnitude
        /// <summary>Montants à l'écran (design 2026-12-23) — le pot et le plafond EXACTS, en centimes (chaînes BigInt) ; servis sur une
        /// banque seulement ⇒ absents ailleurs. `capacity_cents` est déclaré (forme G) ; aucune ligne ne le montre dans ce lot.</summary>
        public string held_cents;
        public string capacity_cents;
        public string capacity_band;       // NONE | OPEN | BUSY | FULL — the held-vs-capacity fill (FULL ⇒ a further deposit 409s OVER_CAPACITY)
        public string yield_band;          // NONE | IDLE | EARNING — IDLE (nothing held) / EARNING (passive yield accrues); never the raw rate
        public string forfeiture_band;      // NONE | PENDING | IMMINENT — the audit-forfeiture telegraph (PENDING/IMMINENT ⇒ withdraw or diversify)

        // ----- 04f-A C2 (D1/D14) maintenance-lapse surface (present on EVERY building-card response) -----
        // W3.U2 C7 (D7, C7-F2) — the server has sent these 3 keys since 04f-A (real-estate.projection.
        // service.ts:225-242) but this DTO never declared them: JsonUtility drops an undeclared key
        // SILENTLY (no error), which is exactly how the hole survived. Captured verbatim from the
        // server's own doc comments — R2.2 still holds: days_until_maintenance_due is the ONE numeric
        // maintenance signal the server exposes (the raw output multiplier / failure probability / heat
        // additive never escape).
        public string lapse_phase_bucket;      // WITHIN_WINDOW | SOFT | HARD | CRITICAL — WITHIN_WINDOW for a not-yet-operational building
        public int days_until_maintenance_due; // SIGNED days until due (negative = overdue); 0 for a not-yet-operational building
        public bool maintenance_in_progress;   // whether a scheduled-maintenance job is CURRENTLY armed; false for a not-yet-operational building
        /// <summary>Devis d'entretien en centimes (chaîne), vrai au jour de jeu de la lecture : se montre COLLÉ à l'échéance
        /// (`days_until_maintenance_due`). Absent quand le geste serait refusé ⇒ aucun montant.</summary>
        public string maintenance_cost_cents;

        // ----- montée d'équipement (palier-equipement C1, back @a8711a2c) — absentes d'une pile antérieure
        public string equipment_upgrade_state;          // AVAILABLE | IN_PROGRESS | AT_MAX | NOT_APPLICABLE
        public string equipment_upgrade_offline_days;   // jours d'arrêt, en chiffres ; "" hors AVAILABLE
        public string secondary_precursors_need;        // NOW | AFTER_UPGRADE | NONE

        // ----- RÉCOLTE-FICHE — serre seulement (les deux clés, toujours ensemble) -----
        public string grow_session;                    // la pousse non terminée, ou null
        public HarvestStockEntryDto[] harvest_stock;   // les précurseurs cultivables tenus ici, `[]` si aucun
        /// <summary>Forme G : `grow_session` est-il dans le corps SERVI ? JsonUtility confond absent et nul (`BuildingCardClient.LireFiche`).</summary>
        public bool PousseServie { get; set; }
    }

    [Serializable]
    public class HarvestStockEntryDto
    {
        public string precursor_type;   // en MAJUSCULES (`LULL_RESIN`)
        public string stock_band;       // bande de la somme, jamais la quantité
        /// <summary>`[]` tant que la serre n'est pas en service, ou si aucun bâtiment en service ne s'en sert.</summary>
        public HarvestDestinationDto[] destinations;
    }

    [Serializable]
    public class HarvestDestinationDto
    {
        public string building;              // uuid — le `to_building_id` de l'envoi
        public BuildingNameI18nDto name_i18n;
    }

    // POST /v1/operational/grow-house/:id/send-harvest { to_building_id } → { precursor_type, to_building_id, stock_band } (200).
    // `stock_band` est la bande de la DESTINATION après l'envoi.
    [Serializable] public class SendHarvestRequestDto { public string to_building_id; }
    [Serializable] public class SendHarvestResultDto { public string precursor_type; public string to_building_id; public string stock_band; }
    [Serializable] public class SendHarvestEnvelope { public SendHarvestResultPayload payload; }
    [Serializable] public class SendHarvestResultPayload { public SendHarvestResultDto data; }

    // GET /v1/operational/storage/:id  (COOK buildings only — a lab → BRINDLE, a refinery → CRICK; a non-cook
    //   building → 404). Phase-2b vector #2 (Crick) cold-chain surface:
    //   { building, substance_type, product_band, temperature_status, degrading }
    // Captured verbatim from the live stack — see Tools/OPERATIONAL_CONTRACTS.md §14 (the refinery OPTIMAL_COLD
    // shape + the lab Brindle temperature_status:null shape). Every leaf is a qualitative band STRING, a BOOLEAN,
    // or a uuid — temperature_status is NEVER a raw °C, product_band NEVER raw grams (R2.2).
    [Serializable]
    public class StorageDto
    {
        public string building;            // uuid identity
        public string substance_type;      // BRINDLE (lab) | CRICK (refinery) — the substance the cook building holds
        public string product_band;        // NONE | LOW | MEDIUM | HIGH — the stored-grams band (never raw grams)
        public string temperature_status;  // OPTIMAL_COLD | MODERATE | HOT | null (null when no cold chain — Brindle)
        public bool degrading;             // true when the held product is actively degrading on a warm chain (a flag)

        // ----- Phase-2c vector #2c (Ash — T9) batch purity surface (on the storage projection of a cook building) -----
        // The qualitative PURITY band of an Ash batch: CUT | STANDARD | PURE | CRYSTALLINE | null. The FORMAL projection of
        // the batch's deterministic purity_score (stamped at cook completion). The raw purity_score NEVER escapes (R2.2 —
        // captured verbatim via curl, OPERATIONAL_CONTRACTS.md §16). null for a NON-Ash substance (Brindle/Crick/Hush carry
        // no purity grade) AND for an Ash specialized_lab with no completed cook yet. A purer batch sells at a higher margin.
        public string purity_band;         // CUT | STANDARD | PURE | CRYSTALLINE | null (null for non-Ash / no batch yet)
    }

    [Serializable] public class StorageEnvelope { public StoragePayload payload; }
    [Serializable] public class StoragePayload { public StorageDto data; }

    // GET /v1/operational/lab/:id  (② lot 1, 2026-09-23 — route jamais lue jusqu'ici, écart ② `c4520078` cadre 39 B2 « le feu »).
    //   { building, substance_type, cook_stage_band } — LabCookProjection, back production/production.projection.service.ts:59-66,
    //   route production.controller.ts:113. COOK buildings only : un bâtiment qui n'est pas le bâtiment de cuisson OPÉRATIONNEL du
    //   joueur → 404 RESOURCE_NOT_FOUND. Déclaré (forme G), pas encore mesuré sur la pile : le créneau le mesurera.
    [Serializable]
    public class LabCookDto
    {
        public string building;            // uuid identity
        public string substance_type;      // BRINDLE (lab) | CRICK (refinery) | HUSH (press_house) | ASH (specialized_lab) — résolu au registre
        public string cook_stage_band;     // IDLE | EARLY | MID | LATE | DONE (production.projection.service.ts:53) — jamais l'horloge brute
        /// <summary>TD-1615 — les passes de la dernière cuisson, en CHAÎNE : "" ou absent = aucune cuisson connue, "0" = zéro passe. Un `int`
        /// confondrait les deux (JsonUtility rend 0 pour une clé absente).</summary>
        public string refining_passes;
    }

    [Serializable] public class LabCookEnvelope { public LabCookPayload payload; }
    [Serializable] public class LabCookPayload { public LabCookDto data; }

    // The wallet read REUSES the EXISTING wallet DTOs from Dashboard/DashboardDtos.cs
    // (WalletDto/WalletEnvelope/WalletPayload, same namespace MafiaCleanCity.Operational) —
    // GET /v1/economy/wallet → { cash_cents, wallet_band }. Do NOT re-declare them here (CS0101
    // duplicate). `wallet_band` gates Repair / upgrades (band vs band); `cash_cents` is compared to
    // a served price in integer cents (`SoldeInsuffisant`).

    [Serializable] public class BuildingCardEnvelope { public BuildingCardPayload payload; }
    [Serializable] public class BuildingCardPayload { public BuildingCardDto data; }

    // ----- Action request bodies (POST; require Bearer + UUID-v4 Idempotency-Key) -----

    // POST /v1/operational/building/:id/convert  { operational_type, cover_quality }
    [Serializable]
    public class ConvertRequestDto
    {
        public string operational_type; // m1 type (lab | stash | front_shop | cash_safehouse | dealer_spot_front)
        public string cover_quality;    // weak | standard | strong
    }

    // POST /v1/operational/precursors/order  { building_id, precursor_type, quantity_units }
    [Serializable]
    public class OrderPrecursorRequestDto
    {
        public string building_id;
        public string precursor_type;   // PYRALIN in M1
        public int quantity_units;
    }

    // POST /v1/operational/laundering/inject  { front_shop_id, safehouse_id } — SANS montant (TD-765) : le back décide ce qui part
    // de la planque (montant OPTIONNEL côté back, décision f2 du 26/09). Un 25 000 fixe refusait (409) une planque de 10 000.
    [Serializable]
    public class InjectRequestDto
    {
        public string front_shop_id;
        public string safehouse_id;
    }

    // ----- Action success payloads (ids / flags only ; les montants débités se lisent à part, `MontantsServisDto`, prix exacts) -----

    [Serializable] public class ConvertResultDto { public bool converted; }
    [Serializable] public class ConvertEnvelope { public ConvertResultPayload payload; }
    [Serializable] public class ConvertResultPayload { public ConvertResultDto data; }

    [Serializable] public class OrderResultDto { public string order_id; }
    [Serializable] public class OrderEnvelope { public OrderResultPayload payload; }
    [Serializable] public class OrderResultPayload { public OrderResultDto data; }

    // POST /v1/operational/lab/:id/cook  → { cook_session_id }
    [Serializable] public class CookResultDto { public string cook_session_id; }
    [Serializable] public class CookEnvelope { public CookResultPayload payload; }
    [Serializable] public class CookResultPayload { public CookResultDto data; }

    // inject → { front_shop_id, safehouse_id, node_id, deviation }
    [Serializable]
    public class InjectResultDto
    {
        public string front_shop_id;
        public string safehouse_id;
        public string node_id;
        public bool deviation;
    }
    [Serializable] public class InjectEnvelope { public InjectResultPayload payload; }
    [Serializable] public class InjectResultPayload { public InjectResultDto data; }

    // POST /v1/operational/building/:id/repair → { repairing: bool } (Phase-2b). NOTE: verify this shape
    // against the live repair response via curl before trusting it (contract-capture discipline).
    [Serializable] public class RepairResultDto { public bool repairing; }
    [Serializable] public class RepairEnvelope { public RepairResultPayload payload; }
    [Serializable] public class RepairResultPayload { public RepairResultDto data; }

    // POST /v1/operational/building/:id/schedule-maintenance → { scheduled: bool } ; `cash_cents_after` se lit par `MontantsServisDto`.
    [Serializable] public class MaintenanceResultDto { public bool scheduled; }
    [Serializable] public class MaintenanceEnvelope { public MaintenanceResultPayload payload; }
    [Serializable] public class MaintenanceResultPayload { public MaintenanceResultDto data; }

    // =========================================================================
    // Phase-2c vector #2c (Ash luxury channel) — captured verbatim via curl against the live stack
    // (Tools/OPERATIONAL_CONTRACTS.md §16). Every leaf is a band STRING / a BOOLEAN / a uuid — NEVER a raw scalar
    // (no purity_score / cents / multiplier / tick; R2.2). DTOs are NOT re-declared elsewhere (CS0101 dup-DTO lesson).
    // =========================================================================

    // POST /v1/operational/building/:id/upgrade-tier  → { upgraded: true } (200). Empty body (the id is the path param).
    // Debits the wallet by the grounded tier-upgrade cost (raw cents NEVER forwarded — R2.2; the player surface is the
    // qualitative lab_tier_band on the next card load). 409 at cap / insufficient funds / non-specialized_lab.
    [Serializable] public class UpgradeTierResultDto { public bool upgraded; }
    [Serializable] public class UpgradeTierEnvelope { public UpgradeTierResultPayload payload; }
    [Serializable] public class UpgradeTierResultPayload { public UpgradeTierResultDto data; }

    // POST /v1/operational/building/:id/upgrade-equipment-tier → { upgrading, upgrade_cost_cents, cash_cents_after } (montants : `MontantsServisDto`)
    [Serializable] public class UpgradeEquipmentTierResultDto { public bool upgrading; }
    [Serializable] public class UpgradeEquipmentTierEnvelope { public UpgradeEquipmentTierResultPayload payload; }
    [Serializable] public class UpgradeEquipmentTierResultPayload { public UpgradeEquipmentTierResultDto data; }

    // POST /v1/operational/lab/:id/cook  { substance: "ash", refining_passes: <int 0..max> } → { cook_session_id } (201).
    // The Ash cook-start body: the substance + the time↔purity refining-passes lever (more passes = longer cook = higher
    // purity). The other cooks send `CookRequestDto` (substance only); this is the Ash overload.
    [Serializable] public class CookRequestDto { public string substance; }   // la valeur SERVIE par `lab/:id`

    [Serializable]
    public class AshCookRequestDto
    {
        public string substance;     // "ash"
        public int refining_passes;  // 0..max — the time↔purity lever (the server validates > max → 422)
    }

    // POST /v1/operational/appointment  { glass_venue_building_id } → { appointment_id } (201). Book an Ash appointment at a
    // player-owned Glass-district venue (the ONLY Ash sale path — no lek/dealer selling). 404 not-owned / 422 not-a-glass.
    [Serializable] public class BookAppointmentRequestDto { public string glass_venue_building_id; }
    [Serializable] public class BookAppointmentResultDto { public string appointment_id; }
    [Serializable] public class BookAppointmentEnvelope { public BookAppointmentResultPayload payload; }
    [Serializable] public class BookAppointmentResultPayload { public BookAppointmentResultDto data; }

    // POST /v1/operational/appointment/:id/honor  {} → { honored: true } (200). Honor a SCHEDULED appointment (sells the
    // Ash present at the venue at the luxury margin × purity multiplier → HONORED). 409 if EXPIRED / HONORED / no Ash.
    /// <summary>`payout_cents` : ce que la vente a crédité, en centimes (nombre JSON). 0 = absent.</summary>
    [Serializable] public class HonorAppointmentResultDto { public bool honored; public long payout_cents; }
    [Serializable] public class HonorAppointmentEnvelope { public HonorAppointmentResultPayload payload; }
    [Serializable] public class HonorAppointmentResultPayload { public HonorAppointmentResultDto data; }

    // GET /v1/operational/appointment/:id → the qualitative appointment projection (R2.2 — never the raw booked/expires
    // ticks or grams). status: SCHEDULED | HONORED | EXPIRED ; payout_band: PENDING (scheduled) | NONE (expired) |
    // MODEST | FAIR | STRONG | PREMIUM (an honored sale's realized purity-premium tier). Captured verbatim (§16).
    [Serializable]
    public class AppointmentDto
    {
        public string appointment_id;  // uuid identity
        public string status;          // SCHEDULED | HONORED | EXPIRED
        public string payout_band;     // PENDING | NONE | MODEST | FAIR | STRONG | PREMIUM
        public long payout_cents;      // servi une fois HONORED, en centimes ; 0 = absent
    }
    [Serializable] public class AppointmentEnvelope { public AppointmentPayload payload; }
    [Serializable] public class AppointmentPayload { public AppointmentDto data; }

    // GET /v1/operational/appointments → les lieux de vente du joueur (bâtiments Glass possédés), chacun avec son rendez-vous
    // en cours et le montant que `honor` paierait maintenant, plus les noms des quartiers Glass. Chaîne vide = rien.
    [Serializable]
    public class AshVenueOfferDto
    {
        public string glass_venue_building_id;
        public string appointment_id;    // le `scheduled` du lieu, "" sinon
        public string sale_quote_cents;  // centimes, "" sans stock
    }
    [Serializable] public class AshAppointmentsDto { public string[] glass_district_names; public AshVenueOfferDto[] venues; }
    [Serializable] public class AshAppointmentsEnvelope { public AshAppointmentsPayload payload; }
    [Serializable] public class AshAppointmentsPayload { public AshAppointmentsDto data; }

    // =========================================================================
    // Phase-3 vector #3 (grow_house cultivation) — captured verbatim via curl against the live stack
    // (Tools/OPERATIONAL_CONTRACTS.md §17). Every leaf is a band STRING / a BOOLEAN / a uuid — NEVER a raw scalar
    // (no tend_count / grams / tick / heat / stage int; R2.2). DTOs are NOT re-declared elsewhere (CS0101 dup-DTO lesson).
    // =========================================================================

    // POST /v1/operational/grow-house/:id/plant  { precursor_type } → { grow_session_id } (201). Plant a GROWABLE
    // plant-derived precursor (verdant_root_extract | lull_resin | glass_lily) in a player-owned grow_house. Debits a
    // cheap seed cost server-side (raw cents NEVER forwarded — R2.2; the make-vs-buy saving). 404 not-owned / 409
    // WRONG_TYPE (not a grow_house) / 409 ALREADY_GROWING / 422 non-growable precursor.
    [Serializable] public class PlantRequestDto { public string precursor_type; } // verdant_root_extract | lull_resin | glass_lily
    [Serializable] public class PlantResultDto { public string grow_session_id; }
    [Serializable] public class PlantEnvelope { public PlantResultPayload payload; }
    [Serializable] public class PlantResultPayload { public PlantResultDto data; }

    // POST /v1/operational/grow-session/:id/tend  {} → { tended: true } (200). Tend a player-owned in-progress
    // grow_session (husbandry lever B — one tend bankable per stage, server-authoritative). The raw tend_count NEVER
    // forwarded (R2.2 — the player surface is the husbandry_band). 404 not-the-player's / 409 completed / 409 ALREADY_TENDED.
    [Serializable] public class TendResultDto { public bool tended; }
    [Serializable] public class TendEnvelope { public TendResultPayload payload; }
    [Serializable] public class TendResultPayload { public TendResultDto data; }

    // GET /v1/operational/grow-session/:id → the qualitative grow projection (R2.2 — never raw tend_count / stage clock /
    // harvest grams / heat). grow_stage_band: EARLY | MID | LATE | DONE ; husbandry_band: WITHERED | ON_TRACK | THRIVING ;
    // tend_due: a boolean (whether the CURRENT stage is still un-tended → a tend action is available now). Captured
    // verbatim via curl against the live stack (§17). The building's raid-risk band is REUSED from the building card
    // (GET /v1/operational/building/:id → raid_risk) — not re-derived here.
    [Serializable]
    public class GrowSessionDto
    {
        public string grow_session;     // uuid identity
        public string grow_stage_band;  // EARLY | MID | LATE | DONE (never the raw stage clock / count)
        public string husbandry_band;   // WITHERED | ON_TRACK | THRIVING (the tend trajectory; never tend_count)
        public bool tend_due;           // is the current stage un-tended (a tend action is available now) — a flag, never a count
    }
    [Serializable] public class GrowSessionEnvelope { public GrowSessionPayload payload; }
    [Serializable] public class GrowSessionPayload { public GrowSessionDto data; }

    // =========================================================================
    // Phase-4 vector #4 (distribution_hub courier-dispatch logistics) — captured verbatim via curl against the live stack
    // (Tools/OPERATIONAL_CONTRACTS.md §18). Every leaf is a band STRING / a BOOLEAN / a uuid / a categorical vehicle label
    // — NEVER a raw scalar (no hub_tier int / cap / shift count / vehicle speed / cents; R2.2). DTOs are NOT re-declared
    // elsewhere (CS0101 dup-DTO lesson — the hub bands live on BuildingCardDto above; these are the ACTION shapes).
    // =========================================================================

    // POST /v1/operational/building/:id/upgrade-hub-tier  → { upgraded: true } (200). Empty body (the id is the path param).
    // The BYTE-MIRROR of upgrade-tier (the specialized_lab lab-tier action) for a distribution_hub: debits the wallet by
    // the grounded hub-upgrade cost (raw cents NEVER forwarded — R2.2; the player surface is the qualitative hub_tier_band
    // on the next card load). 200 { upgraded: true }. At cap (MAX) / insufficient funds / non-distribution_hub → 409.
    [Serializable] public class UpgradeHubTierResultDto { public bool upgraded; }
    [Serializable] public class UpgradeHubTierEnvelope { public UpgradeHubTierResultPayload payload; }
    [Serializable] public class UpgradeHubTierResultPayload { public UpgradeHubTierResultDto data; }

    // POST /v1/operational/distribution/dispatch SANS quantité (« faire sortir », 23/12) : le back choisit ce qui
    // part. Le champ doit être ABSENT du DTO —
    // `JsonUtility.ToJson` écrirait `cargo_grams: 0`, refusé en 422. Sans `vehicle_type` : à pied.
    [Serializable]
    public class FaireSortirRequestDto
    {
        public string from_building_id;
        public string to_building_id;
    }
    [Serializable] public class DispatchResultDto { public string courier_id; public string route_id; public string shift_id; }
    [Serializable] public class DispatchEnvelope { public DispatchResultPayload payload; }
    [Serializable] public class DispatchResultPayload { public DispatchResultDto data; }

    // =========================================================================
    // Phase-5 vector #5a (money_holding — clean-cash holding vault) — captured verbatim via curl against the live stack
    // (Tools/OPERATIONAL_CONTRACTS.md §19). Every leaf is a band STRING / a BOOLEAN — NEVER a raw scalar (no held_cents /
    // money_holding_tier int / yield rate / tick / forfeiture_scheduled_at_tick; R2.2). The money_holding bands live on
    // BuildingCardDto above; these are the ACTION shapes. DTOs are NOT re-declared elsewhere (CS0101 dup-DTO lesson).
    // =========================================================================

    // POST /v1/operational/building/:id/upgrade-money-holding-tier  → { upgraded: true } (200). Empty body (the id is the
    // path param). The BYTE-MIRROR of upgrade-hub-tier / upgrade-tier for a money_holding: debits the wallet by the
    // grounded money-holding-tier-upgrade cost (raw cents NEVER forwarded — R2.2; the player surface is the qualitative
    // money_holding_tier_band on the next card load). 200 { upgraded: true }. At cap (MAX) / insufficient funds /
    // non-money_holding / not-owned → 409 (WRONG_TYPE / AT_CAP / INSUFFICIENT_FUNDS) or 404 (well-formed errors).
    [Serializable] public class UpgradeMoneyHoldingTierResultDto { public bool upgraded; }
    [Serializable] public class UpgradeMoneyHoldingTierEnvelope { public UpgradeMoneyHoldingTierResultPayload payload; }
    [Serializable] public class UpgradeMoneyHoldingTierResultPayload { public UpgradeMoneyHoldingTierResultDto data; }

    // POST /v1/operational/building/:id/deposit-cash  { amount_cents } → { deposited: true } (200). Move clean cash from
    // the player's wallet into the money_holding pool. SERVER-AUTHORITATIVE: the server enforces the tier capacity
    // (held + amount > capacity → 409 OVER_CAPACITY, nothing moved) + sufficient funds (409 INSUFFICIENT_FUNDS); a
    // non-positive / non-integer amount → 422 VALIDATION_FAILED. Both new balances are served (`MontantsServisDto`).
    [Serializable] public class TransferCashRequestDto { public int amount_cents; } // shared by deposit + withdraw (same body shape).
    [Serializable] public class DepositCashResultDto { public bool deposited; }
    [Serializable] public class DepositCashEnvelope { public DepositCashResultPayload payload; }
    [Serializable] public class DepositCashResultPayload { public DepositCashResultDto data; }

    // POST /v1/operational/building/:id/withdraw-cash  { amount_cents } → { withdrawn: true } (200). Move clean cash from
    // the money_holding pool back into the player's wallet. SERVER-AUTHORITATIVE: held < amount → 409 INSUFFICIENT_HELD
    // (nothing moved); a non-positive / non-integer amount → 422. Both new balances are served (`MontantsServisDto`).
    [Serializable] public class WithdrawCashResultDto { public bool withdrawn; }
    [Serializable] public class WithdrawCashEnvelope { public WithdrawCashResultPayload payload; }
    [Serializable] public class WithdrawCashResultPayload { public WithdrawCashResultDto data; }

    // ----- Outcome wrapper: a uniform result so the screen can render success vs a
    //       well-formed error (the error envelope is mapped to a readable message,
    //       never a raw code surfaced to the player — F2). -----
    public class ActionOutcome
    {
        public bool Ok;             // true on 2xx
        public long HttpStatus;     // the HTTP status the call returned
        public string Endpoint;     // which endpoint was hit (for the E2E wiring assertion)
        public string ResultId;     // order_id / cook_session_id / node_id when present
        public string Message;      // DIAGNOSTIC : le `message` de développeur de l'enveloppe (jamais montré au joueur, atelier c2-bis)
        public string CleI18n;      // `user_facing_i18n_key` de l'enveloppe d'erreur — ce que le joueur lit, via le bundle
        /// <summary>Lot des refus (26/09) — `payload_vars` du refus, RÉSOLUES (`VariablesDeRefus` : tout `<racine>_key` servi devient le
        /// MOT injecté dans `<racine>`). Les trous de la phrase servie. Null sur un succès.</summary>
        public System.Collections.Generic.Dictionary<string, string> Variables;
        /// <summary>PRIX EXACTS (22/12) — ce que le geste a débité et le solde après, en centimes (chaînes BigInt), LUS du corps 2xx.
        /// Null quand le back ne les sert pas : l'écran ne montre alors aucun montant.</summary>
        public string DebitCents;
        public string SoldeApresCents;
        /// <summary>Blanchir : ce qui est parti de la planque (centimes). Ni un débit ni un solde du compte.</summary>
        public string InjecteCents;
        /// <summary>Vente d'Ash : ce que `honor` a crédité (centimes). Null quand le back ne le sert pas.</summary>
        public string RecuCents;

        public override string ToString() =>
            $"ActionOutcome(ok={Ok}, http={HttpStatus}, endpoint={Endpoint}, id={ResultId}, msg={Message})";
    }
    // B3 (passe UX 2026-09-24) — acheter un bâtiment sur un bloc libre (`POST /v1/operational/building/purchase`) et poster un
    // dealer sur un point de vente possédé (`POST /v1/operational/dealer/assign`). Champs exacts des allowlists du back
    // (`rejectUnknownFields`, @5e792a3c) : un nom de champ plausible mais faux est refusé.
    [Serializable] public class AchatBatimentRequestDto { public int block_id; public string building_type_target; }
    [Serializable] public class AchatBatimentData { public string building_id; }
    /// <summary>Les montants d'une réponse de mutation, recopiés de `real-estate.controller.ts` (back e56141de) : achat =
    /// `acquisition_price_cents`, ouverture = `conversion_cost_cents`, commande de précurseur (② pupitre) =
    /// `order_cost_cents`, réparation = `repair_cost_cents`, montées de palier = `upgrade_cost_cents` (back p4) ; `cash_cents_after` sur toutes.
    /// Dépôt et retrait : `cash_cents_after` et `held_cents_after` (le pot de la banque — ce n'est pas `stash_held_cents`, la planque de ①) ;
    /// `held_cents_after` est déclaré, la fiche relue dit le pot. Blanchir : `injected_cents`, parti de la PLANQUE (aucun solde du compte).</summary>
    [Serializable] public class MontantsServisDto { public string acquisition_price_cents; public string conversion_cost_cents; public string order_cost_cents; public string repair_cost_cents; public string upgrade_cost_cents; public string cash_cents_after; public string held_cents_after; public string injected_cents; }
    [Serializable] public class MontantsServisPayload { public MontantsServisDto data; }
    [Serializable] public class MontantsServisEnvelope { public MontantsServisPayload payload; }
    [Serializable] public class AchatBatimentPayload { public AchatBatimentData data; }
    [Serializable] public class AchatBatimentEnvelope { public AchatBatimentPayload payload; }
    [Serializable] public class PosteDeDealerRequestDto { public string dealer_spot_id; public int lek_tile_id; }
    [Serializable] public class PosteDeDealerData { public string dealer_id; }
    [Serializable] public class PosteDeDealerPayload { public PosteDeDealerData data; }
    [Serializable] public class PosteDeDealerEnvelope { public PosteDeDealerPayload payload; }
}
