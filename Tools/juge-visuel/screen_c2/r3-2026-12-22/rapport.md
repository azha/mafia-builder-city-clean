# Juge visuel ⊥ — ㊵ La filière (`screen_c2`) — r3 — 2026-12-23

Juge à contexte vierge. Je n'ai lu ni `Assets/Scripts`, ni les notes d'implémentation, ni
`r1-2026-09-06/`, ni `r-2026-12-22/`, ni `r2-2026-12-22/`, ni `r-groupe-2026-10-07/`.
Aucun Unity ouvert.
**Attestation à charge — trois choses que j'ai faites et qu'il faut savoir** :
① j'ai lancé `git log --oneline -3` **dans le dépôt de l'atelier** (`atelier3d-mafia`) en
cherchant l'outil de rendu ; il a imprimé trois sujets de commit — ㊴ le dossier, ㉚ la chaîne
(×2) — **aucun ne concerne ㊵**, et je n'ai lu aucun diff ni touché à l'historique du dépôt
client. ② `Tools/rendre-tel.py` écrit puis efface un fichier temporaire
`.tmp-rendre-tel-<N>.html` **dans le dossier de l'atelier** : je l'ai donc fait écrire deux
fois hors de mon dossier de sortie (cadres 140 et 137), sans rien y laisser. ③ **une autre
session travaille en même temps dans R** : trois fichiers suivis d'`Assets/Tests/PlayMode/`
portent un horodatage pris pendant ma session. Ils ne sont pas de moi — je n'ai ouvert aucun
fichier d'`Assets` — mais je ne les dis pas antérieurs pour autant.

**Référence** : `~/project/atelier3d-mafia/ecrans-brennar-6.html` **cadre 140** (index 0-based),
rendu par moi à ×3,6 → 1080×2102 (`Tools/rendre-tel.py`).
**Captures** : `Tools/juge-visuel/recapture-2026-12-23/E10_Filire_1080x2400.png` et `_1080x1920.png`.
**État** : planque donnée, aucune filière montée.
**Hors périmètre (non mesuré, non compté)** : bandeau HUD et dock — volutes, filet, losange,
dock vide. Je n'assère rien à leur sujet. La **bande de décor entre les deux**, elle, est dans
le périmètre et je l'ai mesurée (m14).

---

## Verdict : **APPROUVÉ**

Aucun écart A/B. Le panneau du jeu est, à la mesure, le cadre 140 : mêmes boîtes aux mêmes
places à 0,11 % de la largeur du panneau près, **neuf aplats sur neuf dans la tolérance de
6/255**, mêmes largeurs de texte, même dégradé de fond. Les trois seuls écarts qu'un joueur
verrait sont les trois ASSUMÉS du mandat, et chacun est rendu proprement. Six écarts de classe
**C** (pixel ou nuance) sont consignés sans correctif.

> **Ce rapport a été corrigé deux fois après relecture.** Cinq erreurs de mes premières passes
> sont rectifiées ici et signalées en clair :
> (a) les fonds du `.pann` et du `.cta6` étaient échantillonnés **à cheval sur la gouttière** en
> référence et **dans la boîte** en jeu — deux témoins différents, d'où un faux « ÉCART 12/255 » ;
> (b) la **plaque creusée** de la fenêtre de compteur n'avait **jamais** été échantillonnée
> (m10 passait au-dessus, m12 ne lisait que le canal B au pas de 2 px) — elle l'est maintenant
> en **luminance au pas de 1 px**, et sa classe est décidée sur un regard à l'**échelle native**
> de chaque image SÉPARÉMENT, pas sur un agrandissement ;
> (c) un finding « 00 plus haut de 2 px » était un artefact du découpage automatique de m7 : il
> est **retiré** ;
> (d) m13 balayait toute la largeur du panneau, si bien que les **filets verticaux des fenêtres**
> comptaient comme encre sous le seuil 35 — ses deux premières lignes de contrôle ne mesuraient
> pas ce qu'elles annonçaient ;
> (e) le contrôle positif de m9 (« les bandes de texte calées en haut sortent muettes ») est
> **faux dans sa propre sortie** (13-24 %) : il est retiré, et la portée de m9 est restreinte
> aux bandes SANS encre.

---

## Contrôle positif — ce que l'instrument trouve ÉGAL

L'instrument est d'abord validé sur lui-même : **mon rendu local du cadre 137 est bit-à-bit
identique à la référence commitée** `screen_c2/reference-1080x2102.png` —
2 270 160 / 2 270 160 pixels strictement égaux, `bbox` des différences = `None` (m1).
Mon rendu du cadre 140 est donc le rendu de l'atelier, pas une approximation.

Unité de toutes les mesures : **% de la largeur du cerne d'or du panneau** (RÉF 1038 px,
JEU 1044 px — l'écart d'unité lui-même est de 0,58 %).

