# Juge visuel ⊥ — ㉚ La chaîne d'appro — r-2026-12-22 — 2026-12-22

Juge à contexte vierge. Lu : `.claude/skills/juge-visuel/mandat-juge.md` (dépôt back),
`ecran_appro/dossier.md`, `ecran_appro/mandat.md`. **Non lu** : `Assets/Scripts`, les notes
d'implémentation, les rapports r1 (07/09), r2 (22/09) et groupé (07/10).
Tableau d'écarts au format du **mandat** (§3), pas au format 6 colonnes du dossier : sa colonne
`DÉJÀ APPLIQUÉ | NOUVEAU` demande de lire les rapports précédents, que le mandat m'interdit.

## Verdict : NON APPROUVÉ

Le bon, la bande basse, les contrastes et la typographie d'écran sont au cordeau — mais trois
choses se voient sans côte à côte : les pastilles d'état **sortent de leur cadre** (le « e » final
tranché par le filet), le nom du produit **« Pyralin » a perdu ses empattements** et grossi de
moitié, et à **1080×1920** la section « La chaîne » affiche sa plaque, son intertitre… et
**zéro carte** (0 px d'encre sur les 51 px qui la suivent) alors que le compte porte au moins
trois maillons.

**Écarts : A = 4 · B = 3 · C = 8.** Mon barème, dit en clair : **A** = BLOQUANT ou MAJEUR (vu sans
côte à côte) · **B** = MINEUR dont un joueur peut s'apercevoir seul (élément en trop, proportion
d'un bloc entier) · **C** = MINEUR de pixel ou de nuance, à consigner.
Dont **chrome partagé** (le HUD est identique **à 0 px** entre ㉚ et E02/E05/E07, script 16) :
A = 1, B = 2, C = 2 — à traiter hors ㉚. **Propres à ㉚ : A = 3, B = 1, C = 6.**

## Instrument — ce que j'ai vérifié avant de mesurer

- `reference-1080x2102.png` est **à 0 px** d'un rendu neuf du **cadre 48** de
  `~/project/atelier3d-mafia/ecrans-brennar-6.html` (atelier `c4612ce`) par
  `Tools/rendre-tel.py … 48 … 3.6` : `bbox diff None`, `0 px > 8/255` sur 2 270 160.
  Son sha256 est `78b869ad81a50fdd…`, pas le `01680c13b7aff0c0…` écrit au dossier du 08/10 :
  **le fichier a changé depuis, mais il est bien le cadre 48 d'aujourd'hui.** C'est l'image qui
  fait autorité, et c'est celle-là que j'ai prise.
- Échelle (dossier, jamais déduite) : **réf 1080 px = 300 CSS = ×3,6 ; capture 1080 px = ×3,6** ⇒
  rapport **1,000 en X**. Toute mesure de X est donc en px bruts comparables ; en Y je compare
  des épaisseurs, des hauteurs d'encre et des % de la largeur, jamais un y absolu.
- Homologues retenus, et pourquoi : **cadre 48** pour le bon + la bande basse (même titre, même
  sous-titre, 4 rangs, voix + geste ; le cadre 49 porte un 5ᵉ rang « LA COMMANDE » et pas de
  geste, les 50-52 n'ont pas de bon, le 53 n'a pas le geste) ; **cadre 154** pour le panneau
  « La chaîne » (témoin à chaîne identique : la carte « Réserve Nock — La Lisière, îlot 1502 »
  avec la pastille « Rien ne bloque » existe des deux côtés).

## Contrôle positif — ce que l'instrument trouve ÉGAL

| # | grandeur | maquette | jeu | script |
|---|---|---|---|---|
| 1 | papier du bon (aplat) | (239, 231, 214) | (239, 231, 214) | 05 |
| 2 | point d'état vert d'un maillon | (143, 181, 154) | (143, 181, 154) | 05 |
| 3 | encre d'un nom de maillon | (239, 230, 212) | (239, 230, 212) | 05 |
| 4 | fond d'écran sous le bon | (21, 19, 16) | (22, 20, 17) — Δ 1 | 05 |
| 5 | plaque de titre d'écran | (30, 27, 22) | (28, 28, 22) — Δ 2 | 05 |
| 6 | fond de la bande basse | (20, 26, 33) | (22, 28, 34) — Δ 2 | 05/06 |
| 7 | trait du cadre du geste | (90, 74, 42) | (90, 73, 42) — Δ 1 | 05 |
| 8 | intérieur du cadre du geste | (36, 28, 17) | (34, 28, 13) — Δ 4 | 05 |
| 9 | encre des filets pointillés du bon | L = 184 exact | L = 184 exact | 03 |
| 10 | titre « Commander de la matière première » | encre 895 px | 897 px (+0,2 %) | 09 |
| 11 | sous-titre « Sans elle, aucun labo… » | 857 px | 857 px (Δ 0) | 09 |
| 12 | « EN COMMANDER » | 344 px | 342 px (−0,6 %) | 09 |
| 13 | « ça part du compte tout de suite » | 370 px | 370 px (Δ 0) | 09 |
| 14 | « La chaîne » (titre du panneau) | 240 × 36 px | 240 × 36 px (Δ 0) | 09 |
| 15 | « Chaque maillon, sa pression ; … » | 749 px | 747 px (−0,3 %) | 09 |
| 16 | hauteur du cadre du geste | 105 px | 104 px | 10 |
| 17 | nombre de filets pointillés du bon | 4 | 4 | 03 |
| 18 | écart entre deux cartes de maillon | 21 px | 22-23 px | 11 |
| 19 | contraste « À QUOI ÇA SERT » / papier | 4,62:1 | 4,61:1 | 16 |
| 20 | contraste « ça part du compte… » / bande | 4,98:1 | 5,01:1 | 16 |
| 21 | contraste sous-titre / plaque | 5,37:1 | 5,36:1 | 16 |
| 22 | contraste pastille / fond de carte | 7,23:1 | 7,39:1 | 11 |
| 23 | perforation du bas du papier (y 1209-1226 des deux côtés) | 33 dents, période 29 px, largeur 14 px, L 192 sur 231 | **identique** (33 / 29 / 14 / 192 sur 231) | 18 |
| 24 | tirets des filets du bon | largeur 3 px, L = 184 | largeur 3 px, L = 184 | 03 |
| 25 | **creux entre le bas du bon et la bande** | 560 px = **26,6 %** de la hauteur | 634 px = **26,4 %** (1080×2400) | 18 |
| 26 | luminance moyenne de la zone de contenu | 82,4/255 | 78,7/255 | 15 |

La **ligne 25 est importante pour la suite** : la maquette elle-même laisse un grand creux sous le
bon (cadre 48), et le jeu le reproduit à 0,2 point près. **La planche 1080×2400 n'a donc rien
d'absent par rapport à son homologue** — c'est à 1080×1920, où le jeu pose une plaque de section,
que le trou apparaît (F1).

Les trois points **B1-B3 du dossier du 08/10** (« ce qu'elles ne montrent pas encore ») sont
rendus : **les 4 filets pointillés** (ligne 17), **la perforation basse du papier** (y 1209-1226,
33 dents, période 29 px, script 18) et **la note du geste « ça part du compte tout de suite »** (ligne 13).
Le **décor** porté en ASSUMÉ au dossier (aplat `#0d0d0d` contre le dégradé chaud) **n'est plus un
écart** : le fond sous le bon est à Δ 1/255 de la maquette (ligne 4).

## 0. L'écran, tel que la maquette le dit (cadre 48, lu seul)

**But** : savoir où en est la matière première d'un labo — ce qu'il en reste, ce que ça coûte, de
quelle humeur est le fournisseur — et en commander d'un geste.

**Ordre de lecture** : (1) le **bon de commande**, grande plaque de papier crème au milieu d'un
écran noir — c'est la seule surface claire, elle prend un quart de l'aire ; (2) dans le bon, la
**colonne de droite**, en gras, qui répond aux quatre questions de gauche, dont les valeurs
alarmantes passent au rouge brique ; (3) la **bande basse**, plus froide, où un lieutenant parle en
italique et où le geste **EN COMMANDER** attend en or.

**Zones** : HUD (argent · jauge de chaleur · jour et moment) · plaque de titre (titre sérif +
sous-titre) · le bon (nom du produit, mention « BON DE COMMANDE », 4 rangs séparés de filets
pointillés, encart rouge d'alerte si la ville est en pénurie, perforation en bas) · un creux de
décor · la bande basse (voix + geste + sa note) · la barre d'onglets.

**Traits d'identité** : (a) le papier crème (239, 231, 214) dans le noir — la matière « document
administratif » ; (b) le **nom du produit en sérif gras**, comme un en-tête de formulaire
imprimé ; (c) les filets **pointillés** et la perforation dentelée du bas ; (d) le rouge brique
réservé à ce qui va mal ; (e) le geste en or, seul élément chaud de la bande froide.

Sur les cadres 154/159, la **chaîne** se lit comme une liste de cartes sombres : un point coloré,
le nom du maillon en sérif clair, une **pastille d'état cernée d'un filet de sa propre couleur**,
avec 22-23 px d'air entre le texte et le filet.

## 4. Lecture globale — l'écran en jeu se lit-il comme la maquette ?

Oui, dans l'ensemble, et de très près : même papier au pixel près, mêmes filets pointillés, même
perforation (33 dents, période 29 px, des deux côtés), même plaque de titre, même bande basse,
même geste, mêmes contrastes. Le titre, son sous-titre, le libellé du geste, sa note et les deux
textes de la plaque « La chaîne » tombent à **0,3 % près** en largeur d'encre : la typographie
d'écran n'est pas en cause et il n'y a **aucun arbitrage de police à ouvrir**. Le grand creux sous
le bon, qui surprend d'abord, **est celui de la maquette** : 26,6 % de la hauteur au cadre 48,
26,4 % dans le jeu.

Ce qu'un joueur voit, lui, dans l'ordre. **D'abord les pastilles d'état** : « Rien ne bloque »
sort de son cadre sur les trois cartes, le « e » final tranché par le filet. La maquette ménage
22-23 px d'air de chaque côté ; le jeu, −2 à −10 px. **Ensuite le nom du produit** : « Pyralin »
est passé du **sérif au sans-sérif** et a grossi de 44 % — l'en-tête de formulaire imprimé, qui est
un trait d'identité du bon, y perd sa matière. **Ensuite le filet doré** qui barre tout l'écran
sous le HUD, interrompu par le médaillon de jauge : aucun des 12 cadres ㉚ de la maquette n'en
porte. **Enfin, à 1080×1920**, la section « La chaîne » annonce « Chaque maillon, sa pression ;
chaque liaison, son entretien » puis se referme sur **zéro carte** (0 px d'encre entre son filet
bas et la bande, sur 51 px, quand une carte en demande 107) — alors que le compte porte **au moins
trois maillons**, que la planche « bas » montre.

L'ordre de lecture, lui, tient : le papier reste la première chose vue, la colonne de droite la
deuxième, le geste doré la troisième. Couche globale : luminance 82,4 → 78,7/255, part du papier
23,7 → 24,9 % de la zone de contenu, palette identique à l'ordre près. Le rythme vertical s'est
dilaté **dans le bon seulement** (+28 % entre filets) — ailleurs il est juste, ce qui désigne un
conteneur et non un réglage global.

## 3. Écarts

| # | partie (id) | classe | A/B/C | réf | jeu | delta | script | note |
|---|---|---|---|---|---|---|---|---|
| F1 | `P3.chaine` section « La chaîne » **— propre à 1080×1920** | **BLOQUANT** | A | cadre 154 : plaque, puis cartes de maillon de 116 px | plaque complète (titre + intertitre, filet bas y 1321-1323), puis **0 px d'encre** jusqu'à la bande (y 1324-1374, 55 080 px testés) | **0 carte** là où une carte demande 107-108 px ; il n'y a que **51 px** sous le filet | 18, 11, 13 | Contrôle négatif du même instrument sur la plaque elle-même : 8 852 px d'encre ⇒ il voit l'encre quand il y en a. Le compte porte **au moins 3 maillons** (planche « bas », curseur d'ascenseur à 48 % de sa glissière ⇒ contenu ≈ 2,1 fenêtres). Un intertitre qui promet une liste et n'en montre aucune. |
| F2 | `P3.chaine.pastille` × 3 | **MAJEUR** | A | encre à **23 px** du montant gauche et **22 px** du droit, 0 px dehors (3 pastilles mesurées) | encre **jusqu'à x 1000 / 998 / 992** pour un montant droit à **x 990** | **+10, +8, +2 px hors du cadre** ; **74 / 86 / 13 px** d'encre au niveau ou au-delà du montant | 04 | Cause mesurée : l'encre fait **222 px des deux côtés** (même chaîne, même corps) mais le cadre tombe de **267 px à 234-240 px** (−10 %). Les trois cadres n'ont même pas la même largeur (231 / 234 / 240) pour le même libellé : la pastille est comprimée par la colonne du nom. |
| F3 | `P2.bon.produit` « Pyralin » | **MAJEUR** | A | **sérif** gras, 142 × 35 px, 1 721 px d'encre | **sans-sérif** gras, 204 × 52 px, 3 579 px | **+43,7 % en largeur, +48,6 % en hauteur, +108 % d'encre** | 14 | Pas un arbitrage : le dossier donne `fc-match` → la maquette a rendu en **DejaVu Serif** et le client embarque DejaVu Serif (il s'en sert : « La chaîne » tombe à 240 × 36 px des deux côtés). Trait d'identité (b) du §0. |
| F4 | `chrome.hud.filet` | **MAJEUR** | A | **aucun filet** dans les 12 cadres ㉚ (48-53, 154, 159-163) | filet de **2 px** (176, 141, 61) sur toute la largeur à **y 141-142**, **interrompu par le médaillon** (69,7 % des colonnes dorées) | élément EN TROP | 07, 05 | **Chrome partagé** : y 0-230 est identique **à 0 px** entre ㉚ et E02, E05, E07 ⇒ une seule cause, hors ㉚. |
| F5 | `P2.bon` corps et rythme | MINEUR | B | pas entre filets **68 / 68 / 68 px** ; haut du papier → 1ᵉʳ filet **106 px** ; « pour le brindle » 248 px ; « il vous prend encore au sérieux » 534 px (cadre 49) ; « BON DE COMMANDE » 281 × 17 px ; tirets de période 6 px | **87 / 86 / 87 px** ; **126 px** ; 280 px ; 604 px ; 315 × 21 px ; période 7 px | **+28 %** de pas, **+19 %**, **+12,9 %**, **+13,1 %**, **+12,1 / +23,5 %**, **+17 %** | 03, 14 | **Écart sélectif, donc un conteneur différent** : hors du bon tout tombe à 0,3 % près (contrôle positif 10-15). Le bon entier est composé ~13 % plus gros, avec une interligne encore plus large. **Une seule cause pour les six nombres** — et la même, vraisemblablement, que F3. Classé B et non A : pris seul, le bon ne « sonne » pas faux ; c'est le côte à côte qui le dit. |
| F6 | `chrome.hud.crochet` | MINEUR | B | rien (2 px de bruit dans la même fenêtre) | objet **gris 63 × 16 px**, bbox x 13-75 y 57-72 | EN TROP, et **recouvre la bbox de « 10 000 € » sur 27 px en x** | 12 | Chrome partagé (cf. F4). Le crochet s'appuie sur le « 1 » de la somme. |
| F7 | `chrome.hud.losange` | MINEUR | B | rien sous le médaillon (l'or s'arrête à y 218, le bord de l'anneau) | **losange doré 18 × 17 px**, x 531-548, y 215-231 | EN TROP | 08 | Chrome partagé (cf. F4). |
| F8 | `chrome.hud.medaillon` | MINEUR | C | Ø **194 px**, centre y 121 | Ø **184 px**, centre y 109 | −10 px (−5,2 % ; 0,93 % de la largeur d'écran), −12 px en Y | 08 | Chrome partagé (cf. F4). |
| F9 | `P2.bon` encart et largeur | MINEUR | C | papier x **50..1029**, largeur **980 px** ; titre d'écran x 51 | papier x **57..1022**, largeur **966 px** ; titre x 59 | −14 px (−1,4 %) ; +7/+8 px à gauche (0,74 % de la largeur) | 03, 09 | Déjà consigné comme nuance C au dossier du 08/10 (« x 50 → 57 »), inchangé. |
| F10 | `P3.chaine.carte` | MINEUR | C | carte à nom sur 2 lignes : **116 px** | **107-108 px** | −8/−9 px (−7 %) | 11 | L'air entre cartes, lui, est juste (contrôle positif 18). |
| F11 | `P3.chaine.ascenseur` | MINEUR | C | **0 px** dans la même bande | barre de **5 px** (x 1013-1017, y 1626-1796, 855 px) posée **sur** la carte (bord droit x 1018) | EN TROP | 17 | La maquette masque ses ascenseurs ; une affordance de liste reste légitime — à consigner, pas à traiter. |
| F12 | `chrome.hud.ARGENT` | MINEUR | C | encre **142 px** | encre **107 px** | −35 px (**−24,6 %**) : l'interlettrage de l'étiquette n'est pas rendu | 09 | Chrome partagé (cf. F4). |
| F13 | `P1.plaque` | MINEUR | C | hauteur **171 px** (y 434-604) | **180 px** (y 504-683) | +9 px (+5,3 %) | 10 | La couleur, elle, est à Δ 2 (contrôle positif 5). |
| F14 | `P4.geste` cadre | MINEUR | C | bord gauche **x 50** | **x 46** | −4 px | 10 | Sens inverse de F9 (le contenu du bon va vers la droite, le geste vers la gauche) : deux marges différentes. |
| F15 | `P3.chaine.liste` 1ᵉʳ rang | MINEUR | C | — | sur la planche « bas », le 1ᵉʳ rang visible est **coupé à mi-hauteur** par le bord haut de la zone défilante (filet de 4 px, (59,53,42), y 1433-1436) | — | 17 | **Pas une occultation** : plaque (28,28,22) jusqu'à 1432, filet intact 1433-1436, fond de carte (34,28,28) dès 1437, encre dès 1440 ⇒ coupe nette = **position de défilement**, pas un élément posé par-dessus. Consigné parce que la planche le fige là. |

**ASSUMÉ** (dossier §Écarts assumés — vérifiés « rendus proprement » : aucun libellé de repli,
aucun trou, aucune clé brute, aucune valeur vide) : pas de bande rouge « Il y a une pénurie en
ville » (compte neuf) · « il en reste peu · 1-10 L » au lieu de « il n'y a plus rien · 11-50 L » ·
« il vous prend encore au sérieux » en encre sombre au lieu de « il vous fait attendre exprès » en
rouge · **Lt. Tull** au lieu de Lt. Kane · HUD 10 000 € / Froid / JOUR 1 / Aube. Toutes des
**données**, aucune n'est comptée en écart.
La 4ᵉ ligne ASSUMÉ du dossier (« LA CHAÎNE, EN REMONTANT · Rien ne circule encore… ») **ne figure
sur aucune des trois planches** : je ne peux pas la déclarer « rendue proprement ». L'état a
changé depuis le 08/10 (le compte porte des maillons), donc ce n'est pas forcément un défaut —
mais la ligne du dossier n'est plus vérifiable telle quelle et devrait être réécrite.

**ARBITRAGE** : un seul, et il n'est pas corrigible depuis l'image — la maquette fait de
« La chaîne » un **écran à part entière** (cadres 154 et 159 : plaque de titre pleine largeur, ni
bon ni bande basse), le jeu en fait une **section sous le bon**. Choix DA, à trancher par l'user,
pas par le pixel. Aucun arbitrage de police (cf. §4).

## 5. Autres résolutions

- **1080×2400 (planche principale)** : tient. Rien de coupé, rien hors cadre, rien qui déborde de
  son parent, ordre de lecture conservé, creux sous le bon conforme au cadre 48 (26,4 % contre
  26,6 %). La section « La chaîne » n'y apparaît pas du tout (0 px d'encre y 1232-1855) ; **contre
  le cadre 48, ce n'est pas un écart** — c'est l'incohérence entre planches, ci-dessous, qui pose
  question.
- **1080×1920** : tout tient aussi — titre, sous-titre, bon complet (filets à 85/85/86 px), bande
  basse entière, barre d'onglets. **Écart propre à cette résolution : F1** (plaque de section sans
  une seule carte).
- **1080×2400 « bas »** : porte la liste (≥ 3 cartes, « Rien ne bloque » ×3), donc **les données
  existent au moment de la série**. C'est cette planche qui porte F2, F10, F11, F15.
- **Incohérence entre les trois planches d'un même état** — à signaler, pas à classer : la section
  est **absente** à 2400, **vide** à 1920, **pleine** à 2400 « bas ». Les deux planches 2400 sont
  identiques **à 0 px hors de la section** (y 0-1270 et 1798-2400), et l'écart plaque→carte vaut
  **44 px à 1920 et 45 px sur « bas »** : même gabarit des deux côtés. Deux planches qui diffèrent
  par deux variables (le geste du harnais ET l'instant) ne départagent pas « contenu arrivé tard »
  de « section non construite » — voir §6.1.
- Aucune planche `_bas` en 1080×1920 n'existe dans la série : la liste défilée n'a pas de témoin à
  cette résolution, et F1 ne peut donc pas y être levé par défilement.

## 6. Ce que je n'ai pas pu vérifier

1. **Pourquoi la section manque à 2400, et pourquoi elle est vide à 1920** — contenu arrivé après
   le cliché, ou section non construite ? Les deux planches 2400 diffèrent **uniquement** par la
   section, et l'écart plaque→carte est le même à 1920 et sur « bas » (44 / 45 px), ce qui écarte
   une variante de gabarit — mais **pas** la chronologie, et je ne connais pas l'ordre des prises.
   **Trancherait** : deux captures du MÊME état à T et T+1 s en 1080×2400 et en 1080×1920, plus
   l'horodatage des trois clichés dans le `journal.tsv` du harnais. Tant que ce n'est pas fait,
   F1 est chiffré sur ce que la planche 1920 fige, et rien de plus.
2. **L'étiquette de section « LES MAILLONS »** (présente au cadre 154, absente des planches) : la
   planche « bas » est défilée et l'étiquette serait au-dessus du bord visible. **Trancherait** :
   une capture du panneau à défilement 0.
3. **« LES LIAISONS » / « LES ROUTES »** (cadres 154 et 159) : un compte neuf n'a ni liaison ni
   route ⇒ données, non jugeable ici. **Trancherait** : une planche sur un compte qui en porte.
4. **Les états non capturés** : 49 (en route), 50-52 (ça coince ×3), 53 (délégué), et les feuilles
   160-163 (entretenir une liaison : libre, prise, refus faute d'argent, refus car déjà en cours).
   Aucun n'apparaît sur les planches ⇒ **non jugés**, pas « conformes ».
5. **La barre d'onglets** : la maquette la **coupe au bord du cadre** (y 2070-2102 sur 2102) ⇒
   aucun homologue. Fiche sans comparaison : 4 médaillons Ø 124 px, **vides** (0 saut de luminance
   > 8/255 dans le disque — un dégradé radial nu, pas d'icône), libellés EMPIRE / FAMILLE /
   FILIÈRE / PLUS, PLUS souligné d'or. **Trancherait** : un cadre d'atelier rendu plus haut que
   584 CSS.
6. **L'animation** : les deux planches 1080×2400 sont identiques **à 0 px hors du panneau**, donc
   rien ne bouge sur ces images ; avec une seule image par état je ne peux pas dire si l'écran
   s'anime. **Le dossier (§Règles de doctrine) écrit « animation : AUCUNE sur un nouvel écran
   (ruling user 2026-08-27) » — le mandat du juge dit que ce ruling a été RENVERSÉ le soir même du
   2026-08-27 et que l'animation est voulue.** J'applique le mandat ; **la ligne du dossier est
   périmée et devrait être corrigée** avant qu'un juge ne l'applique à l'envers.
7. **Le sha256 du fichier de référence** ne correspond plus à celui écrit au dossier du 08/10 ;
   je l'ai contourné en re-rendant le cadre 48 (0 px d'écart). **Trancherait** : remettre le
   sha256 à jour dans `dossier.md`.
8. **La famille de police**, depuis une image, ne se prouve pas : je constate que « Pyralin » perd
   ses empattements (F3) et que l'encre grossit de 44 % ; **trancherait** : la fonte réellement
   assignée à ce libellé côté client.

## Annexes

### 1. Inventaire de la référence (cadre 48 — fiches abrégées, grandeurs mesurées)

| id | catégorie | bbox px (x0,y0,x1,y1) | % de la largeur | forme / remplissage | texte (h d'encre) |
|---|---|---|---|---|---|
| `P0.hud` | chrome | (0, 0, 1080, 434) | 100 % | aplat bleu nuit + silhouettes ; médaillon doré Ø 194 px centré x 539 | « ARGENT » 142 px ; valeur dorée |
| `P1.plaque` | bandeau | (0, 434, 1080, 604) | 100 % | aplat (30, 27, 22) | titre 895 × 44 px ; sous-titre 857 × 22 px |
| `P2.bon` | plaque/carte | (50, 643, 1029, 1226) | 90,7 % | papier (239, 231, 214), perforation dentelée (33 dents, période 29 px, L 192) en bas | — |
| `P2.bon.produit` | texte | (91, 684, 232, 718) | 13,1 % | — | « Pyralin » sérif, 142 × 35 px |
| `P2.bon.mention` | texte | (704, 694, 984, 710) | 26,0 % | — | « BON DE COMMANDE » 281 × 17 px |
| `P2.bon.filet` ×4 | séparateur | y 749 / 817 / 885 / 953 | — | pointillé L = 184, pas **68 px** | — |
| `P2.bon.alerte` | encart | (90, 1050, 989, 1188) | 83,2 % | aplat rouge brique (110, 58, 45), 8,85 % de l'aire de contenu | titre + 2 lignes |
| `P4.bande` | bandeau | (0, 1787, 1080, 2057) | 100 % | aplat (20, 26, 33), filet clair de 7 px au-dessus | voix italique |
| `P4.geste` | CTA | (50, 1938, —, 2042) | — | trait (90, 74, 42), fond (36, 28, 17), h **105 px** | « EN COMMANDER » 344 × 26 px ; note 370 × 23 px |
| `P5.onglets` | chrome | y 2070-2102 | — | **coupé par le cadre** | — |

Couche globale (zone de contenu y 434-2057) : papier 23,74 % · fonds sombres ≈ 48 % · plaque
16,90 % · rouge d'alerte 8,85 % ; luminance moyenne **82,4/255** ; densité (L > 60) **35,12 %**.

Panneau de la chaîne (cadre 154) : plaque (y 434-604) + étiquette « LES MAILLONS » + cartes
(34, 31, 26) de 116 px (nom sur 2 lignes), air de 21 px ; pastille cernée, **267 px** de large pour
« Rien ne bloque », air 23/22 px ; point d'état Ø ~30 px (143, 181, 154). Luminance **36,1/255**.

### 2. Inventaire de la capture (1080×2400, fiches abrégées)

| id | bbox px | % largeur | ce qui change | classé |
|---|---|---|---|---|
| `P0.hud` | (0, 0, 1080, 504) | 100 % | médaillon Ø 184, centre y 109 ; **filet doré y 141-142** ; **losange y 215-231** ; **crochet gris x 13-75 y 57-72** ; « ARGENT » 107 px | F4, F7, F6, F8, F12 |
| `P1.plaque` | (0, 504, 1080, 683) | 100 % | h 180 px ; couleur Δ 2 ; titre et sous-titre à 0,2 % | F13 |
| `P2.bon` | (57, 737, 1022, 1226) | 89,4 % | papier identique ; 4 filets à **87/86/87 px** ; perforation présente | F5, F9 |
| `P2.bon.produit` | (105, 783, 308, 834) | 18,8 % | **sans-sérif**, 204 × 52 px | F3 |
| `P3.chaine` | — | — | **ne paraît pas** (0 px d'encre y 1232-1855) — creux conforme au cadre 48 (26,4 % vs 26,6 %) | §5, §6.1 |
| `P4.bande` | (0, 1861, 1080, 2152) | 100 % | h 291 px ; aplat Δ 2 ; voix + geste complets | — |
| `P4.geste` | (46, 1994, —, 2097) | — | h 104 px ; trait et fond Δ ≤ 4 | F14 |
| `P5.onglets` | (0, 2152, 1080, 2400) | 100 % | 4 médaillons Ø 124 px **vides**, PLUS souligné d'or | §6.5 (sans homologue) |

Planche « bas » : `P3.chaine` = plaque (y 1271-1436, filet bas 1433-1436) + 3 cartes (1437-1504 coupée, 1526-1633,
1656-1762), air 22/23 px, ascenseur 5 px, 3 pastilles débordantes. Planche 1920 : `P3.chaine` =
plaque seule (y 1164-1323, filet bas 1321-1323) puis **51 px de fond nu, 0 carte**.

Couche globale (y 504-2152) : papier 24,86 % · fonds ≈ 55 % · bande 11,85 % ; luminance
**78,7/255** ; densité **28,21 %** (planche « bas » : 30,28 % ; 1920 : 36,93 %).

### 3. Correspondance des repères

| | px image | CSS | facteur | origine Y retenue |
|---|---|---|---|---|
| référence (cadres 48 et 154) | 1080 × 2102 | 300 × 584 | **×3,6** | haut du cadre |
| capture 1080×2400 | 1080 | 300 | **×3,6** | haut de l'écran |
| capture 1080×1920 | 1080 | 300 | **×3,6** | haut de l'écran |

Rapport capture ÷ référence : **1,000 en X**. En Y, la référence est un gabarit de 2102 px pour des
écrans de 2400 et 1920 : **aucune comparaison de y absolu** dans ce rapport — seulement des
épaisseurs, des hauteurs d'encre, des pas, et des % de la largeur.
Décalage mesuré entre les deux repères : le contenu du jeu est posé **7 à 8 px plus à droite**
(papier x 50 → 57 ; titre x 51 → 59), sauf le cadre du geste, **4 px plus à gauche** (x 50 → 46).

### 4. Scripts — `mesures/*.py`, sortie collée dans le `.txt` de même nom

| script | ce qu'il mesure | contrôle |
|---|---|---|
| `01-frontieres.py` | profil de luminance médiane par ligne, sauts | largeurs = 1080 des deux côtés |
| `02-diff-haut-bas.py` | diff pixel des deux planches 2400 | HUD, bon et bande à **0 px** |
| `03-encre-et-rythme.py` | papier, filets pointillés, encre par rang | filets à L = 184 exact, 4 de chaque côté ; un détecteur naïf prenait la ligne « LE FOURNISSEUR » pour un 5ᵉ filet — corrigé, dit dans le script |
| `04-pastilles-maillons.py` | cadre vs encre des pastilles | réf : marges 23/22 px, **0 px dehors** |
| `05-couleurs.py` | aplats (médiane 13×13) | papier Δ 0 ; contrôle négatif : filet doré Δ 167 |
| `06-bande-basse.py` | bornes et fond de la bande | deux fenêtres du même aplat → même couleur |
| `07-chrome-haut.py` | filet doré pleine largeur | **12 cadres ㉚ : liste vide** ; 3 planches : y 141-142 |
| `08-medaillon-et-ajouts.py` | anneau de jauge et losange | anneau trouvé des deux côtés |
| `09-textes.py` | bbox d'encre de 8 textes | titre, sous-titre, geste, note, panneau : ≤ 0,6 % |
| `10-plaque-titre-et-geste.py` | plaque de titre, cadre du geste | cadre du geste 105 vs 104 px |
| `11-panneau-chaine.py` | cartes de maillon, contrastes | contraste d'un aplat avec lui-même = 1,00 |
| `12-crochet-et-somme.py` | crochet gris vs somme dorée | deux détecteurs disjoints ; maquette : 2 px |
| `13-vide-sous-le-bon.py` | encre entre le bon et la bande | le bon rend ~105 000 px sur les deux planches |
| `14-pyralin-et-temoins.py` | 4 témoins à chaîne identique | « pour le brindle » : +12,9 % (témoin du même conteneur) |
| `15-couche-globale.py` | palette, luminance, densité | couleur n° 1 = fond d'écran des deux côtés |
| `16-onglets-contrastes-ecart.py` | HUD partagé, onglets, contrastes, écart plaque→carte | HUD identique **à 0 px** à E02/E05/E07 |
| `17-ascenseur-et-coupe.py` | ascenseur de la liste, nature de la coupe du 1ᵉʳ rang | maquette : **0 px** d'ascenseur dans la même fenêtre |
| `18-creux-perforation-ascenseur.py` | creux bon→bande en %, encre sous la plaque à 1920, perforation, course de l'ascenseur | perforation **identique** des deux côtés ; contrôle négatif : 8 852 px d'encre sur la plaque |

Aucun chiffre de ce rapport n'est hors script : chaque valeur est dans le `.txt` du script cité.
Deux détecteurs ont dû être corrigés en cours de route et le disent dans leur propre en-tête —
le détecteur de filets pointillés (il prenait une ligne de texte pour un 5ᵉ filet) et le
détecteur d'icône d'onglet (il prenait un dégradé radial pour une icône).
Les cadres 49-53, 154 et 159-163 ont été rendus **hors dépôt** par
`python3 Tools/rendre-tel.py ~/project/atelier3d-mafia/ecrans-brennar-6.html <idx> <sortie> 3.6`
(scratchpad de session) et ne sont pas versionnés ; le cadre 48 l'a été aussi, pour le contrôle
d'instrument du début.
