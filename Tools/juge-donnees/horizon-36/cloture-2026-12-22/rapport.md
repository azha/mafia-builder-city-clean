# Juge données ⊥ — ㊱ L'horizon des possibles — clôture — 2026-12-22

> Contexte vierge. Je n'ai ni dessiné la maquette ni construit l'écran. Je n'ai lu ni les notes
> d'implémentation ni aucun rapport de juge (visuel ou données) de cet écran.

## Les trois SHA — lus, pas supposés

| | SHA | comment vérifié |
|---|---|---|
| **pile back** | `64537793ca928205ab61b50e3226110b6f21e243` | `response_meta.server_build_ref.git_sha` dans **chaque** corps relevé (mesures/) — c'est bien le SHA annoncé par le dossier |
| **dépôt back** | `HEAD = c438db5cfa166026b2f808da5326c962b8597706` | `64537793` en est ancêtre (`git merge-base --is-ancestor` = 0) et `git diff --name-only 64537793..HEAD` rend **1** fichier, `CLAUDE.md` ⇒ les sources back lues dans l'arbre de travail SONT celles de la pile |
| **front jugé** | **`f009b6ee5feb20c9c60739dc656e5953144943a6`** | `git rev-parse HEAD`. ⚠️ **le dossier annonce `176475ed`** et les captures sont nommées `c176475ed`. `git status --porcelain -- Assets/Scripts/Operational/Horizon` est vide (rien de non commité) |

**Ce qui diffère entre `176475ed` et le code jugé** (`git diff 176475ed..HEAD -- Assets/Scripts/Operational/Horizon/`, 1 fichier, 1 hunk) : la seule ligne de code modifiée est `HorizonScreenController.cs:168`, le sous-titre quand il y a des cartes — `Lib("ce qui manque encore")` → `Lib("ce qui s'ouvre, et à quel prix")`. Les deux autres fichiers du diff sont la dette datée et un TSV de garde.
⇒ **Tous les constats de ce rapport tiennent aux DEUX SHA**, sauf le constat 25 du tableau de couverture (le sous-titre), qui ne vaut qu'à `f009b6ee`, et la capture J03, qui ne montre plus le sous-titre de l'écran jugé (annexe 6.6).

---

## Verdict

**NON APPROUVÉ en l'état** — **3 défauts de classe A** : l'écran affiche au joueur trois choses que
le serveur contredit (un compteur figé à zéro présenté comme une mesure, une puce « × » posée sur des
conditions que le serveur certifie REMPLIES, et « Rien ne s'ouvre pour l'instant. » juste après un
report réussi). Viennent ensuite **5 défauts de classe B** et **1 de classe C**, listés pour l'user,
qui tranche.

Classement : **A** = le joueur lit quelque chose de FAUX · **B** = une information disponible et/ou
dessinée que le joueur ne voit pas · **C** = nuance, consignée sans correctif ni tour de juge.

**Deux de ces défauts ne se referment pas côté client** : D1 et D2 demandent chacun un lot back
(L-F1, L-F2) — sans eux, le compteur « DÉJÀ PRISES » ne peut qu'être `00` et la puce « × » ne peut
qu'être fausse ou disparaître.

## En une phrase

Des **23 clés** que les routes joueur du domaine rendent, l'écran en affiche **6 sans réserve**,
**7 sous réserve ou partiellement** et **10 jamais** (dont 2 écarts assumés ratifiés) ; **9 défauts**
(3 A, 5 B, 1 C) ; **9 questions « passé à côté ? »** ; **2 lots back de forme F**.

⚠️ **Le corps d'une carte n'a PAS pu être mesuré non vide.** `GET /v1/meta/horizon-feed` rend
`cards: []` sur compte neuf, avant ET après `POST /v1/session/open` (mesures/horizon-feed.json). Le
surfaçage exige les 3 prédicats de `VOCAB_TIER_3` : `CURRENT_VOCAB_TIER_IS ≥ 2`,
`EXCEPTIONS_HANDLED_MIN ≥ 15`, `SESSIONS_CLOSED_MIN ≥ 5` (`capability-catalogue.ts:107-109`). Le
palier 1 → 2 **est** atteignable par une route joueur — mais par l'entonnoir d'exceptions, pas par le
domaine d'ici : `ProgressionService.onResolution` (`progression/progression.service.ts:19-35`, « the
Tier 1→2 writer — the dual gate ») est appelé « once per successful resolve by ExceptionsService »
(`:2`) et écrit via `progression.repository.ts:62-67`. Il faut donc K signaux distincts enseignés
**et** N exceptions traitées, puis 15 exceptions traitées et 5 séances closes — une partie entière,
hors du temps et des bornes de ce dossier.
⇒ **Les 9 clés d'une carte et les 2 d'un prédicat sont DÉDUITES**, de l'interface
`HorizonFeedCardView` (`horizon-feed.service.ts:75-85`) ET des assertions champ par champ de
`tests/e2e/meta_progression/horizon_feed_lifecycle.spec.ts:596-607`. Chaque constat qui en dépend
porte **DÉDUIT**.

---

## Défauts

Ordonnés par classe (A, puis B, puis C) ; les identifiants suivent l'ordre de découverte.