| # | grandeur | réf | jeu | script |
|---|---|---|---|---|
| 1 | largeur du cerne | 1038 px | 1044 px (+0,58 %) | m1 |
| 2 | filet haut de l'enseigne | 2,79 % de W | 2,78 % | m2 |
| 3 | règle d'or sous l'enseigne | 18,11 % | 18,01 % | m2 |
| 4 | haut / bas de la rangée de compteurs | 21,87 % / 32,56 % | 21,84 % / 32,57 % | m2 |
| 5 | haut de la boîte `.elast` | 35,93 % | 35,92 % | m2 |
| 6 | les **6 filets latéraux** des 3 fenêtres | 2,79 / 32,56 / 34,97 / 64,74 / 67,15 / 96,92 % | 2,68 / 32,57 / 34,96 / 64,75 / 67,15 / 96,93 % — **écart max 0,11 % de W (1,1 px)** | m3 |
| 7 | **largeur** des 3 fenêtres / **gouttières** (CSS `gap:6px` = 21,6 px) | 30,06 % ×3 / 22 px ×2 | 30,17 · 30,08 · 30,17 % / 22 px ×2 | m3 |
| 8 | les 3 repères **centraux** (le creux entre les deux zéros) | 17,34 / 49,52 / 81,70 % | 17,43 / 49,62 / 81,80 % | m3 |
| 9 | hauteur de la boîte du CTA | 8,86 % | 8,81 % | m2 |
| 10 | gouttière `.elast` → `.pann` / `.pann` → CTA | 3,47 % / 3,37 % | 3,45 % / 3,45 % | m2 |
| 11 | « La filière » — hauteur de capitale / largeur d'encre | 48 px / 39,98 % | 47 px / 39,66 % | m7 |
| 12 | « VOUS N'EN AVEZ PAS ENCORE » — hauteur / largeur | 18 px / 55,39 % | 18 px / 55,46 % | m7 |
| 13 | **« 00 » — hauteur d'encre, balayée du seuil 35 au seuil 110** (fenêtre restreinte à l'intérieur du compteur) | 39 · 39 · 39 · 39 · 38 px | 39 · 38 · 38 · 38 · 38 px — **Δ de 0 à −1 px** | **m13** |
| 14 | « 00 » — largeur d'encre des 3 fenêtres | 71,00 % | 70,98 % | m7, m13 |
| 15 | « ÉTAPES / PROPRES / ÉCARTS » (sans `text-shadow`) — hauteur aux seuils 20 à 70 / largeur | 19 · 19 · 19 · 18 · 18 px / 73,60 % | 19 · 18 · 18 · 18 · 18 px / 73,66 % | m13, m7 |
| 16 | italiques `.rien` — largeurs l.1 / l.2, interligne | 33,62 % / 42,29 %, 42 px | 33,05 % / 42,15 %, 42 px | m7 |
| 17 | « PAR OÙ ÇA COMMENCE » — largeur | 31,12 % | 31,03 % | m7 |
| 18 | « Injecter, puis accrocher une étape » — largeur / hauteur d'encre | 85,74 % / 46 px | 85,63 % / 47 px | m7 |
| 19 | `.pann small` : la ligne de **74 signes** | 83,14 % de W (réf l.2) | 83,14 % de W (jeu l.1) — **identique au centième** | m7 |
| 20 | cerne — encre | `#b08d3e` | `#b08d3e`, Δ (0,0,0) | m4 |
| 21 | **les 9 aplats, chacun pris DANS sa propre boîte** (enseigne, `.fen` ×2, `.elast` ×2, `.pann`, `.cta6`, cerne, pied) | — | **9 / 9 ÉGAL**, écart max **3/255** ; le `.cta6` de la réf sort au **token CSS exact `#16191b`** | **m4** |
| 22 | **cœur de la plaque creusée** de la fenêtre (jamais échantillonné avant) | `#0a0e16` = **le token CSS exact** ; palier de luminance **13,73** | `#0d0d16` (Δ 3, −1, 0) ; palier **13,65** — Δ **0,08 de luminance** | **m12, m15** |
| 23 | **plaque creusée** — dénivelé du bord (filet exclu) et étendue de la rampe | 39,6 de luminance du filet au palier, rampe de ~32 px | 38,5, rampe de ~26 px | **m15** |
| 24 | **disque de halo derrière les chiffres** — dénivelé et douceur (plus grande marche sur 1 px) | dénivelé **10,9** de luminance, marche max **0,7** | dénivelé **11,8**, marche max **0,9** — lisse des deux côtés | **m15** |
| 25 | dégradé du panneau, 11 sondes de 0 à 100 % de sa hauteur | — | **écart max 4/255 par canal**, les 11 ÉGAL | m8 |
| 26 | les 8 contrastes texte/fond, **sur les fonds corrigés** | 4,99 → 13,94:1 | 5,05 → 13,85:1, **tous au-dessus du seuil**, écart max 0,22 | m8 |
| 27 | luminance moyenne du panneau | 25,33 /255 | 24,99 /255 | m11 |
| 28 | part d'or clair / d'or / de cyan (moitié haute) | 1,85 / 3,84 / 1,49 % | 1,90 / 3,92 / 1,47 % | m11 |
| 29 | bande de décor — **structure** (écart-type de luminance) | 8,49 ; 15,5 % de pixels structurés | 7,74 ; 15,0 % — **du décor peint des deux côtés**, pas un aplat | **m14** |

**Contrôles négatifs** (un instrument qui ne discrimine pas ne mesure pas) — ceux qui ont
discriminé : les trois H/W de cerne diffèrent (1,5674 / 1,5441 / 1,1810) ; `.fen` et `.pann` sont
séparés dans la même image (`#0c131b` vs `#0f151f`) ; `.elast`, **sans plaque**, tombe du filet au
fond en **une seule marche** (−42,9 / −39,1 de luminance) là où `.fen` descend en rampe sur
26-32 px ; `.elast`, en aplat, sort à écart-type 0,00-1,26 là où la bande de décor sort à
7,7-8,5 ; m4 **ASSERTE** que chaque fenêtre d'échantillonnage tombe dans sa boîte, et s'arrête
sinon.
**Contrôles RETIRÉS parce qu'ils ne tenaient pas** : (i) celui de m9 — sa propre sortie donne les
bandes de texte calées en haut à 13-24 %, pas « quasi muettes » ; (ii) la 1ʳᵉ version de celui de
m13, où les filets verticaux des fenêtres comptaient comme encre sous le seuil 35 et rendaient
toute hauteur égale à la hauteur de la bande. Le contrôle de m13 **corrigé**, lui, tient : du
seuil 20 au seuil 70 le libellé sans `text-shadow` ne bouge que de 1 px (19 → 18), tandis que le
« 00 », qui en porte un, passe de 47 à 38 px en jeu.

