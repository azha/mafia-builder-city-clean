# L2 — gestes de matière · REVUE ⊥ n°3 (v3, BORNÉE)

**Cible** `Tools/anim-l2-gestes-matiere/DESIGN.md` @ `2bc640d3`, branche `design/anim-l2-gestes-matiere`,
base `0034237b`, worktree `~/project/mafia-unity-design-anim-l2` (V8 : tout `grep`/`sed`/`python3` part
d'ici). Revue précédente `REVUE-2.md` @ `d71e5b36`. Delta relu : `git diff d71e5b36..2bc640d3`
(**118 insertions / 108 suppressions, 1 fichier**).
**Périmètre reçu** : les 2 BLOCKING + 2 MAJOR de la r2, plus le delta. Rien d'autre n'est rouvert.
**Relecteur neuf** : je n'ai écrit aucune ligne de ce design. Aucun `.cs` n'est touché par le commit.

## VERDICT : **APPROVED** — 0 BLOCKING, 3 MAJOR, 5 MINOR

Les deux BLOCKING de la r2 sont **fermés contre le corps**, valeur par valeur, et les deux MAJOR sont
tranchés. Les 3 MAJOR ci-dessous sont des **notes** (ruling 07/10 : pas de tour de revue de plus) ;
les 5 MINOR sont des dettes de fin de tranche.

---

## 1. ⊥B1 — les 9 épingles, chacune RE-DÉRIVÉE du corps · **FERMÉ**

**Le mécanisme, relu seul (jamais depuis le design).**

```
$ python3 -c "… RegieInterne.cs …"
240 '            float b = hasAbs ? absVal : baseF;'
241 '            float v = (b + add) * mul;'
154 '        private void LireBase()'
160 '                case Propriete.TranslationY: baseF = rt.anchoredPosition.y; ecrit = baseF; break;'
161 '                case Propriete.Rotation: baseF = Mathf.DeltaAngle(0f, rt.localEulerAngles.z); …'
166 '        }'
$ sed -n '158,160p' Regie.cs
            if (q.utilise && q.p == p && ReferenceEquals(q.rt, cible) && q.ecritValide && q.occupant >= 0)
            {
                valeur = q.ecrit;
$ sed -n '338,351p' Regie.cs        # ValeurCanal
                case Mode.Additif:
                    v *= p.reg.KAmp;
                    if (c.EstTranslation) v *= p.reg.KDepl;
                    return v;
                case Mode.Multiplicatif:
                    return 1f + (v - 1f) * p.reg.KAmp;
```

⇒ `ValeurEcrite` rend bien la **composée**, `LireBase` est bien `:154-166`, et avec `KAmp = 1` un
`Multiplicatif` rend sa propre valeur, un `Additif` de translation la multiplie par `KDepl = PxD(1f)`.
Les ancres `RegieInterne.cs:238-241`, `:154-166`, `:119-121`, `Regie.cs:152-165` / `:158` / `:160`,
`Modele.cs:196` / `:203` sont **exactes à la ligne**.

**Les 5 canaux `Additif` (4 entrées) — bases recopiées du fichier, pas du design (V15) :**

| canal | base, lue au corps | début → fin re-dérivé | design | ⊥ |
|---|---|---|---|---|
| ⑤ `Rotation` +5 | `:146 private const float InclinaisonCarteDeg = 2f;` posé `:584` | **+7° → +2°** | +7 → +2 | ✓ |
| ⑯ cachet `Rotation` +6 | `:1293 rt.localRotation = Quaternion.Euler(0f, 0f, 14f);` | **+20° → +14°** | +20 → +14 | ✓ |
| ⑨ cachet `Rotation` +6 | `:482 crt.localRotation = Quaternion.Euler(0f, 0f, 8f);` | **+14° → +8°** | +14 → +8 | ✓ |
| ⑩ `TranslationY` 48·KDepl | `:532 frt.anchoredPosition = new Vector2(0f, -PxD(translateYCss));` · `translateYCss` 6 / −CssCarteLeve / 6 (`:382`/`:384`/`:386`, `:316 CssCarteLeve = 8f`) ⇒ −PxD(6) · **+PxD(8)** · −PxD(6) | **PxD(42) · PxD(56) · PxD(42) → les bases** | idem | ✓ |
| ⑩ `Rotation` +9 | `:533 frt.localRotation = Quaternion.Euler(0f, 0f, -rotationCss);` · `rotationCss` −5 / 0 / +5 ⇒ **+5 · 0 · −5** (`DeltaAngle(0, 355) = −5`) | **+14° · +9° · +4° → les bases** | idem | ✓ |

**Les 4 `Alpha` `Multiplicatif` — la base 1 n'est pas supposée, elle est MESURÉE** (c'est le point que
le design pouvait rater : un `CanvasGroup` préexistant donnerait une base ≠ 1 et une épingle `0 → 1`
fausse) :

