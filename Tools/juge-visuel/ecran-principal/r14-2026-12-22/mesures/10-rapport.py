p='rapport.md'; t=open(p).read()
def rep(a,b):
    global t
    assert a in t,a; t=t.replace(a,b,1)
def ligne(debut,new):
    global t
    l=t.split('\n'); i=[k for k,x in enumerate(l) if x.startswith(debut)]; assert len(i)==1,debut; l[i[0]]=new; t='\n'.join(l)
ligne('| capitale du bouton','| capitale du bouton (BLANCHIR / Acheter) | 2,13 % | 2,22 % | 05 / 02 |\n| hauteur du bouton (bords extérieurs) | 9,86 % | 10,09 % | 07, 08 |')
ligne('| hauteur de la barre haute','| filet bas de la barre haute | 13,27 % | 13,06 % | 07 |')
ligne('| B2 |','| B2 | volumes d\'arrière-plan | MAJEUR (B) | décor texturé (écart-type d\'un toit de `fond-jour.png` : 36–50) | blocs gris-bleu unis (RGB 146,160,179) : écart-type 0,4 en 2400, 5–10 en 1920 | matière absente | 05, 07, 08 | Hors du cadre de la référence : conséquence probable de B1. |')
ligne('| B5 |','| B5 | nom « La Lisière » | MAJEUR (B), rendu de l\'assumé | texte du bandeau, homologue de la bande (`.bandeau-alerte`, 11,5 px) : capitale 2,13 %W ; plus petit texte du canon (CHALEUR) : 1,28 %W | 1,20 %W (4,7 px CSS), largeur ≈8,5 %W (estimée) | −44 % contre le bandeau ; −6 % contre CHALEUR | 07, 09 | La présence de la bande est assumée. Le nom est au plancher du canon, et plus petit que les libellés d\'ancre (13 px contre 19 px). Contraste correct (7,5:1). |')
ligne('| B6 |','| B6 | mini-badges du Labo (et badges d\'ancre) | MAJEUR (B) | — (couche absente du canon) | mini : Ø 18 px = 6,5 px CSS ; principaux : Ø ≈21 px = 7,6 px CSS | glyphe illisible à taille réelle (jugement, c-badge.png) | 06 | La silhouette du mini-badge fait environ la moitié du disque (à l\'œil) ; le principal se réduit à un anneau et un point. |')
ligne('| C1 |','| C1 | bouton, largeur | MINEUR (C) | BLANCHIR 26,45 %W | 46,67 %W | +76 % | 07, 08 | Libellé plus long. Fond, bord, capitale, hauteur conformes ; rayon semblable à l\'œil (non mesuré). |')
ligne('| C2 |','| C2 | marge gauche du bouton et du nom | MINEUR (C) | ARGENT 4,17 %W ; fiche ≈3,4 %W | 1,2 %W (x=13–14) | ≈−3 pts | 07, 08 | Pas alignés sur ARGENT. |')
ligne('| C3 |','| C3 | bouton sur l\'hexagone turquoise (1920) | MINEUR (C) | marque entière : 75 px de haut (2400) | 71 px : la pointe haute passe sous le bouton | 4 px (5 %) masqués | 07 | Profil par ligne : 4,6,12,14 px en 2400 ; en 1920 la marque commence coupée à plat. Bouton aussi collé sous la bande (0–1 px). Perceptible seulement côte à côte. |')
ligne('| C7 |','| C7 | fond du dock (1920) | MINEUR (C) | mélange sRGB attendu 19,30,39 | 21,35,46 | B +7/255 | 04, 06, 07 | Très loin d\'un mélange linéaire (34,56,67) : simple nuance. |')
rep('- 1080×1920 : rien de coupé ; bouton tangent à l\'hexagone (C3).','- 1080×1920 : rien hors cadre ; la pointe de l\'hexagone turquoise passe de 4 px sous le bouton (C3).')
rep('bandes pleines en 1080×2400 | présentes (y≈143–240 et 2160–2400)','bandes pleines en 1080×2400 | présentes (y=143–240 et 2160–2400, script 08)') if 'bandes pleines en 1080×2400 | présentes (y≈143–240 et 2160–2400)' in t else None
i=t.index('## Annexes'); t=t[:i]
t+='''## Annexes
### 1. Référence (1176×2091, % de la largeur)
| id | partie | bbox / taille | remplissage, texte |
|---|---|---|---|
| P1 | barre | y 0–13,3 | verre charbon, filet laiton ; ARGENT à x 4,2 |
| P2 | médaillon | Ø 16,3 | anneau laiton ; CHALEUR capitale 1,28 |
| P3 | bandeau | y≈20–29 | voile sombre, capitale 2,13, mots or |
| P4 | scène | plein cadre | gros plan, Verge d'Or 60,6 de large, nuit |
| P5 | fiche | x 3,4–96,6 | titre or serif, 3 cases, CTA or + 2 boutons-filets (26,45 × 9,86) |
| P6 | dock | 4 ronds Ø 11,7, pas 17,35 | libellés capitale 1,62, à 6,25 du bas |

### 2. Capture 1920 (1080×1920)
| id | partie | bbox / taille | remplissage, texte |
|---|---|---|---|
| Q1 | barre | y 0–13,1 | charbon translucide |
| Q2 | médaillon | Ø 17,4 | « Froid / CHALEUR » |
| Q3 | bande district | y≈230–268 px | voile sombre, « La Lisière » capitale 1,20 |
| Q4 | bouton | x 13–516, y 266–374 px | 13,22,34, bord 52,59,69, capitale 2,22 |
| Q5 | scène | plein cadre | vue d'ensemble, aube, Verge d'Or 26,1 de large ; blocs, nuages |
| Q6 | marques | 3 hexagones et 3 symboles, 5 libellés (capitale 19 px), badges Ø 16–21 px | |
| Q7 | dock | ronds Ø 11,5, pas 17,34 | conforme |

Couche globale : palette et luminance non comparées (référence de nuit, captures à l'aube) ; voir §6.

### 3. Repères
% = px/1176 (réf), px/1080 (jeu) ; haut ancré en haut, dock ancré en bas ; 1 px CSS = 2,755 px jeu.
`mesures/fond-jour.png` (extrait de la source HTML) est un témoin secondaire de scène : même décor, échelle 0,43 en jeu (résidu 12,1/255). La fenêtre de recherche de 03 a été resserrée à la main ; le premier passage (mauvais endroit, résidu 35,7/255) sert de contrôle négatif.

### 4. Scripts et sorties (`mesures/`)
Les mesures CHALEUR de 07 (seuil) et 08 sont fausses (fond compté) ; la valeur retenue (15 px, lignes 155–170) vient de 09.
'''
import glob,os
for f in sorted(glob.glob('mesures/*.out')):
    t+=f'\n**{os.path.basename(f)}**\n```\n{open(f).read().rstrip()}\n```\n'
open(p,'w').write(t)
