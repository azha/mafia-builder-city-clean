# Juge visuel ⊥ — ㉜ Ce que vous avez confié — r-pixel — 2026-12-22

## Verdict : NON APPROUVÉ (A 1 · B 2 · C 9)
L'écran est la maquette dans sa structure et ses couleurs ; restent un lien en trop, un bouton éteint trop sombre et un filet de pied absent.

## Contrôle positif (ÉGAL ; scripts 02, 03, 04, 05)
- fond du panneau titre 27,32,39 / 28,34,38 ; corps haut 28,32,39 / 28,33,39 ; corps bas 21,24,29 / 21,25,31
- filet sous le titre 51,60,70 / 49,61,71 ; jeton : fond 36,28,17 / 34,28,13, bord 90,74,42 / 90,73,42, pastille 217,171,78 / 217,171,77
- cran des rangées 70,81,92 / 71,81,91 ; fond du pied 20,26,33 / 22,28,34 (2/255)
- titre : hauteur d'encre 44 / 44, largeur 937 / 936 px ; sous-titre 27 / 27, couleur 141,153,166 identique
- rangée : nom 27 / 27, sous-ligne 24 / 23, "vous" 17 / 17, maîtrise 18 / 18 px
- largeur de carte 979 / 987 px (0,8 %) ; bouton : hauteur d'encre du libellé 28 / 27 px ; bord du bouton éteint 74,58,58 / 73,59,59 (c77)

## 0. L'écran selon la maquette
But : voir qui tient les quatre charges et en confier une. Lecture : titre, jeton de décision ambre, quatre plaques, phrase de pied, geste. Identité : panneau ardoise sous la ville, serif pour les titres, ambre réservé à la décision et au geste, "vous" en cyan, pied séparé par un filet.

## 4. Lecture globale
Même but, même ordre de lecture, même palette. Trois écarts de tête : (1) un titron "CE QUI N'EST PAS ENCORE À CONFIER ▸" ouvre vers un cadre que l'atelier a retiré du client ; (2) le bouton éteint et surtout sa raison ("aucune n'est encore prête") sont difficiles à lire ; (3) le pied n'est plus détaché du corps par son filet.

## 3. Écarts
| # | partie | classe | réf | jeu | delta | script | note |
|---|---|---|---|---|---|---|---|
| A1 | sous la 4e plaque : lien "CE QUI N'EST PAS ENCORE À CONFIER ▸" | A | absent (cadres 73-77) | présent, 4,97:1, sous les 4 plaques, aux 3 captures | élément en trop | 04, 06 | titre du cadre 78, noté "RETIRÉ du client (pas un écran joueur)" (atelier 0564998). Destination non vérifiée (pas de geste). |
| B1 | bouton éteint : libellé et note | B | (152,121,121) 4,61:1 ; note (150,122,122) 4,62:1 (cadre 77) | (139,106,106) 3,71:1 ; note (122,96,96) 3,12:1 | -13/-15 ; -26/-28 par canal | 04 | sous le plancher 4,5:1 ; fond égal (28,20,20 / 28,22,22). La note porte la raison du refus. |
| B2 | filet en tête du pied | B | 8 px (2 px CSS) 44,54,64 à y=1780-1787 | aucun : (21,24,31) passe directement à (22,28,34) | élément absent | 02 | |
| C1 | jeton : hauteur et coupes de ligne | C | 172 px ; titre 3 lignes, note 1 ligne | 128 px ; titre 2 lignes, note 2 lignes ("pas / les deux") | -26 % | 05 | largeur de la colonne note différente |
| C2 | espace jeton -> 1re plaque | C | 36 px | 54 px | +50 % | 05 | |
| C3 | apostrophes | C | ’ | ' (aujourd'hui, L'embauche, L'approvisionnement, qu'on, s'échauffe) | glyphe | 01 | |
| C4 | italique du pied | C | italique DejaVu Serif (f descendant) | romain penché (f sans descendante) | forme de glyphe | 06 | lu sur zoom |
| C5 | gras "rien ne se fait sans vous" | C | (238,243,249) | (205,214,224), même teinte que l'italique | -33/-25 | 07 | |
| C6 | interligne du pied | C | 43 px | 36 px | -16 % | 03 | |
| C7 | plaques : hauteur et pas | C | 136 / 154 px | 130 / 148 px | -4 % | 05 | |
| C8 | plaques : dégradé | C | 35,43,51 -> 28,35,43 | aplat 34,38,46 | <= 6/255 | 02 | |
| C9 | marge latérale des cartes | C | x 50-1029 | x 46-1033 | 4 px par côté | 05 | |

ASSUMÉ : bandeau et onglets (chrome) ; décor de scène ; "vous apprenez encore" x4 et bouton éteint (compte neuf), rendus sans trou.
ARBITRAGE : la note "aucune n'est encore prête" n'est dessinée dans aucun cadre (73 suppose une charge prête ; 77 dit "plus de décision aujourd'hui"). Texte à ratifier par l'atelier ; son style se juge contre `.sv-geste.mort` (B1).

## 5. Autres résolutions
- 1080x2400 hors chrome (012) : identique à 028 sur l'écran ; rien de coupé.
- 1080x1920 (012, hors chrome) : titre, jeton, 4 plaques, lien et bouton tiennent ; rien de coupé. A1, B1, B2 (même rendu) restent.

## 6. Non vérifié
- États 74, 75, 76, 77 (confier, confiées, reprise, déjà tranché) : aucune capture ; il en faut une par état.
- 1920 avec bandeau et onglets : capture absente.
- Stabilité T / T+1 s : pas de paire de captures.
- Destination du lien A1 : un parcours en Play Mode trancherait.
- Liseré haut des plaques (blanc 5 %) et netteté de l'anneau de la pastille : trop fins pour être conclus ici.

## Annexes
- Repères : réf et captures en 1080 px de large, x3,6 (300 CSS) ; Y : panneau titre à y=434 (réf), 504 (2400), 403 (1920).
- Inventaire (réf -> jeu, haut de bloc y) : titre 434 -> 504 ; filet 604 -> 666 ; jeton 643-815 -> 706-834 ; plaques 851/1005/1159/1312 -> 888/1036/1183/1331 ; lien (néant) -> ~1517 ; pied 1780 -> 1855 ; bouton 1938-2041 -> 1994-2098.
- Scripts : `mesures/00` à `07` (chacun sur les images de `maquette/` et `captures/`) ; images d'appui `mesures/pair-*.png`, `zoom-italique.png`.
