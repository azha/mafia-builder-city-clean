# Juge visuel ⊥ — ③ La Carte de Brennar — r5 — 2026-12-22

Juge à contexte vierge. N'a ouvert que ce répertoire. Scripts : `mesures/m1_structure.py`,
`mesures/m2_chezvous.py`, `mesures/m3_out.txt` (chacun imprime la taille des images ouvertes).

## Verdict : NON APPROUVÉ

L'état 1 (CarteVille) est très proche de la maquette — même ville, même palette, même rythme — mais
il a perdu la seule ligne qui enseigne les deux gestes. L'état 2 (CarteChezVous) n'est pas la
maquette : il n'approche pas, et il remplace une carte de prose avec CTA or par une colonne de
21 lignes clé/valeur qui recouvre le quartier qu'elle décrit.

## Contrôle positif — ce que l'instrument trouve ÉGAL

| grandeur | réf | jeu | Δ |
|---|---|---|---|
| fleuve Le Threnny (aplat, médiane 15 px) | (28, 74, 94) | (28, 74, 94) | 0/255 |
| or de la valeur ARGENT | (242, 201, 107) | (242, 201, 106) | 1/255 |
| témoin froid Le Verre (R−B) | −30 | −32 | 2 |
| nom du fleuve « LE THRENNY » centré | x≈540 | x≈540 | 0 |
| 18 quartiers + Le Port + Le Threnny, mêmes noms, mêmes positions relatives | 20 libellés | 20 libellés | 0 |
| rose des vents « N » (haut droite, quadrilobe) | présente | présente | — |
| bacs/grues du Port (3 mâts + 2 coques) | présents | présents | — |
| deux passerelles pointillées sur le fleuve | 2 | 2 | 0 |
| bosquets verts (Verrier, Marne-Basse, Les Friches) | 3 | 3 | 0 |
| ruban or de la voie (traverse La Colonne → Verrier) | présent | présent | — |
| semis de points (jaunes/cyan/blancs) par quartier | présent | présent | — |
| libellé « LA LISIÈRE » en or + « N BÂTIMENTS » (maquette présence) | or (242,201,107) | or | 0 |
| contraste du libellé « Chaleur : affichée » | — | 10,84:1 | ≥ 4,5 ✔ |
| contraste du titre de panneau chez-vous | 10,74:1 | 18,05:1 | ≥ 4,5 ✔ |
| 1920 : rien de coupé en bas (y = h−6 dans la carte) | — | (14, 19, 30) | — |

## 0. L'écran, tel que la maquette le dit

**But** : lire la ville d'un coup d'œil — où ça chauffe, où l'on est chez soi — puis y approcher.
**Ordre de lecture** : (1) la jauge CHALEUR, disque or suspendu au centre du bandeau, 17,4 % de la
largeur ; (2) la ville peinte, deux rives séparées par le Threnny turquoise, seul aplat clair de
l'image ; (3) les marques d'état (écussons numérotés, nappe ocre du quartier de présence, nom en or
+ compte de bâtiments) ; (4) la légende italique de bas de carte, qui donne les deux gestes.
**Zones** : bandeau (argent / jauge / jour-phase) · carte plein cadre · légende de pied.
**Traits d'identité** : le bleu nuit très sombre percé de semis de lumières ; le turquoise du fleuve ;
l'or réservé (jauge, voie, quartier du joueur, CTA) ; les quartiers nommés en capitales espacées
posées sur la trame ; la nappe ocre chaude qui désigne *chez vous*.
**État 2** : la vue **approche** — La Lisière occupe la moitié basse, pastille centrale, quatre
médaillons d'action autour, et une carte de bas d'écran dit en prose qui elle est, avec un CTA
encadré or « ENTRER / dans le district ».

## 4. Lecture globale — l'écran en jeu se lit-il comme la maquette ?

