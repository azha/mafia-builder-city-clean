# Juge visuel ⊥ — ㊳ Le journal & la rue (`screen_c1`) — r4 — 2026-12-22

Juge à contexte vierge. N'ont été lus : `screen_c1/dossier.md`, `screen_c1/mandat.md`,
`Tools/juge-visuel/INDEX.md` (ligne ㊳ + ligne 22/12), `passe-complete-2026-12-22/INDEX.md`,
les quatre `reference*.png` du dossier, les 10 corps réels de `screen_c1/corps-reels/` et les
captures citées. **N'ont pas été ouverts** :
`Assets/Scripts`, les notes d'implémentation, l'historique git, et aucun des dossiers `r1/`,
`r2/`, `r3/`, `r-groupe-*`, `r-2026-12-22` de cet écran.

## Verdict : NON APPROUVÉ

**Sous chrome : 0 écart A/B de proportion ou de matière** — l'écran est la maquette, au pixel près
sur 22 grandeurs. Deux choses empêchent l'approbation : la maquette dessine sur sa carte de une une
**puce d'angle** (« ANGLE ACCIDENT ») qu'aucune des **6 cartes de une distinctes** examinées en jeu
ne porte ; et les deux captures `013`, que ce mandat m'a données à juger, rendent bandeau-titre,
compteurs, CTA et pied **à la moitié** de leur taille, avec un sous-titre de 3 mots au lieu de 5 et
un pied à 8 px de capitale.

**Comptes : A = 0 · B = 2 · C = 5** (+ 3 ASSUMÉ vérifiés, dont 1 périmé ; + 1 relevé hors rect).
Correspondance avec les classes du mandat : BLOQUANT/MAJEUR → A/B ; MINEUR → C.
La colonne `DÉJÀ APPLIQUÉ | NOUVEAU` imposée par `dossier.md` **n'est pas remplie** : elle exige
les rapports des juges précédents, que ce mandat m'interdit de lire. Je ne la devine pas.

---

## Contrôle positif — ce que l'instrument trouve ÉGAL

Référence = `reference-1080x2102.png` (cadre 125). Jeu = `073-screen-c1-journal-sous-chrome-1080x2400.png`.
Cette capture, `090-m1-le-journal-la-rue-1080x2400` et `130-e01-journal-nominal-1080x2400` sont la
**même image à une bande près** : 15 858 points sur 648 000 échantillonnés diffèrent de plus de
2/255, **tous entre y 216 et y 288** — la bande du bandeau d'exception du shell, hors du rect du
panneau (cerne haut à y 526) ; partout ailleurs, 0 (`m9 §4`). Trois harnais indépendants rendent
donc le même écran. Échelle : 1080 px = 300 CSS **des deux côtés**, rapport
X = 1,000 ; en Y la référence est un gabarit 2102 pour une capture 2400 ⇒ toute grandeur verticale
est exprimée **sous le cerne haut du panneau** (origine : réf y 457, jeu y 526, offset +69).

| # | grandeur | réf | jeu | delta | script |
|---|---|---|---|---|---|
| 1 | centre x du panneau | 539,5 | 539,5 | 0 | `m1` |
| 2 | bandeau-titre (cerne haut → réglet laiton) | 183 px | 184 px | +1 | `m1` |
| 3 | hauteur de capitale de « Le journal » (le L) | 44 px | 45 px | +1 | `m2` |
| 4 | largeur du glyphe « L » | 38 px | 38 px | 0 | `m2` |
| 5 | encre du titre | (242,201,107) | (242,201,106) | 1/255 sur B | `m2` |
| 6 | sous-titre : cap / largeur de ligne | 20 px / 471 px | 21 px / 473 px | +1 / +2 | `m2` |
| 7 | chiffres des compteurs : cap / encre | 38 px / (127,212,217) | 38 px / (127,212,217) | 0 / 0 | `m3` |
| 8 | libellés des compteurs : cap / encre | 14 px / (138,151,156) | 14 px / (138,151,156) | 0 / 0 | `m3` |
| 9 | hauteur de la rangée de tuiles | 113 px | 113 px | 0 | `m3` |
| 10 | bord de tuile (token) | (42,54,72) | (42,53,73) | ≤1/255 | `m3` |
| 11 | puits de liste, sous le cerne haut | 368..1412 | 370..1405 | +2 / −7 | `m4` |
| 12 | cartouche de journal : cap / encre | 20 px / (242,201,107) | 21 px / (242,201,106) | +1 / 1/255 | `m4` |
| 13 | réglet sous le cartouche | 3 px | 3 px | 0 | `m4` |
| 14 | titre de une : cap / interligne / encre | 31 px / 49 px / (234,224,200) | 31 px / 48 px / (234,224,200) | 0 / −1 / 0 | `m4` |
| 15 | CTA : boîte / cap du libellé / encre | 980×94 / 23 px / (242,201,107) | 988×93 / 23 px / (242,201,106) | +8/−1 / 0 / 1/255 | `m5` |
| 16 | ligne de pied : cap / étendue x | 22 px / 104..974 | 22 px / 104..975 | 0 / +1 | `m5` |
| 17 | aplats : panneau / puits / carte | (12,18,28)/(13,15,16)/(17,24,35) | (12,18,28)/(13,13,13)/(13,22,34) | 0 / ≤3 / ≤4 | `m7` |
| 18 | 1920 **sous chrome** : bandeau / CTA / pied | 183 / 94 / 76 | 182 / 92 / 72 | −1 / −2 / −4 | `m8` |
| 19 | interligne du titre de une (2 lignes de corps) | 49 px | 48 px | −1 | `m4` |
| 20 | largeur du panneau | 1037 px | 1043 px | **+0,58 %** du parent (seuil 1,5 %) | `m1` |
| 21 | hauteur d'un rang de rue, témoin .actif / normal | 108 / 108 px | 106 / 105 px | −1,9 % / −2,8 % de la valeur (seuil 10 %) | `m5 §2` |
| 22 | pastille de rang / cap du titre de rang / bord de tuile | 18 / 21 / 3 px | 17 / 20 / 4 px | 1 px chacun (seuil 2 px) | `m5 §2`, `m3` |

