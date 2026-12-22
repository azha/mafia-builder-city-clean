# Juge données ⊥ — ㊱ L'horizon des possibles (`screen_c6`) — clôture — 2026-12-22

Front gelé : `lot/client1-pixel-2026-12-22`, HEAD `bc8ee02ed640600908b546914e7cf416a28bd174`,
`git status --porcelain Assets/Scripts/Operational/Horizon/` → **vide**.
Back **de la stack** : `response_meta.server_build_ref.git_sha = 64537793ca928205ab61b50e3226110b6f21e243`
(`built_at 2026-12-21T21:59:52Z`), lu dans chaque corps de `mesures/`.
Back **au HEAD du dépôt** : `bf0854581edb1a361f4c4c5a6cf7f6fa489f5dc2` — **la stack est en retard sur
le dépôt**, ce qui a été contrôlé partout où ça pouvait changer un verdict (§D1).
Dossier lu en premier ; notes d'implémentation et rapports de juges antérieurs **non ouverts**.

## En une phrase

L'écran affiche **9 des 12 clés** que le flux peut servir ; **2 défauts**, **2 écarts à consigner**,
**4 lots back**, **9 questions** dont 2 suspendues à un contrat que je n'ai pas le droit de lire.

⚠️ **La limite qui conditionne tout le reste** : dans les bornes du dossier, le flux rend
`{"cards": []}` et **ne peut pas** rendre autre chose — **11 des 12 clés sont DÉDUITES**, jamais
vues sur un corps réel. Le pourquoi, et la mesure qui trancherait : §Non vérifié #1.

---

## Défauts

| # | information | B | M | F | statut | preuve |
|---|---|---|---|---|---|---|
| **D1** | **7 libellés sur 20** tombent en repli **français** — dont les **4** mots d'état et le sous-titre de l'écran | – | ● | ● | **DÉFAUT** — i18n | §D1 |
| **D2** | dénominateur du compteur « à portée » : la maquette y met la **capacité du flux**, le front y met le **nombre de cartes servies** | – | ● | ● | **DÉFAUT** — la grandeur a changé de sens | §D2 |

### D1 — 7 clés demandées, 0 servie, et la garde ne les a pas vues

`Lib(x)` ≡ `Libelle.De("horizon","bloc", x)` (`HorizonScreenController.cs:938-939`) → clé
`horizon.bloc.<Slug(x)>`. J'ai réimplémenté `Slug` à l'identique (`Libelle.cs:165-176` : NFD,
marques non espaçantes retirées, alphanumérique minuscule, reste → `_`, `Trim('_')`) et croisé les
**20** littéraux distincts du contrôleur avec les **2365** clés du bundle mesuré.
**Contrôle positif** : `Lib("La prendre")` → `horizon.bloc.la_prendre` → **servi**.
**Contrôle négatif** : `horizon.bloc.zzz_inexistant` → absent.

| clé calculée | littéral | bundle `en` | bundle `fr` | `string_table.ts` au HEAD back |
|---|---|---|---|---|
| `horizon.bloc.ce_qui_s_ouvre_et_a_quel_prix` | « ce qui s'ouvre, et à quel prix » (**sous-titre de l'écran**) | absente | absente | **0 occurrence** |
| `horizon.bloc.neuf` | « neuf » | absente | absente | **0** |
| `horizon.bloc.vu` | « vu » | absente | absente | **0** |
| `horizon.bloc.mis_de_cote` | « mis de côté » | absente | absente | **0** |
| `horizon.bloc.pris` | « pris » | absente | absente | **0** |
| `horizon.bloc.jeton` | « jeton » | absente | absente | **0** |
| `horizon.bloc.jetons` | « jetons » | absente | absente | **0** |

Les 13 autres `Lib(...)` sont servies ; les **6** clés passées à `Libelle.Gabarit` le sont toutes
(0 repli). `Libelle.De` rend alors le **littéral français** et le compte (`Libelle.cs:77-80`,
`NbReplis++`).

**La stack en retard n'est pas l'explication**, et c'est la vérification qui pouvait renverser ce
défaut : le bundle vient d'un build du 21/12 21:59 alors que le code « jetons » est du 22/12. J'ai
donc relu la table **au HEAD du dépôt back** (`bf085458`, postérieur au build) :
`grep -c "'horizon.bloc.jetons'" services/game-back/src/i18n/string_table.ts` → **0**, idem pour
les 6 autres. **Contrôle positif sur le même fichier** : `horizon.bloc.la_prendre` → **2**
occurrences (EN + FR). Le HEAD porte **26** clés `horizon.bloc.*` distinctes, exactement les 26 que
le bundle sert. Le dernier commit sur la table est `0138fbd9` (21/12), *« feat(horizon L4) : 24 clés
EN+FR… 4 phrases d'écran »* — il a servi les phrases de `Gabarit`, pas les mots de `Lib`.

**Portée joueur** : `neuf / vu / mis de côté / pris` sont **les 4 branches** du résolveur d'état
`PoserLEtiquette` (`:319-322`) — en anglais, l'étiquette de **chaque** carte est en français.
Le 5ᵉ membre de l'enum back, `dismissed`, n'a pas de branche : `default: return PxI(6f)` (`:323`)
n'affiche rien, et c'est **correct** — le flux ne sert jamais un état terminal
(`possibility-horizon-cards.repository.ts:153`).