| # | classe | mesuré ? | information | B | M | F | preuve (fichier:ligne / mesure) |
|---|---|---|---|---|---|---|---|
| **D1** | **A** | **DÉDUIT** | « DÉJÀ PRISES » est figé à `00` et présenté comme une mesure | ● | ● | ● faux | **Le flux ne peut servir que `view_status = 'seen'`** : le `SELECT` filtre sur `NON_TERMINAL_VIEW_STATUSES = ['unseen','seen','deferred']` (`possibility-horizon-cards.repository.ts:53`, appliqué `:153`) — donc jamais `adopted` ni `dismissed` — et l'`UPDATE` de la **même transaction** promeut `unseen` → `seen` **avant** le `SELECT` (`:138-146`), ce que la spec E2E confirme : « response already shows seen (post-transition) » (`horizon_feed_lifecycle.spec.ts:599`). Côté front : `HorizonScreenController.cs:149` `if (c.view_status == "adopted") prises++;` puis `:170` `MajCompteur(1, prises, -1, Lib("DÉJÀ PRISES"))` ⇒ **`00` pour toujours**, jamais `—`. Or `MajCompteur` documente lui-même la distinction (`:782-784`) : « Un « 0 » dirait « mesuré à zéro », un tiret dit « pas de source » ». Rendu réel : `00 | DÉJÀ PRISES` sur J03 (1 carte servie) **et** sur J05 (`journal.tsv`). La maquette, elle, le fait compter : `prises = sum(1 for c in cs if c['etat'] == 'adopted')` (`generateur-horizon.py:138`) sur des cartes que le cadre canon retire exprès de la liste (`:158-159` « déjà prise : elle n'est plus un horizon, **le compteur la porte** ») ⇒ voir **lot back L-F1**. |
| **D2** | **A** | **DÉDUIT** | la puce « × » est posée sur des conditions que le serveur certifie **REMPLIES** | ● | ● | ● **inversé** | Le back ne projette que les clauses `satisfied: true` : `selectVisiblePredicates` → `.filter((c) => c.satisfied)` (`horizon-feed.service.ts:108`), et son en-tête `:44-48` « Only clauses CURRENTLY `satisfied:true` are ever candidates (a regressed clause is excluded, never shown as true) ». Contrôle positif indépendant du mien : `visible_predicates_selection.spec.ts:507` « the regressed clause is NEVER rendered as a "why" reason ». Côté front : `HorizonScreenController.cs:314` `string puce = c.predicate_regressed ? "×  " : "·  ";` ⇒ sur une carte qui a reculé, **toutes** les conditions affichées — donc toutes encore vraies — reçoivent la puce que la maquette réserve à l'inverse : `'' if ok else 'ko'` (`generateur-horizon.py:127`) et `.hrz6 .ct .cnd6 span.ko::before{content:"×";color:#ff5a4d}`. Le texte servi aggrave : `capability.vocab_tier_3.predicate.exceptions_handled_min` = « Vous avez traité assez d'exceptions. » (mesuré dans le bundle) rendu « **×**  Vous avez traité assez d'exceptions. » Le commentaire d'à côté (`:312-313`) croit l'inverse : « une condition qui a reculé se lit aussi sans distinguer les teintes » — **la condition affichée n'a pas reculé, c'est la carte**. |
| **D3** | **A** | **DÉDUIT** | après « Plus tard », le joueur lit « Rien ne s'ouvre pour l'instant. » | ● | ● | ● trompeur | `deferCard` écrit `deferred_until_game_day = jour + meta.horizon_defer_game_days` (`possibility-horizon-cards.repository.ts:247`), minimum **1** (`meta-progression-tunables.ts:109`, défaut 1 `:369-372`) ; la carte reportée est donc **absente** du flux jusqu'à échéance (`:154-160`, et la prose `:122-123` : « soit promue (donc `seen`, donc servie), soit à échéance FUTURE (donc exclue) — **pas de troisième branche** »). Le geste réussi déclenche `yield return Charger()` (`HorizonScreenController.cs:691`) ⇒ `AppliquerEtat` prend la branche `cartes.Length == 0` et pose « Rien ne s'ouvre pour l'instant. » / « L'horizon se remplit en jouant. » (`:271`) sous « pourquoi c'est vide » (`:195-197`). La seule phrase qui dirait ce qui vient d'arriver — « Mise de côté, elle revient demain. » — n'est affichée qu'**avant** le geste (`:221`) et disparaît avec lui. Le corps du `defer` porte pourtant `{card_id, view_status:'deferred'}` (`horizon-feed.service.ts:159`, key-set épinglé par `r2_projections_leak_sweep.spec.ts:334`) : le front le jette par construction (`HorizonDtos.cs:84-89`). |
| **D4** | **B** | **MESURÉ** | l'échelle ne porte ni le palier 1 ni le palier 6 : au palier 1 le joueur ne voit ni sa position ni `progress_to_next` | ● | **–** | ● partiel | **D'abord** : l'échelle entière est `● – ●` — **aucun cadre de 113 à 118 ne la dessine** (le mot « palier » n'apparaît dans les 6 cadres que comme texte de condition, « palier de vocabulaire 2 ») ; elle est assumée et tracée (TD-408, `HorizonScreenController.cs:490-502`) mais reste **à faire ratifier**. **Ensuite, sa forme** : les barreaux sont `{2,3,4,5}` en dur (`:503`) alors que `vocabulary_tier ∈ 1..6` (`CHECK BETWEEN 1 AND 6`, `db/migrations/0002_player_progression_state.sql:34-35`, cité par `progression.projection.service.ts:33-36`). Au palier 1 aucun barreau n'est `courant` (`:395`) ⇒ la bande n'est pas rendue (elle ne l'est que sous le courant, `:433-435`) ; au palier 6, `next_tier = min(7,6) = 6` (`:75`) ⇒ ni `courant` ni `leSuivant`. Or la bande ne distingue `LOCKED` de `IN_PROGRESS` **qu'au palier 1** : à partir de 2 elle vaut `UNLOCKED` pour toujours (`progression.projection.service.ts:68-74`). **Mesuré** : compte neuf ⇒ `{"vocabulary_tier":1,"progress_to_next":"LOCKED","next_tier":2}` (mesures/progression.json) ; rendu réel sur ce même état (J05, « état SERVI, compte neuf, flux réel ») = `·  Palier 2 | on ne sait pas encore ce qui manque pour y arriver | ·  Palier 3 | ·  Palier 4 | ·  Palier 5` — **aucun « ▸ », aucune ligne d'état** (`journal.tsv`). Le commentaire `:362-365` affirme « cette ligne BOUGE en jeu, et c'est le seul endroit de l'écran qui le dise » : pour un joueur neuf elle n'existe pas. |
| **D5** | **B** | **DÉDUIT** (M mesuré) | `affordable` : la maquette éteint la CARTE, le front n'éteint que le bouton du pied | ● | ● | ● partiel | **M, mesuré au générateur** (pas déduit du CSS) : `generateur-horizon.py:118-119` `'' if c['payable'] or hs else ' non'`, avec le commentaire `:117` « La carte non abordable (`affordable=false`) est ÉTEINTE » ; effet `.hrz6 .ct.non .tt6 b{color:#7a838d}` (titre éteint). 2 des 4 cartes du cadre #113 portent `.ct non`. **F** : le titre est posé à `TexteFort` sans condition (`HorizonScreenController.cs:300`) ; `affordable` ne sert qu'au pied (`:580`, `:583-584`). Avec un flux à plusieurs cartes (capacité `meta.horizon_feed_capacity` 3..10), l'abordabilité de toutes sauf une devient invisible. La péremption écrite `:550` (TD-1394) couvre le CHOIX de la carte du pied, pas cette extinction-là. ⚠️ Ne pas confondre avec `.ct.hs{opacity:.46}` : `hs ⇔ etat in ('dismissed','adopted')` (`generateur-horizon.py:115`), la carte terminale — vérifié, c'est une autre classe. |
| **D6** | **B** | **DÉDUIT** | 3 des 4 étiquettes écrites et les 3 branches « carte reportée / terminale » sont du code mort | ● | ● | ● mort | Conséquence directe de D1/D3 (le flux ne sert que `'seen'`) : `PoserLEtiquette` (`:334-340`) écrit `"unseen" → « neuf »`, `"deferred" → « mis de côté »`, `"adopted" → « pris »` — **inatteignables** ; seul `"seen" → « vu »` rend. `EstTerminale` (`:548`) est toujours faux ; `if (cible.view_status != "deferred")` (`:588`) toujours vrai ; `if (cible.view_status == "deferred") return prendre;` (`:220`) jamais pris. ⇒ **le correctif annoncé `:586-587`** (« juge données 21/12 (D3 = TD-1396) : une carte reportée n'offre plus que « La prendre » — le report SE VOIT ») **ne s'exécute jamais**, et les deux derniers commits du lot (`30591462`, `176475ed`) ont réglé la couleur d'une étiquette (« neuf ») que le flux ne peut pas produire. Classé **B** et non A : rien de faux n'est montré, c'est une promesse qui ne se tient pas. |
| **D8** | **B** | **MESURÉ** | aucun panneau pour l'état « une carte a reculé » | ● | ● | **–** | Le cadre #114 dessine le panneau de cet état : « le rabatteur » / « **Vous l'aviez presque** » / « les deux conditions **étaient** remplies la semaine dernière… **elles ne le sont plus**. Le serveur le dit ; c'est la seule chose qu'il raconte comme une perte. » (`generateur-horizon.py:171-175`). L'écran n'a QUE deux états de panneau : vide (`HorizonScreenController.cs:195-197`) et avec cartes (`:199`). Or `predicate_regressed` est le champ qui porte cet écran (`HorizonDtos.cs:28-30`). Le texte nomme les conditions tombées ⇒ il dépend du lot **L-F2** ; un panneau générique (« une possibilité s'est éloignée ») ne dépend de rien et manque aussi. Ligne 31 de la table de couverture |
| **D9** | **B** | **MESURÉ** | rien ne prévient que « La prendre » est **irréversible** | – | ● | **–** | Le cadre #115 est le panneau de confirmation du geste : « le second couteau » / « Les deux conditions sont tenues » / « la prendre est **irréversible** : elle entre dans ce que la maison sait faire, et ça ne se rend pas. » (`generateur-horizon.py:183-186`). L'écran n'affiche que `horizon.geste.prendre_une_carte_engage_votre_decision_de_structure_du_jour` = « Prendre une carte engage votre décision de structure du jour. » (`:218-219`), qui dit le COÛT DU JOUR, pas l'irréversibilité. Le back la confirme pourtant : aucune route ne défait une adoption (les 4 vivantes sont `dismissible: false` et `adopted` est terminal, `possibility-horizon-cards.repository.ts:53`). Ligne 32 de la table de couverture |
| **D7** | **C** | **MESURÉ** | les compteurs ne comptent pas comme la maquette | ● | ● | ● nuance | Dénominateur : M = `'/%d' % len(cs)` (`generateur-horizon.py:139`) = **toutes** les cartes, adoptées comprises (cadre #113 affiche `/5` pour 4 cartes dessinées) ; F = `cartes.Length` (`:169`) = les non terminales servies. Numérateur « à portée » : M = `payable AND etat not in (adopted, dismissed)` (`:136`) — une carte abordable **qui a reculé y compte** ; F = chaîne `else if` exclusive (`:149-151`) — une carte qui a reculé est retirée de « à portée » et comptée dans « ont reculé ». Consigné, pas de correctif demandé. |

### Écarts ASSUMÉS vérifiés (non comptés en défauts)

| écart | ce que j'ai vérifié | verdict |
|---|---|---|
| la ligne `capability.x` n'est jamais montrée au joueur | dessinée en M (`<span class="cle">capability.lieutenant_second</span>`, cadre #113, générée `generateur-horizon.py:120-123`) ; `grep -c '\.capability_key\b'` sur l'écran = **0** ; champ déclaré `HorizonDtos.cs:35` | **tenu**, consigné `:1016` |
| `adoption_cost` n'est pas affiché en chiffre | `grep -c '\.adoption_cost\b'` = **0** ; la maquette le consigne elle-même, cadre #118 L2 (`generateur-horizon.py:217-219`) | **tenu** — mais la seconde moitié de la phrase ratifiée (« la carte non abordable est seulement éteinte ») est **D5** |
| 5 clés i18n non servies | `horizon.bloc.ce_qui_s_ouvre_et_a_quel_prix`, `.neuf`, `.vu`, `.mis_de_cote`, `.pris` : absentes des 30 clés `horizon.*` du bundle mesuré, et **présentes dans la dette datée avec sa condition de levée** — `Assets/Tests/PlayMode/ZeroRepliDesLocatairesPlayModeTests.cs:112-113` « non servies à 64537793 — DetteDatee, levée au service sur la pile (règle (2)) » | **trou honnêtement documenté — gardé et salué.** Réserve **C** : le commentaire les présente toutes comme des « étiquettes d'état des cartes », or `ce_qui_s_ouvre_et_a_quel_prix` est le sous-titre de l'enseigne |
| le pied « La prendre / Plus tard » n'a pas de cadre ratifié | **0** occurrence de « plus tard » / « reporter » dans les 6 cadres (texte intégral relevé) ; le `.pied` du cadre #113 ne porte qu'un `.cta6` « PRENDRE » et la note `.note6` (`generateur-horizon.py:162-163`) | **assumé**, déjà déclaré dans `journal.tsv` |
| le chemin d'erreur n'a pas de cadre | `RendreEtatIndisponible` garde 3 littéraux NUS (`:530-534`), consigné TD-1411 (`:190`) | **assumé** |
| le câblage des refus | **vérifié, pas supposé** : les 3 codes spécifiques des gestes rendent des clés NON génériques et le bundle les SERT — `error.core_loops.structural_cap_exhausted` = « Votre décision de structure d'aujourd'hui est prise. Reprenez demain. », `error.meta_progression.predicates_no_longer_met`, `error.meta_progression.capability_not_dismissible` (mesuré fr et en) ; `RefusServi.cs:27` ne neutralise que `error.resource.` / `error.validation.` ⇒ le joueur lit la bonne phrase | **juste** |

---

## Lots back suggérés (B⁻ dessiné, forme F)

| # | donnée | table / calcul | maquette | preuve |
|---|---|---|---|---|
| **L-F1** | les cartes **adoptées** : `view_status='adopted'` + `adopted_at` | `possibility_horizon_cards` (`db/schema/progression_structural.ts:82-104`) — écrites par `claimForAdoption`, relues par `findOwnedCard`, **omises** par la projection (`NON_TERMINAL_VIEW_STATUSES`, `possibility-horizon-cards.repository.ts:53`) | **dessinées deux fois** : le compteur « 01 **déjà prises** » (cadre #113, #114, #115) et la carte éteinte à étiquette « pris » du cadre #114 (`.ct hs`, `generateur-horizon.py:116`) | forme F complète : écrite, relue, passée au compositeur, omise par la projection. C'est **la source du défaut D1** : sans elle, le compteur restera `00` quoi que fasse le client |
| **L-F2** | le `satisfied` de chaque clause (et/ou les clauses NON satisfaites) | calculé par `HorizonPredicateEvaluatorService` qui rend `{type, threshold, satisfied, actual}` (`horizon-predicate-evaluator.service.ts:128`), **filtré** avant projection (`horizon-feed.service.ts:108`). Trace persistée mais BO-only : `surfaced_predicate_snapshot` (`progression_structural.ts:99`, « persisted for the BO "why did this surface" diagnostic ») | la puce `.ko` par condition (`generateur-horizon.py:127`) et tout le panneau du cadre #114 : « les deux conditions **étaient** remplies la semaine dernière… **elles ne le sont plus** » | forme F : calculé, dessiné, jeté avant la surface. ⚠️ Le canon INTERDIT le seuil et la valeur atteinte (design §13, `horizon-feed.service.ts:13`, `:40-44`) — le lot demandé est le **booléen** `satisfied`, **jamais** `threshold`/`actual`. C'est la source du défaut D2 : sans lui, la puce « × » ne peut qu'être fausse ou disparaître |

**Les autres colonnes non projetées du domaine, vérifiées une par une, ne sont PAS de forme F** :

- `possibility_horizon_cards` : `player_id` (plomberie) · `capability_id` (projeté sous sa poignée `capability_key`) · `dismissed_at` (`:96-97` « data-inert v1, this column has no v1 writer ») · `deferred_until_game_day` (`:103`, non dessiné) · `surfaced_at` (**non dessiné** ⇒ question Q3, pas un dû).
- `capability_adoptions` (`db/schema/budgets_horizon.ts:27-36`) : `free_units_at_adoption` est explicitement interdit à la surface (`r2_projections_leak_sweep.spec.ts:347` « free_units_at_adoption NEVER exposed ») · `game_tick`, `card_id`, `adopted_at` non dessinés.
- `capability_debt` (`budgets_horizon.ts:57-69`) : `structural_debt`, `capacity`, `decay_path`, les 4 `*_tick` — la projection joueur existe (`GET /v1/meta/capability-debts`) et filtre volontairement sous le seuil (`capability-debts.controller.ts:38-41`) ; **rien de tout ça n'est dessiné sur ㊱**.

---

## « Passé à côté ? » — pour l'user

| # | clé (route) | ce qu'elle dit au joueur | avis d'usage | intérêt |
|---|---|---|---|---|
| **Q1** | `decisions_remaining` (`GET /v1/meta/pressure`) — mesuré `1` · et `structural_budget.cap_reached` (`POST /v1/session/open`) — mesuré `{used: 0, cap_reached: false}` | combien de décisions de structure il lui reste aujourd'hui | **utile ici, et avant tout le reste** — et la source est **vérifiée** : « `decisions_remaining` reads the SAME canonical `structuralCapForPlayer` getter **the governor itself** [uses] » (`pressure-tier.service.ts:195-199`, calcul `:208`, `:213`), le même gouverneur Loop-10 qui refuse `CAPABILITY_ADOPT` (`horizon-adoption.controller.ts:58-59`). Aujourd'hui l'écran laisse appuyer puis sert un 409 ; avec ce champ le bouton s'éteint **avant** le geste, exactement comme il s'éteint déjà pour `affordable`. `session/open` sert déjà le booléen tout fait (`session-open-sequence.service.ts:240`, `:361`) : **zéro lot back**, un appel de plus ou rien du tout | **haut** |
| **Q2** | `free_units` / `cap` (`GET /v1/meta/complexity-budget`) — mesuré `60 / 100` | ce qu'il lui reste d'épaules pour porter une capacité de plus | utile ici : c'est la grandeur que `adoption_cost` débite (`horizon-feed.service.ts:224`), et avec lui le **seul** nombre que le canon autorise à montrer dans ce lot (`:13`, design §13/D15). Indice : la clé `horizon.bloc.les_epaules` est **déjà servie** et appelée par **0** site de l'écran — quelqu'un l'avait prévue | **haut** |
| **Q3** | `surfaced_at` (colonne, non projetée) | depuis quand cette possibilité est ouverte | utile : c'est ce qui distingue une carte apparue ce matin d'une ignorée depuis trois semaines — le travail que l'étiquette « neuf » devait faire et ne peut plus faire (D6). Non dessiné ⇒ **question**, pas un lot dû. Demande une projection back | **moyen-haut** |
| **Q4** | `delegation_hints[]` (`GET /v1/meta/complexity-budget`) — mesuré 4 entrées `{category_key, would_free: 8}` | ce qu'il pourrait déléguer pour se dégager de la place | utile **ailleurs** (un écran de délégation), pas ici : ㊱ dit ce qui s'ouvre, pas comment faire de la place | moyen |
| **Q5** | `POST /v1/meta/horizon-feed/:cardId/dismiss` | « écarter » définitivement une carte | **pas ici, et il faut le DIRE** : les **7 entrées sur 7** du catalogue sont `dismissible: false` (`capability-catalogue.ts:105,120,135,150,167,179,191`), la route rend donc toujours 409 `CAPABILITY_NOT_DISMISSIBLE` (`horizon-feed.service.ts:180`). L'absence de geste dans le front est **juste** ; c'est la note de la maquette (« écarter une carte est **définitif** ») qui promet un geste inexistant | — |
| **Q6** | `POST /v1/meta/horizon/advance-tier` (cadre #118 L4 « Passer un palier ») | — | **ce n'est pas le palier de cet écran** : elle avance `decision_horizon_tier` (max 3), pas `rule_vocabulary_tier` (1..6) qui porte l'échelle de ㊱, et elle exige un `lieutenant_id` (mesuré : 422 « lieutenant_id must be a UUID »). Les brancher au même barreau serait un **défaut**, pas un manque | — |
| **Q7** | `GET`/`POST /v1/meta/horizon/execution-plans` (cadre #118 L3) | — | hors domaine ici : scopées lieutenant (mesuré : 422 « lieutenant_id query param is required »). Le cadre #118 a raison de dire qu'aucun écran ne les montre ; ce n'est pas celui-ci | — |
| **Q8** | `pressure_tier` / `decisions_this_session_display` (`GET /v1/meta/pressure`) — mesuré `1` / `12` | sous quelle cadence de décision il joue | pas ici. Et `decisions_this_session_display` est explicitement **display ≠ enforced** (`pressure-tier.service.ts:197-200`) : l'afficher à côté d'un bouton gouverné par `decisions_remaining` serait pire que rien | bas |
| **Q9** | `debts[]` (`GET /v1/meta/capability-debts`) — mesuré `[]` | ce qu'une capacité adoptée lui coûte en dette | pas ici : c'est la suite du geste, pas l'horizon | bas |

---

## Actions : routes ↔ CTA

| route `@Post` joueur | CTA maquette | CTA front | statut |
|---|---|---|---|
| `POST /v1/meta/horizon/adopt` (`horizon-adoption.controller.ts:64`) | `.cta6` « PRENDRE » (cadres #113 et #115) | « La prendre » (`HorizonScreenController.cs:581-584`), éteint si `!affordable` | ✔ apparié. Corps `{card_id}` conforme à l'allowlist (`:72`). Réponse à 4 clés `{adopted, card_id, capability_id, capability_key}` (`r2_projections_leak_sweep.spec.ts:356`) **jetée** — assumé et documenté (`HorizonDtos.cs:65-67`) ; `adopted` est typé `true` littéral (`adoption.service.ts:70`), donc « 2xx = succès » est **exact** |
| `POST /v1/meta/horizon-feed/:cardId/defer` (`horizon-feed.controller.ts:64`) | **aucun** | « Plus tard » (`:591-592`) | `● – ●` **à faire ratifier** (ou retirer). Et son effet n'est pas montré : **D3**, **D6** |
| `POST /v1/meta/horizon-feed/:cardId/dismiss` (`horizon-feed.controller.ts:78`) | la note `.note6` « écarter une carte est **définitif** » | **aucun** — `PostMetaHorizonFeedDismiss` est déclaré (`HorizonClient.cs:132`) et **jamais appelé** : les 9 occurrences du symbole dans `Assets` sont toutes des sites de déclaration, 0 appelant | `● ● –` apparemment DÉFAUT, **en réalité juste** (Q5 : 7/7 non dismissible). ⇒ C'est la **note de la maquette** qui est le défaut, pas l'absence du geste. Le code mort du client est à retirer ou à commenter comme tel |
| `POST /v1/meta/horizon/advance-tier` (`horizon-tier-advancement.controller.ts:59`) | cadre #118 L4 | aucun | **Q6** — autre palier, autre écran |
| `POST /v1/meta/horizon/execution-plans` (`execution-plan.controller.ts:55`) | cadre #118 L3 | aucun | **Q7** — scopée lieutenant |
| — | — | `Charger()` au montage (`:65`), `ChargementsLances` contre le double chargement (`:88-90`) | ✔ |

---

## Table de couverture complète

B = la route joueur le rend · M = un cadre ratifié 113-118 le dessine · F = l'écran l'affiche.
`(D)` = DÉDUIT (corps de carte non mesuré non vide), source citée en § « En une phrase ».
Les CTA et gestes sont traités dans la section Actions et ne sont pas comptés ici.

### Les 23 clés B

| # | information | route | B | M | F | statut |
|---|---|---|---|---|---|---|
| 1 | `cards[]` (la liste et son cardinal) | horizon-feed | ● | ● (4 cartes, #113) | ● (`:141-143`, `:248`) | ✔ |
| 2 | `card_id` (D) | horizon-feed | ● | – | ● logique (`:284`, `:579`) | ✔ (une poignée, jamais un texte) |
| 3 | `capability_key` (D) | horizon-feed | ● | ● `.cle` | – (0 usage) | écart **ASSUMÉ** consigné |
| 4 | `name_i18n_key` (D) | horizon-feed | ● | ● `.tt6 b` | ● (`:228-229`, `:300`) | ✔ — 4 valeurs servies sur 4 (mesuré) |
| 5 | `desc_i18n_key` **de carte** (D) | horizon-feed | ● | **–** | ● (`:231-233`, `:306`) | `● – ●` **à faire ratifier** : la carte de la maquette n'a **aucun** élément de description (structure vérifiée : `.ct > .tt6 + .dte + .cnd6 [+ .recul]`, `generateur-horizon.py:113-133`) — le cadre #118 L1 dit pourtant « trois textes par carte » |
| 6 | `view_status` (D) | horizon-feed | ● | ● `.etiq`, `.ct.hs`, compteur | ● partiel (`:303`, `:334-340`) | **D1 + D6** : **1 valeur atteignable sur 5** (`seen`), 4 libellés écrits |
| 7 | `adoption_cost` (D) | horizon-feed | ● | – (chiffre absent, #118 L2) | – (0 usage) | écart **ASSUMÉ** consigné |
| 8 | `affordable` (D) | horizon-feed | ● | ● `.ct.non` | ● partiel (`:151`, `:583-584`) | **D5** |
| 9 | `predicate_regressed` (D) | horizon-feed | ● | ● `.ct.recule` + compteur | ● (`:150`, `:289`, `:314-322`) | ✔ pour le cadre, le compteur et la phrase ; **D2** pour la puce |
| 10 | `visible_predicates[]` (D) | horizon-feed | ● | ● `.cnd6` | ● (`:308`) | ✔ |
| 11 | `visible_predicates[].predicate_type` (D) | horizon-feed | ● | – | – (0 usage) | `● – –` → question de plomberie : la clé i18n en dérive déjà mécaniquement |
| 12 | `visible_predicates[].desc_i18n_key` (D) | horizon-feed | ● | ● `.cnd6 span` | ● (`:235-237`, `:315`) | ✔ — 12/12 clés de prédicat servies (mesuré) |
| 13 | `vocabulary_tier` | progression | ● | – | ● partiel (`:394-395`) | **D4** |
| 14 | `progress_to_next` | progression | ● | – | ● partiel (`:435`) | **D4** |
| 15 | `next_tier` | progression | ● | – | ● (`:396`, `:442-445`) | `● – ●` à ratifier avec l'échelle (**D4**) |
| 16 | `tier_label_i18n` (`.key` + `.params.tier`) | progression | ● | – | ● (`:404-415`) | ✔ — `game.progression.tier_label` = « Palier {tier} » servie (mesuré) |
| 17 | `free_units` | complexity-budget | ● | – | – | **Q2** |
| 18 | `cap` | complexity-budget | ● | – | – | **Q2** |
| 19 | `delegation_hints[]` | complexity-budget | ● | – | – | **Q4** |
| 20 | `pressure_tier` | pressure | ● | – | – | Q8 |
| 21 | `decisions_remaining` | pressure | ● | – | – | **Q1** |
| 22 | `decisions_this_session_display` | pressure | ● | – | – | Q8 |
| 23 | `debts[]` | capability-debts | ● | – | – | Q9 |

### Les 9 éléments M non appariés à une clé B

| # | élément | cadre | F | statut |
|---|---|---|---|---|
| 24 | titre « L'horizon » | 113-118 `.enseigne b` | ● (`:864`, clé servie) | ✔ (littéral d'écran, pas une donnée) |
| 25 | sous-titre (6 variantes, une par cadre ; canon « ce qui s'ouvre, et à quel prix », vide « rien à l'horizon ») | `generateur-horizon.py:146-152` | ● (`:168`, 2 des 6 variantes) | ✔ **à `f009b6ee`** ; les 4 autres variantes sont des états que l'écran ne distingue pas (recul, prise, noms, lots) — consigné **C** |
| 26 | puce par condition `.ko` / `·` | 113-115 | ● mais pilotée par la carte | **D2** + lot back **L-F2** |
| 27 | « C'était à portée. Ça s'est éloigné. » `.recul` | 113-115 | ● (`:321-322`, clé servie) | ✔ |
| 28 | dénominateur `/N` des compteurs | 113-118 | ● (`cartes.Length`, `:169`) | **D7** — M compte toutes les cartes, F les non terminales |
| 29 | état vide `.rien` : « Rien ne s'ouvre pour l'instant. » / « L'horizon se remplit en jouant. » | 117 | ● (`:271`, 2 clés servies) | ✔ — rendu **mesuré** sur J05 |
| 30 | panneau de l'état vide : « pourquoi c'est vide » / « Les cartes viennent du monde, pas du menu » / « Une possibilité apparaît… » | 117 | ● (`:195-197`, 3 clés servies) | ✔ — rendu **mesuré** sur J05 |
| 31 | panneau du recul : « le rabatteur » / « Vous l'aviez presque » / « les deux conditions **étaient** remplies la semaine dernière… **elles ne le sont plus** » | 114 (`generateur-horizon.py:171-175`) | **–** | `– ● –` → **D8** (classe B, non consigné) + lot **L-F2** |
| 32 | panneau de la prise : « le second couteau » / « Les deux conditions sont tenues » / « la prendre est **irréversible**… » | 115 (`generateur-horizon.py:183-186`) | **–** | `– ● –` → **D9** (classe B, non consigné) |

> **Cadres exclus du décompte, et pourquoi** : #116 est la copie de DIAGNOSTIC d'atelier (« Sans les
> textes — l'écran tel qu'il s'affiche aujourd'hui », titres remplacés par leurs clés,
> `generateur-horizon.py:195-201`) — ce n'est pas du contenu joueur ; #118 est la liste des maillons
> manquants écrite par l'atelier (`:212-221`) — c'est une consignation, traitée en Q5-Q7.

### Les 4 rendus F sans source (ni clé B, ni élément M)

| # | rendu | F | statut |
|---|---|---|---|
| 33 | les barreaux `{2,3,4,5}` | `:503` | **valeur en dur**, justification tracée (TD-408, `:490-502`) mais venue du CATALOGUE back, pas d'une route : si le catalogue bouge, l'écran ment sans rougir. **D4** en est la conséquence |
| 34 | le panneau avec cartes : « Ce qui s'ouvre, et pourquoi » + les 2 phrases de geste | `:199`, `:205-221` | `– – ●` — 4 clés FIXÉES du contrat HORIZON §2, les 4 **servies** (mesuré). Aucun cadre ne les dessine (#113 y met la note « écarter ») ⇒ **à ratifier** |
| 35 | le chemin d'erreur (3 littéraux NUS) | `:530-534` | `– – ●` — consigné TD-1411 (`:190`), aucun cadre d'erreur n'existe. **Gardé** |
| 36 | « DÉJÀ PRISES : 00 » | `:170` | **D1** — un nombre affiché que la structure du flux fige à zéro |

**Contrôle d'arithmétique** : |clés B| = **23** · |éléments M non appariés| = **9** ·
|rendus F sans source| = **4** · somme = **23 + 9 + 4 = 36** = nombre de lignes de la table
(numérotation continue 1 → 36). ✔

---

## Annexes

### 1. Routes du domaine — compte et ancres

**Routes JOUEUR (`@UseGuards(JwtAuthGuard)`) de `meta_progression`, hors `_test` et hors `admin` : 16.**

| route | fichier:ligne | dans le domaine ㊱ ? |
|---|---|---|
| `GET meta/horizon-feed` | horizon-feed.controller.ts:49 | **OUI** — la route de l'écran |
| `POST meta/horizon-feed/:cardId/defer` | horizon-feed.controller.ts:64 | **OUI** — « Plus tard » |
| `POST meta/horizon-feed/:cardId/dismiss` | horizon-feed.controller.ts:78 | **OUI** — « écarter » (sans geste, Q5) |
| `POST meta/horizon/adopt` | horizon-adoption.controller.ts:64 | **OUI** — « La prendre » |
| `GET meta/complexity-budget` | complexity-budget.controller.ts:45 | **OUI (voisin)** — la grandeur que `adoption_cost` débite |
| `GET meta/capability-debts` | capability-debts.controller.ts:46 | **OUI (voisin)** — la suite d'une adoption |
| `GET meta/pressure` | pressure-tier.controller.ts:48 | **OUI (voisin)** — porte `decisions_remaining`, **le même getter que le gouverneur** qui autorise « La prendre » (`pressure-tier.service.ts:195-199`) |
| `POST meta/horizon/advance-tier` | horizon-tier-advancement.controller.ts:59 | NON — `decision_horizon_tier` (max 3), corps `{lieutenant_id}` (Q6) |
| `GET`/`POST meta/horizon/execution-plans` | execution-plan.controller.ts:83 / :55 | NON — scopées lieutenant (Q7) |
| `GET meta/benchmark` · `POST meta/benchmark/reanchor` | benchmark-drift.controller.ts:69 / :83 | NON — dérive de métriques |
| `GET meta/task-categories` · `POST meta/graduation` · `POST meta/recall` · `GET meta/recall-preview/:categoryId` | meta-progression.controller.ts:90 / :110 / :153 / :184 | NON — catégories de tâches (et **non**, `meta/graduation` ne fait PAS monter le palier de vocabulaire : le seul écrivain 1→2 est `ProgressionService.onResolution`, `progression/progression.service.ts:19-35`) |

**Hors `meta_progression`**, par balayage de `capabilit|possibilit|horizon|vocab.?tier` sur tous les
`*.controller.ts` non-test non-admin : **une seule** route porte la donnée du domaine —
`GET /v1/progression` (`progression/progression.controller.ts:28`), « the player's vocab tier + a
qualitative progress band ». Les autres fichiers touchés (player-buildings, tutorial-overlay,
engagements, lieutenant, real-estate) ne citent « horizon » que dans un commentaire d'idiome recopié.

**Départ par le CLIENT** : `HorizonScreenController` instancie `HorizonClient` (`:77`) — 4 routes —
et **`Exceptions.ProgressionClient`** (`:112-113`) → `GET /v1/progression`
(`ProgressionClient.cs:77`). Recouvrement : 5 routes. Dans l'une et pas dans l'autre — côté client
`PostMetaHorizonFeedDismiss` existe **sans appelant** ; côté back `advance-tier`,
`execution-plans`, `complexity-budget`, `capability-debts` et `pressure` n'ont aucun client sur cet
écran (Q1, Q2, Q4, Q6, Q7, Q8, Q9).

### 2. Corps réels — `mesures/` et commandes

`mesures/commandes.sh` porte la séquence exacte et les 16 codes HTTP relevés. Corps publiés, jetons
et UUID **masqués** : `horizon-feed.json` (`cards: []`), `progression.json`, `session-open.json`
(`structural_budget: {used: 0, cap_reached: false}`), `complexity-budget.json`,
`capability-debts.json`, `pressure.json`, `benchmark.json`, `execution-plans-422.json`,
`adopt-404.json`, `defer-404.json`, `dismiss-404.json`, `advance-tier-422.json`,
`bundle-fr-domaine.json` / `bundle-en-domaine.json` (2365 clés servies, 57 retenues pour ce domaine).

Aucun jeton, mot de passe, e-mail ni callsign n'est écrit dans ce dossier. Balayage de contrôle :
préfixe de JWT = **0** occurrence hors de cette phrase-ci, motif UUID = **0** occurrence dans tout le
dossier. Les jetons, mots de passe et callsigns sont restés dans le scratchpad de session.

### 3. Valeurs possibles par clé, avec la contrainte source

| clé | valeurs possibles | contrainte lue à la source | atteignables dans le flux |
|---|---|---|---|
| `view_status` | `unseen` \| `seen` \| `deferred` \| `adopted` \| `dismissed` | pgEnum natif 5 membres : `migrations/0008_progression_structural.sql:7` (4) + `migrations/0137_budgets_horizon.sql:155` (`ADD VALUE 'dismissed'`) ; type TS `schema/progression_structural.ts:195` | **`seen` SEULE** : `unseen` promu dans la transaction du `SELECT` (`possibility-horizon-cards.repository.ts:138-146` ; `horizon_feed_lifecycle.spec.ts:599`) ; `deferred` jamais (échéance ≥ 1 jour ⇒ exclue, puis promue en `seen` — `:122-123`, `:247`) ; `adopted`/`dismissed` filtrés (`:53`, `:153`) |
| `predicate_type` | 8 : `CURRENT_VOCAB_TIER_IS`, `DELEGATED_CATEGORIES_MIN`, `SCRIPTED_LIEUTENANTS_MIN`, `EXCEPTIONS_HANDLED_MIN`, `SESSIONS_CLOSED_MIN`, `MASTERY_ELIGIBLE_MIN` (6 LIVE) + `VACANCY_EVENT_RESOLVED_RECENT`, `BRANCH_DIVERGENCE_LOW` (2 réservés) | `predicate-evaluators.ts:50-61` | 6 — les 2 réservés n'ont « no real substrate » (`:58`) |
| `capability_key` | 7 : `VOCAB_TIER_3..6` (4 vivantes) + `LAYERED_AUDIT_TRAILS`, `SUCCESSION_PROTOCOL`, `CROSS_BRANCH_POOLING` (3 réservées, `freeUnitsRequired: null`) | `capability-catalogue.ts:103,118,133,148,165,177,189` | 4 |
| `dismissible` (catalogue, non projeté) | **false pour 7 entrées sur 7** | `capability-catalogue.ts:105,120,135,150,167,179,191` | — |
| `adoption_cost` | 60, 68, 76, 84 | `capability-catalogue.ts:111,126,141,156` (`freeUnitsRequired`) | 4 — `free_units` mesuré à **60** sur compte neuf ⇒ VOCAB_TIER_3 est abordable **pile** (`freeUnits >= required`, `horizon-feed.service.ts:224`) |
| `affordable` | bool | dérivé `free_units >= freeUnitsRequired` (`horizon-feed.service.ts:224`) ; `free_units` mesuré `60`, `cap` `100` | 2 |
| `predicate_regressed` | bool | colonne `NOT NULL DEFAULT false`, `schema/progression_structural.ts:93` | 2 |
| `vocabulary_tier` | 1..6 | `CHECK BETWEEN 1 AND 6`, `migrations/0002_player_progression_state.sql:34-35` | 6 ; l'échelle en couvre **4** (D4) |
| `progress_to_next` | `LOCKED` \| `IN_PROGRESS` \| `UNLOCKED` | union TS `progression.projection.service.ts:31` ; branches `:68-74` | 3 ; l'écran en affiche **0** au palier 1 (D4) |
| `next_tier` | 2..6 | `Math.min(tier + 1, 6)` `:75` + `VOCAB_TIER_MAX` `:36` | 5 |
| `meta.horizon_defer_game_days` | 1..7, défaut **1** | `meta-progression-tunables.ts:109`, `:363-372` | la phrase servie « elle revient demain » est couplée au DÉFAUT (annexe 6.4) |
| `meta.visible_predicates_shown` | 0..3, **défaut 1** ; `0` = « mystery mode » (§13), `3` ≡ « all » (chaque capacité vivante porte exactement 3 clauses) | plage `meta-progression-tunables.ts:108` ; défaut lu au résolveur `:355-360` (`resolveInt(…, 1)`) ; chemin rapide `horizon-feed.service.ts:144`, `:148-149` | **valeur effective sur la pile non vérifiable par une route joueur** (annexe 6.5). Au défaut 1, une carte ne porte qu'**UNE** condition, là où la maquette en dessine **deux** — divergence de cardinalité M↔B, classe **C** |
| erreurs des gestes | 404 `RESOURCE_NOT_FOUND` / 409 `RESOURCE_STATE_CONFLICT` / 422 `VALIDATION_FAILED` → clés **GÉNÉRIQUES** (`RefusServi.cs:27`) ⇒ repli d'écran · 409 `STRUCTURAL_CAP_EXHAUSTED` → `error.core_loops.structural_cap_exhausted` · 422 `PREDICATES_NO_LONGER_MET` → `error.meta_progression.predicates_no_longer_met` · 409 `CAPABILITY_NOT_DISMISSIBLE` → `error.meta_progression.capability_not_dismissible` | `protocol/error-codes.ts:112,117,137,283,520,534` | les **3** clés spécifiques sont SERVIES (mesuré, fr et en) et non génériques ⇒ le joueur lit la bonne phrase. **Câblage des refus vérifié, pas supposé** |

### 4. Inventaire M (Mxx → représente)

Cadres **113-118 (0-based)** de `~/project/atelier3d-mafia/ecrans-brennar-6.html`, extraits par
`html.parser` avec les balises vides (`<br>`, `<img>`…) **explicitement ignorées** et les URI `data:`
élidés, puis **confrontés au générateur** `~/project/atelier3d-mafia/generateur-horizon.py` (c'est lui
qui dit ce qu'une classe VEUT dire ; le CSS seul ne le dit pas).
**Contrôle positif** : le fichier porte **177** `cadre` ; le #112 est « Ce qui manque encore » d'un
AUTRE écran et le #119 est « Le miroir » — les 6 cadres du milieu portent tous l'enseigne « L'horizon ».

| cadre | nom au générateur | rôle |
|---|---|---|
| 113 | `canon` | **le cadre de CONTENU** : 4 cartes (la 5ᵉ, adoptée, est retirée — `:158-159`), 3 compteurs, le pied |
| 114 | `recule` | les 5 cartes, dont l'adoptée en `.ct hs` ; panneau du recul |
| 115 | `prendre` | 3 cartes, la visée en `.ct pris` ; panneau de la prise ; le pied |
| 116 | `noms` | **copie de DIAGNOSTIC d'atelier** (titres remplacés par leurs clés) — pas du contenu joueur |
| 117 | `vide` | **l'ÉTAT VIDE** : compteurs `00/0`, `.rien`, le panneau |
| 118 | `lots` | **les maillons manquants** écrits par l'atelier (L1 textes, L2 nom du coût, L3 plan d'exécution, L4 passer un palier) |

Classes de carte, **lues au générateur** (`:113-119`) et non devinées :
`.pris` ⇔ argument `pris=` du gabarit = **la carte visée par le cadre** (mise en avant dorée), *pas*
`view_status='adopted'` · `.recule` ⇔ `c['recule']` · `.hs` ⇔ `etat in ('dismissed','adopted')`
(`opacity:.46`) · `.non` ⇔ **`not payable`**, c'est-à-dire `affordable == false` (`:117` « La carte
non abordable (`affordable=false`) est ÉTEINTE ») · `span.ko` ⇔ condition **non** tenue (`:127`).

Éléments porteurs d'information : M01 titre `.enseigne b` · M02 sous-titre `.enseigne i` (6 variantes,
`:146-152`) · M03/M04/M05 les 3 `.fen` (`:135-141`) · M06 `.tt6 b` nom · M07 `.cle` la clé ·
M08 `.etiq` l'état — **le dict `ETAT` porte les 5 valeurs** (`generateur-horizon.py:50-56`) :
`'unseen'→neuf`, `'seen'→vu`, `'deferred'→mis de côté`, `'adopted'→pris` (vert), `'dismissed'→écarté`,
là où le front en écrit 4 (l'omission de `dismissed` est JUSTE, Q5) et où le flux n'en sert qu'1 (D1) ·
M09 `.cnd6 span` les conditions · M10 `.cnd6 span.ko` la condition non tenue ·
M11 `.ct.non` la carte non abordable · M12 `.ct.recule` le bord rouge · M13 `.ct.hs` la carte
terminale éteinte · M14 `.recul` la phrase de perte · M15 `.cta6` « PRENDRE » · M16 `.note6`
« écarter une carte est définitif » · M17 `.rien` (#117) · M18 le panneau de l'état vide (#117) ·
M19 le panneau du recul (#114) · M20 le panneau de la prise (#115).
**La carte n'a AUCUN élément de description** — vérifié sur les 3 cadres à cartes et au générateur.

**Valeurs codées en dur de la maquette** : le dénominateur `/N` (= `len(CARTES)`, `:139`) ; `24 850 €`,
`Tiède`, `JOUR 12` appartiennent à la barre du shell, pas à ㊱.

### 5. Inventaire F (champ → sites → classe)

Comptes par `grep -c '\.<champ>\b'` sur
`Assets/Scripts/Operational/Horizon/HorizonScreenController.cs`, **puis chaque site lu**
(`desc_i18n_key` est porté par la carte ET par le prédicat : les 4 occurrences séparées à la lecture,
2 et 2 ; `card_id` apparaît aussi dans le corps d'`adopt`).

| champ | sites | classe |
|---|---|---|
| `cards` | 2 (`:141`, `:142`) | LOGIQUE |
| `card_id` | 2 (`:284` nom d'objet, `:579` cible du geste) | LOGIQUE |
| `capability_key` | **0** | **IGNORÉ** (reçu et jeté — écart assumé) |
| `name_i18n_key` | 2 (`:228`, `:229`) | RENDU (titre) |
| `desc_i18n_key` carte | 2 (`:232`, `:233`) | RENDU (description) |
| `desc_i18n_key` prédicat | 2 (`:236`, `:237`) | RENDU (condition) |
| `view_status` | 5 (`:149`, `:220`, `:303`, `:548`, `:588`) | RENDU (étiquette) + LOGIQUE — **1 valeur atteignable sur 5** : 3 des 4 libellés et les 3 sites `:220`/`:548`/`:588` sont morts (D1, D6) |
| `adoption_cost` | **0** | **IGNORÉ** (écart assumé) |
| `affordable` | 2 (`:151`, `:580`) | LOGIQUE (compteur) + RENDU (CTA éteint) — partiel (D5) |
| `predicate_regressed` | 5 (`:150`, `:289`, `:314`, `:316`, `:319`) | RENDU (bord, puce, encre, phrase) + LOGIQUE — puce inversée (D2) |
| `visible_predicates` | 1 (`:308`) | LOGIQUE (boucle) |
| `predicate_type` | **0** | **IGNORÉ** |
| `vocabulary_tier` | 2 (`:394`, `:395`) | RENDU (marques ✓/▸) — partiel (D4) |
| `progress_to_next` | 1 (`:435`) | RENDU — jamais au palier 1 ni 6 (D4) |
| `next_tier` | 1 (`:396`) | RENDU (barreau visé) |
| `tier_label_i18n` | 7 (`:404`-`:415`) | RENDU (libellé du barreau visé) |

**Résolveurs nommés et valeurs couvertes** : `PoserLEtiquette` (`:330-352`) — 4 valeurs sur 5,
`dismissed` tombe sur `default: return` (rien affiché ; correct, inatteignable) ;
`EtatDuPalierAtteint` (`:459-468`) — 3 sur 3, plus un `default` qui **montre la bande telle quelle**
(`:466`), la bonne conduite pour un cran neuf ; `HorizonResolvers.EtatDomaine` (`:1058-1075`) est
resté le **PLACEHOLDER du scaffold** (`Inconnu = 0`, `// MÉTIER ICI`) et n'est appelé par **aucun**
site de l'écran — code mort de génération, à retirer avec `PostMetaHorizonFeedDismiss`.

**Rendus sans champ** : les barreaux `{2,3,4,5}` (`:503`) · les 3 littéraux NUS du chemin d'erreur
(`:530-534`, TD-1411) · tout le reste passe par `Libelle` (`Lib`, `:1018-1019`) ou par une clé FIXÉE
(`Libelle.Gabarit`) : **25 clés servies sur les 30 que l'écran appelle** (24 `Lib(…)` distincts +
6 `Libelle.Gabarit`, commentaires exclus ; le bundle en sert 30 au total, dont 5 que l'écran
n'appelle pas — `les_epaules`, `l_echelle_des_paliers`, `ce_qu_on_sait_vraiment`,
`ce_qui_manque_encore`, `aucune_de_ces_cartes_n_a_encore_de_nom`). Les 5 manquantes sont en dette
datée (`ZeroRepliDesLocatairesPlayModeTests.cs:112-113`).

### 6. Ce que je n'ai pas pu vérifier

1. **Le corps d'une carte réelle.** `cards: []` sur compte neuf avant et après `session/open`. Les 9
   clés de carte et les 2 de prédicat sont **DÉDUITES** (`horizon-feed.service.ts:75-85` +
   `horizon_feed_lifecycle.spec.ts:596-607`). **La mesure qui trancherait** : amener un compte au
   palier 2 par l'entonnoir d'exceptions (`ProgressionService.onResolution`,
   `progression/progression.service.ts:19-35` — K signaux enseignés **et** N exceptions traitées),
   puis 15 exceptions traitées et 5 séances closes, puis `GET /v1/meta/horizon-feed`. Le harnais E2E
   y arrive par `setTierFixture` + `seedResolvedExceptions`
   (`horizon_feed_lifecycle.spec.ts:587-588`) — **hors bornes de ce dossier** (seed / écriture).
2. **Les trois gestes sur une carte EXISTANTE.** Exercés seulement sur un UUID inconnu (404 ×3,
   mesuré). Les transitions `seen→deferred`, l'adoption et son 409 `STRUCTURAL_CAP_EXHAUSTED` ne sont
   pas mesurées ; leurs classes d'erreur et leurs clés i18n, elles, le sont (annexe 3).
3. **D1, D2, D3, D5, D6 au niveau du rendu d'une carte réelle.** J'affirme l'inatteignabilité de
   `adopted` / `deferred` / `unseen` sur la lecture du dépôt (`possibility-horizon-cards.repository.ts:53`,
   `:122-123`, `:138-146`, `:153`, `:247`) et sur une assertion E2E (`horizon_feed_lifecycle.spec.ts:599`),
   **pas** sur un corps non vide mesuré. ⚠️ `horizon_feed_lifecycle.spec.ts:428-432` que j'avais
   d'abord pris pour une assertion est un **helper de comptage** (`countNonTerminalCards`) : retiré
   des preuves. Mesure qui trancherait : le point 1, puis un `defer` suivi d'un `GET` immédiat.
4. **L'effet de `meta.horizon_defer_game_days > 1`.** La phrase servie
   `horizon.geste.mise_de_cote_elle_revient_demain` (« elle revient demain ») est couplée au **défaut
   1** du tunable, que le back assume explicitement (`meta-progression-tunables.ts:363-364`) ; à un
   override dans `2..7` elle devient fausse et rien dans la réponse ne permettrait au client de s'en
   apercevoir (`deferred_until_game_day` n'est pas projeté). **Signalé, non mesuré** — changer un
   tunable est une écriture.
5. **La valeur EFFECTIVE de `meta.visible_predicates_shown` sur la pile.** Le défaut du code est **1**
   (`meta-progression-tunables.ts:355-360`, `resolveInt(…, 1)`), pas 3 : au défaut, une carte ne porte
   qu'UNE condition. À `0` (« mystery mode », design §13) `visible_predicates` serait toujours `[]` et
   D2 deviendrait sans objet. La valeur réelle n'est lisible par aucune route joueur
   (`GET /_test/budgets-horizon/read-tunables` est hors bornes) et le flux mesuré étant vide, je n'ai
   pas pu la relever. Mesure qui trancherait : le point 1, puis compter les entrées de
   `visible_predicates`.
6. **Les captures ne portent pas le code jugé.** J03 est à `176475ed`, l'écran à `f009b6ee`, et le seul
   hunk de code entre les deux est précisément le sous-titre que J03 montre (« ce qui manque encore »
   au lieu de « ce qui s'ouvre, et à quel prix »). J05 reste valable : la branche `cartes.Length == 0`
   n'a pas bougé. Je n'ai pas relancé Unity (interdit par les bornes). Mesure qui trancherait : une
   recapture à `f009b6ee`.
7. **`decisions_remaining: 1` mesuré sur un compte neuf sans action structurelle** : je n'ai pas
   vérifié qu'il décroît (il faudrait une action structurelle, donc une écriture). Le gate 409
   `STRUCTURAL_CAP_EXHAUSTED` sur `adopt` est lu au contrôleur
   (`horizon-adoption.controller.ts:58-59`), pas exercé.
8. **Le rendu réel des défauts A.** Aucun des trois ne se voit sur une capture existante : D1 est
   visible sur J03/J05 en tant que `00` mais son caractère FIGÉ ne se prouve qu'au code ; D2 exige une
   carte `predicate_regressed`, D3 un `defer` réussi. Aucun des deux états n'est reproductible sur
   compte neuf dans ces bornes.
