# TD-955 — `shell.entree` sur les SURIMPRESSIONS (client Unity)

> APPROUVÉ PAR ARBITRAGE f2 (12/11) après revue ⊥ n°4 bornée (Q1-Q4 OUI, aucune régression produit depuis la r3). Volet harnais : à confirmer au premier run PlayMode, [CHROME-CAPITALE] puis S11 d'abord ; un rouge renvoie ce volet au design.

Arbre : `~/project/mafia-unity-design-surimpression`, branche `design/td-955-surimpression-entree`,
base `gate/cumul-client-2026-09-22 @c70d6040`. Dette : `Tools/juge-donnees/dettes-client2.md:45`.
Origine : `Tools/anim-l1/design-l1.md` §1 · catalogue `Tools/conformite-anim-2026-10-07/catalogue-mouvements.md:439`.
**Aucun code écrit, aucun test joué** : tout ci-dessous est lu dans le corps.
**v3** — après les revues ⊥ n°1 (`REVUE-1.md` @`d3dd58dc`) et n°2 (`REVUE-2.md` @`532eb2dc`).
Corrections marquées **[B2]**, **[B3]**, **[J1]**-**[J5]** (MAJOR n°2), **[n1]**-**[n6]**.

> **Ce que la v2 a raté, et ce que la v3 en tire.** La v2 a réparé l'**instance** que la revue n°1
> lui nommait, et a laissé le **motif de balayage** qui l'avait rendue invisible. Résultat : la même
> classe est revenue sous une troisième formulation (`<var>.parent` comparé à `ContentSlot`). Socle §5 :
> *« défaut qui revient sous des formes voisines ⇒ garde STRUCTURELLE »*. La réponse n'est donc **pas**
> un balayage de plus : **S9** (texte) et **S10** (structure) ferment chacune une portée **nommée**.
> **[I1] Ce qu'elles ne ferment PAS, dit ici** : S9 ne voit que les lignes qui écrivent `ContentSlot`
> **elles-mêmes** ; la forme où l'on y arrive par une variable (`carte.transform.parent`) lui échappe.
> La phrase « un balayage futur devient inutile » de la v3 était donc **plus large que ce que ces gardes
> portent** : elle est retirée. Le résidu est compté, classé et consigné (**TD-1211**).

---

## 1. Le problème, mesuré

`AnimerEntreeDeLOnglet` (`Assets/Scripts/Shell/AppShell.cs:1497-1504`) attache `CatalogueHud.ShellEntree`
à **`ContentSlot`** (`:1503`). Appelée par les trois chemins qui démontent d'abord
(`MountTenant<T>` `:1588`, `EnterDistrict` `:413`, `MonterMenuPlus` `:1484`).
`MonterLocataireEnSurimpression<T>` (`:1612-1623`) appelle `ConstruireLocataire<T>(out _)` (`:1622`) et **rien
d'autre** : un fondu de `ContentSlot` ferait repartir de 0 l'écran visible dessous, qui n'est pas détruit.

**La racine n'a pas à être créée : c'est l'hôte.** `ConstruireLocataire` (`:1153-1200`) crée
`new GameObject($"Tenant_{typeof(T).Name}")` (`:1168`), le parente sous `ContentSlot` (`:1177`), puis appelle
`tenant.SetMountParent(ContentSlot)` (`:1187`). Les 30 locataires se répartissent en **trois familles**
(corps de chaque `SetMountParent` ouvert ; recomptés exacts par les deux revues ⊥) :

| famille | n | ce qu'elle fait de `mountParent` | sa UI vit |
|---|---:|---|---|
| **F1** « gabarit session F » (2026-09-03, `Tools/nouvel-ecran.py:393-405`) | **9** | `Transform root = mountParent != null ? transform : canvas.transform` ; `RectTransform` sur l'hôte, étiré, `SetAsLastSibling` | **sous l'hôte** |
| **F2** | **11** | `Transform root = mountParent != null ? mountParent : canvas.transform` | sous `ContentSlot`, **frère** de l'hôte |
| **F3** | **10** | stocké, jamais racine : l'écran dessine **sur l'hôte** | **sur l'hôte** |

⇒ **F1 et F3 (19/30) ont déjà la racine que TD-955 réclame : l'hôte.** Il manque à l'hôte un
`RectTransform` posé au point de passage, et à F2 de bâtir dedans. Pas un schéma neuf : le correctif
que la session F a payé sur sept locataires, généralisé au seul site qui peut le porter.

**[n6]** Les **13** types montés en surimpression ne sont atteignables qu'avec un motif **qualifié** —
`LieutenantScreenController` et `SellingScreenController` sont écrits en noms pleinement qualifiés, et un
motif `<([A-Za-z]+)>` n'en rend que **11**. Commande qui reproduit le 13, à rejouer telle quelle :
`rg -o --no-filename 'MonterLocataireEnSurimpression<([A-Za-z0-9_.]+)>' -r '$1' Assets/Scripts --glob '*.cs' | sed 's/.*\.//' | grep -v '^T$' | sort -u | wc -l` ⇒ **13**.

## 2. Le changement

### 2(a) — `Assets/Scripts/Shell/AppShell.cs`, 5 gestes

1. **`:1168`** l'hôte naît avec son rect : `new GameObject($"Tenant_{typeof(T).Name}", typeof(RectTransform))`.
2. après **`:1177`**, l'hôte est **étiré** sur `ContentSlot` (`anchorMin` 0, `anchorMax` 1, `offsetMin`/`offsetMax` 0)
   — les quatre lignes de `JournalScreenController.cs:71-74`, recopiées, pas réinventées.
3. **`:1187`** `tenant.SetMountParent(ContentSlot)` → `tenant.SetMountParent(hostRect)`.
4. **`:1622`** : garder le `host`, puis `AnimerEntreeDeLaSurimpression((RectTransform)host.transform)`.
   Le cast est **nécessaire** : `RegieMouvement.Attacher(Entree, RectTransform, …)` (`RegieMouvement.cs:70`).
5. après **`:1504`**, une sœur d'`AnimerEntreeDeLOnglet`, **sans handle mémorisé** (§4 Q-b) :
   `if (!premiereSurimpressionFaite) { premiereSurimpressionFaite = true; return; } if (racine == null) return;`
   `RegieMouvement.Attacher(CatalogueHud.ShellEntree, racine, Reglage.Defaut);`
   — champ `premiereSurimpressionFaite`, remis à `false` **à la même ligne** que `premierMontageFait` (**`:1693`**).

### 2(b) — 3 sites d'auto-parentage

`rg '^\s+transform\.SetParent\(' Assets/Scripts` = **3** : `DailyReviewScreenController.cs:141`, `:1025`,
`DecisionDetailScreenController.cs:194`. Ils reparentent l'**hôte** sur `mountParent`, qui devient l'hôte
⇒ auto-parentage. Garde locale : ne reparenter que si `parent != transform`. La classe est close
(`rg -n 'SetParent\(\s*mountParent' Assets/Scripts Assets/Tests` = **1**, et c'est `:1025`).

### 2(c) [B2] — La classe « lire `ContentSlot` comme parent DIRECT d'une partie de locataire »

La v2 balayait `transform\.parent`. **Ce motif rate `<var>.parent`** : `\.parent\b` rend **31 / 187 / 0 / 66**
(Scripts / Tests / Editor / `Tools/*.py`) contre **24 / 101 / 0 / 1** ⇒ **93 occurrences invisibles**, dont
l'instance que la v2 avait trouvée à la main. **Jeu durci — 10 motifs × 4 arbres** (il n'existe pas
d'EditMode : `ls Assets/Tests/` ⇒ `PlayMode` seul) :

```
motif                      Scripts  Tests  Editor  Tools/*.py
.parent\b                       31    187       0          66
.parent\s*==                     1      3       0           0
.parent\s*!=                    19     25       0           1
GetParent                        0      1       3           0
SetParent\(                    269     75       0           1
GetChild\(                      54     49       0           0
childCount                      62     84       0           0
GetSiblingIndex\(                4     98       0           0
SetAsLastSibling\(              60      3       0           2
IsChildOf\(                      4     19       0           0
+ foreach ((Rect)Transform x in …)   1 / 77 ·  Cast<(Rect)Transform>()   0 / 15
```

**La commande qui voit la CLASSE — reproductible, et c'est elle qui entre au §6** (un balayage
parent×fratrie n'est pas reproductible : son unité de comptage n'est pas définie ; je retire donc le
« 54 » de la v2 plutôt que de le défendre) :

