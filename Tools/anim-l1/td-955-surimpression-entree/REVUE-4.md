# Revue ⊥ n°4 — TD-955, périmètre BORNÉ : `DESIGN.md` §2(d) + S11, `CaptureSousShell.cs`, les 5 sites `nomFeuille`

Cible : `DESIGN.md` @ `0b430894` (branche `design/td-955-surimpression-entree`, worktree
`~/project/mafia-unity-design-surimpression`, base `c70d6040`). Relecteur neuf — ni auteur, ni l'un des
trois relecteurs précédents. **Aucun test lancé** (statique seul, ruling 07/10 + V14).
Périmètre fixé par l'orchestrateur : §2(d), S11, `Assets/Tests/PlayMode/CaptureSousShell.cs`
(`:243`, `:250`, `:292-317`, `:366-374`, `:487-492`, `:604-615`), et les sites `nomFeuille`.
Hors périmètre : rien signalé.

---

## VERDICT : **NOT_APPROVED** — 1 BLOCKING, 3 MINOR

| Q | réponse | en un mot |
|---|---|---|
| **Q1** `planche_l_accueil` passe-t-elle après le lot ? | **OUI** pour toutes les gardes d'**ARBRE** · **NON MESURÉ** pour la garde d'**IMAGE** `:574` | le lot rallume un fond plein écran sur cette planche, et le design ne le dit pas ⇒ **BLOCKING-1** |
| **Q2** les 4 autres planches `nomFeuille` passent-elles ? | **OUI** | feuille trouvée sous l'hôte, et dernier enfant ⇒ court-circuit `:370` |
| **Q3** le remède restitue-t-il le contrôle d'occultation là où il mordait ? | **OUI** · l'affirmation est **VRAIE sur le fond**, avec une **citation fausse** | `:487-492` n'éteint pas « par différence » (MINOR-2) |
| **Q4** S11 rougit-il réellement sur le monde réel ? | **OUI** | `AccueilExceptionQueue` porte ≥ 4 `Graphic`, et il est au-dessus |

---

## 0. Ce qui a été réellement lu (auto-audit)

Chaque affirmation ci-dessous a été vérifiée **corps ouvert**, jamais depuis un design voisin ni
depuis une sortie de terminal proxifiée (socle §6). Commandes et lignes citées intégralement.

```
$ cd ~/project/mafia-unity-design-surimpression && git rev-parse HEAD
0b43089494cd062f9ab58694f4bbefa1dae16706

$ grep -rn 'nomFeuille:' --include='*.cs' .
Assets/Tests/PlayMode/PlancheEditeurDeReglesCapturePlayModeTests.cs:136:                nomFeuille: "LieutenantSheet",
Assets/Tests/PlayMode/PlancheEcransManquantsCapturePlayModeTests.cs:121:                nomFeuille: "AccueilHlCard",
Assets/Tests/PlayMode/PlancheEcransManquantsCapturePlayModeTests.cs:127:                nomFeuille: "AutonomyInboxSheet");
Assets/Tests/PlayMode/PlancheEcransManquantsCapturePlayModeTests.cs:176:                nomFeuille: "LieutenantSheet");
Assets/Tests/PlayMode/PlancheEcransCapturePlayModeTests.cs:207:            }, echecs, nomFeuille: "LieutenantSheet");
Assets/Tests/PlayMode/PlancheEcransCapturePlayModeTests.cs:234:                                                               nomFeuille: nomFeuille);
$ … | wc -l
6
```

**[n1] du design CONFIRMÉ, et classé, pas seulement vu** (socle §4.5). `:234` est bien un passe-plat ;
j'ai ouvert son corps **et énuméré ses appelants**, ce qu'aucune des trois revues précédentes n'écrit :

