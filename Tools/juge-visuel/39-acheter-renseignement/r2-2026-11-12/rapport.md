# Juge visuel ⊥ — ㊴ « Le dossier » / acheter du renseignement — r2 (tour BORNÉ Q1-Q4) — 2026-11-12

## Verdict : **APPROUVÉ**

Les quatre questions bornées sont tenues, chacune avec un instrument qui discrimine : la 4ᵉ ligne
est atteignable et entière dans les 8 combinaisons état × résolution, l'ascenseur apparaît
exactement dans les 2 cas de débordement et nulle part ailleurs, le panneau de refus fait 157 px
contre 159 px à la maquette sans rien couper, et la phrase du refus « pas assez d'argent » est
celle du cadre 175 au mot, à la teinte (255, 90, 77) et à 1 px de chasse près.

### Comptes

| | BLOQUANT | MAJEUR | MINEUR | total |
|---|---|---|---|---|
| **classe A/B** (perçu par le joueur) | 0 | 0 | **0** | **0** |
| **classe C** (pixel ou nuance) | 0 | 0 | 6 | 6 |

**Aucun finding A/B ⇒ l'écran est approuvé** (ruling user 07/10). Les 6 findings sont classe C :
consignés, ni correctif ni tour. Sur les 6, **2 sont des écarts ASSUMÉS** déjà listés dans
`dossier.md` — je les ai seulement vérifiés comme rendus proprement, et le −8 % de rangée est
retrouvé **au chiffre déclaré**.

---

## Verdict par question

| question | A/B ? | verdict | preuve |
|---|---|---|---|
| **Q1** — 4ᵉ ligne « Avocat · PARTI » lisible entière sur l'une des deux planches, 2 résolutions × 4 états | **non** | **OUI, 8/8** | `mesures/02-q1-rangee4.py` |
| **Q2** — indice de défilement présent quand la liste déborde, aucun indice parasite quand elle tient | **non** | **OUI, 10/10** — F3 (C) | `mesures/03-…py`, `mesures/07-…py` |
| **Q3** — le panneau de refus épouse sa phrase, sans être coupé ni écrasé | **non** | **OUI** — F1, F2, F6 (C) | `mesures/04-q3-panneau-refus.py` |
| **Q4** — la phrase du refus « pas assez d'argent » est celle du cadre 175 | **non** | **OUI, au mot** | `mesures/05-q4-phrase-refus.py` + `mesures/q4-bandes.png` |

### Q1 — détail (script `02`, contrôle positif E14c/1920 = ENTIÈRE, contrôle négatif E14a/1920 haut = COUPÉE)

| état · résolution | planche du haut | planche du bas | atteignable entière |
|---|---|---|---|
| E14a · 1080×1920 | COUPÉE (1 seul trait pointillé) | **ENTIÈRE** (y 1123..1221, h 99) | **OUI** |
| E14a · 1080×2400 | **ENTIÈRE** (y 1307..1406, h 100) | ENTIÈRE | **OUI** |
| E14b · 1080×1920 | COUPÉE (0 trait pointillé) | **ENTIÈRE** (y 1096..1195, h 100) | **OUI** |
| E14b · 1080×2400 | **ENTIÈRE** (h 100) | ENTIÈRE | **OUI** |
| E14c · 1080×1920 | **ENTIÈRE** (y 1206..1305, h 100) | ENTIÈRE | **OUI** |
| E14c · 1080×2400 | **ENTIÈRE** (h 100) | ENTIÈRE | **OUI** |
| E14d · 1080×1920 | **ENTIÈRE** (y 1206..1305, h 100) | ENTIÈRE | **OUI** |
| E14d · 1080×2400 | **ENTIÈRE** (h 100) | ENTIÈRE | **OUI** |

La boîte pointillée de la rangée 4 mesure **99 à 100 px dans les 14 planches où elle est entière** :
elle n'est jamais écrasée pour entrer, elle est seulement atteinte par défilement quand il le faut.
Marge au bord de clip dans le cas le plus serré (E14a/E14b planche du bas) : **22 px**.

### Q2 — détail (script `07`, 10 cas, l'instrument discrimine 10/10)

