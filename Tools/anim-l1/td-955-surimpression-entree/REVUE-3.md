# REVUE ⊥ n°3 — TD-955 `shell.entree` sur les surimpressions

Cible : `Tools/anim-l1/td-955-surimpression-entree/DESIGN.md` @`b9028473` (v3), branche
`design/td-955-surimpression-entree`, worktree `~/project/mafia-unity-design-surimpression`,
base `c70d6040`. Relecteur **neuf** : je ne suis ni REVUE-1 (`d3dd58dc`) ni REVUE-2 (`532eb2dc`).
**Aucun test joué** (ni Unity, ni PlayMode, ni E2E) : statique seulement, toutes les commandes
lancées depuis le worktree (V8).

## VERDICT : **NOT_APPROVED** — 1 BLOCKING, 3 IMPORTANT, 3 MINOR.

La v3 ferme B2, les 5 MAJOR et les 6 MINOR de la revue n°2 : je les ai tous rouverts dans le code,
un par un, et ils tiennent (§4). Le BLOCKING est **neuf**, et il est dans le remède de B3 lui-même :
déplacer le contrôle d'occultation de la **feuille** vers l'**hôte** déplace le **rang** de référence
d'un cran VERS LE BAS, ce qui fait entrer dans l'ensemble « frères au-dessus » tout ce qui se trouve
entre les deux — à commencer par la feuille elle-même. Le design asserte « la même sortie » : c'est
la troisième fois que ce lot asserte qu'un nœud peut bouger sous une garde de **rang** sans que la
sortie change, sans l'avoir calculé.

---

## 1. BLOCKING

### B4 — le remède [B3] rend ROUGE la planche `l_accueil` : l'hôte est SOUS la feuille, pas au-dessus

**CLASSE** : *une garde de rang dont on change le nœud porteur sans recalculer l'ensemble
« frères au-dessus » qui en découle.* (B3 était la même classe dans l'autre sens.)

**Ce que le design prescrit** (`DESIGN.md:164-167`, §2(d)) :

> **contrôle d'occultation** (`:367-390`) : sur **`ecran.transform`** — l'hôte, dont le parent
> **demeure** `ContentSlot` — avec le même `freresAttendusAuDessus`, le même message, la même sortie.

**Le mécanisme, lu dans le corps.** `CaptureSousShell.cs:367-376` :

```csharp
var attendus = new HashSet<string>(freresAttendusAuDessus ?? new string[0]);   // :367
Transform parent = racine.parent;                                             // :368
int rang = racine.GetSiblingIndex();                                          // :369
if (parent != null && rang != parent.childCount - 1)                          // :370
{   …
    for (int k = rang + 1; k < parent.childCount; k++)                        // :374
    {   Transform f = parent.GetChild(k);
        int g = f.GetComponentsInChildren<Graphic>(true).Length;
        if (attendus.Contains(f.name) || g == 0) continue;                    // :378
        nbInattendus++; …
```

La boucle part de **`rang + 1`**. Baisser le rang de référence **élargit** l'ensemble balayé.

**La population de la classe — mesurée, pas déduite.** Un seul appelant monte `monter: false`, et
c'est le seul dont l'hôte n'est pas le dernier enfant direct de `ContentSlot` :

```
$ rg -n 'monter: false' Assets/Tests
Assets/Tests/PlayMode/PlancheEcransManquantsCapturePlayModeTests.cs:118:   shell, "l_accueil", (e, _) => e.DashboardLoaded, echecs, monter: false,

$ rg -n 'freresAttendusAuDessus' Assets/Tests
…CaptureSousShell.cs:222 / :367 / :476            (le paramètre et ses deux lectures)
…PlancheEcransManquantsCapturePlayModeTests.cs:122:   freresAttendusAuDessus: new[] { "AccueilExceptionQueue" });
```

⇒ **1 seul appelant déclare des frères, et c'est le même** (`:121-122`, `nomFeuille: "AccueilHlCard"`).

**Le calcul, nœud par nœud.** `monter: false` ⇒ `ecran` est le `DashboardController` que le shell a
monté lui-même au cold-open ⇒ `ecran.transform` = son hôte `Tenant_DashboardController`, créé par
`ConstruireLocataire` (`AppShell.cs:1168`, `:1177`). Les panneaux de ④ naissent **une frame plus
tard**, dans `MonterPanneauxAccueil` (`:1851`), chacun par `NouveauPanneauAccueil` qui fait
`host.transform.SetParent(ContentSlot, false)` (`:1922-1923`) ⇒ **leurs index sont tous SUPÉRIEURS à
celui de l'hôte** (c'est exactement ce que le design invoque ailleurs, §3 « l'index de l'hôte est figé
au montage (`:1177`), donc **avant** `NouveauPanneauAccueil` (`:1922-1923`) »).