**État 1 : oui, à une phrase près.** Même but, même ordre de lecture (jauge, puis ville, puis le nom
en or de chez-soi), mêmes traits d'identité : le fleuve tombe au pixel sur la même couleur, l'or de
l'argent à 1/255, les 20 libellés sont là, le semis et les bosquets aussi. Deux choses troublent :
la **légende de pied a disparu** (682 px d'encre dans la réf, 39 dans la bande homologue du jeu) —
c'est le seul endroit où le joueur apprend « pincez pour approcher, touchez un quartier », donc une
perte de **but**, pas de décor ; et la **nappe ocre de chez-vous** n'est pas rendue (R−B = −18 en jeu,
+24 dans la maquette de présence), de sorte que le quartier du joueur se signale par son seul libellé.

**État 2 : non.** Deux ruptures, et elles sont de rang. D'abord la carte **n'approche pas** : la
capture chez-vous est, hors panneau, la même vue ville que l'état 1 (fleuve au même aplat, mêmes
quartiers aux mêmes places) — le geste central de l'écran ne produit aucun changement d'échelle.
Ensuite, l'information arrive sous la forme d'une **colonne pleine hauteur à droite** (334 px =
30,9 % de la largeur, 1920 px = 80 % de la hauteur) portant **21 lignes clé/valeur** là où la
maquette tient en 4 lignes de prose dans une carte de bas d'écran ; cette colonne **recouvre
La Lisière elle-même**, plus Sarnes, Dépôt-Est, Le Verre et Pont-Gris. L'ordre de lecture s'inverse :
l'œil part du tableau, pas de la ville. Enfin le **CTA perd son or** : bloc encadré 343×98 px à encre
(242,201,107) dans la maquette, barre grise plate 296×30 px en jeu, posée en pied de colonne.

## 3. Écarts

