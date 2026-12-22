# Provenance des images jugées — ㉚ `ecran_appro` — r2 du 2026-12-22

Les grandes images ne sont pas recopiées ici (dépôt) : seules leurs empreintes.

## Référence du dossier (fait autorité)

| fichier | sha256 |
|---|---|
| `Tools/juge-visuel/ecran_appro/reference-1080x2102.png` (cadre 48) | `78b869ad81a50fdd…be64c14c` |

## Captures jugées (`Tools/juge-visuel/recapture-2026-12-22/`)

| fichier | sha256 |
|---|---|
| `E03_Chanedappro_1080x2400.png` | `627fa7d3e50b20da…1662b931` |
| `E03_Chanedappro_1080x1920.png` | `1361cef46e9ffa10…2ee41d4b` |
| `E03_Chanedappro_bas_1080x2400.png` | `1abd1b0689531a69…bd6bc89d` |
| `E03_Chanedappro_bas_1080x1920.png` | `501c5c11dea6b5c4…f0bbcf1fd` |

`recapture-2026-12-22/INDEX.md` : « Recaptures CLIENT-2 (pile de dev, compte neuf, 22/12 ~23h) ·
test `ClichePlanchesParEcran` ».

## Témoins de maquette rendus pour ce rapport (hors dépôt, dans le scratchpad de session)

La capture porte un bloc « La chaîne / LES MAILLONS » qui n'a **aucun homologue dans le cadre 48**.
La ligne ㉚ de `Tools/juge-visuel/INDEX.md` rattache aussi à cet écran les cadres 154 et 159 ; ils ont
donc été rendus pour servir de témoins :

    cp ~/project/atelier3d-mafia/ecrans-brennar-6.html <scratchpad>/maq/      # 0 référence externe
    python3 Tools/rendre-tel.py <scratchpad>/maq/ecrans-brennar-6.html 48  <scratchpad>/rendus/cadre-48.png  3.6
    python3 Tools/rendre-tel.py <scratchpad>/maq/ecrans-brennar-6.html 154 <scratchpad>/rendus/cadre-154.png 3.6
    python3 Tools/rendre-tel.py <scratchpad>/maq/ecrans-brennar-6.html 159 <scratchpad>/rendus/cadre-159.png 3.6

(la copie évite d'écrire le fichier temporaire de `rendre-tel.py` dans le dépôt de l'atelier)

| cadre | étiquette lue dans la source | sha256 du rendu |
|---|---|---|
| 48 | « Commander — et il n'y a plus rien » | `78b869ad81a50fdd…be64c14c` |
| 154 | « ㉚ La chaîne vue du graphe — GET /v1/supply-chain/graph + GET /v1/me/buildings » | `4df792d410fe159e…8ab9fcd662` |
| 159 | « ㉚ La chaîne — les routes (la liste défilée jusqu'aux routes) » | `d00112402e4e00c6…22a94923` |

**CONTRÔLE POSITIF DE L'INSTRUMENT DE RENDU** : le rendu du cadre 48 fait le **même sha256** que
`reference-1080x2102.png` du dossier — bit à bit. Les témoins 154 et 159 sont donc produits par la
même chaîne que la référence ratifiée (mêmes polices DejaVu forcées par
`Tools/polices/fonts-dejavu.conf`, même échelle ×3,6, « ✅ non rogné », 1080×2102).

## Ce qui n'a pas été lu (mandat)

`Assets/Scripts`, les notes d'implémentation, et les rapports des juges précédents de cet écran
(`r1-2026-09-07/`, `r2-2026-09-22/`, `r-groupe-2026-10-07/`, `r-2026-12-22/`).
