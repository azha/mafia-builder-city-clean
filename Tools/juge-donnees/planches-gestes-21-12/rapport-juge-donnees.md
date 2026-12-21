# Juge données ⊥ — 3 gestes neufs (① achat du local · ㉙ rivaux · ㊱ horizon) — clôture — 2026-12-21

> Le skill `juge-donnees` n'est PAS enregistré dans ce dépôt client (`Skill` a rendu
> « Unknown skill »). Lu VERBATIM depuis le back :
> `/home/erutheone/project/mafia-clean-city/.claude/skills/juge-donnees/{SKILL.md,mandat-juge-donnees.md,dossier-gabarit.md}`.
> Aucun `dossier.md` n'existe : le périmètre est celui du brief de l'orchestrateur.
> Je n'ai lu NI `rapport-juge-visuel.md` NI aucune note d'implémentation.
> ㊵ n'est pas jugé (hors mandat). Aucun fichier du dépôt n'a été modifié.

## En une phrase

Les trois signatures client collent au corps RÉEL du back (㉙ 6/6 clés + 2/2 imbriquées
MESURÉES, ① 7 clés du panneau mesurées sur 18 districts, ㊱ 9+2 clés DÉDUITES du service,
flux vide sur compte frais) ; **0 défaut sur ㉙ et sur ①**, mais **2 défauts A/B sur le PIED de
㊱ — le geste neuf lui-même** (« Plus tard » ne change rien à l'écran ; « La prendre » dépense en
silence la décision de structure que ① annonce, elle), plus 2 défauts A/B **mesurés
pré-existants** sur le corps de carte ; 5 questions « passé à côté ? ».

## Mesures jointes

`/home/erutheone/.cache/claude-tmp/claude-1000/planches-gestes/mesures-juge-donnees/`
— `rivals.json`, `feed.json`, `interior-1.json`, `interior-16.json`, `commandes.txt`
(Bearer et identifiants **jamais** écrits).

## Bornes de pile tenues — lecture LITTÉRALE

- **Écritures** : `POST /v1/auth/signup` SEUL (compte neuf, identifiants hors dépôt et hors
  rapport). **`POST /v1/session/open` NON appelé** — c'est une écriture (octroi du kit de
  départ) et le brief dit « aucune écriture hors signup ». Conséquence déclarée : le flux ㊱ et
  `structural_budget` n'ont pas pu être garnis. Si l'orchestrateur élargit la borne, c'est la
  mesure qui tranche.
- **Lectures** : GET joueur avec le jeton du compte neuf + SQL néant (aucun SELECT n'a été
  nécessaire : tout s'est mesuré par les routes).
- **Chemins/verbes des POST** mesurés SANS écrire : POST non authentifié ⇒ 401 (route montée)
  vs 404 (chemin faux), avec contrôle positif et contrôle négatif (§ Actions).

## Sources épinglées

| côté | épingle | preuve |
|---|---|---|
| back servi | `X-Server-Build: 11b84b7f5713f002f1d19bae194fcb25b7091056` | en-tête de `GET /v1/health` + `response_meta.server_build_ref.git_sha` de chaque corps mesuré |
| back lu | worktree `HEAD` == **11b84b7f5713f002f1d19bae194fcb25b7091056** | `git -C ~/project/mafia-clean-city rev-parse HEAD` — le worktree EST ce qui tourne, aucun `git show` nécessaire |
| client lu | `f7532227332e450340733180653f868c2c2ebbf7` | `git rev-parse HEAD` ; les **7** fichiers du brief sont PROPRES (`git status --short` par fichier : 7 sorties vides) ⇒ le worktree == `f7532227`, les retouches de géométrie de l'autre agent ne les touchent pas |

Compte neuf : `POST /v1/auth/signup` → **HTTP 201**, jeton à `payload.data.access_token`
(423 car.), `account_kind: "PLAYER"`. Identifiants dans le scratchpad de session seulement.

---

## Défauts

### Sur le PIED de ㊱ — le geste NEUF du lot 3 (dans le périmètre)

| # | information | statut | classe | preuve |
|---|---|---|---|---|
| **D3** | « Plus tard » **ne change rien à l'écran**, puis refuse | **geste sans effet perçu** | **A/B** · **LOT 3** | `deferred` est **NON TERMINAL** côté back : `NON_TERMINAL_VIEW_STATUSES = ['unseen', 'seen', 'deferred']` (`possibility-horizon-cards.repository.ts:48`) ⇒ `listNonTerminalForPlayer` (`:81-92`) **garde** la carte différée dans le flux. Côté client, `EstTerminale` = `adopted \|\| dismissed` seulement (`HorizonScreenController.cs:481`), donc `CarteDuPied` (`:484-490`, « la première non terminale ») **re-désigne la MÊME carte** après le `yield return Charger();` de `:606`. ⇒ le joueur touche « Plus tard », l'écran recharge **à l'identique**. Et un 2ᵉ appui : `defer` exige `unseen`/`seen` (`horizon-feed.controller.ts:59-60`) ⇒ **409 `RESOURCE_STATE_CONFLICT`**, clé `error.resource.state_conflict` qui est **GÉNÉRIQUE** (`RefusServi.cs:27`) ⇒ « Impossible de la mettre de côté pour l’instant. » Le geste n'a aucune issue lisible. ⚠️ Avec UNE seule carte surfacée (TD-408, `:484`) c'est le cas NOMINAL, pas un cas de bord. |
| **D4** | « La prendre » **dépense la décision de structure sans le dire** | **coût caché** | **A/B** · **LOT 3** | `POST /v1/meta/horizon/adopt` est un site **Loop-10 GOUVERNÉ** : `{ code: 16, key: CAPABILITY_ADOPT, live: true, site: '…horizon-adoption.controller.ts#adopt' }` (`structural-decision-catalogue.ts:162-163`), et « **a same-session 2nd structural action 409s `STRUCTURAL_CAP_EXHAUSTED` exactly like every other structural site** » (`horizon-adoption.controller.ts:58-59`), via `governor.commit(…, CAPABILITY_ADOPT, …)` (`:80`). ⇒ « La prendre » consomme **le même jeton** que ①. Or ① l'ANNONCE (« Coûte de l'argent et **votre décision de structure du jour** », valeur servie) tandis que **㊱ n'en dit rien** : `grep -icE "JetonDeStructure\|decision de structure"` sur tout `Assets/Scripts/Operational/Horizon/` = **0** (les 5 occurrences de « jeton » dans le fichier sont des **jetons de DESIGN**, lignes 58/637/644/657/659 — lues). Le joueur dépense sa seule décision du jour sans avertissement, et l'apprend par un refus — exactement ce que `JetonDeStructure.cs:8-10` dit vouloir empêcher (« sinon le joueur la découvre par un refus »). |

