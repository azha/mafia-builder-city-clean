# TD-955 — `shell.entree` sur les SURIMPRESSIONS (client Unity)

Arbre : `~/project/mafia-unity-design-surimpression`, branche `design/td-955-surimpression-entree`,
base `gate/cumul-client-2026-09-22 @c70d6040`. Dette : `Tools/juge-donnees/dettes-client2.md:45`.
Origine : `Tools/anim-l1/design-l1.md` §1 · catalogue `Tools/conformite-anim-2026-10-07/catalogue-mouvements.md:439`.
**Aucun code écrit, aucun test joué** : tout ci-dessous est lu dans le corps, commande + sortie dans le rapport de session.

---

## 1. Le problème, mesuré

`AnimerEntreeDeLOnglet` (`Assets/Scripts/Shell/AppShell.cs:1497-1504`) attache `CatalogueHud.ShellEntree`
à **`ContentSlot`** (`:1503`). Elle n'est appelée que par les trois chemins qui démontent d'abord
(`MountTenant<T>` `:1588`, `EnterDistrict` `:413`, `MonterMenuPlus` `:1484`).
`MonterLocataireEnSurimpression<T>` (`:1612-1623`) appelle `ConstruireLocataire<T>(out _)` (`:1622`) et **rien
d'autre** : un fondu de `ContentSlot` ferait repartir de 0 l'écran visible dessous, qui n'est pas détruit.

**La racine n'a pas à être créée : c'est l'hôte.** `ConstruireLocataire` (`:1153-1200`) crée
`new GameObject($"Tenant_{typeof(T).Name}")` (`:1169`), le parente sous `ContentSlot` (`:1177`), puis appelle
`tenant.SetMountParent(ContentSlot)` (`:1187`). Les 30 locataires se répartissent en **trois familles**
(balayage des 30 `class … IShellTenant` de `Assets/Scripts`, corps de chaque `SetMountParent` ouvert) :

| famille | n | ce qu'elle fait de `mountParent` | sa UI vit |
|---|---:|---|---|
| **F1** « gabarit session F » (2026-09-03, `Tools/nouvel-ecran.py:393-405`) | **9** | `Transform root = mountParent != null ? transform : canvas.transform` ; ajoute un `RectTransform` à l'hôte, l'étire, `SetAsLastSibling` | **sous l'hôte** |
| **F2** | **11** | `Transform root = mountParent != null ? mountParent : canvas.transform` | sous `ContentSlot`, **frère** de l'hôte |
| **F3** | **10** | stocké, jamais utilisé comme racine : l'écran dessine **sur l'hôte** | **sur l'hôte** |

⇒ **F1 et F3 (19/30) ont déjà la racine propre que TD-955 réclame : l'hôte.** Il manque à l'hôte un
`RectTransform` posé au point de passage, et à F2 de bâtir dedans. Ce n'est pas un schéma neuf :
c'est le correctif que la session F a payé sur sept locataires, généralisé au seul site qui peut le porter.

## 2. Le changement — 5 fichiers de production, 9 sites de test, 2 documents

**(a) `Assets/Scripts/Shell/AppShell.cs` — 3 gestes, tous dans `ConstruireLocataire<T>` + 2 dans le monteur**
1. `:1169` l'hôte naît avec son rect : `new GameObject($"Tenant_{typeof(T).Name}", typeof(RectTransform))`.
2. après `:1177`, l'hôte est **étiré** sur `ContentSlot` (`anchorMin` 0, `anchorMax` 1, `offsetMin`/`offsetMax` 0)
   — les quatre mêmes lignes que `JournalScreenController.cs:69-74`, recopiées de là, pas réinventées.
3. `:1187` `tenant.SetMountParent(ContentSlot)` → `tenant.SetMountParent(hostRect)`.
4. `MonterLocataireEnSurimpression` `:1622` : garder le `host`, puis `AnimerEntreeDeLaSurimpression((RectTransform)host.transform)`.
5. une sœur d'`AnimerEntreeDeLOnglet`, **sans handle mémorisé** (§4 Q-b) :
   `if (!premiereSurimpressionFaite) { premiereSurimpressionFaite = true; return; } if (racine == null) return;`
   `RegieMouvement.Attacher(CatalogueHud.ShellEntree, racine, Reglage.Defaut);`
   — nouveau champ `premiereSurimpressionFaite`, remis à `false` **à la même ligne** que `premierMontageFait`
   (`:1693`, « la relance après fermeture est un cold-open (F4) »).

