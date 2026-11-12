# L2 — gestes de matière (DESIGN)

**Base** `0034237b` (`gate/cumul-client-2026-09-22`), branche `design/anim-l2-gestes-matiere`.
**Statut : DESIGN.** Aucun `.cs` touché, aucun créneau Unity pris, aucun typecheck lancé (gel gate).
Toute ancre `fichier:ligne` ci-dessous est relue **sur `0034237b`**, jamais recopiée d'un document : la
synthèse `mafia-unity-C1/Tools/anim-e2e-lecture/synthese.md` (11/11, HEAD `32f2e05f`) et le catalogue
`Tools/conformite-anim-2026-10-07/catalogue-mouvements.md` (CAT) sont des faits **rapportés** ; les
ancres de CAT sur ⑤, ⑨, ⑩ et ⑭ ont **dérivé** (annexe A).

**Périmètre.** Les 9 entrées L2 de la synthèse (`:43`). **7 retenues**, **2 écartées** (§0 D3).
Ce document ne rouvre pas : `Echelle` retirée · relâchement non animé · `Melange` ≤ 10 · `Alpha`
d'abord · pas de `Canvas` imbriqué · `Melange` interdit aux `Ambiance` · capture à t = 0.

---

## 0. Les quatre décisions qui changeraient l'architecture

**D1 — on attache APRÈS que le propriétaire a posé la valeur d'ARRIVÉE.** La régie libère d'elle-même
une piste finie dont chaque canal a rejoint la base du propriétaire (`FinRejointLaBase`,
`Regie.cs:405-438` ; pour un `Absolu` la comparaison est `v` contre `couples[…].baseF`, `:435-437`),
et `Couple.Init` capture cette base **à l'attachement** (`RegieInterne.cs:110-125`). Conséquences, les
deux dans le même sens : (i) aucune piste de L2 ne tient un emplacement après son mouvement — le quota
non-`Ambiance` ne fuit pas ; (ii) `Detacher` ne **défait** rien, puisque la base *est* la valeur
d'arrivée. C'est le patron maison, déjà relu : `Mouvements/CourseDeBascule.cs:8-10` (« le curseur est
déjà à sa position d'ARRIVÉE `xArr` […] la piste est libérée d'elle-même à la fin »), corps `:18-30`. **Si D1 bouge**,
il faut un `Detacher` explicite par entrée, et le détachement repeint l'état d'avant le geste.

**D2 — un seul écrivain par entrée : le site du GESTE, jamais le site du RE-RENDU.** Les quatre
contrôleurs reposent leur UI à chaque rendu, et trois d'entre eux **rejouent** l'état d'après-geste
mémorisé. Le site d'attache et le site **interdit** sont nommés par entrée au §2. **Si D2 bouge**,
chaque rafraîchissement redistribue les cartes, re-abat les cachets et re-tourne les jetons.

**D3 — deux entrées sortent du lot** (mesure, pas confort) : `decision.cachet` (CAT `:368`, `:500`) et
`semaine.jeton-depense` (CAT `:378`, `:621`). Raisons et détecteurs au §7. Elles ne sont ni maquillées
ni différées en silence : le lot livre 7 entrées, pas 9.

**D4 — `Echelle` hors L2.** La règle reçue est appliquée telle quelle. Son périmètre écrit est le
retour d'appui (`dettes-design-mouvement.md:29`, `design-retour-appui-v5.md:33`) ; je ne l'élargis pas
de ma propre autorité, je **n'ouvre pas** de canal `Echelle` dans L2 et j'en consigne le coût :
`semaine.jeton-depense` perd son unique canal (§7, TD-1218). Indépendamment de la règle, G11 refuse
déjà l'`Echelle` sur les deux cachets (`ContentSizeFitter` sur la cible même : `Gardes.cs:190-196`,
`DailyReviewScreenController.cs:1304-1306`, `ExceptionQueueController.cs:499-501`).

---

## 1. Dépendances

