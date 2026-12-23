# Dossier — police (⑮ Les inspections, ⑰ Le commissariat) — r-pixel 2026-12-22

## Référence (l'image fait autorité)
Re-rendue depuis l'atelier `c4612ce` (`ecrans-brennar-6.html`, copie hors dépôt, `Tools/rendre-tel.py ... 3.6`, 1080×2102).

| fichier | cadre | rôle |
|---|---|---|
| `references/cadre-32.png` | #32 registre de dispatch | nominal ⑮ |
| `references/cadre-33.png` | #33 déposer un signalement | état ⑮ (bloc dépôt) |
| `references/cadre-31.png` | #31 ce qu'ils savent | nominal ⑰ |
| `references/cadre-34.png` | #34 retour de bâton | non jugé (état non capturé) |

Re-rendu contre `../reference-⑮/⑰` : 0,66 % / 0,28 % de pixels à plus de 6/255, tous à y ≥ 2027 (`mesures/rerendu-bas-*.png`) : arrondi bas du cadre, et sur #31 le rendu neuf laisse voir le haut du pied « Quatre d'entre eux vous chassent », coupé. Le rendu neuf fait foi.

## Captures (copies de la passe complète 22/12, client `ff2dc8a2`, pile back `18101ae6`, compte neuf)
Tests sources tous PASSED (INDEX de la passe).

| fichier | écran | sha256 (16 premiers) |
|---|---|---|
| `145-e09-inspections-nominal-1080x2400.png` | ⑮ principale | cf44ea671378959f |
| `145-e09-inspections-nominal-1080x1920.png` | ⑮ | 2e39df3491757268 |
| `020-les-inspections-1080x2400.png` | ⑮ planche | 2c0d8d5d7e8ce1b3 |
| `089-m3-le-commissariat-1080x2400.png` | ⑰ principale | 42731a540ef21ebd |
| `089-m3-le-commissariat-1080x1920.png` | ⑰ | fce256ef44a9c9a8 |
| `025-le-commissariat-1080x2400.png` | ⑰ planche | a06072d6db1b31ae |

## Échelle
Référence et contenu en jeu : 1080 px = 300 CSS (×3,6), rapport 1,00 (filet épais du listing : 944 px réf, 938 px jeu).

## Assumés
Bandeau et onglets, ronds d'onglets vides, valeurs servies d'un compte neuf (files VIDE, commissariat sans relevé, bâtiment désigné).

## Périmètre lu
`mandat-⑮.md`, `mandat-⑰.md`, `MANDAT-2026-09-22.md`, `r2-⑮-2026-09-22/dossier.md`. Ouverts en plus, hors `mandat*.md` : `ARBITRAGES-user-2026-09-07.md` (extraits), l'en-tête de `CLOTURE-decor-2026-10-09.md`, les PNG `etats-vides/maquette-2026-09-07/vide-*.png`. Non ouverts : `constats-a-rejuger-*`, rapports r1, r2, r-groupe. Le `dossier.md` de r2 et `MANDAT-2026-09-22.md` m'ont montré des intitulés de constats r1. Aucun code client.
