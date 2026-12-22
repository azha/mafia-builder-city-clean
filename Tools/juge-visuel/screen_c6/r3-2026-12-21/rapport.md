# Juge visuel ⊥ — ㊱ L'horizon des possibles (screen_c6) — r3 — 2026-12-21

Dossier : `Tools/juge-visuel/screen_c6/r3-2026-12-21/`. Mesures : `mesures/*.py` + `*.out` (sorties
collées en annexe 5). Je n'ai ouvert ni `Assets/Scripts`, ni les notes d'implémentation, ni
`../r1-*`, `../r2-*`, `../dossier.md`.

## Verdict : NON APPROUVÉ

Sept écarts de classe A/B subsistent ; le plus lourd tient en une phrase : **la carte ne se lit plus
comme une carte de la maquette** — titre en sans-serif au lieu du serif, texte 1,4 à 1,5 fois trop
grand, étiquette d'état (`VU`) absente — et l'état vide ajoute un bloc « Palier 2 / Palier3 /
Palier4 / Palier5 » que la maquette n'a pas.

---

## Contrôle positif — ce que l'instrument trouve ÉGAL

L'échelle du contenu est **1 px = 1 px** (réf 1080 px = 300 CSS = capture 1080 px) : vérifiée avant
toute mesure par trois grandeurs indépendantes — cadre doré `.cerne` haut **452 → 2078** = 1626 px
= 451,7 CSS pour les 452 CSS attendus (462 − 2×5 d'inset) ; boîte d'enseigne 166 px = 46,1 CSS pour
46,4 attendus ; boîte de compteur 114 px = 31,7 CSS pour 31,9 attendus. (`01`, `02`)

| # | grandeur | référence | jeu (J03 2400) | écart |
|---|---|---|---|---|
| 1 | liseré doré `.cerne`, 3 côtés (haut, gauche, droite) | (176,141,62) | (176,141,62) | **jeton exact** |
| 2 | filet doré sous le titre, épaisseur | 7 px (y640..646) | 7 px (y727..733) | 0 |
| 3 | « L'horizon », hauteur d'encre / glyphe `L` | 48 px / 45 px | 47 px / **45 px** | 1 px / 0 |
| 4 | « L'horizon », centrage | x 332..736 (c=534, le CSS ajoute l'inter-lettre finale) | x 331..749 (c=540) | centré |
| 5 | chiffres des compteurs 1 et 2, hauteur d'encre | 41 px / 39 px | 41 px / 39 px | 0 / 0 |
| 6 | libellés `À PORTÉE` / `DÉJÀ PRISES` | h=18, l=127 / h=22, l=165 | h=18, l=128 / h=22, l=164 | ≤ 1 px |
| 7 | fond de l'enseigne | (12,18,29) | (12,18,28) | 1 |
| 8 | fond de carte `#111823` | (17,24,35) | (13,22,34) | ≤ 4 |
| 9 | fond du cadre de liste `#0d0f10` | (13,15,16) | (13,13,13) | ≤ 3 |
| 10 | bordure de boîte `#2a3648` | (42,54,72) | (42,53,73) | ≤ 1 |
| 11 | fond du bouton `#16191b` | (22,25,27) | (22,22,28) | ≤ 3 |
| 12 | or du libellé de CTA + **capitale** (`P` de PRENDRE / `L` de La prendre) | (242,201,107), **23 px** | (242,201,106), **23 px** | ≤ 1 / 0 |
| 13 | cyan des chiffres `#7fd4d9` | (127,212,217) | (127,212,217) | **jeton exact** |
| 14 | crème des titres `#eae0c8` | (234,224,200) | (234,224,200) | **jeton exact** |
| 15 | beige du texte courant `#b9ad92` | (185,173,146) | (185,173,146) | **jeton exact** |
| 16 | écarts inter-boîtes (9 CSS = 32,4 px) | 32, 32, 32 px | 33, 32, 33, 32 px | ≤ 1 px |
| 17 | rembourrage haut du cadre de liste (7 CSS) | 26 px | 26 px | 0 |
| 18 | dégradé de fond du panneau, 3 hauteurs | (17,24,34) / (11,16,21) / (15,19,21) | (15,22,33) / (10,14,21) / (14,19,22) | ≤ 3 |
| 19 | chrome : filet doré sous le bandeau | canon y153..155 → **141 attendu** | y141..142 | 0 |
| 20 | chrome : ornement (trait + boucle) à gauche de l'argent | canon x≈74 → **68 attendu** | x≈67 | 1 px — **présent au canon, donc pas un artefact** |
| 21 | chrome : `ARGENT` hauteur d'encre | canon 20 px → 18,4 attendu | 19 px | 0,6 px |
| 22 | chrome : capitale `J` de `JOUR` | canon 23 px → 21,1 attendu | 21 px | 0,1 px |
| 23 | chrome : grande valeur de l'aile droite (`2` de 21:40 / `A` de Aube) | canon 30 px → 27,6 attendu | 29 px | +5 % |
| 24 | chrome : libellés du dock, distance au bas | canon bas−61 → bas−56 attendu | bas−59 | 3 px |
| 25 | doctrine de contraste (10 textes mesurés, encre de pic) | — | **8,00:1 à 13,85:1** | ≥ 4,5:1 partout |

Le dégradé de fond (ligne 18) mérite d'être souligné : il est **composé juste**. Le piège « sRGB vs
linéaire » du socle ne s'est pas déclenché ici — aucun écart systématique de même signe sur les
translucidités. Les aplats, les jetons de couleur et les gabarits de boîtes sont bons ; ce qui a
bougé, c'est la **typographie de la carte** et des **éléments entiers** (étiquette d'état absente,
bloc « Palier » en trop, médaillons du dock vides).

---

## 0. L'écran, tel que la maquette le dit

