# Juge visuel ⊥ — ③ La Carte de Brennar — r8 — 2026-12-22

## Verdict : NON APPROUVÉ
Aucun A. Trois B : cerne des noms, tours claires des quartiers absentes, trame des rues de La Lisière effacée.
Classes : A = BLOQUANT, B = MAJEUR, C = MINEUR (dossier). ASSUMÉ et ARBITRAGE ne comptent pas.

## Contrôle positif — ce que l'instrument trouve ÉGAL
- Recalage 2400 ville et zoom : même échelle s = 1,0225 (d = -12,+8 ; -26,+8). 1920 ville : s = 0,7675 (d = 126,64). Résidus 9,98 / 15,57 / 9,33 niveaux, état et noms compris (fit.py).
- Aplats ville, delta RGB (fills.py) : fleuve (0,0,0) et (-1,0,0) ; pont (0,0,0) ; blocs Entrepôts, Saint-Brand, Verre, Colonne, Quai-Nord, parc (0,0,0) ; Friches (-1,0,0) ; Orsel (2,2,1) ; mer (3,5,5).
- Contour or de La Lisière (état 2) : épaisseur 14-15 px pour 15 ; centre à 0-1 px du prédit (haut) ; bord gauche 378/362/349/346 px = prédit (contour.py).
- LE PORT : contraste 3,26 (réf) / 3,06 (jeu), encre à moins de 6/255 (autres2.py).
- Fond du tampon ENTRER (32,37,42) / (30,29,34).
- Luminance moyenne de la bande du fleuve 0,0320 / 0,0320.
- Témoin négatif : nappes Bassins et Hautes-Marches détectées (-34 et -51 en rouge).

## 0. L'écran, tel que la maquette le dit
Temps 0 écrit d'après la référence ; les captures avaient été ouvertes avant, l'ordre du mandat n'est donc pas garanti.
But : lire la ville, repérer chez soi, l'approcher. Ordre : écussons/repère or, noms des quartiers, fleuve. En état 2 : La Lisière cerclée d'or, puis la plaque, puis ENTRER.
Zones : bandeau, ville (port, rive nord, Threnny, rive sud), pied ou plaque.
Identité : ville de nuit à trames différentes par quartier, noms crème fortement cernés, lumières or/froides et tours claires, fleuve sarcelle, or pour « chez vous ».

## 4. Lecture globale
La ville est la même : géométrie superposable, aplats égaux au niveau près, fleuve, ponts, parcs et contour or fidèles.
Le but et l'ordre de lecture tiennent. Ce qui se perçoit :
1. Les noms n'ont presque plus de cerne : ils s'enfoncent dans la trame, les lumières traversent les lettres.
2. Le Verre, la Place des Comptes et la Chancellerie ont perdu leurs tours claires : quartiers plus plats, surtout au zoom.
3. Chez vous, la trame des rues ne se détache plus des blocs : aplat brun-gris au lieu d'un quartier bâti.
En état 2, médaillons et repère « vous êtes ici » manquent. Classés ASSUMÉS (voir A1), décision à confirmer.

