# Juge visuel ⊥ — ⑱ Le menu « Plus » (le bureau du patron) — r3 — 2026-12-22

## Verdict : NON APPROUVÉ
Aucun écart A, un écart B (la lumière de la lampe de banquier manque), 8 écarts C.

## Contrôle positif — ce que l'instrument trouve ÉGAL
| grandeur | réf | jeu |
|---|---|---|
| liseré du plateau (RGB) | 122,74,34 | 122,73,34 |
| papier, aplat (RGB) | 231,219,185 | 230,218,184 |
| fond bas du plateau | 43,18,12 | 43,18,12 |
| hauteur d'un papier sans sous-titre | 129 | 129-130 |
| écart entre papiers (réf : moyenne de 24/13 à x=80 et 16/21 à x=810) | 18,5 | 18 |
| capitale « L » du 1er titre | 28 | 28 |
| encre d'intertitre, sans accent ni jambage | 18 | 19 |
| pastille de picto | 93x94 | 94x94 |
| contraste titre / papier | 12,09 | 12,11 |
| liseré vers plaque / hauteur plaque / plaque vers sous-main | 64 / 85 / 29 | 65 / 85 / 29 |
| plaque x / papiers x | 95-985 / 68-1013 | 95-985 / 68-1012 |
| haut de la lampe au-dessus du liseré / hauteur d'abat-jour | 142 / 94 | 142 / 95 |
| largeur d'encre « Les inspections » | 339 | 339 |
| couleur d'intertitre | 162,128,80 | 161,128,79 |

## 0. L'écran, tel que la maquette le dit
But : choisir un autre écran du jeu. Ordre de lecture : la plaque de laiton et la lampe, puis les intertitres et les papiers crème (contraste le plus fort), puis compteurs et liseré d'alerte. Zones : bandeau, plateau (liseré, bois, lampe, plaque), sous-main de cuir, papiers. Identité : lampe verte et sa lumière chaude, plaque de laiton, cuir rouge sombre, papiers crème à picto rond, titres serif gras.

## 4. Lecture globale
Trois écarts de tête : B1 (lampe sans lumière), C7 (mur vide qui coûte une rangée), C2 (ombre des papiers décalée).
L'écran se lit comme la maquette : plateau, lampe, plaque, sous-main, papiers crème, titres serif et intertitres espacés sont reconnaissables au premier regard, et la géométrie du haut du bureau tombe à 1 px. La différence d'ambiance : la maquette est éclairée par la lampe (nappe chaude à droite, autour de la plaque), le jeu est à plat, la lampe est un objet éteint. La liste à 21 entrées tient en une colonne, sans superposition entre papiers, avec barre de défilement et fondu bas ; la dernière entrée est entière au-dessus des onglets aux deux tailles.