Enfants directs de `ContentSlot` au moment de la planche, **après le lot** :

| index | nœud | dans `attendus` ? | `Graphic` ? |
|---:|---|---|---|
| 0 | `Tenant_CityMapController` (hôte) | — | 0 (hôte nu) |
| 1 | **`Tenant_DashboardController` (hôte)** ← nouveau rang de référence | — | — |
| 2 | `AccueilHlCard` | **NON** | **> 0** |
| 3 | `AccueilLaSuite` *(selon payload, cf. MINOR-2)* | **NON** | ? |
| 4 | `AccueilExceptionQueue` | oui | > 0 |

`AccueilHlCard` porte de l'encre **par construction** : c'est la feuille que la planche mesure
(`CaptureSousShell.cs:318-358`, garde de teintes) — si elle portait 0 `Graphic`, la planche serait
déjà rouge aujourd'hui. ⇒ `nbInattendus ≥ 1` ⇒ `echecs.Add(…)` + `yield break` (`:383-387`)
⇒ **`planche_l_accueil` rouge, et aucun PNG écrit**.

**Aujourd'hui** la garde lit `racine` = `AccueilHlCard` (index 2) : la boucle part de 3 et ne voit
jamais `AccueilHlCard`. **C'est le déplacement vers l'hôte qui l'y fait entrer.** Le cas est
indépendant du payload : les trois branches de `MonterPanneauxAccueil` (`:1871`, `:1890-1896`,
`:1902`) qui laissent la planche verte aujourd'hui posent toutes `AccueilHlCard` comme enfant
**direct** de `ContentSlot`, au-dessus de l'hôte.

**Pourquoi BLOCKING** (critère user : *le code écrit d'après ce design serait FAUX*).
(1) Le coder applique `:367-390` sur `ecran.transform` comme écrit, ne touche pas au
`freresAttendusAuDessus` de `:122` (le design dit « le même »), et **une planche de production
tombe**. (2) **V14 interdit tout PlayMode dans ce lot** (`DESIGN.md:355`) ⇒ **aucune case statique ne
peut le voir** : ni `typecheck-hors-porte.py`, ni aucun des 9 recomptes du §6. Le lot sortirait
**VERT avec une planche rouge derrière** — mot pour mot le mécanisme que les revues n°1 et n°2 ont
déjà payé. (3) C'est un défaut **dans le correctif proposé**, pas dans le périmètre alentour.

**Effet collatéral à nommer au même endroit (ce n'est pas un second BLOCKING, c'est la raison d'être
de B3 qui ne revient pas).** Pour les **4** autres sites `nomFeuille` (`PlancheEcransCapture:207`,
`PlancheEditeurDeRegles:136`, `PlancheEcransManquants:127` et `:176`, tous `monter: true`), l'hôte
est **le dernier enfant direct** de `ContentSlot` au moment du contrôle : les écrans ne sont jamais
démontés entre deux captures, seulement désactivés (`CaptureSousShell.cs:604-615`), donc chaque
nouveau montage s'ajoute **à la fin**. ⇒ `rang == parent.childCount - 1` ⇒ **court-circuit à `:370`,
exactement comme ce que B3 reprochait au remède [B1]**. Le remède ne restitue donc l'échantillonnage
sur **aucune** des 4 planches qu'il visait ; il ne fait qu'en casser une cinquième. S11 ne le voit pas :
son contrôle positif **injecte** un frère cadet de l'hôte, ce qui crée artificiellement la condition
`rang != childCount - 1` que les planches réelles n'ont pas (socle §5-(2), le monde dégénéré qui rend
la garde vraie).

