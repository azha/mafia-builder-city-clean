using System;

namespace MafiaCleanCity.Operational
{
    // ecran_loi « La loi » (㉛) — « le parloir » — DTO dérivés du CORPS RÉEL mesuré en direct sur
    // la pile de dev le 2026-09-03 (compte `operational_demo@example.test` ET un compte FRAIS,
    // via `rtk proxy curl` — un `curl` nu sur cet arbre rend un SCHÉMA DE TYPES au lieu du corps
    // réel, voir Tools/loi-implementation-notes.md § Deviations).
    //
    // ⛔⛔ LES TROIS ROUTES `GET /v1/me/legal`, `POST /v1/me/legal/lawyers` (succès) ET
    // `PUT /v1/me/legal/lawyers/:id/retainer` (mesurée par ce lot, hors brief) RENDENT TOUTES LA
    // MÊME ENVELOPPE — `{activeCases: [...], lawyerRoster: [...]}`, l'ÉTAT COMPLET du parloir, pas
    // un accusé de réception. Chaque route garde son propre triplet Envelope/Payload/ResponseDto
    // (patron du dépôt — voir `DistributionDtos.cs` — même quand la charge utile est
    // structurellement identique) : les 2 champs sont donc DUPLIQUÉS trois fois plutôt que
    // portés par un type de base commun — `LawyerDto`/`LegalCaseDto` restent, eux, RÉUTILISÉS
    // comme types de CHAMP (composition), c'est la forme DRY déjà en usage ici (`CourierDto[]`).
    // ⚠️ Une hiérarchie `ResponseDto : Base` aurait été plus courte, mais AUCUN fichier de ce
    // dépôt ne fait désérialiser `JsonUtility` à travers une classe DÉRIVÉE (mesuré : 0 précédent)
    // — au moindre doute, la forme déjà vérifiée par ce dépôt gagne sur la forme plus courte.

    /// <summary>Un avocat du roster — 5 clés MESURÉES (2026-09-03, `GET /v1/me/legal` et
    /// `POST .../lawyers` en succès réel, compte de démo ET compte frais) :
    /// `{lawyerId, lawyerLabel, tier, retainer, activeCaseCount}` — plus, mesurées le 08/10 et ADDITIVES : `lawyerNameI18n` (le nom de la
    /// personne, lu par ㊴) et `lawyerLabelI18n` (le tier, non lu).
    /// ⚠️ `lawyerLabel` EST DE LA PROSE ANGLAISE SERVIE PAR LE BACK (mesuré : "Boutique Counsel"
    /// pour tier="boutique") — même famille que TD-452. Affiché TEL QUEL par ce lot (consigne du
    /// brief) : ne JAMAIS le traduire côté client, ce serait inventer une clé qui n'existe pas.
    /// `tier` mesuré UNIQUEMENT "boutique" en retour serveur (le domaine {boutique,
    /// corruption_pipeline} n'est confirmé fermé QUE sur le CORPS envoyé à la création, via le
    /// 422 "tier must be 'boutique' or 'corruption_pipeline'." — jamais observé sur la valeur
    /// SERVIE en retour) — `LoiResolvers.TierLabelCourt` garde donc un repli gracieux, patron
    /// `DistributionResolvers.TexteVehicule`.</summary>
    [Serializable] public class LawyerNomParams { public string nom; }
    [Serializable] public class LawyerNomI18nDto { public string key; public LawyerNomParams @params; }

    [Serializable]
    public class LawyerDto
    {
        public string lawyerId;
        public string lawyerLabel;
        /// <summary>Le NOM de la personne (`game.fiction.lawyer.name`, gabarit `'{nom}'`) — ADDITIF, MESURÉ le 08/10 (`"Maître Norwan"`).
        /// ≠ `lawyerLabelI18n` (le TIER, jamais lu ici). `params.nom == "unknown_lawyer"` = SENTINELLE du back (colonne nulle), pas un nom.</summary>
        public LawyerNomI18nDto lawyerNameI18n;
        public string tier;
        public bool retainer;
        public int activeCaseCount;
        /// <summary>PRIX EXACTS (lot H du back) — `hire_cost_cents` et
        /// `retainer_monthly_cost_cents`, `number | null`. Lus du corps brut (`LoiClient.PoserLesPrix`) : un `long` de `JsonUtility` vaudrait 0
        /// pour une clé absente ou `null`. Null ⇒ aucun montant. Le second est un tarif CONTRACTÉ : rien ne le prélève.</summary>
        public string PrixDEmbaucheCents { get; set; }
        public string TarifContracteCents { get; set; }
    }

