# Juge visuel ⊥ — ㉚ La chaîne d'appro (`ecran_appro`) — r2 — 2026-12-22

Captures jugées : `Tools/juge-visuel/recapture-2026-12-22/E03_Chanedappro_1080x{2400,1920}.png`
et leurs deux variantes `_bas` (empreintes : `mesures/00-provenance.md`).
Référence : `Tools/juge-visuel/ecran_appro/reference-1080x2102.png` (cadre 48). Le bloc « La
chaîne » de la capture n'a aucun homologue dans ce cadre : ses témoins sont les cadres **154** et
**159** de `ecrans-brennar-6.html` (index 0-based), rendus pour ce rapport — le même script rend le
cadre 48 **bit à bit** identique à la référence du dossier (contrôle positif de l'instrument).
Scripts : `mesures/01…11-*.py`, sorties collées dans `mesures/SORTIES.txt`.

## Verdict : **NON APPROUVÉ**

Le bon de commande, le bandeau de titre et la bande basse sont, au pixel près, la maquette. Mais à
**1080×1920** la liste des maillons s'ouvre sur un nom **tranché à 17 px sur 30** ; la chaîne
n'affiche qu'une de ses trois sections alors que sa plaque en annonce deux ; et le bandeau haut
porte trois éléments que la maquette n'a pas, à une échelle typographique réduite d'un tiers.

**Comptes : A/B = 7 (1 A + 6 B) · C = 11 · ASSUMÉ vérifiés = 4 · ARBITRAGE = 1 · non vérifiés = 7.**

## Contrôle positif — ce que l'instrument trouve ÉGAL

Échelle X **1,000** des deux côtés (300 CSS = 1080 px, `dossier.md` §Échelle) : largeurs et
épaisseurs se comparent directement en px.

| # | grandeur | référence / maquette | jeu | script |
|---|---|---|---|---|
| 1 | papier du bon, RGB au centre | (239, 231, 214) | (239, 231, 214) | 02 |
| 2 | largeur du papier | 980 px | 978 px | 02 |
| 3 | marge gauche du papier | 50 px | 51 px (la nuance C d'octobre, 57 px, a disparu) | 02 |
| 4 | haut du papier → 1ᵉʳ filet pointillé | 106 px | 106 px | 01, 02 |
| 5 | pas des 4 filets pointillés | 68 / 68 / 68 px | 67 / 67 / 68 px | 02 |
| 6 | encre du filet pointillé · tiret | (195, 183, 158) · 3 px | (195, 183, 158) · 3 px | 02 |
| 7 | perforation basse | 18 px, 34 dents, période 29 px, 50 % | 18 px, 34 dents, période 29 px, 49 % | 10 |
| 8 | rouge « le prix monte » | (168, 64, 47) | (168, 64, 46) | 03 |
| 9 | gris des libellés du bon | (114, 101, 82) — 4,62:1 | (114, 101, 83) — 4,61:1 | 03, 10 |
| 10 | « le prix monte » : largeur / hauteur d'encre | 223 px / 29 px | 223 px / 29 px | 03, 11 |
| 11 | titre d'écran : largeur d'encre, couleur | 895 px, (240, 223, 196) | 898 px, (240, 223, 196) | 07 |
| 12 | sous-titre d'écran | 857 px, (154, 143, 120) | 857 px, (154, 143, 120) | 07 |
| 13 | bandeau de titre : hauteur + filet bas | 171 px + 3 px | 170 px + 3 px | 01, 07 |
| 14 | voix du lieutenant : largeur d'encre | 922 px, (238, 243, 249) | 924 px, (237, 242, 248) | 07 |
| 15 | geste EN COMMANDER | 980 × 105 px, or (217, 171, 78) | 978 × 104 px, or (217, 171, 77) | 07 |
| 16 | cartes de maillon (vs cadre 154) : pas / gouttière | 136 px / 14-15 px | 136 px / 14 px | 04 |
| 17 | remplissage de carte · pastille | (34, 31, 26) · Ø 33 px | (34, 28, 28) · Ø 32 px | 04 |
| 18 | pilule : texte, bord, padding | 222 × 26 px, (143, 181, 154), 23 px | 222 × 26 px, (143, 181, 154), 24 px | 06 |
| 19 | « LES MAILLONS » | 250 px à x=52, (138, 128, 105) | 252 px à x=52, (138, 128, 105) | 07 |
| 20 | « La chaîne » + sous-titre : largeurs d'encre | 240 px / 749 px | 239 px / 747 px | 07 |
| 21 | titre de carte : retrait gauche / interligne | 100 px / 37 px | 102 px / 36 px | annexe 2 |
| 22 | fond de page à mi-hauteur | (22, 20, 17) | (22, 21, 19) | 09 |
| 23 | luminance moyenne de la bande utile | 80,9 | 77,8 (2400) | 09 |
| 24 | contrastes : aucun texte sous le seuil | — | 4,61:1 (libellés du bon) à 15,3:1 (voix) ; le plus bas sur fond sombre : « LES MAILLONS » 4,67:1, même encre que la maquette | 10 |

## 0. L'écran, tel que la maquette le dit

**But** : savoir où en est la matière première d'un labo — ce qu'il en reste, ce que ça coûte, de
quelle humeur est le fournisseur — et en commander ; et, dans les cadres 154/159, voir où la chaîne
se bouche.

**Ordre de lecture** : (1) le **papier clair** du bon, seul aplat lumineux de l'écran — 25 % de
l'aire ; (2) le **titre sérif** « Commander de la matière première » (44 px d'encre) ; (3) les
**valeurs rouges** à droite du papier ; (4) la **bande basse** bleutée : la voix du lieutenant puis
le geste doré, seul bouton de l'écran.

**Zones** : bandeau haut (argent, jauge CHALEUR, jour + moment) · bandeau de titre · le bon
(papier, 4 rangées, perforation) · [cadres 154/159] la chaîne en **trois sections empilées** :
LES MAILLONS, LES LIAISONS, LES ROUTES · bande basse (voix + geste).

**Traits d'identité** : le papier crème perforé en bas · les quatre rangées libellé-à-gauche /
valeur-à-droite séparées par des filets pointillés · le rouge brique (168, 64, 47) réservé à ce qui
alarme · le geste doré pleine largeur · les cartes de maillon à pastille de couleur et pilule
d'état.

## 4. Lecture globale — l'écran en jeu se lit-il comme la maquette ?

Oui, pour l'essentiel, et mieux qu'en octobre. Le papier, ses filets pointillés, sa perforation, le
titre, la voix et le geste sont au pixel près ceux de la maquette (24 grandeurs égales), et le
**décor sombre chaud est revenu** : l'aplat `#0d0d0d` listé ASSUMÉ au dossier n'existe plus, le fond
mesure (22, 21, 19) contre (22, 20, 17) côté maquette. L'ordre de lecture est conservé : papier,
titre, geste.

Trois choses le dégradent, par impact décroissant.

**(1) À 1080×1920, la chaîne s'ouvre sur un mot coupé.** La fenêtre de la liste y fait 278 px (deux
cartes), mais seuls ses 130 premiers px sont au-dessus de la bande basse : la première ligne du
premier nom, « Clés-Minute Rook — La Lisière, », n'a plus que **17 px des 30** qu'elle fait à 2400 —
la zone basse des capitales et les descendantes sont parties. La pastille et la pilule sont coupées
de même. Le reste est atteignable, mais par un **second** défilement : la page a sa propre barre
(x=1071, 201 px de contenu hors fenêtre) en plus de celle de la liste (x=1020), et les deux sont
visibles en même temps. À 2400 la même fenêtre fait 460 px, et la coupe tombe sur un **bord** de
carte, pas dans du texte.

