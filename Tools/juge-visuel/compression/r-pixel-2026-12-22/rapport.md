# Juge visuel ⊥ — ⑭ La semaine / compression — r-pixel-2026-12-22

## Verdict : NON APPROUVÉ
Le manomètre est fidèle, mais le décor héros a disparu sous le panneau, un bloc titre en trop change la lecture et la carte n'est pas la plaque de la maquette.

Classes : A = change la lecture ou un trait d'identité ; B = vu sans côte à côte ; C = pixel ou nuance. **A 2 · B 4 · C 6.**

## Contrôle positif (ÉGAL)
| grandeur | réf | jeu | script |
|---|---|---|---|
| filet laiton, épaisseur | 14 px | 14 px | 01 |
| cerclage externe jauge, largeur (x) | 159-920 | 158-921 | 04 |
| hauteur de la jauge | 467 | 467 (848 déduit du bas 1314) | 04 |
| fond du panneau | 42,46,51 | 42,46,51 | 04 |
| période de la grille de points | 93 | 93,5 | 04 |
| écart bas de jauge → texte d'état | 48 | 48 | 03, 04 |
| hauteur de capitale, ligne d'état | 24 | 24 | 03 |
| couleur de la ligne d'état | 179,184,191 | 179,184,191 | 03 |
| hauteur de capitale « TENSION » | 22 | 22 | 03 |
| fond plaque TENSION | 197,163,84 | 199,165,87 | 03 |
| arc or | 147,121,67 | 148,122,66 | 07 |
| angle de l'aiguille (moyeu → pointe) | 29,9° | 29,9° | lecture de pointes, estimé à l'œil |
| textes de la carte | mêmes phrases | mêmes phrases | image |

## 0. L'écran selon la maquette
But : savoir d'un coup d'œil si une semaine de compression approche. Lecture : décor (hôtel éclairé) → manomètre → « CALME » → plaque d'explication. Zones : bandeau, décor, filet laiton, panneau ardoise à points. Identité : ville la nuit avec l'hôtel « Le Verge d'Or » allumé ; filet laiton ; manomètre TENSION ; plaque ardoise biseautée.

## 4. Lecture globale
Le manomètre, le voyant et la phrase d'état se reconnaissent immédiatement. Mais le décor est agrandi (×1,15), ancré en haut et assombri : on voit des toits sombres, plus de rue ni d'hôtel. Sous la ligne d'état, « LA SEMAINE » en serif or et un titre de carte en serif or créent deux points focaux que la maquette n'a pas ; le calme de l'écran est perdu. La carte est un voile arrondi à bord marine au lieu d'une plaque pleine.

## 3. Écarts
| # | partie | classe | réf | jeu | delta | script | note |
|---|---|---|---|---|---|---|---|
| A1 | décor : hôtel, rue, commerces | A | hôtel éclairé visible, y 750-1050 | absent : tomberait en y 854-1199, sous le filet (840) | pixels chauds 0,35 % → 0,04 % | 06, 07 | image ×1,15 ancrée en haut |
| A2 | bloc « LA SEMAINE » + « TENSION CALME · AUCUNE SEMAINE » | A | rien ; état → carte = 57 px | titre or (capitale 36) + sous-titre ; écart 218 px | +161 px | 03, 05 | redit la ligne d'état ; cause de B4 |
| B1 | carte d'explication | B | plaque 956 px (88,5 % L), angles vifs, biseau clair 90,97,106 / arête 20,23,26, fond 58,63,71→44,48,54 ; accroche grasse crème en ligne + corps clair 217,221,226 (8,6:1) | 1008 px (93,3 %), angles très arrondis, bord marine 42,54,72, fond 40,45,49 (≈ panneau) ; surtitre « Où en est la tension » en trop, titre serif or, corps beige 185,173,146 (6,35:1) | matière, forme, typo, 1 texte en trop | 03, 05 | contraste au-dessus du plancher |
| B2 | sommet de la jauge | B | cerclage externe entier, 36 px sous le filet | rogné net : masque à y 869, sommet brun (dès y 848) coupé ; jauge 42 px plus haute (anneau or à 15 px au lieu de 57) | -42 px (3,9 % L) | 01, 04 | les deux résolutions |
| B3 | luminosité du décor (zones homologues) | B | immeuble L 42,0 ; tours 45,7 ; brume 42,6 | 33,1 ; 36,8 ; 31,4 | -20 à -26 % | 07 | l'heure servie (Aube / Soirée) peut jouer : à départager par une capture à la même heure |
| B4 | 1080×1920 : carte coupée au premier regard | B | carte entière | 2e et 3e lignes du corps coupées / fondues vers y 1642 | débordement d'environ 106 px (défilable) | 07 | disparaît si A2 (161 px) est retiré |
| C1 | plaque TENSION | C | 284×59, coins arrondis | 258×47, coins vifs | -9 % / -20 % | 04, 07 | |
| C2 | graisse « TENSION » et ligne d'état | C | gras (encre état 7344 px, largeur 809) | normal (4027 px, 744) | -45 % d'encre | 03 | contraste 7,1:1 |
| C3 | ombre portée sous la jauge | C | 22,25,27 sous le cerclage | 35,42,45 | +17/255 | 07 | |
| C4 | barre de défilement (1920) | C | aucune | trait x 1035-1038, y 708-1542, 3,35:1 | en trop | 07 | conséquence de B4 |
| C5 | moyeu et bout d'aiguille | C | moyeu couvert d'environ 18 px par la plaque, bout rond | couvert d'environ 2 px, bout carré | | image (estimé à l'œil) | |
| C6 | phase de la grille de points | C | centre x 49,5 | 46,5 | -3 px | 04 | |

ASSUMÉ : bandeau (dont un trait bouclé gris sur « ARGENT » en haut à gauche, à signaler au lot chrome), onglets, valeurs servies. Sur la planche 032 le soulignement d'onglet est sous EMPIRE, sur 143 sous PLUS (chrome).
ARBITRAGE : famille de police (DejaVu vs Noto).

## 5. Autres résolutions
- 1080×2400 : rien de coupé hors B2 ; panneau vide sous la carte (9:20, non compté).
- 1080×1920 : B2 idem, B4, C4. Capture 144 (défilée) : carte entière, jauge coupée par le défilement (normal).

## 6. Non vérifié
- États annoncée, ouverte, problème révélé, close, lots back (cadres 14-17, 19) : aucune capture ; l'écran n'est jugé qu'au calme. Gestes (appui long, Régler / Passer / Écarter) non jugés. Il faut des captures sur un compte en semaine.
- Animation : une seule image par résolution.
- Décor à heure égale (voir B3).
- Séparateurs entre segments de l'arc et halo haut droit du panneau : pas de mesure concluante.

## Annexes
1-2. Inventaire (réf → jeu, px) : filet y 1137-1150 → 840-853 ; décor 105 % L → 78 % (62 % à 1920) ; jauge 159,1187-920,1653 → 158,848-921,1314 ; état y 1701-1724 → 1362-1385 ; titre en trop → y 1435-1538 ; carte 62,1781-1018,2053 → 36,1603-1044,1888.
3. Repères : mêmes largeurs (1080 = 300 CSS), échelle 1 ; panneau aligné sur le filet (offset -297 px à 2400). Décor : jeu = (368 + 1,15·(X-390), 504 + 1,15·(Y-445)).
4. Scripts et sorties : `mesures/01..07_*.py` + `.out`, `mesures/panneaux.png`.
