# ㉑ « Le tableau de région et le mur » — DESIGN v3 (TD-1040), 2026-11-12

> **ÉTAT : NON REVU — NON CODABLE en l'état.** Aucune revue ⊥ enregistrée ; versé dans le cumul comme document (2026-12-20).

> # ⛔ GELÉ PAR f2 LE 2026-11-12 — rien ne se code
>
> **Aucun réglage ratifié n'allume une case.** Il faut **3 à 5 joueurs distincts** sur la **même paire**
> (substance × genre d'endroit), dans la **même fenêtre d'environ 2 minutes réelles**. **Rouvrir
> demande un changement de modèle** — fenêtre plus longue, ou agrégation **cumulative** — **donc un
> design neuf**, pas un réglage de ce design-ci.
>
> Ce document **reste APPROUVÉ** (revue ⊥ n°2, 0 BLOCKING) et **reste au rayon** : il est **assigné à
> personne**, et **aucun de ses 12 fichiers back ni de ses 4 fichiers client ne se code**. Le gel est
> **conservatoire et réversible** : il ne retire rien au document, il suspend son exécution.
>
> **f2 porte la question de fond à l'user** : *veut-il un signal de marché régional dans un jeu à
> population faible — et donc un autre modèle d'agrégation ?* Tant que cette question n'est pas
> tranchée, ni le ticket back ni le ticket client ne partent. Détecteur de réouverture : **TD-1209**.
>
> ⇒ Tout ce qui suit est **la carte d'un lot gelé**, pas une consigne de travail. Les mesures y restent
> valides et datées ; ce sont elles qui ont **produit** le gel (§D5, §7bis, TD-1200).

> **v3 — les 3 MAJOR de la revue ⊥ n°2 fermés au même commit** (0 BLOCKING, 3 MAJOR, 8 MINOR ;
> l'auteur ferme, sans nouvelle revue — ruling 07/10) : **A** la population de la classe d'ancres de B1
> était fausse (**5** ancres, pas 4, et **une garde les lit**) · **B** le mécanisme de la précondition 2
> de D5 était faux (**fenêtre de tick ~2 min réelles**, pas « la même heure »), **paraphrasé** (V17) et
> ses conséquences re-dérivées · **C** l'ancre FR de `string_table.ts` était périmée (re-mesurée à la
> tête). Les MINOR lisibles sont pris. Mesures de la revue n°2 portées en §7bis.

> **v2 — correction de la revue ⊥ n°1** (4 BLOCKING, 5 MAJOR, 8 MINOR). Table « finding → correction »
> au message de commit. Toutes les ancres back de ce document ont été **re-mesurées au tip du cumul du
> 15/11** (voir *Base re-mesurée* ci-dessous) : la v1 était ancrée sur `af6c3645`, la revue sur
> `44a645a2`, et **5 des fichiers du lot ont bougé entre les deux**. Les comptes de la revue qui
> portaient sur ces fichiers sont donc **périmés** et sont recomptés ici (B2 : 178/56 → **179/57** de
> base). Les mesures neuves de ce tour sont marquées **[v2]**.

**Portée.** Les deux cadres que le lot ardoise a explicitement laissés hors de lui : le **tableau de
région** (6 genres d'endroit × 4 substances, directions seules) et le **mur de réciprocité**.
Client : `design/region-mur-21` @`c70d6040` (worktree `/home/erutheone/project/mafia-unity-design-region`).

**Base re-mesurée [v2].** Back : **`gate/cumul-2026-11-15` @`bb8b9f10`**, worktree
`/home/erutheone/project/mafia-cumul-1115` (lecture seule). `44a645a2` (cumul du 14/11) en est
**ancêtre** (`git merge-base --is-ancestor 44a645a2 bb8b9f10` ⇒ OUI) ; entre les deux, **141** fichiers
ont changé, dont **5 du lot** : `string_table.ts`, `_en-egal-fr.py`, `body-field-classes.ts`,
`instruments_pins.spec.ts`, `tech_debt_inventory.md`. ⇒ le lot se code **sur `bb8b9f10` ou plus récent**,
et tout compte repris de la revue ⊥ n°1 (mesurée sur `44a645a2`) est à re-dériver avant usage.

**Précondition, comptée.** Ce lot **empile sur** `lot/client1-marche-ardoise-2026-11-11`
(`git merge-base --is-ancestor … HEAD` ⇒ **PAS dans HEAD** au moment d'écrire). Les trois fichiers
qu'il crée — `Assets/Scripts/Operational/Marche/{MarcheClient,MarcheDtos,MarcheScreenController}.cs`
— sont ceux que ce design **modifie**. Rien ici ne se code avant que cette branche soit dans la base.

---

## 1. La mesure qui renverse la prémisse de la file

> Résumé de file : « l'énumérateur `me/meta-market/signals`, puis le client (cadres 104/105) » —
> **DÉDUIT** que le lot back `lot/marche-ardoise-enumerateur` le porte déjà.

**COMPTÉ, et c'est faux.** Re-mesuré au tip `bb8b9f10` **[v2]** :

| mesure | commande | résultat |
|---|---|---|
| routes du contrôleur méta-marché | `grep -n "@Get\|@Put" meta-market.controller.ts` | **2** : `me/meta-market/signal` (:76), `me/meta-market/visibility` (:113) |
| énumérateur de signaux | idem | **0** — aucun `signals` au pluriel |
| le lot est-il dans le cumul ? | `git merge-base --is-ancestor lot/marche-ardoise-enumerateur HEAD` | **OUI** |
| ce que ce lot a livré | `grep -n "@Get" market.controller.ts` | **2** `@Get` : `me/market/lanes/:districtId/:substanceType` (**:60**) et `me/market/lanes` (**:104**) — l'**ardoise** 18 × 4, pas la région **[v2, m5]** |

⇒ `lot/marche-ardoise-enumerateur` est bien dans le cumul ; il a livré l'énumérateur des **lignes**
(`operational/market`), pas celui des **signaux de région** (`operational/meta_market`). Deux domaines,
deux contrôleurs. **Un changement back EST dû** (§4). C'est exactement la ligne **L-A** du juge-données
(`Tools/juge-donnees/marche-21/maquette-2026-11-11/rapport.md:89`), restée ouverte.

**Ce que le back sert aujourd'hui, par clé** (recopié du code, pas d'un design voisin) :

| route | corps | clés |
|---|---|---|
| `GET /v1/me/meta-market/signal?substance=&district_profile=` (`meta-market.controller.ts:76-106`) | **une** case | `{signal: 'insufficient_signal'}` **ou** `{signal:{medianCents, p10Cents, p90Cents, sampleCount, lastAggregatedAt, trend}}` — six clés, `toPlayerSignal` (`meta-market-signal-response.ts:12-19`) |
| `PUT /v1/me/meta-market/visibility {enabled}` (`:113-130`) | — | `{visibilityEnabled: boolean}` |
| `GET /v1/me` (`auth.service.ts:555,579`) | projection joueur | porte **`meta_market_visibility_enabled`**, la visibilité **EFFECTIVE** (`isMetaMarketVisible`, producteur unique `meta-market-visibility.ts`) |
| `GET /v1/world/districts` (`world.controller.ts:39`) | 18 quartiers | chacun porte `profile` (`world-geography.repository.ts:37`) |

**Le mur, côté back, existe déjà** : visibilité `FALSE` ⇒ `'insufficient_signal'` **avant** toute
lecture (`meta-market-read.service.ts:216-224`, « privacy wall »). Et `GET /v1/me` sert déjà au client
**son propre côté** du mur : le client **n'a besoin d'aucune clé neuve** pour trancher « vous ne dites
rien ». Côté client, ce jeton est **déjà déclaré** :
`Assets/Scripts/Account/Profile/ProfileDtos.cs:16` (**[v2, m1]** — la v1 disait `:14` ; mesuré
`git show b92f7723:…/ProfileDtos.cs | grep -n meta_market` ⇒ `16: public bool
meta_market_visibility_enabled;`).

⚠️ **Consigne de lane unitaire, à tenir au code** (mesure de la revue ⊥, re-vérifiée **[v2]**) :
`meta-market-signal-response.ts:9` importe son type par `import type { MetaMarketSignalView } from
'./meta-market-read.service';`. Le `type` est **porteur** : il est effacé à la compilation, donc le
constructeur `@Inject(DB)` du service n'est jamais chargé par la lane unitaire. Un `import` **sans**
`type` rouvrirait le piège TD-360 et **viderait la collecte en silence** (`garde-collecte-e2e.mjs:4-8`).
La projection neuve de §4 vit dans **ce même fichier** et doit garder cette forme.

**Énoncé daté à ne pas recopier** : l'`<aside>` de l'atelier (`ecrans-brennar-6.html:5670`) dit encore
« AUCUN ÉNUMÉRATEUR … la route exige le couple `:districtId/:substanceType` ». C'est **périmé pour
l'ardoise** (livrée) et **encore vrai pour la région**. À amender au même commit que ce lot.

---

## 2. Ce que la maquette montre — cadres 104 et 105

Maître : `~/project/atelier3d-mafia/ecrans-brennar-6.html` @**`454f4b6`** (master du jour — **[v2, m7]** :
la v1 épinglait `39818df`, qui est **ancêtre** de master ; les **4** ancres ont été relues à `454f4b6`
et rendent le **même contenu**, `:5614` CSS `.m21-hors-lot`, `:5656`, `:5659`, `:5670`), **ligne 5656**
(cadre 104) et **ligne 5659** (cadre 105) ; étiquettes
`…<span class="m21-hors-lot">hors lot, à venir · TD-1040</span>`
(CSS `:5614`). Extraits lisibles épinglés par le juge :
`Tools/juge-donnees/marche-21/maquette-t2-2026-11-11/mesures/cadre-10{4,5}.lisible.html`.

**Cadre 104 — « le tableau de région »** (= le même écran ㉑, autre panneau) :
- trois fenêtres : `02` `/24` **signaux de région** · `06` **genres d'endroit** · `04` **substances** ;
- en-tête : `genre` puis les 4 substances, **couleurs vives** (chaque substance garde sa teinte) ;
- grille **6 rangées × 4 colonnes = 24 cases** ; rangées = `tidewater, spine, stack, lattice, glass, verge` ;
- **2 cases allumées**, chacune portant un **mot de direction** et **jamais un chiffre** :
  `▲ MONTE` (vert `#43e0c0`, stack × crick) et `= TIENT` (or `#ffd23f`, verge × brindle).
  Le domaine en compte **trois** (M37 du rapport) : `▲ MONTE` / `= TIENT` / `▼ DESCEND` ;
- panneau : *le tableau de région* / **Six genres d'endroit, pas dix-huit quartiers** / la phrase ;
- les 4 onglets de substance (`brindle`/briques …) : **déjà clés** `marche.substance.*` + `marche.forme.*`.

**Cadre 105 — « le mur »** (même géométrie, tout éteint) :
- fenêtres : `00` `/24` rouge · `✕` **vous ne dites rien** · `✕` **on ne dit rien** ;
- en-tête et rangées **grisés** (`#7a838d`), les 24 cases éteintes ;
- panneau rouge `#e0664a` : *le mur* / **Vous ne dites pas vos prix** / « alors on ne vous dit pas les
  nôtres. Ça se rouvre au Coffre, tiroir « le jeu ». »

⇒ Le cadre 105 n'est pas un écran d'erreur : c'est **le même tableau sous une autre cause**, et la
cause est **dite**. Le renvoi est atteignable : la bascule « Dire mes prix au marché » existe et est
câblée — **`Assets/Scripts/Account/Settings/SettingsScreenController.cs:211`**
(`Bascule("Bascule_Marche", Lib("Dire mes prix au marché"), …)`), mesuré à `b92f7723` **[v2, m2]**.
La v1 citait `:43` et `:199` : `:43` est un **commentaire** (socle §5 — une correspondance portée par un
commentaire ne s'asserte pas), et `Section(Lib("Le jeu"))` apparaît **deux fois** (`:189` et `:200`),
donc ne désigne rien à lui seul. **Seule `:211` est le câblage**, et c'est la seule ancre citée ici.

---

## 3. L'écart, classé

| # | écart | classe | traitement |
|---|---|---|---|
| **A1** | **aucun énumérateur de signaux de région** : 24 cases dessinées, la route sert **une** case par appel ⇒ 24 requêtes, et chacune rend des **cents** que l'écran n'a pas le droit d'afficher | **A** (élément absent, et mur R2.2) | §4 — route back neuve |
| **A2** | ㉑ ne dessine **ni** le tableau de région **ni** le mur : 0 ligne de code (le lot ardoise s'arrête aux cadres 101-103/106/146) | **A** | §5 |
| **A3** | **21 textes dessinés sans aucune clé** (les 31 clés `marche.*` ne couvrent que le tableau 18 × 4) | **A** (texte) | §6 — **22** clés : les 21 littéraux de maquette + **1 générée** (état muet, Q1 tranchée) |
| **B1** | **l'ordre des rangées diffère de l'énuméré** : migration `0015:9` déclare `… 'lattice', 'stack' …`, la maquette dessine `… stack, lattice …` | **B** (texte perçu) | §5, décision D3 |
| **B2** | **un troisième état n'est dessiné nulle part** : visibilité **ON** et **0 signal** (compte frais). `00/24` sans `✕ vous ne dites rien` — la maquette ne donne ni cadre ni mots | **B** (élément absent) | **§6, f2 génère** (Q1 **tranchée**, option 1, ruling 08/10 — clé n° 16) **[v2, M5]** |
| **C1** | brightness `.24` du décor, lueurs `box-shadow 0 0 8px`, `letter-spacing` de l'étiquette | **C** | **consigné, ni correctif ni tour de juge** |

---

## 4. CHANGEMENT BACK — dû, additif, sans migration

**Aucun changement de schéma.** `meta_market_signals` porte déjà tout
(`0103_meta_market_signals.sql:22-33` : `region_id, substance, district_profile, aggregated_at,
sample_count, median_price_cents, p10_price_cents, p90_price_cents`, PK composite, index `:42`).

### D1 — la route

`GET /v1/me/meta-market/signals` — **REUSE de la forme de l'énumérateur des lignes**
(`market.controller.ts:104-121`, le patron à suivre, pas à paraphraser) : même garde `JwtAuthGuard`,
même contrôleur versionné, `regionId` **dérivé serveur** comme au `:90` du singulier
(`regionService.getRegion(playerId) ?? REGION_FALLBACK`), **jamais** un paramètre client.

Corps de succès — enveloppe maison `payload.data` (patron recopié de `MarcheDtos.cs` du lot ardoise) :

```
{ district_profiles: string[6], substances: string[4],
  signals: [ { substance, district_profile, trend } ] }
```

**Casse : snake_case INTÉGRAL [v2, M4].** La v1 mêlait `districtProfiles` (camel) et `district_profile`
(snake) **pour la même grandeur, dans le même corps**. Tranché : tout snake, parce que les trois sources
disent la même chose et qu'aucune ne plaide l'inverse —
- `docs/tech/18_api_protocol/envelope_format.md:314` : « **R-EF-2** : JSON-only, UTF-8, snake_case. » ;
- le patron REUSE que ce design désigne sert du snake intégral : `market.controller.ts:117-119`
  (`district_id`, `substance_type`, `lane_confidence_bucket`) ;
- le DTO client du lot ardoise les déclare déjà en snake :
  `MarcheDtos.cs` `LaneConfidenceRowDto { public int district_id; public string substance_type;
  public string lane_confidence_bucket; }` (branche `lot/client1-marche-ardoise-2026-11-11`).

⇒ `district_profiles`, `substances`, `signals[].{substance, district_profile, trend}`. Les camels
existants du domaine (`medianCents`, `visibilityEnabled`) ne sont **ni renommés ni étendus** : la règle
additive du socle §7 interdit de renommer une clé servie, elle n'oblige pas à propager sa casse. Une
casse incohérente est précisément ce que la **forme G** punit (`JsonUtility` jette en silence toute clé
non déclarée) : une seule convention par corps, et la garde R1 asserte l'ensemble de clés.

- **`trend` SEUL.** Aucun `medianCents`/`p10Cents`/`p90Cents`/`sampleCount`/`lastAggregatedAt` ne sort :
  le canon de ㉑ interdit le prix, et Q2 est **tranchée** (§9 — `trend` seul, aucun cent).
  La projection est une fonction **pure** à côté de `toPlayerSignal`, dans
  `meta-market-signal-response.ts`, pour que la route et l'épingle lisent la **même** fonction
  (c'est la raison écrite `:2-3` : le constructeur `@Inject(DB)` n'est pas chargeable par Playwright).
  ⚠️ **`trend` n'est PAS une colonne et ne se REUSE pas de l'ardoise** — sa dérivation est la seule
  pièce non triviale du lot : **voir D4**, qui est normatif sur la requête, la fenêtre et le seuil.
- **Le mur s'applique à l'énumérateur comme au singulier.** La route neuve lit
  `listSignalsWithVisibility(playerId, regionId)`, qui ouvre par **la même règle** que le singulier —
  `isMetaMarketVisible(visibilityEnabled)`, **producteur unique** `meta-market-visibility.ts`, appelé
  par `getSignalWithVisibility` à `meta-market-read.service.ts:220` : visibilité `FALSE` ⇒
  `signals: []`, **avant** toute lecture de la table. ⛔ Un énumérateur qui recopierait la condition au
  lieu d'appeler le producteur **rouvrirait** ce que le singulier ferme, et les deux routes pourraient
  diverger en silence. Les **deux axes restent servis** derrière le mur : le client a besoin de la
  géométrie 6 × 4 pour dessiner le cadre **105** grisé.
- **Le plancher s'applique case par case** (`sample_count < sampleFloor` ⇒ la case est **absente**,
  `:124-130`). Une case absente est un **renseignement**, jamais un bucket neutre fabriqué — c'est la
  règle déjà écrite pour l'ardoise ; aucune case « vide » n'est émise.
- **Les deux axes sont servis**, et c'est la décision D2.

### D2 — pourquoi les axes voyagent dans l'enveloppe

Le client pourrait les dériver de `GET /v1/world/districts` (`distinct(profile)`). **Mesuré** sur le
seed `0016_world_geography_seed.sql` : `{tidewater:3, spine:4, lattice:3, stack:2, glass:3, verge:3}`
= **6 distincts / 18 quartiers** — ça marcherait **aujourd'hui**. Mais c'est un accident du seed :
l'axe du tableau de région est l'**énuméré**, pas les quartiers en jeu. Un profil à 0 quartier ferait
**disparaître une rangée** en silence. ⇒ le back sert les deux axes, les compteurs `06` et `04`
deviennent **comptés** et non codés en dur.

**Domaines fermés, RECOPIÉS de la migration (V15)** — à recopier à nouveau au moment du code :
- `district_profile` — `0015_world_geography_and_clock.sql:9` :
  `CREATE TYPE "district_profile"  AS ENUM ('tidewater', 'spine', 'lattice', 'stack', 'glass', 'verge');`
- `substance_type` — `0017_operational_chain.sql:19` :
  `CREATE TYPE "substance_type"            AS ENUM ('brindle', 'crick', 'hush', 'ash');`
- `trend` — `meta-market-signal-response.ts:18` : `'up' | 'stable' | 'down'` (**3** membres).

6 × 4 = **24**, le dénominateur des deux cadres. ✅

### D4 — `trend` par case : la requête, la fenêtre, le seuil **[v2, B4]**

La v1 disait de la route « REUSE de la forme de l'énumérateur des lignes ». **C'est faux pour `trend`**,
et c'est la seule pièce non triviale du lot. `me/market/lanes` projette **une colonne d'une seule
requête** (`market.controller.ts:113-121`). `trend` n'est **pas une colonne** : `meta_market_signals`
porte `sample_count, median_price_cents, p10_price_cents, p90_price_cents` (`0103:22-33`), rien d'autre.

**Ce que fait le singulier, lu au corps** (`meta-market-read.service.ts`, ancres re-mesurées **[v2]**) :

| étape | ancre | ce qu'elle fait |
|---|---|---|
| 1 | `:98-109` | la **dernière** ligne de la clé, `ORDER BY aggregated_at DESC LIMIT 1`, **sans borne de temps** |
| 2 | `:111-117` | aucune ligne ⇒ `'insufficient_signal'` |
| 3 | `:124-131` | `latest.sample_count < this.tunables.sampleFloor` ⇒ `'insufficient_signal'` (plancher **5**, `meta-market.tunables.ts:99-105`, `resolveInt('meta_market.sample_floor', …, 5)`) |
| 4 | `:136-147` | **une requête SQL par clé** : `SELECT median_price_cents … WHERE region_id = … AND substance = … AND district_profile = … AND aggregated_at >= NOW() - INTERVAL '7 days' ORDER BY aggregated_at ASC` |
| 5 | `:170-180` | `_computeTrend(rows)` : `if (rows.length < 2) return 'stable';` puis `BigInt(rows[0])` contre `BigInt(rows[rows.length-1])` |

**Le mode d'échec que la v1 rendait probable.** Un coder qui suit « le patron des lignes » écrit un
`DISTINCT ON (substance, district_profile) … ORDER BY aggregated_at DESC` — **une** ligne par case — et
passe chaque ligne à la projection. `_computeTrend` sur une liste d'**une** ligne rend `'stable'` : les
24 cases porteraient **`= TIENT`**, `▲ MONTE` et `▼ DESCEND` ne seraient **jamais** rendus en
production, et aucune garde de §7 ne le verrait (R3/R4/R6 travaillent sur des corps **fabriqués**).
Une grille toujours « = TIENT » est un **écran mensonger**, pas un détail.

**D4.1 — la requête : UNE passe, deux bornes par case.** Pas 24 allers, pas un `DISTINCT ON` seul :

```sql
WITH fenetre AS (
  SELECT substance, district_profile, sample_count, median_price_cents,
         first_value(median_price_cents) OVER w                                   AS plus_vieux,
         count(*)    OVER (PARTITION BY substance, district_profile)              AS lignes_fenetre,
         row_number()OVER (PARTITION BY substance, district_profile
                           ORDER BY aggregated_at DESC)                           AS rang
    FROM meta_market_signals
   WHERE region_id = $1
     AND aggregated_at >= NOW() - INTERVAL '7 days'     -- MÊME fenêtre que le singulier (:142)
  WINDOW w AS (PARTITION BY substance, district_profile ORDER BY aggregated_at ASC
               ROWS BETWEEN UNBOUNDED PRECEDING AND UNBOUNDED FOLLOWING)
)
SELECT substance, district_profile, plus_vieux, median_price_cents AS plus_recent
  FROM fenetre
 WHERE rang = 1 AND lignes_fenetre >= 2 AND sample_count >= $2   -- $2 = tunables.sampleFloor
```

**D4.2 — le seuil : `lignes_fenetre >= 2`, sinon la case est ABSENTE.** C'est la décision du lot, et
elle **diverge volontairement** du singulier : là où `getSignal` rend `'stable'` par défaut (`:171`), le
pluriel **omet la case**. Raison : dans le singulier, `trend` décore un prix ; ici, la direction **est**
tout le contenu de la case. Une case fraîche qui afficherait `= TIENT` donnerait au joueur un
**renseignement faux**, et §5 prend soin de distinguer « muet » de « ça tient ». La règle est celle que
le lot ardoise applique déjà aux lignes : **une case absente est un renseignement, jamais un bucket
neutre fabriqué**.

**D4.3 — l'invariant qui tient les deux routes ensemble.** *Le pluriel ne dit jamais rien que le
singulier ne dirait pas au même joueur au même instant.* Formellement : pour toute case servie par le
pluriel avec la direction `d`, `GET /v1/me/meta-market/signal` sur la même paire rend un `signal` dont
`trend == d`. C'est ce qui porte l'argument R2.2/P5 : le pluriel est un **sous-ensemble** strict de ce
que le singulier sert déjà, donc il n'ouvre aucune surface d'information neuve.
**Les trois prémisses de l'invariant, chacune vérifiable :**
1. **même fenêtre** — `NOW() - INTERVAL '7 days'`, recopiée de `:142` ;
2. **même dernière ligne** — une ligne hors fenêtre est forcément plus **vieille** que toute ligne dans
   la fenêtre ; donc dès que la fenêtre est non vide, `rang = 1` **est** la ligne que `:98-109` prend
   sans borne de temps. (Fenêtre vide ⇒ `lignes_fenetre = 0 < 2` ⇒ case absente : le pluriel se tait.)
3. **même fonction de décision** — `_computeTrend` ne lit que `rows[0]` et `rows[rows.length-1]`
   (`:174-179`, relu). Lui passer **les deux bornes** d'une fenêtre de `n ≥ 2` lignes est donc
   **exactement** équivalent à lui passer les `n` lignes. Ce n'est pas une paraphrase : c'est la lecture
   du corps.

**D4.4 — producteur unique, et il doit être chargeable sans pile.** `_computeTrend` est `private`
(`:170`). Le lot l'**extrait** en fonction pure exportée dans `meta-market-signal-response.ts` (le
fichier qui existe déjà pour cette raison, `:2-3`), et `_computeTrend` **délègue** — patron maison
`meta-market-visibility.ts`, « PRODUCTEUR UNIQUE », cité par `meta-market-read.service.ts:217-218`.
Ainsi la route, le singulier et l'épingle unitaire lisent **la même** décision.
⚠️ Le fichier importe déjà `MetaMarketSignalView` en `import type` (§1) : l'import inverse (service →
fichier de projection) est un import **de valeur**, l'autre sens reste **de type**, donc effacé — pas de
cycle à l'exécution. Ne pas transformer le `import type` en `import`.

### D5 — la marche V18, écrivains comptés PAR MAILLON **[v2, M1]**

| maillon | écrivains | détail, re-mesuré au tip `bb8b9f10` |
|---|---|---|
| `meta_market_signals` | **2** | `meta-market-aggregation.service.ts:161` `.insert(metaMarketSignals)` — **PRODUCTION** · `meta-market-test.controller.ts:478` — seam `_test` |
| déclencheur | **1** | `MetaMarketTickService.onApplicationBootstrap` enregistre `META_MARKET_AGGREGATION_TICK` en **HOURLY/4** (`meta-market-tick.service.ts:61-71`) ; `aggregated_at` = **borne d'heure UTC** (`meta-market-aggregation.service.ts:18-19`) |
| `meta_market_contributions` | **2** | `meta-market-contribution.service.ts:155` — **PRODUCTION** · `meta-market-test.controller.ts:570` — seam `_test` |
| appelant de production de `recordDeal` | **1** | `SellingSellService` → `this.metaMarketContribution.recordDeal(…)` (`selling-sell.service.ts:324-325`) ; le seul autre appelant du dépôt est le seam `_test` (`meta-market-test.controller.ts:825`) |

⇒ **La chaîne est VIVANTE** : ce n'est pas une chaîne morte, et c'est à porter au crédit du lot. Mais
**trois préconditions** la gouvernent, qu'aucune version du design ne comptait :

1. **plancher 5** — `meta-market.tunables.ts:99-105` (`'meta_market.sample_floor'`, défaut **5**,
   plage 3..20) ; il mord sur la **dernière** ligne seulement (`:122-133`).
2. **le compte d'une case n'est PAS un cumul d'heure : c'est le compte d'UN passage de tick**
   **[v3, MAJOR-B — énoncé de la v2 PARAPHRASÉ, V17]**. La v2 décrivait la précondition comme
   « 5 contributeurs distincts dans la même heure de bucket, puis un tick horaire » : **la partie
   "heure" est fausse**, et dans le sens qui rend la condition **plus dure**. Les quatre pièces du
   mécanisme réel, chacune lue au corps :
   - **le rate-limit est bien horaire, et c'est tout ce qui l'est** : SELECT-guard sur
     `(contributor_hash, substance, district_profile, bucket_hour)`
     (`meta-market-contribution.service.ts:128-152`), où `bucket_hour` est une **heure UTC réelle**
     (`:112-115`, `:175`) ⇒ un joueur ne peut compter **qu'une fois par heure réelle** sur une paire ;
   - **l'agrégation ne filtre pas par `bucket_hour`** : `:140-141`, « *No bucket_hour filter: aggregate
     ALL pending contributions for this signal key* » — elle prend **tout ce qui est en attente** ;
   - **elle CONSOMME** : `:186-192`, `delete(metaMarketContributions)` sur la clé agrégée ⇒ la table
     d'attente est **vidée à chaque passage** ;
   - **l'UPSERT ÉCRASE, il n'accumule pas** : `:179-184`, `set: { sample_count: stats.sampleCount, … }`,
     et la PK contient `aggregated_at` = **borne d'heure UTC réelle** (`0103:32`) ⇒ tous les passages
     d'une même heure réelle écrivent **la même ligne**, chacun **remplaçant** `sample_count` par le
     compte de **son seul** passage.
   - **et le tick est horaire en temps de JEU** : `Cadence.HOURLY` (`meta-market-tick.service.ts:66-71`)
     avec `T.tick.real_seconds_per_game_minute` = **2** par défaut (`citysim/citysim-tunables.ts:24`)
     ⇒ 1 heure de jeu = **120 s réelles** ⇒ le tick passe **toutes les ~2 minutes réelles**.

   ⇒ **La précondition réelle** : `sample_count` d'une case = le nombre de contributeurs distincts
   présents dans **une seule fenêtre de tick, soit ~2 minutes réelles** — jamais le cumul d'une heure.
3. **`ash` n'a aucun écrivain de production — 0, mesuré [v2]**, et la raison est plus forte que celle
   qu'avançait la revue : non seulement `SellingSellService.runMinuteTick` écarte toute substance de
   luxe avant `recordDeal` (`selling-sell.service.ts:133-139`, `(d) => !isLuxurySubstance(d.substance_type)`),
   mais **le seul autre chemin de vente d'`ash`** — les rendez-vous `operational/ash/` — **ne cite le
   méta-marché nulle part** (`grep -rn "metaMarket\|meta_market\|MetaMarket" src/operational/ash/` ⇒
   **0 hit**). Donc aucune contribution `ash` n'est jamais écrite par la production.

**Ce que le joueur voit quand les données sont rares — la décision, pas le détail.**
**Re-dérivé sur le mécanisme corrigé [v3, MAJOR-B]**, la condition pour qu'une case soit servie se
décompose en **deux** termes très inégaux — et c'est le premier qui tue :
- **(i) le plancher, sur la DERNIÈRE ligne seulement** (`:124-131`) : **5 contributeurs distincts sur
  la même paire dans UNE fenêtre de tick (~2 min réelles)**. Dur, et **plus** dur que ce que la v2
  écrivait. Comme le rate-limit est **horaire**, ces 5 contributeurs sont nécessairement **5 joueurs
  différents** — un joueur ne peut pas se compter deux fois dans l'heure.
- **(ii) `lignes_fenetre >= 2`** (D4.2) : **bon marché**, et la v2 le surévaluait. Une ligne existe par
  **heure UTC réelle** où au moins un passage a agrégé quelque chose (l'`aggregated_at` de la PK est
  une borne d'heure **réelle**) ⇒ `lignes_fenetre` compte des **heures réelles distinctes avec
  activité**, au plus 168 sur 7 jours, et **non** des « buckets de 5 ». Deux heures actives dans la
  semaine suffisent.
⇒ **Le goulot est (i), et lui seul.** La direction, elle, compare la médiane de la plus vieille ligne
de la fenêtre à celle de la plus récente — deux heures actives aux médianes différentes.
⇒ **Conséquence de l'écrasement** (`:179-184`) : une case **clignote**. Allumée au passage de tick où 5
joueurs ont vendu, **éteinte** au passage suivant (~2 min plus tard) où un seul a vendu, puisque le
même `aggregated_at` est réécrit avec le compte du dernier passage. Comportement **préexistant** et
**commun au singulier** — donc **pas un défaut de ce design** — mais il faut le savoir avant de lire
une capture : consigné en **TD-1200**.

⇒ quatre conséquences écrites ici plutôt que découvertes à l'écran :
- **la 4ᵉ colonne (`ash`) est structurellement éteinte.** Elle se dessine quand même, **nommée et
  éteinte** : c'est la décision **déjà écrite dans le code pour cet écran**, à ne pas re-trancher —
  `market.controller.ts:105-113` : « *The client (screen ㉑, not built yet) is to draw the `ash` column
  named and UNLIT: it is a fact of the board, not a hole.* » Un trou de 6 cases sur 24 est un **fait du
  tableau**, pas une panne — dette **TD-1204**, reclassée **forme A, hors ㉑** (§8).
- **en monde mono-joueur, la grille est TOUJOURS `00/24`, à TOUT point de la plage ratifiée.** Aucune
  suite, aucune démo à un joueur ne peut allumer une case : `sample_count ≤ 1`, et le plancher ne
  descend pas sous **3** (`meta-market.tunables.ts:54`, plage **3..20**) — le rate-limit horaire
  interdit qu'un même joueur compte deux fois. L'état que le joueur voit en jeu normal est donc l'état
  **muet** (§5.3) — c'est lui, pas le cadre 104, qui est le cas courant, et c'est pourquoi Q1 (ses
  mots) est tranchée et servie. **C'est la mesure qui a produit le gel** (en-tête, §7bis).
- **l'atteignabilité du cadre 104 en production n'est PAS mesurée** et ne peut pas l'être depuis ce
  dépôt : elle dépend du nombre de joueurs réels vendant la même substance dans le même genre d'endroit
  **dans la même fenêtre de ~2 minutes réelles**. Dit comme tel, avec son **détecteur** (**TD-1200**) :
  une requête d'ops
  `SELECT region_id, substance, district_profile, count(*) FROM meta_market_signals WHERE aggregated_at
  >= NOW() - INTERVAL '7 days' GROUP BY 1,2,3 HAVING count(*) >= 2` — tant qu'elle rend **0 ligne**, le
  cadre 104 n'est **jamais** rendu en vrai, et le lot n'aura livré qu'un écran **vérifié** sans être
  **vu**. ⛔ Ce n'est pas une raison de ne pas le livrer : c'est une raison de ne pas **conclure** du
  vert des gardes que le joueur voit quelque chose.

### D6 — l'isolation de la falsifiable sous co-tenance **[v2, M2]**

**La table est GLOBALE** : `db/schema/meta_market.ts:15` — « *GLOBAL table: no player FK.* » — et
`region_id` est **dérivé du pays** : `region.service.ts:151` `if (!country) return REGION_FALLBACK;`,
`:45` `export const REGION_FALLBACK = 'unknown'`. Sans lecteur d'IP, **tous** les joueurs de test
partagent `'unknown'`.

**La population co-tenante, recomptée [v2]** : **25** fichiers de `tests/e2e` citent le domaine, dont
**22** sont des `.spec.ts` — mais **8** seulement **écrivent** `meta_market_signals` (socle §7 :
« avant *ce compte est protégé*, énumérer tout ce qui écrit dessus ») : les **7** qui appellent un seam
(`seed-signal`, `seed-contribution`, `record-deal`, `run-aggregation`) et **`meta_market_admin_endpoints.spec.ts`**,
qui écrit en **SQL littéral** (`:150-157`, `INSERT INTO meta_market_signals … VALUES ('${regionId}',
'brindle', 'tidewater', NOW(), …)`) **et supprime** (`:482`, `DELETE FROM meta_market_signals WHERE
region_id = 'eu-west' AND substance = 'brindle' …`).

**Règle de f2 du 12/11, appliquée** (mesure BACK-4, `lot/b4-districts` @`46f0b196`,
`tests/e2e/_helpers/districts-reserves.ts`) : *« une assertion FILTRE SUR SES PROPRES IDENTIFIANTS
(anti-vacuité "mon id y est", puis "mon id n'y est plus"). Une paire exclusive est un CLIQUET, pas une
preuve d'absence de voisin. »* Et : *« Sur une table … qu'une route `_test` mutante sait écrire, AUCUNE
réservation ne protège. »* ⇒ **aucune réserve de région n'est demandée ni ne protégerait** :
`meta_market_signals` a **5 seams mutants** (`seed-signal`, `seed-contribution`, `record-deal`,
`run-aggregation`, `clear-contributions`, `meta-market-test.controller.ts:444/542/797/926/1174`).

**Le registre `districts-reserves.ts` n'est PAS un fichier de ce lot, et c'est mesuré** : son critère
d'appartenance, recopié de son en-tête, est « *table à colonne `district_id` dont la ligne n'est pas
scopée par un joueur* ». `meta_market_signals` n'a **pas** de colonne `district_id` (`0103:22-33` :
`region_id, substance, district_profile, aggregated_at, sample_count, …`) — son axe est le **profil**,
pas le district — et il n'est pas dans `TABLES_GLOBALES`. Le lot n'ajoute **aucun SQL d'écriture** dans
`tests/e2e` (il passe par les seams) et n'appelle **pas** `resetLanePricingStateForDistricts`. ⇒ rien à
y enregistrer. *(Si un jour `meta_market_signals` rejoint ce registre, ce sera un lot à lui : la liste
est portée par la garde `tests/unit/e2e_infra/districts_reserves_unit.spec.ts`, pas par ce design.)*

**Ce que chaque couche prouve donc, et ce qu'elle ne prouve pas :**

| couche | ce qu'elle asserte | pourquoi elle tient sous co-tenance |
|---|---|---|
| **unité** (sans pile) | les **trois** directions : la fonction pure de D4.4 sur `(plus_vieux, plus_recent, lignes_fenetre)` — table de cas, dont `lignes_fenetre < 2` ⇒ case **omise** | aucune base, aucun voisin. **C'est ici, et nulle part ailleurs, que `▲`/`=`/`▼` sont prouvés** |
| **moteur** (E2E) | « **ma paire y est** » puis « **ma paire n'y est plus** » : la spec sème **ses propres** bornes sur **sa** paire, force la région de **son** joueur, et ne lit que les lignes de `signals` dont `(substance, district_profile)` **est la sienne** | ne lit jamais le **cardinal** de `signals`, jamais une **absence globale** |
| **parcours** (routes joueur seules) | l'**ensemble de clés** de l'enveloppe et de chaque ligne, et le **cardinal des deux axes** (6 et 4 — domaines **fermés**, pas une population) | vrai quel que soit l'état de la table ; non vacuous car les axes sont **toujours** servis, mur compris |

**L'amorçage, nommé.** La spec moteur prend la paire **(`hush`, `stack`)** et la région **`me-af`**.
Mesuré **[v2]**, et dit pour ce que ça vaut : sur les **8** écrivains, **19** des 24 paires sont déjà
nommées par au moins un d'entre eux ; **5** ne le sont par aucun — `(brindle, stack)`, `(crick, stack)`,
`(hush, lattice)`, `(hush, stack)`, `(ash, stack)` — et **5** des 10 régions seedées
(`0102_region_geo.sql:46-55`) ne sont citées **nulle part** dans `tests/e2e` : `eu-east`, `oce`,
`me-af`, `ap-ne`, `ap-sc`. ⛔ **Ce n'est pas une réservation et ça ne protège de rien** : c'est une
**borne basse** d'écrivains mesurés — et **non durcie [v3, m6]** : le littéral `stack` est aussi le mot
anglais du *docker stack* dans ces specs (« *the REAL dockerized game-back stack* », « *waitForStack* »
— aucun de ces hits ne désigne un genre d'endroit), donc la co-occurrence **sur-compte** les paires
« nommées » et **sous-compte** les libres. Sans conséquence ici, parce que **rien ne repose sur ce
chiffre** : ce qui n'y figure pas n'est pas « libre », c'est « non vu »
(mot pour mot le registre de BACK-4). `'eu-west'` est **exclu** par prudence — son `DELETE`
(`meta_market_admin_endpoints.spec.ts:482`) est scopé **région + substance**, pas la région entière,
mais l'éviter ne coûte rien **[v3, m4]** et `'unknown'` aussi (région par défaut de **tout** joueur de
test). Contraintes recopiées de la migration (**V15**) : `region_id varchar(16) NOT NULL REFERENCES
region(region_id)` (`0103:23-24`) ⇒ la région doit être **seedée** et tenir en **16 caractères** —
`'me-af'` : 5 caractères, seedée **`0102:53`** (**[v3, m5]** — `:52` est `oce` ; **S7** relit `:53`). La région se force par
`POST /v1/_test/meta-market/assign-region` `{playerId}` + en-tête `X-Test-Force-Region` (signature
**relue** au corps, `meta-market-test.controller.ts:334-360`, socle §7), et les bornes se sèment par
`POST /v1/_test/meta-market/seed-signal` `{regionId, substance, districtProfile, aggregatedAt,
sampleCount, medianPriceCents, p10PriceCents, p90PriceCents}` (`:444-468`, **tous requis**, 400 sinon).

**Les deux chemins par lesquels un voisin peut quand même faire rougir la spec moteur**, nommés pour
qu'un rouge soit **attribuable** plutôt que mystérieux (socle §7) : (a) un voisin qui sèmerait une ligne
**plus récente** sur `(me-af, hush, stack)` déplacerait `rang = 1` et **changerait la direction** — c'est
pourquoi la direction n'est **pas** assertée là ; (b) un voisin qui sèmerait une dernière ligne
`sample_count < 5` sur la même paire **masquerait** la paire (plancher sur la dernière ligne). ⇒ la spec
moteur **imprime** ce qu'elle a vu (paire, bornes, direction) avant d'asserter : un dispositif
conditionnel imprime s'il s'est activé.

### Falsifiables du ticket back **[v2, M3]**

**Statiques — dues au lot, sans pile, sans gate** (V14 : « APPROVED, design ou lot = case statique
cochée ») :

| # | falsifiable | contrôle positif (ce qui DOIT rougir) |
|---|---|---|
| **S1** | `python3 tests/e2e/conventions/_en-egal-fr.py` sort **0** et `VIOLATIONS (en == fr, NON CLASSÉE) : 0` avec les 22 clés et les **7** entrées de classement (§6) | retirer **une** des 7 entrées du classement ⇒ la clé reparaît en violation et l'oracle sort **1** (`:202-204`, `:266`) |
| **S2** | l'ancre `body-field-classes.ts:247` re-dérivée après insertion : simulation de `param_pipes_structural.spec.ts` test (e) (`WINDOW = 3`, `:485-486`, `checkAnchor` `:576-581`) ⇒ **≥ 1 ligne de CODE** portant `enabled` dans la fenêtre | rejouer la simulation sur l'arbre **sans** le ré-ancrage ⇒ « aucune ligne de CODE … dans une fenêtre de ±3 » (cf. B1 ci-dessous : la rupture est arithmétique, `N ≥ 5`) |
| **S3** | `_scanner-sweep.py` rend **181** et **58** (§ *Épingles* ci-dessous) | le rejouer sur l'arbre **sans** les deux specs neuves ⇒ **179 / 57**, et le diff des deux listes ne nomme **que** les deux fichiers neufs |
| **S4** | `tsc` : le `.map((row): RegionSignalRow => …)` fait mordre le contrôle d'excédent — patron **recopié** de `market.controller.ts:117` (« *`: LaneConfidenceRow` on the callback makes the excess-property check bite* ») | ajouter `median_price_cents` à l'objet rendu ⇒ **TS2353**, pas une clé servie en silence |
| **S5** | `node scripts/.../garde-collecte-e2e.mjs` : la lane unitaire collecte toujours ses specs | transformer le `import type` de `meta-market-signal-response.ts:9` en `import` ⇒ la collecte se **vide** (`garde-collecte-e2e.mjs:4-8`) |
| **S6** | unitaire `marche_mots_region_unit.spec.ts` : la fonction pure de D4.4 sur une table de cas — `('100', '120', 2) ⇒ 'up'` · `('120', '100', 2) ⇒ 'down'` · `('100', '100', 2) ⇒ 'stable'` · `lignes_fenetre < 2 ⇒ case OMISE` ; et la projection rend **exactement** `{substance, district_profile, trend}`. ⚠️ **Les deux bornes sont des CHAÎNES [v3, m2]** : `median_price_cents` est `bigint` (`0103:28`), donc rendu en `string` par le driver — c'est la signature que `_computeTrend` déclare déjà (`:170`, `rows: { median_price_cents: string }[]`) et qu'il convertit par `BigInt()` (`:174-175`). La fonction extraite garde ce type ; un `>` posé sur les chaînes rendrait `'9' > '100'` **vrai** | amputer le dictionnaire d'une direction, rendre `'stable'` à `lignes_fenetre = 1`, **ou comparer les deux bornes sans `BigInt()`** (cas `('9', '100', 2)` qui doit rendre `'up'`) ⇒ rouge |
| **S7** | **V15, recopie** : la région d'amorçage de la spec moteur est dans le seed `0102:46-55` **et** tient en `varchar(16)` (`0103:23`) ; les deux énumérés du corps sont recopiés de `0015:9` et `0017:19` | une région inventée (`'m21-run'`) ⇒ **23503** FK à l'INSERT, muet au compilateur — le contrôle est un `python3` qui relit les deux migrations, pas une relecture à l'œil |

**Au gate, pas au lot** (socle §1 : aucun E2E par lot ; elles sont **nommées** ici pour que le
relecteur ⊥ du ticket back ait quelque chose à confronter) : la spec **moteur** (D6, « ma paire y est »
/ « ma paire n'y est plus », avec le mur basculé sur **le seul** jeton `meta_market_visibility_enabled`)
et la spec **parcours** (ensemble de clés + cardinal des deux axes). La clé interdite qui doit rougir :
`median_cents` ou `medianCents` **dans le corps de l'énumérateur**.

⚠️ **NORMATIF, et les deux specs en portent un [v3, m1]** : **#6 (moteur)** porte le scanner de
**fuite** (`FORBIDDEN_*` / `assertNo…` / `deepValues` — « aucun cent ne sort »), **#7 (parcours)**
porte l'épingle d'**ensemble de clés** (`Object.keys(…).sort()`). Ce n'est pas un détail de rédaction :
le compte de B2 (**179 → 181**) suppose **deux** fichiers neufs porteurs d'un scanner. Si la spec
moteur finissait **sans** scanner, le total vaudrait **180** et `instruments_pins.spec.ts:252`
partirait **rouge** — un rouge dont la cause serait cherchée dans l'instrument, pas dans la spec.

### Épingles d'instruments que le lot DÉPLACE **[v2, B1 + B2]**

**B1 — l'ancre `body-field-classes.ts:247`.** Population de la classe (ancres `chemin:ligne` vers un
fichier que le lot édite), balayée sur **tout le dépôt** et non sur un seul répertoire :
**1 entrée gardée**, deux ancres (`at` **et** `evidence`), toutes deux dans le fichier **#1**
(`'PUT|/v1/me/meta-market/visibility|enabled': { … at: 'operational/meta_market/meta-market.controller.ts:119',
… evidence: 'meta-market.controller.ts:119-120 …' }`). **Recalage chiffré, re-simulé [v2]** sur le
fichier réel au tip :

```
fenêtre de `at` (:119, ±3)            = 116..122
fenêtre de `evidence` (:119-120, ±3)  = 116..123
lignes de CODE (non-commentaire) portant `enabled` dans 116..123 : 4
   118: ): Promise<{ visibilityEnabled: boolean }> {
   121: rejectUnknownFields(body as unknown as Record<string, unknown>, ['enabled']);
   122: if (typeof body?.enabled !== 'boolean') {
   123: throw new ApiError('VALIDATION_FAILED', { message: 'enabled must be a bo…
⇒ première occurrence = 118 ; insérer N lignes au-dessus la porte à 118+N
⇒ `at` casse dès 118+N > 122, soit **N ≥ 5** ; `evidence` dès 118+N > 123, soit **N ≥ 6**
```

Le handler `signal` existant fait **35** lignes à lui seul (`:72-106`) et les interfaces du fichier sont
déclarées en tête (`:40-62`) : une route neuve + son interface de réponse dépassent 5 lignes **dans
toutes les formes**. ⇒ `tests/e2e/conventions/body-field-classes.ts` entre dans les fichiers touchés,
avec la consigne : **re-dériver les deux ancres du fichier édité** (`grep -n "typeof body?.enabled"`),
écrire `at: '…:<L>'` et `evidence: '…:<L>-<L+1> …'`, et **re-jouer S2**. Sans ça le lot part rouge au
gate et V14 ne le voit pas (aucun E2E par lot).
**La population de la classe — 5 ancres, et 3 d'entre elles SONT lues par une garde [v3, MAJOR-A].**
La v2 écrivait « **deux** ancres non gardées … dans les 135 ancres NUES … aucune garde ne les
protège » : **les trois affirmations étaient fausses**, et une ancre manquait. Re-mesuré :

| # | ancre | pointe | gardée par |
|---|---|---|---|
| 1-2 | `body-field-classes.ts:247`, champs `at` **et** `evidence` | `meta-market.controller.ts:119` (+`:119-120`) | `param_pipes_structural.spec.ts` test (e), fenêtre ±3 — **rouge** si l'ancre sort de la fenêtre |
| 3 | **`back.md:169`** | **`meta-market.controller.ts:76`** = la ligne `@Get('me/meta-market/signal')` du fichier **#1** | `_checklist-anchor-sweep.py`, épinglé `instruments_pins.spec.ts:910-919` |
| 4 | `back.md:1240` | `meta-market-read.service.ts:8` | idem |
| 5 | `front.md:1738` | `meta-market-read.service.ts:8` | idem |

- **Elles ne sont pas NUES.** Le motif de qualification, **recopié** du script
  (`_checklist-anchor-sweep.py:106`) : `QUAL = re.compile(r'`([a-zA-Z0-9_./-]+\.ts)(?::(\d+)(?:-(\d+))?)?`')`
  — un **nom de fichier `.ts` suivi d'un numéro** qualifie ; `BARE` (`:107`) ne prend que les `` `:N` ``
  **sans** nom de fichier. `` `meta-market-read.service.ts:8` `` et `` `…meta-market.controller.ts:76` ``
  portent les deux ⇒ elles sont dans les **180 QUALIFIÉES**, jamais dans les 135 NUES.
- **Une garde les lit** : `instruments_pins.spec.ts:910` joue le balayage, `:917` plancher
  `≥ 100` sur `qualifiees`, **`:918` `expect(Number(derivees), …).toBe(0)`**, `:919`
  `justes == qualifiees`. ⇒ « aucune garde ne les protège » était **faux**.
- **Ce que la garde attrape, et ce qu'elle laisse passer** — c'est ce qui en fait un MAJOR et non un
  BLOCKING : le script compare la ligne citée au **dernier commit du document**. Si le lot commite
  `back.md`/`front.md` **avec** le code, les deux lectures se font dans un code identique ⇒
  `derivees = 0`, **vert**, même si l'ancre est devenue fausse. L'en-tête du script le dit lui-même
  (« fausser une ancre à la main le laisse vert »). ⇒ pas de rouge, mais une ancre **fausse en
  silence** — et `:76` comme `:8` se décalent dès que le lot insère une ligne au-dessus (les
  interfaces du contrôleur sont déclarées en tête, `:40-62` ; la convention du service est de
  documenter chaque méthode dans l'en-tête, `:6` et `:15`).
⇒ **5 ancres à re-dériver au même commit que le code**, pas 4, dont **`back.md:169`** que la v2 ne
nommait nulle part. Comptes de la classe : **1 table gardée** (2 ancres, garde **rouge**) + **3**
ancres de checklist (garde **verte mais fausse**, et `derivees` **doit** rester à 0).

**B2 — les deux épingles exactes de `_scanner-sweep.py`.** **Base recomptée [v2]**, V2 (`$( )`, jamais
une lecture de terminal) : `179 spec files with a scanner` · `57 spec files with a scanner touching
['session/open']` — et non 178/56 : le lot **routes sauvées** (`parcours/routes_sauvees_bandes.parcours.spec.ts`)
les a bumpées le 12/11, commentaire daté à l'appui (`instruments_pins.spec.ts:249-251`). Les deux
épingles sont **exactes** : `:252` `expect(mAll![1], '179 fichiers').toBe('179')` et `:271`
`['session/open', 'session/open', '57']` (table `const motifs` `:259-277`, entrées `:266-276`),
consommée par la boucle `:278-283`.

Ce que le lot ajoute, et **pourquoi chaque compte bouge, mesuré un par un** :

| compte | base | après | cause |
|---|---|---|---|
| fichiers à scanner | **179** | **181** | les **2** specs neuves portent un scanner : #6 une épingle de fuite (`FORBIDDEN_*` / `assertNo…` — « aucun cent ne sort »), #7 une épingle d'**ensemble de clés** (`Object.keys(…).sort()`), les deux formes que `_scanner-sweep.py:11` reconnaît. **Aucune** des 12 specs `meta_market` existantes ne porte de scanner aujourd'hui (mesuré : la sortie de l'instrument n'en cite aucune) ⇒ ce sont bien **2 entrées neuves**, pas des fichiers déjà comptés |
| `session/open` | **57** | **58** | **+1 seulement** : le **parcours** porte `/v1/session/open` par construction (socle §5, couche 2). La spec **moteur** ne le porte **pas** : les 12 specs `meta_market` existantes n'appellent **jamais** `session/open` (mesuré : `grep -rln "session/open" tests/e2e/operational/meta_market/` ⇒ **0 fichier**) — elles frappent leur propre JWT (`seedBarePlayer` + `playerTokenFor`, `meta_market_player_signal.spec.ts:110-121`), et la spec neuve suit ce patron |
| les **7** autres motifs (`:266-276`) | 44 · 35 · 11 · 6 · 5 · 4 · 3 | **inchangés** | aucune route des deux specs neuves ne matche `building/:id`, `/v1/lieutenants`, `exceptions/queue\|escalations`, `/heat$`, `interior`, `/v1/progression`, `autonomy-reports`. **Un delta non uniforme** — c'est la convention du fichier, et c'est ce qui distingue « la population a grandi » de « un compteur dérive » |

⇒ `tests/e2e/conventions/instruments_pins.spec.ts` entre dans les fichiers touchés, avec les **deux**
comptes à bumper **et leur commentaire daté** (convention maison : chaque bump porte sa raison,
`:97-107`, `:243-251`), et le **témoin** exigé par le fichier : l'instrument rejoué sur l'arbre **sans**
les specs neuves doit rendre **179 / 57** (= S3).

*Vérifié NÉGATIF, rien à faire* **[v2]** : `_name-interface-sweep.py` reste à **92 = 17/73/2** — son
motif ne retient qu'une interface portant un **champ d'identité d'entité**
(`ID_FIELDS = {building, building_id, dealer, dealer_id, node, node_id, route_id, leg_id, lieutenant_id}`,
`:21`, `:85`), et `{substance, district_profile, trend}` n'en porte aucun · les pins de
`route-inventory.ts` et `_live-param-sweep.py --inventory` sont des **planchers** (`≥174/≥78/≥80`,
`≥80/≥18/≥117`) qu'une route de plus laisse verts · `en_egal_fr.spec.ts` ne porte **aucune épingle
exacte de population** (ses comptes sont des `toBeGreaterThanOrEqual` et des `… : 0`), donc +22 clés et
+7 classements ne la bougent pas tant que le classement est complet.

### Fichiers back touchés — **12**, dont 3 neufs **[v2 : 8 → 12]**

| # | fichier | nature |
|---|---|---|
| 1 | `services/game-back/src/operational/meta_market/meta-market.controller.ts` | M — la route |
| 2 | `…/meta-market-read.service.ts` | M — `listSignalsWithVisibility` (même porte, même fenêtre) ; `_computeTrend` **délègue** (D4.4) |
| 3 | `…/meta-market-signal-response.ts` | M — projection `trend` seul **+ la fonction pure de direction**, épinglables sans pile |
| 4 | `services/game-back/src/i18n/string_table.ts` | M — **22** clés × 2 bundles (§6) |
| 5 | `tests/e2e/conventions/_en-egal-fr-classement.txt` | M — **7** entrées (**6** `NOM_PROPRE` + **1** `MOT_IDENTIQUE`) |
| 6 | `tests/e2e/operational/meta_market/meta_market_region_enumerateur.engine.spec.ts` | **NEW** — couche moteur (socle §5 : le nom porte la couche) |
| 7 | `tests/e2e/parcours/marche_region_mur.parcours.spec.ts` | **NEW** — ensemble de clés + cardinal des axes |
| 8 | `tests/unit/i18n/marche_mots_region_unit.spec.ts` | **NEW** — mots **et** fonction pure de direction (S6) |
| 9 | `tests/e2e/conventions/body-field-classes.ts` | M — **B1**, ré-ancrage de `at` **et** `evidence` |
| 10 | `tests/e2e/conventions/instruments_pins.spec.ts` | M — **B2**, `179 → 181` et `57 → 58`, commentaires datés |
| 11 | `back.md` | M — l'item de surface du maillon (socle §9.1) **et** l'ancre `:1240` à re-dériver |
| 12 | `front.md` | M — l'ancre `:1738` à re-dériver ; la ligne ㉑ reste `[ ] monté` (détecteur de TD-1040) |

⇒ Volume suffisant pour **sa propre revue ⊥ et son propre ticket back** (ruling 11/11 : revue à chaque
ticket). Le client ne se code qu'une fois cette route **dans le cumul**.
**Aucune migration.** Le schéma porte déjà tout (`0103:22-33`) ; si le code en faisait apparaître une,
son numéro est **à demander** — il ne se devine pas.

---

## 5. CHANGEMENT CLIENT

### Fichiers client touchés — **4** de code **[v2, m6 : 5 → 4]**

| # | fichier | nature |
|---|---|---|
| 1 | `Assets/Scripts/Operational/Marche/MarcheDtos.cs` | M — DTO de l'énumérateur de région |
| 2 | `Assets/Scripts/Operational/Marche/MarcheClient.cs` | M — `GetSignalsDeRegion` |
| 3 | `Assets/Scripts/Operational/Marche/MarcheScreenController.cs` | M — les deux panneaux |
| 4 | `Assets/Tests/PlayMode/MarchePlayModeTests.cs` | M — gardes R0a…R6 (§7) |

*(`Tools/region-mur-21/DESIGN.md` n'est **pas** un 5ᵉ fichier touché : il est **déjà commité** sur
`design/region-mur-21` @`0e75a15c`. Si le composeur du tableau de région est extrait en
`TableauDeRegion.cs`, ajouter `+2` — le `.cs` et son `.meta` : le pathspec laisse le `.meta` derrière.)*

### DTO — forme G, bijection corps ↔ DTO

`JsonUtility` **jette en silence** toute clé non déclarée. Le DTO déclare **exactement** les clés
servies, et la garde R1 asserte la bijection dans les deux sens. Deux tableaux d'axes, trois champs par
signal, enveloppe `payload.data` — **tout en snake_case** (D1), sur le patron **recopié** du lot
ardoise (`LaneConfidenceRowDto` / `LanesPayload` / `LanesEnvelope`) :

```csharp
[Serializable] public class RegionSignalRowDto { public string substance; public string district_profile; public string trend; }
[Serializable] public class RegionResponseDto { public string[] district_profiles; public string[] substances; public RegionSignalRowDto[] signals; }
[Serializable] public class RegionPayload  { public RegionResponseDto data; }
[Serializable] public class RegionEnvelope { public RegionPayload payload; }
```

### D3 — l'ordre des rangées (écart B1)

La maquette **est le canon de l'écran** (ruling 07/10 : A/B corrigés **fidèlement**). ⇒ le client
dessine `tidewater, spine, stack, lattice, glass, verge` par une constante **compilée**
`OrdreDesGenres`, **et** la garde **R2** asserte que cette constante est une **permutation** de l'axe
**servi** (mêmes membres, même cardinal). Un 7ᵉ genre ajouté au back fait **rougir R2** au lieu de
disparaître de l'écran. *(Patron : `OrdreDesRangees` du lot ardoise, §7-G2.)*

### États — quatre, tous nommés, tous distincts

1. **erreur** — pas de corps : le tableau n'est **pas** dessiné, une phrase nommée.
2. **mur** — `GET /v1/me` dit `meta_market_visibility_enabled == false` ⇒ cadre **105** : `00/24`,
   les deux `✕`, en-tête et rangées grisés, panneau rouge. La cause **prime** sur le compte.
3. **muet** — visibilité **ON** et `signals.Length == 0` ⇒ la grille éteinte + `00/24`, **sans** les
   deux `✕` et **sans** le panneau rouge, **plus la phrase de la clé n° 16** (§6 — Q1 **tranchée**,
   f2 génère, ruling 08/10). ⚠️ **C'est l'état courant en jeu normal** (D5) : aucune case ne peut
   s'allumer sans 5 contributeurs distincts sur la même paire dans la même heure.
4. **peuplé** — `0 < Length ≤ 24` ⇒ cadre **104**, compteur `NN/24`, les cases allumées portent leur mot.
   Le compteur compte les cases **servies**, c'est-à-dire celles qui portent une direction **réelle**
   (D4.2) : jamais une case fraîche maquillée en `= TIENT`.

⛔ L'état **muet** n'est **pas** le mur et n'est **pas** une erreur. Les confondre dirait au joueur
qu'il s'est tu alors qu'il parle — c'est la faute que B2 rend possible si personne ne tranche Q1.

---

## 6. Les mots — 22 entrées (21 littéraux de maquette + 1 **générée**, EN généré) **[v2]**

**Aucune** n'existe dans les 31 clés `marche.*`
(**re-mesuré [v3, MAJOR-C]** à la tête du cumul 15/11 @`70ea6e07` : **62** lignes-clés `marche.*` =
**31** en EN `string_table.ts:335-365` et **31** en FR **`:3430-3460`** — aucune ne porte un rôle de ce
tableau).
⚠️ **L'ancre FR de la v2 (`:3393-3423`) était périmée, sur le premier des 5 fichiers que ce design
déclare lui-même avoir bougé** : le bloc FR descend à chaque lot (`3393` @`af6c3645` et `44a645a2` →
`3404` @`bb8b9f10` → `3430` à la tête), tandis que le bloc EN `:335-365` et le compte **62 = 31 + 31**
sont **stables aux quatre commits** — donc la conclusion de §3 A3 tenait, seule l'ancre était fausse.
⇒ **Consigne** : ce bloc bouge trop vite pour être épinglé dans un document. Le coder **re-dérive**
l'ancre au commit du lot par `grep -n "'marche\." services/game-back/src/i18n/string_table.ts`
(1ʳᵉ et 31ᵉ ligne = bloc EN, 32ᵉ et 62ᵉ = bloc FR) et n'insère **jamais** sur un numéro recopié d'ici.
Rôles soumis à
`python3 tests/e2e/conventions/_en-egal-fr.py` **dans le worktree back**.
**Typographie maison** appliquée aux valeurs FR : apostrophe `’` (U+2019), **U+00A0** avant « : »,
**U+202F** avant « ; » et « ? ». C'est la **seule** déviation volontaire du littéral maquette (qui
porte une espace ordinaire) — dite ici pour qu'aucune confrontation « fr == maquette à l'octet » ne la
certifie à l'envers. **Une seule valeur est concernée, la n° 12**, et le caractère y est **invisible** :
la recopier **par `python3`** depuis ce fichier, jamais à l'œil. Contrôle, dans ce worktree :
`python3 -c "s=open('Tools/region-mur-21/DESIGN.md',encoding='utf-8').read(); print(s.count(chr(160)))"`
⇒ **1**. Aucune autre valeur FR ne porte « : », « ; » ni « ? » ; les guillemets de la n° 15 gardent
l'espace ordinaire de la maquette.

| n° | clé `marche.<rôle>` | FR (littéral maquette) | EN (généré) | où |
|---|---|---|---|---|
| 1 | `entete.genre` | genre | kind | en-tête col. 1 · 104, 105 |
| 2 | `compteur.signaux_de_region` | signaux de région | region signals | fenêtre 1 · 104, 105 |
| 3 | `compteur.genres_d_endroit` | genres d’endroit | kinds of place | fenêtre 2 · 104 |
| 4 | `compteur.substances` | substances | substances | fenêtre 3 · 104 |
| 5 | `compteur.vous_ne_dites_rien` | vous ne dites rien | you say nothing | fenêtre 2 · 105 |
| 6 | `compteur.on_ne_dit_rien` | on ne dit rien | nobody tells you | fenêtre 3 · 105 |
| 7 | `direction.monte` | ▲ MONTE | ▲ RISING | case allumée, `trend = up` |
| 8 | `direction.tient` | = TIENT | = HOLDING | case allumée, `trend = stable` |
| 9 | `direction.descend` | ▼ DESCEND | ▼ FALLING | case allumée, `trend = down` |
| 10 | `panneau.tableau_de_region` | le tableau de région | the region board | `.pann i` · 104 |
| 11 | `panneau.six_genres` | Six genres d’endroit, pas dix-huit quartiers | Six kinds of place, not eighteen districts | `.pann b` · 104 |
| 12 | `panneau.regle_de_region` | les autres maisons ne parlent pas par quartier : elles parlent par genre. Et elles disent une direction, jamais un chiffre. | the other houses don’t talk district by district: they talk by kind. And they give a direction, never a number. | `.pann small` · 104 |
| 13 | `panneau.le_mur` | le mur | the wall | `.pann i` · 105 |
| 14 | `panneau.vous_ne_dites_pas_vos_prix` | Vous ne dites pas vos prix | You don’t give your prices | `.pann b` · 105 |
| 15 | `panneau.reciprocite` | alors on ne vous dit pas les nôtres. Ça se rouvre au Coffre, tiroir « le jeu ». | so nobody gives you theirs. It reopens in the Vault, the “the game” drawer. | `.pann small` · 105 |
| 16 | `panneau.personne_n_a_parle` | personne n’a encore parlé. Les autres maisons disent une direction quand elles vendent assez, pas avant. | nobody has spoken yet. The other houses give a direction when they sell enough, not before. | `.pann small` · **état muet** — **GÉNÉRÉE** |
| 17 | `genre.tidewater` | tidewater | tidewater | rangée 1 |
| 18 | `genre.spine` | spine | spine | rangée 2 |
| 19 | `genre.stack` | stack | stack | rangée 3 |
| 20 | `genre.lattice` | lattice | lattice | rangée 4 |
| 21 | `genre.glass` | glass | glass | rangée 5 |
| 22 | `genre.verge` | verge | verge | rangée 6 |

**n° 16 — la seule valeur sans littéral de maquette [v2, Q1 tranchée].** Le ruling 08/10 dit que les
mots manquants, **f2 les génère** (« FR = littéral client, EN généré, servi par un coder ; jamais une
liste "à fournir" pour l'user ») : elle est **écrite ici**, pas demandée. Dans l'état **muet**, le
panneau du cadre 104 garde son `i` (n° 10) et son `b` (n° 11), et son `.pann small` sert **n° 16 au lieu
de n° 12** — la règle de région n'a rien à expliquer tant que rien n'est dit. Elle dit *pourquoi* la
grille est noire (D5), ce qu'aucun des deux cadres dessinés ne dit, et elle ne promet aucun délai.

- **Sept clés sont `en == fr`, pas six [v2, B3]** ⇒ **7 lignes à ajouter** à
  `tests/e2e/conventions/_en-egal-fr-classement.txt` — et la 7ᵉ n'a **pas** la même classe :
  - **n° 17-22** (les six genres) : classe **`NOM_PROPRE`**, raison recopiée du patron existant
    `marche.substance.*` (`_en-egal-fr-classement.txt:29-32`) ⇒
    `marche.genre.<g> | NOM_PROPRE | nom propre de la fiction, identique dans les deux langues (㉑ Le marché)` ;
  - **n° 4** `marche.compteur.substances` : « substances » n'est **pas** un nom propre de la fiction,
    c'est un **mot commun identique** ⇒ classe **`MOT_IDENTIQUE`**, sur le patron **du fichier**
    (`:44` `building.row.substance | MOT_IDENTIQUE | « Substance », même mot`) ⇒
    `marche.compteur.substances | MOT_IDENTIQUE | « substances », même mot (㉑ Le marché)`.
    Lui recopier la raison de `marche.substance.*` serait **faux** : les 5 classes admises sont
    `{GABARIT_PUR, NOM_PROPRE, MOT_IDENTIQUE, DEFAUT_FR_DANS_EN, DEFAUT_EN_DANS_FR}` (`_en-egal-fr.py:66`),
    et la raison d'une `MOT_IDENTIQUE` **cite le mot** (en-tête du classement, `:12`).
  - Les 7 lignes s'ajoutent **à la fin** du fichier (72 lignes ⇒ **79**) : il n'est ni trié ni groupé —
    les blocs de classe y alternent (mesuré : changements de bloc aux lignes 20, 25, 39, 53, 55, 59,
    61, 64, 67, 69, 71, 72), chaque lot ayant ajouté les siennes à la suite.
- **Le jeu complet, passé aux deux règles de l'oracle** (`python3 -I` sur la table ci-dessus, jeux
  `CLASSES` et `ROLES_COURTS` **recopiés du fichier d'oracle**, jamais d'un design voisin) :

```
lignes de mots lues dans le design : 22
RÈGLE 1 — en == fr : 7
   n°4   marche.compteur.substances         = 'substances'
   n°17  marche.genre.tidewater             = 'tidewater'
   n°18  marche.genre.spine                 = 'spine'
   n°19  marche.genre.stack                 = 'stack'
   n°20  marche.genre.lattice               = 'lattice'
   n°21  marche.genre.glass                 = 'glass'
   n°22  marche.genre.verge                 = 'verge'
RÈGLE 2 — rôles courts (p[-2] dans ROLES_COURTS, 33 membres) :
   population mordue : 0  []
   rôles du lot : ['compteur', 'direction', 'entete', 'genre', 'panneau']
   ∩ ROLES_COURTS : []
CLASSES admises (recopiées de l'oracle) : ['DEFAUT_EN_DANS_FR', 'DEFAUT_FR_DANS_EN', 'GABARIT_PUR', 'MOT_IDENTIQUE', 'NOM_PROPRE']
```

  Et l'oracle **au tip, avant le lot**, pour que le delta soit attribuable :
  `POPULATION : 53 clés en == fr · classées {GABARIT_PUR: 5, MOT_IDENTIQUE: 24, NOM_PROPRE: 24}` ·
  `VIOLATIONS (en == fr, NON CLASSÉE) : 0` · `LECTURE : clés lues en/fr = 2098/2098` · exit **0**.
  ⇒ après le lot : **2120/2120** clés lues, **60** en == fr, `{GABARIT_PUR: 5, MOT_IDENTIQUE: 25,
  NOM_PROPRE: 30}`, violations **0**. (5 + 25 + 30 = 60 ✅ — somme = total.)
- **Rôles courts : le mécanisme invoqué par la v1 était FAUX [v2, m3].** La 2ᵉ règle ne mord que si
  l'avant-dernier segment de la clé est dans `ROLES_COURTS` (`_en-egal-fr.py:81`,
  `if len(p) < 3 or p[-2] not in ROLES_COURTS: continue`) — **aucun** des 5 rôles de ce lot
  (`entete`, `compteur`, `direction`, `genre`, `panneau`) n'y figure (`:70-74`, 33 membres, recopiés et
  intersectés ci-dessus : ∅). ⇒ la conclusion de la v1 (« les 12 valeurs passent ») reste **vraie**,
  mais **à vide** : elle ne passe aucun filtre, elle n'est pas filtrée. Rien à faire côté gloses ; si
  un rôle de ce lot entrait un jour dans `ROLES_COURTS`, **n° 12, 15 et 16** (> 40 caractères)
  rougiraient aussitôt — c'est le détecteur.
