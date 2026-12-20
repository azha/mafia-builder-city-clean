# REVUE ⊥ n°2 — TD-955 `shell.entree` sur les surimpressions

Cible : `Tools/anim-l1/td-955-surimpression-entree/DESIGN.md` @ **142408d4** (377 lignes, v2),
branche `design/td-955-surimpression-entree`, worktree `~/project/mafia-unity-design-surimpression`,
base `c70d6040`. Relecteur ⊥ **neuf** : je n'ai écrit ni le design ni la revue n°1, et je n'ai pas
lu la revue n°1 avant d'avoir refait ses mesures moi-même.
**Aucun test joué** (ni Unity, ni E2E, ni PlayMode) : lecture de corps + commandes statiques,
toutes lancées depuis ce worktree.

## VERDICT : **NOT_APPROVED** — 2 BLOCKING, 5 MAJOR, 6 MINOR.

Les 10 findings de la revue n°1 sont **9 fermés / 1 partiellement fermé** (M2 : 1 des 6 sites
nommés a été remplacé par un autre, pas ajouté). Les deux BLOCKING sont neufs, et ce sont deux
**récidives de la même classe que B1** : le design a réparé l'**instance** que la revue n°1 lui a
nommée, il n'a pas réparé le **motif de balayage** qui l'avait rendue invisible — ce motif est
toujours aveugle à 86 occurrences sur 187 dans `Assets/Tests`, et deux d'entre elles sont ROUGES.

---

## 0. Le motif qui porte les deux BLOCKING, mesuré

Le §2(c) annonce « **Balayage complet**, 6 formulations × 4 arbres » et donne une table de comptes.
**Les 24 comptes de cette table sont exacts** — je les ai refaits :

```
$ for pat in 'transform\.parent' '\.parent\.Find\(' 'GetChild\(' 'childCount' \
             'GetSiblingIndex\(' 'IsChildOf\('; do
    for d in Assets/Scripts Assets/Tests Assets/Editor; do
      rg -o --no-filename "$pat" "$d" | wc -l ; done
    rg -o --no-filename "$pat" Tools --glob '*.py' | wc -l ; done

transform\.parent             24     101       0       1
\.parent\.Find\(               0       2       0       0
GetChild\(                    54      49       0       0
childCount                    62      84       0       0
GetSiblingIndex\(              4      98       0       0
IsChildOf\(                    4      19       0       0
```
(et `ls Assets/Tests/` ⇒ `PlayMode` + `PlayMode.meta` seuls : « il n'existe pas d'EditMode » est
vrai.)

**Mais le motif « parent » du jeu est `transform\.parent`, et la classe se formule aussi sur une
VARIABLE** (§4.2 : durcir le motif quand il rend le résultat espéré) :

```
$ for d in Assets/Scripts Assets/Tests Assets/Editor; do
    echo -n "$d  .parent="; rg -o --no-filename '\.parent\b' "$d" | wc -l
    echo -n "   transform.parent="; rg -o --no-filename 'transform\.parent' "$d" | wc -l; done
Assets/Scripts   .parent=31   transform.parent=24      → 7 invisibles
Assets/Tests     .parent=187  transform.parent=101     → 86 invisibles
Assets/Editor    .parent=0    transform.parent=0
```

**93 occurrences hors du motif du design.** Et c'est exactement là que vit l'instance que le design
a, elle, trouvée : son propre ROUGE 2 (`AppShellPlayModeTests.cs:239`) s'écrit
`lieutenantBackdrop.parent`, et **n'est pas matché par `transform\.parent`**. Le design l'a trouvé
en lisant autour de `:236` parce que la revue n°1 l'y avait conduit — pas par son balayage. Le
balayage est donc **déclaré complet et ne l'est pas**, et c'est la prémisse qui porte le §6
(« 54 / 54 / 0 / 0 ») et le compte « 12 sites à toucher ».

Deux autres formulations d'**énumération d'enfants directs** manquent aussi au jeu (ni `GetChild(`
ni `childCount`) :

```
$ rg -o --no-filename 'foreach\s*\(\s*(Rect)?Transform\s+\w+\s+in\s+' Assets/Tests | wc -l   → 77
$ rg -o --no-filename 'Cast<(Rect)?Transform>\(\)' Assets/Tests | wc -l                       → 15
```

Croisement refait (parent **ET** fratrie, fenêtre 8 lignes, commentaires exclus ; script
`croise.py`, un candidat = un hit « parent » ayant une fratrie à ±8 lignes) :

```
DESIGN (6 motifs)  : 18 candidats, 12 fichiers
DURCI  (10 motifs) : 53 candidats, 27 fichiers
⇒ 35 candidats que le jeu du design NE VOIT PAS
```

⚠️ **Le « 54 candidats » du design n'est pas reproductible** : le §2(c) et le §6 le donnent sans la
commande qui le produit, et l'unité de comptage (un hit ? une paire ? un site ?) n'est pas définie.
Mes 18/53 ne le réfutent donc pas — ils établissent seulement que **le jeu de motifs**, lui, laisse
35 candidats dehors. Les sommes internes, elles, tombent juste : 44 + 6 + 1 = 51, et
51 + 2 + 1 = 54.

---

## 1. BLOCKING

### B2 — « asserter le PARENT EFFECTIF d'une partie du locataire » est une CLASSE de 3 instances ; le design en nomme 1. Deux assertions PlayMode deviennent FAUSSES, hors des 12 sites annoncés

**CLASSE** : *une assertion qui compare le `.parent` d'un objet construit par un locataire à
`shell.ContentSlot`*. Elle n'est ni un `ContentSlot.Find(`, ni un `transform.parent` : **invisible
aux deux recomptes du §6 et au typecheck**, exactement comme B1.

**LE COMPTE DE LA CLASSE SUR TOUTE LA POPULATION** — la seule commande qui la voit :

