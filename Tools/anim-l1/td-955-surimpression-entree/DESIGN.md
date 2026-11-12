# TD-955 — `shell.entree` sur les SURIMPRESSIONS (client Unity)

Arbre : `~/project/mafia-unity-design-surimpression`, branche `design/td-955-surimpression-entree`,
base `gate/cumul-client-2026-09-22 @c70d6040`. Dette : `Tools/juge-donnees/dettes-client2.md:45`.
Origine : `Tools/anim-l1/design-l1.md` §1 · catalogue `Tools/conformite-anim-2026-10-07/catalogue-mouvements.md:439`.
**Aucun code écrit, aucun test joué** : tout ci-dessous est lu dans le corps.
**v2** — après la revue ⊥ n°1 (`REVUE-1.md` @`d3dd58dc`, NOT_APPROVED : 1 BLOCKING, 4 MAJOR, 5 MINOR).
Les corrections sont marquées **[B1]**, **[M1]**-**[M4]**, **[m1]**-**[m5]** à l'endroit où elles mordent.

---

## 1. Le problème, mesuré

`AnimerEntreeDeLOnglet` (`Assets/Scripts/Shell/AppShell.cs:1497-1504`) attache `CatalogueHud.ShellEntree`
à **`ContentSlot`** (`:1503`). Elle n'est appelée que par les trois chemins qui démontent d'abord
(`MountTenant<T>` `:1588`, `EnterDistrict` `:413`, `MonterMenuPlus` `:1484`).
`MonterLocataireEnSurimpression<T>` (`:1612-1623`) appelle `ConstruireLocataire<T>(out _)` (`:1622`) et **rien
d'autre** : un fondu de `ContentSlot` ferait repartir de 0 l'écran visible dessous, qui n'est pas détruit.

**La racine n'a pas à être créée : c'est l'hôte.** `ConstruireLocataire` (`:1153-1200`) crée
`new GameObject($"Tenant_{typeof(T).Name}")` (**`:1168`** — **[m1]**, `:1169` est son commentaire), le parente
sous `ContentSlot` (`:1177`), puis appelle `tenant.SetMountParent(ContentSlot)` (`:1187`). Les 30 locataires
se répartissent en **trois familles** (balayage des 30 `class … IShellTenant` de `Assets/Scripts`, corps de
chaque `SetMountParent` ouvert ; recomptés par la revue ⊥ §4 : 9 / 11 / 10, exacts) :

| famille | n | ce qu'elle fait de `mountParent` | sa UI vit |
|---|---:|---|---|
| **F1** « gabarit session F » (2026-09-03, `Tools/nouvel-ecran.py:393-405`) | **9** | `Transform root = mountParent != null ? transform : canvas.transform` ; ajoute un `RectTransform` à l'hôte, l'étire, `SetAsLastSibling` | **sous l'hôte** |
| **F2** | **11** | `Transform root = mountParent != null ? mountParent : canvas.transform` | sous `ContentSlot`, **frère** de l'hôte |
| **F3** | **10** | stocké, jamais utilisé comme racine : l'écran dessine **sur l'hôte** | **sur l'hôte** |

⇒ **F1 et F3 (19/30) ont déjà la racine propre que TD-955 réclame : l'hôte.** Il manque à l'hôte un
`RectTransform` posé au point de passage, et à F2 de bâtir dedans. Ce n'est pas un schéma neuf :
c'est le correctif que la session F a payé sur sept locataires, généralisé au seul site qui peut le porter.

## 2. Le changement

### 2(a) — `Assets/Scripts/Shell/AppShell.cs`, 5 gestes

1. **`:1168`** l'hôte naît avec son rect : `new GameObject($"Tenant_{typeof(T).Name}", typeof(RectTransform))`.
2. après **`:1177`**, l'hôte est **étiré** sur `ContentSlot` (`anchorMin` 0, `anchorMax` 1, `offsetMin`/`offsetMax` 0)
   — les quatre mêmes lignes que `JournalScreenController.cs:69-74`, recopiées de là, pas réinventées.
3. **`:1187`** `tenant.SetMountParent(ContentSlot)` → `tenant.SetMountParent(hostRect)`.
4. **`:1622`** (`MonterLocataireEnSurimpression`) : garder le `host`, puis
   `AnimerEntreeDeLaSurimpression((RectTransform)host.transform)`. Le cast est **nécessaire** :
   `RegieMouvement.Attacher(Entree, RectTransform, Reglage, …)` (`RegieMouvement.cs:70`) exige un `RectTransform`.
5. après **`:1504`**, une sœur d'`AnimerEntreeDeLOnglet`, **sans handle mémorisé** (§4 Q-b) :
   `if (!premiereSurimpressionFaite) { premiereSurimpressionFaite = true; return; } if (racine == null) return;`
   `RegieMouvement.Attacher(CatalogueHud.ShellEntree, racine, Reglage.Defaut);`
   — nouveau champ `premiereSurimpressionFaite`, remis à `false` **à la même ligne** que `premierMontageFait`
   (**`:1693`**, « la relance après fermeture est un cold-open (F4) »).