**Mesures sous tolérance, citées ici plutôt que comptées en écart** (seuils du mandat : position
ou taille ≤ 2 px **ou** ≤ 1,5 % du parent ; espacement ≤ 10 % de la valeur) :
centrage de l'encre du titre +6,5 px, soit **0,63 %** de la largeur du panneau (réf x 534,0, jeu
540,5 — la maquette laisse l'espace d'interlettrage final hors de l'encre, le jeu le compte) ·
gouttière gauche du panneau 21 → 18 px, **0,29 %** du parent · hauteur du panneau 1614 → 1602 px,
**0,74 %** · lignes 21 et 22 ci-dessus.

Contrôles d'instrument : `m1` rend **0** sur la paire connue égale (bandeau réf↔073) et **−107**
sur la paire connue différente (réf↔013) ; `m6` rend un écart-type intra-ligne de 2,38/255 sur le
décor du jeu, là où un aplat rendrait ~0.

---

## 0. L'écran, tel que la maquette le dit

**But.** Prendre la température de la ville au matin et décider d'y prêter attention : ce qui fait
la une, ce qui se dit dans la rue, ce qui est en cours.

**Ordre de lecture.** (1) « **Le journal** » — 44 px de capitale, or sur noir à 11,9:1, seule
chose en sérif or de cette taille, posée sur une plaque soulignée d'un réglet laiton pleine
largeur ; (2) les **trois compteurs** cyan (38 px), **posés sur une lueur** qui éclaire la tuile
derrière eux (le fond monte de (10,14,22) à (30,48,55) au plus près des chiffres), et qui chiffrent
d'un coup l'état du matin ;
(3) la **carte de une**, cartouche de journal en or + titre sérif crème sur deux lignes ; puis
les rangs courts de la rue, à pastille ; en pied le **CTA** or pleine largeur.

**Zones.** HUD du shell (hors rect) · plaque-titre · rangée de trois compteurs · puits de liste
(fond éteint à (13,15,16), plus noir que les cartes) contenant 1 carte de une + 3 rangs de rue ·
CTA « Y PRÊTER ATTENTION » · ligne de pied qui nomme le seul geste possible.

**Traits d'identité.** (a) le réglet laiton sous le titre, qui coupe l'écran en « enseigne / corps » ;
(b) le trio or / crème / cyan — l'or pour le journal, le crème pour ce qu'on lit, le cyan réservé
aux comptes ; (c) le puits plus noir que ses cartes, qui donne l'effet « vitrine » ; (d) la carte
de une à **quatre étages** — cartouche, réglet, titre sérif, district, **puce d'angle** ;
(e) le CTA or pleine largeur et sa ligne de pied en voix basse.

---

## 4. Lecture globale — l'écran en jeu se lit-il comme la maquette ?

Sous le chrome (073, 090, 130, 131, aux deux résolutions) : **oui**, et de très près. Le premier
regard tombe sur « Le journal » (cap 45 px contre 44), puis sur les trois compteurs cyan, puis sur
la première carte — même ordre, mêmes familles de couleur, même rythme vertical : le réglet laiton
tombe à 184 px du cerne contre 183, le puits à 370 contre 368, le CTA à 1438 contre 1445 sur un
panneau de 1602 px contre 1614. Palette, luminance et densité suivent : fond dominant (13,22,34)
contre (17,24,35), luminance moyenne 0,041 contre 0,029, densité d'encre 17,6 % contre 12,6 % —
l'écart de densité est du **contenu** (12 entrées servies contre 4 dessinées), pas de la matière.
Une seule matière bouge, et de peu : la lueur derrière les chiffres des compteurs porte à 8 px au
lieu de 25 et ne remplit plus la gouttière entre les deux chiffres (F12) — les tuiles restent
« allumées », mais d'une lampe plus courte.

