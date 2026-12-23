# Dossier du juge visuel — ③ La Carte de Brennar  — 22/12

## L'écran
La ville de nuit peinte : quartiers nommés, fleuve, port ; lire où ça chauffe, repérer chez soi et y approcher. Onglet EMPIRE. État 1 « CarteVille » : la carte à l'arrivée. État 2 « CarteChezVous » : après toucher le quartier du joueur.

## Références (l'IMAGE fait autorité)
| fichier | rôle |
|---|---|
| `reference-1080x2102.png` | cadre #22 « Brennar la nuit » (×3,6, 300 CSS) ↔ CarteVille |
| `reference-chez-vous-1080x2102.png` | cadre #24 « approcher : chez vous » ↔ CarteChezVous |
| `reference-presence-1080x2102.png` | maquette ultérieure (26/09) des marques de présence (ruling user 24/09 : présence et nombre, sans icône) |

## Captures en jeu — 22/12, client `9c5fd03f`, back servi `64537793` (en retard sur `main` du back : écarts de ticks/ordonnanceur seulement), compte NEUF, deux résolutions
Chemin joueur : ouverture de session puis le geste dit ci-dessous.
| fichier | taille | empreinte |
|---|---|---|
| `captures/carte-1080x2400.png` | 1080x2400 | sha256 af59f875d4d0 |
| `captures/carte-1080x1920.png` | 1080x1920 | sha256 643a595fa2c8 |
| `captures/chez-vous-1080x2400.png` | 1080x2400 | sha256 14384fd4197d |
| `captures/chez-vous-1080x1920.png` | 1080x1920 | sha256 80104a262a32 |

## Écarts assumés (inventorier, classer ASSUMÉ, vérifier « rendu proprement »)
- La couche d'ÉTAT de la maquette (écussons, punaises, nappe et lueur de chaleur) là où la donnée du compte ne la porte pas : noter, classer ARBITRAGE.
- Le bouton « Chaleur » en bas à gauche : sa présence ne se compte pas, sa forme se mesure.
- Valeurs, nombre et noms de bâtiments différents de la maquette (compte neuf : 5 bâtiments à La Lisière).
- Source des cadres, pour NOMMER les valeurs : `/home/erutheone/project/atelier3d-mafia/ecrans-brennar-6.html` (cadres numérotés à partir de 0). Polices : référence rendue par Chrome (Noto), client en DejaVu : famille = arbitrage.

## Aussi ASSUMÉ (décisions déjà prises, vérifier « rendu proprement »)
- Le bandeau du haut (ARGENT, manomètre, date) est le chrome commun à tous les écrans, repris dans un lot à part : inventorier ses écarts, les classer ASSUMÉ, ne pas les compter en A/B.
- La légende de pied « Brennar, la nuit… pincez pour approcher » n'est pas affichée : son texte n'est pas encore servi par le serveur, sa place est gardée.
- Sur un écran 16:9, la ville est montrée ENTIÈRE avec deux bandes latérales plutôt que rognée.

## Critère (campagne pixel perfect, ruling 21/12)
Remonter A, B **et C**, chaque écart chiffré, avec sa classe : A/B = perçu par un joueur (élément absent, fond, matière, texte, geste, lisibilité) ; C = pixel ou nuance. Tolérances : couleur d'aplat 6/255, espacement 10 %. Contraste plancher 4,5:1.
Les références font 9:17,5 et les captures 9:20 (2400) ou 9:16 (1920) : aligner par PARTIES, en % de la largeur.

## Non fourni (ne pas chercher)
Code (`Assets/Scripts`), notes d'implémentation, dossiers et rapports des tours précédents.
