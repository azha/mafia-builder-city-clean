# ㊱ Horizon, volet client : compteurs, prises, état vide (TD-1478, TD-1461)

Base client `a8a3e2d2` ; back `main` `c3c76eae`. `HSC` = `Assets/Scripts/Operational/Horizon/HorizonScreenController.cs`,
`DTO` = `HorizonDtos.cs` (même dossier), `feed.ts` = back `services/game-back/src/meta_progression/horizon-feed.service.ts`,
maquette = `atelier3d-mafia/ecrans-brennar-6.html` (cadres 113-118, index à partir de 0, l.5855-5870).

**Pourquoi.** Le back sert `feed_slots` et les cartes `adopted` depuis le 22/12 (`feed.ts:183`, `:151-153`). Le client jette
le premier (`DTO:14-17`), affiche `cartes.Length` à sa place (`HSC:156`) et « — » pour les prises (`HSC:158`).

## 1. Décisions
**D1. DTO (NEW).** `public int feed_slots;` sur `GetMetaHorizonFeedResponseDto`. Nom exact de la clé (`feed.ts:94`).

**D2. Dénominateur de « À PORTÉE »**, premier cas qui s'applique :

| cas | total passé à `MajCompteur` | rendu |
|---|---|---|
| `feed_slots <= 0` (clé absente, `JsonUtility` rend 0) | `-1` | `00`, `02`, sans barre |
| `cartes.Length == 0` | `0` | `00/0` (cadre 117, vérifié) |
| sinon, **y compris « que des prises »** | `feed_slots` | `02/5`, `00/5` |

- `<= 0` ne masque aucune valeur servie : la plage est 3..10, bornée (`meta-progression-tunables.ts:107`, `:346-349`). Ni 5 en dur, ni repli sur `cartes.Length`.
- « Que des prises » : **la maquette n'a aucun cadre pour cet état**. HYPOTHÈSE : `/N`, car le `/0` du 117 accompagne une
  liste sans aucune carte et `00 DÉJÀ PRISES`, et les cinq autres cadres portent `/5`.
- `00/0` à liste vide : TD-1478 réserve ce choix à l'user (garder `/0` ou servir le nombre d'emplacements partout). Question
  posée, réponse non reçue : le `/0` codé est une HYPOTHÈSE, un littéral à changer.
- `feed_slots` ne sert QU'À ce texte : jamais borne de boucle, de troncature ou de `Mathf.Min` (TD-1479). 3 prises et
  3 cartes à prendre font 6 cartes pour 3 emplacements, et c'est normal. Le numérateur (`HSC:132-139`) ne change pas.

**D3. « DÉJÀ PRISES »** : compter les `view_status == "adopted"` dans la boucle existante, avant son `continue` (`HSC:136`).
- Exception : zéro prise **et** `feed_slots <= 0` ⇒ « — ». Un back sans `feed_slots` peut ne pas servir les prises
  (`dc273678` les a servies le 22/12 à 06:05, `05983e30` a ajouté `feed_slots` à 10:39) : « 00 » y serait un faux.
- Le commentaire `HSC:157` est faux depuis `dc273678` : le remplacer par cette règle. Chemin d'erreur (`HSC:379-381`) inchangé.

**D4. État vide : deux questions distinctes.** HYPOTHÈSE : aucun cadre ne dessine « que des prises » ; le `/N`, le
sous-titre et le panneau de cette colonne sont des choix de ce design, pas de la maquette. *Rien à prendre* = `CarteDuPied(cartes) == null` (REUSE `HSC:410`).
*Rien à dessiner* = `cartes.Length == 0`. Les confondre effacerait les prises ou écrirait « vide » au-dessus d'elles.

| élément | aucune carte (117) | que des prises | au moins une carte à prendre |
|---|---|---|---|
| sous-titre (`HSC:155`) | « rien à l'horizon » | **« rien à l'horizon »** | inchangé |
| `MessageVide` et alignement (`HSC:238-260`) | présent, centré | **absent, pile en haut, cartes dessinées** | inchangé |
| panneau, sur-titre (`HSC:167-176`) | « pourquoi c'est vide » | **`""`, fente masquée** | inchangé |
| panneau, titre | « Les cartes viennent du monde, pas du menu » | **le même** | inchangé |
| panneau, texte | `PhraseDeLEtatVide()` | **le même ; si `miseDeCote`, la phrase « Mise de côté, elle revient demain. »** | inchangé |

- ⇒ Sous-titre et panneau passent à *rien à prendre* ; **`RendreCartes` garde `cartes.Length == 0`**.
- `miseDeCote` (`HSC:619`) : sans `MessageVide`, un joueur qui a une prise et reporte sa seule autre carte perdrait
  l'information que `Ligne2` donne aujourd'hui (`HSC:249-251`). Elle passe au panneau. Aucun mot neuf.

**D5. Carte prise et recul : aucun code.** Le drapeau peut rester vrai en base, mais le service rend `false` sur `adopted`
(`feed.ts:257-258`), depuis le commit même qui sert les prises. Une garde client serait inatteignable.
⚠️ Piège : dans la maquette, `.ct.pris` (cadres 114, 115) désigne la carte **sélectionnée**. La carte prise est
`.ct.hs`, étiquette « pris » (114, « Le prête-nom ») : ni bord rouge, ni phrase de recul, ni condition.