| # | partie (id) | classe | réf | jeu | delta | script | note |
|---|---|---|---|---|---|---|---|
| 1 | `E2.approche` — échelle de la vue | **A / BLOQUANT** | vue approchée : La Lisière ≈ 60 % de la largeur, pastille + 4 médaillons | vue ville inchangée : fleuve à (540,1130)=(28,74,94), quartiers aux mêmes places qu'à l'état 1 | facteur de zoom 1,0 au lieu de ≈ 3 | m2/B,C | le geste « touchez un quartier » ne change pas l'échelle ; le but de l'écran (« y approcher ») n'est pas rendu |
| 2 | `E2.panneau` — forme et emprise | **A / BLOQUANT** | carte de bas d'écran ≈ 1002×420 px = 92,8 % L × 20,0 % H | colonne droite x=746..1080, y=240..2160 = **30,9 % L × 80,0 % H** | +60 pt de hauteur, −62 pt de largeur | m2/C | la colonne masque La Lisière, Sarnes, Dépôt-Est, Le Verre, Pont-Gris — le quartier décrit est caché par sa propre fiche |
| 3 | `E1.legende` — légende de pied | **A / BLOQUANT** | 2 lignes italiques « Brennar, la nuit — deux rives, dix-huit quartiers / pincez pour approcher, touchez un quartier » ; 682 px clairs (>120) dans [120‑960]×[1985‑2085] | absente ; 39 px clairs dans la bande homologue | −94 % d'encre | m1/4 | seule explication des deux gestes ; en 1920 aussi (246 px = trame de carte, pas de texte) |
| 4 | `E2.cta` — « ENTRER / dans le district » | **A / MAJEUR** | bloc encadré or 343×98 px (31,8 % L × 4,7 % H), encre (242,201,107), contraste 10,27:1, 2 lignes | barre grise plate 296×30 px (27,4 % L × **1,25 %** H), fond (56,61,75), 1 ligne « Entrer » | hauteur ÷ 3,8 ; l'or disparaît | m3 | l'action principale de l'écran n'est plus le point chaud ; famille de couleur changée (or → gris) |
| 5 | `E2.titre` | **B / MAJEUR** | « La Lisière — chez vous », or (242,201,107), hauteur d'encre 40 px | « La Lisière », blanc (255,255,255), hauteur d'encre **14 px** | −65 % ; « — chez vous » absent | m3 | le panneau ne dit plus que c'est *chez le joueur* |
| 6 | `E2.corps` — densité | **B / MAJEUR** | 4 bandes de texte (prose : « rive sud · 40 blocs · froid · 4 bâtiments : le labo… ») | **21** bandes de texte clé/valeur entre y=285 et y=780 | ×5,25 | m3 | registre changé : fiche technique au lieu de phrase ; 3 valeurs affichent « pas encore relevé » en italique |
| 7 | `E1.nappe-presence` — matière du quartier du joueur | **B / MAJEUR** | La Lisière (880,1600)=(75,67,51) R−B=**+24** ; témoin froid Le Verre R−B=−15 | La Lisière (960,1780)=(21,26,39) R−B=**−18** ; témoin Le Verre −22 | nappe chaude absente (Δ R−B = 42) | m2/B | le libellé or + « 5 BÂTIMENTS » est bien rendu ; c'est la nappe sous le libellé qui manque |
| 8 | `E1.bandeau.filet` | **B / MAJEUR** | bandeau en aplat continu : x=120 → (16,25,37) à y=100, (14,20,31) à y=180, (6,11,18) à y=210 | **filet or pleine largeur à y=141‑142, (162,130,57)**, puis seconde bande grise (28,28,34) de y=141 à y=232 | 1 élément en trop + 1 bande en trop | m1/1, m1/3 | le bandeau se lit en deux étages ; la réf n'a rien à cet endroit ((20,28,40) de y=140 à y=175) |
| 9 | `E1.argent.swash` | **B / MAJEUR** | rien à gauche de la valeur | fragment courbe gris, 256 px d'encre, bbox x=**13..57**, y=40..97, tronqué par le bord gauche | élément en trop et coupé | m3 (crop `mesures/crop-argent-*.png`) | identique dans les deux résolutions ⇒ pas un aléa de capture |
| 10 | `E2.fermeture` — bouton « X » | **B / MINEUR** | absent (la carte se referme au geste) | carré rouge brique en haut à droite du panneau | en trop | — | lecture inchangée, mais vocabulaire étranger à la maquette |
| 11 | `E2.pastilles-froid` | **B / MINEUR** | ruling 24/09 : présence et nombre, **sans icône** | pastille carrée bleue + libellé « Froid » sur ~14 quartiers, **seulement à l'état 2** | icône en trop ; incohérence d'état | m2 (visuel) | le bouton dit « Chaleur : affichée » dans les **deux** captures, mais les pastilles n'apparaissent qu'après le geste |
| 12 | `E1.chaleur.bouton` — forme (dossier : « sa forme se mesure ») | **B / MINEUR** | pas de contrepartie | rectangle plat à angle vif 185×34 px (x=13..211, y=2106..2135), fond (56,61,75), libellé bas-de-casse « Chaleur : affichée », contraste 10,84:1 | — | m3 | contraste conforme ; forme sans parenté avec le vocabulaire de la maquette (pilules, écussons, cadres or) — lit comme une étiquette d'outillage |
| 13 | `E1.jauge` — diamètre de l'anneau | **C** | 188 px = **17,41 %** de la largeur | 175 px = **16,20 %** | −1,21 pt (−7 %) | m1/2 | hors tolérance 1,5 % du parent, mais invisible sans côte à côte |
| 14 | `E1.bandeau` — hauteur | **C** | 222 px = 10,56 % de la hauteur | 232 px = 9,67 % | −0,89 pt | m1/1 | résolutions différentes ; mesuré en % |
| 15 | `E1.jauge.halo` | **C** | anneau or net sur fond sombre | halo or diffus débordant sur la carte | étendue non chiffrée | — | estimé à l'œil, non vérifié |
| 16 | `E1.etat` — écussons, punaises, drapeau, lueur de chaleur | **ARBITRAGE** | 6 écussons (CHASSE/SOUPÇON/VEILLE), drapeau, pastille « VOUS ÊTES ICI », nappes de chaleur | absents | — | dossier § Écarts assumés | compte neuf : la donnée ne les porte pas. Rendu proprement : **aucun trou, aucun libellé de repli visible** ✔ |
| 17 | `chrome.onglets` | **ARBITRAGE** | hors cadre de la maquette | barre EMPIRE / FAMILLE / FILIÈRE / PLUS, EMPIRE souligné d'or | — | — | chrome d'application, attendu par le dossier (« Onglet EMPIRE ») |
| 18 | `*.police` | **ARBITRAGE** | Noto (Chrome) | DejaVu (client) | famille | dossier | non comparable depuis l'image |
| 19 | `*.valeurs` | **ARBITRAGE** | 24 850 € · JOUR 26 · Nuit · Tiède · 4 bâtiments | 10 000 € · JOUR 1 · Aube · Froid · 5 bâtiments | — | dossier | compte neuf |