    /// <summary>Une affaire — `ActiveCaseView`, 9 clés (5 de TD-823 + 2 de LB-1/LB-4 + 2 de « dire comment agir » B1, plus bas), RECOPIÉES du CODE (V15) : `legal.types.ts:147-167` (back main) — `caseId`,
    /// `defendantLabel`, `chargeSeverity` (misdemeanor | felony_low | felony_high | major_crime, `:41`), `daysRemaining`, `leak`
    /// (`LeakBandBucket` = silent | low | significant | full_dump, `:63`). Déclarées pour TD-823 (f2 11/11) : la voix du lieutenant de ㉛
    /// se choisit sur le `leak` de la PIRE affaire active. Toujours AUCUN corps non vide mesuré (une affaire naît d'une descente) : la forme
    /// vient du code. Forme G : les clés servies sont déclarées, aucune n'est jetée.</summary>
    [Serializable]
    public class LegalCaseDto
    {
        public string caseId;
        public string defendantLabel;
        public string chargeSeverity;
        public int daysRemaining;
        public string leak;
        /// <summary>LB-1 (㉛, BACK-3 `lot/loi-31`, V15 @70ea6e07 `legal.types.ts:182`) — ADDITIVE : la clé i18n du TYPE du DERNIER élément fuité
        /// (`loi.element.*`, 8 valeurs portées par le BACK : aucun `switch` client), ou `null`. ⚠️ JsonUtility rend une INSTANCE VIDE pour `null` :
        /// l'absence se lit `key` vide.</summary>
        public ElementFuiteI18nDto leakedItemI18n;
        /// <summary>LB-4 (`legal.types.ts:187`) — ADDITIVE : `offered` | `unavailable`. Elle ouvre le geste « LE FAIRE PLAIDER » (TD-1082 levée) ; elle vaut
        /// `offered` sur TOUTE affaire active tant que le back n'a pas de vraie offre (TD-383 du back) : le libellé n'en annonce aucune.</summary>
        public string pleaOffer;
        /// <summary>« Dire comment agir » B1 (back `lot/mots-agir`) — ADDITIVE : l'avocat de l'affaire (un `lawyerRoster[].lawyerId`), `null` = commis
        /// d'office (JsonUtility : chaîne vide ou null).</summary>
        public string lawyerId;
        /// <summary>B1 — ADDITIVE : la clé i18n du TYPE du prévenu (`loi.prevenu.*`), sans identifiant. ⚠️ Un back d'avant le lot ne la sert pas : JsonUtility
        /// rend alors null ou une INSTANCE VIDE — c'est `key` vide qui dit « back d'avant », jamais `lawyerId` vide.</summary>
        public PrevenuI18nDto defendantI18n;
        /// <summary>ADDITIVE (design plaider §3.6, lot back B6-1d) : `offered` | `unavailable`. Elle ouvre le geste « FAIRE CLASSER L’AFFAIRE » ; absente
        /// (back plus ancien) ⇒ pas de geste. Le prix, lui, est servi sur TOUTE affaire : il n'ouvre rien.</summary>
        public string payoffOffer;
        /// <summary>« Plaider coûte » L2a — ADDITIVE : `full` (plaider livre à la police tout ce qu'il sait encore) | `none`. Absente (back d'avant le lot) :
        /// phrase d'avant sous le geste, et le corps de `/plea` n'en dit rien.</summary>
        public string pleaDisclosure;
        /// <summary>PRIX EXACTS — `payoff_cost_cents` (`number`), lu du corps brut : le montant du libellé « faire classer ».</summary>
        public string PrixDuClassementCents { get; set; }
    }

