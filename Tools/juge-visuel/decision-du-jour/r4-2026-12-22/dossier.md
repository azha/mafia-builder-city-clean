# Dossier du juge visuel — ⑤ La décision du jour — 22/12

## L'écran
Lire la carte à fort levier du jour — ce qu'elle pèse — et la trancher. Table de feutrine, carte distribuée, jeton de budget. Montée en surimpression depuis l'Accueil. ⚠️ La carte photographiée est FABRIQUÉE (un compte neuf n'en a pas de servie) : « des rapports à lire », tactique, portée modérée, urgence faible, jeton libre.

## Références (l'IMAGE fait autorité)
| fichier | rôle |
|---|---|
| `reference-1080x2102.png` | cadre nominal `ecrans-brennar-6.html` #4 (×3,6, 300 CSS) |
| `etats/v6-5.png … v6-8.png` | les cadres d’états 5 à 8 (×3,6) |

## Captures en jeu — 22/12, client `3a0dce77`, back servi `64537793` (en retard sur `main` du back : écarts de ticks/ordonnanceur seulement), compte NEUF, deux résolutions
Chemin joueur : ouverture de session puis le geste dit ci-dessous.
| fichier | taille | empreinte |
|---|---|---|
| `captures/decision-1080x2400.png` | 1080x2400 | sha256 5264aa8c6683 |
| `captures/decision-1080x1920.png` | 1080x1920 | sha256 21bbe76d15d4 |

## Écarts assumés (inventorier, classer ASSUMÉ, vérifier « rendu proprement »)
- Titre, type et jauges différents de la maquette (données de la carte fabriquée).
- Source, pour NOMMER les valeurs : `/home/erutheone/project/atelier3d-mafia/ecrans-brennar-6.html` #4-#8 (0-based) + `chassis6.py`. Police : référence Chrome (Noto), client DejaVu : famille = arbitrage.

## Aussi ASSUMÉ (décisions déjà prises, vérifier « rendu proprement »)
- Le bandeau du haut (ARGENT, manomètre, date) est le chrome commun à tous les écrans, repris dans un lot à part : inventorier ses écarts, les classer ASSUMÉ, ne pas les compter en A/B.
- La rangée « LAISSER SUR LE TAPIS » a été retirée (geste sans effet).
- La barre d'onglets reste visible sous la décision : c'est la sortie de l'écran avant le geste.

## Critère (campagne pixel perfect, ruling 21/12)
Remonter A, B **et C**, chaque écart chiffré, avec sa classe : A/B = perçu par un joueur (élément absent, fond, matière, texte, geste, lisibilité) ; C = pixel ou nuance. Tolérances : couleur d'aplat 6/255, espacement 10 %. Contraste plancher 4,5:1.
Les références font 9:17,5 et les captures 9:20 (2400) ou 9:16 (1920) : aligner par PARTIES, en % de la largeur.

## Non fourni (ne pas chercher)
Code (`Assets/Scripts`), notes d'implémentation, dossiers et rapports des tours précédents.
