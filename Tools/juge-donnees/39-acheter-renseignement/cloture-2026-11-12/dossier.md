# Dossier du juge données — ㊴ Le dossier : « acheter du renseignement » — CLÔTURE — 2026-11-12

> Rempli par l'orchestrateur depuis `.claude/skills/juge-donnees/dossier-gabarit.md`. À lire EN PREMIER. Tout chemin est ABSOLU.
> Répertoire du dossier : `/home/erutheone/project/mafia-unity-C1-renseignement/Tools/juge-donnees/39-acheter-renseignement/cloture-2026-11-12/` — tu écris `rapport.md` et `mesures/` dans CE répertoire (`mesures/` existe, vide).

## Mode : CLÔTURE — trois côtés : B (back), M (maquette), F (front)
Question : **de tout ce que le back renvoie pour l'achat de renseignement et pour la liste des acteurs (dont le prix), qu'est-ce que la maquette montre, qu'est-ce que le front AFFICHE, et qu'est-ce qui est passé à côté ?** Rends un **verdict APPROUVÉ | NON** (zéro défaut de couverture, écarts assumés sourcés) avec la table recomptée par script (|B| + |M non appariés| + |F sans source| = lignes ; contrôle négatif rouge). Classe chaque défaut **A/B** (ce qu'un joueur perçoit : texte, élément absent, geste, lisibilité) ou **C** (pixel/nuance) — ruling user 07/10.

## L'écran
- **Nom** : ㊴ « Le dossier » — vue **Acteurs**, fonction neuve **« acheter du renseignement »** (dette TD-988).
- **Ce qu'on vient y faire** : sur un acteur du roster (avocat, greffier) encore joignable, payer pour savoir ce qu'il a donné ; le prix est dit au pied de la liste ; après l'achat, la ligne porte le mot de la bande servie à la place du bouton ; un refus (pas assez d'argent / rien à révéler / autre) s'affiche dans un panneau.
- **Domaine présumé** : `services/game-back/src/operational/internal_affairs/` (contrôleur `internal-affairs.controller.ts`, `ia-intel-purchase.service.ts`, `ia-projection.service.ts`), schéma `db/schema/internal_affairs.ts`, bundle i18n servi — le juge vérifie et complète.
- **Périmètre** : la route des acteurs (`GET /v1/me/internal-affairs/actors`, dont la clé du prix) et la route d'achat (`POST /v1/me/internal-affairs/actors/:ref/intel`), leurs corps de succès ET d'erreur (402, 404, autres), et les clés i18n que l'écran affiche pour cette fonction. Le reste de l'écran (pistes, compteurs) a été clos aux tours antérieurs : couverture seulement, rien de rouvert.

## Maquette (M) — fichier ÉPINGLÉ par git
- Dépôt `/home/erutheone/project/atelier3d-mafia-C1`, **commit `c4612ce2dcaa59bd1fa0a87243be27707bb4f801`** (branche `atelier/renseignement-39-2026-11-12`), fichier `ecrans-brennar-6.html` (2,6 Mo : redirige vers un fichier de TON dossier `mesures/`). Lecture : `git -C /home/erutheone/project/atelier3d-mafia-C1 show c4612ce2:ecrans-brennar-6.html`.
- **Cadres, repérés par LIBELLÉ d'étiquette** (index 0-based 173-176, à vérifier) : « ㊴ · le renseignement — le prix est servi, le geste s'ouvre » · « … — après l'achat : ce qu'il a donné » · « … — refusé : pas assez d'argent » · « … — refusé : rien à révéler sur cet acteur ». Le cadre « ㊴ · les acteurs — le renseignement par ligne, éteint … » (151) est l'état d'avant (référence de couverture).
- Rendus PNG : `/home/erutheone/project/mafia-unity-C1-renseignement/Tools/acheter-renseignement-39/maquette-reference/cadre-173..176.png`.

## Back (B) — à MESURER sur la pile, compte jetable frais
- **Pile** : montée (`docker ps` ci-dessous, 2026-11-12) ; Traefik sur `http://localhost`. Lis l'en-tête de build s'il existe (sinon dis-le) AVANT et APRÈS tes mesures ; **aucun redémarrage, aucune reconstruction, aucune migration**. Back lu dans `/home/erutheone/project/mafia-clean-city`, branche `main` @`467ec350` (dis le SHA que tu lis ; dernier commit touchant `internal_affairs/` : `228d7e0f`).

      mafia-clean-city-game-back-1 Up 18 hours (healthy)
      mafia-clean-city-traefik-1 Up 47 hours
      mafia-clean-city-pg-1 Up 47 hours (healthy)
      mafia-clean-city-redis-1 Up 47 hours (healthy)
      (+ bo-back, bo-front, docker-socket-shim)

