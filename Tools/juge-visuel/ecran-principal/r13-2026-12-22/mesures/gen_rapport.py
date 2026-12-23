import subprocess,os
M=os.path.dirname(os.path.abspath(__file__)); D=os.path.dirname(M)
corps=r'''# Juge visuel ⊥ — ① Intérieur de district — r13 — 2026-12-22

## Verdict : NON APPROUVÉ
1 écart A, 4 B, 3 C. Le dock et les textes du HUD sont conformes ; la scène et la couche posée dessus ne le sont pas.
Correspondance avec le mandat : BLOQUANT = A, MAJEUR = B, MINEUR = C.

## Contrôle positif (référence ramenée à 1080 par 0,9184 ; scripts 06, 10, 01, 04)
| grandeur | réf | jeu |
|---|---|---|
| trait actif du dock, largeur x hauteur | 38,6 x 5,5 | 38 x 5 |
| trait actif, x0 | 239,7 | 240 |
| EMPIRE, largeur d'encre | 101,9 | 102 |
| FAMILLE, largeur d'encre | 113,0 | 114 |
| FILIÈRE, largeur d'encre | 103,8 | 104 |
| PLUS, largeur d'encre | 65,2 | 65 |
| libellés du dock, bord haut (EMPIRE) | 1845,0 | 1844 |
| pas des ronds (3 intervalles) | 187,3 / 187,3 / 186,4 | 187 / 188 / 187 |
| centres des ronds 1 à 4 (x) | 258,5 / 445,9 / 633,2 / 819,6 | 258,5 / 445,5 / 633,5 / 820,5 |
| diamètre des ronds | 125,8 | 123 (2,8 px = 0,3 % de l'écran) |
| FAMILLE, FILIÈRE, PLUS, x0 | 388,5 / 580,4 / 787,0 | 390 / 582 / 789 |
| EMPIRE, x0 et bas d'encre | 206,6 et 1861,5 | 208 et 1862 |
| capitale du plus petit texte (CHALEUR contre nom du district), px 1080 | 13,8 | 13 |
| couleur des libellés du dock | 185,173,146 | 185,173,146 |
| scène 2400 = scène 1920 décalée de 240 (y 600–1800) | — | diff 0,00 |
| scène jeu = fond « jour » du canon réduit à 0,42 | — | diff 13,4/255 (même décor) |

Contrôle négatif : 2400 et 1920 sans décalage = diff 42,4 (89,8 % des pixels).

## 0. L'écran selon la maquette
But : voir son quartier et agir sur ses bâtiments. Ordre de lecture (sans fiche) : le bâtiment héros, puis le bandeau haut (argent, chaleur), puis le dock.
Zones : bandeau haut, scène 3D bord à bord, bandeau éphémère, fiche, dock sur dégradé. Identité : ville dense, texturée et plein cadre ; verre fumé ; or et laiton ; manomètre central ; 4 ronds.

## 4. Lecture globale
On reconnaît le décor (Verge d'Or, Coal & Ice), le bandeau et le dock. Mais l'œil ne tombe plus sur un bâtiment : il tombe sur des volumes gris nus, des nuages,
des symboles de couleur et des libellés blancs barrés par des pastilles. La ville est vue environ 2,4 fois plus loin que dans le canon (arbitrage, non compté). En 2400, deux aplats pleins
(sous le bandeau, derrière le dock) enferment la scène dans une fenêtre 9:16 au lieu de la laisser courir d'un bord à l'autre.
Trois écarts de tête : libellés masqués (A1), bandes plates en 2400 (B1, B2), volumes gris sans texture (B3).

Couche globale (script 07) : luminance moyenne réf 60,1 / 2400 94,2 / 1920 92,6. Réf dominée par (12,18,29) 32 % ; jeu : (106,120,136) et (86,135,157), eau 18,3 % (2400) et 11,4 % (1920).
L'écart de palette et de luminance est attribué à l'état (Aube contre Soirée), pas compté.

## 3. Écarts
| # | partie | classe | réf | jeu | delta | script | note |
|---|---|---|---|---|---|---|---|
| A1 | libellés des 5 ancres | A | texte du canon entier, rien posé dessus | une pastille noire et or (20–22 px) posée sur le mot, 5 sur 5 : « La●o », « Comme●ce », « Rés●rve » | recouvre 48 à 72 % de la hauteur d'encre | 05 | lisibilité ; les deux résolutions. Contraste : « Coin de vente » 4,89 en médiane et 3,74 sur fond clair (p90), sous le plancher de 4,5 sur le toit rose ; « Commerce-écran » 4,4 au p90 |
| B1 | 2400 : bande sous le bandeau haut | B | la scène passe sous la barre | aplat opaque (34,38,49), écart-type 0,00, puis le nom sur ce même aplat jusqu'à y=240 | y 143–240 = 9,0 % de la largeur | 07, 02 | propre au 2400 ; en 1920 la scène est visible |
| B2 | 2400 : fond du dock | B | dégradé transparent vers #070b12 sur la scène | dalle pleine, coupure nette à y=2160 : (83,132,154) vers (33,37,48) | saut 83,7 par ligne (1920 : 2,3) | 07, 02 | même cause que B1 : scène rendue dans 1080x1920 centrée (01) |
| B3 | volumes du haut de scène | B | EN TROP : hors du cadre du canon, sans homologue ; jugé sur la matière | grands blocs gris unis (146,161,180) | écart-type 0,41 contre 32,2 sur une façade du jeu | 07 | pleine largeur, visibles à cause du cadrage large ; lus comme des décors non finis |
| B4 | « Acheter un local » (présence assumée, forme jugée) | B | boutons canon : capitales espacées, centrées, rayon 9 CSS, aucun souligné | lien souligné, bas de casse, calé à gauche, boîte x 13–482, y 266–326 (43,4 % de large) doublée d'un fond à angles droits qui dépasse l'arrondi | grammaire différente (lien web) | 10, 08, recadrage | pas d'homologue strict ; contraste 12,19 correct ; collé sous la bande du nom |
| C1 | marqueurs hexagonaux (turquoise, lilas) | C | — | bords en escalier | environ 3 px (à l'œil, recadrage x6) | — | crénelage |
| C2 | coin bas droit de la carte | C | scène jusqu'au bord | triangle hors carte (138,179,214) contre eau (85,135,158) | 53/255 sur un coin d'environ 50x80 px (taille à l'œil) | 07 | 2400 net, 1920 sous le dégradé |
| C3 | reflet des ronds du dock | C | excentré (38 % / 30 %) : centre 23,31,45, haut-gauche 27,36,51 | centré : centre 28,37,52, haut-gauche 23,31,45 | 4 à 7/255 | 06 | source : CSS `.dockb .rond` |

### Assumés (rendu vérifié)
| élément | rendu |
|---|---|
| chrome haut : ARGENT, manomètre, date | propre. Écarts relevés sans les compter : médaillon 184x117 (partie dorée haute) contre 176x116 ; volute droite non visible et fil de ratio absent (à l'œil) ; losange détaché du médaillon |
| « 10 000 € » sans centimes, aucun fil | propre |
| « CHALEUR », « Froid » | propre, pas de pourcentage |
| « Aube » seule | propre |
| dock Empire · Famille · Filière · Plus, ronds vides | propre |
| bande du nom de district | présente, sans repli |
| un libellé par ancre, sans chiffre | pas de libellé sur libellé (pastilles : A1) |
| taille du nom de district | capitale 13 px, comme CHALEUR du canon (13,8) : égal |

### Arbitrages (non comptés)
- Cadrage de la ville : bloc Verge d'Or = 63,0 % de la largeur dans le canon, 26,5 % en jeu (script 04, témoin : fond « jour » embarqué dans la source canon). À 63 %, les 5 ancres (71 % de large aujourd'hui) prendraient environ 168 % : le cadrage canon ne peut pas les montrer toutes. Décision DA/caméra ; entraîne la surface d'eau nue en bas.
- Nuages blancs en boules, absents du canon. Non classés comme B3 : ils se lisent comme des nuages, une ambiance voulue possible (à l'œil) ; ils passent sous le bandeau et sous « Acheter un local ». Intention inconnue.
- Symboles au-dessus des ancres (hexagone, écusson, maison, carrés, goutte orange, deux petites pastilles sur Labo) : sans contrepartie dans le canon ; leur sens ne se devine pas depuis l'image.
- Le dossier dit « 9:17,5 » pour la référence : elle mesure 1176x2091, soit 9:16.

## 5. Autres résolutions
- 1080x1920 : bandeau, dock et scène plein cadre tiennent ; dock sur dégradé ; A1, B3, B4 présents ; rien de coupé hors bords de scène.
- 1080x2400 : scène identique décalée de 240 px ; ajoute B1 et B2. Rien de coupé.

## 6. Non vérifié
- Fiche, bandeau éphémère, anneau de sélection, pastille « Famille » : non capturés. Il faudrait une capture avec fiche ouverte et un rapport reçu.
- Ambiance de nuit, néons, gyrophare, descente : la capture est à l'Aube. Il faudrait une capture en Soirée.
- Animations (nuages, marqueurs) : deux captures à des instants différents.
- Zoom ou déplacement de la caméra par le joueur (cadrage) : une capture après le geste, ou une décision DA.
- Police : substitution non contrôlée (`fc-match`).
- Taille du coin hors carte, pas d'escalier des hexagones : à l'œil.

## Annexes
### 1. Inventaire de la référence (px 1176x2091)
(valeurs à l'œil ou dérivées du CSS x3) barre 0–156 (52 CSS), liseré laiton ; argent x51 ; médaillon centre (588,120) diamètre 192 ; date à droite ; bandeau éphémère y 238–337 ; scène plein cadre ; fiche (40,1276)–(1136,1780) ; 4 ronds diamètre 138, y 1848–1985 ; libellés y 2009–2028 ; trait actif (261,1988) 42x6.
### 2. Inventaire de la capture (1920 ; 2400 = scène +240 ; bornes de scène à l'œil)
barre 0–142 ; médaillon (448,18)–(632,…) ; bande nom y 230–270 ; « Acheter » (13,266)–(482,326) ; volumes gris y 143–330 ; nuages ; hexagone turquoise (458,370)–(524,444) ; écusson lilas (878,508)–(934,576) ; 5 libellés y 543–694 et leurs pastilles ; Verge d'Or x 452–738 ; quai ; eau ; dock ronds y 1700–1825, libellés 1844–1862, trait (240,1832) 38x5.
### 3. Repères
réf vers capture : x0,9184 (1 CSS = 3 px réf = 2,755 px capture). 2400 = 1920 + 240 en y pour la scène. Scène jeu = fond canon x0,42, origine du recadrage (452,682).
### 4. Scripts et sorties
'''
out=corps
for f in sorted(x for x in os.listdir(M) if x[:2].isdigit()):
    r=subprocess.run(['python3',os.path.join(M,f)],capture_output=True,text=True,cwd=M)
    out+=f'\n#### mesures/{f} (rc={r.returncode})\n```\n{r.stdout}{r.stderr}```\n'
open(os.path.join(D,'rapport.md'),'w').write(out)
print(out[out.index('### 4. Scripts'):])