```
$ grep -n 'Capturer<' Assets/Tests/PlayMode/PlancheEcransCapturePlayModeTests.cs
124: Capturer<CompressionScreenController>(…, echecs);      ← nomFeuille = null (défaut :228)
125: Capturer<InspectionScreenController>(…, echecs);        ← null
126: Capturer<PrecinctScreenController>(…, echecs);          ← null
127: Capturer<ProfileScreenController>(…, echecs);           ← null
128: Capturer<TutorialScreenController>(…, echecs);          ← null
129: Capturer<SellingScreenController>(…, echecs);           ← null
132: Capturer<SettingsScreenController>(…, echecs);          ← null
146: Capturer<ShopScreenController>(…, echecs);              ← null
160: Capturer<DelegationScreenController>(…, echecs);        ← null
167: Capturer<DemolitionScreenController>(…, echecs);        ← null
194: Capturer<LieutenantScreenController>(shell, "signer_l_ordre", …
207:                                     }, echecs, nomFeuille: "LieutenantSheet");
225: private IEnumerator Capturer<T>(…, string nomFeuille = null)
```

⇒ **11 appels du passe-plat, 1 seul porte un `nomFeuille`** (`:194-207`, le site ⑧ du design).
Population effective = **5 sites**, exactement la liste du §2(d). ✔

---

## 1. BLOCKING-1 — `planche_l_accueil` : le lot RALLUME le fond plein écran du Dashboard, et le design ne le dit pas

### 1.1 La mesure, trois faits lus un par un

**(a) `gardes` ne contient PAS `DashboardBackdrop`.** `CaptureSousShell.cs:475-485`, recopié :

```
475            var gardes = new HashSet<Transform> { ecran.transform, racine };
476            foreach (string n2 in freresAttendusAuDessus ?? new string[0])
477                for (int k = 0; k < shell.ContentSlot.childCount; k++)
478                    if (shell.ContentSlot.GetChild(k).name == n2) gardes.Add(shell.ContentSlot.GetChild(k));
479            // Le voile de fond de l'écran, s'il en a un : même préfixe que sa feuille.
480            if (!string.IsNullOrEmpty(nomFeuille) && nomFeuille.EndsWith("Sheet"))
481            {
482                string nomVoile = nomFeuille.Substring(0, nomFeuille.Length - 5) + "Backdrop";
483                for (int k = 0; k < shell.ContentSlot.childCount; k++)
484                    if (shell.ContentSlot.GetChild(k).name == nomVoile) gardes.Add(shell.ContentSlot.GetChild(k));
485            }
```

Pour `planche_l_accueil`, `nomFeuille == "AccueilHlCard"` — **ne se termine pas par `Sheet`** ⇒ la branche
`:480-485` **ne s'exécute pas**. `gardes` = `{ Tenant_DashboardController , AccueilHlCard , AccueilExceptionQueue }`.

**(b) `DashboardBackdrop` est ACTIF, plein écran, et porte la ville de nuit.**
`Assets/Scripts/Operational/Dashboard/DashboardController.cs:644-684` :

```
644            GameObject backdrop = NewUI("DashboardBackdrop", root);
645            Stretch((RectTransform)backdrop.transform, Vector2.zero, Vector2.zero);
646            backdrop.AddComponent<Image>().color = SurfaceBg;
…            (sous `backdrop` : ZoneDuFond → PlancherDuFond, FondDeVille, VoileDeScene, :651-676)
677                fondDeVille = zone;                                    // on active/éteint la zone entière
678                fondDeVille.SetActive(FeuilleMasquee);
682            GameObject card = NewUI("DashboardSheet", root);
684            if (FeuilleMasquee) card.SetActive(false);
```

`DashboardBackdrop` n'est **jamais** désactivé (seuls `fondDeVille` et `card` le sont), et
`FeuilleMasquee` **vaut vrai sur le chemin canon** — `DashboardController.cs:103-109` :

```
103        public void MasquerLaFeuille()
104        {  (105) FeuilleMasquee = true;
107            if (feuille != null) feuille.SetActive(false);
108            if (fondDeVille != null) fondDeVille.SetActive(true);
```

