# REVUE ⊥ n°3 — `Tools/chaine-cause-30/DESIGN.md` @70370a44 — **APPROVED**

Relecteur ⊥ n°3, contexte neuf. **N'a pas écrit** ce design, **n'est ni le relecteur n°1 ni le n°2.**
Cible : `Tools/chaine-cause-30/DESIGN.md`, branche `design/chaine-cause-client-30`, HEAD **70370a44**
(worktree `~/project/mafia-unity-design-cause`, base client `a28cf6c1`).
Contrat back : `~/project/mafia-design-bouchon` @**77094fde**, `docs/superpowers/specs/2026-11-12-graphe-cause-bouchon.md`.
Code back : `~/project/mafia-cumul-1115` @**70ea6e07** (`gate/cumul-2026-11-15`). Baseline `main` @**51cece7d**
(dépôt `~/project/mafia-clean-city`). Atelier : `~/project/atelier3d-mafia` master @**454f4b6**, re-mesuré.

**GEL MACHINE respecté** : aucun Unity, aucun `tsc`, aucun `node`, aucun docker, aucune suite lancée, aucun
python sur tout l'arbre (seulement sur des fichiers nommés). **Lecture seule**, aucune écriture hors ce fichier.

**Verdict : APPROVED — 0 BLOCKING, 4 IMPORTANT, 9 MINOR.**
Les 13 findings sont des **notes** (dette) : aucun n'appelle de tour de revue (ruling 07/10 : BLOCKING = le code
écrit d'après ce design serait FAUX, ou impossible à écrire).

---

## 0. Auto-audit — ce que j'ai RÉELLEMENT rejoué contre le corps

| # | affirmation | vérifiée ? | par quoi |
|---|---|---|---|
| 1 | `is_blocked_output` déclaré `:86` + recopié `:138` (contrôleur) | **OUI** | `sed -n '82,92p'` / `'132,144p'` + `grep -n` |
| 2 | `NodeGraphView.isBlockedOutput` `:52`, map `:122`, `hasArrow` `:120` | **OUI** | `sed -n '46,56p'` / `'112,126p'` |
| 3 | i18n EN `:3132` / FR `:6199` / commentaire `:6198` ; sœur EN `:768` FR `:3846` | **OUI** | `sed` + `grep -n` |
| 4 | épingle FR **glyphe par glyphe** (U+2019 = 1 hit, ASCII = 0) | **OUI** | python sur `string_table.ts` |
| 5 | **les 5 mutateurs**, les 2 colonnes dans le MÊME statement | **OUI** | `sed` sur `:145-162`, `:178-195`, `:219-228`, `:296-315`, `:380-386` |
| 6 | recensement des écrivains : 5 fichiers, 1 décl., 3 SELECT, 1 repo | **OUI** | `grep -rln` = 5, corps des 3 SELECT ouverts |
| 7 | **0 écriture en migration** (seul `DELETE` `0181:28`) | **OUI** | `grep -rniE` sur les 3 migrations |
| 8 | `0125:156` byte-identique · `0125:158` nullable sans DEFAULT | **OUI** | `sed -n '154,160p'` + `od -c` |
| 9 | `DetteDatee` = **51** clés, **0** hors du bloc `:43-107` | **OUI** | python sur le bloc, commentaires retirés |
| 10 | **40/51** servies au cumul · **0/51** sur `main` · clé cause absente de la dette | **OUI** | python sur les 2 `string_table.ts` |
| 11 | règle (2) `:233-235` **recopiée** · (1) `:218-219`+`:230-231` · (3) `:114` vide | **OUI** | `sed -n '210,245p'` et `'104,120p'` |
| 12 | atelier : 172 par occurrence, 170 par ligne, lâche 177, 5 `cadre-b` | **OUI** | `grep -o … \| wc -l`, `grep -c` |
| 13 | idx **154** l. 6892 · idx **171** l. 7080, ㉟ au commentaire l. 7079 | **OUI** | python (`re.finditer`) + `sed` |
| 14 | cadre 154 **byte-identique** sur les 4 révisions | **OUI** | `sha256[:16]=30ce84572ff1e47a`, `len=4052` ×4 |
| 15 | slug `c_est_ici_que_ca_bouche` sur les 2 apostrophes | **OUI** | `Slug` (`:165-176`) rejoué en python |
| 16 | `Gabarit` `:117-130`, replis `:126-128` == `De` `:77-79` | **OUI** | `sed -n '115,132p'`, `'56,82p'` |
| 17 | 11 `Gabarit("appro.` ventilés **4/1/5/1** · 4 sites `De` hors contrôleur | **OUI** | `grep -o` + `uniq -c`, `grep -rn` |
| 18 | ancres client : `:1629-1633`, `:1660-1685`, `:1667-1675`, `:800-845`, `:829-843`, `:822`, `:835`, `:838-842`, `:842`, `:705`, `:1328`, `:1336-1339`, `:617` | **OUI** | lues ligne à ligne |
| 19 | tests : `:404`, `:417-421`, `:423-424`, `:444-446`, `:524`, `:525`, `:663`, `:681-688`, `:690-707`, `:1533-1543`, `:1583-1593`, `:1656`, N3 `:51-55` | **OUI** | `sed` bornés |
| 20 | CONTRAT `:99`, `:101-106`, `:110-112`, `:151`, §7 `:179-180` | **OUI** | `sed` + `grep -n` |
| 21 | M1=1 · M2=1 · M3 **JOINT 4 / LIGNE 3** | **OUI** | python, `///` aplatis (voir I-3) |
| 22 | `_en-egal-fr.py` : `'etiquette'` ∈ ROLES_COURTS `:70-74`, glose `:83` ∈ `:76-84` ; 23 / 21 car. | **OUI** | `sed -n '66,86p'` + python |
| 23 | aucune garde existante ne mord sur la ligne neuve | **OUI** | N2/L2/M2/R2 + les 17 suites citant `ChaineDAppro` ouvertes (voir I-4) |
| 24 | plage TD **1184-1189 libre** | **OUI** | `grep -nE "^\| *TD-118[4-9]"` = 0 hit (cumul) |

