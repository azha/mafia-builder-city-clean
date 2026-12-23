# Juge visuel ⊥ — compte (㉒ Le coffre, ㉓ La vitrine) — r-pixel-2026-12-22

Classes du mandat de campagne : A = absent ou lecture changée ; B = perçu par un joueur ; C = pixel ou nuance.

| écran | verdict | A | B | C |
|---|---|---|---|---|
| ㉒ Le coffre | NON APPROUVÉ | 6 | 5 | 2 |
| ㉓ La vitrine | NON APPROUVÉ | 1 | 6 | 8 |

Le partage entre A et B est celui de ce juge ; le mandat les traite comme une seule classe perçue.

---

# ㉒ « Profil / Le coffre » — NON APPROUVÉ
Attribution cadre 95 ↔ écran « déduite » (par titre) dans INDEX et `mandat-㉒.md` : les écarts ne valent que si le cadre 95 est la référence.
La capture n'est pas l'écran de la maquette : l'objet « coffre » a disparu au profit d'une fiche de profil à boîtes.

## Contrôle positif
- Fond du panneau : réf (30,37,44) / jeu (30,36,44), delta 1 (`mesures.py`).
- Largeur commune 1080 et appariement validé par ce fond. C'est la seule grandeur égale : presque aucune partie de la maquette n'a d'homologue (le contrôle positif riche est celui de ㉓, même instrument).

## 0. L'écran selon la maquette
But : voir ce que l'on possède, l'état du compte, et fermer le coffre. Ordre de lecture : plaque au cadran doré et nom, puis les quatre tuiles dorées, puis les rangées et le bouton or.
Identité : porte d'acier rivetée ; cadran doré ; quatre tuiles ; rangées à poignée ; « FERMER LE COFFRE ».

## 4. Lecture globale
En jeu l'œil lit « LE PROFIL », l'indicatif du compte en très grand, puis une pile de boîtes grises dont trois en pointillé « pas encore ».
Aucun des cinq traits d'identité n'est présent. L'écran dit surtout ce qu'on ne peut pas faire.

## 3. Écarts
| id | classe | écart | mesure (px image) |
|---|---|---|---|
| 22-A1 | A | Porte du coffre absente (cadre intérieur et deux rangs de rivets) | réf x 25–1055, y 455–2075 ; jeu : aucun cadre (`boites.py`) |
| 22-A2 | A | Plaque d'identité et cadran doré absents ; remplacés par titre « LE PROFIL » et indicatif centrés ; « JOUR N · VOTRE COFFRE » absent | réf plaque x 61–1019, y 473–674 ; jeu titre y 541–577 (`boites.py`, `mesures.py`) |
| 22-A3 | A | Quatre tuiles Argent / Marks / Extras / Palier absentes | réf y 706–787 (`boites.py`) |
| 22-A4 | A | Bascule « On vous explique encore » absente (geste perdu) | réf rangée y 1391–1548 (`boites.py`) ; jeu : aucune (image) |
| 22-A5 | A | Bouton « FERMER LE COFFRE · cette session seulement » absent (geste perdu) | réf y 1943–2032 ; jeu : y 1514–2150 sans contrôle (`boites.py`) |
| 22-A6 | A | Rangée « Ce qui s'ouvre ensuite · verrouillé » absente | réf rangée y 1035–1163 (`boites.py`) ; jeu : aucune (image) |
| 22-B1 | B | En-têtes « LE COMPTE » et « LE JEU » absents | réf encre 195x19 à y 845 et 110x22 à y 1201 (`complements.py`) ; jeu : aucun |
| 22-B2 | B | Adresse et langue : boîtes à libellé gris, sans poignée, titre de voix ni sous-titre ; valeur à gauche au lieu de droite | réf rangées 958 px de large ; jeu boîtes x 35–1045 (1010 px), y 777–913 et 938–1074 (`boites.py`) |
| 22-B3 | B | Trois cartes en pointillé en trop (mot de passe, double authentification, dossiers) | jeu y 1099–1211, 1236–1348, 1374–1514 (`boites.py`) |
| 22-B4 | B | Ligne « en règle » en trop | jeu bbox (466,720,614,752) (`mesures.py`) |
| 22-B5 | B | Libellés sous le plancher 4,5:1 | « Adresse » 3,09 ; « Langue » 3,19 ; titres des cartes pointillées 3,41 (texte grand) ; réf sous-titre de rangée 4,11 (`mesures.py`) |
| 22-C1 | C | Boîtes plus larges que les rangées de la maquette | 1010 / 958 px, +5 % (`boites.py`) |
| 22-C2 | C | Grand vide sous la dernière boîte | jeu 636 px (1514–2150) ; réf 395 px entre dernière rangée (1548) et bouton (1943) (`boites.py`) |