**L1 est LIVRÉ dans cette base** — la synthèse (`:48`, « Reco : L1 […] puis L2 ») est périmée :
`shell.entree`, `bandeau.entree`, `bascule.course` sont au catalogue (`CatalogueHud.cs:183-237`),
attachées en production (`AppShell.cs:1551`, `BandeauEphemere.cs:288`, `CourseDeBascule.cs:24`) et
épinglées (`MouvementsGardesPlayModeTests.cs:48` : 15 entrées). Commits `547d4d9f`, `99ed9a49`,
`ae48c8dc`. **L2 ne dépend donc d'aucun lot non livré** : pas de L1 à attendre, aucun art à produire,
aucun hôte à construire — les 7 hôtes retenus existent et sont cités au §2. Aucune entrée retenue n'est
`SansHote` (`Entree.PrefixeSansHote`, `Modele.cs:215`).

---

## 2. Les 7 entrées retenues

`Genre.Transition`, `Bloquante = false`, `Hote = Entree.HoteClient` pour les sept. La `Cause` (phrase de
fiction, ≥ 20 car. : `Gardes.cs:39`, `:54-56`) se **recopie** de la colonne récit de CAT à la ligne citée.
`Aisance` : membres recopiés de `Aisance.cs:21-25` (`Lineaire`, `Ease`, `EaseIn`, `EaseOut`, `EaseInOut`) ;
le constructeur `public Aisance(float x1, float y1, float x2, float y2)` (`Aisance.cs:16`) sert pour une
courbe non nommée. `Attacher(e, cible, r)` / `Transitionner(e, cible, de, vers)` : `Regie.cs:175`, `:184`
(`Transitionner` exige **un** canal `Absolu`, `:188-189`).

