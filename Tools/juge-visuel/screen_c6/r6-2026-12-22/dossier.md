# Dossier du juge visuel — ㊱ L'horizon des possibles — r6 — 2026-12-22

Racine : `Tools/juge-visuel/screen_c6/r6-2026-12-22/`. Mesures et rapport s'écrivent ici (`mesures/`, `rapport.md`).

## L'écran
- Voir les possibilités ouvertes à sa famille (cartes), les prendre ou les mettre de côté ; sans carte, comprendre pourquoi c'est vide.
- Monté en surimpression sous le chrome du shell par le test de planche (le chemin joueur Plus → L'horizon n'est pas exercé).

## Référence (fait autorité : l'IMAGE)
- `reference-1080x2102.png` : cadre NOMINAL #113 (0-based) de `/home/erutheone/project/atelier3d-mafia/ecrans-brennar-6.html` ; cadres 113-118 = ce groupe (#117 « Rien à l'horizon » = homologue de l'état vide, source seule). CSS commune : `chassis6.py`.
- `hud-canon-1176.png` : canon du chrome (bandeau, dock), 392 CSS, ×3.
- Échelle du CONTENU : référence 1080 px = 300 CSS (×3,6) ; capture 1080 px = 300 CSS (×3,6) ; rapport 1,00. Le chrome est à 1280/392 (×2,755 à 1080) et se juge contre le canon du HUD.
- Polices : référence Georgia → Noto Serif, sans → DejaVu Sans ; client DejaVu Serif / DejaVu Sans. Écart de famille = arbitrage ; hauteur de capitale comparable.

## Captures (`captures/`, journal dans `captures/journal.tsv`)
- `J03_*` : UNE carte ; flux FABRIQUÉ (un compte neuf n'a aucune carte), mots résolus par le bundle servi. `J05_*` : état vide SERVI réel.
- 1080×2400 (cible) et 1080×1920.
- Client `a8b5a874`, back `64537793`.

## Doctrine
- Aucun enum ni clé brute à l'écran ; français ; aucun chiffre de jauge serveur brut ; contraste ≥ 4,5:1 (petits textes), ≥ 3:1 (grands).
- Animation voulue ailleurs ; pas de paire T/T+1 ici : non vérifié.

## Écarts ASSUMÉS (à inventorier, classer ASSUMÉ, vérifier « rendu proprement »)
| écart | raison | source |
|---|---|---|
| Valeurs, nombre de cartes, bandeau différents de la maquette | compte neuf, une seule carte fabriquée | journal.tsv |
| Pied « La prendre / Plus tard » à la place de « PRENDRE — 3 JETONS » + note « écarter » | gestes servis par le back ; aucun cadre nommé pour ce pied | contrat LOT-HORIZON §2 |
| Aucun prix en jetons (cartes ni bouton) | l'unité débitée n'a pas de nom de fiction (« jetons » était un mot inventé) : aucun coût affiché ; une carte non abordable est éteinte | décision d'orchestrateur du 08/10 |
| Panneau « Ce qui s'ouvre, et pourquoi » présent avec des cartes, absent du cadre #113 | demandé par le contrat de l'écran ; écart à l'image voulu | ruling d'orchestrateur du 22/12 |
| Ligne `capability.x` sous le titre de carte absente | clé technique, jamais montrée au joueur | contrat LOT-HORIZON §2 |
| Liste défilante quand les cartes dépassent | nombre de cartes variable | — |
| Paragraphe de description dans la carte | mot servi par le back pour chaque carte | contrat LOT-HORIZON §2 |
| Étiquette « neuf » en or `#f2c96b` et non `#ffd23f` | le jaune `#ffd23f` est réservé aux boutons d'action par la palette du jeu | gardes TD-612 / C5F2 |
| Compteur « déjà prises » à « — » | le back ne sert pas les cartes prises : un nombre serait faux | contrat du flux |
| Pied du cerne d'or masqué par le dock | recouvrement par le chrome partagé du shell : ARBITRAGE, hors de cet écran | — |
| Bandeau haut et dock (dont icônes) | chrome partagé du shell, hors de cet écran : à signaler en ARBITRAGE, pas à compter dans le verdict de ㊱ | — |

## Verdict — classes (ruling user 07/10)
En plus de la gravité, classer chaque écart **A/B** (ce qu'un joueur perçoit : fond, matière, élément absent, texte, geste, lisibilité) ou **C** (pixel, nuance). L'écran est APPROUVÉ s'il ne reste aucun A/B.

## Format du RAPPORT — imposé
UNE table : | id | gravité `BLOQUANT`/`MAJEUR`/`MINEUR` | classe A/B ou C | critère `DÉJÀ APPLIQUÉ`/`NOUVEAU` | écart | mesure | non vérifié |

## Non fourni (ne pas chercher)
Code du client et tests, notes d'implémentation, rapports et dossiers des juges précédents (`../r1-*` à `../r5-*`, `../dossier.md`).


## Note ajoutée APRÈS le jugement (provenance des captures)
Prises sur l'arbre de travail signé `63197272`, contenu commité sans changement de code en `a8b5a874`, fichiers renommés à la main.
