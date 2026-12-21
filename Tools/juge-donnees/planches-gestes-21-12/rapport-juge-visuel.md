# Juge visuel ⊥ — planches de gestes du 2026-12-21 — ① ㉙ ㊱

Juge à contexte vierge : n'a rien construit de ce lot, n'a lu ni `Assets/Scripts`, ni les notes
d'implémentation, ni un rapport de juge précédent. Les captures sont la seule preuve ; Unity n'a pas
été lancé ; **aucun fichier du dépôt n'a été modifié** (tous les scripts sont hors dépôt, dans
`…/planches-gestes/mesures/`).

Classement (ruling user 07/10) : **A/B** = ce qu'un joueur perçoit (fond, matière, élément absent,
texte, geste, lisibilité) ⇒ corrigé fidèlement · **C** = pixel ou nuance ⇒ consigné seulement.
Chaque A/B est **étiqueté** `du lot` / `préexistant` / `donnée fabriquée`, parce que tous ne sont pas
imputables aux planches du jour.

| écran | verdict | A/B `du lot` |
|---|---|---|
| ① Acheter un local — `J01a`, `J01b` | **NON APPROUVÉ** | ①-3 ①-4 ①-5 ①-6 ①-7 |
| ㉙ Les rivaux — `J02`, `J02…Bas` | **NON APPROUVÉ** | ㉙-1 |
| ㊱ L'horizon, le pied — `J03` | **NON APPROUVÉ** | ㊱-1 ㊱-2 |
| ㊵ La filière — `J04a`, `J04b` | **NON JUGÉ** (ratification atelier en attente) | — |

---

## 0. Les références — et là où il n'y en a pas

Échelle (`INDEX.md:3`, `ecran_conflit/dossier.md` §Échelle) : référence 1080×2102 à **×3,6**
(300 CSS = 1080 px) ; captures 1080 de large ⇒ **rapport 1,000 en X**, aucune normalisation en x.
En y la référence est un gabarit de 2102 px pour des écrans de 2400/1920 : les y se comparent en
parties et en % de la largeur, jamais au pixel absolu.
Pour ① la référence est `ecran-canon-propre.png`, **1176×2091 à ×3,0** (392 CSS) — `ecran-principal/mandat.md`.

Cadres extraits par `mesures/extraire-cadres.py` (contrôle + : 177 occurrences brutes de
`<div class="cadre">` = 177 cadres découpés).

**« Pas de cadre » — vérifié, pour les trois éléments du jour :**

- **① l'entrée « acheter un local » et le panneau d'achat** — `INDEX.md:37` donne `—` en colonne
  *référence* : il n'existe **aucune image de référence** pour l'intérieur de district, et
  **aucun cadre** pour ces deux éléments. Jugés contre le canon
  `Tools/juge-visuel/ecran-principal/ecran-canon-propre.png`, contre la feuille de choix ratifiée
  `Tools/juge-visuel/ecran_loi/reference-avocat-1080x2102.png` (㉛ cadre 68), et contre ce que
  `ecran-principal/mandat.md` dit que l'écran montre : « la ville jouée — grille / socle / brume /
  hors-district / sol ».
- **㉙ la ligne « indicateur · tension »** — cadres 59 à 66 lus : la rangée de famille porte le nom,
  un sous-titre, et **une seule** seconde donnée, alignée à DROITE (« on n'a jamais croisé leur
  route », « 7 fois on leur a rendu visite »). **Aucun cadre ne dessine une ligne sous le
  sous-titre.**
- **㊱ le pied « La prendre / Plus tard »** — cadre 115 :
  `<div class="pied"><span class="cta6">PRENDRE</span></div>`, rendu « PRENDRE — 3 JETONS ».
  **Aucun cadre ne dessine deux gestes.** La CSS de ce CTA porte
  `text-transform:uppercase; letter-spacing:.11em` (règle `.cta6`, source citée, pas une charte
  devinée).

**Je ne fabrique pas d'homologue : pour ces trois éléments, il n'y a pas de cadre.**

---

## Contrôle positif — ce que l'instrument trouve ÉGAL