⚠️ **Ce que je ne peux PAS affirmer, et que j'ai d'abord écrit à tort.** `HorizonScreenController.cs:180`
dit : *« la garde de population (`Tools/garde-population-cles.py`) ne voit que le 1er argument
littéral de `Libelle.Gabarit` »*. J'allais en faire la cause mécanique du défaut. **J'ai ouvert la
garde : son propre en-tête la contredit.** `garde-population-cles.py:18-19` déclare ne pas voir
« les appels `Libelle.Gabarit` à 1er argument **non littéral** » et « les appels de TEXTE
(`Libelle.De`, helpers, `ParValeur`) à argument **non littéral** » — *non littéral*, pas *via `Lib`*.
Et son auto-test exerce exactement notre forme : `:737` `static string Lib(string t) => Libelle.De("sonde", "aide", t);`
puis `:741` `var e = Lib("Litteral direct");`. La garde **devrait** donc voir `Lib("jetons")`.
Pourquoi n'a-t-elle rien dit reste **non établi** (§Non vérifié #5) — je ne lance pas la garde.
*Une justification écrite dans un commentaire n'est pas une mesure* : le commentaire `:180` est
lui-même à corriger.

### D2 — « 02/5 » : le dénominateur n'est pas le nombre de cartes

Compté sur la maquette, cadre par cadre (`class="ct"` par cadre, et le compteur `À PORTÉE`) :

| cadre | cartes dessinées | compteur « à portée » |
|---|---|---|
| 113 | **4** | `02` **/5** |
| 114 | **5** | `02` **/5** |
| 115 | **3** | `02` **/5** |
| 116 | **3** | `02` **/5** |
| 117 (vide) | **0** | `00` **/0** |
| 118 | **0** (aucune liste) | `02` **/5** |

Le dénominateur vaut **5 dans les 5 cadres non vides**, que la liste en porte 3, 4 ou 5 — il ne
suit donc **pas** le nombre de cartes. Le numérateur non plus : `02` avec 3 cartes comme avec 5.
5 est la valeur de `meta.horizon_feed_capacity` (**défaut 5**, plage 3..10,
`meta-progression-tunables.ts:345-348`).

Le front, lui : `MajCompteur(0, aPortee, cartes.Length, Lib("À PORTÉE"))` (`:156`) — le dénominateur
est **le nombre de cartes servies**. Sur les cadres ci-dessus il dirait `/4`, `/5`, `/3`, `/3`.

Et la capacité n'est projetée par **aucune** route joueur : `grep -rn 'horizonFeedCapacity'` hors
specs rend **3** sites — la définition du tunable (`:345`), son usage au surfaçage
(`horizon-card-surfacing.service.ts:120`) et **1** exposant, `budgets-horizon-test.controller.ts:209`,
un contrôleur `_test`. ⇒ aujourd'hui l'écran ne peut pas dire ce que la maquette dit. **Lot L4.**

---

## Écarts à consigner (ni défaut front, ni lot back)

| # | information | B | M | F | pourquoi ce n'est pas un défaut front |
|---|---|---|---|---|---|
| E1 | **2 conditions** par carte | ● (≤ **1**) | ● (2) | ● (tout ce qui est servi) | `meta.visible_predicates_shown` vaut **1** par défaut (plage 0..3, `meta-progression-tunables.ts:357-360`). Le front rend tout ce qu'il reçoit (`:291`) ; c'est la **maquette** qui dessine un état n'existant que sous override. |
| E2 | la marque « × » sur une condition **non tenue** (`.cnd6 span.ko::before{content:"×"}`) | – | ● (4 ×) | – | `selectVisiblePredicates` **filtre** `c.satisfied` avant de classer (`horizon-feed.service.ts:108`) : une condition perdue n'est jamais projetée. Le front le consigne (`:295-296`). **Indessinable aujourd'hui** → lot L3. |

---

## Écarts ASSUMÉS du dossier — re-vérifiés (je ne les recopie pas)

| écart annoncé | vérifié ? | la mesure |
|---|---|---|
| `capability.x` jamais montrée | **confirmé** | `grep -c '\.capability_key\b' HorizonScreenController.cs` → **0**. Déclarée (`HorizonDtos.cs:35`), reçue, jetée. La maquette la dessine (`.ct .cle`, cadre 113 ; lisible sur la planche). |
| « La prendre » sans prix | **confirmé** | `:440-442` : libellé `Lib("La prendre")` + `FontStyles.UpperCase`, aucun `cout` dans le pied. La planche dit « PRENDRE — 3 JETONS ». |
| bloc « Palier 2…5 » retiré | **confirmé** | aucun des cadres 113-118 ne dessine de palier ; aucun `MajPanneau` de palier dans le contrôleur. |
| panneau « Ce qui s'ouvre, et pourquoi » en plus | **confirmé** | `:182-183`, clé `horizon.bloc.ce_qui_s_ouvre_et_pourquoi`, **servie**. |
| « Déjà prises » affiche « — » | **confirmé, et c'est la bonne option** | `:158` `MajCompteur(1, -1, -1, …)` → `"—"` (`:650`). Le flux ne sert que le non-terminal (`repository.ts:153`) : « 00 » serait un faux. ⇒ lot **L2**. |
| le prix sur la carte, « N jetons » | **confirmé, et ratifié** — mais il reste **une question de grandeur** | voir ci-dessous |

### Le prix « N jetons » — ce que j'ai vérifié, et ce que je ne tranche pas

**Je ne le classe pas en défaut.** Le dossier porte la décision **f2 du 22/12** (« *le prix est sur
la carte (« N jetons »)* »), postérieure aux deux pièces de maquette, et la planche
`reference-1080x2102.png` y est déclarée **fait autorité**. La maquette la **soutient** aussi par
son CSS, que j'ai lu : `.hrz6 .ct .cout` existe, avec `.cout u` pour l'unité (5,6 px, gris
`#8a979c`) et `.cout.non` pour la carte éteinte — c'est-à-dire un élément de prix **et** son unité,
déjà stylés. Le front le rend exactement ainsi (`PoserLePrix`, `:341-358` : chiffre or à 8,6 px,
unité à 65 % en `onSurfaceSecondary`, éteinte si `!affordable`). **Rien à corriger là.**