### Sur le CORPS de carte de ㊱ — PRÉ-EXISTANCE **MESURÉE** (hors lot 3)

Mesure : `git show 539fbed3^:…/HorizonScreenController.cs | grep -c <littéral>` = **1** pour
chacun des deux, et **1** à `f7532227` ⇒ les deux littéraux **existaient avant le lot 3**
(539fbed3 = « feat(lot 3): ㊱ horizon »). À l'orchestrateur de dire s'ils bloquent ce commit-ci
ou ouvrent leur propre ligne de dette.

| # | information | B | M | F | statut | classe | preuve |
|---|---|---|---|---|---|---|---|
| D1 | ㊱ paragraphe du panneau « état VIDE » | – | ● (cadre #117) | ● | **affiché sans source** | **A/B** · PRÉ-EXISTANT mesuré | mots « repris VERBATIM de la maquette » cadre #117 (`HorizonScreenController.cs:196-197`) ; `:202-203` littéral `"une possibilité apparaît quand ce que vous faites remplit ses conditions. Rien ici ne s'achète directement."` passé en 3ᵉ argument de `MajPanneau`, assigné brut (`:706` `pannTexte.text = texte`) — jamais `Lib()`, jamais `Libelle` ⇒ repli JAMAIS compté. Clé servie : **aucune** (`grep -ci "possibilité apparaît" string_table.ts` = **0**) ⇒ français en dur en locale `en`. |
| D2 | ㊱ paragraphe du panneau « état NON vide » | – | – | ● | **affiché sans source** | **A/B** · PRÉ-EXISTANT mesuré | `HorizonScreenController.cs:207-208` littéral `"personne n'a encore mis de mot sur ces cartes : leur titre est un numéro d'ordre. Ce qui s'ouvre se lit à ses conditions et à son prix."`, même chemin brut. Clé servie : **aucune** (`grep -ci "mis de mot sur ces cartes"` = **0**). ⚠️ **Et la phrase est INEXACTE** : le titre rendu n'est PAS « un numéro d'ordre » mais une CLÉ i18n (`capability.vocab_tier_3.name`) — voir Q1. |

**Rien d'autre.** En particulier **aucun défaut sur ㉙ ni sur ①**. Ce que le pied de ㊱ fait
BIEN, et qui reste acquis : les deux libellés sont **servis** (`horizon.bloc.la_prendre` /
`plus_tard`, valeurs fr identiques aux mots de la planche), les 3 routes sont **montées**
(401/404 mesurés), `affordable` est câblé sur l'allumage ET sur `interactable`, et les refus à
cause nommée (`PREDICATES_NO_LONGER_MET`) portent une clé servie. D3 et D4 ne sont pas des
défauts de câblage : ce sont deux **silences** du geste.

### Écarts consignés (classe C — ni correctif ni tour de juge, ruling 07/10)

| # | information | constat | preuve |
|---|---|---|---|
| C1 | ① mots de la bande de prix | la bande `acquisition_price_band` est SERVIE, mais ses MOTS sont **empruntés à un autre domaine** : `building.repair_cost.{minor,moderate,major}` — « petits frais / frais moyens / gros frais ». Point OUVERT pour l'atelier, déjà écrit dans le code (« `frais` dit-il un prix d'achat ? ») | `AchatDuLocal.cs:81-93` ; clés servies `string_table.ts:2550-2555` (en) / **`:5722-5727`** (fr) — valeurs fr = `gros frais` / `frais moyens` / `petits frais`, **identiques aux replis client à l'octet** |
| C2 | ① « votre décision de structure **du jour** » | la phrase servie dit « du jour » ; le cap back est compté **par SESSION** (`structural_decisions_this_session`). Le client rend la valeur SERVIE : l'écart est dans le mot du BACK, pas dans le client — qui le documente lui-même | valeur servie `string_table.ts:6146` ; cap `structural-decision-governor.service.ts:26,100-101` (`UPDATE … WHERE structural_decisions_this_session < cap`) ; aveu client `JetonDeStructure.cs:3-10` (« une seule décision de structure par journée … dans la même session rend `409 STRUCTURAL_CAP_EXHAUSTED` ») |

