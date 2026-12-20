# L2 — gestes de matière (DESIGN v3)

**Base** `0034237b`, branche `design/anim-l2-gestes-matiere`. **Statut : DESIGN**, aucun `.cs` touché.
Statiques ciblés seuls (`grep`, `sed`, corps) ; **ni Unity, ni docker, ni E2E, ni typecheck** — §8.
Ancres relues sur `0034237b` ; CAT = `Tools/conformite-anim-2026-10-07/catalogue-mouvements.md`, fait
**rapporté**. **Périmètre** : les 9 entrées L2 — **7 retenues**, **2 écartées** (§7).

## Corrections r2 (`REVUE-2.md`, `d71e5b36` — 2 B / 2 M / 8 m). La r1 est **fermée** par la r2.

| finding | changement | falsifiable |
|---|---|---|
| **⊥B1** l'épingle `PxD(48f)` est rouge sur du code juste : `ValeurEcrite` rend la valeur **composée** `v = (base + add) × mul` (`RegieInterne.cs:238-241`, lue `Regie.cs:160`), et la base n'est pas 0 | **la classe, 5 canaux `Additif` sur 4 entrées** : l'épingle se prend sur `(base + add) × mul`, base capturée à l'attachement par `LireBase` (`RegieInterne.cs:154-166` : `anchoredPosition` pour une translation, `Mathf.DeltaAngle(0f, localEulerAngles.z)` pour une rotation). Valeurs dérivées du corps au §2bis ; m10 réécrit | GL2-2, qui épingle **début et fin** par canal |
| **⊥B2** « `de = 1,00` toujours » reposait sur le **commentaire** `:574-575` | **CAT `:577` avait raison** : `de` vaut 1,00 au rang 0, **0,78** sinon (`:610-611`). 2 écrivains de `trancheeCarte` comptés — `:910` (`Cards[0]`, rang 0) et `:249` (`SurResolution`, **n'importe quel** attendant via `:608`) ; `:579` ne donne `premier` qu'à `i == 0`. Le rang se lit en `:437`, **avant** `LoadQueue()` `:439`, où `Cards` est encore la liste d'AVANT (écrivains de `Cards` : `:193`, `:369`, `:451`) | GL2-1 dimensionnée sur **3 attendants** et une résolution de **i = 1** : un `de` figé à 1,00 rougit |
| **M1** `:105` prescrivait `Reglage.AvecPhase`, que m10 interdit | tranché **dans la cellule** de ⑩ : `new Reglage(phaseS, 1f, 1f, PxD(1f), 0f, 0f)` (`Modele.cs:196`), jamais `AvecPhase` (`:203`, `KDepl = 1`) | GL2-2 sur `TranslationY` |
| **M2** les 3 « Face » sont des **locales** de `Carte` (`:528`, `void`) | §5 liste le changement qui les expose : `Carte(...)` `:521-533` rend son `Face` | — |
| **m1-m8** | `:268` porte la sûreté de l'attache de ⑤ · `RefusMelange` est d'exécution ⇒ remplacé par une propriété statique · `:1286-1311` · `yield return null` avant le témoin de GL2-5 · `billets.TryGetValue` (idiome `:742`) et la sortie `:653` · G11 corps `:197-214` · `PoseALaFin` `:155` | GL2-4 |

---

## 0. Les quatre décisions qui changeraient l'architecture

**D1 — on attache APRÈS que le propriétaire a posé la valeur d'ARRIVÉE.** La régie libère d'elle-même
une piste **finie** dont chaque canal a rejoint la base (`FinRejointLaBase`, `Regie.cs:417-442` ; pour
un `Absolu`, `v` contre `couples[…].baseF`, `:435-437`), base capturée **à l'attachement**
(`RegieInterne.cs:110-151` ; Alpha `:119-121`, transforms par `LireBase` `:154`). Donc (i) une piste
finie ne tient pas d'emplacement, (ii) `Detacher` ne défait rien — pour un `CanvasGroup`
**préexistant** la restitution rend `baseF`, pas 1 (`RegieInterne.cs:348`). Patron maison relu :
`CourseDeBascule.cs:8-10`, corps `:18-30`.
⚠️ **(i) ne vaut QUE pour une piste FINIE.** Une piste **en cours** dont l'hôte devient inactif est
**PARKÉE** : `Regie.cs:272-281` rend `:280` sans évaluer, garde l'emplacement, et ne libère (avec
restitution, `:278`) qu'après `HorsChampLibereS = 30 s` d'horloge de régie (`MouvementTunables.cs:42`) ;
si l'hôte revient elle **reprend où elle en était** (`:282-286`). Un hôte **détruit** est propre :
`LibererCiblesNulles` (`Regie.cs:252-259`) libère sans restituer, au début de `Tick` (`:234`), **avant**
le court-circuit d'idempotence (`:235`).