*(écrit sur la référence et sa source seules — voir §6 pour la réserve d'ordre)*

**But.** Voir ce que la maison pourrait savoir faire bientôt : des possibilités (« cartes ») que le
monde ouvre, ce qui les ouvre encore ou plus, ce qu'elles coûtent — et en prendre une, ou pas.
C'est un écran de **décision de structure**, pas un magasin : le cadre 117 le dit en toutes lettres
(« les cartes viennent du monde, pas du menu »).

**Ordre de lecture.** ① « L'horizon » — or `#f2c96b`, serif, 45 px de capitale, lettres très
espacées, sur une plaque fermée par un filet doré de 7 px : c'est le seul or de cette taille.
② la rangée de trois compteurs — chiffres **cyan** de 41 px, seule couleur froide de l'écran, donc
elle accroche même petite. ③ la liste : des blocs navy `#111823` posés sur un fond presque noir
`#0d0f10`, chacun mené par un titre **crème serif** ; l'œil descend de titre en titre. ④ le pied :
un seul bouton à liseré doré, pleine largeur, et une note grise dessous.

**Zones.** chrome (argent / jauge / jour) · plaque-titre (titre + sous-titre en capitales espacées)
· rangée de compteurs · cadre de liste (cartes, défilement caché) · pied (CTA + note). Un liseré
doré continu (`.cerne`, inset 5 CSS, rayon 3) ceint le tout.

**Traits d'identité.** (a) le liseré doré continu et le filet doré sous le titre ; (b) l'**opposition
serif / sans** : serif pour les titres (écran, cartes, panneau), sans pour tous les
libellés ; (c) le cyan réservé aux compteurs ; (d) la **carte** : titre crème serif, clé technique
grise, conditions à puce **or** (ou `×` rouge si non remplie), et à droite, alignés, l'**état**
(`NEUF` jaune / `VU` gris / `MIS DE CÔTÉ`) et le coût ; (e) un seul or fort dans le corps — le titre
et le CTA ; tout le reste est crème, beige ou gris.

---

## 4. Lecture globale — l'écran en jeu se lit-il comme la maquette ?

Oui pour le **cadre**, non pour la **carte**. Le chrome doré, la plaque-titre, les trois compteurs
cyan, le cadre de liste, le panneau et le bouton tombent au bon endroit, à la bonne couleur, au
bon pixel : l'écran se reconnaît du premier coup d'œil, et l'ordre de lecture ①②③④ est tenu.

Ce qui a bougé est à l'intérieur. La **carte** a perdu son serif (titre en sans bold) et gagné 40 à
52 % de corps : son titre fait 35 px de capitale contre 25, ses conditions 35 px d'encre contre 23.
Du coup une carte à **une** condition occupe 268 px là où la maquette en logeait une à **deux**
conditions en 209 — et à 1080×1920, cette unique carte **ne tient plus dans la fenêtre de liste**.
Deux causes s'y ajoutent, mesurées à part (E2, E19) : la carte est plus grosse, et le cadre de
liste est plus petit (35 % du panneau contre 64 %). La carte a aussi perdu sa colonne droite :
plus d'étiquette d'état (`VU`), donc plus rien qui distingue une carte neuve d'une carte déjà vue
ou mise de côté. C'est le troisième trait d'identité qui tombe.

Dans l'**état vide**, la maquette chuchote : une phrase en italique serif gris, centrée dans le
cadre. En jeu elle parle fort — sans upright, beige, 35 % plus grande, calée en haut — et surtout
un bloc **« Palier 2 / Palier3 / Palier4 / Palier5 »** s'ajoute, que le cadre 117 n'a pas, avec deux
graphies dans la même liste (« Palier 2 » puis « Palier3 »). Enfin le titre du panneau explicatif
est passé **en or** : dans l'état vide, c'est lui, et non la réponse à « qu'y a-t-il ici ? », qui
est l'élément le plus voyant après le titre. L'ordre de lecture de cet état-là est inversé.

Les trois écarts de tête, par impact perçu : **(1)** la carte — sans-serif + corps 1,4-1,5× ;
**(2)** l'étiquette d'état absente ; **(3)** le bloc « Palier… » en trop et sa graphie incohérente.

---

## 3. Écarts — table imposée

`DÉJÀ APPLIQUÉ` = critère écrit dans le mandat ou le `dossier.md` (tolérances, doctrine, liste des
ASSUMÉS, « le chrome se juge contre le canon »). `NOUVEAU` = critère que j'introduis, signalé comme
tel dans la case.
Classe A/B = ce qu'un joueur perçoit **sans côte à côte** ; C = pixel ou nuance. `—` pour les lignes
ASSUMÉ / ARBITRAGE.

| id | gravité | classe | critère | écart | mesure | non vérifié |
|---|---|---|---|---|---|---|
| **E1** | MAJEUR | **A/B** | DÉJÀ APPLIQUÉ | **Titre de carte en sans-serif** ; la maquette le pose en serif, comme le titre d'écran et le titre de panneau — qui, eux, sont restés serif en jeu. Écart **sélectif** : il désigne un seul gabarit de texte, pas une police manquante | découpes 1:1 `crop-ref-carte1.png` (empattements nets sur `L`, `d`, `t`) vs `crop-jeu-carte1.png` (aucun) ; source `.hrz6 .ct .tt6 b{font:700 9.4px/1.2 'DejaVu Serif'…}` (`ecrans-brennar-6.html:5829`) | la famille exacte servie par le client (une image ne nomme pas une police) ; trancherait : `fc-match` sur l'atlas embarqué |
| **E2** | MAJEUR | **A/B** | DÉJÀ APPLIQUÉ (conséquence sur la capacité de la liste : **NOUVEAU**) | **Texte de carte 1,4 à 1,5× trop grand**, et hiérarchie interne **comprimée** (pas aplatie : rapport titre/corps 1,35 en jeu contre 1,49 dans la maquette) | **capitale contre capitale** : `L` réf **25 px** vs `D` jeu **35 px** (+40 %) ; tolérance ≤ 5 %. **Encre de ligne contre encre de ligne** (hampe haute → jambage bas des deux côtés) : condition réf **23 px** vs jeu **35 px** (+52 %). En jeu, capitales du corps : `V` de la description **26 px**, `V` de la condition **26 px**. Carte entière : **209 px** (2 conditions + clé + étiquette) vs **268 px** (1 condition). **Classe de cause mesurée** : la capitale du titre de carte (35 px) est celle du **titre de panneau** `.pann b` (`C` de J03 : 36 px ; `L` de J05 : 36 px), soit 13 CSS au lieu des 9,4 CSS du `.tt6 b` — la carte emprunte le gabarit de titre du panneau | le rendu avec 4 cartes servies (une seule carte fabriquée ici) |
| **E3** | MAJEUR | **A/B** | DÉJÀ APPLIQUÉ | **Étiquette d'état absente** : la colonne droite de la carte est vide. La maquette y met `NEUF` / `VU` / `MIS DE CÔTÉ` ; le journal donne la carte en `seen`, donc `VU` | réf : encre x849..997, pic **(255,210,63)** dans la colonne droite ; jeu, **même fenêtre x800..1000** et même seuil : aucune encre au-delà de x956 (la queue du paragraphe), rien à l'emplacement de l'étiquette. Source du cadre 113 (`:5857`) : **4** `class="etiq"`, valeurs `neuf` / `vu` / `vu` / `mis de côté`, et `.hrz6 .ct .etiq` à `:5843` | les états `pris`, `mis de côté`, `reculé`, `hs` (aucune capture) |
| **E16** | MAJEUR | **A/B** | DÉJÀ APPLIQUÉ | **Bloc « Palier 2 / Palier3 / Palier4 / Palier5 » EN TROP** dans l'état vide (le cadre 117 ne contient que `.rien` + `.pann`), et **deux graphies dans la même liste** : « Palier 2 » avec espace, « Palier3/4/5 » sans | boîte mesurée y **1107..1417**, x 75..1004 (930 px), fond (13,22,34) ; 5 lignes d'encre à y1149, 1199, 1246, 1297, 1347 ; journal J05 : `· Palier 2`, `· Palier3`, `· Palier4`, `· Palier5` ; capitale `P` de « Palier 2 » = 26 px | si ce bloc est servi par le back ou composé par le client ; **si « Palier3 » est un libellé de repli** (une clé `palier_3` recomposée) — la doctrine interdit la clé nue à l'écran, et je ne peux pas, depuis l'image, distinguer un repli d'un texte voulu |
| **E17** | MAJEUR | **A/B** | DÉJÀ APPLIQUÉ | **Titre du panneau explicatif (`.pann b`) en OR** là où la source le pose en crème `#eae0c8` ; il devient le second or de l'écran et, dans l'état vide, l'élément le plus voyant après le titre | jeu J03 (242,201,106) et J05 (242,201,106) ; source `.hrz6 .pann b{…color:#eae0c8}` (`:5811`) = (234,224,200) ; Δ canal B = **−94/255**, tolérance 6. **Compté sur la source** : des 8 `.pann b` des cadres 114-118, **3** portent une couleur en ligne (verdicts : `#ff5a4d`, `#7db36a`, `#ff9e3d`) et **5** n'en portent aucune, donc crème — dont celui du cadre **117**, seul homologue d'un panneau explicatif. **Aucun n'est or** | **base = source seule** : le cadre 113 n'a pas de `.pann`, aucune image d'homologue |
| **E15** | MAJEUR | **A/B** | DÉJÀ APPLIQUÉ | **État vide : matière changée** — sans upright beige, 35 % plus grand, calé en haut du cadre ; la maquette pose un italique serif gris, centré dans le cadre | jeu : encre **39 px**, (185,173,146), lignes à y985 et y1046, bloc 979..1417 dans un cadre 953..1789, intérieur 956..1786 de centre 1371 (centre du bloc 1198 → **173 px trop haut**, **369 px de vide** sous lui contre 0 au-dessus ; centré, le vide serait partagé 185/185) ; source `.hrz6 .rien{flex:1;align-items:center;justify-content:center;font:italic 8px/1.5 'DejaVu Serif';color:#7a838d}` (`:5849`) → 29 px attendus, (122,131,141) | **base = source seule** (cadre 117, « source seule » au dossier) |
| **E12** | MAJEUR | **A/B** | DÉJÀ APPLIQUÉ | **Médaillons du dock vides** : quatre cercles sans icône. Le canon met une icône claire dans chacun | canon : encre (199,199,199) dans le cercle 1 (y1865..1939) et le cercle 2 (y1865..1934) ; jeu, fenêtres homologues (×0,9184) : **aucune encre**, deux fois | **banc ou shell ?** l'écran est monté « par le test de planche » ; je ne distingue pas un dock sans icônes d'un dock dont le banc ne charge pas les icônes. Trancherait : une capture du shell hors banc |
| **E9** | MINEUR | C | DÉJÀ APPLIQUÉ | Boîtes de compteurs **32 % plus hautes** à contenu identique : l'air est mis en haut et en bas, pas entre le chiffre et son libellé | réf 114 px (rembourrage 20/16, écart chiffre↔libellé 16) vs jeu **151 px** (rembourrage **43/35**, écart **10**) ; chiffres et libellés, eux, ÉGAUX (lignes 5-6 du contrôle positif) | — |
| **E10** | MINEUR | C | DÉJÀ APPLIQUÉ | Plaque-titre 10 % plus haute | réf 166 px (y481..646) vs jeu **183 px** (y551..733) ; l'écart inter-boîtes, lui, est juste (32-33 px) | — |
| **E8** | MINEUR | C | DÉJÀ APPLIQUÉ | **Aucune transformation de casse** : le sous-titre d'enseigne, le surtitre de panneau (`.pann i`) et le libellé de CTA restent dans la casse de la donnée là où la maquette les met en capitales. Écart **sélectif** — les libellés de compteurs, eux, sortent bien en capitales, parce qu'ils le sont **dans la donnée** (journal : `À PORTÉE`) : c'est donc la transformation qui manque, pas la donnée | `crop-ref-soustitre.png` (« CE QUI S'OUVRE… ») vs `crop-jeu-soustitre.png` (« ce qui manque encore »), 1:1, couleur identique des deux côtés (185,173,146) ; J05 : surtitre « pourquoi c'est vide » ; CTA « La prendre ». Source : `.hrz6 .enseigne i{…text-transform:uppercase}` (`:5794-5795`), `.hrz6 .pann i{…}` (`:5809-5810`), `.hrz6 .cta6{…}` (`:5816-5818`) | — |
| **E20** | MINEUR | C | DÉJÀ APPLIQUÉ | **Sous-titre d'écran : autre texte** — « ce qui manque encore » au lieu de « ce qui s'ouvre, et à quel prix ». C'est mot pour mot le sous-titre du cadre **118**, le cadre d'**atelier** qui liste les maillons manquants du lot, pas un cadre de jeu. Je le classe **C** et non A/B : la phrase est en français, lisible, et dit quelque chose de vrai de l'écran — mais c'est la seule ligne qui nomme l'écran au joueur, donc elle mérite un oui explicite | source cadre 113 `<i>ce qui s'ouvre, et à quel prix</i>` (`:5857`) ; cadre 118 `<i>ce qui manque encore</i>` (`:5872`) ; journal J03 : texte rendu « ce qui manque encore » | si le changement est voulu — le prix n'étant pas affiché, « à quel prix » serait faux ; **arbitrage de l'orchestrateur**, pas du juge |
| **E5** | MINEUR | C | DÉJÀ APPLIQUÉ | **Trois effets internes ne sont pas rendus, une seule classe de cause** (`box-shadow: inset` et `text-shadow`) : la lueur cyan interne des compteurs, le halo cyan des chiffres, l'ombre interne du cadre de liste. Compteurs et cadre sont **plats** | mesure refaite (`11` B ; la première passait une valeur de y en x) — compteur 1, bande homologue sous les chiffres, 6 points : réf **(14,21,29)** à 6 px du bord gauche, **(15,24,31)** à 6 px du bord droit, **(14,23,30)** au-dessus du bord bas, **(15,25,34)** sous les chiffres (halo), et **(9,14,22)** = le jeton nu à 30 px du bord et en colonne vide ; jeu : **(13,13,22) aux six points**. Cadre de liste, bord vs cœur : réf (9,11,12) → (13,15,16) ; jeu (13,13,13) → (13,13,13) | — |
| **E6** | MINEUR | C | DÉJÀ APPLIQUÉ | **La puce « · » des conditions n'est plus dorée** | réf pic **(217,171,78)** = `#d9ab4e` ; jeu **(185,173,146)** = couleur du texte ; Δ = (−32,+2,+68) | la puce `×` rouge d'une condition non remplie (aucune capture) |
| **E7** | MINEUR | C | DÉJÀ APPLIQUÉ | **Le gris froid `#8a979c` est remplacé par le beige chaud `#b9ad92`** sur les libellés secondaires : la maquette tient deux rangs de gris (libellé froid / texte courant chaud), le jeu n'en tient qu'un | libellé de compteur : réf **(138,151,156)** = `#8a979c` (source `.hrz6 .fen>span`, `:5802`) vs jeu **(185,173,146)** → Δ (+47,+22,−10), tolérance 6 ; même substitution sur « Plus tard » (`.note6`, `#8a979c`) et sur le surtitre de J05 (`.pann i`, `#8a979c`) | — |
| **E11** | MINEUR | C | DÉJÀ APPLIQUÉ | **Liseré doré éteint sur le bas du cadre** : trois côtés à `#b08d3e`, le quatrième à 26 % de sa luminance — le dock (et son voile) passe par-dessus le bas du panneau | haut/gauche/droite **(176,141,62)** ; bas **(41,36,32)**, pic sur 8 px de haut : toujours (41,36,32) ; même valeur à 1920 (y1899..1901) et dans J05 ; réf : (176,141,62) sur les quatre côtés | — |
| **E19** | MINEUR | C | **NOUVEAU** (critère que j'introduis : la part du panneau donnée à la liste) | **Le cadre de liste reçoit 35 % du panneau** contre 64 % dans la maquette : le panneau continue sur **376 px** sous le bouton, derrière le dock, là où la maquette se ferme **83 px** après lui. C'est, avec E2, la raison pour laquelle il faut défiler | jeu 2400 : panneau (liseré) 522..2381 = 1859 px, liste 950..1602 = **653 px (35 %)**, panneau explicatif 252 px, du bas du bouton (2005) au liseré bas (2381) = 376 px ; réf : panneau 452..2078 = 1626 px, liste 825..1869 = **1045 px (64 %)**, du bas du bouton (1995) au liseré bas (2078) = 83 px | si la surimpression doit ou non s'arrêter au-dessus du dock |
| **E4** | MINEUR | C | DÉJÀ APPLIQUÉ | **Paragraphe de description EN TROP** dans la carte (la maquette met, à cette place, la clé `capability.x`, dont l'absence est ASSUMÉE). Ce n'est pas la présence du texte qui pèse — l'atelier nomme lui-même « trois textes par carte » (cadre 118, lot L1) — mais sa taille, comptée en E2 | 2 lignes, y1084..1118 et y1126..1158, encre 35 et 33 px, (185,173,146) ; aucune contrepartie dans le cadre 113 | — |
| **E18** | MINEUR | C | DÉJÀ APPLIQUÉ | Le panneau de J03 n'a **pas de surtitre** (`.pann i`), alors que J05 en a un ; la source en met un à chaque `.pann` | J03 : première encre du panneau à y1673, soit 37 px après sa bordure, et c'est déjà le titre or ; J05 : surtitre à y1854, 32 px après la bordure | **base = source seule** |
| **E13** | MINEUR | C | DÉJÀ APPLIQUÉ | **Barre d'argent du bandeau absente** (chrome du shell) | canon : barre `#d9ab4e` y122..127, x48..269 ; jeu, zone homologue y100..135 : **aucune encre** | idem E12 : banc ou shell |
| **E14** | MINEUR | C | DÉJÀ APPLIQUÉ | **Valeur d'argent 13 % plus petite que le canon** (chrome du shell). Mesure refaite : ma première lecture (« −53 % ») prenait la barre d'argent dans la fenêtre, et la valeur de l'aile droite était comparée à une fenêtre qui mordait sur le libellé du dessus — **cette seconde valeur est, elle, conforme** (ligne 23 du contrôle positif) | profil doré ligne à ligne (`11` A) : canon, bande des chiffres y66..99 = **34 px**, bande de la barre y122..127 isolée ; attendu en jeu 31 px ; jeu, bande des chiffres y71..97 = **27 px** (−13 %) | idem E12 : banc ou shell |
| **A1** | ARBITRAGE | — | DÉJÀ APPLIQUÉ | **La référence est en retard sur sa source** : l'image montre un coût par carte (« 3 jetons ») et un CTA « PRENDRE — 3 JETONS » que le cadre 113 de la source actuelle **ne contient plus** ; le dossier assume par ailleurs l'absence de chiffre de coût. Ni défaut du client, ni ASSUMÉ littéral | comptés en Python sur la source : dans le cadre 113, `class="cout` = **0** et `jetons` = **0** (pour 4 cartes et 4 `class="cle"`) ; `class="cout` = **1** dans tout le fichier ; le pied de la source rend `cta6` = `['PRENDRE']` et `note6` = `['écarter une carte est ']`. La **CSS**, elle, n'a pas bougé : la capitale `P` de PRENDRE mesure **23 px** dans l'image pour les 22,3 px qu'impose `.cta6{font:…8.5px}` (`:5816`). Le retard est dans le **balisage** seul (coûts et suffixe « — 3 JETONS »), pas dans la feuille de style | laquelle des deux versions fait foi pour le coût |
| **A2** | ARBITRAGE | — | DÉJÀ APPLIQUÉ | Dock : `MARCHÉ` au canon, **`FILIÈRE`** en jeu ; et le marqueur d'onglet actif passe du point doré au-dessus du médaillon (canon) à un trait doré au-dessus du libellé | `crop-canon-dock.png` vs `crop-jeu-dock.png` | un renommage de navigation ne se tranche pas depuis une image |
| **A3** | ARBITRAGE | — | DÉJÀ APPLIQUÉ | Format de l'argent : `$ 24 850` au canon, **`10 000 €`** en jeu (devise et place du symbole). Les **valeurs** sont ASSUMÉES (compte neuf) ; le format, lui, diffère du canon | `crop-canon-argent.png` vs `crop-jeu-argent.png` | le canon de devise en vigueur |
| **S1** | ASSUMÉ | — | DÉJÀ APPLIQUÉ | Valeurs, nombre de cartes, bandeau différents de la maquette | rendu proprement : aucun libellé de repli, aucun trou ; `01/1`, `00`, `00` cohérents avec une carte servie | — |
| **S2** | ASSUMÉ | — | DÉJÀ APPLIQUÉ | Pied « La prendre / Plus tard » à la place de « PRENDRE — 3 JETONS » + note | rendu proprement : bouton au bon gabarit (fond (22,22,28) vs (22,25,27), liseré `#b08d3e`, or (242,201,106), encre 30 px = celle de la réf) ; `Plus tard` lisible à 8,00:1. Réserve de casse : voir E8 | l'état éteint du CTA (carte non abordable) : aucune capture |
| **S3** | ASSUMÉ | — | DÉJÀ APPLIQUÉ | Ligne `capability.x` absente | rendu proprement : aucun reliquat, aucune clé nue à l'écran dans les six captures | — |
| **S4** | ASSUMÉ | — | DÉJÀ APPLIQUÉ | Liste défilante | rendu proprement : ascenseur visible (colonne claire x1024..1032), butée atteinte (la planche « bas » montre bien la bordure basse de la carte, y1091..1093, invisible sans défilement), **fondu** de 27 px au bas de la fenêtre (y1096→1122 : (13,20,31) → (13,18,27) → (13,16,21) → (13,15,18)) au lieu d'une coupe franche — addition propre, cohérente avec un défilement | le geste de défilement lui-même (pas de paire T/T+1) |

---

## 5. Autres résolutions

**1080×2400 (cible, J03 et J05)** — rien de coupé, rien hors cadre, tout tient : liste 950..1602,
panneau 1636..1887, CTA 1920..2005, « Plus tard » 2051..2072, dock au-dessous. L'inventaire du
temps 2 est fait sur cette résolution.

**1080×1920 (J03)** — l'inventaire tient : mêmes boîtes, mêmes couleurs, mêmes proportions en % de
largeur (x est identique, aucun reflux horizontal). Deux faits propres à cette résolution :
- la fenêtre de liste tombe à 850..1122 (272 px) et **l'unique carte n'y tient pas** : sa bordure
  basse (et son rembourrage) sont hors fenêtre ; il faut défiler. Le journal l'annonce
  (« DÉBORDE et ATTEINT son bout »). **Aucun texte n'est coupé** : la dernière ligne finit à y1108,
  la fenêtre à 1122 ; dans la planche « bas », le titre reste entier (y871..915). Conséquence
  conjointe de **E2** (carte à 268 px au lieu de 209) et de **E19** (cadre réduit à 272 px ; la
  maquette en donnait 1045 à ce cadre et y logeait quatre cartes).
- pied et panneau restent entiers et au-dessus du dock (panneau 1156..1407, CTA 1440..1525).

**1080×1920 (J05)** — fenêtre de liste 850..1309, panneau 1342..1624, tous deux entiers. La boîte
« Palier » y est **coupée en bas** sans défilement (son fond s'arrête à la bordure 1306..1309), et
dans la planche « bas » la première ligne (« Rien ne s'ouvre pour l'instant. ») perd 5 px d'encre en
haut (34 px au lieu de 39). Les deux sont le comportement normal d'une liste défilée, pas un défaut
en soi — mais ni l'un ni l'autre ne se produirait sans le bloc E16.

**Chrome, aux deux résolutions** — identique au pixel près entre 1920 et 2400 pour la partie haute
(filet à y141..142 dans les six captures), dock ancré au bas.

---

## 6. Ce que je n'ai pas pu vérifier

1. **Ordre de lecture du mandat enfreint par moi** : j'avais ouvert la capture J03 (2400) avant
   d'écrire le temps 0. Le §0 a été écrit ensuite, sur la référence et sa source seules, mais il
   n'est pas « vierge » au sens strict — je le signale plutôt que de le taire.
2. **Les polices**, depuis une image, ne se nomment pas. Je constate des empattements présents ou
   absents (E1), pas une famille. Trancherait : `fc-match` sur la CSS et l'inventaire de l'atlas
   embarqué par le client.
3. **E15, E17, E18 reposent sur la SOURCE seule** : le cadre 113 n'a ni `.pann`, ni `.rien`, et le
   dossier donne le cadre 117 comme homologue « source seule ». Aucune image ne les départage.
4. **E12, E13, E14 (chrome)** : l'écran est monté « par le test de planche ». Je ne peux pas
   distinguer un défaut du shell d'un artefact du banc. Trancherait : une capture du même shell
   hors banc (écran Empire, par exemple).
5. **États de carte non capturés** : `pris`, `recule` (liseré rouge + phrase rouge), `mis de côté`,
   `hs` (opacité .46), carte non abordable (CTA éteint), condition non remplie (puce `×` rouge).
   Six états que la maquette dessine et qu'aucune des six captures ne montre.
6. **Animation** : le dossier dit qu'aucune paire T/T+1 n'est fournie ⇒ non vérifié. Je n'ai classé
   aucun pixel comme écart au motif qu'il bougerait, et je n'ai pas pu vérifier où tombe une image
   figée. La source du cadre 113 ne déclare pas de `@keyframes` propre à `.hrz6`.
7. **Le chemin joueur** (Plus → L'horizon) n'est pas exercé : rien n'est dit ici de la transition,
   ni de l'état de l'onglet actif pendant cette surimpression.
8. **Le flux de J03 est FABRIQUÉ** (une carte). Le rendu réel à 4-5 cartes, avec le défilement que
   E2 impose, n'est pas observable ici.
9. **Trois de mes propres mesures étaient fausses au premier passage** et sont refaites dans
   `mesures/11-complements.py` ; je les laisse visibles plutôt que de les effacer :
   (a) les chiffres du bandeau au canon — ma fenêtre descendait jusque dans la barre d'argent
   (y122..127), ce qui gonflait la hauteur de 34 à 62 px et faisait conclure à −53 % au lieu de
   −13 % (E14) ; (b) le profil de la lueur cyan — je passais une valeur de **y** au paramètre `x0`,
   si bien que le « profil » traversait le compteur 2 et une bordure (le finding tient, mais sur
   d'autres points, E5) ; (c) une hauteur de **capitale** comparée à une **encre de ligne**
   (E2, A1) : corrigé, le libellé de CTA de la référence rend 23 px de capitale, soit exactement
   ce que sa CSS impose — la feuille de style de la maquette n'a donc **pas** bougé, contrairement
   à ce que j'avais écrit en A1 ; seul son balisage est en retard.

---

## Annexes

### 1. Inventaire de la référence (fiches + couche globale)

Repères : image 1080×2102 ; `.ecran` à x≈4..1076 ; `.hrz6` y434..2096 (462 CSS × 3,6).

| id | catégorie | parent | bbox px (y) | forme / remplissage | texte |
|---|---|---|---|---|---|
| `R.cerne` | liseré | écran | 452..2078, x22..1057 | rect arrondi r≈11, bord 3 px (176,141,62) | — |
| `R.enseigne` | plaque | hrz6 | 481..646 (166 px) | rect, fond (12,18,29), bord (42,54,72), filet bas doré 7 px | — |
| `R.titre` | titre | enseigne | 513..560 | — | « L'horizon », encre 48 px, capitale 45 px, serif, (242,201,107), centré x534 |
| `R.soustitre` | texte | enseigne | 584..609 | — | « CE QUI S'OUVRE, ET À QUEL PRIX », **capitales**, encre 21 px, (185,173,146), x208..863 |
| `R.fen1..3` | fenêtres | hrz6 | 679..792 (114 px) | 3 boîtes, fond (13..16,21..26,29..34) avec lueur cyan interne, bord (42,54,72) | `02/5` cyan 41 px + `À PORTÉE` 18 px (138,151,156) |
| `R.elast` | cadre de liste | hrz6 | 825..1869 (1045 px) | fond (13,15,16), bord (42,54,72), ombre interne (bord à (9,11,12)) | — |
| `R.ct1` | carte | elast | 854..1062 (209 px) | fond (17,24,35), bord (42,54,72) | titre serif crème capitale **25 px** ; clé (122,131,141) 21 px ; 2 conditions encre **23 px** (185,173,146), puce (217,171,78) ; droite : `NEUF` (255,210,63) + `3 jetons` |
| `R.ct2` | carte | elast | 1078..1287 (210 px) | idem | `VU` + `5 jetons` |
| `R.ct3` | carte `.recule` | elast | 1302..1576 (275 px) | bord **(255,90,77)** | + phrase rouge « C'était à portée… » |
| `R.ct4` | carte | elast | 1592..1800 (209 px) | idem | `MIS DE CÔTÉ` + `12 jetons` |
| `R.cta` | bouton | pied | 1902..1995 (94 px) | fond (22,25,27), liseré doré | « PRENDRE — 3 JETONS » encre 30 px (242,201,107) |
| `R.note` | texte | pied | 2018..2037 | — | « écarter une carte est **définitif** » encre 20 px |

Couche globale : fond du panneau en dégradé vertical (17,24,34) → (11,16,21) → (15,19,21) ;
l'encre occupe la moitié haute du cadre de liste ; rythme vertical des frontières : 452 / 481 / 646 /
679 / 792 / 825 / 1869 / 1902 / 1995 / 2078, écarts inter-boîtes constants à 32 px.

### 2. Inventaire de la capture (J03 1080×2400, depuis ses pixels)

| id | catégorie | bbox px (y) | remplissage | texte |
|---|---|---|---|---|
| `J.bandeau` | chrome | 0..142 | filet doré y141..142 | `ARGENT` 19 px (185,173,146) ; `10 000 €` chiffres **27 px** (242,201,106) ; `JOUR 1` 21 px ; `Aube` 30 px ; ornement trait+boucle x≈67 |
| `J.jauge` | médaillon | ≈20..195 | anneau doré, Ø≈184 au centre x539,5 | `Froid` / `CHALEUR` |
| `J.losange` | ornement | 200..231, x514..565 | losange (176,141,61) | — *(au canon, un bandeau de message occupe cette place)* |
| `J.cerne` | liseré | 522..2381 | 3 côtés (176,141,62), **bas (41,36,32)** | — |
| `J.enseigne` | plaque | 551..733 (**183 px**) | (12,18,28), bord (42,53,73), filet bas doré 7 px | « L'horizon » encre 47 px / capitale 45 px (242,201,106) ; sous-titre « ce qui manque encore » **bas de casse**, encre 23 px (185,173,146) |
| `J.fen1..3` | fenêtres | 767..917 (**151 px**) | (13,13,22) **plat** | `01/1` cyan 41 px ; `À PORTÉE` 18 px **(185,173,146)** |
| `J.elast` | cadre de liste | 950..1602 (653 px) | (13,13,13), **sans ombre interne** | — |
| `J.ct1` | carte | 979..1246 (**268 px**) | (13,22,34), bord (42,53,73) | titre **sans-serif** capitale **35 px** (234,224,200) ; **description 2 lignes** encre 35/33 px ; 1 condition encre **35 px**, puce (185,173,146) ; **colonne droite vide** |
| `J.vide` | — | 1246..1600 | (13,13,13) | 354 px de cadre vide sous la carte |
| `J.pann` | panneau | 1636..1887 (252 px) | (13,22,34), bord (42,53,73) | **pas de surtitre** ; titre **or** (242,201,106) encre 45 px ; 2 lignes (185,173,146) encre 30/27 px |
| `J.cta` | bouton | 1920..2005 (86 px) | (22,22,28), liseré doré | « La prendre » encre 30 px (242,201,106) |
| `J.plustard` | geste | 2051..2072 | — | « Plus tard » encre 22 px (185,173,146) |
| `J.dock` | chrome | ≈2175..2341 | 4 cercles **vides** | `EMPIRE` (trait doré) `FAMILLE` `FILIÈRE` `PLUS`, encre 30 px |

Couche globale : dégradé de fond (15,22,33) → (10,14,21) → (14,19,22), conforme ; contrastes de 8,00
à 13,85:1 ; la part d'encre du cadre de liste est concentrée dans son tiers haut.

### 3. Correspondance des repères

- **Contenu** : réf 1080 px = 300 CSS = capture 1080 px ⇒ **×1,00 en x**, 1 px = 1 px.
  Vérifiée par `.cerne` (1626 px = 451,7 CSS pour 452 attendus), l'enseigne (166 px = 46,1 pour
  46,4) et le compteur (114 px = 31,7 pour 31,9). CSS → px de référence : **×3,6**.
- **Pas d'offset global en y** : `.hrz6` est figé à 462 CSS dans la référence et `.elast` est
  `flex:1` ; les hauteurs se comparent **boîte par boîte**, jamais par un décalage unique. Les
  origines utilisées : réf bord haut du `.cerne` y=452 ; J03/J05 2400 y=522 ; 1920 y=421.
- **Chrome** : canon 1176 px = 392 CSS ; capture 1080 px = 392 CSS ⇒ **canon × 0,9184**.
  Vérifiée par le filet du bandeau (153 → 141 attendu, 141 mesuré) et par l'ornement (74 → 68
  attendu, 67 mesuré).

### 4. Scripts et sorties

Chacun imprime la taille des images qu'il ouvre et porte son contrôle.

| script | sortie | ce qu'il mesure | contrôle |
|---|---|---|---|
| `mesures/01-reperes.py` | `01-reperes.out` | lignes et bordures dorées, 8 images | + largeur du cadre ; − hauteur du cadre (doit différer) |
| `mesures/02-pile.py` | `02-pile.out` | pile verticale des boîtes (runs de couleur, x=62) | + filet doré de 7 px des deux côtés ; − hauteur de `.elast` |
| `mesures/03-lignes.py` | `03-lignes.out` | lignes de texte, hauteur d'encre, couleur de pic | + « L'horizon » (même texte, même serif) |
| `mesures/04-carte.py` | `04-carte.out` | structure du cadre de liste, carte par carte | + largeur de carte identique (920 px) |
| `mesures/05-lignes-carte.py` | `05-lignes-carte.out` | lignes **dans** la carte, capitales glyphe à glyphe, colonne droite | + même fond de carte des deux côtés ; − la colonne droite de la réf **doit** rendre de l'encre |
| `mesures/06-crops.py` | `06-crops.out` + `crop-*.png` | découpes 1:1 (aucun redimensionnement) | — |
| `mesures/07-couleurs.py` | `07-couleurs.out` | liseré 4 côtés, lueur cyan, puce, ombre interne, dégradé | + liseré du haut ; − liseré du bas |
| `mesures/08-chrome.py` | `08-chrome.out` | bandeau, jauge, dock contre le canon (×0,9184) | + filet du bandeau 153 → 141 |
| `mesures/09-contraste-1920.py` | `09-contraste-1920.out` | contrastes WCAG (encre de pic) + bornes à 1920 | + `#f2c96b` sur `#16191b` = 11,22:1 ; − gris sur lui-même = 1,00:1 |
| `mesures/10-1920-coupe.py` | `10-1920-coupe.out` | ce qui est coupé à 1920, ascenseur, fondu | + témoin non coupé à 2400 |
| `mesures/11-complements.py` | `11-complements.out` | toutes les grandeurs de §3 sans script propre, et reprise des trois mesures fautives (§6.9) | + capitale `L` de « L'horizon » 45/45 ; − capitale `D` du titre de carte, qui doit différer |

Deux comptes sur la source (occurrences de `class="cout`, `jetons`, `class="etiq`, et couleurs en
ligne des `.pann b` des cadres 114-118) ont été faits par `python3 -I -c` sur
`ecrans-brennar-6.html` ; leurs résultats sont cités tels quels dans la table §3.

### 5. Sorties collées des trois scripts décisifs

Les dix sorties sont conservées telles quelles dans `mesures/*.out`. Les trois qui portent
les écarts de tête sont reproduites ici (aucun écart n'est classé BLOQUANT).

**05 — lignes dans la carte, capitales, colonne droite**

```
--- reference-1080x2102.png taille=1080x2102
  [REF carte 1 entiere] x115..1000 y858..1059 fond_lum=23.3 -> 1 ligne(s)
     y   858.. 1058 h=201  x  118.. 997 larg= 880  pic=(234, 224, 200) n=12958
  [REF carte 1 colonne gauche] x115..790 y858..1059 fond_lum=23.3 -> 4 ligne(s)
     y   884..  910 h= 27  x  118.. 468 larg= 351  pic=(234, 224, 200) n=3569
     y   929..  949 h= 21  x  118.. 433 larg= 316  pic=(122, 131, 141) n=1605
     y   972..  994 h= 23  x  126.. 587 larg= 462  pic=(185, 173, 146) n=2633
     y  1008.. 1031 h= 24  x  126.. 674 larg= 549  pic=(185, 173, 146) n=3165
  [REF carte 1 colonne droite (etiq + cout)] x800..1000 y858..1059 fond_lum=23.3 -> 1 ligne(s)
     y   858.. 1058 h=201  x  849.. 997 larg= 149  pic=(255, 210, 63) n=1986
  glyphes REF :
     L de « L'horizon » (titre d'ecran): y 515..559  hauteur=45 px (fond_lum=18.4)
     L de « Le second couteau » (titre de carte): y 885..909  hauteur=25 px (fond_lum=23.3)
     ligne de condition 1 (encre complete): y 972..994  hauteur=23 px (fond_lum=23.3)

--- J03_HorizonPied_cbdae41a5_b64537793ca928205ab61b50e3226110b6f21e243_1080x2400.png taille=1080x2400
  [J03 carte 1 entiere] x115..1000 y983..1243 fond_lum=21.0 -> 4 ligne(s)
     y  1023.. 1068 h= 46  x  123.. 845 larg= 723  pic=(234, 224, 200) n=11169
     y  1084.. 1118 h= 35  x  119.. 956 larg= 838  pic=(185, 173, 146) n=6349
     y  1126.. 1158 h= 33  x  120.. 409 larg= 290  pic=(185, 173, 146) n=2180
     y  1175.. 1209 h= 35  x  122.. 768 larg= 647  pic=(185, 173, 146) n=4832
  [J03 carte 1 colonne droite (meme zone)] x800..1000 y983..1243 fond_lum=21.0 -> 2 ligne(s)
     y  1032.. 1058 h= 27  x  800.. 845 larg=  46  pic=(234, 224, 200) n=747
     y  1086.. 1118 h= 33  x  800.. 956 larg= 157  pic=(185, 173, 146) n=1145
  glyphes J03 :
     L de « L'horizon » (titre d'ecran): y 604..648  hauteur=45 px (fond_lum=18.7)
     D de « Des consignes plus longues » (titre de carte): y 1024..1058  hauteur=35 px (fond_lum=21.0)
     ligne de condition (encre complete): y 1175..1209  hauteur=35 px (fond_lum=21.0)

--- J05_HorizonVide_cbdae41a5_b64537793ca928205ab61b50e3226110b6f21e243_1080x2400.png taille=1080x2400
  [J05 elast entier] x60..1020 y953..1786 fond_lum=13.0 -> 7 ligne(s)
     y   985.. 1023 h= 39  x  245.. 834 larg= 590  pic=(185, 173, 146) n=4905
     y  1046.. 1084 h= 39  x  241.. 838 larg= 598  pic=(185, 173, 146) n=5084
     y  1149.. 1175 h= 27  x  122.. 274 larg= 153  pic=(234, 224, 200) n=1047
     y  1199.. 1228 h= 30  x  159.. 942 larg= 784  pic=(185, 173, 146) n=5265
     y  1246.. 1272 h= 27  x  122.. 263 larg= 142  pic=(234, 224, 200) n=1057
     y  1297.. 1322 h= 26  x  122.. 264 larg= 143  pic=(234, 224, 200) n=1065
     y  1347.. 1373 h= 27  x  122.. 263 larg= 142  pic=(234, 224, 200) n=1092
```

**07 — liseré, lueur cyan, puce, ombre interne, dégradé de fond**

```
--- reference-1080x2102.png 1080x2102
--- J03_HorizonPied_cbdae41a5_b64537793ca928205ab61b50e3226110b6f21e243_1080x2400.png 1080x2400
A. liseré doré du cadre (.cerne) — mediane sur 3 px d'epaisseur
   REF  haut  y452..455 x300..800 : (176, 141, 62)
   REF  bas   y2076..2079 x300..800: (176, 141, 62)
   REF  gauche x21..24 y900..1500  : (176, 141, 62)
   REF  droite x1056..1059 y900..1500: (176, 141, 62)
   JEU  haut  y522..525 x300..800  : (176, 141, 62)
   JEU  bas   y2378..2382 x300..800: (41, 36, 32)
   JEU  gauche x18..24 y900..1500  : (176, 141, 62) (pic)
   JEU  droite x1055..1062 y900..1500: (176, 141, 62) (pic)
   JEU  bas (pic sur 8 px) x300..800 y2374..2386 : (41, 36, 32)

B. lueur cyan interne des compteurs (.fen box-shadow inset #7fd4d91f)
   profil horizontal au milieu du compteur 1, de son bord gauche vers le centre
   REF y=786 : [(681, (17, 27, 34)), (685, (18, 28, 35)), (691, (19, 29, 37)), (699, (35, 36, 34)), (719, (42, 54, 72)), (759, (15, 23, 30)), (829, (15, 23, 30))]
   JEU y=908 : [(769, (13, 13, 22)), (773, (13, 13, 22)), (779, (13, 13, 22)), (787, (13, 13, 22)), (807, (13, 13, 22)), (847, (13, 13, 22)), (917, (13, 13, 22))]
   REF  centre du compteur 1 (loin des bords) : (16, 26, 34)
   JEU  centre du compteur 1 (loin des bords) : (13, 13, 22)

C. puce « · » des conditions
   REF  x126..136 y972..994 pic : (217, 171, 78)
   JEU  x122..136 y1175..1209 pic: (185, 173, 146)

D. fond du cadre de liste (.elast #0d0f10) — bord puis centre
   REF  bord gauche x56..70 y1000..1200 : (9, 11, 12)
   REF  entre deux cartes x400..700 y1066..1076 : (13, 15, 16)
   JEU  bord gauche x56..70 y1300..1500 : (13, 13, 13)
   JEU  centre du vide x400..700 y1350..1550 : (13, 13, 13)

E. fond du panneau (.hrz6 : radial dore en haut, cyan en bas) — marge gauche x30..44
   REF : [(470, (17, 24, 34)), (560, (16, 23, 33)), (660, (16, 22, 32)), (800, (15, 21, 30)), (1100, (13, 18, 26)), (1500, (11, 16, 21)), (1800, (14, 18, 21)), (1950, (15, 19, 21)), (2050, (15, 19, 21))]
   JEU : [(540, (15, 22, 33)), (630, (14, 21, 32)), (740, (14, 20, 31)), (880, (14, 20, 30)), (1200, (12, 17, 26)), (1700, (10, 14, 21)), (2000, (13, 18, 21)), (2150, (14, 19, 22)), (2330, (13, 19, 30))]
```

**08 — chrome contre le canon du HUD**

```
--- hud-canon-1176.png 1176x2091
--- J03_HorizonPied_cbdae41a5_b64537793ca928205ab61b50e3226110b6f21e243_1080x2400.png 1080x2400
A. bandeau — canon (px canon) puis jeu (px jeu) et jeu attendu = canon x0,9184
   canon ARGENT (libelle): y 32..69 h=38  x 48..228 l=181  pic=(242, 201, 107) fond=22.6
   jeu   ARGENT (libelle): y 27..59 h=33  x 44..150 l=107  pic=(185, 173, 146) fond=15.3
   canon valeur argent: y 70..124 h=55  x 40..269 l=230  pic=(242, 201, 107) fond=23.4
   jeu   valeur argent: y 60..97 h=38  x 30..191 l=162  pic=(242, 201, 106) fond=18.2
   canon barre d'argent (sous la valeur): y 122..127 h=6  x 48..269 l=222  pic=(217, 171, 78) fond=24.3
   jeu   meme zone: AUCUNE ENCRE (fond=18.9)
   canon aile droite: y 38..107 h=70  x 832..1139 l=308  pic=(234, 224, 200) fond=25.6
   jeu   aile droite: y 28..98 h=71  x 935..1033 l=99  pic=(234, 224, 200) fond=16.7

B. jauge ronde : extremes dores sur une ligne horizontale au centre du cercle
   canon y=120 : anneau dore x 492..683  diametre=192  centre=587.5
   jeu y=110 : anneau dore x 448..631  diametre=184  centre=539.5
   jeu : losange dore sous la jauge ?
   jeu   zone sous la jauge: y 200..231 h=32  x 514..565 l=52  pic=(176, 141, 61) fond=10.6
   canon meme zone (x/0,9184): y 219..271 h=53  x 552..623 l=72  pic=(217, 171, 78) fond=61.7

C. dock — distance au BAS de l'image
   canon libelles du dock: y 1961..2030 h=70  x 226..947 l=722  pic=(185, 173, 146) fond=16.4
      canon : bas-61 px  => attendu en jeu bas-56 px
   jeu   libelles du dock: y 2312..2341 h=30  x 208..854 l=647  pic=(185, 173, 146) fond=18.5
      jeu   : bas-59 px
   medaillons : encre a l'interieur du 1er cercle (icone)
   canon icone 1 (interieur du cercle): y 1865..1939 h=75  x 225..302 l=78  pic=(199, 199, 199) fond=27.2
   jeu   icone 1 (interieur du cercle): AUCUNE ENCRE (fond=25.5)
   canon icone 2: y 1865..1934 h=70  x 430..495 l=66  pic=(199, 199, 199) fond=26.2
   jeu   icone 2: AUCUNE ENCRE (fond=25.5)
```

**11 — compléments et reprise des trois mesures fautives**

```
--- reference-1080x2102.png 1080x2102
--- J03_HorizonPied_cbdae41a5_b64537793ca928205ab61b50e3226110b6f21e243_1080x2400.png 1080x2400
--- J05_HorizonVide_cbdae41a5_b64537793ca928205ab61b50e3226110b6f21e243_1080x2400.png 1080x2400
--- hud-canon-1176.png 1176x2091
A. (a) BANDEAU : bandes dorees ligne a ligne, pour separer chiffres et barre d'argent
     canon, colonne des chiffres « 24 » (x92..180) :
        bande y 66..99 h=34 (max 37 px/ligne)
        bande y 122..127 h=6 (max 88 px/ligne)
     canon, bloc entier (chiffres + barre) (x48..270) :
        bande y 63..103 h=41 (max 80 px/ligne)
        bande y 122..127 h=6 (max 151 px/ligne)
     jeu, colonne des chiffres « 00 » (x96..170) :
        bande y 71..97 h=27 (max 30 px/ligne)
   aile droite : un seul glyphe, hors de la ligne du dessus
     canon, « 2 » de 21:40: y 77..106  HAUTEUR=30 px  x 1023..1051 (fond=26.1)
     jeu, « A » de Aube: y 70..98  HAUTEUR=29 px  x 935..967 (fond=17.4)
     canon, « J » de JOUR: y 43..65  HAUTEUR=23 px  x 836..864 (fond=25.1)
     jeu, « J » de JOUR: y 28..48  HAUTEUR=21 px  x 955..979 (fond=16.0)

B. (b) LUEUR CYAN des compteurs : grille de points DANS le compteur 1, loin du texte
   REF  compteur 1 : boite y679..792 ; JEU : boite y767..917 ; meme x (echelle 1:1)
   REF : bande sans texte y746..754
      x+6 du bord gauche : (14, 21, 29)  x+30 : (9, 14, 22)  centre (x204) : (15, 25, 34)  x-6 du bord droit : (15, 24, 31)
      juste au-dessus du bord bas (y-8) : (14, 23, 30)  ; milieu de boite, colonne vide (x=330) : (9, 14, 22)
   JEU : bande sans texte y855..861
      x+6 du bord gauche : (13, 13, 22)  x+30 : (13, 13, 22)  centre (x204) : (13, 13, 22)  x-6 du bord droit : (13, 13, 22)
      juste au-dessus du bord bas (y-8) : (13, 13, 22)  ; milieu de boite, colonne vide (x=330) : (13, 13, 22)

C. (c) CAPITALE contre CAPITALE, hauteur d'x contre hauteur d'x
   capitales :
     REF  « L » de L'horizon (titre d'ecran): y 515..559  HAUTEUR=45 px  x 332..359 (fond=18.4)
     JEU  « L » de L'horizon (titre d'ecran): y 604..648  HAUTEUR=45 px  x 331..361 (fond=18.7)
     REF  « L » de Le second couteau (titre de carte): y 885..909  HAUTEUR=25 px  x 118..144 (fond=23.3)
     JEU  « D » de Des consignes (titre de carte): y 1024..1058  HAUTEUR=35 px  x 123..159 (fond=21.0)
     JEU  « V » de Vos ordres (description): y 1087..1112  HAUTEUR=26 px  x 120..157 (fond=21.0)
     JEU  « V » de Vous avez (condition): y 1177..1202  HAUTEUR=26 px  x 155..190 (fond=21.0)
     JEU  « C » de Ce qui s'ouvre (titre de panneau): y 1673..1708  HAUTEUR=36 px  x 85..129 (fond=21.0)
     JEU  « L » de Les cartes (titre de panneau): y 1894..1929  HAUTEUR=36 px  x 85..129 (fond=21.0)
     JEU  « P » de Palier 2: y 1150..1175  HAUTEUR=26 px  x 154..187 (fond=21.0)
     REF  « P » de PRENDRE (libelle du CTA): y 1935..1957  HAUTEUR=23 px  x 326..355 (fond=24.5)
     JEU  « L » de La prendre (libelle du CTA): y 1951..1973  HAUTEUR=23 px  x 433..461 (fond=22.4)
   hauteurs d'x (lettre ronde sans jambage) :
     REF  « u » de « un lieutenant » (condition): y 977..990  HAUTEUR=14 px  x 151..161 (fond=23.3)
     JEU  « o » de « Vous » (condition): y 1184..1202  HAUTEUR=19 px  x 196..211 (fond=21.0)
     REF  « d » ? fenetre de controle, ligne 2 de la carte 1: y 1017..1021  HAUTEUR=5 px  x 126..130 (fond=23.3)
   encre de ligne entiere (hampe haute -> jambage bas), condition :
     REF  « un lieutenant qui tient depuis dix jours »: y 972..994  HAUTEUR=23 px  x 151..587 (fond=23.3)
     JEU  « Vous avez traite assez d'exceptions. »: y 1175..1209  HAUTEUR=35 px  x 155..768 (fond=21.0)

D. boite des PALIERS (J05) et centrage du bloc de l'etat vide
   fond (13,22,34) sur x=500 : y 1107..1417 (h=311) ; sur y=1250 : x 75..1004 (l=930)
   .elast interieur 956..1786, centre 1371 ; bloc 979..1417 centre 1198 ; vide sous le bloc = 369 px

E. 1080x1920 : piles verticales et fondu du bas de la fenetre de liste
   J03_1920 x=62  (1080x1920)
      y   840..  849 n=  10 rgb=(13, 19, 28)
      y   850..  852 n=   3 rgb=(42, 53, 73)
      y   853.. 1119 n= 267 rgb=(13, 13, 13)
      y  1120.. 1121 n=   2 rgb=(22, 26, 35)
      y  1123.. 1155 n=  33 rgb=(11, 15, 23)
      y  1156.. 1158 n=   3 rgb=(42, 53, 73)
      y  1159.. 1229 n=  71 rgb=(13, 22, 34)
   J03_1920 x=90 (sur la carte, fondu)  (1080x1920)
      y  1080.. 1099 n=  20 rgb=(13, 20, 31)
      y  1100.. 1111 n=  12 rgb=(13, 18, 27)
      y  1112.. 1120 n=   9 rgb=(13, 16, 21)
      y  1121.. 1122 n=   2 rgb=(13, 15, 18)
      y  1123.. 1129 n=   7 rgb=(11, 15, 23)
   J03_1920B x=90  (1080x1920)
      y   840..  849 n=  10 rgb=(16, 21, 28)
      y   850.. 1090 n= 241 rgb=(13, 22, 34)
      y  1091.. 1093 n=   3 rgb=(42, 53, 73)
      y  1094.. 1119 n=  26 rgb=(13, 13, 13)
      y  1120.. 1122 n=   3 rgb=(42, 53, 73)
      y  1123.. 1155 n=  33 rgb=(11, 15, 23)
      y  1156.. 1158 n=   3 rgb=(42, 53, 73)
      y  1159.. 1197 n=  39 rgb=(13, 22, 34)
      y  1198.. 1223 n=  26 rgb=(242, 201, 106)
      y  1224.. 1229 n=   6 rgb=(13, 22, 34)
   J05_1920 x=62  (1080x1920)
      y   840..  849 n=  10 rgb=(13, 19, 28)
      y   850..  852 n=   3 rgb=(42, 53, 73)
      y   853.. 1305 n= 453 rgb=(13, 13, 13)
      y  1306.. 1309 n=   4 rgb=(29, 36, 49)
      y  1310.. 1341 n=  32 rgb=(10, 14, 21)
      y  1342.. 1344 n=   3 rgb=(42, 53, 73)
      y  1345.. 1620 n= 276 rgb=(13, 22, 34)
      y  1621.. 1624 n=   4 rgb=(42, 53, 73)
      y  1625.. 1728 n= 104 rgb=(14, 19, 22)
      y  1729.. 1897 n= 169 rgb=(13, 19, 30)
      y  1899.. 1901 n=   3 rgb=(41, 36, 32)
      y  1902.. 1918 n=  17 rgb=(14, 20, 30)
```