Deux choses changent ce que l'œil lit. **La carte de une a perdu son quatrième étage** : la puce
d'angle « ANGLE ACCIDENT » n'existe sur aucune des 9 cartes examinées, et la carte passe de 334 à
263 px — exactement les 71 px de la puce et de sa gouttière. La carte de une cesse d'être un objet
à quatre étages et devient un rang long ; c'est le trait d'identité (d) qui tombe. **Et hors
chrome** (les deux captures `013`), enseigne, compteurs, CTA et pied sont rendus à la moitié : le
titre n'est plus le héros, le sous-titre perd « CE MATIN » sans points de suite, le CTA devient un
liseré de 46 px. Sur cette image-là, l'ordre de lecture est inversé — la liste prend le premier
regard. Les trois harnais qui passent par le shell ne reproduisent rien de cela.

Les trois écarts de tête, par impact perçu : **F2** (puce d'angle absente — un étage de la carte
de une), **F1** (cadrage hors chrome à ½, sur les deux captures `013`), puis le plus visible des
mineurs, **F12** (la lueur des compteurs porte 3 fois moins loin). Tout le reste tient sous la
tolérance, et les 22 grandeurs du contrôle positif le disent.

---

## 3. Écarts

| # | partie (id) | classe | gravité | réf | jeu | delta | script | note |
|---|---|---|---|---|---|---|---|---|
| F2 | `P4.une.puce` — puce d'angle de la carte de une | **B** | MAJEUR | cadre y 1106..1152 (47 px) × x 117..377 (261 px), texte « ANGLE ACCIDENT » cap 14 px, bord (42,54,72) — **présent sur les 3 références** (125, 155, 170) | **0 puce sur 6 cartes de une distinctes** : les 4 de tête (vues dans 073 **et** 013a) + les 2 du bas de liste (131) | carte de une 334 px → 263 px (**−71 px**, soit exactement la puce + sa gouttière) | `m5 §1`, `m4` | Cause de classe : un étage de la carte n'est pas dessiné. **Le corps réel du dossier ne tranche pas** : `corps-reels/GET_news_feed.json` rend `beats: []` et date du 2026-09-22, trois mois avant la capture ; aucun des 10 corps du dossier ne contient la chaîne `angle`. Voir §6-1. |
| F1 | `P1/P2/P6/P7` — enseigne, compteurs, CTA et pied, **captures hors chrome 013 (1920 et 2400)** | **B** | MAJEUR | bandeau 183 px · cap du titre 44 px · sous-titre cap 20 px, 471 px de large, 5 mots · chiffre 38 px · libellé 14 px · CTA 94 px, libellé cap 23 px · pied cap 22 px | 76 px · 22 px · 10 px, **136 px, 3 mots** (« CE QUI SE DIT ») · 19 px · 8 px · 46 px, 11 px · **8 px** | **−58 %** · −50 % · −50 %, **−335 px, −2 mots** · −50 % · −43 % · −51 %, −52 % · −64 % | `m1`, `m2`, `m3`, `m5` | **Cause commune**, une seule : les cinq blocs à texte ajustable sont à ½ pendant que la liste reste à taille pleine. **Les 4 captures sous chrome sur 4** (073, 090, 130, 131, en 2400 **et** en 1920) rendent 184 / 45 / 21 / 38 / 14 / 93 / 23 / 22 — la référence. Un pied à 8 px de capitale n'est pas lisible : c'est ce qui tient la classe B sur cette image. Ce que je **n'ai pas** mesuré : qu'aucun chemin joueur ne monte l'écran hors chrome, et si les 2 mots manquants sont une troncature ou une autre chaîne (§6-2). |
| F12 | `P2.tuile.halo` — lueur cyan derrière les chiffres des compteurs | C | MINEUR | bloom large : dans la gouttière entre les deux chiffres, le fond monte de (17,28,37) à **(30,48,55)** au milieu des chiffres ; vers l'extérieur il porte à **~25 px** du glyphe (x 240 : (20,31,39), retour au plancher (10,14,22) à x 264) | rim serré : la gouttière reste au plancher **(14,15,24)** sur toute sa hauteur ; vers l'extérieur la lueur porte à **~8 px** (x 240 : (17,22,30), plancher (14,15,24) dès x 248) | portée ÷ 3 ; amplitude au pic **(+10,+17,+17)** en réf contre **(+3,+7,+6)** en jeu ; au plus fort de l'écart, dans la gouttière : **(+16,+33,+31)** | `m10` | Un effet calme là où la maquette éclaire. Visible **côte à côte** (les deux rangées de tuiles restent « allumées » séparément) ⇒ MINEUR, pas MAJEUR. Les chiffres eux-mêmes sont à l'identique (cap 38 px, encre (127,212,217)) : c'est le **support** de l'effet qui change, pas l'encre. |
| F11 | `P0.decor` — fond peint au-dessus du panneau | C | MINEUR | niveau moyen 13,84/255 ; écart-type intra-ligne 4,97 ; lignes 11,75..31,43 | 11,21/255 ; 2,38 ; 7,97..37,43 | −2,6/255 de niveau, **modelé divisé par 2,1** | `m6` | Le décor **est peint** (un aplat rendrait ~0) : l'écart ASSUMÉ « aplat au lieu du fond peint » du dossier du 08/10 est **périmé** — voir ASSUMÉ A3. Reste une matière plus sourde. |
| F4 | `P4.ascenseur` — ascenseur de liste | C | MINEUR (EN TROP) | aucun : les 4 entrées dessinées tiennent dans le puits | glissière x 1021..1024 (4 px), poignée 296 px, RGB (130,121,101) | partie en trop | `m8 §2` | Conséquence du contenu : 12 entrées servies contre 4 dessinées. Affordance honnête, consignée parce que la maquette ne la montre pas. |
| F5 | `P7.pied` — encre de la ligne de pied | C | MINEUR | (138,151,148), contraste 6,17:1 | (132,143,138), contraste 5,59:1 | (−6,−8,−10)/255 | `m5 §3`, `m8 §3` | Seuil de doctrine (≥ 4,5:1 petit texte) tenu des deux côtés. |
| F9 | `P4.une` — retrait du texte dans la carte | C | MINEUR | cartouche à **35 px** du montant intérieur de la carte ; réglet 846 px de large | **31 px** ; réglet 858 px | −4 px, soit **11,4 % de la valeur** (seuil 10 %) ; réglet +12 px | `m4` | Écart **sélectif** : le retrait intérieur change, la hauteur de rangée des compteurs (113 px) et la boîte de la plaque (bord haut à 24/25 px du cerne) non ⇒ un conteneur de carte différent, pas une marge globale. Juste au-dessus du plancher de bruit. |
| F10 | **hors rect ㊳** — HUD du shell (④) | C | hors gate | aucun filet d'or sous la rangée du HUD (0 ligne à ≥ 250 px d'or) ; aucune encre de contenu dans la marge gauche (les 323 px à x 0..19 sont le biseau du téléphone de la maquette) ; `ARGENT` et `JOUR 12` interlettrés | **filet** y 141..142 (2 px) × x 152..927 — 71,9 % de la largeur d'image — RGB (176,141,61) ; **volute** x 12..45, y 42..72 (106 px d'encre), à gauche de `10 000 €` qui commence à x 49 ; `ARGENT` / `JOUR 1` sans interlettrage | 2 parties en trop + perte d'interlettrage | `m9 §2` | Chrome du shell, hors du rect de ㊳ (doctrine « seul le chrome traverse »). Le filet ne traverse pas la valeur `ARGENT` (il court 44 px sous sa base). **À router vers le juge de ④**, pas comptabilisé dans les A/B/C de ㊳. |