## 3. Écarts
| # | partie | classe | réf | jeu | delta | script |
|---|---|---|---|---|---|---|
| B1 | lumière de la lampe (`.lumiere`, radial chaud à 78 % / 0 %) | B (MAJEUR) | 130-160 px sous le liseré, x=1062 : 64,38,24, alors que x=15 vaut 43,18,12 ; à 40 px : +28 en R de x=15 à x=800 | x=1062 : 43,18,12 ; profil horizontal à plat | lueur seule -21 / -20 / -12 à x=1062 (-23 / -22 / -13 à x=1000) ; 0 en jeu | couleurs, bords_et_ombre |
| C1 | dégradé du bois sous le liseré | C (MINEUR) | s'éteint vers 87 px sous le bord, avec marche | à plat dès 54 px | environ moitié moins haut | degrade_plateau |
| C2 | ombre des papiers | C (MINEUR) | sombre dès le bord (37,15,12), puis fondu | 12 px au ton du cuir non ombré (56,23,19 contre 54,22,18 à 40 px), puis ombre (34,11,9) et fondu : ombre creuse au contact, décalée | à 1:1 on lit un léger liseré sous la carte, au ton du cuir : nuance d'ombre, pas une dalle | bords_et_ombre |
| C3 | inclinaison des papiers ±0,3° | C | haut du papier : +4 puis -4 px entre x=80 et x=810 | 0 | 4 px | bords_et_ombre |
| C4 | chevron | C | 12x21, gras | 16x30, fin | +43 % en hauteur | geometrie |
| C5 | coins de la plaque | C | fond visible hors de l'arrondi (60,29,14) | coin carré doré (228,196,118) derrière l'arrondi | quelques px par coin | complements, zoom |
| C6 | air autour des intertitres | C | sous-main→1er intertitre environ 60 ; intertitre→papier 32 ; papier→papier entre sections 90 | 44 ; 23 ; 80 | -27 % ; -28 % ; -11 % | geometrie (positions) |
| C7 | mur vide entre bandeau et plateau | C / ARBITRAGE | 0 px, la lampe chevauche le bandeau (et recouvre « Soirée ») | 173 px (1920), 230 px (2400) | environ une rangée visible en moins | couleurs, complements |
| C8 | décor fixe pendant le défilement | C | état non dessiné | le mur et le liseré du plateau apparaissent dans les marges de 32 px à côté du sous-main défilé, coupé net sous le bandeau | marges seules | captures `_bas_` |

### Assumés, rendu vérifié
- Plaque sans texte : bande dorée propre, hors coins (C5). Papiers sans sous-titre : titre centré (centre de capitale 732 pour un papier centré à 736).
- Compteurs et liseré d'alerte absents : aucun libellé de repli ni trou visible.
- 21 entrées : 4 + 5 + 3 + 4 + 5 en 5 sections, toutes vues sur les captures 2400 haut + bas ; la dernière (« Les réglages ») finit à y=2094 (2400) et vers 1614 (1920), au-dessus des onglets.
- Pictos présents (7) : revue, ordres, confié, semaine, inspections, commissariat, réglages. Absents (14) : chaîne d'appro, distribution, vente, marché, raser un site, journal & rue, réputation, conflit, loi, dossier, horizon, profil, vitrine, première fois. Le retrait reste vide à gauche ; les titres restent alignés à x=220. Assumé, mais c'est le vide le plus visible de la liste.
- Picto coffre-fort porté par « Les réglages ».
- Défilement : barre de 4 px (132,121,101) sur (43,18,12) à x=1071-1074, position qui suit le défilement ; fondu en bas quand la liste est en haut. Pouce de 941-942 px en 2400, identique en haut et en bas.
- Bandeau (dont le trait en boucle qui passe sur « ARGENT / 10 000 € », à signaler au lot bandeau) et ronds d'onglets vides.

### Arbitrage (égal à la maquette, donc pas un écart)
Intertitres sous le plancher de 4,5:1 sur le haut du sous-main : « VOS JOURNÉES » 4,24 (maquette, « CE QUI VOUS ATTEND » 4,33). Plus bas : 4,52 à 4,71. Ces valeurs (couleur modale, `contraste_intertitres`) font foi ; les 4,05 / 4,4 de `geometrie` prennent le pixel le plus clair et un fond médian. Encres et fonds comparables à la maquette ; corriger serait s'en écarter.

## 5. Autres résolutions
- 1080x1920 : rien de coupé hors défilement ; 6 papiers entiers et le 7e sous le fondu ; bande de mur 173 px.
- 1080x2400 : 9 papiers entiers, intertitre « Ce qui se dit » sous le fondu ; bande de mur 230 px ; plateau plat à tous les x comme en 1920 (B1), papiers de 129-130 et écarts de 18.

