# Juge visuel ⊥ — ⑤ La décision du jour — r4 — 2026-12-22

## Verdict : NON APPROUVÉ
Aucun écart A. Six écarts B (dont un sous réserve, B6, et un hérité de la maquette, B5). 21 écarts C.

## Contrôle positif — ce que l'instrument trouve ÉGAL
| grandeur | réf | jeu | script |
|---|---|---|---|
| or du liseré du tapis | (176,141,62) | (176,141,61) | couleurs.py |
| rouge du cachet | (177,56,36) | (177,56,36) | couleurs.py |
| taille du cachet | 130x131 | 128x127 | geometrie.py |
| fond de carte, bas | (219,204,162) | (219,204,162) | couleurs.py |
| fond de carte, haut | (244,235,207) | (245,235,207) | couleurs.py |
| jeton, pièce | 152x152, x=806 | 151x150, x=806 | geometrie.py |
| hauteur du CTA | 252 px | 252 px | profils.py |
| titre du CTA, encre | 796x35 | 795x34 | geometrie.py |
| bord brun du CTA | (107,74,18), 3 px | idem | profils.py |
| surtitre, capitale « C » | 21x25 | 22x26 | geometrie.py |
| « D » du titre de carte, hauteur | 40 | 39 | compl.py |
| « modérée » | 141x29 | 141x30 | geometrie.py |
| losange de coin | 30x38 | 29x37 | geometrie.py |
| encre et contraste « TACTIQUE » | (147,64,44) 6,03:1 | (147,64,42) 6,03:1 | geometrie.py |
| feutre à droite (x=900 à 1060) | (27,70,49) à x=1000 | (28,73,51) | couleurs.py |

## 0. L'écran, tel que la maquette le dit
But : lire la carte du jour, ce qu'elle pèse, et la trancher par appui long.
Lecture : 1. la carte crème et son titre ; 2. le CTA laiton ; 3. le jeton « LIBRE ». Le surtitre or annonce.
Zones : ville en haut, tapis de feutrine en bas (surtitre, carte et jeton, CTA).
Identité : feutrine verte à liseré or arrondi, carte à large marge crème et cachet rouge, plaque de laiton en relief, jeton.

## 4. Lecture globale
Le but et l'ordre de lecture sont tenus : carte, CTA, jeton, mêmes textes de rôle, mêmes places.
La matière diverge sur les trois objets d'identité.
1. La carte est prise dans un halo brun-olive qui salit la feutrine à gauche et à droite (B1).
2. La carte a perdu sa marge crème brillante : elle se lit comme un aplat bordé, moins comme une carte à jouer (B2).
3. Le tapis n'a plus son liseré or aux angles, et laisse deux encoches claires non assombries (B3, B4), très visibles en 1920.

## 3. Écarts
Repère : largeur 1080 des deux côtés (1 px = 0,093 % de largeur). Le haut du tapis est à y=680 (réf), 943 (2400), 463 (1920).

