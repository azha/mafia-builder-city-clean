# Juge visuel ⊥ — ⑤ La décision du jour — r3 — 22/12

## Verdict : NON APPROUVÉ
La table, la carte et le CTA sont là et justes en couleur. La rangée « Laisser sur le tapis » manque, une phrase et une barre d'onglets sont en trop, et le cachet recouvre le titre.

Correspondance des classes : **A** = BLOQUANT (élément ou geste absent, ou en trop, qui change la lecture) ; **B** = MAJEUR, ou écart perçu par un joueur ; **C** = MINEUR (pixel ou nuance).

## Contrôle positif : ce que l'instrument trouve ÉGAL
| grandeur | réf | jeu | script |
|---|---|---|---|
| CTA, or haut / bas | (222,189,111) / (145,113,39) | (222,190,111) / (145,112,39) | mesures.py |
| Liseré or du panneau | (176,141,62) | (176,141,61) | mesures.py |
| Cachet, centre | (177,56,36) | (178,57,37) | mesures.py |
| Carte, haut / bas | (244,234,207) / (219,204,162) | (244,234,206) / (218,202,160) | mesures.py |
| Pastille pleine | (147,64,44) | (147,64,42) | mesures.py |
| Carte, largeur × hauteur | 634×763 | 634×764 | jeton_carte.py |
| Jeton, diamètre | 152 | 150 | jeton_carte.py |
| « modérée », boîte d'encre | w142 h29, cx209 | w142 h30, cx209 | mesures.py |
| Titre de table, capitale « C » | 25 | 25 | geo.py |
| Titre du CTA, largeur | 796 | 795 | mesures.py |
| Sous-texte CTA, capitale | 17 | 17 | caps.py |
| Feutre à décalage égal (+100 à +1100 sous le liseré) | ex. +500 : (26,69,48) | (26,69,48), écart max 6 | verdict.py |

## 0. L'écran selon la maquette
- **But** : lire la carte du jour, voir ce qu'elle pèse, puis la trancher ou la laisser.
- **Ordre de lecture** : la carte crème, le CTA laiton, puis le titre gravé or et le jeton.
- **Zones** : HUD transparent sur la scène ; tapis de feutrine qui monte jusqu'au bas de l'écran (carte, jeton, rangée « Laisser », CTA).
- **Identité** : feutre vert à liseré or, carte posée de biais avec son ombre, cachet rouge, jeton laiton, deux choix (laisser ou agir).

## 4. Lecture globale
La table, la carte inclinée, le cachet, le jeton et le CTA se reconnaissent au premier regard. Les couleurs sont fidèles.
Le joueur ne voit plus le second choix, « Laisser sur le tapis ». À sa place, une phrase en italique explique une règle.
Sous le CTA, une barre de navigation avec quatre ronds vides ajoute une zone que la surimpression n'a pas.
Le cachet mord sur « AUJOURD'HUI ». Le HUD devient une bande noire opaque, avec un paraphe gris sur la somme.
La carte et le panneau, sans ombres, paraissent collés à plat.
Trois écarts de tête : A1, A3, B1.
Couche globale (verdict.py) : luminance du panneau 115,2 → 109,3 ; densité de contours 0,091 → 0,074 (écran entier 101,7 → 97,3 et 0,079 → 0,061). Palette du panneau : deux verts sombres ≈ 41 % → 40 %, crèmes ≈ 30 % → 31 %.

