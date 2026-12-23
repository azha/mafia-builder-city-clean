# Dossier — ③ La Carte de Brennar (city map) — r4 — 2026-12-22

## L'écran
La ville de nuit peinte : quartiers nommés, fleuve, port ; lire où ça chauffe, repérer chez soi et y approcher. Onglet EMPIRE (défaut).

## Références (l'IMAGE fait autorité ; 1080×2102 = 300 CSS × 3,6)
| fichier | rôle |
|---|---|
| `reference-1080x2102.png` | cadre nominal #22 « Brennar la nuit » de `/home/erutheone/project/atelier3d-mafia/ecrans-brennar-6.html` |
| `reference-chez-vous-1080x2102.png` | cadre #24 « approcher : chez vous » |
| `reference-presence-1080x2102.png` | maquette ultérieure (26/09) des marques de présence du joueur sur les quartiers (ruling user 24/09 : présence et nombre, sans icône ; les carrés peints des 3 quartiers Glass sortent de la peinture) |

Cadres numérotés à partir de 0 (`<div class="cadre">`). La CSS nomme les valeurs, l'image gagne.
Polices : la référence est rendue par Chrome (Georgia → Noto Serif) ; le client embarque DejaVu. Un écart de FAMILLE est un arbitrage ; la hauteur de capitale se compare.

## Captures en jeu (datées — une seule résolution)
| fichier | état | prise le |
|---|---|---|
| `captures/sous-chrome-2026-09-26.png` 1080×2400 | sous le chrome du shell | 26/09, sha256 cb6c1563f66d |
| `captures/hors-chrome-2026-12-21.png` 1080×2400 | la carte seule, hors chrome, code courant | 21/12, sha256 864556dc151d |

La capture sous chrome est ANTÉRIEURE à des changements du client (chrome, libellés) ; pour le contenu de la carte, la capture hors chrome fait foi ; pour un écart vu sur la seule capture sous chrome, le dire. Aucune capture 1080×1920 à jour : à écrire en « non vérifié ».
Échelle : contenu à ×3,6 des deux côtés (rapport 1,00). Le chrome (bandeau, dock) n'est pas à cette échelle.

## Critère (ruling 21/12, campagne pixel perfect)
Remonter A, B **et C**, chaque écart chiffré, avec sa classe : A/B = perçu par un joueur ; C = pixel ou nuance. Tolérances : couleur d'aplat 6/255, espacement 10 %. Contraste plancher 4,5:1.

## Écarts assumés (inventorier, classer ASSUMÉ, vérifier « rendu proprement »)
- La couche d'ÉTAT de la maquette (écussons de conviction, punaises, nappe et lueur de chaleur) là où la donnée du compte ne la porte pas : noter ce qui manque, classer ARBITRAGE.
- Le bouton « Chaleur » en bas à gauche, absent de la maquette : sa présence ne se compte pas, sa forme se mesure.
- Valeurs, nombre et noms de bâtiments du compte différents de la maquette.

## Non fourni (ne pas chercher)
Code (`Assets/Scripts`), notes d'implémentation, dossiers et rapports des tours précédents.