### ASSUMÉ — vérifiés « rendus proprement »

| id | écart assumé (dossier) | ce que la capture montre |
|---|---|---|
| A1 | valeurs HUD et compteurs d'un compte neuf | `10 000 €` · `Froid / CHALEUR` · `JOUR 1` · `Aube` · `10 / 02 / 00` contre `24 850 €` · `Tiède` · `JOUR 12` · `Plein jour` · `01 / 03 / 00`. Aucun libellé de repli, aucun trou, aucun enum brut : les fraîcheurs affichées (`CE MATIN`, `LA SEMAINE PASSÉE`) appartiennent aux onze crans du témoin de vocabulaire (cadre 145). ✔ |
| A2 | bandeau « Lt. … attend vos ordres — trancher » | présent, lisible, hors du rect du panneau. ✔ |
| A3 | **décor de scène en aplat, sans halos ni cerne laiton** (dossier du 08/10) | **PÉRIMÉ sur ses deux parties mesurables** : (a) le décor **est peint** — écart-type intra-ligne 2,38/255 et lignes de 7,97 à 37,43 sur la bande au-dessus du panneau ; un aplat rendrait ~0 (`m6`) ; (b) le **cerne laiton** du panneau est là, 3 à 4 px, (242,201,106), sur tout le pourtour (`m1`). Reste la sourdeur du décor, consignée en **F11** (et non plus comme assumée) : un écart de
2,6/255 autour d'un niveau de 12/255, c'est-à-dire dans le noir — mesurable, pas vu sans
côte à côte. Les « halos » de l'entrée ne sont pas mesurés séparément : je n'ai pas d'homologue nommé dans la référence pour les isoler — voir §6. |