1. `extraire-cadres.py` : 177 cadres bruts = 177 découpés.
2. **㉙ token du NOM de famille : identique.** Jeu `(239,230,212)` ×960 px · référence
   `(239,230,212)` ×839 px — delta 0/0/0.
3. **㉙ hauteurs des rangées : égales.** Jeu 154 / 166 / 153 / 166 px · référence 158 / 164 / 164 /
   165 px (`j02-lignes-par-carte.py`).
4. **㉙ écart entre rangées** : jeu 21 px · référence 19 px — dans la tolérance.
5. **㉙ colonne droite de la référence : 1 ligne sur chacune des 4 cartes** — l'instrument sait
   compter une ligne qui ne déborde pas (`j02-lignes-par-carte.py`).
6. **㊱ contrastes du pied neuf, tous au-dessus du plancher** : « La prendre » **11,44:1** ·
   « Plus tard » **8,00:1** · paragraphe **8,19:1** (`contraste.py`).
7. **㊱ interlignes du paragraphe : 9 px et 16 px** — l'instrument mesure bien un blanc quand il y en
   a un ; c'est le témoin du finding ㊱-1 (`j03-interlignes.py`).
8. **① l'instrument de vide discrimine** : sur la même image, chrome haut = 26 173 px d'encre,
   barre d'onglets = 7 126 px, corps = 0 (`j01-panneau.py`).
9. **① CTA du panneau** : texte sombre `(34,22,0)` sur or `(201,154,56)` = **6,90:1** ; rangée non
   choisie **6,10:1** ; paragraphe **8,64:1** — tous conformes.
10. **Chrome commun** : les 4 pastilles d'onglets sont des disques vides dans les trois planches
    **comme dans le canon**. Pas un écart.
11. Contrôle négatif de l'instrument de contraste : une boîte d'aplat rend **1,00:1**.
12. Contrôle négatif intégré au détecteur de pastille : la colonne x=150, **hors** pastille, reste au
    niveau du fond là où x=258 s'en détache (`complements.py`).

---

## ① — Acheter un local — **NON APPROUVÉ** (planches `J01a`, `J01b`, 1080×1920 et 1080×2400)

### Lecture globale