```
$ rg -n '\.parent\b' Assets/Tests Assets/Scripts Assets/Editor | rg 'ContentSlot'
Assets/Tests/PlayMode/AppShellPlayModeTests.cs:222:            Assert.AreEqual(shell.ContentSlot, cityMapRoot.parent,
Assets/Tests/PlayMode/AppShellPlayModeTests.cs:239:            Assert.AreEqual(shell.ContentSlot, lieutenantBackdrop.parent, "the Org tenant's effective parent IS ContentSlot");
Assets/Tests/PlayMode/DistrictInteriorDioramaPlayModeTests.cs:140:            Assert.AreEqual(shell.ContentSlot, dioramaRoot.parent, "the diorama's effective parent IS ContentSlot");
Assets/Tests/PlayMode/LocataireBatitDansLeSlotPlayModeTests.cs:204:                    if (t != null && t.parent == shell.ContentSlot) UnityEngine.Object.Destroy(t.gameObject);
Assets/Tests/PlayMode/RetourGpLotBPlayModeTests.cs:765:            shell.ContentSlot.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == "Pied" && t.parent != null && t.parent.name == "ZoneLibre");
```

**3 assertions, 3 ROUGES ; le design n'en nomme qu'une (`:239`, son « ROUGE 2 »).**

**Instance non nommée n°1 — `AppShellPlayModeTests.cs:219-224`** (corps lu) :

```csharp
Transform cityMapRoot = shell.ContentSlot.Find("CityMapRoot");                       // :219
Assert.IsNotNull(cityMapRoot,
    "the Empire tenant's OWN named object ('CityMapRoot', CityMapController.BuildLayout) exists as a DIRECT child of ContentSlot");
Assert.AreEqual(shell.ContentSlot, cityMapRoot.parent,                               // :222  ← ROUGE
    "the tenant's effective parent IS ContentSlot — not merely 'ContentSlot has some child' (which the host itself would already satisfy)");
Assert.AreNotEqual(shell.ShellCanvas.transform, cityMapRoot.parent,                  // :223  (reste vrai)
    "and NOT the Canvas root — the exact degenerate case an unset mountParent would produce");
```
`CityMapController` est **F2** (il figure dans les 7 du §2(g)). Après le lot, `CityMapRoot` naît sous
l'hôte ⇒ `cityMapRoot.parent` **est l'hôte**, pas `ContentSlot`. Le §2(c) requalifie bien `:219` en
`ContentSlot.Find("Tenant_CityMapController")?.Find("CityMapRoot")` — et **c'est précisément cette
requalification qui fait vivre `cityMapRoot` jusqu'à `:222`, qui échoue alors.**

**Instance non nommée n°2 — `DistrictInteriorDioramaPlayModeTests.cs:137-141`** (corps lu) :

```csharp
Transform dioramaRoot = shell.ContentSlot.Find("DistrictInteriorRoot");              // :137  ← requalifié par le design
Assert.IsNotNull(dioramaRoot,
    "the diorama's OWN named root ('DistrictInteriorRoot') exists as a DIRECT child of ContentSlot");
Assert.AreEqual(shell.ContentSlot, dioramaRoot.parent, "the diorama's effective parent IS ContentSlot");   // :140  ← ROUGE
Assert.AreNotEqual(shell.ShellCanvas.transform, dioramaRoot.parent, "and NOT the Canvas root");            // :141  (reste vrai)
```
Famille vérifiée dans le corps, pas déduite :

```
$ rg -n 'mountParent' Assets/Scripts/CityMap/DistrictInteriorScreenController.cs
183:        private Transform mountParent;
188:        public void SetMountParent(Transform parent) => mountParent = parent;
1822:            Transform parent = mountParent != null ? mountParent : canvas.transform; // W3.U1 D2
1824:            GameObject rootGo = NewUI("DistrictInteriorRoot", parent);
```
⇒ **F2**. Après le lot, `DistrictInteriorRoot` naît sous l'hôte ⇒ `:140` est FAUX.

**Pourquoi BLOCKING et pas MAJOR.** Le code écrit d'après ce design **serait faux**, au sens strict :
- le §2(c) conclut « **Total des sites de test à toucher : 9 (`Find`) + 2 (B1) + 1 (vacuité) = 12**,
  dans 10 fichiers » — il en manque **2**, dans **2 fichiers déjà touchés** (le coder les ouvre pour
  `:219` et `:137` et repart sans voir `:222` / `:140`, qui sont 3 lignes plus bas) ;
- le §6 coche `rg -o 'ContentSlot\??\.Find\(' Assets/ | wc -l` = 13 → 4 + 9 (exact, je l'ai refait :
  **13**) et « le croisement parent×fratrie = 54 → 54 / 54 / 0 / 0 ». **Aucun des deux ne peut voir
  `:222` ni `:140`**, et `typecheck-hors-porte.py` non plus : la case statique de V14 sortirait
  **VERTE avec deux assertions PlayMode fausses derrière**. C'est mot pour mot le mécanisme que la
  revue n°1 a payé.

**Ce qu'il manque au design** (je ne corrige pas) : (a) porter `AppShellPlayModeTests.cs:222` et
`DistrictInteriorDioramaPlayModeTests.cs:140` dans l'inventaire, et dire ce qu'ils assertent après
le lot — le même « à un cran de plus » qu'il écrit déjà pour `:239` ; (b) **remplacer le motif de
balayage** `transform\.parent` par `\.parent\b` (93 occurrences de plus) et ajouter les deux
formulations d'énumération d'enfants directs (`foreach (Transform x in <parent>)`, `Cast<Transform>()`)
— sans quoi le §6 continue de cocher une population qui n'est pas la classe ; (c) **mettre dans le §6
une commande reproductible** pour le croisement, ou retirer le chiffre : un recompte « avant/après »
qu'on ne peut pas relancer n'est pas une case statique.

**Classe voisine, à traiter au même endroit** (ce sont des messages, donc M2, pas des rouges) : les
trois `Assert.IsNotNull(...)` qui portent `"exists as a DIRECT child of ContentSlot"`
(`AppShellPlayModeTests.cs:220-221`, `:237-238`, `DistrictInteriorDioramaPlayModeTests.cs:138-139`)
deviennent mensongers aux mêmes endroits.