---

## 0. L'écran, tel que la maquette le dit

**But.** Un joueur vient ici voir *où en est chaque étape de la filière de blanchiment* et y
faire passer l'argent de la planque. Dans l'état jugé — planque donnée, rien de monté — l'écran
n'a rien à montrer : son but bascule de « rendre compte » à **« dire quoi faire en premier »**.

**Ordre de lecture.** (1) **« La filière »** en or sérif, la seule encre chaude et large de la
moitié haute, posée dans une plaque bordée d'une règle d'or de 2 px ; (2) la **rangée de trois
compteurs** — trois chiffres cyan lumineux, la seule autre couleur saturée de l'écran, qui
annoncent d'un coup `00 / 00 / 00` ; (3) la grande **boîte vide** noire, dont le silence est
l'information, avec deux lignes italiques au centre ; (4) le **pavé de départ** en bas
(« PAR OÙ ÇA COMMENCE » + un titre sérif crème) ; (5) le **geste**, une pilule bordée d'or.

**Zones.** cerne (le cadre d'or du panneau) · enseigne (titre + sous-titre + règle) ·
compteurs (3 fenêtres) · élastique (la boîte qui prend toute la place restante) ·
pavé d'amorce · pied (geste).

**Traits d'identité (5).** ① le cerne d'or `#b08d3e` qui enferme tout le panneau ;
② le couple **or chaud en haut / cyan froid dans les compteurs**, sur un fond qui tiédit vers le
haut (radial or à 22 % de hauteur) et refroidit vers le bas ; ③ les **chiffres à deux positions**
(`00`, jamais `0`) dans trois fenêtres de largeur égale, chacune **creusée** par un voile
intérieur cyan ; ④ la **grande boîte vide**, qui occupe ~48 % de la hauteur du panneau et ne
porte que deux lignes italiques centrées ; ⑤ le **geste unique** au pied, bordé d'or,
pleine largeur.

---

## 4. Lecture globale — l'écran en jeu se lit-il comme la maquette ?

Oui, et sans réserve. Le but se lit immédiatement : rien n'est monté, voici par où commencer.
L'ordre de lecture est intact — le titre d'or arrive en premier (seule encre chaude et large,
contraste 12,00:1 sur son fond), les trois `00` cyan en deuxième (10,91:1), la boîte vide en
troisième, le pavé d'amorce en quatrième, le geste bordé d'or en dernier. Les cinq traits
d'identité sont tous présents et mesurés : le cerne au même `#b08d3e` exact ; le gradient
chaud→froid du fond reproduit à 4/255 près sur onze sondes ; les trois fenêtres à la largeur
(30,1 % de W), aux gouttières (22 px) et à la **plaque creusée** de la maquette — même cœur
(`#0a0e16` contre `#0d0d16`, palier de luminance 13,73 contre 13,65) et même disque de halo
derrière les chiffres (dénivelé 10,9 contre 11,8) ; la boîte vide qui
prend 72 % de la largeur du panneau en hauteur contre 76 % en maquette ; le geste unique, pleine
largeur, à la même hauteur de boîte (8,81 % contre 8,86 %).

Les couches globales se superposent : luminance moyenne 24,99 contre 25,33 /255 ; parts d'or
clair, d'or et de cyan à 0,08 point près dans la moitié haute ; densité d'encre 8,08 % contre
7,73 %. Le rythme vertical du haut du panneau est calé à **1 px** sur cinq frontières
successives. La bande de décor qui précède le panneau porte, dans les deux images, de vraies
silhouettes peintes (écart-type de luminance 8,49 contre 7,74, pour 0,0-1,3 sur un aplat témoin).

Les trois écarts de tête sont les **trois ASSUMÉS du mandat**, dans cet ordre d'impact perçu :
le mot du geste (**BLANCHIR** pour INJECTER), la **note** ajoutée sous le geste, et la
disparition du **« à l'arrivée » en or** dans le pavé — ce dernier emportant un reflux de 3 à
2 lignes et un pavé plus court d'exactement une ligne. Aucun des trois ne touche le but, l'ordre
de lecture ni un trait d'identité ; tous trois sont rendus proprement (ni trou, ni libellé de
repli, ni texte coupé). **Aucun écart A/B.**

---

## 3. Écarts

Format imposé par `dossier.md` : un finding par ligne.

