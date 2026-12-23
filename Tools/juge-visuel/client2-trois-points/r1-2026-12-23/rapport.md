# Juge visuel ⊥ — trois points jamais vus (retour · Acheter un local · Cuire) — r1 — 2026-12-23

Dossier : `/home/erutheone/project/mafia-unity-F/Tools/juge-visuel/client2-trois-points/r1-2026-12-23`
Scripts : `mesures/*.py` · **sorties collées : `mesures/sorties/*.txt`** · découpes : `mesures/crops/`
(reproductibles par `mesures/26-crops-cites.py`). Captures ouvertes : les **12**, aux deux résolutions.

**Aucune maquette de référence** (borne de `dossier.md`). Les temps 1 et 3 du mandat deviennent
donc : inventaire de la **capture seule**, et écarts mesurés contre des **témoins internes** —
la même grandeur à l'autre résolution, la planche sœur (`g0` sans panneau contre `g2` avec,
`g3` sans pupitre contre `g4` avec), ou la cible de doigt qu'on vient de toucher.

**Classes** (ruling user 07/10, repris par `dossier.md`) : A/B = ce qu'un joueur perçoit (fond,
matière, élément absent ou de trop, texte, geste, lisibilité) ⇒ **BLOQUANT / MAJEUR**, et le
verdict tombe · C = pixel ou nuance ⇒ **MINEUR**, consigné sans suite · ASSUMÉ = écart déclaré
dans `dossier.md`, dont je vérifie seulement qu'il est rendu proprement · ARBITRAGE = deux
lectures possibles, à trancher hors du client.

---

## Verdict : NON APPROUVÉ

Cinq écarts de classe B subsistent, dont trois tiennent au **pupitre, qui arrive posé de travers
sur la fiche** (56 px de fiche orpheline au-dessus, titre tranché à 2 px sur 31, barre d'action
de 28 px contre 104) et un au **panneau d'achat, modal qui n'assombrit rien derrière lui**.

**Sur quoi le verdict ne repose pas** : `dossier.md` dit que le test « rouvre le panneau / remet
le pupitre au premier plan avant le rendu ». **`g2` et `g4` sont donc tous deux mis en scène par
le harnais**, et B1, B2 et B4, qui portent sur des **empilements**, héritent du même doute
(§6.3). Le verdict tient néanmoins sans eux : **B3** (la typographie et la barre d'action
*internes* au pupitre) et **B6** (le libellé des 35 cases) sont du **contenu**, pas de
l'empilement, et aucune mise en scène ne les produit.

---

## Contrôle positif — ce que l'instrument trouve ÉGAL

| # | grandeur | valeur | portée | sortie |
|---|---|---|---|---|
| 1 | largeur de toutes les captures | 1080 px | 12/12 | `00` |
| 2 | anneau du retour, bbox | (44,144)–(125,225), **82 × 82 px** | **10** captures, ±1 px | `03b` |
| 3 | chevron « ‹ », coin du gabarit à égalité **exacte** | **(79, 176)**, bbox 12 × 23 px | **7** captures, 2 résolutions | `12` |
| 4 | chevron, détection **lâche** (forme, pas pixels) | **1 seule** tache crème compatible dans le coin du retour, et c'est lui | `g1`, 2 résolutions | `25` K |
| 5 | disque intérieur de l'anneau | (11, 17, 27), **opaque**, non voilé dans `g4` | 6 captures, 2 résolutions | `14`, `25` H |
| 6 | panneau `g2`, largeur | x 33–1046 = **1014 px = 93,9 %** | 1920 et 2400 | `20` A |
| 7 | grille, pas horizontal | cases x 72–242, 259–429, 447–616, 634–804, 821–991 ; gouttières **16/17/17/16 px** | **toutes** les rangées, les 3 états | `10b` |
| 8 | CTA « Acheter un local » | **111 × 936 px**, x 72–1007 | 1920 et 2400 | `11` |
| 9 | écart dernière rangée → légende | **26 px** | 1920 et 2400 | `11` |
| 10 | légende du panneau | 2 lignes, h **29** et **28 px** | 1920 et 2400 | `11` |
| 11 | case « Cuire » | **288 × 104 px**, x 80–367 | 1920 et 2400 | `07` |
| 12 | capitales « C » et « B » des deux cases | **23 px** chacune | 1920 et 2400 | `14` |
| 13 | panneau du pupitre | **1010 × 423 px**, x 35–1044 | 1920 et 2400 | `06c` |
| 14 | lettres de « SOUDURE VARNE » | **31 px** (y 1706–1736 / 1226–1256) | 1920 et 2400 | `20` E |
| 15 | fiche du labo | liseré doré y **1652 / 1172**, bas net y **2118 / 1638** ⇒ **467 px** | 1920 et 2400 | `06b`, `25` J |
| 16 | liseré doré de la fiche, ligne y | **identique dans `g3` et dans `g4`** (écart **0 px**) | 1920 et 2400 | `06b` |
| 17 | encre crème de « La Lisière » dans `g0` | **702 px**, y 245–267 | 1920 et 2400 | `25` I |
| 18 | dock, panneau ouvert | **100,0 %** de pixels identiques à `g0` | 1920 et 2400 | `16c` |
| 19 | décor hors panneau `g2`, `g0` vs `g2` | écart de luma **+0,0** en 4 points | 1920 et 2400 | `08` |
| 20 | bouton « ACHETER UN LOCAL » du quartier | **496 × 103 px**, x 17–512, y 279–381 | bbox posée sur 1920 | `21` B' |
| 21 | « Allumer le feu » / « Cuire » | **980 × 28** / **288 × 104**, encre **11** / **23 px** | 1920 et 2400 | `07` |