- **n° 7-9** : les chevrons `▲ = ▼` sont **dans la valeur**, comme la maquette les dessine.
  ⚠️ À **vérifier au code** que `▲`/`▼` existent dans l'atlas de la police embarquée — sinon ils
  rendent un carré, et la garde R3 les comptera comme rendus (**TD-1202**).
- **n° 15, « Coffre »** : le libellé EN de l'écran ㉖/⑲ **n'existe pas** dans `string_table.ts`
  (mesuré : seuls `district.type_batiment.banque = Vault` et `building.type.money_holding = Vault` ;
  **TD-1203**).
  L'EN proposé dit « the Vault » ; il doit être **aligné** sur le titre EN que rend
  `SettingsScreenController.cs` — à **confronter au code** avant de servir, pas à décider ici.
- **Reco** : servir les **22** clés **dans le même ticket back** que la route (§4 fichier 4), et le client
  code **clé dérivée + repli compté** sur ces littéraux exacts, régime déjà retenu par le lot ardoise
  pour TD-1017.

---

## 7. Gardes PlayMode — structurelles d'abord (socle §5, couche Écran)

**Structurelles** (seules celles-là ont fermé des classes ici) :
- **R0a** tout `Graphic` du tableau de région porte son `CanvasRenderer` — `AddComponent` à
  l'exécution n'honore pas `[RequireComponent]` : sans lui **rien ne dessine et la console est muette**.
  *Contrôle positif* : un `Image` sans `CanvasRenderer` **DOIT** rougir.
