# Juge visuel ⊥ — ㊳ Le journal & la rue (`screen_c1`) — r5 — 2026-12-23

Juge à contexte vierge. Lus : `screen_c1/dossier.md`, `screen_c1/mandat.md`, les lignes ㊳ et 22/12 de
`Tools/juge-visuel/INDEX.md`, `recapture-2026-12-23/INDEX.md`, les quatre `reference*.png`, les quatre
`E01_Journal*.png`. **Non lus** : les dossiers `r*` de cet écran, `Assets/Scripts`, l'historique git,
`screen_c1/corps-reels/`, la source HTML de l'atelier. Aucun Unity lancé.

**Divulgation de méthode** : le §0 est écrit sur la référence seule, mais rédigé APRÈS que les captures
ont été ouvertes au temps d'orientation. Ce n'est donc pas un §0 aveugle au sens strict ; je le signale
plutôt que de le taire.

---

## Verdict : NON APPROUVÉ

**Un seul écart A/B** — `F1`, le voile qui éteint le bas de la fenêtre de liste. Tout le reste de
l'écran est d'une fidélité inhabituelle : l'en-tête est un report **rigide au pixel** aux deux
résolutions (+29 / +188 / +227 / +340 px depuis le haut du cerne), les sept encres du vocabulaire
sortent à **Δ ≤ 1/255**, et les dix bandes de fond du panneau à **Δ ≤ 3/255**. Les sept autres écarts
sont des C de 3 à 6 px, ou des effets dont la mesure reste sous le seuil du premier regard.

---

## Classement employé, et comment je tranche A/B contre C

Ruling user du 07/10, relayé par le lanceur : **A/B** = ce qu'un joueur perçoit (fond, matière,
élément absent, texte, geste, lisibilité) ⇒ corrigé fidèlement ; **C** = pixel ou nuance ⇒ consigné,
ni correctif ni tour de juge. `ASSUMÉ` et `hors périmètre` sont des étiquettes, pas des classes
comptées. Un juge APPROUVE un écran sans A/B.

Règle que j'applique à une partie **EN TROP** : « corrigé *fidèlement* » suppose un modèle auquel être
fidèle. Je cherche donc d'abord le témoin dans la maquette, et je ne classe A/B que si je l'ai trouvé.
Pour `F1` et `F2`, ce témoin existe — c'est le cadre 145, seul à dessiner une liste **coupée** — et il
a fallu une contre-expertise pour l'établir (`13`) : mon premier relevé (`11`) avait pris le haut du
bloc suivant pour le bas du conteneur et m'avait fait écrire qu'aucune référence ne débordait. C'était
faux, et c'est ce qui fait basculer le verdict. Le détail est au §6-1.

La colonne `critère` imposée par `dossier.md` (`DÉJÀ APPLIQUÉ` / `NOUVEAU`) **reste vide** : elle ne
peut se remplir qu'en lisant les rapports précédents, que le mandat m'interdit d'ouvrir. Vide plutôt
que devinée.

---

## Contrôle positif — ce que l'instrument trouve ÉGAL

