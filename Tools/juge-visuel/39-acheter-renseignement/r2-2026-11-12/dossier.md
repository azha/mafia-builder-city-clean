# Dossier du juge visuel — ㊴ Le dossier : « acheter du renseignement » — r2 (tour BORNÉ) — 2026-11-12

> Rempli par l'orchestrateur depuis `.claude/skills/juge-visuel/dossier-gabarit.md`. À lire EN PREMIER. Tout chemin est ABSOLU.
> Répertoire du dossier : `/home/erutheone/project/mafia-unity-C1-renseignement/Tools/juge-visuel/39-acheter-renseignement/r2-2026-11-12/` — tu écris `rapport.md` et `mesures/` dans CE répertoire (`mesures/` existe, vide).
> **TOUR BORNÉ : tu juges UNIQUEMENT les questions Q1-Q4 ci-dessous.** Tout autre constat n'est pas rouvert ; un défaut NOUVEAU et GRAVE vu en passant : une ligne « hors périmètre », sans tour.

## L'écran
- **Nom** : ㊴ « Le dossier » — vue **Acteurs**, fonction « acheter du renseignement ».
- **Ce qu'on vient y faire** : voir les acteurs qui connaissent le joueur ; acheter du renseignement sur l'un d'eux (bouton « RENSEIGNEMENT » par ligne, prix dit au pied) ; après l'achat la ligne montre ce que l'acteur a donné ; un refus s'affiche dans un panneau sous la liste.
- **Chemin joueur** : le dossier, puis la fenêtre « acteurs connus » ; le geste = un appui sur « RENSEIGNEMENT ». La liste des acteurs est une **fenêtre qui défile** quand l'écran est trop court pour elle.
- **États capturés** : 4, un par cadre — `E14a` prix servi, 3 boutons allumés · `E14b` après un achat sur la 1ʳᵉ ligne · `E14c` refus « pas assez d'argent » (1ʳᵉ ligne) · `E14d` refus « rien à révéler » (2ᵉ ligne, qui reste éteinte). Pour chaque état, deux planches : la liste **en haut** (`E14x_Renseignement_<rés>.png`) et la liste **défilée jusqu'en bas** (`E14x_Renseignement_bas_<rés>.png`).

## Référence (fait autorité : l'IMAGE)
| fichier | étiquette du cadre | taille |
|---|---|---|
| `reference/cadre-173.png` | « ㊴ · le renseignement — le prix est servi, le geste s'ouvre » | 1080×2102 |
| `reference/cadre-174.png` | « ㊴ · le renseignement — après l'achat : ce qu'il a donné » | 1080×2102 |
| `reference/cadre-175.png` | « ㊴ · le renseignement — refusé : pas assez d'argent » | 1080×2102 |
| `reference/cadre-176.png` | « ㊴ · le renseignement — refusé : rien à révéler sur cet acteur » | 1080×2102 |
- Source HTML (aide de lecture) : `git -C /home/erutheone/project/atelier3d-mafia-C1 show c4612ce2dcaa59bd1fa0a87243be27707bb4f801:ecrans-brennar-6.html` (2,6 Mo : redirige vers `mesures/`).
- Polices réellement rendues (`fc-match`) : `Georgia → NotoSerif-Regular.ttf`, `Segoe UI → NotoSans-Regular.ttf` (substitutions) ; le client embarque DejaVu Sans / Serif ⇒ une FAMILLE de police différente est un ARBITRAGE.

## Captures en jeu — `captures/` (16 PNG)
- Vrai shell, compte NEUF de la pile de dev ; 1080×1920 (art natif) et 1080×2400 (téléphone visé). Client `f523279a191516badd445f996da3390582f37da9` (captures prises sur ce contenu, commité aussitôt après).
- ⚠️ Acteurs, prix et réponse de l'achat **FABRIQUÉS** (ceux de la maquette) ; le geste est un vrai appui. HUD = compte neuf.
- Garde anti-vide : à mesurer par toi.

## Échelle — OBLIGATOIRE
| | px de l'image | largeur CSS | facteur |
|---|---|---|---|
| RÉFÉRENCE | 1080 | 300 | **×3,6** |
| CAPTURE | 1080 | 300 | **×3,6** |
| | | **rapport** | **1,000 en X** |
- NORMAL ; en Y pas de rapport (2102 vs 1920/2400) : compare en % de hauteur utile ou sur grandeurs invariantes. Les rapports INTERNES restent des défauts réels.

## LES QUESTIONS BORNÉES (les seules jugées)
- **Q1 — la 4ᵉ ligne (« Avocat · PARTI », sans bouton), aux deux résolutions, dans les 4 états** : est-elle lisible entière **soit** sur la planche du haut, **soit** sur la planche défilée en bas ? (Règle de cet écran, arbitrée : sur un écran court, une liste qui DÉFILE est normale si tout son contenu est atteignable par le défilement ; ce que tu juges, c'est que le contenu SOIT atteignable et lisible, pas qu'il tienne sans défiler.)
- **Q2 — l'indice de défilement** : quand la liste dépasse la fenêtre, un indice le dit-il (fondu de fin, ascenseur) ; quand elle tient, n'y a-t-il **aucun** indice parasite ?
- **Q3 — le panneau de refus (E14c, E14d)** : épouse-t-il sa phrase comme la maquette (cadres 175/176 : surtitre + phrase, peu de vide en dessous), sans être coupé ni écrasé ?
- **Q4 — la phrase du refus « pas assez d'argent » (E14c)** : est-ce la phrase de la maquette (cadre 175) ?
- **Ruling user 07/10 : A/B = ce qu'un joueur perçoit (fond, matière, élément absent, texte, geste, lisibilité) ⇒ corrigés fidèlement ; C = pixel ou nuance ⇒ consignés, ni correctif ni tour. Un juge APPROUVE un écran sans A/B.**

## Écarts ASSUMÉS — à classer ASSUMÉ (ne pas rouvrir)
| écart | raison |
|---|---|
| HUD du compte neuf ; barre d'onglets du shell en bas | hors ㊴ |
| compteur « 01/2 » (maquette « 01/1 ») | dette connue, classe C |
| hauteur du bouton « RENSEIGNEMENT » (+18 %) et de la rangée (−8 %) | classe C, consignées |
| chasse des libellés (substitution de police) | arbitrage |
| une liste qui défile à 1080×1920 (contenu atteignable) | arbitré (voir Q1) |

## Format du RAPPORT — imposé
Verdict **APPROUVÉ | NON APPROUVÉ** en tête. UNE table, un finding par ligne, rien compté ailleurs :

| id | gravité | classe | critère | écart | mesure | ce que je n'ai pas pu vérifier |
|---|---|---|---|---|---|---|
| `F1` | `BLOQUANT` \| `MAJEUR` \| `MINEUR` | `A/B` \| `C` | `DÉJÀ APPLIQUÉ` \| **`NOUVEAU`** | … | … | … |

Une ligne de verdict par question (« Q1 : A/B ? oui/non — F… » … « Q4 »). Chaque écart : un script `mesures/*.py` qui imprime les tailles d'images lues, avec contrôle positif.

## Ce qui N'EST PAS fourni — et ne doit pas être cherché
- le code du client et ses tests ; les notes d'implémentation, les messages de commit, les journaux d'instrument (`journal.tsv`) ;
- **tout rapport de juge précédent : INTERDITS** — `Tools/juge-visuel/**` sauf ce répertoire, `Tools/juge-donnees/**`, dans ce dépôt comme dans `/home/erutheone/project/mafia-builder-city-clean` ;
- toute capture « avant » : il n'y en a pas pour toi.