**Vie de l'hôte, par entrée — la classe entière, 3 parkées + 4 détruites :**

| entrée | hôte | au re-rendu | écrivain | sans correctif | correctif |
|---|---|---|---|---|---|
| `decision.distribuee` | `carteRoot` | **désactivé** si `carte == null` | `DecisionDetailScreenController.cs:263` | emplacement tenu ≤ 30 s, geste **gelé** à mi-course | `if (carte == null) RegieMouvement.DetacherSous(carteRoot);` **avant `:263`** |
| `revue.cachet` | `tamponCachet`, parent `tamponRoot` (`:1287`) | **parent désactivé** si le lot n'est plus disponible | `DailyReviewScreenController.cs:395` (`MajRegistre` `:390`, appelé `:370` et `:383`) | idem | `if (!tamponDisponible) RegieMouvement.DetacherSous(tamponRoot.transform);` **avant `:395`** |
| `file.cachet` | `cachet`, parent `apresBloc` (`:477`) | **parent désactivé** dès que `ApresPresent` retombe | `ExceptionQueueController.cs:517` (et `:508` au montage) | idem | `if (!montre) RegieMouvement.DetacherSous(apresBloc.transform);` **avant `:517`** |
| `revue.jeton-rendu/jeton` et `/bulle` · `file.part` · `main.distribuee` | `b.Jeton` `:568` et « Bulle » `:440` · « Parti » `:576` · les 3 « Face » `:528` | **détruits** | `DailyReviewScreenController.cs:314-315` (`Destroy` + `billets.Clear()`) · `ExceptionQueueController.cs:570-571` · `ExceptionDetailController.cs:237` `ClearBody()` (défini `:785`) | aucun | aucun |

`DetacherSous` restitue puis libère (`Regie.cs:210-218`, `LibererPiste(i, true)`) et couvre la racine
elle-même (`IsChildOf`) ; façade `RegieMouvement.cs:117`. L'objet s'éteignant dans la même image, la
restitution n'est pas vue.

**D2 — un seul écrivain par entrée : le site du GESTE, jamais celui du RE-RENDU.** Les quatre
contrôleurs reposent leur UI à chaque rendu et **rejouent** leur après-geste mémorisé
(`DailyReviewScreenController.cs:382`, `:404` ; `ExceptionDetailController.cs:400`, le dépli du talon ;
`DecisionDetailScreenController.cs:400`) ⇒ site d'attache et site **interdit** nommés par entrée au §2.
**Si D2 bouge**, chaque rafraîchissement redistribue les cartes et re-abat les cachets.

**D3 — deux entrées sortent du lot**, sur mesure : `decision.cachet` et `semaine.jeton-depense` (§7). Le
lot livre 7 entrées, pas 9 ; rien n'est différé en silence.

**D4 — `Echelle` : la règle reçue ne s'étend PAS à L2, et L2 n'en a pas besoin.** Portée écrite de
« `Echelle` retirée » : le **seul retour d'appui** — `dettes-design-mouvement.md:44` (dette **29**, titre
« `Echelle` **du retour d'appui** »), repris sans élargissement dans `design-retour-appui-v5.md:32-33`.
Ses trois raisons d'inapplicabilité lui sont propres (condition **par bouton** · canaux statiques
partagés par 67 boutons sous **un** `Id` · `AttacherRetourAppui` imposant `Reglage.Defaut`) ; aucune ne
touche une entrée L2, qui a son `Id`, sa propre `Entree` et un `Reglage` **libre**. ⇒ **Je ne l'étends
pas** : ce serait un arbitrage produit, qui appartient à f2. Et c'est **sans objet pour le lot** :
aucune des 7 retenues n'en a besoin, et G11 la refuserait sur les deux cachets — `Gardes.cs:211` teste
`GetComponentInParent<ContentSizeFitter>(true)`, vrai par la cible même
(`DailyReviewScreenController.cs:1304-1306`, `ExceptionQueueController.cs:499-501`) **et**, sur ⑨, par
l'ancêtre « Comptoir » (`:1132`). Pour qui rouvrira : `EchelleX`/`EchelleY` ne sont **pas** nommées par
G11 (`implementation-notes.md:20-21`, à trancher avant E3) — D4 n'en dit rien.

---

## 1. Dépendances

**L1 est LIVRÉ dans cette base** — la synthèse `anim-e2e-lecture/synthese.md:48` (« Reco : L1 […] puis
L2 ») est périmée : `shell.entree`, `bandeau.entree`, `bascule.course` sont au catalogue
(`CatalogueHud.cs:183-237`), attachées en production (`AppShell.cs:1551`, `BandeauEphemere.cs:288`,
`CourseDeBascule.cs:24`), épinglées (`MouvementsGardesPlayModeTests.cs:48`) ; commits `547d4d9f`,
`99ed9a49`, `ae48c8dc`. **L2 ne dépend d'aucun lot non livré** : aucun art à produire, aucun hôte à
construire, aucune entrée retenue `SansHote` (`Modele.cs:215`).