**Ce qu'il manque** (je ne corrige pas) : dire, pour **chacun des 5 sites `nomFeuille`**, quel nœud
porte l'occultation après le lot, quel est son rang, et quel `freresAttendusAuDessus` en découle —
et si le site `:121-122` doit déclarer `AccueilHlCard` (+ `AccueilLaSuite`), le dire là.

---

## 2. IMPORTANT

### I1 — S9 ferme une **SYNTAXE** (deux jetons sur UNE ligne), pas la **PROPRIÉTÉ** ; 35 lignes de la classe lui sont invisibles, dont un site que le lot modifie lui-même

S9 (`DESIGN.md:310`) compte « les lignes portant **à la fois** `ContentSlot` et (`.parent` |
`GetParent`) ». Socle §5 : « **Viser la PROPRIÉTÉ, jamais la syntaxe vue** : deux formulations du
même faux = deux motifs ». J'ai essayé **quatre formulations** que ni le design ni les deux revues
n'ont listées. Mesure :

```
$ rg -n '\.parent\b|GetParent' Assets/Scripts Assets/Tests Assets/Editor --glob '*.cs' | rg -c 'ContentSlot'
5                                                        ← ce que S9 voit
$ rg -n 'GetChild\(|childCount|GetSiblingIndex\(|IsChildOf\(' Assets/Scripts Assets/Tests Assets/Editor --glob '*.cs' | rg -c 'ContentSlot'
35                                                       ← ce qu'elle ne voit pas
$ rg -n 'GetComponentInParent|transform\.root|\.root\b' … | rg -c 'ContentSlot'
8
```

J'ai **classé** les 35 (socle §4.5, ouvrir le corps, pas compter les hits) : aucune ne rougit après
le lot — elles lisent soit un objet posé par le shell (`MenuPlus` : `RetourGpLotB:799-800`,
`RetourSerie6:105-106` · `AccueilHlCard` : `CaptureSousShell:441-443` · `CoffreFerme` :
`CoffrePlayModeTests:66`), soit l'hôte lui-même (`CharpenteMontageLocataires:241`, `:424`,
`CharpenteOuvertureSessionOverlay:308`, `:449`, `:668` — `IsChildOf` récursif), soit par
**différence** (`CaptureSousShell:243`, `:609-614`). ⇒ **l'inventaire de 16 lignes du §2(c) est
complet** : je n'ai trouvé aucun site cassé hors de lui. C'est la **portée de S9** qui est le finding,
pas une instance manquante.

Et elle a déjà un contre-exemple **dans le périmètre du lot** :

```
Assets/Tests/PlayMode/CarteVillePlayModeTests.cs:235:            Transform parent = carte.transform.parent;
Assets/Tests/PlayMode/CarteVillePlayModeTests.cs:237:            for (int k = carte.transform.GetSiblingIndex() + 1; k < parent.childCount; k++)
Assets/Tests/PlayMode/CarteVillePlayModeTests.cs:241:                if (f.name == "CityMapRoot" || f.name == "DetailPanel") continue;
```

C'est une lecture de la fratrie de `ContentSlot` **sans le mot `ContentSlot` sur la ligne** — S9 est
aveugle dessus, et c'est pourtant le site que le §2(c) (`DESIGN.md:125-127`) prescrit de durcir. Une
garde de classe qui ne voit pas le site que son propre lot modifie n'est pas une garde de classe.
**S10 ne rattrape pas** : elle monte des locataires en production et n'ouvre **jamais** la source des
tests. L'en-tête du design (`:15`, « un balayage futur devient inutile ») est donc une prémisse plus
large que ce que les deux gardes portent.

*Pas BLOCKING* : le lot reste écrivable et ses 16 lignes sont justes ; c'est la **portée annoncée**
d'une garde neuve qui est fausse (socle §4.14, « une garde neuve est le texte le moins relu »).

### I2 — le repli de S10 sur « les 13 » détruit la seule propriété qui justifiait S10, et personne ne le verra dans ce lot