**(2) La chaîne est amputée de deux de ses trois sections.** La plaque promet « Chaque maillon, sa
pression ; chaque **liaison**, son entretien » ; la maquette donne LES MAILLONS et LES LIAISONS
(cadre 154) puis LES ROUTES (cadre 159). Le jeu n'affiche que les cinq maillons : la poignée en
butée basse (1522..1796 sur une glissière 1337..1796) prouve qu'il n'y a rien après la 5ᵉ carte — et
rien ne dit au joueur si c'est « aucune liaison » ou « on ne vous le montre pas ». Le dossier notait
qu'à vide l'écran **disait** autrefois « Rien ne circule encore » ; ce filet de sécurité a disparu
avec la refonte.

**(3) Le bandeau haut n'est plus à l'échelle, et il s'est sali.** Le nombre héros (l'argent) est
tombé à 68 % de la maquette (chiffres de 27 px au lieu de 40), le moment du jour à 72 %, les
étiquettes ont perdu leur interlettrage (blancs de « JOUR » : 3-4 px au lieu de 10-11) ; s'y
ajoutent un **filet doré pleine largeur** à y=141 absent de la maquette, un **losange doré** sous le
médaillon, un **trait parasite** qui bute sur le « 1 » de 10 000 €, et le **moyeu de l'aiguille qui
se pose sur le mot « Froid »** (la maquette laisse 13 px entre les deux). C'est du **chrome
partagé** : les 240 premières lignes de E03 et de `E10_Filire` de la même série ne diffèrent
qu'à partir de y=129, ornements compris.