**Trou honnêtement documenté — à GARDER, et salué.** ㊱ annonce au joueur, dès qu'une carte
existe, « **Aucune de ces cartes n'a encore de nom** » (`HorizonScreenController.cs:206`),
clé **SERVIE** `horizon.bloc.aucune_de_ces_cartes_n_a_encore_de_nom`
(`string_table.ts:324` en / `:3525` fr = « Aucune de ces cartes n’a encore de nom »). L'écran
ne s'invente aucun nom et le DIT. Le titre en clé brute (Q1) n'est donc pas un défaut
silencieux : seul le mot « numéro d'ordre » de D2 est faux.

---

## Table de couverture complète

### ① Achat du local — B MESURÉ (18 districts, compte neuf)

| # | information | B | M | F | statut | preuve |
|---|---|---|---|---|---|---|
| 1 | `purchase_options[].building_type` | ● | – | ● RENDU | ✔ | mesuré ; rendu `DistrictInteriorScreenController.cs:2898` via `LibellesBatiment.Type` |
| 2 | `purchase_options[].acquisition_price_band` | ● | – | ● RENDU | ✔ (mots : C1) | mesuré ; `:2898` via `AchatDuLocal.MotDeLaBande` |
| 3 | `openable_types[]` | ● | – | ○ **PRÉSENCE seule** | ✔ voulu | déclaré `CityProjectionDtos.cs:297`, présence captée `CityProjectionsClient.cs:101` ; **0** usage de `.openable_types` (valeurs jamais lues) — redondant par construction : « la MÊME liste que `purchase_options`, une seule source côté back » (`:294-296`), confirmé mesuré (même ordre, même contenu, 18/18) |
| 4 | `blocks[].block_id` | ● | – | ● LOGIQUE | ✔ | parcelles libres, `AchatDuLocal.cs:19-28` (5 usages) |
| 5 | `blocks[].x` | ● | – | ● RENDU | ✔ | `AchatDuLocal.Bloc` → coordonnées de la parcelle |
| 6 | `blocks[].y` | ● | – | ● RENDU | ✔ | idem |
| 7 | `buildings[].block_id` | ● **MESURÉ** | – | ● LOGIQUE | ✔ | district 1 sert `buildings: []`, mais **le district 16 en sert 5** : `block_id` présent sur les 5 (valeurs 1501-1505, 15 clés par bâtiment) ⇒ clé COMPTÉE, pas déduite. 2ᵉ terme de l'union des occupés, `AchatDuLocal.cs:24-25` (11 usages de `.block_id` au SHA épinglé) |

Comptes ① : **|B| = 7**, |M non apparié| = **0** (aucun cadre nommé, journal J01a/J01b),
|F sans source| = **0** ⇒ **7 lignes**. ✓

**Domaines mesurés, pas déduits** (18 districts, `GET /v1/city/district/<1..18>/interior`, 200) :

- `building_type` servis : **11** — `cash_safehouse, dealer_spot_front, distribution_hub,
  front_shop, grow_house, lab, money_holding, press_house, refinery, specialized_lab, stash`.
  **Les 11 ont un mot** : `LibellesBatiment.cs:41-56` en couvre **12** (+ `office`) et préfère
  la clé SERVIE `building.type.<t>` (`string_table.ts:2517-2540` en / `:5689-5712` fr, 12 clés
  × 2 locales) ; hors domaine ⇒ « type inconnu », jamais le code brut.
- `acquisition_price_band` servies : **2** (`MINOR`, `MODERATE`). Domaine source : **3**
  (`conversion-tunables.ts:94` `'MINOR' | 'MODERATE' | 'MAJOR'`). Le client couvre les **3**.
  ⇒ `MAJOR` est DÉCLARÉ des deux côtés et **jamais observé** (§ Non vérifié).
- `openable_types` par profil : glass 6 · lattice 6 · spine 7 · stack **9** · tidewater 7 ·
  verge 7. ⚠️ **La planche J01b en a FABRIQUÉ 2** (`lab`/MODERATE + `stash`/MINOR) : le panneau
  réel en porte **6 à 9**. Le rendu boucle sur `AchatDuLocal.Options(...)` sans cap
  (`DistrictInteriorScreenController.cs:2894-2899`) ⇒ tous les types servis sont rendus ; la
  TENUE du panneau à 9 rangées n'est pas prouvée par la planche (§ Non vérifié).

Les **6** clés `immobilier.geste.*` sont SERVIES dans les 2 locales
(`string_table.ts:2973-2978` en / **`:6145-6150`** fr) et les valeurs fr **égalent les replis
client à l'octet**, U+2019 et U+202F compris (vérifié par codepoints : `…du jour\u202f; il…`
des deux côtés, `AchatDuLocal.cs:74-79`).

