# Juge visuel ⊥ — ⑱ Menu « Plus » — r2 — 22/12

## Verdict : NON APPROUVÉ
La capture montre une grille de boutons sombres. Le bureau du patron de la maquette (lampe, plaque, sous-main, objets en papier) n'y est pas.

Classes : A = BLOQUANT, B = MAJEUR, C = MINEUR. Compte : 10 A, 3 B, 6 C.

## Témoin : bon écran, autre composition
L'onglet PLUS porte le trait actif (176,141,61) sur les deux captures. Le bois du haut vaut (88,45,21) contre (89,45,22) en référence, et le fond du bureau, hors sous-main, (43,18,12) identique. Le fond est donc celui du bureau : le « tout diffère » ne vient pas de l'instrument. (scripts 01, 04)

## Contrôle positif
| grandeur | réf | jeu |
|---|---|---|
| largeur / échelle | 1080 (×3,6) | 1080 |
| couleur du bois en tête | (89,45,22) | (88,45,21) |
| fond du bureau | (43,18,12) | (43,18,12) aux deux résolutions |
| contraste d'un titre de section | 4,49 | 4,51 (sur bois), 5,63 (sur cuir) |

Moins de 10 grandeurs : presque aucune partie de la maquette n'a d'homologue en jeu.

## 0. L'écran selon la maquette
But : aller vers les autres écrans et voir ce qui attend. Ordre de lecture : lampe verte et plaque laiton, puis les objets crème à traiter (compteurs, alerte cerclée d'or), puis La ville et Le coffre. Zones : bureau, plaque, sous-main, 3 sections, 9 objets. Identité : lampe de banquier, laiton, cuir bordé, papiers crème avec picto rond et serif.

## 4. Lecture globale
Non, l'écran ne se lit pas comme la maquette. L'œil ne trouve ni titre ni décor, mais un vide puis un mur de 21 boutons identiques sans hiérarchie. La part de crème passe de 52,7 % à 1,0 % et la luminance moyenne du corps de 0,404 à 0,018. Trois écarts de tête : les papiers devenus boutons sombres, la disparition de la lampe et de la plaque, et 9 objets sur une colonne devenus 21 boutons sur deux.

## 3. Écarts
| # | partie | classe | réf | jeu | script | note |
|---|---|---|---|---|---|---|
| A1 | matière des objets | A | papier crème (227,215,180) | aplat marine (16,21,33) | 01, 03 | crème 52,7 % → 1,0 % |
| A2 | lampe de banquier | A | 15 967 px vert | 0 | 04 | absente |
| A3 | plaque « Le Bureau — tout le reste » | A | 24 249 px laiton (compteurs compris) | 0 ; bande vide de 172 px (1920) et 229 px (2400) | 04 | l'écran n'a pas de titre |
| A4 | sous-main (cadre double, dégradé) | A | 31 842 px bord (107,42,32) ; (62,25,21) → (35,14,11) | 0 px ; uni (43,18,12) | 01, 04 | |
| A5 | pictos ronds | A | un par objet (9) ; encre 23 204 px | aucun | 04, image | les px d'encre résiduels en jeu sont des fonds proches |
| A6 | sous-titres | A | un sur 8 objets (« Aide » n'en a pas) ; encre h 28, CR 6,37 | aucun | 02, image | dont des textes fixes (« par district », « six précincts »), indépendants des données |
| A7 | noms des objets | A | serif gras, casse normale, encre h 30 | sans, capitales, h 17 | 02 | -43 % ; la famille seule relèverait de l'arbitrage, pas la taille ni la casse |
| A8 | composition | A | 9 objets, 3 sections, 1 colonne de 943 px, h 130 | 21 boutons, 5 sections, 2 colonnes de 496 px (pleine largeur 1010), h 65 | 04, 05 | « Ce qui vous attend / La ville / Le coffre » devient « Vos journées / Vos affaires / Ce qui se dit / Ce qui vous guette / Vous » |
| A9 | entrées de la maquette | A | « Le zinc — les inconnus », « Aide · À propos » | aucun libellé correspondant | image | déduit des libellés, navigation non testée ; « coffre-fort » n'a pas non plus de libellé (peut-être « Les réglages ») |
| A10 | texte des noms | A | « Le registre du matin », « La planche d'ordres », « Les télégrammes », « La chaufferie », « Les commissariats » | « La revue du jour », « Les ordres du soir », « Ce que vous avez confié », « La semaine », « Le commissariat » (singulier) ; seul « Les inspections » est repris à l'identique | image | appariement par position et sens, déduit ; arbitrage si vocabulaire décidé |
| B1 | chevrons › | B | 4 102 px rouge (147,64,44), texte d'alerte compris | 0 | 04 | l'affordance disparaît |
| B2 | liseré haut du bureau | B | 22 px (122,74,34) | absent, (5,8,15) juste au-dessus du bois | 01 | |
| B3 | 2400 : vide bas | B | menu rempli jusqu'en bas | 463 px de fond nu sous le dernier bouton (43 % de la largeur) | 04 | s'ajoute aux 229 px du haut |
| C1 | hauteur du bois | C | 65 px | 48 px | 04 | |
| C2 | or des titres de section | C | (158,127,79) | (176,141,61) | 02 | |
| C3 | retrait des titres de section | C | x=77 | x=38 | 02 | 3,6 % de la largeur |
| C4 | interligne | C | 17 à 18 px | 11 px | 04 | |
| C6 | hauteur des titres de section | C | 19 px (« La ville ») | 15 px (« Vous »), 17 px (« Ce qui se dit ») | 02 | |
| C5 | lumière de la lampe | C | droite (97,60,32), gauche (77,39,19) | (84,42,20) des deux côtés | 01 | |

### ASSUMÉ (rendu à vérifier, hors compte)
- Bandeau commun : valeurs différentes (compte neuf). Propreté à signaler au lot chrome : un trait gris bouclé (x 12-76, y 57-73, estimé à l'œil) passe sous « ARGENT » et touche le montant ; une bande noire pure occupe y 143-231, avec un losange isolé dessous.
- Ronds d'onglets vides : quatre ronds identiques (28,37,52), rendus proprement, trait actif sous PLUS.
- Compteurs laiton 3/5/2 : absents, possible avec un compte neuf.

### ARBITRAGE
- 21 destinations contre 9 : si la liste élargie est une décision produit, elle n'est pas dans le dossier. A1 à A7 et B restent vrais quel que soit le nombre d'entrées.
- `ecran-canon.png` est présent dans le dossier mais non déclaré : il n'a pas servi de référence.

## 5. Autres résolutions
- 1920 : rien de coupé, les 21 boutons tiennent, 40 px sous le dernier.
- 2400 : même composition, décalée de 57 px ; rien de coupé ; vides de 229 px en haut et 463 px en bas (B3).

## 6. Non vérifié
- Liseré d'or et texte rouge de « La chaufferie » (semaine annoncée), et compteurs : capturer un compte au jour 26 avec semaine en `warning`.
- Rotation de ±0,3° et ombres portées des papiers : absentes à l'œil, non mesurées.
- Défilement, gestes, destinations réelles des boutons : captures fixes.
- Barre d'onglets : hors du cadre comparé, non comparée à la maquette.

## Annexes
### 1. Inventaire de la référence (px)
| partie | bbox | remplissage / bord | texte, relations |
|---|---|---|---|
| bandeau | y 0-263 | sombre | chrome, hors compte |
| liseré + bois | y 263-349 | (122,74,34) puis dégradé (89,45,22) → (58,28,14) | 22 + 65 px |
| lampe (estimée à l'œil) | 688-998 x 118-340 | abat-jour vert, liseré et pied dorés | sur le bandeau et le bois |
| plaque (estimée à l'œil) | 95-985 x 327-412 | laiton, bord brun | serif gras, capitales espacées, centrée |
| sous-main (estimé à l'œil) | 32-1048 x 441-2068 | (62,25,21) → (35,14,11), double bord | contient sections et objets |
| titres de section | x 77 | or (158,127,79), h 19 | 3 |
| objets | x 69-1011 ; y 548, 696, 843, 991, 1234, 1381, 1529, 1748, 1896 | crème (227,215,180), ombre | h 130 (154 pour la chaufferie), écart 17-18 |
| picto, nom, sous-titre, compteur, chevron | dans l'objet | rond bordé ; serif ; laiton ; rouge | noms h 30 (43,29,14) CR 12,21 ; sous-titres h 28 CR 6,37 |

### 2. Inventaire de la capture 1920 (px ; en 2400, menu +57 px)
| partie | bbox | remplissage / bord | texte, relations |
|---|---|---|---|
| bandeau | y 0-232 | sombre, bande noire y 143-231 | chrome, hors compte |
| vide | y 232-405 | (8,13,23) → (5,8,15) | rien |
| bois | y 405-453 | (88,45,21) → (43,18,12) | 48 px, sans liseré |
| fond | y 453-1672 | uni (43,18,12) | sans cadre |
| titres de section | x 38 ; y 427, 647, 941, 1158, 1375 | or (176,141,61), h 15-20 (accents compris) | 5 |
| boutons | y 470-1631, 12 rangées | aplat (16,21,33), arrondi, sans bord visible | h 65, écart 11 ; libellés h 17, CR 13,89 |
| onglets | sous y 1672 | quatre ronds (28,37,52), trait (176,141,61) | libellés h 18, CR 8,44 |

### 3. Couche globale (corps, script 03)
| image | luminance moyenne | palette dominante | crème |
|---|---|---|---|
| référence | 0,404 | (45,18,14) 20 %, (230,218,184) 18 %, puis quatre tons à 12 % (deux crèmes, un brun, un beige) | 52,7 % |
| 1920 | 0,018 | (16,21,33) 48 %, (43,18,12) 34 %, (7,11,19) 12 % | 1,0 % |
| 2400 | 0,016 | (43,18,12) 47 %, (16,21,33) 36 %, (7,11,19) 12 % | 0,8 % |

### 4. Repères et scripts
Même échelle horizontale (1080 px = 300 CSS), alignement vertical par parties. Scripts : `mesures/01` à `06`, sorties dans `mesures/sorties.txt`. Le compte des boutons (21) vient du script 06 ; le « 22 » du script 05 compte un doublon.