Trois mesures restent à porter à l'user, et aucune n'est tranchée par la décision f2 :

1. **La grandeur.** La planche montre `3 · 5 · 8 · 12 jetons`. Les valeurs servies sont
   **60 · 68 · 76 · 84** (`capability-catalogue.ts:111,126,141,156`). L'écran dira « 60 jetons ».
2. **Le référent manque à l'écran.** `adoption_cost` se compare à `free_units` d'un budget de
   **100** (`cap: 100`, `free_units: 60`, mesurés) — et `GET /v1/meta/complexity-budget` n'est
   appelé par aucun client de cet écran (`HorizonScreenController` n'instancie que `HorizonClient`,
   `:43,77`). « 60 » s'affiche donc sans son dénominateur. → **question #2**.
3. **Les 2 clés d'unité ne sont pas servies** → c'est **D1**, pas une question de ratification :
   quel que soit le mot retenu, il doit entrer dans `string_table.ts`.

Deux **observations** que je consigne sans en tirer de verdict : `HorizonDtos.cs:22-26` dit encore
l'inverse (« *aucune monnaie… donc l'écran ne l'affiche pas (décision f2, 08/10)* ») et ses ancres
`:226-239` ont dérivé (le vrai site est `:224`) — commentaire à rafraîchir ; et le cadre 118 de la
maquette porte un maillon L2 qui disait « *le chiffre n'est pas affiché* ». Ce cadre est une
**planche de diagnostic d'atelier** et il est **antérieur** à la décision f2 du 22/12 : je le
signale, il ne la contredit pas.

---

## Lots back suggérés (B⁻ dessiné, forme F)

`possibility_horizon_cards` porte **10** colonnes (`information_schema`, mesuré) ; la projection
joueur en porte **9 clés** dont 2 dérivées — **5 colonnes** ne sont portées par aucune projection
joueur : `surfaced_at`, `adopted_at`, `dismissed_at`, `surfaced_predicate_snapshot`,
`deferred_until_game_day`.

| # | colonne / table | maquette | preuve |
|---|---|---|---|
| **L1** | `deferred_until_game_day` (`possibility_horizon_cards`) | – (le front promet « demain » en dur) | mig 0225, `progression_structural.ts:103` ; écrite en `repository.ts:247` (`jour + metaProgressionTunables.horizonDeferGameDays`) ; **0 ligne écrite** en base (`SELECT count(*) … IS NOT NULL` → **0**). Voir question #3. |
| **L2** | `capability_adoptions` (6 colonnes : `player_id, capability_id, adopted_at, card_id, free_units_at_adoption, game_tick`) + `view_status='adopted'` | M04 « 01 DÉJÀ PRISES » **et** M13 la carte `.ct.hs` « PRIS » dans la liste (cadre 114, « Le prête-nom ») | **41 lignes `adopted`** en base, tous joueurs. Aucune route **joueur** ne les lit : `grep -rn '\.listAll('` hors specs rend **1** appelant, `budgets-horizon-admin.controller.ts:305` (BO). `capability-debts` ne les porte pas non plus — sa ligne est `{capability_key, debt_bucket}` (`isostatic-debt.service.ts:420-423`) et son corps mesuré est `{"debts": []}`. Ferme l'écart assumé « — ». |
| **L3** | `satisfied` **par clause** dans `visible_predicates[]` | M10c les « × » | `horizon-feed.service.ts:108` filtre `c.satisfied` ; `:41-43` interdit `threshold`/`actual`, **pas** le booléen `satisfied`. Ferme **E2** sans violer R2.2. |
| **L4** | `meta.horizon_feed_capacity` dans le corps du feed | M03b le « /5 » | **1** exposant actuel : `budgets-horizon-test.controller.ts:209` (`_test`). Ferme **D2**. |

---

## « Passé à côté ? » — pour l'user