| | déborde | ascenseur haut | ascenseur bas | verdict |
|---|---|---|---|---|
| E14a · 1920 | oui (2 détecteurs indépendants concordent) | oui | oui | indice présent |
| E14b · 1920 | oui | oui | oui | indice présent |
| E14a/b/c/d · 2400 · et E14c/d · 1920 | non | **non** | **non** | **aucun indice parasite** |

Le débordement est établi par **deux détecteurs indépendants qui concordent sur les 8 cas** :
(a) la rangée 4 est coupée sur la planche du haut, (b) les deux planches diffèrent au pixel.
L'ascenseur : **x = 1024..1028 (5 px, 0,46 % de 1080)**, teinte **(130, 121, 101)**, **contraste
WCAG 4,5:1** contre le fond du hublot (13, 13, 13), **20 px à droite** de l'encre des rangées
(aucun recouvrement), et il **se déplace** de **+67 px** (E14a) / **+82 px** (E14b) entre les deux
planches — un indice qui dit aussi *où l'on est*. Aucun **fondu de fin** nulle part (amplitude du
gradient sur les 40 px au-dessus du clip : **0,0/255**) ; Q2 l'offre en alternative à l'ascenseur,
pas en plus.

### Q4 — détail

Les dix bandes d'encre sont exportées en clair dans `mesures/q4-bandes.png` : le mot est **lu**,
pas déduit.

| | maquette | jeu | delta |
|---|---|---|---|
| surtitre | « ACHETER DU RENSEIGNEMENT », 434 px, (138, 151, 156) | idem, 433 px, (138, 151, 156) | −1 px, teinte **identique** |
| phrase E14c / cadre-175 | « vous n'avez pas de quoi le payer », 843 px, h 47 px, **(255, 90, 77)** | idem, 842 px, h 47 px, **(255, 90, 77)** | **−1 px (−0,1 %)**, teinte **identique** |
| phrase E14d / cadre-176 | « personne n'a rien à dire sur lui », 816 px, h 48 px, **(255, 158, 61)** | idem, **816 px**, h 48 px, **(255, 158, 61)** | **0 px**, teinte **identique** |

Le témoin est le bon : cadre-175 = refus d'argent (3 boutons allumés, comme E14c) ; cadre-176 =
rien à révéler (bouton de la 2ᵉ ligne éteint, comme E14d). L'écart de **chasse** listé en
ARBITRAGE dans `dossier.md` **ne mord pas ici** : 842/843 px sur la phrase rouge, 816/816 px sur
l'orange, glyphes de même dessin sur la planche de lecture.

---

## Contrôle positif — ce que l'instrument trouve ÉGAL

Avant les écarts : l'instrument sait dire « pareil », et il a d'abord prouvé qu'il lit bien deux
images distinctes (**écart moyen 16,48/255 par canal sur la bande HUD** — maquette « 24 850 € /
JOUR 12 » contre jeu « 10 000 € / JOUR 1 » ; si cette bande était sortie identique, tout le
rapport serait à jeter).