```
$ rg -n '\.parent\b|GetParent' Assets/Scripts Assets/Tests Assets/Editor --glob '*.cs' | rg 'ContentSlot'
  → 5
$ rg -n '\.parent\b|GetParent' Tools --glob '*.py' | rg -c 'ContentSlot'
  → 0          [m3] un `rg` qui reçoit un pipe ET des chemins IGNORE stdin : les deux commandes sont séparées
```

**5 sites, classés un par un, corps ouvert — 3 ROUGES, 2 SAUF :**

| site | ce qu'il fait | après le lot |
|---|---|---|
| `AppShellPlayModeTests.cs:222` | `AreEqual(shell.ContentSlot, cityMapRoot.parent)` — **F2** | **ROUGE** |
| `AppShellPlayModeTests.cs:239` | `AreEqual(shell.ContentSlot, lieutenantBackdrop.parent)` — **F2** | **ROUGE** |
| `DistrictInteriorDioramaPlayModeTests.cs:140` | `AreEqual(shell.ContentSlot, dioramaRoot.parent)` — **F2** (`DistrictInteriorScreenController.cs:1822-1824`, `parent = mountParent`) | **ROUGE** |
| `LocataireBatitDansLeSlotPlayModeTests.cs:204` | nettoyage `if (t.parent == shell.ContentSlot) Destroy(t)` — touche l'**hôte**, qui emporte son sous-arbre | SAUF, **plus vrai** |
| `RetourGpLotBPlayModeTests.cs:765` | `t.parent.name == "ZoneLibre"`, après un `GetComponentsInChildren` **récursif** | SAUF |

**Les 3 ROUGES assertent la même propriété — « le parent EFFECTIF de ce que le locataire construit » —
et elle survit, à un cran de plus** : l'objet nommé devient enfant de l'hôte, et l'hôte reste enfant
direct de `ContentSlot`. ⇒ chacune devient **deux** assertions (`x.parent == hôte` **et**
`hôte.parent == ContentSlot`) : la garde est **renforcée**, jamais relâchée. Les `AreNotEqual(ShellCanvas…)`
voisines (`:223`, `:240`, `:141`) restent vraies mot pour mot.

**Les 13 `ContentSlot.Find(` restent requalifiés** (recomptés exacts par les trois revues) : **8**
rougissent et **1 devient vacueuse** — **[m1]** `AppShellPlayModeTests.cs:241` est un `Assert.IsNull` :
après le lot il reste **VERT** sans rien dire (`CityMapRoot` n'est plus jamais enfant direct, monté ou non)
⇒ même remède, autre classement. `CityMapRoot` : `AppShellPlayModeTests.cs:219`, `:241` *(vacueuse)*, `VuePrincipaleCapturePlayModeTests.cs:317`,
`ParcoursJoueurNeufCapturePlayModeTests.cs:176` ; `DetailPanel` : `AppShellPlayModeTests.cs:388`,
`NavigationPlayModeTests.cs:119`, `CharpenteMontageLocatairesPlayModeTests.cs:213` ; `LieutenantBackdrop` :
`AppShellPlayModeTests.cs:236` ; `DistrictInteriorRoot` : `DistrictInteriorDioramaPlayModeTests.cs:137` —
**4** survivent (`CoffreFerme` ×2, `MenuPlus`, `AccueilExceptionQueue`, posés par le shell).
Forme de l'amendement : `ContentSlot.Find("Tenant_<T>")?.Find("<nom>")` — profondeur **assertée**, jamais
relâchée en « quelque part sous ».

**Et le `CarteVillePlayModeTests.cs:237-245`** reste le cas « vert mais vacueux » : sa liste blanche
`CityMapRoot`/`DetailPanel` exclut des frères qui n'existeront plus ⇒ retirée, commentaire paraphrasé,
le balayage de fratrie mord alors sur de vrais occultants. **Durcissement**, pas confort.

**⇒ Inventaire des sites de test à toucher, par grappe** (10 fichiers) :

| fichier | lignes | nature |
|---|---|---|
| `AppShellPlayModeTests.cs` | 219, **221**, **222**, 236, **238**, **239**, 241, 388 | 3 `Find`, 2 `.parent`, 2 messages [J1], 1 `Find` |
| `DistrictInteriorDioramaPlayModeTests.cs` | 137, **139**, **140** | 1 `Find`, 1 `.parent`, 1 message [J1] |
| `VuePrincipaleCapturePlayModeTests.cs` · `ParcoursJoueurNeufCapturePlayModeTests.cs` · `NavigationPlayModeTests.cs` · `CharpenteMontageLocatairesPlayModeTests.cs` | 317 · 176 · 119 · 213 | `Find` |
| `CarteVillePlayModeTests.cs` | 237-245 | vacuité |
| `CaptureSousShell.cs` | 292-317 **seulement** | harnais [B1] — **[MINOR-1]** `:367-390` **ne se touche pas** (la prescription v3 est retirée, §2(d)) |

**9 `Find` + 3 `.parent` + 3 messages + 1 vacuité = 16 lignes, 10 fichiers, + 1 harnais à UN endroit.**

### 2(d) [B1][B3] — Le harnais de capture : deux grandeurs, deux nœuds

**[B1] La résolution.** `CaptureSousShell.cs:292-317` cherche `nomFeuille` **parmi les frères de l'hôte**
(`:294` `ecran.transform.parent`, `:300` `parentHote.childCount`). Après le lot, la feuille d'un F2 est
son **enfant** ⇒ jamais trouvée ⇒ `echecs.Add` + `yield break` (`:308-314`) ⇒ **4 des 5 sites `nomFeuille`
rougissent** (`PlancheEcransCapturePlayModeTests.cs:207`, `PlancheEditeurDeReglesCapturePlayModeTests.cs:136`,
`PlancheEcransManquantsCapturePlayModeTests.cs:127` et `:176`). Le 5ᵉ (`:121`, `AccueilHlCard`) survit :
sa « feuille » est posée **par le shell** en frère de l'hôte du Dashboard (`AppShell.cs:1922-1923`).
⇒ **les deux côtés sont nécessaires**. **[n5]** et l'ordre doit être **dans chaque itération** de l'attente
de 10 s (`:297-305`), jamais « 10 s d'un côté puis 10 s de l'autre » — sinon `AccueilHlCard` coûte 10 s par
planche : à chaque tour, enfants directs de `ecran.transform` **puis** de `ecran.transform.parent`.
Gain collatéral : cela ferme l'autre moitié du défaut de `PlancheEcransCapturePlayModeTests.cs:180-183`
(« `Tenant_LieutenantScreenController` n'est pas un RectTransform »), que le §2(a).1 supprime à la source.
Les 5 appelants ne changent pas. **[n1]** `rg -o 'nomFeuille:' Assets/Tests | wc -l` rend **6**, pas 5 : le 6ᵉ
(`PlancheEcransCapturePlayModeTests.cs:234`) est un **passe-plat** `nomFeuille: nomFeuille`, pas un appelant.

**[B4] La garde d'occultation ne bouge PAS — la prescription de la v3 est RETIRÉE.** `:367-390` est une
garde de **RANG** : `:368` lit `racine.parent`, `:369` `racine.GetSiblingIndex()`, et la boucle part de
**`rang + 1`** (`:374`). **Descendre le nœud porteur ÉLARGIT l'ensemble balayé** — la v3 prescrivait de le
porter sur `ecran.transform` « avec la même sortie », ce qui n'avait pas été calculé. Mesure :
`ecran` est résolu par `GetComponentInChildren<T>(true)` (`:250`), donc `ecran.transform` **est l'hôte**,
avant comme après le lot ; et les panneaux de ④ naissent **une frame après** l'hôte (`:1922-1923` contre
`:1177`), donc **au-dessus** de lui. ⇒ la v3 aurait rendu `planche_l_accueil` **rouge**.
⇒ **Le contrôle d'occultation reste sur `racine`** (la feuille, ou l'hôte quand `nomFeuille` est absent),
**à l'identique**, et `freresAttendusAuDessus` de `PlancheEcransManquantsCapturePlayModeTests.cs:122` est
**inchangé**. Seule la **résolution** de la feuille change (ci-dessus).