**Je n'ai PAS vérifié** (gel gate, écrit comme tel) : le typecheck `Tools/typecheck-hors-porte.py` (le fichier
existe, `ls` : 12 587 o) ; la population de `_en-egal-fr.py` après les 2 lignes du cumul ; le rendu réel ;
`nodes` encore vide sur le compte de démo (énoncé daté 2026-09-03, prémisse de TD-1187, **non re-mesurable**).

---

## 1. Les 8 findings de la revue ⊥ 2 — état vérifié dans le CODE, pas dans la table

### B1 (le nœud E, forme impossible) — ✅ **FERMÉ, et la prémisse est désormais MESURÉE**

Le retrait est effectif, et surtout l'énoncé qui le remplace tient. Les **5 mutateurs** de
`core_loops/supply_chain/supply-node-pressure.repository.ts` @70ea6e07, lus ligne à ligne :

```
147:      INSERT INTO ${supplyNodePressureRow} (player_id, building_id, backpressure_index, is_blocked_output, blocked_sources, last_propagation_tick)
148:      SELECT ${playerId}::uuid, v.building_id, v.delta, true, v.sources, ${gameMinute}::bigint
157:        is_blocked_output = true,
159:        arrow_to_building_id = NULL,
180:      INSERT INTO ${supplyNodePressureRow} (player_id, building_id, backpressure_index, is_blocked_output, blocked_sources, arrow_to_building_id, source_distance_hops, last_propagation_tick)
181:      SELECT ${playerId}::uuid, v.building_id, v.received, false, '[]'::jsonb, v.arrow_to, v.hops, ${gameMinute}::bigint
190:        is_blocked_output = false,
192:        arrow_to_building_id = EXCLUDED.arrow_to_building_id,
224:        is_blocked_output = false,
225:        arrow_to_building_id = NULL,
300:        is_blocked_output: true,
302:        arrow_to_building_id: null,
310:          is_blocked_output: true,
312:          arrow_to_building_id: null,
382:      INSERT INTO ${supplyNodePressureRow} (player_id, building_id)
384:      ON CONFLICT (player_id, building_id) DO NOTHING
```

Les **7 lignes du tableau §0.4 sont EXACTES à la ligne près.** Les deux DEFAULT invoqués sont recopiés du
bon endroit (`sed -n '154,160p' src/db/migrations/0125_supply_chain.sql`) :

```
156:  "is_blocked_output"       boolean       NOT NULL DEFAULT false,
158:  "arrow_to_building_id"    uuid,
```