### Audit des contrôles

**Ont discriminé** (contrôles négatifs) : gabarit du chevron sur l'image recadrée sans le coin →
**0** (`12`) · aplat du pupitre cherché dans `g3` → **0** ligne pleine (`06c`) · centre du panneau
`g0` vs `g2` → **0,0 %** identiques (`09`) · ligne de fond pur entre deux rangées → **0** case
(`10b`) · fiche cherchée dans `g0` à x=540 → bande sombre de 40 px seulement, contre 464 dans
`g3` (`25` J) · crème cherchée dans le ciel → **0 px** (`25` I) · 60 lignes au-dessus du haut du
panneau → **0** différence `g0`/`g2` (`20` A) · dans `24`, **58 lignes plates sur 62** au-dessus
du pupitre avant les 2 lignes d'encre · l'anneau du retour **identique** dans `g3` et `g4` alors
que tout le reste y est voilé (`25` H).

**Ont ÉCHOUÉ — aucun de leurs chiffres n'est repris :**

| script | contrôle ou grandeur | ce qui s'est passé | remplacé par |
|---|---|---|---|
| `03` | « 0 px doré dans le dock » | **190 px** trouvés : c'est le **soulignement doré de l'onglet actif** (x 240–277 sur Empire, 427–465 sur Famille, conforme à la colonne `onglet` du `journal.tsv`) ⇒ requalifié en contrôle **positif** | `03b` |
| `03b` | fenêtre « vide » y 430–600 | **2** composantes sur `g1` (titre « LA FAMILLE »), **7** sur `g2` (titre du panneau) : la fenêtre n'était pas vide ⇒ contrôle **nul sur `g1` et `g2`**, valide (0) sur `g0`, `g3`, `g4` | — |
| `05` | décor 260 px plus haut | **206** puis **1887 px** dorés trouvés (décor, or du bandeau) ⇒ nul | `05b`, `24` |
| `05b` | « bande vide du panneau » | **628 px** : la fenêtre tombait sur la vignette du pupitre ⇒ nul | `24` (contrôle intégré) |
| `06` | les deux contrôles | fenêtres trop larges : les mêmes teintes existent dans le bandeau haut ⇒ **aucun chiffre repris, y compris le facteur de voile** | `25` H |
| `06b` | bande orpheline à 1920 | donnait **−47 px** (pixels isolés du décor voilé égaux à l'aplat du pupitre) ; seul son **liseré doré y 1652/1172** est repris, avec son contrôle à 0 px | `06c` |
| `08` | haut du panneau | annonçait **y = 279** : c'est le remplissage sombre du **bouton du quartier** à x=60, pas le panneau | `20` A (**y = 306**) |
| `09` | bbox du bouton du quartier | y-min 255 était le **bord de la fenêtre de recherche** ⇒ 499 × 127 et « 42,3 % » gonflés ; seuls ses contrôles (100 % / 0,0 %) servent | `21` B' (**496 × 103**, **28,6 %**) |
| `10` | détection des cases | **0 case** (le fond de case n'est pas uniforme le long d'un segment) | `10b` (gouttières) |
| `11` | gouttière à 1920 | **3** lignes d'encre : c'est l'**ascenseur à x=999**, dans la fenêtre ⇒ nul à 1920, valide à 2400 | — |
| `14` | « contraste anneau / fond » | l'échantillon « anneau » (x 45–51) retombait sur le **disque** : l'anneau n'a jamais été échantillonné ⇒ **aucun contraste d'anneau n'est avancé** ; seules les valeurs du **disque** sont reprises | `25` H (témoin) |
| `15` | bbox de la fiche | colonne x=40, c'est-à-dire une corde du **coin arrondi** ⇒ 439 px faux | `25` J |
| `16`, `16b` | haut du dock | attrapaient des lignes uniformes du décor et de l'eau | `16c` (test d'identité) |
| `20` B | bbox du bouton à 2400 | la bande sombre sous le bandeau se confond avec le bouton (h = 152 au lieu de 103) | `21` B' |
| `20` C | « 0 ligne d'encre dans le bandeau » | **6** puis **35** lignes trouvées : le seuil `luma > 120` attrape le décor clair ⇒ nul | `25` I (test de **crème**) |
| `20` D, `22` F | bbox de la fiche | une colonne isolée tombe sur du contenu ; une moyenne de ligne attrape le dock | `25` J |
| `21` B' | « 3 lignes témoins sombres à 2400 » | **2/3** : la ligne y = 329 traverse l'encre du libellé du bouton ⇒ contrôle **partiel**, et c'est dit ici plutôt que présenté comme un succès | — |
| `21` C' | encre de « La Lisière » | fenêtre y 190–300 : elle contenait le **chevron crème du retour** (y 176–198) ⇒ 730/583 contaminés | `25` I (**702/555**) |
| `21` D' | hauteur de la fiche | 313 px à x=120 contre 252 px à x=960 : les deux colonnes butent sur du contenu différent ⇒ incohérent, écarté | `25` J |
| `22` G3 | rayon d'arrondi | rendait « ~1 px », artefact de la bbox par gouttières ⇒ **le rayon n'est pas mesuré**, aucune valeur n'est avancée | — |