| # | clé (route) | ce qu'elle dit au joueur | avis d'usage | intérêt |
|---|---|---|---|---|
| 1 | `decisions_remaining` = **1**, `decisions_this_session_display` = **12** (`GET /v1/meta/pressure`, mesuré) | combien de décisions de structure il lui reste **aujourd'hui** | **utile ici, et urgent** : adopter est une action **gouvernée** — `horizon-adoption.controller.ts:58-59` dit *« a same-session 2nd structural action 409s `STRUCTURAL_CAP_EXHAUSTED` »*, et `:78-80` enveloppe l'appel dans `governor.commit(…, CAPABILITY_ADOPT, …)`. Le panneau de l'écran énonce déjà la contrainte (« *Prendre une carte engage votre décision de structure du jour* », `:195-196`) et cache le chiffre qui la rend lisible. À 0 restante, le joueur clique et se fait refuser. | ★★★★★ |
| 2 | `free_units` = **60**, `cap` = **100** (`GET /v1/meta/complexity-budget`, mesuré) | le budget dans lequel se paie `adoption_cost` | **utile ici** : c'est le **référent** du « 60 jetons ». Sans lui, le prix est un nombre nu. | ★★★★★ |
| 3 | `deferred_until_game_day` (B⁻, **lot L1**) | **quand** la carte reportée revient | **utile ici** : le front promet « *Mise de côté, elle revient demain.* » (`:198`, `:250`) — vrai **au défaut** du tunable, mais `meta.horizon_defer_game_days` va de **1 à 7** (`meta-progression-tunables.ts:363-372`) et l'échéance est **figée à la pose**. Projeter la colonne rendrait la phrase vraie en toutes circonstances. | ★★★★☆ |
| 4 | `delegation_hints[]` (4 entrées mesurées : `category_key` + `would_free`, 8 chacune) | comment **libérer** du budget | utile ici : réponse constructive à une carte éteinte ; l'écran éteint sans dire quoi faire. | ★★★★☆ |
| 5 | `pressure_tier` = 1 (`GET /v1/meta/pressure`) | le palier de pression courant | peut-être : utile surtout couplé à (1). | ★★★☆☆ |
| 6 | `GET /v1/meta/horizon/execution-plans` (+ son POST) | le plan d'exécution d'une capacité prise | pas sur CET écran, mais à ouvrir : la maquette le réclame elle-même (cadre 118, maillon L3). | ★★★☆☆ |
| 7 | `visible_predicates[].predicate_type` (enum fermé, 8 membres) | la **famille** de la condition | marginal ici : une icône par famille. Reçu et jeté (`grep -c '\.predicate_type\b'` → **0**). | ★★☆☆☆ |
| 8 | le verdict d'état du panneau (M16b) | « Vous l'aviez presque » / « Les deux conditions sont tenues » | dérivable de `predicate_regressed` + `affordable`, dessiné aux cadres 114/115, non affiché — **mais le contrat LOT-HORIZON §2 n'est pas dans mon périmètre** : je ne sais pas s'il a tranché « phrase fixe ». §Non vérifié #6. | ★★★☆☆ |
| 9 | `card_id` | — | **pas ici : c'est de la plomberie.** Lu en `:265,438` comme nom d'objet et paramètre des gestes. Correct. | ☆ |

---

## Actions : routes ↔ CTA

| route `@Post` joueur | CTA maquette | CTA front | verdict |
|---|---|---|---|
| `POST /v1/meta/horizon/adopt` (`horizon-adoption.controller.ts:64`, `@HttpCode(200)` `:65`) | « PRENDRE » / « PRENDRE — 3 JETONS » | « LA PRENDRE » (`:440-444`), désactivé **et** éteint si `!affordable` | ✔ — corps vérifié des deux côtés : `AdoptBody { card_id?: unknown }` (`:41-43`) ↔ `PostMetaHorizonAdoptBody { card_id }` (`HorizonDtos.cs:75-78`). Pas de `@Idempotent` sur la route ; le client pose quand même la clé, et l'intercepteur global l'honore (`HorizonClient.cs:129-131`) — cohérent. |
| `POST /v1/meta/horizon-feed/:cardId/defer` (`:64`, `@HttpCode(200)` `:65`) | aucun CTA nommé | « Plus tard » (`:451`), **masqué** si la carte est déjà `deferred` (`:448`) | ✔ — et le masquage est la bonne option : un 2ᵉ report rend 409 (`horizon-feed.service.ts:165-166`). `cardId` dans l'URL, corps vide des deux côtés. |
| `POST /v1/meta/horizon-feed/:cardId/dismiss` (`:78`, `@HttpCode(200)` `:79`) | M15 « écarter une carte est **définitif** » | **aucun** — `grep -rn 'PostMetaHorizonFeedDismiss' Assets/` hors `HorizonClient.cs` → **0 site** | **route sans CTA, et c'est justifié** : les 4 capacités LIVE sont `dismissible: false` (`capability-catalogue.ts:105,120,135,150`) ⇒ tout appel rendrait 409 `CAPABILITY_NOT_DISMISSIBLE` (`horizon-feed.service.ts:179-183`). Câbler le geste serait câbler un refus garanti. **Le trou se garde.** `HorizonClient.cs:126-128` porte déjà sa mesure (« *non exercée… écrite d'après son contrôleur, pas d'après un appel réussi* ») ; ce qui lui manque est la **raison** et sa péremption — nulle part il n'est écrit que les 4 LIVE sont `dismissible:false`, ni « à relier le jour où une capacité le devient ». |
| `POST /v1/meta/horizon/advance-tier` (`horizon-tier-advancement.controller.ts:59`) | – | – | route sans CTA — maillon **L4** du cadre 118 (« *une route de plus, jamais reliée à un geste joueur* »). |
| `POST /v1/meta/graduation`, `/recall`, `/benchmark/reanchor`, `/horizon/execution-plans` | – | – | hors écran ; listées pour le compte. |

**Garde de propriété (IDOR) — vérifiée, rien à signaler.** Les trois écritures du domaine sont
scopées par `player_id`, lui-même **résolu depuis le JWT** et jamais depuis le corps
(`resolvePlayerId(req.account!.account_id)`, `horizon-feed.controller.ts:52,68,82` + le résolveur
`:89` ; `horizon-adoption.controller.ts:74` + `:97`) : `deferCard` (`repository.ts:251`),
`dismissCard` via `findOwnedCard` (`horizon-feed.service.ts:173-176`), `claimForAdoption`
(`repository.ts:307,316`, avec `SELECT … FOR UPDATE`). Le `cardId` passe par `UuidParam`. Aucune
méthode de service sans garde de propriété n'est branchée sur une route joueur.

---

## Table de couverture complète

### Partie B — les 12 clés de `GET /v1/meta/horizon-feed`

⚠️ **Les 11 clés de carte portent `DÉDUIT`** — raison et dimensionnement en §Non vérifié #1.
Sources : interface `HorizonFeedCardView` (`horizon-feed.service.ts:75-85`, 9 champs en `:76-84`)
+ `VisiblePredicateView` (`:65-68`), épinglées par
`tests/e2e/meta_progression/horizon_feed_lifecycle.spec.ts:329-336,595-606` et
`visible_predicates_selection.spec.ts:274-283,349-353`.