Recensement **refait à neuf** (je ne me suis pas fié au compte du design) :

```
$ grep -rln "supplyNodePressureRow" src/ | wc -l
5
$ grep -rniE 'insert into "?supply_node_pressure|update "?supply_node_pressure|delete from "?supply_node_pressure' src/db/migrations/
src/db/migrations/0181_demoli_legs_pression_rattrapage.sql:28:DELETE FROM "supply_node_pressure" p
$ grep -nE "INSERT INTO|UPDATE |\.insert\(|\.update\(|forceSet|accrueSources|applyPropagation|applyRelief|seedCalmNode" \
    supply_chain/supply-chain-test.controller.ts compression/compression-test.controller.ts
(0 hit)
```

Appelants des 5 mutateurs, hors du repository : `backpressure-update.service.ts:154/183/187` (le tick),
`supply-chain-admin.controller.ts:400` (`forceSet`, BO), `onboarding-grant.service.ts:451` (`seedCalmNode`).
⇒ **la clôture « production, tick, BO, route `_test` » est COMPLÈTE**, et `hasArrow` est bien le test de
nullité (`supply-chain-graph.service.ts:120 : hasArrow: n.arrowToBuildingId != null,`).
⇒ `is_blocked_output: true ∧ has_arrow: true` est **hors de l'image de la pile**. B1 tombe sur mesure, pas
sur argument. Le document ne garde **aucun résidu vivant** de E (`grep -nE "G-C1b|nœud E|b1504|Threnny"` : 4
hits, tous historiques ou négatifs — `:14` table, `:83` « Pas de 5ᵉ nœud », `:84` « E retiré », `:121`
« Consigne de la Threnny n'est PAS dans le cadre »).

### I1 (le croisement `DetteDatee` × `string_table.ts`) — ✅ **FERMÉ, comptes refaits**

```
$ python3 -I compte_dette.py  ZeroRepli…cs  <string_table.ts du cumul 70ea6e07>
lignes du bloc  = 65        cles trouvees = 51      cles distinctes = 51
cles-like hors bloc = 0 []
SERVIES = 40 / 51           NON servies = 11
cause presente ? True       la cle est-elle dans DetteDatee ? False
$ … même script contre `git show 51cece7d:…/string_table.ts`
SERVIES = 0 / 51            cause presente ? False
```

⇒ **51 clés, 0 hors de la portée `:43-107`, 40 servies au cumul, 0 sur `main`**, et la clé de la cause
n'est dans aucune liste. Les trois chiffres du design sont exacts. La règle (2), recopiée du fichier
(`sed -n '210,245p'`), est bien `:233-235` et bien `DetteDatee.Where(I18nCatalog.Connait)` ⇒ **une 52ᵉ clé
elle-même servie FABRIQUERAIT un rouge** : le retrait de l'entrée est la bonne option, pas la conservatrice
par défaut mais la **mesurée**. La règle (1) ne la réclame pas : `:218-219` ne relève que
`Libelle.ClesEnRepli`. La règle (3) lit `CleesAttenduesNonBranchees` = `new string[0]` (`:114`) ✓.

### I2 (attribution fausse au contrat §4 G2) — ✅ **FERMÉ**

Le contrat, relu : `:99` « Quatre nœuds, dimensionnés », table `:101-106` (A `true`/`NULL`, B `false`/`NULL`,
C `true`/`NULL`, D `false`/A), et `:110-112` « Le `bucket` de C n'est **pas** asserté : il dépend de
`backpressure_mild_threshold` ». Le design dit maintenant **homologue** et **transposé**, assume `silent`
comme **décision de ce design**, et ne recopie du fichier que ce qui s'y recopie
(`backpressure-bucket.ts:22`, vérifié). Le mot « PROJECTION » n'apparaît plus qu'en citation de la r1.

### m1 à m5 — ✅ **tous FERMÉS**

- **m1** : patron `:524` = `CollectionAssert.AreEqual(new[] { Nom("Clés-Minute Rook", "1503") }, avecFleche, …)` ;
  `Nom` `:444-446` = `ValeurAttendue.Cle("game.fiction.building.name", GabaritNom, …)` ; `GabaritNom` `:404`. Les
  attendus de G-C1 sont écrits sous cette forme.
- **m2** : deux corps nommés, un chiffre chacun (voir toutefois **m-2** ci-dessous).
- **m3** : gardé **avec sa raison**, et la raison est vraie : `NouveauTexteFiche` fait `t.text = texte;`
  (`:1328`), `TrackText` est `if (!string.IsNullOrEmpty(texte)) renderedTexts.Add(texte);` (`:1336-1339`) —
  aucun `.text` affecté, ce n'est pas un seam. Le cliquet est bien **nommé** `:835`.
- **m4** : `:842` = `TrackText("↳ " + Libelle.Gabarit("appro.etiquette.refoule_vers", "refoule vers") + " " + m.Vers);`
  — l'ancre `:838-842` est juste ; plus aucun `:838-841` vivant.
- **m5** : `l. 7079` = `<!-- ㉟ LA VENTE — l’écoulement et la clientèle · posé par poser-vente-35.py -->`,
  `l. 7080` = `<div class="etiquette">La vente — l’écoulement et la clientèle</div>`. Étiquette recopiée, ㉟
  au commentaire. Exact.

**Aucune régression introduite par les corrections** : la branche ne touche que 3 fichiers de documentation
(`git diff --stat a28cf6c1..HEAD` : DESIGN.md 122, REVUE-1.md 458, REVUE-2.md 314 — 0 ligne de code).

---

## 2. Passe neuve — les gardes du design, les 8 questions, les contrôles positifs

**G-C1.** Corps 4 nœuds (A 1501 warm/true, B 1505 warm/false, C 1502 silent/true, D 1503 warm/flèche/false).
Ordre d'affichage re-dérivé du code (`RangPression:1533-1543` warm=1 silent=3, `ParNom` fr-FR `:1656`,
`CompareOrdinal(Id)`) : **1505 · 1503 · 1501 · 1502**. Porteurs de `Cause` dans cet ordre = **[1501, 1502]** =
l'attendu du design ✓. Contrôle positif (4 booléens **inversés**) : porteurs = **[1505, 1503]** = l'attendu
annoncé ✓, et l'`AreEqual` ORDONNÉ sur valeurs ABSOLUES **DOIT** rougir. Les deux mondes dégénérés
(« toutes les lignes », « aucune ») tombent tous deux sur la liste ordonnée ✓ ; la liste d'enfants **exacte**
interdit l'enfant muet de trop. Les noms d'enfants assertés existent dans le corps qui les produit :
`TexteSerif(n.transform, "Nom", …)` `:826` et `NouveauTexteFiche(n.transform, "Refoule", …)` `:838` ; `Etat`
est posé sur `go.transform` `:844`, **donc hors du `N`** — la liste `["Nom","Cause"]` est bien la bonne
population. L'EFFET (texte lu sur le `TextMeshProUGUI`) et non les paramètres ✓ (§5-(3)).