| # | grandeur | maquette | jeu | delta |
|---|---|---|---|---|
| 1 | teinte de la phrase rouge du refus | (255, 90, 77) | (255, 90, 77) | **0/255 sur 3 canaux** |
| 2 | teinte de la phrase orange du refus | (255, 158, 61) | (255, 158, 61) | **0/255 sur 3 canaux** |
| 3 | teinte du surtitre « ACHETER DU RENSEIGNEMENT » | (138, 151, 156) | (138, 151, 156) | **0/255 sur 3 canaux** |
| 4 | largeur d'encre de la phrase orange | 816 px | 816 px | **0 px** |
| 5 | hauteur d'encre du surtitre | 16 px | 16 px | **0 px** |
| 6 | hauteur d'encre de la phrase (175/E14c) | 47 px | 47 px | **0 px** |
| 7 | hauteur d'encre de la phrase (176/E14d) | 48 px | 48 px | **0 px** |
| 8 | largeur d'encre de la phrase rouge | 843 px | 842 px | −1 px (−0,1 %) |
| 9 | largeur d'encre du surtitre | 434 px | 433 px | −1 px (−0,2 %) |
| 10 | écart hublot → panneau de refus | 33 px | 33 px | **0 px** |
| 11 | hauteur hors-tout du panneau de refus | 159 px | 157 px | −2 px (−1,3 %) ⇒ **dans la tolérance (≤ 2 px)** |
| 12 | marge haute du panneau (bord → surtitre) | 31 px | 29 px | −2 px (−6,5 %) ⇒ dans la tolérance |
| 13 | largeur du panneau de refus | 980 px | 988 px | +8 px = **+0,74 % de 1080** ⇒ dans la tolérance (≤ 1,5 % du parent) |
| 14 | couleur de bordure des cadres | (42, 54, 72) | (42, 53, 73) | **1/255 au pire canal** |
| 15 | contraste WCAG phrase rouge / fond du panneau | 6,00:1 | 5,91:1 | −1,5 % |
| 16 | contraste WCAG phrase orange / fond | 8,98:1 | 8,84:1 | −1,6 % |
| 17 | contraste WCAG surtitre / fond | 6,14:1 | 6,05:1 | −1,5 % |
| 18 | concordance des 3 ancres du bloc bas (offset Y) | — | — | **dispersion 2 px** aux deux résolutions |
| 19 | hauteur de la boîte de la rangée 4, planches où elle est entière | — | 99–100 px | **stable sur 14 planches** |
| 20 | le panneau de refus est-il coupé (encre touchant un bord) ? | non | **non** | — |

Note sur le contrôle positif n° 13 : je l'avais posé en « grandeur que je sais égale » et il sort à
8 px, pas à 0. En px il échoue ; en % du parent (0,74 % < 1,5 %) il tient. Je le laisse écrit tel
quel plutôt que de le remplacer par un contrôle plus complaisant.

Contrôle négatif de l'instrument de hauteur de panneau : le panneau long du cadre-173
(« CEUX QUI NE SONT PAS SUR LA LISTE », 3 blocs) sort à **294 px** contre 159 px pour le cadre-175
(2 blocs) — l'instrument mesure bien une hauteur, il ne rend pas tout pareil.

---

## 0. L'écran, tel que la maquette le dit

**But** — voir qui parle et qui a peur autour de soi, et **acheter du renseignement** sur l'un
d'eux. On vient y dépenser de l'argent contre un nom.

**Ordre de lecture** — (1) le titre sérif doré « Le dossier » sur sa plaque, souligné d'un trait
or pleine largeur ; (2) les trois compteurs cyan/or, dont « 04 ACTEURS CONNUS » surligné d'or ;
(3) la liste des acteurs, quatre rangées, chacune avec son médaillon de couleur, son nom, son
identifiant gris, son état en capitales colorées et son bouton or « RENSEIGNEMENT » ; (4) le
panneau du pied, qui **change de rôle selon l'état** — narratif en nominal, **réponse du geste**
après un appui refusé ; (5) le prix, en bas, discret.

**Zones** — chrome HUD (argent / jauge de chaleur / jour) · plaque de titre · bandeau de 3
compteurs · hublot de liste (défilant) · panneau du pied · ligne de prix.

**Traits d'identité** — (a) le doré sérif du titre sur bleu nuit très sombre ; (b) le **code
couleur par état** : vert « IL TIENT », orange « IL A PEUR », gris « INJOIGNABLE », rouge
« PARTI » ; (c) la 4ᵉ rangée **en pointillé et éteinte** — la seule sans bouton, c'est elle qui
dit qu'un acteur peut disparaître ; (d) le panneau du pied en **surtitre gris minuscule +
phrase sérif colorée** ; (e) les boutons or à filet fin, jamais pleins.

## 4. Lecture globale — l'écran en jeu se lit-il comme la maquette ?

Oui, et sur les quatre points qui font l'écran. Le but est le même au premier regard : on y vient
pour appuyer sur « RENSEIGNEMENT ». L'ordre de lecture est intact — titre doré, compteurs,
liste, panneau du pied, prix — et le code couleur par état est rendu teinte pour teinte
(vert/orange/gris/rouge). La 4ᵉ rangée garde son pointillé, son absence de bouton et son
« PARTI » rouge : le trait d'identité (c) est là.