appelée par `Assets/Scripts/Shell/AppShell.cs:532  accueil.MasquerLaFeuille();` (dans `MonterLAccueil`,
le point de passage des trois sites qui montent l'Accueil, `:528`). ⇒ à l'instant de la capture :
`DashboardSheet` **inactif**, `ZoneDuFond` (ville + plancher + voile) **actif**, `DashboardBackdrop` **actif**.

**(c) le lot déplace `DashboardBackdrop` DANS la garde.** `root` = `mountParent`
(`DashboardController.cs:640-641`), et le geste n°3 du §2(a) fait passer
`tenant.SetMountParent(ContentSlot)` → `SetMountParent(hostRect)` (`AppShell.cs:1187`).

| | `DashboardBackdrop` + `ZoneDuFond` | sort-il de `:487-492` ? |
|---|---|---|
| **AVANT le lot** | enfant **direct** de `ContentSlot`, absent de `gardes` | **ÉTEINT** le temps du rendu (`:490-492`) |
| **APRÈS le lot** | enfant de `Tenant_DashboardController`, qui **est** dans `gardes` | **jamais parcouru** ⇒ **reste allumé** |

`:487-492`, recopié — la boucle ne parcourt que les enfants **directs** :

```
487            for (int k = 0; k < shell.ContentSlot.childCount; k++)
488            {
489                Transform f = shell.ContentSlot.GetChild(k);
490                if (gardes.Contains(f) || !f.gameObject.activeSelf) continue;
491                f.gameObject.SetActive(false);
```

⇒ **`planche_l_accueil` gagne, après le lot, un fond de ville plein écran qu'elle n'a pas aujourd'hui.**
C'est une conséquence **prouvée**, pas une hypothèse.

### 1.2 Pourquoi c'est BLOCKING et pas un détail

Ce n'est pas la garde de fratrie (`:367-389`) qui est en cause — elle est bien inchangée (Q3, §3
ci-dessous). C'est que **le §2(d) rend un verdict par planche** (« **VERT, et le contrôle MORD** »,
`DESIGN.md:179`) **en n'instruisant qu'une seule des gardes de `CapturerLocataire`**. Or le lot change
l'entrée d'une **autre** garde de la même planche, et celle-là lit **l'IMAGE** :

`CaptureSousShell.cs:574  EchelleDuChromeOuEchoue(tex, largeur, hauteur, nom, echecs);` — corps `:62-90` :

```
 66            for (int d = 0; d < 60; d++)
 68                int y = hauteur - 1 - d;
 70                for (int x = 40; x < 340 && x < largeur; x++)
 72                    Color c = tex.GetPixel(x, y);
 73                    if (c.r + c.g + c.b > 3f * 0.372f) n++;
 75                if (n > 3) { if (debut < 0) debut = d; fin = d; }
 84            int capitale = fin - debut + 1;
 87            if (Mathf.Abs(capitale - 19) > 2)
 88                echecs.Add($"{nom} : le chrome est rendu à {capitale / 19f:F3}× …
```

Elle compte des pixels **clairs** dans la bande `y ∈ [h-60, h)`, `x ∈ [40, 340)` — et le bandeau
**ne porte aucun aplat opaque** : `TopBarController.cs:988-989`, recopié,
« ⛔ **PLUS D'APLAT**. `surfaceRow` peignait un pavé gris-vert derrière l'action de tête — le seul
rectangle plein de tout l'écran, et le canon n'en porte aucun ». Ce que cette garde mesure est donc,
en partie, **ce qu'il y a DERRIÈRE le bandeau** — c'est-à-dire exactement l'objet que le lot rallume.

Et c'est **la seule** garde de l'image à cet endroit : `grep -rn 'EchelleDuChromeOuEchoue' Assets/` ⇒
**2 hits, 1 définition + 1 appel** (`CaptureSousShell.cs:62` et `:574`) — aucun autre harnais ne la joue
ailleurs, donc **aucune planche existante ne constitue un témoin** pour « le chrome lu par-dessus le fond
de ville ». La planche du dépôt `Assets/Screenshots/planche_l_accueil_1080x2400.png`, ouverte, montre
aujourd'hui un bandeau sur **fond noir** : c'est le monde d'AVANT le lot, pas un témoin d'après.