Le geste existe et fonctionne : le panneau s'ouvre, propose deux types, porte un prix, un texte de
conséquence et un bouton. Mais il est d'une autre matière que le reste du jeu — barres grises
pleines sans bord ni badge d'état, deux nombres nus, et la rangée **choisie** devient la **moins**
lisible des deux (2,86:1 contre 6,10:1 pour l'autre). Autour de lui, l'écran est vide : le corps ne
porte aucun pixel, et le seul repère de parcelle a sa pastille posée sur son propre nom — et il
continue de se dessiner par-dessus le panneau ouvert.

### Écarts

| # | partie | classe | étiquette | réf / canon | jeu | mesure | script |
|---|---|---|---|---|---|---|---|
| ①-1 | corps de l'écran | **A/B** | *sous réserve* | `ecran-principal/mandat.md` : l'écran montre « la ville jouée — grille / socle / brume / hors-district / sol » | aplat uniforme `(34,38,49)` | J01a 1080×2400, y=400..1700 : **0 pixel sur 351 000** s'écarte de plus de **3/255** ; 1080×1920, y=400..1500 : **0 / 297 000** | `j01-panneau.py` |
| | | | | ⚠️ *Réserve :* le témoin `Assets/Screenshots/screen_1_district_sous_chrome_1080x2400.png` montre le district entier, mais il diffère par le compte, l'heure, les données ET le lot — il ne départage pas à lui seul (piège du mandat). Le `mandat.md`, lui, est une source stable. | | | |
| ①-2 | décor de ville | **A/B** | *sous réserve* (même comparateur) | — | visible **uniquement** derrière la barre d'onglets et **seulement à 1080×1920** (quadrillage, « LA CHANCE », « FRICHES », « …ONTGRIS ») ; **rien** à 1080×2400 | bandes d'encre 1600-1900 à 1920 vs 0 à 2400 | `profil-encre.py` |
| ①-3 | repère de parcelle | **A/B** | **du lot** | journal : « 3 blocs, 1 bâtiment sur le bloc 11 » | **un seul** repère dessiné (« Terrain vague ») ; sa pastille dorée est posée **sur** son libellé (le cercle recouvre le « n » de « Terrain ») ; le libellé finit à **x≈1047 sur 1080** | zoom ×3, J01a et J01b, 1920 et 2400 | `recadrer.py` |
| ①-4 | repère ↔ panneau ouvert | **A/B** | **du lot** | — | le libellé **n'est pas masqué par le panneau** : à 1080×2400 il reste dessiné **par-dessus** en fantôme, encre `(52,52,55)` sur le remplissage du panneau `(14,14,23)`, **670 px** (panneau fermé : `(238,241,242)` sur `(34,38,49)`, 1 286 px) ; à 1080×1920 le bord droit du panneau est à x≈1010 et la queue « gue » dépasse à côté du CTA | `mesures/sortie-terrain-vague.txt` | heredoc sauvegardé |
| ①-5 | rangées du panneau | **A/B** | **du lot** | ㉛ `reference-avocat-1080x2102.png` : carte **bordée** + titre serif + sous-titre gris + badge d'état (`EN PLACE` / `DISPONIBLE` / `À VOS RISQUES`) | barres grises **pleines**, sans bord, sans sous-titre, sans badge | lecture des deux images | — |
| ①-6 | rangée **choisie** | **A/B** (lisibilité) | **du lot** | plancher du dépôt, `ecran_conflit/dossier.md:76` : « ≥ 3:1 grands textes, ≥ 4,5:1 petits » | or `(242,201,106)` sur gris `(124,118,106)` = **2,86:1** — la rangée **non** choisie est à **6,10:1** | | `j01-panneau.py` |
| ①-7 | pastilles « 4,7 » / « 6,7 » | **A/B** | **du lot** | — | deux nombres **sans libellé** : rien ne dit au joueur ce qu'ils sont ; « 4,7 » hérite du même **2,86:1** | | `j01-panneau.py` |
| ①-8 | casse du CTA | **C** | du lot | `.cta6` : `text-transform:uppercase` ; canon : `COLLECTER`/`BLANCHIR`/`AMÉLIORER` ; ㉛ : `PRENDRE LE CABINET` | « Acheter un local » en casse de phrase (6,90:1, lisible) | | — |
| ①-9 | entrée « Acheter un local » | **C** | du lot | mêmes témoins | lien texte **souligné** crème, hors cadre (11,51:1, lisible) | | `contraste.py` |
| ①-10 | boîte du panneau | **C** | du lot | le canon arrondit sa fiche et garde une marge | angles vifs, bord à bord (x≈32..1048 à 2400) | | — |

*Non re-notés, ASSUMÉS par `ecran-principal/mandat.md` : la bande du nom de district sous la barre
(absente du canon, elle reste) · l'anneau crème autour du badge du bâtiment sélectionné.*

---

## ㉙ — Les rivaux : la ligne « indicateur · tension » — **NON APPROUVÉ** (planches `J02`, `J02…Bas`)

### Lecture globale

La ligne neuve dit ce qu'elle doit dire, dans le vocabulaire du jeu (« ils marchent au pas · ça
monte »), au bon endroit, et les quatre familles la portent. Le défaut est de place : sur les deux
familles dont la ligne est la plus longue, elle passe à la ligne **et** pousse la colonne de droite à
passer à la ligne elle aussi, ce que la maquette ne fait jamais. Le reste de ce que j'ai mesuré sur
cet écran (contraste du texte secondaire, pied sous la ligne de flottaison à 1920, liste collée au
pied) n'est **pas imputable au lot** : les rangées font la même hauteur qu'en maquette, et le token
fautif est celui du sous-titre déjà en place.

### Écarts