**Les 5 sites `nomFeuille`, nœud par nœud, après le lot** — enfants directs de `ContentSlot` au contrôle :

| planche | `monter` | `racine` | est-ce un enfant direct de `ContentSlot` ? | rang | ce que `:374` balaie | verdict |
|---|---|---|---|---|---|---|
| `l_accueil` (`PlancheEcransManquants:118-122`) | **false** | `AccueilHlCard` — **posé par le shell** (`AppShell.cs:1872`/`:1895` → `:1923`) | **oui, inchangé par le lot** | < dernier | les panneaux au-dessus : `AccueilExceptionQueue`, **déclaré** `:122` | **VERT, et le contrôle MORD** |
| `l_autonomie` (`:127`) | true | `AutonomyInboxSheet` → passe sous l'hôte | non (grandchild) | dernier enfant de l'hôte | — | **VERT par court-circuit `:370`** |
| `la_famille` (`:176`) | true | `LieutenantSheet` (`:1304`, après `LieutenantBackdrop` `:1299`) | non | dernier enfant de l'hôte | — | **VERT par court-circuit** |
| `l_editeur_de_regles` (`PlancheEditeurDeRegles:136`) | true | `LieutenantSheet` | non | dernier | — | **VERT par court-circuit** |
| ⑧ (`PlancheEcransCapture:207`) | true | `LieutenantSheet` | non | dernier | — | **VERT par court-circuit** |

**Et je le dis : sur les 4 planches `monter: true`, le contrôle ne mord pas — et il ne mordait DÉJÀ PAS.**
Les écrans ne sont jamais démontés entre deux captures, seulement désactivés (`:604-615`), donc chaque
montage s'ajoute **à la fin** : aujourd'hui la feuille est le dernier enfant de `ContentSlot`, demain le
dernier enfant de l'hôte. `rang == parent.childCount - 1` ⇒ court-circuit à `:370`, **avant comme après**.
Le lot ne crée pas cette inertie et ne la répare pas ⇒ **TD-1210**, avec sa mesure.
**Ce qui protège réellement ces 4 planches** est l'autre filet, et le lot le rend **exact** : l'extinction
**par la liste `gardes`** (`:475-493`) éteint, **avant le rendu**, tout enfant direct de `ContentSlot`
qui n'est pas dans `gardes` — après le lot, un écran = **un** hôte, donc l'éteindre masque l'écran entier
au lieu d'un objet nommé. C'est ce filet-là qui garantit « une capture montre un seul écran ».
**[MINOR-2]** La v4 l'appelait « extinction par différence (`:243`, `:487-492`) » : **deux dispositifs
confondus**. `:242-243` (`avantMontage`) alimente **`:609-615`**, qui éteint par **différence** et **après**
le PNG ; `:475-493` éteint par la **liste**, **avant** le rendu. C'est le second qui protège ces planches.
Le §3 de la v2 affirmait que `:367-390` devenait « plus exact » : **énoncé retiré, pas cité**.

**[BLOCKING-1] Et le lot RALLUME le fond de ville sur `planche_l_accueil` — je le dis, et je tranche :
sa présence est JUSTE.** Mécanisme, lu : `nomFeuille == "AccueilHlCard"` ne finit pas par `Sheet`, donc la
convention `:480-485` **ne s'exécute pas** et `DashboardBackdrop` n'entre pas dans `gardes`
(`= { Tenant_DashboardController, AccueilHlCard, AccueilExceptionQueue }`). Avant le lot il était enfant
direct de `ContentSlot` ⇒ **éteint** par `:475-493` ; après, il est enfant de l'hôte, qui **est** dans
`gardes`, et la boucle `:487` ne parcourt que les enfants **directs** ⇒ **il reste allumé**. Population de
la classe = **1** (les 4 autres sites ont un `<X>Backdrop` couvert par la convention ; les 11 appels sans
`nomFeuille` bâtissent sur l'hôte).

**Pourquoi sa présence est juste, démontré et non supposé** : `MasquerLaFeuille()`
(`DashboardController.cs:104-109`) éteint la feuille **et** fait `fondDeVille.SetActive(true)` ; elle est
appelée sur le chemin canon par `AppShell.cs:532`, dans `MonterLAccueil` — le point de passage des trois
sites qui montent l'Accueil. ⇒ **le fond de ville EST ce que le joueur a sous les yeux à l'Accueil**, et
c'est la planche d'aujourd'hui qui ment : elle éteint une partie de l'écran qu'elle photographie. Le lot la
rend fidèle. Je ne prescris donc **pas** de l'éteindre, et je ne touche pas au harnais (option conservatrice,
socle §4.11).

**Ce que je ne peux PAS établir statiquement, et qui devient une falsifiable** : `EchelleDuChromeOuEchoue`
(`:62-90`, appelée `:574`) compte les pixels **clairs** des 60 lignes du haut sur `x ∈ [40,340)`, et le
bandeau **ne porte aucun aplat** (`TopBarController.cs:988-989`) ⇒ elle lit **en partie ce qu'il y a
derrière**, c'est-à-dire l'objet que le lot rallume. Aucune planche du dépôt n'en est témoin (la planche
livrée montre le monde d'AVANT). ⇒ **falsifiable `[CHROME-CAPITALE]`, jouée AVANT S11** : au premier run,
lire la ligne `Debug.Log` de `:85-86` (`[CHROME-CAPITALE] l_accueil 1080x2400 capitale=… px`) et exiger
**`|capitale − 19| ≤ 2`**. **Si elle rouge**, le volet harnais revient au design (en-tête f2) et le remède
déjà instruit est l'option 2 de la revue ⊥ n°4 : étendre `:480-485` au cas « `racine` n'est pas sous
`ecran.transform` » en éteignant les enfants de l'hôte qui ne sont ni `racine` ni déclarés — une
modification **de plus** dans le harnais, que l'on ne prend que si la mesure l'exige.