### 2(b) — 3 sites d'auto-parentage

Mesurés exhaustifs (`rg '^\s+transform\.SetParent\(' Assets/Scripts` = **3**) :
`DailyReviewScreenController.cs:141` et `:1025`, `DecisionDetailScreenController.cs:194`. Ils reparentent
l'**hôte** sur `mountParent` ; `mountParent` devient l'hôte ⇒ auto-parentage. Garde locale aux 3 sites :
ne reparenter que si `parent != transform`. ⚠️ le comportement d'Unity sur `SetParent(self)` est **NON MESURÉ**
(aucun run autorisé) : la garde rend la question sans objet, elle ne la tranche pas.

### 2(c) [B1] — Inventaire des lectures d'enfants DIRECTS : la CLASSE, pas les instances

La revue ⊥ a trouvé un **quatrième chemin** que mes deux motifs (`ContentSlot.Find(`,
`ContentSlot.childCount|GetChild`) ne pouvaient pas voir : un parent obtenu **en remontant depuis un
locataire** (`ecran.transform.parent`), donc sans jamais écrire le nom `ContentSlot`.
**La classe est donc : « un remonte-au-parent suivi d'un balayage de fratrie ».** Balayage complet,
6 formulations × 4 arbres (`Assets/Scripts`, `Assets/Tests`, `Assets/Editor`, `Tools/*.py` — il n'existe
**pas** d'EditMode : `ls Assets/Tests/` ⇒ `PlayMode` seul) :

```
                         Scripts  Tests  Editor  Tools/*.py
transform\.parent            24     101      0        1
\.parent\.Find\(              0       2      0        0
GetChild\(                   54      49      0        0
childCount                   62      84      0        0
GetSiblingIndex\(             4      98      0        0
IsChildOf\(                   4      19      0        0
```

Croisés (parent **ET** fratrie dans une fenêtre de 8 lignes, commentaires exclus) :
**54 candidats**, classés un par un, corps ouvert (socle §4.5 : un hit VU n'est pas un hit CLASSÉ) :

| verdict | n | ce que c'est |
|---|---:|---|
| **SAUF** | **51** | **44** balayages **internes** à l'arbre d'un écran (rangée, comptoir, bloc, ligne, bulle, diagnostics de chaîne) + **6** dont le receveur est **l'hôte**, dont le parent reste `ContentSlot` (`LaVenteCapture:262`, `LaVitrineCapture:235`, `RevueDuJourCapture:269`, `DecisionDetailCapture:243` — tous **F3** ; `CaptureSousShell:368-390`, qui devient **plus exact**, un hôte par écran ; `RetourGpLotB:765`, récursif) + **1** qui reste vrai (`AppShellPlayModeTests:240`, « et NON la racine du Canvas » : l'hôte n'est pas le Canvas). **44 + 6 + 1 = 51** |
| **ROUGE** | **2** | `CaptureSousShell.cs:292-317` ⇒ **4 planches** · `AppShellPlayModeTests.cs:239` |
| **VERT MAIS VACUEUX** | **1** | `CarteVillePlayModeTests.cs:237-245` |

**ROUGE 1 — `CaptureSousShell.cs:292-317`.** `Transform parentHote = ecran.transform.parent;` (`:294`) puis
`for (k < parentHote.childCount)` (`:300`) : la feuille nommée est cherchée **parmi les frères de l'hôte**.
Après le lot, la feuille d'un F2 est son **enfant** ⇒ jamais trouvée ⇒ `echecs.Add` + `yield break` (`:308-314`).
**4 des 5 sites `nomFeuille` rougissent** (le 5ᵉ survit parce que sa « feuille » est posée par le shell) :

| site | feuille | écran | après le lot |
|---|---|---|---|
| `PlancheEcransCapturePlayModeTests.cs:207` · `PlancheEditeurDeReglesCapturePlayModeTests.cs:136` · `PlancheEcransManquantsCapturePlayModeTests.cs:176` | `LieutenantSheet` (`LieutenantScreenController.cs:1304`, sur `root`) | **F2** | **ROUGE** |
| `PlancheEcransManquantsCapturePlayModeTests.cs:127` | `AutonomyInboxSheet` (`AutonomyInboxController.cs:429`, sur `root`) | **F2** | **ROUGE** |
| `PlancheEcransManquantsCapturePlayModeTests.cs:121` | `AccueilHlCard` (`AppShell.cs:1872`/`:1895` → `:1923`) | panneau du **shell** | VERT |

**Le remède, et il doit garder les deux côtés.** `AccueilHlCard` prouve que la branche « frères » reste
nécessaire : c'est un objet posé par le shell en frère de l'hôte du Dashboard. ⇒ `CaptureSousShell`
cherche `nomFeuille` **d'abord parmi les enfants directs de `ecran.transform`** (la racine, désormais
porteuse), **puis** parmi ceux de `ecran.transform.parent` — ordre fixe, donc déterministe ; et le message
d'échec nomme **les deux** fratries, sinon il accuse encore l'écran. Gain collatéral mesuré par la revue ⊥ :
cela ferme l'autre moitié du défaut nommé à `PlancheEcransCapturePlayModeTests.cs:180-183`
(« `Tenant_LieutenantScreenController` n'est pas un RectTransform »), que le §2(a).1 supprime à la source.
**Les 4 sites appelants ne changent pas** : `nomFeuille` reste passé tel quel.

**ROUGE 2 — `AppShellPlayModeTests.cs:239`** : `Assert.AreEqual(shell.ContentSlot, lieutenantBackdrop.parent,
"the Org tenant's effective parent IS ContentSlot")` devient faux (le parent devient l'hôte). `:240`
(`AreNotEqual(ShellCanvas.transform, …)`) reste vrai. ⇒ `:239` asserte désormais l'hôte, et **une
assertion de plus** dit que cet hôte est enfant direct de `ContentSlot` : la propriété « confinement »
que le test protège est **conservée, à un cran de plus**, jamais relâchée.

**VACUEUX — `CarteVillePlayModeTests.cs:237-245`** : la liste blanche `CityMapRoot`/`DetailPanel` exclut
des frères qui n'existeront plus ⇒ le test reste **vert sans rien mesurer**, et son commentaire (« les
parties propres de cet écran vivent sous `ContentSlot` en frères de leur hôte nu ») devient faux.
⇒ liste blanche retirée, commentaire amendé en paraphrase : le balayage de fratrie mord alors sur de
vrais occultants. C'est un **durcissement**, pas un amendement de confort.

**Les 13 `ContentSlot.Find(` restent requalifiés comme en v1** (recomptés exacts par la revue ⊥) :
**9** rougissent — `CityMapRoot` (`CityMapController.cs:440`) : `AppShellPlayModeTests.cs:219`, `:241`,
`VuePrincipaleCapturePlayModeTests.cs:317`, `ParcoursJoueurNeufCapturePlayModeTests.cs:176` ;
`DetailPanel` (`CityMapController.cs:1005`) : `AppShellPlayModeTests.cs:388`, `NavigationPlayModeTests.cs:119`,
`CharpenteMontageLocatairesPlayModeTests.cs:213` ; `LieutenantBackdrop` (`LieutenantScreenController.cs:1299`) :
`AppShellPlayModeTests.cs:236` ; `DistrictInteriorRoot` (`DistrictInteriorScreenController.cs:1824`) :
`DistrictInteriorDioramaPlayModeTests.cs:137` — **4** survivent (`CoffreFerme` ×2, `MenuPlus`,
`AccueilExceptionQueue`, tous posés par le shell).
**Amendement ADDITIF, jamais un affaiblissement** : `ContentSlot.Find("Tenant_<T>")?.Find("<nom>")` — la
profondeur exacte est assertée, pas relâchée en « quelque part sous ». Les 108
`ContentSlot.GetComponent(s)InChildren` et les `IsChildOf` sont **récursifs** : inchangés.

**⇒ Total des sites de test à toucher : 9 (`Find`) + 2 (B1) + 1 (vacuité) = 12**, dans 10 fichiers,
plus **1 fichier de harnais** (`CaptureSousShell.cs:292-317`).

### 2(d) [M3] — Un outil dont la prémisse tombe

`Tools/lister-parties-propres-des-ecrans.py` demande, dès son titre (`:2`) : « *Quels écrans parentent leurs
PARTIES sous `mountParent` — donc en FRÈRES de leur host ?* ». Après le lot, bâtir sous `mountParent` **est**
bâtir sous l'hôte : son motif `:35` continue de trouver les mêmes 11 écrans, sous un titre devenu faux.
**Son témoin ne peut pas le voir** : `TEMOIN = ('LieutenantScreenController', 'LieutenantBackdrop')` (`:31`)
vérifie que le **motif** matche, pas que la **propriété** tient — le contrôle positif survit au changement
qu'il devrait signaler (socle §4.14 : « viser la PROPRIÉTÉ, jamais la syntaxe vue »).
⇒ Amendement : titre et `⛔⛔ POURQUOI` paraphrasés (« quels écrans bâtissent leurs parties sous
`mountParent` **plutôt que sur leur hôte** » — la distinction de rang de fratrie, elle, disparaît) ;
**témoin remplacé** par la propriété : le script asserte que `LieutenantBackdrop` est un **descendant** de
`Tenant_LieutenantScreenController` dans la source d'`AppShell` (`SetMountParent(hostRect)` présent), et
rougit si `ConstruireLocataire` repasse à `ContentSlot`. 0 appelant dans le dépôt
(`rg -n 'lister-parties-propres' .` = 0) ⇒ ce n'est pas une garde de la suite, mais un instrument qui
mentirait à la prochaine session.

### 2(e) [M2] — Les énoncés rendus FAUX, amendés en PARAPHRASE (V17)

Je ne cite jamais l'énoncé supprimé : le citer le réintroduit. **6 sites**, tous lus :

| site | ce qu'il affirme et qui tombe | amendement |
|---|---|---|
| `CatalogueHud.cs:189-190` | le `<summary>` de `ShellEntree` donne `ContentSlot` pour cible et restreint aux montages d'onglet | paraphrasé : cible = **la racine du locataire** (son hôte) ; onglets **et** surimpressions, hors les deux montages du cold-open |
| `CatalogueHud.cs:192` | la chaîne `Source` porte le même amendement daté du 11/11 | même paraphrase, datée du jour du lot |
| `AppShell.cs:481` | le contenu d'une surimpression serait mêlé à celui de la racine sous `ContentSlot` | paraphrasé : chaque locataire range son contenu sous son hôte ⇒ la **précondition** du dépilage fin est remplie (TD-1172), le dépilage lui-même reste hors lot |
| `AppShell.cs:964-966` | le voile du Dashboard serait posé en enfant direct de `ContentSlot`, « comme tout tenant hors confinement » | paraphrasé : le voile naît **sous l'hôte**, dont l'index de fratrie est figé au montage ⇒ les panneaux restent cadets **sans dépendre du timing** |
| `AppShell.cs:1091-1092` | les panneaux deviendraient les frères cadets du voile et de la feuille du Dashboard | paraphrasé : ils ne sont plus frères de ces objets du tout — ils sont cadets de **l'hôte** qui les contient |
| `catalogue-mouvements.md:80` | un seul montage (le premier) serait exclu au cold-open | paraphrasé : **deux** montages sont exclus au cold-open — le premier onglet et la première surimpression |

**[m2]** Correction de v1 : « aucune garde ne lit la chaîne `Source` » était vrai **des tests** et faux de la
production — `Gardes.cs:57` lit `e.Source` (`if (string.IsNullOrWhiteSpace(e.Source)) … "Source vide"`).
La conclusion ne bouge pas (contrôle de **non-vacuité** seulement, aucune lecture du contenu), mais l'« aucun »
portait sur une population restreinte (socle §4.1).
**[m4]** `CatalogueHud.Entrees` est déclaré `:240`, la liste court `:240-245` (v1 disait `:243-245`) ;
le compte, **15**, est juste.
*Non comptés comme faux, mais signalés* : les 9 commentaires F1 « SOUS L'HÔTE, PAS SOUS `mountParent` »
et `ReputationScreenController.cs:35` restent littéralement vrais — c'est la **distinction** qu'ils nomment
qui disparaît.

### 2(f) [m5] — Pour le fusionneur : ancrer par le TEXTE, pas par le numéro

`AppShell.cs` et `CatalogueHud.cs` sont chauds (CLIENT-1 y écrit). Mesuré :
`git diff c70d6040...lot/client1-couts-30-v15-2026-11-11 -- Assets/Scripts/Shell/AppShell.cs | grep '^@@'`
⇒ `@@ -580,6 +580,50 @@`, `@@ -1841,14 +1885,14 @@`, `@@ -1860,7 +1904,7 @@` : **+44 lignes insérées à 580**,
**aucun hunk ne chevauche mes zones**. Les numéros ci-dessous valent **sur `c70d6040`** ; après fusion de ce
lot ils glissent de **+44**. ⇒ **ancrer sur le texte**, jamais sur le chiffre :

| zone | ancre textuelle (unique) | sur `c70d6040` | après `client1-couts-30-v15` |
|---|---|---:|---:|
| création de l'hôte | `host = new GameObject($"Tenant_` | 1168 | 1212 |
| parentage de l'hôte | `host.transform.SetParent(ContentSlot, false);` | 1177 | 1221 |
| injection | `tenant.SetMountParent(ContentSlot);` | 1187 | 1231 |
| fin d'`AnimerEntreeDeLOnglet` | `entreeOnglet = RegieMouvement.Attacher(CatalogueHud.ShellEntree, ContentSlot, Reglage.Defaut);` | 1503 | 1547 |
| monteur de surimpression | `return ConstruireLocataire<T>(out _);` | 1622 | 1666 |
| reset du cold-open | `premierMontageFait = false;` | 1693 | 1737 |
| `CatalogueHud.cs` | `<summary>` de `ShellEntree` + sa chaîne `Source` | 189-192 | inchangé (fichier non touché par le lot) |

### 2(g) — Options écartées, par la mesure

- *Attacher à l'hôte sans toucher `SetMountParent`* : n'anime que F1+F3. Sur les **13 types** montés en
  surimpression, **6** fonderaient, **7** ne feraient rien en silence (`DashboardController`,
  `CityMapController`, `ExceptionQueueController`, `AutonomyInboxController`, `BuildingCardController`,
  `ExceptionDetailController`, `LieutenantScreenController`). Une règle appliquée à la moitié de son objet.
  *(Liste et comptes recomptés par la revue ⊥ §4 : exacts.)*
- *Racine pour les surimpressions seulement* (`ConstruireLocataire<T>(bool)`) : moins de sites de test,
  mais **deux structures au même écran selon le chemin** — `ExceptionQueueController` et
  `LieutenantScreenController` sont montés par les deux. On fermerait l'instance, pas la classe.

## 3. Ce que la racine change pour les lectures existantes

**Fermetures.** La racine **est** l'hôte : aucun chemin de destruction à créer.
`UnmountCurrentTenant` (`:2035-2050`) détruit `MountedTenantGameObject` **et** tous les enfants de `ContentSlot`
(`:2047-2049`) — l'hôte en fait partie depuis `:1177`. Ses 6 appelants : `:244`, `:275`, `:368`, `:1387`,
`:1584`, `:1648`. Les chemins qui y mènent : `Depiler()` `:586-600` (surimpression ⇒ `remonterLaRacine()`
`:594`, sinon `ExitToCityMap()` = `ActivateTab(Tab.Empire)` `:468`) · `Update()` Escape/retour système `:620` ·
`RelireLAccueilApresUneDecisionCo` `:579` · `LieutenantScreenController.cs:1760` · reconstruction des slots
`:2191`. **Aucun locataire ne détruit son propre hôte** (0 site). ⇒ pas de `RectTransform` orphelin, pas de
`CanvasGroup` survivant : il est posé par la régie **sur la cible** (`RegieInterne.cs:119-120`) et meurt avec
l'hôte. Piste orpheline : la régie la libère seule — `Tick` geste (1) (`Regie.cs:234`). Ni `Detacher`
(`Regie.cs:205-208`) ni `DetacherSous` (`:210`) n'ont d'appelant à écrire ici.

**Ordre de fratrie.** `JournalScreenController.cs:213` et les 9 `SetAsLastSibling` de F1 portent sur
l'**hôte** : inchangés. Les `SetAsLastSibling` internes d'un F2 deviennent des no-ops dans leur propre
racine. **Renforcement** (refait par la revue ⊥) : l'index de l'hôte est figé au montage (`:1177`), donc
**avant** `NouveauPanneauAccueil` (`:1922-1923`) ⇒ les 4 panneaux de ④ restent cadets **sans dépendre du
timing**. Les deux frames de marge (`:973` branche d'échec, `:1093` branche nominale) restent en place, conservatrice ; elle n'est plus porteuse (§2(e)).

**Harnais de capture.** La résolution de racine est **cassée en amont** et réparée au §2(c) [B1]. Le reste
tient : différence sur les enfants directs (`:243`, `:609-614`), gardes `{ ecran.transform, racine }` (`:477`),
contrôle des frères au-dessus (`:368-390`) — tous **plus exacts** avec un hôte par écran. Le témoin
`AccueilHlCard` (`:441-443`) est posé par le shell : intouché. La branche qui cherche `<Feuille>Backdrop`
parmi les enfants directs (`:480-484`) devient morte pour F2 ⇒ **TD-1170**.

**Insets et géométrie.** `PublierInsetsDuChrome()` (`:1183`) est appelée **avant** `AddComponent<T>` (`:1186`)
et publie dans un statique : **rien à déplacer**. La racine est étirée plein `ContentSlot` ⇒ `rect` identique.
Elle ne porte **pas** les insets : `ContentSlot` couvre tout le canvas par conception (`:1179-1182`), un fond
plein écran doit pouvoir s'y étirer sous les barres. `CanvasRacine.Resoudre` (`:24-26`) remonte depuis une
racine toujours sous `ContentSlot` ⇒ même `Canvas`.

## 4. Les cinq questions, tranchées

**(Q-a) cible.** Un `RectTransform` suffit : la régie pose le `CanvasGroup` (`RegieInterne.cs:119-120`) et le
remet à 1 au `Detacher` (`:348`, `cgPose ? 1f : baseF`). Les gardes qui testent un `CanvasGroup` comparent
explicitement à `null` (précédent `EntreesL1CapturePlayModeTests.cs:104`) — à recopier tel quel.

**(Q-b) quota.** `PistesMax = 48` (`MouvementTunables.cs:13`), `CanauxParPisteMax = 6` (`:32`) ; refus ⇒
`Handle.Nul`, compté dans `Regie.Refus`. `ShellEntree` porte `pistes: 1` et `Iteration.Fois(1)` sur **160 ms**
(`CatalogueHud.cs:184`, `:191-204`). **Aucun handle n'est mémorisé** — la régie fait déjà tout (fin
d'itération, ou cible nulle). `HorsChampLibereS = 30 s` (`:42`) ne mord jamais sur 160 ms.

**(Q-c) une 2ᵉ surimpression pendant le fondu de la 1ʳᵉ.** Elle a sa **propre** racine, donc sa propre piste
et son propre `CanvasGroup` : `ValeurEcrite` (`Regie.cs:152-164`) montre un couple (cible, propriété) par
occupant ⇒ pas de dispute. C'est ce que la cible unique `ContentSlot` interdisait, et pourquoi
`AnimerEntreeDeLOnglet` doit, elle, `Detacher` la précédente (`:1499`). Rien à détacher ici.

**(Q-d) entrée sœur ? NON — REUSE de `shell.entree`.** `Gardes.G4` (**`Gardes.cs:98-117`** — **[m3]**)
plafonne un écran résolu à `PistesParEcranMax = 16` (`MouvementTunables.cs:28`) et une entrée `"*"` compte sur
**chaque** écran ; `PassagesL1PlayModeTests.cs:401-407` (`P3f`) asserte ① **au plafond, marge 0**. Une entrée
sœur ferait rougir les deux. Le mouvement est d'ailleurs identique : c'est la **cible** qui change, et la
cible n'est pas une propriété de l'entrée. ⇒ on amende le texte (§2(e)), pas le jeu d'entrées.

**(Q-e) cold-open / F4.** `premierMontageFait` **ne suffit pas** : le lancement fait `ActivateTab(Tab.Empire)`
puis `MonterLAccueil()` (`:944-945` et `:1078-1079`), donc le drapeau est **déjà consommé** quand l'Accueil
monte. D'où le drapeau sœur `premiereSurimpressionFaite`, remis à `false` au même endroit (`:1693`) ⇒ couvre
le lancement **et** la relance « Rouvrir le coffre ».

**(Q-f) interactions / TD-956.** **Laissé OUVERT, délibérément.** Pendant 160 ms la racine est à α 0 et reste
cliquable : aucun canal n'écrit `blocksRaycasts` ni `interactable` (`Modele.cs:12`, G8). Trois issues —
laisser, `blocksRaycasts=false` (le geste tombe sur l'écran du dessous : double déclenchement),
`interactable=false` (l'écran avale le geste). La 3ᵉ est la bonne, mais elle exige un chemin de restitution
qui tienne aussi sur **handle nul** (piste refusée) : un dispositif conditionnel de plus dans le lot qui
ouvre la racine. TD-956 reste consignée et **devient réalisable en une ligne sur la racine** une fois ce lot
vert. Surimpression sur surimpression : chacune fond chez elle, celle du dessous reste à son α (elle n'est
pas détruite) — c'est ce que S2 mesure. **Aucun mot joueur** : table FR/EN sans objet.

## 5. Falsifiables et gardes PlayMode

| # | la garde | l'événement qui la fait rougir | son contrôle positif |
|---|---|---|---|
| **S1** | `S1_UneSurimpression_FondSaRacine_160ms` : ⑤ en surimpression sur Empire ; α de **la racine** = 0 à `t0`, ]0,1;0,99[ à `t0+0,08`, 1 à `t0+0,17`, piste libérée | retour à « pas d'entrée » sur le chemin surimpression | retirer l'appel à `AnimerEntreeDeLaSurimpression` ⇒ α constant à 1 |
| **S2** | `S2_LEcranDuDessous_NeRepartPasDeZero` : α de `ContentSlot` **et** de la racine du locataire déjà monté restent à 1 ; **plus** `Assert.IsFalse(RegieMouvement.ValeurEcrite(shell.ContentSlot, Alpha, out _))` — un α à 1 n'exclut pas une piste qui écrit 1 (reprise de `P3a:304`) | quiconque rebranche le fondu sur `ContentSlot` | viser `ContentSlot` au lieu de la racine ⇒ l'assertion sur l'écran du dessous rougit |
| **S3** | `S3_ColdOpen_EtRelanceDuCoffre_NeS_AnimentPas` : après acquisition, `ValeurEcrite(racineAccueil, Alpha, out _)` = faux ; idem après `RouvrirLeCoffre()` | F4 violée | remplacer `premiereSurimpressionFaite` par `premierMontageFait` ⇒ l'Accueil du lancement fond |
| **S4** | `S4_LaRacineVisible_EstSousLHote` : après montage d'un **F2** (`CityMapController`) et d'un **F1** (`FiliereScreenController`), `ContentSlot.Find("Tenant_CityMapController").Find("CityMapRoot") != null` — **profondeur seule** | un locataire qui rebâtit hors de sa racine | rendre `SetMountParent(ContentSlot)` sur un seul locataire ⇒ `Find` à deux crans rend null |
| **S5** | `S5_UnEcran_UnSeulEnfantDirect` : `ContentSlot.childCount` n'augmente que de **1** par locataire monté — **compte seul** (S4 et S5 séparés : deux grandeurs dans une garde rendent le rouge non attribuable ; réserve ⊥ §4) | un locataire qui pose un frère de son hôte | idem S4 ⇒ +2 au lieu de +1 |
| **S6** | `S6_RefusDeQuota_LaSurimpressionParaitDUnCoup` : saturer jusqu'au refus (patron `P3e:372-398`, quota **relu**), monter ⇒ `Regie.Refus` croît et α racine = 1 | un écran bloqué à α 0 sur refus | ne pas tester le handle nul ⇒ α resterait à 0 |
| **S7** | `S7_FermeePendantLeFondu_AucunePisteNeSurvit` : monter, ticker à mi-course, `Depiler()`, ticker ⇒ `PistesVivantes` revenu au niveau d'avant, aucune exception | fuite de piste sur cible détruite | retirer la frame de `Tick` après `Depiler` ⇒ le compte ne redescend pas (contrôle de l'instrument) |
| **S8** [B1] | `S8_LeHarnais_ResoutLaFeuille_SousLHote` : appelle la résolution de `CaptureSousShell` sur `LieutenantScreenController` monté en surimpression avec `nomFeuille: "LieutenantSheet"` ⇒ trouvée, et `IsChildOf(hôte)` ; **et** sur `AccueilHlCard` ⇒ trouvée **en frère**. **La classe que le typecheck ne voit pas** | une résolution qui ne regarde qu'un côté — exactement le BLOCKING de la revue n°1 | supprimer la branche « enfants de l'hôte » ⇒ le 1ᵉʳ cas rougit ; supprimer la branche « frères » ⇒ le 2ᵉ rougit |

**Les huit questions du §5 du socle.** (1) **Événement** : un montage en surimpression ; classe assertée =
l'**alpha rendu** d'un `CanvasGroup` (`float`), pas l'existence d'un handle. (2) **Monde dégénéré** : « la
racine n'a aucune encre » rendrait S1 vraie sans rien montrer ⇒ S1 porte
`Assert.Greater(racine.GetComponentsInChildren<Graphic>(true).Length, 0)`, recopié de `P3b:321`.
(3) **Effet** : α lu sur le `CanvasGroup` réel après `Tick`, jamais la durée ni les images clés.
(4) **Contrôle positif** : colonne 4, un par garde ; **anti-vacuité** : S4/S5 assertent d'abord qu'un
locataire a été monté, S8 que la feuille existe ; **cible inerte** : S2 lit l'écran du dessous.
(5) **Valeur d'une clé présente** : α = 0 puis 1, jamais « pas de `CanvasGroup` » ; comparaison explicite à
`null` (`EntreesL1CapturePlayModeTests.cs:104`). (6) **Dimensionné** : `HorlogeFigee` (patron `P3b:311-330`),
3 instants nommés. (7) **Lignes actives** : S4/S5 ne mordent que sur les locataires réellement montés par le
scénario. (8) **Même clé** : les deux comptes de S5 portent sur `ContentSlot.childCount`, même objet, même
frame après `Canvas.ForceUpdateCanvases()`.

**Gardes existantes — [M4], décision refaite.**
- **`P3a` (`PassagesL1PlayModeTests.cs:292-307`) : ÉTENDUE, pas remplacée.** Ma raison de v1 était **fausse**
  et la revue ⊥ l'a mesurée : `P3a:303` lit `EntreeOngletPourTest`, le handle de **l'onglet**
  (`AppShell.cs:1495-1496`) ; la sœur du §2(a).5 ne l'écrit jamais ⇒ **les trois assertions resteraient
  vertes**. La règle du §5 du socle (« une garde qu'on ne peut satisfaire qu'en cassant ce qu'elle protège
  se REMPLACE ») **ne s'applique pas** : la garde est satisfaisable. Ce qui tombe, c'est son **message**
  (`:303`) — devenu mensonger, classe §2(e) — et sa **portée** : elle deviendrait verte sans rien dire du
  chemin surimpression. ⇒ message paraphrasé, et deux assertions ajoutées sur la **racine** de la
  surimpression montée (piste posée, α qui descend). `:304` et `:305` restent **mot pour mot**.
- **`CharpenteMontageLocatairesPlayModeTests.F0_4c` (`:545-567`)** : son motif littéral
  `"tenant.SetMountParent(ContentSlot)"` (`:511`) tomberait à **0**, et le test dit lui-même qu'un 0 signale
  « le motif est devenu FAUX ». La propriété protégée est **« un seul corps de montage »** ⇒ motif amendé en
  `"tenant.SetMountParent("`, toujours qualifié par son receveur (donc excluant la prose `IShellTenant.…`),
  et ses **quatre** `[TestCase]` (`:532-538`) recopiés sur le nouveau motif, positifs **et** négatifs.
- **Inchangées** : `F0_4a` (`IsChildOf`, récursif), `CoffrePlayModeTests.cs:66` (panneau du shell),
  `ShellSurimpressionAcquisitionPlayModeTests`, `MouvementsGardes*`, `PhotoSansEntreeAttribute` (elle couvre
  désormais aussi l'entrée des surimpressions **sans modification** : sous `Reduit`, durée 0, α jamais < 1).

## 6. Statiques à cocher avant APPROVED de lot (V14 — aucun E2E, aucun PlayMode par lot)

- `python3 Tools/typecheck-hors-porte.py --tout` puis `--frais` sur chaque assembly modifiée, dans l'ordre :
  `Shell`, `ShellContracts`, `CityMap`, `Operational`, `Tests.PlayMode`.
- `--controle` sur **`AppShell.cs`**, **`PassagesL1PlayModeTests.cs`** et **`CaptureSousShell.cs`** : une
  faute injectée qui DOIT rougir. Non optionnel.
- **Recomptes de la CLASSE** (ce que le typecheck ne voit pas), collés avant/après :
  `rg -o 'ContentSlot\??\.Find\(' Assets/ | wc -l` = **13** → 4 directs + 9 à deux crans ·
  **le croisement parent×fratrie du §2(c)** = **54 candidats, 51 SAUF / 2 ROUGE / 1 VACUEUX** → 54 / 54 / 0 / 0 ·
  `rg -n 'nomFeuille:' Assets/Tests | wc -l` = **5** (inchangé : les appelants ne bougent pas) ·
  `rg -o '^\s+transform\.SetParent\(' Assets/Scripts | wc -l` = **3** → **3** (gardés) ·
  `rg -o 'tenant\.SetMountParent\(' Assets/Scripts/Shell/AppShell.cs | wc -l` = **1** → **1** ·
  `CatalogueHud.Entrees` (`:240-245`) = **15** entrées → **15**.
- Aucune valeur semée ni comparée contre un `CHECK` ou un enum de migration : **ce lot est client pur**.

## 7. Deviations, dette, NON MESURÉ

**Deviations.** La frame de marge d'`AcquireSessionThenActivateHome` (`AppShell.cs:973` et `:1093`) n'est **pas**
retirée bien que la racine la rende non porteuse : on ne retire pas un dispositif dans le lot qui le rend
inutile. · Les 4 panneaux de ④ restent enfants directs de `ContentSlot` : les reparenter serait neutre en
géométrie mais ferait bouger `AccueilCanonPlayModeTests` et le témoin `CaptureSousShell.cs:441-443` pour
**zéro gain visible** — à l'Accueil rouvert, les panneaux arrivent après un aller-retour `session/open`
(`:546-560`), donc **après** les 160 ms.

**[M1] Dette — plage et provenance.** La plage vient de f2 :
`~/project/mafia-clean-city/scratchpad/relance-fraiche/HANDOFF-SPECS-2.md:23`, § *Règles communes* (`:16`) —
« Plages FIXES (V10, jamais de « max + 1 ») : dettes TD-1170/1189 » ; sous-plage **TD-1170..1179** attribuée à
ce design par l'orchestrateur (1180..1189 va à une autre session). Le fichier **n'est pas dans cet arbre** :
ancre donnée sur le dépôt back, non relue d'ici une seconde fois.
**Je n'écris rien dans les registres.** Lignes à ajouter par le fusionneur dans
`Tools/juge-donnees/dettes-client2.md`, après TD-956 :

- **TD-1170** — `CaptureSousShell.cs:480-484` : la recherche de `<Feuille>Backdrop` parmi les enfants
  **directs** de `ContentSlot` devient morte pour les 11 locataires F2 (le voile vit sous la racine, déjà
  gardé par elle). *Se ferme* en retirant la branche ou en la descendant d'un cran. Détail, fin de tranche.
- **TD-1171** — l'hôte reste nommé `Tenant_<T>` : les 9 sites requalifiés du §2(c) **recopient ce nom** dans
  leur chemin. Un renommage les casserait en silence. *Se ferme* par une constante publique
  `AppShell.PrefixeHoteLocataire` ou une garde qui asserte le nom.
- **TD-1172** — la limite nommée à `AppShell.cs:480-483` voit sa **précondition remplie** par ce lot ; le
  dépilage fin des surimpressions imbriquées reste hors périmètre (il touche `Depiler`, `remonterLaRacine`,
  `surimpressionsALaRacine`). *Se ferme* par un lot dédié.

**NON MESURÉ.**
1. Comportement d'Unity sur `Transform.SetParent(self)` — la garde du §2(b) rend la question sans objet,
   elle ne l'a pas mesurée.
2. Récursivité de `Transform.IsChildOf` : sémantique Unity **lue dans la doc, pas exercée ici** ; S4 asserte
   la profondeur explicitement plutôt que de s'y fier.
3. Les 10 locataires **F3** comptent sur une conversion implicite du `Transform` par le premier composant UI
   ajouté ; donner le `RectTransform` au point de passage **devrait** les rendre plus sûrs, aucun run ne l'a
   montré.
4. ~~Balayage hors `ContentSlot.Find`~~ — **FERMÉ par le §2(c)** : c'est ce trou qui portait le BLOCKING de
   la revue n°1. 54 candidats classés, 3 sites touchés, 1 garde (S8) écrite pour que la classe soit **vue**.
5. ~~Conflit avec `lot/client1-couts-30-v15-2026-11-11`~~ — **FERMÉ par la revue ⊥** (§4, 4 commandes) :
   0 nouveau locataire, 0 nouvelle lecture d'enfant direct, 0 nouveau F2, aucun hunk chevauchant ; ses
   4 nouvelles lectures sont récursives. Reste le seul décalage de lignes, traité au §2(f).
6. **Nouveau** : je n'ai pas relu `HANDOFF-SPECS-2.md` depuis cet arbre (il est dans le dépôt back) ; la
   sous-plage 1170..1179 m'est venue par message de l'orchestrateur, pas par lecture d'un registre.

**Conflit avec le canon** : aucun. F4 (pas d'animation au cold-open ; `global_conventions_core.md:126`,
**relayé** par `catalogue-mouvements.md:80` — le canon n'est pas dans cet arbre, non relu ici) est honorée
par `premiereSurimpressionFaite`, et son relais est amendé au §2(e) parce que **deux** montages sont
désormais exclus. R2.3 est honorée par le REUSE de `ShellEntreeDureeS` (`CatalogueHud.cs:184`).
