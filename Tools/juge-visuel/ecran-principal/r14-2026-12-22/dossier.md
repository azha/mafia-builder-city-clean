# Dossier du juge visuel — ① Intérieur de district — 22/12

## L'écran
La ville jouée : le quartier en 3D, les bâtiments du joueur et leurs marques, le bandeau haut et le dock. On y arrive depuis la carte en ENTRANT dans le quartier. Compte neuf : 5 bâtiments à La Lisière ; lien « Acheter un local » (fonction postérieure à la référence : sa présence est assumée, sa forme et sa lisibilité se jugent). Aucune fiche ouverte.

## Références (l'IMAGE fait autorité)
| fichier | rôle |
|---|---|
| `ecran-canon-propre.png` | canon ratifié « état N », **1176×2091 à ×3,0** (392 CSS) ; source `hud-brennar-canon.html` dans `/home/erutheone/project/atelier3d-mafia/` |

## Captures en jeu — 22/12, client `1efb0190`, back servi `64537793` (en retard sur `main` du back : écarts de ticks/ordonnanceur seulement), compte NEUF, deux résolutions
Chemin joueur : ouverture de session puis le geste dit ci-dessous.
| fichier | taille | empreinte |
|---|---|---|
| `captures/district-1080x2400.png` | 1080x2400 | sha256 3140cfea3eb0 |
| `captures/district-1080x1920.png` | 1080x1920 | sha256 f26096026774 |

## Écarts assumés (inventorier, classer ASSUMÉ, vérifier « rendu proprement »)
Liste héritée du tour 11 (23/09), ci-dessous.

## Écarts ASSUMÉS — déjà tranchés : à inventorier, à classer ASSUMÉ, à vérifier « rendu proprement »

