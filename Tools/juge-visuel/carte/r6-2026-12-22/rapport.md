# Juge visuel ⊥ — ③ La Carte de Brennar — r6 — 2026-12-22

## Verdict : NON APPROUVÉ — 3 A, 8 B, 11 C
Le fond peint (formes, rues, fleuve, ponts, lumières) est fidèle ; la légende, la sélection de chez soi, la typographie des noms et le cadrage 16:9 ne le sont pas.

Correspondance des classes : BLOQUANT = A, MAJEUR = B, MINEUR = C. ASSUMÉ et ARBITRAGE ne comptent pas.
Captures nommées : G = carte 2400, S = carte 1920, Z = chez-vous 2400, Y = chez-vous 1920 ; R = réf #22, C = réf #24, P = réf présence.

## Contrôle positif — ce que l'instrument trouve ÉGAL
| grandeur | réf | jeu | script |
|---|---|---|---|
| sol Quai-Nord | 26,38,54 | 26,38,54 | 01 |
| sol Sarnes | 18,30,42 | 18,30,42 | 01 |
| sol La Colonne / Saint-Brand | 30,38,58 | 30,38,58 | 01 |
| sol Entrepôts / Dépôt-Est | 30,34,42 | 30,34,42 | 01 |
| sol Treillis | 10,14,22 | 10,14,22 | 01 |
| sol Verre / Comptes | 30,38,66 | 30,38,66 | 01 |
| sol Pont-Gris | 22,26,38 | 22,26,38 | 01 |
| fleuve (3 points) | 28,74,94 ; 21,59,77 ; 21,58,75 | écart ≤1 | 01 |
| mer / rose des vents | 38,57,68 ; 184,177,152 | identiques | 01 |
| ponts : centre x (repère) | 330 / 749 | attendu (G) 325,8 / 754,2, mesuré 325,5 / 753,5 | 01 |
| carte de pied, largeur | 1016 | 1022 | 04 |
| titre de la carte, hauteur d'encre | 41 | 41 | 04 |
| « ENTRER », hauteur d'encre | 44 | 44 | 04 |
| description ligne 1, hauteur | 23 | 24 | 04 |

Contrôle négatif : sol des Bassins 58,54,42 (réf) contre 18,26,38 (jeu) ; l'instrument discrimine.

## 0. L'écran, tel que la maquette le dit
But : lire la ville de nuit, voir où ça chauffe, repérer chez soi, y entrer. Ordre de lecture : La Lisière et les quartiers teintés, puis les noms crème cernés de sombre, puis fleuve et port, enfin la légende italique. État 2 : quartier cerclé d'or, puis carte « chez vous » et tampon ENTRER. Traits d'identité : pavage organique bleu nuit, fleuve pétrole, noms gravés en capitales espacées, or réservé à « chez vous », légende en pied.

## 4. Lecture globale
La ville est reconnaissable tout de suite. Mais elle est plus éteinte (luminance 33,7 contre 37,8 sur P ; pixels clairs 2,4 % contre 3,5 % ; une part vient des couches en arbitrage, nappes chaudes et écussons). En outre les noms sont plus petits et posés sur une bavure pâle au lieu d'un cerne sombre, la légende qui dit quoi faire manque. « Chez vous » n'est plus un quartier teinté puis cerclé d'or, mais une tache brune diffuse : après le toucher, rien sur la carte ne marque la sélection. En 16:9, le port et trois quartiers sortent de l'écran.
Les trois écarts de tête : sélection absente (A2), légende absente (A1), cadrage 1920 (A3).