**G-C2.** 2 nœuds, **une seule variable** entre les deux rendus, bande et flèche inertes ✓ ; le contrôle
(booléens échangés ⇒ la ligne passe sur B) DOIT rougir ✓.

**G-C3.** `Ecarts` compare deux `HashSet` (`:681-688`), jamais un `AreEqual` ordonné ✓ — `Type.GetFields`
n'ordonne rien. Le jumeau `:690-707` porte exactement le patron annoncé, contrôle positif
`:703-704` compris (`"servie mais non déclarée : time_to_collapse_bucket"`). Le DTO ne gagne **aucun** champ
`[NonSerialized]` (§1 « Rien d'autre »), donc `GetFields()` rend **exactement** les 5 noms de la liste écrite
à la main ✓ — si le design avait ajouté un drapeau de présence, la garde serait devenue fausse en silence.
La limite est écrite et juste : seule la réflexion voit un champ **mal nommé**.

**Code écrivable tel quel** : `NouveauTexteFiche(Transform, string, string, float, Color, bool)` (`:1321-1322`)
→ l'appel de §2 a la bonne arité ; `n` est en portée à l'endroit prescrit (déclaré `:820`, bloc posé après
`:843`) ; `Noeud` gagne `bool cause = false` **en dernier** et les appels existants compilent, dont le
positionnel `Noeud("b-rase", "silent")` `:663` ; `EncreFleche` `:705` = `Hex("#91876e")` = le CSS
`ecrans-brennar-6.html:6881` (`…margin-top:4px;font:6.4px/1.2 'DejaVu Sans';…color:#91876e`), **ni
`padding-left` ni `margin-left`** ⇒ le `↳ ` EST l'indentation, le garder est juste.

**Gardes existantes, cherchées depuis l'ÉCRIVAIN** (un littéral neuf + un appel `Libelle` neuf dans
`Assets/Scripts`, un enfant neuf sous le `N`) : N2 `LitterauxNommesPlayModeTests:203` (allowlist EXACTE),
L2 `I18nHorsLibellePlayModeTests:99`, M2 `MessageDeDevHorsTmpPlayModeTests:296`,
`LitterauxDeCouleurPlayModeTests:334`, R2 `ReplisPlayModeTests:48` (`Couvre`, domaines de VALEUR),
G3 `ChaineDApproScreenPlayModeTests:542-556` (`AreEquivalent` sur les `Nom`), V6
`ChaineDApproGestesPlayModeTests:1300` (`AreEqual(22, contrat.Count)`). **Aucune ne mord** : la ligne sœur
`:838-839` est le témoin existant de la même forme (même `Libelle.Gabarit(clé, repli)` dans l'argument du
puits), le littéral est du français joueur, le domaine `appro.etiquette` existe déjà, les 22 clés de V6 sont
celles du contrat §1.5 (couts, pas TD-1035), et **tout corps fixe existant rend `is_blocked_output` à `false`**
(champ neuf + `Noeud(cause = false)`) ⇒ la ligne est inerte partout ailleurs. Régression joueur : aucune.