`NON MESURÉ #4` (`DESIGN.md:410-414`) est honnête et se salue. Mais le repli déclaré n'est pas neutre :
S10 vaut, d'après le design lui-même (`:311`), parce que sa **population est DÉRIVÉE par réflexion sur
`IShellTenant`** — « un locataire neuf est couvert sans qu'on touche au test ». Vérifié :

```
$ rg -n 'class\s+\w+\s*:[^{]*IShellTenant' Assets/Scripts --glob '*.cs' | wc -l
30                                        ← la population par réflexion existe bien, et c'est 30
```

Le repli, lui, est « les **13** types montés en surimpression », qui viennent d'un `rg` sur le
**texte source** (`:45`) : ce n'est pas une population dérivée au runtime, et un locataire neuf n'y
entre **pas** tout seul. ⇒ le repli garde une garde, il ne garde pas **la** propriété pour laquelle
S10 a été écrite en réponse à MAJOR-1. Le design doit dire quelle propriété survit au repli (p. ex.
« énumérer les 30 par réflexion, en asserter le contrat sur ceux qui montent, et **nommer dans la
sortie** ceux qui lèvent » — ce qu'il dit déjà à `:311`, mais comme *rapport*, pas comme *repli*).

Aggravant, et c'est ce qui le sort de MINOR : **S10 ne sera jamais exécutée dans ce lot** (V14, « aucun
PlayMode par lot », `:355`). Sa clause (c) exclut « les panneaux posés par le shell, **nommés** dans le
test » — une liste **recopiée à la main**, dans une garde vendue pour sa population dérivée, et que
rien ne confrontera au réel avant le gate de tranche. Le design ne l'énumère nulle part ; je la compte
à **5** noms (`AccueilHlCard`, `AccueilLaSuite`, `AccueilExceptionQueue` — `AppShell.cs:1872`/`:1895`,
`:1902`, `:1909` — plus `MenuPlus` et `CoffreFerme`), pas 4.

### I3 — 10ᵉ énoncé rendu FAUX, non listé : `AppShell.cs:1488`, la docstring de la fonction que le lot modifie

Le §2(e) annonce « **9 sites** » (`:173-187`) et la table en porte 9 ; [J2] a remis
`AppShell.cs:2039-2042`, que j'ai rouvert et qui est bien faux (`:2040-2042` « the host itself carries
no visual children »). Il en manque un, et c'est celui du geste n°5 du §2(a) :

```
$ grep -n 'hôte sans RectTransform' Assets/Scripts/Shell/AppShell.cs
1488:        // Cible = `ContentSlot` (le locataire est un hôte sans RectTransform, son UI naît au `Start()` suivant). Appelée à la fin des TROIS chemins qui
```

Le §2(a).5 ajoute une sœur d'`AnimerEntreeDeLOnglet` « après `:1504` » : le coder édite ce bloc, et la
ligne qui le coiffe affirme le contraire exact de ce que le §2(a).1 installe (`new
GameObject(…, typeof(RectTransform))`). Même classe que M2 / MAJOR-2 / [J2] — **troisième fois** que la
population de cette classe est annoncée close et ne l'est pas (6 → 9 → 10). V17 s'applique telle
quelle : paraphraser, ne pas citer. *Vérifié non concerné* : `IShellTenant.cs` ne porte aucun énoncé de
cette classe (`grep -n 'visual\|host\|hôte\|RectTransform\|ContentSlot'` ⇒ 0 ligne).

---

## 3. MINOR — 3, aucun ne demande de tour (classe C / détail, socle §1)

