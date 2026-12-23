# Juge visuel ⊥ — ① Intérieur de district — r14 — 2026-12-22

## Verdict : NON APPROUVÉ
Aucun A ; 6 B (cadrage, volumes gris, nuages, contraste « Coin de vente », nom du district minuscule, mini-badges) ; 8 C.

## Contrôle positif — trouvé ÉGAL (% de la largeur ; réf → jeu 1920)
| grandeur | réf | jeu | script |
|---|---|---|---|
| pas des ronds du dock | 17,35 % | 17,34 % | 06 |
| diamètre des ronds | 11,73 % | 11,48 % | 06 |
| capitale des libellés du dock | 1,62 % | 1,67 % | 04 |
| libellés, centre depuis le bas | 6,25 % | 6,20 % | 04 |
| EMPIRE, centre x | 23,85 % | 24,03 % | 04 |
| PLUS, centre x | 75,89 % | 76,06 % | 04 |
| trait laiton actif (RGB) | 176,141,62 | 176,141,61 | 04 |
| centre d'un rond (RGB) | 23,31,45 | 27,36,50 | 04 |
| fond du bouton contre `.btn.ligne` | 18,23,34 | 13,22,34 | 05 |
| bord du bouton | 57,61,69 | 52,59,69 | 05 |
| capitale du bouton (BLANCHIR / Acheter) | 2,13 % | 2,22 % | 05 / 02 |
| hauteur du bouton (bords extérieurs) | 9,86 % | 10,09 % | 07, 08 |
| filet bas de la barre haute | 13,27 % | 13,06 % | 07 |

Instrument de contraste : noir/blanc = 21,0 ; même couleur = 1,0 (02).

