# ㉑ « Le tableau de région et le mur » — DESIGN v1 (TD-1040), 2026-11-12

**Portée.** Les deux cadres que le lot ardoise a explicitement laissés hors de lui : le **tableau de
région** (6 genres d'endroit × 4 substances, directions seules) et le **mur de réciprocité**.
Client : `design/region-mur-21` @`c70d6040` (worktree `/home/erutheone/project/mafia-unity-design-region`).
Back : même branche @`af6c3645` (`gate/cumul-2026-11-14`, worktree `/home/erutheone/project/mafia-design-region`).

**Précondition, comptée.** Ce lot **empile sur** `lot/client1-marche-ardoise-2026-11-11`
(`git merge-base --is-ancestor … HEAD` ⇒ **PAS dans HEAD** au moment d'écrire). Les trois fichiers
qu'il crée — `Assets/Scripts/Operational/Marche/{MarcheClient,MarcheDtos,MarcheScreenController}.cs`
— sont ceux que ce design **modifie**. Rien ici ne se code avant que cette branche soit dans la base.

---

## 1. La mesure qui renverse la prémisse de la file

> Résumé de file : « l'énumérateur `me/meta-market/signals`, puis le client (cadres 104/105) » —
> **DÉDUIT** que le lot back `lot/marche-ardoise-enumerateur` le porte déjà.

**COMPTÉ, et c'est faux.** Dans le worktree back @`af6c3645` :

| mesure | commande | résultat |
|---|---|---|
| routes du contrôleur méta-marché | `grep -n "@Get\|@Put" meta-market.controller.ts` | **2** : `me/meta-market/signal` (:76), `me/meta-market/visibility` (:113) |
| énumérateur de signaux | idem | **0** — aucun `signals` au pluriel |
| le lot est-il dans le cumul ? | `git merge-base --is-ancestor lot/marche-ardoise-enumerateur HEAD` | **OUI** |
| ce que ce lot a livré | `grep -n "@Get" market.controller.ts` | `me/market/lanes` (:104) — l'**ardoise** 18 × 4, pas la région |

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
rien ». Côté client, ce jeton est **déjà déclaré** : `Assets/Scripts/Account/Profile/ProfileDtos.cs:14`.

**Énoncé daté à ne pas recopier** : l'`<aside>` de l'atelier (`ecrans-brennar-6.html:5670`) dit encore
« AUCUN ÉNUMÉRATEUR … la route exige le couple `:districtId/:substanceType` ». C'est **périmé pour
l'ardoise** (livrée) et **encore vrai pour la région**. À amender au même commit que ce lot.

---

## 2. Ce que la maquette montre — cadres 104 et 105

Maître : `~/project/atelier3d-mafia/ecrans-brennar-6.html` @`39818df`, **ligne 5656** (cadre 104) et
**ligne 5659** (cadre 105) ; étiquettes `…<span class="m21-hors-lot">hors lot, à venir · TD-1040</span>`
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
câblée (`Assets/Scripts/Account/Settings/SettingsScreenController.cs:43`, tiroir « Le jeu », `:199`).

---

## 3. L'écart, classé

| # | écart | classe | traitement |
|---|---|---|---|
| **A1** | **aucun énumérateur de signaux de région** : 24 cases dessinées, la route sert **une** case par appel ⇒ 24 requêtes, et chacune rend des **cents** que l'écran n'a pas le droit d'afficher | **A** (élément absent, et mur R2.2) | §4 — route back neuve |
| **A2** | ㉑ ne dessine **ni** le tableau de région **ni** le mur : 0 ligne de code (le lot ardoise s'arrête aux cadres 101-103/106/146) | **A** | §5 |
| **A3** | **21 textes dessinés sans aucune clé** (les 31 clés `marche.*` ne couvrent que le tableau 18 × 4) | **A** (texte) | §6 |
| **B1** | **l'ordre des rangées diffère de l'énuméré** : migration `0015:9` déclare `… 'lattice', 'stack' …`, la maquette dessine `… stack, lattice …` | **B** (texte perçu) | §5, décision D3 |
| **B2** | **un troisième état n'est dessiné nulle part** : visibilité **ON** et **0 signal** (compte frais). `00/24` sans `✕ vous ne dites rien` — la maquette ne donne ni cadre ni mots | **B** (élément absent) | §9, Q1 — **mots à demander** |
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
{ districtProfiles: string[6], substances: string[4],
  signals: [ { substance, district_profile, trend } ] }
```

- **`trend` SEUL.** Aucun `medianCents`/`p10Cents`/`p90Cents`/`sampleCount`/`lastAggregatedAt` ne sort :
  le canon de ㉑ interdit le prix, et l'arbitrage user sur les prix de région est **ouvert** (§9 Q2).
  La projection est une fonction **pure** à côté de `toPlayerSignal`, dans
  `meta-market-signal-response.ts`, pour que la route et l'épingle lisent la **même** fonction
  (c'est la raison écrite `:2-3` : le constructeur `@Inject(DB)` n'est pas chargeable par Playwright).
- **Le mur s'applique à l'énumérateur comme au singulier.** La liste passe par la **même** porte
  (`getSignalWithVisibility`, `meta-market-read.service.ts:202-231`) : visibilité `FALSE` ⇒ `signals: []`.
  ⛔ Un énumérateur qui court-circuiterait cette porte **rouvrirait** ce que le singulier ferme.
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

### Fichiers back touchés — **8**, dont 3 neufs

| # | fichier | nature |
|---|---|---|
| 1 | `services/game-back/src/operational/meta_market/meta-market.controller.ts` | M — la route |
| 2 | `…/meta-market-read.service.ts` | M — `listSignalsWithVisibility` (même porte) |
| 3 | `…/meta-market-signal-response.ts` | M — projection `trend` seul, épinglable |
| 4 | `services/game-back/src/i18n/string_table.ts` | M — 21 clés × 2 bundles (§6) |
| 5 | `tests/e2e/conventions/_en-egal-fr-classement.txt` | M — 6 entrées `NOM_PROPRE` |
| 6 | `tests/e2e/operational/meta_market/meta_market_region_enumerateur.spec.ts` | **NEW** |
| 7 | `tests/e2e/parcours/marche_region_mur.parcours.spec.ts` | **NEW** — épingle sur l'**ensemble de clés** |
| 8 | `tests/unit/i18n/marche_mots_region_unit.spec.ts` | **NEW** (ou extension de `marche_mots_21_unit.spec.ts`) |

⇒ Volume suffisant pour **sa propre revue ⊥ et son propre ticket back** (ruling 11/11 : revue à chaque
ticket). Le client ne se code qu'une fois cette route **dans le cumul**.

---

## 5. CHANGEMENT CLIENT

### Fichiers client touchés — **5**

| # | fichier | nature |
|---|---|---|
| 1 | `Assets/Scripts/Operational/Marche/MarcheDtos.cs` | M — DTO de l'énumérateur de région |
| 2 | `Assets/Scripts/Operational/Marche/MarcheClient.cs` | M — `GetSignalsDeRegion` |
| 3 | `Assets/Scripts/Operational/Marche/MarcheScreenController.cs` | M — les deux panneaux |
| 4 | `Assets/Tests/PlayMode/MarchePlayModeTests.cs` | M — gardes R0a…R6 (§7) |
| 5 | `Tools/region-mur-21/DESIGN.md` | **NEW** — ce document |

*(Si le composeur du tableau de région est extrait en `TableauDeRegion.cs`, ajouter `+2` — le `.cs` et
son `.meta` : le pathspec laisse le `.meta` derrière.)*

### DTO — forme G, bijection corps ↔ DTO

`JsonUtility` **jette en silence** toute clé non déclarée. Le DTO déclare **exactement** les clés
servies, et la garde R1 asserte la bijection dans les deux sens. Trois champs par signal
(`substance`, `district_profile`, `trend`), deux tableaux d'axes, enveloppe `payload.data`.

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
3. **muet** — visibilité **ON** et `signals.Length == 0` ⇒ **état B2, mots manquants** (§9 Q1).
   Par défaut : la grille éteinte + `00/24`, **sans** les deux `✕` et **sans** le panneau rouge.
4. **peuplé** — `0 < Length ≤ 24` ⇒ cadre **104**, compteur `NN/24`, les cases allumées portent leur mot.

⛔ L'état **muet** n'est **pas** le mur et n'est **pas** une erreur. Les confondre dirait au joueur
qu'il s'est tu alors qu'il parle — c'est la faute que B2 rend possible si personne ne tranche Q1.

---

## 6. Les mots — 21 entrées (FR = littéral maquette, EN généré)

**Aucune** n'existe dans les 31 clés `marche.*`
(mesuré @`af6c3645` : **62** lignes-clés `marche.*` = **31** en EN `string_table.ts:335-365` et **31**
en FR `:3393-3423` — aucune ne porte un rôle de ce tableau). Rôles soumis à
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
| 16 | `genre.tidewater` | tidewater | tidewater | rangée 1 |
| 17 | `genre.spine` | spine | spine | rangée 2 |
| 18 | `genre.stack` | stack | stack | rangée 3 |
| 19 | `genre.lattice` | lattice | lattice | rangée 4 |
| 20 | `genre.glass` | glass | glass | rangée 5 |
| 21 | `genre.verge` | verge | verge | rangée 6 |

- **16-21 sont `en == fr`** ⇒ **6 lignes à ajouter** à `tests/e2e/conventions/_en-egal-fr-classement.txt`,
  classe **`NOM_PROPRE`**, raison recopiée du patron existant `marche.substance.*` (`:29-32`).
- **Rôles courts** (`entete`, `compteur`, `direction`, `genre`) : la 2ᵉ règle de `_en-egal-fr.py`
  interdit dans ces valeurs « », « ; », « ** », « — » entouré d'espaces, et > 40 caractères. Les 12
  valeurs concernées passent ; **n° 11, 12, 15** sont sous le rôle `panneau`, hors `ROLES_COURTS`.
- **n° 7-9** : les chevrons `▲ = ▼` sont **dans la valeur**, comme la maquette les dessine.
  ⚠️ À **vérifier au code** que `▲`/`▼` existent dans l'atlas de la police embarquée — sinon ils
  rendent un carré, et la garde R3 les comptera comme rendus (dette, §8).
- **n° 15, « Coffre »** : le libellé EN de l'écran ㉖/⑲ **n'existe pas** dans `string_table.ts`
  (mesuré : seuls `district.type_batiment.banque = Vault` et `building.type.money_holding = Vault`).
  L'EN proposé dit « the Vault » ; il doit être **aligné** sur le titre EN que rend
  `SettingsScreenController.cs` — à **confronter au code** avant de servir, pas à décider ici.
- **Reco** : servir les 21 clés **dans le même ticket back** que la route (§4 fichier 4), et le client
  code **clé dérivée + repli compté** sur ces littéraux exacts, régime déjà retenu par le lot ardoise
  pour TD-1017.

---

## 7. Gardes PlayMode — structurelles d'abord (socle §5, couche Écran)

**Structurelles** (seules celles-là ont fermé des classes ici) :
- **R0a** tout `Graphic` du tableau de région porte son `CanvasRenderer` — `AddComponent` à
  l'exécution n'honore pas `[RequireComponent]` : sans lui **rien ne dessine et la console est muette**.
  *Contrôle positif* : un `Image` sans `CanvasRenderer` **DOIT** rougir.
- **R0b** tout `Graphic` sous le `Mask` du panneau est un `MaskableGraphic`.
- **R0c** ordre de fratrie : enseigne, les 3 fenêtres, l'en-tête, les **6** rangées, le panneau.

**Puis l'effet** (une garde sur les PARAMÈTRES n'est pas une garde sur l'EFFET : rendre et compter) :
- **R1 BIJECTION du corps** — un corps de succès se désérialise avec **tous** ses champs non nuls, et
  l'ensemble des clés assertées est exactement `{districtProfiles, substances, signals}` ×
  `{substance, district_profile, trend}`. *Contrôle positif* : un corps portant `"medianCents":"1200"`
  ⇒ la garde **nomme** la clé en trop (mur R2.2 : aucun cent ne sort).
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
(4) **CONTRÔLES POSITIFS** : `Image` sans `CanvasRenderer`, clé `medianCents` en trop, axe à 5 membres,
domaine amputé, bascule du jeton de visibilité, 2 lignes même rangée ; **cible inerte** = une case
éteinte, jamais comptée comme allumée. (5) **VALEUR d'une clé PRÉSENTE** : R5 part du **booléen servi**
par `GET /v1/me`, jamais d'une absence de clé. (6) **DIMENSIONNÉ** : 4 états × (0, 1, 2, 24 signaux) =
5 scénarios, grille à son cardinal **réel** 6 × 4. (7) **LIGNES ACTIVES** : R2 et R4 lisent les
**constantes compilées**, jamais un commentaire ni la maquette. (8) **MÊME CLÉ** : tous les comptes de
cases portent sur les enfants de la **même** grille, par le même nom d'objet.

**Ce que les juges devront voir.** Captures à **t=0**, **deux** résolutions (1080×1920, 1080×2400),
patron `PlanchesParEcranCapturePlayModeTests.cs` + `CaptureSousShell.cs` :
`region_peuplee` (2 cases, les 2 mots de direction) · `region_muette` (`00/24`, 0 `✕`) ·
`mur` (le cadre 105 entier) · `region_descend` (la 3ᵉ direction, que la maquette ne dessine pas).
**Référence** = cadres **104** et **105** de `ecrans-brennar-6.html` @`39818df` (`:5656`, `:5659`).
Deux juges ⊥, agents **neufs** (`juge-visuel` puis `juge-donnees`), jamais l'auteur, jamais un juge
précédent de ㉑. Le juge-données devra retrouver **21 textes avec clé** là où il en a compté **0**.

---

## 8. Dettes

### TD-1040 — à **INSCRIRE** (texte proposé, pour `docs_int/tech_debt_inventory.md`)

> **TD-1040 — ㉑ Le marché : le tableau de région et le mur ne sont ni servis ni dessinés.**
> *Ouverte le 2026-11-11 par le design du lot ardoise client (`Tools/marche-ardoise/DESIGN.md` §9),
> jamais inscrite à l'inventaire : seules sources jusqu'ici, ce design §9 et le juge-données
> `Tools/juge-donnees/marche-21/maquette-2026-11-11/rapport.md` (E5, N11-N15).*
> Les cadres **104** et **105** de `ecrans-brennar-6.html` @`39818df` (`:5656`, `:5659`, étiquetés
> « hors lot, à venir · TD-1040 ») dessinent une grille **6 genres d'endroit × 4 substances = 24 cases**
> à directions seules, et le **mur de réciprocité**. **Back** : aucun énumérateur — `GET
> /v1/me/meta-market/signal` exige `substance` + `district_profile` et rend des **cents**
> (`meta-market.controller.ts:76-106`) ; 24 cases ⇒ 24 requêtes, et le mur R2.2 interdit le prix.
> **Client** : 0 ligne — le lot ardoise s'arrête aux cadres 101-103/106/146. **Mots** : 21 textes
> dessinés sans aucune des 31 clés `marche.*`. ㉑ reste **incomplet** tant que ce lot n'est pas livré.
> **Se ferme** quand : `GET /v1/me/meta-market/signals` sert `{districtProfiles, substances, signals[]}`
> avec `trend` seul et le même mur de visibilité ; les 21 clés sont servies dans les 2 bundles ; les
> gardes R0a-R6 sont vertes ; les deux juges ⊥ ont approuvé les cadres 104/105.
> **Détecteur** : la ligne ㉑ de `front.md` reste `[ ] monté` tant que TD-1040 est ouverte.
> **Prescription non re-dérivée** : l'intitulé ci-dessus a été re-mesuré sur
> `af6c3645` (back) et `c70d6040` (client) le 2026-11-12, pas recopié du design d'origine.

### Dettes neuves — **à numéroter par f2** (la plage TD-1100..1119 est épuisée)

| # | intitulé | evidence |
|---|---|---|
| **a** | **l'état « muet » n'a pas de mots** : visibilité ON + 0 signal n'est dessiné dans **aucun** cadre ; le client rend une grille éteinte sans phrase | §3 B2 · §9 Q1 |
| **b** | **l'`<aside>` de l'atelier est périmé** : « AUCUN ÉNUMÉRATEUR » est faux pour l'ardoise depuis `ef8be64e`, encore vrai pour la région | `ecrans-brennar-6.html:5670` |
| **c** | **`▲` / `▼` : glyphes non vérifiés** dans l'atlas de la police embarquée — un carré rendu passerait R3 | §6, note n° 7-9 |
| **d** | **le libellé EN de « Coffre »** n'existe nulle part : l'EN de la clé 15 est généré sans source | §6, note n° 15 |
| **e** | **`region_id` n'est pas observable côté joueur** (dérivé serveur, `:90`) ⇒ impossible, sans pile, de vérifier qu'un `NN/24` donné est atteignable | rapport juge-données, réserve 4 |

**Déjà ouvertes, citées sans re-mesure ici** : TD-1017 (les mots `marche.*` non servis), TD-1019
(compteurs dérivés client), TD-1041 (`sample_count` : prose contre code), TD-966 (`ash` jamais allumé).

---

## 9. Questions ouvertes — numérotées, avec reco

**Q1 — les mots de l'état « muet » (B2).** Visibilité ON, 0 signal : que lit le joueur ?
1. *(reco)* **f2 génère** une 16ᵉ entrée de panneau sur le patron des deux autres — l'écran dit
   « personne n'a encore parlé », distinct du mur ;
2. un cadre neuf à l'atelier avant tout code (coûte un tour d'atelier) ;
3. rien : la grille éteinte, muette. ⛔ **Déconseillé** — le joueur lira le mur.
*Pourquoi ça remonte* : c'est un **mot**, pas une décision technique, et le ruling 08/10 dit que les
mots manquants, f2 les **génère**.

**Q2 — les prix de région (arbitrage user, déjà ouvert).** `signal` rend `medianCents`/`p10Cents`/
`p90Cents` ; le canon de ㉑ interdit le prix modal ; la v6 ne montre que `trend`.
Ce design **suit la maquette** : `trend` seul, et l'énumérateur **ne sert aucun cent**.
Si l'arbitrage s'inverse plus tard, l'ajout est **additif** (on ajoute des clés, on ne renomme rien).
⇒ **rien à trancher pour livrer ce lot.**

**Q3 — un ou deux tickets ?** *(reco)* **Deux** : le back (§4, 8 fichiers, sa revue ⊥ de fin de ticket)
**puis** le client (§5, 5 fichiers), le client ne se codant qu'une fois la route dans le cumul.
Le client dépend en plus de `lot/client1-marche-ardoise-2026-11-11`, **pas encore dans la base**.

**Non mesuré, dit comme tel.** (1) Aucune route n'a été **appelée** : tout le §1 est lu dans le code,
pas dans un corps réel — un corps pourrait porter une clé hors interface. (2) Aucune spec n'a été
**exécutée** : lire une garde n'est pas la faire rougir. (3) Le rendu des glyphes `▲`/`▼` dans Unity
n'est pas mesuré (dette **c**). (4) Aucun créneau Unity n'a été pris (V9).
