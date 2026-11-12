# Dossier du juge visuel — ㊴ Le dossier : « acheter du renseignement » — r1 — 2026-11-12

> Rempli par l'orchestrateur depuis `.claude/skills/juge-visuel/dossier-gabarit.md`. À lire EN PREMIER. Tout chemin est ABSOLU.
> Répertoire du dossier : `/home/erutheone/project/mafia-unity-C1-renseignement/Tools/juge-visuel/39-acheter-renseignement/r1-2026-11-12/` — tu écris `rapport.md` et `mesures/` dans CE répertoire (`mesures/` existe, vide).
> **Périmètre : la fonction NEUVE « acheter du renseignement » de la vue Acteurs** (le geste par ligne, ce que la ligne montre après l'achat, le panneau de refus, le pied qui dit le prix). Le reste de l'écran (titre, compteurs, pistes, encart « ceux qui ne sont pas sur la liste ») a été jugé aux tours antérieurs : n'y rouvre rien ; un défaut NOUVEAU et GRAVE vu en passant : une ligne « hors périmètre », sans tour.

## L'écran
- **Nom** : ㊴ « Le dossier » — vue **Acteurs** (« qui parle, et qui a peur »).
- **Ce qu'on vient y faire** : voir les acteurs qui connaissent le joueur (avocats, greffiers) et leur état ; **acheter du renseignement** sur l'un d'eux : le prix est dit au pied, chaque acteur encore joignable porte un bouton « RENSEIGNEMENT » ; après l'achat, la ligne montre ce que l'acteur a donné (un mot, à la place du bouton) ; un refus s'affiche dans un panneau sous la liste.
- **Chemin joueur** : le dossier, puis la fenêtre « acteurs connus » (bascule pistes → acteurs) ; le geste = un appui sur « RENSEIGNEMENT ».
- **États capturés (4, un par cadre de la maquette)** — tous en français, deux résolutions :

| planche | état | cadre de référence |
|---|---|---|
| `E14a` | prix servi, 3 boutons allumés (le 4ᵉ acteur, « parti », n'en a pas) | `reference/cadre-173.png` |
| `E14b` | après un achat réussi sur la 1ʳᵉ ligne (mot « on le regarde ») ; le pied dit en plus que ce qui a été appris ne sera pas redit | `reference/cadre-174.png` |
| `E14c` | refus « pas assez d'argent » sur la 1ʳᵉ ligne | `reference/cadre-175.png` |
| `E14d` | refus « rien à révéler » sur la 2ᵉ ligne (cette ligne reste éteinte) | `reference/cadre-176.png` |

## Référence (fait autorité : l'IMAGE)
| fichier | étiquette du cadre dans la maquette | taille |
|---|---|---|
| `reference/cadre-173.png` | « ㊴ · le renseignement — le prix est servi, le geste s'ouvre » | 1080×2102 |
| `reference/cadre-174.png` | « ㊴ · le renseignement — après l'achat : ce qu'il a donné » | 1080×2102 |
| `reference/cadre-175.png` | « ㊴ · le renseignement — refusé : pas assez d'argent » | 1080×2102 |
| `reference/cadre-176.png` | « ㊴ · le renseignement — refusé : rien à révéler sur cet acteur » | 1080×2102 |

- Source HTML (aide de lecture, ne prime jamais sur l'image) : `git -C /home/erutheone/project/atelier3d-mafia-C1 show c4612ce2dcaa59bd1fa0a87243be27707bb4f801:ecrans-brennar-6.html` (2,6 Mo : redirige vers un fichier de `mesures/`, ne l'affiche jamais en entier). Cadres repérés par leur ÉTIQUETTE ci-dessus (index 0-based 173-176).
- Rendu : `Tools/rendre-tel.py <page> <idx 0-based> <png> 3.6` (Chrome sans tête, facteur ×3,6), 2026-11-12.
- **Polices — ce qui a RÉELLEMENT rendu** (`fc-match`, 2026-11-12) : `DejaVu Sans → DejaVuSans.ttf` · `DejaVu Serif → DejaVuSerif.ttf` · `Georgia → NotoSerif-Regular.ttf` (substitution) · `Segoe UI → NotoSans-Regular.ttf` (substitution). Le client embarque DejaVu Sans / Serif ⇒ un écart de FAMILLE de police est un ARBITRAGE.

## Captures en jeu — `captures/` (8 PNG `E14<a|b|c|d>_Renseignement_<1080x1920|1080x2400>.png`)
- Vrai shell du jeu, compte NEUF de la pile de dev, l'écran monté comme en jeu ; 1080×1920 (art natif) et 1080×2400 (téléphone visé, 20:9). Client `b2e063995808d427ae8c9abfbd9109a10b7aac20`.
- ⚠️ **Les données des acteurs, le prix et la réponse de l'achat sont FABRIQUÉS** (aucun compte de la pile n'a d'acteurs ET un prix servi) ; ils reprennent ceux de la maquette (4 acteurs : avocat qui tient, greffier qui a peur, greffier injoignable, avocat parti ; prix 8 000 €). Le geste est un vrai appui sur le bouton. Le HUD (argent, jour, chaleur) est celui du compte neuf.
- Garde anti-vide : à mesurer par toi (≥ 5 % de pixels non noirs).

## Échelle — OBLIGATOIRE, jamais déduite par le juge
| | px de l'image | largeur CSS de référence | facteur |
|---|---|---|---|
| RÉFÉRENCE | 1080 | 300 | **×3,6** |
| CAPTURE | 1080 | 300 (canvas 1280 u rendu sur 1080 px) | **×3,6** |
| | | **rapport capture ÷ référence** | **1,000 en X** |
- NORMAL ; toute mesure se ramène en px CSS (1 px CSS = 3,6 px d'image). **En Y il n'y a PAS de rapport** (références 2102, captures 1920/2400) : compare en % de hauteur utile ou sur grandeurs invariantes.
- ⚠️ La normalisation NE couvre pas les rapports INTERNES (un bloc deux fois trop haut par rapport à son voisin).

## Règles de doctrine applicables
- langue affichée : français ; **aucun code, aucun nom d'énumération, aucun mot système brut à l'écran**
- contraste : ≥ 3:1 grands textes, ≥ 4,5:1 petits (sur l'art réel)
- un bouton éteint doit se LIRE éteint, un bouton allumé allumé ; un montant d'argent se lit en or
- gouttière : le contenu reste dans le rect du fond ; animation voulue (capture figée à t=0, un pixel qui bouge n'est pas un écart)
- Unity compose en LINÉAIRE, la maquette en sRGB : ne juge pas une opacité/ombre recopiée sans la mesurer
- **Ruling user 07/10 : A/B = ce qu'un joueur perçoit (fond, matière, élément absent, texte, geste, lisibilité) ⇒ corrigés fidèlement ; C = pixel ou nuance ⇒ consignés, ni correctif ni tour. Un juge APPROUVE un écran sans A/B.**

## Écarts ASSUMÉS — à inventorier, classer ASSUMÉ (ne pas rouvrir)
| écart | raison |
|---|---|
| HUD : 10 000 € / jour 1 / Aube / Froid (maquette : 24 850 € / jour 12 / Plein jour / Tiède) | état d'un compte neuf, hors ㊴ |
| barre d'onglets du shell (EMPIRE, FAMILLE, FILIÈRE, PLUS) en bas des captures, absente des cadres | chrome du shell, hors ㊴ |
| compteur « 01/2 » pistes chaudes (maquette « 01/1 ») | dénominateur compté sur le corps : dette connue, classe C |
| polices Georgia → Noto Serif, Segoe UI → Noto Sans | arbitrage de substitution |
| pixel ou nuance (classe C) | consigné, ni correctif ni tour |

## Format du RAPPORT — imposé
UNE table, un finding par ligne, rien compté ailleurs (le compte se prend dans la table, jamais dans ta synthèse) :

| id | gravité | critère | écart | mesure | ce que je n'ai pas pu vérifier |
|---|---|---|---|---|---|
| `F1` | `BLOQUANT` \| `MAJEUR` \| `MINEUR` | `DÉJÀ APPLIQUÉ` \| **`NOUVEAU`** | … | … | … |

Pour chaque finding, dis aussi sa classe **A/B ou C** (ruling 07/10). Ajoute un verdict par état (« E14a : A/B ? oui/non — F… », … « E14d »). Les C ne sont pas des findings : liste-les à part. Chaque écart : un script `mesures/*.py` qui imprime les tailles d'images lues, avec contrôle positif. Verdict final **APPROUVÉ | NON APPROUVÉ** en tête. Rapport = mandat (`rapport.md`).

## Ce qui N'EST PAS fourni — et ne doit pas être cherché
- le code du client (`Assets/Scripts`) et ses tests ;
- les notes d'implémentation, les messages de commit, les journaux d'instrument (`journal.tsv`) ;
- **tout rapport de juge précédent (visuel ou données) : INTERDITS** — `Tools/juge-visuel/**` sauf ce répertoire, `Tools/juge-donnees/**`, dans ce dépôt comme dans `/home/erutheone/project/mafia-builder-city-clean` ;
- toute capture « avant » : il n'y en a pas pour toi.