| # | partie | classe | réf | jeu | delta | script | note |
|---|---|---|---|---|---|---|---|
| B1 | halo de carte | B | feutre à x=60 : (32,60,40) | (53,52,28) | +21 / -8 / -12, vert vers brun ; visible de x≈4 à la carte et de la carte à x≈800 | halo.py, couleurs.py | lueur beaucoup trop forte ; classe probable : espace de mélange |
| B2 | marge de carte | B | anneau (251,243,220) de 14 px entre bord brun et filet or | (217,202,159) en bas, (237,225,193) à gauche : couleur du fond de carte | -34/-41/-61 en bas | profils.py, halo.py | en haut l'écart est nul (le dégradé y est déjà crème) |
| B3 | liseré du tapis, angles | B | or présent sur l'arc (x=8, 20, 35, 60) | 0 px d'or à x=8, 20, 35 ; liseré seulement sur le plat | arc entier manquant, deux côtés | coins.py, z-coin.png, z-droite.png | arc en plus crénelé (marches) |
| B4 | fond hors arrondi du tapis | B | coins assombris comme le reste | encoches (75,75,76) contre (29,28,29) juste au-dessus (2400) ; (60,79,106) contre (22,31,44) (1920) | +46 (2400), +38 à +62 (1920) | coins.py | l'assombrissement s'arrête net au haut du tapis |
| B5 | sous-titre du CTA, contraste | B | 3,22:1 | 3,15:1 | sous le plancher 4,5:1 | geometrie.py | hérité de la maquette : arbitrage DA possible ; c'est la consigne du geste |
| B6 | barre d'onglets, médaillons | B sous réserve | absente de la maquette | 4 cercles sombres vides, sans pictogramme | — | z-onglets.png | visibilité ASSUMÉE, mais le rendu n'est pas propre. Chrome commun, aucune référence : à écarter si les disques vides sont voulus |
| C1 | feutre, trame d'anneaux | C | amplitude 9,7 | 3,3 | trame absente | profils.py | |
| C2 | surtitre, gravure | C | ombre portée sombre et liseré clair | aucun | absent | z-coin.png | CSS `.grave` text-shadow |
| C3 | titre du CTA, gravure | C | liseré clair sous les lettres | aucun | absent | p-cta.png | |
| C4 | CTA, reflet haut | C | ligne (244,229,193) de 3 px | absente | -3 px | profils.py | |
| C5 | CTA, lèvre basse | C | ligne (64,49,15) de 3 px et bord | bord seul | -3 px | profils.py | |
| C6 | CTA, ombre portée | C | dehors (4,15,10) | (11,37,25) | ombre absente | profils.py | |
| C7 | CTA, largeur | C | x 46-1033 | x 35-1044 | +22 px (+2,2 %) | profils.py | |
| C8 | sous-titre du CTA | C | 2 lignes, écart au titre 35 px | 1 ligne, 21 px | -40 % | geometrie.py | |
| C9 | surtitre, retrait haut | C | capitale à 70 px du haut du tapis | 56 px | -14 px (-20 %) | geometrie.py | |
| C10 | surtitre, apostrophe | C | typographique (’) ailleurs dans la maquette | droite (') dans « AUJOURD'HUI » | glyphe | p-titre.png | |
| C11 | jeton, chiffre | C | gras, 24x38 | maigre, 21x36 | graisse | geometrie.py | |
| C12 | pièce vers « LIBRE » | C | 29 px | 10 px | -66 % | geometrie.py | libellé collé à l'ombre de la pièce |
| C13 | « LIBRE » | C | 100x21 | 85x19 | -15 % | geometrie.py | |
| C14 | sous-texte du jeton, teinte | C | (143,169,152) vert-gris, 4,87:1 | (185,173,146) beige, 5,5:1 | +42/+4/-6 | geometrie.py | |
| C15 | pastilles des jauges | C | 29 px | 23 px | -21 % | geometrie.py | |
| C16 | « PORTÉE » / « URGENCE » | C | 101 px de large | 117 px | +16 % | geometrie.py | |
| C17 | « TACTIQUE » | C | 129 px, espacement régulier | 109 px, « TACT IQUE » irrégulier | -15 % | geometrie.py, p-carte.png | |
| C18 | angles de la carte et du CTA | C | lisses | frange claire en marches | crénelage | z-cartecoin.png, z-ctacoin.png | |
| C19 | jeton, hauteur dans la colonne | C | centre à 258 px du bas de carte | 202 px | -56 px (-22 %) | geometrie.py | suite de C12 et des interlignes |
| C20 | jauges, pastilles vers valeur | C | 15 px | 10 px | -33 % | geometrie.py | |
| C21 | filet séparateur de la carte | C | (204,171,138) | (205,183,148) | +1/+12/+10 | compl.py | |

### ASSUMÉ
| partie | constat | rendu propre ? |
|---|---|---|
| titre de carte, jauges (données fabriquées) | « Des rapports à lire », 2 lignes au lieu de 4, centré | oui |
| surtitre « AUJOURD'HUI » (heure Aube) | 978 px de large contre 833, marges 51 contre 120 | oui, rien de coupé ; dépend de la donnée |
| rangée « LAISSER SUR LE TAPIS » retirée | CTA remonté sous la carte (21 px) | oui, pas de trou |
| bandeau haut (chrome) | fond plein et filet or, manomètre à anneau et losange, tailles des textes différentes | à signaler au lot chrome : un trait gris bouclé (x 12-76, y 57-75) passe sous « ARGENT » (z-hud.png) |
| barre d'onglets visible | présente aux deux résolutions | voir B6 |

### ARBITRAGE
Police Noto (référence) contre DejaVu (client).

## 5. Autres résolutions
- 1080x2400 : tient. Rien de coupé ni hors cadre.
- 1080x1920 : la carte, le jeton, le CTA et les onglets tiennent, mêmes écarts entre eux qu'en 2400. B1 à B5 présents ; B4 plus visible (encoches bleues). Le tapis couvre presque toute la ville et coupe l'enseigne « LE VERGE D'OR » à mi-hauteur : conséquence du 9:16 avec onglets, non compté.

## 6. Non vérifié
- États 5 à 8 (rien ne se détache, affaire, tranchée, escalades) : aucune capture en jeu. Il faudrait une capture par état.
- Appui long, animations, tampon « TRANCHÉE » : non capturés.
- Cause de B6 (pictogrammes absents par dessin ou non) : une capture des onglets hors de la décision trancherait.
- Famille de police : non déductible de l'image.
- Advisor indisponible (limite de débit) : classement B/C non relu par un second avis.

## Annexes
### 1-2. Inventaires (bbox en px, largeur 1080)
| partie | réf | jeu 2400 |
|---|---|---|
| tapis (haut) | y=680, liseré or 9 px, coins arrondis | y=943, même or, liseré interrompu aux coins |
| surtitre | (120,743,953,780) | (51,993,1029,1032) |
| carte | x≈77-722, y≈828-1600 | x≈72-726, y≈1080-1858 |
| cachet | (610,779,740,910) | (611,1027,739,1154) |
| pièce | (806,1266,958,1418) | (806,1581,957,1731) |
| LIBRE | (830,1447,930,1468) | (840,1741,925,1760) |
| sous-texte | (792,1489,972,1560) | (787,1773,976,1844) |
| CTA | (46,1802,1034,2054) | (35,1878,1045,2130) |
| onglets | absents | y≈2180-2340 |
Les bbox de carte sont estimées à l'œil (carte inclinée).

### 3. Repères
Même largeur, échelle 1:1. Vertical aligné par parties : décalage +263 px au haut du tapis.

### 4. Scripts (`mesures/`)
`couleurs.py`, `profils.py`, `geometrie.py`, `halo.py`, `coins.py`, `compl.py` ; planches : `planches.py`, `zooms.py`. Chacun imprime les tailles ouvertes (1080x2102, 1080x2400 ; 1920 dans coins.py). Sorties principales reportées dans les tableaux ci-dessus.