## 3. Écarts
| # | partie | classe | réf | jeu | delta | script | note |
|---|---|---|---|---|---|---|---|
| B1 | noms de quartiers, 2 états, 2 tailles | MAJEUR | anneau 2-4 px quasi noir : 74-98 % ; médiane (8-15,13-23,20-28) | 9-29 % ; (17-30,25-50,31-64) | -55 à -88 pts ; CR 10,8-11,2 -> 6,3-7,9 | labels.py, zoomlab.py | maquette : contour #080d14 de 2,4 px CSS sous le texte. Plancher 4,5 tenu. Vu aussi sur Marne « mien » (réf présence) |
| B2 | tours claires (.q .tour) Verre, Comptes, Chancellerie | MAJEUR | rectangles lumineux à halo, 80-214 px clairs par fenêtre 40x40 | absents (0-53 px, lumières rondes seulement) | élément absent, 2 états | tours.py | décor de la trame, pas la couche d'état listée au dossier. Réserve : reference-presence (plus récente) ne les montre pas non plus ; si elle fait foi pour le décor, à reclasser ARBITRAGE |
| B3 | La Lisière « chez vous », trame | MAJEUR | rues (48,46,35), blocs (74,66,50), CR 1,37 (zoom : 1,41) | rues (68,57,34), blocs (73,65,57), CR 1,13 (zoom : 1,15) | rues +20,+11,-1 ; blocs -1,-1,+7 | lis.py | classe de cause probable : mélange ou ordre de la lueur sur les rues. Cas limite B/C : net côte à côte, matière de l'élément héros |
| C1 | encre des noms crème | MINEUR | (204,195,174) | (185,173,146) | -19,-22,-28 | labels.py | tous les noms |
| C2 | lueur du contour or (état 2) | MINEUR | à 30 px au-dessus : (47,53,66) | (28,38,63) | halo plus court | contour.py | présent |
| C3 | plaque : hauteur et interligne | MINEUR | y 1675-2060 (385), pas 41 px | 1757-2115 (358), pas 35-37 | -27 px (-7 %) ; interligne -12 % | card.py | titre identique (h 41) |
| C4 | plaque : fond | MINEUR | dégradé (18,27,42) -> (10,15,26) | aplat (13,13,28) | jusqu'à -5,-14,-14 | card.py | bleu nuit devient violet-noir |
| C5 | tampon ENTRER | MINEUR | 367x187 ; ENTRER -> sous-titre 59 px | 346x197 ; 49 px | -6 % / +5 % ; -17 % | card.py | lisible |
| C6 | bouton « Chaleur » (forme) | MINEUR | pas d'homologue ; langage de l'écran : navy, filet or, serif | x 16-297, h 76 ; gris-bleu (56,61,75), sans filet, sans serif blanc ; CR 10,8 | hauteur env. 25 dp à 360 dp de large | autres.py, autres2.py | sous les 48 dp usuels pour le toucher (hors maquette). Ne couvre aucun nom |
| A1 | état 2 : 4 médaillons de bâtiment, repère + disque « vous êtes ici » | ASSUMÉ | présents (cadre #24) | absents ; « 5 BÂTIMENTS » à la place | - | visuel | appui : dossier, réf présence « ruling user 24/09 : présence et nombre, sans icône ». Aucune maquette post-ruling de l'état 2 |
| A2 | bandeau haut (y compris trait parasite à gauche de « 10 000 € ») | ASSUMÉ | | | | | chrome commun. Le trait gris est visible sur les 4 captures : rendu non propre, à passer au lot du bandeau |
| A3 | légende de pied | ASSUMÉ | 2 lignes italiques | absente | | | place gardée ; voir non vérifié n° 3 |
| A4 | bandes latérales 16:9 | ASSUMÉ | | 2 x 125 px, (13,22,28) uni | | autres.py | propres |
| A5 | noms et nombres de bâtiments | ASSUMÉ | 4 / 2 / 1 | 5 | | | rendu propre |
| R1 | écussons, drapeau, nappes Bassins/Hautes-Marches, « précinct 6 » | ARBITRAGE | présents | absents | | fills.py | donnée du compte ; aucun trou ni repli |
| R2 | polices (Noto / DejaVu) | ARBITRAGE | | | | | hauteurs égales (±1-2 px) |
| R3 | LE PORT sous 4,5:1 | ARBITRAGE | 3,26 | 3,06 | égal | autres2.py | vient de la maquette |
| R4 | barre d'onglets à 4 disques vides | ARBITRAGE (hors référence) | pas de barre | EMPIRE/FAMILLE/FILIÈRE/PLUS, disques sans icône | | visuel | absente de la liste des assumés ; aucune référence pour la juger. À trancher hors de ce tour |

Positions des noms : environ 8 px plus bas que prédit (0,7 % de la largeur) : ÉGAL sous la tolérance de 1,5 %.

## 5. Autres résolutions
- 1920 ville : ville entière, rien de coupé, ordre gardé. B1, B2, B3 persistent ; B1 pèse davantage (noms à 0,75 de la taille). Le bouton Chaleur chevauche bande et carte (x 16-297 contre carte à x >= 125) sans couvrir de nom : compris dans C6.
- 1920 zoom : La Lisière entière et au-dessus de la plaque ; plaque et onglets sans recouvrement ; « PLACE » coupé au bord gauche par le cadrage (la référence coupe de même des noms voisins). Contour droit au ras du bord. B1, B2, B3 et C persistent.

## 6. Non vérifié
1. État 2 après le ruling du 24/09 : aucune maquette. Une planche « chez vous » post-ruling trancherait A1.
2. Tours : savoir si leur retrait dans la maquette présence est voulu (atelier/user) trancherait B2.
3. Légende de pied future : transposée, sa 2e ligne tomberait vers y = 2080 à 2400, sur le bouton Chaleur (y 2062-2137). À vérifier quand le texte sera servi.
4. Facettes du contour or (segments droits visibles à l'agrandissement) : estimé à l'oeil ; le centre mesuré est à 0-1 px.
5. Taille des points lumineux (liserés dans la carte des écarts) : non mesurée.
6. Ombre portée de la plaque, animations, état « chaleur masquée » du bouton : non capturés ou non mesurés.
7. Zone tactile réelle du bouton : seule la forme dessinée est mesurée.

## Annexes

### 1-2. Inventaire (référence -> capture ; px des images 1080 de large, % = px/10,8)
| id | partie | réf (bbox, couleur) | jeu 2400 | état |
|---|---|---|---|---|
| P1 | bandeau + manomètre | y 0-219 | y 0-232 | ASSUMÉ |
| P2 | mer, 3 pylônes, 2 bateaux, LE PORT | y 219-380 ; (28,41,49) | y 232-400 ; (31,46,54) | ÉGAL |
| P3 | 18 quartiers (aplats, rues, bords) | voir contrôle positif | idem | ÉGAL sauf B3 |
| P4 | 18 noms | crème (204,195,174), cernés | (185,173,146), sans cerne net | B1, C1 |
| P5 | tours claires | Verre, Comptes, Chancellerie | absentes | B2 |
| P6 | Threnny + nom + 2 ponts | (28,74,94) ; (58,74,99) | (28,74,94) ; (58,74,99) | ÉGAL |
| P7 | avenue or, rose N, 3 parcs | parc (22,50,31) | (22,50,31) | ÉGAL |
| P8 | présence (nom or + nombre) | style réf présence | La Lisière, « 5 BÂTIMENTS » | ÉGAL (style) |
| P9 | couche d'état | écussons, nappes, drapeau | absente | ARBITRAGE |
| P10 | contour or + lueur (état 2) | 15 px (242,201,107) | 15 px | ÉGAL, C2 |
| P11 | plaque + titre + corps + tampon | x 32-1047, y 1675-2060 | x 29-1050, y 1757-2115 | C3-C5 |
| P12 | bouton Chaleur | - | 16-297 x 2062-2137 | C6 |
| P13 | barre d'onglets | - | y 2152-2400 | R4 |
| P14 | pied italique | y 1950-2045 | absent | ASSUMÉ |

Couche globale : hors couche d'état, noms et tours, la palette et la luminance sont celles de la référence (aplats égaux ci-dessus). Rythme vertical identique après recalage.

### 3. Repères
jeu = s * réf + d ; voir contrôle positif. Carte : y 219-2085 (réf), 232-2152 (jeu 2400).

### 4. Scripts (mesures/, sorties reproductibles ; chacun imprime la taille des images)
lib.py, fit.py, labels.py, zoomlab.py, fills.py, lis.py, contour.py, card.py, tours.py, autres.py, autres2.py, diff.py, crops.py, crops2.py.
La fenêtre « zoom REF » (620,1240) de lis.py tombe sous le disque or : écartée. « bloc comptes » de fills.py tombe sur le cerne d'un nom : écarté. La boîte du bouton vient de autres2.py (celle de autres.py déborde).