### ARBITRAGE

Aucun. Le dossier atteste (`fc-match` du 2026-10-08) que la maquette a rendu en **DejaVu Serif /
DejaVu Sans**, les familles qu'embarque le client : il n'y a **pas d'abri d'arbitrage de police**
ici, et les hauteurs de capitale sont donc pleinement comparables — elles le sont, et elles
concordent (lignes 3, 6, 7, 8, 12, 14, 15, 16 du contrôle positif).

*(Le `mandat.md` pré-rempli du 2026-09-23 annonce `Georgia → Noto Serif` ; il est contredit par le
`dossier.md` du 2026-10-08, qui a mesuré. J'applique la mesure.)*

---

## 5. Autres résolutions

| capture | verdict |
|---|---|
| `073-...-1080x2400` (sous chrome) | **tient** — capture principale de ce rapport. |
| `090-m1-le-journal-la-rue-1080x2400`, `130-e01-journal-nominal-1080x2400` | **tiennent** — la même image que 073 **partout sauf la bande y 216..288** (bandeau d'exception du shell, hors du rect du panneau) : 0 point différent ailleurs, sur 648 000 échantillonnés (`m9 §4`). |
| `090-...-1080x1920`, `130-...-1080x1920`, `131-...-1080x1920` | **tiennent** — panneau 1043×1222, bandeau 182 px, CTA 92 px, pied 72 px sous le CTA. **CTA et ligne de pied visibles sans défiler** aux deux résolutions. **0 pixel clair hors du rect du panneau** à la hauteur du panneau (`m8 §1`) : rien hors cadre, rien qui déborde de son parent. Le reflux se fait dans le puits seul : 2 cartes visibles au lieu de 3-4, ordre de lecture conservé. |
| `131-e01-journal-bas-1080x2400` | **tient** — montre le bas de la liste : les deux rangs « dans la rue », dont le premier en état `.actif` (cerne or + barre de gauche + pastille or), homologue exact du rang `.actif` de la référence. |
| `013-screen-c1-1080x2400` et `...-1080x1920` (hors chrome) | **ne tiennent pas** — écart **F1**, identique aux deux résolutions (bandeau 76 px, CTA 46 px, sous-titre tronqué). L'écart n'est donc pas propre à une résolution : il est propre au **cadrage hors chrome**. |

Une carte est coupée net au bord bas du puits en 073, 131 et 013 (bord de défilement). La
référence ne coupe pas, mais elle n'a que 4 entrées pour 12 : c'est l'affordance normale d'une
liste qui défile, **non comptée en écart**.

---

## 6. Ce que je n'ai pas pu vérifier

1. **Si le back sert un `angle` pour ce compte.** C'est ce qui décide si **F2** est un étage non
   dessiné (défaut de forme) ou une donnée absente (ASSUMÉ). **J'ai cherché**, dans le seul endroit
   du dossier qui pouvait répondre : `screen_c1/corps-reels/` (10 corps réels, pas un rapport de
   juge). `GET_news_feed.json` rend `payload.data.beats: []` — **la liste est vide** — et date du
   `2026-09-22`, trois mois avant la capture ; `GET_news_beats_beatId.json` dit « aucune instance
   sur le compte de démo » ; la chaîne `angle` n'apparaît dans aucun des 10 fichiers, ce qui ne
   prouve rien sur un flux peuplé. **Le dossier ne tranche pas.** F2 reste donc classé sur ce que
   l'image montre : 6 cartes de une distinctes, 0 puce, contre 3 références sur 3 qui en portent
   une. Ce qui trancherait : un corps de `GET /v1/news/feed` **non vide**, pris au SHA de la passe.
   (Le même dossier confirme en revanche le vocabulaire : les entrées de `GET_ambient_feed.json`
   portent bien un `recency_band` — `fresh` — c'est-à-dire la bande du témoin cadre 145.)
2. **Pourquoi les cinq blocs de F1 sont à ½ hors chrome, et si un joueur peut le voir.** Deux
   variables séparent `013` de `073` — la présence du chrome **et** le moment de la capture — et
   deux images qui diffèrent par plus d'une variable ne départagent rien. Je **n'ai pas** établi
   qu'aucun chemin joueur ne monte l'écran hors chrome : j'ai seulement compté que **4 captures
   sous chrome sur 4** ne reproduisent pas l'écart. Ce qui trancherait : une capture `013` prise
   après une reconstruction de mise en page forcée, ou la même capture hors chrome à une troisième
   hauteur.
3. **Si « CE QUI SE DIT » est une troncature.** L'encre est la même (185,173,146), la cap est à
   10 px contre 20, et il n'y a **pas de glyphe de points de suite** — mais 3 mots au lieu de 5
   peut aussi être une **autre chaîne** (une part « moment de la journée » que le shell fournirait).
   Je ne peux pas lire une clé i18n dans une image. Ce qui trancherait : la valeur servie pour le
   sous-titre de la plaque dans les deux montages.
4. **L'animation.** Le mandat de juge en vigueur dit que l'animation est **voulue** sur les écrans
   neufs et qu'un pixel qui bouge n'est pas un écart (ruling user du soir du 2026-08-27) ; le
   `dossier.md` de cet écran porte encore la version **périmée** (« AUCUNE sur un nouvel écran…
   le juge exige 0 pixel différent »). J'applique le mandat. Je n'ai **pas** pu juger où tombe
   l'image figée : la passe du 22/12 ne fournit **aucune paire T / T+1 s** pour `screen_c1` (elle en
   fournit une pour ㉔, `004-screen-b3-reputation-t1s`). J'ai seulement pu écarter un balayage figé
   qui couperait du texte : **0 pixel bleuté** sur la ligne la plus bleutée du puits de 073, de 131
   et de 013a, contre **35 sur 485 points** dans la référence (frange d'anti-crénelage des sérifs) —
   `m9 §3`. Ce qui trancherait : deux captures de `screen_c1` au même état à T et T+1 s.
5. **Les états non capturés.** « en cours » reste à `00` ; aucune capture ne montre un élément de
   cette colonne, ni l'état après le geste « Y PRÊTER ATTENTION » (cadres 155-158 de la maquette :
   la phrase de pied devient « On vous a vu. La rue s'en souviendra. »), ni l'état vide (cadres
   128-129). Ce qui trancherait : une planche par état, comme pour ㊴.
6. **Le rang à pastille grise.** La référence 125 montre une 3ᵉ entrée « rassie » à pastille grise
   (`Une rumeur de comptoir — HIER`) ; les deux rangs de `131` ont une pastille **or**. Les deux
   sont cohérents avec leurs fraîcheurs respectives, mais je n'ai **pas d'homologue gris** en jeu :
   je ne peux pas attester que l'état « rassi » a un dessin. Ce qui trancherait : une planche avec
   une entrée `fading` ou `lingering` dans la rue.
7. **La colonne `DÉJÀ APPLIQUÉ | NOUVEAU`** imposée par `dossier.md` : elle suppose la lecture des
   rapports de juges précédents, que le mandat m'interdit. Non remplie, pas devinée.
8. **Les « halos » de l'écart assumé A3.** Le dossier les nomme sans les situer, et je n'ai pas
   d'homologue nommé dans la référence pour les isoler du décor peint. Ce qui trancherait : la règle
   CSS du halo dans `ecrans-brennar-6.html`, ou un rendu de la référence halos coupés.
9. **Le `dossier.md` est en retard sur ce qu'il décrit.** Il annonce « 05 à la une, 00 dans la rue »
   et une référence à `01/04/03` ; la référence du dossier montre `01 / 03 / 00` et la capture
   `10 / 02 / 00`. J'ai mesuré sur les images, jamais sur ses coordonnées.

---

## Annexes

### 1. Inventaire de la référence (cadre 125) — fiches

| id | catégorie | parent | bbox px (x0,y0,x1,y1) | % largeur panneau | forme / remplissage | texte |
|---|---|---|---|---|---|---|
| `P0.hud` | chrome | écran | (0,0,1080,452) | — | bande peinte, toits en silhouette ; niveau moyen 13,84/255 | `ARGENT 24 850 €` · `Tiède/CHALEUR` · `JOUR 12 / Plein jour` |
| `P.panneau` | panneau | écran | (21,457,1058,2071) | 100 % | rect arrondi, cerne or 3 px (242,201,107), fond (12,18,28) | — |
| `P1.plaque` | plaque | `P.panneau` | (50,481,1029,646) | 94,5 % | rect, bord (42,54,72) 3 px, réglet laiton 7 px en bas ; bord haut à 24 px du cerne (jeu : 25 px) | — |
| `P1.titre` | titre | `P1.plaque` | (307,514,761,572) | 43,8 % | sérif, or (242,201,107), interlettré | « Le journal », cap **44 px**, centre x 534,0 |
| `P1.sous` | texte | `P1.plaque` | (300,589,770,608) | 45,3 % | sans, (185,173,146), interlettré, capitales | « CE QUI SE DIT CE MATIN », cap **20 px** |
| `P2.tuiles` | rangée | `P.panneau` | (50,679,1029,792) | 94,5 % | 3 tuiles, bord (42,54,72) 3 px, fond **(10,14,22) loin des chiffres**, **(30,48,55) dans leur lueur** (`m10`) | — |
| `P2.chiffre` | indicateur | `P2.tuiles` | y 702..739 | — | cyan (127,212,217) | `01` `03` `00`, cap **38 px** |
| `P2.libelle` | texte | `P2.tuiles` | y 761..774 | — | (138,151,156), capitales | `À LA UNE` `DANS LA RUE` `EN COURS`, cap **14 px** |
| `P4.puits` | puits | `P.panneau` | (50,825,1029,1869) | 94,5 % | fond **(13,15,16)** — plus éteint que ses cartes | — |
| `P4.une` | carte | `P4.puits` | (82,854,997,1187) | 88,2 % | bord (42,54,72), fond (17,24,35), **hauteur 334 px** | — |
| `P4.une.cartouche` | texte | `P4.une` | (119,886,958,905) | — | or (242,201,107), capitales interlettrées | « LE CLAIRON DE BRENNAR » / « CE MATIN », cap **20 px** |
| `P4.une.reglet` | séparateur | `P4.une` | (117,926,962,928) | 81,5 % | 3 px, or | — |
| `P4.une.titre` | titre | `P4.une` | (119,959,934,1040) | — | sérif crème (234,224,200), 2 lignes, interligne 49 px | cap **31/33 px** |
| `P4.une.district` | texte | `P4.une` | y 1070..1092 | — | (115,127,141), contraste 4,37:1 | « Dépôt-Est » |
| **`P4.une.puce`** | badge | `P4.une` | **(117,1106,377,1152)** | **25,2 %** | rect, bord (42,54,72), **47 px de haut** | **« ANGLE ACCIDENT », cap 14 px, (185,173,146)** |
| `P5.rang[0]` | rangée | `P4.puits` | (82,1203,997,1310) | 88,2 % | **état .actif** : cerne or + barre de gauche ; haut **108 px** | « Un tramway en panne » cap 21 px · « La Lisière » · `CE MATIN` cap 14 px |
| `P5.rang[1..2]` | rangée | `P4.puits` | (82,1322,997,1429) / (82,1441,997,1549) | 88,2 % | bord (42,54,72) ; haut **108 px** ; pastille 18 px (or, puis **grise** au rang rassi) | « Une livraison en retard » · « Une rumeur de comptoir » / `HIER` |
| `P4.vide` | fond | `P4.puits` | y 1550..1866 | — | 317 px de puits vide (4 entrées seulement) | — |
| `P6.cta` | bouton | `P.panneau` | (50,1902,1029,1995) | 94,5 % | bord or, fond (22,25,27), **980×94** | « Y PRÊTER ATTENTION », cap **23 px**, or, contraste 11,22:1 |
| `P7.pied` | texte | `P.panneau` | (104,2020,974,2041) | 83,9 % | (138,151,148), « assister » en or | cap **22 px**, contraste 6,17:1 |

**Couche globale (rect du panneau).** Palette : (17,24,35) 25,2 % · (22,28,33) 16,7 % ·
(13,16,20) 15,3 % · (9,12,15) 13,4 % · (16,21,28) 9,9 % · (90,88,74) 8,6 %. Luminance moyenne
0,0294. Densité d'encre 12,65 %. Rythme vertical (sous le cerne haut) : réglet 183 · puits 368 ·
1ʳᵉ carte 397 · 1ᵉʳ rang 746 · CTA 1445 · pied 1563 · cerne bas 1614.

### 2. Inventaire de la capture (073, sous chrome) — ce qui diffère de l'annexe 1

Toutes les fiches de l'annexe 1 ont un homologue **dans la tolérance**, aux lignes 1 à 18 du
contrôle positif près, **sauf** :

- `P4.une.puce` — **absente** (fiche sans contrepartie : voir F2).
- `P4.ascenseur` — **en trop** : glissière x 1021..1024 (4 px), poignée 296 px, RGB (130,121,101),
  fiche sans contrepartie dans la maquette (F4).
- `P2.tuile.halo` — lueur présente mais **3 fois plus courte** : plancher (14,15,24) atteint dès
  8 px du glyphe, et la gouttière entre les deux chiffres reste au plancher (F12).
- `P4.une` — hauteur 263 px (contre 334), conséquence directe de la puce absente.
- `P4.vide` — **sans objet** : le puits est plein (12 entrées servies contre 4 dessinées) ; la
  dernière carte visible est coupée au bord du puits (défilement).
- `P0.hud` — filet pleine largeur + volute, et interlettrage perdu sur `ARGENT` / `JOUR 1` (F10,
  hors rect).

**Couche globale (rect du panneau).** Palette : (13,22,34) 29,1 % · (13,19,28) 17,1 % ·
(21,27,35) 15,7 % · (10,13,19) 13,4 % · (107,103,85) 10,4 % · (20,22,28) 9,0 %. Luminance moyenne
0,0413. Densité d'encre 17,64 % (contenu). Rythme vertical : réglet 184 · puits 370 · 1ʳᵉ carte
398 · CTA 1438 · pied 1553 · cerne bas 1602.

### 3. Correspondance des repères

| | référence | capture sous chrome 2400 | capture sous chrome 1920 | capture hors chrome 2400 / 1920 |
|---|---|---|---|---|
| largeur image | 1080 px = 300 CSS | 1080 px = 300 CSS | idem | idem |
| facteur | ×3,6 | ×3,6 | ×3,6 | ×3,6 |
| rapport X capture ÷ référence | — | **1,000 — NORMAL** | 1,000 | 1,000 |
| cerne haut du panneau (origine Y) | y **457** | y **526** (offset **+69**) | y **426** (offset **−31**) | y 526 / y 426 |
| cerne bas | y 2071 | y 2128 | y 1648 | y 2377 / 1897 |
| hauteur du panneau | 1614 px | 1602 px | 1222 px | 1851 / 1471 px |

La normalisation **ne couvre pas** les rapports **internes** : un bandeau à 76 px pour un panneau
de 1851 px (4,1 %) contre 183 px pour 1614 px (11,3 %) reste un défaut réel après normalisation.
Toute mesure verticale du §3 est donnée **sous le cerne haut**, jamais en px absolus d'image.

### 4. Scripts

Tous dans `mesures/`, chacun imprime la taille des images qu'il ouvre, chacun porte son contrôle
positif (et négatif quand l'enjeu le mérite). Sortie collée dans le `.out` de même nom.

| script | ce qu'il mesure | contrôle positif | contrôle négatif |
|---|---|---|---|
| `outils.py` | prédicats de couleur, profils de lignes/colonnes, médiane de fenêtre, contraste WCAG | — | — |
| `m1-reperes.py` | cerne du panneau, réglet laiton, bornes du CTA, sur 6 images | largeur et centre x du panneau | bandeau réf↔013 : **−107 px** (l'instrument rend **0** sur réf↔073) |
| `m2-bandeau-titre.py` | cap du « L », largeur de ligne, encre, sous-titre | largeur du glyphe « L » (38 px) | largeur du sous-titre (−335 px hors chrome) |
| `m3-compteurs.py` | tuiles, chiffres cyan, libellés, fonds | couleur du bord de tuile (token) | cap du chiffre (−19 px hors chrome) |
| `m4-puits-et-cartes.py` | puits, cartes, cartouche, réglet, lignes de titre | encre du cartouche en or | hauteur de la 1ʳᵉ carte |
| `m5-puce-angle-rangs-cta.py` | **puce d'angle**, rangs `.actif`/normal, CTA, pied | hauteur du rang non actif | présence de la puce |
| `m6-couche-globale.py` | palette quantifiée, luminance, densité, **décor** | part du fond dominant | écart-type intra-ligne du décor (un aplat rendrait ~0) |
| `m7-aplats.py` | fonds panneau / puits / carte / rang / CTA | fond du panneau (12,18,28) | écart carte↔puits |
| `m8-resolutions-contrastes.py` | 1920 sous chrome, débord hors rect, ascenseur, contrastes de doctrine | contraste du titre or | contraste du district (le plus bas de l'écran) |
| `m10-halo-compteurs.py` | lueur derrière les chiffres : profil horizontal hors glyphes + profil vertical dans la gouttière | fond du panneau hors tuile (12,18,28) des deux côtés | fond au plus près des chiffres contre coin de tuile |
| `m9-plaque-hud-balayage.py` | boîte de la plaque-titre, filet et volute du HUD, recherche d'un balayage figé, **diff 073 ↔ 090 ↔ 130** | boîte de la plaque (980 vs 988 px, bord haut à 24 vs 25 px du cerne) | le filet du HUD (absent de la maquette, présent en jeu) |

Deux corrections d'instrument, consignées parce qu'elles ont failli produire de faux écarts :
(a) `m1` partait des bandes horizontales d'or et prenait le **bandeau d'exception du shell**, lui
aussi en or, pour le cerne haut du panneau — il part désormais des **montants** verticaux ;
(b) `m2` échantillonnait la couleur du titre par la médiane d'une fenêtre, qui rend le **fond** sur
un trait fin de sérif — il prend désormais la médiane des seuls pixels d'encre ;
(c) `m3` imprimait un « fond de tuile » **pris 20 px au-dessus du bord haut de la tuile** : c'était
le fond du panneau. Sa sortie le dit maintenant, et l'intérieur de la tuile est mesuré par `m10` —
c'est cette correction qui a fait apparaître **F12** ;
(d) `m4` imprimait un interligne de 72 px qui comptait le cartouche en or comme première ligne ; il
imprime désormais l'interligne des deux lignes de **corps** (49 px en référence, 48 en jeu).