**La conséquence sur S11 est directe, et c'est ce qui en fait un BLOCKING** : S11 déclare
(`DESIGN.md:358`) « **le retrait du nom EST le contrôle positif : remis, la planche repasse au vert** ».
Si la planche est rouge pour la garde d'image, **la moitié inverse de S11 ne peut pas se lire** — le
contrôle devient **confondu** (socle §5-(4) : un contrôle positif dont le témoin n'est pas inerte
n'attribue rien). C'est précisément le critère de l'orchestrateur : *« rend un contrôle vacant sans le dire »*.

### 1.3 La CLASSE, comptée sur toute la population (jamais la seule instance)

**Classe** : « planche capturée par `CapturerLocataire` dont une partie du locataire, enfant direct de
`ContentSlot` et ACTIVE, était **éteinte** par `:487-492` avant le lot et ne l'est plus après ».
Un membre y entre ssi cette partie n'est ni `racine`, ni le `<feuille>Backdrop` de la convention
`:480-485`, ni un `freresAttendusAuDessus`. Balayage des **5** sites `nomFeuille` + les 11 appels sans
`nomFeuille` (donc `racine == ecran.transform == l'hôte`, toutes leurs parties déjà sous une garde) :

| planche | `nomFeuille` | parties sous `mountParent` | couvertes par `gardes` AVANT le lot ? | classe |
|---|---|---|---|---|
| `l_accueil` `:121` | `AccueilHlCard` (**ne finit pas par `Sheet`**) | `DashboardBackdrop`(+ville), `DashboardSheet`(inactif) | **NON** — `:480` ne se déclenche pas | **MEMBRE** |
| `l_autonomie` `:127` | `AutonomyInboxSheet` | `AutonomyInboxBackdrop` `:420`, `AutonomyInboxSheet` `:429` | oui : `racine` + convention `:482` | hors |
| `la_famille` `:176` | `LieutenantSheet` | `LieutenantBackdrop` `:1299`, `LieutenantSheet` `:1304` | oui, idem | hors |
| `l_editeur_de_regles` `:136` | `LieutenantSheet` | idem | oui, idem | hors |
| ⑧ `signer_l_ordre` `:207` | `LieutenantSheet` | idem | oui, idem | hors |
| les 11 sans `nomFeuille` | — | bâties **sur l'hôte** (F1) ⇒ `ecran.transform` ∈ `gardes` | oui | hors |

⇒ **population de la classe = 1**, et c'est `planche_l_accueil` — la seule planche que le §2(d)
désigne comme celle où le contrôle mord. Le compte est **fermé** : la classe n'a pas d'autre membre.

### 1.4 Ce qui ferme le BLOCKING (aucun tour de revue supplémentaire nécessaire)

Deux options, les deux **statiques**, au choix de l'auteur :

1. **Le dire et le mesurer** : ajouter au tableau du §2(d) la ligne manquante (« après le lot,
   `DashboardBackdrop` + `ZoneDuFond` ne sont plus éteints pendant la capture ⇒ l'image de
   `planche_l_accueil` change »), et **déclarer la falsifiable** : au gate de tranche, lire la ligne
   `[CHROME-CAPITALE] l_accueil 1080x2400 capitale=… px` (`CaptureSousShell.cs:85-86`) et exiger
   `|capitale − 19| ≤ 2`. S11 **doit alors être joué après** cette lecture, sinon son inverse est confondu.
2. **Garder l'image identique** : étendre la convention `:480-485` au cas « `racine` n'est pas sous
   `ecran.transform` » en éteignant explicitement les enfants de l'hôte qui ne sont ni `racine` ni
   déclarés. Plus sûr pour la planche, mais c'est une modification **de plus** dans `CaptureSousShell.cs`.

L'option 1 suffit et est la **conservatrice** (socle §4.11) : elle ne touche pas le harnais.

---

## 2. Q1 — le détail, garde par garde

**OUI** pour toutes les gardes d'**arbre** ; voici pourquoi, chacune vérifiée.

**(1) Résolution de `ecran` — `:250`.** `ecran = shell.ContentSlot.GetComponentInChildren<T>(true)`,
récursif. Le composant est posé **sur l'hôte** : `AppShell.cs:1168` `host = new GameObject($"Tenant_{typeof(T).Name}")`,
`:1177` `host.transform.SetParent(ContentSlot, false)`, `:1184` `T tenant = host.AddComponent<T>();`.
⇒ `ecran.transform` **est l'hôte**, avant comme après le lot (le geste n°1 ajoute un `RectTransform`, il
ne déplace rien). L'affirmation du design `DESIGN.md:168` est **VRAIE**. ✔