## 6. Non vérifié
- Milieu de liste en 1920 : « La vente » à « Le conflit » n'apparaissent sur aucune capture 1920 (vues en 2400).
- « Le zinc — les inconnus » et « Aide · À propos », présents dans la maquette, n'ont pas d'entrée dans le menu en jeu. Le dossier assume les noms et le nombre ; je ne peux pas vérifier que ces deux destinations restent atteignables ailleurs. À trancher hors image.
- Geste (toucher, défilement, rebond), état d'appui, liseré d'alerte et compteurs : non capturés.
- `ecran-canon.png` est présent dans le dossier sans être déclaré dans `dossier.md` : non utilisé comme référence.
- Animation : `@keyframes` dans la source (fichier entier) : 205 ; règles animées sur les classes du bureau : 0. Rien jugé en mouvement.

## Annexes
1-2. Inventaire (bbox en px ; % de 1080)
| partie | réf (1080x2102) | jeu (1080x1920) |
|---|---|---|
| bandeau (chrome) | y 0-263 | y 0-232 |
| mur | aucun | y 232-405 |
| liseré plateau | y 263-285, 122,74,34 | y 405-427 |
| lampe (abat-jour) | y 121-215 sur la colonne x=760 | y 263-358 |
| plaque | x 95-985 (82,4 %), y 327-412, texte 9 px CSS | x 95-985, y 470-555, sans texte |
| sous-main | x 32-1048 (à l'œil), haut 441 | x 32-1048 (à l'œil), haut 584 |
| papiers | x 68-1013 (87,5 %), h 129 (153 à deux lignes) | x 68-1012, h 130 |
| intertitres | 3 | 5 |
| barre de défilement | aucune | x 1071-1074 |
| onglets (chrome) | hors image | y 1672-1920 |

Couche globale : palette estimée à l'œil (crème, cuir brun-rouge, bois, or, quasi-noir), proche des deux côtés ; histogramme et luminance moyenne non calculés (le nombre d'entrées et le bandeau les rendent non comparables).

3. Repères : même largeur 1080 (×3,6 pour 300 CSS), échelle 1:1 ; alignement vertical par parties : bord du plateau réf y=263, jeu y=405 (1920) et y=462 (2400).

4. Scripts et sorties

### mesures/couleurs.py
```
reference-1080x2102.png (1080, 2102)
captures/menu-plus-1080x1920.png (1080, 1920)
lisere (controle positif) (122, 74, 34) (122, 73, 34)
-- marges du plateau et fond autour de la plaque : (x, dy sous le plateau)
15 45 ref (78, 39, 19) jeu (53, 24, 13) d (-25, -15, -6)
15 75 ref (63, 31, 15) jeu (43, 18, 12) d (-20, -13, -3)
15 130 ref (43, 18, 12) jeu (43, 18, 12) d (0, 0, 0)
15 160 ref (43, 18, 12) jeu (43, 18, 12) d (0, 0, 0)
15 300 ref (43, 18, 12) jeu (43, 18, 12) d (0, 0, 0)
15 600 ref (43, 18, 12) jeu (43, 18, 12) d (0, 0, 0)
15 900 ref (43, 18, 12) jeu (43, 18, 12) d (0, 0, 0)
60 45 ref (78, 39, 19) jeu (53, 24, 13) d (-25, -15, -6)
60 75 ref (63, 31, 15) jeu (43, 18, 12) d (-20, -13, -3)
60 130 ref (43, 18, 12) jeu (43, 18, 12) d (0, 0, 0)
60 160 ref (43, 18, 12) jeu (43, 18, 12) d (0, 0, 0)
500 45 ref (89, 50, 26) jeu (53, 24, 13) d (-36, -26, -13)
500 160 ref (42, 23, 14) jeu (25, 8, 4) d (-17, -15, -10)
1000 45 ref (99, 61, 33) jeu (53, 24, 13) d (-46, -37, -20)
1000 75 ref (85, 53, 29) jeu (43, 18, 12) d (-42, -35, -17)
1000 130 ref (66, 40, 25) jeu (42, 18, 12) d (-24, -22, -13)
1000 160 ref (66, 40, 25) jeu (43, 18, 12) d (-23, -22, -13)
1030 45 ref (97, 60, 32) jeu (53, 24, 13) d (-44, -36, -19)
1030 75 ref (84, 52, 29) jeu (43, 18, 12) d (-41, -34, -17)
1030 130 ref (66, 40, 25) jeu (43, 18, 12) d (-23, -22, -13)
1030 160 ref (65, 39, 25) jeu (43, 18, 12) d (-22, -21, -13)
1062 45 ref (96, 58, 31) jeu (53, 24, 13) d (-43, -34, -18)
1062 75 ref (82, 50, 27) jeu (43, 18, 12) d (-39, -32, -15)
1062 130 ref (64, 38, 24) jeu (43, 18, 12) d (-21, -20, -12)
1062 160 ref (63, 37, 24) jeu (43, 18, 12) d (-20, -19, -12)
1062 300 ref (59, 33, 21) jeu (43, 18, 12) d (-16, -15, -9)
1062 600 ref (46, 21, 14) jeu (43, 18, 12) d (-3, -3, -2)
1062 900 ref (43, 18, 12) jeu (43, 18, 12) d (0, 0, 0)
-- papier (controle positif) : centre droit carte 1
(231, 219, 185) (230, 218, 184)
```