| id | gravité | A/B/C | critère | écart | mesure | ce que je n'ai pas pu vérifier |
|---|---|---|---|---|---|---|
| `F1` | ASSUMÉ | — | DÉJÀ APPLIQUÉ | **« à l'arrivée » en or absent** du `.pann small` | réf : `.pann small` l.1 porte une encre médiane `#f2c96b` (le `<u>` d'or) ; jeu : `#b9ad92` uni, aucune encre d'or dans le pavé. Conséquence mesurée : 3 lignes → 2, `.pann` plus court de 32 px = 3,21 % de W, soit **exactement une ligne** (`6,6 px/1,4` CSS × 3,6 = 33,3 px). **Rendu proprement** : texte complet, pas de coupe, bord gauche au même 6,6 % de W, et la ligne de 74 signes mesure **83,14 % de W des deux côtés** — mêmes métriques de glyphe. (m7) | — |
| `F2` | ASSUMÉ | — | DÉJÀ APPLIQUÉ | **« BLANCHIR » au lieu de « INJECTER »** | 8 signes des deux côtés ; hauteur de capitale 24 px (réf) / 23 px (jeu) ; largeur d'encre 17,15 % / 18,77 % de W (lettres différentes) ; encre `#f2c96b` / `#f2c96a` ; centré à 49,86 % / 50,05 % ; boîte du CTA 8,86 % / 8,81 % de W ; fond de la boîte `#16191b` (le token CSS exact) / `#16161c`, Δ (0, −3, 1) ; filet d'or `#b08d3e` identique ; contraste 11,22:1 / 11,44:1. **Rendu proprement**, ni coupé ni éteint. (m7, m2, m4, m8) | l'état pressé / désactivé du geste |
| `F3` | ASSUMÉ | — | DÉJÀ APPLIQUÉ | **note `.note6` sous le geste** (« l'argent passe de la planque à la filière ») | absente du cadre 140, présente en jeu. Encre `#8a979c` = **le token CSS exact** ; hauteur d'encre 23 px = `6,4 px` CSS × 3,6 ; centrée à **50,00 %** de W ; contraste 5,87:1 (seuil 4,5:1) ; rythme : 81 px du bas du CTA au bas du cerne contre **82,7 px prédits par la CSS** (`margin-top 5` + ligne `8,96` + `pied` bas `14` − inset du cerne `5`, ×3,6). **Rendu proprement.** (m7, m2, m8) | — |
| `F4` | MINEUR | **C** | NOUVEAU | **titre et sous-titre décalés vers la droite** d'une demi-chasse de tracking | « La filière » : centre d'encre à 49,33 % de W en réf (boîte centrée à 49,86 %) contre 49,95 % en jeu (boîte à 49,81 %) ⇒ **+0,62 % de W = +6,5 px**. Sous-titre : +0,44 % = +4,6 px. Les deux lignes à `letter-spacing` sont décalées, **dans le même sens** : classe de cause = l'espace de chasse *terminal* du tracking, compté par le navigateur et rogné en jeu. (m7) | — |
| `F5` | MINEUR | **C** | NOUVEAU | **bord de la plaque creusée du `.fen` : rampe en 3 TERRASSES au lieu d'une rampe lisse** | **La matière est la même des deux côtés** — et c'est ce qui décide la classe. Regard à l'**échelle native, chaque image seule, sans resize** (`fen_jeu_natif.png` / `fen_ref_natif.png`, 1015×130 chacun) : la maquette **comme** le jeu montrent une plaque sombre à coins arrondis et un disque plus clair derrière les chiffres. Mesuré en **luminance au pas de 1 px** : même palier de plaque (**13,73** réf / **13,65** jeu), même dénivelé du bord (39,6 / 38,5), rampe de 32 px contre 26 px, et le **disque** est lisse des deux côtés (dénivelé 10,9 / 11,8 ; plus grande marche sur 1 px 0,7 / 0,9). Le seul écart est la **douceur du bord de la plaque** : la maquette descend par pas de **≤ 0,9 de luminance**, le jeu par 3 terrasses (22,9 · 18,7 · 13,6) dont les raccords font **2,5 et 3,5 de luminance**. ⇒ même objet, même profondeur, bord un cran plus dur : **C**. **Cause commune à F5-F7** : le client rend la famille `box-shadow: inset` autrement que le navigateur. (m15, m12) | si la terrasse se voit sur un écran de téléphone réel : je juge sur un PNG |
| `F6` | MINEUR | **C** | NOUVEAU | **voile intérieur du `.pann` absent** (`inset 0 0 18px #00000066`) | profil depuis le filet droit vers l'intérieur, canal B : réf `28 29 31 31 32 33 33 33 33` (amplitude **5/255** sur 86 px) ; jeu `34 ×9` (amplitude **0**). Sous le plancher de 6/255. Même cause que F5. (m5) | — |
| `F7` | MINEUR | **C** | NOUVEAU | **voile intérieur du `.elast` absent** (`inset 0 0 22px #00000099`) | canal B : réf `11 12 12 13 14 14 14 14 14` (amplitude **3/255**) ; jeu `13 ×9` (amplitude 0). Même cause que F5. (m5) | — |
| `F8` | MINEUR | **C** | NOUVEAU | **remplissage du `.elast` neutre** au lieu de légèrement froid | réf `#0d0f10` (token `.elast{background:#0d0f10}`) ; jeu `#0d0d0d` ; Δ (0, −2, −3). Sous le plancher de 6/255. (m4) | — |
| `F9` | MINEUR | **C** | NOUVEAU | **bande de décor un peu plus sombre** avant le panneau | 120 px précédant le cerne, pleine largeur : médiane réf `#0a0e13` / jeu `#04080f`, Δ (−6, −6, −4) ; luminance moyenne **14,94** contre **11,06** /255. La **structure** est là des deux côtés (écart-type 8,49 / 7,74 ; 15,5 % / 15,0 % de pixels structurés, contre 0,0-1,3 sur un aplat témoin) : ce sont bien des silhouettes peintes, pas un aplat. (m14) | la part du HUD, hors périmètre, dans le cadrage de cette bande |

**Retiré après contre-mesure** — un finding de ma première passe, « le `00` est 2 px plus haut »,
**n'existe pas** : il venait du découpage automatique de m7, dont le seuil coupait le bloc de la
référence une rangée plus tôt là où le halo s'amincit. Mesuré sur une bande qui contient le
glyphe entier, **restreinte à l'intérieur d'une fenêtre** (sans quoi les filets verticaux
comptent comme encre) et balayée du seuil 35 au seuil 110 — **les seuls seuils que je cite**,
parce qu'en dessous le halo domine — le chiffre fait **39 · 39 · 39 · 39 · 38 px** en référence
et **39 · 38 · 38 · 38 · 38 px** en jeu : au plus **1 px plus COURT**, jamais plus haut (m13).
Le contrôle négatif tient : le libellé, qui ne porte pas de `text-shadow`, ne bouge que de 1 px
du seuil 20 au seuil 70 (19 → 18) tandis que le « 00 » passe de 47 à 38 px — la variation
mesurée était bien celle du halo.

**Aucun** BLOQUANT, **aucun** MAJEUR, **aucun** A/B, **aucun** ARBITRAGE.
Aucune partie **ABSENTE EN JEU** et aucune **EN TROP** : le balayage automatique des lignes
d'encre (m7) trouve **15 lignes dans chacune** des deux images, et l'appariement est complet —
les trois lignes de `small` de la référence deviennent deux lignes + la `note6` en jeu (F1, F3).

**Témoin vérifié.** Le cadre **141** (« Aucune filière montée ») est une *autre* variante vide :
sous-titre « aucune filière », compteur « 00 /4 propre au bout », **et pas de geste au pied**. Le
cadre **140** est bien l'homologue du jeu — sous-titre « vous n'en avez pas encore », libellé
« propres », geste au pied, et les deux mêmes lignes italiques.

---

## 5. Autres résolutions

**1080×1920 — TIENT, aucun écart propre.** Le cerne y mesure 1044 px de large, **la même
largeur qu'en 2400** ; toutes les frontières du haut du panneau sont au même % de W
(2,78 / 21,74 / 32,47 / 35,92) et **toutes les frontières du bas sont au même décalage au pixel
près depuis le bas du cerne** : `.elast` −482, `.pann` −446 et −208, CTA −172 et −80 — chiffres
**identiques** à ceux du 2400. Les 15 lignes d'encre sont les mêmes, aux mêmes `x` au centième
de % près, et aux mêmes décalages depuis le bas (−411, −368, −354, −333, −300, −267, −136, −55).
Les 3 fenêtres y font les mêmes 30,17 / 30,08 / 30,17 % de W, aux mêmes gouttières de 22 px.

Seule la boîte `.elast` absorbe la différence de hauteur : 375 px (35,9 % de W) contre 754 px
(72,2 %) en 2400 — c'est son rôle (`flex:1`). Les deux lignes italiques y restent **centrées**
(bloc d'encre 531..597 pour une boîte 375..750, centres 564 contre 562). Rien n'est coupé, rien
ne déborde de son parent, rien ne sort du rect du fond (le panneau tient dans x 18..1061 sur
1080), et l'ordre de lecture est préservé. La bande de décor y tient aussi (médiane `#050912`,
structure 15,0 %). (m2, m7, m3, m14)

---

## 6. Ce que je n'ai pas pu vérifier

1. **Animation / pixel qui bouge.** Le dossier ne fournit **qu'une capture par résolution** : je
   ne peux pas comparer T et T+1 s. Je ne classe donc **rien** ici — et conformément à
   `mandat-juge.md` (ruling du **soir** du 2026-08-27, consigné le 2026-09-07), l'animation est
   **voulue** sur un écran neuf et un rendu figé n'est pas un artefact. Mesure faite côté
   maquette : la page déclare 292 `@keyframes`, mais **aucune règle `.bln6` ne porte
   `animation` ni `transition`** et le balisage du cadre 140 n'en porte pas en ligne — donc le
   panneau de *référence* est statique, et l'image figée que je compare est fidèle.
   ⚠️ **`dossier.md` lignes 76-78 porte encore la doctrine périmée** « animation : AUCUNE sur un
   nouvel écran (ruling user 2026-08-27) » avec exigence de deux captures T / T+1 s. C'est la
   version du *milieu* de journée, renversée le soir même. **Cette ligne du dossier est à
   corriger** ; je ne l'ai pas appliquée. *Mesure qui trancherait côté jeu* : deux captures du
   même état à T et T+1 s.
2. **Famille de police.** Je mesure une image : les largeurs par signe coïncident (la ligne de
   74 signes fait 83,14 % de W des deux côtés) et les hauteurs de capitale aussi, ce qui est
   *compatible* avec la même famille, mais ne la prouve pas. *Mesure hors image* : `fc-match`
   sur la machine de rendu (le dossier le donne : DejaVu Sans / DejaVu Serif des deux côtés) et
   l'asset de police embarqué.
3. **L'état nominal (filière montée, cadre 137) n'est pas capturé.** Je n'ai jugé que l'état
   vide. Tout ce qui ne vit que dans le nominal — l'ASSUMÉ **B1** sur le libellé du 2ᵉ compteur
   (« propres » sans dénominateur), les étapes, les cuves, la bande de propreté, `deviation_active`,
   l'ordre par `stage_index` — **reste non jugé**. Au cadre 140 le libellé est « PROPRES » et la
   valeur « 00 » dans les deux images, ce qui est cohérent, mais ne teste pas la règle.
   *Mesure qui trancherait* : une capture avec au moins un nœud injecté.
4. **Bandeau HUD et dock** : hors périmètre par mandat. Je ne les ai pas mesurés et **je n'assère
   rien** à leur sujet — ni le filet, ni le losange, ni le dock vide, ni les valeurs du HUD
   (`10 000 € / JOUR 1 / Froid` en jeu contre `24 850 € / JOUR 12 / Tiède` en maquette : écart
   d'état du compte, non compté).
5. **Décor de scène** : mesuré sur la bande des 120 et 240 px qui précèdent le panneau
   (F9, m14) — c'est du décor peint des deux côtés, légèrement plus sombre en jeu. Ce que je
   **ne** peux **pas** trancher : le **cadrage vertical** de cette bande, dont le bord haut est
   fixé par le bandeau HUD, hors périmètre ; et l'identité du motif (je compare des statistiques,
   pas une image d'art à une autre). ⚠️ Sous cette réserve, l'ASSUMÉ du dossier « décor de scène
   (aplat au lieu de l'art peint) » **paraît périmé** : l'aplat n'existe plus. *Mesure qui
   trancherait* : le même rendu de scène côté maquette, isolé du chrome.
6. **États du geste** (survol, pressé, désactivé) et effet réel de BLANCHIR : non capturés.
7. **Le balayage différentiel m9 ne tranche QUE les bandes sans encre.** Deux raisons, et la
   seconde corrige ce que j'avais d'abord écrit : (a) en bas, le jeu porte une `.note6` de plus
   et un `.pann` plus court d'une ligne, donc **les deux bas ne sont pas superposables** (jusqu'à
   ~43 px de décalage de registre) — les 20-44 % des bandes `dy −450 … −50` mesurent ce décalage,
   pas un écart de rendu ; (b) **même calées sur le HAUT**, les bandes de texte sortent à
   **13-24 %** (titre, compteurs, haut de l'élastique) : un décalage sous-pixel et le
   ré-échantillonnage 1044 → 1038 px suffisent à faire basculer les franges d'anti-crénelage.
   J'avais présenté ces bandes comme un contrôle positif ; **elles ne le sont pas**, et le
   contrôle est retiré du script comme du rapport. Ce que m9 établit, et rien d'autre : les
   bandes **sans encre** (dy 10, 30, 110, 170, 190, 350, et tout l'intérieur de l'élastique)
   sortent à **0,2-0,4 %** — donc il n'y a aucune partie non listée entre celles que j'ai
   inventoriées.

---

## Annexes

### 1. Inventaire de la référence (cadre 140, 1080×2102, ×3,6 — 300 CSS = 1080 px)

Repère : cerne `(21, 452)-(1058, 2078)`, **W = 1038 px**, H = 1627 px. Tout en % de W.
Chaque couleur d'aplat est la médiane d'une fenêtre prise **dans la boîte**, à ≥ 9 px de son filet.

| id | catégorie | parent | bbox (dy depuis le haut du cerne) | forme / remplissage / bord | texte |
|---|---|---|---|---|---|
| `P.cerne` | chrome | panneau | 0 … 1626 (100 % × 156,74 %) | rect, filet 3,6 px `#b08d3e` (médiane mesurée `#b08d3e`) | — |
| `P.fond` | fond | panneau | tout | 3 dégradés (radial or à 22 % de hauteur, radial cyan à 96 %, linéaire 178°). Profil mesuré : `#111822` (0 %) → `#0b1015` (60 %) → `#0f1315` (100 %) ; indice R−B de −17 à −6 (chaud → neutre) | — |
| `P.enseigne` | plaque | panneau | 29 … 188 ; x 2,79 … 96,92 % | filet `#2a3648`, **bord bas d'or 7 px**, fond `#0c121c` | — |
| `P.enseigne.b` | titre | enseigne | encre 61 … 108 ; x 29,38 … 69,27 % | — | « La filière », cap **48 px**, sérif, tracking large, `#f2c96b`, contraste **11,92:1** |
| `P.enseigne.i` | sur-titre | enseigne | encre 137 … 154 ; x 21,87 … 77,17 % | — | « VOUS N'EN AVEZ PAS ENCORE », cap **18 px**, `#b9ad92`, **8,45:1** |
| `P.fen1..3` | fenêtre | panneau | 227 … 338 ; filets x 2,79/32,56 · 34,97/64,74 · 67,15/96,92 % ; **largeur 30,06 % ×3**, gouttières 22 px | filet `#2a3648` (luminance 52,7), **plaque creusée** à coins arrondis : bord en rampe LISSE de ~32 px (pas ≤ 0,9 de luminance), palier **13,73**, cœur `#0a0e16` = le token CSS | — |
| `P.fen.disque` | halo | fenêtre | centré sur les chiffres, bord à dx ≈ 92 | disque clair, dénivelé **10,9** de luminance, lisse (marche max 0,7) | — |
| `P.fen.b` | chiffre | fenêtre | **39 px de hampe** (seuils 35-110) | — | « 00 » ×3, largeur 6,65 % de W, `#7fd4d9`, `text-shadow` 0 0 8px, **10,96:1** |
| `P.fen.span` | libellé | fenêtre | **18-19 px de capitale** (seuils 20-70) | — | ÉTAPES / PROPRES / ÉCARTS, `#8a979c`, **6,21:1** |
| `P.elast` | boîte vide | panneau | 373 … 1159 (**75,73 % de W**) ; x 2,79 … 96,92 % | filet `#2a3648`, fond `#0d0f10` (token exact), voile noir intérieur (amplitude 3/255) | — |
| `P.rien` | texte courant | élastique | encre 735 … 800, **centrée** dans la boîte | — | 2 lignes italiques sérif, interligne **42 px**, largeurs 33,62 % / 42,29 %, `#7a838d`, **4,99:1** |
| `P.pann` | pavé | panneau | 1195 … 1465 (**26,01 % de W**) | filet `#2a3648`, fond `#0f151f`, voile noir intérieur (amplitude 5/255) | — |
| `P.pann.i` | sur-titre | pavé | encre 1228 … 1243 ; x 6,65 … 37,67 % | — | « PAR OÙ ÇA COMMENCE », cap 16 px, `#8a979c` |
| `P.pann.b` | titre | pavé | encre 1271 … 1316 ; x 6,65 … 92,77 % | — | « Injecter, puis accrocher une étape », encre **46 px**, sérif, `#eae0c8`, **13,94:1** |
| `P.pann.small` | texte courant | pavé | encre 1339 … 1423 ; **3 lignes** (76,20 / 83,14 / 13,39 % de W) | — | `#b9ad92` **+ un fragment d'or `#f2c96b`** (« à l'arrivée »), **8,24:1** |
| `P.cta` | geste | pied | 1500 … 1592 (**8,86 % de W**) ; x 2,79 … 96,92 % | pilule rect, filet d'or, fond **`#16191b` = le token CSS** | « INJECTER », cap **24 px**, `#f2c96b`, **11,22:1** |
| `P.decor` | décor | hors panneau | 120 px avant le cerne | médiane `#0a0e13`, L moy 14,94, écart-type **8,49** (silhouettes) | — |
| — | — | — | — | — | *(pas de `.note6` au cadre 140)* |

**Couche globale (panneau seul)** : luminance moyenne **25,33 /255** ; densité d'encre (L>60)
**4,88 %** ; palette — or clair 0,84 %, or 2,17 %, cyan 0,47 %, crème 0,57 %, gris chaud 0,09 %,
gris froid 0,22 %. Rythme vertical (frontières, en % de W) : 2,79 · 18,11 · 21,87 · 32,56 ·
35,93 · 111,66 · 115,13 · 141,14 · 144,51 · 153,37 · 156,74.

### 2. Inventaire de la capture (1080×2400, depuis ses pixels)

Repère : cerne `(18, 522)-(1061, 2133)`, **W = 1044 px**, H = 1612 px.
Mêmes **15 lignes d'encre**, même découpage en parties, avec ces valeurs propres :

| id | bbox (dy / % de W) | ce qui diffère de la fiche réf |
|---|---|---|
| `P.cerne` | 0 … 1611 (100 % × 154,41 %) | panneau 2,3 % de W plus court (élastique) |
| `P.fond` | — | profil `#0f1622` → `#0a0e17` → `#0e1316` : **11 sondes ÉGALES** (≤ 4/255) |
| `P.enseigne` | 29 … 188 ; x 2,68 … 96,93 % ; fond `#0b111c` | — |
| `P.enseigne.b` | encre 63 … 109 ; x 30,17 … 69,73 % | cap 47 px ; centre d'encre **+0,62 % de W** (F4) |
| `P.enseigne.i` | encre 138 … 155 ; x 22,22 … 77,59 % | centre **+0,44 % de W** (F4) |
| `P.fen1..3` | 228 … 340 ; filets 2,68/32,57 · 34,96/64,75 · 67,15/96,93 % ; largeurs 30,17 · 30,08 · 30,17 %, gouttières 22 px ; palier de plaque **13,65**, cœur `#0d0d16` | plaque présente, même profondeur (dénivelé 38,5) et étendue comparable (~26 px), mais bord en **3 terrasses** (22,9 · 18,7 · 13,6), raccords de 2,5 et 3,5 de luminance (F5) |
| `P.fen.disque` | bord à dx ≈ 105 | dénivelé **11,8**, lisse (marche max 0,9) ; cœur +4,2 de luminance, bord 12 px plus serré — **sous le seuil de finding** |
| `P.fen.b` | **38-39 px** (seuils 35-110) | ≤ 1 px plus COURTE que la réf — **pas de finding** |
| `P.fen.span` | **18-19 px** (seuils 20-70) | — |
| `P.elast` | 375 … 1129 (**72,22 % de W**) | fond `#0d0d0d` (F8) ; voile intérieur absent (F7) |
| `P.rien` | encre 721 … 786, **centrée** | identique (interligne 42 px) |
| `P.pann` | 1165 … 1403 (**22,80 % de W**) ; fond `#0d1622` | **−3,21 % de W = une ligne** (F1) ; voile absent (F6) |
| `P.pann.i` | encre 1200 … 1214 ; x 6,61 … 37,55 % | — |
| `P.pann.b` | encre 1243 … 1289 ; x 6,61 … 92,53 % | — |
| `P.pann.small` | encre 1311 … 1363 ; **2 lignes** (83,14 / 75,77 % de W) | aucune encre d'or (F1) |
| `P.cta` | 1439 … 1531 (**8,81 % de W**) ; fond `#16161c` | « BLANCHIR » (F2) |
| `P.note6` | encre 1556 … 1578 ; x 28,64 … 71,36 %, centre **50,00 %** | **EN TROP vs cadre 140 — ASSUMÉ Q2** (F3) |
| `P.decor` | 120 px avant le cerne | médiane `#04080f`, L moy 11,06, écart-type 7,74 (F9) |

**Couche globale (panneau seul)** : luminance moyenne **24,99 /255** ; densité d'encre **5,22 %** ;
palette — or clair 0,74 %, or 2,12 %, cyan 0,51 %, crème 0,62 %, gris chaud 0,28 %, gris froid
0,30 %. Rythme : 2,78 · 18,01 · 21,84 · 32,57 · 35,92 · 108,14 · 111,59 · 134,39 · 137,84 ·
146,65 · 154,41.

### 3. Correspondance des repères

| | px de l'image | largeur CSS | facteur |
|---|---|---|---|
| RÉFÉRENCE (cadre 140 rendu) | 1080 | 300 | **×3,6** |
| CAPTURE 2400 / 1920 | 1080 | 300 | **×3,6** |
| rapport capture ÷ référence en **X** | | | **1,000 — NORMAL** |

Unité de travail : la **largeur du cerne** (RÉF 1038 px / JEU 1044 px, ×1,0058). Offsets :
RÉF (21, 452) ; CAP2400 (18, 522) ; CAP1920 (18, 421). En **Y** la référence est un gabarit figé
de 462 px CSS (9:17,5) et la capture un panneau **élastique** dans un 9:20 ou un 9:16.

⚠️ **Règle d'ancrage, apprise à mes dépens** : on ne cale **pas** sur le bas du cerne. Le pied du
jeu porte une `.note6` de plus et son `.pann` est une ligne plus court — les bas ne sont pas
homologues (jusqu'à ~43 px de décalage). **Toute fenêtre d'échantillonnage est ancrée sur les
filets de SA PROPRE boîte, mesurés par m2 dans CHAQUE image** ; m4 l'ASSERTE et s'arrête si une
fenêtre déborde. Ce que la normalisation **ne couvre pas** : les rapports *internes* au panneau
restent des défauts réels — c'est pourquoi F4 à F9 sont mesurés après normalisation.

### 4. Scripts — `mesures/`

**ÉTAPE 0** (aucun chemin absolu n'est en dur : dépôt public) — rendre les deux références, puis
passer le cadre 140 en `argv[1]` et le 137 en `argv[2]` (ou par `$REF140` / `$REF137`) :

```
python3 Tools/rendre-tel.py <atelier>/ecrans-brennar-6.html 140 /tmp/cadre140.png 3.6
python3 Tools/rendre-tel.py <atelier>/ecrans-brennar-6.html 137 /tmp/cadre137.png 3.6
python3 -I mesures/m1_reperes.py /tmp/cadre140.png /tmp/cadre137.png
```

| script | ce qu'il mesure | contrôles |
|---|---|---|
| `m1_reperes.py` | validation de l'instrument de rendu + cerne des 3 images | **positif : cadre 137 rendu = référence commitée, 100,000 % des pixels** ; négatif : H/W des 3 cernes séparés |
| `m2_rythme.py` | frontières horizontales des boîtes (filets `#2a3648` et `#b08d3e`) | positif : règle d'or sous l'enseigne ; négatif : la `note6`, présente en jeu seul |
| `m3_horizontal.py` | filets latéraux, largeurs et gouttières des 3 fenêtres (filets et repères centraux **séparés par la largeur du groupe**) | positif : marge des boîtes ; négatif : gouttière ≠ marge |
| `m4_couleurs.py` | 9 aplats, **chacun ancré sur les filets de sa propre boîte** | positif : cerne `#b08d3e` ; négatif : `.fen` vs `.pann` dans la même image ; **assertion** : chaque fenêtre est dans sa boîte |
| `m5_voiles.py` | profils des `box-shadow: inset` de `.pann` et `.elast` | positif : départ sur le même filet ; négatif : voile cyan vs voile noir |
| `m7_lignes.py` | **toutes** les lignes d'encre, trouvées sans bande devinée | positif : 15 lignes des deux côtés ; négatif : le bas diffère |
| `m8_fond_contraste.py` | profil du dégradé de fond (11 sondes) + 8 contrastes, **fonds ré-ancrés** | positif : fond au même % de hauteur ; négatif : indice R−B chaud en haut |
| `m9_diff.py` | balayage différentiel bande par bande | positif : bandes sans encre muettes ; négatif : bande du CTA bruyante. **Non concluant sur le bas** (§6.7) |
| `m10_fen_voile.py` | profil de la bande haute de la fenêtre. ⚠️ sa bande passe au-dessus de la plaque : ce qu'elle mesure est le **disque de halo**, pas le bord de la plaque. Conservé, mais ne vaut que pour le disque ; **m12 et m15 le complètent** | positif/négatif déclarés, mais la grandeur visée n'est pas celle atteinte |
| `m12_fen_interieur.py` | **le CŒUR de la plaque** (jamais échantillonné avant) : profils filet à filet, canal B, pas de 2 px | positif : même filet de départ ; négatif : `.elast` plat |
| `m15_plaque_et_disque.py` | **la plaque et le disque en LUMINANCE, au pas de 1 px** : dénivelé, étendue, et **plus grande marche sur 1 px** — c'est ce qui décide entre « même matière » et « matière différente » | positif : les deux profils partent du même filet (52,7 / 52,1) ; négatif : `.elast`, sans plaque, tombe en une seule marche (−42,9 / −39,1) |
| `m13_chiffres_seuil.py` | hauteur du « 00 » **balayée du seuil 10 au seuil 110** (encre ou halo ?) | positif : largeur stable à tout seuil ; négatif : le libellé sans `text-shadow` est insensible au seuil |
| `m14_bande_de_decor.py` | la bande de décor avant le panneau : médiane, luminance, **écart-type (structure)** | positif : médiane du même ordre ; négatif : un aplat `.elast` sort à écart-type 0,0 |
| `m11_couche_globale.py` | palette quantifiée, luminance moyenne, densité d'encre | positif : parts d'or et de cyan ; négatif : part de noir, élastique plus court |

`m6_textes.py` a été **supprimé** : son propre contrôle positif échouait dans sa sortie (hauteur
de capitale 3 px contre 4 px, +32,6 %) parce que ses bandes étaient devinées — l'une attrapait le
filet du CTA au lieu de son texte. `m7_lignes.py`, qui trouve les lignes sans bande devinée, le
remplace, et aucune mesure du rapport n'en dépend.

**Regard à l'échelle native** : la classe de F5 est tranchée sur deux recadrages de la rangée
de compteurs, **1015×130 px chacun, sans aucun redimensionnement**, regardés SÉPARÉMENT — la
plaque et le disque se lisent dans les DEUX. Ils ne sont pas commités (consigne « sans grosses
images ») ; ils se refont par `Image.crop((40,742,1055,872))` sur la capture 2400 et
`Image.crop((43,671,1058,801))` sur le rendu du cadre 140.

**Sortie collée de chaque script** : `mesures/<script>.sortie.txt` (les 14, régénérées en bloc,
toutes `rc=0`). Chaque script imprime la taille des images qu'il ouvre — c'est ce qui prouve
qu'il a lu les bons fichiers. Le rendu de la référence n'est pas commité ici (consigne
« sans grosses images ») : il se régénère à l'identique par l'ÉTAPE 0 ci-dessus.
