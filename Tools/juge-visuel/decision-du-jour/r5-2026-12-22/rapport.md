# Juge visuel ⊥ — ⑤ La décision du jour — r5 — 22/12

## Verdict : NON APPROUVÉ
Un écart A (ombre de la carte) et deux B ; le reste de la table est proche, à 17 nuances C près.

## Contrôle positif — ce que l'instrument trouve ÉGAL
| grandeur | réf | jeu | script |
|---|---|---|---|
| or du filet de panneau | 176,141,62 | 176,141,62 | 04 |
| épaisseur du filet haut | 10 px | 11 px | 03 |
| crème de la carte | 242,232,203 | 240,229,199 | 04 |
| largeur / hauteur de la carte | 627 / 757 | 625 / 755 | 03 |
| dégradé du CTA, 5 points | écart max 2/255 | | 05 |
| hauteur du CTA | 252 | 252 | 03 |
| titre CTA : chasse / capitale | 794 / 32 | 794 / 32 | 02 |
| ruban « CE QUI PÈSE LE PLUS » : chasse / cap C | 584 / 25 | 585 / 26 | 02 |
| capitale du titre de carte | 39 | 39 | 02 |
| « modérée » / « faible » (chasse) | 141 / 90 | 141 / 89 | 02 |
| losange de coin | 30x38 | 29x37 | 02 |
| diamètre du jeton | 152 | 150 | 03 |
| feutre : (540,40) / (1050,500) depuis le haut du panneau | 30,75,52 / 26,69,48 | 29,75,53 / 26,69,49 | 04 |
| contraste PORTÉE / TACTIQUE | 5,96 / 5,87 | 5,85 / 5,97 | 05 |

Contrôles négatifs : le résidu de texture discrimine (1,07 rayé contre 0,30) ; la luminance sous la carte discrimine (27 contre 16).

## 0. L'écran, tel que la maquette le dit
But : lire la carte du jour, voir ce qu'elle pèse, la trancher par appui long. Ordre de lecture : la carte crème, la plaque laiton, le ruban or, puis le jeton. Zones : décor en haut, tapis en bas (ruban, carte et jeton, action). Identité : feutrine verte bordée d'or aux angles arrondis, carte inclinée à sceau rouge, jeton or, plaque laiton en relief.