**(2) Résolution de la feuille — `:292-317` + le remède [B1].** `AccueilHlCard` n'est **pas** construit
par le locataire : `AppShell.cs:1872` / `:1895` → `NouveauPanneauAccueil` → `:1922-1923` :

```
1922            GameObject host = new GameObject(nom, typeof(RectTransform));
1923            host.transform.SetParent(ContentSlot, false);
```

⇒ il reste **frère de l'hôte**, enfant direct de `ContentSlot`, **inchangé par le lot** (le lot ne touche
que `ConstruireLocataire`, pas `NouveauPanneauAccueil`). La branche « frères » du remède [B1] le trouve.
Aucune collision de nom possible : il n'existe pas d'`AccueilHlCard` sous `Tenant_DashboardController`.
L'exigence « dans **chaque** itération » (`DESIGN.md:156-158`) est bien nécessaire et suffisante. ✔

**(3) Garde d'occultation — `:367-389`.** `racine` = `AccueilHlCard`, enfant direct de `ContentSlot` →
`parent` et `rang` **identiques** avant/après le lot. Le lot ne déplace **que vers le bas** (sous un hôte)
et n'ajoute rien à `ContentSlot` : aucun occultant neuf au-dessus de `AccueilHlCard`. ✔
Vérifié qu'aucun code ne remonte l'hôte du Dashboard au-dessus des panneaux :
`grep -n 'SetAsLastSibling|SetSiblingIndex|SetAsFirstSibling' DashboardController.cs` ⇒ **0 hit** ;
sur `AppShell.cs` ⇒ **2 hits**, `:2375` et `:2739`, tous deux `SetAsFirstSibling()` sur le voile de fondu
(donc **sous** la racine, hors de la fenêtre `rang+1 … childCount-1`). ✔
`AncrerSurLaLigne()` (`AppShell.cs:1831-1841`), ouvert : **repositionne** (`PoserBandeAccueil` /
`ReposerBandeAccueil`), **ne réordonne aucune fratrie**. ✔

**(4) Gardes de taille / canvas / encre — `:319-336`, `:393-397`, `:528-539`, `:589-591`.** Toutes portent
sur `racine` = `AccueilHlCard`, dont la géométrie est posée par `PoserBandeAccueil` **relativement à
`ContentSlot`** — inchangé. ✔

**(5) Extinction post-capture — `:604-615`.** `monter: false` ⇒ `avantMontage` (`:242-243`) est pris
**avant** `:245` et rien n'est monté ⇒ différence vide ⇒ `eteints == 0`. Inchangé par le lot. ✔

**(6) `EchelleDuChromeOuEchoue` — `:574`.** ⇒ **BLOCKING-1** ci-dessus.

---

## 3. Q2 — les 4 autres planches `nomFeuille` : **OUI**