**Comptes** : A = 3 · B = 9 · C = 3 · ARBITRAGE = 4.

## 5. Autres résolutions

- **carte-1080x1920** : l'inventaire tient. Rien de coupé en bas (y = h−6 dans la carte, (14,19,30)).
  Le fragment gris à gauche de l'argent est **identique** (bbox x=13..57, y=40..97) — écart 9 confirmé
  sur deux résolutions. La légende de pied est absente ici aussi (246 px clairs dans la bande
  homologue = trame de carte, pas de glyphes). Barre d'onglets présente.
- **chez-vous-1080x1920** : le panneau tient la même proportion — bord gauche **x=746** (contre 746
  en 2400), soit 30,9 % de la largeur dans les deux cas : le reflux conserve la proportion, donc
  l'écart 2 n'est pas propre à une résolution. Le fleuve est coupé au même x par le panneau.
  Rien de coupé en bas.

## 6. Non vérifié

- **L'animation** : je ne juge pas un pixel qui bouge. Je n'ai pas pu vérifier si les captures sont
  prises à t=0 ni si la source déclare des `@keyframes` — *mesure qui trancherait* : `grep -c
  '@keyframes' /home/erutheone/project/atelier3d-mafia/ecrans-brennar-6.html` et la consigne de
  capture du harnais.
- **Le halo de la jauge (écart 15)** : non chiffré, l'anneau et son halo se confondent sur le
  bandeau ; *mesure qui trancherait* : un profil radial sur un rendu de la jauge seule sur fond plat.
- **Le geste lui-même** : je ne vois que deux images figées. Qu'il n'y ait pas de zoom est établi par
  l'identité des deux captures hors panneau ; qu'il n'y ait pas non plus d'**animation** de zoom
  interrompue ne l'est pas. *Mesure* : une capture à t=0 et une à t=600 ms après le toucher.
- **Les médaillons d'action de l'état 2** (4 ronds autour de la pastille dans la maquette) : absents
  en jeu, mais je ne sais pas s'ils relèvent de la couche d'état assumée par le dossier ou du
  gabarit. Non classé faute de pouvoir trancher — *mesure* : la source `ecrans-brennar-6.html`,
  cadre #24, dit-elle ces médaillons conditionnés à une donnée ?
- **La famille de police** : arbitrage, non mesurable depuis l'image (`fc-match` sur la CSS).
- **Le fragment gris (écart 9)** : je constate l'encre et sa troncature ; je ne sais pas de quel
  glyphe ou de quel élément il est le reste.

## Annexes

1. Repères : largeur commune 1080 px pour la réf et les captures ⇒ les **x** sont directement
   comparables ; les **y** ne le sont pas (réf 2102, captures 2400/1920) et sont tous exprimés en %
   de la hauteur ou rapportés à une partie nommée.
2. Scripts : `mesures/m1_structure.py`, `mesures/m2_chezvous.py` (+ sorties collées ci-dessus),
   `mesures/m3_out.txt`, crops `mesures/crop-argent-carte-1080x2400.png` et `-1080x1920.png`.
