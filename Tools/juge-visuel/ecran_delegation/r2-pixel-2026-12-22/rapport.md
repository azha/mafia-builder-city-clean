# Juge visuel ⊥ — ㉜ Ce que vous avez confié — r2-pixel — 2026-12-22

## Verdict : NON APPROUVÉ
Le panneau de ㉜ est conforme au cadre 73 aux écarts C près (E9-E12, E15). Le seul écart B propre à l'écran est E1 (carte 4 coupée en 1080×1920) ; les B E2-E6 appartiennent au bandeau commun.

Images : `mafia-unity-F/Tools/juge-visuel/passe-totale-v3-p1-2026-12-22/` 21-ouverture (2400 et 1920) et 22-bas (1920).
Commit bdcc67ad : relayé par le mandat ; c'est la tête de mafia-unity-F, INDEX.md ne le porte pas.
Référence : cadre 73 re-rendu depuis l'atelier HEAD (`maquette/cadre-73.png`). Comparé à la référence commitée (sha256 7b12c55f, conforme au dossier), les zones qui diffèrent sont le bandeau haut et le bas du cadre ; le panneau entre y=434 et y=1780 est identique au pixel.

## Contrôle positif — ÉGAL (scripts 01, réf → jeu 2400)
| grandeur | réf | jeu |
|---|---|---|
| titre, encre l×h | 938×44 | 937×44 |
| sous-titre | 826×27 | 826×27 |
| jeton, libellé L1 | 268×26 | 267×25 |
| jeton, mention | 418×23 | 417×23 |
| « Les tournées » | 232×27 | 231×28 |
| « vous » | 75×17, (143,223,228) | 75×18, idem |
| maîtrise, largeur | 246 | 246 |
| « EN CONFIER UNE » | 352×27 | 351×26 |
| fond tête / corps haut / corps bas / bas | | delta ≤ 2/255 |
| jeton / plaque / cran / pastille | | delta ≤ 4/255 |
| bord de plaque, liseré haut (script 05) | (56,67,78), (47,54,62) | (56,66,77), (46,55,65) |
| CTA éteint contre `.sv-geste.mort` (cadre 77) : fond, bord, texte | (28,20,20) (74,58,58) (152,121,121) | (28,22,22) (73,59,59) (152,121,121) |

## 0. L'écran selon la maquette
But : voir qui tient les quatre charges et en confier une par jour. Lecture : titre, jeton or, quatre plaques, phrase du bas, CTA. Identité : jeton or, plaques à cran, « vous » cyan, titres en serif, bas fixe avec phrase en italique.

## 4. Lecture globale
En 2400, l'écran se lit comme la maquette : mêmes zones, mêmes couleurs, même ordre de lecture.
En 1920, la quatrième charge est coupée à l'ouverture, alors que l'écran annonce « Quatre choses ».
Le bandeau haut est nettement plus petit et moins espacé que la maquette, et il porte des éléments en trop (filet or, losange, boucle grise sur le montant).
Le CTA est éteint (compte neuf, rien de prêt) : cet état n'est pas dessiné.