    /// <summary>LB-1 — la référence servie de l'élément fuité : `{key, params: {}}`. `params` est un objet VIDE (aucun trou) : non déclaré.</summary>
    [Serializable] public class ElementFuiteI18nDto { public string key; }

    /// <summary>B1 — la référence servie du type de prévenu : `{key, params: {}}` (aucun trou).</summary>
    [Serializable] public class PrevenuI18nDto { public string key; }

    /// <summary>TD-823 (BACK-2, design dette/b2 @949e5613 §4) — QUI parle : `speaker {id, name} | null`, à la RACINE de `GET /v1/me/legal` et de
    /// `GET /v1/friction/state`. Le bras droit (règle O2′ : le plus ancien primaire ; null si aucun, ex æquo, ou placeholder). `name` porte déjà
    /// « Lt. » : aucun préfixe client. ⚠️ JsonUtility rend une INSTANCE VIDE pour un objet `null` : l'absence se lit `name` vide.</summary>
    [Serializable] public class LocuteurServiDto { public string id; public string name; }

    // ── `GET /v1/me/legal` ──────────────────────────────────────────────────────────────────────
    /// <summary>R2.2 : `activeCases`/`lawyerRoster` sont des PROJECTIONS P5 (listes), jamais
    /// réduites à un compte.</summary>
    [Serializable]
    public class GetLegalResponseDto
    {
        public LegalCaseDto[] activeCases;
        public LawyerDto[] lawyerRoster;
        /// <summary>TD-823 : la 3ᵉ clé de racine (additive), `{id, name} | null`.</summary>
        public LocuteurServiDto speaker;
        /// <summary>PRIX EXACTS — `hire_cost_cents_by_tier` (palier embauchable → centimes), servi roster vide compris. Lu du corps brut
        /// (`JsonUtility` ne lit pas de carte) ; null ou palier absent ⇒ aucun montant.</summary>
        public System.Collections.Generic.Dictionary<string, string> PrixParPalierCents { get; set; }
    }
    [Serializable] public class GetLegalPayload { public GetLegalResponseDto data; }
    [Serializable] public class GetLegalEnvelope { public GetLegalPayload payload; }

    // ── `POST /v1/me/legal/lawyers` ─────────────────────────────────────────────────────────────
    /// <summary>Même forme que `GetLegalResponseDto` — MESURÉ identique (2026-09-03).</summary>
    [Serializable]
    public class PostLegalLawyersResponseDto
    {
        public LegalCaseDto[] activeCases;
        public LawyerDto[] lawyerRoster;
        public LocuteurServiDto speaker;
        /// <summary>PRIX EXACTS — `cost_cents` (débité) et `cash_cents_after`, à côté du panneau ; null quand le back ne les sert pas.</summary>
        public string DebitCents { get; set; }
        public string SoldeApresCents { get; set; }
        public System.Collections.Generic.Dictionary<string, string> PrixParPalierCents { get; set; }
    }
    [Serializable] public class PostLegalLawyersPayload { public PostLegalLawyersResponseDto data; }
    [Serializable] public class PostLegalLawyersEnvelope { public PostLegalLawyersPayload payload; }

    /// <summary>Corps envoyé à `POST /v1/me/legal/lawyers` — MESURÉ (422 puis succès réel,
    /// 2026-09-03) : un seul champ, `{tier}`, domaine FERMÉ ANNONCÉ par le message d'erreur —
    /// "tier must be 'boutique' or 'corruption_pipeline'." ⚠️ `corruption_pipeline` mesuré
    /// COÛTER 4 000 000 cents (402 PAYMENT_REQUIRED observé sur un compte frais) — le geste peut
    /// donc échouer par argent insuffisant, pas seulement par réseau ; `RecruterAvocat` le rend
    /// comme une erreur nommée, jamais un crash.</summary>
    [Serializable]
    public class PostLegalLawyersBody
    {
        public string tier;
    }