## 3. Écarts
| # | partie | classe | réf | jeu (2400) | delta | script | note |
|---|---|---|---|---|---|---|---|
| A1 | rangée « LAISSER SUR LE TAPIS / elle revient à la prochaine session… » | A | 2 filets y1626 et y1771, libellé et sous-texte | aucun filet entre carte et CTA, aucun libellé | ABSENT | verdict.py §1 | Geste absent. Non listé dans les assumés. |
| A2 | ligne italique « Tactique — trancher ne touche pas à votre décision structurelle. » | A | absente (0 occurrence dans la source) | y≈1897–1930, beige, 5,67:1 | EN TROP | verdict.py, grep | Occupe la place de la décision « laisser ». |
| A3 | barre d'onglets EMPIRE/FAMILLE/FILIÈRE/PLUS | A | absente, le feutre et le CTA finissent l'écran | y≈2180–2350 sur fond (13,20,30) | EN TROP (≈ 10 % de la hauteur) | verdict.py §2 | Les 4 disques ne contiennent aucune icône : min (17,25,38), max (29,38,53). Même chose en 1920. |
| B1 | cachet sur le titre gravé | B | bas des lettres y780 ≤ haut du cachet y780, recouvrement 0 | cachet dès y1045, titre jusqu'à y1053 | recouvrement 8 px sur 25 de capitale, le « A » d'AUJOURD'HUI est mordu | verdict.py §3 | Lisibilité. Le titre servi est plus long (978 px contre 835, soit 91 % de la largeur). |
| B2 | fond du HUD | B | transparent sur la scène, (33,47,63) à y100 | bande opaque (14,21,30), filet or y141–142 | delta 19/26/33 ; filet EN TROP | geo.py, verdict.py §4 | Fond. |
| B3 | paraphe gris sur la somme | B | absent | bbox (12,56)-(77,77), (69,71,73), identique en 1920 | EN TROP ; boîtes chevauchées avec « 10 000 » sur 28×6 px | verdict.py §4 | Ressemble à un artefact ou à un élément de fond mal placé. |
| B4 | losange or sous le manomètre | B | absent | bbox (531,215)-(549,232) | EN TROP | verdict.py §4 | |
| B5 | textes du HUD | B | somme : largeur 220, chiffre h40 ; moment : capitale 41 ; « ARGENT » espacé, largeur 142 | somme 144, h36 ; « Aube » 29 ; « ARGENT » 107 sans interlettrage ; « JOUR n » 147 → 79 | moment −29 %, somme −10 % en hauteur, ARGENT −25 % en largeur | mesures.py, caps.py | Chaînes différentes : les largeurs ne sont qu'indicatives, sauf « ARGENT ». |
| B6 | coin de la carte | B | losange empilé sur « TACTIQUE » serif, capitale 16 | losange à gauche, « TACTIQUE » en ligne et en sans, capitale 21 | disposition différente, +31 % | caps.py, crops | |
| B7 | ombre portée et halo or de la carte | B | feutre sous la carte (20,37,24), ratio/feutre lointain 0,62 | (24,66,46), ratio 1,43 | ombre ABSENTE (ou quasi) | caps.py, verdict.py | La carte perd son relief. |
| B8 | ombre du panneau sur la scène | B | luminance à −8 px : 39,8, soit 0,37 de celle à −120 | 82,6, soit 0,78 | ombre ABSENTE | verdict.py | La scène diffère : la comparaison porte sur le ratio interne. Le bord supérieur du tapis se détache mal des fenêtres. |
| B9 | bordure de la carte | B | filet sombre ≈ 3 px (107,74,18), anneau crème ≈ 14 px (251,243,220), filet or | bande or-brun ≈ 6 px (138,106,44), crème ≈ 4 px (236,224,191), filet or | crème réduite d'environ 2/3, bord extérieur plus épais et plus clair | jeton_carte.py, crops2.py | Matière. |
| B10 | boîte du CTA | B | h252, sous-texte sur 2 lignes | h171, 1 ligne | −32 % | geo.py | Le bouton principal est nettement plus petit. |
| C1 | texture d'anneaux du feutre | C | variation locale 1,24 / 0,61 | 0,06 / 0,05 | aplat lisse | mesures.py | |
| C2 | ombre du texte gravé (titre) | C | présente | absente | — | crop_top_card.png (vu à l'œil) | |
| C3 | tirets du jeton | C | 19 | 10 | −9 | jeton_carte.py | |
| C4 | chiffre « 1 » | C | gras, 42×44 | maigre, 37×42 | graisse | mesures.py | |
| C5 | écart pièce → « LIBRE » | C | 29 px | 10 px | −19 px | jeton_carte.py | Bloc tassé. |
| C6 | petit texte du jeton | C | sauge (141,169,150) | beige (185,173,146) | +44/+4/−4 | verdict.py | |
| C7 | diamètre des pastilles | C | 28 | 23 | −18 % | geo.py | |
| C8 | « PORTÉE / URGENCE », capitale | C | 17 | 20 | +18 %, sens inverse de C7 | caps.py | |
| C9 | titre du CTA, capitale | C | 43 | 38 | −12 % | caps.py | |
| C10 | largeur du CTA | C | 988 (x46–1034) | 1010 (x35–1045) | +2 % | geo.py | |
| C11 | anneau du manomètre | C | ⌀194, cercle noir extérieur marqué | ⌀184, halo doux | −5 % | geo.py | Diamètre pris sur une rangée, indicatif. |
| C12 | arrondis de la carte et du panneau | C | lisses, le liseré suit l'arrondi | crénelage ; liseré du panneau interrompu dans l'arrondi | — | crop_edge/bl/seam.png (vu à l'œil) | |

### Assumés
Titre de carte (« Des rapports à lire ») et jauges (modérée, faible, 2/3 et 1/3) : données fabriquées, rendues proprement, sans repli visible.

### Arbitrages (non comptés)
- Police : Noto dans la référence, DejaVu en jeu.
- « AUJOURD'HUI » au lieu de « CE SOIR », « Aube / Jour 1 / Froid / 10 000 € » : données ou moment de session. La longueur du titre contribue à B1.
- **Contraste du sous-texte du CTA sous le plancher de 4,5:1** : 3,11 en jeu et 3,22 dans la maquette. Le jeu est fidèle ; c'est la maquette qui ne tient pas le plancher.

## 5. Autres résolutions
**1080×1920** : tient comme la capture 2400.
- Zone du panneau recalée sur le liseré : 0,15 % de pixels différents (coin haut droit, scène visible derrière).
- Barre d'onglets : 0 % de différence.
- Rien de coupé dans le panneau, et tous les écarts ci-dessus s'y retrouvent.
- Le panneau recouvre en partie l'enseigne « LE VERGE D'OR » de la scène, comme la maquette recouvre le bâtiment.

## 6. Non vérifié
- États 5 à 8 (rien ne se détache, budget pris, tranchée, déjà laissée) : aucune capture en jeu. Il faudrait une capture par état.
- Pourquoi « Laisser » est absent : il peut s'agir d'une condition liée à la carte fabriquée. Une carte réellement servie, ou la règle d'affichage, trancherait. Vu à l'écran, c'est un A.
- Geste d'appui long, appui sur les onglets, animations : non observables sur une image fixe. La source déclare des `@keyframes` ailleurs ; aucune règle `animation` n'a été trouvée sur les éléments de ce tapis.
- Nature du paraphe (B3) et du losange (B4) : indéterminable depuis les pixels.
- Familles de police exactes : un `fc-match` trancherait.

## Annexes
**1-2. Inventaires (px, largeur 1080)**
| partie | réf | jeu 2400 |
|---|---|---|
| HUD (somme, manomètre, jour) | y 40–230, transparent | y 0–232, bande opaque à 0–142 |
| Panneau | haut y678, finit à y≈2095 (1420 px) | haut y973, finit à y2400 (onglets compris) |
| Titre gravé | y750–775, x119–954 | y1028–1053, x51–1029 |
| Carte | x83–717, h763, −1,5° | x83–717, h764, même inclinaison |
| Cachet | haut y780, ≈ ⌀130 | haut y1045, ≈ ⌀130 |
| Jeton | x806–958 | x807–957 |
| Rangée Laisser | y1626–1773 | absente |
| Ligne italique | absente | y≈1897–1930 |
| CTA | x46–1034, y1802–2054 | x35–1045, y1959–2130 |
| Onglets | absents | y≈2180–2350 |

**3. Repères** : échelle ×1 en largeur. En y, alignement par parties : liseré réf 678 = jeu 973 (2400) = 493 (1920) ; carte réf y834 = jeu y1104.

**4. Scripts** (`mesures/`) : `mesures.py` (encre, couleurs, grain), `geo.py` (boîtes, manomètre, cachet, HUD), `caps.py` (capitales, ombres), `verdict.py` (filets, onglets, recouvrement, HUD, profils, contrastes, 1920, couche globale), `jeton_carte.py`, `crops.py` et `crops2.py` (planches). Chaque script imprime la taille des images. Trois valeurs de ces scripts sont écartées : le « cachet » de `geo.py` (il englobe la carte), les « coin panneau » et « bord carte ext » de `mesures.py` (points mal placés), et les premiers contrastes de `mesures.py` (remplacés par ceux de `verdict.py`).