### B3 — le remède du §2(c) ÉTEINT la garde d'occultation de `CaptureSousShell` pour les 4 planches `nomFeuille`, et le §3 affirme l'inverse

Le §3 écrit : « Le reste tient : … **contrôle des frères au-dessus (`:368-390`)** — tous **plus
exacts** avec un hôte par écran. » C'est faux, et c'est le remède du §2(c) lui-même qui le rend faux.

**Le mécanisme, lu dans le corps.** `CaptureSousShell.cs:292-317` réassigne la racine :

```csharp
Transform racineT = ecran.transform;        // :292
if (!string.IsNullOrEmpty(nomFeuille)) { … racineT = feuille; }   // :316
```
puis, 50 lignes plus bas, la garde d'occultation lit **le parent de cette racine réassignée** :

```csharp
var attendus = new HashSet<string>(freresAttendusAuDessus ?? new string[0]);   // :367
Transform parent = racine.parent;                                             // :368
int rang = racine.GetSiblingIndex();                                          // :369
if (parent != null && rang != parent.childCount - 1)                          // :370
{   … for (int k = rang + 1; k < parent.childCount; k++) …                    // :374
        echecs.Add($"{nom} : la racine visible « {racine.name} » est frère {rang} sur …
                    {nbInattendus} frère(s) NON DÉCLARÉ(S) se dessinent par dessus :{inattendus}");
        yield break; }
```

- **Aujourd'hui**, pour un écran `nomFeuille` (F2) : `racine` = la feuille, **frère de l'hôte sous
  `ContentSlot`** ⇒ `parent` = `ContentSlot` ⇒ la garde voit tout ce que `ContentSlot` porte
  au-dessus (panneaux de ④, `MenuPlus`, coffre…). C'est sa raison d'être, écrite à `:360-366`.
- **Après le lot + remède** : la feuille devient **enfant de l'hôte** ⇒ `parent` = **l'hôte** ⇒ la
  garde ne regarde plus que l'intérieur de l'hôte. Pour `LieutenantScreenController`, l'hôte porte
  `LieutenantBackdrop` (`:1299`) puis `LieutenantSheet` (`:1304`) : la feuille est **le dernier
  enfant**, donc `rang == parent.childCount - 1` et **la garde se court-circuite entièrement à
  `:370`**. Elle n'échantillonne plus rien, et elle reste verte.

**Population de la classe** : les 4 sites `nomFeuille` qui rougissent au titre de B1 sont exactement
les 4 qui perdent leur garde d'occultation — `PlancheEcransCapturePlayModeTests.cs:207`,
`PlancheEditeurDeReglesCapturePlayModeTests.cs:136`, `PlancheEcransManquantsCapturePlayModeTests.cs:127`
et `:176`. Le 5ᵉ (`:121`, `AccueilHlCard`, posé par le shell) garde la sienne.

**Pourquoi BLOCKING.** (1) C'est un défaut **dans le correctif proposé**, pas dans le périmètre
alentour : le seul mécanisme neuf de la v2 (résolution à deux côtés) est ce qui éteint la garde.
(2) Le design **asserte le contraire** (« plus exacts »), donc un coder qui le suit ne touchera pas
`:368-390` et n'aura aucun signal. (3) C'est la classe « VERT MAIS VACUEUX » que le design
lui-même traite comme devant être durcie trois paragraphes plus haut (`CarteVillePlayModeTests.cs:237-245`) :
la même règle doit s'appliquer à son propre remède, ou être désappliquée pour une raison écrite.
(4) S8 ne la rattrape pas (cf. MAJOR-1).

**Ce qu'il manque** : dire si le contrôle d'occultation reste sur `ecran.transform` (l'hôte, dont le
parent demeure `ContentSlot`) pendant que la **mesure de pixels** se fait sur la feuille — les deux
grandeurs ne sont plus portées par le même nœud après ce lot, et `:368` suppose qu'elles le sont.

---

## 2. MAJOR

### MAJOR-1 — S8 asserte DEUX INSTANCES, pas la classe que B1 a révélée ; aucune garde du lot ne voit la classe

S8 est écrite : « appelle la résolution de `CaptureSousShell` sur `LieutenantScreenController` …
`nomFeuille: "LieutenantSheet"` ⇒ trouvée, et `IsChildOf(hôte)` ; **et** sur `AccueilHlCard` ⇒
trouvée **en frère**. » Ce sont les deux **branches du site réparé** — c'est la bonne garde pour
`CaptureSousShell`, et elle est bien formée (deux contrôles positifs symétriques, colonne 4).

Mais la CLASSE que B1 a nommée est « *une lecture d'enfants directs de `ContentSlot` obtenue sans
jamais écrire le nom `ContentSlot`* ». S8 ne la voit pas : elle ne mordrait sur aucun des trois
sites de B2, ni sur les 35 candidats hors motif. Socle §5 : « défaut qui revient sous des formes
voisines ⇒ garde **STRUCTURELLE** ». Ce défaut est **revenu** (B1 puis B2), par trois formulations
différentes de la même propriété. Ce que le lot ne porte pas et qui le fermerait : une garde de
**texte** sur `Assets/Tests`, du même patron que `F0_4c` (balayage littéral, `[TestCase]` positifs
et négatifs, anti-vacuité) — « aucun fichier de test ne compare un `.parent` à `ContentSlot` hors
des N sites déclarés ». Elle est écrivable sans runtime et elle, elle rougirait sur `:222`, `:239`
et `:140`.

### MAJOR-2 — M2 n'est pas fermée : le site le plus porteur des 6 a été REMPLACÉ, pas amendé

La revue n°1 nommait 6 énoncés devenus faux, dont le **n°3** :
`AppShell.cs:2039-2042`, la docstring d'`UnmountCurrentTenant`. Corps lu :

