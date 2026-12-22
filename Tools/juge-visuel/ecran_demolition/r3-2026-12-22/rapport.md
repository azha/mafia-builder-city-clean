# Juge visuel ⊥ — ㉝ Raser un site (`ecran_demolition`) — r3 — 2026-12-22

Juge à contexte vierge. N'a lu ni `Assets/Scripts`, ni les notes d'implémentation, ni
`r1-2026-09-07/`, `r2-2026-09-22/`, `r-groupe-2026-10-07/`, `r-2026-12-22/`, ni l'historique git.
Sources lues : `mandat-juge.md` (dépôt back), `ecran_demolition/dossier.md`, `ecran_demolition/mandat.md`,
les deux PNG de référence, `passe-complete-2026-12-22/INDEX.md`, les 6 planches de ㉝ de cette passe,
et `~/project/atelier3d-mafia/ecrans-brennar-6.html` (source CSS de la maquette, aide de lecture).

## Verdict : APPROUVÉ

Aucun écart de classe A ni B : le gabarit de ㉝ est rendu au token près (bord, filet, plaque, geste,
encres, hauteurs de capitale identiques au bit près sur 6 textes) ; les trois écarts visibles d'un
joueur sont les trois ASSUMÉS du dossier, et chacun est rendu proprement.

**Comptes — A : 0 · B : 0 · C : 4 · ASSUMÉ : 3 · ARBITRAGE : 1 · non vérifié : 5.**
(Chrome compté à part, hors verdict : 2 observations.)

---

## Contrôle positif — ce que l'instrument trouve ÉGAL

Repère : réf. utile = x 3..1076 (1074 px entre les deux bords de 3 px du `.tel`) ; capture = x 0..1079
(1080 px). Rapport 1,0056 en X — toute distance ci-dessous est donnée en px d'image puis en px CSS
(÷3,6). Toutes les valeurs viennent de `mesures/`, jamais de l'œil.