### ㉙ Les rivaux — B MESURÉ, signature EXACTE

`GET /v1/me/rivals` → **HTTP 200**, `payload.data.rivals` = **4** rangées, **1 seule forme de
clés**, **6** clés.

Diff par script, dans les **deux** sens :
`SERVIES NON DÉCLARÉES = []` · `DÉCLARÉES NON SERVIES = []` ·
`trophic_suppression` non nul sur **2/4** rangées, `SERVIES NON DÉCLARÉES = []`.

| # | information | B | M | F | statut | preuve |
|---|---|---|---|---|---|---|
| 8 | `rival_key` | ● | – | ● LOGIQUE | ✔ | jointure `ConflitScreenController.cs:1528` (1 usage — contrôle positif du motif) ; le NOM reste `NomFamille` (D4 back, `rivals.controller.ts:20-21`) |
| 9 | `behavioral_indicator` | ● | – | ● RENDU | ✔ | `:1570` → `IndicateurRival` → ligne `:784-788` |
| 10 | `regime_pressure_band` | ● | – | ● RENDU | ✔ | `:1571` → `TensionRival` → même ligne |
| 11 | `saturation_band` | ● | – | ○ IGNORÉ | **question Q3** | déclaré `ConflitDtos.cs:99`, **0** usage — mots différés TD-1401 (connu) |
| 12 | `route_integrity_band` | ● | – | ○ IGNORÉ | **question Q3** | `ConflitDtos.cs:100`, **0** usage — idem |
| 13 | `trophic_suppression` | ● | – | ○ IGNORÉ | **question Q3** | `ConflitDtos.cs:101`, **0** usage — idem |
| 14 | `trophic_suppression.suppressed_rival_key` | ● | – | ○ IGNORÉ | question Q3 | **MESURÉ non nul** (2/4) ⇒ forme imbriquée COMPTÉE, pas déduite |
| 15 | `trophic_suppression.indicator` | ● | – | ○ IGNORÉ | question Q3 | idem, valeur mesurée `suppressing` |

Comptes ㉙ : **|B| = 8**, |M non apparié| = **0** (aucun cadre nommé pour la ligne Rival,
journal J02), |F sans source| = **0** ⇒ **8 lignes**. ✓

**Le mapping indicateur·tension → mots, vérifié des deux côtés :**

- Domaine `behavioral_indicator` (SLUG) pris **à la source back**, pas au commentaire du DTO :
  `rivals.controller.ts:61-67` `BEHAVIORAL_INDICATOR_SLUG` = **5** slugs
  (`coordinated, holding_reserve, pressed, supply_lines_thin, scattered`), repli
  `unknown_<v>` (`:69-73`) ; les 5 chaînes sources viennent de `deriveIndicator`
  (`rival-projection.service.ts:88-102`).
- Domaine `regime_pressure_band` : `rival-ai.types.ts:47` = `'silent' | 'mounting' | 'crushing'`.
- Client : `ConflitResolvers.IndicateurRival` couvre les **5** (`ConflitScreenController.cs:1539-1543`),
  `TensionRival` les **3** (`:1556-1558`) ⇒ **produit croisé 5 × 3 = 15 complet**. Hors domaine
  (`unknown_*`) ⇒ repli **VIDE** (`:1544`, `:1559`), jamais la valeur machine ; `LigneRival`
  rend alors `null` et **rien ne s'affiche** (`:1567-1577`, et le site `:785` le teste).
- **Les 8 clés sont SERVIES dans les 2 locales** : `string_table.ts:1850-1857` (en) et
  **`:5021-5028`** (fr). Les 8 valeurs fr **égalent les replis client à l'octet** :
  `ils marchent au pas` · `ils gardent leurs forces` · `ça les serre` ·
  `ils tirent sur la corde` · `ils partent en morceaux` · `rien ne bouge` · `ça monte` ·
  `ça déborde`.
- La clé construite est bien `conflit.rival.indicateur.<slug>` : `Libelle.ParValeur`
  (`Libelle.cs:91-103`) ⇒ `domaine + "." + role + "." + Slug(valeurServie)`, et
  `Slug` (`:165-176`) laisse `holding_reserve` intact (le `_` devient `_`).

⇒ Les 4 lignes du journal J02 sont donc des valeurs **atteignables du vrai back**, mais seules
`coordinated` / `holding_reserve` et `silent` ont été observées sur compte frais (§ Non vérifié).

### ㊱ L'horizon — B DÉDUIT (flux VIDE sur compte frais)

`GET /v1/meta/horizon-feed` → **HTTP 200**, `payload.data` = `{"cards": []}`.
**Un corps vide n'est pas un ensemble de clés** : les 11 clés ci-dessous sont **DÉDUITES** de
`horizon-feed.service.ts:74-84` + `:117-130` au SHA de la pile. Ce qui dimensionnerait : une
progression réelle ou un seed — **hors bornes** (écriture).