| # | grandeur | référence | jeu | script |
|---|---|---|---|---|
| 1 | Bloc d'en-tête, px depuis le haut du cerne : plaque / filet / tuile haut / tuile bas | +29 / +188 / +227 / +340 | **2400** : +29 / +188 / +228 / +341 · **1920** : +29 / +187 / +227 / +340 | `07` §4 |
| 2 | Pied du panneau, px depuis le bas du cerne (2400 et 1920 **identiques**) | −210 / −175 / −82 / −59 | −204 / −169 / −77 / −55 | `07` §5 |
| 3 | Filet d'or sous la plaque : épaisseur, couleur | 7 px, (176,141,62) | 7 px (2400) / 8 px (1920), (176,141,61) | `01`, `04` |
| 4 | Cerne doré, couleur au centre du trait (haut et côté) | (176,141,62) | (176,141,62) | `05` §4 |
| 5 | Tuiles de compteurs : hauteur, écart entre tuiles | 114 px, 23 px | 114 px, 23 px | `01`, `05` §2 |
| 6 | Largeur d'encre, **au pixel** : titre / sous-titre / note de bas | 456 / 473 / 872 | **456 / 473 / 872** | `06` §4 |
| 7 | Centre d'encre de la note de bas (seul texte non interlettré) | 539,5 = centre du panneau | 539,5 | `06` §4 |
| 8 | Hauteurs de capitale : libellé de compteur · « CE MATIN » · 'U' de brève · 'L' de quartier · nom de journal · 'L' de « Le journal » | 14 · 15/14/14 · 21 · 15 · 20 · 45 | 14 · 15/14/14 · 21 · 15 · 20 · 45 | `04` |
| 9 | Encres, Δ ≤ 1/255 : or (242,201,107) · sous-titre (185,173,146) · cyan (127,212,217) · libellé (138,151,156) · titre de carte (234,224,200) · quartier (122,131,141) · cran `fading` (185,173,146) | — | identiques | `04`, `05` §5 |
| 10 | **Dix bandes de fond du panneau**, homologues, offsets depuis le cerne : cerne→plaque, plaque, filet→tuiles, entre tuiles, tuiles→liste, gouttière de liste, liste→CTA, intérieur du CTA, CTA→note, note→cerne | — | **Δ ≤ 3/255 sur les dix** (le plus grand : gouttière de liste, (3,2,1)) | `14` (A) |
| 11 | Puce ronde de la brève : diamètre, centre depuis le haut de la rangée | 18×18 px, +40,5 | 18×18 px, +39,5 | `02` |
| 12 | Rembourrages internes de la brève (même texte « La Lisière ») : haut, bas | 23 px, 24 px | 23 px, 23 px | `02`, `04` |
| 13 | Boîte du CTA : hauteur, épaisseur du filet, largeur du texte | 94 px, 3 px, 424 px | 93 px, 3-4 px, 427 px | `02`, `06` §4 |
| 14 | Note de bas : hauteur d'encre, écart depuis le bas du CTA | 24 px, 23 px | 24 px, 22 px | `03`, `07` §5 |
| 15 | Rythme de la liste : conteneur→1re carte, carte→carte | 27 px, 16 px | 26 px, 16 px | `02`, `05` §8 |
| 16 | « CE MATIN » d'en-tête de carte (homologue strict : même conteneur, même cran `fresh`) : largeur, hauteur, rembourrage droit | 119 px, 15 px, 36 px | 120 px, 15 px, 35 px | `06` §1 |
| 17 | Rembourrage BAS de la carte de presse (dernier élément d'encre → bord), sur un quartier à jambage dans les deux | 32 px | 33 px | `07` §1 |
| 18 | Contrastes WCAG de 12 textes | — | \|Δ\| ≤ 0,28 ; le plus bas (quartier gris) **4,63 → 4,73**, au-dessus du plancher 4,5:1 | `06` §5 |
| 19 | Masque de la liste : encre au-delà du bord bas du conteneur | 0 px (témoin) | **0 px** aux 4 captures ; aucun glyphe à moitié dessiné | `06` §3, `09` |
| 20 | Centre du panneau (cerne) | 539,5 | 539,5 aux deux résolutions | `07` |
| 21 | Profil **vertical** de la tuile de compteur (modulation de bord, forme) | +4 / +28 / +64 / +100 : 17,27,34 → 12,18,26 → 11,17,25 → 14,23,30 | même forme, décalée de ~+5/+3/+3 | `14` (B) |
| 22 | **Le voile est éteint en fin de course** : cerne doré de la dernière brève, à 36 px du bord interne | (176,141,62) | **(176,141,61)** — pleine valeur | `14` (C) |

---

## 0. L'écran, tel que la maquette le dit

*(écrit sur `reference-1080x2102.png`, cadre 125, seule ; voir la divulgation en tête)*

**But.** Prendre la température de la ville au matin et décider d'y prêter attention. L'écran ne
demande rien : il expose. Le seul geste possible est en bas, et la note sous le bouton le dit —
« on peut **assister** à ce qui se passe — c'est le seul geste que la rue accepte ».

**Ordre de lecture.** (1) **« Le journal »**, sérif or, hauteur de capitale 45 px, interlettré large,
sur une plaque isolée et soulignée d'un filet d'or pleine largeur : c'est l'enseigne, elle ne partage
sa ligne avec rien. (2) **les trois chiffres cyan** (01 / 03 / 00), seule couleur froide de l'écran,
hauteur 39 px — ils disent d'un coup combien il y a à lire. (3) **la une** : une carte de presse haute,
titre sérif crème sur deux lignes, surmontée du nom du journal en or et de sa fraîcheur. (4) les
**brèves**, rangées basses et serrées, dont la première porte un cerne or et une barre d'accent à
gauche : l'élément visé. (5) le **CTA** et sa note.

**Zones.** Cerne doré du panneau · plaque de titre + filet · bandeau de trois tuiles de compteurs ·
conteneur de liste · bouton « Y PRÊTER ATTENTION » + note. Le conteneur de liste est **la seule zone
élastique** : dans le cadre 125 il est bien plus haut que son contenu, et le vide sous la dernière
brève fait partie du dessin.

**Traits d'identité.** (a) l'**or à deux valeurs** — l'or vif de l'encre (242,201,107) et l'or sourd du
trait (176,141,62) ; (b) le **cyan des compteurs**, unique ; (c) le **couple sérif crème / sans gris**
dans la carte (titre / quartier) ; (d) la **fraîcheur à droite** de chaque ligne, dont le cadre 170
montre les trois crans — `fresh` en or vif, `fading` en gris chaud (185,173,146) ; (e) le **cerne
doré** qui ferme le panneau de haut en bas.

**Grille de gravité qui en découle.** Casse l'écran : un chiffre qui n'est plus cyan, un titre qui
n'est plus l'enseigne, une fraîcheur qui ne se distingue plus, la une qui ne se distingue plus des
brèves. Ne le casse pas : quelques px de gouttière.

---

## 4. Lecture globale — l'écran en jeu se lit-il comme la maquette ?

Presque entièrement, oui. Devant `E01_Journal_1080x2400.png` l'œil fait le même parcours : l'enseigne
or, les trois chiffres cyan, la première carte de presse, le bouton. Les cinq traits d'identité sont
tous là et tous **justes à la mesure** : les deux ors (242,201,107 et 176,141,62), le cyan
(127,212,217), le couple crème/gris (234,224,200 / 122,131,141), et le gris chaud du cran `fading`
(185,173,146) que la capture `_bas` rend exactement comme le cadre 170 le définit. Le cerne ferme le
panneau aux deux résolutions, et les dix bandes de fond du panneau concordent à 3/255 près : la
matière est la bonne.

Ce qu'un joueur voit en premier et qui n'est pas dans la maquette : **le bas de la liste se dissout**.
Sur 62 px le fond, les bords et l'encre s'éteignent, et sur les 25 derniers tout est effacé. La
maquette, elle, coupe net : le cadre 145 — le seul des quatre à dessiner une liste plus haute que sa
fenêtre — porte sa dernière carte à **pleine valeur (17,24,35) jusqu'à 1 px** du filet de coupe, et son
texte n'y est pas éteint. Le prix se mesure : au 2400, le filet d'or sous « LA FEUILLE LIBRE » de la
4ᵉ carte tombe à (38,31,17) contre (176,141,62), **−78 %**, alors que son nom et sa date restent
lisibles à 93 % et 90 % — un joueur voit un en-tête de carte sans son filet, le seul de l'écran. Au
1920, c'est le bord bas d'une carte qui tient **entièrement** dans la fenêtre qui est effacé. C'est
`F1`, et c'est le seul A/B.

Deux choses plaident en sa faveur et sont dans le rapport : le voile **s'éteint en fin de course**
(le cerne doré de la dernière brève sort à (176,141,61), pleine valeur, à 36 px du bord) — c'est donc
un signal de défilement, et son information est vraie ; et le témoin, le cadre 145, est un cadre de
**vocabulaire**, pas un état de ㊳. Mais le haut de la fenêtre, lui, coupe net sans la moindre rampe :
l'effet est **à un seul bord**, ce qu'aucune lecture de la maquette ne demande.

Les couches globales concordent par ailleurs : même palette, mêmes contrastes (12 textes, |Δ| ≤ 0,28 ;
le plus faible, le quartier gris, passe de 4,63 à 4,73 — le jeu est au-dessus du plancher, et un peu
mieux que la maquette), même rythme vertical, identique **au pixel** dans l'en-tête et dans le pied
aux deux résolutions ; c'est la liste, zone élastique, qui absorbe seule la différence de hauteur —
exactement le comportement que la maquette décrit.

Les trois écarts de tête : **(1)** `F1`, le voile ; **(2)** `F2`, le pouce d'ascenseur, que la liste
coupée du cadre 145 ne porte pas ; **(3)** `F3`, le +5 px de rembourrage d'en-tête de carte. Seul le
premier change ce qu'un joueur lit. Le but, l'ordre de lecture et les cinq traits d'identité sont
intacts.

---

## 3. Écarts

Format imposé par `dossier.md`, colonne `gravité` portée au classement A/B/C du lanceur.
**Comptes : 1 A/B · 7 C · 2 ASSUMÉ · 1 hors périmètre.**

| id | gravité | critère | écart | mesure | ce que je n'ai pas pu vérifier |
|---|---|---|---|---|---|
| `F1` | **A/B** | — | **Voile de bas de fenêtre de liste.** Le fond, les bords et l'encre s'éteignent de façon monotone sur les 62 derniers px de la fenêtre, et sont **entièrement effacés** sur les ~25 derniers. **La maquette coupe net** : le cadre 145, seul à dessiner une liste plus haute que sa fenêtre, porte sa dernière carte à pleine valeur jusqu'au filet de coupe. Le bord HAUT de la fenêtre coupe net lui aussi : l'effet est **à un seul bord**. | **Jeu** (x=90, 2400, bord interne bas 1928) : −62 → (13,21,32) *pleine valeur* ; −47 → (13,19,27) ; −35 → (13,16,21) ; −26 → (13,13,14) ; −23 et au-delà → (13,13,13). **Identique au 1920** (bord 1448). **Maquette** (cadre 145, bord interne 1733, filet de coupe 1734..1736) : −1 → **(17,24,35) pleine valeur** ; texte « ça ne partira pas » (encre 1689..1714) à **19 px du bord interne**, rendu (255,158,61) sans atténuation — là où, en jeu, 19 px du bord est au cœur de la zone pleinement opaque. **Coût mesuré** : filet d'or de la carte 4 **(38,31,17)** contre (176,141,61) = **−78 %** ; son nom (226,188,99) = −7 % ; son « CE MATIN » (218,181,95) = −10 %. Au 1920 la carte 2 va de 1107 à **1422**, soit 26 px **au-dessus** du bord interne (1448) — elle ne déborde pas — et son bord bas sort **(14,16,18)** au lieu de (42,53,73) ; son bord droit à y=1418 sort (20,24,32). Haut de fenêtre : (13,13,13) jusqu'à +36 puis (42,53,73) à +37, **aucune rampe**. | `08`, `09`, `10`, `12`, `13`, `14`(C). **Deux réserves, mesurées, qui plaident pour le jeu** : (i) le voile est **éteint en fin de course** — cerne doré de la dernière brève à (176,141,61), pleine valeur, à 36 px du bord (`14` C) : c'est un signal de défilement, pas une décoration, et son information est vraie ; (ii) le témoin, le cadre 145, est un cadre de **vocabulaire** (les 11 crans), pas un état de ㊳, et un rendu HTML statique ne peut pas exprimer un effet qui dépend du défilement. Je classe néanmoins A/B : l'effet est vu au premier regard, il efface un élément (le filet d'or d'un en-tête de carte), et il est à **un seul bord**. La correction la plus petite qui serait fidèle n'est pas de retirer l'effet mais de **réduire la zone pleinement opaque (25 px)**, celle qui efface le filet d'une carte par ailleurs lisible. |
| `F2` | **C** | — | **Pouce d'ascenseur** à droite de la liste. La liste coupée du cadre 145 n'en porte pas. Rendu proprement : il reste dans la gouttière droite, n'empiète sur aucune carte, course encastrée symétriquement. | Pouce x **1021..1024** (4 px), (130,121,101) sur fond (13,13,13). 2400 : y 931..1135 (204 px) liste en haut, 1692..1896 liste en bas ; **encastrement 32 px en haut comme en bas** (bords internes 899 / 1928). 1920 : 829..905 et 1341..1416, encastrement 31 / 32 px. Cartes à x≈1001, bord du conteneur 1030..1033 ⇒ **aucun recouvrement**. Témoins : aucune des quatre références ne porte de pouce ; au cadre 145 le seul signal en x=1022 est le filet de coupe (1734..1736), large de 50..1029 donc **plein panneau**, pas un pouce (`13`). | `05` §6, `11`, `13`. Classé C et non A/B : 4 px de large, et surtout **un PNG d'une page HTML ne distingue pas « pas d'ascenseur par choix » de « ascenseur masqué par le moteur de rendu »**. La preuve d'intention manque ; voir §6-2. |
| `F3` | **C** | — | **Rembourrage HAUT de l'en-tête de carte de presse : +5 px.** Systématique. Le rembourrage BAS, lui, est égal ⇒ **écart sélectif** : il ne désigne pas le rembourrage de la carte mais la **rangée d'en-tête** (nom du journal + fraîcheur). | Bord haut de carte → encre du nom : **réf 29 px** ; jeu **34 px** sur les trois cartes mesurées (926→961 ; 1210→1245 ; 1543→1578) = **+17 %**, au-dessus du seuil d'espacement de 10 %. Contre-épreuve bas, sur un quartier à jambage dans les deux : réf 1152→1185 = **32 px** ; jeu « Place des Comptes » 1489→1523 = **33 px**. Autres écarts internes, tous ≤ 1 px : nom→filet 20/19, filet→titre 29/28, dernière ligne→quartier 17/16. | `05` §7, `06` §2, `07` §1 |
| `F4` | **C** | — | **Panneau 6 px plus large, bloc de contenu 8 px plus large.** Symétrique : le centre ne bouge pas. Sous le seuil de 1,5 % du parent, au-dessus du seuil de 2 px. | Cerne : réf x **21..1058** (l=1038, ép. 3 px) ; jeu **18..1061** (l=1044, ép. 4 px) aux deux résolutions. Centre **539,5 / 539,5**. Bloc de contenu (plaque, tuiles, CTA) : réf **50..1029** (l=980) ; jeu **46..1033** (l=988). Rangée de brève : réf 82..997 ; jeu 78..1001. Écart relatif **+0,58 %** (panneau), **+0,82 %** (contenu). | `01`, `07`. Le x=46 du jeu est la gouttière canonique de `dossier.md` (13 CSS × 3,6 = 46,8) ; c'est la référence qui est à 50. Lequel fait foi : non tranché ici, l'image fait autorité et elle dit 50. |
| `F5` | **C** | — | **Encre des textes interlettrés décalée de 4 à 6 px vers la droite.** Les **largeurs d'encre sont identiques au pixel** : ni chasse ni police différente — c'est le point de centrage. Cause nommable : l'interlettrage CSS laisse une chasse après le **dernier** glyphe, que le navigateur compte dans la boîte centrée et que le jeu ne compte pas. Sous 1,5 % du parent. | Titre : réf 307..762 (**l=456**), centre **534,5** ; jeu 313..768 (**l=456**), centre **540,5** ⇒ Δ **+6**. Sous-titre : réf 299..771 (**l=473**), centre 535,0 ; jeu 303..775 (**l=473**), centre 539,0 ⇒ Δ **+4**. CTA : l 424→427, centre 536,5→538,0 ⇒ Δ +1,5. **Témoin sans interlettrage** — note de bas : l **872/872**, centre **539,5/539,5** = centre du panneau, Δ **0**. | `06` §4 |
| `F6` | **C** | — | **Rangée de brève 3 px plus basse ; barre d'accent gauche 2 px plus fine.** Rembourrages internes égaux. Témoin exact : même texte, même état sélectionné. | « Un tramway en panne / La Lisière / CE MATIN », cernée d'or dans les deux : réf 1203..1310 = **108 px** ; jeu (`_bas`) 1788..1892 = **105 px** (−2,8 %). Barre d'accent gauche : réf x 82..91 (**10 px**) ; jeu 78..85 (**8 px**). Rembourrages haut **23/23**, bas **24/23**. Puce **18×18** dans les deux. | `02` |
| `F7` | **C** | — | **Pied du panneau 4 à 6 px plus haut**, depuis le bas du cerne. Même valeur aux deux résolutions ⇒ valeur stable du client, pas du bruit. Sous le seuil de 10 % de la valeur. | Liste bas réf **−210** / jeu **−204** ; CTA haut −175 / **−169** ; CTA bas −82 / **−77** ; note −59 / **−55**. Jeu **identique au 2400 et au 1920**. | `07` §5 |
| `F8` | **C** | — | **Halo central des tuiles de compteurs : présent dans la maquette, absent en jeu.** La tuile de la maquette s'éclaire derrière ses chiffres ; celle du jeu est **plate**. Le profil VERTICAL, lui, a la même forme dans les deux (contrôle positif 21) : seul le halo horizontal manque. | Témoin exact : tuile 3, valeur « 00 » **identique** des deux côtés. Profil horizontal à 12 px sous le haut de la tuile — **réf** : 774:(13,20,28) · 800:(13,20,28) · **852:(19,30,40)** · **878:(19,31,39)** · 930:(12,19,28) ⇒ pic sur le fond local **Δ(6,11,11)**, centré sur les chiffres. **Jeu** : 775:(18,23,31) · 801:(18,23,31) · 853:(18,23,31) · 879:(18,23,31) · 931:(18,23,31) ⇒ **Δ 0, plat**. | `14` (B). Classé C et non A/B : le niveau uniforme du jeu (18,23,31) **tombe entre** le plancher (13,20,28) et le pic (19,31,39) de la maquette ; l'écart maximal est de 12/255 sur un fond très sombre, et les chiffres cyan, eux, sont exacts. Visible côte à côte, pas au premier regard. |
| `A1` | **ASSUMÉ** | — | **Puce « ANGLE … » absente** (donnée non servie — posé par le lanceur). Vérifié « rendu proprement » : la carte **se referme**, sans trou ni libellé de repli. | Réf : pastille 1106..1152, puis bord bas de carte 1185 ⇒ rembourrage après le dernier élément **32 px**. Jeu : quartier → bord bas = **33 px** (mesuré sur « Place des Comptes », même jambage que « Dépôt-Est »). Hauteur de carte réf **334 px** (avec pastille) → jeu **269 px** (sans) : la pastille et son écart (21 + 47 = 68 px) sont retirés, rien n'est laissé vide. | `05` §7, `07` §1 |
| `A2` | **ASSUMÉ** (données) | — | **Valeurs servies différentes** : compteurs 15/01/00 contre 01/03/00 ; 15 cartes de presse contre 1 à la une + 3 brèves ; valeurs du HUD. Le cadre 125 dessine un joueur établi. **Une valeur n'est pas un écart de forme** — aucune ligne de forme n'en est tirée. | Les deux formes, « carte de presse » et « brève », existent en jeu et sont appariées à leur homologue exact (cf. `F3`, `F6`, contrôle positif 16). | — |
| `H1` | hors périmètre | — | **Bandeau HUD et dock** : exclus par le lanceur. Non inventoriés, non mesurés, non comptés — y compris le trait d'or sous le HUD, le losange doré et les médaillons du dock. | — | — |

**Causes communes.** `F4` et une partie de `F5`/`F6` partagent une cause : le bloc de contenu est 8 px
plus large, donc 4 px plus à gauche. `F1` et `F2` partagent la leur : la liste déborde — état que seul
le cadre 145 dessine, et qu'il dessine autrement.

---

## 5. Autres résolutions

**1080×2400** — résolution principale, inventaire du temps 2 établi dessus. Rien hors cadre, rien qui
déborde de son parent, 0 px d'encre au-delà du masque de liste.

**1080×1920** — **tient**. L'inventaire se reporte intégralement :

- en-tête **rigide** : +29 / +187 / +227 / +340 px depuis le haut du cerne, contre +29 / +188 / +227 /
  +340 en référence (`07` §4) ;
- pied **rigide** : −204 / −169 / −77 / −55 px depuis le bas du cerne — **exactement** les valeurs du
  2400 (`07` §5) ;
- la liste absorbe seule la différence : **654 px** au 1920 contre 1033 au 2400 et 1042 en référence —
  comportement que la maquette décrit ;
- ordre de lecture conservé après reflux ; CTA et note au-dessus de la ligne de flottaison (CTA
  1484..1576, note 1598..1621, cerne bas 1650..1653, image 1920) ;
- 0 px d'encre au-delà du bord bas du conteneur, aucun glyphe à moitié dessiné (`06` §3, `09`) ;
- cerne identique au 2400 : x 18..1061, l=1044, centre 539,5.

**Écart propre au 1920** — aucun au sens strict, mais une **scène propre** de `F1` : la 2ᵉ carte s'achève
à y=1422, soit **26 px au-dessus** du bord interne (1448) — elle ne déborde donc pas — et son bord bas
est néanmoins effacé par le voile ((14,16,18) au lieu de (42,53,73)). Au 2400 le voile ne rencontre
que la 4ᵉ carte, qui, elle, déborde réellement. Même cause, deux scènes : consigné ici pour que ce ne
soit pas compté deux fois.

---

## 6. Non vérifié

1. **Correction d'une erreur de mon propre instrument, consignée plutôt qu'effacée.** Mon script `11`
   a d'abord conclu qu'**aucune** référence ne dessinait de liste débordante : il avait pris le dernier
   trait de son balayage (1770..1772 au cadre 145) pour le bas du conteneur, alors que c'est le haut du
   bloc « POURQUOI TOUS LES CRANS ». La contre-expertise `13` tranche par l'**étendue en x** : à
   y=1735 le trait court de **50 à 1029 en un seul segment** — largeur de panneau, donc conteneur ;
   un bord de carte, lui, donne trois segments (contrôle positif sur le cadre 125 : y=826 → 1 segment,
   y=855 → 3). La carte « la phase » est donc **coupée** par le conteneur, son fond à pleine valeur
   (17,24,35) 1 px au-dessus du filet. `F1` et `F2` ont un témoin, et le verdict a basculé. **Ce qui
   reste non vérifié** : le cadre 145 est un cadre de **vocabulaire**, pas un état de ㊳, et sa mise en
   page diffère (conteneur 825..1736, bloc en dessous). Mesure hors image qui trancherait pour de bon :
   un cadre d'atelier **de cet écran** rendu avec une liste plus haute que sa fenêtre.
2. **Intention sur l'ascenseur (`F2`)** : un PNG d'une page HTML ne distingue pas « pas d'ascenseur par
   choix » de « ascenseur masqué par le moteur de rendu » (`overflow:hidden`, `scrollbar-width:none`).
   L'absence au cadre 145 n'est donc pas une preuve d'intention. Mesure qui trancherait : la règle CSS
   du conteneur de liste dans la source de l'atelier — que le mandat ne me donne pas — ou un ruling DA.
3. **Fond sous la liste des cadres 125 / 155 / 170** : je l'ai d'abord décrit comme « uniforme
   (11,13,14) ». Il ne l'est pas : il descend en dégradé jusqu'à (8,10,10) au bord interne (`11`).
   Cela ne change aucun écart (ces cadres ne débordent pas) mais la description était fausse.
4. **Largeur du cran `fading` : non appariable.** La seule occurrence de « LA SEMAINE PASSÉE » dans les
   références est sur une **brève** (cadre 170, 250 px) ; en jeu elle est sur un **en-tête de carte**
   (261 px). Conteneurs différents, corps différents : les 11 px ne prouvent rien. La **couleur**, elle,
   concorde exactement ((185,173,146) des deux côtés). *(J'avais d'abord relevé cet écart comme un
   fait ; l'homologue strict « CE MATIN » d'en-tête de carte — 119 vs 120 px, `06` §1 — l'a réfuté.)*
   Mesure qui trancherait : un cadre portant une carte de presse au cran `fading`.
5. **Crans et états non capturés** : `settling` (« hier ») ; les états « dans la rue » et « en cours »
   avec puce colorée et horodatage à droite ; une brève **non sélectionnée** côté jeu (la seule
   capturée porte le cerne or). Mesure : une planche par état.
6. **Cadres 155 (après geste) et 145 (les onze crans)** : aucune capture en vis-à-vis. Le cadre 155
   change la phrase sous le CTA (« On vous a vu. La rue s'en souviendra. ») ; rien ne le vérifie ici.
7. **Famille de police** : ne se lit pas depuis une image. Les largeurs d'encre identiques **au pixel**
   (456 / 473 / 872) et les six hauteurs de capitale égales sont une présomption forte de même famille
   et même corps ; la mesure qui trancherait reste `fc-match` sur la machine de rendu, que
   `dossier.md` rapporte (DejaVu Sans / DejaVu Serif des deux côtés) sans que je puisse la rejouer.
8. **Animation** : une seule capture par état. Le mandat (ruling user du **soir** du 2026-08-27)
   interdit de classer un pixel qui bouge comme un écart et ne laisse jugeable que **où tombe l'image
   figée** — ce qui demande deux captures du même état, ou la source. Je n'ai ni l'une ni l'autre : je
   ne dis rien de l'animation. *(Je signale que `dossier.md` §« Règles de doctrine » porte encore la
   consigne inverse — « animation : AUCUNE sur un nouvel écran » — périmée depuis ce soir-là ; c'est le
   mandat qui vaut. Même remarque pour sa table de captures, remplacée par `recapture-2026-12-23`, et
   pour son ASSUMÉ « décor et cerne absents », qui ne tient plus : les deux sont rendus et ont été
   comparés normalement.)*
9. **Colonne `critère` (`DÉJÀ APPLIQUÉ` / `NOUVEAU`)** : non remplissable sans lire les rapports
   précédents, que le mandat m'interdit d'ouvrir. Laissée vide, pas devinée.
10. **Bandeau HUD et dock** : hors périmètre. Non inventoriés. Les médaillons du dock paraissent vides
    à l'œil ; je ne le mesure pas et ne le compte pas.
11. **Témoin d'état exact** : aucun cadre ne dessine l'état capturé. Les appariements sont donc faits
    **partie par partie**, sur des homologues choisis pour leur identité de texte et d'état — la brève
    « Un tramway en panne / La Lisière / CE MATIN » sélectionnée des deux côtés, le « CE MATIN »
    d'en-tête de carte au cran `fresh` des deux côtés, la tuile 3 « 00 » des deux côtés.
12. **Palette et densité globales non comparées** : la zone de liste est vide en référence et pleine en
    jeu ; un histogramme sur l'écran entier mesurerait la donnée, pas le dessin. Les couches globales
    n'ont été comparées que sur les zones de structure, où elles concordent (contrôle positif 10).

---

## Annexes

### 1. Inventaire de la référence — couche globale et fiches

Échelle posée par `dossier.md`, jamais déduite : référence 1080 px pour 300 CSS ⇒ **×3,6** ; capture
1080 px pour 300 CSS ⇒ **×3,6** ; **rapport X = 1,000**, et c'est NORMAL. En Y, la référence est un
gabarit de 2102 px face à 2400 / 1920 : **toute mesure verticale est exprimée en px depuis le haut ou
le bas du cerne**, jamais en y absolu. Ce que la normalisation **ne couvre pas** : les rapports
INTERNES (rembourrages, hauteurs de capitale, épaisseurs) restent des défauts réels après
normalisation — c'est là que `F3`, `F6` et `F8` ont été cherchés.

| id | catégorie | bbox (px) | forme / remplissage | texte | relations |
|---|---|---|---|---|---|
| `P.cerne` | chrome | 21,452 → 1058,2077 | trait 3 px, (176,141,62) | — | l=1038, centre 539,5 |
| `P.plaque` | plaque | 50,481 → 1029,646 | bord (42,54,72) ; fond (12,18,28) | — | +29 px sous le cerne |
| `P.titre` | titre | 307,513 → 762,573 | encre (242,201,107), sérif, interlettré | « Le journal », cap. 45 px | centre d'encre 534,5 |
| `P.sous` | titre | 299,589 → 771,608 | encre (185,173,146), capitales | « CE QUI SE DIT CE MATIN », cap. 20 px | 16 px sous le titre |
| `P.filet` | séparateur | 21,640 → 1058,646 | 7 px, (176,141,62) | — | pleine largeur du panneau |
| `P.tuiles` | jauge ×3 | 50,679 → 1029,792 | 3 tuiles l=311, écart 23 px ; fond (13,20,28) **+ halo central Δ(6,11,11)** | chiffres cyan (127,212,217) cap. 39 px ; libellés (138,151,156) cap. 14 px | 33 px sous le filet |
| `P.liste` | conteneur | 50,825 → 1029,1869 | bord (42,54,72) ; fond (10,11,12) dégradant à (8,10,10) au bord interne | — | **plus haut que son contenu** au cadre 125 |
| `P.carte` | carte | 82,854 → 997,1187 | bord bleu ; fond (17,24,35) | nom or cap. 20 ; filet 3 px ; titre crème (234,224,200) 2 lignes ; quartier (122,131,141) ; pastille ANGLE 1106..1152 | 27 px sous le conteneur ; rembourrage haut 29, bas 32 |
| `P.breve1` | rangée (**sélectionnée**) | 82,1203 → 997,1310 | cerne or 3 px ; barre d'accent gauche 10 px ; fond (17,24,35) | puce 18×18 ; titre cap. 21 ; quartier cap. 15 ; « CE MATIN » or cap. 15 | h=108 ; 16 px sous la carte |
| `P.breve2/3` | rangées | — | sans cerne (contrôle négatif : 0 filet doré) | « HIER » / « LA SEMAINE PASSÉE » | — |
| `P.cta` | bouton | 50,1902 → 1029,1995 | filet or 3 px ; fond (22,25,27) | « Y PRÊTER ATTENTION » or, cap. 22 px, l=424 | 35 px sous la liste |
| `P.note` | texte courant | 104,2018 → 975,2041 | gris (138,151,156) + mot or (242,201,107) | h=24 px, l=872, centre 539,5 | 23 px sous le CTA |
| `P145.coupe` | **témoin de liste coupée** | filet 50,1734 → 1029,1736 | 3 px, (42,54,72), **un seul segment plein panneau** | — | carte à **pleine valeur (17,24,35) à 1 px** du filet ; texte non éteint à 19 px du bord interne ; **pas de voile, pas de pouce** |

### 2. Inventaire de la capture — ce que la référence n'a pas

Fiches identiques en structure ; seules les parties **sans contrepartie** sont détaillées, le reste
étant chiffré dans le contrôle positif et le §3.

| id | catégorie | bbox (px, 2400) | mesure | statut |
|---|---|---|---|---|
| `J.voile` | voile | 50,1866 → 1029,1928 | rampe monotone sur 62 px, opaque sur les 25 derniers ; **un seul bord** ; **éteint en fin de course** | **EN TROP** — `F1`, A/B |
| `J.pouce` | ascenseur | 1021,931 → 1024,1135 | 4 px, (130,121,101) ; course encastrée 32 px aux deux bouts | **EN TROP** — `F2`, C |
| `J.carte4` | carte coupée | 82,1825 → 1001,1928 | coupée par le masque, 0 px d'encre au-delà ; filet d'or éteint à −78 % par `J.voile` | conséquence de `F1` |
| `J.tuile` | jauge ×3 | 46,750 → 1033,863 | fond **plat** (18,23,31), sans halo central | `F8`, C |

### 3. Correspondance des repères

Toute mesure du §3 cite cette correspondance.

- **X** : rapport 1,000. Offset mesuré, non supposé : cerne réf x0=21 ↔ jeu x0=18 ; contenu réf x0=50 ↔
  jeu x0=46. Les bbox du §3 sont en x **absolus** de chaque image.
- **Y, en-tête** (zone non élastique) : origine = **haut du cerne** — réf 452, jeu 522 (2400) / 421 (1920).
- **Y, pied** (zone non élastique) : origine = **bas du cerne** — réf 2077, jeu 2133 (2400) / 1653 (1920).
- **Y, liste** : zone élastique, aucune correspondance rigide. Les parties y sont appariées **par
  contenu** (même texte, même état), jamais par y.
- **Témoin de liste coupée** : cadre 145, bord interne bas **1733**, filet de coupe 1734..1736.

### 4. Scripts

Tous dans `mesures/`, PIL seul, chemins relatifs à `__file__`, chacun imprimant la taille des images
qu'il ouvre et portant un contrôle positif (et un contrôle négatif quand l'enjeu le mérite). Sortie de
chacun collée dans le `.out` de même nom.

| script | ce qu'il mesure | contrôle positif | contrôle négatif |
|---|---|---|---|
| `01_reperes.py` | cerne, plaque, filet, tuiles, conteneur, CTA | gouttière et cerne retrouvés aux deux résolutions | hauteurs 2102 / 2400 / 1920 distinctes |
| `02_cartes_et_breves.py` | CTA, carte de presse, brève sélectionnée, puce, ascenseur | largeur du cerne de la brève | brève **non** sélectionnée ⇒ 0 filet doré |
| `03_bandes_texte.py` | profils d'encre : localise les bandes nommées | plaque et filet retrouvés aux y de `01` | — |
| `04_capitales_et_couleurs.py` | hauteurs de capitale glyphe à glyphe ; encres ; aplats | les deux filets d'or identiques | filet ≠ fond de plaque |
| `05_corrections_et_debordement.py` | reprend les fenêtres non homologues de `04` ; pouce ; fermeture de la carte ; 1920 | filet d'or et bord de plaque inchangés | pouce (130,121,101) ≠ fond (13,13,13) |
| `06_homologues_et_contraste.py` | « CE MATIN » d'en-tête ; rembourrage sur 3 cartes ; masque ; centrages ; 12 contrastes WCAG | contrastes ref/jeu appariés | titre crème 13,57 ≠ quartier gris 4,63 |
| `07_derniers_appariements.py` | rembourrage bas sur jambage identique ; plaque ; repères en % et en px | largeur et centre du panneau | y absolus distincts, % de l'en-tête convergents |
| `08_voile_de_bas_de_liste.py` | profil du voile, haut et bas ; texte atteint | fond et bord de carte loin du bas | — |
| `09_voile_sur_du_texte_servi.py` | nom, filet et date de la carte 4 ; bord de la carte 2 au 1920 | carte 1 à pleine valeur | carte 4 ≠ carte 1 |
| `10_bord_haut_de_fenetre.py` | bord haut au pixel : rampe ou coupe nette | la rampe du bas ressort monotone | le haut n'a pas de rampe |
| `11_aucune_reference_ne_deborde.py` | balaie les 4 références : encre près du bord, pouce, rampe | la capture déclenche les trois tests | **conclusion ERRONÉE, corrigée par `13`** — voir §6-1 |
| `12_cadre145_voile_de_la_maquette.py` | le cadre 145 : carte coupée ? palier ou rampe ? texte éteint ? | la rampe du jeu ressort monotone | le 145 n'éteint aucun texte |
| `13_ou_finit_le_conteneur_du_145.py` | **contre-expertise décisive** : étendue en x des traits candidats | cadre 125 : conteneur → 1 segment, carte → 3 segments | — |
| `14_fonds_halos_et_fin_de_course.py` | 10 bandes de fond ; halo de la tuile 3 ; voile en fin de course | 10 bandes à Δ ≤ 3/255 | tuile ≠ fond du panneau |