Arbitrage à poser : la capture ne suit pas non plus l'ancien canon `compte/profil-canon.png` (avatar, puces, tuiles, « Se déconnecter »), hormis son titre. Les trois cartes « pas encore » (22-B3) sont peut-être un choix produit ; l'image ne le dit pas.

## 5. Autres résolutions
Aucune capture 9:16 : non jugé.

## 6. Non vérifié (㉒)
- 1080x1920 ; cadre 96 (adresse présente, « Ce que vous possédez ») ; cadre 97 (lots back).
- Gestes (aucun appui simulé) ; défilement éventuel sous la capture.

---

# ㉓ « La vitrine » — NON APPROUVÉ
La vitrine est très proche en matière et en géométrie ; restent un portrait absent, des badges qui mordent les piles et des textes différents.

## Contrôle positif (`mesures.py`, `geometrie.py`, `details.py`)
| grandeur | réf | jeu |
|---|---|---|
| bandeau titre | (40,34,30) | (40,33,29) |
| filet or | (107,79,20) | (106,79,22) |
| fond vitrine | (21,26,33) | (19,24,32) |
| bord de carte | (58,37,48) | (58,37,48) |
| fond de carte (haut / bas) | (33,26,32)/(26,20,26) | (28,22,28) |
| étagère | (60,48,38) | (59,46,34) |
| fond pastille de prix | (239,230,212) | (239,230,212) |
| titre « LA VITRINE » | 343x29 | 345x30 |
| titre de section | 637x26 | 639x26 |
| largeur de carte | 487 | 491 |
| hauteur de carte Marks | 395 | 395 |
| écart entre rangées d'extras | 29 | 29 |
| « Wexler » / surtitre | 132x27 / 345x23 | 135x27 / 345x23 |
| contraste « hors d'atteinte » / « pas assez » | 5,94 | 5,88 |

## 0. L'écran selon la maquette
But : voir ce qui se vend, ce qu'on peut payer, acheter des Marks. Ordre : titre et solde, grille d'objets illustrés avec étiquette de prix, puis Wexler au comptoir.
Identité : bandeau bois à filet or ; cartes prune ; étiquettes ivoire ; étagères ; Wexler, portrait et réplique.

## 4. Lecture globale
Même écran, même palette, même ordre de lecture ; la liste défile au lieu de tenir en vues séparées.
Trois écarts de tête : Wexler n'a plus de visage ; les badges de bonus sont posés sur les piles de pièces ; les textes des cartes et de l'état d'achat diffèrent.