---

## 0. L'écran, tel que les captures le disent

Pas de maquette : ce qui suit est lu **sur la capture**, et sert de grille de gravité.

- **But.** Trois gestes d'un jeu de gestion en portrait : revenir en arrière depuis n'importe
  quel écran · acheter un local dans le quartier · mettre un labo au travail.
- **Ordre de lecture** (quartier) : 1. le bandeau haut (argent, jauge Froid/Chaleur, jour),
  le plus clair et le plus contrasté ; 2. le bouton « ACHETER UN LOCAL », seule plaque opaque
  posée sur le décor ; 3. le décor 3D et ses étiquettes. Le « ‹ » vient **après** — et c'est
  juste : un retour ne doit pas disputer la vedette.
- **Zones.** bandeau haut fixe (y 0–142) · rangée du retour (y 144–~240) · corps (décor 3D ou
  panneau) · dock à 4 ronds, intact dans tous les états.
- **Traits d'identité** — ce qui fait que c'est *cet* écran : (a) l'**or** (anneau du retour,
  titres, CTA, soulignement de l'onglet actif) sur un **bleu nuit** quasi noir ; (b) le **coin
  arrondi et le liseré doré** de toute plaque qui porte du contenu ; (c) une **serif dorée**
  pour les titres, une bâton claire pour le corps ; (d) un **rythme ample** : cases de 104 px,
  rangées de 78 px, gouttières de 16 px.

Ce sont les traits (b) et (d) que le pupitre de `g4` ne porte pas.

---

## 4. Lecture globale — les trois points se lisent-ils ?

**Point 1 — le retour : oui, sans réserve.** Un seul « ‹ » par écran, au pixel près le même sur
les 7 planches testées et aux deux résolutions : gabarit retrouvé à égalité **exacte** une fois
et une seule, toujours au coin **(79, 176)**, contrôle négatif 0. Et comme un gabarit exact ne
verrait pas un chevron **redessiné**, une seconde détection, **lâche** (toute tache crème de
forme compatible, sur toute l'image), ne trouve elle aussi **qu'une** tache dans le coin du
retour, et c'est le même. La Famille n'en a donc plus en propre — rien ne double. Le chevron est
posé sur un **disque opaque**, identique partout, y compris là où le décor derrière est clair,
et ce disque n'est **pas voilé** dans `g4` quand tout le reste l'est. Rien à redire. *Réserve de
forme* : ce point atteste que le retour est **dessiné**, correctement et une seule fois ; aucune
image ne peut attester qu'il **ramène** quelque part (§6.12).

**Point 2 — « Acheter un local » : le critère du dossier est tenu, une chose se voit quand
même.** À 2400 le panneau entier tient (y 306–2118, 75,5 % de l'écran) : 7 rangées de types,
puis **7 × 5 = 35 cases**, légende et CTA d'un seul tenant, **aucun ascenseur**. À 1920 l'union
des deux états couvre les mêmes 35 cases (2 rangées visibles en haut, les **7** en bas), le
pouce de l'ascenseur (674 px sur une glissière de 974) se déplace de **300 px**, et la légende,
le CTA (111 × 936) et le dock sont intacts — le dock est **100,0 %** identique à l'écran sans
panneau. *Mais* le panneau modal **n'assombrit rien** derrière lui (décor pixel-identique à `g0`,
écart de luma 0,0) alors que le pupitre de `g4`, modal lui aussi, voile tout à **0,42** ; à 2400
**28,6 %** du bouton « ACHETER UN LOCAL » du quartier reste découvert, en pleine lumière, ses 27
premières rangées sur 103 dépassant au-dessus du panneau. S'y ajoute un problème de
compréhension : les 35 cases sont étiquetées « 5,0 », « 6,0 »… « 9,3 », des coordonnées brutes.

**Point 3 — « Cuire » : le libellé est juste, l'arrivée ne l'est pas.** La 1ʳᵉ case dit bien
« Cuire » et porte l'action principale (aplat doré 288 × 104, contre une case ajourée pour
« BLANCHIR »). Mais ce qu'elle ouvre **n'appartient pas à cet écran** : un rectangle (22, 22, 28)
de 1010 × 423, **coins carrés** (largeur constante dès +1 px), sans liseré doré, posé **56 px
trop bas** sur une fiche de 467 px qu'il ne couvre pas. Résultat : une **bande orpheline de
56 px** au-dessus, terminée par les **sommets de lettres tranchés** de « SOUDURE VARNE » —
**2 px d'encre** sur les **31** mesurés dans `g3`, soit **6 %** : un pointillé doré au ras du
panneau. Dessous, l'échelle change (capitale du titre **14 px** au lieu de **31**), et surtout
l'**unique geste** du pupitre, « Allumer le feu », a une encre de **11 px** dans une barre de
**28 px** de haut, là où la case qu'on vient de toucher offre **23 px** d'encre dans **104 px**.
Le joueur presse un bouton confortable et tombe sur un filet.

---

## 3. Écarts

Trié : **0 BLOQUANT · 5 MAJEUR · 3 MINEUR · 1 ASSUMÉ · 1 ARBITRAGE.**