---

## 2. Les 7 entrées retenues

`Genre.Transition`, `Bloquante = false`, `Hote = Entree.HoteClient` pour les sept. La `Cause` (≥ 20
car. : `Gardes.cs:39`, `:54-56`) se **recopie** de la colonne récit de CAT à la ligne citée. `Aisance` :
membres de `Aisance.cs:21-25` (`Lineaire`, `Ease`, `EaseIn`, `EaseOut`, `EaseInOut`), constructeur
`public Aisance(float x1, float y1, float x2, float y2)` `:16` pour une courbe non nommée. Les clés
d'une `Transitionner` prennent **obligatoirement** la forme `CatalogueHud.Progres(Aisance)` `:248-251`
(0 → 1, **un** canal `Absolu` : `Regie.cs:188-189`). API : `Attacher` `:175`, `Transitionner` `:184`.

| Id | CAT | écran | hôte + repos | geste : site d'attache | site INTERDIT | canaux | pistes |
|---|---|---|---|---|---|---|--:|
| `decision.distribuee` | `:367`, `:499` | ⑤ | `carteRoot` = « CarteDuJour », `DecisionDetailScreenController.cs:141`, construit `:575-576` ; repos `localRotation` **+2°** (`:146`, posé `:584`) | **deux lignes** : le `card_id` précédent est lu **avant `:257`** (que `CarteAffichee = carte` écrase) ; l'attache est la **dernière ligne d'`Afficher`, après `:286`** — l'hôte y est actif (`:263`, et la ligne n'est atteinte que par `:268` `if (carte == null) return;`) et la carte entièrement posée | toute autre ligne d'`Afficher` `:253-287` : rejouée à chaque rafraîchissement **et** par `AfficherApresGeste` `:395` → `Afficher(carte, null)` `:400` | `Rotation` `Additif` **+5 → 0** · `Alpha` `Multiplicatif` **0 → 1**, 220 ms, `new Aisance(0.2f,0.8f,0.3f,1f)` puis `Lineaire`, `Fois(1)`. **Aucune translation** : enfant **direct** de « TableDeJeu » (`:567-568`, `HorizontalLayoutGroup`), `LayoutElement` `:607-611` sans `ignoreLayout` ⇒ G11 refuse (`Gardes.cs:203-208`) | 1 |
| `revue.jeton-rendu/jeton` | `:372`, `:547` | ⑯ | `b.Jeton.rectTransform`, champ `DailyReviewScreenController.cs:95`, construit `:568` | `AppliquerVerdict` `:644-649` (appelé `:236` / `:244`), **après** l'appel `:648` qui pose +12° (`:667`) ; sous `if (verdict.token_returned)` `:662` | `PeindreVerdict` `:651` — rejoué pour **tous** les verdicts mémorisés à `:382` | `Transitionner` `Rotation` `Absolu`, **de 0 → vers 12** (`:667`), 220 ms, `EaseOut` | 1 |
| `revue.jeton-rendu/bulle` | `:373`, `:547` | ⑯ | « Bulle » `:440`, `CanvasGroup` **préexistant** `:443` (champ `:94`) | `AppliquerVerdict` `:644-649`, **après** `b.Bulle.alpha = 0.72f` `:658` | `PeindreVerdict` `:651` (`:382`) | `Transitionner` `Alpha` `Absolu`, **de 1,00 → vers 0,72** (`:658`), 200 ms, `EaseOut` | 1 |
| `revue.cachet` | `:374`, `:548` | ⑯ | `tamponCachet` = « Cachet », champ `:83`, construit `:1286-1311` ; repos **+14°** `:1293`, `ignoreLayout` `:1288`, CSF `:1304-1306` | `AppliquerLotSigne` `:719-724` (appelé `:256`), **après** `tamponCachet.SetActive(true)` `:735` | `PeindreLotSigne` `:726` — rejoué à `:404` | `Rotation` `Additif` **+6 → 0** sur 160 ms · `Alpha` `Multiplicatif` **0 → 1** atteint à `T = 0,75` (= 120 ms) puis tenu, `EaseOut`, `Fois(1)` | 1 |
| `file.cachet` | `:375`, `:576` | ⑨ | « Cachet » `ExceptionQueueController.cs:477` ; repos **+8°** `:482`, `ignoreLayout` `:478`, CSF `:499-501` **et** sur l'ancêtre « Comptoir » `:1132`. Construit une fois (`BuildApres` `:462`, appelé `:1162`), persiste | le mémo « ce rendu suit le geste », posé là où `garderTranchee = true` (`:437-438`) et par la couture `PoserApresPourTest` `:447-452` — **2 écrivains comptés** ; lu puis effacé dans `RendreApres` `:514-517` | `RendreApres` `:514` **sans** le mémo : `ApresPresent` `:425` reste vrai à tout rendu jusqu'au rechargement suivant, qui seul l'efface (`:177-178`) | mêmes canaux que `revue.cachet` | 1 |
| `file.part` | `:376`, `:577` | ⑨ | « Parti » `:576`, construit par `Attendant` `:596-598` ; `CanvasGroup` posé `alpha = 0.28f` `:610` | `RendreFile` `:568`, **après `:576`**, sous le même mémo, **qui porte aussi le RANG** d'avant (lu en `:437`, avant `LoadQueue()` `:439`, par `exception_id` — l'idiome de `:271` ; la couture `:447-452` le porte aussi, `Cards` y étant déjà la liste rechargée `:451`) | `RendreFile` `:568` sans mémo | `Transitionner` `Alpha` `Absolu`, **de = 1,00 si le rang d'avant était 0, sinon 0,78** (`:610-611`) **→ vers 0,28**, 200 ms, `EaseOut`. **Aucune translation** : enfant direct de `fileRoot` (`:1148`), `HorizontalLayoutGroup` `:1149` | 1 |
| `main.distribuee` | `:377`, `:604` | ⑩ | les **3** « Face » `ExceptionDetailController.cs:528` ; repos Unity **+5 ♠ / 0 ♦ / −5 ♣** (`rotationCss` −5/0/+5 `:382`/`:384`/`:386`, `Euler(0,0,-rotationCss)` `:533`) et `anchoredPosition.y = -PxD(translateYCss)` `:532` | `RendreMain(c)` `:341` (appelé `:288`), première main servie pour un `card_id` donné (mémo) | `Render()` `:231`, rappelé par 6 sites dont le dépli du talon `:400` (`:125`, `:128`, `:162`, `:198`, `:400`, `:482`) | `TranslationY` `Additif` **+48 → 0** · `Rotation` `Additif` **+9 → 0** · `Alpha` `Multiplicatif` **0 → 1**, 150 ms, `EaseOut`, `Fois(1)`, **3** attachements, chacun `new Reglage(phaseS, 1f, 1f, PxD(1f), 0f, 0f)` (`Modele.cs:196`) avec `phaseS` = 0 / 0,045 / 0,090 — **jamais** `AvecPhase` (`:203`), qui force `KDepl = 1`. Valeurs épinglées au §2bis | 3 |