## 3. Écarts
| # | partie | classe | réf | jeu | delta | script |
|---|---|---|---|---|---|---|
| A1 | légende de pied (G, S) | A | 2 lignes italiques « Brennar, la nuit… pincez pour approcher, touchez un quartier » ; encre crème 8395 px (R), 6138 (P) | rien ; 200 (G), 80 (S), résidu de points lumineux | texte et consigne de geste absents | 03 |
| A2 | contour de sélection de La Lisière (Z, Y) | A | trait or 242,201,107 avec lueur | au même endroit 8,13,20 à 40,35,25 (6 points) ; aucun contour | élément absent : le geste n'a pas de retour sur la carte | 02 |
| A3 | cadrage 1920 (S) | A | port, 18 noms visibles | « LE PORT » (y=74) hors cadre haut (232) ; Chancellerie, Friches, Pont-Gris (y 1701-1718) sous le bas (1672) | 1 zone + 3 quartiers sur 18 invisibles ; 2400 les montre tous | 03 |
| B1 | noms de quartiers, corps (mesuré sur G, constaté sur S, Z, Y) | B | capitales 17-18 px (tous les noms entiers, script 06) ; Bassins 223, Saint-Brand 231, Colonne 221 de large | 13 px ; 196, 202, 192 | capitales -24 à -28 % (13-14 px), chasse -8 à -17 %, alors que la carte est 3 % plus grande ; chasse irrégulière (« BA SSE »), traits d'union quasi effacés (SAINT-BRAND, DÉPÔT-EST, PONT-GRIS) | 05, 06, z-bandes.png |
| B2 | noms de quartiers, cerne | B | cerne sombre net (#080d14), pourtour médian 11,15,20 ; contraste 8,5-11,1 | halo pâle flou, pourtour 40-46,45-51,54-67 ; contraste 5,2-6,5 | matière changée ; médiane au-dessus de 4,5:1, mais 2,8-3,8 sur les parties claires du halo (la réf y descend aussi à 3,3-4,0 sur certains noms) | 05 |
| B3 | teinte « chez vous » du sol de La Lisière (mesuré sur G et Z, constaté sur S, Y) | B | aplat brun-or : médiane 70,62,46 (R-B +24) ; à C +26 | 50,48,52 (R-B 0 à +2), tache radiale au centre, bords bleu nuit | dominante disparue ; quartier mien presque confondu avec ses voisins. Non couvert par l’assumé « lueur de chaleur » : la lueur est ici celle du groupe « mien » (quartier froid) et le compte possède La Lisière | 02, 01 |
| B4 | fond de la carte « chez vous » (Y surtout) | B | fond opaque à l'œil : variation de luma 3 dans la zone témoin | noms de la carte traversant le texte et le tampon (« PONT-GRIS », « ICHES ») : trait 61,57,54 sur 17,18,31 (+35) | parasite la lecture ; texte crème encore à 5,15:1 sur le trait | 09, z-card1920.png |
| B5 | composition de la carte « chez vous » | B | pas des lignes du titre 91 ; titre→description 28 ; hauteur 386 | 73 ; 16 ; 325 | -20 %, -43 %, -16 % : titre et description tassés | 04, z-card.png |
| B6 | « dans le district » | B | 248 × 31 px | 176 × 25 px | largeur -29 %, hauteur -19 % | 04 |
| B7 | bandeau : trait gris bouclé sous ARGENT (boîte mesurée sur G, constaté sur S, Z, Y) | B | absent | boîte x12-77, y56-73, chevauche le 1er chiffre du montant (x=49) | objet parasite | 04, z-hud.png |
| B8 | bandeau : corps des valeurs | B | montant 41 px, Nuit 41, état de chaleur 30 | 27, 30, 24 | -34 %, -27 %, -20 % (hauteurs d'encre ; les textes diffèrent) | 04 |
| C1 | bandeau : filet or et losange | C | absents | filet y=141 sur toute la largeur (176,141,61) ; losange à (540,223) | en trop | 04 |
| C2 | bandeau : interlettrage des libellés | C | « ARGENT » 141 px | 107 px | -24 % | 04 |
| C3 | bandeau : hauteur, fond | C | 219 px ; silhouettes floues, 16,24,36 | 232 px ; uni, 13,17,28 | +6 % ; écart ≤8/255 | 04 |
| C4 | manomètre : diamètre | C | 194 | 182 | -6 % | 04 |
| C5 | manomètre : mot sur le pivot | C | mot sous le pivot avec air | « Froid » touche et chevauche le pivot | collision, mot lisible | z-pivot.png |
| C6 | « LE THRENNY », « LE PORT » | C | 268 et 166 px | 236 et 154 px | -12 %, -7 % | 08 |
| C7 | avenue or (Spine) | C | 164,139,84 | 136,119,80 | dmax 28 | 08 |
| C8 | carte « chez vous » : marge basse | C | 24 px | 36 px | +12 px | 04 |
| C9 | carte « chez vous » : haut du fond | C | 14,22,36 | 12,13,28 | dmax 9 | 08 |
| C11 | ligne « N BÂTIMENTS » (G contre P) : teinte | C | or 201,157,79 | 236,196,102 | dmax 39 ; capitales 12 = 12 px ; absence de cerne comptée en B2 (sous la ligne 10,15,19 contre 64,57,53) | 11 |
| C10 | pastille « Chaleur : affichée » (forme seule) | C | la maquette n'en montre pas | pilule grise, boîte 215×41 px (scripts 04 et 08), texte très petit ; blanc sur 56,61,75 = 10,8:1 | style brut étranger à la planche ; zone tactile non vérifiable | 04, 08 |

### ASSUMÉ (rendu vérifié)
- Montant, jour, moment, état de chaleur différents : propres.
- « 5 BÂTIMENTS », noms de bâtiments ; Marne-Basse et Friches sans compte (données) : propres. La description passe à 4 lignes et tient dans la carte.

### ARBITRAGE
- Écussons de précinct, fanion, nappes chaudes (Bassins, Hautes-Marches), « précinct 6 en chasse » : non portés par le compte ; aucun trou ni libellé de repli.
- Punaise et halo « VOUS ÊTES ICI » : retirés de l'état 1 par la maquette de présence (conforme) ; en état 2, #24 les montre encore et aucune maquette ultérieure ne tranche.
- Quatre médaillons à icônes de #24 : contraires au ruling 24/09 « sans icône » ; maquette #24 à mettre à jour.
- Tours de verre lumineuses (15 rectangles de #22/#24) : absentes de la maquette de présence (10 : pixels pâles 0 aux emplacements de P), donc l’état 1 est conforme ; en état 2, #24 les montre encore (z-tours.png) et aucune maquette ultérieure ne tranche.
- « 5 BÂTIMENTS » en état 2 : en trop face à #24, conforme au ruling de présence.
- Famille de police (Noto contre DejaVu). Le corps (B1) n'en relève pas.

## 5. Autres résolutions
- 2400 (G, Z) : tient, rien de coupé hors cadrage voulu du zoom.
- 1920 (S) : A3. La carte est recadrée en haut et en bas (216 px de chaque côté), comme le ferait le « slice » CSS, mais le contenu perdu est du contenu de jeu.
- 1920 (Y) : carte et bouton dans le cadre ; fantômes (B4) les plus gênants ici.
- Bandeau identique aux deux résolutions.

## 6. Non vérifié
- Déplacement ou pincement de la carte (rattraperait-il A3 ?) : capture après geste en 1920.
- Chrome en vigueur : les lignes du bandeau supposent que la barre de #22 fait foi ; à vérifier contre la maquette courante du chrome.
- Barre d'onglets : hors des deux références, donc non jugée. À signaler : quatre médaillons VIDES (aucune icône) sur les 4 captures ; comparer à la maquette du chrome.
- Animations (halo, lueur) : captures figées.
- Zones tactiles (pastille, tampon, quartiers) : invisibles sur image.
- Teintes mien avec des bâtiments dans un second quartier (cas présent dans P) : compte avec 2 quartiers occupés.
- Cadrage en Y : aucun pont dans le cadre, repère non contrôlé (aucune mesure décisive n’en dépend).
- En Z, la carte est décalée de 13,5 px (1,3 %) par rapport à un « slice » centré : sous la tolérance de 1,5 %, classé ÉGAL.

## Annexes
### 1-2. Inventaire (réf → jeu)
| partie | référence | jeu |
|---|---|---|
| bandeau (argent, manomètre, jour) | y 0-219 | y 0-232 ; B7, B8, C1-C5 |
| port (mer, 3 jetées, 2 bateaux, libellé) | haut de carte | égal en 2400 ; hors cadre en 1920 |
| 18 quartiers (sol, rues, lumières, bord) | pavage | égal, sauf La Lisière (B3) et nappes (arbitrage) |
| 18 noms | crème cernés | B1, B2 |
| fleuve, 2 ponts, parcs, avenue or, rose | — | égaux (avenue : C7) |
| tours | 15 dans #22/#24, 0 dans P | 0 (état 1 conforme à P ; état 2 arbitrage) |
| écussons, fanion | 7 | 0 (arbitrage) |
| chez vous (compte, punaise, contour) | or | compte présent ; contour absent (A2) |
| légende de pied | 2 lignes | absente (A1) |
| carte « chez vous » (titre, texte, tampon) | y 1675-2061 | y 1791-2116 ; B4-B6, C8, C9 |
| pastille Chaleur, barre d'onglets | absentes | en trop (C10 ; §6) |

Couche globale (zone carte) : luminance R 38,3 / P 37,8 / G 33,7 ; pixels clairs (>90) 4,57 / 3,47 / 2,4 %.

### 3. Repères (px = o + u×k, u = unités SVG)
| image | k | ox | oy |
|---|---|---|---|
| R, P | 3,612 | -2,3 | 219 |
| G | 3,69 | -13,9 | 232 |
| S | 3,60 | 0 | 16 |
| C | 7,18 | -1075 | -1647 |
| Z | 7,38 | -1108 | -1688 |
| Y | 7,20 | -1080 | -1856 |

Contrôle en y (script 10) : bas et haut des ponts à ≤2 px en G et S ; en R/P décalage constant de +5 px (bout du trait de 5 unités), sans dérive. Z : bas du pont attendu 438, mesuré 438 ; C : 419 / 419.

Zones de différence #22 / présence (script 07), une disposition chacune : y 20-190 et (970,530) = bandeau et « N » re-rendus ; (410,1370) = Marne-Basse dorée avec son compte ; (760,1530) = punaise et halo remplacés par le compte ; (400,1890) = compte des Friches ; (790,1350), (1020,1380), (1030,1480), (570,1540), (320,1610), (680,1650), (470,1690), (680,1710), (280,1830), (60,1890) = tours retirées ; y 1960-2070 = légende re-rendue.

### 4. Scripts et sorties
mesures/m.py (commun), 01 à 11 (`*.py`), sortie de chacun dans le `.txt` de même nom, recadrages `z-*.png`.
Lignes non citées dans les sorties : 05 (chasses et hauteurs sur fenêtre large, polluées par les voisins ; le script s'arrête sur la dernière entrée) ; 06 CHANCELLERIE et PONT-GRIS en référence (noms sous le voile de légende) ; 01 « pont » et « parc » (points d'échantillon sur tiret ou arbre) ; 04 « contraste 1.42 » et 08 « fantôme » (tombés sur le texte de la carte, remplacés par 09) ; 11 largeur de P (points de lumière inclus).

#### 01_reperes_couleurs.txt
```
  ouvre reference-1080x2102.png (1080, 2102)
  ouvre reference-chez-vous-1080x2102.png (1080, 2102)
  ouvre reference-presence-1080x2102.png (1080, 2102)
  ouvre captures/carte-1080x2400.png (1080, 2400)
  ouvre captures/carte-1080x1920.png (1080, 1920)
  ouvre captures/chez-vous-1080x2400.png (1080, 2400)
  ouvre captures/chez-vous-1080x1920.png (1080, 1920)
reperes (k,ox,oy): {'R': (3.61, -2.3, 219.0), 'G': (3.69, -13.85, 232.0), 'S': (3.6, 0.0, 16.0), 'P': (3.61, -2.3, 219.0), 'C': (7.18, -1074.81, -1647.0), 'Z': (7.38, -1108.04, -1688.0), 'Y': (7.2, -1080.0, -1856.0)}
R pont u= 92 attendu 330.0 mesure centre 330.0 bord (322, 338)
R pont u= 208 attendu 749.0 mesure centre 749.0 bord (741, 757)
G pont u= 92 attendu 325.8 mesure centre 325.5 bord (317, 334)
G pont u= 208 attendu 754.2 mesure centre 753.5 bord (745, 762)
S pont u= 92 attendu 331.2 mesure centre 330.5 bord (322, 339)
S pont u= 208 attendu 748.8 mesure centre 748.5 bord (740, 757)
-- aplats
fleuve centre                      u=(150,262) R (28, 74, 94) | G (28, 74, 94) | dmax 0
fleuve ouest                       u=(50,262) R (22, 60, 77) | G (21, 60, 77) | dmax 1
fleuve est                         u=(260,262) R (21, 58, 75) | G (20, 57, 75) | dmax 1
mer                                u=(150,25) R (38, 57, 68) | G (38, 57, 68) | dmax 0
parc marne                         u=(130,331) R (22, 50, 31) | G (22, 50, 31) | dmax 0
parc marne2                        u=(160,330) R (22, 50, 31) | G (29, 53, 37) | dmax 7
pont                               u=(92,240) R (10, 17, 25) | G (10, 16, 24) | dmax 1
rose                               u=(272,110) R (184, 177, 152) | G (184, 177, 152) | dmax 0
avant port                         u=(60,15) R (17, 28, 35) | G (16, 28, 35) | dmax 1
-- sol dominant par quartier (mode, fenetre 22u)
LES BASSINS (nappe, neg.)    R (58, 54, 42) P (58, 54, 42) G (18, 26, 38) dmax R/G 40
QUAI-NORD                    R (26, 38, 54) P (26, 38, 54) G (26, 38, 54) dmax R/G 0
SARNES                       R (18, 30, 42) P (18, 30, 42) G (18, 30, 42) dmax R/G 0
LA COLONNE                   R (30, 38, 58) P (30, 38, 58) G (30, 38, 58) dmax R/G 0
HAUTES-MARCHES (nappe)       R (86, 78, 62) P (86, 78, 62) G (30, 38, 58) dmax R/G 56
VERRIER                      R (26, 34, 50) P (30, 38, 58) G (30, 38, 58) dmax R/G 8
SAINT-BRAND                  R (30, 38, 58) P (30, 38, 58) G (30, 38, 58) dmax R/G 0
ENTREPOTS                    R (30, 34, 42) P (30, 34, 42) G (30, 34, 42) dmax R/G 0
DEPOT-EST                    R (30, 34, 42) P (30, 34, 42) G (30, 34, 42) dmax R/G 0
TREILLIS                     R (10, 14, 22) P (10, 14, 22) G (10, 14, 22) dmax R/G 0
MARNE                        R (26, 34, 50) P (42, 42, 46) G (26, 34, 50) dmax R/G 0
VERRE                        R (30, 38, 66) P (30, 38, 66) G (30, 38, 66) dmax R/G 0
ORSEL                        R (18, 26, 38) P (22, 30, 42) G (18, 26, 38) dmax R/G 0
COMPTES                      R (30, 38, 66) P (30, 38, 66) G (30, 38, 66) dmax R/G 0
LISIERE                      R (82, 74, 58) P (78, 70, 54) G (58, 54, 58) dmax R/G 24
CHANCELLERIE                 R (18, 22, 38) P (18, 22, 38) G (18, 22, 38) dmax R/G 0
FRICHES                      R (30, 38, 54) P (30, 38, 54) G (30, 34, 54) dmax R/G 4
PONT-GRIS                    R (22, 26, 38) P (22, 26, 38) G (22, 26, 38) dmax R/G 0
```
#### 02_lisiere_contour.txt
```
  ouvre reference-1080x2102.png (1080, 2102)
  ouvre reference-chez-vous-1080x2102.png (1080, 2102)
  ouvre reference-presence-1080x2102.png (1080, 2102)
  ouvre captures/carte-1080x2400.png (1080, 2400)
  ouvre captures/carte-1080x1920.png (1080, 1920)
  ouvre captures/chez-vous-1080x2400.png (1080, 2400)
  ouvre captures/chez-vous-1080x1920.png (1080, 1920)
-- sol La Lisiere, point a point (mode 8u)
P min (6, 10, 14) max (82, 74, 58) med (68, 60, 46) R-B med 22
G min (22, 26, 34) max (70, 62, 62) med (50, 48, 52) R-B med 0
C min (10, 14, 18) max (186, 154, 86) med (68, 60, 44) R-B med 26
Z min (22, 26, 34) max (70, 62, 62) med (50, 48, 52) R-B med 0
-- contour La Lisiere (pixel le plus or sur la normale)
bord ouest y=376 ref#24 (242, 201, 106) jeu (10, 14, 20)
bord ouest y=395 ref#24 (242, 201, 107) jeu (21, 23, 26)
bord ouest y=410 ref#24 (242, 201, 107) jeu (8, 13, 20)
bord nord x=240 ref#24 (242, 201, 107) jeu (22, 21, 21)
bord nord x=265 ref#24 (206, 171, 91) jeu (20, 19, 18)
bord sud x=240 ref#24 (192, 159, 84) jeu (41, 36, 26)
pixels or-vif (242,201,107) dans la boite Lisiere u 195..300 x 345..430  C 15233  Z 4732
```
#### 03_pied_texte.txt
```
  ouvre reference-1080x2102.png (1080, 2102)
  ouvre reference-chez-vous-1080x2102.png (1080, 2102)
  ouvre reference-presence-1080x2102.png (1080, 2102)
  ouvre captures/carte-1080x2400.png (1080, 2400)
  ouvre captures/carte-1080x1920.png (1080, 1920)
  ouvre captures/chez-vous-1080x2400.png (1080, 2400)
  ouvre captures/chez-vous-1080x1920.png (1080, 1920)
R encre creme bande pied (105px au-dessus du bas de carte, x 100..980): 8395
P encre creme bande pied (105px au-dessus du bas de carte, x 100..980): 6138
G encre creme bande pied (105px au-dessus du bas de carte, x 100..980): 200
S encre creme bande pied (105px au-dessus du bas de carte, x 100..980): 80
-- ancres des 18 noms + port dans le repere 1920 (viewport y 232..1672)
LE PORT                1920:y=     74 HORS CADRE   2400:y=   291
LES BASSINS            1920:y=    277    2400:y=   500
QUAI-NORD              1920:y=    274    2400:y=   496
SARNES                 1920:y=    257    2400:y=   479
LA COLONNE             1920:y=    498    2400:y=   726
HAUTES-MARCHES         1920:y=    492    2400:y=   720
VERRIER                1920:y=    471    2400:y=   699
SAINT-BRAND            1920:y=    726    2400:y=   960
LES ENTREPÔTS          1920:y=    728    2400:y=   962
DÉPÔT-EST              1920:y=    723    2400:y=   957
LE TREILLIS            1920:y=   1174    2400:y=  1419
MARNE-BASSE            1920:y=   1192    2400:y=  1438
LE VERRE               1920:y=   1179    2400:y=  1425
ORSEL                  1920:y=   1444    2400:y=  1697
PLACE DES COMPTES      1920:y=   1452    2400:y=  1705
LA LISIÈRE             1920:y=   1431    2400:y=  1683
LA CHANCELLERIE        1920:y=   1717 HORS CADRE   2400:y=  1977
LES FRICHES            1920:y=   1718 HORS CADRE   2400:y=  1978
PONT-GRIS              1920:y=   1701 HORS CADRE   2400:y=  1960
ponts du port (haut) 1920 y= 63
bateaux 1920 y= 66
```
#### 04_hud_carte.txt
```
  ouvre reference-1080x2102.png (1080, 2102)
  ouvre reference-chez-vous-1080x2102.png (1080, 2102)
  ouvre reference-presence-1080x2102.png (1080, 2102)
  ouvre captures/carte-1080x2400.png (1080, 2400)
  ouvre captures/carte-1080x1920.png (1080, 1920)
  ouvre captures/chez-vous-1080x2400.png (1080, 2400)
  ouvre captures/chez-vous-1080x1920.png (1080, 1920)
montant (or)                 ref (50, 77, 269, 118) h=41 | jeu (49, 71, 192, 98) h=27
ARGENT (lib)                 ref (47, 42, 188, 62) h=20 | jeu (44, 27, 151, 46) h=19
JOUR (lib)                   ref (880, 42, 1026, 67) h=25 | jeu (955, 28, 1034, 49) h=21
Nuit/Aube (val)              ref (915, 77, 1033, 118) h=41 | jeu (935, 69, 1034, 99) h=30
mano val                     ref (490, 136, 589, 166) h=30 | jeu (505, 121, 576, 145) h=24
mano lib CHALEUR             ref (469, 174, 607, 192) h=18 | jeu (493, 160, 587, 175) h=15
anneau laiton                ref (443, 25, 636, 219) h=194 | jeu (420, 19, 660, 201) h=182
artefact gris sous ARGENT (boite des pixels gris (50..100) x<85): (12, 56, 77, 73)
filet or y=141 jeu: [(59, 50, 33), (170, 136, 60), (176, 141, 61), (176, 141, 61), (112, 90, 43)]  ref meme hauteur relative: [(18, 27, 39), (17, 25, 38), (16, 25, 37), (15, 23, 36), (20, 28, 40)]
losange sous la jauge (540,223): (176, 141, 61)
bas de bandeau: ref 219  jeu 232 ; fond bandeau ref (16, 24, 36) (16, 23, 36)  jeu (13, 17, 28) (13, 22, 28)
-- carte de pied
C bbox (32, 1675, 1048, 2061) w 1016 h 386 marge bas 24
Z bbox (29, 1791, 1051, 2116) w 1022 h 325 marge bas 36
Y bbox (29, 1311, 1051, 1636) w 1022 h 325 marge bas 36
titre ligne1                 ref (77, 1726, 565, 1767) h=41 | jeu (71, 1829, 558, 1870) h=41
titre ligne2                 ref (74, 1817, 200, 1845) h=28 | jeu (68, 1902, 194, 1930) h=28
desc ligne1                  ref (77, 1873, 501, 1896) h=23 | jeu (71, 1946, 495, 1970) h=24
desc ligne2                  ref (77, 1910, 605, 1941) h=31 | jeu (71, 1980, 592, 2009) h=29
ENTRER                       ref (694, 1824, 946, 1868) h=44 | jeu (717, 1917, 968, 1961) h=44
dans le district             ref (703, 1885, 951, 1916) h=31 | jeu (756, 1966, 932, 1991) h=25
-- translucidite: fond de la carte hors texte (bande entre texte et bord bas / a droite)
C fond med (11, 16, 27) p99.5 (12, 19, 31) max (13, 19, 32)
Z fond med (12, 12, 27) p99.5 (12, 12, 27) max (242, 201, 107)
Y fond med (13, 13, 28) p99.5 (26, 23, 29) max (242, 201, 107)
Y (555, 1488, 880, 1528) med (30, 29, 34) p90 (64, 61, 56) p99 (242, 201, 107)
Y (40, 1488, 190, 1540) med (17, 17, 32) p90 (234, 224, 200) p99 (234, 224, 200)
C (40, 1700, 70, 1760) med (21, 31, 49) p90 (21, 32, 50) p99 (22, 32, 50)
creme-2 contre fantome PONT-GRIS (154, 144, 122) contraste 1.42 | contre fond 8.58
pastille Chaleur: fond (56, 61, 75) bbox (13, 2095, 228, 2136) contraste blanc 10.84
```
#### 05_labels.txt
```
  ouvre reference-1080x2102.png (1080, 2102)
  ouvre reference-chez-vous-1080x2102.png (1080, 2102)
  ouvre reference-presence-1080x2102.png (1080, 2102)
  ouvre captures/carte-1080x2400.png (1080, 2400)
  ouvre captures/carte-1080x1920.png (1080, 1920)
  ouvre captures/chez-vous-1080x2400.png (1080, 2400)
  ouvre captures/chez-vous-1080x1920.png (1080, 1920)
QUAI-NORD       ref: largeur encre 226 | pourtour med (11, 13, 20) p90 (68, 69, 68) | encre p70 (204, 195, 173) | contraste/pourtour med 11.1 p90 5.5 | trous [27, 3, 9, 7, 8, 9, 9, 8, 9, 7]
QUAI-NORD       jeu: largeur encre 178 | pourtour med (44, 46, 52) p90 (80, 82, 83) | encre p70 (190, 177, 146) | contraste/pourtour med 6.4 p90 3.7 | trous [7, 6, 7, 8, 8, 7, 8, 6]
   ref: chasse totale 193px hauteur capitale(+accent) 18px
   jeu: chasse totale 178px hauteur capitale(+accent) 16px
LA COLONNE      ref: largeur encre 344 | pourtour med (10, 15, 23) p90 (64, 65, 64) | encre p70 (190, 183, 162) | contraste/pourtour med 9.6 p90 5.1 | trous [26, 20, 7, 10, 6, 4, 2, 7, 9, 9, 2, 3, 5, 15, 18]
LA COLONNE      jeu: largeur encre 352 | pourtour med (33, 40, 62) p90 (68, 73, 87) | encre p70 (185, 172, 142) | contraste/pourtour med 6.5 p90 4.0 | trous [26, 41, 2, 9, 4, 8, 2, 2, 3, 13, 3, 5, 16, 19]
   ref: chasse totale 291px hauteur capitale(+accent) 33px
   jeu: chasse totale 278px hauteur capitale(+accent) 48px
ORSEL           ref: largeur encre 237 | pourtour med (7, 12, 19) p90 (43, 43, 36) | encre p70 (164, 158, 141) | contraste/pourtour med 7.3 p90 5.3 | trous [38, 4, 2, 2, 9, 5, 10, 60]
ORSEL           jeu: largeur encre 243 | pourtour med (34, 39, 48) p90 (56, 59, 67) | encre p70 (185, 173, 146) | contraste/pourtour med 6.7 p90 5.0 | trous [38, 5, 8, 8, 5, 13, 60]
   ref: chasse totale 132px hauteur capitale(+accent) 17px
   jeu: chasse totale 192px hauteur capitale(+accent) 16px
LES BASSINS     ref: largeur encre 221 | pourtour med (11, 15, 18) p90 (63, 63, 58) | encre p70 (181, 173, 151) | contraste/pourtour med 8.6 p90 4.7 | trous [3, 2, 9, 10, 23, 8, 8, 10, 10, 9, 9]
LES BASSINS     jeu: largeur encre 195 | pourtour med (42, 45, 52) p90 (88, 86, 80) | encre p70 (188, 176, 148) | contraste/pourtour med 6.4 p90 3.4 | trous [8, 9, 20, 7, 7, 3, 4, 8, 8]
   ref: chasse totale 222px hauteur capitale(+accent) 17px
   jeu: chasse totale 193px hauteur capitale(+accent) 16px
SAINT-BRAND     ref: largeur encre 316 | pourtour med (10, 17, 25) p90 (67, 66, 66) | encre p70 (196, 187, 166) | contraste/pourtour med 9.9 p90 5.2 | trous [6, 4, 7, 8, 8, 2, 9, 9, 6, 4, 2, 2, 42, 14, 5]
SAINT-BRAND     jeu: largeur encre 325 | pourtour med (39, 44, 56) p90 (65, 68, 78) | encre p70 (187, 174, 145) | contraste/pourtour med 6.4 p90 4.4 | trous [6, 15, 3, 7, 2, 7, 3, 8, 6, 7, 9, 51, 14, 4]
   ref: chasse totale 304px hauteur capitale(+accent) 18px
   jeu: chasse totale 297px hauteur capitale(+accent) 25px
HAUTES-MARCHES  ref: largeur encre 340 | pourtour med (16, 20, 25) p90 (119, 79, 58) | encre p70 (204, 185, 162) | contraste/pourtour med 9.7 p90 3.7 | trous [6, 7, 4, 2, 10, 8, 7, 7, 7, 9, 2, 3, 10]
HAUTES-MARCHES  jeu: largeur encre 352 | pourtour med (50, 50, 47) p90 (111, 96, 60) | encre p70 (212, 179, 105) | contraste/pourtour med 6.4 p90 3.1 | trous [4, 8, 9, 9, 7, 7, 7, 6, 4, 9, 9, 4]
   ref: chasse totale 339px hauteur capitale(+accent) 35px
   jeu: chasse totale 308px hauteur capitale(+accent) 43px
MARNE-BASSE     ref: largeur encre 333 | pourtour med (9, 15, 23) p90 (42, 47, 47) | encre p70 (204, 197, 173) | contraste/pourtour med 11.1 p90 7.9 | trous [31, 7, 7, 7, 8, 10, 9, 7, 2, 4, 9, 14, 21, 3]
MARNE-BASSE     jeu: largeur encre 340 | pourtour med (38, 58, 46) p90 (56, 84, 66) | encre p70 (185, 173, 146) | contraste/pourtour med 5.5 p90 3.8 | trous [57, 6, 7, 6, 8, 3, 3, 7, 5, 34, 22, 3]
   ref: chasse totale 261px hauteur capitale(+accent) 18px
   jeu: chasse totale 306px hauteur capitale(+accent) 28px
DEPOT-EST       ref: largeur encre 84 | pourtour med (30, 34, 41) p90 (33, 35, 41) | encre p70 (204, 126, 70) | contraste/pourtour med 5.0 p90 5.0 | trous [7, 64]
DEPOT-EST       jeu: largeur encre 86 | pourtour med (30, 34, 41) p90 (47, 48, 54) | encre p70 (200, 126, 79) | contraste/pourtour med 5.0 p90 4.1 | trous [7, 65]
Traceback (most recent call last):
  File "/home/erutheone/project/mafia-builder-city-clean/Tools/juge-visuel/carte/r6-2026-12-22/mesures/05_labels.py", line 40, in <module>
    print(f'   {nm}: chasse totale {cs[-1]-cs[0]+1}px hauteur capitale(+accent) {rows[-1]-rows[0]+1}px')
                                    ~~^^^^
IndexError: list index out of range
```
#### 06_labels_taille.txt
```
  ouvre reference-1080x2102.png (1080, 2102)
  ouvre reference-chez-vous-1080x2102.png (1080, 2102)
  ouvre reference-presence-1080x2102.png (1080, 2102)
  ouvre captures/carte-1080x2400.png (1080, 2400)
  ouvre captures/carte-1080x1920.png (1080, 1920)
  ouvre captures/chez-vous-1080x2400.png (1080, 2400)
  ouvre captures/chez-vous-1080x1920.png (1080, 1920)
LES BASSINS          chasse ref 222 jeu 196 (-12%) | cap mediane ref 17 jeu 13 | composantes 10/10
QUAI-NORD            chasse ref 193 jeu 179 (-7%) | cap mediane ref 18 jeu 13 | composantes 8/8
SARNES               chasse ref 131 jeu 121 (-8%) | cap mediane ref 17 jeu 13 | composantes 6/6
LA COLONNE           chasse ref 221 jeu 192 (-13%) | cap mediane ref 17 jeu 14 | composantes 9/9
HAUTES-MARCHES       chasse ref 320 jeu 293 (-8%) | cap mediane ref 18 jeu 13 | composantes 13/14
VERRIER              chasse ref 146 jeu 161 (+10%) | cap mediane ref 17 jeu 13 | composantes 7/9
SAINT-BRAND          chasse ref 231 jeu 202 (-13%) | cap mediane ref 18 jeu 13 | composantes 10/10
LES ENTREPÔTS        chasse ref 235 jeu 258 (+10%) | cap mediane ref 18 jeu 13 | composantes 10/12
DÉPÔT-EST            chasse ref 186 jeu 161 (-13%) | cap mediane ref 18 jeu 13 | composantes 8/8
LE TREILLIS          chasse ref 213 jeu 196 (-8%) | cap mediane ref 17 jeu 13 | composantes 10/10
MARNE-BASSE          chasse ref 245 jeu 204 (-17%) | cap mediane ref 17 jeu 13 | composantes 10/10
LE VERRE             chasse ref 165 jeu 152 (-8%) | cap mediane ref 18 jeu 13 | composantes 7/7
ORSEL                chasse ref 108 jeu 93 (-14%) | cap mediane ref 17 jeu 14 | composantes 5/5
PLACE DES COMPTES    chasse ref 369 jeu 329 (-11%) | cap mediane ref 18 jeu 13 | composantes 12/15
LA CHANCELLERIE      chasse ref 41 jeu 288 (+602%) | cap mediane ref 20 jeu 13 | composantes 2/14
LES FRICHES          chasse ref 225 jeu 209 (-7%) | cap mediane ref 17 jeu 13 | composantes 10/10
PONT-GRIS            chasse ref 62 jeu 157 (+153%) | cap mediane ref 17 jeu 14 | composantes 3/8
```
#### 07_tours_hud.txt
```
  ouvre reference-1080x2102.png (1080, 2102)
  ouvre reference-chez-vous-1080x2102.png (1080, 2102)
  ouvre reference-presence-1080x2102.png (1080, 2102)
  ouvre captures/carte-1080x2400.png (1080, 2400)
  ouvre captures/carte-1080x1920.png (1080, 1920)
  ouvre captures/chez-vous-1080x2400.png (1080, 2400)
  ouvre captures/chez-vous-1080x1920.png (1080, 1920)
cadre 22: 15 tours dans la source, 8 dans la zone visible ; avec contour pale ref=5 jeu=1
   pixels pales par tour ref [0, 0, 0, 150, 159, 143, 86, 164] jeu [0, 0, 0, 10, 2, 8, 16, 15]
cadre 24: 15 tours dans la source, 8 dans la zone visible ; avec contour pale ref=5 jeu=4
   pixels pales par tour ref [0, 0, 0, 517, 438, 404, 336, 333] jeu [0, 0, 0, 16, 0, 29, 60, 44]
diff ref22/presence zone (1060, 20, 1080, 60)
diff ref22/presence zone (50, 40, 130, 60)
diff ref22/presence zone (140, 40, 190, 60)
diff ref22/presence zone (880, 40, 940, 70)
diff ref22/presence zone (950, 40, 970, 60)
diff ref22/presence zone (990, 40, 1030, 60)
diff ref22/presence zone (490, 140, 610, 190)
diff ref22/presence zone (470, 170, 480, 180)
diff ref22/presence zone (970, 530, 990, 550)
diff ref22/presence zone (790, 1350, 860, 1420)
diff ref22/presence zone (410, 1370, 690, 1430)
diff ref22/presence zone (1020, 1380, 1070, 1430)
diff ref22/presence zone (1030, 1480, 1050, 1490)
diff ref22/presence zone (760, 1530, 1050, 1730)
diff ref22/presence zone (570, 1540, 620, 1590)
diff ref22/presence zone (320, 1610, 360, 1670)
diff ref22/presence zone (680, 1650, 730, 1700)
diff ref22/presence zone (470, 1690, 520, 1750)
diff ref22/presence zone (680, 1710, 730, 1760)
diff ref22/presence zone (280, 1830, 350, 1880)
diff ref22/presence zone (60, 1890, 100, 1930)
diff ref22/presence zone (400, 1890, 650, 1990)
diff ref22/presence zone (110, 1960, 260, 1990)
diff ref22/presence zone (270, 1960, 310, 1980)
diff ref22/presence zone (320, 1960, 380, 1990)
diff ref22/presence zone (640, 1960, 690, 1980)
diff ref22/presence zone (700, 1960, 770, 1990)
diff ref22/presence zone (780, 1960, 940, 1990)
diff ref22/presence zone (100, 2010, 130, 2050)
diff ref22/presence zone (160, 2010, 270, 2040)
diff ref22/presence zone (380, 2010, 560, 2040)
diff ref22/presence zone (570, 2010, 710, 2040)
diff ref22/presence zone (780, 2010, 920, 2040)
diff ref22/presence zone (280, 2020, 370, 2070)
diff ref22/presence zone (720, 2020, 770, 2040)
R luma moy carte 38.3 part claire >90 4.57 %
G luma moy carte 33.7 part claire >90 2.4 %
P luma moy carte 37.8 part claire >90 3.47 %
```
#### 08_divers.txt
```
  ouvre reference-1080x2102.png (1080, 2102)
  ouvre reference-chez-vous-1080x2102.png (1080, 2102)
  ouvre reference-presence-1080x2102.png (1080, 2102)
  ouvre captures/carte-1080x2400.png (1080, 2400)
  ouvre captures/carte-1080x1920.png (1080, 1920)
  ouvre captures/chez-vous-1080x2400.png (1080, 2400)
  ouvre captures/chez-vous-1080x1920.png (1080, 1920)
LE THRENNY ref (403, 1127, 671, 1147, 'w', 268, 'h', 20) jeu (418, 1163, 654, 1181, 'w', 236, 'h', 18)
LE PORT ref (764, 258, 930, 277, 'w', 166, 'h', 19) jeu (776, 274, 930, 291, 'w', 154, 'h', 17)
avenue or (spine) R (164, 139, 84)
avenue or (spine) G (136, 119, 80)
fond carte haut: ref (14, 22, 36)  jeu (12, 13, 28)
jeu1920 (520, 1484, 665, 1530) fond (15, 15, 30) fantome p97 (185, 173, 146) ecart de luma 148 | creme-2 contre fantome 1.0 contre fond 8.54
jeu2400 (510, 1970, 665, 2010) fond (13, 13, 28) fantome p97 (185, 173, 146) ecart de luma 150 | creme-2 contre fantome 1.0 contre fond 8.66
ref (580, 1910, 635, 2040) fond (12, 19, 32) fantome p97 (82, 81, 79) ecart de luma 60 | creme-2 contre fantome 3.57 contre fond 8.37
pastille Chaleur: largeur/hauteur (13, 2095, 228, 2136, 'w', 215, 'h', 41)
```
#### 09_fantome.txt
```
  ouvre reference-1080x2102.png (1080, 2102)
  ouvre reference-chez-vous-1080x2102.png (1080, 2102)
  ouvre reference-presence-1080x2102.png (1080, 2102)
  ouvre captures/carte-1080x2400.png (1080, 2400)
  ouvre captures/carte-1080x1920.png (1080, 1920)
  ouvre captures/chez-vous-1080x2400.png (1080, 2400)
  ouvre captures/chez-vous-1080x1920.png (1080, 1920)
jeu1920 fenetre (600, 1470, 668, 1512) fond (17, 18, 31) trait fantome p93 (61, 57, 54) ecart luma 35 | creme-2 (185,173,146) contre fantome 5.15 contre fond 8.37
ref, zone sans texte: med (10, 16, 28) max (12, 19, 32) ecart luma 3
```
#### 10_controles.txt
```
  ouvre reference-1080x2102.png (1080, 2102)
  ouvre reference-chez-vous-1080x2102.png (1080, 2102)
  ouvre reference-presence-1080x2102.png (1080, 2102)
  ouvre captures/carte-1080x2400.png (1080, 2400)
  ouvre captures/carte-1080x1920.png (1080, 1920)
  ouvre captures/chez-vous-1080x2400.png (1080, 2400)
  ouvre captures/chez-vous-1080x1920.png (1080, 1920)
tours 22, pixels pales R [0, 0, 0, 84, 63, 80, 79, 118, 59, 103, 0, 0, 24, 21, 0]
tours 22, pixels pales P [0, 0, 0, 0, 0, 4, 40, 15, 0, 14, 0, 0, 0, 0, 0]
tours 22, pixels pales G [0, 0, 0, 10, 2, 8, 16, 18, 20, 15, 0, 0, 0, 0, 0]
R pont 92 haut attendu 1008 mesure 1014 | bas attendu 1255 mesure 1260
R pont 208 haut attendu 1044 mesure 1049 | bas attendu 1252 mesure 1257
P pont 92 haut attendu 1008 mesure 1014 | bas attendu 1255 mesure 1260
P pont 208 haut attendu 1044 mesure 1049 | bas attendu 1252 mesure 1257
G pont 92 haut attendu 1044 mesure 1044 | bas attendu 1298 mesure 1296
G pont 208 haut attendu 1080 mesure 1081 | bas attendu 1295 mesure 1294
S pont 92 haut attendu 808 mesure 808 | bas attendu 1055 mesure 1054
S pont 208 haut attendu 843 mesure 843 | bas attendu 1052 mesure 1051
C pont 208 centre x attendu 418.0 mesure 416.5 largeur 32 | bas attendu 419 mesure 419
Z pont 208 centre x attendu 414.5 mesure 428.0 largeur 31 | bas attendu 438 mesure 438
Y pont 208 centre x attendu 417.6 mesure None largeur [] | bas attendu 217 mesure []
```
#### 11_compte.txt
```
  ouvre reference-1080x2102.png (1080, 2102)
  ouvre reference-chez-vous-1080x2102.png (1080, 2102)
  ouvre reference-presence-1080x2102.png (1080, 2102)
  ouvre captures/carte-1080x2400.png (1080, 2400)
  ouvre captures/carte-1080x1920.png (1080, 1920)
  ouvre captures/chez-vous-1080x2400.png (1080, 2400)
  ouvre captures/chez-vous-1080x1920.png (1080, 1920)
P ligne y 188 207 hauteur 20 largeur 216 encre med (192, 157, 83) sous la ligne med (6, 10, 15)
P ligne y 222 233 hauteur 12 largeur 237 encre med (201, 157, 79) sous la ligne med (10, 15, 19)
G ligne y 198 215 hauteur 18 largeur 187 encre med (224, 186, 97) sous la ligne med (72, 62, 47)
G ligne y 227 238 hauteur 12 largeur 147 encre med (236, 196, 102) sous la ligne med (64, 57, 53)
```