| # | clé | B | M | F | statut | classe |
|---|---|---|---|---|---|---|
| 1 | `cards` (liste) — **MESURÉ**, `{"cards": []}` | ● | ● la pile | ● `:128-130,161` | affichée comme dessinée | ✔ |
| 2 | `cards[].card_id` (id opaque, uuid) | ● | – | ● LOGIQUE `:265,438` | disponible, ni dessinée ni affichée | **question #9** |
| 3 | `cards[].capability_key` (enum fermé, 4 LIVE) | ● | ● `.ct .cle` | – (**0 usage**) | dessinée, disponible, non affichée | **ASSUMÉ re-vérifié** |
| 4 | `cards[].name_i18n_key` (4 clés servies) | ● | ● le nom + `.pann i` | ● RENDU `:281` (titre) **et** `:175` (surtitre du panneau, via `NomServi`) | ✔ | ✔ |
| 5 | `cards[].desc_i18n_key` (4 servies) | ● | – | ● RENDU `:288-289` | **affichée sans être dessinée** | à faire ratifier |
| 6 | `cards[].view_status` (enum 5 ; feed : 3 non terminaux) | ● | ● `.etiq` | ● RENDU `:285,314-325` + LOGIQUE `:136,197,407,448` | ✔ **mais les 4 libellés en repli FR** | **D1** |
| 7 | `cards[].adoption_cost` (compteur ; {60,68,76,84}) | ● | ● `.cout` « 3 jetons » | ● RENDU `:286,341-358` | ✔ — l'**unité** en repli (D1), la **grandeur** en question #2 | ✔ |
| 8 | `cards[].affordable` (booléen) | ● | ● `.ct.non` éteinte | ● RENDU `:284,347` + LOGIQUE `:138,443-444` | ✔ | ✔ |
| 9 | `cards[].predicate_regressed` (booléen) | ● | ● `.ct.recule` + `.recul` | ● RENDU `:270,303-307` + LOGIQUE `:137` | ✔ | ✔ |
| 10 | `cards[].visible_predicates` (liste, cardinal ≤ 1) | ● | ● 2 conditions | ● RENDU `:291-300` | ✔ sur le contenu ; cardinal → **E1** | ✔ / E1 |
| 11 | `…[].predicate_type` (enum fermé 8 membres) | ● | – | – (**0 usage**) | disponible, ni dessinée ni affichée | **question #7** |
| 12 | `…[].desc_i18n_key` (12 clés servies) | ● | ● le texte de la condition | ● RENDU `:293-299` | ✔ | ✔ |

### Partie M — les 11 éléments de maquette non appariés à une clé B

| # | élément | B | M | F | statut |
|---|---|---|---|---|---|
| 13 | M01 titre d'enseigne « L'horizon » | – | ● | ● `:726` (clé **servie**) | libellé d'écran — pas une donnée |
| 14 | M02 sous-titre « ce qui s'ouvre, et à quel prix » | – | ● | ● `:155` (clé **non servie**) | **D1** |
| 15 | M03b dénominateur « /5 » = capacité du flux | – | ● | ● `:156` (= `cartes.Length`) | **D2** → lot L4 |
| 16 | M04 valeur du compteur « DÉJÀ PRISES » | **B⁻** | ● « 01 » | – (« — ») | **forme F → lot L2** |
| 17 | M09b l'**unité** du prix, « jetons » | – | ● | ● `:344-345` (clé **non servie**) | **D1** ; le mot lui-même est ratifié (f2 22/12) |
| 18 | M10c la marque « × » d'une condition non tenue | – | ● | – | **E2** → lot L3 |
| 19 | M12b `.ct.pris` : la carte **sélectionnée** (bord or + halo, cadres 114/115) | – | ● | – | dessinée, non affichée : le front n'a que **2** états de cadre (`:270`, `Recule` ou `Carte`) — **écart consigné ici** |
| 20 | M13 `.ct.hs` : une carte **« PRIS »** dans la liste | **B⁻** | ● cadre 114 | – | **forme F → lot L2** |
| 21 | M15 note « écarter une carte est définitif » | (route) | ● | – | §Actions — trou justifié |
| 22 | M16b verdict d'état du panneau | ● dérivable | ● cadres 114/115 | – (phrases **fixes**, `:182-198`) | **question #8** (contrat hors périmètre) |
| 23 | M17 l'état vide (2 phrases) | – | ● cadre 117 | ● `:167-170,239-258` (clés **servies**) | ✔ |

### Partie F — les 2 rendus sans source

| # | rendu | B | M | F | statut |
|---|---|---|---|---|---|
| 24 | les 3 textes du chemin d'erreur réseau | – | – | ● `:378,389-393` littéraux **nus** | **trou honnêtement documenté** (`:163` « le chemin d'erreur garde les siens, **TD-1411** ») — à garder, pas à masquer |
| 25 | les 2 phrases de gestes du panneau | – | – | ● `:195-198` (clés **servies**) | **ASSUMÉ** — contrat LOT-HORIZON §2 |

### Contrôle d'arithmétique (obligatoire)

```
|clés B|                   = 12   (lignes 1-12)
|éléments M non appariés|  = 11   (lignes 13-23)
|rendus F sans source|     =  2   (lignes 24-25)
                           ----
somme                      = 25   =  nombre de lignes de la table  ✔
```

---

## Annexes

### 1. Routes du domaine — compte

**16 routes joueur** (`@UseGuards(JwtAuthGuard)`) dans `services/game-back/src/meta_progression/`,
contrôleurs `_test`/`_admin` exclus — **8 GET, 8 POST**, comptées par script, pas lues au terminal :

