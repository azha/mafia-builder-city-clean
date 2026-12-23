# Juge visuel ⊥ — ① Intérieur de district — r13 — 2026-12-22

## Verdict : NON APPROUVÉ
1 écart A, 4 B, 3 C. Le dock et les textes du HUD sont conformes ; la scène et la couche posée dessus ne le sont pas.
Correspondance avec le mandat : BLOQUANT = A, MAJEUR = B, MINEUR = C.

## Contrôle positif (référence ramenée à 1080 par 0,9184 ; scripts 06, 10, 01, 04)
| grandeur | réf | jeu |
|---|---|---|
| trait actif du dock, largeur x hauteur | 38,6 x 5,5 | 38 x 5 |
| trait actif, x0 | 239,7 | 240 |
| EMPIRE, largeur d'encre | 101,9 | 102 |
| FAMILLE, largeur d'encre | 113,0 | 114 |
| FILIÈRE, largeur d'encre | 103,8 | 104 |
| PLUS, largeur d'encre | 65,2 | 65 |
| libellés du dock, bord haut (EMPIRE) | 1845,0 | 1844 |
| pas des ronds (3 intervalles) | 187,3 / 187,3 / 186,4 | 187 / 188 / 187 |
| centres des ronds 1 à 4 (x) | 258,5 / 445,9 / 633,2 / 819,6 | 258,5 / 445,5 / 633,5 / 820,5 |
| diamètre des ronds | 125,8 | 123 (2,8 px = 0,3 % de l'écran) |
| FAMILLE, FILIÈRE, PLUS, x0 | 388,5 / 580,4 / 787,0 | 390 / 582 / 789 |
| EMPIRE, x0 et bas d'encre | 206,6 et 1861,5 | 208 et 1862 |
| capitale du plus petit texte (CHALEUR contre nom du district), px 1080 | 13,8 | 13 |
| couleur des libellés du dock | 185,173,146 | 185,173,146 |
| scène 2400 = scène 1920 décalée de 240 (y 600–1800) | — | diff 0,00 |
| scène jeu = fond « jour » du canon réduit à 0,42 | — | diff 13,4/255 (même décor) |

Contrôle négatif : 2400 et 1920 sans décalage = diff 42,4 (89,8 % des pixels).

## 0. L'écran selon la maquette
But : voir son quartier et agir sur ses bâtiments. Ordre de lecture (sans fiche) : le bâtiment héros, puis le bandeau haut (argent, chaleur), puis le dock.
Zones : bandeau haut, scène 3D bord à bord, bandeau éphémère, fiche, dock sur dégradé. Identité : ville dense, texturée et plein cadre ; verre fumé ; or et laiton ; manomètre central ; 4 ronds.

## 4. Lecture globale
On reconnaît le décor (Verge d'Or, Coal & Ice), le bandeau et le dock. Mais l'œil ne tombe plus sur un bâtiment : il tombe sur des volumes gris nus, des nuages,
des symboles de couleur et des libellés blancs barrés par des pastilles. La ville est vue environ 2,4 fois plus loin que dans le canon (arbitrage, non compté). En 2400, deux aplats pleins
(sous le bandeau, derrière le dock) enferment la scène dans une fenêtre 9:16 au lieu de la laisser courir d'un bord à l'autre.
Trois écarts de tête : libellés masqués (A1), bandes plates en 2400 (B1, B2), volumes gris sans texture (B3).

Couche globale (script 07) : luminance moyenne réf 60,1 / 2400 94,2 / 1920 92,6. Réf dominée par (12,18,29) 32 % ; jeu : (106,120,136) et (86,135,157), eau 18,3 % (2400) et 11,4 % (1920).
L'écart de palette et de luminance est attribué à l'état (Aube contre Soirée), pas compté.

## 3. Écarts
| # | partie | classe | réf | jeu | delta | script | note |
|---|---|---|---|---|---|---|---|
| A1 | libellés des 5 ancres | A | texte du canon entier, rien posé dessus | une pastille noire et or (20–22 px) posée sur le mot, 5 sur 5 : « La●o », « Comme●ce », « Rés●rve » | recouvre 48 à 72 % de la hauteur d'encre | 05 | lisibilité ; les deux résolutions. Contraste : « Coin de vente » 4,89 en médiane et 3,74 sur fond clair (p90), sous le plancher de 4,5 sur le toit rose ; « Commerce-écran » 4,4 au p90 |
| B1 | 2400 : bande sous le bandeau haut | B | la scène passe sous la barre | aplat opaque (34,38,49), écart-type 0,00, puis le nom sur ce même aplat jusqu'à y=240 | y 143–240 = 9,0 % de la largeur | 07, 02 | propre au 2400 ; en 1920 la scène est visible |
| B2 | 2400 : fond du dock | B | dégradé transparent vers #070b12 sur la scène | dalle pleine, coupure nette à y=2160 : (83,132,154) vers (33,37,48) | saut 83,7 par ligne (1920 : 2,3) | 07, 02 | même cause que B1 : scène rendue dans 1080x1920 centrée (01) |
| B3 | volumes du haut de scène | B | EN TROP : hors du cadre du canon, sans homologue ; jugé sur la matière | grands blocs gris unis (146,161,180) | écart-type 0,41 contre 32,2 sur une façade du jeu | 07 | pleine largeur, visibles à cause du cadrage large ; lus comme des décors non finis |
| B4 | « Acheter un local » (présence assumée, forme jugée) | B | boutons canon : capitales espacées, centrées, rayon 9 CSS, aucun souligné | lien souligné, bas de casse, calé à gauche, boîte x 13–482, y 266–326 (43,4 % de large) doublée d'un fond à angles droits qui dépasse l'arrondi | grammaire différente (lien web) | 10, 08, recadrage | pas d'homologue strict ; contraste 12,19 correct ; collé sous la bande du nom |
| C1 | marqueurs hexagonaux (turquoise, lilas) | C | — | bords en escalier | environ 3 px (à l'œil, recadrage x6) | — | crénelage |
| C2 | coin bas droit de la carte | C | scène jusqu'au bord | triangle hors carte (138,179,214) contre eau (85,135,158) | 53/255 sur un coin d'environ 50x80 px (taille à l'œil) | 07 | 2400 net, 1920 sous le dégradé |
| C3 | reflet des ronds du dock | C | excentré (38 % / 30 %) : centre 23,31,45, haut-gauche 27,36,51 | centré : centre 28,37,52, haut-gauche 23,31,45 | 4 à 7/255 | 06 | source : CSS `.dockb .rond` |

### Assumés (rendu vérifié)
| élément | rendu |
|---|---|
| chrome haut : ARGENT, manomètre, date | propre. Écarts relevés sans les compter : médaillon 184x117 (partie dorée haute) contre 176x116 ; volute droite non visible et fil de ratio absent (à l'œil) ; losange détaché du médaillon |
| « 10 000 € » sans centimes, aucun fil | propre |
| « CHALEUR », « Froid » | propre, pas de pourcentage |
| « Aube » seule | propre |
| dock Empire · Famille · Filière · Plus, ronds vides | propre |
| bande du nom de district | présente, sans repli |
| un libellé par ancre, sans chiffre | pas de libellé sur libellé (pastilles : A1) |
| taille du nom de district | capitale 13 px, comme CHALEUR du canon (13,8) : égal |

### Arbitrages (non comptés)
- Cadrage de la ville : bloc Verge d'Or = 63,0 % de la largeur dans le canon, 26,5 % en jeu (script 04, témoin : fond « jour » embarqué dans la source canon). À 63 %, les 5 ancres (71 % de large aujourd'hui) prendraient environ 168 % : le cadrage canon ne peut pas les montrer toutes. Décision DA/caméra ; entraîne la surface d'eau nue en bas.
- Nuages blancs en boules, absents du canon. Non classés comme B3 : ils se lisent comme des nuages, une ambiance voulue possible (à l'œil) ; ils passent sous le bandeau et sous « Acheter un local ». Intention inconnue.
- Symboles au-dessus des ancres (hexagone, écusson, maison, carrés, goutte orange, deux petites pastilles sur Labo) : sans contrepartie dans le canon ; leur sens ne se devine pas depuis l'image.
- Le dossier dit « 9:17,5 » pour la référence : elle mesure 1176x2091, soit 9:16.

## 5. Autres résolutions
- 1080x1920 : bandeau, dock et scène plein cadre tiennent ; dock sur dégradé ; A1, B3, B4 présents ; rien de coupé hors bords de scène.
- 1080x2400 : scène identique décalée de 240 px ; ajoute B1 et B2. Rien de coupé.

## 6. Non vérifié
- Fiche, bandeau éphémère, anneau de sélection, pastille « Famille » : non capturés. Il faudrait une capture avec fiche ouverte et un rapport reçu.
- Ambiance de nuit, néons, gyrophare, descente : la capture est à l'Aube. Il faudrait une capture en Soirée.
- Animations (nuages, marqueurs) : deux captures à des instants différents.
- Zoom ou déplacement de la caméra par le joueur (cadrage) : une capture après le geste, ou une décision DA.
- Police : substitution non contrôlée (`fc-match`).
- Taille du coin hors carte, pas d'escalier des hexagones : à l'œil.

## Annexes
### 1. Inventaire de la référence (px 1176x2091)
(valeurs à l'œil ou dérivées du CSS x3) barre 0–156 (52 CSS), liseré laiton ; argent x51 ; médaillon centre (588,120) diamètre 192 ; date à droite ; bandeau éphémère y 238–337 ; scène plein cadre ; fiche (40,1276)–(1136,1780) ; 4 ronds diamètre 138, y 1848–1985 ; libellés y 2009–2028 ; trait actif (261,1988) 42x6.
### 2. Inventaire de la capture (1920 ; 2400 = scène +240 ; bornes de scène à l'œil)
barre 0–142 ; médaillon (448,18)–(632,…) ; bande nom y 230–270 ; « Acheter » (13,266)–(482,326) ; volumes gris y 143–330 ; nuages ; hexagone turquoise (458,370)–(524,444) ; écusson lilas (878,508)–(934,576) ; 5 libellés y 543–694 et leurs pastilles ; Verge d'Or x 452–738 ; quai ; eau ; dock ronds y 1700–1825, libellés 1844–1862, trait (240,1832) 38x5.
### 3. Repères
réf vers capture : x0,9184 (1 CSS = 3 px réf = 2,755 px capture). 2400 = 1920 + 240 en y pour la scène. Scène jeu = fond canon x0,42, origine du recadrage (452,682).
### 4. Scripts et sorties

#### mesures/01_echelle_decalage.py (rc=0)
```
ouvert ecran-canon-propre.png (1176, 2091)
ouvert captures/district-1080x2400.png (1080, 2400)
ouvert captures/district-1080x1920.png (1080, 1920)
ratio ref h/l 1.778061224489796 | facteur ref->1080 0.9183673469387755 | px capture par CSS 2.7551020408163267
scene 2400 y[600,1800] vs 1920 decale 240: moy 0.00, part>8/255 0.000%
temoin negatif sans decalage: moy 42.44, part>8/255 89.793%
barre haute y[0,135] sans decalage (temoin positif): moy 14.16, part>8/255 85.442%
decalage 240, bande 2400 y240 moy 57.66, part>8/255 89.037%
decalage 240, bande 2400 y270 moy 82.42, part>8/255 66.014%
decalage 240, bande 2400 y330 moy 119.16, part>8/255 99.919%
decalage 240, bande 2400 y400 moy 8.19, part>8/255 10.076%
decalage 240, bande 2400 y480 moy 58.87, part>8/255 89.530%
```

#### mesures/02_profils.py (rc=0)
```
ouvert captures/district-1080x2400.png (1080, 2400)
ouvert captures/district-1080x1920.png (1080, 1920)
ouvert ecran-canon-propre.png (1176, 2091)
2400 y 138 x=100 (14, 22, 29) x=700 (14, 22, 29)
2400 y 141 x=100 (125, 100, 47) x=700 (176, 141, 61)
2400 y 143 x=100 (34, 38, 49) x=700 (34, 38, 49)
2400 y 146 x=100 (34, 38, 49) x=700 (34, 38, 49)
2400 y 160 x=100 (34, 38, 49) x=700 (34, 38, 49)
2400 y 200 x=100 (34, 38, 49) x=700 (34, 38, 49)
2400 y 225 x=100 (34, 38, 49) x=700 (34, 38, 49)
2400 y 231 x=100 (19, 24, 35) x=700 (19, 24, 35)
2400 y 234 x=100 (19, 24, 35) x=700 (19, 24, 35)
2400 y 238 x=100 (19, 24, 35) x=700 (19, 24, 35)
2400 y 242 x=100 (73, 81, 93) x=700 (76, 84, 95)
2400 y 250 x=100 (122, 117, 103) x=700 (76, 84, 95)
2400 y 262 x=100 (73, 81, 93) x=700 (76, 84, 95)
2400 y 268 x=100 (48, 58, 68) x=700 (109, 119, 132)
2400 y 272 x=100 (28, 34, 42) x=700 (145, 158, 175)
2400 y 2080 x=100 (85, 136, 158) x=700 (85, 135, 158)
2400 y 2110 x=100 (85, 136, 158) x=700 (85, 136, 158)
2400 y 2140 x=100 (85, 136, 158) x=700 (85, 135, 158)
2400 y 2155 x=100 (84, 134, 157) x=700 (84, 135, 157)
2400 y 2158 x=100 (82, 133, 155) x=700 (82, 133, 155)
2400 y 2159 x=100 (83, 132, 154) x=700 (83, 132, 154)
2400 y 2160 x=100 (33, 37, 48) x=700 (33, 37, 48)
2400 y 2162 x=100 (33, 37, 47) x=700 (33, 37, 47)
2400 y 2170 x=100 (31, 35, 46) x=700 (31, 35, 46)
2400 y 2200 x=100 (26, 31, 41) x=700 (26, 31, 41)
2400 y 2250 x=100 (15, 20, 31) x=700 (15, 20, 31)
2400 y 2300 x=100 (14, 20, 31) x=700 (14, 20, 31)
2400 y 2390 x=100 (14, 20, 31) x=700 (14, 20, 31)
1920 y 138 x=100 (35, 42, 50) x=700 (34, 42, 49)
1920 y 143 x=100 (150, 164, 183) x=700 (146, 161, 180)
1920 y 160 x=100 (150, 164, 183) x=700 (146, 161, 180)
1920 y 200 x=100 (150, 164, 183) x=700 (146, 161, 180)
1920 y 226 x=100 (69, 84, 104) x=700 (147, 162, 181)
1920 y 234 x=100 (34, 42, 56) x=700 (72, 80, 92)
1920 y 250 x=100 (122, 117, 103) x=700 (73, 81, 93)
1920 y 265 x=100 (35, 44, 57) x=700 (122, 127, 129)
1920 y 270 x=100 (28, 34, 42) x=700 (187, 207, 213)
1920 y 1600 x=100 (85, 135, 157) x=700 (85, 135, 157)
1920 y 1650 x=100 (85, 136, 158) x=700 (85, 135, 157)
1920 y 1700 x=100 (74, 119, 138) x=700 (74, 119, 138)
1920 y 1740 x=100 (52, 84, 100) x=700 (52, 84, 99)
1920 y 1760 x=100 (36, 59, 72) x=700 (36, 59, 71)
1920 y 1770 x=100 (24, 39, 50) x=700 (24, 39, 50)
1920 y 1780 x=100 (21, 35, 46) x=700 (21, 35, 46)
1920 y 1800 x=100 (21, 35, 46) x=700 (21, 35, 46)
1920 y 1850 x=100 (21, 35, 46) x=700 (21, 35, 46)
1920 y 1915 x=100 (21, 35, 46) x=700 (21, 35, 46)
ref dock x=100
1780 (36, 43, 56)
1820 (33, 49, 68)
1860 (55, 68, 82)
1900 (25, 30, 35)
1960 (15, 21, 30)
2000 (19, 26, 35)
2040 (19, 25, 34)
2060 (20, 26, 35)
```

#### mesures/03_fonds.py (rc=0)
```
nuit (1080, 1920)
jour (1080, 1920)
```

#### mesures/04_cadrage.py (rc=0)
```
ouvert captures/district-1080x1920.png (1080, 1920)
fond_jour (1080, 1920)
meilleur: diff moy 13.41/255, echelle 0.42, origine (452,682), taille 286x357
largeur du bloc heros: canon 63.0% de l ecran, jeu 26.5%
```

#### mesures/05_etiquettes.py (rc=0)
```
ouvert captures/district-1080x1920.png (1080, 1920)
Commerce-ecran: encre (192, 642, 401, 661) h=19 | disque (286, 633, 308, 654) 22x21 | recouvrement 22x12px = 63% de la hauteur | fond med (51, 67, 88) CR 9.24 ; fond clair p90 (106, 115, 128) CR 4.4
Labo: encre (464, 543, 519, 561) h=18 | disque (480, 533, 502, 556) 22x23 | recouvrement 22x13px = 72% de la hauteur | fond med (49, 56, 49) CR 11.07 ; fond clair p90 (79, 72, 50) CR 8.35
Coin de vente: encre (492, 706, 662, 724) h=18 | disque (567, 697, 587, 717) 20x20 | recouvrement 20x11px = 61% de la hauteur | fond med (108, 107, 103) CR 4.89 ; fond clair p90 (164, 113, 108) CR 3.74
Reserve: encre (757, 614, 852, 633) h=19 | disque (794, 605, 814, 626) 20x21 | recouvrement 20x12px = 63% de la hauteur | fond med (39, 50, 69) CR 11.83 ; fond clair p90 (54, 71, 102) CR 8.56
Planque: encre (859, 671, 954, 694) h=23 | disque (896, 661, 917, 682) 21x21 | recouvrement 21x11px = 48% de la hauteur | fond med (50, 68, 90) CR 9.13 ; fond clair p90 (94, 100, 112) CR 5.45
```

#### mesures/06_dock_temoins.py (rc=0)
```
ouvert ecran-canon-propre.png (1176, 2091)
ouvert captures/district-1080x2400.png (1080, 2400)
ouvert captures/district-1080x1920.png (1080, 1920)
pointe: ref(px1080) (239.7, 1825.7, 278.3, 1831.2) w=38.6 h=5.5 | jeu (240, 1832, 278, 1837) w=38 h=5
EMPIRE: ref(px1080) (206.6, 1845.0, 308.6, 1861.5) w=101.9 h=16.5 | jeu (208, 1844, 310, 1862) w=102 h=18
FAMILLE: ref(px1080) (388.5, 1845.0, 501.4, 1861.5) w=113.0 h=16.5 | jeu (390, 1844, 504, 1862) w=114 h=18
FILIERE: ref(px1080) (580.4, 1840.4, 684.2, 1861.5) w=103.8 h=21.1 | jeu (582, 1840, 686, 1862) w=104 h=22
PLUS: ref(px1080) (787.0, 1844.1, 852.2, 1861.5) w=65.2 h=17.4 | jeu (789, 1844, 854, 1862) w=65 h=18
rond1 ref  bords x 195.6122448979592 321.42857142857144
rond1 jeu  bords x 197 320
ref rond centre (23, 31, 45)
jeu rond centre (28, 37, 52)
ref rond haut-gauche (27, 36, 51)
jeu rond haut-gauche (23, 31, 45)
libelle couleur max ref (185, 173, 146) jeu (185, 173, 146)
CR libelle dock: 1920 7.21 2400 8.3
```

#### mesures/07_fond_matiere.py (rc=0)
```
ouvert ecran-canon-propre.png (1176, 2091)
ouvert captures/district-1080x2400.png (1080, 2400)
ouvert captures/district-1080x1920.png (1080, 1920)
volume gris central (100x100): moy 158.9 ecart-type 0.41 (146, 161, 180)
volume gris gauche: moy 154.1 ecart-type 19.42 (146, 161, 180)
temoin facade texturee jeu (100x100): moy 68.4 ecart-type 32.24
temoin facade texturee ref: moy 65.0 ecart-type 24.69
bande opaque 2400 y[143,230] x[0,440]: moy 38.0 ecart-type 0.00 (34, 38, 49) => hauteur 87 px = 8.1% de la largeur
bande du bas 2400: saut y2159->2160 (83, 132, 154) -> (33, 37, 48) CR 3.74
saut max entre 2 lignes voisines au dock: 2400 83.7 | 1920 2.3
part de l eau (teinte du plan d eau) 2400: 18.3%
part de l eau (teinte du plan d eau) 1920: 11.4%
ref lum moy 60.1 palette [((12, 18, 29), 32), ((96, 95, 97), 17), ((27, 33, 43), 16), ((51, 59, 68), 15), ((77, 71, 68), 11), ((166, 150, 120), 10)]
2400 lum moy 94.2 palette [((26, 31, 42), 23), ((106, 120, 136), 21), ((86, 135, 157), 18), ((58, 76, 95), 16), ((130, 157, 174), 12), ((85, 93, 104), 10)]
1920 lum moy 92.6 palette [((29, 40, 52), 22), ((103, 115, 130), 22), ((103, 130, 148), 17), ((75, 90, 105), 15), ((62, 69, 82), 14), ((122, 152, 168), 10)]
coin hors-carte 2400 (138, 179, 214) eau voisine (85, 135, 158)
```

#### mesures/08_acheter_nom.py (rc=0)
```
ouvert captures/district-1080x1920.png (1080, 1920)
boite Acheter : bords mesures par le script 10
A capitale (37, 284, 48, 307) h 23 px = 8.3 CSS
L de La Lisiere (14, 242, 25, 255) h 13 px = 4.7 CSS
CR Acheter 12.19 CR La Lisiere 10.98
cap H ARGENT jeu: 18
```

#### mesures/09_chrome.py (rc=0)
```
ouvert ecran-canon-propre.png (1176, 2091)
ouvert captures/district-1080x1920.png (1080, 1920)
medaillon haut: ref(px1080) [451.8, 22.0, 628.2, 137.8] jeu (448, 18, 632, 135) (largeur CSS 64 = 176.3)
```

#### mesures/10_capitales_boites_ronds.py (rc=0)
```
ouvert ecran-canon-propre.png (1176, 2091)
ouvert captures/district-1080x2400.png (1080, 2400)
ouvert captures/district-1080x1920.png (1080, 1920)
ref C de CHALEUR: encre (523, 155, 535, 170) capitale 13.8 px1080 = 1.28% de la largeur = 5.0 CSS
jeu C de CHALEUR: encre (493, 160, 505, 175) capitale 15.0 px1080 = 1.39% de la largeur = 5.4 CSS
ref A de ARGENT: encre (51, 35, 66, 53) capitale 16.5 px1080 = 1.53% de la largeur = 6.0 CSS
jeu A de ARGENT: encre (44, 28, 61, 46) capitale 18.0 px1080 = 1.67% de la largeur = 6.5 CSS
jeu L de La Lisiere: encre (14, 242, 24, 255) capitale 13.0 px1080 = 1.20% de la largeur = 4.7 CSS
jeu A de Acheter: encre (36, 284, 62, 307) capitale 23.0 px1080 = 2.13% de la largeur = 8.3 CSS
Acheter: sauts horizontaux y=315 x[0,500]: [13, 17, 478, 479, 482, 494, 495, 496]
Acheter: sauts verticaux x=400 y[255,340]: [257, 258, 266, 269, 323, 326]
ref ronds: diametres [125.8, 125.8, 125.8, 124.0] centres [258.5, 445.9, 633.2, 819.6] pas [187.3, 187.3, 186.4]
jeu ronds: diametres [123, 123, 123, 123] centres [258.5, 445.5, 633.5, 820.5] pas [187.0, 188.0, 187.0]
```
