# REVUE ⊥ n°2 — `Tools/chaine-cause-30/DESIGN.md` @d3201419 — **NOT_APPROVED**

Relecteur ⊥ n°2, contexte neuf, **n'a pas écrit** ce design et **n'est pas** le relecteur n°1.
Cible : `Tools/chaine-cause-30/DESIGN.md` @`d3201419`, branche `design/chaine-cause-client-30`,
worktree `~/project/mafia-unity-design-cause` (base `a28cf6c1`). Lu par `git show d3201419:<chemin>`.
Contrat back : `~/project/mafia-design-bouchon` @`77094fde`,
`docs/superpowers/specs/2026-11-12-graphe-cause-bouchon.md`.
Back relu : `~/project/mafia-cumul-1114`, `gate/cumul-2026-11-14` tip **44a645a2** (vérifié).
Atelier : `~/project/atelier3d-mafia`, master HEAD **454f4b6** re-mesuré (identique à celui du design).
**Aucun test lancé, aucune porte Unity prise, aucune écriture hors ce fichier.** Statique seulement.

**Verdict : NOT_APPROVED — 1 BLOCKING, 2 IMPORTANT, 5 MINOR.**

---

## 0. Auto-audit — ce que j'ai réellement vérifié

| # | affirmation du design | vérifiée ? | par quoi |
|---|---|---|---|
| 1 | B1 r1 : glyphe `↳` dans l'attendu de G-C1 | **OUI** | corps de §2 (`:838-842`) + patron `:525` relus ligne à ligne |
| 2 | M1 r1 : atelier 172 cadres, cadre neuf 172 | **OUI** | motif `poser-chaine-routes.py:63-69` rejoué au HEAD `454f4b6` |
| 3 | M2 r1 : population M3 = 4 (texte joint) | **OUI** | python, `///`+`//` aplatis, motif **insensible à la casse** |
| 4 | M3 r1 : nœud E, G-C1b | **NON — RÉFUTÉ** | les 5 écrivains des deux colonnes, dans le back @44a645a2 (B1 ci-dessous) |
| 5 | Slug `c_est_ici_que_ca_bouche` | **OUI** | `Libelle.Slug` (`:165-176`) rejoué en python sur les 2 apostrophes |
| 6 | `Gabarit` / `De` / `ParValeur`, ancres | **OUI** | `Libelle.cs:59-81`, `:91-103`, `:117-130` lus |
| 7 | 11 `Gabarit("appro.` ventilés 4/1/5/1 | **OUI** | `grep -o` + `uniq -c` |
| 8 | 4 sites `De("appro","etiquette"` hors contrôleur | **OUI** | `grep -rn` |
| 9 | ordre d'affichage + fr-FR == ordinal | **OUI** | `RangPression:1533-1543`, `ParNom:1656`, `GabaritNom:404`, `Nom():444-446` |
| 10 | `DetteDatee` 51 → 52, `appro.*` 41 → 42 | **OUI** | python sur le bloc, commentaires retirés |
| 11 | population libellés courts 362 → 364 | **OUI** | `python3 tests/e2e/conventions/_en-egal-fr.py` (lecture seule) |
| 12 | recopie migration `0125:156` | **OUI** | `sed -n '156p'`, byte-identique |
| 13 | CSS `.gr30-fl` sans `padding-left`/`margin-left` | **OUI** | `ecrans-brennar-6.html:6881` lu en python (`repr`) |
| 14 | assemblées `Operational` / `CityMap.PlayMode.Tests` | **OUI** | les 2 `.asmdef` lus |

Je n'ai **pas** vérifié : le rendu réel (aucune capture — le design le dit lui-même, §7 NON mesuré (1)) ;
la jouabilité ; le comportement de `JsonUtility` à l'exécution (statique seulement).

---

## 1. BLOCKING