| # | partie (id) | classe | mesure capture | témoin interne | delta | sortie | note |
|---|---|---|---|---|---|---|---|
| **B1** | `g4.pupitre` / `g3.fiche.titre` — bande orpheline + titre tranché | **MAJEUR (B, texte coupé)** | haut du pupitre **y = 1708** (2400) / **1228** (1920) ; liseré doré de la fiche **y = 1652 / 1172** ; encre du titre dans `g4` : **y 1706–1707 = 2 px** | le même titre dans `g3` : **y 1706–1736 = 31 px** — souligné (1738–1739) **exclu**, ligne vide 1737 trouvée ⇒ contrôle OK | **56 px** de fiche orpheline (**2,33 %** de la hauteur à 2400, **2,92 %** à 1920) ; **6 %** du titre survit | `06b`, `20` E, **`24`** | Même cause que B2. Valeurs **identiques aux deux résolutions** ⇒ pas un effet de cadrage. `24` porte son propre contrôle négatif : **58 lignes plates sur 62** avant les 2 lignes d'encre. Porte sur un **empilement** ⇒ §6.3. |
| **B2** | `g4.pupitre` — matière étrangère à l'écran | **MAJEUR (B, matière)** | 1010 × 423 px, aplat **(22, 22, 28)**, largeur **constante** à +1, +2, +4, +8, +30 px sous son haut ⇒ **coins carrés** ; **aucun** liseré | toute autre plaque de ces écrans porte coin arrondi **et** liseré doré (fiche `g3`, panneau `g2`, cartes `g1`) | fiche **467 px** / pupitre **423 px** ⇒ **44 px plus court**, et pourtant il **descend 12 px sous elle** (2130 contre 2118) | `06c`, `25` J | **L'écart le plus faible du lot** : il n'a pas de référence, seulement la cohérence interne de l'écran. Un lecteur strict de la borne « contenu du pupitre au-delà de son arrivée » peut le rayer — le verdict ne bouge pas. Le rayon d'arrondi des autres plaques n'est **pas** mesuré (cf. audit). §6.3. |
| **B3** | `g4.pupitre.cta` — « Allumer le feu » | **MAJEUR (B, lisibilité puis geste)** | encre du libellé **11 px**, dans une barre de **980 × 28 px** (1,17 % de la hauteur à 2400 ; 1,46 % à 1920) | case « Cuire », celle que le joueur vient de toucher : encre **23 px** dans **288 × 104 px** | encre **÷ 2,1** ; hauteur de la cible **÷ 3,7** | `07` | **Mené par la lisibilité**, qui se mesure sur l'image ; la taille de la cible corrobore, et la zone tactile réelle n'est pas mesurable (§6.1). **Ne dépend d'aucun empilement** : c'est le contenu du pupitre, et c'est explicitement « son geste » au sens de la borne ⇒ **porte le verdict**. |
| **B4** | `g2.panneau` — modal sans voile, bouton du quartier qui dépasse | **MAJEUR (B, fond + élément de trop)** | décor hors panneau **pixel-identique** à `g0` (écart de luma **+0,0** en 4 points ; contrôle positif 100 %, négatif 0,0 %) ; bouton (496 × 103) encore **28,6 %** découvert à 2400, **3,2 %** à 1920 ; **27 rangées sur 103** (y 279–305) au-dessus du panneau à 2400 | le pupitre `g4`, modal lui aussi, voile le décor et le liseré doré de la fiche à **0,42** | voile **1,00** contre **0,42** | `08` (voile nul), `25` H (voile de `g4`), `21` B' (bouton) | Deux modaux de la même pile, deux traitements du fond. Le coin arrondi du bouton du quartier reste en pleine lumière contre le panneau : il a l'air encore touchable. Le 0,42 vaut sur les valeurs **franches** (décor des deux côtés, liseré doré) ; à l'intérieur de la fiche, déjà sombre (13–33), le rapport n'est pas interprétable (0,87/0,67/0,52 : la quantification domine). Porte sur un **empilement** ⇒ §6.3. |
| **B5** | `g2.terrain_vague` — étiquettes en coordonnées brutes | **MAJEUR (B, compréhension)** | **35 cases** en **7 rangées de 5**, étiquetées « 5,0 6,0 7,0 8,0 9,0 / 0,1 1,1 … / … 5,3 6,3 7,3 8,3 9,3 » ; la grille occupe **640 px = 35,3 %** de la hauteur du panneau | les **7** rangées de types au-dessus (y 412–1122), nommées en clair : « Labo · 30 000 € », « Serre · 7 500 € » | série de **10** colonnes repliée sur **5** ⇒ la rangée saute de « 9,0 » à « 0,1 » | `10b`, `22` G1/G2, crops `c_g2_2400_r1`, `c_g2bas_1920_findeliste` | Rien dans `dossier.md` ne le déclare ASSUMÉ. **Ne dépend d'aucun empilement** : c'est du contenu ⇒ **porte le verdict**. |
| **C1** | `g2.panneau` / `district.titre` — bas de « La Lisière » rogné à **1920** | **MINEUR (C)** | encre crème : **702 px** dans `g0`, **555 px** dans `g2` à 1920 ; le libellé s'étend y 245–267, le panneau commence à **y = 265** ⇒ **3 lignes sur 23** recouvertes | **le même libellé à 2400** : **702 px** dans `g0` **et** dans `g2` ⇒ intact | **3 px sur 23** de hauteur (13 %), **−147 px = −21 %** d'encre (les empattements sont la partie la plus large) | `25` I, crops `c_g0_1920_lalisiere` / `c_g2_1920_lalisiere` | **Même cause que B4** (bord du panneau posé trop haut à 1920). **Pas MAJEUR** : 3 px sur 23, le libellé reste entièrement déchiffrable, rien de la lecture ne change et le joueur n'a pas à agir dessus tant que le modal est ouvert — le mandat décide la gravité au temps 4, pas à la magnitude. C'est **l'écart le plus réfutable du rapport** : si « La Lisière » compte pour une étiquette de quartier, il tombe en plus hors périmètre. |
| **C2** | `retour.bande` — rangée du retour sur bande opaque à 2400, sur décor nu à 1920 | **MINEUR (C)** | à y = 185, x 150–1000 (jauge exclue) : écart-type **0,00** à 2400 (bande opaque), **41,22** à 1920 (min 72 / max 168) sur `g0` et `g3` ; 1ʳᵉ ligne non uniforme : **y = 240** à 2400, **y = 150** à 1920 | `g1_famille` : écart-type **0,00** aux **deux** résolutions (fond UI) | bande **présente / absente** selon la résolution | `13`, `25` H | **La bande n'appartient pas au retour** : dans `g4` elle est **voilée** (luma 18,1 contre 37,9 dans `g0`) tandis que l'anneau ne l'est **pas** (ses pixels sont **identiques** dans `g3` et `g4`) — deux couches différentes. N'altère pas la lisibilité : le disque reste opaque. Couche du décor ⇒ hors périmètre ⇒ consigné, sans suite. §6.2. |
| **C3** | `retour.cible` — taille de la cible **visible** | **MINEUR (C)** | anneau **82 × 82 px** = **7,6 %** de la largeur d'écran | plus petite cible mesurée de la pile : « Cuire » 288 × 104, cases de la grille 171 × 78, CTA 936 × 111, bouton du quartier 496 × 103 | — | `03b`, `07`, `10b`, `21` B' | La **zone tactile réelle** n'est pas mesurable depuis une image. Aucune conversion en dp n'est écrite ici : elle supposerait une densité. §6.1. |
| **AS1** | `dock` — 4 ronds sans pictogramme | **ASSUMÉ** | les 4 disques (x ≈ 258, 446, 634, 822) sont des dégradés sombres **uniformes** : luma **20,4–35,1** sur une corde, **les quatre identiques** | — | — | `22` G5 | `dossier.md` : « Les quatre ronds sans pictogramme du dock sont voulus ». **Rendu proprement** : aucun carré de glyphe manquant, aucun libellé de repli, aucune croix — l'absence est franche, pas un trou. |
| **A1** | `g3.cases` — « Cuire » en casse mixte à côté de « BLANCHIR » en capitales | **ARBITRAGE** | encre « Cuire » **23 px**, « BLANCHIR » **24 px** ; capitales **« C » 23 px / « B » 23 px** ⇒ **même corps**, seule la casse diffère | les deux cases de la même rangée | casse mixte contre capitales | `14`, crop `c_g3_2400_cases` | `dossier.md` écrit lui-même « Cuire ». L'app mélange déjà les deux conventions ailleurs (« Recruter un nouveau lieutenant » et le CTA « Acheter un local » en casse mixte ; « ACHETER UN LOCAL » et « BLANCHIR » en capitales) ⇒ **choix DA, pas un défaut client**. |