    // ── `PUT /v1/me/legal/lawyers/:id/retainer` — MESURÉE PAR CE LOT, absente du brief ─────────
    /// <summary>Même forme que `GetLegalResponseDto` — MESURÉ identique (2026-09-03, aller-retour
    /// true/false sur le compte de démo).</summary>
    [Serializable]
    public class PutLegalLawyersRetainerResponseDto
    {
        public LegalCaseDto[] activeCases;
        public LawyerDto[] lawyerRoster;
        public LocuteurServiDto speaker;
        public System.Collections.Generic.Dictionary<string, string> PrixParPalierCents { get; set; }
    }
    [Serializable] public class PutLegalLawyersRetainerPayload { public PutLegalLawyersRetainerResponseDto data; }
    [Serializable] public class PutLegalLawyersRetainerEnvelope { public PutLegalLawyersRetainerPayload payload; }

    /// <summary>Corps envoyé à `PUT /v1/me/legal/lawyers/:id/retainer` — MESURÉ EN DIRECT
    /// (2026-09-03, `rtk proxy curl`, énumération du 422) : un seul champ, `{active: bool}` —
    /// PAS `{retainer}`. Message 422 observé sur corps vide : "active must be a boolean."
    /// Succès mesuré ALLER-RETOUR sur le compte de démo (true PUIS false, pour ne pas laisser
    /// l'état modifié) : rend la MÊME enveloppe `{activeCases, lawyerRoster}` que les deux autres
    /// routes, avec `lawyerRoster[].retainer` mis à jour.</summary>
    [Serializable]
    public class PutLegalLawyersRetainerBody
    {
        public bool active;
    }

    /// <summary>Corps envoyé à `POST /v1/me/legal/cases/:id/lawyer` (`legal.controller.ts`, champs inconnus refusés). La réponse est le panneau (200).</summary>
    [Serializable]
    public class PostLegalCaseLawyerBody
    {
        public string lawyer_id;
    }

    // ── `POST /v1/me/legal/cases/:id/plea` ──────────────────────────────────────────────────────
    /// <summary>La réponse est le PANNEAU (`legal.controller.ts`, `LegalPanelView`), même forme que `GetLegalResponseDto` — recopiée du code, pas mesurée.
    /// Le corps, lui, est `PostLegalCasesPleaBody`.</summary>
    [Serializable]
    public class PostLegalCasesPleaResponseDto
    {
        public LegalCaseDto[] activeCases;
        public LawyerDto[] lawyerRoster;
        public LocuteurServiDto speaker;
        public System.Collections.Generic.Dictionary<string, string> PrixParPalierCents { get; set; }
    }

    [Serializable] public class PostLegalCasesPleaPayload { public PostLegalCasesPleaResponseDto data; }
    [Serializable] public class PostLegalCasesPleaEnvelope { public PostLegalCasesPleaPayload payload; }

    [Serializable]
    public class PostLegalCasesPleaBody
    {
        /// <summary>« Plaider coûte » L2a : la bande AFFICHÉE au joueur au moment de l'appui (`full` | `none`). Vide ⇒ champ OMIS du corps
        /// (`LoiClient.PostLegalCasesPlea` : `JsonUtility` écrirait un nul en "", refusé 422).</summary>
        public string plea_disclosure_seen;
    }

    // ── `POST /v1/me/legal/cases/:id/payoff` ────────────────────────────────────────────────────
    /// <summary>`LegalDebitView` (`legal.types.ts`) : le PANNEAU, plus `cost_cents` et `cash_cents_after` — recopiée du code, pas mesurée.</summary>
    [Serializable]
    public class PostLegalCasesPayoffResponseDto
    {
        public LegalCaseDto[] activeCases;
        public LawyerDto[] lawyerRoster;
        public LocuteurServiDto speaker;
        public string DebitCents { get; set; }
        public string SoldeApresCents { get; set; }
        public System.Collections.Generic.Dictionary<string, string> PrixParPalierCents { get; set; }
    }

    [Serializable] public class PostLegalCasesPayoffPayload { public PostLegalCasesPayoffResponseDto data; }
    [Serializable] public class PostLegalCasesPayoffEnvelope { public PostLegalCasesPayoffPayload payload; }

    [Serializable]
    public class PostLegalCasesPayoffBody
    {
        // La route n'attend aucun champ : `{}`.
    }
}