| # | information | B | M | F | statut | preuve |
|---|---|---|---|---|---|---|
| 16 | `card_id` | ● DÉDUIT | – | ● LOGIQUE | ✔ | `HorizonScreenController.cs:247` (nom de nœud), `:511` (cible du pied) — 2 usages |
| 17 | `capability_key` | ● DÉDUIT | – | ● **RENDU BRUT** | voir Q1 | `:265` `NouveauTexte(…, c.capability_key ?? "", …)` — la clé serveur affichée telle quelle (3 usages) |
| 18 | `name_i18n_key` | ● DÉDUIT | – | ● **RENDU = la CLÉ** | voir Q1 | `:262` `c.name_i18n_key ?? c.capability_key ?? "(sans clé)"` — jamais passé par `Libelle` ; **0** clé `capability.*` servie (`grep -c "'capability\." string_table.ts` = **0**) |
| 19 | `desc_i18n_key` (carte) | ● DÉDUIT | – | ○ IGNORÉ | question Q4 | 1 usage, celui du prédicat (`:274`), pas celui de la carte |
| 20 | `view_status` | ● DÉDUIT | – | ● LOGIQUE | ✔ | **3** usages au SHA épinglé (`:149` décompte, `:481` `EstTerminale`, `:484-490` `CarteDuPied`). Domaine pris à la **CONTRAINTE**, pas au commentaire du DTO : `CHECK … view_status IN ('unseen', 'seen', 'deferred')` + les 2 terminaux (`migrations/0138_possibility_horizon_dismissed_check.sql:23,53`) ⇒ 5 membres ; `DTO HorizonDtos.cs:38` identique. **`deferred` est NON TERMINAL** (`repository.ts:48`) ⇒ D3 |
| 21 | `adoption_cost` | ● DÉDUIT | – | ○ **IGNORÉ** | **question Q2** | **0** usage. Décision f2 08/10 écrite `HorizonDtos.cs:22-26` : aucun nom de fiction pour la grandeur débitée. `adoption_cost: number` est l'un des rares **nombres sanctionnés** de ce lot côté back (et non une dérogation R2.2 subie) : le mur §13 interdit `threshold`/`actual` mais laisse passer celui-ci (`horizon-feed.service.ts:58-67, 80`) |
| 22 | `affordable` | ● DÉDUIT | – | ● RENDU + LOGIQUE | ✔ | `:512`, `:515-516` — allume/éteint « La prendre » (`PiedDEcran.Etat`) ET `interactable` ; dérivation back `freeUnits >= required` (`horizon-feed.service.ts:239`) |
| 23 | `predicate_regressed` | ● DÉDUIT | – | ● RENDU | ✔ | 5 usages : `:150` décompte, `:252` cadre d'état, `:272` puce `×`, `:274-275` couleur, `:278` phrase |
| 24 | `visible_predicates[]` | ● DÉDUIT | – | ● RENDU | ✔ | `:267` |
| 25 | `visible_predicates[].predicate_type` | ● DÉDUIT | – | ● RENDU (repli) | ✔ | `:274` `pr.desc_i18n_key ?? pr.predicate_type ?? ""` |
| 26 | `visible_predicates[].desc_i18n_key` | ● DÉDUIT | – | ● **RENDU = la CLÉ** | voir Q1 | `:274`, même chemin brut ; clé `capability.<k>.predicate.<t>` (`horizon-feed.service.ts:99-101`), **non servie** |
| 27 | paragraphe « pourquoi c'est vide » | – | – | ● | **DÉFAUT D1** | `:202-203` |
| 28 | paragraphe « ce qu'on sait vraiment » | – | – | ● | **DÉFAUT D2** | `:207-208` |

Comptes ㊱ : **|B| = 11**, |M non apparié| = **0** (aucun cadre nommé pour le pied, journal J03),
|F sans source| = **2** ⇒ **13 lignes**. ✓

**Signature** : `HorizonCardDto` (`HorizonDtos.cs:34-42`) déclare **exactement** les 9 clés de
`HorizonFeedCardView`, et `HorizonPredicateDto` (`:50-54`) les **2** de `VisiblePredicateView`, interface **LUE** (`horizon-feed.service.ts:64-67` : `predicate_type` + `desc_i18n_key`, « NEVER a raw `threshold`/`actual` number ») — aucune en trop, aucune en moins.

⚠️ **La planche J03 a fabriqué `capability.recruit_scout`** : `recruit_scout` **n'existe PAS**
dans le domaine back. `CapabilityKey` (`capability-catalogue.ts:41-51`) a **7** membres, tous en
MAJUSCULES : `VOCAB_TIER_3/4/5/6` (4 LIVE) + `LAYERED_AUDIT_TRAILS`, `SUCCESSION_PROTOCOL`,
`CROSS_BRANCH_POOLING` (3 réservés). Les vrais titres seraient donc
`capability.vocab_tier_3.name`… — même classe de rendu, valeur différente de la planche.

**ARITHMÉTIQUE TOTALE : 7 + 8 + 13 = 28 lignes ; |B| = 7 + 8 + 11 = 26 ; |M non apparié| = 0 ;
|F sans source| = 2 ⇒ 26 + 0 + 2 = 28.** ✓

---

## Actions : routes ↔ gestes — chemins et verbes MESURÉS montés

Sonde sans écriture (POST non authentifié ⇒ le garde répond avant tout corps) :