**Unité du canal de ⑩ (m10 de la r1, mécanisme confirmé par la r2).** Le canal écrit sa valeur **telle
quelle** dans `anchoredPosition`, or tous les repos de ⑩ passent par `PxD(...)` (`:532`) : les
« 48 u = 40,5 px » de CAT `:604` ne sont **pas** l'unité du canal — la classe payée par la revue ⊥ B3
de L1 (`CatalogueHud.cs:185-187`). Le canal porte donc **48** en unités de maquette et l'échelle d'écran
passe **par instance** par `Reglage.KDepl`, que la régie n'applique qu'aux translations
(`Regie.cs:345-346`, `Canal.EstTranslation` `Modele.cs:84`) ; `EchelleMaquette.Px` étant linéaire
(`:112`), `48 × PxD(1f) == PxD(48f)`.
**G8 (m11).** La dernière « Face » finit à 240 ms (150 + 90 de phase) : trois pistes de 150 ms, pas une
animation de 240 ms, et `Bloquante = false` ⇒ G8 ne s'applique pas (`Regie.cs:536-537` ne teste que les
bloquantes). Question de CAT `:604` close.

## 2bis. Les valeurs épinglées, et UNE correction à CAT

**Ce que `ValeurEcrite` rend n'est pas l'amplitude du canal mais la valeur COMPOSÉE**
`v = (base + add) × mul` (`RegieInterne.cs:238-241`, rendue par `Regie.cs:160`), la base étant celle que
`LireBase` capture **à l'attachement** (`RegieInterne.cs:154-166`). Donc, par canal — **début → fin**,
dérivés du corps, et c'est ce qui s'épingle (⊥B1) :