```
$ for f in DecisionDetailScreenController DailyReviewScreenController \
           ExceptionQueueController ExceptionDetailController; do grep -n "CanvasGroup" …; done
=== DecisionDetailScreenController.cs      (aucun hit)
=== DailyReviewScreenController.cs
94:            public CanvasGroup Bulle;
443:            CanvasGroup bulleGroupe = bulle.AddComponent<CanvasGroup>();
=== ExceptionQueueController.cs
610:            if (parti) a.AddComponent<CanvasGroup>().alpha = 0.28f;
611:            else if (!premier) a.AddComponent<CanvasGroup>().alpha = 0.78f;
=== ExceptionDetailController.cs           (aucun hit)
```

Les 4 hôtes (`carteRoot`, `tamponCachet` `:1286`, « Cachet » `:477`, les 3 « Face » `:528`) **ne
portent aucun `CanvasGroup`** : les deux seuls du dépôt sur ces écrans sont la « Bulle » `:443` (hôte
d'un `Transitionner`, où `hasAbs` rend la base sans objet) et le « Parti » `:610-611`. Donc
`cgPose = true`, `baseF = cg.alpha = 1` (`:119-121`), épingle **0 → 1** ✓ — et la restitution rend bien
1, pas `baseF`, par `:348 case Propriete.Alpha: if (cg != null) cg.alpha = cgPose ? 1f : baseF;` : la
phrase de D1 sur le `CanvasGroup` **préexistant** est exacte au ternaire.

**Les 3 `Transitionner`** : `hasAbs` ⇒ `v = absVal` (`:240`), bases sans objet. jeton `0 → 12` (`:667`),
bulle `1,00 → 0,72` (`:658`), part `de → 0,28` (`:610`). ✓

⇒ **9 valeurs sur 9 justes.** GL2-2 n'épingle plus une amplitude contre une absolue (§5 q8) et ne se
satisfait plus en cassant la géométrie. ⊥B1 fermé.

## 2. ⊥B2 — l'ordre réel des appels, et tous les écrivains · **FERMÉ**

```
$ sed -n '435,452p' ExceptionQueueController.cs
435:        private IEnumerator ApresPuisRecharger(ExceptionCardDto c, string issue)
436:        {
437:            trancheeCarte = c; trancheeIssue = issue;
438:            garderTranchee = true;
439:            yield return LoadQueue();
440:        }
442:        private void MontrerApres(ExceptionCardDto c, string issue) =>
443:            StartCoroutine(ApresPuisRecharger(c, issue));
447:        public void PoserApresPourTest(ExceptionCardDto tranchee, string outcome, ExceptionCardDto[] fileRechargee)
450:            trancheeCarte = tranchee; trancheeIssue = outcome;
451:            Cards = fileRechargee ?? System.Array.Empty<ExceptionCardDto>();
```

**(a) L'ordre.** `:437-438` est **synchrone, avant le premier `yield`** (`:439`). Toute entrée dans
`ApresPuisRecharger` exécute donc le mémo **avant** que `LoadQueue()` ne touche `Cards`. ✓

**(b) Les écrivains de `Cards`, comptés** :

```
$ grep -n "Cards" ExceptionQueueController.cs
38:        public ExceptionCardDto[] Cards { get; private set; } = Array.Empty<ExceptionCardDto>();
193:            Cards = cards;                      # LoadQueue
369:            Cards = cartes ?? …;                # RendrePourTest
451:            Cards = fileRechargee ?? …;         # PoserApresPourTest
```

**3 affectations** (plus l'initialiseur de champ `:38`) — aucune entre le geste et `:437`. La liste
d'AVANT est bien celle que `:437` voit. ✓

**(c) Les écrivains de `trancheeCarte`** :

```
$ grep -n "trancheeCarte\|garderTranchee\|MontrerApres\|ApresPuisRecharger" …
177:            if (!garderTranchee) { trancheeCarte = null; trancheeIssue = null; }
249:                MontrerApres(carte, issue);          # detail.SurResolution (⑩)
271:                    … c.exception_id == trancheeCarte.exception_id) { trancheeCarte = null; … }
437 / 450                                               # les 2 seules poses non nulles
910:                yield return ApresPuisRecharger(c, DerniereIssue);   # ResoudreLaSuggestion
```

⇒ **2 chemins de production** (`:910`, `:249`) + **1 couture** (`:447-452`), exactement le compte du
design. Et la carte tranchée appartient **toujours** à la `Cards` d'avant : `:608
ba.onClick.AddListener(() => OpenDetail(carteDeCetAttendant));` capture `Cards[i]` par valeur (`:579
Attendant(Cards[i], …, premier: i == 0, …)`), et le second appelant d'`OpenDetail` (`:839 surTap: () =>
OpenDetail(carte)`) capture `Cards[0]` (`:823`). La recherche par `exception_id` (idiome `:271`) rend
donc toujours un rang. ✓

**(d) GL2-1 rougit-elle avec un `de` figé ?** `:579` ne passe `premier: true` qu'à `i == 0` ; `:611
else if (!premier) a.AddComponent<CanvasGroup>().alpha = 0.78f;`. Scénario dimensionné « 3 attendants,
résolution de **i = 1**, par `:249` » ⇒ rang 1 ⇒ `de` attendu **0,78**. Un `de` figé à 1,00 est à
0,22 de l'épingle, soit **112 × `EpsAlpha`** (`1f/512f`, `MouvementTunables.cs:61`) : la garde rougit,
et elle ne peut pas être vraie par unicité. ✓ CAT `:577` est rendu juste, et la prémisse portée par le
commentaire `:574-575` est abandonnée. ⊥B2 fermé.

## 3. MAJOR de la r2 — tranchés

**M1 (`Reglage`).** La cellule de ⑩ porte maintenant `new Reglage(phaseS, 1f, 1f, PxD(1f), 0f, 0f)` et
`AvecPhase` n'apparaît plus que comme interdit. Signature **recopiée du corps** (V15) :
`Modele.cs:196 public Reglage(float phaseS, float kAmp, float kDuree, float kDepl, float dx, float
chute)` ⇒ l'ordre des 6 arguments de la cellule est juste, et `:203 AvecPhase(phaseS) => new
Reglage(phaseS, 1f, 1f, 1f, 0f, 0f)` force bien `KDepl = 1`. ✓

**M2 (`Carte` rend son `Face`).** Le changement **est complet pour ses appelants** — mesuré :

```
$ grep -n "Carte(" ExceptionDetailController.cs
381 / 383 / 385   Carte(main.transform, …)      # les 3 de la main : capturent le Face
431 / 433         Carte(deplie.transform, …)    # le talon déplié : ignorent le retour
521               private void Carte(Transform parent, …)
```

En C#, un appel dont on jette la valeur de retour est une instruction valide : passer `void` →
`RectTransform` **ne casse ni `:431` ni `:433`**. Le § 5 est donc exact sur le fond (voir m3 pour la
surface annoncée).

---

## 4. MAJOR (3) — des notes, pas un tour de revue

**M1 — l'épingle de `file.part` manque le NOMBRE dans la table qu'on recopie.** §2bis `:129` : « part
**de** → 0,28 ». La table du §2bis est la source de recopie des épingles (c'est son titre : « Les
valeurs épinglées ») ; pour le scénario dimensionné, la valeur est **0,78**, et elle ne vit qu'au §2
`:100` et au dimensionnement `:193-194`. Un coder qui recopie la table n'a pas de nombre.
⇒ Écrire `0,78 (rang 1, scénario GL2-1) → 0,28` dans la cellule. **Classe** : 1 cellule sur 7 ; les 6
autres portent leurs nombres.

**M2 — GL2-2 ne nomme pas l'INSTANT de l'épingle « fin », et la piste est libérée dans le MÊME `Tick`
qui la finit.** `Regie.cs:412 if (p.vivante && p.gen == gen && FinRejointLaBase(p))
LibererPiste(finis[k], true);` — la valeur de fin est calculée (`:324`), écrite, puis l'emplacement est
rendu dans le même `Tick` ; après quoi `occupant = -1` et `ValeurEcrite` rend **false** (`:158`).
Il n'existe donc **aucun `Tick` où la phase vaut 1 et le couple est encore tenu** : la lecture de « fin »
se prend à `t < DureeTotaleS`, l'`Epsilon(p)` absorbant le résidu de courbe (`EpsRotationDeg = 0,01`,
`EpsTranslationPx = 0,05`, `EpsAlpha = 1/512`, `MouvementTunables.cs:61-64`). Et pour ⑩ il faut **trois
instants distincts** (phases 0 / 0,045 / 0,090 ⇒ fins ≈ 150 / 195 / 240 ms) : quand la 3ᵉ Face finit, la
1ʳᵉ piste est libérée depuis 90 ms. Écrivable — le design dit « avant la libération » — mais non dit.
**Classe** : les 9 épingles de fin, dont 3 sur ⑩.

**M3 — le § 2 argumente DEUX FOIS le refus de G11 et jamais son passage, là où le passage est
contre-intuitif.** ⑤ et `file.part` portent « Aucune translation … ⇒ G11 refuse » ; ⑩ déclare un
`TranslationY` sans un mot. Vérifié **vrai**, mais seulement parce que G11 regarde le parent **direct** :

```
$ sed -n '197,214p' Gardes.cs
                Transform parent = cible.parent;
                if (parent != null && parent.GetComponent<LayoutGroup>() != null)
```

Le parent du « Face » est `carte` (`:524`), qui porte un `LayoutElement` (`:525`) et **aucun**
`LayoutGroup` ; aucun `ContentSizeFitter` n'existe dans tout le fichier (`grep -n ContentSizeFitter
ExceptionDetailController.cs` ⇒ **0 hit**). Mais le **grand-parent** `main` en porte un
(`:367 HorizontalLayoutGroup h = main.AddComponent<HorizontalLayoutGroup>();`) : un relecteur qui se
souvient du `GetComponentInParent` de la branche `Echelle` (`:211`) conclut l'inverse. Une ligne manque.

## 5. MINOR (5) — dettes de fin de tranche

**m1 — l'ancre d'INSERTION de ⑤ pointe une ligne trop loin.** §2 `:95` et §5 `:217` : « l'attache est la
**dernière ligne d'`Afficher`, après `:286`** ».

```
285 '            jetonEtat.color = pris ? Creme2 : OrVif;'
286 '        }'
287 ''
```

`:286` est l'accolade fermante ; la dernière instruction est `:285`. Idem « `Afficher` `:253-287` » pour
une méthode `:253-286`. La prose (« dernière ligne d'`Afficher` ») corrige le nombre, donc le code écrit
serait juste — c'est la classe de m6/m7 de la r2 (docblock compté pour corps). **Classe** : 2 occurrences
du même off-by-one, toutes deux sur `Afficher`.

**m2 — `OpenDetail` a 2 appelants, le §2bis n'en compte qu'un.** `:608` (n'importe quel attendant) et
`:839 surTap: () => OpenDetail(carte)` avec `carte = Cards[0]` (`:823`). Inoffensif : la règle de rang
est générique, et `:608` suffit à établir qu'un rang ≠ 0 existe.

**m3 — la surface de conflit de `Carte` est sous-déclarée.** §5 `:220` : « **`:521-533`** (signature + les
3 retours) ». Le corps de `Carte` court jusqu'à **`:626`**, et la méthode a **5** sites d'appel
(`:381`, `:383`, `:385`, `:431`, `:433`), pas 3. Rien ne casse (voir §3 M2), mais un fusionneur lit
`:521-533` et croit la méthode longue de 13 lignes.

**m4 — `Cards` : 3 affectations citées, 4 écrivains.** L'initialiseur `:38 = Array.Empty<…>()` n'est pas
compté. Inerte pour la prémisse (il ne peut pas s'exécuter entre le geste et `:437`).

**m5 — taille.** `$ wc -l -c DESIGN.md` ⇒ `300 30167`, soit **300 lignes / 30 167 octets**, contre 290 / 28 022 au v2
et 245 / 22 188 au v1 : +2 145 octets ce tour, troisième hausse consécutive. **MINOR par mandat**
(la taille ne gate pas), mais la trajectoire est l'inverse de celle qu'on demande à un design.

---

## 6. Ce que le DELTA ne casse pas (item 4 du mandat)

`118 +/108 −`, un seul fichier, aucun `.cs`. Relu intégralement. Les réécritures sont des reflows
(D3, D4, §4, §6, §7, annexe A) ; les changements de **fond** sont exactement les 6 lignes du tableau de
corrections. Deux fusions de lignes vérifiées sans perte :
- la table « vie de l'hôte » passe de 6 à 4 rangs : les **7** hôtes y sont tous (3 parkés + 4 détruits),
  et les trois écrivains de destruction (`DailyReview:314-315`, `Queue:570-571`, `Detail:237`/`:785`)
  survivent à la fusion — rien n'a disparu (§4.8 : somme = total).
- l'annexe A passe de 8 à 7 rangs **affichés** mais garde ses 8 jeux d'ancres (`file.part` est fusionné
  dans le rang ⑯) ; le titre dit « les 8 rangs », ce qui reste vrai des ancres, pas des lignes. MINOR
  déjà couvert par m5.
Trois retraits à signaler, tous **conservateurs** : « une session voisine peut travailler dans
`Regie.cs` sans rencontrer L2 » (affirmation non mesurable sur l'arbre voisin), « m10 » comme étiquette,
et `Modele.cs:154-155` ramené à `:155`. **Aucun trou énorme introduit** (V21).

## 7. Auto-audit du verdict

J'affirme avoir **ouvert le corps** de : `RegieInterne.cs` (`:95-175`, `:228-300`, `:348`), `Regie.cs`
(`:140-200`, `:320-375`, `:400-450`), `Modele.cs` (`:180-260`), `Gardes.cs` (`:190-220`),
`MouvementTunables.cs` (`:13-98`), `CatalogueHud.cs` (`:238-252`), `DecisionDetailScreenController.cs`
(`:141-146`, `:250-290`, `:560-620`), `DailyReviewScreenController.cs` (`:640-670`, `:715-740`,
`:1286-1293`), `ExceptionQueueController.cs` (`:230-275`, `:360-375`, `:425-460`, `:500-620`,
`:818-842`, `:885-915`), `ExceptionDetailController.cs` (`:335-400`, `:515-545`, `:626`),
`Assets/Tests/PlayMode/MouvementsGardesPlayModeTests.cs` (`:42-52`).
**Comptes vérifiés en binaire** (V2, `$( )`/`python3`, jamais une sortie lue au terminal) : les 9
épingles, les 3 affectations de `Cards`, les 2 poses de `trancheeCarte`, les 5 appels de `Carte`, les 2
appels d'`OpenDetail`, les 4 hôtes sans `CanvasGroup`, `Entrees.Count == 15` (⇒ 15 → **22** juste, et
`:48` porte bien l'`Assert.AreEqual(15, …)` et son message énumérant « 10 du chrome et du ① + les deux
retours d'appui (E-R2) + les trois passages de L1 »), `PistesMax = 48`, `PistesParEcranMax = 16`,
`PistesMelangeMax = 10`, `HorsChampLibereS = 30f`.
**Je n'ai PAS vérifié** (hors périmètre borné, déclarés vrais par la r2) : G4 par écran et le « 12 » de
base, G11 au-delà de son corps, D4, les 2 entrées écartées, les fichiers chauds, `DetacherSous`, l'annexe
A rang par rang, §1 (L1 livré). **Non mesuré** (V14, aucun E2E par lot) : `tsc`/Roslyn, PlayMode, toute
capture. **Aucun chiffre de ce rapport ne vient d'une exécution Unity.**

⇒ **0 BLOCKING : APPROVED.** Le design peut partir au code. Les 3 MAJOR et 5 MINOR sont des notes à
traiter dans le lot ou en dette de fin de tranche, **sans tour de revue supplémentaire** (ruling 07/10).