```
GET  /v1/meta/benchmark                     benchmark-drift.controller.ts:69
POST /v1/meta/benchmark/reanchor            benchmark-drift.controller.ts:83
GET  /v1/meta/capability-debts              capability-debts.controller.ts:46
GET  /v1/meta/complexity-budget             complexity-budget.controller.ts:45
POST /v1/meta/horizon/execution-plans       execution-plan.controller.ts:55
GET  /v1/meta/horizon/execution-plans       execution-plan.controller.ts:83
POST /v1/meta/horizon/adopt                 horizon-adoption.controller.ts:64
GET  /v1/meta/horizon-feed                  horizon-feed.controller.ts:49
POST /v1/meta/horizon-feed/:cardId/defer    horizon-feed.controller.ts:64
POST /v1/meta/horizon-feed/:cardId/dismiss  horizon-feed.controller.ts:78
POST /v1/meta/horizon/advance-tier          horizon-tier-advancement.controller.ts:59
GET  /v1/meta/task-categories               meta-progression.controller.ts:90
POST /v1/meta/graduation                    meta-progression.controller.ts:110
POST /v1/meta/recall                        meta-progression.controller.ts:153
GET  /v1/meta/recall-preview/:categoryId     meta-progression.controller.ts:184
GET  /v1/meta/pressure                      pressure-tier.controller.ts:48
```

**Complément au-delà des modules nommés.** `grep -rln -i 'horizon' --include='*.controller.ts'`
rend **19** fichiers ; `grep -rln -iE 'adoption|capabilit'` en rend **12**. J'ai **ouvert les 11
hits hors `meta_progression`** et relevé la ligne qui déclenche chaque hit :

| fichier | ce que le mot y fait |
|---|---|
| `operational/forensic/forensic-admin.controller.ts:149` | « dark **horizon** » — un terme de χ² forensique |
| `operational/conflict/combat/engagements.controller.ts:32` | cite `horizon-feed.controller.ts` comme **précédent** de forme de route |
| `operational/insurance/insurance-test.controller.ts:655,2688` | « poison **horizon** » — un horizon temporel |
| `citysim/district_interior/player-buildings.controller.ts:10` | cite l'en-tête de `horizon-feed.controller.ts` (REUSE) |
| `onboarding/tutorial-overlay.controller.ts:14,16,182,236` | cite `horizon-feed.controller.ts` comme précédent (route + `resolvePlayerId`) |
| `core_loops/core-loops-test.controller.ts:309,372,461` | `exceptionAgedOutHorizonHours`, `cueStackStaleExecutingHorizonHours` — des tunables de durée |
| `operational/lieutenant/lieutenant.controller.ts:371` | `succession_horizon` — un champ de lieutenant |
| `economy/iap/iap-economy-admin.controller.ts:36` | « zero egress **capability** » — prose |
| `operational/forensic/forensic-test.controller.ts:1785,1856` | « BOOKKEEPER **capability** » — un archétype |
| `operational/distribution/distribution-test.controller.ts:4487,5950` | « **capability**-unlock » d'un véhicule ; « Adoption » dans une liste de services cités |
| `operational/real_estate/real-estate.controller.ts:59` | « cold-storage **capability** » d'un bâtiment |

⇒ **0** route de ce flux hors `meta_progression`.

**Partir du client** : `HorizonScreenController` n'instancie qu'un client (`HorizonClient`, `:43,77`) ;
`HorizonClient.cs:12-15` déclare **4** URL, toutes dans la liste ci-dessus. Les deux listes se
recouvrent exactement sur l'écran. **L'écart est l'information** : l'écran lit **1** des 8 GET du
domaine — les 7 autres nourrissent « passé à côté ? ».

**Règle de périmètre de `|B|`**, écrite avant de compter : entrent dans `|B|` les clés de la route
de **lecture** que le client de l'écran appelle, `GET /v1/meta/horizon-feed`. Les autres GET du
domaine ne sont pas des clés « disponibles sur cet écran » (rien ne les y apporte) : elles sont
comptées comme **questions**, jamais comme lignes de couverture.

### 2. Corps réels — `mesures/` + commandes