```csharp
private void UnmountCurrentTenant()                                               // :2035
{
    // Two DISTINCT things to tear down: (a) the host GameObject carrying the tenant's
    // MonoBehaviour …, and (b) whatever UI that tenant's BuildLayout() actually parented
    // INTO ContentSlot (a SEPARATE set of GameObjects — the host itself carries no visual
    // children; every controller creates fresh UI objects and parents them to the injected
    // `root`). …
```
Le §2(e) de la v2 annonce « **6 sites**, tous lus » et donne une table de 6 lignes :
`CatalogueHud.cs:189-190`, `CatalogueHud.cs:192`, `AppShell.cs:481`, `AppShell.cs:964-966`,
`AppShell.cs:1091-1092`, `catalogue-mouvements.md:80`. **`AppShell.cs:2039-2042` n'y est pas** : il
a été remplacé par `CatalogueHud.cs:192`, que la v1 amendait **déjà** (la revue n°1 le dit : « Le
design n'amende que `:192` »). Le compte 6 est conservé, la population a changé.

```
$ grep -n '2039\|2035\|UnmountCurrentTenant' Tools/anim-l1/td-955-surimpression-entree/DESIGN.md
207:`UnmountCurrentTenant` (`:2035-2050`) détruit `MountedTenantGameObject` **et** tous les enfants de `ContentSlot`
```
⇒ le design **cite ce bloc au §3** pour fonder « aucun chemin de destruction à créer » (ce qui est
juste), et **laisse sa docstring dire le contraire de ce que le lot installe**. C'est la doc du seul
chemin de destruction, et elle devient fausse pour les 11 F2. V17 s'applique telle quelle.

**Deux autres énoncés de la même classe, non nommés** (donc la population n'est pas close à 7 non
plus) :
- `DistrictInteriorScreenController.cs:299-306` : « `root` … **parenté directement sous ContentSlot**
  — le host de ce contrôleur … **ne porte aucun visuel** » et « `MonterLocataireEnSurimpression<T>`
  empile d'AUTRES locataires **comme simples frères sous ContentSlot** ». Les trois propositions
  tombent ou changent de sens, et elles justifient le `root.SetAsLastSibling()` de `:307` (cf. MAJOR-3).
- `AppShellPlayModeTests.cs:212-218` : le commentaire qui fonde l'assertion `:222` (« asserter le
  PARENT EFFECTIF d'un objet NOMMÉ que le locataire construit lui-même … ça échoue réellement si
  `mountParent` est nul ») — même classe, même fichier que B2.

### MAJOR-3 — « les `SetAsLastSibling` internes d'un F2 deviennent des no-ops » : aucun compte, aucun site, et une garde STRUCTURELLE neutralisée sans remplacement

§3, *Ordre de fratrie* : « `JournalScreenController.cs:213` et les 9 `SetAsLastSibling` de F1 portent
sur l'**hôte** : inchangés. **Les `SetAsLastSibling` internes d'un F2 deviennent des no-ops dans
leur propre racine.** » — une phrase **DÉDUITE**, sans compte, sans site nommé, sur une population
que le design n'a pas énumérée. Mesure :

```
$ rg -o --no-filename 'SetAsLastSibling\(\)' Assets/Scripts | wc -l      → 60
$ for f in $(rg -ln 'mountParent != null \? mountParent' Assets/Scripts); do rg -n 'SetAsLastSibling\(\)' $f; done
Assets/Scripts/Operational/Reputation/ReputationScreenController.cs:1357:   reflet.transform.SetAsLastSibling();       (interne, inchangé)
Assets/Scripts/Operational/Lieutenant/LieutenantScreenController.cs:390:    if (transform.parent != null) transform.SetAsLastSibling();   (sur l'HÔTE, inchangé)
Assets/Scripts/Operational/Lieutenant/LieutenantScreenController.cs:1288:   transform.SetAsLastSibling();                (sur l'HÔTE, inchangé)
Assets/Scripts/CityMap/CityMapController.cs:449:                           rootRt.SetAsLastSibling();                 ← devient no-op
Assets/Scripts/CityMap/CityMapController.cs:1027:                          dp.SetAsLastSibling();                     ← devient no-op
Assets/Scripts/CityMap/DistrictInteriorScreenController.cs:307:            root.SetAsLastSibling();                   ← devient no-op, À CHAQUE Render()
Assets/Scripts/CityMap/DistrictInteriorScreenController.cs:338/881/883:                                               (internes, inchangés)
```
⇒ **3 sites** changent de portée, et les trois se déclarent **gardes structurelles** dans le code :

- `CityMapController.cs:1022-1027` : « même **garde structurelle** que CityMapRoot ci-dessus : ce
  panneau doit toujours rendre AU-DESSUS de la carte … posé explicitement pour ne plus dépendre de
  cet ordre d'appel ». Après le lot, elle ne protège plus que **dans l'hôte** — la propriété
  survit (DetailPanel reste créé après CityMapRoot, même parent), mais la garde a changé de niveau
  sans que personne l'ait écrit.
