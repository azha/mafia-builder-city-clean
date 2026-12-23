# Mandat pré-rempli — ㊲ La réputation — dossier `reputation`

> Généré par `Tools/juge-visuel/construire-dossiers.py` le 2026-09-23 (§DA-3). Le juge lit ceci, puis
> `.claude/skills/juge-visuel/mandat-juge.md` (dépôt back) qui est LA méthode. Tout ce qui est marqué
> « pré-rempli » vient d'une lecture mécanique (front.md, AppShell.cs, le contrôleur) : à confronter
> à l'image, jamais à croire sur parole.

## L'écran
- **Nom** : La réputation (㊲, canon `sans id canon (écran neuf)`) — contrôleur `ReputationScreenController`
- **Ce qu'on vient y faire** (pré-rempli, front.md « Montre ») : non fourni (front.md ne porte pas de puce « Montre » pour cet écran)
- **Chemin joueur pour y arriver** : Plus → LA RÉPUTATION
- **Routes lues dans le contrôleur** : `/v1/lieutenants`, `/v1/lieutenants/`, `/v1/me/house-rules`, `/v1/me/reputation?lieutenant_id=` (`../mafia-builder-city-clean/Assets/Scripts/Operational/Reputation/*.cs`)
- **État `front.md`** (en-tête) : — `screen_b3` · « le miroir » · **ÉCRAN NEUF** (2026-08-27 nuit)

## Référence (fait autorité : l'IMAGE)
| fichier | rôle | taille px | facteur | largeur CSS ↔ largeur Unity |
|---|---|---|---|---|
| `reputation/reference-1080x2102.png` | cadre nominal `ecrans-brennar-6.html` #120 rendu | 1080×2102 | ×3.6 | 300 CSS = 1080 px |
- **Cadres de la maquette** : `ecrans-brennar-6.html` 119, 120, 121, 122, 123, 124, 144 — atelier `9f38a24`. Cadres d'ÉTATS : les autres numéros du groupe.
- **Attribution cadre ↔ écran** : mesurée. le contrôleur cite m-120.png
- ⚠️ La référence fait **1080×2102** (le `.tel` de l'atelier est en 9:17,5) ; la capture fait 1080×2400
  (9:20). On aligne par PARTIES, en % de la largeur — pas par le pixel absolu.
- Polices : le rendu passe par Chrome sur cette machine (`fc-match Georgia` → Noto Serif, `fc-match
  sans-serif` → Noto Sans) ; le client embarque DejaVu. Un écart de FAMILLE est un arbitrage.

## Captures en jeu attendues
- `Assets/Screenshots/screen_b3_reputation_sous_chrome_1080x2400.png` — existe. Une capture est une mesure DATÉE : la reprendre APRÈS
  le dernier correctif, sur `main` du jour, et écrire son SHA ici.

## Ordre de lecture et identité (à écrire par le juge sur la référence SEULE — mandat §0)
- 1ʳᵉ chose que l'œil rencontre : <non pré-rempli : c'est le travail du juge>
- traits d'identité (3 à 5) : <idem>

## Ce que ce dossier ne fournit pas
- aucune capture prise pour ce mandat ; aucun rapport précédent lu ; pas de 2ᵉ résolution.

## Écarts ASSUMÉS (arbitrage du 24/09, maintenu par f2 le 22/12 — TD-1493)
- Tuile ENFREINTES absente (2 tuiles au lieu de 3) : le back ne projette pas ce compte.
- Kicker « PAS JUGEABLE » N’EST PAS « MOYEN » et les 3 lignes d’explication absents : textes non servis.
