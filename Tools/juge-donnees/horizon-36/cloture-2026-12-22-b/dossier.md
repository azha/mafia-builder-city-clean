# Dossier du juge données — ㊱ L'horizon des possibles — clôture — 2026-12-22 (second dossier)

## Mode : clôture

## L'écran

- **Nom** : Horizon / L'horizon des possibles (`screen_c6`).
- **Ce qu'on vient y faire** : voir les capacités ouvertes à la famille (cartes), en prendre une ou la remettre à plus tard.
- **Domaine présumé** : `services/game-back/src/meta_progression` (horizon-feed, adoption) — à vérifier et compléter.

## Maquette (M)

| fichier | rôle |
|---|---|
| `/home/erutheone/project/atelier3d-mafia/ecrans-brennar-6.html`, cadres 113-118 (compte 0-based des `class="cadre"`) | source HTML/CSS |
| `Tools/juge-visuel/screen_c6/reference-1080x2102.png` (dépôt client) | image ratifiée, **fait autorité** (elle porte « N jetons » par carte, que la source HTML n'a plus) |

## Back (B)

- Stack locale de dev montée (`docker ps` : game-back, pg, redis, traefik, healthy), `http://localhost`, `/health` 200. Aucun gate E2E en cours.
- Compte frais par `POST /v1/auth/signup` (Idempotency-Key) puis `POST /v1/session/open`.
- Dépôt back : `/home/erutheone/project/mafia-clean-city`.

## Front (F)

- `Assets/Scripts/Operational/Horizon/` (contrôleur, client, DTO) du dépôt client `/home/erutheone/project/mafia-builder-city-clean`, branche `lot/client1-pixel-2026-12-22`, SHA `bc8ee02e`.
- Captures : `Logs/pixel-12-22/planches/J03_*` (carte FABRIQUÉE aux clés réelles) et `J05_*` (état vide servi). Elles précèdent `bc8ee02e` : ce SHA ajoute en plus le NOM de la carte en surtitre du panneau, des capitales au bouton et des retraits de mise en page — le code fait autorité.
- Rapports visuels : `Tools/juge-visuel/screen_c6/r6-2026-12-22/rapport.md` (NON APPROUVÉ — écran clos à la borne de tours ; NE PAS le lire).

## Écarts ASSUMÉS déjà connus (le juge les re-vérifie, il ne les recopie pas)

| information | raison | source |
|---|---|---|
| la clé `capability.x` de la maquette n'est jamais montrée au joueur | clé technique | contrat LOT-HORIZON §1 |
| le bouton dit « La prendre », sans prix ; le prix est sur la carte (« N jetons ») | aucun cadre nommé pour ce pied à deux gestes | f2 22/12 |
| le bloc « Palier 2…5 » a été retiré | aucun cadre 113-118 ne le dessine | TD-1414 |
| panneau « Ce qui s'ouvre, et pourquoi » en plus du cadre #113 | contrat LOT-HORIZON §2 | f2 22/12 |
| « Déjà prises » affiche « — » | le flux ne sert pas les cartes prises | juge données antérieur, lot back à ouvrir |

## Bornes

Routes joueur seules (compte neuf par signup), SQL `SELECT` seul, aucune autre écriture ; ce qui est inatteignable ainsi est marqué DÉDUIT. Ne pas lancer Unity, ne toucher ni au code ni à git. Aucun jeton, e-mail ni identifiant dans les fichiers du dossier. Écrire `rapport.md` et `mesures/` dans CE répertoire seulement. Réponse finale ≤ 2 Ko + chemin du rapport.

## Ce qui N'EST PAS fourni — et ne doit pas être cherché

Notes d'implémentation, rapports de juges précédents (visuels ou données, y compris `../cloture-2026-12-22/`).