---

## 3. IMPORTANT (4) — des notes, pas un tour de revue

### I-1 — §0.4 compte un DELETE à **un** appelant ; il en a **deux**

`DESIGN.md:34` : « `deletePressureForBuilding` (`:95`, appelé par `equipment-failure-exception.repository.ts`) ».

```
$ grep -rn "deletePressureForBuilding" src/
src/exceptions/equipment-failure-exception.repository.ts:225:      const pressureDeleted = await this.pressureRepo.deletePressureForBuilding
src/core_loops/demolition/decommission.repository.ts:309:      const pressureDeleted = await this.pressureRepo.deletePressureForBuilding(tx,
```

**Classe** : *un écrivain compté par sa méthode et non PAR MAILLON (V18).* **Population : 1 sur 7 écrivains**
(les 6 autres sont correctement attribués — vérifié un par un ci-dessus). La conclusion ne bouge pas (un
DELETE ne fabrique aucune conjonction, et j'ai ouvert le corps : `.delete(supplyNodePressureRow).where(…)`
`:96-99`), mais la clôture « 0 restant non classé » s'appuie sur une énumération incomplète. ⇒ note.

### I-2 — l'`aside` du cadre plante un **absolu** dans le canon, sans sa péremption DANS le cadre

`DESIGN.md:122` : « **une flèche et une cause ne coexistent jamais** ». La table des corrections (`:14`)
annonce la phrase fausse « **supprimée** » — exact — mais ne dit pas qu'une phrase **opposée et absolue** l'a
remplacée. Or l'`aside` est la **référence que le `juge-visuel` ratifiera** : §4.9 veut qu'un énoncé daté porte
son mode d'emploi de péremption *là où il est lu*. Le détecteur existe (TD-1186) mais vit dans
`tech_debt_inventory.md`, pas dans le cadre. L'`aside` nomme bien le mécanisme (« les deux colonnes s'écrivent
dans le même statement et s'excluent (§0.4) »), ce qui permet de re-dériver — d'où IMPORTANT et non BLOCKING.
⇒ remède d'une ligne : daté + renvoi au détecteur dans l'`aside` lui-même.

### I-3 — le motif DURCI de §5 ne nomme pas l'**insensibilité à la casse**, dont ses deux chiffres dépendent

`DESIGN.md:98` annonce « comptés sur le texte JOINT — `python3`, retours à la ligne et préfixes `///`
aplatis » puis **M3 = 4** avec « le compte par ligne rend **3** : c'est le contrôle du durcissement ».
Mesuré sur les 3 fichiers (`ChaineDApproDtos.cs`, `…ScreenController.cs`, `ChaineDApproClient.cs`) :

```
avec re.I   : JOINT= 4   LIGNE= 3        ← les deux chiffres du design
sans re.I   : JOINT= 3   LIGNE= 2
```