| # | grandeur | référence (`reference-sites`) | capture (`015-…-2400`) | script |
|---|---|---|---|---|
| 1 | largeur de la carte de site | 980 px de remplissage + 2×3 px de bord = 986 (91,8 % de l'écran utile) | 980 + 2×4 = 988 (91,5 %) | m04 |
| 2 | marges latérales de la carte | 47 px / 47 px (13,1 px CSS) | 46 / 46 (12,8 px CSS ; CSS = 13) | m04 |
| 3 | écart entre deux cartes | 18 px (5,0 px CSS) | 18 px | m02 |
| 4 | aplat de carte | rgb(35, 37, 32) = `#232520` | rgb(34, 38, 34) — Δ max 2/255 | m02, m04 |
| 5 | bord de carte | rgb(60, 62, 53) = `#3c3e35`, 3 px | rgb(61, 61, 53), 4 px | m02, m04 |
| 6 | filet sous la tête | rgb(58, 60, 52) = `#3a3c34`, 3 px (y 604..606) | rgb(59, 61, 53), 4 px (y 717..720) | m06c |
| 7 | plaque de la bande basse | rgb(20, 26, 33) = `#141a21` | rgb(22, 28, 34) — Δ max 2/255 | m02 |
| 8 | filet de la bande basse | rgb(44, 54, 64) = `#2c3640`, **7 px** (2 px CSS) | rgb(42, 53, 64), **7 px** | m02 |
| 9 | geste : fond / bord | rgb(36, 28, 17) `#241c11` / rgb(90, 74, 42) `#5a4a2a` | rgb(34, 28, 13) / rgb(90, 73, 42) | m04 |
| 10 | geste : encre du libellé | rgb(217, 171, 78) = `#d9ab4e` | rgb(217, 171, 77) — Δ 1/255 | m04, m05 |
| 11 | geste : petit libellé, encre et chasse | rgb(154, 138, 106) `#9a8a6a` ; lignes de **180** et **84** px | rgb(154, 138, 106) ; **180** et **84** px | m05b |
| 12 | hauteur de capitale du titre (h3) | **32 px** (8,89 px CSS) | **32 px** | m03 |
| 13 | hauteur de capitale, nom de site / sous-ligne | **25 px** / **17 px** | **25 px** / **17 px** | m03 |
| 14 | encre du titre | rgb(238, 243, 249) = `#eef3f9` | rgb(238, 243, 249) — identique | m05 |
| 15 | encre des textes gris (titron, sous-ligne, « libre », sous-titre) | rgb(143, 146, 133) = `#8f9285` | rgb(143, 146, 133) — identique | m05 |
| 16 | titron « VOS N SITES » | h = 18 px, largeur d'encre 216 px | h = 18 px, 214 px | m05 |
| 17 | étiquette « quelqu'un y travaille » | 234 px de large, rgb(217, 171, 78) | 234 px, rgb(217, 171, 77) | m05 |
| 18 | rythme : filet → 1ʳᵉ boîte / titron → 1ʳᵉ carte / dernière carte → filet bas | 36 px / 27 px / 32 px | 36 px / 27 px / 32 px | m02 |
| 19 | rayon du coin de carte | bord à +8 px du sommet (≈ 7-8 px) | ≈ 7-8 px | m06b |
| 20 | remplissage sous le geste | **54 px** (15 px CSS) | **54 px** | m02 |
| 21 | geste : interligne du libellé sur 2 lignes | 34 px | 34 px | m03 |
| 22 | contrastes (doctrine ≥ 4,5:1 petit texte) | sous-ligne 4,88 · titron 5,34 · « libre » 4,88 · titre 14,86 | 4,84 · 5,27 · 4,84 · 15,28 | m05 |

Contrôle **négatif** de l'instrument : la bande basse, mesurée avec la grille « panneau », donne
0,40 % de carte contre 66,65 % dans le panneau (m07a) ; un aplat connu donne un écart-type de
**0,00** là où le décor de la référence donne **3,92** (m06a). L'instrument discrimine.

---

## 0. L'écran, tel que la maquette le dit

**But.** Voir ce que l'accumulation de bâtiments coûte à l'organisation — la friction — et décider
d'en raser un. L'écran ne chiffre pas un rendement : il nomme un état (« ça grince partout ») et
offre un seul geste.

**Ordre de lecture.** (1) Le titre sérif clair en haut du panneau, seul texte à 32 px de capitale et
à 14,9:1 de contraste. (2) La boîte d'état : un très gros chiffre coloré collé à une phrase courte —
la seule couleur chaude du corps. (3) La liste des sites, rythmée par des cartes identiques sous un
titron en capitales espacées. (4) Tout en bas, détachée par un filet de 2 px et une plaque plus
bleue, la bande du geste : une voix de lieutenant puis un bouton ambre pleine largeur.

**Zones.** décor sombre (haut, ≈ 20 % de la hauteur) · tête (titre + ligne d'explication, plaque
`#1e1f1b` fermée par un filet) · corps (boîte d'état, encadré ambre de pénalité si `penalty_active`,
titron, liste de cartes) · bande basse ancrée (plaque `#141a21`, filet `#2c3640`, voix, geste ambre).

**Traits d'identité.** (a) Le gros chiffre coloré contre un texte sérif, dans une boîte olive.
(b) La liste de cartes olive à bord `#3c3e35`, chacune nom sérif + une ligne grise + une étiquette
d'état à droite. (c) La bande basse bleutée, détachée par son filet de 2 px, qui porte le geste
ambre pleine largeur. (d) Le dégradé du panneau, qui fonce du haut vers le bas (26 → 23/255).
(e) Deux encres grises et deux seules : `#eef3f9` pour les titres, `#8f9285` pour tout le reste.

---

## 4. Lecture globale — l'écran en jeu se lit-il comme la maquette ?

Oui. Le même œil fait le même parcours : titre sérif clair, puis la boîte d'état et son gros
chiffre, puis la liste, puis la bande basse et son geste ambre. Les quatre traits d'identité
mesurables sont tous là, au token près : la boîte olive `#232520` bordée `#3c3e35`, les cartes de
même aplat et de même bord, la plaque `#141a21` et son filet de 7 px `#2c3640`, le geste `#241c11`
bordé `#5a4a2a` écrit en `#d9ab4e`. Les deux encres grises sont identiques **au bit près**
(`#eef3f9`, `#8f9285`), et les hauteurs de capitale aussi (32 / 25 / 17 px).

Trois choses diffèrent, et ce sont les trois ASSUMÉS du dossier : l'état capturé est friction 0 (ni
encadré ambre, ni chiffre rouge — un compte neuf), la voix du lieutenant n'est pas servie, le décor
n'est pas l'art peint. La bande basse sans voix n'est pas un trou : elle mesure 264 px contre 384 px
en référence, soit **exactement** la voix retirée (2 lignes de 8,6 px CSS × 1,4 + la marge de 9 px CSS
du geste = 119 px ; mesuré 120 px), remplissages haut et bas conservés au pixel.