### B1 — **La conjonction `has_arrow ∧ is_blocked_output` est IMPOSSIBLE en production. Le nœud E est une entité INVENTÉE (§4.13), et c'est elle qui porte G-C1b, l'attendu de G-C1 et le cadre d'atelier.**

**Classe** : *une conjonction de deux clés affirmée « forme SERVIE possible » sans avoir confronté les
**ÉCRIVAINS** de la colonne.* **Population de la classe** : **1 racine** (le nœud E), portée par
**10 sites** du document + **1 cadre d'atelier spécifié**. Aucun autre énoncé du design n'appartient à
cette classe (vérifié : les 4 autres nœuds A/B/C/D sont des formes réellement servies, A/B/C/D du
contrat §4 G2).

**L'énoncé mis en cause**, `DESIGN.md:49` :

> **`E = b1504 warm, flèche → b1501, true`** — le maillon qui porte les DEUX […]. Forme **SERVIE
> possible**, pas fabriquée : le contrat §1 mesure qu'`applyRelief` remet `is_blocked_output` ET
> `arrow_to_building_id` à false/NULL **d'un coup** — ce qui retombe ensemble peut être levé ensemble ;
> rien, nulle part dans le contrat, n'exclut la conjonction.

« ce qui retombe ensemble peut être levé ensemble » est une **DÉDUCTION**, et le contrat n'est pas la
bonne cible de mesure : la cible, c'est **qui écrit les deux colonnes**. Mesuré.

**Mesure — tous les écrivains des deux colonnes, back @44a645a2.**

```
$ cd ~/project/mafia-cumul-1114/services/game-back
$ grep -rn "supplyNodePressureRow\|supply_node_pressure" src/ | grep -v "^src/core_loops/supply_chain/supply-node-pressure.repository.ts" | grep -v "^src/db/migrations"
src/db/schema/... (déclaration)      src/progression/loop10/providers/backpressure-critical-trace.provider.ts (SELECT)
src/exceptions/equipment-failure-exception.repository.ts:225  → pressureRepo.deletePressureForBuilding (DELETE)
```

⇒ **aucun écrivain hors `supply-node-pressure.repository.ts`**. Les cinq mutateurs de ce fichier, lus
ligne à ligne, écrivent les **deux** colonnes **dans le même statement** :

| écrivain | ligne | `is_blocked_output` | `arrow_to_building_id` |
|---|---|---|---|
| `accrueSources` (INSERT) | `:148` | `true` | *non fournie* ⇒ DEFAULT `NULL` |
| `accrueSources` (ON CONFLICT) | `:157` / `:159` | `is_blocked_output = true,` | `arrow_to_building_id = NULL,` |
| `applyPropagation` (INSERT) | `:181` | `false` | `v.arrow_to` |
| `applyPropagation` (ON CONFLICT) | `:190` / `:192` | `is_blocked_output = false,` | `arrow_to_building_id = EXCLUDED.arrow_to_building_id,` |
| `applyRelief` | `:224` / `:225` | `is_blocked_output = false,` | `arrow_to_building_id = NULL,` |
| `forceSet` (INSERT + ON CONFLICT) | `:300`/`:302`, `:310`/`:312` | `is_blocked_output: true,` | `arrow_to_building_id: null,` |
| `seedCalmNode` | `:378-382` | défauts (`false`) | défaut (`NULL`) |

Citations exactes (`supply-node-pressure.repository.ts`) :

```
157:        is_blocked_output = true,
158:        blocked_sources = EXCLUDED.blocked_sources,
159:        arrow_to_building_id = NULL,
---
190:        is_blocked_output = false,
191:        blocked_sources = '[]'::jsonb,
192:        arrow_to_building_id = EXCLUDED.arrow_to_building_id,
---
224:        is_blocked_output = false,
225:        arrow_to_building_id = NULL,
---
300:        is_blocked_output: true,
302:        arrow_to_building_id: null,
```