### mesures/degrade_plateau.py
```
reference-1080x2102.png (1080, 2102)
captures/menu-plus-1080x1920.png (1080, 1920)
ref [(10, (122, 74, 34)), (24, (88, 45, 22)), (34, (83, 42, 20)), (44, (78, 39, 19)), (54, (73, 37, 18)), (64, (69, 34, 17)), (74, (63, 31, 15)), (84, (59, 28, 14)), (90, (43, 18, 12)), (100, (43, 18, 12))]
jeu [(10, (122, 73, 34)), (24, (72, 36, 17)), (34, (65, 32, 15)), (44, (55, 26, 13)), (54, (43, 18, 12)), (64, (43, 18, 12)), (74, (43, 18, 12)), (84, (43, 18, 12)), (90, (43, 18, 12)), (100, (43, 18, 12))]
ref x-> [(15, (80, 41, 20)), (200, (80, 41, 20)), (400, (86, 46, 24)), (600, (97, 58, 31)), (800, (108, 69, 38)), (1000, (102, 63, 34)), (1060, (98, 60, 32))]
jeu x-> [(15, (61, 29, 14)), (200, (61, 29, 14)), (400, (61, 29, 14)), (600, (61, 29, 14)), (800, (61, 29, 14)), (1000, (61, 29, 14)), (1060, (61, 29, 14))]
```

### mesures/geometrie.py
```
reference-1080x2102.png (1080, 2102)
reference-1080x2102.png papiers [(546, 675, 129), (699, 828, 129), (841, 970, 129), (994, 1147, 153), (1237, 1366, 129), (1379, 1508, 129), (1532, 1661, 129), (1751, 1880, 129), (1894, 2023, 129)] ecarts [24, 13, 24, 90, 13, 24, 90, 14]
 L majuscule titre 1 (221, 576, 245, 604, 'w=24 h=28')
 chevron (968, 607, 980, 628, 'w=12 h=21')
 picto rond (97, 564, 190, 658, 'w=93 h=94')
 section (76, 500, 450, 522, 'w=374 h=22') encre (164, 130, 81) fond (61, 24, 20) contraste 4.4
captures/menu-plus-1080x1920.png (1080, 1920)
captures/menu-plus-1080x1920.png papiers [(671, 801, 130), (819, 949, 130), (967, 1096, 129), (1114, 1244, 130), (1324, 1454, 130), (1472, 1602, 130)] ecarts [18, 18, 18, 80, 18]
 L majuscule titre 1 (222, 718, 245, 746, 'w=23 h=28')
 chevron (964, 721, 980, 751, 'w=16 h=30')
 picto rond (97, 689, 191, 783, 'w=94 h=94')
 section (76, 624, 331, 652, 'w=255 h=28') encre (162, 128, 79) fond (67, 28, 23) contraste 4.05
captures/menu-plus-1080x2400.png (1080, 2400)
captures/menu-plus-1080x2400.png papiers [(729, 858, 129), (876, 1006, 130), (1024, 1154, 130), (1172, 1301, 129), (1382, 1511, 129), (1529, 1659, 130), (1677, 1807, 130), (1825, 1954, 129), (1972, 2102, 130)] ecarts [18, 18, 18, 81, 18, 18, 18, 18]
 L majuscule titre 1 (222, 776, 245, 804, 'w=23 h=28')
 chevron (964, 779, 980, 808, 'w=16 h=29')
 picto rond (97, 747, 191, 840, 'w=94 h=93')
 section (76, 681, 331, 710, 'w=255 h=29') encre (162, 128, 79) fond (68, 27, 23) contraste 4.05
```