| entrée · canal | base (fichier:ligne) | épingle début → fin |
|---|---|---|
| `decision.distribuee` · `Rotation` `Additif` +5 | **+2°** (`DecisionDetailScreenController.cs:146`, posé `:584`) | **+7° → +2°** (CAT `:499` le disait déjà) |
| `revue.cachet` · `Rotation` `Additif` +6 | **+14°** (`DailyReviewScreenController.cs:1293`) | **+20° → +14°** |
| `file.cachet` · `Rotation` `Additif` +6 | **+8°** (`ExceptionQueueController.cs:482`) | **+14° → +8°** |
| `main.distribuee` · `TranslationY` `Additif` 48 × `KDepl` | **−PxD(6) ♠ · +PxD(8) ♦ · −PxD(6) ♣** (`:532`, `translateYCss` 6 / −8 / 6 `:382`-`:386`) | **PxD(42) · PxD(56) · PxD(42)** → les bases |
| `main.distribuee` · `Rotation` `Additif` +9 | **+5 ♠ · 0 ♦ · −5 ♣** (`Euler(0,0,-rotationCss)` `:533`) | **+14° · +9° · +4°** → les bases |
| les 4 canaux `Alpha` `Multiplicatif` 0 → 1 | `CanvasGroup` **posé par la régie**, base 1 (`RegieInterne.cs:119-121`) | **0 → 1** |
| les 3 `Transitionner` (`Absolu`) | sans objet : `hasAbs` ⇒ `v = absVal` | jeton 0 → 12 · bulle 1,00 → 0,72 · part **de** → 0,28 |

**Correction à CAT.** `revue.jeton-rendu/bulle` : CAT `:547` met les deux pistes sous
`verdict.token_returned`, or `b.Bulle.alpha = 0.72f` est à `:658`, **hors** du `if` de `:662` ⇒ la bulle
s'atténue pour **tout** verdict résolu ; seule la rotation du jeton est conditionnée.
⇒ **Ce qui n'est PAS une correction à CAT** : `:576` (le CSF du « Comptoir ») est juste ; `:577`
(« 1,00 si `premier`, 0,78 sinon ») est **juste** — le v2 l'écartait au nom d'un commentaire (⊥B2) ;
`:548` est juste sauf son effet, « libérée », à paraphraser en « parkée 30 s » (§7, TD-1219).
⚠️ La file est **détruite puis reconstruite** à chaque rendu (`:570-571`) : aucun objet ne *transite*,
la piste anime un nouveau-né, et le mémo de D2 seul l'empêche de rejouer.

---

## 3. Falsifiables

**GL2-1 — STRUCTURELLE : la piste est attachée à la bonne cible, après le geste.** Par entrée, en
parcourant les 48 rangs de `Regie.Inspecter(rang, out entree, out cible)` (`Regie.cs:141-147`) :
(a) **anti-vacuité, avant le geste** : 0 piste portant cet `Id` ; (b) **après le geste** : ≥ 1 piste de
cet `Id` dont `cible` est `ReferenceEquals` à l'hôte du §2 — l'identité de la **référence**, jamais le
`name`, jamais le parent ; (c) **cibles inertes**, les voisins réellement plausibles : ⑤ `BordCarte`
`:600` et `Coin` `:613` · ⑯ « Verbe » · ⑨ « Verre » `:469` (frère du Cachet) · ⑩ la `carte` parente
`:524` ⇒ aucune piste. Pour ⑯, l'hôte se prend par `billets.TryGetValue(flagId, out BilletVue b)`
(idiome `:742`), en sachant que `PeindreVerdict` peut sortir sans billet (`:653`).
**Contrôle positif qui DOIT rougir** : déplacer l'attache au **site INTERDIT** du §2 ⇒ (a) voit une
piste avant le geste. Un tour par entrée, mutation relevée.

**GL2-2 — la VALEUR écrite par la régie, sur un corps de succès.** `ValeurEcrite(cible, p, out v)`
(`Regie.cs:152-165`) rend `true` et `v` = la valeur **composée** du §2bis, **début et fin**, à
`MouvementTunables.Epsilon(p)` (`:83-100`) — jamais l'amplitude du canal (⊥B1 : `v = (base + add) × mul`,
`RegieInterne.cs:238-241`). Elle n'est vraie **que tant qu'une piste tient le couple** (`:158`,
`occupant >= 0`) ⇒ les épingles se prennent **avant la libération**, horloge **injectée**
(`Regie.Horloge` `:64`). *Monde dégénéré écarté* : par D1 le propriétaire a **déjà** posé la valeur
d'arrivée, donc une épingle sur `localRotation` ou `CanvasGroup.alpha` serait vraie **sans aucune
piste** ; et comparer une **absolue** écrite à un **delta** de catalogue serait deux clés différentes.