Le site `…ScreenController.cs:633` est en CAPITALES (`⛔⛔ \`nodes\` EST VIDE SUR LE COMPTE DE DÉMO`). **La
casse est donc un composant du durcissement, non écrit** — et pire, le JOINT sensible à la casse (**3**)
**collisionne numériquement** avec le « compte par ligne » annoncé (3) : un `coder` qui rejoue sans `re.I`
trouve « 3 / 2 », croit tenir le contrôle, et conclut que le design se trompe. §4.2 : un motif qui rend le
résultat espéré est le moment de le durcir — ici le durcissement est fait mais pas **déclaré**.
⇒ ajouter « insensible à la casse » au motif, et les 4 ancres (`Dtos.cs:64-65`, `Controller.cs:29`, `:633`,
`Client.cs:94` — les 4 vérifiées une par une).

### I-4 — §7 n'asserte rien sur les **4 autres** gardes qui balaient `Assets/Scripts`

Le design ne nomme que N3 (« Garde N3 inchangée (1) », vérifié : `LitterauxNommesPlayModeTests.cs:55` porte
`{ "ChaineDApproScreenController.cs", 1 }`). Quatre autres balaient le même arbre et mordent sur la classe
« littéral neuf / clé neuve / couleur » : **N2** `:203` (dont une branche « allowlist **PÉRIMÉE** »),
**L2** `:99`, **M2** `:296`, **LitterauxDeCouleur** `:334`. §4.1 : avant « rien d'autre », énumérer les
chemins qui produiraient le même effet. **Je les ai ouvertes : aucune ne rougit** (argument ci-dessus, la
ligne sœur est le témoin), donc c'est une lacune de **démonstration**, pas de code. ⇒ une ligne en §7.

---

## 4. MINOR (9)

- **m-1** — §7 « NON mesuré » énumère **(1) (2) (4) (5) (3)** : ordre cassé. Et le paragraphe suivant ouvre
  sur « **(4) Le cadre d'atelier** » (= la ligne 4 du tableau §1), qui **collisionne** avec le (4) de la liste
  juste au-dessus. §4.8 (sections inchangées qui citent ce qui a bougé).
- **m-2** — contradiction interne : la table `:18` (m2) attribue `GrapheDeLaCause()` à « (G-C1, **G-C3**) »,
  alors que `:80` écrit « **G-C3 n'a pas de corps d'écran** ». Le second est juste (G-C3 est réflexion + un
  nœud JSON).
- **m-3** — `:34` « Par nom littéral de table, hors migrations : **0** écriture (les hits sont des
  commentaires) » : inexact. Hors migrations, `supply_node_pressure` apparaît aussi en **valeurs de chaîne**
  non commentées — `supply-chain-admin.controller.ts:411 targetEntityType: 'supply_node_pressure'`,
  `backpressure-critical-trace.provider.ts:83 targetRef: { entity: 'supply_node_pressure', … }` — et comme nom
  de table drizzle (`db/schema/supply_chain_loops.ts:100`, `:115`). Aucune n'est une écriture : **la
  conclusion tient**, la caractérisation non.
- **m-4** — `:34` prend sa preuve dans un **commentaire** : « la migration `0181…` (« deux DELETE, aucune
  écriture ailleurs », `:12`) ». Mesuré indépendamment : le seul statement d'écriture visant la table dans les
  3 migrations est `DELETE FROM "supply_node_pressure"` à **`0181:28`**. Une valeur tirée d'un commentaire est
  un défaut même quand elle est vraie — citer `:28`.
- **m-5** — trois ancres courtes d'une ligne : `Ecarts` est `:681-**688**` (design `:681-687`) ; le contrôle
  positif de G-C3 est `:703-**704**` (design « patron `:703` », qui est l'amputation, pas l'assertion) ;
  « ne distingue pas l'absent du faux » s'étend sur `Dtos.cs:**93**-94` (design `:94`).
- **m-6** — la plage **1184-1189** n'a **aucune ligne** dans la table d'attribution de
  `docs_int/tech_debt_inventory.md` (§1, qui enregistre 830-839 … 1130-1139, 1230-1239). V10 : une plage est
  l'**index d'attribution**, pas seulement un anti-collision. Les ids sont libres (`grep -nE "^\| *TD-118[4-9]"`
  = 0 hit au cumul, max inscrit par ailleurs : 1190/1195/1230) — il manque la ligne de registre.