- **Compte** : jetable frais `jd-rens-…` (`POST /v1/auth/signup`, Idempotency-Key requis, jeton à `payload.data.access_token` ; puis `POST /v1/session/open`). **Masque jetons et mots de passe dans `mesures/`** (`Bearer ***`). Ne touche à AUCUN compte existant.
- **Ce qui est atteignable** : un compte neuf a un roster d'acteurs VIDE ⇒ la route des acteurs se mesure (corps réel, dont la présence ou non du prix) ; le POST d'achat sur une référence inexistante se mesure (corps d'erreur réel). Un achat RÉUSSI et un 402 exigent un acteur au roster : **aucune route joueur n'en crée** (dette TD-1183). Tu peux poser un acteur **sur TON compte jetable seulement** (INSERT/UPDATE bornés à ton `player_id` dans le conteneur Postgres, aucun changement de schéma) pour mesurer le 200 et le 402 réels — sinon marque ces corps **DÉDUITS** du `return` / des `throw` du service, avec `fichier:ligne`.
- **B⁻** : colonnes des tables `internal_affairs` (et voisines) que les deux routes ne projettent pas.

## Front (F) — à lire au commit ÉPINGLÉ
- Dépôt `/home/erutheone/project/mafia-unity-C1-renseignement`, commit **`b2e063995808d427ae8c9abfbd9109a10b7aac20`** (branche `lot/client1-renseignement-39`, 2 commits sur le cumul `90e6eff2`) ; lecture : `git -C /home/erutheone/project/mafia-unity-C1-renseignement show b2e06399:<chemin>`.
- Contrôleur : `Assets/Scripts/Operational/Forensic/ForensicScreenController.cs` ; DTO : `Assets/Scripts/Operational/Forensic/ForensicDtos.cs` ; client réseau : `Assets/Scripts/Operational/Forensic/ForensicClient.cs` ; résolveurs de mots : `ForensicResolvers` (même dossier) ; refus : `Assets/Scripts/I18n/RefusServi*.cs`. Tests : `Assets/Tests/PlayMode/ForensicScreenPlayModeTests.cs`. Méthode du mandat (temps 4) : pour chaque champ de DTO, usages comptés, chaque site lu et classé RENDU / LOGIQUE / IGNORÉ ; tout ce qui est affiché sans venir d'un champ (littéraux, nombres en dur) listé avec `fichier:ligne`.
- **Captures de ce que le front affiche** : `captures/` (8 PNG `E14<a|b|c|d>_Renseignement_<1080x1920|1080x2400>.png` + `journal.tsv`, sortie de l'instrument — l'image prime sur lui). Vrai shell, compte neuf de la pile, FR. ⚠️ **Les corps y sont FABRIQUÉS, et c'est DÉCLARÉ** : bandes et roster (4 acteurs : lawyer steady, clerk nervous, clerk unavailable, lawyer gone ; prix 800000 centimes) passés à l'écran sans réseau ; la RÉPONSE du POST fabriquée dans le test (`Assets/Tests/PlayMode/PlanchesParEcranCapturePlayModeTests.cs`, `CorpsAchatServi` / `CorpsRefusServi`) — c'est à TOI de confronter ces corps fabriqués aux corps RÉELS du back. Le bundle i18n est celui que le shell amorce sur la pile (servi). États : `E14a` prix dit · `E14b` achat 200 `band: watching` · `E14c` 402 `PAYMENT_REQUIRED` + `user_facing_i18n_key: error.payment.required` · `E14d` 404 `RESOURCE_NOT_FOUND` + `error.resource.not_found`. Tu ne juges pas la mise en pixels (autre juge).

## Écarts ASSUMÉS déjà connus (re-vérifie, ne recopie pas)
| information | raison déclarée |
|---|---|
| la bande achetée n'est pas relisible après coup (aucune route ne la resert) | dette TD-1180 (back) |
| l'achat est répétable sur le même acteur | dette TD-1181 (arbitrage produit) |
| aucun parcours joueur ne met un acteur au roster | dette TD-1183 (back) |
| dénominateur du compteur de pistes « /2 » (maquette « /1 ») | dette connue, hors périmètre |
| HUD du compte neuf (argent, jour) ≠ maquette | état du compte, hors ㊴ |

## Ce qui N'EST PAS fourni — et ne doit pas être cherché
- les notes d'implémentation du chantier, les messages de commit ;
- **tout rapport ou mesure de juge précédent (visuel ou données) : INTERDITS** — `Tools/juge-donnees/**` SAUF ce répertoire, `Tools/juge-visuel/**`, dans ce dépôt comme dans `/home/erutheone/project/mafia-builder-city-clean` et `/home/erutheone/project/mafia-unity-F` ;
- les « choix » non sourcés : s'ils ne sont pas dans le dossier, ils n'existent pas.

## Format du rapport
Celui du mandat (`rapport.md`) : verdict APPROUVÉ | NON en tête, trois comptes + somme recomptés par `mesures/controle-arithmetique.py` (positif rc=0, négatif rc≠0), table de couverture B/M/F, « passé à côté ? » séparé des défauts, section « non vérifié » obligatoire. En-tête de build (ou son absence) avant/après dans le rapport.