| # | finding | evidence |
|---|---|---|
| m1 | `AppShellPlayModeTests.cs:241` est rangé parmi les « **9** qui rougissent » (`DESIGN.md:116-120`). C'est un `Assert.IsNull` : après le lot il reste **VERT** et devient **vacueux** (`CityMapRoot` n'est plus jamais enfant direct, monté ou non). Le remède prescrit (`Find("Tenant_<T>")?.Find("<nom>")`) est le bon ; c'est la **classification** qui est fausse, et le site est bien dans l'inventaire des 16 lignes ⇒ conséquence pratique nulle. | `sed -n '241,242p'` → `Assert.IsNull(shell.ContentSlot.Find("CityMapRoot"), "the FIRST tenant's object is genuinely gone — unmount/remount swaps, it doesn't accumulate");` |
| m2 | « les **4** panneaux de ④ » (`:260`, `:384-385`) et « `NouveauPanneauAccueil` ×4 … soit **+5** » (`:321`, [J4]). Le corps n'en pose jamais 4 : `:1872` (`avecCarte`) et `:1895` (`!avecCarte && !avecFile`) sont deux **branches exclusives** du même nom `AccueilHlCard`, et `:1902` (`AccueilLaSuite`) n'existe que dans le `else`. Runtime : **2** (`avecCarte`), **2** (`!avecCarte && avecFile`), **3** (ni l'un ni l'autre) ⇒ `+3` ou `+4`, jamais `+5`. Sans effet sur une garde (S5 **exclut** `DashboardController`), mais c'est la liste que I2 demande d'énumérer. | `sed -n '1851,1912p' Assets/Scripts/Shell/AppShell.cs` |
| m3 | `DESIGN.md:97` donne la commande scopée `… \| rg 'ContentSlot' Tools --glob '*.py' → 0` : telle qu'écrite (un `rg` qui reçoit un pipe **et** des chemins) elle ignore stdin et balaie `Tools/`, donc elle re-matchera `DESIGN.md`/`REVUE-*.md` dès qu'ils sont dans l'arbre — même **forme auto-invalidante** que n2, au paragraphe qui la corrige. Le `0` reste juste pour `Tools/*.py` ; c'est la commande qui ne le mesure plus. | `rg -o 'lister-parties-propres' Assets Tools --glob '!Tools/anim-l1/td-955-*' \| wc -l` → `0` (celle-ci est correctement scopée) |

---

## 4. Les findings de la revue n°2 — état réel, rouvert dans le CODE