Et la clé servie `has_arrow` est **exactement** le test de nullité de cette colonne
(`supply-chain-graph.service.ts:118`) :

```
118:      hasArrow: n.arrowToBuildingId != null,
```

⇒ **Toute ligne au repos vient du DERNIER de ces statements, et chacun pose une combinaison
MUTUELLEMENT EXCLUSIVE.** Il n'existe aucun chemin — production, tick, BO, ni même la route `_test`
`run-backpressure-update` (`supply-chain-test.controller.ts` n'écrit **aucune** des deux colonnes :
`grep -n "INSERT INTO\|UPDATE "` → 0 hit) — qui rende `is_blocked_output: true` **avec**
`has_arrow: true`. Le contrat lui-même ne produit pas cette forme : son §4 G2 sème **quatre** nœuds
(`CONTRAT:101-106`), A `true`/`NULL`, B `false`/`NULL`, C `true`/`NULL`, D `false`/`A` — **aucune
conjonction**.

**Pourquoi c'est BLOCKING, et pas une note.**
1. `DESIGN.md:47` affirme « Corps fixe `GrapheDeLaCause()` = la **PROJECTION de la forme SERVIE**
   (contrat §4 G2), **rien d'inventé** ». Pour E, c'est **faux** : E n'est ni dans G2, ni servable.
   C'est §4.13 du socle — *« Jamais d'entité inventée pour scoper un test : elle rend les assertions
   vraies par contrainte »* — et §5-(2) : le monde qui rend G-C1b VRAIE n'est pas exprimable dans la
   grandeur assertée, il n'est pas exprimable du tout.