**GL2-3 — la piste FINIE ne tient pas d'emplacement.** Par entrée : `PistesVivantes` (`Regie.cs:70`)
avant le geste, après (= avant + `Pistes`), puis après `DureeTotaleS` + un `Tick` (= la valeur d'avant),
les trois comptes sur **la même** régie. **Contrôle positif** : une entrée jumelle, hors catalogue, dans
l'assembly de tests, dont un canal `Multiplicatif` finit à **0,72** au lieu de 1 ⇒ `PistesVivantes` **ne
revient pas**.

**GL2-4 — statiques du catalogue** : `Gardes.Toutes(CatalogueHud.Entrees, ContexteRendu.Defaut)`
(`Gardes.cs:294`) vide ; `CatalogueHud.Entrees.Count == 22` ; G4 par écran ≤ 16 (`Gardes.cs:98-119`,
comptes du §4) ; **aucune entrée L2 ne déclare un canal `Melange`** (propriété statique ; `RefusMelange`
`Regie.cs:73` est un compteur d'exécution, hors de portée ici — §8). **Contrôle positif** :
une entrée d'essai à canal `Echelle` sur le Cachet de ⑨ ⇒ `Gardes.G11` (`:211`) doit rendre une raison,
par la cible (`:499`) **et** par l'ancêtre « Comptoir » (`:1132`) — c'est le fait que B1 avait détruit.

**GL2-5 — NEUVE (B2) : un hôte qui s'éteint pendant la course ne parke pas la piste.** Pour les **3**
entrées de la table D1 : attacher, avancer l'horloge injectée à **mi-course**, faire écrire au
contrôleur son extinction (`DecisionDetailScreenController.cs:263` avec `carte == null` ·
`DailyReviewScreenController.cs:395` avec `tamponDisponible = false` · `ExceptionQueueController.cs:517`
avec `ApresPresent` faux), `Tick` ⇒ `PistesVivantes` revient **aussitôt** à la valeur d'avant le geste.
**Contrôle positif qui DOIT rougir** : retirer le `DetacherSous` ⇒ la piste est **parkée**, et la garde
le montre en deux temps — `PistesVivantes` ne revient pas, puis, l'horloge injectée avancée de **plus de
30 s** (`MouvementTunables.cs:42`), elle revient (`Regie.cs:275-278`). Sans ce second temps, l'échec
serait indiscernable d'une piste simplement non libérée. **Témoin négatif** : pour les **4** entrées à
hôte détruit, détruire l'hôte à mi-course doit rendre l'emplacement **sans aucun correctif**
(`LibererCiblesNulles` `Regie.cs:252-259`, appelé `Tick` `:234` avant `:235`) — si ce témoin rougit,
c'est l'instrument qui est faux, pas le lot. ⚠️ `Object.Destroy` est **différé en fin d'image** : le
scénario porte un `yield return null` avant le `Tick`, sinon `cible == null` n'est pas encore vrai.

**Dimensionnement** (§5 q6) : ⑯ le roster porte **≥ 2** billets, **un seul** tranché (sinon « la bonne
cible » est vraie par unicité) · ⑩ les **3** « Face » sont trois cibles **distinctes**, les trois `PhaseS`
diffèrent · ⑨ la file porte **3** attendants et c'est **i = 1** qu'on résout, par `:249` (le chemin de
⑩), jamais `Cards[0]` seul — sinon un `de` figé à 1,00 reste vert (⊥B2) · GL2-5 exige un **re-rendu
concurrent**, que GL2-1 à GL2-3 n'exercent jamais.

---

## 4. Quota — G4 et le plafond `Melange`

`Gardes.G4` (`Gardes.cs:98-119`) somme les `Pistes` **déclarées** des entrées qui `Concerne(ecran)`
(`Modele.cs:248-253`) ; plafond `PistesParEcranMax = 16` (`MouvementTunables.cs:28`). Les 11 entrées
`Entree.Tous` d'aujourd'hui pèsent **12** pistes sur **chaque** écran (pouls 2 + 10 × 1) ⇒ avec L2,
**⑤ 13 · ⑨ 14 · ⑯ 15 · ⑩ 15**, tous sous 16. ⚠️ **① est déjà à 16** (12 + néon 2 + fumée 1 +
scintillement 1) : toute future entrée `Entree.Tous` fait rougir G4 sur ①, et L2 n'en ajoute **aucune**
— c'est ce qui le fait tenir. `PistesMelangeMax = 10` (`:26`) : L2 retenu = **0** `Melange`. À
l'exécution, 16 places non-`Ambiance` dont 1 réservée au retour d'appui (`Regie.cs:539-547`), soit 15 ;
par D1 **et** par le correctif de B2, au plus `Pistes` d'une entrée à la fois.

---

## 5. Fichiers touchés — lignes pour le fusionneur

| fichier | ce qui change | surface de conflit |
|---|---|---|
| `Mouvements/CatalogueHud.cs` | 7 `Entree` neuves + leurs constantes de durée **après `:237`** ; les 7 noms ajoutés à la liste `Entrees` | **`:240-245`** (la liste) est la seule ligne existante modifiée |
| `Shell/DecisionDetailScreenController.cs` | lecture du `card_id` précédent avant `:257` ; attache en dernière ligne d'`Afficher` (après `:286`) ; `DetacherSous` avant `:263` | `:253-257`, `:263`, `:286` |
| `Shell/DailyReviewScreenController.cs` | 2 attaches dans `AppliquerVerdict` `:644-649` ; 1 dans `AppliquerLotSigne` `:719-724` ; `DetacherSous` avant `:395`. **Rien** dans `PeindreVerdict` `:651` ni `PeindreLotSigne` `:726` | `:395`, `:644-649`, `:719-724` |
| `Operational/Exceptions/ExceptionQueueController.cs` | mémo posé à `:437-438` **et** `:447-452`, lu/effacé `:514-517` ; 2 attaches ; `DetacherSous` avant `:517` | `:437-438`, `:447-452`, `:514-517`, `:568-576` |
| `Operational/Exceptions/ExceptionDetailController.cs` | **`Carte(...)` `:521-533` change de signature : `void` → rend son `Face`** — sans quoi les 3 hôtes restent des **locales** (`:528`) et ni l'attache par instance ni l'ordre des phases n'ont de porteur (M2 de la r2). Puis mémo de `card_id` + 3 attaches dans `RendreMain` `:341`, après `:386`, chacune avec son `Reglage` | **`:521-533`** (signature + les 3 retours), `:341`, `:382-386` |
| `Tests/PlayMode/MouvementsGardesPlayModeTests.cs:48` | compte 15 → **22**, **et** son message, qui énumère le contenu (« 10 du chrome et du ① + les deux retours d'appui + les trois passages de L1 ») : sans la mention des 7 entrées L2 il mentirait sur 22 (m8) | `:48` |

**Fichiers chauds NON TOUCHÉS, et c'est une propriété du lot** : `Mouvements/Regie.cs`,
`ShellContracts/Retour.cs`, `Shell/AppShell.cs`. L2 n'ajoute aucun canal, aucune méthode de régie,
aucune garde, aucune entrée `Entree.Tous` : tout passe par la **donnée** (`CatalogueHud`) et par
`Attacher` / `Transitionner` / `DetacherSous` existants.

---

## 6. Ce qu'une capture doit prouver

**À t = 0** (règle en vigueur) : la première image clé est **tenue**, et quatre entrées y ont α = 0
(`decision.distribuee`, `revue.cachet`, `file.cachet`, `main.distribuee`) ⇒ l'objet est **absent** de
l'image : une capture à t = 0 ne prouve pas le mouvement, elle prouve que rien d'**autre** n'a bougé.
**À t = `DureeTotaleS` + une image** : l'image doit être **identique** à celle du même montage **sans
l'entrée** — seule assertion de pixels qui rendrait l'image mensongère, un mouvement laissant un
**résidu** au repos (angle non refermé, alpha non revenu, carte décalée). Deux résolutions, rien de plus
au pixel. **Sous `Reduit`** : aucune entrée de L2 ne déclare `PoseDeReposS`, donc
`MouvementDefini.PoseALaFin` (`Modele.cs:155`) — le mouvement saute à sa fin, l'état du propriétaire ⇒
même image. **Classes** : matière, élément absent, geste, lisibilité ⇒ **A/B**, corrigés ; nuance et px
⇒ **C**, consignés, sans tour de juge.

---

## 7. Dettes

**TD-1189 — `decision.cachet` (⑤) sort du lot.** Deux mesures, chacune suffisante.
(a) La matière désignée par CAT `:500` est le **stencil** d'un masque : `tf.sprite = RoundedRectMask`
`:707`, `tf.color = Color.white` `:709`, `tampon.AddComponent<Mask>().showMaskGraphic = false` `:710`.
Un `Melange` y serait **admis** (`Couple.Realisable` ne demande qu'un `Graphic`,
`RegieInterne.cs:101-102`) et **jamais rendu** : une piste vivante qui écrit, rien à l'écran. Le dépôt
nomme déjà ce prédicat en production — `Retour.MasqueInvisible` (`Retour.cs:155`), `RendSurface`
(`:113`). La prémisse de CAT (série 4 `.tampon` crème/brique) est morte : la série 6 l'a remplacée
(`DecisionDetailScreenController.cs:101`). (b) La seule matière visible restante, « Degrade »
`:711-712`, est un **re-ciblage du geste principal de ⑤** — arbitrage de matière, pas câblage ; et sa
visibilité **court contre la réponse réseau** : `Commit()` `:353` attend le serveur `:361-362` →
`PoserLApres` `:382` → `AfficherApresGeste` `:395` → `Afficher(carte, null)` `:400` →
`tampon.SetActive(false)` `:402`. Une réponse en moins de 180 ms efface la frappe. **Détecteur** : une
garde de source qui rougit si un canal `Melange` cible un `Graphic` portant
`Mask.showMaskGraphic == false` — elle **réutilise** `Retour.MasqueInvisible` (`Retour.cs:153-155`) et
ferme la **classe**, pas l'instance.

**TD-1218 — `semaine.jeton-depense` (⑭) sort du lot, par UN seul motif.** Le jeton **n'existe pas**
d'un rendu à l'autre : `CompressionScreenController.cs:208-209` détruit tous les enfants de `jetons`,
et `Jeton(bool libre)` `:249-254` crée un GameObject neuf nommé « Libre » **ou** « Depense », couleur
**cuite dans le sprite** `:254` — il n'y a pas un jeton qui se retourne, il y a un jeton remplacé.
Geste `Decider` `:340-344`, câblé `:337`. ⚠️ Le motif « `Echelle` retirée » du v1 est **retiré** (D4).
**Détecteur** : une garde structurelle « le jeton dépensé est le **MÊME** `RectTransform` qu'avant le
geste » — tant qu'elle rougit, l'entrée n'a pas d'hôte.

**TD-1219 — CAT `:548` à paraphraser, et trois rangs d'ancres à rafraîchir.** (i) CAT `:548` dit juste
que `:395` peut éteindre le tampon, mais annonce « la piste est alors **libérée** » : c'est **parkée
30 s** (`Regie.cs:272-281`). À **paraphraser** (jamais citer l'énoncé faux), au même commit que le
contrôle, motifs par index, comptes avant/après et portée écrite. (ii) Les ancres de CAT sur ⑤, ⑩ et ⑭
ont dérivé (annexe A) ; celles de ⑯ et ⑨ tiennent. ⚠️ **Rien à amender** sur le CSF du « Comptoir »
(`:576`) ni sur le `de` de `file.part` (`:577`) : les deux sont vrais. Non fait ici.

---

## 8. Non mesuré

Statiques ciblés seulement. Non mesuré : `tsc`/Roslyn et son contrôle positif · toute suite PlayMode ·
les captures du §6 · le coût GPU des 7 pistes · `Refus` / `RefusMelange` / le parking à l'exécution ·
la fréquence réelle de `Render()` de ⑩ en jeu (ses 6 appelants sont comptés par lecture de source).
**Aucun chiffre de ce document ne vient d'une exécution.** Tout `grep` cité l'a été **sans
troncature** : c'est une troncature par `sed -n '1,20p'` qui a produit le BLOCKING B1 de la r1.

---

## Annexe A — les 8 rangs d'ancres de CAT, tous rejoués sur `0034237b`

| CAT dit | `0034237b` |
|---|---|
| `decision.distribuee` : `EtatSabot` `:174`, `:179-184` | déclaré `:39`, posé `:258` |
| `carteRoot` `:302-328`, repos `:311`, `flexibleWidth = 1` `:328`, groupe `:299-300` | `:575-576`, repos `:146` / `:584`, **`flexibleWidth = 0f`** `:610`, groupe `:567-568` |
| `decision.cachet` : `BoutonLire` `:428-429` ; `Image tf` « `RoundedRectOutline` rouge `#93402c` » `:416-419` | `:725-726` ; **`RoundedRectMask`, `color = Color.white`** `:707-709` + `Mask showMaskGraphic = false` `:710` |
| ⑯ : `:395`, `:443`, `:658`, `:662`, `:667`, `:719-724`, `:735`, `:751`, `:1276`, `:1286-1311`, `:1288`, `:1304-1306` · `file.part` : `:596`, `:610`, `:611`, `:1149` | **toutes tenues** (`fileRoot` `:1148`, groupe `:1149`) ; `:618`, `:1420-1430` sans objet, aucune translation |
| `file.cachet` : `:477-495`, `:499-501`, **CSF sur l'ancêtre `Comptoir` `:1132`** | `:477-508` ; `:499-501` tenue ; **`:1132` TENUE** — `comptoirGo` est nommé « Comptoir » `:1106` et `BuildApres(comptoirGo.transform)` `:1162` en fait un ancêtre du Cachet. **CAT a raison** (corrige le v1, B1) |
| `main.distribuee` : `:365-373`, `:380-385`, `:532` ; « `Face` sous `carte`, sans groupe » `:523-527` | `:366-373`, `:382-386`, `:533` ; `:521-533` — le « Face » porte lui aussi un `Mask` invisible `:539`, l'`Alpha` passe par un `CanvasGroup` posé par la régie (`RegieInterne.cs:118-121`) |
| `semaine.jeton-depense` : `Decider` `:322-335`, `Jeton(bool libre)` `:231-239` | `:340-344`, `:249-254` |