**Causes communes, à ne pas compter deux fois** : B1 + B2 = le pupitre superposé à la fiche sans
en reprendre la boîte, les coins ni l'échelle · B4 + C1 = le bord du panneau d'achat, posé sans
voile et trop haut à 1920.

---

## 5. Autres résolutions

| résolution | tient / écarts propres |
|---|---|
| **1080 × 2400** | Tout tient. Panneau `g2` : y **306–2118**, 1813 px = **75,5 %** de l'écran, 93,9 % de large ; 7 rangées de types + **35 cases** + légende + CTA d'un seul tenant, **aucun ascenseur** (plus long run doré à droite = 111 px, c'est le CTA lui-même). Fiche `g3` (467 px) et pupitre `g4` (423 px) entiers. Dock **100,0 %** intact. « La Lisière » **intacte** (702 px d'encre, comme sans panneau). |
| **1080 × 1920** | Tout tient aussi. Panneau `g2` : y **265–1638**, 1374 px = **71,6 %**. **Ascenseur** à x = 999 : pouce **674 px**, glissière y 378–1351 = **974 px**, course **+300 px** entre l'état haut et l'état bas. L'état bas montre les **7** rangées (y 719–1358) : **rien d'inatteignable**. Même écart de 26 px vers la légende, même CTA 111 × 936, dock intact. |
| **écarts propres à 1920** | **C1** (bas de « La Lisière » rogné de 3 px) et **C2** (pas de bande sous le bandeau sur le quartier). |
| **écarts propres à 2400** | **B4** y est bien plus visible : **28,6 %** du bouton du quartier découvert, contre 3,2 % à 1920. |
| **invariance** | **B1, B2, B3 et B5** sont présents **aux deux** résolutions, aux **mêmes valeurs en px** — ce qui écarte l'hypothèse d'un artefact de cadrage. |
| **note d'instrument** | `g2_acheter_1080x2400.png` et `g2_acheter_bas_1080x2400.png` sont **octet pour octet identiques** (md5 `52ab9024dd56…`, `00`). **C'est légitime** : à 2400 le contenu tient en entier et il n'y a pas d'ascenseur, donc « défiler jusqu'en bas » ne déplace rien. Conséquence à retenir : **le défilement n'est pas exercé à 2400** ; il ne l'est qu'à 1920, où il est prouvé. |

