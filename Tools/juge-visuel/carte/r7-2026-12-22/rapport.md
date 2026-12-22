# Juge visuel ⊥ — ③ La Carte de Brennar — r7 — 22/12

## Verdict : NON APPROUVÉ
La peinture de la ville est fidèle, mais les noms de quartiers sont trop grands, ne suivent pas la ville en 16:9 (ils se chevauchent) et un nom est coupé à 20:9.

## Contrôle positif (aplats réf / jeu, médianes, positions appariées ; mesures/m.py)
| grandeur | réf | jeu |
|---|---|---|
| fleuve centre | 28,74,94 | 28,74,94 |
| fleuve bord | 18,52,69 | 18,53,69 |
| port haut | 21,33,41 | 21,34,41 |
| port bas | 36,57,68 | 36,57,69 |
| pont (tablier / tiret) | 58,74,99 / 10,17,25 | identiques |
| Entrepôts | 30,34,41 | 30,34,41 |
| Saint-Brand | 29,37,56 | 29,37,56 |
| Place des Comptes | 28,39,64 | 28,39,64 |
| Friches | 27,33,49 | 27,33,49 |
| Verrier | 24,30,46 | 23,30,46 |
| parc | 22,50,31 | 22,50,31 |
| contour or « chez vous » | 242,201,107, ~16 px | 242,201,107, ~16 px |
| titre de la carte « La Lisière — chez » (largeur, estimée à l'œil sur l'image) | ~491 px | ~490 px |

Contrôle négatif : Bassins 61,58,44 → 18,28,38 et Hautes-Marches 86,77,62 → 29,37,56 (nappe de chaleur, voir arbitrages). L'instrument discrimine.

## 0. L'écran, tel que la maquette le dit
But : lire où ça chauffe, repérer chez soi, y approcher. Lecture : ville peinte et fleuve, puis les marques chaudes (écussons, nappes), puis chez soi en or. Zones : bandeau, port, rive nord, Threnny, rive sud, pied. Identité : nuit bleue, trames de rues et lumières par quartier, noms en capitales espacées et cernées de sombre, or pour « chez vous » avec un halo doux.

## 4. Lecture globale
La ville, le fleuve, les ponts, le port, la rose et les teintes se lisent comme la maquette. « Chez vous » se repère en or. Les noms, en revanche, dominent davantage la carte : plus grands, sans cerne, ils se mêlent aux lumières. En 16:9 ils gardent la même taille sur une ville plus petite : « La Colonne » et « Hautes-Marches » se percutent, « La Chancellerie » sort de la ville. À 20:9 « La Chancellerie » perd son L. En approche, le halo doux est devenu une bande en marches. Trois écarts de tête : A1, A2, B2.

## 3. Écarts
Repère : carte jeu 2400 = réf × 1,0225 + (−12, +8). Ville : réf 1073 px de large, 2400 1104 px, 1920 830 px.

| # | partie | classe | réf | jeu | delta | script | note |
|---|---|---|---|---|---|---|---|
| A1 | noms de quartiers, 16:9 (carte et chez-vous 1920) | A (BLOQUANT) | noms disjoints ; TREILLIS = 19,9 % de la ville | 29,9 % (248 px, comme à 2400) ; HAUTES-MARCHES recouvre LA COLONNE, ENTREPÔTS touche SAINT-BRAND, COMPTES traverse le contour or | +50 % relatif | labels.py ; p_1920_coll.png, p_1920_chez.png | le texte ne suit pas l'échelle de la ville (PORT et THRENNY, eux, la suivent) |
| A2 | « LA CHANCELLERIE », 20:9 | A (BLOQUANT) | entier (encre dès x=12, estimé à l'œil) | « A CHANCELLERIE », encre à x=3, L hors écran | 1 lettre perdue | m.py ; p_label.png | aggravé par B1 ; en 16:9 le nom déborde sur la bande latérale (x=75 pour une ville à x=125) |
| B1 | taille des noms de quartiers | B (MAJEUR) | TREILLIS 213×18, ORSEL 108×17 (×1,0225 = 218×18, 110×17) | 248×21, 126×21 | +14 % de largeur, +17 à 20 % de hauteur | labels.py | boîtes d'encre incluant l'inclinaison pour TREILLIS |
| B2 | cerne sombre des noms (carte et approche) | B (MAJEUR) | 96 à 99 % de pixels très sombres autour des glyphes | 7 à 33 % | cerne quasi absent | m.py ; p_tours.png, p_streak.png | lisibilité sur lumières ; présent aussi sur la maquette de présence |
| B3 | halo du contour « chez vous » | B (MAJEUR) | rampe continue 32,42,64 → 72,72,72 sur ~55 px | paliers nets 28,39,64 → 48,50,65 → 58,56,66 → 88,78,70, bandes à arêtes visibles | marches au lieu d'un flou | m.py ; p_bord.png | contour aussi facetté (segments droits, estimé à l'œil) |
| B4 | pilule « Chaleur : affichée » | B | absente de la maquette ; plus petit texte de la maquette ~12 px de corps (CSS 3,4 u) | ~178×30 px, encre du texte ~117×11 px | cible de ~10 dp à 3x ; texte ~4 dp de haut | m.py ; p_streak.png | forme jugée, pas la présence ; contraste du texte suffisant à l'œil |
| C1 | LE PORT / THRENNY | C | 102×18 / 269×21 | 91×17 / 238×18 | −12 % | m.py | |
| C2 | fond de la bande « chez vous » | C | dégradé bleu nuit 19,27,44 → 12,18,30 | aplat 13,13,28 | jusqu'à −16 en bleu | m.py | |
| C3 | hauteur et marge basse de la bande | C | 384 px, 25 px sous la bande | 357 px, 35 px | −7 % | estimé à l'œil | |
| C4 | interligne du descriptif | C | ~40 px | ~36 px | −10 % | estimé à l'œil | |
| C5 | bouton ENTRER | C | ~360 px de large | ~340 px | −6 % | estimé à l'œil | |
| C6 | remplissage de La Lisière | C | 50,48,36 à 52,49,37 (présence) | 68,57,35 à 70,60,44 | +8 à +19 en R | m.py | un autre point : 83,74,56 → 74,67,62 |