| ce qu'on voit | pourquoi (source) | ce qui le ferait SORTIR de l'assumé |
|---|---|---|
| la bande du nom de district sous la barre, absente du canon ; elle cède la place au bandeau quand il parle | D3 ; front.md §4 L (25/08) ; `hud-brennar.html` l.82/176 ; CLIENT-2 `mafia-unity-F` (branche `ecrans/2026-09-23`) `0b49a634` (CanvasGroup) | la bande reste visible pendant que le bandeau parle, ou le nom n'est pas `interior.name` |
| l'anneau **crème** autour du badge du bâtiment dont la fiche est ouverte (la sélection) | D4 ; r9 M6 ; CLIENT-2 `mafia-unity-F` (branche `ecrans/2026-09-23`) `e9db74eb` | un anneau or, deux anneaux, ou un anneau sans fiche ouverte |
| le bandeau « {nom} a un rapport pour vous — lire » (le canon : « ✉ Sal a un rapport du soir — lire ») | D5 (un rapport OUVERT, une fois par session) ; Tools/atelier-2026-09-22/22 §7.1 C (« du soir » tombe) ; CLIENT-2 `mafia-unity-F` (branche `ecrans/2026-09-23`) `c5ab2a6e` | le bandeau revient dans la même session, ou le nom affiché est un identifiant |
| les autres bandeaux : « La brigade quadrille le quartier — planquez la caisse », « Les indics parlent : la brigade s’agite », « {nom} attend vos ordres » / « La ville attend vos ordres », mot d'action or « trancher » / « lire » ; un seul à la fois (descente > ville > carte > rapport), 5 s puis fondu | Tools/atelier-2026-09-22/22 §7.1 C ; CLIENT-2 `mafia-unity-F` (branche `ecrans/2026-09-23`) `0b49a634` | deux bandeaux ensemble, un chiffre, un glyphe, une annonce répétée |
| aucun glyphe dans le bandeau (✉ ⚠ 🚨 retirés) | D11 | un glyphe réapparaît |
| la descente : médaillon « DESCENTE » en braise, cerclage et filet qui battent, aiguille qui tremble | mot du canon `hud-brennar.html:255` (Tools/atelier-2026-09-22/23 §2, tranché) ; CLIENT-2 `mafia-unity-F` (branche `ecrans/2026-09-23`) `881c17f6` | la descente s'affiche sans `heat.escalated` du district, ou la barre ne revient pas à l'état nommé |
| le gyrophare CACHÉ le jour ; la nuit, sa lueur est centrée sur la voiture de police du district D (pas à la place du canon) | D7 ; `hud-brennar.html:75` ; Tools/atelier-2026-09-22/22 §7.2 ; CLIENT-2 `mafia-unity-F` (branche `ecrans/2026-09-23`) `881c17f6` | une lueur de jour, une lueur sur un toit, ou sans `escalated` |
| « CHALEUR » (canon « Heat ») ; bandes Froid · Tiède · Chaud · Brûlant au lieu de « 37 % » | points 11 et 19 du 07/09 ; Tools/atelier-2026-09-22/22 §7.1 A | un pourcentage, ou « Heat » |
| le médaillon dit la VILLE, la case 3 le DISTRICT | points 7 et 8 du 07/09 ; CLIENT-2 `mafia-unity-F` (branche `ecrans/2026-09-23`) `9b6625ba` | la case 3 porte le bucket de la ville ou du bâtiment |
| les cases « À COLLECTER · REVENUS · CHALEUR LOCALE » en bandes (Rien / Prêt / Plein · Au repos / Rapporte · la chaleur) ; « — » quand la donnée manque | point 8 ; Tools/atelier-2026-09-22/22 §7.1 A ; CLIENT-2 `mafia-unity-F` (branche `ecrans/2026-09-23`) `9b6625ba` | un chiffre (R2.2) |
| l'argent « 24 850 € », sans centimes, espace fine U+202F ; AUCUN fil de ratio sous l'argent | point 10 ; D2 (option b) | des centimes, un fil de ratio |
| la phase seule (« Soirée », « Plein jour »), sans heure | point 16 ; D16 | une heure, ou « Matin » |
| le dock Empire · Famille · Filière · Plus, ronds VIDES | D6 ; point 15 | une icône, ou « Marché » |
| le titre de fiche = l'enseigne seule, en capitales ; sous-titre « {type} · {district}, îlot {block}[, n° {rang}] » | point 12 ; Tools/atelier-2026-09-22/22 §7.1 B ; D12 | le nom composé, un titre rétréci, plus de 2 lignes |
| la couche du district : un libellé par ancre, 9 px CSS, sans chiffre, pas de glyphe sur une ancre qui porte plusieurs types | CLIENT-2 `mafia-unity-F` (branche `ecrans/2026-09-23`) `e9db74eb` (r9 B1, B3) | des libellés superposés |
| « état inconnu » / « type inconnu » / « — » | D8 | une valeur brute |


## Aussi ASSUMÉ (décisions déjà prises, vérifier « rendu proprement »)
- Le bandeau du haut (ARGENT, manomètre, date) est le chrome commun à tous les écrans, repris dans un lot à part : inventorier ses écarts, les classer ASSUMÉ, ne pas les compter en A/B.

## Aussi ASSUMÉ
- En 1080×2400, des bandes pleines bordent la scène (fond d’image de taille fixe) : question posée, inventorier sans compter en A/B.

## Critère (campagne pixel perfect, ruling 21/12)
Remonter A, B **et C**, chaque écart chiffré, avec sa classe : A/B = perçu par un joueur (élément absent, fond, matière, texte, geste, lisibilité) ; C = pixel ou nuance. Tolérances : couleur d'aplat 6/255, espacement 10 %. Contraste plancher 4,5:1.
Les références font 9:17,5 et les captures 9:20 (2400) ou 9:16 (1920) : aligner par PARTIES, en % de la largeur.

## Non fourni (ne pas chercher)
Code (`Assets/Scripts`), notes d'implémentation, dossiers et rapports des tours précédents.