| # | partie | classe | étiquette | réf | jeu | mesure | script |
|---|---|---|---|---|---|---|---|
| ㉙-1 | colonne droite des rangées | **A/B** | **du lot** | **1 ligne sur 4 cartes sur 4** | **2 lignes** sur Tarcum et Saltline : « on n'a jamais croisé leur / route » | total colonne droite : réf **4**, jeu **6**. Attribution : ce sont exactement les deux cartes dont la ligne neuve déborde elle-même sur 2 lignes (« ils gardent leurs forces · rien ne / bouge », « ils partent en morceaux · rien ne / bouge ») ; les deux dont la ligne neuve tient sur une ligne gardent une colonne droite d'une ligne | `j02-lignes-par-carte.py` |
| ㉙-2 | ton du texte secondaire | **A/B** (lisibilité) | **préexistant** | sous-titre **4,29:1** · ligne de droite **4,62:1** | encre `(112,99,79)` sur `(34,28,22)` = **2,88:1**, sous le plancher 4,5:1 | **le sous-titre déjà en place mesure le même 2,88:1** : le token de texte secondaire de la carte est partagé — la ligne neuve l'hérite, elle ne l'introduit pas | `contraste.py` |
| ㉙-3 | pied à 1080×1920 | **A/B** | **préexistant** | — | à l'arrivée, sans défiler : réplique coupée en pleine phrase (« …Il vous en manque un — ce n'est ») et CTA « RECRUTER UN NOUVEAU LIEUTENANT » **non visible** ; il apparaît sur la planche `Bas` | les rangées font la **même hauteur** qu'en maquette (contrôle + n°3) ⇒ les 327 u de débordement annoncés par le journal ne viennent pas de la ligne neuve | `j02-lignes-par-carte.py` + journal l.7 |
| ㉙-4 | liste ↔ pied | **C** | préexistant | **147 px** (13,6 % de la largeur) | **3 px** (1080×2400) | dernier bord de carte y=1703 (colonne de bord, `j02-dernier-cadre.py`), pied bleu y=1706 ; côté référence, dernier bloc clair y=1633 et pied y=1780 (profil de luminance, `j02-ecart-pied.py`) — **deux instruments différents**, chacun contrôlé sur son image | deux scripts |
| ㉙-5 | fond de carte | **C** | préexistant | `(46,33,20)` | `(34,28,22)` | ΔR = **−12/255** (tolérance 6) ; ΔG −5, ΔB +2 | `contraste.py` |

*Note : `j02-ecart-pied.py` ne discrimine pas sur les planches du jeu (« blocs clairs trouvés = 0,
attendu 4 ») — son résultat n'y est pas utilisé ; c'est `j02-dernier-cadre.py` qui mesure le côté jeu.*

---

## ㊱ — L'horizon : le pied « La prendre / Plus tard » — **NON APPROUVÉ** (planche `J03`)

### Lecture globale

Les deux gestes existent, sont au bon endroit, bien contrastés, et le secondaire est correctement
désaccentué (texte nu sous un bouton encadré) : c'est la partie réussie. Deux choses cassent la
lecture. En haut du pied, le titre doré du panneau et son paragraphe se touchent — 0 à 2 px de blanc
là où les lignes voisines du même panneau en ont 9 à 18 — et l'œil lit une collision. En bas, à
1080×1920, « Plus tard » s'arrête **1 px** au-dessus de la pastille d'onglet : le second geste touche
la navigation. Le reste (carte sans condition, titre qui est une clé, cadre vide de 485 px) vient du
flux FABRIQUÉ d'une seule carte et relève du `juge-donnees`.

### Écarts