| geste | route construite par le client | mesuré | lecture |
|---|---|---|---|
| ① « Acheter un local » | `POST /v1/operational/building/purchase` | **401** | montée |
| ㊱ « La prendre » | `POST /v1/meta/horizon/adopt` | **401** | montée |
| ㊱ « Plus tard » | `POST /v1/meta/horizon-feed/:cardId/defer` | **401** | montée |
| (non câblé à un geste) | `POST /v1/meta/horizon-feed/:cardId/dismiss` | **401** | montée, **aucun CTA** → Q5 |
| contrôle **positif** | `GET /v1/me/rivals` sans jeton | **401** | le motif distingue bien |
| contrôle **négatif** | `…/adopt-bidon`, `…/purchase-bidon`, `…/rivals-bidon` | **404 ×3** | un chemin faux ne rend PAS 401 |

**« Plus tard » tape bien `defer`, pas `dismiss`** (`HorizonScreenController.cs:596`) : la
sémantique back de `defer` est réversible et non terminale (`horizon-feed.controller.ts:58-61`),
celle de `dismiss` est « permanently » (`:73`). Le mot « Plus tard » correspond au geste réel —
**aucun écart de sémantique**. (Et `dismiss` 409-erait `CAPABILITY_NOT_DISMISSIBLE` sur tout
l'ensemble v1, `:74-75`.)

**Corps** (DÉDUITS des contrôleurs au SHA de la pile ; non envoyés — écriture) :

- achat : `{block_id, building_type_target}` — allowlist back `['block_id',
  'building_type_target', 'use_district_pricing']` (`real-estate.controller.ts:98`) ⇒ le corps
  client est un SOUS-ENSEMBLE valide, `rejectUnknownFields` ne mord pas.
- adopt : `{card_id}` (`HorizonScreenController.cs:578`) — allowlist back `['card_id']`
  (`horizon-adoption.controller.ts:72`), `uuidField` (`:77`) ⇒ exact.
- defer : corps VIDE `PostMetaHorizonFeedDeferBody()` (`:596`) — le handler back **ne déclare
  aucun `@Body()`** (`horizon-feed.controller.ts:67`) ⇒ ignoré, sans risque.

**Codes de refus → phrase montrée au joueur — chaque clé vérifiée SERVIE** (2 occurrences
= en + fr dans `string_table.ts`) :

| code | clé `user_facing_i18n_key` | servie | ce que le joueur lit |
|---|---|---|---|
| `INSUFFICIENT_FUNDS` (①) | `error.funds.insufficient` | ✓ (`:6524` en / `:6685` fr) | « Pas assez d’argent pour ça. » — **la cause est dite** |
| `STRUCTURAL_CAP_EXHAUSTED` (①) | `error.core_loops.structural_cap_exhausted` | ✓ | la cause est dite |
| `PREDICATES_NO_LONGER_MET` (㊱ adopt) | `error.meta_progression.predicates_no_longer_met` | ✓ | la cause est dite |
| `CAPABILITY_NOT_DISMISSIBLE` | `error.meta_progression.capability_not_dismissible` | ✓ | (geste non câblé) |
| `RESOURCE_STATE_CONFLICT` / `RESOURCE_NOT_FOUND` / `VALIDATION_FAILED` | `error.resource.*` / `error.validation.*` | ✓ mais **GÉNÉRIQUES** | l'écran garde SA phrase |

Les familles génériques sont `error.envelope. idempotency. http. internal. resource. validation.`
(`RefusServi.cs:25-28`) ⇒ repli d'écran : ① « L’achat n’a pas abouti »
(`AchatDuLocal.cs:77`, clé `immobilier.geste.l_achat_n_a_pas_abouti` **servie** `:2976`/`:6148`),
㊱ adopt « La carte n’a pas été prise. Réessayez. » et defer « Impossible de la mettre de côté
pour l’instant. » — clés `horizon.refus.*` **servies** (`:339-340` en / **`:3540-3541`** fr),
valeurs fr **égales aux replis client à l'octet**.

**Les deux libellés du pied sont SERVIS** : `Lib()` = `Libelle.De("horizon","bloc", …)`
(`HorizonScreenController.cs:914-915`) ⇒ clés `horizon.bloc.la_prendre` et
`horizon.bloc.plus_tard`, servies `string_table.ts:337-338` (en : `Take it` / `Later`) et
**`:3538-3539`** (fr : **`La prendre`** / **`Plus tard`**) — exactement les mots de la planche J03.

**Un CTA sans route : aucun. Une route sans CTA : une** (`dismiss`, Q5).

---

## « Passé à côté ? » — pour l'user (je propose, l'user tranche)

| # | clé (route) | ce qu'elle dit au joueur | avis d'usage | intérêt |
|---|---|---|---|---|
| **Q1** | `name_i18n_key` / `desc_i18n_key` / `capability.*.predicate.*` (`GET /v1/meta/horizon-feed`) | le nom et la description de la possibilité — **aucune n'a de valeur servie** : `grep -c "'capability\." string_table.ts` = **0** sur les 7 clés du catalogue | **utile ici, et c'est le plus gros manque de ㊱** : le joueur voit `capability.vocab_tier_3.name` là où va un nom. L'écran le DIT (ligne servie « Aucune de ces cartes n'a encore de nom ») — le trou est honnête et **doit rester jusqu'à ce que le back serve les mots**, pas être masqué. ⇒ **lot back de mots** : 7 × 2 clés + les clés de prédicat, × 2 locales | ★★★ |
| **Q2** | `adoption_cost` (horizon-feed) | ce que la capacité coûte en `free_units` du budget de complexité — **reçu et jeté** (0 usage) | pas ici tant qu'aucun nom de fiction ne nomme la grandeur (décision f2 08/10, écrite `HorizonDtos.cs:22-26`) ; mais le joueur voit « éteint » sans savoir **de combien** il est loin. Une bande (« presque / loin ») serait la forme R2.2 — ⇒ **lot back** si l'user veut le dire | ★★☆ |
| **Q3** | `saturation_band`, `route_integrity_band`, `trophic_suppression{suppressed_rival_key,indicator}` (`/v1/me/rivals`) | 3 lectures de plus par famille : dressage, état des routes, qui étouffe qui | **utile, et déjà décidé** : mots différés TD-1401. `trophic_suppression` est le plus parlant (« La Coil étouffe Tarcum » — **mesuré non nul sur 2 des 4 rangées d'un compte NEUF**, donc visible dès le début). Les 3 sont DÉCLARÉES côté client : seul le lot de mots manque | ★★★ |
| **Q4** | `desc_i18n_key` de la CARTE (horizon-feed) | la description longue de la possibilité | pas ici tant que Q1 n'est pas servie (même trou) ; à rouvrir avec Q1 | ★☆☆ |
| **Q5** | `POST /v1/meta/horizon-feed/:cardId/dismiss` | « ne me la remontre plus » — route **montée** (401 mesuré), **aucun CTA** | pas ici : elle 409-erait `CAPABILITY_NOT_DISMISSIBLE` sur **tout** l'ensemble v1 (`horizon-feed.controller.ts:74-75`) ⇒ un 3ᵉ bouton qui refuse toujours. **Ne pas câbler** tant que le back n'a pas de capacité `dismissible` | ★☆☆ |

## Lots back suggérés

| # | ce qui manque | où | preuve |
|---|---|---|---|
| L1 | les **mots** de `capability.*` : 7 clés × `{name,desc}` + les clés `…predicate.<type>`, × 2 locales | `services/game-back/src/i18n/string_table.ts` | **0** clé `capability.*` dans la table ; le back lui-même dit « the actual translated STRINGS are Unity/i18n-table **TD** » (`horizon-feed.service.ts:86-88, 96-98`) |
| L2 | les **mots** de `saturation_band` / `route_integrity_band` / `trophic_suppression` (TD-1401) | idem | les 3 clés `conflit.rival.*` existantes ne couvrent que indicateur + tension (`:1850-1857` / `:5021-5028`) |
| L3 | un domaine de clés **propre** à la bande de prix d'ACHAT (au lieu d'emprunter `building.repair_cost.*`) | idem | C1 ; point ouvert écrit `AchatDuLocal.cs:81-83` |
| L4 | arbitrer « du jour » vs cap **par session** dans la valeur servie `immobilier.geste.coute_de_l_argent…` | idem `:6146` | C2 |

## Non vérifié — et la mesure qui trancherait

1. **Le corps RÉEL d'une carte ㊱** : flux mesuré `{"cards": []}` sur compte frais. Les 11 clés
   sont **DÉDUITES**. ⇒ Trancherait : une progression réelle ou un seed — **écriture, hors bornes**.
   (`POST /v1/session/open` non appelé pour la même raison : c'est une écriture.)
2. **Les corps et codes de refus des 3 POST** : **DÉDUITS** des contrôleurs au SHA de la pile.
   Seuls le **chemin** et le **verbe** sont MESURÉS (401 vs 404, avec contrôles). ⇒ Trancherait :
   envoyer les POST — hors bornes.
3. **La bande `MAJOR`** : jamais servie sur les 18 districts (MINOR/MODERATE seulement). Son mot
   est déclaré des deux côtés mais **l'effet n'est pas prouvé**. ⇒ Trancherait : un type dont
   `acquisitionPriceBand` rend `MAJOR` (`conversion-tunables.ts:372`) — aucun des 11 ouvrables.
4. **3 des 5 indicateurs et 2 des 3 tensions de ㉙** : compte frais ne sert que
   `coordinated`/`holding_reserve` et `silent`. `pressed`, `supply_lines_thin`, `scattered`,
   `mounting`, `crushing` sont **couverts à la source** (table + résolveur) mais **jamais
   observés rendus depuis un corps réel**. ⇒ Trancherait : faire bouger les régimes (écriture).
5. **`route_integrity_band` non nul** : **null sur les 4 rangées, Coil comprise**, alors que
   `ConflitDtos.cs:89` et `rival-projection.service.ts:21` disent « Coil only / null pour les 3
   autres ». Aucune valeur non nulle mesurée ⇒ la forme non nulle est DÉDUITE.
6. **L'ÉCHELLE réelle de ① n'est pas celle de la planche** — mesuré sur 18 districts :
   - types par panneau : **6 à 9** ; la planche J01b en a fabriqué **2** ;
   - parcelles : **33 à 79 blocs** par district (`buildings` : 0 partout sauf le district 16, qui
     en a 5) ⇒ la liste des parcelles LIBRES fait **33 à 79 entrées**, là où la planche en a
     fabriqué 3 blocs moins 1 bâtiment = **2**.
   Les mots des 9 types existent et le rendu boucle sans cap (vérifié), mais **la tenue du panneau
   réel — débordement, défilement, lisibilité — n'est pas mesurée**. ⇒ Trancherait : une planche
   sur un district `stack` (9 types, 79 blocs) — **c'est du rendu, donc le juge visuel**.
7. **La livraison du bundle i18n** : les clés sont vérifiées dans `string_table.ts` **au SHA de
   la pile**, pas à travers une route de bundle exercée. Aucun écart attendu (le SHA lu == le SHA
   servi), mais c'est une lecture de fichier, pas une mesure de route.
8. **SQL** : aucun SELECT lancé. **B⁻ (colonnes en base non projetées) n'a donc PAS été
   inventorié** — hors du périmètre « correspondance signature ↔ réponse » du brief, mais c'est
   un temps du mandat que ce rapport ne couvre pas.

---

## Verdict par écran

| écran | verdict | motif |
|---|---|---|
| **① Achat du local** | **APPROUVE** | signature et domaines **MESURÉS** sur 18 districts ; 11 types servis ont tous leur mot, 3 bandes sur 3 couvertes ; 6 clés `immobilier.geste.*` servies, valeurs fr = replis **à l'octet** ; route montée ; refus à cause nommée là où ça compte (argent, plafond). **0 A/B.** Reste C1 + C2 (consignés) et le point 6 (tenue à 9 rangées) pour le juge visuel. |
| **㉙ Les rivaux** | **APPROUVE** | **le plus propre des trois** : 6/6 clés + 2/2 imbriquées, diff **dans les deux sens vide**, mesuré sur corps réel ; produit croisé 5 × 3 **complet** ; 8 clés servies dans 2 locales, valeurs fr = replis **à l'octet** ; `unknown_*` ⇒ silence, jamais la valeur machine. **0 défaut, 0 écart.** |
| **㊱ L'horizon** | **NON** | Le CÂBLAGE est bon (libellés servis, `defer` ≠ `dismiss` bien choisi, routes montées, `affordable` câblé, refus mappés), mais **D3 et D4 touchent le GESTE NEUF lui-même, pas un héritage** : « Plus tard » recharge un écran **identique** parce que `deferred` reste non terminal des deux côtés, et un 2ᵉ appui ne rend qu'un refus générique ; « La prendre » dépense **la décision de structure du jour** — site Loop-10 `live: true` — sans un mot, là où ① l'annonce. Les deux se perçoivent à la première partie. S'y ajoutent D1/D2, **mesurés pré-existants** (`git show 539fbed3^` = 1 occurrence chacun), à trancher séparément. |

## Auto-audit

Je confirme avoir **réellement** vérifié ce que j'asserte, et distingué partout le COMPTÉ du DÉDUIT :

- Comptes de clés obtenus par **script** sur le corps JSON (diff bidirectionnel), jamais lus au terminal.
- Le motif `\.<champ>\b` des usages F porte son **contrôle positif** : `.rival_key` = 1 dans
  `ConflitScreenController.cs`, site LU à la ligne 1528. Les `0` (`saturation_band`,
  `adoption_cost`, `.openable_types`) sont donc des absences, pas des ratés de motif.
- `string_table.ts` est **un seul fichier** à deux blocs de locale : chaque clé cite ses **deux** ancres (en ET fr) ; un `grep` ne rendant qu'une occurrence aurait signalé une locale manquante.
- « leur titre est un **numéro d'ordre** » (D2) : les 2 occurrences de `numéro d` dans `string_table.ts` (`:6494`, `:6655`) ont été **ouvertes** — ce sont des COMMENTAIRES sur le numéro de jour, aucune clé servie ne dit « numéro d'ordre ».
- La typographie de ① (U+2019, U+202F) est comparée **par codepoints**, pas à l'œil.
- Les SHA des deux dépôts sont lus par `rev-parse`, et la propreté des 7 fichiers client
  fichier par fichier — pas sur un `git status` global que les retouches de géométrie polluent.
- **Les comptes d'usages F ont été REFAITS sur `git show f7532227:`** après que le worktree a sali : un seul écart (`view_status` 2 → **3**), corrigé ci-dessus ; tous les autres identiques.
- ⚠️ **Les retouches de géométrie de l'autre agent ont atterri PENDANT ce jugement** :
  `DistrictInteriorScreenController.cs`, `ConflitScreenController.cs` et
  `HorizonScreenController.cs` sont passés à `M` après mes lectures. J'ai donc re-vérifié **20** ancres `fichier:ligne` contre `git show f7532227:<path>` — les 20 rendent le texte cité — **et non la totalité des ancres citées dans ces trois fichiers** : je le dis plutôt que de le laisser croire. Toutes les lignes de ce rapport valent **au SHA épinglé**, pas au worktree courant.
- **Ce que je n'ai PAS fait, et que je ne présente pas comme fait** : aucune écriture au-delà du
  signup, donc aucun corps de carte ㊱ réel, aucun POST exercé, aucun SELECT, aucun inventaire B⁻.