- `DistrictInteriorScreenController.cs:294-307` : celui-ci est réaffirmé **à CHAQUE `Render()`**,
  et son commentaire dit pourquoi (« mesuré là, 6 frères par-dessus l'écran »). Après le lot il ne
  réaffirme plus rien au niveau de `ContentSlot`. Le sens du changement est **favorable** (une
  surimpression cesse d'être recouverte par un re-rendu du district) — mais c'est un **changement
  de comportement de production**, pas un no-op, et il n'est ni compté, ni nommé, ni falsifiable
  dans les gardes S1-S8.

Socle §5 : « une garde qu'on ne peut satisfaire qu'en cassant ce qu'elle protège se **REMPLACE** par
la propriété du nouveau dispositif ». Ici la propriété de remplacement existe (l'index de l'hôte,
figé à `:1177`) — le design la nomme pour les 4 panneaux de ④, pas pour ces 3 sites.

### MAJOR-4 — S5 est fausse sur le locataire le plus monté du jeu (l'Accueil)

S5 : « `ContentSlot.childCount` n'augmente que de **1** par locataire monté — **compte seul** ».
Faux pour `DashboardController` : son montage est suivi de `NouveauPanneauAccueil` ×4, et ces
panneaux sont des **enfants DIRECTS de `ContentSlot`** — le design le confirme lui-même au §7
Deviations (« Les 4 panneaux de ④ **restent enfants directs de `ContentSlot`** ») :

```
$ grep -n 'GameObject host = new GameObject(nom, typeof(RectTransform));' Assets/Scripts/Shell/AppShell.cs
1922:            GameObject host = new GameObject(nom, typeof(RectTransform));
1923:            host.transform.SetParent(ContentSlot, false);
```
⇒ au cold-open, `ContentSlot.childCount` monte de **+5** pour un locataire. Le §5-(7) sauve la
garde par la portée (« S4/S5 ne mordent que sur les locataires réellement montés par le scénario »),
mais l'**énoncé de la falsifiable** reste faux et c'est lui que le coder recopiera. Le dire : « +1
par locataire **qui ne monte pas de panneau de shell** », et nommer les locataires du scénario.

### MAJOR-5 — le contrôle positif de S6 n'est pas satisfiable tel qu'écrit

S6 : « saturer jusqu'au refus …, monter ⇒ `Regie.Refus` croît et **α racine = 1** ». Sur refus, le
handle est nul : la régie **ne pose pas** de `CanvasGroup` (elle le pose à l'attache,
`RegieInterne.cs:119-120`). Il n'y a donc **pas d'α à lire** — « α racine = 1 » n'est pas une valeur,
c'est une absence. Et le §5-(5) du design interdit précisément cette forme (« la **VALEUR d'une clé
présente** plutôt qu'une **absence** … α = 0 puis 1, **jamais « pas de `CanvasGroup` »** »).
La garde se sauve en `cg == null || Mathf.Approximately(cg.alpha, 1f)` — mais c'est alors une
assertion d'absence, exactement ce que le §5 dit d'éviter, et il faut l'écrire. Le patron
`EntreesL1CapturePlayModeTests.cs:104` que le design cite pour le `null` d'Unity ne tranche pas ce
point : il dit comment comparer, pas quoi asserter.

---

## 3. MINOR — 6, comptés, aucun ne demande de tour

| # | finding | evidence |
|---|---|---|
| n1 | §6 : `rg -n 'nomFeuille:' Assets/Tests \| wc -l` est donné pour **5**. La commande rend **6**. Le 6ᵉ est un passe-plat (`PlancheEcransCapturePlayModeTests.cs:234`, `nomFeuille: nomFeuille`), pas un appelant — la table du §2(c) (5 sites) est juste, c'est la **case statique** qui affiche le mauvais nombre. | `rg -n 'nomFeuille:' Assets/Tests` → 6 lignes, dont `:234` |
| n2 | §2(d) : « 0 appelant dans le dépôt (`rg -n 'lister-parties-propres' .` = 0) ». La commande rend **5** depuis que `DESIGN.md` et `REVUE-1.md` sont dans l'arbre (2 + 3). La **conclusion** (aucun script ni test ne l'invoque) tient ; la commande ne la mesure plus. Forme auto-invalidante, §4.9. | `rg -n 'lister-parties-propres' .` → 5 |
| n3 | §3 : « `PublierInsetsDuChrome()` (`:1183`) est appelée **avant** `AddComponent<T>` (**`:1186`**) ». `AddComponent` est à **`:1184`** ; `:1185-1186` sont son commentaire. Même classe que m1 de la revue n°1, non reprise. | `grep -n 'host.AddComponent<T>' …/AppShell.cs` → `1184:` |
| n4 | §2(e) ancre le voile du Dashboard à `AppShell.cs:964-966` ; le bloc utile court **`:963-966`** (`:963` porte « DIRECTEMENT sous `ContentSlot` »). | `sed -n '960,970p'` |
| n5 | §2(c) : le remède dit « d'abord parmi les enfants directs de `ecran.transform` …, **puis** parmi ceux de `ecran.transform.parent` — ordre fixe ». La boucle est une attente de 10 s (`while (rechercheFeuille < 10f …)`, `:297-305`) : « d'abord/puis » doit être **dans chaque itération**, pas « 10 s d'un côté puis 10 s de l'autre », sinon `AccueilHlCard` coûte 10 s par planche. À préciser d'une ligne. | `CaptureSousShell.cs:297-305` |
| n6 | §1 : « Les 30 locataires se répartissent en trois familles » — exact, mais le compte de **types montés en surimpression** (13) n'est atteignable qu'avec un motif qualifié : `rg -o 'MonterLocataireEnSurimpression<([A-Za-z]+)>'` rend **11** types réels (`LieutenantScreenController` et `SellingScreenController` sont écrits en noms **pleinement qualifiés** et sautent le motif). Le **13** du design est juste ; le motif qui le produit, s'il est rejoué tel quel au §6, ne le reproduira pas. | `rg -o 'MonterLocataireEnSurimpression<([A-Za-z0-9_.]+)>' -r '$1' Assets/Scripts \| sed 's/.*\.//' \| sort -u` |

---

## 4. Les 10 findings de la revue n°1 — état réel, vérifié dans le CODE

| # | état | ce que j'ai vérifié |
|---|---|---|
| **B1** | **FERMÉ sur l'instance, PAS sur la classe** | Le mécanisme est exact : `CaptureSousShell.cs:294` `Transform parentHote = ecran.transform.parent;` puis `:300` `for (k < parentHote.childCount)` puis `:312-314` `echecs.Add(…) ; yield break`. La table des 5 sites `nomFeuille` / 4 rouges est juste, les deux feuilles sont bien bâties sur `root = mountParent` (`LieutenantScreenController.cs:1304`, `AutonomyInboxController.cs:429`), `AccueilHlCard` est bien posé par le shell (`AppShell.cs:1922-1923`). Le remède à deux côtés est le bon. **Mais** : la classe se reformule et rougit ailleurs (**B2**), et le remède éteint `:368-390` (**B3**). |
| **M1** | **FERMÉ, et je l'ai tranché par la commande** | Le design donne la provenance et avoue (NON MESURÉ #6) ne pas l'avoir relue. Je l'ai relue : `~/project/mafia-clean-city/scratchpad/relance-fraiche/HANDOFF-SPECS-2.md:16` = `## Règles communes`, `:23` = « - Plages FIXES (V10, jamais de « max + 1 ») : dettes **TD-1170/1189** ; migrations 0215-0219 ». L'ancre du design est **exacte au numéro**. ⇒ **NON MESURÉ #6 peut être fermé.** La sous-plage 1170..1179 reste une attribution d'orchestrateur, non écrite : c'est dit, c'est suffisant. « Je n'écris rien dans les registres » + les 3 lignes prêtes pour le fusionneur ferment la moitié « dette citée ≠ dette inscrite » de M1 autant qu'un design le peut. |
| **M2** | **PARTIELLEMENT FERMÉ** | cf. **MAJOR-2** : 5 des 6 sites sont amendés en paraphrase (je les ai tous ouverts : `CatalogueHud.cs:189-190` et `:192`, `AppShell.cs:481`, `:963-966`, `:1091-1092`, `catalogue-mouvements.md:80` — tous exacts et tous réellement rendus faux) ; **`AppShell.cs:2039-2042` est sorti de la liste**. |
| **M3** | **FERMÉ** | `Tools/lister-parties-propres-des-ecrans.py:2` dit bien « donc en FRÈRES de leur host » ; `:31` `TEMOIN = ('LieutenantScreenController', 'LieutenantBackdrop')` ; `:35` le motif `Transform\s+(\w+)\s*=\s*mountParent\s*!=\s*null\s*\?\s*mountParent`. Le diagnostic (« le témoin vérifie le MOTIF, pas la PROPRIÉTÉ ») est exact, et le remplacement proposé (asserter que `SetMountParent(hostRect)` est présent dans la source d'`AppShell`) vise bien la propriété. Réserve de forme : n2 ci-dessus. |
| **M4** | **FERMÉ, et bien fermé** | Corps lu : `PassagesL1PlayModeTests.cs:303` `Assert.IsTrue(shell.EntreeOngletPourTest.EstNul, "une surimpression ne pose pas \`shell.entree\`")`, `:304` `Assert.IsFalse(RegieMouvement.ValeurEcrite(shell.ContentSlot, Propriete.Alpha, out _))`, `:305` `Assert.AreEqual(1f, AlphaDeContentSlot(), 1e-4f, …)` ; `AppShell.cs:1495` `public Handle EntreeOngletPourTest => entreeOnglet;` et `:1503` `entreeOnglet = RegieMouvement.Attacher(…)` — la sœur « sans handle mémorisé » n'écrit jamais `entreeOnglet`, donc les trois assertions resteraient vertes. Le design le dit exactement, et il garde `:304`/`:305` mot pour mot. **La correction de la raison est faite, pas seulement la décision.** |
| **m1** | **FERMÉ** | `grep -n 'host = new GameObject' …/AppShell.cs` → `1168:`. Le design dit `:1168`. ✔ |
| **m2** | **FERMÉ** | `Gardes.cs:57` : `if (string.IsNullOrWhiteSpace(e.Source)) v.Add("G1 " + id + " : Source vide");` — le design le reprend en nommant la population restreinte. ✔ |
| **m3** | **FERMÉ** | `grep -n 'public static List<string> G4'` → `98:`. Le design dit `Gardes.cs:98-117`. ✔ |
| **m4** | **FERMÉ** | `grep -n 'Entrees'` → `240:` ; la liste court `240-245` ; 10 + 2 + 3 = **15**. ✔ |
| **m5** | **FERMÉ** | La table d'ancres textuelles du §2(f) est le bon dispositif. J'ai vérifié que chaque ancre est **unique** dans `AppShell.cs` : `host = new GameObject($"Tenant_` → 1168 ; `host.transform.SetParent(ContentSlot, false);` → 1177 ; `tenant.SetMountParent(ContentSlot);` → 1187 (et `rg -o 'tenant\.SetMountParent\(' …/AppShell.cs \| wc -l` = **1**) ; `entreeOnglet = RegieMouvement.Attacher(…)` → 1503 ; `return ConstruireLocataire<T>(out _);` → 1622 ; `premierMontageFait = false;` → 1693. ✔ |

---

## 5. Ce que j'ai éprouvé et qui TIENT — recompté, pas relu

**Les familles et les comptes du §1 et du §6** — tous refaits, tous exacts :

```
$ rg -c --no-filename 'class \w+ : MonoBehaviour, (MafiaCleanCity\.Shell\.)?IShellTenant' Assets/Scripts | somme   → 30
$ rg -o --no-filename 'mountParent != null \? transform'   Assets/Scripts | wc -l                                  →  9   (F1)
$ rg -o --no-filename 'mountParent != null \? mountParent' Assets/Scripts | wc -l                                  → 11   (F2)
                                                                                     ⇒ F3 = 30 − 20 = 10
$ rg -o 'ContentSlot\??\.Find\(' Assets/ | wc -l                                                                   → 13
$ rg -o '^\s+transform\.SetParent\(' Assets/Scripts | wc -l                                                        →  3
$ rg -o 'tenant\.SetMountParent\(' Assets/Scripts/Shell/AppShell.cs | wc -l                                        →  1
$ CatalogueHud.Entrees (:240-245)                                                                                  → 15
```

**Les 3 sites d'auto-parentage, corps ouverts** — et la classe est bien close :
`DailyReviewScreenController.cs:141` (`transform.SetParent(parent, false);` après `mountParent = parent;`),
`:1025` (`transform.SetParent(mountParent, false);`), `DecisionDetailScreenController.cs:194`
(même forme que `:141`). Durcissement : `rg -n 'SetParent\(\s*mountParent' Assets/Scripts Assets/Tests`
ne rend **que** `:1025` ; les 267 autres `SetParent` du dépôt ne reçoivent jamais `mountParent` ni un
alias de `mountParent` autre que ces 3. **La garde locale `parent != transform` est la bonne forme
et elle est suffisante.**

**Le gabarit F1 ne casse pas avec un hôte déjà `RectTransform`** — c'est le risque le plus évident du
§2(a).1, et il est déjà couvert dans le code :
`Tools/nouvel-ecran.py:393-394` et `JournalScreenController.cs:69-70` écrivent
`RectTransform rtHote = transform as RectTransform; if (rtHote == null) rtHote = gameObject.AddComponent<RectTransform>();`
⇒ après le lot, la branche `AddComponent` ne s'exécute plus jamais (pas d'erreur Unity « can't add
component », pas de `null` propagé). Les 4 lignes d'étirement de `:71-74` sont bien celles que le
§2(a).2 recopie. ✔ Idem pour les 2 casts durs `(RectTransform)transform` de
`DailyReviewScreenController.cs:142` et `DecisionDetailScreenController.cs:195` : ils deviennent
**plus sûrs**, pas moins.

**F4 / cold-open / relance du coffre** — refait dans le corps, le raisonnement tient :
`AppShell.cs:1501` `if (!premierMontageFait) { premierMontageFait = true; return; }` est bien dans
`AnimerEntreeDeLOnglet` ; `MonterLAccueil()` (`:529`) fait `MonterLocataireEnSurimpression<DashboardController>()`
(`:531`) ; `AcquireSessionThenActivateHome` fait `ActivateTab` **puis** `MonterLAccueil()` sur ses
deux branches (`:944-945`, `:1078-1079`) ⇒ `premierMontageFait` est **déjà consommé** quand l'Accueil
monte : le drapeau sœur est **nécessaire**. `RouvrirLeCoffre` (`:1685-1695`) remet
`premierMontageFait = false` à `:1693` et relance la même coroutine ⇒ poser
`premiereSurimpressionFaite = false` à la même ligne couvre le lancement **et** la relance. ✔
Le contrôle positif de S3 (« remplacer `premiereSurimpressionFaite` par `premierMontageFait` ⇒
l'Accueil du lancement fond ») est **satisfaisable et discriminant**, pour cette raison exacte.

**Insets, fonds plein écran, raycasts** — rien à redire :
`:1178-1182` dit verbatim « `ContentSlot` couvre tout le canvas par conception (pour qu'un fond
plein écran passe SOUS les barres), donc s'y étirer met le titre derrière le bandeau » ⇒ étirer
l'hôte plein `ContentSlot` **sans** y porter les insets est juste, et le design a raison de ne pas
les déplacer. `PublierInsetsDuChrome()` publie dans un statique et précède `AddComponent` (n3 pour
le numéro). Un `RectTransform` nu ne porte **aucun** `Graphic` ⇒ **aucun raycast nouveau** : TD-956
reste bien la seule question d'interaction, et la laisser ouverte en la décrivant (3 issues, la 3ᵉ
nommée bonne, le coût dit) est la bonne manière.

**Fermetures et pistes orphelines** : `UnmountCurrentTenant` (`:2034-2050`) détruit bien
`MountedTenantGameObject` **et** tous les enfants de `ContentSlot` (`:2047-2049`), et l'hôte en est
un depuis `:1177` ⇒ « aucun chemin de destruction à créer » est juste. La piste orpheline se libère
seule (`Regie.cs:234`). ✔

**Q-b / Q-d (le REUSE de `shell.entree`)** : `MouvementTunables.cs:13` `PistesMax = 48`, `:28`
`PistesParEcranMax = 16`, `:32` `CanauxParPisteMax = 6`, `:42` `HorsChampLibereS = 30f` — **les
quatre ancres sont exactes au numéro**. `P3f` (`PassagesL1PlayModeTests.cs:401-407`) asserte bien
`AreEqual(MouvementTunables.PistesParEcranMax, sommeUn)`, **marge 0**, en RELISANT la somme ⇒ une
entrée sœur `"*"` ferait rougir `G4` et `P3f`. **Le REUSE est prouvé, pas supposé.**
`RegieMouvement.cs:70` `public static Handle Attacher(Entree e, RectTransform cible, Reglage r, …)`
⇒ le cast du §2(a).4 est bien **nécessaire**. ✔

**`F0_4c`** : `MotifCorpsDeMontage = "tenant.SetMountParent(ContentSlot)"` (`:511`), les 4
`[TestCase]` à `:532-538` (dont l'anti-vacuité `("", 0)` et le négatif « prose `IShellTenant.…` »),
et le message `:560-564` qui dit lui-même qu'« un compte de 0 signalerait que le motif est devenu
FAUX ». Le recentrage sur `"tenant.SetMountParent("` **conserve** la qualification par le receveur,
donc les 4 cas restent discriminants. Traitement juste. ✔

**`LocataireBatitDansLeSlotPlayModeTests`** (que le design ne nomme pas — je l'ai classé) :
**SAUF**. Son `EstSous` est un remonte-ancêtres récursif (`:119`), son `Recenser` est récursif
(`:114`), et son nettoyage `if (t.parent == shell.ContentSlot) Destroy(t.gameObject)` (`:204`) touche
l'**hôte**, qui reste enfant direct de `ContentSlot` et emporte tout son sous-arbre. La garde de
classe « rien de ce qu'un locataire crée ne doit échapper à `ContentSlot` » devient **plus vraie**.

**Les 35 candidats hors motif, classés** (hors les 2 de B2) : tous **SAUF**. Les balayages de
`ReputationScreenPlayModeTests`, `ExceptionsApres/Main/MainDessin/NonRecouvrement`,
`BulleDuLieutenant`, `FileDeLAccueilRaison`, `DecorDeScene`, `ChassisVenteRect`, `LaVente/LaVitrine`,
`RetourGpReleve`, `PlancheEcransCapture:256`, `DistrictDescente`, `PassagesL1:146` (un message de
diagnostic) sont **internes à l'arbre d'un écran** ou **récursifs** ⇒ ils voient le même ensemble
avant et après. `AppShellPlayModeTests.cs:255-256` porte sur `TopBarSlot`/`TabBarRoot`, parentés au
Canvas : inchangé. `CarteVillePlayModeTests.cs:248` est un `GetComponentInParent<Canvas>()` :
inchangé.

---

## 6. Les NON MESURÉ — §4.12 appliqué un par un

| # | sujet | un doute qui, résolu défavorablement, changerait la décision ? |
|---|---|---|
| **1** | `Transform.SetParent(self)` | **NON.** La garde `parent != transform` du §2(b) rend le cas **inatteignable**, et la classe est close (`rg -n 'SetParent\(\s*mountParent'` = 1 site, les 3 sites d'auto-parentage sont les seuls). Résolu défavorablement (Unity lève / détache), rien ne change : le chemin n'est plus pris. **Se garde, et se salue** — le design dit explicitement « la garde rend la question sans objet, elle ne la tranche pas ». |
| **2** | récursivité d'`IsChildOf` | **NON.** S4 asserte la profondeur **explicitement** (`Find("Tenant_<T>").Find("<nom>")`), donc ne s'y fie pas ; et `F0_4a`, qui l'utilise, est vrai dans les deux lectures (l'objet reste descendant de `ContentSlot` avant comme après). **Se garde.** |
| **3** | conversion implicite du `Transform` par le 1ᵉʳ composant UI (10 F3) | **NON**, et le sens est monotone : donner le `RectTransform` au point de passage ne peut que **supprimer** une dépendance à un effet de bord. Vérifié que les deux consommateurs connus de cet effet de bord le gardent déjà (`transform as RectTransform` puis `AddComponent` conditionnel, `nouvel-ecran.py:393-394`) ⇒ aucun double-ajout. **Se garde.** |
| **4** | balayage hors `ContentSlot.Find` | **FERMÉ par le design, puis ROUVERT par ma mesure** : le §2(c) ferme le chemin `ecran.transform.parent`, il ne ferme pas la classe (**B2**). |
| **5** | conflit avec `lot/client1-couts-30-v15-2026-11-11` | **Fermé** (par la revue n°1, 4 commandes) ; je ne l'ai pas rejoué — je le signale, je ne l'asserte pas. |
| **6** | provenance de la plage | **FERMÉ par ma commande** : `HANDOFF-SPECS-2.md:16`/`:23` relu, l'ancre est exacte (cf. §4, M1). Ce NON MESURÉ peut être retiré du §7. |

⇒ **Aucun des NON MESURÉ restants n'est un doute dû maintenant.** Les deux BLOCKING ne viennent
d'aucun d'eux : ils viennent d'un trou que le design ne déclare pas (le motif de balayage) et d'un
effet de bord de son propre remède.

---

## 7. Auto-audit du verdict

J'affirme avoir **ouvert le corps** de tout ce que j'asserte ici, et non un affichage de terminal :
`AppShell.cs` (`:476-496`, `:960-970`, `:1086-1096`, `:1153-1200`, `:1490-1510`, `:1605-1630`,
`:1680-1700`, `:1922-1931`, `:2032-2052`), `CatalogueHud.cs:182-196` et `:240-246`, `Gardes.cs:57`
et `:98`, `MouvementTunables.cs:13/28/32/42`, `RegieMouvement.cs:68-72`,
`CaptureSousShell.cs:212-245`, `:286-320`, `:360-395`, `:470-500`, `PassagesL1PlayModeTests.cs:288-312`
et `:398-410`, `CharpenteMontageLocatairesPlayModeTests.cs:505-515`, `:530-540`, `:560-570`,
`AppShellPlayModeTests.cs:212-262`, `DistrictInteriorDioramaPlayModeTests.cs:130-145`,
`CarteVillePlayModeTests.cs:232-252`, `LocataireBatitDansLeSlotPlayModeTests.cs:160-222`,
`VitrinePlayModeTests.cs:105-140`, `PlancheEcransCapturePlayModeTests.cs:212-245`,
`DistrictInteriorScreenController.cs:294-312` et `:1818-1832`, `CityMapController.cs:445-452` et
`:1022-1030`, `JournalScreenController.cs:60-80` et `:208-218`, `nouvel-ecran.py:385-415`,
`lister-parties-propres-des-ecrans.py:1-40`, `dettes-client2.md`, `catalogue-mouvements.md:78-82`,
`HANDOFF-SPECS-2.md:16/:23`.

Tous les comptes de ce rapport sont des **sorties de commande collées**, lancées depuis ce worktree
(`$()` / `python3` / `wc -l` — jamais un chiffre lu dans un affichage tronqué). Le croisement
parent×fratrie vient d'un script Python que j'ai écrit et dont je donne le jeu de motifs exact.

**Je n'ai PAS** lu `global_conventions_core.md:126` (absent de cet arbre) : F4 n'est vérifiée qu'à
son relais `catalogue-mouvements.md:80`, que j'ai lu (`sed -n '78,82p'`, « le PREMIER montage de la
session est exclu de `shell.entree` »). Je ne transforme pas ce trou en finding : les deux lectures
possibles rendent le drapeau sœur **plus** conservateur.
**Je n'ai lancé AUCUN test** — ni Unity, ni PlayMode, ni E2E. B2 est établi par lecture du flot de
contrôle et de la famille de chaque écran (F2 lue dans le corps de son `SetMountParent`) ; B3 par la
lecture de la réassignation `racineT = feuille` (`:316`) suivie de `racine.parent` (`:368`).
**Je n'ai PAS** rejoué les 4 commandes du conflit `client1-couts-30-v15` ; je les reprends comme
rapportées (donc DÉDUITES pour moi, §4.3) et je ne fonde rien dessus.
**Je n'ai pas lu** les attestations R4.1 d'un chunk gaté : ce design n'en porte pas (aucun code
écrit, le §Pré dit « Aucun code écrit, aucun test joué » — je l'ai vérifié : `git show 142408d4
--stat` ne touche que `DESIGN.md`).

**Pour lever ce verdict** : traiter **B2** et **B3** (les deux seuls), et dire en une ligne ce qui
est fait de MAJOR-1 à MAJOR-5. Les 6 MINOR sont des notes — aucun tour de revue dû pour eux.