| # | état | ce que j'ai vérifié |
|---|---|---|
| **B2** | **FERMÉ sur l'instance ET sur l'inventaire** | La commande du §2(c) est reproductible et rend bien 5 (`rg -n '\.parent\b\|GetParent' Assets/Scripts Assets/Tests Assets/Editor --glob '*.cs' \| rg -c 'ContentSlot'` → **5**). Les 3 ROUGES sont nommés et portés dans l'inventaire (`AppShellPlayModeTests` 221/222/238/239, `DistrictInteriorDiorama` 139/140). Le motif est durci (`.parent\b` vs `transform.parent`), le « 54 » est retiré. Les 2 SAUF sont justes (`LocataireBatitDansLeSlot:204` touche l'hôte qui emporte son sous-arbre ; `RetourGpLotB:765` passe par un `GetComponentsInChildren` récursif). **Réserve de portée : I1.** |
| **B3** | **NON FERMÉ** | Le diagnostic est repris exactement (`:316` réassigne, `:368` lit `racine.parent`, `:370` court-circuite) et l'énoncé « plus exacts » est bien retiré sans être cité. Mais le remède est faux sur le 5ᵉ site et vide sur les 4 autres ⇒ **B4**. |
| **MAJOR-1** | **PARTIELLEMENT FERMÉ** | S9 + S10 existent et sont bien formées (contrôles positifs, anti-vacuité, 5 `[TestCase]`). Portée de S9 : **I1**. Exécutabilité et repli de S10 : **I2**. |
| **MAJOR-2** | **FERMÉ** | `AppShell.cs:2039-2042` est REMIS dans la table (`DESIGN.md:184`), la table passe bien à 9 lignes, et les 2 sites que la revue n°2 ajoutait y sont (`DistrictInteriorScreenController.cs:299-306` — corps lu, les 3 propositions tombent ; `AppShellPlayModeTests.cs:212-218`). Un 10ᵉ manque : **I3**. |
| **MAJOR-3** | **FERMÉ, et bien fermé** | `rg -o --no-filename 'SetAsLastSibling\(\)' Assets/Scripts \| wc -l` → **60** (recompté). Les 3 sites qui changent de niveau sont tranchés un par un. **`CityMapController.cs:449` : le raisonnement est juste, je l'ai refait dans le corps** — `BuildLayout` (`:435`) crée `CityMapRoot` sous `mountRoot` puis `rootRt.SetAsLastSibling()` (`:449`) ; au cold-open `ActivateTab(Tab.Empire)` **puis** `MonterLAccueil()` sont bien synchrones (`AppShell.cs:1078-1079`, et la branche d'échec `:944-945`), le `Start()` de la carte tourne la frame d'après ⇒ porter `:449` sur l'hôte le ferait passer **après** l'hôte du Dashboard : la carte recouvrirait l'Accueil. **Laisser est le bon choix, et la propriété de remplacement (index de l'hôte figé à `:1177`) est réelle.** `:1027` garde son sens un cran plus bas. `:307` est bien à cette ligne (`root.SetAsLastSibling();`, commentaire `:294-306`) et S12 le couvre. |
| **MAJOR-4** | **FERMÉ** | S5 exclut `DashboardController` avec sa raison écrite et nomme ses 3 locataires de scénario. Le **nombre** reste faux : m2. |
| **MAJOR-5** | **FERMÉ** | S6 asserte `Regie.Refus` **+1** (valeur d'une clé présente) **et** une absence nommée avec sa raison (`Assert.IsNull(racine.GetComponent<CanvasGroup>(), …)`) — c'est la forme que le socle §5-(5) demande quand l'absence est le fait mesuré. |
| **n1** | **FERMÉ** | `rg -o 'nomFeuille:' Assets/Tests \| wc -l` → **6** ; le 6ᵉ est bien `PlancheEcransCapturePlayModeTests.cs:234`, `nomFeuille: nomFeuille`. |
| **n2** | **FERMÉ** | `rg -o 'lister-parties-propres' Assets Tools --glob '!Tools/anim-l1/td-955-*' \| wc -l` → **0**. (Forme voisine non corrigée au §2(c) : m3.) |
| **n3** | **FERMÉ** | `grep -n 'host.AddComponent<T>'` → **1184**. Le design dit `:1184`. ✔ |
| **n4** | **FERMÉ** | Le design ancre désormais `:963-966`. ✔ |
| **n5** | **FERMÉ** | Le §2(d) dit explicitement « dans **chaque** itération de l'attente de 10 s (`:297-305`) … à chaque tour, enfants directs de `ecran.transform` **puis** de `ecran.transform.parent` ». La boucle est bien une attente de 10 s (`CaptureSousShell.cs:297-305`). ✔ |
| **n6** | **FERMÉ** | La commande qualifiée du §1 rejouée telle quelle rend **13**. ✔ |

---

## 5. Ce que j'ai éprouvé et qui TIENT — recompté, pas relu

**Les 9 recomptes du §6, rejoués un par un depuis le worktree** (`DESIGN.md:363-375`) :

```
rg -n '\.parent\b|GetParent' Assets/Scripts Assets/Tests Assets/Editor --glob '*.cs' | rg -c 'ContentSlot'   → 5   ✔
rg -o 'ContentSlot\??\.Find\(' Assets/ | wc -l                                                               → 13  ✔
rg -c 'DIRECT child of ContentSlot' Assets/ --glob '*.cs'                       → AppShell…:2 + District…:1 = 3  ✔
rg -o 'nomFeuille:' Assets/Tests | wc -l                                                                     → 6   ✔
rg -o '^\s+transform\.SetParent\(' Assets/Scripts | wc -l                                                    → 3   ✔
rg -o 'tenant\.SetMountParent\(' Assets/Scripts/Shell/AppShell.cs | wc -l                                    → 1   ✔
rg -o 'lister-parties-propres' Assets Tools --glob '!Tools/anim-l1/td-955-*' | wc -l                         → 0   ✔
rg -o --no-filename 'MonterLocataireEnSurimpression<([A-Za-z0-9_.]+)>' -r '$1' … | sort -u | wc -l            → 13  ✔
rg -o --no-filename 'SetAsLastSibling\(\)' Assets/Scripts | wc -l                                            → 60  ✔
```

**Les 13 `ContentSlot.Find(`, répartis 9 / 4 — somme vérifiée.** Les 9 à requalifier :
`AppShellPlayModeTests.cs:219`, `:236`, `:241`, `:388` · `VuePrincipaleCapture:317` ·
`ParcoursJoueurNeufCapture:176` · `NavigationPlayModeTests:119` · `CharpenteMontageLocataires:213` ·
`DistrictInteriorDiorama:137`. Les 4 qui survivent : `CoffrePlayModeTests:64` et
`RetourGpLotB:753` (`CoffreFerme`), `MenuPlusGeometrie:115` (`MenuPlus`),
`ParcoursJoueurNeufCapture:324` (`AccueilExceptionQueue`) — tous posés par le shell. **9 + 4 = 13.** ✔

**La partition des 30 locataires, recomptée :**
```
rg -ln 'mountParent != null \? transform'  Assets/Scripts --glob '*.cs' | wc -l   → 9    (F1)
rg -ln 'mountParent != null \? mountParent' Assets/Scripts --glob '*.cs' | wc -l  → 11   (F2)
rg -n 'class \w+ *:[^{]*IShellTenant'       Assets/Scripts --glob '*.cs' | wc -l  → 30   (total)
```
⇒ F3 = 30 − 9 − 11 = **10**. La table du §1 est exacte.

**Les 6 ancres textuelles du §2(h), toutes vérifiées uniques et au bon numéro :**
```
$ grep -n 'host = new GameObject\|host.transform.SetParent(ContentSlot\|PublierInsetsDuChrome();\|host.AddComponent<T>\|tenant.SetMountParent(\|entreeOnglet = RegieMouvement.Attacher\|premierMontageFait = false\|return ConstruireLocataire<T>(out _);' Assets/Scripts/Shell/AppShell.cs
1168 / 1177 / 1183 / 1184 / 1187 / 1503 / 1622 / 1693      (+ 1392, 2743 : autres PublierInsetsDuChrome ; 1922-1931 : NouveauPanneauAccueil)
```

**Régressions joueur — les six chemins demandés, tranchés :**
1. **Fonds plein écran sous les barres** : `ContentSlot` couvre tout le canvas **par conception**
   (`AppShell.cs:1178-1182`, commentaire lu : « pour qu'un fond plein écran passe SOUS les barres ») ;
   un hôte étiré 0→1 offsets 0 a le **même rect** ⇒ rien ne bouge. ✔
2. **Insets** : `PublierInsetsDuChrome()` (`:1183`) publie dans un statique lu par
   `ShellChrome.TopInsetPx` / `BottomInsetPx` (vu à l'usage, `CityMapController.cs:1020-1022`) et
   précède `AddComponent<T>` (`:1184`) ⇒ rien à déplacer, et l'hôte ne doit surtout pas les porter. ✔
3. **Ordre de fratrie / ④ au-dessus** : l'index de l'hôte est figé à `:1177`, les panneaux naissent à
   `:1922-1923` une frame plus tard ⇒ cadets **sans dépendre du timing**. ✔ (et c'est ce qui crée B4.)
4. **`CityMap:449` au cold-open** : traité en MAJOR-3 ci-dessus — **pas de régression**, et le design
   a raison de ne PAS porter l'appel sur l'hôte. ✔
5. **Raycasts** : un `RectTransform` nu ne porte aucun `Graphic` ⇒ aucune nouvelle cible. Le
   `CanvasGroup` que pose la régie a `blocksRaycasts = true` par défaut (il ne bloque pas) ; le
   « α 0 mais cliquable » pendant 160 ms est **déclaré** (Q-f, TD-956 laissé OUVERT) et c'est déjà le
   régime du chemin d'onglet. ✔
6. **F4 cold-open + relance du coffre** : `RouvrirLeCoffre` (`:1685-1694`) pose
   `relanceApresFermeture = true` puis `premierMontageFait = false` (`:1693`) ; les deux branches
   `pasEncoreActive` (`:1074-1079`) et `pasEncoreActiveEchec` (`:940-945`) font `ActivateTab(Empire)`
   **puis** `MonterLAccueil()`. Un drapeau sœur remis à `false` à la même ligne couvre donc le
   lancement **et** la relance. ✔ **`DashboardController` (Dashboard)** : S5 l'exclut, m2 ne corrige
   qu'un nombre. ✔
7. **`CoffrePlayModeTests.cs:66`** (`Assert.AreEqual(1, shell.ContentSlot.childCount)`) : vérifié dans
   le corps — à ce point tout est démonté et seul `CoffreFerme`, posé par le shell, demeure ⇒
   **inchangé** par le lot (le compte ne peut que baisser, et il est déjà à son plancher). ✔

**`RegieMouvement.Attacher`** : `ShellContracts/Mouvements/RegieMouvement.cs:70` →
`public static Handle Attacher(Entree e, RectTransform cible, Reglage r, Action<Handle> quandFini = null)`
⇒ le cast du §2(a).4 est bien **nécessaire**, et `:1503` exige que `ContentSlot` soit un
`RectTransform` (il l'est). ✔

---

## 6. Auto-audit du verdict

- **J'ai réellement ouvert le corps** de : `AppShell.cs` (`1153-1200`, `1486-1496`, `938-950`,
  `1070-1100`, `1685-1700`, `1851-1935`, `2035-2052`), `CaptureSousShell.cs` (`215-248`, `288-340`,
  `358-392`, `470-500`, `604-618`), `CityMapController.cs` (`435-455`, `1018-1030`),
  `DistrictInteriorScreenController.cs` (`294-312`), `CarteVillePlayModeTests.cs` (`200-250`),
  `AppShellPlayModeTests.cs` (`236-250`), `NavigationPlayModeTests.cs` (`112-126`),
  `MenuPlusGeometriePlayModeTests.cs` (`228-275`), `ConflitDesignSystemCapturePlayModeTests.cs`
  (`72-100`), `FamilleCapturePlayModeTests.cs` (`95-125`), `CoffrePlayModeTests.cs` (`55-70`),
  `PlancheEcransManquantsCapturePlayModeTests.cs` (`100-135`, `165-180`),
  `PlancheEcransCapturePlayModeTests.cs` (`195-212`), `RegieMouvement.cs:70`, `CLAUDE.md` du client.
- **Je n'ai lancé aucun test** : ni Unity, ni PlayMode, ni E2E, ni `typecheck-hors-porte.py`. Aucune
  écriture hors ce fichier, aucun `git switch`, aucun démontage.
- **Ce que je n'asserte PAS** : (a) que `AccueilLaSuite` porte ou non des `Graphic` dans l'état de la
  planche — B4 est construit pour en être **indépendant** (il repose sur `AccueilHlCard`, dont
  l'encre est prouvée par la garde de teintes qui la mesure) ; (b) que `planche_l_accueil` est verte
  aujourd'hui — je le **suppose** depuis le fait qu'elle est dans la suite et que ni la revue n°1 ni la
  n°2 ne la signalent rouge ; si elle est déjà rouge, B4 devient une dette, pas un BLOCKING ; (c) le
  temps de montage des 30 locataires de S10 (NON MESURÉ #4 du design, que je laisse ouvert).
- **Si l'auteur réfute B4 avec evidence** — p. ex. en montrant que `ecran.transform` pour
  `monter: false` n'est **pas** l'hôte, ou que les panneaux de ④ naissent **avant** l'hôte — je le
  lâche. La commande qui tranche, sans Unity : relire `CaptureSousShell.cs:249-262` (comment `ecran`
  est résolu) et l'ordre `:1177` / `:1922-1923`. Je l'ai fait dans les deux sens ; il me rend l'hôte,
  et l'hôte en premier.
- **Je n'ai pas relu** : le canon `global_conventions_core.md` (absent de cet arbre, le design le dit),
  `Tools/lister-parties-propres-des-ecrans.py` (fermé par la revue n°2, non rejoué), ni la
  provenance de la plage TD-1170..1179 (fermée par la revue n°2 ; j'en prends acte sans l'asserter).

⇒ **NOT_APPROVED.** Un seul BLOCKING, et il se ferme en calculant le rang de l'hôte pour les 5 sites
`nomFeuille` — pas par un tour de design. Les 3 IMPORTANT sont des notes à porter dans la v4 ; les 3
MINOR ne demandent rien.