**17ᵉ ligne de la classe [B1], classée SAUF** : `PlancheEditeurDeReglesCapturePlayModeTests.cs:139`
(`TrouverParNom(e.transform.parent, "LieutenantSheet")`). `TrouverParNom` (`:77-82`) fait un
`GetComponentsInChildren<RectTransform>(true)` **récursif** depuis `ContentSlot` ⇒ il trouve la feuille
sous l'hôte sans modification. **À ne pas « corriger »** : nommée ici pour que le coder la laisse.

### 2(e) [J1][J2] — Les énoncés rendus FAUX, amendés en PARAPHRASE (V17)

Je ne cite jamais l'énoncé supprimé : le citer le réintroduit. **11 sites [I3][MINOR-3]** — les 6 de la revue n°1
(dont `AppShell.cs:2039-2042`, **remis** : la v2 l'avait remplacé par un site déjà traité, conservant le
compte et changeant la population **[J2]**), plus 3 nommés par la revue n°2 :

| site | ce qui tombe | amendement |
|---|---|---|
| `CatalogueHud.cs:189-190` | cible donnée pour `ContentSlot`, montages d'onglet seuls | cible = **la racine du locataire** ; onglets **et** surimpressions, hors les deux montages du cold-open |
| `CatalogueHud.cs:192` | la chaîne `Source` porte le même amendement daté | même paraphrase, datée du jour du lot |
| `AppShell.cs:481` | contenu d'une surimpression mêlé à celui de la racine | chaque locataire range son contenu sous son hôte ⇒ précondition de TD-1172 remplie |
| `AppShell.cs:963-966` **[n4]** | le voile du Dashboard posé en enfant direct de `ContentSlot` | il naît **sous l'hôte**, dont l'index est figé au montage ⇒ les panneaux restent cadets sans dépendre du timing |
| `AppShell.cs:1091-1092` | les panneaux « frères cadets » du voile et de la feuille | ils ne sont plus frères de ces objets : ils sont cadets de **l'hôte** qui les contient |
| **`AppShell.cs:2039-2042`** **[J2]** | la docstring d'`UnmountCurrentTenant` : l'hôte ne porterait aucun enfant visuel, chaque contrôleur parentant dans `ContentSlot` | l'hôte **porte** l'écran ; détruire l'hôte emporte l'arbre — c'est **pourquoi** aucun chemin de destruction n'est à créer (§3) |
| **`DistrictInteriorScreenController.cs:299-306`** | `root` parenté directement sous `ContentSlot` · l'hôte ne porte aucun visuel · les surimpressions s'empilent en simples frères | les trois tombent ; c'est aussi la justification du `SetAsLastSibling` de `:307` (**[J3]**) |
| **`AppShellPlayModeTests.cs:212-218`** | le commentaire qui fonde `:222` (« asserter le parent effectif ») | paraphrasé sur le parent effectif **à deux crans** |
| **`AppShell.cs:1488`** **[I3]** | l'en-tête d'`AnimerEntreeDeLOnglet` : cible `ContentSlot`, et le locataire serait « un hôte sans `RectTransform` » — le bloc **même** que le geste n°5 du §2(a) édite | l'hôte **porte** son `RectTransform` depuis `:1168` et **est** la cible ; la sœur du §2(a).5 est nommée juste en dessous |
| **`CaptureSousShell.cs:363-366`** **[MINOR-3]** | le commentaire de la garde que S11 exerce : ④ serait légitimement recouvert par « les **quatre** panneaux de l'Accueil » | `MonterPanneauxAccueil` n'en pose jamais quatre (**2**, **2** ou **3** selon branche, [m2]) et le site `:122` n'en **déclare qu'un** — paraphrasé au commit qui traverse ce bloc (V17) |
| `catalogue-mouvements.md:80` | un seul montage exclu au cold-open | **deux** le sont : le premier onglet et la première surimpression |

**[J1] Classe voisine, 3 messages mensongers** — `rg -c 'DIRECT child of ContentSlot' Assets/` = **3** :
`AppShellPlayModeTests.cs:221`, `:238`, `DistrictInteriorDioramaPlayModeTests.cs:139`. Paraphrasés au même
commit que les assertions qu'ils portent (ils sont dans les grappes du §2(c)).
*Non comptés* : les 9 commentaires F1 « SOUS L'HÔTE, PAS SOUS `mountParent` » et
`ReputationScreenController.cs:35` restent littéralement vrais — c'est la **distinction** qui disparaît.

### 2(f) [J3] — Les `SetAsLastSibling` de F2 : comptés, et tranchés un par un

La v2 écrivait « deviennent des no-ops » : **DÉDUIT, sans compte**. Mesure — `SetAsLastSibling()` =
**60** dans `Assets/Scripts` ; dans les 11 fichiers F2, **10** occurrences, dont **3** changent de niveau :