Le seul changement de **matière** entre la maquette et le jeu est que le hublot de la liste
**défile** à 1080×1920 quand le panneau du pied est long (E14a, E14b) — la maquette, plus haute de
182 à 480 px, n'en a jamais besoin. C'est arbitré par `dossier.md`, et le jeu le fait proprement :
l'ascenseur ne paraît **que** là, il bouge, il ne mord pas sur les rangées, et la 4ᵉ ligne est
entière au bout du geste. Quand le panneau raccourcit (E14c, E14d, refus), le hublot **reprend sa
place** (391 → 516 px) et la liste tient d'un coup : la même liste, le même écran, aucun indice
résiduel. C'est exactement la respiration de la maquette, qui ancre elle aussi le bas du panneau
à y = 1963 dans les quatre cadres et laisse le hublot absorber la différence.

Le panneau de refus est le point le plus fidèle du lot : même surtitre, même phrase, mêmes
teintes au canal près, même hauteur à 2 px. Il n'est ni coupé ni écrasé, et il ferme **plus serré**
que la maquette, pas plus lâche (30 px de vide sous la phrase contre 34).

Les trois écarts de tête, tous classe C et tous invisibles sans côte à côte : le vide sous la
phrase (−4 px), l'interligne surtitre→phrase (+4 px), et l'épaisseur de l'ascenseur (5 px, sans
contrepartie dans la maquette puisqu'elle ne défile jamais).

---

## 3. Écarts

| id | gravité | classe | critère | écart | mesure | ce que je n'ai pas pu vérifier |
|---|---|---|---|---|---|---|
| `F1` | MINEUR | `C` | **NOUVEAU** | Panneau de refus : moins de vide sous la phrase qu'à la maquette (il ferme plus serré, pas plus lâche) | marge basse **34 px → 30 px**, soit **−4 px (−11,8 % de la valeur)**, 19,1 % de la hauteur hors-tout contre 21,4 % ; identique à E14c/E14d et aux deux résolutions · `04-q3-panneau-refus.py` | rien : la grandeur est entièrement dans l'image |
| `F2` | MINEUR | `C` | **NOUVEAU** | Panneau de refus : interligne surtitre → phrase un peu plus ouvert | **26 px → 30 px**, soit **+4 px (+15,4 %)** ; les deux bornes d'encre sont de même hauteur (16 px et 47 px) des deux côtés, donc c'est bien l'espace qui change, pas le texte · `04-q3-panneau-refus.py` | rien |
| `F3` | MINEUR | `C` | **NOUVEAU** | Ascenseur fin, **sans contrepartie dans la maquette** (elle ne déborde jamais) : rien à comparer, donc rien à corriger — consigné | pouce **x 1024..1028 = 5 px (0,46 % de 1080)**, teinte (130, 121, 101), **contraste 4,5:1**, course 76–82 %, déplacement +67/+82 px · `07-q2-ascenseur-detail.py` | sa **perceptibilité réelle à bout de bras sur un vrai téléphone** : 5 px, c'est mesurable dans l'image, pas jugeable depuis l'image |
| `F4` | MINEUR | `C` | `DÉJÀ APPLIQUÉ` (ASSUMÉ, `dossier.md`) | Hauteur des rangées plus courte qu'à la maquette | rangées 1/2/3 **108 → 99/100/99 px = −8,0 %** (valeur déclarée : −8 %) ; rangée 4 **108 → 100 px = −7,4 %** · `06-controles.py` | — ; **rendu propre** : aucun chevauchement, aucun texte tronqué dans les rangées raccourcies |
| `F5` | MINEUR | `C` | `DÉJÀ APPLIQUÉ` (ASSUMÉ, `dossier.md`) | Compteur « 01/2 » là où la maquette dit « 01/1 » | **lu sur l'image, non instrumenté** (c'est un glyphe, pas une grandeur) ; présent dans les 16 captures · aucun script | le dénominateur **2** vient d'une donnée serveur : hors de portée d'une image |
| `F6` | MINEUR | `C` | **NOUVEAU** | Fond du panneau de refus : **aplat** dans le jeu, **léger dégradé vertical** dans la maquette | maquette (12, 17, 25) en haut → (14, 20, 30) en bas ; jeu **(13, 22, 34) constant** ; écart max par canal **9/255** (bleu, en haut du panneau) · `04-…py`, `09-…py` | si c'est un dégradé voulu ou l'ombre interne d'un conteneur parent : une image ne distingue pas les deux |

