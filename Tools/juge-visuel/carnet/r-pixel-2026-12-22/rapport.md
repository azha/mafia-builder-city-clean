# Juge visuel ⊥ — ㉞ Les ordres du soir — r-pixel — 2026-12-22

## Verdict : NON APPROUVÉ
A = 2, B = 9, C = 13 (si le composeur « PROPOSÉ » ne fait pas foi : A = 1, B = 7 ; A1, B6, B7 tombent). Le carnet de papier et le pied sont reconnaissables, mais le joueur neuf ne voit pas pourquoi il ne peut pas lancer, et le carnet est tronqué par un panneau absent de la maquette.

## Contrôle positif — ÉGAL (`mesures/mesures.txt`, `mesures2.txt`)
| grandeur | réf | jeu |
|---|---|---|
| fond décor | (5,8,13) | (4,7,14) |
| fond bloc titre | (31,28,23) | (28,28,22) |
| fond corps | (26,24,21) | (28,26,23) |
| fond pied | (20,26,33) | (22,28,34) |
| encre du titre | (240,223,196) | (240,223,196) |
| filet sous titre | (59,53,44) 3 px | (59,53,42) 4 px |
| filet de pied | (44,54,64) 7 px | (42,53,64) 7 px |
| hauteur du bouton | 105 px | 104 px |
| capitale du libellé bouton | 33 px | 33 px |
| bouton désactivé vs cadre 88, fond / encre | (28,20,20) / (152,121,121) | (28,22,22) / (152,121,121) |
| pastille de rang | 54x54 | 54x54 |
| pas des rangées | 93,6 px | 97 px (+4 %) |
| contraste compteur | 4,62 | 4,89 |
| haut du bloc titre, % de hauteur (`mesures3.txt`) | 20,6 % | 21,0 % (2400 et 1920) |
| largeur et marge de la feuille et du bouton | x 50-1030 | x 46-1034 (dans la tolérance) |

## 0. L'écran selon la maquette
But : composer sa soirée et la lancer. Lecture : titre, grande feuille crème du carnet (héros), phrase du lieutenant, bouton « Lancer la soirée ». Identité : feuille crème réglée à 8 lignes visibles d'un coup, pastilles numérotées, voix du lieutenant, pied bleu nuit à bouton or. L'état vide du composeur ajoute : « il faut au moins quatre ordres » et la liste de ce qu'on peut poser, avec boutons.

## 4. Lecture globale
Titre, feuille et pied sont là, dans le bon ordre. Mais un grand panneau sombre « verrouillé » s'intercale et devient le 3e élément lu ; il parle d'une fonction indisponible avant d'avoir dit comment utiliser celle-ci. La raison du bouton grisé et les ordres possibles sont cachés au fond d'un défilement interne à la feuille. En 9:16, seules 4 lignes sur 8 se voient. La voix du lieutenant a disparu.

## 3. Écarts
### A / B
| # | classe | réf | jeu | mesure / note |
|---|---|---|---|---|
| A1 | A | composeur-0 : « Il faut au moins quatre ordres » et « Vous pouvez déjà poser » visibles sans geste, sous le compteur | sous les 8 lignes vides, hors de la fenêtre de la feuille, à 2400 comme à 1920 ; visibles seulement après défilement | captures 132 / 133. Le bouton grisé reste sans explication à l'écran |
| A2 (à 1920) | A | cadre 85 : en-tête et 8 lignes visibles d'un coup, pas de défilement interne | à 1920, feuille de 522 px, 4 lignes puis coupe (à 2400 l'en-tête et les 8 lignes sont visibles) ; au défilement, « Carnet du soir » et « Poser un ordre » sortent de vue | `mesures2.txt` ; cause liée à B2 |
| B1 | B | voix du lieutenant au pied (y 1826-1900, 2 lignes, contraste 15,7), sur tous les cadres 85-91 | absente | `mesures.txt` « voix lieutenant » (le composeur, sans pied, n'en a pas : à arbitrer) |
| B2 | B | aucun panneau entre feuille et pied ; « Rejouer » est une vue à part (cadres 88-89) | panneau « Ce qui s'ouvrira plus tard / Rejouer une soirée — verrouillé », y 1624-1890 (266 px) | `mesures2.txt` |
| B3 | B | « Les ordres de ce soir » (cadre 85 et composeur) | « Les ordres à lancer » | captures |
| B4 | B | « Entre quatre et huit gestes, dans l'ordre où ils partiront. » | « aucun ordre posé — entre quatre et huit, dans l'ordre où ils partiront » (minuscule initiale, « gestes » et point manquants) | captures |
| B5 | B | bouton bloqué : la mention de droite dit la raison (cadre 86 « deux ordres se bloquent », cadre 88 « pas encore possible ») | « une fois partie, on ne la reprend pas » alors que le bouton est inactif | captures |
| B6 | B | composeur-0 : intertitre or, une rangée par type avec nom, nombre de cibles, bouton ; types sans cible grisés « rien à viser pour l'instant » | deux lignes de texte gris sans hiérarchie (« Vous pouvez déjà poser » / « Faire l'entretien — 5 cibles »), ni bouton ni type grisé | captures 133 ; dépend de la maquette « PROPOSÉ » |
| B7 | B | composeur-0 : « Poser un ordre » plein or, geste principal (boîte dans `mesures3.txt`) | petit cadre au trait, 311x48 px, sur la ligne 1 ; se lit comme une étiquette secondaire | `mesures3.txt` |
| B8 | B | « Carnet du soir » : capitale 27 px, largeur 276 px | capitale 35 px (+30 %), largeur 375 px (+36 %) | `mesures2.txt` |
| B9 | B | chiffre d'une pastille vide (83,77,65) sur (203,191,164) : 4,6:1 | (122,112,85) sur le même fond : 2,7:1, sous le plancher et sous la maquette | `mesures3.txt` |