| Id | CAT | écran | hôte (fichier:ligne) + repos | geste : site d'attache | site INTERDIT | canaux (Propriete, Mode, de → vers) | pistes |
|---|---|---|---|---|---|---|--:|
| `decision.distribuee` | `:367`, `:499` | ⑤ | `carteRoot` = « CarteDuJour », `DecisionDetailScreenController.cs:141`, construit `:575-576` ; repos `localRotation` **+2°** (`:146` `InclinaisonCarteDeg = 2f`, posé `:584`) | `Afficher(carte, budget)` `:253`, **première** pose d'une carte (mémo du `card_id` pris avant `:257` ; `EtatSabot = carte == null` `:258`) | le reste de `Afficher` `:253` — rejoué à chaque rafraîchissement **et** par `AfficherApresGeste` `:400` | `Rotation` `Additif` **+5 → 0** · `Alpha` `Multiplicatif` **0 → 1**, 220 ms, `new Aisance(0.2f,0.8f,0.3f,1f)` puis `Lineaire`, `Fois(1)`. **Aucune translation** : `carteRoot` est enfant **direct** de « TableDeJeu » (`:567-568`, `HorizontalLayoutGroup`) sans `ignoreLayout` (`LayoutElement` `:607-611`) ⇒ G11 refuse (`Gardes.cs:190-192`) | 1 |
| `revue.jeton-rendu/jeton` | `:372`, `:547` | ⑯ | `b.Jeton.rectTransform`, `DailyReviewScreenController.cs:95`, construit `:568` | `AppliquerVerdict` `:644-649` (appelé `:236` validate / `:244` dismiss), **après** `PeindreVerdict` qui pose +12° à `:667` ; sous `if (verdict.token_returned)` `:662` | `PeindreVerdict` `:650` — rejoué pour **tous** les verdicts mémorisés à `:382` | `Transitionner` `Rotation` `Absolu`, **de 0 → vers 12** (la valeur du code, `:667`), 220 ms, `EaseOut` | 1 |
| `revue.jeton-rendu/bulle` | `:373`, `:547` | ⑯ | le `RectTransform` de « Bulle » (`:440`) ; son `CanvasGroup` existe (`:443`, champ `:94`) | `AppliquerVerdict` `:644-649`, **après** `b.Bulle.alpha = 0.72f` `:658` | `PeindreVerdict` `:650` (`:382`) | `Transitionner` `Alpha` `Absolu`, **de 1,00 → vers 0,72** (`:658`), 200 ms, `EaseOut` | 1 |
| `revue.cachet` | `:374`, `:548` | ⑯ | `tamponCachet` = « Cachet », champ `:83`, construit `:1284-1311` ; repos `localRotation` **+14°** (`:1293`), `ignoreLayout` `:1288`, `ContentSizeFitter` `:1304-1306` | `AppliquerLotSigne` `:719-724` (appelé `:256`), **après** `PeindreLotSigne` qui fait `tamponCachet.SetActive(true)` `:735` | `PeindreLotSigne` `:726` — rejoué à `:404` | `Rotation` `Additif` **+6 → 0** sur 160 ms · `Alpha` `Multiplicatif` **0 → 1** atteint à `T = 0,75` (= 120 ms) puis tenu, `EaseOut`, `Fois(1)`. **Pas d'`Echelle`** (G11, CSF `:1304-1306`) | 1 |
| `file.cachet` | `:375`, `:576` | ⑨ | « Cachet », `ExceptionQueueController.cs:477` ; repos `localRotation` **+8°** (`:482`), `ignoreLayout` `:478`, `ContentSizeFitter` `:499-501`. Construit **une fois** par `BuildApres` `:462` (appelé `:1162`), persiste | le mémo « ce rendu suit le geste », posé **là où `garderTranchee = true`** (`ApresPuisRecharger` `:437-438`) et par la couture `PoserApresPourTest` `:447-452` — **2 écrivains comptés** ; lu puis effacé dans `RendreApres` `:514-517` | `RendreApres` `:514` **sans** le mémo : `ApresPresent` (`:425`) reste vrai à tout rendu jusqu'au rechargement suivant, qui seul l'efface (`:177-178`) | mêmes canaux que `revue.cachet` (160 / 120 ms) | 1 |
| `file.part` | `:376`, `:577` | ⑨ | le GameObject « Parti », `ExceptionQueueController.cs:576`, construit par `Attendant` `:596-598` ; son `CanvasGroup` est posé `alpha = 0.28f` à `:610` | `RendreFile` `:568`, **après** `:576`, sous le même mémo que `file.cachet` | `RendreFile` `:568` sans mémo | `Transitionner` `Alpha` `Absolu`, **de 1,00 → vers 0,28**, 200 ms, `EaseOut`. **Aucune translation** (enfant direct de `fileRoot`, `HorizontalLayoutGroup`) | 1 |
| `main.distribuee` | `:377`, `:604` | ⑩ | les **3** « Face », `ExceptionDetailController.cs:528` ; repos repère Unity **+5 ♠ / 0 ♦ / −5 ♣** (`rotationCss` −5 / 0 / +5 à `:382`, `:384`, `:386`, appliqué `Euler(0,0,-rotationCss)` `:533`) et `anchoredPosition.y = -PxD(translateYCss)` `:532` | `RendreMain(c)` `:341` (appelé `:288`), **première** main servie pour un `card_id` donné (mémo) | `Render()` `:231` — rappelé par 6 sites, dont le **dépli du talon** `talonBouton.onClick` `:400` : sans mémo, l'éventail est redistribué à chaque dépli | `TranslationY` `Additif` **+48 u → 0** · `Rotation` `Additif` **+9 → 0** · `Alpha` `Multiplicatif` **0 → 1**, 150 ms, `EaseOut`, `Fois(1)`, **3** attachements à `Reglage.AvecPhase(0f / 0.045f / 0.090f)` (`Modele.cs:203`). La translation **passe** : le parent direct `carte` (`:524`) porte un `LayoutElement` (`:525`), **aucun** `LayoutGroup` — celui-ci est sur `main` (`:367`), le grand-parent, que G11 ne regarde pas (`Gardes.cs:190-192`) | 3 |

