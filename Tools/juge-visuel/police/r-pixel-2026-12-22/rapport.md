# Juge visuel ⊥ — police (⑮, ⑰) — r-pixel — 2026-12-22

Classes : A = l'écran ne se lit pas (bloquant), B = perçu par un joueur (majeur), C = pixel ou nuance. Échelle 1,00 (1080 px = 300 CSS). Scripts : `mesures/m.py` (→ `sortie.txt`), `mesures/m2.py` (→ `sortie2.txt`). Colonne « source » : m, m2, ou œil (estimé à l'œil). Sources : voir `dossier.md`.

| écran | verdict | A | B | C |
|---|---|---|---|---|
| ⑮ Les inspections | **NON APPROUVÉ** | 2 | 10 | 13 |
| ⑰ Le commissariat | **NON APPROUVÉ** (état garni non capturé) | 1 | 4 | 4 |

---

# ⑮ Les inspections

## Contrôle positif (ÉGAL)
1. Papier du listing (233,230,216) = (233,230,216).
2. Couleur des perforations (201,198,184) / (201,198,185).
3. Échelle : filet épais 944 / 938 px (−0,6 %).
4. 18 quartiers, mêmes noms, même ordre (lu à l'œil).
5. Pied « 18 DISTRICTS · TOUT OU RIEN… » : même texte, centré, 2 lignes.
6. Titre « BPD · REGISTRE DE DISPATCH » : contraste 11,8 / 11,5.
7. Noms : contraste 10,7 / 11,5. « VIDE » : 11,7 / 11,5, capitale 17 / 18 px.
8. Capitale des en-têtes de colonnes 16 / 18 px, contraste 4,47 / 4,42.
9. Titre du dépôt : capitale 31 / 31 px.
10. Avertissement du dépôt : encre (90,70,41) / (90,71,42), contraste 5,58 / 5,46.
11. Liège en plein, à y=1650 : (110,82,42) = (110,82,42).

## L'écran selon la maquette
Lire la file de la police, quartier par quartier. Ordre : en-tête de registre daté, puis le listing bandé, puis le pied « tout ou rien ». Identité : papier à bandes perforé, bandes vertes alternées, machine à écrire, filets noirs, panneau ancré en bas sous la ville. #33 ajoute une fiche épinglée « LE COUP FOURRÉ » avec un tampon.

## Lecture globale
On reconnaît une feuille perforée et un tableau, mais pas un listing d'imprimante : ni bandes ni mono, des rangs tassés dans le tiers haut, quatre quartiers illisibles et une colonne perdue. Le dépôt est devenu un encart centré générique, sans titre de scène ni épingle. Têtes : (1) noms tronqués et colonne N absente, (2) bandes et police machine absentes, (3) composition tassée en haut avec 27 % de liège nu.

## Écarts
| id | classe | dépend des données | écart | mesure | source |
|---|---|---|---|---|---|
| ⑮-A1 | A | non | 4 noms sur 18 tronqués : « HAUTES-MA… », « LES ENTREP… », « PLACE DES … », « LA CHANCEL… » | encre « HAUTES-MA… » x 121→315, colonne CHARGE à x 345 ; réf : noms entiers ; capitale 21 contre 17 px (+24 %) | m, œil (noms) |
| ⑮-A2 | A | non | Colonne « N » (compte) absente ; un « − » vert apparaît dans la marge à gauche du nom | en-tête N absent ; trait 19×3 px (22,91,69) à x=78 | m, œil |
| ⑮-B1 | B | non | Bandes vertes alternées absentes | réf (207,224,205) un rang sur deux ; jeu (233,230,216) partout | m |
| ⑮-B2 | B | non | Police machine (chasse fixe) remplacée par une sans proportionnelle (listing, dépôt), avertissement italique devenu droit (la CSS de la maquette nomme « DejaVu Sans Mono » en repli) | `zoom-listing-haut.png`. Compté ; redevient arbitrage si aucune mono ne peut être embarquée | œil (zoom) |
| ⑮-B3 | B | non (seule la valeur) | Date et heure (« 12H · JOUR 26 ») absentes de l'en-tête | réf encre x 712→1030 ; jeu : aucune encre à droite | m2 |
| ⑮-B4 | B | non | Perforations : pointillé de marge absent, pastilles doublées et rognées | réf : 1 pastille x 19-36 + pointillé x 50-52 ; jeu : pastille 8-24 + demi 27-31, aucun pointillé | m2 |
| ⑮-B5 | B | pas rangs : non ; hauteur : en partie | Listing tassé et ancré en haut ; liège nu dessous | forme : rang simple 57 → 37 px (−35 %) ; hauteur papier 1691 → 896 px (les rangs à origines de la maquette, 93-137 px, sont des données) ; dépôt→dock 650 px (27 %) à 2400, 178 px (9 %) à 1920 | m, m2 |
| ⑮-B6 | B | non | Scène de ville au-dessus du panneau absente (bande de liège à la place) | réf : ville jusqu'à y=401 (dépend de la hauteur du listing) ; jeu : papier dès y=269, liège de 240 à 269 | m2, œil |
| ⑮-B7 | B | non | En-tête « LE COUP FOURRÉ · on leur donne un os à ronger » absent | réf #33 ; jeu : la fiche suit directement le listing | œil |
| ⑮-B8 | B | non | Fiche du dépôt sans punaise, sans rotation, sans ombre portée | visuel #33 / 145 | œil |
| ⑮-B9 | B | non | Structure libellé / valeur perdue : « SUR » et « EFFET » en lignes centrées « SUR · … » au lieu d'une colonne de libellés et de valeurs en serif gras | ligne SUR centrée x 316→764 ; réf valeur alignée à x=268 | m, œil |
| ⑮-B10 | B | non | Ligne « PRIX 50 · rien n'est débité aujourd'hui » absente | compté ; peut être voulu (prix non débité), alors à arbitrer | œil |
| ⑮-C1 | C | non | Titre du registre plus gros | capitale 22 → 27 px ; largeur 582 → 724 | m |
| ⑮-C2 | C | non | Colonnes placées autrement | DISTRICT 80→120, CHARGE ~460→345, RÉGIME ~633→525, ORIGINES ~827→727 (positions réf/jeu, lecture à l'œil hors DISTRICT) | m, œil |
| ⑮-C3 | C | non | Filet fin sous les en-têtes de colonnes absent | visuel | œil |
| ⑮-C4 | C | non | Encre et filets gris chaud au lieu de vert-noir | (31,42,36) → (42,42,38) | m |
| ⑮-C5 | C | non | En-têtes de colonnes gris-brun | (90,107,107) → (106,105,95) | m |
| ⑮-C6 | C | non | Pied plus étroit | 936 → 805 px (−14 %) | m |
| ⑮-C7 | C | non | Accent « RÉGIME » (maquette « REGIME ») | texte | œil |
| ⑮-C8 | C | non | Tampon à coins arrondis au lieu d'angles vifs | visuel | œil |
| ⑮-C9 | C | non | « DÉPOSER » plus petit, plus pâle, sous 4,5:1 | capitale 36→29 px ; largeur 241→191 ; contraste 5,11→4,30 | m |
| ⑮-C10 | C | non | Fond de la fiche plus sombre | (224,212,180) → (216,202,167) | m |
| ⑮-C11 | C | non | Ligne SUR et avertissement plus petits | hauteur d'encre 35→28 px ; 32→23 px | m |
| ⑮-C12 | C | non | Vignette latérale du liège absente | bord x=8, y=1650 : (93,69,35) → (110,81,42) | m2 |
| ⑮-C13 | C | non | Marge de liège au-dessus du listing variable selon la résolution | 29 px à 2400, 69 px à 1920 (papier à y=269 / 261, sous un bandeau plus court) | m2 |

## Résolutions
1920 : rien de coupé, fiche (bas y=1523) au-dessus du dock (y=1701), mêmes troncatures. 020 (planche 2400) contre 145 : 0,34 % de pixels à plus de 6/255 sous le bandeau (bâtiment désigné, onglet souligné à l'œil) [m2].

---

# ⑰ Le commissariat

## Contrôle positif (ÉGAL)
1. Liège en plein, haut : réf (125,96,51) à y=430 / jeu (127,97,52).
2. Titre et paragraphe entiers, centrés dans la largeur, sans débord.
3. Fond de liège pointillé présent, sur toute la zone libre.
4. Aucun texte coupé, aucune valeur brute, français partout, aux deux résolutions.

## L'écran selon la maquette
Voir ce que la police sait : titre « CE QU'ILS SAVENT » et sous-titre, six fiches épinglées (état tamponné, pastilles de patrouille), verdict en pied. Identité : tableau de liège, fiches punaisées, tampons de couleur.

## Lecture globale
En jeu (compte neuf) : un titre or centré, un paragraphe très pâle, une illustration carrée, puis la moitié de l'écran vide. Le liège est là, mais rien n'est punaisé dessus et le texte se lit à peine. Têtes : (1) texte à 2,5:1, (2) illustration d'un autre style, (3) en-tête de tableau remplacé.

## Écarts
| id | classe | dépend des données | écart | mesure | source |
|---|---|---|---|---|---|
| ⑰-A1 | A | non | Paragraphe d'état vide presque illisible sur le liège | (185,173,146) sur (129,98,53) : 2,53 et 2,50:1 (plancher 4,5) | m |
| ⑰-B1 | B | non | Titre : « LE COMMISSARIAT », or, centré, au lieu de « CE QU'ILS SAVENT », crème, à gauche | or (217,171,77) contre crème (243,234,214) ; encre x 242→840 contre 47→… | m, œil |
| ⑰-B2 | B | non | Contraste du titre faible | 2,74:1 contre 5,71 en maquette (plancher grands textes 3) | m |
| ⑰-B3 | B | non | Sous-titre « six commissariats · relevé de nos guetteurs » absent | maquette contraste 3,84 | m, œil |
| ⑰-B4 | B | non | Illustration EN TROP : peinture photoréaliste à bords nets, absente des cadres #31-35, et d'un autre style que les illustrations d'états vides bicolores encre/or | 432×432 px (40 % de la largeur), x 324→756 ; `mesures/illustrations.png`. Un lot décor peut l'avoir arbitrée : à confirmer | m2 |
| ⑰-C1 | C | non | Liseré sombre en haut du liège absent | réf (58,42,18) ; jeu (125,95,51) | m |
| ⑰-C2 | C | non | Filet sous l'en-tête absent | visuel | œil |
| ⑰-C3 | C | oui | Moitié basse vide | 1190 px (49,6 %) à 2400, 718 px (37,4 %) à 1920 | m2 |
| ⑰-C4 | C | non | Vignette latérale du liège absente | bord x=8 : (99,75,40) → (129,99,53) à y=700 ; (87,64,32) → (113,85,44) à y=1500 | m2 |

## ASSUMÉ / non compté
| écart | raison |
|---|---|
| Tableau des six fiches absent (dépend des données) | compte neuf, état vide ; aucun cadre de série 6 ne dessine ce vide. Périmètre : si le back sert six commissariats à un compte neuf, la ligne sort de l'assumé et devient un A |

## Résolutions
1920 : rien de coupé, illustration identique (x 324→756), au-dessus du dock. 025 (planche 2400) contre 089 : 0,58 % de pixels à plus de 6/255 ; titre plus étroit sur 025 (x 251→831 contre 242→840, −3 %) [m2].

---

## Arbitrages
- Familles de police : ⑮-B2 (compté) dépend de la disponibilité d'une mono.
- En-têtes et pied de ⑮ à 4,42:1 : égal à la maquette (4,47 / 4,45), pas un écart.
- Texte de l'état vide de ⑰ : différent du canon de série 2 (`commissariat-vide.png`, direction antérieure) ; une maquette série 6 de cet état manque.
- Prix du dépôt (⑮-B10) et illustration (⑰-B4) : comptés, à confirmer.

## Non vérifié
- **État garni de ⑰** (fiches, tampons, patrouilles, notes, pied) : aucune capture. Il faut un compte avec relevés.
- #34 (retour de bâton), état après « DÉPOSER », échec du dépôt, état « aucun bâtiment à vous », état vide de ⑮ : non capturés.
- ⑰ : ce que le back sert à un compte neuf (⑮ reçoit 18 rangs VIDE) : au juge-données.
- ⑰ : dégradé du liège en bas (géométries différentes) ; seul le haut est comparé.
- Animation (pas de paire T / T+1 s), défilement, retour d'appui.
- Positions de colonnes C2 (lecture à l'œil), pas du grain du liège.

## Annexe — inventaire par parties (px, réf 2102 de haut / jeu 2400)
| partie | maquette | jeu |
|---|---|---|
| ⑮ en-tête de registre | y 439-461, titre + date | y 308-335, titre seul |
| ⑮ listing | y 401-2098, bandé, 18 rangs de 57 à 137 px | y 269-1165, uni, 18 rangs de 37 px |
| ⑮ dépôt (#33) | en-tête de scène + fiche épinglée | fiche y 1192-1531, centrée |
| ⑰ en-tête | y ~297-335, titre à gauche + sous-titre | y 278-313, titre centré |
| ⑰ corps | 6 fiches + pied (coupé par le bas du cadre) | paragraphe dès y 396 (3 lignes), image y 559-991 |