**(b) 3 sites d'auto-parentage** — mesurés exhaustifs (`rg '^\s+transform\.SetParent\(' Assets/Scripts` = **3**) :
`DailyReviewScreenController.cs:141` et `:1025`, `DecisionDetailScreenController.cs:194`. Ils reparentent
l'**hôte** sur `mountParent` ; `mountParent` devient l'hôte ⇒ auto-parentage. Garde locale aux 3 sites :
ne reparenter que si `parent != transform`. ⚠️ le comportement d'Unity sur `SetParent(self)` est **NON MESURÉ**
(aucun run autorisé) : la garde rend la question sans objet, elle ne la tranche pas.

**(c) 9 sites de test à requalifier** — `ContentSlot.Find(nom)` n'est **pas** récursif. Balayage :
13 appels, dont **4 survivent** (objets posés par le shell : `CoffreFerme` `AppShell.cs:1654` ×2,
`MenuPlus` `:1394`, `AccueilExceptionQueue` `:1909`) et **9 rougissent** (UI de locataire F2, descendue d'un cran) :
`CityMapRoot` (`CityMapController.cs:440`) — `AppShellPlayModeTests.cs:219`, `:241`,
`VuePrincipaleCapturePlayModeTests.cs:317`, `ParcoursJoueurNeufCapturePlayModeTests.cs:176` ;
`DetailPanel` (`CityMapController.cs:1005`) — `AppShellPlayModeTests.cs:388`, `NavigationPlayModeTests.cs:119`,
`CharpenteMontageLocatairesPlayModeTests.cs:213` ; `LieutenantBackdrop` (`LieutenantScreenController.cs:1299`) —
`AppShellPlayModeTests.cs:236` ; `DistrictInteriorRoot` (`DistrictInteriorScreenController.cs:1824`) —
`DistrictInteriorDioramaPlayModeTests.cs:137`.
⇒ **Amendement ADDITIF, jamais un affaiblissement** : `ContentSlot.Find("Tenant_<T>")?.Find("<nom>")` — la
profondeur exacte est assertée, pas relâchée en « quelque part sous ». Un `GetComponentInChildren` à la place
rendrait la garde muette sur la structure qu'elle protège.
Les 108 `ContentSlot.GetComponent(s)InChildren` et les `IsChildOf` (`CharpenteMontageLocatairesPlayModeTests.cs:424`)
sont **récursifs** : inchangés.

**(d) 2 documents** : `catalogue-mouvements.md:439` et `design-l1.md` §1 (« tout montage d'onglet » →
« tout montage d'onglet **et toute surimpression hors cold-open** ; cible = la racine du locataire »),
plus la chaîne `Source` de l'entrée, `CatalogueHud.cs:192` (aucune garde ne la lit : balayage des tests = 0).

**Fichiers chauds, pour le fusionneur (point h)** : `AppShell.cs` — lignes **1169, 1177, 1187, 1612-1623,
1497-1504 (ajout d'une méthode sœur juste après), 1693** ; `CatalogueHud.cs` — **ligne 192 seule** (la chaîne
`Source`), aucune entrée ajoutée ni retirée, `Entrees` `:243-245` intouchée.

**Options écartées, par la mesure :**
- *Attacher à l'hôte sans toucher `SetMountParent`* : n'anime que F1+F3. Sur les **13 types** montés en
  surimpression, **6** fonderaient, **7** ne feraient rien en silence (`DashboardController`,
  `CityMapController`, `ExceptionQueueController`, `AutonomyInboxController`, `BuildingCardController`,
  `ExceptionDetailController`, `LieutenantScreenController`). Une règle appliquée à la moitié de son objet.
- *Racine pour les surimpressions seulement* (`ConstruireLocataire<T>(bool)`) : coûte 1 site de test au lieu de 9,
  mais donne **deux structures au même écran selon le chemin** — `ExceptionQueueController` et
  `LieutenantScreenController` sont montés par les deux. On fermerait l'instance, pas la classe.

## 3. Ce que la racine change pour les lectures existantes — énuméré, pas déduit

**Fermetures** (point 1 du brief). La racine **est** l'hôte : aucun chemin de destruction n'est à créer.
`UnmountCurrentTenant` (`:2035-2050`) détruit `MountedTenantGameObject` **et** tous les enfants de `ContentSlot`
(`:2047-2049`) — l'hôte en fait partie depuis `:1177`. Ses 6 appelants : `:244`, `:275`, `:368` (`EnterDistrict`),
`:1387` (`MonterMenuPlus`), `:1584` (`MountTenant`), `:1648` (coffre fermé). Les chemins qui y mènent :
`Depiler()` `:586-600` (une surimpression ⇒ `remonterLaRacine()` `:594`, sinon `ExitToCityMap()` = `ActivateTab(Tab.Empire)` `:468`) ·
`Update()` touche Escape/retour système `:620` · `RelireLAccueilApresUneDecisionCo` `:579` ·
`LieutenantScreenController.cs:1760` (`RetourDuShellLocator…Depiler()`) · reconstruction des slots `:2191`.
**Aucun locataire ne détruit son propre hôte** (0 site). ⇒ pas de `RectTransform` orphelin, pas de `CanvasGroup`
qui survit à son écran : le `CanvasGroup` est posé par la régie **sur la cible** (`RegieInterne.cs:119-120`) et
meurt avec l'hôte. Piste orpheline : la régie la libère elle-même — `Tick` geste (1) « cible nulle ⇒ libérée »
(`Regie.cs:234`). Ni `Detacher` ni `DetacherSous` (`Regie.cs:206`, `:210`) n'ont d'appelant à écrire ici.

**Ordre de fratrie** (point f). `JournalScreenController.cs:213` (`if (mountParent != null) transform.SetAsLastSibling()`)
et les 9 `SetAsLastSibling` de F1 portent sur l'**hôte**, frère des autres locataires sous `ContentSlot` : inchangés.
Les `SetAsLastSibling` internes d'un écran F2 deviennent des no-ops dans leur propre racine — ils n'ordonnaient
rien d'autre que leurs propres frères. **Renforcement mesuré** : `AppShell.cs:961-972` documente que
`DashboardBackdrop`, créé au `Start()` du Dashboard, recouvrait les 4 panneaux de ④ et qu'une frame de marge
l'évite. Avec la racine, le voile naît **sous l'hôte**, dont l'index de fratrie est figé au montage (`:1177`),
donc **avant** les panneaux posés par `NouveauPanneauAccueil` (`:1923`) : l'invariant cesse de dépendre du timing.
La marge d'une frame reste en place (conservateur), elle n'est simplement plus porteuse.

**Harnais de capture** `CaptureSousShell.cs`. Il travaille **par différence** sur les enfants directs
(`:243`, `:609-614`) et garde `{ ecran.transform, racine }` (`:477`) — `ecran.transform` **est** l'hôte. Après le
changement, un écran = **un** enfant direct : l'extinction des voisins (`:487-492`) devient exacte au lieu
d'être nominale. Le témoin `AccueilHlCard` (`:441-443`) est posé par le shell : intouché. La branche qui cherche
`<Feuille>Backdrop` parmi les enfants directs (`:480-484`) devient morte pour F2 ⇒ **TD-1170**.

**Insets et géométrie** (point 2 du brief). `PublierInsetsDuChrome()` (`:1183`) est appelée **avant**
`AddComponent<T>` et publie dans `ShellChrome` (statique) : elle ne dépend d'aucun parent, **rien à déplacer**.
La racine est étirée plein `ContentSlot` ⇒ `rect` identique ⇒ tout F2 qui lit `mountParent.rect` lit la même
valeur. Elle ne porte **pas** les insets : `ContentSlot` couvre tout le canvas par conception
(`AppShell.cs:1940-1957`), un fond plein écran doit pouvoir s'y étirer sous les barres ; porter les insets sur la
racine rognerait tous les fonds. `CanvasRacine.Resoudre(transform, mountParent)` (`ShellContracts/CanvasRacine.cs:24-26`)
remonte depuis la racine, elle-même sous `ContentSlot` : même `Canvas`. Safe area : lue par le chrome, pas ici.

## 4. Les cinq questions, tranchées

**(Q-a) cible.** Un `RectTransform` suffit : la régie pose le `CanvasGroup` (`RegieInterne.cs:119-120`) et le
remet à 1 au `Detacher` (`:343-348`, `cgPose ? 1f : baseF`). Vérifié dans le corps. Les gardes qui testent un
`CanvasGroup` comparent explicitement à `null` (précédent `EntreesL1CapturePlayModeTests.cs:104`, « `is`
contournerait le « null » d'Unity ») — à recopier tel quel.

**(Q-b) quota.** `PistesMax = 48`, `CanauxParPisteMax = 6` (`MouvementTunables.cs:13`, `:32`) ; refus ⇒
`Handle.Nul`, compté dans `Regie.Refus`. `ShellEntree` porte `pistes: 1` et `Iteration.Fois(1)` sur **160 ms**
(`CatalogueHud.cs:184`, `:191-204`) : la piste meurt d'elle-même. **Aucun handle n'est mémorisé** — une pile de
handles n'aurait rien à faire que la régie ne fasse déjà (fin d'itération, ou cible nulle). `HorsChampLibereS = 30 s`
(`:42`) ne mord jamais sur une piste de 160 ms.

**(Q-c) une 2ᵉ surimpression pendant le fondu de la 1ʳᵉ.** Elle a sa **propre** racine, donc sa propre piste et
son propre `CanvasGroup` : les deux fondus coexistent sans se disputer de couple (une piste = une cible,
`Regie.cs:150-165`). C'est précisément ce que la cible unique `ContentSlot` interdisait, et pourquoi
`AnimerEntreeDeLOnglet` doit, elle, `Detacher` la précédente (`:1499`). Rien à détacher ici.

**(Q-d) entrée sœur `shell.entree.surimpression` ? NON — REUSE de `shell.entree`.** `Gardes.G4`
(`Gardes.cs:95-116`) plafonne un écran résolu à `PistesParEcranMax = 16` (`MouvementTunables.cs:28`) et une entrée `"*"` compte sur **chaque**
écran ; `PassagesL1PlayModeTests.cs:401-407` (`P3f`) asserte que ① est **au plafond, marge 0**. Une entrée sœur
sur `TousLesEcrans` ferait rougir G4 et P3f. Le mouvement est d'ailleurs le même (Alpha 0→1, 160 ms, ease-out) :
c'est la **cible** qui change, et la cible n'est pas une propriété de l'entrée. ⇒ on amende le texte du
catalogue (point d du complément CLIENT-2, précédent `8429eb08`), pas le jeu d'entrées.

**(Q-e) cold-open / F4.** `premierMontageFait` **ne suffit pas** : le lancement fait `ActivateTab(Tab.Empire)`
puis `MonterLAccueil()` dans cet ordre (`AppShell.cs:944-945` et `:1078-1079`), donc le drapeau est **déjà
consommé** par Empire quand l'Accueil monte en surimpression. D'où le drapeau sœur `premiereSurimpressionFaite`,
remis à `false` au même endroit (`:1693`) ⇒ couvre le lancement **et** la relance « Rouvrir le coffre ».

**(Q-f) interactions / TD-956.** **Laissé OUVERT, délibérément.** Pendant 160 ms la racine est à α 0 et
reste cliquable : aucun canal n'écrit `blocksRaycasts` ni `interactable` (`Modele.cs:12`, G8). Trois issues possibles — laisser,
`blocksRaycasts=false` (le geste tombe sur l'écran du dessous, visible : double déclenchement du geste qui vient
d'ouvrir), `interactable=false` (l'écran avale le geste, inerte 160 ms). La 3ᵉ est la bonne, mais elle exige un
chemin de restitution qui doit aussi tenir quand la piste est **refusée** (handle nul) — un dispositif
conditionnel de plus dans le lot qui ouvre la racine. TD-956 reste consignée telle quelle et **devient
réalisable en une ligne sur la racine** une fois ce lot vert : c'est le gain à noter, pas à dépenser ici.
Surimpression par-dessus surimpression : chacune fond chez elle, celle du dessous reste à son α (elle n'est pas
détruite) — c'est exactement ce que la falsifiable F2 ci-dessous mesure.

**Aucun mot joueur** n'est introduit : table FR/EN sans objet.

## 5. Falsifiables et gardes PlayMode

Fichier : `Assets/Tests/PlayMode/PassagesL1PlayModeTests.cs`, classe existante, catégorie `PassagesL1`.

| # | la garde | l'événement qui la fait rougir | son contrôle positif (faute injectée qui DOIT rougir) |
|---|---|---|---|
| **F1** | `S1_UneSurimpression_FondSaRacine_160ms` : monter ⑤ en surimpression sur Empire ; `A(r, t0)` ⇒ α de **la racine** = 0 ; `t0+0,08` ⇒ ]0,1 ; 0,99[ ; `t0+0,17` ⇒ 1 et piste libérée | tout retour à « pas d'entrée » sur le chemin surimpression | retirer l'appel à `AnimerEntreeDeLaSurimpression` ⇒ α constant à 1 à t0 |
| **F2** | `S2_LEcranDuDessous_NeRepartPasDeZero` : α de `ContentSlot` **et** α de la racine du locataire **déjà monté** restent à 1 à `t0` (la propriété que l'ancien `P3a` protégeait) | quiconque rebranche le fondu sur `ContentSlot` au montage d'une surimpression | viser `ContentSlot` au lieu de la racine ⇒ l'assertion sur l'écran du dessous rougit |
| **F3** | `S3_ColdOpen_EtRelanceDuCoffre_NeS_AnimentPas` : après acquisition, `RegieMouvement.ValeurEcrite(racineAccueil, Alpha, out _)` = faux ; après `RouvrirLeCoffre()` + acquisition, idem | F4 violée (canon relayé par `catalogue-mouvements.md:80`) | remplacer `premiereSurimpressionFaite` par `premierMontageFait` ⇒ l'Accueil du lancement fond |
| **F4** | `S4_Structurelle_UnEcranEstUnSeulEnfantDirect` : après montage d'un F2 (`CityMapController`) **et** d'un F1 (`FiliereScreenController`), `ContentSlot.Find("Tenant_CityMapController").Find("CityMapRoot") != null` et le compte d'enfants directs de `ContentSlot` **n'augmente que de 1 par locataire** | un locataire qui recommence à bâtir hors de sa racine (la classe que la session F a payée le 2026-09-03) | rendre `SetMountParent(ContentSlot)` sur un seul locataire ⇒ 2 enfants directs pour un écran |
| **F5** | `S5_RefusDeQuota_LaSurimpressionParaitDUnCoup` : saturer jusqu'au refus (patron `P3e` `:372-398`, le quota est **relu**, jamais recopié), monter une surimpression ⇒ `Regie.Refus` croît et α racine = 1 | un écran bloqué à α 0 quand la régie refuse | ne pas tester le handle nul ⇒ α resterait à 0 |
| **F6** | `S6_FermeePendantLeFondu_AucunePisteNeSurvit` : monter, ticker à mi-course, `Depiler()`, ticker ⇒ `PistesVivantes` revenu au niveau d'avant, aucune exception | une fuite de piste sur cible détruite | retirer la frame de `Tick` après `Depiler` ⇒ le compte ne redescend pas (contrôle de l'instrument) |

**Les huit questions du §5 du socle, une ligne chacune.**
(1) **Événement** : un montage en surimpression ; la classe assertée est l'**alpha rendu** d'un `CanvasGroup`
(`float`), pas le fait qu'une piste existe — F1 lit la valeur écrite, pas le handle.
(2) **Monde dégénéré** : « la racine n'a aucune encre » rendrait F1 vraie sans rien montrer ⇒ F1 porte
`Assert.Greater(racine.GetComponentsInChildren<Graphic>(true).Length, 0)`, recopié de `P3b` `:321`.
(3) **Effet, pas paramètres** : α **lu sur le `CanvasGroup` réel** de la racine après `Tick`, jamais la durée
ni les images clés de l'entrée.
(4) **Contrôle positif** : colonne 4 ci-dessus, un par garde ; **anti-vacuité** en amont du filtre : F4 asserte
d'abord qu'un locataire a bien été monté ; **cible inerte** : F2 lit l'écran du dessous, que rien ne doit toucher.
(5) **Valeur d'une clé présente** : α = 0 puis 1, jamais « pas de `CanvasGroup` » ; le `CanvasGroup` est comparé
explicitement à `null` (`EntreesL1CapturePlayModeTests.cs:104`).
(6) **Dimensionné** : horloge figée (`HorlogeFigee`, patron `P3b` `:311-330`), 3 instants nommés (0 / 80 / 160 ms),
jamais `Time.deltaTime` réel.
(7) **Lignes actives** : F4 ne mord que sur les locataires **réellement montés** par le scénario, jamais sur un
inventaire de `ContentSlot` hérité du cold-open.
(8) **Même clé** : les deux comptes de F4 (avant / après) portent sur `ContentSlot.childCount`, même objet,
même frame après `Canvas.ForceUpdateCanvases()`.

**Gardes existantes à amender — 2, et aucune ne perd ce qu'elle protège.**
- `PassagesL1PlayModeTests.P3a_ColdOpen_EtSurimpression_NeS_Animent_Pas` (`:292-307`) : son assertion
  « une surimpression ne pose pas `shell.entree` » est **ce que TD-955 renverse** ⇒ §5 du socle, elle est
  **remplacée** par la propriété du nouveau dispositif : F3 (cold-open) + F2 (l'écran du dessous reste à 1).
  Ses deux autres assertions (`EntreeOngletPourTest.EstNul` au cold-open, α `ContentSlot` = 1) **passent telles
  quelles** dans F3 et F2. Rien n'est perdu.
- `CharpenteMontageLocatairesPlayModeTests.F0_4c` (`:545-567`) compte **littéralement**
  `MotifCorpsDeMontage = "tenant.SetMountParent(ContentSlot)"` (`:511`) et exige exactement 1 ; l'argument
  change ⇒ compte 0, et le test dit lui-même qu'un 0 signale « le motif est devenu FAUX ». La propriété
  protégée est **« un seul corps de montage »**, pas l'argument ⇒ motif amendé en
  `"tenant.SetMountParent("`, toujours qualifié par son receveur, et ses **quatre** `[TestCase]` de contrôle
  (`:532-538`) recopiés sur le nouveau motif, positifs **et** négatifs.
- `F0_4a` (`:309-428`) utilise `IsChildOf`, récursif : **inchangée**. `CoffrePlayModeTests.cs:66`
  (`childCount == 1`) porte sur un panneau du shell : **inchangée**. `ShellSurimpressionAcquisitionPlayModeTests`
  n'asserte que la non-nullité de `ContentSlot` : **inchangée**. `MouvementsGardes*` ne lisent ni la cible ni la
  chaîne `Source` (balayage = 0 hit) : **inchangées**. `PhotoSansEntreeAttribute` pose `Reduit` avant le shell :
  elle couvre désormais aussi l'entrée des surimpressions, **sans modification** (durée 0 ⇒ α jamais < 1).

## 6. Statiques à cocher avant APPROVED de lot (V14 — aucun E2E, aucun PlayMode par lot)

- `python3 Tools/typecheck-hors-porte.py --tout` (17 assemblies) **puis** `--frais` sur chaque assembly
  modifiée, dans l'ordre : `Shell`, `ShellContracts`, `CityMap`, `Operational`, `Tests.PlayMode`.
- `--controle <fichier>` sur **`AppShell.cs`** et sur **`PassagesL1PlayModeTests.cs`** : une faute injectée
  qui DOIT rougir. Non optionnel — un compilateur qui n'a rien vu rend `EXIT=0` comme un compilateur satisfait,
  et les `.csproj`/DLL sœurs sont datés.
- Recomptes, collés : `rg -c '^\s+transform\.SetParent\(' Assets/Scripts` = **3** avant, **3** après (gardés) ·
  `rg -o 'ContentSlot\??\.Find\(' Assets/ | wc -l` = **13** avant, **4** après + **9** requalifiés en deux crans ·
  `rg -o 'tenant\.SetMountParent\(' Assets/Scripts/Shell/AppShell.cs | wc -l` = **1** · `CatalogueHud.Entrees` = **15**
  entrées avant et après.
- Aucune valeur n'est semée ni comparée contre un `CHECK` ou un enum de migration : **ce lot est client pur**,
  la case statique de V14 se réduit au typecheck + les recomptes ci-dessus.

## 7. Deviations, dette, NON MESURÉ

**Deviations** (option conservatrice prise, consignée) : la frame de marge de `AcquireSessionThenActivateHome`
(`AppShell.cs:973`) n'est **pas** retirée bien que la racine la rende non porteuse — on ne retire pas un
dispositif dans le lot qui le rend inutile. · Les 4 panneaux de ④ (`NouveauPanneauAccueil` `:1920-1930`) restent
enfants directs de `ContentSlot` : les reparenter sous la racine du Dashboard serait neutre en géométrie
(racine étirée = `ContentSlot`) mais ferait bouger `AccueilCanonPlayModeTests` et le témoin de
`CaptureSousShell.cs:441-443` pour **zéro gain visible** — à l'Accueil rouvert, les panneaux arrivent après un
aller-retour `session/open` (`PanneauxDeLAccueilRouvert` `:546-560`), donc **après** les 160 ms : le fondu
n'animerait rien d'eux. ⇒ à `RouvrirLAccueil`, le fond du Dashboard fond, les panneaux paraissent ensuite,
comme aujourd'hui.

**Dette ouverte par ce lot** (plage attribuée : TD-1170..1179) :
- **TD-1170** — `CaptureSousShell.cs:480-484` : la recherche de `<Feuille>Backdrop` parmi les enfants **directs**
  de `ContentSlot` devient morte pour les 11 locataires F2 (le voile vit sous la racine, déjà gardé par elle).
  Se ferme en retirant la branche, ou en la remontant d'un cran. Détail, fin de tranche.
- **TD-1171** — l'hôte reste nommé `Tenant_<T>` : les 9 sites requalifiés du §2(c) **recopient ce nom** dans
  leur chemin. Un renommage de l'hôte les casserait en silence ⇒ soit une constante publique
  `AppShell.PrefixeHoteLocataire`, soit une garde qui asserte le nom. Se ferme avec l'une des deux.
- **TD-1172** — la limite nommée à `AppShell.cs:480-483` (« les surimpressions imbriquées se dépilent ENSEMBLE
  vers la racine — un dépilage fin exigerait que chaque locataire range son contenu sous son hôte ») voit sa
  **précondition remplie** par ce lot. Le dépilage fin lui-même reste hors périmètre : il touche `Depiler`,
  `remonterLaRacine` et `surimpressionsALaRacine`, soit un autre lot.

**NON MESURÉ — ce que je n'ai pas pu trancher en lecture seule, et qui doit l'être avant le code :**
1. Le comportement d'Unity sur `Transform.SetParent(self)` (la garde du §2(b) rend la question sans objet, elle
   ne l'a pas mesurée).
2. La récursivité de `Transform.IsChildOf` est une sémantique Unity **lue dans la doc, pas exercée ici** : F4
   asserte la profondeur explicitement plutôt que de s'y fier.
3. Les 10 locataires **F3** dessinent sur l'hôte en comptant sur une conversion implicite du `Transform` par le
   premier composant UI ajouté ; donner le `RectTransform` au point de passage **devrait** les rendre plus sûrs
   (plus de cast dur `(RectTransform)transform` sur un objet nu), mais aucun run ne l'a montré.
4. Je n'ai **pas** balayé les tests EditMode ni `Assets/Tests` hors PlayMode pour des lectures d'enfants directs
   de `ContentSlot` : le balayage du §2(c) porte sur `Assets/` entier pour `ContentSlot.Find` et
   `ContentSlot.childCount|GetChild`, mais un test qui obtiendrait le slot par un autre chemin (variable locale,
   `GetChild(0)` sur une variable) **n'est pas couvert** — à refaire depuis l'écrivain avant le commit du code.
5. Le lot `lot/client1-couts-30-v15-2026-11-11` ajoute des sites de `MonterLocataireEnSurimpression` : ils
   héritent du changement **sans modification** (le geste vit au point de passage), mais leurs éventuelles
   lectures d'enfants directs de `ContentSlot` n'ont pas été balayées — cet arbre n'est pas le mien.

**Conflit avec le canon** : aucun. F4 (pas d'animation au cold-open ; `global_conventions_core.md:126`, **relayé** par `catalogue-mouvements.md:80` — le canon n'est pas dans cet arbre, non relu ici) est
honorée par `premiereSurimpressionFaite` ; R2.3 (pas de tunable inline) l'est par le REUSE de
`ShellEntreeDureeS` (`CatalogueHud.cs:184`) ; §5 du socle (une garde qu'on ne satisfait qu'en cassant ce qu'elle
protège se **remplace**) est appliquée nommément à `P3a`.