- **R0b** tout `Graphic` sous le `Mask` du panneau est un `MaskableGraphic`.
  *Contrôle positif* **[v2, m8]** : poser un `Graphic` **non maskable** sous ce `Mask` (le patron du
  dépôt client : un composant qui dérive de `Graphic` sans passer par `MaskableGraphic`) **DOIT**
  rougir. *Cible inerte* : un `Graphic` **hors** du `Mask`, que la garde ne doit **pas** compter.
- **R0c** ordre de fratrie : enseigne, les 3 fenêtres, l'en-tête, les **6** rangées, le panneau.
  *Contrôle positif* **[v2, m8]** : **permuter deux frères** (l'en-tête et la 1ʳᵉ rangée) **DOIT**
  rougir — une garde d'ordre qui ne rougit pas sur une permutation ne mesure que la **présence**.
  *Anti-vacuité* : asserter d'abord que la fratrie porte **le nombre attendu d'enfants** — un ordre
  est vrai à vide sur une fratrie de 0.

⇒ Ce sont les **deux gardes structurelles** du lot, celles dont le socle §5 dit qu'elles ferment des
**classes** ; les laisser sans contrôle positif, comme en v1, c'était garder les deux seules gardes
qu'un défaut récurrent justifie et ne jamais vérifier qu'elles mordent.

**Puis l'effet** (une garde sur les PARAMÈTRES n'est pas une garde sur l'EFFET : rendre et compter) :
- **R1 BIJECTION du corps** — un corps de succès se désérialise avec **tous** ses champs non nuls, et
  l'ensemble des clés assertées est exactement `{district_profiles, substances, signals}` ×
  `{substance, district_profile, trend}` (**snake**, D1 **[v2, M4]**). *Contrôle positif* : un corps
  portant `"median_cents":"1200"` ⇒ la garde **nomme** la clé en trop (mur R2.2 : aucun cent ne sort).
- **R2 PERMUTATION DE L'AXE** — `OrdreDesGenres` et l'axe **servi** ont les mêmes membres et le même
  cardinal. *Contrôle positif* : un axe servi à **5** membres **DOIT** rougir ; un axe servi dans
  l'ordre de la migration (`lattice` avant `stack`) **ne doit PAS** rougir — c'est le cas réel.
- **R3 EFFET d'une case** — un `signals` à **une** ligne ⇒ **une** case allumée, à l'intersection
  mesurée (rangée = index dans `OrdreDesGenres`, colonne = index dans le domaine fermé des 4
  substances), **23** éteintes, et son mot est celui de la **valeur servie** de `trend`.
  *Anti-vacuité* : la grille doit porter **24** cases **avant** qu'on compte les allumées — un compte
  qui vaudrait 0 partout serait vrai sur une grille absente. *Cible inerte* : une case **éteinte**.
- **R4 DOMAINE DES DIRECTIONS** — le dictionnaire `MotDeDirection` couvre **exactement** les 3 membres
  de `trend`. *Contrôle positif* : un domaine amputé d'un membre **DOIT** rougir.
- **R5 LES QUATRE ÉTATS** — erreur / mur / muet / peuplé rendent **quatre** écrans distincts.
  **Le discriminant est la garde** : `visibility=false` + `signals: []` ⇒ les **deux** `✕` **et** le
  panneau rouge ; `visibility=true` + `signals: []` ⇒ `00/24`, **zéro** `✕`, **aucun** panneau rouge,
  **aucune** phrase d'erreur. *Contrôle positif* : inverser le seul jeton `meta_market_visibility_enabled`
  **DOIT** faire basculer l'écran — sinon la garde mesure le compte, pas la cause.
- **R6 COMPTEURS** — `signals` à 2 lignes ⇒ `02` `/24`, `06`, `04`. *Contrôle positif* : 2 lignes dans
  la **même** rangée ⇒ toujours `02/24` (le compteur compte des **cases**, pas des rangées).

**V19, les huit questions.** (1) **ÉVÉNEMENT** : un cent ajouté au corps (R1), un membre d'énuméré
perdu (R2, R4), la cause du mur confondue avec le compte (R5), un compteur dérivé faux (R6) — classes
DONNÉE et GÉOMÉTRIE (la fratrie, R0c). (2) **DÉGÉNÉRÉ** : « 24 cases éteintes » serait vrai pour une
grille **absente** ⇒ R3 asserte la grille **puis** le compte d'allumées, dans la même grandeur.
(3) **EFFET** : R1/R2/R4 sont des paramètres ; R0a-c, R3, R5, R6 rendent et comptent.
(4) **CONTRÔLES POSITIFS — 8, soit un par garde [v2, m8]** : `Image` sans `CanvasRenderer` (R0a),
`Graphic` non maskable sous le `Mask` (R0b), deux frères permutés (R0c), clé `median_cents` en trop
(R1), axe à 5 membres (R2), domaine amputé (R4), bascule du jeton de visibilité (R5), 2 lignes même
rangée (R6) ; R3 porte **anti-vacuité + cible inerte** (24 cases assertées avant le compte d'allumées,
une case **éteinte** jamais comptée comme allumée). (5) **VALEUR d'une clé PRÉSENTE** : R5 part du **booléen servi**
par `GET /v1/me`, jamais d'une absence de clé. (6) **DIMENSIONNÉ** : 4 états × (0, 1, 2, 24 signaux) =
5 scénarios, grille à son cardinal **réel** 6 × 4. (7) **LIGNES ACTIVES** : R2 et R4 lisent les
**constantes compilées**, jamais un commentaire ni la maquette. (8) **MÊME CLÉ** : tous les comptes de
cases portent sur les enfants de la **même** grille, par le même nom d'objet.

**Ce que les juges devront voir.** Captures à **t=0**, **deux** résolutions (1080×1920, 1080×2400),
patron `PlanchesParEcranCapturePlayModeTests.cs` + `CaptureSousShell.cs` :
`region_peuplee` (2 cases, les 2 mots de direction) · `region_muette` (`00/24`, 0 `✕`) ·
`mur` (le cadre 105 entier) · `region_descend` (la 3ᵉ direction, que la maquette ne dessine pas).
**Référence** = cadres **104** et **105** de `ecrans-brennar-6.html` @**`454f4b6`** (`:5656`, `:5659`).
Deux juges ⊥, agents **neufs** (`juge-visuel` puis `juge-donnees`), jamais l'auteur, jamais un juge
précédent de ㉑. Le juge-données devra retrouver **21 textes dessinés avec clé** là où il en a compté
**0** — plus la **22ᵉ**, générée (n° 16), qu'aucun cadre ne dessine : elle ne s'oppose à aucune
référence, et c'est à dire au juge pour qu'il ne la compte pas comme un écart.

---

## 7bis. La mesure qui a produit le gel — rien n'y est tranché **[v3]**

Portée de cette section : **constat**, pas décision. Elle rassemble les mesures de la revue ⊥ n°2
(jouées **avant** le gel machine du gate de f2) et celles de ce tour. Aucune n'ouvre une option neuve :
la seule décision est le **gel** de l'en-tête, qui est de f2.

**(1) La grille vaut TOUJOURS `00/24` en jeu normal — et c'est un état HONNÊTE NOMMÉ, pas un trou
énorme.** Au sens du socle §1, un trou énorme est une chaîne morte, un défaut de production ou une
prémisse fausse qui porte un lot. Aucun des trois :
- la chaîne **n'est pas morte** : les 4 maillons ont un écrivain de **production** (D5) ; elle est
  **sous-alimentée en population**, ce qui est une propriété du **monde**, pas du code ;
- l'écran **ne serait pas vide** : l'état **muet** est un **quatrième état de plein droit**, avec sa
  **cause dite** (clé n° 16, FR + EN) et sa garde discriminante **R5** — une forme A **fermée par un
  mot**, pas une chaîne morte servie en silence ;
- c'est **écrit avec son détecteur** (TD-1200).

**(2) Le seul levier vivant est `sample_floor`, et il ne suffit pas.** Mesuré, un levier par ligne :

| levier | défaut | plage ratifiée | réellement lu ? |
|---|---|---|---|
| `meta_market.sample_floor` | **5** | **3 .. 20** (`meta-market.tunables.ts:54`) | **OUI** — `meta-market-read.service.ts:124` |
| `meta_market.contribution_rate_limit_per_player_per_hour` | 1 | 1 .. 3 (`:59`) | **NON — jamais lu** (getter `:197`) |
| `meta_market.bucket_duration_minutes` | 60 | 15 .. 360 (`:56`) | **NON — jamais lu** (getter `:129`) |
| fenêtre de tendance | **7 jours** | *aucune* | **littéral inline** `meta-market-read.service.ts:142` — pas un tunable |
| `T.tick.real_seconds_per_game_minute` | **2** | non mesurée | OUI (`citysim/citysim-tunables.ts:24`) |

⇒ **Deux des trois leviers que la question suppose n'existent pas** : les seuls fichiers qui citent
ces deux getters sont `meta-market.tunables.ts` **et** `meta-market-test.controller.ts` — **aucun
lecteur métier** ; le garde réel est **codé en dur à 1** (`meta-market-contribution.service.ts:128-152`).
⇒ Au bord le plus permissif de toute la plage ratifiée (`floor = 3`), il faut encore **3 joueurs
distincts** sur la même paire dans la même fenêtre de tick. **Mono-joueur : impossible partout.**
⇒ Dette **TD-1208** (R2.3) pour les deux tunables morts **et** le littéral de 7 jours.

**(3) Le contraste à l'intérieur du MÊME écran, qui n'est pas un réglage mais une structure.**
L'ardoise 18 × 4 déjà construite lit **une autre source** — `GET /v1/me/market/lanes` →
`lane_pricing_state`, **jamais** `meta_market_signals` — et elle s'allume **dès un joueur** :
`ensureLane(districtId, substanceType)` est appelé en production par le tick de vente
(`selling-sell.service.ts:418`), donc la **première vente** crée la ligne de la paire ; aucun plancher
de contributeurs, aucun rate-limit, aucune agrégation multi-joueurs. ⇒ sur ㉑, **un** cadre s'allume
seul et **l'autre** exige une population. C'est **structurel** : état **par joueur** contre état
**global agrégé**. *(Note pour qui lira ce document à l'envers : `lane_pricing_state` **est**, elle, une
des 11 `TABLES_GLOBALES` de `districts-reserves.ts` — les falsifiables de l'ardoise sont donc soumises
à la règle f2/BACK-4. Hors périmètre de ce lot.)*

**(4) Ce qui n'est pas mesuré, et le reste.** Le nombre de paires qu'un joueur alimente par fenêtre de
tick (ses ventes viennent de `listSellableDealers`) n'est pas mesuré ⇒ les bornes d'une grille entière
(entre 3 et 90 joueurs selon la dispersion) sont des **bornes**, pas une mesure. La plage ratifiée de
`T.tick.real_seconds_per_game_minute` n'est pas mesurée ; l'allonger élargirait la fenêtre de tick et
serait le **seul** levier réel sur le nombre de joueurs simultanés — **mais il ralentit tout le jeu**,
donc ce n'est pas un réglage de ce lot.

**Décision portée, et à qui elle appartient.** Le gel (en-tête) est la décision **conservatoire** de
f2 : il ne retire rien au document. **La question de fond appartient à l'user** et f2 la lui porte :
*un signal de marché régional dans un jeu à population faible — donc un autre modèle d'agrégation ?*
Les deux familles de réponses sont nommées, **sans être conçues ici** (ce serait un design neuf) :
une **fenêtre d'agrégation plus longue**, ou une **agrégation cumulative** (qui additionnerait au lieu
d'écraser, cf. MAJOR-B). ⇒ **TD-1209** porte le gel et son **détecteur de réouverture**.

---

## 8. Dettes

### TD-1040 — à **INSCRIRE** (texte proposé, pour `docs_int/tech_debt_inventory.md`)

> **TD-1040 — ㉑ Le marché : le tableau de région et le mur ne sont ni servis ni dessinés.**
> *Ouverte le 2026-11-11 par le design du lot ardoise client (`Tools/marche-ardoise/DESIGN.md` §9),
> jamais inscrite à l'inventaire : seules sources jusqu'ici, ce design §9 et le juge-données
> `Tools/juge-donnees/marche-21/maquette-2026-11-11/rapport.md` (E5, N11-N15).*
> Les cadres **104** et **105** de `ecrans-brennar-6.html` @`454f4b6` (`:5656`, `:5659`, étiquetés
> « hors lot, à venir · TD-1040 ») dessinent une grille **6 genres d'endroit × 4 substances = 24 cases**
> à directions seules, et le **mur de réciprocité**. **Back** : aucun énumérateur — `GET
> /v1/me/meta-market/signal` exige `substance` + `district_profile` et rend des **cents**
> (`meta-market.controller.ts:76-106`) ; 24 cases ⇒ 24 requêtes, et le mur R2.2 interdit le prix.
> **Client** : 0 ligne — le lot ardoise s'arrête aux cadres 101-103/106/146. **Mots** : 21 textes
> dessinés sans aucune des 31 clés `marche.*`. ㉑ reste **incomplet** tant que ce lot n'est pas livré.
> **Se ferme** quand : `GET /v1/me/meta-market/signals` sert `{district_profiles, substances, signals[]}`
> avec `trend` seul (direction RÉELLE, D4.2) et le même mur de visibilité ; les **22** clés sont
> servies dans les 2 bundles ; les
> gardes R0a-R6 sont vertes ; les deux juges ⊥ ont approuvé les cadres 104/105.
> **Détecteur** : la ligne ㉑ de `front.md` reste `[ ] monté` tant que TD-1040 est ouverte.
> **Prescription non re-dérivée** : l'intitulé ci-dessus a été re-mesuré sur
> `af6c3645` (back) et `c70d6040` (client) le 2026-11-12, pas recopié du design d'origine.

### Dettes neuves — **TD-1200 à TD-1204**, puis **TD-1208 et TD-1209** (plage f2 de ce lot) **[v3]**

*(V10 — les dettes de ce tour **sautent** à **TD-1208** et **TD-1209** : les trois numéros qui
suivent TD-1204 sont pris ailleurs, le dernier par la spec voisine TD-1241 **pendant** la rédaction de
ce tour. Une plage se vérifie au moment d'écrire, jamais de mémoire.)*

| n° | intitulé | evidence · détecteur |
|---|---|---|
| **TD-1200** | **le cadre 104 n'est pas atteignable en jeu normal, et ce n'est pas mesuré** — intitulé **re-dérivé [v3, MAJOR-B]**, l'énoncé précédent plaçait la condition sur *l'heure* : allumer une case demande **5 contributeurs distincts sur la même paire dans UNE fenêtre de tick, soit ~2 minutes réelles** (le tick est horaire **en temps de jeu**, ratio 2 s/min de jeu) ; l'UPSERT **écrase** `sample_count` au lieu de l'accumuler, donc une case **clignote** d'un passage à l'autre ; `lignes_fenetre >= 2` est en revanche **bon marché** (2 heures réelles actives sur 7 jours). Mono-joueur : **impossible à tout point de la plage 3..20** | D5 · **détecteur** : la requête d'ops `… GROUP BY region_id, substance, district_profile HAVING count(*) >= 2` sur 7 jours ; tant qu'elle rend 0 ligne, l'écran est **vérifié** sans être **vu** |
| **TD-1201** | **l'`<aside>` de l'atelier est périmé** : « AUCUN ÉNUMÉRATEUR » est faux pour l'ardoise depuis `ef8be64e`, encore vrai pour la région | `ecrans-brennar-6.html:5670` @`454f4b6` · à amender au commit du lot |
| **TD-1202** | **`▲` / `▼` : glyphes non vérifiés** dans l'atlas de la police embarquée — un carré rendu passerait R3 | §6, note n° 7-9 · **détecteur** : la capture `region_peuplee` lue par le juge-visuel |
| **TD-1203** | **le libellé EN de « Coffre »** n'existe nulle part : l'EN de la clé 15 est généré sans source, et doit être **aligné** sur le titre EN que rend `SettingsScreenController.cs` | §6, note n° 15 · **détecteur** : la clé `marche.panneau.reciprocite` EN citera un mot absent de `string_table.ts` |
| **TD-1208** | **R2.3 — deux tunables du méta-marché déclarés, cappés, exposés par le seam, et JAMAIS LUS**, plus une grandeur normative écrite **en dur** : `meta_market.contribution_rate_limit_per_player_per_hour` (caps `meta-market.tunables.ts:59`, getter `:197`) et `meta_market.bucket_duration_minutes` (caps `:56`, getter `:129`) n'ont **aucun lecteur métier** — le garde réel est **codé en dur à 1** (`meta-market-contribution.service.ts:128-152`) et le bucket à `floor(Date.now()/3600000)` (`:112-115`) ; et la **fenêtre de tendance de 7 jours** est un **littéral inline** (`meta-market-read.service.ts:142`) sur la grandeur même que D4 rend normative | §7bis(2) · **détecteur** : un `grep -rn "contributionRateLimitPerPlayerPerHour\|bucketDurationMinutes" --include='*.ts' services/game-back/src` dont la sortie citerait un fichier **autre que** `*.tunables.ts` et `*-test.controller.ts` ferme la 1ʳᵉ moitié (mesuré ce jour : **2 fichiers, les deux exclus**) ; un `grep -n "INTERVAL '7 days'"` qui ne rendrait **plus** `read.service.ts:142` ferme la 2ᵈᵉ |
| **TD-1209** | **le GEL de ㉑ lui-même** : le cadre région est gelé par f2 le 12/11, le design reste approuvé et au rayon, assigné à personne ; rouvrir demande un **changement de modèle** (fenêtre plus longue ou agrégation **cumulative**), donc **un design neuf**. La question de fond est chez l'user : *un signal de marché régional dans un jeu à population faible ?* | en-tête · §7bis · **détecteur de réouverture, trois branches, une seule suffit** : (a) l'user tranche la question de fond — le gel tombe et un design neuf s'ouvre ; (b) la requête d'ops de **TD-1200** rend ≥ 1 ligne — la population a rattrapé le modèle, et le lot part **tel quel** ; (c) `meta-market-aggregation.service.ts:179-184` cesse d'**écraser** `sample_count` (agrégation cumulative) **ou** `read.service.ts:142` n'est plus une fenêtre de 7 jours inline — le modèle a changé sous le design, qui doit alors être **re-mesuré avant** d'être repris |

### TD-1204 — **dette de CODE séparée : `ash`, chaîne morte de forme A, HORS ㉑** **[v3]**

**Elle ne se ferme pas par ce lot** et ne doit pas être lue comme un reliquat de ㉑ : elle existe depuis
le lot méta-marché ; ㉑ ne fait que la **rendre visible** sous la forme de 6 cases noires sur 24.
Classement : **forme A — ligne jamais écrite** (`docs/socle/tests.md`), sur `meta_market_contributions`
pour `substance = 'ash'`.

- **Le compte** : **0** écrivain de production. `grep -rn "metaMarket\|meta_market\|MetaMarket"
  services/game-back/src/operational/ash/` ⇒ **0 hit** sur les 8 fichiers du module.
- **L'écrivain manquant, nommé** : le geste joueur **« honorer un rendez-vous `ash` dans un lieu
  `glass` »** (`operational/ash/ash-appointment.service.ts`, avec
  `ash-appointment-advance.service.ts`) devrait appeler
  `MetaMarketContributionService.recordDeal(playerId, 'ash', districtId, prixRéalisé, gameMinute)` et
  donc écrire une ligne de `meta_market_contributions` — qui, agrégée, remplirait
  `meta_market_signals` pour `ash`. **Personne ne l'appelle.**
- **Pourquoi** : le **seul** appelant de production de `recordDeal` est le tick `DEALER_SELL`
  (`selling-sell.service.ts:325`), et ce tick **écarte `ash` avant** d'y arriver — `:137-138`
  `const sellable = (await this.repo.listSellableDealers(ctx.playerId)).filter((d) =>
  !isLuxurySubstance(d.substance_type),` **[v3, m3 : l'ancre de la v2 `:133-139` incluait `:133`, qui
  est un commentaire ; le code est `:137-138`]**. Le commentaire du fichier l'assume : `ash` n'est
  **jamais** vendu par `DEALER_SELL`, sa seule voie de vente est le rendez-vous. ⇒ **le filtre n'est
  pas le bug : l'absence d'appel depuis `operational/ash/` l'est.**
- **Détecteur** : un `grep -rn "metaMarket" services/game-back/src/operational/ash/` qui rendrait
  **> 0** ferme la dette. Recoupe **TD-966** (`ash` jamais allumé côté ardoise) : même cause, autre
  table.

*(`region_id` non observable côté joueur — réserve 4 du rapport juge-données — **n'est plus une dette
neuve** : D6 la **tranche**, la spec moteur force sa propre région par le seam `assign-region` et ne
dépend d'aucune observabilité joueur.)*

**Citées, et à inscrire par leur propre lot — pas « déjà ouvertes » [v2, m4].** Mesuré : `TD-1017`,
`TD-1019` et `TD-1041` ne sont inscrites **nulle part** (0 hit dans le dépôt back, 0 dans le client
@`b92f7723`) ; elles n'existent que sur `lot/client1-marche-ardoise-2026-11-11`
(`Tools/juge-donnees/dettes-client1.md`, `Tools/marche-ardoise/DESIGN.md`). Dire « déjà ouvertes »
les **surévaluait** : elles sont **citées, jamais inscrites**, et ce lot ne les reprend pas à son
compte — il ne les renumérote pas non plus (hors plage f2 de ce lot). Seule **TD-966** est réellement
inscrite (1 hit). `TD-1040` : **0 hit** ⇒ « à INSCRIRE » ci-dessus est juste.

---

## 9. Les trois questions — **toutes tranchées** **[v2, M5]**

Aucune ne remonte. V13 : le registre des décisions prises a été lu avant de trancher ; rien de ce qui
suit ne demande un arbitrage user.

**Q1 — les mots de l'état « muet » (B2) : TRANCHÉE, option 1.** Le ruling 08/10 (mémoire
`feedback_mots_generes_par_f2.md` : « FR = littéral client, EN généré, servi par un coder ; **jamais une
liste "à fournir" pour l'user** ») **tranche déjà** : ce n'est pas une question ouverte, c'est un mot, et
f2 le **génère**. ⇒ la 16ᵉ entrée de panneau est **écrite** (§6, n° 16), servie dans les deux bundles,
et §3 B2 renvoie désormais à « §6, f2 génère » et non à cette section. *(La v1 se contredisait d'une
case à l'autre : §3 B2 disait « mots à demander » tandis que §9 Q1 citait le ruling qui l'interdit.)*
Les deux autres options sont **écartées, avec leur coût** : un cadre neuf à l'atelier coûte un tour
d'atelier pour un texte que le ruling nous demande d'écrire ; « rien » laisse le joueur lire le mur à la
place du silence, c'est-à-dire lui dire qu'il s'est tu alors qu'il parle.

**Q2 — les prix de région : TRANCHÉE par ce design, et sans arbitrage à demander.** `signal` rend
`medianCents`/`p10Cents`/`p90Cents` ; le canon de ㉑ interdit le prix modal
(`screen_b1_substance_market.md:121`, `:6` — P5) ; la maquette ne montre que `trend`. Ce design **suit
la maquette** : `trend` seul, l'énumérateur **ne sert aucun cent**, et D4.3 donne l'argument R2.2 qui
le tient (le pluriel ne dit rien que le singulier ne dise déjà). Si l'arbitrage s'inversait plus tard,
l'ajout serait **additif** (on ajoute des clés, on ne renomme rien). ⇒ **rien à trancher pour livrer.**

**Q3 — un ou deux tickets ? TRANCHÉE par le code : DEUX.** Le back (§4, **12** fichiers, sa revue ⊥ de
fin de ticket — ruling 11/11) **puis** le client (§5, **4** fichiers de code). Ce n'est pas une
préférence : le client dépend de `lot/client1-marche-ardoise-2026-11-11`, et **la mesure dit qu'elle
n'est dans aucune des bases de ce design** — ni dans le cumul client `b92f7723`, ni dans `c70d6040`,
ni dans `685a93be` (`git merge-base --is-ancestor` ⇒ NON des trois côtés). **[v3, m8]** Elle **est** en
revanche entrée dans `integration/client1-2026-11-12` @`e5993195` le 12/11 : la conclusion (« DEUX
tickets, le client attend ») **tient**, mais c'est désormais cette intégration, et non la branche de
lot, qu'il faudra regarder arriver dans le cumul client. Alors que les trois fichiers que ce design
**modifie** n'existent que sur elle. Le client ne se code donc qu'une fois cette branche **et** la route
dans le cumul.

**Non mesuré, dit comme tel [v2].** (1) Aucune route n'a été **appelée** : tout le §1 et tout le §4
sont lus dans le code, pas dans un corps réel — un corps pourrait porter une clé hors interface.
(2) Aucune spec, aucun oracle de garde n'a été **exécuté contre un arbre modifié** : B1 et B2 sont des
**simulations de l'algorithme recopié** du fichier de garde, et S1-S7 sont des falsifiables **à jouer**,
pas des runs. `_en-egal-fr.py` et `_checklist-anchor-sweep.py`, eux, ont bien été **exécutés** au tip
(sorties collées §6 et §4). (3) Le rendu des glyphes `▲`/`▼` dans Unity n'est pas mesuré (**TD-1202**).
(4) L'atteignabilité du cadre 104 en production n'est pas mesurable depuis ce dépôt (**TD-1200**).
(5) Aucun créneau Unity n'a été pris (**V9**), aucun fichier de code ni de test n'a été modifié.
(6) **[v3]** Les mesures du gel (§7bis) ont été jouées sous **gel machine** (gate E2E de f2) : `grep` et
`sed` ciblés seulement — aucun instrument lourd rejoué à ce tour. Les trois comptes que la revue ⊥ n°2
a re-dérivés par l'instrument réel (**179/57** · **2098/53/{5,24,24}/exit 0** · **7** clés `en == fr`)
sont **repris d'elle**, datés, donc réfutables par un run. (7) La plage ratifiée de
`T.tick.real_seconds_per_game_minute` n'est pas mesurée : seul son **défaut 2** l'est.

⛔ **Et rien de tout cela ne se code** : le cadre région est **gelé** (en-tête, **TD-1209**). Les deux
tickets ci-dessus décrivent l'ordre dans lequel ils partiraient **si** le gel tombait — ils ne sont
assignés à personne, et le détecteur de réouverture est le seul chemin qui les rouvre.