| site | aujourd'hui | après le lot | tranché |
|---|---|---|---|
| `CityMapController.cs:449` (`rootRt`, = `CityMapRoot`) | dernier sous `ContentSlot` | **no-op** : seul enfant de l'hôte à cet instant | **laissé**. Le porter sur l'hôte serait une **régression** : au cold-open, `ActivateTab(Empire)` puis `MonterLAccueil()` sont synchrones (`:944-945`, `:1078-1079`), le `BuildLayout` de la carte tourne la frame d'après ⇒ un `SetAsLastSibling` sur l'hôte ferait passer **la carte au-dessus de l'Accueil**. La propriété « la carte au-dessus des autres enfants de `ContentSlot` » est désormais portée par l'index de l'hôte, figé à `:1177` |
| `CityMapController.cs:1027` (`dp`, = `DetailPanel`) | dernier sous `ContentSlot` | **garde son sens exact**, un cran plus bas : `DetailPanel` au-dessus de `CityMapRoot`, même parent (l'hôte) | **laissé**, commentaire `:1022-1026` paraphrasé pour nommer le nouveau niveau |
| `DistrictInteriorScreenController.cs:307` (`root`), **rejoué à chaque `Render()`** | réaffirme le district au-dessus de **tout** `ContentSlot` — **y compris une surimpression ouverte par-dessus lui** (c'est écrit à `:303-306`) | ne réaffirme plus qu'à l'intérieur de l'hôte | **laissé, et c'est un CORRECTIF de production, pas un no-op** : un re-rendu de district cesse de recouvrir la surimpression ouverte au-dessus. Falsifiable dédiée : **S12** |

Les 7 autres (`ReputationScreenController.cs:1357`, `DistrictInteriorScreenController.cs:338`, `:881`, `:883`,
`LieutenantScreenController.cs:390`, `:1288`) sont **internes** à l'arbre d'un écran ou portent sur l'**hôte**
⇒ inchangés. Les 9 `SetAsLastSibling` de F1 et `JournalScreenController.cs:213` portent sur l'hôte ⇒ inchangés.

### 2(g) [M3][n2] — Un outil dont la prémisse tombe

`Tools/lister-parties-propres-des-ecrans.py:2` demande « quels écrans parentent leurs PARTIES sous
`mountParent` — **donc en FRÈRES de leur host** ». Après le lot, bâtir sous `mountParent` **est** bâtir sous
l'hôte : son motif `:35` rend les mêmes 11 écrans sous un titre faux. **Son témoin ne peut pas le voir** :
`TEMOIN = ('LieutenantScreenController', 'LieutenantBackdrop')` (`:31`) vérifie que le **motif** matche, pas
que la **propriété** tient. ⇒ titre et `⛔⛔ POURQUOI` paraphrasés ; **témoin remplacé** par la propriété
(l'outil asserte que `ConstruireLocataire` injecte bien l'hôte, et rougit s'il repasse à `ContentSlot`).
**[n2]** « 0 appelant » était mesuré par `rg -n 'lister-parties-propres' .`, qui rend **9** depuis que ce
design et les deux revues sont dans l'arbre — **forme auto-invalidante** (§4.9). Commande scopée, qui
mesure encore ce qu'elle prétend : `rg -o 'lister-parties-propres' Assets Tools --glob '!Tools/anim-l1/td-955-*'`
⇒ **0**. Aucun script ni test ne l'invoque : ce n'est pas une garde de la suite.

### 2(h) [m5] — Pour le fusionneur : ancrer par le TEXTE

`git diff c70d6040...lot/client1-couts-30-v15-2026-11-11 -- Assets/Scripts/Shell/AppShell.cs | grep '^@@'`
⇒ `@@ -580,6 +580,50 @@`, `@@ -1841,14 +1885,14 @@`, `@@ -1860,7 +1904,7 @@` : **+44 lignes à 580**,
**aucun hunk ne chevauche mes zones**. Chaque ancre est **unique** dans le fichier (vérifié par la revue n°2) :

| zone | ancre textuelle | `c70d6040` | après le lot |
|---|---|---:|---:|
| création de l'hôte | `host = new GameObject($"Tenant_` | 1168 | 1212 |
| parentage | `host.transform.SetParent(ContentSlot, false);` | 1177 | 1221 |
| injection | `tenant.SetMountParent(ContentSlot);` | 1187 | 1231 |
| fin d'`AnimerEntreeDeLOnglet` | `entreeOnglet = RegieMouvement.Attacher(CatalogueHud.ShellEntree, ContentSlot, Reglage.Defaut);` | 1503 | 1547 |
| monteur de surimpression | `return ConstruireLocataire<T>(out _);` | 1622 | 1666 |
| reset du cold-open | `premierMontageFait = false;` | 1693 | 1737 |
| `CatalogueHud.cs` | `<summary>` de `ShellEntree` + sa chaîne `Source` | 189-192 | inchangé |

### 2(i) — Options écartées, par la mesure

- *Attacher à l'hôte sans toucher `SetMountParent`* : sur les **13** types montés en surimpression, **6**
  fondraient, **7** ne feraient rien en silence (`DashboardController`, `CityMapController`,
  `ExceptionQueueController`, `AutonomyInboxController`, `BuildingCardController`, `ExceptionDetailController`,
  `LieutenantScreenController`). Une règle appliquée à la moitié de son objet.
- *Racine pour les surimpressions seulement* : **deux structures au même écran selon le chemin**
  (`ExceptionQueueController` et `LieutenantScreenController` sont montés par les deux). L'instance, pas la classe.

## 3. Ce que la racine change pour les lectures existantes

**Fermetures.** La racine **est** l'hôte : aucun chemin de destruction à créer. `UnmountCurrentTenant`
(`:2035-2050`) détruit `MountedTenantGameObject` **et** tous les enfants de `ContentSlot` (`:2047-2049`) ;
l'hôte en est un depuis `:1177`, et il emporte désormais l'arbre de l'écran (c'est l'amendement [J2]).
6 appelants : `:244`, `:275`, `:368`, `:1387`, `:1584`, `:1648`. Chemins : `Depiler()` `:586-600` ·
`Update()` Escape `:620` · `RelireLAccueilApresUneDecisionCo` `:579` · `LieutenantScreenController.cs:1760` ·
reconstruction des slots `:2191`. **Aucun locataire ne détruit son propre hôte** (0 site). Piste orpheline :
la régie la libère seule (`Regie.cs:234`, `Tick` geste (1)). Ni `Detacher` (`:205-208`) ni `DetacherSous`
(`:210`) n'ont d'appelant à écrire.

**Ordre de fratrie.** Les 3 sites qui changent de niveau sont tranchés au §2(f). L'index de l'hôte est figé
au montage (`:1177`), donc **avant** `NouveauPanneauAccueil` (`:1922-1923`) ⇒ les 4 panneaux de ④ restent
cadets **sans dépendre du timing**. Les deux frames de marge (`:973` branche d'échec, `:1093` branche
nominale) restent en place, conservatrices ; elles ne sont plus porteuses (§2(e)).

**Harnais de capture.** Seule la **résolution** de la feuille change (§2(d)) ; le contrôle d'occultation
`:367-390` n'est **pas** déplacé [B4]. Ce qui devient **plus exact** est l'autre filet, celui qui protège
réellement les 4 planches `monter: true` : l'extinction **par différence** (`:243`, `:487-492`, `:609-614`)
et les gardes `{ ecran.transform, racine }` (`:477`) — un écran = **un** hôte, donc éteindre l'hôte masque
l'écran entier. Témoin `AccueilHlCard` (`:441-443`) : posé par le shell, intouché. La branche
`<Feuille>Backdrop` parmi les enfants directs (`:480-484`) devient morte pour F2 ⇒ **TD-1170**.

**Insets et géométrie.** `PublierInsetsDuChrome()` (`:1183`) précède `AddComponent<T>` (**`:1184`** — **[n3]**,
`:1185-1186` sont son commentaire) et publie dans un statique : **rien à déplacer**. L'hôte étiré plein
`ContentSlot` ⇒ `rect` identique. Il ne porte **pas** les insets : `ContentSlot` couvre tout le canvas par
conception (`:1178-1182`), un fond plein écran doit pouvoir s'y étirer sous les barres. Un `RectTransform` nu
ne porte **aucun** `Graphic` ⇒ **aucun raycast nouveau**. `CanvasRacine.Resoudre` (`:24-26`) remonte depuis
une racine toujours sous `ContentSlot` ⇒ même `Canvas`.

## 4. Les cinq questions, tranchées

**(Q-a) cible.** Un `RectTransform` suffit : la régie pose le `CanvasGroup` (`RegieInterne.cs:119-120`) et le
remet à 1 au `Detacher` (`:348`). Comparaison explicite à `null` (`EntreesL1CapturePlayModeTests.cs:104`).

**(Q-b) quota.** `PistesMax = 48` (`MouvementTunables.cs:13`), `CanauxParPisteMax = 6` (`:32`) ; refus ⇒
`Handle.Nul`, compté dans `Regie.Refus`. `ShellEntree` : `pistes: 1`, `Iteration.Fois(1)`, **160 ms**
(`CatalogueHud.cs:184`, `:191-204`). **Aucun handle mémorisé** — la régie fait tout. `HorsChampLibereS = 30 s`
(`:42`) ne mord jamais sur 160 ms.

**(Q-c) 2ᵉ surimpression pendant le fondu de la 1ʳᵉ.** Racine propre ⇒ piste et `CanvasGroup` propres ;
`ValeurEcrite` (`Regie.cs:152-164`) montre un couple (cible, propriété) par occupant ⇒ pas de dispute.
C'est ce que la cible unique interdisait, et pourquoi `AnimerEntreeDeLOnglet` doit `Detacher` (`:1499`).

**(Q-d) entrée sœur ? NON — REUSE.** `Gardes.G4` (`Gardes.cs:98-117`) plafonne à `PistesParEcranMax = 16`
(`MouvementTunables.cs:28`) ; une entrée `"*"` compte sur **chaque** écran ; `P3f`
(`PassagesL1PlayModeTests.cs:401-407`) asserte ① **au plafond, marge 0**, en **relisant** la somme. Une sœur
ferait rougir les deux. La **cible** n'est pas une propriété de l'entrée ⇒ on amende le texte (§2(e)).

**(Q-e) cold-open / F4.** `premierMontageFait` ne suffit pas : `ActivateTab(Tab.Empire)` **puis**
`MonterLAccueil()` (`:944-945`, `:1078-1079`) ⇒ drapeau déjà consommé. Drapeau sœur remis à `false` à `:1693`
⇒ couvre le lancement **et** la relance « Rouvrir le coffre ».

**(Q-f) TD-956.** **Laissé OUVERT.** Pendant 160 ms la racine est à α 0 et reste cliquable : aucun canal
n'écrit `blocksRaycasts` ni `interactable` (`Modele.cs:12`, G8). La 3ᵉ issue (`interactable=false`) est la
bonne mais exige un chemin de restitution qui tienne **sur handle nul**. TD-956 **devient réalisable en une
ligne sur la racine** une fois ce lot vert. **Aucun mot joueur** : table FR/EN sans objet.

## 5. Falsifiables et gardes PlayMode

**Les deux gardes qui ferment la CLASSE** (socle §5 — population **dérivée**, jamais recopiée) :

| # | la garde | l'événement qui la fait rougir | son contrôle positif |
|---|---|---|---|
| **S9** [B2][I1] | **Garde de TEXTE, patron `F0_4c`, portée NOMMÉE.** Balaie `Assets/Scripts`, `Assets/Tests`, `Assets/Editor`, `Tools/*.py` et compte les lignes portant `ContentSlot` **et** l'un des 6 jetons de parenté/fratrie (`.parent` \| `GetParent` \| `GetChild(` \| `childCount` \| `GetSiblingIndex(` \| `IsChildOf(`). L'ensemble **fichier:ligne** doit être **exactement** la liste déclarée. Population mesurée : **40** lignes (5 « parent », 35 « fratrie », 0 en `.py`), toutes classées — 3 requalifiées par ce lot, 37 inchangées. **Elle aurait rougi sur `:222`, `:239` et `:140`.** ⚠️ **Ce qu'elle NE voit PAS, et c'est écrit dans le test** : une ligne qui atteint `ContentSlot` par une **variable** (`CarteVillePlayModeTests.cs:235` → `:237`, le site que le §2(c) durcit). Celui-là est **déclaré nommément** dans la liste de S9 ; la forme générale est consignée en **TD-1211** | toute nouvelle lecture NOMMÉE de `ContentSlot` comme parent ou fratrie directe | **5 `[TestCase]` sur fixtures fabriquées** (jamais sur le dépôt réel, patron `F0_4c:532-538`) : positif `Assert.AreEqual(shell.ContentSlot, x.parent)` ⇒ 1 · positif `ContentSlot.GetChild(0)` ⇒ 1 · négatif `// ContentSlot en prose` ⇒ 0 · négatif `x.parent` sans `ContentSlot` ⇒ 0 · **anti-vacuité** `""` ⇒ 0. Et un 6ᵉ, sur le dépôt : retirer un site de la liste déclarée ⇒ le test rougit en le nommant |
| **S10** [MAJOR-1][I2] | **Garde STRUCTURELLE de production, population DÉRIVÉE.** Énumère par **réflexion** les implémentations d'`IShellTenant` (**30** ; un locataire neuf est couvert sans qu'on touche au test), monte chacune et asserte le contrat : (a) l'hôte est un `RectTransform` dont le `rect` égale celui de `ContentSlot` ; (b) l'hôte est enfant **direct** de `ContentSlot` ; (c) **tout `Graphic` vivant sous `ContentSlot` est sous un hôte `Tenant_*`**, sauf les **5** nœuds posés par le shell — `AccueilHlCard`, `AccueilLaSuite`, `AccueilExceptionQueue` (`AppShell.cs:1872`, `:1895`, `:1902`, `:1909`), `MenuPlus` (`:1394`), `CoffreFerme` (`:1654`) — **liste régénérée par commande**, pas recopiée : `rg -o 'NouveauPanneauAccueil<[A-Za-z]+>\("([A-Za-z]+)"' -r '$1' AppShell.cs | sort -u` + les deux `new GameObject("MenuPlus"\|"CoffreFerme"`, et le test **rougit si la commande rend un nom qu'il ne déclare pas**. ⚠️ **Le repli ne réduit JAMAIS la population** (correction de la v3, qui repliait sur « les 13 » — un `rg` sur le texte source, donc une liste morte) : les **30** sont toujours énumérés et montés ; seuls les locataires qui lèvent sortent du jeu d'assertions, **nommés dans la sortie**, et leur compte est lui-même asserté ≤ un plafond déclaré | un locataire qui rebâtit hors de son hôte — aujourd'hui ou dans six mois | rendre `SetMountParent(ContentSlot)` sur **un** locataire ⇒ ses `Graphic` tombent hors hôte ⇒ (c) rouge en le nommant. **Anti-vacuité** : `Graphic` inspectés > 0, et locataires montés + locataires nommés comme levant = **30** |

**Les falsifiables du mouvement :**

| # | la garde | rougit sur | contrôle positif |
|---|---|---|---|
| **S1** | α de **la racine** = 0 à `t0`, ]0,1;0,99[ à `t0+0,08`, 1 à `t0+0,17`, piste libérée | retour à « pas d'entrée » sur le chemin surimpression | retirer l'appel ⇒ α constant à 1 |
| **S2** | l'écran du dessous ne repart pas de 0 : α `ContentSlot` **et** α de la racine déjà montée restent à 1, **et** `Assert.IsFalse(RegieMouvement.ValeurEcrite(shell.ContentSlot, Alpha, out _))` (reprise de `P3a:304` — un α à 1 n'exclut pas une piste qui écrit 1) | rebrancher le fondu sur `ContentSlot` | viser `ContentSlot` ⇒ l'assertion sur l'écran du dessous rougit |
| **S3** | cold-open **et** relance du coffre : `ValeurEcrite(racineAccueil, Alpha, out _)` = faux | F4 violée | remplacer le drapeau sœur par `premierMontageFait` ⇒ l'Accueil du lancement fond |
| **S4** | **profondeur seule** : `ContentSlot.Find("Tenant_CityMapController").Find("CityMapRoot") != null` (F2) et idem pour un F1 | un locataire qui rebâtit hors de sa racine | `SetMountParent(ContentSlot)` sur un locataire ⇒ `Find` à deux crans rend null |
| **S5** [J4] | **compte seul** : pour un locataire **qui ne fait pas poser de panneau par le shell**, `ContentSlot.childCount` n'augmente que de **1**. Les locataires du scénario sont **nommés** : `CityMapController`, `FiliereScreenController`, `ExceptionDetailController`. **`DashboardController` est exclu et la raison est écrite** **[m2]** : `MonterPanneauxAccueil` ne pose **jamais 4** panneaux — `:1872` (`avecCarte`) et `:1895` (`!avecCarte && !avecFile`) sont deux branches **exclusives** du même nom `AccueilHlCard`, et `:1902` (`AccueilLaSuite`) n'existe que dans le `else` ⇒ **2** panneaux (`avecCarte`), **2** (`!avecCarte && avecFile`), **3** (ni l'un ni l'autre), soit **+3 ou +4** avec l'hôte, jamais +5 — le §7 Deviations le dit déjà | un locataire qui pose un frère de son hôte | idem S4 ⇒ +2 au lieu de +1 |
| **S6** [J5] | **refus de quota** : saturer jusqu'au refus (patron `P3e:372-398`, quota **relu**), monter ⇒ `Regie.Refus` croît de **1** (la **valeur d'une clé présente**), et `Assert.IsNull(racine.GetComponent<CanvasGroup>(), "refus ⇒ la régie n'a rien posé : il n'y a pas d'α à 0 à restituer")` — **absence assertée DÉLIBÉRÉMENT, et sa raison écrite**, parce que sur refus il n'existe aucune clé α à lire (§5-(5) : la v2 écrivait « α racine = 1 », qui n'est pas une valeur mais une absence déguisée) | un écran bloqué à α 0 sur refus | forcer l'attache à réussir ⇒ un `CanvasGroup` à α 0 apparaît ⇒ l'assertion rougit, et nomme l'objet |
| **S7** | fermée pendant le fondu : monter, ticker à mi-course, `Depiler()`, ticker ⇒ `PistesVivantes` revenu au niveau d'avant, aucune exception | fuite de piste sur cible détruite | retirer la frame de `Tick` après `Depiler` ⇒ le compte ne redescend pas (contrôle de l'instrument) |
| **S8** [B1] | le harnais résout `LieutenantSheet` **sous l'hôte** et `AccueilHlCard` **en frère**, dans la **même** itération | une résolution qui ne regarde qu'un côté | supprimer la branche « enfants de l'hôte » ⇒ cas 1 rouge ; supprimer « frères » ⇒ cas 2 rouge |
| **S11** [B4][BLOCKING-1] | **le contrôle d'occultation mord encore, là où il mord** : sur `planche_l_accueil` — le **seul** des 5 sites où il n'est pas court-circuité (table du §2(d)) — retirer `AccueilExceptionQueue` de `freresAttendusAuDessus` (`PlancheEcransManquants:122`) ⇒ `echecs` **DOIT** contenir le message « frère(s) NON DÉCLARÉ(S) » de `:384-386`, **en le nommant**. **Monde réel, aucun frère injecté** (la v3 en fabriquait un, ce qui créait la condition `rang != childCount-1` que les planches réelles n'ont pas — socle §5-(2)) ; la condition est réelle parce qu'`AccueilHlCard` (`:1872`/`:1895`) naît **avant** `AccueilExceptionQueue` (`:1909`), et l'occultant porte ≥ 4 `Graphic` quelle que soit la donnée | le contrôle d'occultation devenu inerte sur son dernier site vivant | **la moitié inverse, DÉCONFONDUE** : nom remis ⇒ on asserte **l'ABSENCE de ce message précis** dans `echecs`, **jamais** « la planche est verte » — sinon un rouge de `EchelleDuChromeOuEchoue` (`:574`) la rendrait illisible (socle §5-(4), témoin non inerte). Et S11 ne se lit **qu'après** `[CHROME-CAPITALE]` |
| **S12** [J3] | **le correctif de production de `DistrictInteriorScreenController.cs:307`** : ouvrir une surimpression par-dessus un district, déclencher un `Render()` du district, asserter que l'hôte de la surimpression est **toujours** le dernier enfant de `ContentSlot` | la réapparition du comportement d'aujourd'hui (un re-rendu de district repasse au-dessus) | porter `:307` sur l'hôte du district ⇒ le district repasse devant ⇒ S12 rouge |

**Les huit questions du §5 du socle.** (1) **Événement** : un montage ; classe assertée = l'**alpha rendu**
d'un `CanvasGroup` (`float`) pour S1-S3, la **structure** (parenté, rect, `Graphic`) pour S4-S5, S9-S12.
(2) **Monde dégénéré** : « la racine n'a aucune encre » rendrait S1 vraie sans rien montrer ⇒ S1 porte
`Assert.Greater(racine.GetComponentsInChildren<Graphic>(true).Length, 0)` (`P3b:321`) ; S10 porte la même
anti-vacuité sur sa population. (3) **Effet** : α lu sur le `CanvasGroup` réel après `Tick`, jamais la durée.
(4) **Contrôle positif** : un par garde, colonne 4 ; **cible inerte** : S2 lit l'écran du dessous.
(5) **Valeur d'une clé présente** : α = 0 puis 1 ; la seule **absence** assertée est celle de S6, **nommée
comme telle** avec sa raison. (6) **Dimensionné** : `HorlogeFigee` (`P3b:311-330`), 3 instants nommés.
(7) **Lignes actives** : S4/S5 ne mordent que sur les locataires du scénario, **nommés** ; S9 ne mord que
sur les lignes non commentées. (8) **Même clé** : les deux comptes de S5 portent sur `ContentSlot.childCount`,
même objet, même frame après `Canvas.ForceUpdateCanvases()`.

**Gardes existantes.**
- **`P3a` (`PassagesL1PlayModeTests.cs:292-307`) : ÉTENDUE, pas remplacée.** Elle lit `EntreeOngletPourTest`,
  le handle de **l'onglet** (`AppShell.cs:1495-1496`) ; la sœur du §2(a).5 ne l'écrit jamais ⇒ ses trois
  assertions **resteraient vertes**. La règle §5 du socle ne s'applique donc pas. Ce qui tombe est son
  **message** (`:303`) et sa **portée** ⇒ message paraphrasé, deux assertions ajoutées sur la racine de la
  surimpression. `:304` et `:305` restent **mot pour mot**.
- **`F0_4c` (`:545-567`)** : son motif `"tenant.SetMountParent(ContentSlot)"` (`:511`) tomberait à **0**, et
  le test dit lui-même qu'un 0 signale « le motif est devenu FAUX ». Propriété protégée : **un seul corps de
  montage** ⇒ motif recentré en `"tenant.SetMountParent("`, toujours qualifié par son receveur, et ses
  **quatre** `[TestCase]` (`:532-538`) recopiés dessus.
- **Inchangées** : `F0_4a` (`IsChildOf`, récursif), `CoffrePlayModeTests.cs:66`,
  `LocataireBatitDansLeSlotPlayModeTests` (remonte-ancêtres récursif, devient **plus vraie**),
  `ShellSurimpressionAcquisitionPlayModeTests`, `MouvementsGardes*`, `PhotoSansEntreeAttribute` (sous
  `Reduit`, durée 0 ⇒ α jamais < 1 : elle couvre les surimpressions **sans modification**).

## 6. Statiques à cocher avant APPROVED de lot (V14 — aucun E2E, aucun PlayMode par lot)

- `python3 Tools/typecheck-hors-porte.py --tout` puis `--frais` sur `Shell`, `ShellContracts`, `CityMap`,
  `Operational`, `Tests.PlayMode`, dans cet ordre.
- `--controle` sur `AppShell.cs`, `PassagesL1PlayModeTests.cs`, `CaptureSousShell.cs` : une faute injectée
  qui DOIT rougir. Non optionnel.
- **Recomptes, commandes reproductibles, sorties collées avant/après** :

```
rg -n '\.parent\b|GetParent' Assets/Scripts Assets/Tests Assets/Editor --glob '*.cs' | rg -c 'ContentSlot'
      → 5 avant · 5 après (2 SAUF + 3 requalifiées)
rg -n '\.parent\b|GetParent|GetChild\(|childCount|GetSiblingIndex\(|IsChildOf\(' \
   Assets/Scripts Assets/Tests Assets/Editor --glob '*.cs' | rg -c 'ContentSlot'
      → 40 avant · 40 après  [I1] — c'est de CE compte que S9 fait une garde (5 « parent » + 35 « fratrie »)
rg -n '\.parent\b|GetParent|GetChild\(|childCount|GetSiblingIndex\(|IsChildOf\(' Tools --glob '*.py' | rg -c 'ContentSlot'
      → 0 · 0   (commande SÉPARÉE : un rg qui reçoit un pipe ET des chemins ignore stdin — [m3])
rg -o 'ContentSlot\??\.Find\(' Assets/ | wc -l                    → 13 avant · 13 après (4 directs + 9 à deux crans,
                                                                      dont 1 vacueuse assumée, AppShell…:241 — [m1])
rg -c 'DIRECT child of ContentSlot' Assets/ --glob '*.cs'         →  3 avant ·  0 après  [J1]
rg -o 'nomFeuille:' Assets/Tests | wc -l                          →  6 avant ·  6 après  [n1] (5 appelants + 1 passe-plat)
rg -o '^\s+transform\.SetParent\(' Assets/Scripts | wc -l         →  3 avant ·  3 après (gardés)
rg -o 'tenant\.SetMountParent\(' Assets/Scripts/Shell/AppShell.cs | wc -l   → 1 · 1
rg -o 'lister-parties-propres' Assets Tools --glob '!Tools/anim-l1/td-955-*' | wc -l   → 0 · 0   [n2]
rg -o --no-filename 'MonterLocataireEnSurimpression<([A-Za-z0-9_.]+)>' -r '$1' Assets/Scripts \
   --glob '*.cs' | sed 's/.*\.//' | grep -v '^T$' | sort -u | wc -l        → 13 · 13   [n6]
rg -o 'NouveauPanneauAccueil<[A-Za-z]+>\("([A-Za-z]+)"' -r '$1' Assets/Scripts/Shell/AppShell.cs | sort -u
      → 3 noms · 3 noms  [I2] — + MenuPlus (:1394) et CoffreFerme (:1654) = les 5 nœuds du shell que S10 déclare
CatalogueHud.Entrees (:240-245)                                   → 15 · 15
```

Le « 54 candidats » de la v2 est **retiré** : il n'était pas reproductible (unité de comptage non définie).
Ce que le §6 coche désormais est la **commande qui voit la classe**, et S9 l'exécute en garde.
- Aucune valeur semée ni comparée contre un `CHECK` ou un enum de migration : **ce lot est client pur**.

## 7. Deviations, dette, NON MESURÉ

**Deviations.** Les deux frames de marge (`AppShell.cs:973`, `:1093`) ne sont **pas** retirées bien que la
racine les rende non porteuses : on ne retire pas un dispositif dans le lot qui le rend inutile. · Les 4
panneaux de ④ restent enfants directs de `ContentSlot` : les reparenter serait neutre en géométrie mais
ferait bouger `AccueilCanonPlayModeTests` et le témoin `CaptureSousShell.cs:441-443` pour **zéro gain
visible** — à l'Accueil rouvert, ils arrivent après un aller-retour `session/open` (`:546-560`), donc après
les 160 ms. C'est aussi ce qui oblige S5 à exclure `DashboardController` **[J4]**.

**Dette — provenance.** Plage de f2 :
`~/project/mafia-clean-city/scratchpad/relance-fraiche/HANDOFF-SPECS-2.md:23`, § *Règles communes* (`:16`),
« Plages FIXES (V10, jamais de « max + 1 ») : dettes TD-1170/1189 » ; sous-plage **TD-1170..1179** attribuée
par l'orchestrateur. Ancre **relue et confirmée exacte** par la revue ⊥ n°2.
**TD-1210 et TD-1211** ne sont **pas** dans cette plage : 1173..1179 appartient à la spec des ticks
(collision V10 relevée le 12/11). Ils sont pris dans la plage **TD-1210..1229**, attribuée par **f2 le 12/11
à SPECS-2**.
**Je n'écris rien dans les registres.** Lignes à ajouter par le fusionneur dans `dettes-client2.md`, après TD-956 :

- **TD-1170** — `CaptureSousShell.cs:480-484` : la recherche de `<Feuille>Backdrop` parmi les enfants
  **directs** de `ContentSlot` devient morte pour les 11 F2 (le voile vit sous la racine, déjà gardé par
  elle). *Se ferme* en retirant la branche ou en la descendant d'un cran.
- **TD-1171** — l'hôte reste nommé `Tenant_<T>` : les 9 sites requalifiés du §2(c) **recopient ce nom**.
  Un renommage les casserait en silence. *Se ferme* par `AppShell.PrefixeHoteLocataire` ou une garde du nom.
- **TD-1172** — la limite d'`AppShell.cs:480-483` voit sa **précondition remplie** ; le dépilage fin des
  surimpressions imbriquées reste hors périmètre (`Depiler`, `remonterLaRacine`, `surimpressionsALaRacine`).
- **TD-1210** [B4] — le contrôle d'occultation de `CaptureSousShell.cs:367-390` est **inerte sur les 4 planches
  `monter: true`**, avant comme après ce lot : les écrans s'accumulent et ne sont que désactivés (`:604-615`),
  donc l'écran capturé est toujours le **dernier** enfant ⇒ court-circuit à `:370`. Son seul site vivant est
  `planche_l_accueil` (S11 le prouve). *Se ferme* en remontant la chaîne du nœud visible jusqu'à `ContentSlot`
  (un niveau par cran) au lieu d'un seul rang. **Pré-existant : ni créé ni réparé par ce lot.**
- **TD-1211** [I1] — S9 ne voit que les lignes qui **nomment** `ContentSlot` (40). La forme « variable »
  (`carte.transform.parent` puis fratrie) lui échappe ; la seule instance connue (`CarteVillePlayModeTests.cs:235`)
  est déclarée nommément dans S9. *Se ferme* par une garde de flot (remonte-au-parent + balayage de fratrie dans
  la même méthode), qui n'est pas écrivable en balayage littéral — donc hors de ce lot.

**NON MESURÉ.**
1. `Transform.SetParent(self)` — la garde du §2(b) rend le cas **inatteignable** ; elle ne le tranche pas.
2. Récursivité de `Transform.IsChildOf` — sémantique Unity lue en doc, pas exercée ; S4 asserte la
   profondeur explicitement plutôt que de s'y fier.
3. Les 10 F3 comptent sur une conversion implicite du `Transform` ; donner le `RectTransform` au point de
   passage ne peut que **supprimer** cette dépendance, mais aucun run ne l'a montré.
4. **Le seul doute dû** : S10 monte 30 locataires par réflexion ; **je ne sais pas combien lèvent sans jeton
   ni réseau**, ni si le temps de montage tient dans un test PlayMode. **[I2] Le repli de la v3 (« se replier sur
   les 13 ») est RETIRÉ** : il remplaçait une population dérivée au runtime par un `rg` sur le texte source, donc
   une liste morte — c'était détruire la seule propriété pour laquelle S10 existe. Le dispositif énumère **toujours
   les 30** et **rapporte** chaque locataire qui lève au lieu de le sauter (§5-(4)) ; seul le jeu d'**assertions**
   se réduit, et son plafond est lui-même asserté. Le trou est visible et non
   masqué, et la population reste **30** quoi qu'il arrive — à trancher **par le run du coder**, pas par
   une estimation d'ici.
5. ~~Conflit avec `lot/client1-couts-30-v15`~~ — **FERMÉ** (revue n°1, 4 commandes ; non rejouées par la
   revue n°2, qui le signale sans s'y fonder). Reste le décalage de lignes, traité au §2(h).
6. ~~Provenance de la plage~~ — **FERMÉ** par la revue ⊥ n°2, qui a relu l'ancre.

**Conflit avec le canon** : aucun. F4 (pas d'animation au cold-open ; `global_conventions_core.md:126`,
**relayé** par `catalogue-mouvements.md:80` — le canon n'est pas dans cet arbre, non relu ici) est honorée
par `premiereSurimpressionFaite`, et son relais est amendé au §2(e) parce que **deux** montages sont
désormais exclus. R2.3 est honorée par le REUSE de `ShellEntreeDureeS` (`CatalogueHud.cs:184`).