---

## 6. Ce que je n'ai pas pu vérifier

1. **La zone tactile du retour** (et des autres cibles). L'image donne l'**encre** (anneau
   82 × 82 px, 7,6 % de la largeur), jamais le rectangle qui reçoit le doigt — un
   `RectTransform` plus grand que son dessin ne laisse aucune trace. ⇒ *Mesure qui trancherait* :
   la taille du `RectTransform` du bouton de retour, ou un raycast aux quatre coins d'un carré
   de 48 dp centré sur (84,5 ; 184,5). Toute conversion px → dp serait une **hypothèse de
   densité**, pas une mesure : je n'en écris aucune.
2. **La nature de la bande de C2.** Je mesure *qu'elle est là à 2400 et pas à 1920*, et j'ai un
   discriminant (elle est voilée dans `g4`, l'anneau ne l'est pas ⇒ couches différentes) ; je ne
   peux pas pour autant nommer l'objet depuis l'image. ⇒ *Mesure qui trancherait* : la `Rect` de
   la caméra du district aux deux résolutions, ou une capture du quartier rendu 3D désactivé.
3. **À qui appartiennent les empilements — de `g2` COMME de `g4`.** `dossier.md` dit que le test
   « rouvre le panneau / remet le pupitre au premier plan avant le rendu », et le `journal.tsv`
   le confirme sur les deux (`g2_acheter … locataire DistrictInteriorScreenController` ;
   `g4_apres_cuire … au-dessus du district : Tenant_BuildingCardController,
   BuildingCardBackdrop, BuildingCardSheet`). Je classe **B1, B2 et B4 sur l'image**, parce que
   c'est l'image qui est livrée ; je ne peux pas exclure que le *geste du harnais* ait produit
   l'ordre des couches plutôt que le geste du joueur. ⇒ *Captures qui trancheraient* : les mêmes
   planches **sans** la réouverture ni la remise au premier plan, c'est-à-dire l'état
   immédiatement après un appui réel sur « ACHETER UN LOCAL » puis sur « Cuire ».
   **Le verdict ne tient pas à ce point** : B3 et B5 en sont indépendants (cf. ligne de verdict).
4. **Le défilement à 2400** n'est pas exercé (§5) : l'atteignabilité y est établie par le fait
   que **tout est déjà visible**, pas par un défilement réussi.
5. **`journal.tsv` : « liste défilante : contenu 1691 u, fenêtre 0 u ».** Une fenêtre de
   **0 unité** est impossible pour une liste qui défile ; cette ligne ne peut donc **rien**
   attester sur l'atteignabilité, et je ne m'en sers pas — ce sont mes pixels qui l'attestent
   (§5). ⇒ *Mesure qui trancherait* : relever `viewport.rect.height` **après** la mise en page
   (un `Canvas.ForceUpdateCanvases()` avant le relevé), et non avant.
6. **Le rayon d'arrondi** des plaques (fiche, panneau, cases) n'est **pas** mesuré : ma méthode
   par gouttières rendait « ~1 px », un artefact. B2 ne s'appuie donc que sur le **contraste
   arrondi / carré**, qui, lui, est établi (largeur du pupitre constante dès +1 px).
7. **Le facteur de voile à l'intérieur de la fiche** n'est pas interprétable : les valeurs source
   y valent 13 à 33, et la quantification domine le rapport (0,87/0,67/0,52). Le **0,42** cité
   ne vaut que sur les valeurs franches (décor des deux côtés, liseré doré).
8. **La hauteur de l'anneau doré lui-même** (son trait) n'a jamais été échantillonnée : le
   contrôle correspondant a échoué (`14`, cf. audit). Seules les valeurs du **disque** sont
   avancées, et elles suffisent au point 1.
9. **Les états non capturés** : aucune capture d'une case de la grille **touchée**, du panneau
   **vide** (quartier sans terrain libre), du pupitre **après** « Allumer le feu », ni d'un
   libellé **long** dans une case de 171 px. Un texte qui déborde ne se verrait sur aucune de
   ces 12 images.
10. **Les polices** ne se départagent pas depuis une image. Les **hauteurs de capitale** sont
    mesurées (23 px pour « Cuire » comme pour « BLANCHIR », 31 px pour le titre de la fiche,
    14 px pour celui du pupitre) ; la **famille** ne l'est pas. ⇒ *Mesure qui trancherait* :
    `fc-match` sur la police déclarée.
11. **L'animation** n'est pas jugeable ici : toutes les captures sont fixes et le dossier ne
    déclare pas d'instant de prise. Conformément au mandat, **aucun pixel qui bouge n'est classé
    en écart** ; faute d'une source déclarant des `@keyframes`, je n'ai pas non plus pu dire où
    tombe une image figée.