| # | partie | classe | étiquette | réf | jeu | mesure | script |
|---|---|---|---|---|---|---|---|
| ㊱-1 | titre ↔ paragraphe du panneau | **A/B** (lisibilité) | **du lot** | lignes voisines du même panneau : **9 px** et **16 px** de blanc | les deux blocs se touchent | **(i)** `j03-interlignes.py` : la bande d'encre y=1755..1809 à 1080×2400 est **continue** — aucune ligne sans encre entre le titre et le paragraphe (idem y=1434..1488 à 1920) ; **(ii)** `complements.py` §B : dernière ligne dorée y=**1790**, première ligne grise y=**1793** ⇒ **2 px**, et déjà 1 px de gris à l'intérieur de la bande dorée (y=1788..1790) | deux scripts |
| ㊱-2 | « Plus tard » ↔ barre d'onglets | **A/B** (geste) | **du lot** | — | à **1080×1920** : bande d'encre de « Plus tard » y=1677..**1698**, première ligne de l'anneau de la pastille EMPIRE y=**1699** ⇒ **1 px**. À 1080×2400 : 2072 → 2080 ⇒ **8 px** | contrôle négatif intégré : colonne x=150 (hors pastille) au niveau du fond | `complements.py` §A |
| ㊱-3 | casse du CTA | **C** | du lot | `.cta6` : `text-transform:uppercase; letter-spacing:.11em` → « PRENDRE — 3 JETONS » | « La prendre », casse de phrase (le reste du jeu : « RECRUTER UN NOUVEAU LIEUTENANT », « L'ENVOYER CE SOIR ») | lecture directe | — |
| ㊱-4 | apostrophes du paragraphe | **C** | du lot | ’ typographique | apostrophe **droite** (« n'a », « d'ordre », « s'ouvre ») alors que le titre juste au-dessus emploie ’ | zoom ×4 | `recadrer.py` |
| ㊱-5 | police du titre de carte | **C** | donnée fabriquée | serif (« Le second couteau ») | sans-serif gras, alors que le même écran met « L'horizon » en serif | ⚠️ un écart de **famille** est un ARBITRAGE (`screen_c6/mandat.md` : Georgia → Noto Serif au rendu, DejaVu embarqué) ; seul le passage serif → sans **à l'intérieur du client** est l'observation | — |
| ㊱-6 | titre = la clé | **ASSUMÉ, rendu proprement** | donnée fabriquée | cadre **116** « Sans les textes — l'écran tel qu'il s'affiche aujourd'hui » : la clé en titre **et** en sous-titre | idem — seul le suffixe `.name` diffère ⇒ relève du `juge-donnees`, pas de l'image | lecture du cadre 116 | `extraire-cadres.py` |
| ㊱-7 | prix de la carte | **ASSUMÉ** | — | cadre **118**, maillon manquant **L2** : « le chiffre n'est pas affiché » | absent, conforme | — | — |

**Déplacés en non-vérifié (conséquences du flux FABRIQUÉ d'une seule carte, pas de l'image)** :
la pastille d'état `VU` absente (journal : état `seen`) · les conditions absentes (journal : « sans
condition ») · le cadre de cartes vide sur ~485 px sous l'unique carte · le texte « leur titre est un
numéro d'ordre » face à un titre qui est une clé. **Ce qui trancherait : une capture avec un flux de
plusieurs cartes portant des conditions** — et, pour les clés, le `juge-donnees`.

---

## 5. Autres résolutions

- **1080×2400** : ① corps vide, pas de décor du tout, libellé fantôme par-dessus le panneau ·
  ㉙ tient, pied visible, liste à 3 px du pied · ㊱ collision ㊱-1 présente, « Plus tard » à 8 px.
- **1080×1920** : ① décor visible **seulement** derrière la barre d'onglets (écart propre à cette
  résolution) ; queue du libellé « gue » dépassant du panneau · ㉙ **CTA sous la ligne de flottaison
  à l'arrivée**, récupéré au défilement (planche `Bas`) · ㊱ **« Plus tard » à 1 px de la pastille**.
- Rien n'est hors cadre ni coupé par le bord de l'écran, sauf le libellé « Terrain vague » (①-3).

---

## 6. Ce que je n'ai pas pu vérifier

1. **Aucun cadre de maquette pour les trois éléments du jour** (§0). Jugés contre le canon, les
   cadres voisins, `ecran-principal/mandat.md` et la CSS citée. **Ce qui trancherait : faire rendre
   un cadre par l'atelier pour chacun des trois.**