### mesures/complements.py
```
reference-1080x2102.png (1080, 2102)
captures/menu-plus-1080x1920.png (1080, 1920)
captures/menu-plus-1080x2400.png (1080, 2400)
captures/menu-plus-bas_1080x1920.png (1080, 1920)
captures/menu-plus-bas_1080x2400.png (1080, 2400)
-- inclinaison : bords des 3 premiers papiers a x=80 et x=1000
ref 80 [(546, 675), (699, 828), (841, 970)] gaps [24, 13]
ref 900 [(989, 1100, 'coupe')] gaps []
jeu 80 [(671, 801), (819, 949), (967, 1096)] gaps [18, 18]
jeu 900 [(671, 801), (819, 949), (967, 1096)] gaps [18, 18]
-- inventaire : papiers (x=80)
1920 haut 6 [(671, 801), (819, 949), (967, 1096), (1114, 1244), (1324, 1454), (1472, 1602)]
2400 haut 9 [(729, 858), (876, 1006), (1024, 1154), (1172, 1301), (1382, 1511), (1529, 1659), (1677, 1807), (1825, 1954), (1972, 2102)]
1920 bas 9 [(241, 371), (389, 518), (536, 666), (684, 814), (894, 1024), (1042, 1171), (1189, 1319), (1337, 1467), (1485, 1614)]
2400 bas 12 [(232, 345), (363, 493), (511, 641), (721, 851), (869, 998), (1016, 1146), (1164, 1294), (1374, 1504), (1522, 1651), (1669, 1799), (1817, 1947), (1965, 2094)]
-- ombre sous le 1er papier
ref 40 [(45, 17, 14), (45, 17, 14), (45, 17, 14), (45, 17, 14), (45, 17, 14)]
ref 60 [(37, 14, 12), (37, 14, 11), (38, 14, 11), (39, 14, 13), (39, 15, 12)]
ref 80 [(30, 11, 9), (32, 12, 10), (35, 13, 11), (37, 15, 12), (38, 14, 12)]
ref 300 [(34, 13, 11), (37, 14, 12), (40, 16, 13), (43, 17, 14), (45, 18, 14)]
ref 600 [(223, 210, 174), (37, 15, 12), (40, 16, 13), (43, 17, 15), (44, 18, 15)]
ref 900 [(219, 206, 168), (32, 12, 10), (35, 13, 11), (37, 14, 12), (37, 15, 13)]
jeu 40 [(57, 23, 19), (56, 23, 19), (56, 23, 19), (56, 23, 19), (56, 23, 19)]
jeu 60 [(40, 14, 11), (42, 15, 12), (43, 16, 13), (44, 16, 13), (45, 16, 13)]
jeu 80 [(58, 23, 20), (56, 22, 19), (49, 18, 15), (30, 8, 7), (29, 8, 6)]
jeu 300 [(64, 26, 22), (62, 24, 21), (55, 21, 17), (33, 10, 8), (32, 10, 7)]
jeu 600 [(67, 28, 23), (65, 27, 22), (57, 23, 18), (35, 11, 8), (34, 11, 7)]
jeu 900 [(60, 25, 21), (59, 24, 20), (51, 20, 16), (31, 10, 7), (30, 9, 7)]
-- indice de defilement (rail x 1069..1077)
1920h x [1071, 1072, 1073, 1074] couleur (132, 121, 101) fond (43, 18, 12) y (239, 774)
2400h x [1071, 1072, 1073, 1074] couleur (137, 123, 102) fond (69, 34, 16) y (239, 1179)
1920b x [1071, 1072, 1073, 1074] couleur (132, 121, 101) fond (43, 18, 12) y (405, 1664)
2400b x [1071, 1072, 1073, 1074] couleur (132, 121, 101) fond (43, 18, 12) y (462, 2144)
-- contraste titre/papier (temoin)
ref (43, 29, 14) (233, 221, 188) 12.09
jeu (42, 28, 13) (232, 220, 187) 12.11
-- intertitres sans accent ni jambage : hauteur d encre
ref LA VILLE (77, 1187, 224, 1205) h 18
jeu VOS AFFAIRES (76, 1282, 319, 1301) h 19
jeu VOUS (76, 852, 163, 871) h 19
-- coin plaque (pixel hors arrondi) et bande mur
ref coin (60, 29, 14) fond (65, 31, 15) jeu coin (228, 196, 118) fond (41, 17, 11)
mur ref (2, 4, 6) mur jeu 1920 (7, 11, 20) bord plateau 2400 [462]
```