12. **Aucun geste n'est attesté comme fonctionnel.** Je lis des images : j'atteste que le retour
    est **dessiné** (une fois, lisible), que le panneau est **atteignable au défilement**, que
    la 1ʳᵉ case **dit** « Cuire » et qu'un pupitre **apparaît** sur la planche suivante. Qu'un
    appui sur « ‹ » ramène bien à l'écran précédent, qu'un appui sur « Cuire » soit la cause de
    `g4` : rien dans ces 12 PNG ne le dit. ⇒ *Ce qui trancherait* : le journal du test, qui ici
    nomme les écrans mais pas les transitions.
13. **Les bornes du dossier** : le décor 3D et ses étiquettes sont hors périmètre, donc je n'ai
    pas jugé le rendu de la ville, ses libellés de bâtiments, ni leur contraste. **C1** est à la
    frontière : je le consigne parce que **la cause** est le bord du panneau d'achat.
14. **La porte Unity n'a pas été prise et l'éditeur n'a pas été ouvert** (consigne du lot).
    Aucun code, aucune note d'implémentation, aucun rapport de juge antérieur n'a été lu.

---

## Annexes

### 1. Inventaire de la référence
**Sans objet** : `dossier.md` ne fournit aucune maquette (« Aucune maquette de référence pour
ces trois points : jugement de perception »). Son rôle est tenu par le §0, lu sur les captures,
et par les **témoins internes** nommés dans chaque ligne du §3.

### 2. Inventaire de la capture

**Rangée du retour** (commune à `g0`, `g1`, `g2`, `g3`, `g4`)

| champ | valeur |
|---|---|
| id / catégorie / parent | `retour.anneau` / bouton / rangée sous le bandeau |
| bbox | (44, 144, 125, 225) — **82 × 82 px** = 7,6 % de la largeur d'écran |
| forme | cercle ; anneau doré fin (trait non échantillonné, §6.8), disque intérieur **opaque** |
| remplissage | disque (11, 17, 27) — identique aux 2 résolutions et aux 5 planches, **non voilé** dans `g4` |
| texte | chevron « ‹ », bbox (79, 176, 90, 198) = **12 × 23 px**, 99 px d'encre crème |
| relations | 2 px sous le filet doré du bandeau (y 141–142) ; marge gauche 44 px = 4,07 % |
| occurrences | **exactement 1** par capture — gabarit exact (7 captures) **et** détection lâche par forme (2 captures) |

**Panneau « Acheter un local »** (`g2`)

| champ | 1080 × 2400 | 1080 × 1920 |
|---|---|---|
| bbox | x 33–1046 (**93,9 %**), y **306–2118** (1813 px, **75,5 %**) | x 33–1046, y **265–1638** (1374 px, **71,6 %**) |
| fond | aplat (13, 13, 22) | id. |
| voile derrière | **aucun** (décor identique à `g0`) | **aucun** |
| rangées de types | **7** (y 412–1122), nommées en clair | 7, réparties sur les 2 états |
| grille « Terrain vague » | **7 rangées × 5 = 35 cases**, 171 × 78 px, gouttières 16/17/17/16, pas vertical 94 px ; **640 px = 35,3 %** de la hauteur du panneau | idem, réparties sur les 2 états |
| case choisie | « 5,0 », liseré (138, 106, 34), fond (46, 34, 22) | idem |
| ascenseur | **absent** | x = 999 ; pouce **674 px**, glissière **974 px**, course **+300 px** |
| légende | 2 lignes (29 et 28 px), à **26 px** sous la dernière rangée | idem (26 px) |
| CTA | **111 × 936 px**, x 72–1007, **hors** zone défilante | idem |
| dock | **100,0 %** intact | **100,0 %** intact |
| « La Lisière » (y 245–267) | **intacte** (702 px d'encre) | **3 lignes sur 23 recouvertes** (555 px, −21 %) |

**Fiche du labo** (`g3`) et **pupitre** (`g4`)

| champ | fiche `g3` | pupitre `g4` |
|---|---|---|
| bbox | liseré doré y **1652 / 1172**, bas net y **2118 / 1638** ⇒ **467 px** (19,5 % à 2400 ; 24,3 % à 1920) | x **35–1044** (1010 px, 93,5 %), y **1708–2130 / 1228–1650** ⇒ **423 px** (17,6 % ; 22,0 %) |
| coins | arrondis (rayon non mesuré, §6.6) | **carrés** (largeur constante à +1, +2, +4, +8, +30 px) |
| bord | liseré doré (176, 141, 61) sur 3 px au sommet | **aucun** |
| fond | dégradé bleu nuit (19, 25, 37) → (9, 15, 25) | aplat **(22, 22, 28)** |
| titre | « SOUDURE VARNE », doré, lettres **31 px** + souligné 2 px | « Soudure Varne — La Lisière, îlot 1501 », blanc, capitale **14 px** |
| action | « Cuire » **288 × 104** (aplat doré, encre 23 px) + « BLANCHIR » (ajourée) | « Allumer le feu » **980 × 28**, encre **11 px** |
| voile sur le dessous | — | **0,42** sur le décor et sur le liseré doré |
| reste visible de la fiche | — | bande de **56 px** + **2 px** de sommets de lettres |

**Couche globale** — palette : bleu nuit quasi noir dominant ((13, 13, 22) panneau, (22, 22, 28)
pupitre, (11, 11, 11) fond Famille), or d'accent ((176, 141, 61) liserés et titres, (138, 106, 34)
case choisie), crème pour le texte ((234, 224, 200)), décor 3D en gris-bleu clair (luma 70–180).
Densité à 2400 : panneau `g2` 75,5 % de la hauteur, fiche 19,5 %, pupitre 17,6 %. Rythme
vertical : 94 px (pas des cases), 78 px (case), 26 px (respiration avant la légende), 16 px
(gouttière) — le pupitre l'ignore avec ses 28 px.