**Deux corrections à CAT, mesurées.**
1. `revue.jeton-rendu/bulle` — CAT `:547` met les deux pistes sous `verdict.token_returned`. Faux :
   `b.Bulle.alpha = 0.72f` est à `:658`, **hors** du `if` de `:662`. La bulle s'atténue pour **tout**
   verdict résolu ; seule la rotation du jeton est conditionnée. La piste de la bulle part donc du
   geste, sans condition.
2. `file.part` — CAT `:577` donne `de = 1,00 s'il était le premier, 0,78 sinon (:611)`. Sur ce chemin
   `de = 1,00` **toujours** : la carte tranchée gardait la **première** place (`:574-576`), et un
   `premier` non parti ne reçoit **aucun** `CanvasGroup` (`:610-611`) — son alpha valait 1,00. Le cas
   `0,78` ne se produit pas. ⚠️ Et la file entière est **détruite puis reconstruite** à chaque rendu
   (`:570-571`) : il n'existe aucun objet qui *transite*. La piste anime un nouveau-né ; c'est le mémo
   de D2, et lui seul, qui l'empêche de rejouer.

---

## 3. Falsifiables

**GL2-1 — STRUCTURELLE : la piste est attachée à la bonne cible, après le geste.** Par entrée, sur la
régie du montage, en parcourant les 48 rangs de `Regie.Inspecter(rang, out entree, out cible)`
(`Regie.cs:141-147`, lecture seule, sans allocation) :
(a) **anti-vacuité, avant le geste** : 0 piste dont `entree.Id` est celui de l'entrée ;
(b) **après le geste** : ≥ 1 piste de cet `Id` dont `cible` est `ReferenceEquals` à l'hôte nommé au §2
— l'identité de la **référence**, jamais le `name`, jamais le parent ;
(c) **cible inerte** : aucune piste de cet `Id` sur l'hôte voisin — ⑤ « Degrade » (`:711`), ⑯ « Verbe »,
⑨ « Verre » (`:469`), ⑩ la `carte` parente (`:524`).
**Contrôle positif qui DOIT rougir** : déplacer l'attachement au **site INTERDIT** du §2 ⇒ (a) voit une
piste avant le geste. Un tour par entrée, mutation relevée.

**GL2-2 — la VALEUR écrite par la régie, sur un corps de succès.** `ValeurEcrite(cible, p, out v)`
(`Regie.cs:152-165`) rend `true` et `v` = la valeur attendue à `MouvementTunables.Epsilon(p)`
(`MouvementTunables.cs:83-100`). Elle n'est vraie **que tant qu'une piste tient le couple** (`:158`
exige `occupant >= 0`) ⇒ l'épingle se prend **à mi-course**, horloge **injectée**
(`Regie.Horloge`, `Regie.cs:64`), pas l'horloge réelle.
*Monde dégénéré écarté* : par D1 le propriétaire a **déjà** posé la valeur d'arrivée ; une épingle sur
la propriété de la cible serait donc vraie **sans aucune piste**. C'est précisément pourquoi
l'assertion porte sur `ValeurEcrite` et pas sur `localRotation` / `CanvasGroup.alpha`.