### mesures/contraste_intertitres.py
```
reference-1080x2102.png (1080, 2102)
captures/menu-plus-1080x1920.png (1080, 1920)
captures/menu-plus-1080x2400.png (1080, 2400)
captures/menu-plus-bas_1080x1920.png (1080, 1920)
captures/menu-plus-bas_1080x2400.png (1080, 2400)
ref CE QUI VOUS ATTEND encre (162, 128, 80) fond (59, 24, 20) contraste 4.33
ref LA VILLE encre (158, 126, 79) fond (50, 20, 17) contraste 4.46
ref LE COFFRE encre (156, 126, 78) fond (46, 18, 15) contraste 4.55
jeu VOS JOURNEES encre (161, 128, 79) fond (61, 25, 21) contraste 4.24
jeu VOS AFFAIRES encre (160, 128, 79) fond (52, 21, 17) contraste 4.52
jeu VOUS encre (160, 128, 79) fond (46, 18, 15) contraste 4.71
jeu GUETTE encre (160, 128, 79) fond (46, 18, 15) contraste 4.71
```

### mesures/ombre.py
```
reference-1080x2102.png (1080, 2102)
captures/menu-plus-1080x1920.png (1080, 1920)
ref [(815, (225, 213, 177)), (817, (225, 213, 177)), (819, (225, 213, 177)), (821, (224, 212, 176)), (823, (224, 211, 175)), (825, (173, 155, 128)), (827, (34, 13, 11)), (829, (36, 14, 11)), (831, (36, 15, 12)), (833, (39, 15, 13)), (835, (40, 16, 14)), (837, (42, 16, 14)), (839, (42, 17, 14)), (841, (43, 17, 14)), (843, (180, 163, 139)), (845, (233, 221, 189)), (847, (233, 221, 188)), (849, (233, 221, 188)), (851, (233, 221, 188)), (853, (233, 221, 188)), (855, (232, 221, 188)), (857, (232, 221, 188)), (859, (232, 220, 187)), (861, (232, 220, 187))]
jeu 1-2 [(785, (226, 213, 178)), (787, (225, 213, 177)), (789, (225, 213, 177)), (791, (225, 213, 177)), (793, (225, 213, 177)), (795, (225, 212, 176)), (797, (225, 212, 176)), (799, (225, 212, 176)), (801, (67, 28, 23)), (803, (67, 28, 23)), (805, (66, 27, 22)), (807, (65, 27, 22)), (809, (63, 26, 21)), (811, (57, 23, 18)), (813, (36, 12, 8)), (815, (35, 11, 8)), (817, (34, 11, 7)), (819, (233, 221, 188)), (821, (233, 221, 188)), (823, (233, 221, 188)), (825, (233, 221, 188)), (827, (232, 221, 188)), (829, (232, 221, 188))]
```