### 3. Correspondance des repères (échelle, offset)
Pas de maquette ⇒ **aucun changement d'échelle à poser**. Les 12 captures font **1080 px de
large** (`00`), donc toute grandeur horizontale se compare **en px bruts** d'une capture à
l'autre ; c'est ce qui autorise les comparaisons 1920 ↔ 2400 du §Contrôle positif. Les hauteurs
sont **toujours** données aussi en % de la hauteur d'écran (1920 ou 2400). Repère vertical
commun : le filet doré du bandeau, **y 141–142**, sur les 12 captures.

### 4. Scripts et sorties — `mesures/*.py` → `mesures/sorties/*.txt`

| script | sortie | ce qu'il mesure |
|---|---|---|
| `00-inventaire-fichiers.py` | `sorties/00-…txt` | tailles, md5, doublons d'octets |
| `01-vues.py`, `02-crops.py`, `04-crops2.py` | `mesures/vues/`, `mesures/crops/` | vues réduites et découpes de travail |
| `03b-retour-anneau.py` | `sorties/03b-…txt` | anneau du retour par composantes connexes |
| `05b-g4-fantome.py` | `sorties/05b-…txt` | 1ʳᵉ détection du titre résiduel (contrôle nul, cf. audit) |
| `06b-g4-geometrie.py` | `sorties/06b-…txt` | liseré doré de la fiche, même ligne dans `g3` et `g4` |
| `06c-g4-pupitre.py` | `sorties/06c-…txt` | bbox du pupitre par lignes pleines ; coins |
| `07-g3-g4-gestes.py` | `sorties/07-…txt` | cibles de doigt et hauteurs d'encre |
| `08-g2-panneau.py` | `sorties/08-…txt` | voile nul derrière le panneau d'achat |
| `09-g2-recouvrement.py` | `sorties/09-…txt` | 1ʳᵉ mesure du recouvrement (bbox gonflée, cf. audit) |
| `10b-g2-grille.py` | `sorties/10b-…txt` | rangées, cases et gouttières, par les gouttières |
| `10c-g2-defilement.py` | `sorties/10c-…txt` | rangées par état ; ascenseur |
| `11-g2-bas-de-panneau.py` | `sorties/11-…txt` | légende, CTA, bas du panneau |
| `12-chevron.py` | `sorties/12-…txt` | unicité du chevron par gabarit **exact** |
| `13-bande-retour.py` | `sorties/13-…txt` | bande opaque ou décor sous le retour |
| `14-contraste-et-casse.py` | `sorties/14-…txt` | disque de l'anneau ; casse des deux cases |
| `16c-dock.py` | `sorties/16c-…txt` | intégrité du dock par test d'identité |
| **`20-rectifs.py`** | `sorties/20-…txt` | haut réel du panneau (A), titres sans le souligné (E) |
| **`21-rectifs-bis.py`** | `sorties/21-…txt` | bbox du bouton du quartier posée sur 1920 (B') |
| **`22-rectifs-ter.py`** | `sorties/22-…txt` | part de la grille, 7 rangées de types, glissière, ronds du dock |
| **`23-fiche-bas.py`** | `sorties/23-…txt` | 1ʳᵉ tentative sur le bas de la fiche (corde de coin, cf. audit) |
| **`24-b1-preuve.py`** | `sorties/24-…txt` | pièce maîtresse de B1 : 58 lignes plates puis 2 lignes d'encre, et le titre rendu en caractères |
| **`25-rectifs-quater.py`** | `sorties/25-…txt` | voile de `g4` avec l'anneau pour témoin (H) · « La Lisière » sans le chevron (I) · bas de la fiche à x=540 (J) · second chevron par détection **lâche** (K) |
| **`26-crops-cites.py`** | `sorties/26-…txt` | régénère les découpes citées ; celles en `_lalisiere` sont agrandies **×2 au plus proche voisin** (aucun lissage) |

`03-retour.py`, `05-g4-arrivee.py`, `06-g4-geometrie.py`, `10-g2-grille.py`,
`15-invariants.py`, `16-dock.py` et `16b-dock.py` sont **conservés mais périmés** : leurs
contrôles ont échoué (table de l'audit) et **aucun de leurs chiffres n'apparaît dans ce
rapport**. Leur sortie n'est volontairement **pas** régénérée dans `sorties/`, pour qu'on ne
puisse pas les citer par mégarde. Ils sont gardés parce qu'un instrument écarté se montre, il
ne se supprime pas.

Découpes citées : `crops/c_g4_2400_bandeorph.png` (B1) · `crops/c_g2_2400_hautgauche.png` (B4) ·
`crops/c_g2_2400_r1.png` et `crops/c_g2bas_1920_findeliste.png` (B5) ·
`crops/c_g0_1920_lalisiere.png` et `crops/c_g2_1920_lalisiere.png` (C1, ×2 au plus proche
voisin) · `crops/c_g3_2400_cases.png` (A1).

---

*Rapport rédigé sans ouvrir l'éditeur Unity, sans lire `Assets/Scripts`, sans notes
d'implémentation et sans aucun rapport de juge antérieur.*