2. **Prémisse fausse qui PORTE le lot** (ruling 07/10 ⇒ TROU ÉNORME, V21). Elle porte, nommément :
   `:47` (« rien d'inventé ») · `:49` (E lui-même) · `:50` (l'ordre d'affichage, qui compte 1504) ·
   `:54` (l'attendu de G-C1, `[Consigne de la Threnny(1504), Soudure Varne(1501), Réserve Nock(1502)]`) ·
   `:55` (**G-C1b en entier**, dont l'anti-vacuité dit « **E seul le fait** ») · `:59` question (6)
   (« **1 nœud qui porte flèche ET cause** ») · `:73` D4 (« les deux ne sont pas exclusives ») ·
   `:78` NON mesuré (2) (« la conjonction est une **forme servie possible** ») · `:81` et `:82`.
3. **Le cadre d'atelier spécifié est un défaut de PRODUCTION, pas un détail.** `DESIGN.md:81` prescrit
   « **Consigne de la Threnny(1504) `warm` + `↳ refoule vers Soudure Varne…` PUIS `↳ C'est ici que ça
   bouche`** (le maillon à deux lignes, qui montre l'ordre) », et `:82` fait dire au cadre, en `aside`,
   « **une flèche et une cause peuvent coexister (Consigne de la Threnny)** ». Le cadre d'atelier est la
   **référence** que le `juge-visuel` ratifiera et contre laquelle l'écran sera mesuré : on y poserait
   une forme que la pile ne peut pas produire, avec une phrase que le code back **réfute**. C'est une
   carte qui ment sur le territoire, déposée dans le canon de ㉚.

**Ce que la correction casse, et qu'il faut traiter en même temps** (je ne corrige pas, je le nomme) :
G-C1b est l'**unique** garde de l'ordre de fratrie, et son sujet est E seul (`:55`). E retiré, la garde
n'a plus de sujet, et les affirmations « l'ordre est **fixé** (§2) **et asserté** » (`:73` D4) et « il
n'est plus supposé » (`:78`) **redeviennent fausses** : l'ordre redevient supposé. La propriété à
asserter (position de `Cause` **après** `Nom` et après `Refoule` quand il est là) est exprimable sur des
formes **atteignables** — un maillon `Nom`+`Refoule` (D) et un maillon `Nom`+`Cause` (A), chacun avec sa
liste d'enfants **exacte** — mais c'est au design de trancher la forme, pas à moi.

---

## 2. IMPORTANT

### I1 — Le même document prescrit l'entrée en `DetteDatee` **et** les 2 lignes de `string_table.ts` : la règle (2) de « zéro repli » rougit dès qu'elles se croisent, et aucun retrait n'est nommé.

`DESIGN.md:26` : `DetteDatee` gagne `"appro.etiquette.c_est_ici_que_ca_bouche"` (**51 → 52**, vérifié).
`DESIGN.md:43` : les deux lignes EN/FR « listées, PAS écrites ici », à poser dans `string_table.ts`.

La règle (2) de la garde, **recopiée** (`ZeroRepliDesLocatairesPlayModeTests.cs:233-235`) :

```
233:            var devenuesServies = DetteDatee.Where(I18nCatalog.Connait).ToList();
234:            Assert.IsEmpty(devenuesServies, $"{devenuesServies.Count} clé(s) de la dette SONT servies désormais — les retirer de " +
235:                "DetteDatee : " + string.Join(" · ", devenuesServies));
```

⇒ **la minute où les 2 lignes sont servies, l'entrée en dette ROUGIT.** Le design borne bien un ordre
(`:69` « ce lot client ne se fusionne qu'**APRÈS** le lot back TD-1035 »), mais **TD-1035 ne porte pas
les mots** : son tableau de changements (`CONTRAT:36-41`) liste 4 fichiers, et `string_table.ts` n'en
fait pas partie (les mots sont au §6, « posés » sans porteur nommé). Les deux moitiés de CE design
peuvent donc atterrir dans n'importe quel ordre, et le document ne nomme ni le **retrait** de l'entrée,
ni son **détecteur** (socle §4.12 : « un différé porte un détecteur »). Le fichier de garde, lui, exige
ce geste explicitement — c'est sa propre convention, `:69` : « **À RETIRER quand la règle (2) rougit** ».
⇒ à nommer dans §7 (ordre des 3 atterrissages, ou le retrait et qui le fait).

### I2 — `DESIGN.md:47` attribue au contrat §4 G2 un corps qu'il ne contient pas.

> « **Corps fixe `GrapheDeLaCause()` = la PROJECTION de la forme SERVIE** (contrat §4 G2), rien
> d'inventé »

Le contrat §4 G2 sème **4** nœuds (`CONTRAT:99` « Quatre nœuds, dimensionnés », table `:101-106`).
Le design en pose **5**. Même après correction de B1 (E retiré), la phrase reste une **attribution
fausse** : A/B/C/D du design ne sont pas « la projection » de G2, ce sont ses homologues — les
`backpressure_index` (0.50/0.50/0.08/0.50) y deviennent des `bucket` (`warm`/`warm`/`silent`/`warm`),
ce qui est une **dérivation** (seuils `backpressure_mild_threshold` 0.10, que le store peut déplacer —
le contrat le dit lui-même, `:110-112` : « Le `bucket` de C n'est **pas** asserté »). Le design épingle
`silent` pour C là où le contrat refuse de l'épingler. Ce n'est pas faux côté client (le corps est
fixe, le bucket est servi tel quel), mais la **justification** l'est : dire « recopié du contrat » ce
qui est dérivé de lui est exactement ce que V15 interdit. ⇒ paraphraser (V17), ne pas citer G2 comme
source du corps.

---

## 3. MINOR

- **m1** — `DESIGN.md:54` / `:50` écrivent les attendus en raccourci (`Consigne de la Threnny(1504)`).
  Le nom **trié et affiché** est le nom composé : `GabaritNom` =
  `"{enseigne} — {district}, îlot {block}"` (`ChaineDApproScreenPlayModeTests.cs:404`), via
  `Nom(enseigne, block)` (`:444-446`). L'ordre tient quand même — les 3 caractères qui départagent
  (`B|C`, `l|o`, `C|S`) sont dans l'**enseigne**, en tête, donc avant tout accent et tout tiret : **la
  mesure de `:50` est EXACTE** (vérifié : fr-FR et ordinal donnent le même ordre). Mais en code
  l'attendu doit s'écrire `Nom("Consigne de la Threnny", "1504")`, comme `:524`, jamais l'enseigne nue.
- **m2** — `DESIGN.md:56` donne à G-C2 un corps à **2 nœuds** (le couple tueur seul), alors que `:59`
  question (6) répond « dimensionné : **5** nœuds ». Deux corps, un seul chiffre : à distinguer.
- **m3** — `DESIGN.md:34` : `TrackText(c.text)` s'écarte de la ligne sœur `:842`
  (`TrackText("↳ " + Libelle.Gabarit(…) + " " + m.Vers)`). **Sans conséquence mesurée** : `c.text` vaut
  déjà la chaîne complète (`NouveauTexteFiche` fait `t.text = texte`, `:1328`), l'appel à `Libelle`
  reste dans l'argument du **vrai** puits (`NouveauTexteFiche`), et `TrackText` n'est pas un seam pour
  l'extracteur (son corps n'affecte aucun `.text` : `:1336-1339`). Noté pour que le coder ne « répare »
  pas vers la forme sœur en croyant à un oubli.
- **m4** — `DESIGN.md:36` cite le style sœur « (`:838-841`) » ; la ligne sœur va jusqu'à `:842`
  (`TrackText`). Ancre courte d'une ligne.
- **m5** (classe C) — `DESIGN.md:17` nomme le cadre 171 « ㉟ *La vente — l'écoulement et la clientèle* » ;
  l'étiquette dans le fichier est `La vente — l'écoulement et la clientèle`, sans le ㉟. Pixel de
  nuance, consigné, non traité.

---

## 4. Findings de la revue ⊥ 1 — état, vérifié dans le CODE

| r1 | état | evidence |
|---|---|---|
| **B1** glyphe `↳` absent de l'attendu de G-C1 | ✅ **FERMÉ** | `DESIGN.md:54` porte « le texte de chacun == **`"↳ " + `**`ValeurAttendue.Cle(…)` ». Rejoué contre le corps de §2 (`:838-839` pose `"↳ " + Libelle.Gabarit(…)`) et contre le patron `:525` du dépôt, qui porte le même `"↳ " + ValeurAttendue.Cle("appro.etiquette.refoule_vers", "refoule vers") + " " + Nom(…)`. `ValeurAttendue.Cle` (`ValeurAttendue.cs:19-23`) rend la valeur du catalogue si servie, sinon le repli : le bon oracle pour un site `Gabarit`. **1/1** |
| **M1** atelier 172 cadres, cadre neuf = 172 | ✅ **FERMÉ et RE-MESURÉ** | motif du dépôt `poser-chaine-routes.py:63-69` rejoué au HEAD **454f4b6** (inchangé depuis le design) : `NB_CADRES= 172` · ㉚ graphe = **IDX 154, l. 6892** · **IDX 171** = `La vente — l'écoulement et la clientèle`, **l. 7080** · `grep -c bouche` = **0**. Motif lâche `<div class="cadre` = **177**, et les 5 `cadre-b` sont bien aux lignes **4686, 4688, 4690, 4692, 4694** — le +5 annoncé. Cadre 154 **byte-identique** sur les 4 révisions (`sha256[:16] = 30ce84572ff1e47a`, `len = 4052` à `39818df`, `a3e02c2`, `73806af`, `454f4b6`), alors que le compte de cadres y vaut **170 → 171 → 172 → 172** : l'avertissement de péremption de l'en-tête est **juste et dû** |
| **M2** population M3 = 4 (texte joint) | ✅ **FERMÉ** | motif durci rejoué (`///` et `//` aplatis, **insensible à la casse** — le site `Controller.cs:633` est en CAPITALES : `⛔⛔ \`nodes\` EST VIDE SUR LE COMPTE DE DÉMO`). `TOTAL JOINT= 4` (Dtos 1 · Controller 2 · Client 1) · `TOTAL LIGNE= 3`. Exactement les deux chiffres de `DESIGN.md:65`, y compris le « le compte par ligne rend **3** ». `Dtos.cs:9` porte bien « `nodes` vide » dans l'en-tête du fichier : hors portée, à ne pas harmoniser — confirmé |
| **M3** ordre flèche + cause non gardé (⇒ nœud E + G-C1b) | ❌ **NON FERMÉ — le correctif introduit B1** | le correctif remplace un trou (ordre supposé) par une **prémisse fausse** (forme impossible). Voir B1 |
| 4 MINOR r1 | ✅ **vérifiés, tous exacts** | **m1** : 11 `Libelle.Gabarit("appro.` dans le contrôleur, ventilés **4 `titre` · 1 `sous_titre` · 5 `etiquette` · 1 `etat`** (`grep -o`+`uniq -c`), et **4** sites `De("appro","etiquette"` hors contrôleur : `ChaineDApproGestes.cs:143,144,145` + `ChaineDApproFeuille.cs:212` (`Feuille.cs:242` est `cout`, bien exclu). **m2** : `Ecarts` compare deux `HashSet` (`:681-687`), jamais un `AreEqual` ordonné. **m3** : `MotPression:1557-1567` → `warm` = « Engorgé », `silent` = « Rien ne bloque » ; `TeinteDeRang:1583-1593` → rang 1 = `#e08a4a`, rang 3 = `#8fb59a` ; et le cadre 154 donne bien « **Ne livre plus** » à Soudure Varne (il l'y met en `critical`) ⇒ la recopie par la BANDE est la bonne. **m4** : `Dtos.cs:9` hors portée, confirmé |

---

## 5. Le reste du document, relu à neuf — ce qui TIENT (mesuré, pas lu)

Rien de ce qui suit n'a bougé sous mesure ; je le consigne pour que l'auteur sache ce qui est **acquis**
et n'ait pas à le re-défendre.

- **§0.1 forme G** — `SupplyChainNodeDto` (`ChaineDApproDtos.cs:70-77`) déclare bien **4** champs
  (`building_id`, `bucket`, `has_arrow`, `arrow_to_building_id`). Aucune épingle d'ensemble de clés
  n'existe aujourd'hui sur ce DTO (`grep -rn "has_arrow\|SupplyChainNodeDto" Assets/Tests/`) : G-C3 est
  bien **neuve**, et le jumeau `EcranApproTD1013_RouteDto_EpingleDesSeptCles_ControlePositif`
  (`:690-707`) porte exactement le patron annoncé, contrôle positif `:703-704` compris.
- **§0.2 « rien à supprimer »** — `grep -rniE "cause|bouche|bouchon|at_source|sans flèche"` sur
  `ChaineDAppro/` + les 2 suites PlayMode : **1 hit**, `ChaineDApproScreenController.cs:617`, le mot
  français « cause 3 » d'un rapport de juge. Exactement l'énoncé du design. La règle réfutée n'a
  **jamais** été codée côté client.
- **§1 recopie V15** — `0125_supply_chain.sql:156` @44a645a2 :
  `  "is_blocked_output"       boolean       NOT NULL DEFAULT false,` — **byte-identique** à la recopie
  de `DESIGN.md:23`. `bool` non nullable justifié.
- **§1 ancres client** — `Maillon` **:1629-1633** ✓ · `Maillons` initialiseur **:1667-1675** ✓ (`Vers = …`
  à `:1674`) · `ConstruireMaillon` **:801-845**, bloc `if (m.Vers != null)` **:829-843** ✓ · `ParNom`
  fr-FR **:1656** ✓ · `DetteDatee` **:43**, bloc ㉚ **:74-75** ✓.
- **§1 LireGraphe non touché** — l'argument tient : `MaintainingServi` (`Dtos.cs:96-98`) n'existe que
  parce qu'*absent* et *faux* s'y dessinent différemment ; ici les trois mondes rendent **aucune ligne**.
  Un maillon de plus pour une différence invisible n'en est pas un. **Trou documenté, pas masqué** —
  et §6 + TD-1184 le nomment avec son détecteur. **À saluer, pas à faire disparaître.**
- **§2 gabarit existant** — CSS mesuré, `ecrans-brennar-6.html:6881` :
  `.appr6 .gr30-fl{display:block;margin-top:4px;font:6.4px/1.2 'DejaVu Sans';font-style:normal;color:#91876e}`
  ⇒ **ni `padding-left` ni `margin-left`** (le `↳ ` EST l'indentation) · `6.4px` = le `6.4f` du design ·
  `#91876e` = `EncreFleche` (`:705`, `Hex("#91876e")`) · `margin-top:4px` = `v.spacing = Px(4f)` (`:822`).
  **Aucune couleur, aucun jeton, aucune classe neufs** — exact. Garde N3 : `DetteDeuxBranches` porte
  `{ "ChaineDApproScreenController.cs", 1 }` (`LitterauxNommesPlayModeTests.cs:51-55`) : un `if`, jamais
  un ternaire, est la bonne lecture.
- **§3 le mot** — `Slug` (`Libelle.cs:165-176`) rejoué : `C’est ici que ça bouche` **et**
  `C'est ici que ça bouche` rendent tous deux `c_est_ici_que_ca_bouche` ⇒ `De` et `Gabarit` produisent
  la **même** clé, la clé **RATIFIÉE** du contrat (`CONTRAT:151`). D3 est donc une vraie non-déviation.
  `ParValeur` (`:94`, `:96`) dériverait bien `appro.etiquette.true` sur un booléen : exclusion juste.
  Replis comptés à l'identique : `Gabarit:126-128` vs `De:77-79` — même `NbReplis`, même `ClesEnRepli`.
  Ancres i18n @44a645a2 : EN `:768-770` (le bloc `appro.etiquette.*` finit à `:770`), FR `:3809-3811` —
  les deux points d'insertion de `DESIGN.md:43` sont justes. Garde des libellés courts : `'etiquette'`
  ∈ `ROLES_COURTS` (`_en-egal-fr.py:70-74`), prédicat de glose `:83` dans `gloses` `:76-84` ; **23** et
  **21** caractères, aucun motif interdit. Baseline mesurée **aujourd'hui, lecture seule** :
  `LIBELLÉS COURTS : population 362 · GLOSES : 0` ⇒ **362 → 364** exact.
- **§4 corps fixe** — `BatimentsDuCadre()` **:417-421** ✓ (b1501 Soudure Varne, b1502 Réserve Nock,
  b1503 Clés-Minute Rook, b1504 Consigne de la Threnny, b1505 Billard Marr). `Noeud` **:423-424**,
  signature `(string id, string bucket, string vers = null)` : un `bool cause = false` **en dernier**
  laisse compiler tous les appels existants, y compris le positionnel `Noeud("b-rase", "silent")` de G6
  (`:663`). `bucket` recopié du domaine fermé `export type BackpressureBucket = 'silent' | 'mild' |
  'warm' | 'critical';` (`backpressure-bucket.ts:22` @44a645a2) — **V15 respectée**.
- **§4 ordre d'affichage** — recalculé et **confirmé** : `RangPression` (`:1533-1543`) `warm`=1,
  `silent`=3 ; tri `Rang` → `ParNom` (fr-FR) → `CompareOrdinal(Id)`. Groupe `warm` : Billard Marr(1505) ·
  Clés-Minute Rook(1503) · Consigne de la Threnny(1504) · Soudure Varne(1501) ; puis Réserve Nock(1502).
  Les 3 positions qui départagent sont `B|C` (idx 0), `l|o` (idx 1 — **avant** le `é` et le `-` de
  « Clés-Minute »), `C|S` (idx 0) : toutes ASCII, même casse ⇒ **fr-FR == ordinal**, l'ordre ne dépend
  pas de la collation de la machine. **Mesure exacte.** L'attendu de G-C1 `[1504, 1501, 1502]` et son
  contrôle positif inversé `[1505, 1503]` en découlent correctement (sous réserve de B1 pour 1504).
- **§4 anti-vacuité i18n** — faisable : `DetteDatee` est `internal` et déjà consommée depuis
  `ChaineDApproScreenPlayModeTests.cs:671` ; patron `GestesD4`
  (`ChaineDApproGestesPlayModeTests.cs:556-578`) relu, `RemettreLesCompteurs` + relevé de
  `Libelle.ClesEnRepli` : la forme annoncée est bien celle du dépôt.
- **§4 bas de page** — « ces gardes tournent sur un **corps fixe** […] **jamais** l'atteignabilité »
  (`:60`) : honnête, et aligné sur le contrat (`CONTRAT:74-80`, TD-1106). **Aucun E2E dans le lot** : V14.
- **§5 V17** — le docblock visé (`Dtos.cs:64-68`) est bien l'énoncé faux, et l'exigence de
  **paraphrase** + **reprise** de l'énoncé daté-vrai (« `nodes` était VIDE sur le compte de démo au
  2026-09-03 ») est la bonne lecture de V17 et de §4.9. Portée écrite, motifs par index, comptes
  avant/après, contrôle au même commit : conforme.
- **§7 statiques** — les 4 fichiers touchés sont bien répartis sur **2** assemblées :
  `Assets/Scripts/Operational/Operational.asmdef` → `Operational` et
  `Assets/Tests/PlayMode/CityMap.PlayMode.Tests.asmdef` → `CityMap.PlayMode.Tests`. L'ordre
  `--frais Operational` **puis** `--frais CityMap.PlayMode.Tests` est le bon (DLL sœur datée), et
  `--controle` sur **chacun** des 4 est exigé (V7). « lire le compte de sources imprimé » : bonne garde
  contre le vert d'un fichier absent du `.csproj`. **0 fichier neuf** confirmé (les 4 éditions sont des
  fichiers existants).
- **Régression joueur sur ㉚ : AUCUNE trouvée.** Un champ `bool` déclaré et non servi vaut `false`
  (`JsonUtility`) ⇒ `EstLaCause` faux ⇒ aucune ligne ⇒ écran **identique à aujourd'hui**. Aucun test
  existant n'épingle un compte ou un ensemble de `RenderedTexts` de ㉚ que la ligne neuve ferait bouger
  (les corps existants n'ont aucun nœud cause) ; `G2` (`:513-535`), `G6` (`:651-672`) et `GestesD4`
  compilent et restent verts sous l'ajout du paramètre optionnel en dernier.

---

## 6. Ce qu'il reste à faire pour APPROVED

**Un seul BLOCKING.** Il se ferme par une **mesure**, pas par un tour d'argument : soit l'auteur produit
l'écrivain back qui pose `is_blocked_output = true` **sans** mettre `arrow_to_building_id` à `NULL` dans
le même statement — et B1 tombe, je le lâche —, soit le nœud E et les 10 sites qu'il porte sortent du
document **et du cadre d'atelier**, avec la garde d'ordre reposée sur des formes atteignables.
I1 et I2 sont des notes à traiter dans la même passe ; les 5 MINOR n'appellent pas de tour de revue.

Conformément au régime (07/10) : **design ⇒ on itère jusqu'à 0 BLOCKING.** Le tour suivant ne relit que
le **delta** et ce BLOCKING.

— relecteur ⊥ n°2, 2026-11-12.