### mesures/bords_et_ombre.py
```
reference-1080x2102.png (1080, 2102)
captures/menu-plus-1080x1920.png (1080, 1920)
captures/menu-plus-1080x2400.png (1080, 2400)
captures/menu-plus-bas_1080x2400.png (1080, 2400)
ref plaque x (95, 985) plaque y (327, 412) lampe x (711, 975) lampe y (121, 215) bord sous-main y(1er rouge 100..115) [441] papier x (68, 1013)
jeu plaque x (95, 985) plaque y (470, 555) lampe x (708, 984) lampe y (263, 358) bord sous-main y(1er rouge 100..115) [584] papier x (68, 1012)
-- ombre sous le dernier papier d une section (sans voisin), x=600
ref [(1, (232, 200, 122)), (4, (191, 162, 99)), (7, (37, 15, 12)), (10, (39, 16, 13)), (13, (42, 17, 14)), (16, (44, 18, 14)), (19, (47, 19, 16)), (22, (48, 19, 16)), (25, (50, 20, 16)), (28, (51, 21, 17)), (31, (52, 21, 17)), (34, (52, 20, 17)), (37, (53, 21, 17))]
jeu [(1, (56, 23, 19)), (4, (56, 23, 19)), (7, (56, 23, 19)), (10, (55, 22, 19)), (13, (34, 11, 9)), (16, (35, 12, 9)), (19, (38, 13, 11)), (22, (42, 15, 13)), (25, (46, 17, 14)), (28, (49, 19, 16)), (31, (51, 20, 17)), (34, (53, 21, 18)), (37, (54, 22, 18)), (40, (54, 22, 18)), (43, (54, 22, 18))]
jeu [(1, (56, 23, 19)), (4, (56, 23, 19)), (7, (56, 23, 19)), (10, (47, 18, 15)), (13, (34, 11, 9)), (16, (36, 12, 10)), (19, (39, 13, 11)), (22, (42, 15, 13)), (25, (46, 17, 15)), (28, (49, 19, 16)), (31, (52, 20, 17)), (34, (54, 21, 18)), (37, (54, 22, 18))]
-- inclinaison, x=810
ref 80 [546, 675, 699, 828, 841, 970]
ref 810 [550, 679, 695, 824, 845, 974]
jeu 80 [671, 801, 819, 949, 967, 1096]
jeu 810 [671, 801, 819, 949, 967, 1096]
-- lueur seule (R,G,B) x=15 et x=800/1000 a dy=40, 130, 300
40 ref [(80, 41, 20), (108, 69, 38), (99, 60, 32)] jeu1920 [(61, 29, 14), (61, 29, 14), (61, 29, 14)] jeu2400 [(68, 34, 16), (68, 34, 16), (68, 34, 16)]
130 ref [(43, 18, 12), (157, 123, 48), (64, 38, 24)] jeu1920 [(43, 18, 12), (160, 126, 50), (43, 18, 12)] jeu2400 [(43, 18, 12), (160, 126, 50), (43, 18, 12)]
160 ref [(43, 18, 12), (56, 36, 23), (63, 38, 24)] jeu1920 [(43, 18, 12), (25, 8, 4), (43, 18, 12)] jeu2400 [(43, 18, 12), (24, 8, 4), (43, 18, 12)]
300 ref [(43, 18, 12), (230, 218, 184), (59, 33, 21)] jeu1920 [(43, 18, 12), (229, 217, 182), (43, 18, 12)] jeu2400 [(43, 18, 12), (229, 217, 182), (43, 18, 12)]
-- barre de defilement 2400 (luminance 90..180)
haut 239 1180 h 941
bas 1203 2145 h 942
-- largeur d encre Les inspections
ref w 339 h 39
jeu w 339 h 37
```