2. **㊱ : pas de PNG rendu des cadres 115 et 116.** `screen_c6/reference-1080x2102.png` montre un
   pied (« PRENDRE — 3 JETONS ») différent du texte du cadre 113 de l'atelier d'aujourd'hui : la
   référence rendue et la source HTML ne sont pas au même état. **Rendre 115 et 116.**
3. **Aucune planche d'APRÈS-geste** (journal : « aucun geste touché (aucun POST) » pour ㊱, « AUCUN
   POST » pour ①). Les états *pris* / *acheté* / *plus tard* ne sont pas jugés.
4. **① : je ne peux pas dire DEPUIS L'IMAGE** si le décor est absent, non chargé, ou couvert par un
   panneau opaque — l'aplat `(34,38,49)` est compatible avec les trois. **Ce qui trancherait : une
   capture avec le panneau du district désactivé.** Le seul comparateur disponible
   (`screen_1_district_sous_chrome_1080x2400.png`) diffère par le compte, l'heure, les données et le
   lot : il ne départage pas seul, d'où la réserve portée sur ①-1 et ①-2.
5. **Les valeurs et les clés** (`capability.recruit_scout.name` non servie, mots de bandes TD-1401
   différés, « 4,7 » / « 6,7 ») relèvent du **`juge-donnees`**, pas de l'image.
6. **Animation** : aucune planche ne porte deux temps. Rappel : `ecran_conflit/dossier.md:79`
   (« animation : AUCUNE sur un nouvel écran ») est **périmé** — le ruling user a été rétabli le soir
   du 2026-08-27 (mandat du skill, §Pièges, daté du 2026-09-07). Je n'ai donc classé aucun pixel qui
   bouge comme un écart.
7. **Deux pièges de mon propre instrument, démentis par la mesure — à ne pas chercher** :
   (a) une rangée fantôme « EMPIRE FAMILLE FILIÈRE PLUS » au milieu de J01a/J01b : **0 pixel** à cet
   endroit ; (b) un recouvrement franc titre/paragraphe sur ㊱ : ils se **touchent** (0-2 px), ils ne
   se superposent pas sur plus d'1 px. L'affichage réduit des grandes images ment ; seules les
   mesures ci-dessus valent.
8. **Un instrument écarté** : `j03-pied-barre.py` (première tentative de localiser les pastilles) ne
   discriminait pas — il rendait le même y pour une colonne dans la pastille et une colonne hors
   pastille. Il est **remplacé** par `complements.py` §A, qui porte son contrôle négatif. Aucun
   chiffre du script écarté n'est cité dans ce rapport.

---

## Annexe — scripts

Tous dans `/home/erutheone/.cache/claude-tmp/claude-1000/planches-gestes/mesures/` ; chacun imprime la
taille des images qu'il ouvre et porte son contrôle.

| script | ce qu'il mesure |
|---|---|
| `extraire-cadres.py` | texte des cadres de `ecrans-brennar-6.html` (contrôle : 177 = 177) |
| `profil-encre.py` | encre par bande de lignes, seuil réglable |
| `j01-panneau.py` | le vide du corps ① + contrastes WCAG du panneau d'achat |
| `j02-lignes-par-carte.py` | lignes de texte par rangée de famille, gauche et droite ; hauteurs des rangées |
| `j02-dernier-cadre.py` | bas de la dernière carte (côté JEU, colonne de bord) |
| `j02-ecart-pied.py` | bas de la dernière carte (côté RÉFÉRENCE, profil de luminance) ; ne discrimine pas sur le jeu |
| `j03-interlignes.py` | bandes d'encre du panneau ㊱ et blancs entre elles |
| `j03-collision.py` | profil or / gris, seuil 5 px/ligne (ne voit pas un contact de 2 px — c'est `complements.py` §B qui tranche) |
| `complements.py` | §A pastilles ↔ « Plus tard » · §B profil or/gris ligne à ligne · §C « Terrain vague » |
| `contraste.py` | contrastes WCAG ; encre = médiane des 5 % plus clairs, fond = mode |
| `recadrer.py` | recadrages et zooms cités |
| `sortie-terrain-vague.txt` | sortie collée de la mesure ①-4 |