**GL2-3 — le quota ne fuit pas (D1).** Par entrée : `regie.PistesVivantes` (`Regie.cs:70`) relevé
**avant** le geste, **après** (= avant + `Pistes`), puis après `DureeTotaleS` + un `Tick` (= la valeur
d'avant). Les trois comptes sur **la même** régie — jamais l'un sur `RegieMouvement.Courante` et
l'autre sur une instance de test.
**Contrôle positif** : une entrée jumelle, hors catalogue, dans l'assembly de tests, dont un canal
`Multiplicatif` finit à **0,72** au lieu de 1 ⇒ `PistesVivantes` **ne revient pas**. Sans ce témoin,
GL2-3 passe aussi quand la régie ne fait rien du tout.

**GL2-4 — statiques du catalogue** : `Gardes.Toutes(CatalogueHud.Entrees, ContexteRendu.Defaut)` vide ;
`CatalogueHud.Entrees.Count == 22` (15 aujourd'hui, `MouvementsGardesPlayModeTests.cs:48`) ; G4 par
écran ≤ 16 (`Gardes.cs:98-119`, comptes du §4) ; `RefusMelange` (`Regie.cs:73`) **inchangé** — L2
n'ouvre aucun canal `Melange`.

**Dimensionnement** (§5 q6) : ⑯ le roster porte **≥ 2** billets et **un seul** est tranché, sinon « la
bonne cible » est vraie par unicité · ⑩ les **3** « Face » sont trois cibles **distinctes** et les trois
`PhaseS` diffèrent (0 / 0,045 / 0,090) · ⑨ la file porte **≥ 2** attendants en plus du « Parti ».

---

## 4. Quota — G4 et le plafond `Melange`

`Gardes.G4` (`Gardes.cs:98-119`) somme les `Pistes` **déclarées** des entrées qui `Concerne(ecran)`
(`Modele.cs:248-253`), plafond `PistesParEcranMax = 16` (`MouvementTunables.cs:28`). Les 11 entrées
`Entree.Tous` du catalogue d'aujourd'hui pèsent **12** pistes sur **chaque** écran (pouls 2 ; tremble,
gyrophare, filet, anneau, aiguille, bandeau.sortie, retour.appui, retour.appui-voile, shell.entree,
bandeau.entree : 1 chacune). Avec L2 : **⑤ 13 · ⑨ 14 · ⑯ 15 · ⑩ 15** — tous sous 16.
⚠️ **① est déjà à 16** (12 + néon 2 + fumée 1 + scintillement 1) : toute future entrée `Entree.Tous`
fait rougir G4 sur ①. L2 n'en ajoute **aucune** — c'est ce qui le fait tenir.
Plafond `Melange` : `PistesMelangeMax = 10` (`MouvementTunables.cs:26`). L2 retenu = **0** `Melange`
(la seule entrée qui en portait, `decision.cachet`, sort du lot). Le quota non-`Ambiance` à l'exécution
reste 16 dont 1 réservée au retour d'appui (`Regie.cs:539-547`), soit 15 utilisables ; par D1 les
pistes de L2 se libèrent seules, donc au plus `Pistes` d'une entrée à la fois.

---

## 5. Fichiers touchés — lignes pour le fusionneur

| fichier | ce qui change | surface de conflit |
|---|---|---|
| `Assets/Scripts/ShellContracts/Mouvements/CatalogueHud.cs` | 7 `Entree` **neuves** et leurs constantes de durée, **après `:237`** (fin de `BasculeCourse`) ; les 7 noms ajoutés à la liste `Entrees` | **`:240-245`** (la liste) est la seule ligne existante modifiée |
| `Assets/Scripts/Shell/DecisionDetailScreenController.cs` | un mémo de `card_id` + 1 attachement dans `Afficher` `:253-258` | `:253-258` |
| `Assets/Scripts/Shell/DailyReviewScreenController.cs` | 2 attachements dans `AppliquerVerdict` **`:644-649`** ; 1 dans `AppliquerLotSigne` **`:719-724`**. Rien dans `PeindreVerdict` `:650` ni `PeindreLotSigne` `:726` | `:644-649`, `:719-724` |
| `Assets/Scripts/Operational/Exceptions/ExceptionQueueController.cs` | un mémo posé à `:438` **et** `:447-452`, lu/effacé dans `RendreApres` `:514-517` ; 2 attachements (`:514-517`, `:568-576`) | `:438`, `:447-452`, `:514-517`, `:568-576` |
| `Assets/Scripts/Operational/Exceptions/ExceptionDetailController.cs` | un mémo de `card_id` + 3 attachements dans `RendreMain` `:341`, après `:386` | `:341`, `:382-386` |
| `Assets/Tests/PlayMode/MouvementsGardesPlayModeTests.cs` | **`:48`** : le compte 15 → 22, une ligne | `:48` |

**Fichiers chauds NON TOUCHÉS, et c'est une propriété du lot** : `Mouvements/Regie.cs`,
`ShellContracts/Retour.cs`, `Shell/AppShell.cs`. L2 n'ajoute aucun canal, aucune méthode de régie,
aucune garde, aucune entrée `Entree.Tous` : tout passe par la **donnée** (`CatalogueHud`) et par
`Attacher` / `Transitionner` existants. Une session voisine peut travailler dans `Regie.cs` sans
rencontrer L2 avant le gate.

---

## 6. Ce qu'une capture doit prouver

**Capture à t = 0** (règle en vigueur) : la première image clé est **tenue**. Quatre entrées y ont
α = 0 (`decision.distribuee`, `revue.cachet`, `file.cachet`, `main.distribuee`) ⇒ **l'objet est absent
de l'image**. Une capture à t = 0 ne prouve donc *pas* le mouvement : elle prouve que rien d'**autre**
n'a bougé dans l'écran.
**Capture à t = `DureeTotaleS` + une image** : elle doit être **identique** à celle du même montage
**sans l'entrée**. C'est la seule assertion de pixels qui rendrait l'image mensongère — un mouvement
qui laisse un **résidu** au repos (angle non refermé, alpha non revenu, carte décalée). Deux
résolutions. Aucune garde par pixel au-delà de celle-là.
**Sous `PolitiqueMouvement.Reduit`** : aucune entrée de L2 ne déclare `PoseDeReposS`, donc
`MouvementDefini.PoseALaFin` (`Modele.cs:154-155`) — « un mouvement fini saute à sa FIN (l'état du
propriétaire) » ⇒ même image que ci-dessus, et c'est assertable.
**Classes** : matière, élément absent, geste, lisibilité ⇒ **A/B**, corrigés fidèlement ; nuance et px
⇒ **C**, consignés, ni correctif ni tour de juge.

---

## 7. Dettes — les deux entrées écartées, et une carte à amender

**TD-1189 — `decision.cachet` (⑤) sort du lot.** Trois mesures, chacune suffisante.
(a) La matière désignée par CAT `:500` (« son `Image` `tf` ») est, sur `0034237b`, le **stencil** d'un
masque : `tf.sprite = RoundedRectMask`, `tf.color = Color.white`
(`DecisionDetailScreenController.cs:706-709`) puis
`tampon.AddComponent<Mask>().showMaskGraphic = false` (`:710`). Un `Melange` y serait **admis**
(`Couple.Realisable` ne demande qu'un `Graphic`, `RegieInterne.cs:101-102`) et **jamais rendu** : une
piste vivante qui écrit, et rien à l'écran. Ce dépôt a déjà nommé ce prédicat en production —
`Retour.MasqueInvisible` (`Retour.cs:153-155`) classe exactement ce cas comme « ne rend pas » et
`RendSurface` (`:113`) l'écarte. La prémisse de CAT (série 4 `.tampon` crème/brique) est morte : la
série 6 l'a remplacée (`:101`).
(b) `Echelle`, son second canal, est hors L2 (D4).
(c) La seule matière visible restante, « Degrade » (`:711-712`), est un **re-ciblage du geste
principal de ⑤** — un arbitrage de matière, pas un câblage ; et sa visibilité **court contre la réponse
réseau** : `Commit()` `:353` attend le serveur (`:362`), puis `PoserLApres` → `AfficherApresGeste`
`:395-400` → `Afficher` repose l'écran et `:402` fait `tampon.SetActive(false)`. Une réponse en moins
de 180 ms efface la frappe.
**Détecteur** : une garde de source qui rougit si un canal `Melange` cible un `Graphic` portant
`Mask.showMaskGraphic == false` — réutilise `Retour.MasqueInvisible` (`Retour.cs:153-155`), déjà écrit
et déjà relu ; elle ferme la **classe**, pas cette instance.

**TD-1218 — `semaine.jeton-depense` (⑭) sort du lot.** (a) Son unique canal est `Echelle` (CAT `:378`,
`:621`) : D4 le retire, l'entrée n'a plus de canal. (b) Indépendamment : le jeton **n'existe pas** d'un
rendu à l'autre — `CompressionScreenController.cs:208-209` détruit tous les enfants de `jetons`, et
`Jeton(bool libre)` `:249-254` crée un GameObject neuf nommé « Libre » **ou** « Depense », sa couleur
**cuite dans le sprite** à la construction (`:254`). Il n'y a pas de jeton qui se retourne : il y a un
jeton remplacé. Le geste est `Decider` `:340-344` (câblé `:337`).
**Détecteur** : la garde statique du catalogue (GL2-4) rougit si un canal `Echelle` entre au
catalogue ; et l'entrée n'est rouvrable qu'avec un hôte qui **survit** au rendu — une garde
structurelle « le jeton dépensé est le MÊME `RectTransform` qu'avant le geste » la tiendrait.

**TD-1219 — les ancres de CAT sur ⑤, ⑨, ⑩, ⑭ sont périmées** (annexe A) et sa ligne `:500` porte une
**prémisse fausse** sur la matière du tampon de ⑤. À amender par **paraphrase** (jamais en citant
l'énoncé faux), au même commit que le contrôle, motifs désignés par index, comptes avant/après et
portée écrite. Non fait ici : ce document ne touche pas CAT.

---

## 8. Non mesuré (gel gate)

Un gate E2E tourne : **lecture et écriture seulement**. Donc, non mesuré ici — `tsc`/Roslyn et son
contrôle positif · toute suite PlayMode · les captures du §6 et leurs deux résolutions · le coût GPU
des 7 pistes · les `Refus` / `RefusMelange` à l'exécution · la fréquence réelle de `Render()` de ⑩ en
jeu (les 6 appelants sont comptés par lecture de source, `:125`, `:128`, `:162`, `:198`, `:400`,
`:482`, pas par un run). Aucun chiffre de ce document ne vient d'une exécution.

---

## Annexe A — ancres de CAT re-mesurées sur `0034237b`

| CAT dit | `0034237b` |
|---|---|
| `decision.distribuee` : `EtatSabot` `:174`, `:179-184` | déclaré `:39`, posé `:258` |
| `carteRoot` « CarteDuJour » `:302-328`, repos `:311`, `flexibleWidth = 1` `:328`, `HorizontalLayoutGroup` `:299-300` | `:575-576`, repos `:146` / `:584`, **`flexibleWidth = 0f`** `:610`, groupe `:567-568` |
| `decision.cachet` : `BoutonLire` `:428-429`, `Image tf` « `RoundedRectOutline` rouge `#93402c` » `:416-419` | `:725-726` ; **`RoundedRectMask`, `color = Color.white`** `:706-709` + `Mask showMaskGraphic = false` `:710` |
| ⑯ : `:395`, `:443`, `:658`, `:662`, `:667`, `:719-724`, `:735`, `:751`, `:1276`, `:1286-1311`, `:1288`, `:1304-1306` | **toutes tenues** |
| `file.cachet` : `:477-495`, `:499-501`, CSF sur l'ancêtre `Comptoir` `:1132` | `:477-508`, `:499-501` tenue ; **aucun CSF sur `Comptoir`** — `BuildApres(comptoirGo.transform)` est `:1162`, et le seul `ContentSizeFitter` du fichier est `:499` |
| `file.part` : `:596`, `:610`, `:611` | tenues ; `:618`, `:1420-1430` sans objet (aucune translation) |
| `main.distribuee` : `:365-373`, `:380-385`, `:532` ; « `Face` sous `carte`, sans groupe » `:523-527` | `:366-373`, `:382-386`, `:533` ; `:521-533` (le `Face` porte lui aussi un `Mask` invisible, `:539` — l'`Alpha` passe par un `CanvasGroup` posé sur `Face`, `RegieInterne.cs:118-121`) |
| `semaine.jeton-depense` : `Decider` `:322-335`, `Jeton(bool libre)` `:231-239` | `:340-344`, `:249-254` |