## 3. Écarts
| id | classe | écart | mesure (px image) |
|---|---|---|---|
| 23-A1 | A | Portrait de Wexler absent ; nom et réplique collés au bord | « Wexler » commence à x 193 (réf) et x 42 (jeu) ; médaillon absent à l'image (`mesures.py`) |
| 23-B1 | B | Badges « +N % » : bandeau large sur deux lignes (« euro » seul) au lieu d'un bloc de trois lignes en coin ; ils couvrent le haut des piles 1 400 et 3 500 | réf 150x102 ; jeu 293x65, x 215–508 sur des pièces en x 228–333 (`geometrie.py`) ; recouvrement vertical vu sur 142 en 1080x2400 seulement (à 1920 les badges sont défilés sous le bandeau), hauteur masquée non mesurable |
| 23-B2 | B | Sous-titres des cartes absents (« Callsign Color Pack », « Pack — 100 Marks »…) ; cartes d'extras plus basses | hauteur réf 446 et 409 ; jeu 359 (−20 % et −12 %) (`geometrie.py`) |
| 23-B3 | B | Noms de produits différents : « Couleurs de nom » → « Couleurs d'indicatif » ; « Thème « Nuit au sodium » » → « Thème : nuit au sodium » ; « Deuxième/Troisième dossier » → « Une deuxième/troisième partie » ; « 100 Marks » → « Liasse de 100 Marks » ; « Soutenir le studio » → « Soutien au studio » | textes lus sur cadres 98/99 et captures 141/142 ; origine non lisible |
| 23-B6 | B | Chaînes d'interface différentes : « + 100 Marks » → « donne 100 Marks » ; « hors d'atteinte » → « pas assez de Marks » ; prix « 50 » → « 50 Marks » | pastille 50 : 142x54 → 255x49 (`details.py`) |
| 23-B4 | B | État d'achat des Marks : « PRIX DU MAGASIN » → « DERRIÈRE LA VITRE » et ligne « Bientôt » en plus | textes lus sur cadre 99 et capture 142. Peut être un état servi (achat indisponible) : arbitrage |
| 23-B5 | B | La réplique ne change pas sur la section Marks : « Les Marks, c'est dehors qu'on les achète… » jamais vue | 142 montre la réplique des extras. Lu sur les images. Arbitrage ci-dessous |
| 23-C1 | C | Solde : « 50 Marks » d'un seul style au lieu d'un grand nombre et d'un « MARKS » petit gris | réf 61x36 + 113x20 (154,138,106) ; jeu 236x37 crème (`mesures.py`) |
| 23-C2 | C | Titre de section plus près du filet | filet bas à 587 / 666 ; centre du titre à 70 px (réf) / 48 px (jeu), −31 % (`complements.py`, `mesures.py`) |
| 23-C3 | C | Première rangée de cartes plus près du filet | 112 / 94 px, −16 % (filet 580–587 et 659–666 ; cartes à 699 / 760) (`complements.py`, `geometrie.py`) |
| 23-C4 | C | Clés en aplat, dégradé perdu | or p5–p95 réf (154,119,43)–(232,205,156) ; jeu (156,122,57)–(217,171,78) (`details.py`) |
| 23-C5 | C | Pièces sans cerne brun | 1076 px / 238 px, pile de 100 (`details.py`) |
| 23-C6 | C | Barre de défilement en trop | x 1071–1074, (130,122,103) (`details.py`) |
| 23-C7 | C | Pastille du solde plus grande | 331x82 / 364x92, +10 à +12 % (`boites.py`) |
| 23-C8 | C | Réplique sur des lignes plus longues | 836 / 965 px, découle de 23-A1 (`mesures.py`) |

Arbitrages : (a) la maquette sépare Extras (98) et Marks (99) en deux vues avec chacune sa réplique, le jeu en fait une seule liste défilante (23-B5) ; (b) état d'achat « DERRIÈRE LA VITRE / Bientôt » (23-B4).

Assumés rendus proprement : bandeau haut, onglets, solde et argent du compte.

État sans maquette (arbitrage, non compté) : la capture 022 montre un catalogue vide, un solde « — Marks » et Wexler sans réplique, sans message de chargement ni d'échec. L'image seule ne dit pas si l'état est transitoire ; le test est PASSED.

## 5. Autres résolutions
1080x1920 (141, 142) : tient. Bords de carte identiques à 2400 (x 35–525 et 554–1044) ; la seconde rangée d'extras commence à y 1047, son bas (vers 1405, estimé à l'œil sous le voile de défilement) reste au-dessus du bandeau Wexler (y 1422) (`complements.py`). 23-B2, B3, B4, B6 s'y retrouvent ; 23-B1 est hors vue à 1920. 1080x2400 : écarts ci-dessus.

## 6. Non vérifié (㉓)
- Cadre 100 (zéro Mark, tampon « ACQUIS », sa réplique) : aucune capture.
- Portion de liste sous la dernière étagère ; achat, restauration et appuis ; animations.
- Origine des libellés (catalogue servi ou textes client) : à trancher par le juge-donnees.
- Décor des cadres thème et palette (dégradé de cadre) : vu aplati à l'œil, non mesuré.

---

## Annexes
Repères : largeur 1080 = 300 CSS des deux côtés, x3,6 ; aucun offset horizontal. Scripts et sorties : `mesures/` (`diff_reference.py`, `mesures.py`, `geometrie.py`, `details.py`, `boites.py`, `complements.py`, `*.sortie.txt`). Palette quantifiée de ㉓ (98 / 141, `complements.py`) : mêmes prunes (31,24,29)/(28,22,28) et bleu nuit (14,18,23)/(15,17,24) en tête ; parts et luminance moyenne (0,036 / 0,052) non comparables, les deux vues n'ayant pas le même contenu. Inventaires partie par partie et couche globale de ㉒ non rédigés en fiches. Les textes et absences de parties sont lus sur les images.