Les trois contrôleurs concernés bâtissent **exactement deux** objets sous `mountParent`, le voile puis
la feuille, et **rien d'autre n'y est jamais parenté** (balayage du fichier entier, pas de l'extrait) :

```
$ grep -n ', root)|root\.|SetParent(root' Assets/Scripts/Operational/Autonomy/AutonomyInboxController.cs
420:            GameObject backdrop = NewUI("AutonomyInboxBackdrop", root);
429:            GameObject card = NewUI("AutonomyInboxSheet", root);
$ … Assets/Scripts/Operational/Lieutenant/LieutenantScreenController.cs
1299:            GameObject backdrop = NewUI("LieutenantBackdrop", root);
1304:            GameObject card = NewUI("LieutenantSheet", root);
$ grep -n 'mountParent' …/AutonomyInboxController.cs   → 408,409,410,416,417  (aucun autre parentage)
$ grep -n 'mountParent' …/LieutenantScreenController.cs → 1278,1279,1282,1295,1296  (idem)
```

⇒ après le lot, enfants de l'hôte = `[ <X>Backdrop , <X>Sheet ]`, la feuille est le **dernier** :
`rang == parent.childCount - 1` ⇒ **court-circuit `:370`**, la garde ne s'exécute pas. ✔
La branche « enfants de l'hôte » du remède [B1] la trouve dès la première itération. ✔

`LieutenantScreenController.cs:390` et `:1288` (`transform.SetAsLastSibling()`) portent sur **l'hôte**,
pas sur la feuille : ils ne peuvent pas déplacer `racine` dans sa fratrie. ✔ (Conforme au §2(f):238.)

Les `avantRendu` de `l_editeur_de_regles` (`:137-149`) et ⑧ (`:194-206`) s'exécutent à `:506-511`,
**après** la garde `:367-389` ; et `TrouverParNom(e.transform.parent, "LieutenantSheet")` (`:139`) part de
`ContentSlot` en **récursif** ⇒ trouve la feuille sous l'hôte sans modification. Le classement « SAUF »
du `DESIGN.md:196-199` est **exact**. ✔

**Avant le lot, ces 4 étaient déjà inertes** : chaque capture **empile** (rien n'est démonté, seulement
désactivé, `:604-615`), donc la feuille, créée en dernier, était le dernier enfant de `ContentSlot`.
L'énoncé `DESIGN.md:185-188` est **VRAI**, et **TD-1210** est le bon classement. ✔

---

## 4. Q3 — **OUI**, avec une citation fausse (MINOR-2)

**Première moitié — OUI, prouvée.** Le design RETIRE la prescription v3 : « le contrôle d'occultation
reste sur `racine` … **à l'identique** » (`DESIGN.md:171-173`). Rien dans le lot ne touche `:367-389`,
et pour `l_accueil` `racine`/`parent`/`rang` sont identiques bit pour bit (§2-(3) ci-dessus). ⇒ le
contrôle mord **exactement là où il mordait**. Le défaut de REVUE-3 §B4 est **fermé**. ✔

**« inerte sur les 4 autres, avant comme après »** — **VRAI**, mesuré en §3 ci-dessus. ✔

**« protégées par l'extinction par différence (`:243`, `:487-492`) »** — **la citation est fausse**, le
mécanisme est bon : voir MINOR-2.

**« rendue exacte par le lot »** — **VRAI**, et c'est le même fait que BLOCKING-1 vu de l'autre côté :
le lot empêche `:487-492` d'éteindre une partie **du locataire capturé**. Le design en tire le bénéfice
(les parties hors convention de nommage ne sont plus éteintes à tort) mais **n'en tire pas le coût**
(sur `l_accueil`, la partie en question est un fond de ville plein écran). Une seule et même propriété,
deux conséquences : le design n'en écrit **qu'une**.

---

## 5. Q4 — S11 : **OUI**, c'est un vrai contrôle positif (sous réserve de BLOCKING-1)

**(a) Le site existe et dit ce que le design dit.** `PlancheEcransManquantsCapturePlayModeTests.cs:117-122` :

```
117            yield return CaptureSousShell.CapturerLocataire<DashboardController>(
118                shell, "l_accueil", (e, _) => e.DashboardLoaded, echecs, monter: false,
121                nomFeuille: "AccueilHlCard",
122                freresAttendusAuDessus: new[] { "AccueilExceptionQueue" });
```

Seul site `monter: false` **avec** `freresAttendusAuDessus`. ✔

**(b) La condition d'entrée `rang != parent.childCount - 1` est RÉELLE, pas fabriquée.**
`AppShell.cs:1872`/`:1895` (`AccueilHlCard`) s'exécute **avant** `:1909`
(`NouveauPanneauAccueil<ExceptionQueuePanelController>("AccueilExceptionQueue", …)`), et les deux passent
par `:1923 SetParent(ContentSlot, false)` ⇒ `AccueilExceptionQueue` est **au-dessus**. ⇒ `:370` **ne
court-circuite pas**. Le reproche de REVUE-3 (la v3 injectait un frère) est **réglé** : plus rien n'est
fabriqué. ✔ (socle §5-(2) : le monde dégénéré qui rendrait la garde vraie — `AccueilHlCard` dernier —
n'est pas atteignable ici, et c'est **mesuré**, pas supposé.)

**(c) L'occultant a des `Graphic`, donc il n'est pas filtré par `:378 g == 0`.**
`ExceptionQueuePanelController.cs` — `BuildLayout()` est appelé **inconditionnellement** depuis
`Awake()` (`:63 private void Awake() => EnsureInitialized();`, `:65-71`), et pose sous `transform` :

```
504            GameObject rowsGo = new GameObject("Rows", typeof(RectTransform));
505            rowsGo.transform.SetParent(transform, false);
514            suivanteText = NewText(transform, "", 260);
518            emptyStateText = NewText(transform, Lib("file", "Aucune exception en attente"), 260);
520            ambianceText  = NewText(transform, "", 260);
523            viewAllGo = new GameObject("ViewAll", typeof(RectTransform));
524            viewAllGo.transform.SetParent(transform, false);
525            Image vaImg = viewAllGo.AddComponent<Image>();
```

`:377` compte avec `GetComponentsInChildren<Graphic>(true)` — **inactifs compris** ⇒ `g ≥ 4`
(3 `TextMeshProUGUI` + 1 `Image`) **quelle que soit la donnée**, file vide comprise. ✔
C'est ce qui rend S11 **non vacueux** : il ne dépend pas de l'état du back.

**(d) L'ordre interne garantit que c'est bien l'occultation qui rougit, pas autre chose.**
La garde est à `:367-389` et fait `yield break` à `:387` ; l'extinction qui, elle aussi, perdrait
`AccueilExceptionQueue` de `gardes` est à `:486-493`, donc **après**. ⇒ le retrait du nom rougit par
« **frère(s) NON DÉCLARÉ(S)** », message `:384-386`, **en le nommant** (`[{k}] {f.name} actif=… graphics=…`).
Aucune confusion possible avec une capture polluée. ✔

**Réserve, et elle est entière** : la moitié *inverse* de S11 (« remis, la planche repasse au vert »)
n'est lisible que si la planche est verte par ailleurs ⇒ **conditionnée à BLOCKING-1**.

---

## 6. MINOR

**MINOR-1 — l'inventaire du §2(c) prescrit encore de toucher la garde que le §2(d) a retirée.**
`DESIGN.md:144` et `:146`, recopiés :

```
| `CaptureSousShell.cs` | 292-317, **367-390** | harnais [B1] + [B3] |
**9 `Find` + 3 `.parent` + 3 messages + 1 vacuité = 16 lignes, 10 fichiers, + 1 harnais à deux endroits.**
```

Or `DESIGN.md:164` dit « **La garde d'occultation ne bouge PAS — la prescription de la v3 est RETIRÉE** »
et `:295` (§3) le confirme (« Seule la **résolution** de la feuille change »). Un coder qui exécute
l'inventaire littéralement rouvre exactement le défaut de REVUE-3 §B4. Reste MINOR parce que la
prescription **détaillée** (§2(d)) est explicite, datée et mesurée, et que la cellule renvoie à elle.
⇒ Corriger en `| CaptureSousShell.cs | 292-317 | harnais [B1] |` et « **+ 1 harnais à UN endroit** ».

**MINOR-2 — deux mécanismes confondus sous un seul nom.** `DESIGN.md:190-193` écrit
« l'extinction **par différence** (`:243`, puis `:487-492`) ». Ce sont **deux dispositifs distincts** :

- `:242-243` (`avantMontage`) alimente **`:609-615`** — extinction **par différence**, **après** le PNG ;
- `:486-493` éteint **par la liste `gardes`** (`:490 if (gardes.Contains(f) …) continue;`), **avant** le rendu.

La description qui suit (« tout enfant direct de `ContentSlot` qui n'est pas dans `gardes` ») est, elle,
**exacte** — c'est la seule l'étiquette et l'ancre `:243` qui sont fausses. Le fond de Q3 tient.
⇒ Écrire « l'extinction par la liste `gardes` (`:475-493`) » et laisser `:243`/`:609-615` à son propre rôle.

**MINOR-3 — un commentaire que S11 traverse et qui ment déjà.** `CaptureSousShell.cs:363-366` :
« un écran légitimement recouvert (**④ l'est, par les quatre panneaux de l'Accueil** …) doit le DÉCLARER ».
Le site `:122` n'en déclare **qu'un** (`AccueilExceptionQueue`), et le §5/S5 **[m2]** du design mesure
lui-même que `MonterPanneauxAccueil` n'en pose **jamais 4** (2, 2 ou 3 selon branche). Le commentaire est
antérieur au lot — mais c'est le bloc **même** que S11 exerce, et V17 demande de paraphraser un énoncé
faux au commit qui le traverse. ⇒ à ajouter à la liste du §2(e) **ou** à inscrire en dette nommée.

---

## 7. Auto-audit du verdict (socle : confirmer ce qu'on asserte)

- Tout compte avancé ici vient d'une **commande** collée ci-dessus ou d'une lecture `Read` bornée du
  corps ; aucun compte n'est repris d'un design, d'une revue précédente ou d'une sortie proxifiée (§6).
- Les fichiers ouverts corps compris : `CaptureSousShell.cs` (`:62-90`, `:215-330`, `:355-400`,
  `:463-512`, `:513-600`, `:604-618`), `PlancheEcransManquantsCapturePlayModeTests.cs:100-181`,
  `PlancheEcransCapturePlayModeTests.cs:124-235`, `PlancheEditeurDeReglesCapturePlayModeTests.cs:110-150`,
  `AppShell.cs` (`:1155-1198`, `:1831-1932`, `:1940-1964`), `DashboardController.cs` (`:98-115`, `:640-690`),
  `LieutenantScreenController.cs:1283-1317`, `AutonomyInboxController.cs:408-430`,
  `ExceptionQueuePanelController.cs` (`:63-95`, `:491-526`), `TopBarController.cs:987-990`.
- **Aucun test, aucun PlayMode, aucun docker n'a été lancé** (V5, V14, ruling 07/10). BLOCKING-1 est
  établi **statiquement** sur un changement de **l'entrée** d'une garde, et il dit explicitement que
  **la sortie** de cette garde n'est pas mesurée — c'est pour cela que le remède demandé est une ligne
  de design + une falsifiable, pas un rejeu.
- Les 3 revues précédentes n'ont pas été reprises comme evidence ; seul REVUE-3 §B4 a été lu, pour
  savoir **quel** défaut le §2(d) prétend fermer — et il le ferme (Q3).

**NOT_APPROVED — 1 BLOCKING (BLOCKING-1), 3 MINOR. Un tour suivant ne relit que BLOCKING-1 et les
3 MINOR ; tout le reste du périmètre est APPROUVÉ et ne se rouvre pas.**
