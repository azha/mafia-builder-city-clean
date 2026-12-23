# Juge visuel ⊥ — ⑭ La semaine / compression — r2-pixel — 2026-12-22

## Verdict : NON APPROUVÉ
Le cadran, la plaque et la note sont fidèles ; restent des écarts B propres à l'écran (trous du panneau sous la ligne de lecture, fondu de ville absent) et des écarts de coque partagée.

Référence : `ecrans-brennar-6.html` cadre 18 « la chaufferie : au calme » (atelier c4612ce), rendu ×3,6 en DejaVu : `references/s6-18-1080.png` (1080×2102). Le mandat pré-rempli nomme la série 4 (#25, autre état, autre design) ; la série 6 est retenue car c'est celle que le jeu dessine (ARBITRAGE 1).
Jeu : passe-totale-v3-p1-2026-12-22, `23-la_semaine-ouverture-{1080x2400,1080x1920}.png` (commit bdcc67ad selon l'orchestrateur, non revérifié).
Repères : même largeur (échelle 1) ; y relatif au haut du filet or (réf 1137, 2400 : 1212, 1920 : 732).

## Contrôle positif (ÉGAL) — 02_mesures.py
- filet or : 14 px partout ; arc rouge réf (674,218,827,452) / jeu (677,218,827,452)
- plaque TENSION : (370,440,710,522) / (370,440,710,521)
- ligne de lecture : y 564-587 / 565-588 ; titre de note L1 : x 110-905 / 110-904
- aiguille au même angle, mêmes 5 rivets, mêmes trois couleurs d'arc (vu sur crops)
- panneau G (41,45,50) identique ; D (42,46,51)/(41,46,50) ; note G (58,63,71) identique
- halo hors dôme (38,42,47)/(38,43,47)
- textes (lecture et note, 4 lignes, mêmes coupures) identiques (lecture visuelle)

## 0. L'écran selon la maquette
But : savoir si une semaine de compression approche. Ordre : cadran TENSION, ligne d'état, note. Zones : HUD, ville, filet or, panneau perforé (cadran, état, note). Identité : panneau perforé ardoise, dôme à double anneau or, plaque laiton, note encadrée, ville de nuit.

## 4. Lecture globale
Même écran, même ordre de lecture, mêmes traits d'identité ; panneau très fidèle (L moyenne et palette : 04.out). Ce qui se voit : une rangée de trous passe derrière « CALME — VOS AFFAIRES RESPIRENT » et brouille la ligne ; la ville bute nette et claire sur le filet or au lieu de s'éteindre ; en haut, un trait gris en boucle barre l'argent et le HUD est plus petit ; en bas, quatre médaillons vides.

## 3. Écarts
| # | partie | classe | réf | jeu | script |
|---|---|---|---|---|---|
|1|panneau : phase des trous|B|ligne d'état entre deux rangées (y rel. 528 et 622)|rangée à 579, au milieu du texte (564-588) ; trame décalée d'un demi-pas (~44 px)|02, zoom-bas.png|
|2|ville : fondu au-dessus du filet (2400)|B|L 24 / 28 / 45 à 10/30/60 px|L 66 / 66 / 76, aucun fondu ; 1920 : 46/41/46, atténué aussi|02|
|3|HUD (coque) : trait gris bouclé sur ARGENT / montant|B (en trop)|absent|x 12-76, y ~58-75, touche le « 1 » ; présent aussi sur famille et Plus|crop-glyphe.png|
|4|HUD (coque) : montant et phase|B|montant : encre h 41, l 219|h 27, l 143 (chiffres ~-34 %) ; phase « Aube » nettement plus petite que « Soirée »|02, crop-hud.png|
|5|dock (coque) : 4 médaillons|B|pas de dock dans ce cadre|4 disques sombres sans icône (idem accueil, famille, Plus, ordres du soir, vente) ; contenu attendu à confirmer sur la maquette de la coque|dock-autres-ecrans.png|
|6|HUD (coque) : filet or horizontal + losange|B (en trop)|absents|filet y 142, losange y 223|crop-hud.png|
|7|HUD : interlettrage ARGENT / JOUR|C|« ARGENT » l 141|l 107|02|
|8|dôme : ombre interne|C|(17,19,23) haut, (25,28,32) flanc, (43,47,53) bas|(22,25,27), (31,35,38), (50,55,62) : plus plat|02, zoom-dome.png|
|9|rivets : ombre portée|C|présente|absente|zoom-dome.png|
|10|halo du dôme|C|diffus|bord un peu plus marqué, visible comme une silhouette|crop-panneau.png|
|11|note : bas / bords|C|bas à y rel. 916 ; côtés x 61-1018|907 (-9 px) ; x 60-1020|lecture des crops (bas : estimé)|
|12|sous la plaque|C|(24,27,29)|(20,25,27)|02|
|13|ville : cadrage|C|enseigne ~320 px au-dessus du filet|~281 px (tranche de ville décalée)|estimé sur crop-ville.png|

Données, pas des écarts : 10 000 € / Aube / Froid / Jour 1.

## ARBITRAGES
1. Référence série 4 (mandat.md) contre série 6 : à corriger dans le dossier.
2. La maquette n'a pas de dock : la note remonte au-dessus de lui dans le jeu (ASSUMÉ par la coque, rendu sans recouvrement).

## 5. Autres résolutions
2400 : tient ; panneau ancré en bas, rien de coupé. 1920 : mêmes positions relatives (±2 px), rien de coupé ; la ville se réduit à une bande (hôtel masqué) par manque de hauteur ; écarts 1 et 3 à 13 identiques, fondu (2) mesuré plus faible.

## 6. Non jugé / non vérifié
- États annoncée, ouverte, problème révélé, close, avec lots back (cadres 14-17, 19) : non jugés, absents des images.
- Gestes (appui long), défilement, animations : non jugés.
- Maquette de la coque (HUD, dock) non rendue : écarts 3-7 jugés contre le HUD du cadre 18.
- Écart 11 bas de note et 13 : estimés à l'œil.

## Annexes
Inventaire commun (réf / jeu) : P1 HUD (2 ailes + manomètre) ; P2 ville ; P3 filet or ; P4 panneau perforé ; P5 dôme (2 anneaux, 5 rivets, arc 3 tons, aiguille) ; P6 plaque ; P7 bille + ligne d'état ; P8 note (titre gras crème + corps) ; jeu seulement : filet HUD, losange, trait bouclé, dock.
Scripts : mesures/01_crops.py, 02_mesures.py (02.out), 03_zooms.py, 04_global.py (04.out), commun.py. La détection de l'anneau et de CHALEUR dans 02.out est polluée par le filet/anneau : non utilisée.