### C (à corriger aussi)
| # | réf | jeu |
|---|---|---|
| C2 | haut du bloc → titre 45 px | 56 px |
| C3 | titre → sous-titre 28 px | 19 px |
| C4 | sous-titre (154,143,120) | (185,173,146) |
| C5 | capitale « L » du titre 32 px | 34 px (+6 %) |
| C6 | filet de titre → feuille 36 px | 29 px |
| C8 | coins arrondis | coins vifs |
| C9 | ombre sous la feuille (19,17,16) | aucune (24,22,20) |
| C10 | papier (239,231,214) | (229,224,208), delta 10/7/6 |
| C11 | filet sous « Carnet du soir » (4 px, (203,191,164)) | absent |
| C12 | compteur très espacé, capitale 18 px | peu espacé, 21 px |
| C13 | « — rien — » italique, centré (x 510-653) | droit, à gauche (x 159) |
| C14 | lignes vides : cadre pointillé discret, pastille en retrait (x 125) | pas de cadre, pastille x 78 |
| C16 | pas de barre de défilement | barre visible à droite de la feuille |

### ASSUMÉ
Bandeau, onglets, annonce « Lt. Voss » (121), valeurs du compte neuf : rendus sans trou.

### ARBITRAGES
1. Deux maquettes pour cet écran : série 6 (feuille crème, pied, voix) et composeur 34 (panneau de verre sur la ville, « PROPOSÉ »). Le jeu mêle la feuille de la première aux mots de la seconde. A1, B6 et B7 s'appuient sur la seconde : à confirmer. Si seule la série 6 fait foi, B6 et B7 tombent et A1 reste sur B5 (raison du blocage non dite).
2. « — rien — » : la maquette est à 2,16:1 (encre (168,158,136)), le jeu à 4,89:1 (encre (103,93,77)). Garder le jeu (plancher 4,5:1).
3. Polices substituées (Noto / DejaVu).

## 5. Autres résolutions
- 1080x2400 : rien hors cadre ; A1, A2 (défilement interne), B1-B8.
- 1080x1920 : rien ne déborde horizontalement ; zone ville réduite (bloc titre toujours à 21 %) ; feuille réduite à 522 px, 4 lignes sur 8, ligne 5 coupée (A2). Le panneau verrouillé garde sa taille.

## 6. Non vérifié
- Carnet rempli, « Sur quoi ? », états bloqués (cadres 86-87), lancement : aucune capture. Il faut des captures après avoir posé 1, puis 4 ordres.
- Vues « Rejouer », « En ville », « Ce qui arrive » (cadres 88-91) : aucune capture, et aucun accès visible depuis cet écran ; à confirmer par le chemin joueur.
- Capture 014 (fixture hors chrome) : sous-titre « le carnet n'a pas encore été ouvert » et panneau « ce n'est ni « aucun ordre » ni « pas de réponse », c'est « pas encore » ». Texte de développeur ; non compté faute de savoir si un joueur peut voir cet état (chargement). A vérifier ; si oui, c'est un B de plus.
- Geste réel, taille tactile effective, animation : non mesurables sur image fixe.

- Une recherche du mot « composeur » dans les docs du back a affiché une ligne de notes d'implémentation (table i18n du carnet) ; aucun rapport de juge lu, aucun écart n'en dépend.

## Annexes
- Couche globale (sous le bandeau, `mesures3.txt`) : part de crème réf 45,4 %, jeu 48,9 % (2400) et 37,2 % (1920) ; luminance 125,5 / 128,2 / 104,7.
- Inventaire réf : bloc titre y 434-607 ; feuille y 643-1525 ; voix y 1826-1900 ; bouton y 1938-2043.
- Inventaire jeu (2400) : bandeau/ville 0-504 ; bloc titre 504-665 ; feuille 694-1595 ; panneau verrouillé 1624-1890 ; filet de pied 1919 ; bouton 1958-2062 ; onglets (chrome) sous 2115.
- Repères : largeur 1080 des deux côtés, échelle 1, alignement vertical par parties.
- Images : `mesures/cote-a-cote.png`, `mesures/ref/planche-ref.png`, `mesures/ref/planche-composeur.png`. Scripts : `mesures/mesures.py`, `mesures2.py`, `mesures3.py` (sorties en `.txt`).