## 4. Lecture globale — l'écran en jeu se lit-il comme la maquette ?
Oui pour le but et l'ordre de lecture : carte, plaque, ruban, jeton, avec la même palette. Ce qui se voit en plus :
1. La carte baigne dans une ombre environ deux fois trop sombre, avec un pavé presque noir entre elle et le CTA.
2. Les angles hauts du tapis portent deux crochets or d'épaisseur pleine, coupés net, au lieu d'un liseré qui s'effile.
3. Sous l'action, quatre médaillons d'onglet vides (hors maquette).
Le ruban, plus long par son texte (« AUJOURD'HUI »), court d'un arc à l'autre (marges 51 px contre 120).

## 3. Écarts
Colonne « camp. » : classe de campagne (A/B/C) ; « mandat » : gravité du mandat.

| # | camp. | mandat | partie | réf | jeu | script | note |
|---|---|---|---|---|---|---|---|
| A1 | A | MAJEUR | ombre de la carte | à gauche L 43-46 jusqu'au bord ; à droite 67 (20 px) ; sous la carte L 25-28 | à gauche rampe douce 43 → 18 ; à droite 34 ; sous la carte L 13-16 uniforme, x 96-730, bordé de deux coutures de 1 px (x=96 : 32 contre 13 ; x=730 : 9 contre 14) | 04, 07 | environ 2x trop sombre ; faibles paliers de 1-3 niveaux au coin haut gauche (nuance, visibles sur `mesures/07_amplifie_x4_ref_jeu.png`) |
| B1 | B | MAJEUR | angles du liseré or | effilé : 4 px d'or par ligne à dy 40, 1 à dy 60, 0 ensuite | 14 px à dy 40, 11 jusqu'à dy 80, 0 à dy 90 : bout coupé net | 07 (x<45 et x≥1035) | gauche = droite, 2400 = 1920 (mesuré) |
| B2 | B | MAJEUR | médaillons de la barre d'onglets (SANS référence) | aucune (la maquette n'a pas de barre) | 4 disques sans icône : L 26-37 (dégradé seul), aux deux résolutions | 05 | la présence de la barre est assumée, pas des disques vides ; à reclasser ASSUMÉ si le chrome est ainsi voulu |
| C1 | C | MINEUR | grain concentrique du feutre | résidu 1,07 | 0,30 (lisse) | 04 | |
| C2 | C | MINEUR | relief du CTA | rehaut 244,229,192 ; lèvre basse 65,50,16 ; ombre portée 4,17,12 | 230,198,120 ; 140,108,35 ; 13,43,29 | 05 | les trois effets manquent |
| C3 | C | MINEUR | ombres de texte (ruban gravé, titre CTA) | 989 px sombres ; 1353 px clairs | 0 ; 0 | 05 | |
| C4 | C | MINEUR | sous-titre CTA | 2 lignes | 1 ligne (chasse 900) | 02 | |
| C5 | C | MINEUR | titre → sous-titre du CTA | 36 px | 22 px | 02 | |
| C6 | C | MINEUR | largeur du CTA | 988 (x46-1034) | 1010 (x35-1045) | 03 | |
| C7 | C | MINEUR | haut du panneau → capitales du ruban | 73 px | 56 px | 02, 03 | |
| C9 | C | MINEUR | filet interne de la carte (depuis le haut) | 567 px | 585 px | 06 | |
| C10 | C | MINEUR | pastilles portée / urgence | diam. 29 | 24 (-17 %) | 02 | |
| C11 | C | MINEUR | « PORTÉE » / « URGENCE » | chasse 101 / 126 | 116 / 148 (+15 à 17 %) | 02 | |
| C12 | C | MINEUR | « TACTIQUE » | serif, chasse 127 | sans, 109 (-14 %), approche irrégulière « TAC TIQUE » (à l'œil, x4) | 02 | la maquette demande Georgia : pas l'arbitrage Noto/DejaVu |
| C13 | C | MINEUR | chiffre « 1 » du jeton | serif gras, l 23 | maigre, l 21 (graisse à l'œil, x3) | 02 | |
| C14 | C | MINEUR | « LIBRE » | 100 x 21 | 85 x 19 | 02 | |
| C15 | C | MINEUR | jeton → LIBRE → description | 29 / 21 px | 10 / 13 px | 02, 03 | bloc tassé sous le jeton |
| C16 | C | MINEUR | couleur de la description du jeton | 143,170,137 (sauge) | 185,173,146 (beige) | 05 | contraste 4,45 → 5,03, passe en jeu |
| C17 | C | MINEUR | bas de la colonne jeton / bas de la carte | 34 px au-dessus | au ras (1 px) | 02, 03 | |
| C18 | C | MINEUR | apostrophe du ruban | typographique (usage de la maquette) | droite « ' » | à l'œil | |
| S1 | ASSUMÉ | | bandeau haut | posé sur le décor, grands corps | bande opaque + filet or, corps plus petits, losange sous le manomètre | à l'œil | chrome commun |
| S2 | ASSUMÉ | | trait gris sur « 10 000 € » | absent | arabesque grise x12-76, y56-87, à cheval sur le montant | 05 | NON rendu proprement : à verser au lot du chrome |
| S3 | ASSUMÉ | | « LAISSER SUR LE TAPIS » et ses deux filets | présent | retiré | | propre, ni trou ni résidu |
| S4 | ASSUMÉ | | titre de carte, jauges, type | 4 lignes | « Des rapports à lire », 2 lignes, centré | 02 | rendu proprement |
| R2 | ARBITRAGE | DA | sous-titre du CTA (dit le geste) | 3,06:1 | 3,11:1 | 05 | sous le plancher 4,5:1 du dossier, mais hérité de la maquette : à trancher côté DA, non compté |
| R1 | ARBITRAGE | | texte du ruban | « CE SOIR » (Soirée) | « AUJOURD'HUI » (Aube) | | non listé au dossier ; probablement lié à l'heure ; cause des marges de 51 px |

Compte : A = 1, B = 2, C = 17 (C8 retiré : passé en non vérifié).

## 5. Autres résolutions
- 1080x2400 : inventaire principal ci-dessus.
- 1080x1920 : le bloc tapis est identique à 480 px près (seules les 75 premières lignes du panneau diffèrent, là où le décor transparaît aux angles). Rien de coupé ni hors cadre ; A1, B1, B2 présents (B1 et B2 mesurés). Le tapis monte à 24 % de la hauteur (32 % en 9:17,5) et masque l'enseigne « LE VERGE D'OR » à moitié : effet du format, ARBITRAGE, non compté.

## 6. Non vérifié
- Inclinaison de la carte : -1,58° réf contre -2,00° jeu (3 px sur 400 px de base), trop fin pour conclure ; mesurer sur un bord plus long.
- Cause du texte « AUJOURD'HUI » : capture de la même carte en soirée.
- Familles et graisses (C12, C13) : lues sur crops ; trancher avec les polices déclarées côté client.
- Bords en escalier (crénelage) du liseré de carte : vus sur crop agrandi, non mesurés.
- États 5 à 8 (rien ne se détache, décision prise, etc.) : aucune capture en jeu, non jugés.
- Appui long, animations, transition de montée : une capture fixe ne les montre pas.
- Barre d'onglets : pas de référence dans le dossier.
- Cachet rouge : position égale à l'œil ; la mesure par seuil est bruitée côté référence.

## Annexes
### 1-2. Inventaires (px, x0,y0-x1,y1 ; réf / jeu 2400)
| partie | réf | jeu |
|---|---|---|
| P0 décor | 0,0-1080,677 | 0,143-1080,943 |
| P1 bandeau (chrome) | 0,0-1080,230, translucide | 0,0-1080,205, opaque |
| P2 tapis (dégradé radial vert, liseré or, rayon ~94) | 0,677-1080,2100 | 0,943-1080,~2200 |
| P3 ruban (or, serif, capitales espacées) | 120,743-953,780 | 51,993-1029,1032 |
| P4 carte (crème en dégradé, double liseré, inclinée) | ~77,830-724,1603 | ~72,1080-728,1858 |
| P4a coin (losange + type) | 115,878-242,944 | 109,1135-218,1206 |
| P4b titre | 168,1042-631,1275 | 178,1356-617,1471 |
| P4c filet + 2 jauges | y1404-1550 | y1675-1810 |
| P5 sceau rouge | ~610,779-741,910 | ~611,1025-739,1155 |
| P6 jeton | 806,1266-958,1418 | 807,1581-957,1731 |
| P6a LIBRE + description | 807,1447-956,1560 | 803,1741-960,1844 |
| P7 ligne « laisser » | y1626-1773 | retirée |
| P8 CTA | 46,1802-1034,2054 | 35,1878-1045,2130 |
| P9 onglets | absent | 196-884 x 2180-2345 |

Couche globale (panneau seul, du liseré or au bas du CTA ; script 07) : mêmes familles (vert feutre, crème, or). Réf 1056x1364 : luminance 120, 48,5 % de pixels clairs ; vert 43 %, crème 31 %, or 18 %. Jeu 1056x1174 : luminance 134, 57,9 % clairs ; vert 39 %, crème 35 %, or 12 %. Le jeu est plus court (rangée retirée), d'où une part claire plus forte : écart non imputable à un défaut. Rythme : voir C5, C7, C15.

### 3. Repères
Largeur 1080 des deux côtés : échelle x = 1 (1 px = 0,093 % de la largeur). y : par partie, haut du liseré or à 677 (réf) et 943 (jeu 2400), soit 463 en 1920.

### 4. Scripts et sorties (depuis le dossier : `PYTHONPATH=mesures python3 mesures/<script>.py`)

#### 01_reperes.py
```
tailles (1080, 2102) (1080, 2400) (1080, 1920)
ref arc or x=540 [504, 505, 506, 507, 508, 509, 512, 513, 677, 678, 679, 680, 681, 682]
j2400 arc or x=540 [574, 575, 576, 577, 578, 579, 580, 583, 584, 585, 943, 944, 945, 946]
j1920 arc or x=540 [463, 464, 465, 466, 467, 468, 469, 470, 471, 472, 473, 619, 620, 621]
diff panneau 2400 vs 1920 offset 480 bbox (0, 0, 1080, 75) px>6: 1819
```

#### 02_textes.py
```
tailles ref (1080, 2102) jeu (1080, 2400)
ruban          ref x120-953 y743-780 l=833 h=37 | jeu x51-1029 y993-1032 l=978 h=39
ruban PLUS     ref x120-704 y743-780 l=584 h=37 | jeu x51-636 y993-1030 l=585 h=37
cap C ruban    ref x120-141 y750-775 l=21 h=25 | jeu x51-73 y999-1025 l=22 h=26
cta titre      ref x139-933 y1862-1895 l=794 h=33 | jeu x144-938 y1966-1999 l=794 h=33
cta cap L      ref x139-165 y1863-1895 l=26 h=32 | jeu x144-171 y1967-1999 l=27 h=32
cta sous-t1    ref x141-939 y1931-1960 l=798 h=29 | jeu x91-991 y2021-2050 l=900 h=29
cta sous-t2    ref x496-585 y1977-2000 l=89 h=23 | jeu None
carte titre    ref x168-631 y1042-1275 l=463 h=233 | jeu x178-617 y1356-1471 l=439 h=115
titre cap D    ref x204-245 y1048-1087 l=41 h=39 | jeu x178-219 y1374-1413 l=41 h=39
coin losange   ref x165-195 y878-916 l=30 h=38 | jeu x148-177 y1135-1172 l=29 h=37
TACTIQUE       ref x115-242 y925-944 l=127 h=19 | jeu x109-218 y1188-1206 l=109 h=18
PORTEE         ref x155-256 y1438-1461 l=101 h=23 | jeu x149-265 y1706-1731 l=116 h=25
moderee        ref x139-280 y1522-1551 l=141 h=29 | jeu x138-279 y1778-1808 l=141 h=30
URGENCE        ref x545-671 y1431-1450 l=126 h=19 | jeu x532-680 y1693-1718 l=148 h=25
faible         ref x567-657 y1513-1540 l=90 h=27 | jeu x564-653 y1766-1793 l=89 h=27
pip1           ref x154-183 y1478-1507 l=29 h=29 | jeu x160-184 y1745-1769 l=24 h=24
pip u1         ref x557-586 y1467-1497 l=29 h=30 | jeu x559-583 y1731-1755 l=24 h=24
chiffre 1      ref x871-894 y1322-1359 l=23 h=37 | jeu x872-893 y1637-1673 l=21 h=36
LIBRE          ref x830-930 y1447-1468 l=100 h=21 | jeu x840-925 y1741-1760 l=85 h=19
desc l1        ref x807-956 y1489-1506 l=149 h=17 | jeu x803-960 y1773-1791 l=157 h=18
desc l3        ref x844-920 y1544-1560 l=76 h=16 | jeu x841-922 y1827-1844 l=81 h=17
```

#### 03_boites.py
```
tailles ref (1080, 2102) jeu (1080, 2400)
carte x (ligne mi-carte) ref (90, 717) jeu (92, 717)
carte y (x=400) ref (837, 1594) jeu (1090, 1845)
jeton x ref (806, 958) jeu (807, 957)
jeton y ref (1266, 1418) jeu (1581, 1731)
CTA x ref (46, 1034) jeu (35, 1045)
CTA y (x=300) ref (1802, 2054) jeu (1878, 2130)
filet or haut ref (677, 687) jeu (943, 954)
filet or (bords arc) : dernière ligne or à x<=20
ref dy 0 or x (92, 199) n 108
ref dy 20 or x (38, 49) n 12
ref dy 40 or x (20, 23) n 4
ref dy 60 or x (9, 9) n 1
ref dy 80 or x (121, 172) n 9
ref dy 85 or x (120, 172) n 17
ref dy 90 or x (120, 162) n 8
ref dy 100 or x None n 0
jeu dy 0 or x (84, 199) n 116
jeu dy 20 or x (35, 53) n 19
jeu dy 40 or x (16, 29) n 14
jeu dy 60 or x (6, 187) n 33
jeu dy 80 or x (1, 199) n 67
jeu dy 85 or x (0, 163) n 16
jeu dy 90 or x None n 0
jeu dy 100 or x None n 0
```

#### 04_ombre_feutre.py
```
tailles ref (1080, 2102) jeu (1080, 2400)
créme carte (242, 232, 203) (240, 229, 199) filet or (176, 141, 62) (176, 141, 62)
PROFIL gauche de la carte, à mi-hauteur : (dist px du bord crème, ref, jeu)
8 (37, 60, 35) (107, 74, 18) L 44 66
15 (32, 60, 39) (11, 27, 16) L 44 18
25 (32, 59, 40) (13, 30, 18) L 44 20
40 (31, 63, 41) (17, 40, 25) L 45 27
55 (30, 64, 43) (21, 49, 32) L 46 34
70 (29, 64, 43) (23, 55, 38) L 45 39
82 (27, 62, 42) (26, 61, 41) L 44 43
PROFIL droite de la carte
8 (50, 82, 58) (17, 40, 26) L 63 28
20 (52, 87, 61) (22, 49, 31) L 67 34
40 (49, 88, 63) (29, 64, 43) L 67 45
60 (48, 92, 66) (34, 78, 53) L 69 55
90 (46, 92, 66) (35, 87, 60) L 68 61
130 (40, 89, 64) (34, 86, 60) L 64 60
200 (35, 83, 59) (31, 80, 56) L 59 56
SOUS la carte (x=400), dist du bas de carte
6 (20, 37, 24) (9, 25, 14) L 27 16
10 (20, 36, 23) (9, 24, 14) L 26 16
14 (20, 36, 24) (9, 24, 14) L 27 16
18 (20, 38, 24) (9, 24, 14) L 27 16
BORDS VERTICAUX sous la carte (y jeu=1862) : L à x=85 14; 90 13; 93 13; 96 13; 99 13; 105 13; 400 16; 722 15; 727 15; 731 15; 735 15; 745 17; 
même lignes ref (y=1612) [30, 31, 31, 29, 27, 35, 35, 37]
plus grand saut 1 px autour du bord gauche : jeu 19.0 ref 1.6666666666666679
FEUTRE couleurs (x, dy depuis haut panneau)
(30, 200) (28, 63, 43) (27, 58, 38) d [-1, -5, -5]
(30, 500) (30, 65, 43) (23, 53, 35) d [-7, -12, -8]
(30, 800) (25, 55, 37) (20, 48, 32) d [-5, -7, -5]
(540, 40) (30, 75, 52) (29, 75, 53) d [-1, 0, 1]
(880, 250) (33, 80, 56) (30, 79, 55) d [-3, -1, -1]
(880, 450) (39, 87, 63) (33, 83, 58) d [-6, -4, -5]
(1050, 500) (26, 69, 48) (26, 69, 49) d [0, 0, 1]
(30, 1050) (12, 41, 28) (14, 44, 30) d [2, 3, 2]
TEXTURE (résidu moyen à ±5 px) zone nue droite du feutre : ref 1.065 jeu 0.3
TEXTURE contrôle aplat crème : ref 0.394 jeu 0.055
```

#### 05_cta_jeton_contraste.py
```
tailles ref (1080, 2102) jeu (1080, 2400)
CTA dégradé (x=80) : (fraction, ref, jeu)
0.08 (225, 193, 115) (224, 191, 113)
0.3 (202, 168, 90) (201, 168, 89)
0.55 (176, 141, 62) (176, 141, 62)
0.8 (154, 121, 46) (155, 122, 46)
0.93 (143, 111, 38) (144, 111, 38)
CTA haut +2 (107, 74, 18) (107, 74, 18)
CTA haut +4 (244, 229, 192) (230, 198, 120)
CTA haut +5 (244, 229, 192) (230, 198, 120)
CTA haut +6 (236, 213, 156) (229, 197, 119)
CTA haut +8 (229, 197, 119) (228, 196, 118)
CTA haut +12 (228, 196, 117) (227, 195, 116)
CTA bas -12 (141, 108, 36) (142, 109, 37)
CTA bas -9 (140, 108, 36) (141, 109, 36)
CTA bas -7 (102, 78, 25) (140, 108, 36)
CTA bas -5 (65, 50, 16) (140, 108, 35)
CTA bas -3 (107, 74, 18) (107, 74, 18)
sous CTA +4 (4, 17, 12) (13, 43, 29)
sous CTA +10 (6, 21, 14) (13, 42, 29)
sous CTA +20 (6, 24, 17) (13, 41, 28)
rehaut clair sous le titre CTA (px) 1353 0
ombre sombre sous le ruban (px) 989 0
ruban ref ((242, 201, 102), (36, 79, 53), 5.93) jeu ((242, 201, 106), (29, 75, 53), 6.32)
desc jeton ref ((143, 170, 137), (25, 66, 45), 4.45) jeu ((185, 173, 146), (24, 67, 46), 5.03)
LIBRE ref ((242, 201, 107), (23, 64, 46), 7.37) jeu ((242, 201, 106), (19, 54, 37), 8.43)
cta sous-titre ref ((83, 63, 20), (172, 137, 59), 3.06) jeu ((79, 59, 22), (168, 134, 56), 3.11)
cta titre ref ((58, 42, 10), (198, 164, 86), 5.84) jeu ((59, 42, 13), (186, 152, 73), 5.04)
TACTIQUE ref ((147, 64, 70), (246, 237, 211), 5.87) jeu ((147, 64, 42), (246, 237, 210), 5.97)
PORTEE ref ((90, 70, 41), (224, 210, 170), 5.96) jeu ((90, 71, 42), (224, 209, 170), 5.85)
URGENCE ref ((90, 70, 41), (221, 206, 165), 5.74) jeu ((90, 71, 42), (221, 206, 165), 5.67)
onglets : écart max de luminance DANS les 4 médaillons (cercle r=40) 
259 (26, 37)
446 (26, 37)
633 (26, 37)
821 (26, 37)
1920, idem [(26, 37), (26, 37), (26, 37), (26, 37)]
trait parasite bandeau : boîte gris neutre x<80 (12, 56, 76, 87)
```

#### 06_details.py
```
tailles ref (1080, 2102) jeu (1080, 2400)
ref haut carte y@150 844 y@550 833 angle -1.58
jeu haut carte y@150 1099 y@550 1085 angle -2.0
cachet ref (610, 760, 745, 910) jeu (611, 1027, 739, 1154)
ref encre or du ruban au-dessus du cachet (616, 750, 704, 775)
jeu encre or du ruban au-dessus du cachet (619, 999, 733, 1025)
ref filet carte y 1404 depuis haut carte 567 (204, 171, 138)
jeu filet carte y 1675 depuis haut carte 585 (205, 183, 148)
```

#### 07_profils_arcs.py
```
tailles ref (1080, 2102) jeu (1080, 2400)
1920 (1080, 1920)
ref sous carte y=1612 x=60..780 pas 1, sauts>=2 : [(67, 30, 32), (107, 29, 31), (124, 29, 27), (160, 28, 26), (224, 26, 24), (279, 25, 27), (303, 25, 27), (404, 28, 26), (442, 28, 26), (575, 27, 29), (638, 28, 30), (696, 34, 32), (752, 38, 36)]
   échantillon tous les 30 px [30, 31, 28, 27, 26, 25, 26, 25, 25, 27, 27, 27, 27, 26, 28, 27, 27, 27, 28, 28, 30, 33, 35, 37, 37]
jeu sous carte y=1866 x=60..780 pas 1, sauts>=2 : [(96, 13, 32), (97, 32, 13), (730, 14, 9), (731, 9, 14)]
   échantillon tous les 30 px [22, 13, 13, 13, 13, 14, 14, 14, 15, 15, 15, 15, 15, 16, 16, 16, 16, 16, 16, 16, 15, 15, 14, 19, 31]
ref gauche y=1216 L de x=0 au bord carte, pas 2 : [70, 70, 43, 43, 43, 45, 45, 45, 45, 45, 45, 44, 44, 44, 43, 46, 45, 46, 45, 45, 45, 44, 44, 44, 45, 45, 45, 45, 45, 45, 43, 43, 43, 43, 44, 44, 44, 44, 43, 43, 42]
   saut max 1 px 3
jeu gauche y=1468 L de x=0 au bord carte, pas 2 : [43, 43, 44, 44, 43, 43, 42, 41, 41, 40, 39, 39, 38, 37, 38, 37, 36, 36, 34, 33, 32, 31, 30, 29, 28, 27, 28, 27, 26, 25, 24, 23, 22, 21, 20, 20, 19, 19, 18, 18, 18, 35]
   saut max 1 px 1
ref G px or par ligne dy=20,30,40,50,60,70,80,90 : [7, 7, 4, 2, 1, 0, 0, 0]
ref D px or par ligne dy=20,30,40,50,60,70,80,90 : [7, 7, 4, 2, 1, 0, 0, 0]
jeu2400 G px or par ligne dy=20,30,40,50,60,70,80,90 : [10, 15, 14, 13, 11, 11, 11, 0]
jeu2400 D px or par ligne dy=20,30,40,50,60,70,80,90 : [10, 15, 14, 13, 11, 11, 11, 0]
jeu1920 G px or par ligne dy=20,30,40,50,60,70,80,90 : [10, 15, 14, 13, 11, 11, 11, 0]
jeu1920 D px or par ligne dy=20,30,40,50,60,70,80,90 : [10, 15, 14, 13, 11, 11, 11, 0]
ref panneau (1056, 1364) palette [((28, 68, 47), 22.5), ((17, 49, 34), 20.8), ((230, 216, 179), 18.1), ((181, 157, 92), 17.9), ((244, 234, 206), 12.5), ((58, 71, 45), 8.2)]
   luminance moyenne 120.1 % clair (L>100) 48.5
jeu panneau (1056, 1174) palette [((233, 220, 186), 22.5), ((29, 76, 53), 22.3), ((29, 52, 34), 17.0), ((110, 103, 47), 12.9), ((245, 235, 208), 12.8), ((209, 184, 123), 12.4)]
   luminance moyenne 134.3 % clair (L>100) 57.9
jeu coin haut-gauche y=1075 L x=0..70 [41, 41, 41, 41, 41, 41, 41, 41, 41, 42, 44, 44, 44, 44, 44, 44, 44, 44, 44, 44, 44, 44, 44, 44, 44, 44, 44, 45, 45, 45, 45, 45, 45, 45, 45, 45, 45, 45, 45, 46, 47, 48, 48, 48, 48, 48, 48, 48, 48, 48, 48, 48, 48, 48, 48, 48, 48, 48, 48, 48, 49, 49, 49, 49, 49, 49, 49, 49, 49, 49, 49] saut max 2
jeu coin haut-gauche y=1150 L x=0..70 [44, 43, 43, 43, 43, 43, 43, 43, 43, 42, 42, 42, 42, 42, 41, 41, 42, 43, 43, 43, 43, 42, 42, 42, 41, 41, 41, 40, 40, 40, 40, 39, 39, 39, 39, 38, 38, 38, 37, 37, 37, 38, 38, 37, 37, 37, 36, 36, 35, 35, 35, 34, 34, 34, 33, 33, 33, 32, 32, 32, 31, 31, 30, 30, 30, 30, 29, 29, 29, 28, 28] saut max 1
```