## 0. L'écran, tel que la maquette le dit
- But : voir son quartier, repérer ce que fait un bâtiment, agir dessus.
- Ordre de lecture : le bâtiment héros (Le Verge d'Or, enseignes), puis la fiche et son CTA or, puis la barre (argent, chaleur) et le dock.
- Zones : barre et médaillon, bandeau éphémère, ville 3D, fiche, dock.
- Identité : gros plan 3D détaillé, verre fumé charbon, filet et médaillon laiton, serif crème et or, dock de 4 ronds.

## 4. Lecture globale — se lit-il comme la maquette ?
La barre et le dock sont fidèles. La ville ne se lit pas de la même façon. La caméra montre le quartier 2,33 fois plus petit : le Verge d'Or passe de 61 % à 26 % de la largeur et n'est plus le héros, ses enseignes deviennent de petits caractères. Le premier élément vu est le pavé sombre « ACHETER UN LOCAL », puis les hexagones colorés et les libellés blancs. Le haut de la scène montre des volumes gris sans matière et des nuages en amas blancs, qui se lisent comme un décor inachevé. Les libellés sont lisibles, sauf « Coin de vente » (faible sur le toit saumon). « La Lisière » se voit à peine.
Têtes : (1) cadrage, (2) volumes gris et nuages, (3) lisibilité des textes et marques de scène.

## 3. Écarts
| # | partie | classe | réf | jeu | delta | script | note |
|---|---|---|---|---|---|---|---|
| B1 | scène, cadrage | MAJEUR (B) | Verge d'Or 60,6 %W | 26,1 %W | ×2,33 plus petit | 03 (écart résiduel 12/255) | La référence a une fiche ouverte, les captures n'en ont pas. Si la vue d'ensemble à l'entrée est voulue (5 bâtiments à montrer), c'est à trancher comme arbitrage ; le dossier ne l'assume pas. |
| B2 | volumes d'arrière-plan | MAJEUR (B) | décor texturé (écart-type d'un toit de `fond-jour.png` : 36–50) | blocs gris-bleu unis (RGB 146,160,179) : écart-type 0,4 en 2400, 5–10 en 1920 | matière absente | 05, 07, 08 | Hors du cadre de la référence : conséquence probable de B1. |
| B3 | nuages | MAJEUR (B), en trop | aucun | 2 amas principaux, 17,7 %W et 13,9 %W, plus un 3e sous le bouton | en trop | 06 | Amas d'ellipses blanches posés devant les volumes. |
| B4 | libellé « Coin de vente » | MAJEUR (B) | plancher 4,5:1 | 3,25:1 (encre 227 sur toit 163,111,104) ; 3,22:1 sur le toit en 2400 | −1,25 | 02, 06 | Blanc sans plaque ni cerne sur fond clair. |
| B5 | nom « La Lisière » | MAJEUR (B), rendu de l'assumé | texte du bandeau, homologue de la bande (`.bandeau-alerte`, 11,5 px) : capitale 2,13 %W ; plus petit texte du canon (CHALEUR) : 1,28 %W | 1,20 %W (4,7 px CSS), largeur ≈8,5 %W (estimée) | −44 % contre le bandeau ; −6 % contre CHALEUR | 07, 09 | La présence de la bande est assumée. Le nom est au plancher du canon, et plus petit que les libellés d'ancre (13 px contre 19 px). Contraste correct (7,5:1). |
| B6 | mini-badges du Labo (et badges d'ancre) | MAJEUR (B) | — (couche absente du canon) | mini : Ø 18 px = 6,5 px CSS ; principaux : Ø ≈21 px = 7,6 px CSS | glyphe illisible à taille réelle (jugement, c-badge.png) | 06 | La silhouette du mini-badge fait environ la moitié du disque (à l'œil) ; le principal se réduit à un anneau et un point. |
| C1 | bouton, largeur | MINEUR (C) | BLANCHIR 26,45 %W | 46,67 %W | +76 % | 07, 08 | Libellé plus long. Fond, bord, capitale, hauteur conformes ; rayon semblable à l'œil (non mesuré). |
| C2 | marge gauche du bouton et du nom | MINEUR (C) | ARGENT 4,17 %W ; fiche ≈3,4 %W | 1,2 %W (x=13–14) | ≈−3 pts | 07, 08 | Pas alignés sur ARGENT. |
| C3 | bouton sur l'hexagone turquoise (1920) | MINEUR (C) | marque entière : 75 px de haut (2400) | 71 px : la pointe haute passe sous le bouton | 4 px (5 %) masqués | 07 | Profil par ligne : 4,6,12,14 px en 2400 ; en 1920 la marque commence coupée à plat. Bouton aussi collé sous la bande (0–1 px). Perceptible seulement côte à côte. |
| C4 | hexagones de marque | MINEUR (C) | — | bords en paliers (jusqu'à 9 px de plat, sauts de 1–2 px) | crénelage | 06, c-ancres.png | Image agrandie sans lissage, à l'œil. |
| C5 | « Coin de vente » et enseigne de toit | MINEUR (C) | enseigne dégagée | libellé posé sur le toit, contre « LE VERGE D'OR » | recouvrement partiel, estimé à l'œil | c-ancres.png | |
| C6 | « Commerce-écran », « Planque » | MINEUR (C) | 4,5:1 | médian 7,5 et 8,1 ; 3,74 et 3,71 sur la part claire du fond (p90) | contraste local | 02 | |
| C7 | fond du dock (1920) | MINEUR (C) | mélange sRGB attendu 19,30,39 | 21,35,46 | B +7/255 | 04, 06, 07 | Très loin d'un mélange linéaire (34,56,67) : simple nuance. |
| C8 | coin bas droit de la scène | MINEUR (C) | scène pleine | triangle d'un autre ton (bord du décor), x≈1040–1080 | estimé à l'œil | captures | Plus visible en 2400. |

### Assumés (inventoriés, hors compte)
| élément | rendu |
|---|---|
| barre haute : ratio absent, volute droite absente, médaillon 17,2 % contre 16,3 %, volute gauche sous « 10 000 € » (le canon la superpose aussi à « 24 850 € »), barre translucide en 1920 et opaque en 2400 | propre ; la volute droite absente est à reprendre dans le lot chrome |
| bande du nom de district | présente, nom lisible sauf taille (B5) |
| « Acheter un local » (présence) | propre |
| bandeau éphémère absent, « CHALEUR », « Froid », « Aube » sans heure | propre |
| dock ronds vides, « Filière » | propre |
| libellés d'ancre : un par ancre, sans chiffre, capitale 19 px ≈ police 9 px CSS | pas de superposition entre libellés |
| bandes pleines en 1080×2400 | présentes (y=143–240 et 2160–2400, script 08) |

## 5. Autres résolutions
La référence fait 1176×2091, soit 9:16 (et non 9:17,5 comme l'écrit le dossier) : la capture 1920 sert à l'alignement.
- 1080×1920 : rien hors cadre ; la pointe de l'hexagone turquoise passe de 4 px sous le bouton (C3).
- 1080×2400 : même échelle de scène et mêmes écarts ; rien de coupé ni hors cadre. Bandes assumées. Plus de volumes gris visibles (B2). Triangle de bord (C8).

## 6. Non vérifié
- Fiche bâtiment (titre, 3 cases, 3 boutons, anneau de sélection) : état non capturé ; il faut une capture fiche ouverte. Elle dirait aussi si le zoom (B1) change à la sélection.
- Point or sur « Famille » et bandeau : dépendent de l'état.
- Éclairage de nuit, enseignes lumineuses, gyrophare : captures à l'aube ; il faut une capture en soirée. Palette et luminance globales non comparées au canon de nuit pour cette raison.
- Animations (nuages, marques), cibles tactiles, police exacte : hors image.

## Annexes
### 1. Référence (1176×2091, % de la largeur)
| id | partie | bbox / taille | remplissage, texte |
|---|---|---|---|
| P1 | barre | y 0–13,3 | verre charbon, filet laiton ; ARGENT à x 4,2 |
| P2 | médaillon | Ø 16,3 | anneau laiton ; CHALEUR capitale 1,28 |
| P3 | bandeau | y≈20–29 | voile sombre, capitale 2,13, mots or |
| P4 | scène | plein cadre | gros plan, Verge d'Or 60,6 de large, nuit |
| P5 | fiche | x 3,4–96,6 | titre or serif, 3 cases, CTA or + 2 boutons-filets (26,45 × 9,86) |
| P6 | dock | 4 ronds Ø 11,7, pas 17,35 | libellés capitale 1,62, à 6,25 du bas |

### 2. Capture 1920 (1080×1920)
| id | partie | bbox / taille | remplissage, texte |
|---|---|---|---|
| Q1 | barre | y 0–13,1 | charbon translucide |
| Q2 | médaillon | Ø 17,4 | « Froid / CHALEUR » |
| Q3 | bande district | y≈230–268 px | voile sombre, « La Lisière » capitale 1,20 |
| Q4 | bouton | x 13–516, y 266–374 px | 13,22,34, bord 52,59,69, capitale 2,22 |
| Q5 | scène | plein cadre | vue d'ensemble, aube, Verge d'Or 26,1 de large ; blocs, nuages |
| Q6 | marques | 3 hexagones et 3 symboles, 5 libellés (capitale 19 px), badges Ø 16–21 px | |
| Q7 | dock | ronds Ø 11,5, pas 17,34 | conforme |

Couche globale : palette et luminance non comparées (référence de nuit, captures à l'aube) ; voir §6.

### 3. Repères
% = px/1176 (réf), px/1080 (jeu) ; haut ancré en haut, dock ancré en bas ; 1 px CSS = 2,755 px jeu.
`mesures/fond-jour.png` (extrait de la source HTML) est un témoin secondaire de scène : même décor, échelle 0,43 en jeu (résidu 12,1/255). La fenêtre de recherche de 03 a été resserrée à la main ; le premier passage (mauvais endroit, résidu 35,7/255) sert de contrôle négatif.

### 4. Scripts et sorties (`mesures/`)
Les mesures CHALEUR de 07 (seuil) et 08 sont fausses (fond compté) ; la valeur retenue (15 px, lignes 155–170) vient de 09.

**00-fonds.out**
```
ecran-canon-propre.png (1176, 2091) 1.778061224489796
captures/district-1080x2400.png (1080, 2400) 2.2222222222222223
captures/district-1080x1920.png (1080, 1920) 1.7777777777777777
fond-nuit (1080, 1920)
fond-jour (1080, 1920)
```

**02.out**
```
ouvre captures/district-1080x1920.png (1080, 1920)
Labo            encre (226, 228, 229) fond med (45, 50, 54) 10.16:1 | fond p90 (48, 59, 76) 8.87:1 | bbox (464, 565, 519, 584) h=19
Commerce-ecran  encre (223, 226, 227) fond med (45, 72, 80) 7.48:1 | fond p90 (139, 105, 102) 3.74:1 | bbox (192, 664, 402, 695) h=31
Coin de vente   encre (227, 227, 227) fond med (163, 111, 104) 3.25:1 | fond p90 (164, 114, 108) 3.15:1 | bbox (492, 728, 662, 747) h=19
Reserve         encre (228, 231, 232) fond med (37, 49, 64) 10.61:1 | fond p90 (49, 69, 102) 7.77:1 | bbox (757, 636, 852, 656) h=20
Planque         encre (226, 230, 232) fond med (51, 65, 94) 8.12:1 | fond p90 (105, 117, 136) 3.71:1 | bbox (859, 693, 954, 717) h=24
La Lisiere      encre (195, 186, 166) fond med (33, 42, 55) 7.51:1 | fond p90 (34, 43, 56) 7.41:1 | bbox (15, 241, 107, 255) h=14
Acheter         encre (234, 224, 200) fond med (13, 22, 34) 13.85:1 | fond p90 (13, 22, 34) 13.85:1 | bbox (58, 308, 472, 332) h=24
EMPIRE          encre (171, 160, 135) fond med (21, 35, 46) 6.18:1 | fond p90 (21, 35, 46) 6.18:1 | bbox (208, 1845, 310, 1862) h=17
PLUS            encre (181, 169, 143) fond med (21, 35, 46) 6.89:1 | fond p90 (21, 35, 46) 6.89:1 | bbox (789, 1844, 854, 1862) h=18
controle positif noir/blanc 21.0 negatif meme couleur 1.0
```

**03.out**
```
ouvre captures/district-1080x1920.png (1080, 1920)
(1080, 1920)
Verge d Or (fond-jour 330,300,985,1130) -> echelle capture 0.43, pos (448,678), ecart moyen 12.1/255
largeur batiment : canon 60.6 % ; jeu 26.1 % ; rapport 2.33
```

**04.out**
```
ouvre ecran-canon-propre.png (1176, 2091)
ouvre captures/district-1080x1920.png (1080, 1920)
EMPIRE ref cx 23.85% larg 9.44% cap 19px=1.62% centre depuis bas 6.25%W
EMPIRE jeu cx 24.03% larg 9.54% cap 18px=1.67% centre depuis bas 6.20%W
EMPIRE couleur encre ref 
PLUS ref cx 75.89% larg 6.04% cap 19px=1.62% centre depuis bas 6.25%W
PLUS jeu cx 76.06% larg 6.20% cap 18px=1.67% centre depuis bas 6.20%W
PLUS couleur encre ref 
rond centre ref (23, 31, 45) jeu (27, 36, 50)
pointe laiton ref (176, 141, 62) jeu (176, 141, 61)
ref bords rond [213, 216, 348, 351] [213, 216, 348, 351] bg hors rond (16, 22, 29)
jeu bords rond [196, 197, 198, 199] [319, 320, 321, 322] bg hors rond (33, 55, 67)
fond dock entre ronds : ref (10, 17, 27) jeu (34, 56, 68)
fond sous libelles : ref (11, 17, 25) jeu (21, 35, 46)
 profil jeu x=30 y 1500 (85, 136, 158)
 profil jeu x=30 y 1530 (85, 136, 158)
 profil jeu x=30 y 1560 (85, 135, 157)
 profil jeu x=30 y 1590 (85, 135, 158)
 profil jeu x=30 y 1620 (85, 135, 157)
 profil jeu x=30 y 1650 (85, 135, 157)
 profil jeu x=30 y 1680 (82, 132, 153)
 profil jeu x=30 y 1710 (69, 111, 129)
 profil jeu x=30 y 1740 (52, 84, 99)
 profil jeu x=30 y 1770 (24, 39, 50)
 profil jeu x=30 y 1800 (22, 35, 46)
 profil jeu x=30 y 1830 (21, 35, 46)
 profil jeu x=30 y 1860 (21, 35, 46)
 profil jeu x=30 y 1890 (21, 35, 46)
```

**05.out**
```
ouvre captures/district-1080x1920.png (1080, 1920)
ouvre captures/district-1080x2400.png (1080, 2400)
ouvre ecran-canon-propre.png (1176, 2091)
bouton x 19 510 y 269 371 -> marge g 1.76% larg 45.46% haut 9.44%
bouton fond (13, 22, 34) bord (52, 59, 69) (52, 59, 69)
canon .btn.ligne fond (18, 23, 34) bord (57, 61, 69) (57, 61, 70)
BLANCHIR cap 25 px = 2.13%W
sous-titre fiche cap 28 = 2.38%W
La Lisiere : cap L (jeu 1920)
  L h=13px = 1.20%W = 4.7 px CSS
hexagone turquoise (458, 374, 524, 445) (66, 71)
hexagone mauve (878, 508, 934, 576) (56, 68)
badge Commerce (281, 633, 312, 659) taille (31, 26) = 11.3 px CSS
badge Labo (480, 528, 502, 557) taille (22, 29) = 8.0 px CSS
mini badge Labo (471, 514, 488, 530) taille (17, 16) = 6.2 px CSS
bloc gris central moy [146, 160, 179] ecart-type [0.4, 0.4, 0.4]
bloc gris droite moy [145, 160, 179] ecart-type [2.0, 2.1, 2.1]
controle : toit texture ecart-type [40.8, 40.9, 39.2]
pixels nuage blanc 2400 y370-600: 9273 = 0.36% de l ecran
CP barre hauteur : ref 13.35%W jeu 13.15%W
CP creme JOUR/Aube ref (977, 75, 1121, 110) jeu (936, 70, 1034, 99)
```

**06.out**
```
ouvre captures/district-1080x1920.png (1080, 1920)
ouvre captures/district-1080x2400.png (1080, 2400)
badge Commerce (23, 25) px = 8.3 px CSS
badge Reserve (20, 27) px = 7.3 px CSS
badge Planque (21, 21) px = 7.6 px CSS
mini Labo G (18, 16) px = 6.5 px CSS
hexagone bord haut y par x [389, 388, 387, 386, 385, 384, 384, 384, 384, 383, 382, 382, 382, 381, 380, 379, 378, 377, 377, 377, 377, 375, 375, 375, 375, 375, 375, 375, 375, 375, 375, 375, 375]
hex voisins bouton : bas bouton 374, haut hexagone 375 (1920)
nuage 1 (304, 479, 495, 562) larg 17.7%W
nuage 2 (643, 489, 793, 550) larg 13.9%W
toit sous Coin de vente 1920 (163, 112, 106) -> 3.22
toit sous Coin de vente 2400 (163, 112, 106) -> 3.22
dock attendu sRGB (19, 30, 39) jeu (21,35,46)
CTA largeur jeu 46.02% ref 26.62% ecart 72.9%
CTA hauteur jeu 9.44% ref 10.03% ecart -5.9%
rond dock diam jeu 11.48% ref 11.73% ecart -2.2%
pas dock jeu 17.34% ref 17.35% ecart -0.0%
medaillon jeu 17.22% ref 16.33% ecart 5.5%
```

**07.out**
```
ouvre ecran-canon-propre.png (1176, 2091)
ouvre captures/district-1080x1920.png (1080, 1920)
ouvre captures/district-1080x2400.png (1080, 2400)
CHALEUR (523, 155, 665, 176) cap 21px = 1.79%W
bandeau S (313, 273, 333, 298) cap 25px = 2.13%W
bandeau ref transitions y [230, 237, 240, 305, 335, 338, 345, 346, 347]
La Lisiere L 1.2037037037037037 %W
hex 1920 (458, 374, 524, 445) l 66 h 71
 pixels par ligne (haut) [1, 24, 24, 32, 34, 36, 38, 32, 36, 36]
hex 2400 (458, 610, 524, 685) l 66 h 75
 pixels par ligne (haut) [4, 6, 12, 14, 22, 24, 24, 32, 34, 36]
filet barre ref [156, 157, 158] 13.27%W
filet barre jeu [141, 142] 13.06%W
medaillon ref 492 683 16.33%W
medaillon jeu 446 633 17.41%W
BLANCHIR bords x [432, 433, 742] [433, 742, 743] y [1618, 1619, 1620] [1732, 1733, 1734]
fiche ref sauts x [3, 39, 42]
bouton jeu sauts x [13, 16, 17]
ARGENT x 45 4.17%W
bord haut bouton commence x [27, 28, 29] (bord gauche 14) -> rayon px approx 13
bloc 1920 [142, 155, 173] [22.3, 23.9, 27.1]
fond-jour toit [120, 97, 98] [50.3, 36.5, 36.1]
dock melange lineaire [34, 56, 67]
```

**08.out**
```
ouvre ecran-canon-propre.png (1176, 2091)
ouvre captures/district-1080x1920.png (1080, 1920)
ouvre captures/district-1080x2400.png (1080, 2400)
CHALEUR seuil 110 (515, 155, 665, 185) cap 30 px = 2.55%W
CHALEUR seuil 130 (515, 155, 665, 185) cap 30 px = 2.55%W
CHALEUR seuil 150 (515, 155, 665, 185) cap 30 px = 2.55%W
bouton ext x 13 516 = 46.67%W y 266 374 = 10.09%W
bloc 1920 [146, 160, 178] [5.4, 5.2, 10.4]
2400 bande haute transitions y [141, 143, 230, 240, 266, 268, 269]
bande basse transitions [2160]
```

**09.out**
```
ouvre ecran-canon-propre.png (1176, 2091)
145 0
146 0
147 0
148 0
149 0
150 0
151 0
152 0
153 0
154 0
155 38
156 26
157 22
158 20
159 21
160 20
161 37
162 41
163 21
164 27
165 28
166 22
167 23
168 45
169 44
170 0
171 1
172 1
173 2
174 3
175 4
176 4
177 6
178 7
179 8
180 9
181 9
182 10
183 10
184 10
```