### Assumés (rendu vérifié)
- Bandeau (ARGENT, manomètre, date) : diffère (filet or, losange, petit ornement gris sous ARGENT à x 12-75, taille des libellés). Chrome commun, non compté.
- Légende de pied absente : place gardée, pas de trou ni de libellé de repli.
- 16:9 : ville entière avec deux bandes latérales, propres (sauf débord de texte, compté en A1).
- « 5 BÂTIMENTS », noms des bâtiments : compte neuf, rendu propre.

### Arbitrages
- Écussons, ⚑, nappes chaudes (Bassins, Hautes-Marches), « précinct 6 en chasse » : couche d'état non portée par le compte.
- Tours cernées de blanc (15 `class="tour"` par cadre de carte dans la source ; Verre, Comptes, Chancellerie) : présentes dans #22 et #24, absentes en jeu (pixels clairs 152-198 → 35-58 par fenêtre, lumières résiduelles). La maquette de présence, postérieure, n'en a pas non plus. **À confirmer** : si leur retrait n'a pas été décidé, c'est un A (élément absent).
- Épingle, halo rond, « VOUS ÊTES ICI » (carte) : absents, comme dans la maquette de présence. En approche (#24), l'épingle, le disque et les 4 médaillons à icône sont aussi absents ; la présence « sans icône » couvre les médaillons, mais aucune référence postérieure ne montre l'état approché.
- Barre d'onglets à quatre ronds vides : absente du cadre de maquette, hors périmètre ; à signaler au lot chrome.
- Police DejaVu contre Noto : famille seulement (la taille est comptée en B1).

## 5. Autres résolutions
- 2400 : rien de coupé hormis A2 ; bande, bouton et onglets dans le cadre.
- 1920 carte : A1 ; bandes latérales assumées.
- 1920 chez-vous : A1 (COMPTES traverse La Lisière ; « LA LISIÈRE » finit à ras du bord droit) ; MARNE-BASSE reste lisible ; la bande tient.

## 6. Non vérifié
- Animations et geste de pincement (captures fixes). Le toucher d'un autre quartier (cadre « un quartier touché ») n'est pas capturé.
- Décision sur les tours : la trace du ruling trancherait.
- Taille réelle tactile de la pilule : la zone cliquable peut dépasser le dessin ; une mesure du rect en jeu trancherait.
- Couche d'état (chaleur, écussons) : un compte qui la porte est nécessaire.
- Couleurs des lumières et largeurs de rues : comparées à l'œil seulement.

## Annexes
1-2. Inventaire (parties : bandeau, port et bateaux, 18 quartiers, avenue or, rose, Threnny et ponts, noms, marques, pied ou bande, pilule, onglets) : les fiches utiles sont les lignes des tableaux ci-dessus. Couche globale (histogramme, densité) non chiffrée.
3. Repères : voir section 3 ; approche : échelle jeu/réf ≈ 1,02 à 2400 (largeur du pont 36 → 37 px), 0,73 à 1920 (27 px).
4. Scripts : mesures/crops.py, mesures/m.py, mesures/labels.py.