- **m-7** — `:111` prescrit d'écrire les dettes dans `docs_int/tech_debt_inventory.md` **sans nommer le
  dépôt** : ce chemin relatif **n'existe pas** dans le worktree client où vit le design
  (`ls: cannot access 'docs_int/tech_debt_inventory.md'`) ; le fichier est celui de `~/project/mafia-clean-city`.
- **m-8** — **TD-1185** est définie en §7 et **jamais citée** depuis le corps (`:93` ne renvoie qu'à TD-1106).
- **m-9** — §0.4 emploie « **7** » deux fois avec deux sens dans le même paragraphe : 7 **lignes de tableau**
  (pour 5 mutateurs) et 7 **écrivains** (5 mutateurs + 2 DELETE). Les deux comptes sont justes, l'homonymie
  invite à la confusion (§4.8, « somme = total » suppose qu'on sache de quoi).

---

## 5. Ce qui TIENT, et que l'auteur n'a pas à re-défendre

- §0.1 forme G : `SupplyChainNodeDto` `:70-77`, **4** champs, la 5ᵉ clé jetée en silence ✓.
- §0.2 : `grep -rniE "cause|bouche|bouchon|at_source|sans flèche"` sur `ChaineDAppro/` + les 2 suites =
  **1 hit**, `…ScreenController.cs:617` (« cause 3 », rapport de juge) ✓ exact. La règle réfutée n'a jamais
  été codée.
- §0.3 instrument : par **occurrence** 172, par **ligne** 170, lâche **177**, 5 `cadre-b` (l. 4686-4694),
  `grep -c bouche` = **0**, motif du dépôt `poser-chaine-routes.py:63-69` ✓. Cadre 154 **byte-identique**
  (`sha256[:16]=30ce84572ff1e47a`, `len=4052`) aux 4 révisions, pendant que le compte fait 170→171→172→172 :
  l'avertissement de péremption de l'en-tête est **dû et juste**.
- §1 REUSE : les 2 lignes i18n sont bien **POSÉES** au cumul (EN `:3132`, FR `:6199`, commentaire `:6198`),
  et **absentes** de `main` ; la sœur a bien bougé (FR `:3846` ici, `:3809` dans la spec back `:156`) — le
  design le signale lui-même. `LireGraphe` `:173-185` non touché, et l'argument « les trois mondes rendent
  aucune ligne » tient (`CleBooleenneAuPremierNiveau` `:147` existe *parce que* absent ≠ faux s'y dessinent
  différemment — ici non).
- §3 : `ParValeur` exclu à raison (`:94`, `:96` ⇒ `appro.etiquette.true` sur un booléen) ; `De` et `Gabarit`
  rendent la **même** clé (slug rejoué sur les deux apostrophes) ; replis comptés à l'identique.
- §4 bas de page, §6, TD-1184/1185/1187 : **trou documenté, jamais masqué**, chacun avec son détecteur — y
  compris la prémisse datée non re-mesurable, nommée comme telle. **À saluer, pas à faire disparaître.**
- §5 V17 : paraphrase + **reprise** de l'énoncé daté-vrai, portée écrite, motifs par index, comptes
  avant/après, contrôle au même commit — conforme (sous réserve de I-3 sur la casse).
- §7 statiques : les 3 fichiers touchés se répartissent sur **2** assemblées (`Operational`,
  `CityMap.PlayMode.Tests`, les 2 `.asmdef` lus), **0 fichier neuf**, l'ordre `--frais` et le « lire le compte
  de sources imprimé » sont les bonnes gardes contre un vert qui ne prouve rien (V7). **Aucun E2E** (V14).

---

## 6. Verdict

**APPROVED.** 0 BLOCKING : aucune chaîne morte, aucune prémisse fausse portant le lot, aucune garde
incapable de rougir, rien d'impossible à écrire tel quel. Les 8 findings de la r2 sont fermés **dans le
code**, et le plus lourd (B1) est fermé par une mesure que j'ai refaite de bout en bout sans m'appuyer sur le
document. Les **4 IMPORTANT** et **9 MINOR** sont des notes : ils partent en dette, à traiter en fin de
tranche (ruling 07/10) ; aucun n'appelle de tour supplémentaire. Design ⇒ **code**.

— relecteur ⊥ n°3, 2026-11-12.