**D6. Éteindre la carte prise (`.ct.hs{opacity:.46}`, maquette l.5827) : DEDANS**, un joueur le perçoit.
- `CanvasGroup` sur la carte `adopted` seule, `alpha = 0.2f`, constante nommée et commentée. **Pas `0.46f`** : Unity compose en
  linéaire. Précédent mesuré : `.45` ⇒ `0.2f` (`ForensicScreenController.cs:1241-1245`).
  Calculé pour `.46`, NON rendu : crème `#eae0c8` sur `#0d0f10`, cible (115,111,101), alpha linéaire 0,20.
- Étiquette « pris » (`HSC:322`) : inchangée. Titre d'une carte `adopted` : toujours `TexteFort`, même si `affordable` est
  faux (atteignable après un rappel), sinon il est éteint deux fois et illisible.
- Prix d'une carte prise : inchangé (affiché, teinte selon `affordable`). Aucun cadre ne dessine de prix : NON tranché, à f2.

**D7. TD-1460 (`missing_predicates`) : DEHORS, reste OPEN.** La maquette dessine pourtant la condition manquante (`span.ko`,
croix `×` rouge, cadres 113 à 116, l.5841) et le back la sert (`feed.ts:86`). Ce sont les **mots** qui bloquent : les textes
servis affirment la condition tenue (back `string_table.ts:6957-6968`), et « × Vous avez traité assez d'exceptions. » dirait au
joueur le contraire de l'état. Il faut d'abord une formulation « non tenue » côté back. Pour ce lot-là : manquantes avant tenues,
comme la seule carte mixte dessinée (« La double couverture », 113 et 114), et non conditionné à `predicate_regressed`.

## 2. Tests (PlayMode, écrits, NON joués)
Écrits autorisés : `Operational/Horizon/*` et les tests Horizon existants, sans banc de capture neuf. Chiffre lu dans `Corps/Compteurs` (TMP `Nombre`), balises retirées.

| # | monde | attendu | rougit si |
|---|---|---|---|
| T1 | parse réel, `feed_slots: 7`, 2 cartes à prendre abordables | `02/7`, `00`, `00` | `cartes.Length` ou 5 en dur |
| T2 | même JSON **sans la clé** ; puis 1 à prendre + 1 `adopted`, sans la clé | `02` sans `/`, prises « — » ; puis prises `01` | `/0`, `/2`, `/5`, prises `00`, ou « — » avec une prise |
| T3 | parse réel, `cards: []`, `feed_slots: 5` | `00/0`, `00`, `00` ; `MessageVide` présent | `/5` |
| T4 | 2 `adopted`, `feed_slots: 5` | `00/5`, `02` ; 2 cartes dessinées, 0 bouton ; colonne « que des prises » de D4 entière | prises effacées, ou « pourquoi c'est vide » |
| T5 | 1 à prendre, 1 reculée, 1 `adopted` ; `feed_slots: 3` puis `10` | `01/3`, `01`, `01` puis `01/10` ; 3 cartes dans les deux cas ; pied présent ; sous-titre « ce qui s'ouvre… » | prise comptée à portée |
| T6 | 4 `adopted` + 1 à prendre, `feed_slots: 3` | 5 cartes dessinées | `feed_slots` borne la liste |
| T7 | flux 1 prise + 1 carte, « Plus tard » réussi, flux relu : 1 prise (patron `ScreenC6G10`, mais attendre `CartesDans == 1`, pas 0) | panneau « Mise de côté, elle revient demain. » | information perdue |
| T8 | 1 `adopted` + 1 `seen`, toutes deux `affordable:false` | `CanvasGroup` sur la prise seule, alpha = la constante ; titre de la prise `TexteFort`, celui de l'autre éteint | effet absent ou étendu, titre de la prise éteint |

« Parse réel » = `JsonUtility.FromJson<GetMetaHorizonFeedEnvelope>` sur l'enveloppe complète (type de `HorizonClient.cs:45`),
puis `RendrePourTest`. Un DTO construit en C# ne prouve pas que le champ est déclaré sous le bon nom.

**Assertions existantes à amender, nommément :**
- `HorizonMotsPlayModeTests` `ScreenC6M3_CartesPresentes…`, dernier bloc (`adopted` seul) : le texte n'est plus `""` ni masqué ;
  il vaut la phrase de l'état vide. L'intention tient : asserter l'absence des deux phrases de geste.
- `HorizonScreenPlayModeTests:186-188` (`ScreenC6C1`) : 1 « — » attendu devient **0**.

## 3. Hors lot, non vérifié
- D6 : T8 garde un **paramètre**, pas son **effet**. Pixels à voir par le juge visuel de clôture, sur un compte ayant une prise.
- La planche J03 (`PlanchesGestesDuJourCapturePlayModeTests.cs:378`) fabrique un flux sans `feed_slots` : elle montrera un
  chiffre sans barre et « — ». Fichier hors lot, à compléter par son propriétaire.
- Clôture : TD-1461 passe à fait une fois le code relu ; TD-1478 aussi, mais seulement après la réponse de l'user sur `/0` ;
  TD-1460 et TD-1479 (back) restent OPEN.