## 3. Écarts
| # | partie | classe | réf | jeu | delta | script | note |
|---|---|---|---|---|---|---|---|
| E1 | plaque 4, 1920 ouverture | B | 4 plaques entières | 92/137 px visibles, sous-texte et maîtrise tranchés | -45 px | 04, crop-coupe-1920.png | Panneau de 1267 px contre 1668 à la référence. 22-bas montre que le défilement rend la carte accessible |
| E2 | bandeau, montant | B (commun) | chiffre 40 px (référence commitée : 36) | 32 px | -20 % (commitée : -11 %) | 04, 05 | le moment (« Aube ») est aussi visiblement plus petit : estimé, lettres différentes |
| E3 | bandeau, ARGENT / CHALEUR | B (commun) | 143 / 146 px de large (commitée : 134 / 146), interlettrage large | 107 / 120 px, serré | -25 / -18 % (commitée : -20 / -18 %) | 03, 05 | capitales 21 → 19 et 22 → 20 px ; « JOUR » serré aussi, à l'œil |
| E4 | boucle grise sur « 10 000 € » | B (commun) | absente | trait et boucle x≈13-76, y≈57-73, touche le « 1 » | en trop | zoom-marque.png | |
| E5 | filet or et losange sous la jauge | B (commun) | absents | filet y=142 sur toute la largeur, losange y≈224 | en trop | 03, pair-hud.png | |
| E6 | jauge, mot de chaleur | B (commun) | « Tiède » sous le pivot (encre dès y=136) | « Froid » traverse le pivot et l'aiguille (encre dès y=122) | chevauchement | 03, pair-hud.png | |
| E7 | barre de défilement, 1920 | C | absente | trait or x=1071-1075, y=576-1322 | en trop | 03 | absente en 2400 |
| E8 | 1920 après défilement (22-bas) | C | sans objet | défilement de 44 px, jeton rogné d'environ 8 px en haut, bord compris | -8 px | 03 | 44 - 36 px d'écart filet→jeton ; comportement normal d'un défilement |
| E9 | phrase du bas, coupure | C | « — et rien / ne se fait » | « — et / rien ne se fait » | L1 977 → 906 px | 01 | même corps (h 31 → 30) |
| E10 | tête, hauteur | C | 170 px | 162 px | -8 px sous le sous-titre | 01 | |
| E11 | bas, respirations | C | filet→phrase 39, phrase→CTA 38 px | 30 et 33 px | -9 / -5 px | 01 | |
| E12 | filets tête et bas, épaisseur | C | 3 et 7 px | 4 et 8 px | +1 px | 01 | couleurs égales |
| E13 | anneau de la jauge | C (commun) | diamètre 194 px (commitée : 194) | 184 px, avec un anneau intérieur en plus | -5 % | 03, 05 | |
| E14 | décor de scène | C | luminance moyenne 9,5 | 6,7 | -2,8 | 04 | silhouettes à peine visibles |
| E15 | titres « L'embauche », « L'approvisionnement » | C | 211 / 376 px | 218 / 383 px, espace visible après l'apostrophe | +7 px | 05 | « Les tournées » égal (232 / 231) |

### ASSUMÉ
- HUD 10 000 €, Jour 1, Aube, Froid : données.
- Quatre « vous apprenez encore » : maîtrise d'un compte neuf.
- Lien « à confier » absent : arbitrage acquis (cadre 78 retiré).

### ARBITRAGE
- A1. CTA : la maquette 73 montre un CTA or actif avec « vous ne la ferez plus vous-même ». Le jeu montre un CTA éteint avec « aucune n'est encore prête », sous un jeton or actif. Ni ce texte ni cette combinaison ne figurent dans les cadres 73-77. Le style éteint est fidèle au cadre 77. Faire dessiner l'état du premier jour par l'atelier.
- A2. Barre d'onglets (EMPIRE, FAMILLE, FILIÈRE, PLUS) : absente de la maquette de ㉜. Ses quatre médaillons sont vides, sans pictogramme ; à vérifier contre la maquette du composant. Elle réduit aussi la hauteur disponible (E1).

## 5. Autres résolutions
- 1080×2400 : tient ; le vide sous les plaques est le reflux attendu.
- 1080×1920 : E1, E7, E8. Titre, jeton, phrase et CTA entiers, rien hors cadre en largeur.

## 6. Non jugé
- CTA or actif (aucune image de cet état).
- Cadres 74 à 77 : confier, charges confiées, reprise, déjà tranché.
- Animation : une seule capture par état.
- Fidélité du bandeau et de la barre d'onglets à leur propre maquette de composant.

## Annexes
1-2. Inventaire (réf / jeu 2400, px, scripts 01 et 05) : tête 434-604 / 504-666 ; jeton 643-815 / 706-878 ; plaques au pas de 153,7 / 154,5 px à partir de 851 / 914 ; filet du bas 1780 / 1849 ; CTA 1938-2043 / 1994-2098 ; barre d'onglets absente / 2150-2400 (relevé à l'œil). Couleurs : voir `mesures/01_geom_couleurs.out`.
3. Repères : X 1:1 (1080 px = 300 CSS). Y ancré sur le haut du panneau pour tête, jeton et plaques, sur son bas pour la phrase et le CTA.
4. Scripts et sorties : `mesures/01`, `03`, `04`, `05` (.py et .out), `02_crops.py`.