Ce qui change vraiment pour l'œil est une affaire de **place**, pas de dessin : l'écran est en 9:20
quand la maquette tient dans un gabarit de 9:17,5, et `.dm-site{flex:1 1 0}` distribue la hauteur en
trop aux cartes. Elles passent de 141 px (4 cartes, référence) à 157 px sous chrome (139) et 207 px
sans chrome (015), et la part d'encre claire du panneau tombe de 8,01 % à 6,42 % (139) / 5,66 %
(015). Le texte reste centré dans sa carte (centre d'encre 1103 contre centre de carte 1101) : les
cartes sont plus aérées, pas déséquilibrées. Le seul endroit où cette place manque est
**1080×1920 sous chrome** : 3 cartes pleines, la 4ᵉ coupée à 85 %, la 5ᵉ en dessous du pli — mais la
liste défile (prouvé par la planche 140) et le geste reste ancré à l'écran. La maquette, elle, coupe
au même endroit (`overflow:hidden`) sans offrir le défilement.

---

## 3. Écarts — un par ligne (format imposé par `dossier.md`, + colonne de classe user)

| id | gravité | A/B/C | critère | écart | mesure | ce que je n'ai pas pu vérifier |
|---|---|---|---|---|---|---|
| `F1` | ASSUMÉ | — | DÉJÀ APPLIQUÉ | décor de scène plus sombre et moins contrasté que l'art peint de la référence | L moy **6,53** vs **11,49**/255 (−43 %) ; écart-type **1,79** vs **3,92** (−54 %) ; contours 0,00 % vs 0,02 % des pas (m06a). **Rendu proprement** : écart-type ≠ 0 ⇒ il y a bien de la matière, ce n'est plus un aplat (témoin aplat = 0,00) | à quelle date le lot décor CLIENT-2 livre l'art de ce district |
| `F2` | ASSUMÉ | — | DÉJÀ APPLIQUÉ | voix du lieutenant absente de la bande basse (décision f2 du 08/10) | bande = **264 px** (2136..2399) vs **384 px** (1713..2096) ; Δ 120 px = la voix (87 px) + la marge du geste (32 px) à 1 px près. Plaque rgb(22,28,34), filet 7 px rgb(42,53,64), geste présent : aucun trou, aucun libellé de repli (m02) | que le roster servi nommerait bien un lieutenant (table 64) si elle était servie |
| `F3` | ASSUMÉ | — | DÉJÀ APPLIQUÉ | encadré ambre `.dm-penal` absent | aucun pixel de `#2e2114` dans le panneau de la capture ; présent en référence sur 120 px (862..981) — cohérent avec friction 0 / `penalty_active` faux (m02) | l'état `penalty_active` vrai : aucune planche ne le capture |
| `F4` | MINEUR | C | NOUVEAU | à **1080×1920 sous chrome**, la 4ᵉ carte est coupée et la 5ᵉ est sous le pli | 139-1920 : cartes à 898..1012, 1038..1152, 1179..1293 (115 px), puis 1319..**1416** = 98 px (85 %) ; 5ᵉ absente. Liste défilante : 140 montre les 5 cartes et le geste après défilement. Geste toujours à l'écran (1483..1613 sur 1920). À 1080×2400 sous chrome : les 5 cartes tiennent (m02) | si f2 veut une liste non défilante ici — c'est un ruling, pas une mesure. La maquette coupe au même endroit (`overflow:hidden`, `min-height:34px`) **sans** donner l'accès |
| `F5` | MINEUR | C | NOUVEAU | indicateur de défilement **EN TROP** (la maquette est en `overflow:hidden`) | planche 140 : 4 px de large, x **1071..1074**, rgb(131,122,103), sur toute la zone de liste ; absent de 139 non défilé (m07b). Hors du rect des cartes (bord droit x=1033) : aucun recouvrement | sa couleur n'est pas un token `.demo6` ; je ne sais pas d'où elle vient sans lire le code |
| `F6` | MINEUR | C | NOUVEAU | cartes plus hautes et panneau moins dense que la référence | hauteur de carte **207 px** (015-2400), **157 px** (139-2400), **115 px** (139-1920) vs **141 px** (réf, 4 cartes) ; encre claire du panneau **5,66 %** / **6,42 %** vs **8,01 %** (m02, m07a). Conséquence mesurée de `flex:1 1 0` + écran 9:20 ; texte toujours centré (1103 vs 1101) | si la DA veut un plafond de hauteur de carte : la maquette n'en pose pas (seulement `min-height:34px`) |
| `F7` | MINEUR | C | NOUVEAU | plaque de la tête neutre là où la référence est olive | rgb(**28,28,28**) vs rgb(**30,31,27**) = `#1e1f1b` ; Δ (−2,−3,+1), **sous** le seuil de 6/255 ⇒ ÉGAL par tolérance, consigné pour la seule raison que la teinte perd sa famille (olive → gris neutre) alors que le corps du panneau, lui, est identique au bit près (31,32,28 des deux côtés) (m02, m04) | — |
| `F8` | ARBITRAGE | — | NOUVEAU | copie de l'état friction 0 : titre sur 2 lignes au lieu d'un libellé court | encre du titre **901 px** de large (83 % de l'écran) sur 2 lignes vs **521 px** (48 %) sur 1 ligne ; la tête passe de **173** à **217 px** (+25 %), soit exactement une ligne de h3 (12 px CSS × 1,15 × 3,6 = 49,7 ; mesuré 44) (m02, m03, m05) | **la maquette ne rend aucun cadre friction 0** : `grep` de « tourne rond » dans `ecrans-brennar-6.html` ne donne qu'une puce de doctrine (ligne 5082), pas un cadre. Aucun témoin pour arbitrer la copie |

### Chrome partagé — compté à part, hors verdict

| id | zone | observation | mesure |
|---|---|---|---|
| `H1` | bandeau HUD | une volute d'ornement court jusque sur le premier chiffre du montant | 139-2400 : encre (L > 60) continue de x=13 à x=189 aux rangées y 60..96, alors que les glyphes du montant commencent à x≈48 (m07c) |
| `H2` | dock | les 4 pastilles du dock sont vides (aucune glyphe à l'intérieur) ; le marqueur d'onglet actif est un trait ambre posé **au-dessus** du libellé « PLUS » | constat sur crop 139-2400 y 2100..2400 — **non mesuré au script**, donc non chiffré ici |

---

## 5. Autres résolutions

- **1080×2400 sans chrome** (`015-…-2400`, planche principale) : tout tient, rien de coupé, rien
  hors cadre ; 5 cartes pleines, geste complet, 54 px de remplissage sous lui.
- **1080×1920 sans chrome** (`015-…-1920`) : **tient**. 5 cartes de 130 px (898..1651), même
  rythme (gouttières de 18 px), même filet de 7 px, geste 1732..1861, remplissage 54 px. Le libellé
  du geste se coupe aux deux mêmes mots qu'en 2400 et qu'en référence.
- **1080×2400 sous chrome** (`139-…-2400`, le chemin du joueur) : **tient**. 5 cartes de 157 px, le
  geste (1963..2093) reste au-dessus du dock : aucun recouvrement.
- **1080×1920 sous chrome** (`139-…-1920`) : écart `F4` ci-dessus — 3 cartes pleines, la 4ᵉ coupée
  à 98/115 px, la 5ᵉ sous le pli. Le geste reste visible et ancré.
- **1080×1920 sous chrome, défilé** (`140-…-bas-1920`) : les 5 cartes et le geste sont atteignables ;
  le haut de la boîte d'état reste visible, coupé par le filet de la tête (son bord bas à y 620..630) —
  le défilement se fait **sous** la tête, qui ne bouge pas. Indicateur de défilement : `F5`.
- **`030-raser-un-site-1080x2400`** (planche des huit écrans) : couche globale identique à
  `139-…-2400` à 0,001 point d'encre près (50,944 % vs 50,943 %, m01) — même écran, même état ; rien
  de propre à cette planche.

---

## 6. Non vérifié — et la mesure qui trancherait

1. **La copie et la couleur de l'état friction 0.** Le chiffre « 0 » est rendu en rgb(127,201,154) =
   `#7fc99a`, qui **est** un token de la maquette (35 occurrences dans `ecrans-brennar-6.html`), mais
   aucun cadre friction 0 n'y est rendu : je n'ai pas de témoin pour dire si le vert, « Ça tourne
   rond » et « Rien ne se gêne : … » sont la lecture voulue. ⇒ *Trancherait* : un cadre « friction 0 »
   dans `ecrans-brennar-6.html`, ou un ruling DA écrit.
2. **La famille de police.** Le dossier (fc-match du 08/10) dit DejaVu des deux côtés ; `mandat.md`
   dit Noto pour le rendu. Une image ne tranche pas une famille. Ce que je peux dire : les hauteurs
   de capitale coïncident à 0 px sur 4 textes et la chasse du petit libellé à **0 px sur 180 et 84 px**
   — un substituant donnerait presque sûrement une chasse différente. ⇒ *Trancherait* : `fc-match`
   relancé sur la machine du rendu.
3. **L'animation.** Aucune seconde capture (T+1 s) de ㉝ dans la passe du 22/12 — la passe n'en porte
   qu'une, pour B3 (`004-…-t1s`). Je ne peux donc pas dire où tombe l'image figée. Le mandat en
   vigueur (ruling du **soir** du 2026-08-27) interdit de compter un pixel qui bouge comme un écart ;
   le `dossier.md` porte encore la version du milieu de journée (« animation : AUCUNE »), **périmée**.
   ⇒ *Trancherait* : une seconde capture du même état à T+1 s.
4. **Les états non capturés** : `penalty_active` vrai (encadré ambre), friction > 0 (chiffre coral,
   liste avec « il coûte plus qu'il ne rapporte »), la fiche d'un site et la parcelle libérée
   (cadres 80-84 de la maquette). Aucune planche de la passe ne les montre.
5. **`H2` (pastilles du dock vides)** : constat à l'œil sur un crop, non chiffré par un script —
   c'est du chrome, hors de mon périmètre ; je le signale sans le classer.

---

## Annexes

### 1. Inventaire de la référence (`reference-sites-1080x2102.png`, m02/m04/m05)

| id | catégorie | bbox y (px) | hauteur | remplissage | bord | texte |
|---|---|---|---|---|---|---|
| `R.decor` | décor | 0..433 | 434 px (40,2 % de la largeur) | art peint sombre, L moy 11,49, σ 3,92 | — | HUD (chrome) |
| `R.tete` | plaque | 434..606 | 173 px | rgb(30,31,27) `#1e1f1b` | filet bas 3 px rgb(58,60,52) | h3 cap 32 px `#eef3f9` ; p cap 18 px `#8f9285` |
| `R.glob` | boîte | 643..829 | 187 px | rgb(35,37,32) `#232520` | 3 px rgb(60,62,53) | chiffre 39 px rgb(217,122,106) ; b cap 25 px ; i cap 13 px |
| `R.penal` | encadré | 862..981 | 120 px | rgb(46,33,20) `#2e2114` | `#8a6a22` | 2 lignes ambre |
| `R.titron` | titre de section | 1026..1043 | 18 px d'encre | — | — | « VOS 4 SITES », 216 px, `#8f9285` |
| `R.site1..4` | cartes | 1070..1716 | 141 px chacune, gouttière 18 px | rgb(35,37,32) | 3 px rgb(60,62,53) | nom cap 25 px `#eef3f9` ; sous-ligne cap 17 px `#8f9285` ; état à droite (47 px « libre » / 234 px « quelqu'un y travaille ») |
| `R.bas` | bande | 1745..2096 | 352 px + filet 7 px rgb(44,54,64) | rgb(20,26,33) `#141a21` | — | voix italique 2 lignes `#cdd6e0` |
| `R.geste` | CTA | 1904..2042 | 133 px | rgb(36,28,17) `#241c11` | 3 px rgb(90,74,42) | libellé 2 lignes cap 25 px `#d9ab4e` ; small 180/84 px `#9a8a6a` |

Couche globale : L moy 34,98/255 ; panneau = 66,65 % carte, 25,34 % fond, 8,01 % encre claire ;
dégradé du fond de panneau 26 → 23/255 du haut vers le bas.

### 2. Inventaire de la capture (`015-ecran-demolition-1080x2400.png`, m02/m04/m05)

| id | catégorie | bbox y (px) | hauteur | remplissage | bord | texte |
|---|---|---|---|---|---|---|
| `C.decor` | décor | 0..503 | 504 px (46,7 % de la largeur ; 21,0 % de la hauteur contre 20,6 % en réf.) | L moy 6,53, σ 1,79 | — | pas de HUD (capture hors chrome) |
| `C.tete` | plaque | 504..720 | 217 px (titre sur 2 lignes) | rgb(28,28,28) | filet bas 4 px rgb(59,61,53) | h3 cap 32 px `#eef3f9` ; p cap 19 px `#8f9285` |
| `C.glob` | boîte | 757..905 | 149 px | rgb(34,38,34) | 4 px rgb(61,61,53) | chiffre 41 px rgb(127,201,154) `#7fc99a` ; b + i présents |
| `C.titron` | titre de section | 950..967 | 18 px d'encre | — | — | « VOS 5 SITES », 214 px, `#8f9285` |
| `C.site1..5` | cartes | 994..2135 | 207 px chacune, gouttière 18 px | rgb(34,38,34) | 4 px rgb(61,61,53) | nom cap 25 px ; sous-ligne cap 17 px ; état à droite (47 / 234 px) |
| `C.bas` | bande | 2168..2399 | 232 px + filet 7 px rgb(42,53,64) | rgb(22,28,34) | — | **pas de voix** (ASSUMÉ `F2`) |
| `C.geste` | CTA | 2208..2345 | 130 px | rgb(34,28,13) | 4 px rgb(90,73,42) | libellé 2 lignes cap 25 px `#d9ab4e` ; small 180/84 px `#9a8a6a` |

Aucune partie **EN TROP** dans cette planche (l'indicateur de défilement `F5` n'apparaît que sur 140).
Couche globale : L moy 32,75/255 ; panneau = 71,54 % carte, 22,80 % fond, 5,66 % encre claire ;
même dégradé du fond de panneau (28 → 23/255).

### 3. Correspondance des repères

- Référence : 1080 px d'image, écran utile **x 3..1076 = 1074 px** (deux bords de 3 px du `.tel`),
  300 px CSS ⇒ **×3,58**. Dossier : ×3,6 — l'écart de 0,56 % vient du bord, il est **normal**.
- Capture : 1080 px, écran utile **x 0..1079 = 1080 px**, 300 px CSS ⇒ **×3,6**.
- Rapport capture ÷ référence en X = **1,0056** ⇒ toute distance est ramenée en px CSS avant de
  conclure. En Y, la référence est un gabarit de 2102 px (9:17,5) contre 2400/1920 (9:20) : **aucune**
  comparaison verticale en px absolus, seulement par parties et en % de la largeur.
- Ce que la normalisation **ne couvre pas** : les rapports internes (hauteur d'une carte ÷ hauteur de
  son texte, part d'encre du panneau) restent des écarts réels après normalisation — c'est le cas de
  `F6`, qui est donc mesuré et classé, pas absous.
- **Témoin** : la capture est en friction 0 avec 5 sites ; l'homologue structurel est
  `reference-sites-1080x2102.png` (liste + libellé du geste coupé en deux lignes + small
  « le plus mauvais rapport »), **pas** `reference-1080x2102.png`, qui n'a pas de liste et dont le
  geste tient sur une ligne avec « site par site ». Le `dossier.md` (cadre 80) et `mandat.md`
  (cadre 79) se contredisent sur le nominal : les deux PNG fournis portent le **même** titre
  « L'organisation frotte » (cadre 79 de `ecrans-brennar-6.html`, ligne 5067 et sa reprise ligne 6826),
  donc le désaccord est sans effet sur ce rapport — j'ai jugé contre l'état que la capture montre.

### 4. Scripts (`mesures/`, chacun imprime la taille des images qu'il ouvre)

| script | ce qu'il mesure |
|---|---|
| `m01_global.py` | taille, luminance moyenne, palette quantifiée, encre des 8 planches candidates (aucune n'est vide : 46,98 à 59,96 %) |
| `m02_profil.py` | profil vertical (médiane de rangée sur x 60..90) ⇒ frontières et couleur de chaque aplat |
| `m03_lignes.py` | lignes de texte + hauteur de capitale du premier glyphe |
| `m04_horizontal.py` | profil horizontal ⇒ bords de l'écran, de la carte, du geste |
| `m05_titron_etats.py` | titron, étiquettes d'état, encre des glyphes (cœur, pas la frange) et contrastes |
| `m06_decor_rayon.py` | texture du décor (σ + contours), rayon du coin de carte, filet sous la tête |
| `m07_densite_divers.py` | densité du panneau à seuils fixes, indicateur de défilement, volute du HUD |

Sorties collées : voir `mesures/sorties.txt`.