**Cause commune.** F1 et F2 sont la **même** cause, pas deux : +4 px pris au-dessus de la phrase
sont rendus en dessous, à hauteur hors-tout quasi constante (157 vs 159). C'est un unique
réglage de gouttière interne du panneau, à signaler comme tel à qui corrigera — et il n'y a rien
à corriger, c'est classe C.

**Aucun BLOQUANT, aucun MAJEUR.** Rien d'absent, rien en trop qui change la lecture, rien hors
cadre, rien de coupé, aucune hiérarchie inversée, aucun texte illisible.

---

## 5. Autres résolutions

- **1080×2400 (téléphone visé)** — l'inventaire tient intégralement. Le hublot passe à 744–895 px,
  la liste tient dans les **4 états**, aucun ascenseur, aucun fondu. Le panneau de refus est
  identique au pixel près à sa version 1920 (157 px hors-tout, marges 29/30/30, encre 16 et 46 px,
  teintes identiques). Les trois ancres du bloc bas concordent à **2 px**. **Aucun écart propre à
  cette résolution.**
- **1080×1920 (art natif)** — tient aussi, avec la seule particularité arbitrée : E14a et E14b
  défilent (hublot 391 et 365 px pour ~480 px de contenu). Rien n'est perdu : la 4ᵉ ligne est
  entière sur la planche du bas avec 22 px de marge au clip. **Aucun écart propre à cette
  résolution** au-delà de ce qui est arbitré.
- **Fait d'instrument à connaître** : à 1080×2400, et à 1080×1920 pour E14c et E14d, la planche
  « bas » est **identique au bit près** à la planche du haut (md5 confirmés). Ce n'est pas une
  capture ratée : la liste tient, le geste de défilement n'a rien à déplacer. Les pixels le
  confirment indépendamment du md5 (4 rangées entières + vide résiduel dans le hublot + aucun
  ascenseur).

## 6. Non vérifié

