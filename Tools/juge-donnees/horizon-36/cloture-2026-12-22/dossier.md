# Dossier du juge données — ㊱ L'horizon des possibles — clôture — 2026-12-22

- **Domaine** : les possibilités (capacités) ouvertes à la famille du joueur : cartes, prendre / plus tard, échelle des paliers, état vide. Modules back présumés : `services/game-back/src/meta_progression` (horizon-feed, adoption, progression).
- **Maquette** : `/home/erutheone/project/atelier3d-mafia/ecrans-brennar-6.html`, cadres 113-118 (0-based) ; image ratifiée `Tools/juge-visuel/screen_c6/reference-1080x2102.png`.
- **Front** : `Assets/Scripts/Operational/Horizon/` (contrôleur et DTO). Branche `lot/client1-horizon-mots-2026-12-21`, SHA `176475ed`.
- **Captures** : `Tools/juge-visuel/screen_c6/r4-2026-12-22/captures/` (J03 : carte FABRIQUÉE aux clés réelles ; J05 : état vide servi).
- **Back** : dépôt `/home/erutheone/project/mafia-clean-city`, pile de dev sur `http://localhost` (build 64537793). Aucun gate en cours.
- **Bornes** : routes joueur seules (compte neuf par signup), SQL `SELECT` seul, aucune autre écriture ; ce qui est inatteignable ainsi est marqué DÉDUIT. Ne pas lancer Unity, ne toucher ni au code ni à git. Aucun jeton, e-mail ni identifiant dans les fichiers du dossier.
- **Écarts assumés connus** : la ligne `capability.x` n'est jamais montrée au joueur ; `adoption_cost` n'est pas affiché en chiffre.