Le reste tient : palette (papier 23 % de l'aire contre 25 %), luminance (77,8 contre 80,9), rythme
vertical des rangées, contrastes — aucun texte sous le seuil de doctrine.

## 3. Écarts

Classe = lecture user du 07/10 : **A/B** = ce qu'un joueur perçoit · **C** = pixel ou nuance.
Gravité = grille du mandat.

| # | partie | A/B/C | gravité | référence / maquette | jeu | delta | script | note |
|---|---|---|---|---|---|---|---|---|
| F1 | liste des maillons, **1080×1920** | **A** | MAJEUR | pas de fenêtre : la page défile, chaque carte est entière (cadre 154) | 1ʳᵉ ligne du 1ᵉʳ nom réduite à **17 px** (y 1349..1365) ; la MÊME ligne, même carte, fait **30 px** à 2400 (y 1449..1478) ; pastille et pilule coupées | −43 % de la ligne de texte, au premier regard | 05, 11 | fenêtre de liste = 278 px (déduite de la poignée : 100 px pour un contenu de 772 px), dont 130 px seulement au-dessus de la bande basse. Le reste s'atteint par un **2ᵉ** défilement : barre de page à x=1071 (201 px hors fenêtre) + barre de liste à x=1020, visibles ensemble. Pas BLOQUANT : rien n'est inatteignable |
| F2 | sections de la chaîne | **B** | MAJEUR | 3 sections : LES MAILLONS + LES LIAISONS (cadre 154), LES ROUTES (cadre 159) | 1 seule (LES MAILLONS, 5 cartes), aucun libellé d'état vide | 2 sections sur 3 | 04, 05 | cause non tranchée : donnée vide (`legs[]`, `routes[]`) ou section non câblée ⇒ juge-donnees. Le sous-titre de la plaque annonce pourtant les liaisons |
| F3 | HUD — filet doré | **B** | MAJEUR | aucun filet (y 120..170) | filet (170, 136, 60) de 2 px à y=141-142, pleine largeur, interrompu derrière le médaillon | +1 élément pleine largeur | 08 | **chrome partagé** : mêmes 2 lignes, même couleur sur E10 |
| F4 | HUD — trait parasite sur l'argent | **B** | MAJEUR | 0 px clair en x < 46, y 40..100 | 70 px clairs, bbox (13, 42)–(45, 72), crochet qui bute sur le « 1 » | +70 px d'encre sur une valeur chiffrée | 08 | **chrome partagé** : mêmes 70 px, même bbox sur E10 |
| F5 | HUD — échelle typographique | **B** | MAJEUR | chiffres de l'argent 40 px · capitale du moment 39 px · « ARGENT » 141 px · blancs de « JOUR » 10-11 px | 27 px · 28 px · 107 px · 3-4 px | −33 % · −28 % · −24 % · −65 % | 11 | **chrome partagé**. Les mêmes mesures dans le CORPS de l'écran sont justes (titre 895 → 898 px) : l'écart est propre au bandeau |
| F6 | HUD — moyeu de l'aiguille sur le libellé | **B** | MAJEUR | moyeu y 115..126, libellé « Tiède » à partir de y=139 : **13 px** d'écart | moyeu y 118..129, libellé « Froid » à partir de y=125 : **−5 px**, le moyeu est posé sur le mot | perte de 18 px de garde | 08 | **chrome partagé** ; même cause probable que F5 (bandeau recomposé à une autre échelle) |
| F7 | cohérence stock ↔ voix | **B** | MAJEUR | cadre 48 : « il n'y a plus rien » **avec** « L'étagère est vide… » ; cadre 49 (« il reste un fond ») n'a **pas** de voix | « il en reste peu · 1-10 L » **avec** « L'étagère est vide. Sans Pyralin, je ne rallume pas. » | contradiction lisible sur un même écran | lecture de l'image + source de la maquette | le lieutenant (Lt. Kane) et la phrase sont ceux de la maquette : c'est leur **appariement** à l'état servi qui cloche ⇒ juge-donnees |
| F8 | coins du papier et du geste | C | MINEUR | papier : bord arrondi sur 7 lignes (x 56 → 50) ; bouton : sur 8 lignes (x 59 → 50) | les deux carrés : x=51 dès la 1ʳᵉ ligne | rayon 7 et ~9 px → 0 | 10 | |
| F9 | coins des cartes de maillon | C | MINEUR | bord ET remplissage reculent ensemble (59/57 → 50/50) | le **bord** est bien arrondi (59 → 51) mais le **remplissage** est carré (x=51 dès la 1ʳᵉ ligne) | épaule d'environ 8 × 8 px à chaque coin, ΔL=10/255 contre le fond | 10 | **écart sélectif** : le même composant rend un bord arrondi sur un fond non détouré ⇒ un masque qui n'est pas appliqué au remplissage. (06 annonçait « rayon 0 » : il confondait bord et remplissage, la ligne porte désormais son avertissement) |
| F10 | encre sombre du bon | C | MINEUR | (42, 33, 24) — 12,8:1 | (34, 22, 0) — 14,4:1 | ΔB = 24/255, bleu à 0 | 03, 10 | systématique sur « Pyralin » et sur les 3 valeurs noires ⇒ un token, pas trois erreurs |
| F11 | plaque « La chaîne », retrait du texte | C | MINEUR | titre et sous-titre à x=51 | x=99 et x=98 | +48 px (4,4 % de la largeur) | 07 | casse l'alignement interne : titre d'écran, « LES MAILLONS », voix et geste sont tous à x=52 |
| F12 | plaque « La chaîne », hauteur | C | MINEUR | bandeau de 171-173 px | 166 px | −5 à −7 px | 01, 07 | voir l'ARBITRAGE de composition |
| F13 | anneau de la jauge | C | MINEUR | Ø 193 px (y=122) | Ø 182 px (y=110) | −6 % | 08 | chrome partagé ; centre en x inchangé (539,0 / 539,5) |
| F14 | losange doré sous le médaillon | C | MINEUR | 1 seul run doré sur la colonne centrale (y 212..218 = bas de l'anneau) | 2 runs : 198..200 (anneau) **et 215..231** (le losange) | +1 ornement | 08 | chrome partagé |
| F15 | pilule « Rien ne bloque » | C | MINEUR | 267 × 54 px, bord 3 px | 269 × 60 px, bord 4 px | +6 px de haut, +1 px de bord | 06 | texte (222 × 26) et padding identiques |
| F16 | filets pointillés du bon | C | MINEUR | période 6 px, 151 tirets | période 7 px, 134 tirets | +1 px de période | 02 | tiret de 3 px et encre identiques |
| F17 | 2ᵉ ligne de la voix | C | MINEUR | « pas. » » à x=51 | à x=45 | −7 px (le guillemet déborde à gauche) | 07 | la 1ʳᵉ ligne est à x=52 des deux côtés |
| F18 | libellé de stock | C | MINEUR | vocabulaire de la maquette : « il n'y a plus rien » / « il reste un fond » / « de quoi tenir », plage « 11 – 50 L » (demi-cadratin espacé) | « il en reste peu », plage « 1-10 L » (trait d'union nu) | libellé hors vocabulaire + ponctuation | lecture de l'image + source | relève du juge-donnees (table de chaînes) ; aucun défaut de forme |
| R1 | composition de l'écran | **ARBITRAGE** | — | deux cadres distincts : le bon (48) **ou** la chaîne (154/159) ; aucun cadre ne montre les deux | un seul écran défilant : bon **puis** plaque « La chaîne » **puis** liste | — | 01, 04, 07 | choix du client, antérieur à ce tour ; c'est la classe de cause derrière F1, F11 et F12 — la maquette ne donne pas de gabarit pour une plaque de section à l'intérieur d'une page |
| A1 | décor de scène | ASSUMÉ **levé** | — | dégradé chaud `#1c1a17 → #151310 → #111014` | (28, 28, 22) en haut, (22, 21, 19) au milieu | ≤ 3/255 | 09 | l'aplat `#0d0d0d` listé au dossier n'existe plus |
| A2 | bande rouge « pénurie » | ASSUMÉ | — | bande (165, 98, 81), 138 px, 8,2 % de l'aire | absente (donnée : pas de pénurie) | — | 09 | **rendu proprement** : le papier se referme sur sa perforation, aucun trou, aucun libellé de repli |
| A3 | valeurs de données (argent, jour, moment, humeur, stock) | ASSUMÉ | — | « il vous fait attendre exprès » et « il n'y a plus rien » en rouge | « il vous prend encore au sérieux » et « il en reste peu » en noir, « le prix monte » en rouge | — | 03 + source | **convention respectée** : la maquette met `class=""` (noir) sur ces deux libellés et `class="rouge"` sur « le prix monte » |
| A4 | « LA CHAÎNE, EN REMONTANT · Rien ne circule encore » | ASSUMÉ **périmé** | — | — | remplacé par la vraie chaîne (plaque + 5 maillons) | — | 04 | sa contrepartie manquante est F2 |

## 5. Autres résolutions

- **1080×2400 (principale)** — tient. Rien ne déborde du rect de fond ; la bande basse commence à
  77,2 % de la hauteur ; au-dessus de la coupe de la liste, **aucune encre** : la 3ᵉ carte est
  coupée par son **bord**, son texte est entier (ligne de titre 30 px). Pas de barre de défilement
  de page : le contenu tient (684..1854 = 1170 px pour une fenêtre de 1170 px).
- **1080×2400 `_bas`** — tient. La bande basse commence au **même** y (1854) que dans la capture
  haute : seule la liste a défilé (contrôle positif du couple). Poignée en butée basse ⇒ fin de
  liste.
- **1080×1920** — **ne tient pas** : F1. Le reste y est conforme (titre 898 px, bon identique,
  geste 978 × 104 px, bande basse à 71,6 %).
- **1080×1920 `_bas`** — même fenêtre : une carte entière, un éclat de la suivante, l'étiquette
  « LES MAILLONS » passée au-dessus du bord haut. La poignée de liste n'est plus visible — elle
  serait à 1414..1514, c'est-à-dire sous la bande basse, ce qui confirme la fenêtre de 278 px.

## 6. Ce que je n'ai pas pu vérifier

1. **L'animation.** Les deux captures d'une même résolution diffèrent par le **défilement**, pas par
   le temps : aucune paire t / t+1 s. ⇒ rien n'est dit du mouvement, et **aucun pixel qui bouge
   n'est classé écart** : le mandat (§Pièges, ruling du SOIR du 2026-08-27, repris le 2026-09-07)
   dit l'animation **voulue** sur les écrans neufs ; la ligne « animation : AUCUNE » de
   `dossier.md` l. 85 est le ruling périmé de 13h42. *Mesure qui trancherait* : deux captures du
   même état à t et t+1 s.
2. **La cause de F2** : le corps servi le 22/12 par `GET /v1/supply-chain/graph` (`legs[]`,
   `routes[]`). Les corps du dossier (`corps-reels/`) datent du 2026-09-22 (4 nœuds, 1 liaison,
   0 route) et ne décrivent pas l'état capturé. ⇒ juge-donnees.
3. **La cause de F7** : le corps de `GET /v1/operational/precursors` du jour — la phrase du
   lieutenant est-elle servie avec l'état, ou figée côté client ? ⇒ juge-donnees.
4. **Les états 49-53** (« la commande est en route », « ça coince » ×2, « on a trouvé où ça
   coince », « délégué ») : non capturés, aucune commande passée sur ce compte. Les pilules
   oranges/rouges, le « ↳ refoule vers » et les cartes de liaison ne sont donc jugés par personne.
5. **1920, page défilée jusqu'en bas** : non capturé. On sait que 201 px de contenu sont hors
   fenêtre, pas ce qu'ils donnent à lire une fois remontés.
6. **La graisse exacte des polices** : les deux côtés rendent en DejaVu (la maquette par
   `Tools/polices/fonts-dejavu.conf`, le client embarque les mêmes familles) ⇒ **aucun arbitrage de
   famille** ; mais une graisse ou une variante optique ne se lit pas depuis une image.
7. **La barre d'onglets** (EMPIRE / FAMILLE / FILIÈRE / PLUS, quatre disques sans icône) :
   `ecrans-brennar-6.html` n'en contient aucune (0 occurrence de « EMPIRE »). Elle n'a donc **pas
   d'homologue ici** et n'est jugée ni conforme ni en écart. Idem pour le HUD au-delà de ce que le
   cadre 48 en montre : F3-F6 sont mesurés contre ce seul témoin.

## Annexes

### 1. Inventaire de la référence (cadre 48, 1080×2102)

Couche globale (bande utile y 434..2102, script 09) : luminance moyenne **80,9** ; densité d'encre
(L>60) **34,4 %** ; palette — papier (239,231,214) **24,9 %**, fond (22,20,17) 20,1 %, (19,18,17)
17,9 %, bandeau (33,29,22) 15,4 %, bande basse (20,26,33) 13,5 %, rouge pénurie (165,98,81)
**8,2 %**.

| id | catégorie | bbox (px) | forme / remplissage | texte |
|---|---|---|---|---|
| `H` | bandeau haut | (0, 0)–(1080, 434) | aplat sombre + silhouette ; médaillon doré Ø 193, centre x=539 | ARGENT (h 20, l 141) · 24 850 € (chiffres h 40) · JOUR 12 (h 21) · Plein jour (capitale h 39) |
| `T` | bandeau de titre | (0, 434)–(1080, 607) | aplat (30,27,22), filet bas 3 px (L=53) | titre h 44, l 895, (240,223,196) ; sous-titre h 22, l 857, (154,143,120) |
| `P` | papier du bon | (50, 643)–(1029, 1227) | rect, bord arrondi sur 7 lignes, (239,231,214) | — |
| `P.h` | en-tête du bon | y 683..711 | — | « Pyralin » l 142 (42,33,24) ; « BON DE COMMANDE » l 281 (111,102,86) |
| `P.f1..f4` | filets pointillés | y 749, 817, 885, 953 | tiret 3 px, période 6 px, (195,183,158), l 450 + 452 | — |
| `P.r1..r4` | rangées | pas 68 px | libellé (114,101,82) à gauche, valeur à droite | valeurs noires (42,33,24) ou rouges (168,64,47) |
| `P.ban` | bande pénurie | (89, 1050)–(990, 1188) | aplat (165,98,81) | titre + 2 lignes claires |
| `P.perf` | perforation | y 1209..1227 | 34 dents, période 29 px, couverture 50 % | — |
| `B` | bande basse | (0, 1780)–(1080, 2102) | aplat (20,26,33), filet haut | voix h 32, l 922, (238,243,249) |
| `B.cta` | geste | (50, 1938)–(1029, 2042) | rect, bord arrondi sur 8 lignes, bord doré | « EN COMMANDER » (217,171,78) + note |

Témoins de la chaîne — cadre 154 : plaque de titre identique à `T` ; `LES MAILLONS` (l 250,
(138,128,105), x=51) ; 5 cartes (pas 136 px quand le titre tient sur 2 lignes, gouttière 14-15 px,
remplissage (34,31,26), bord arrondi, pastille Ø 33, pilule 267 × 54 bord 3 px) ; puis
`LES LIAISONS` (4 cartes, dont une en pointillé « contournée »). Cadre 159 : `LES ROUTES` (5 cartes
à double ligne + pilule d'état).

### 2. Inventaire de la capture (1080×2400)

Couche globale (bande utile y 504..2152) : luminance **77,8** ; densité **27,3 %** ; palette —
bandeau (28,28,22) 25,5 %, papier (239,231,214) **23,2 %**, fond (23,21,19) 19,0 %, cartes
(34,28,24) 16,8 %, bande basse (22,28,34) 11,9 %.

| id | catégorie | bbox (px) | état vs maquette |
|---|---|---|---|
| `H` | bandeau haut | (0, 0)–(1080, 504) | ÉCARTS F3-F6, F13, F14 (chrome partagé) |
| `T` | bandeau de titre | (0, 504)–(1080, 676) | ÉGAL (#11-13) |
| `P` | papier du bon | (51, 713)–(1028, 1128) | ÉGAL, sauf coins (F8) et encre noire (F10) ; bande pénurie ABSENTE (donnée, A2) |
| `C.pl` | plaque « La chaîne » | (51, 1164)–(1028, 1330) | F11 (retrait +48 px), F12 (hauteur −5 px) ; encres ÉGALES |
| `C.lbl` | « LES MAILLONS » | (52, 1371)–(303, 1389) | ÉGAL (#19) |
| `C.vp` | fenêtre de la liste | (51, 1337)–(1028, 1796) | **EN TROP** (la maquette fait défiler la page) ; 3 cartes visibles sur 5 |
| `C.c1..c5` | cartes de maillon | pas 136 px, h 122 px | ÉGAL (#16-18) sauf F9 ; toutes vertes « Rien ne bloque » (donnée) |
| `C.sb` | barre de défilement de liste | x 1020..1023, poignée 274/460 | **EN TROP** (pas d'homologue) |
| — | LES LIAISONS, LES ROUTES | — | **ABSENT EN JEU** (F2) |
| `B` | bande basse | (0, 1854)–(1080, 2152) | ÉGAL (#14-15), sauf F17 |
| `N` | barre d'onglets | (0, 2152)–(1080, 2400) | **sans homologue** (non vérifié 7) |

Fiches propres au 1920 : fenêtre de liste (51, 1236)–(1028, 1514) dont 130 px visibles ; barre de
défilement de **page** x 1071..1074, poignée 583..1213 sur une fenêtre 583..1374.

### 3. Correspondance des repères

| | px de l'image | largeur CSS | facteur |
|---|---|---|---|
| référence et témoins 154, 159 | 1080 | 300 | ×3,6 |
| captures 2400 et 1920 | 1080 | 300 | ×3,6 |
| **rapport capture ÷ référence** | | | **1,000 en X** |

En Y, aucune comparaison absolue : chaque partie est mesurée par ses **écarts internes** (pas des
rangées, hauteur de bande, hauteur d'encre) ou en % de la hauteur. Offsets constatés, pour relire
les scripts : bandeau de titre réf 434 / 2400 : 504 / 1920 : 403 · papier du bon 643 / 713 / 612 ·
plaque de la chaîne — / 1164 / 1063 · bande basse 1780 / 1854 / 1374.

### 4. Scripts et sorties

Tous dans `mesures/`, lancés en `python3 -I <script> <dossier-des-témoins>` ; chacun imprime la
taille des images qu'il ouvre. **Sortie intégrale et à jour : `mesures/SORTIES.txt`** (les chiffres
cités dans ce rapport en sont tirés mot pour mot).

| script | ce qu'il mesure | ce qu'il imprime, en un chiffre |
|---|---|---|
| `00-provenance.md` | empreintes + commandes de rendu | cadre 48 re-rendu = sha256 de la référence du dossier |
| `01-reperes.py` | frontières de luminance de chaque image | réf 434 / 604 / 643 / 1227 / 1780 · 2400 : 504 / 673 / 713 / 1128 / 1854 · 1920 : 403 / 572 / 612 / 1027 / 1374 |
| `02-bon.py` | papier, coins, filets, marges | papier (239,231,214) des deux côtés ; 980 vs 978 px ; pointillé période 6 vs 7 px |
| `03-textes-bon.py` | lignes, encres, contrastes du bon | rouge (168,64,47) vs (168,64,46) ; noir (42,33,24) vs (34,22,0) |
| `04-chaine.py` | cartes, pas, pastilles, remplissages | maquette 5 cartes ; jeu 3 visibles, pas 136 px, gouttière 14 px |
| `05-defilement-et-coupe.py` | bande basse, profil d'encre à la coupe, barres | 1920 : 17 lignes encrées au-dessus de la coupe ; fenêtre de liste 278 px ; page 201 px hors fenêtre |
| `06-pilule-et-coins.py` | pilule (+ avertissement sur sa mesure de coin) | pilule 267 × 54 vs 269 × 60 ; texte 222 × 26 des deux côtés |
| `07-bandes-et-textes.py` | bandeaux, plaque, étiquette, bande basse | titre 895 vs 898 px ; « La chaîne » x=51 vs x=99 ; geste 980×105 vs 978×104 |
| `08-hud.py` | chrome partagé, filet, losange, parasite, jauge, moyeu | E03 ≡ E10 au-dessus de y=129 ; filet absent de la réf ; 70 px parasites vs 0 ; moyeu : 13 px de garde vs −5 |
| `09-couche-globale.py` | palette, luminance, densité, fond | 80,9 vs 77,8 ; papier 24,9 % vs 23,2 % ; fond (22,20,17) vs (22,21,19) |
| `10-perforation-coins-contrastes.py` | perforation, coins bord/remplissage, contrastes | 34 dents / période 29 px des deux côtés ; papier et geste carrés ; carte = bord arrondi sur remplissage carré ; aucun texte sous 4,5:1 |
| `11-typo-hud-et-ligne-coupee.py` | typographie du HUD, ligne tranchée | argent 40 → 27 px ; blancs de « JOUR » 10-11 → 3-4 px ; ligne de carte 30 → 17 px |