| point | la mesure hors image qui trancherait |
|---|---|
| **Perceptibilité réelle de l'ascenseur de 5 px** (F3) à bout de bras sur un écran physique | un essai sur appareil, ou une règle de projet sur l'épaisseur minimale d'un indice de défilement |
| **Le geste lui-même** : les captures « bas » prouvent un état défilé, pas que le défilement soit **fluide**, ni qu'il s'arrête proprement en butée | un enregistrement du geste, ou une capture à mi-course |
| **Famille de police** : les chasses coïncident à 1 px sur les deux phrases et les glyphes ont le même dessin, mais une image ne nomme pas une police | `fc-match` sur la CSS de la maquette **et** l'inventaire des polices embarquées par le client |
| **Le dénominateur « /2 »** du compteur (F5) | la donnée servie — hors image, et hors mandat visuel |
| **F6, dégradé ou ombre interne** | la CSS du panneau dans `ecrans-brennar-6.html` |
| **États non capturés** : un acteur « PARTI » en 1ʳᵉ position, 5 acteurs ou plus (le défilement n'est ici testé qu'à 4), une liste **vide** (la « garde anti-vide » que `dossier.md` me laisse à mesurer n'a **aucune capture** dans ce dossier) | une capture de l'état vide et une capture à 6+ acteurs |
| **Animation** : la source déclare-t-elle des `@keyframes` ? Le dossier redirige la source HTML vers `mesures/` sans la fournir ; je ne l'ai pas ouverte | `grep @keyframes` sur `ecrans-brennar-6.html` au SHA du dossier |

## Hors périmètre (signalé sans tour, comme le demande `dossier.md`)

- **Cohérence de la mise en scène de E14c** : le HUD affiche **10 000 €**, le pied **8 000 € par
  acteur**, et le panneau refuse « vous n'avez pas de quoi le payer ». `dossier.md` déclare la
  réponse de l'achat **FABRIQUÉE** et le HUD en compte neuf : je lis donc ça comme un artefact de
  mise en scène de la capture, pas comme un défaut de l'écran. Rien de visuel n'est en cause, et
  c'est du ressort du juge données. Ni grave, ni nouveau à ma connaissance ⇒ **aucun tour
  demandé.**

---

## Annexes

### 1. Inventaire de la référence (couche globale et fiches utiles aux questions)

Référence 1080×2102, quatre cadres au même gabarit. Repères horizontaux pleins, couleur de
bordure **(42, 54, 72)**, identiques dans les quatre cadres jusqu'au bloc du bas :

| partie | id | bbox Y | hauteur | note |
|---|---|---|---|---|
| plaque de titre, trait or | `P.titre` | 481..483 | 3 px | identique aux 4 cadres |
| hublot de liste, bord haut | `P.hublot.haut` | 825..827 | — | identique aux 4 cadres |
| rangée 1 | `P.r1` | 854..961 | 108 px | bord plein ; `.actif` non applicable |
| rangée 2 | `P.r2` | 972..1079 | 108 px | |
| rangée 3 | `P.r3` | 1091..1198 | 108 px | |
| rangée 4 « PARTI » | `P.r4` | 1210..1317 | 108 px | **pointillé (26, 32, 41)**, largeur 916 px, sans bouton |
| hublot, bord bas | `P.hublot.bas` | **1635** (cadre-173/174) · **1769** (cadre-175/176) | — | **le hublot absorbe la hauteur du panneau** |
| panneau du pied | `P.pied` | **1670..1963** (173/174, 294 px) · **1805..1963** (175/176, 159 px) | — | **bas ancré à 1963 dans les 4 cadres** |
| surtitre du pied | `P.pied.sur` | 1704..1719 (173) · 1839..1854 (175/176) | encre 16 px | (138, 151, 156) |
| phrase du pied | `P.pied.phr` | 1881..1927 (175) · 1879..1926 (176) | encre 47/48 px | (255, 90, 77) / (255, 158, 61) |

Couche globale du bloc bas : fond du panneau **(14, 20, 30)** médian, léger dégradé vertical ;
contrastes texte/fond 6,00:1 (rouge), 8,98:1 (orange), 6,14:1 (surtitre).

### 2. Inventaire de la capture (couche globale et fiches utiles aux questions)

Capture témoin E14c 1080×1920. Couleur de bordure **(42, 53, 73)**, fond du hublot **(13, 13, 13)**,
remplissage de la rangée 4 **(13, 15, 19)**, pointillé **(22, 27, 37)**.

| partie | id | bbox Y (1920) | bbox Y (2400) | hauteur | note |
|---|---|---|---|---|---|
| plaque de titre, trait or | `J.titre` | 450..452 | 551..553 | 3 px | |
| hublot, bord haut | `J.hublot.haut` | 849..852 | 951..953 | — | |
| rangée 1 / 2 / 3 | `J.r1-3` | 875..973 · 985..1084 · 1096..1194 | +101 px | **99 / 100 / 99 px** | −8,0 % (ASSUMÉ) |
| rangée 4 « PARTI » | `J.r4` | 1206..1305 | 1307..1406 | **100 px** | pointillé, largeur 927 px, sans bouton |
| **ascenseur** (E14a/E14b 1920 seulement) | `J.asc` | 856..1174 (haut) → 923..1240 (bas) | **absent** | 5 px de large | **EN TROP vs maquette, exigé par Q2** |
| hublot, bord bas | `J.hublot.bas` | **1243** (E14a) · **1217** (E14b) · **1371** (E14c/d) | 1723 / 1697 / 1851 | — | absorbe la hauteur du panneau, comme la maquette |
| panneau du pied (refus) | `J.pied` | 1405..1561 | 1885..2041 | **157 px** | |
| surtitre | `J.pied.sur` | 1437..1452 | 1917..1932 | encre 16 px | (138, 151, 156) |
| phrase | `J.pied.phr` | 1483..1529 | 1963..2009 | encre 47 px | (255, 90, 77) |

Couche globale du bloc bas : fond du panneau **(13, 22, 34)** constant ; contrastes 5,91:1,
8,84:1, 6,05:1.

### 3. Correspondance des repères

- **X : 1080 px ↔ 300 CSS des deux côtés** (`dossier.md`) ⇒ **rapport 1,000**. Aucune mise à
  l'échelle n'est appliquée nulle part dans ces scripts ; les px de chasse sont directement
  comparables, et toute grandeur est doublée d'un % de 1080.
- **Y : pas de rapport** (2102 contre 1920/2400). Offsets posés par ancrage sur les traits pleins :

| ancre | réf | 1920 | offset | 2400 | offset |
|---|---|---|---|---|---|
| haut du hublot | 825 | 849 | +24 | 951 | +126 |
| haut de la rangée 1 | 854 | 875 | +21 | 976 | +122 |
| bas de la rangée 3 | 1196 | 1192 | −4 | 1293 | +97 |
| bas du hublot (refus) | 1769 | 1369 | **−400** | 1849 | **+80** |
| haut du panneau refus | 1805 | 1405 | **−400** | 1885 | **+80** |
| bas du panneau refus | 1961 | 1559 | −402 | 2039 | +78 |

La dérive de +21 à −4 px sur les rangées est le **cumul du −8 % assumé**, pas une erreur
d'échelle. Les **trois ancres du bloc bas concordent à 2 px** aux deux résolutions : c'est cette
concordance qui autorise à comparer le panneau de refus et le hublot ligne à ligne.

### 4. Scripts — `mesures/`

| fichier | ce qu'il mesure | contrôles |
|---|---|---|
| `00-sonde.py` | calibration : colonnes de la gouttière, couleurs témoins | — (sonde) |
| `01-sonde-rangee4.py` | profils de luminance, repérage des traits | — (sonde) |
| `02-q1-rangee4.py` | **Q1** : boîte pointillée de la rangée 4, containment dans le hublot, 16 captures | positif E14c/1920 = ENTIÈRE · négatif E14a/1920 haut = COUPÉE ✔ |
| `03-q2-indice-defilement.py` | **Q2** : débordement (2 détecteurs), ascenseur, fondu de fin | positif E14a = pouce · négatif E14c = pas de pouce ✔ |
| `04-q3-panneau-refus.py` | **Q3** : hauteur hors-tout, bandes d'encre, marges haute/inter/basse | positif largeur du panneau · **négatif cadre-173 = 294 px vs 159 px** ✔ |
| `05-q4-phrase-refus.py` | **Q4** : bbox d'encre, chasse, teinte, export `q4-bandes.png` | positif surtitre 175=176 (0 px) · négatif phrases 175≠176 (27 px) ✔ |
| `06-controles.py` | contrôle négatif global (bande HUD), hauteur des rangées, pointillé réf | écart HUD 16,48/255 ✔ |
| `07-q2-ascenseur-detail.py` | **Q2** : largeur, teinte, contraste, non-recouvrement, déplacement du pouce | **10 cas, 10/10 discriminés** ✔ |
| `08-planches-visuelles.py` | planches `q2-ascenseur.png` et `q3-panneau.png` | — (lecture) |
| `09-reperes-et-contrastes.py` | offsets des ancres, contrastes WCAG texte/fond | dispersion des ancres du bloc bas = 2 px ✔ |

**Note d'instrument, laissée en clair** : la première version de `07-q2-ascenseur-detail.py`
balayait x de 1000 à 1040 et attrapait la **bordure du conteneur** (x 1030..1033, lum 56). Elle
rendait un « ascenseur » même sur E14c, où l'œil n'en voit aucun. **C'est le contrôle négatif qui
a rougi et qui a sauvé la mesure** ; le script a été refait sur la gouttière x 1020..1029,
strictement à l'intérieur du hublot, et le commentaire d'en-tête garde la trace de l'erreur.
Chaque script imprime la taille de chaque image qu'il ouvre.