`mesures/commandes.sh` porte chaque commande **et** sa sortie. Corps conservés :
`meta-horizon-feed.json`, `complexity-budget.json`, `capability-debts.json`, `meta-pressure.json`,
`meta-benchmark.json`, `meta-task-categories.json`, `meta-horizon-execution-plans.json`,
`i18n-bundle-en.json`, `i18n-bundle-fr.json`.
Aucun jeton, callsign, e-mail ni `player_id` n'y figure (`grep -rl` sur les trois valeurs →
0 fichier). `exceptions-queue.json` a été **retiré** (hors domaine, porteur d'identifiants
d'entités) ; son compte est recopié dans `commandes.sh`, le corps n'a pas été maquillé.

### 3. Valeurs possibles par clé, avec la contrainte source

| clé | domaine | contrainte lue à la source |
|---|---|---|
| `view_status` | `unseen · seen · deferred · adopted · dismissed` | pgEnum 5 membres, `progression_structural.ts:89` ; le feed n'en sert que **3** (`repository.ts:153`, `NON_TERMINAL_VIEW_STATUSES`) |
| `capability_key` | `VOCAB_TIER_3 · _4 · _5 · _6` (LIVE) | `capability-catalogue.ts:103,118,133,148` (`live: true` en `:104,119,134,149`) ; 3 entrées non-LIVE (`:165,177,189`, `live: false`) ne surfacent jamais |
| `adoption_cost` | `60 · 68 · 76 · 84` | `freeUnitsRequired`, `capability-catalogue.ts:111,126,141,156` |
| `affordable` | booléen | `freeUnits >= required`, `horizon-feed.service.ts:224` ; `free_units` mesuré = **60**, `cap` = **100** ⇒ sur compte frais, `VOCAB_TIER_3` serait abordable (60 ≥ 60) et les 3 autres non |
| `predicate_regressed` | booléen | `horizon-card-surfacing.service.ts:133-137`, posé/levé au `session/open` |
| `predicate_type` | 8 membres (6 implémentés + 2 `reservedThrows` en `:183-184`) | `predicate-evaluators.ts:52-60` |
| `name/desc_i18n_key` | `capability.<k>.name` / `.desc` / `.predicate.<t>` | `capability-i18n-keys.ts` ; **20 clés servies**, mesurées |
| `cardinal(visible_predicates)` | 0..3, **défaut 1** | `meta-progression-tunables.ts:357-360` |
| capacité du flux | 3..10, **défaut 5** | `meta-progression-tunables.ts:345-348` — **non projetée** |
| délai de report | 1..7 jours, **défaut 1** | `meta-progression-tunables.ts:363-372` — **non projeté** |

### 4. Inventaire M (Mxx → représente)

Cadres **113-118** (compte 0-based des `class="cadre"` ; le fichier en porte **177**).
**Contrôle positif** : `cadre[113]` porte `class="etiquette">L'horizon — ce qui s'ouvre` et le
commentaire `<!-- L'HORIZON (screen_c6) · généré par generateur-horizon.py -->`.

| id | élément | représente |
|---|---|---|
| M01 | enseigne `b` « L'horizon » | titre d'écran |
| M02 | enseigne `i` | sous-titre, **variable par cadre** (113 « ce qui s'ouvre, et à quel prix », 114 « ce qui s'est refermé », 115 « prendre le second couteau », 117 « rien à l'horizon ») |
| M03a/b | `02` **/5** « À PORTÉE » | cartes abordables **sur la capacité** du flux |
| M04 | `01` « DÉJÀ PRISES » | capacités adoptées |
| M05 | `01` « ONT RECULÉ » | cartes dont les conditions ont reculé |
| M06 | `.tt6 b` « Le second couteau » | nom de fiction de la capacité |
| M07 | `.ct .cle` `capability.lieutenant_second` | la clé technique |
| M08 | `.etiq` NEUF / VU / MIS DE CÔTÉ / PRIS | état de la carte |
| M09a/b | `.cout` `3` + `u` **jetons** | coût, **et son unité** |
| M10a/b/c | `.cnd6 span` ×2, texte, `span.ko::before{content:"×"}` | conditions : leur **nombre**, leur **texte**, leur **satisfaction** |
| M11 | `.ct.recule` (bord `#ff5a4d`) + `.recul` | « C'était à portée. Ça s'est éloigné. » |
| M12a | `.ct.non` (titre `#7a838d`) | carte **non abordable** |
| M12b | `.ct.pris` (bord `#b08d3e` + `box-shadow`) | carte **sélectionnée** (le geste porte sur elle) |
| M13 | `.ct.hs` (`opacity:.46`) + `.etiq` PRIS | une capacité **déjà prise**, dans la liste |
| M14 | `.cta6` « PRENDRE » / « PRENDRE — 3 JETONS » | le geste d'adoption, **et son prix** |
| M15 | `.note6` « écarter une carte est **définitif** » | l'avertissement du geste `dismiss` |
| M16a/b/c | `.pann` `i` surtitre · `b` verdict · `small` explication | le panneau, **dont un verdict qui varie avec l'état** |
| M17 | `.rien` ×2 lignes | l'état vide et sa raison |
| M18 | compteurs `00/0 · 00 · 00` | l'état vide, côté compteurs |
| M19 | barre `ARGENT / CHALEUR / JOUR 12` | **hors périmètre** : chrome d'application commun, hors du panneau `.hrz6` |

Cadre **116** (« Sans les textes — l'écran tel qu'il s'affiche aujourd'hui ») et cadre **118**
(« Ce qui manque encore », maillons L1-L4) sont des planches de **diagnostic d'atelier**, écrites
pour l'équipe : elles ne décrivent pas un état joueur, et elles sont antérieures à la décision f2
du 22/12. Je les lis comme **sources d'intention**, jamais comme M, et jamais contre une décision
plus récente.

### 5. Inventaire F (champ → sites → classe)

Comptes par `grep -c '\.<champ>\b'` sur `HorizonScreenController.cs` (**1008** lignes) ;
contrôle positif/négatif : `\.capability_zzz\b` → **0**.

| champ | usages | sites | classe |
|---|---|---|---|
| `cards` | 2 | `:128,129` | LOGIQUE |
| `card_id` | 2 | `:265` (nom d'objet), `:438` (paramètre des gestes) | LOGIQUE |
| `capability_key` | **0** | — | **IGNORÉ** |
| `name_i18n_key` | 2 | `:205,206` (via `NomServi`, appelé `:175,281`) | **RENDU** ×2 (titre de carte, surtitre du panneau) |
| `desc_i18n_key` (carte) | 2 | `:209,210` (via `DescServie`, appelé `:288`) | **RENDU** |
| `desc_i18n_key` (prédicat) | 2 | `:213,214` (via `PredicatServi`, appelé `:293`) | **RENDU** |
| `view_status` | 5 | `:136,197,285,407,448` | **RENDU** (`:285`→`PoserLEtiquette`) + LOGIQUE ×4 |
| `adoption_cost` | 1 | `:286` → `PoserLePrix:341-358` | **RENDU** |
| `affordable` | 4 | `:138,284,286,439` (+ `:443,444`) | **RENDU** (couleur) + LOGIQUE (compteur, bouton) |
| `predicate_regressed` | 3 | `:137,270,303` | **RENDU** (bord + phrase) + LOGIQUE (compteur) |
| `visible_predicates` | 1 | `:291` | **RENDU** (boucle) |
| `predicate_type` | **0** | — | **IGNORÉ** |

**Affiché sans venir d'un champ** : `:155` sous-titre · `:156` dénominateur `cartes.Length` ·
`:158` « — » de DÉJÀ PRISES · `:182-198` les 3 phrases de contrat · `:250-251` la suite de l'état
vide · `:344-345` l'unité du prix · `:306` la phrase de recul (clé servie) · `:378,389-393` les
textes d'erreur (littéraux nus, TD-1411) · `:319-322` les 4 mots d'état.

### 6. Ce que je n'ai pas pu vérifier

1. **Le corps d'une carte réelle — la limite principale de ce rapport.**
   `GET /v1/meta/horizon-feed` rend **`{"cards": []}`** sur compte frais, deux fois de suite.
   Les cartes ne naissent qu'au `session/open` (`HorizonCardSurfacingService:97-99`) et seulement si
   **toutes** les clauses d'une capacité sont vraies (`:145-147`). Or `VOCAB_TIER_3`, la première
   marche, exige `CURRENT_VOCAB_TIER_IS = 2` (`capability-catalogue.ts:107`) et le compte frais est
   à **`rule_vocabulary_tier = 1`** (`SELECT`, mesuré). Le passage 1→2 demande K signaux distincts
   **et** N exceptions résolues (`progression.service.ts:30-34`), puis T3 en exige **15** de plus
   (`EXCEPTIONS_HANDLED_MIN`) et **5** sessions fermées. La file d'un compte frais contient
   **1** exception (`onboarding.preseed_exception.card`, mesuré) et les exceptions sont produites
   par des **ticks**, pas par une route joueur (`exceptions.controller.ts` n'offre que
   `queue` `:69`, `escalations` `:87`, `:id/resolve` `:112`).
   ⇒ **Dans les bornes du dossier**, le feed est **structurellement invide**. Les 11 clés de carte
   portent donc **DÉDUIT** — depuis l'interface **et** depuis les deux specs E2E, qui les épinglent
   nommément (y compris `adoption_cost = 60` et `affordable = true` pour un joueur frais).
   **La mesure qui trancherait** : rejouer `horizon_feed_lifecycle.spec.ts` et capturer le corps de
   son premier GET — hors bornes ici (il écrit en base).
2. **`GET /v1/meta/horizon/execution-plans` → 422 `VALIDATION_FAILED`** sans paramètre. Ses `@Query`
   obligatoires n'ont pas été cherchés : la route n'est pas appelée par cet écran. Clés inconnues.
3. **Les trois `@Post` du domaine non exercés** (`adopt`, `defer`, `dismiss`) : sans carte, aucun
   `cardId`. Leurs réponses sont `{card_id, view_status}` **d'après le contrôleur**
   (`horizon-feed.controller.ts:67,81`) — sans effet pratique : le client n'en consomme aucun champ
   et recharge le flux (`HorizonDtos.cs:65-67,86-88,107-109`), ce qui est la bonne option.
4. **`deferred_until_game_day` n'a jamais été écrit** : `count(*) … IS NOT NULL` → **0** sur toute
   la base. Le comportement de L1 / question #3 est lu **au code**, jamais observé.
5. **Pourquoi `Tools/garde-population-cles.py` n'a pas signalé les 7 clés de D1.** J'ai ouvert la
   garde et son auto-test (`:737,741`) montre qu'elle résout `Lib("littéral")` via un helper ; elle
   devrait donc les voir. Je **ne l'ai pas lancée** (ce n'est pas mon rôle) et je ne sais pas si
   elle n'est pas câblée sur cet écran, si elle signale sans bloquer, ou si les clés sont
   « demandées » sans être encore servies. **La mesure qui trancherait** : la lancer sur cet écran
   et lire son code de sortie — à faire par qui corrigera D1, pas par le juge.
6. **Le contrat LOT-HORIZON §1/§2** n'est pas dans mon périmètre de lecture : j'en constate les
   effets (`:182-198`, 4 phrases à clés fixées) sans pouvoir vérifier ce qu'il a tranché. Deux
   lignes en dépendent et restent des **questions** : le verdict variable du panneau (#8) et la clé
   `capability_key` jamais montrée. Un mot de l'user les referme.
7. **Le rendu réel des 7 replis i18n** : je mesure l'**absence des clés** dans le bundle **et** dans
   `string_table.ts` au HEAD, plus le **contrat** de `Libelle.De` (`:77-80`) — pas des pixels.
   Unity n'a pas été lancé (borne). **La mesure qui trancherait** : un run avec le bundle réel et
   une garde à `Libelle.NbReplis == 0` ; le compteur existe déjà (`Libelle.cs:74-79`), aucune garde
   ne l'exige sur cet écran.
8. **Ce que ce rapport a corrigé après coup, et qu'il faut savoir.** Une première rédaction
   classait en défauts (a) l'unité « jetons » « que personne n'a ratifiée » — **faux** : la décision
   f2 du 22/12 est dans le dossier et elle est postérieure aux deux pièces de maquette ; (b)
   « elle revient demain » — c'est une chaîne **servie** et vraie au défaut, donc une question
   (#3) et un lot (L1), pas un défaut ; et (c) affirmait avoir ouvert 11 contrôleurs qui ne
   l'avaient pas été (ils le sont maintenant : Annexe 1). Les deux défauts restants, D1 et D2,
   sont ceux qui ont survécu à une contre-mesure explicite.
