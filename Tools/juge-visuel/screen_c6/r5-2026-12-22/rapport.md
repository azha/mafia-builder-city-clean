# Juge visuel ⊥ — ㊱ L'horizon des possibles (screen_c6) — r5 — 2026-12-22

Juge à contexte vierge. Ni le code du client, ni les notes d'implémentation, ni les dossiers ou
rapports de r1-r4 n'ont été ouverts. Référence : `reference-1080x2102.png` (cadre **#113**) et,
pour l'état vide, la **source seule** du cadre **#117**.

**Indices de cadres vérifiés** avant toute mesure, avec la numérotation officielle du dépôt
(`Tools/juge-visuel/verifier-indices-cadres.py` : ordre d'apparition du littéral exact
`<div class="cadre">`, 177 cadres) : #113 = « L'horizon — ce qui s'ouvre », #117 = « Rien à
l'horizon ». Le piège connu du « +5 » (182 occurrences si l'on compte aussi `class="cadre-b"`)
a été écarté : avec le littéral exact, le dossier tombe juste.

---

## Verdict : **NON APPROUVÉ**

Le contenu, le gabarit et la géométrie sont justes au pixel près ; ce qui manque est la **matière**
de la maquette — le halo cyan des compteurs, les capitales des surtitres, la teinte froide des
libellés —, des écarts A/B qui se concentrent tous sur la même rangée d'instruments. Deux points
appellent en plus un **ruling** avant toute correction : le panneau d'explication de l'état cartes
(V9) et le prix par carte (A4), où l'image qui fait autorité et sa source se contredisent.

---

## Contrôle positif — ce que l'instrument trouve ÉGAL

Tous les jetons CSS de la feuille `chassis6.py` sont **retrouvés exactement** sur l'image de
référence (c'est ce qui valide l'instrument avant d'accuser la capture) : `#f2c96b` titre,
`#2a3648` liseré, `#111823` fond de carte, `#8a979c` libellé, `#7fd4d9` chiffre, `#d9ab4e` puce,
`#eae0c8` titre de carte, `#7a838d` clé, `#16191b` fond de CTA, `#b08d3e` or du cerne.

| # | grandeur | référence | jeu (J03/J05 1080×2400) | Δ |
|---|---|---|---|---|
| 1 | largeur du cerne (étalon) | 1038 px | 1044 px | +6 px = **0,56 % de 1080** |
| 2 | liseré haut de l'enseigne sous le cerne | 2,79 %L | 2,78 %L | 0,01 %L |
| 3 | largeur de la carte | 980 px (94,41 %L) | 986 px (94,44 %L) | 0,03 %L |
| 4 | titre « L'horizon » — encre / couleur | h 48 px · `#f2c96b` | h 47 px · `#f2c96a` | 1 px · 1/255 |
| 5 | titre de carte — hauteur de capitale / couleur | 25 px · `#eae0c8` | 25 px · `#eae0c8` | 0 |
| 6 | étiquette d'état « VU » | 33×16 px · `#8a979c` · 24 px sous le liseré | 33×15 px · `#8a979c` · 24 px | 1 px |
| 7 | chiffre de compteur — couleur | `#7fd4d9` | `#7fd4d9` | 0 |
| 8 | liseré de boîte | `#2a3648` | `#2a3549` | ≤ 1/255 |
| 9 | fond de carte et fond du `.pann` | `#111823` | `#0d1622` | ≤ 4/255 |
| 10 | fond de la liste `.elast` | `#08090a`–`#0b0d0e` | `#0d0d0d` | ≤ 5/255 |
| 11 | CTA : fond / liseré or / libellé / capitale | `#16191b` · `#b08d3e` · `#f2c96b` · 23 px | `#16161c` · `#b08d3d` · `#f2c96a` · 23 px | ≤ 3/255 · 0 px |
| 12 | texte de condition — couleur / encre | `#b9ad92` · h 24 px | `#b9ad92` · h 24 px | 0 |
| 13 | dégradé de fond du panneau (haut/milieu/bas) | `#111822` → `#0b1016` → `#0f1314` | `#0f1621` → `#0a0f17` → `#0e1318` | ≤ 4/255 |
| 14 | message `.rien` (état vide) | jeton `#7a838d`, corps 8 px déclaré | `#7a838d`, capitale 22 px = 8,2 CSS | 2,5 % |
| 15 | étalon capitale ÷ corps (2 éléments de corps connu) | 0,751 (CTA 8,5 px) / 0,739 (titre 9,4 px) | — | 1,6 % |
| 16 | contrastes WCAG, tous les textes des deux états | ≥ 4,5:1 | ≥ 4,5:1 (min **5,05:1**) | doctrine tenue |
| 17 | 1080×1920 J05 haut vs bas, **hors** fenêtre de liste | — | **0 px** différent (y 0..850) | défilement propre |

Scripts : `mesures/01`…`mesures/11`. Chacun imprime la taille des fichiers ouverts.

---

## 0. L'écran, tel que la maquette le dit

**But.** Voir les possibilités que la famille peut ouvrir, ce que chacune coûte et ce qui lui
manque encore, puis en prendre une ou la remettre à plus tard. Sans carte, comprendre pourquoi.

**Ordre de lecture.** (1) La plaque d'enseigne — « L'horizon » en or sérif interlettré, seule
tache chaude de la moitié haute, soulignée d'un trait d'or de 2 px ; (2) la **rangée de trois
fenêtres** — gros chiffres cyan allumés sur noir, le seul endroit de l'écran qui brille ; (3) la
**liste de cartes**, bloc le plus large et le plus dense ; (4) le panneau d'explication puis le
CTA d'or au pied.

**Zones.** chrome du shell (hors écran) · plaque d'enseigne · rangée d'instruments (3 fenêtres) ·
fenêtre de liste `.elast` (sur fond presque noir, plus sombre que les cartes) · panneau
d'explication `.pann` (surtitre, titre sérif, corps) · pied (CTA cerclé d'or + note).

**Traits d'identité.** (a) le cerne d'or inset qui cadre tout l'écran ; (b) les **compteurs
allumés** : halo cyan interne dans la boîte, halo cyan autour des chiffres ; (c) le registre
**petites capitales interlettrées** pour tout ce qui étiquette (surtitres, libellés, états, CTA),
en gris froid `#8a979c`, face au corps de texte beige `#b9ad92` ; (d) la liste plus **noire** que
les cartes qu'elle contient ; (e) l'or réservé au titre, au cerne et au CTA.

---

## 4. Lecture globale — l'écran en jeu se lit-il comme la maquette ?

Oui pour la structure, non pour la matière. Le but est immédiatement lisible, l'ordre de lecture
est conservé (plaque → compteurs → liste → explication → CTA), les cinq zones sont là, à la bonne
largeur et au bon rang, et chaque gabarit de texte retombe sur la taille déclarée par la feuille
de style (titre de carte 9,3 CSS pour 9,4 ; titre du `.pann` 12,7 pour 13 ; CTA 8,6 pour 8,5).
Le fond du panneau, son dégradé, le cerne, les liserés, les fonds de carte et tous les contrastes
sont dans la tolérance. C'est un écran fidèle.

Ce qui l'éloigne tient en une phrase : **la rangée d'instruments s'est éteinte**. Dans la maquette
les trois fenêtres sont rétro-éclairées — le fond de boîte est relevé de 3 à 16/255 vers le cyan
par un halo interne, et chaque chiffre porte un halo mesurable jusqu'à 14 px. En jeu les trois
boîtes sont un aplat **parfaitement plat** (Δ = 0 sur toute leur largeur, Δ = 0 autour des
chiffres) : elles ne sont plus des cadrans, ce sont des rectangles noirs. Dans le même geste les
libellés passent du gris froid `#8a979c` au beige chaud `#b9ad92` — la famille de teinte bascule —
et le dénominateur « /1 », gris dans la maquette pour s'effacer derrière le chiffre, devient cyan
et se colle à lui. La deuxième chose que l'œil rencontre a donc changé de nature.

Le troisième écart touche le registre typographique : la maquette met en **capitales
interlettrées** tout ce qui étiquette. En jeu, les libellés de compteur et l'étiquette « VU » le
sont bien — mais le sous-titre de la plaque (« ce qui s'ouvre, et à quel prix », « Rien à
l'horizon »), le surtitre du panneau d'explication (« pourquoi c'est vide ») et le CTA (« La
prendre ») ne le sont pas. L'écart est **sélectif**, donc visible sans la maquette : sur la même
image, deux lignes de petites capitales se trouvent juste sous une ligne qui ne l'est pas.

Le grand vide noir sous l'unique carte, lui, **n'est pas un écart** : `.elast` est `flex:1` dans
la maquette aussi, et le dossier assume le nombre de cartes. Deux choses, en revanche, ne sont
assumées nulle part et que je ne peux pas trancher seul : l'état cartes du jeu porte un **panneau
d'explication** que le cadre #113 n'a pas (le seul témoin qui l'associe à des cartes, #115, est
fourni sans image), et il a **perdu le prix par carte** que l'image de référence affiche sur
chacune — alors que la source du même cadre, elle, ne l'a plus.

**Les trois écarts de tête**, par impact perçu : ① compteurs éteints (halo interne + halo des
chiffres absents, V1-V2) ; ② registre des petites capitales perdu sur le sous-titre de plaque et
le surtitre de panneau, alors qu'il tient sur les libellés de compteur et sur « VU » (V4, V4b) ;
③ libellés de compteur passés du gris froid au beige chaud (V3, V3b).

---

## 3. Écarts

Format imposé par `dossier.md`. **Classe** : A/B = perçu par un joueur ; C = pixel ou nuance.
**Critère** : *DÉJÀ APPLIQUÉ* = critère écrit dans le mandat ou dans `dossier.md` (tolérances,
doctrine, liste des assumés) ; *NOUVEAU* = critère introduit par ce rapport.

| id | gravité | classe | critère | écart | mesure | non vérifié |
|---|---|---|---|---|---|---|
| **V1** | MAJEUR | **A/B** | DÉJÀ APPLIQUÉ (tolérance couleur 6/255 ; « une garde sur les paramètres n'est pas une garde sur l'effet ») | Les trois fenêtres de compteur ont perdu leur **halo cyan interne** (`box-shadow: inset 0 0 10px #7fd4d91f`) : la maquette a des cadrans allumés, le jeu des rectangles plats. | `11-matiere.py` (a), profil horizontal de 22 sondes dans la fen. 2, **hors de l'aplomb des chiffres**. Réf : `#111c23` au bord, `#0d151d` à l'écart du bord — soit **(+7,+14,+13)** et **(+3,+7,+7)** au-dessus du jeton `#0a0e16` ; Δ(bord−milieu) = (+4,+7,+6). Jeu : **`#0d0d16` sur les 22 sondes**, (+3,−1,0) du jeton, Δ(bord−milieu) = **(0,0,0)**. Contrôle négatif : la même sonde sur un aplat de carte réf rend 64 fois `#111823`, Δ = 0. | — |
| **V2** | MAJEUR | **A/B** | DÉJÀ APPLIQUÉ (même règle) | Le **halo des chiffres** (`text-shadow: 0 0 8px #7fd4d999`) est absent : les chiffres cyan ne rayonnent plus. | `11-matiere.py` (b), anneaux autour du chiffre de la 3ᵉ fenêtre. Réf : Δ/jeton = **(+10,+18,+18)** à 4 px, (+7,+13,+14) à 8 px, (+4,+9,+8) à 14 px — décroissance monotone ; et **(+9,+16,+17)** 10 px au-dessus du chiffre de la fen. 2 (pic du halo, profil (a)). Jeu : **(0,0,0)** à 4, 8, 14 et 22 px. | — |
| **V3** | MAJEUR | **A/B** | DÉJÀ APPLIQUÉ (tolérance de couleur d'aplat 6/255 ; règle « nommer la **famille** de teinte quand elle change ») | Les **libellés des trois compteurs** changent de famille de teinte : gris froid → beige chaud. | `04-compteurs.py`, mode des pixels d'encre, 3 fenêtres × 2 états (6 mesures concordantes) : réf `#8a979c` (= jeton CSS), jeu **`#b9ad92`**, Δ = **(+47,+22,−10)** ; contraste 5,97:1 → 8,70:1. | — |
| **V3b** | MINEUR | **A/B** | DÉJÀ APPLIQUÉ (même règle) | **Même substitution** sur le surtitre du `.pann` de l'état vide : `#8a979c` → `#b9ad92`. Même cause que V3 : le jeton gris d'étiquette n'est pas employé. | `05-carte-pann-pied.py` : surtitre `.pann` J05, mode `#b9ad92`, bbox 286×20 px. | **Témoin = la CSS du cadre #117, pas une image** (#117 est fourni « source seule »). |
| **V4** | MAJEUR | **A/B** | DÉJÀ APPLIQUÉ (fiche `texte` du mandat : contenu, hauteur de capitale, graisse, **casse**, couleur, alignement) | Le **sous-titre de la plaque** n'est pas en capitales : `text-transform:uppercase` de `.hrz6 .enseigne i` non rendu. Réf « CE QUI S'OUVRE, ET À QUEL PRIX » ; jeu « ce qui s'ouvre, et à quel prix » (J03) et « Rien à l'horizon » (J05). **Sélectif** : `.fen>span` et `.ct .etiq` **sont** en capitales dans la même image. | `03-lignes.py` : réf bande d'encre y 584..609, **h = 26 px sans descendante** (bande de capitales pleine) ; jeu y 666..689, h = 24 px **avec hampes et descendantes** (q, p, l). Couleur `#b9ad92` et interlettrage conservés des deux côtés ; seule la casse diffère. Planche : `mesures/planche-sous-titres.png`. | — |
| **V4b** | MINEUR | **A/B** | DÉJÀ APPLIQUÉ (même fiche) | **Même cause que V4** sur le surtitre du `.pann` de l'état vide : « pourquoi c'est vide » en minuscules, là où `.hrz6 .pann i` déclare `text-transform:uppercase`. | `06-echelles-texte.py` : J05, bande y 1854..1873, h = 20 px **avec descendantes** (p, q) ; la maquette rendrait une bande de capitales pleine. | **Témoin = la CSS du cadre #117, pas une image.** |
| **V5** | MINEUR | C | DÉJÀ APPLIQUÉ (tolérance couleur) | Le dénominateur « /n » du 1ᵉʳ compteur reste **cyan** au lieu du gris : « 01/1 » se lit d'un bloc au lieu de « 01 » détaché de « /1 ». Même cause que V3 (jeton gris non employé). | `07-details.py` : réf « /5 » = `#8a979c` (style en ligne de la maquette), jeu « /1 » = **`#7fd4d9`**. | La **taille** relative du « /n » n'est pas mesurée : la bbox de la référence mord sur le « 2 » voisin. |
| **V6** | MINEUR | C | DÉJÀ APPLIQUÉ (tolérance couleur) | La **puce de condition tenue** perd son or : `#d9ab4e` → `#b9ad92`. Dans la maquette la puce d'or marque « condition tenue » (face au `×` rouge d'une condition manquante) ; en jeu c'est un point neutre. | `07-details.py` : mode des pixels de la puce, réf `#d9ab4e`, jeu `#b9ad92`. | La **taille** de la puce n'est pas opposable : les deux bbox (5×5 réf, 29×17 jeu) mélangent glyphe et frange ; `06` donne 3 px de haut pour celle du jeu. |
| **V7** | MINEUR | C | DÉJÀ APPLIQUÉ (tolérance d'espacement ≤ 10 %) | Les **fenêtres de compteur sont 31,6 % plus hautes** que la maquette, à encre identique : c'est le rembourrage, pas le texte. | `02`+`04` : boîte 114 px (10,98 %L) réf → **150 px (14,37 %L)** jeu. Encre : chiffre 43→41 px, libellé 19→18 px (égaux). Rembourrage haut 20→45 px, bas 17→37 px, interligne chiffre/libellé 16→**10** px. | — |
| **V8** | MINEUR | C | DÉJÀ APPLIQUÉ (tolérance d'espacement) | La **plaque d'enseigne est 10,2 % plus haute** : 166 px (15,99 %L) → 183 px (17,53 %L), soit +1,54 %L. Encre du titre égale (48→47 px). | `02-rythme.py` : réf liseré 481 → fin du trait d'or 646 ; jeu 551 → 733. | — |
| **V9** | — | **A/B** | ARBITRAGE — **demande un ruling** | **EN TROP contre l'image qui fait autorité** : l'état « cartes » du jeu porte un panneau d'explication `.pann` (« Ce qui s'ouvre, et pourquoi »). Le cadre **#113**, seule image de référence, n'en a pas. Le seul témoin qui associe cartes + `.pann` + pied est le cadre **#115**, fourni **en source seule**. Ni `dossier.md` ni aucun cadre nommé ne couvre ce couple. | `02-rythme.py` : J03, bloc supplémentaire entre la fenêtre de liste (finit 1603) et le pied (1920), liserés 1636..1639 et 1884..1887, **h = 251 px = 24,0 %L** ; rien à cette place dans #113. Gabarit conforme à `.pann` : fond `#0d1622` (jeton `#111823`), titre capitale 34 px = **12,7 CSS** pour 13 déclarés. | Il faut trancher si le témoin de l'état « cartes » est #113 (image) ou #115 (source). Un rendu de #115 à 1080 px le réglerait. |
| **V9b** | MINEUR | **A/B** | ARBITRAGE — rattaché à V9 | Ce `.pann` n'a **pas de surtitre**, alors que la maquette en porte un dans chacun de ses cadres (#114 « le rabatteur », #115 « le second couteau », #117 « pourquoi c'est vide ») et que l'état vide du jeu en a un. | `12-derives.py` : J03, liseré haut 1636..1639, **1ʳᵉ bande d'encre à 1673** — 34 px, soit le seul rembourrage ; J05, liseré 1822..1825, **surtitre 1854..1873**, titre 1893. Donc absent, pas vide. | Dépend du ruling de V9 : dans la maquette le surtitre **nomme la carte** dont le panneau parle ; le panneau du jeu est générique et n'a aucune carte à nommer. |
| **V12** | MINEUR | C | DÉJÀ APPLIQUÉ (tolérance d'espacement) | Le `.pann` de l'état cartes garde **91 px de blanc sous son corps de texte**, contre 35 px dans l'état vide du même client : le panneau est plus haut que son contenu. | `12-derives.py` : J03, corps finit 1793, liseré bas 1884..1887 ⇒ **91 px** ; J05, corps finit 2066, liseré bas 2101..2104 ⇒ **35 px**. Rembourrage déclaré `.pann` : 9 px CSS = 32 px. | Propre à J03. |
| **V10** | MINEUR | C | DÉJÀ APPLIQUÉ (plancher de bruit 6/255) | Le **voile interne de la liste** (`inset 0 0 22px #00000099`) est absent : la maquette assombrit ses bords, le jeu est plat. | `08-complements.py` : réf coin `#08090a` → milieu `#0b0d0e` (Δ 3-4/255) ; jeu `#0d0d0d` au coin **et** au centre (Δ 0). Amplitude **sous** le plancher de bruit ⇒ consigné, pas opposable. | — |
| **V11** | MINEUR | C | DÉJÀ APPLIQUÉ | Chasse du titre : même hauteur, encre plus large. | `03` : réf x 332..736 (405 px), jeu x 331..749 (**419 px**), +3,5 %. Hauteur 48 / 47 px. | Famille de police non décidable depuis une image (§6). |
| **A1** | ASSUMÉ | — | DÉJÀ APPLIQUÉ (`dossier.md`) | « DÉJÀ PRISES » à « — ». **Rendu proprement.** | `04` : tiret `#7fd4d9`, 44×6 px, centre x = 539,5 pour une boîte centrée en 540. | — |
| **A2** | ASSUMÉ | — | DÉJÀ APPLIQUÉ | Pied « La prendre » / « Plus tard » au lieu de « PRENDRE — 3 JETONS » + note. **Rendu proprement.** | `05`/`06` : CTA au gabarit de la maquette — fond `#16161c` (réf `#16191b`), liseré `#b08d3d` (réf `#b08d3e`), libellé `#f2c96a`, **hauteur de capitale 23 px des deux côtés**. « Plus tard » : texte nu `#b9ad92`, contraste 8,70:1. | La maquette met le CTA en **capitales** (`.cta6`), le jeu en casse de phrase — même cause que V4, mais la ligne assumée couvre ce pied : signalé, non compté. |
| **A3** | ASSUMÉ | — | DÉJÀ APPLIQUÉ | Ligne `capability.x` absente, paragraphe de description à sa place. **Rendu proprement.** | `05` : description `#b9ad92`, encre h 23 px, gouttière x = 108 (titre 109) ; contraste 8,19:1. | La clé était volontairement **effacée** dans la maquette (`#7a838d`, 5,8 px) ; la description est à la **taille et à la couleur de la condition**, donc les deux lignes se lisent d'un seul bloc. |
| **A4** | — | **A/B** | ARBITRAGE — **demande un ruling** | **Prix par carte absent.** L'image qui fait autorité porte « 3 jetons », « 5 jetons », « 8 jetons », « 12 jetons » dans le coin haut-droit de chaque carte, sous l'étiquette d'état. En jeu, la carte n'a que son étiquette. Cette ligne **n'est pas** dans la liste assumée de `dossier.md`, qui ne nomme que le **pied**. | `05`/`08` : réf, sous l'étiquette « VU » de la carte 2, encre `#f2c96b` + `#8a979c` en y 1135..1158 ; jeu, rien sous l'étiquette (`.dte` réduite à 33×15 px). | L'image et sa source se contredisent : le cadre #113 d'aujourd'hui n'a plus de `.cout` et son CTA est un simple « PRENDRE ». Voir §6.2. La raison invoquée par la ligne assumée du pied (« aucun chiffre de coût ») s'appliquerait, mais elle n'a pas été écrite pour la carte. |
| **A5** | ASSUMÉ | — | DÉJÀ APPLIQUÉ | Liste défilante, nombre de cartes, valeurs et bandeau différents ; grand vide sous l'unique carte. **Conforme** : `.elast` est `flex:1` dans la maquette aussi. | `02` : vide de 461 px sous la carte à 2400 (J03) ; `09` : à 1920, J05 défile de **11 px** pour une course annoncée de 13,4 u au journal — cohérent (1 u ≈ 0,81 px à 1920). | — |
| **B1** | ARBITRAGE | — | DÉJÀ APPLIQUÉ (`dossier.md`) | Bloc « Palier 2…5 » sous le message de l'état vide (arbitrage ouvert chez l'orchestrateur). Lisible, mais **pas rendu proprement** : la sous-ligne « on ne sait pas encore ce qui manque pour y arriver » démarre **5 px à droite** du texte « Palier n » qu'elle explique, et 37 px à droite de la puce — elle ne retombe sur aucun des deux alignements de son propre bloc. | `12-derives.py` : puce x 122..125, texte « Palier n » x 154 (identique aux 4 lignes), sous-ligne x **159**. Reste du bloc : fond `#0d1622`, texte `#b9ad92`, contraste 8,19:1, pas régulier de 50-51 px. | — |
| **B2** | ARBITRAGE | — | DÉJÀ APPLIQUÉ | Pied du cerne d'or masqué par le dock. | `09` : dernier pixel d'or d'un montant à **177 px du bas**, identique à 1920 et à 2400. | Hors de cet écran. |
| **B3** | ARBITRAGE | — | DÉJÀ APPLIQUÉ | Chrome partagé du shell (bandeau + dock), hors verdict de ㊱. | **Lectures à l'œil, non chiffrées**, sur `hud-canon-1176.png` ramené à 1080 px : la volute d'ornement gauche **croise les glyphes de « 10 000 € »** (dans le canon elle est dégagée au-dessus du montant) ; « ARGENT » sans interlettrage ; jauge d'argent absente. | Hors de cet écran ; non compté, non mesuré. |
| **B4** | ARBITRAGE | — | DÉJÀ APPLIQUÉ (`dossier.md`) | Étiquette « neuf » en `#f2c96b` et non `#ffd23f`. | **Non mesurable** : aucune capture ne montre une carte « neuf » (la carte de J03 est « VU »). | §6.3. |

---

## 5. Autres résolutions

| capture | verdict |
|---|---|
| **J03 1080×1920** | **Tient.** Même ordre de lecture, rien de coupé, rien hors cadre. Le panneau perd 379 px de hauteur, entièrement absorbés par la fenêtre de liste (le vide sous la carte se réduit) ; les blocs à hauteur fixe gardent leur rang. CTA et « Plus tard » restent au-dessus du dock. |
| **J05 1080×1920 (haut)** | **Tient.** La liste déborde de 13,4 u et montre son ascenseur. Sonde sur la **couleur des glyphes** (`12-derives.py`, x ≤ 1010 pour écarter l'ascenseur) : encre de y 883 à 1247 dans une fenêtre 854..1293 ⇒ marges **29 px / 46 px**, **aucune ligne coupée**. (La sonde de `09`, qui mesurait l'écart au fond, attrapait l'ascenseur et le fond du bloc Palier : ses marges de 2 px ne valent pas.) |
| **J05 1080×1920 (bas)** | **Tient.** Encre de y 872 à 1236 ⇒ marges **18 px / 57 px** ; « Palier 5 » entièrement visible. **Contrôle positif du couple** : hors de la fenêtre de liste, les deux captures sont identiques au pixel (0 px différent sur y 0..850) ; dedans, 11 607 px diffèrent. Les 10 seules lignes qui bougent en dessous (y 1300..1309) sont le liseré haut du `.pann`, assombri de 4-6/255 par le fondu de bord de la liste : négligeable. |
| **J05 1080×2400** | **Tient.** Le message `.rien` est centré horizontalement (centre 535,5 pour un panneau centré en 539,5) mais plus haut que le centre de la fenêtre de liste (1205,5 contre 1369,5) : conséquence directe du bloc « Palier » placé sous lui, pas un écart propre. |

Proportions conservées : la largeur du cerne (1044 px), la largeur de carte (94,44 %L) et la
position du liseré d'enseigne (2,78 %L) sont identiques aux deux résolutions.

---

## 6. Non vérifié

1. **L'état vide n'a pas d'image de référence.** `dossier.md` donne #117 « source seule ». Tout ce
   que ce rapport dit de J05 s'appuie sur la **feuille de style**, pas sur un rendu : la géométrie
   fine de l'état vide (hauteur de `.rien`, rembourrages du `.pann`) n'est pas opposable.
   *Mesure qui trancherait* : rendre le cadre #117 à 1080 px de large et le verser au dossier.
2. **L'image de référence est plus ancienne que sa source.** `reference-1080x2102.png` porte un
   coût par carte (« 3 jetons », « 5 jetons », « 8 jetons », « 12 jetons ») et un CTA
   « PRENDRE — 3 JETONS » ; le cadre #113 de `ecrans-brennar-6.html` d'aujourd'hui n'a ni `.cout`
   ni suffixe au CTA (`<span class="cta6">PRENDRE</span>`). `dossier.md` donne l'autorité à
   l'IMAGE ; les deux se contredisent sur le prix. *Mesure qui trancherait* : re-rendre #113 au
   SHA du jour et remplacer la planche.
3. **Étiquette « neuf »** (`#f2c96b` vs `#ffd23f`, ligne assumée du dossier) : **invérifiable
   ici** — la seule carte capturée est à l'état « VU ». *Mesure qui trancherait* : une capture
   d'une carte neuve.
4. **États non capturés** : carte qui a reculé (`.recule` : liseré rouge + bandeau « C'était à
   portée. Ça s'est éloigné. »), carte non abordable (`.non`, titre grisé), carte prise
   (`.pris` : liseré d'or + `box-shadow` d'or), carte hors service (`.hs`, opacité .46), **liste à
   plusieurs cartes**, et le défilement de la liste **avec** des cartes. Ce sont les états où la
   maquette met ses couleurs fortes ; aucun n'est jugé.
5. **Animation** : `dossier.md` ne fournit pas de paire T/T+1. Du côté de la maquette, la réponse
   est nette et vaut d'être écrite : sur les **46** sélecteurs `.hrz6` de la feuille commune,
   **aucun ne déclare `animation` ni `transition`** — cet écran n'anime rien dans la référence, il
   n'y a donc pas d'image figée à juger. Du côté du client : non vérifié (pas de paire T/T+1).
6. **Les deux radiales du fond `.hrz6`** (or à 50 % 22 %, cyan à 50 % 96 %) : leurs centres sont
   couverts par la plaque d'enseigne et par le pied/dock. Seule la partie linéaire du fond a pu
   être comparée (contrôle positif n° 13). *Mesure qui trancherait* : une capture sans le chrome,
   ou un rendu de la maquette avec la plaque masquée.
7. **Famille de police** : non décidable depuis une image. La CSS de la maquette déclare déjà
   `'DejaVu Serif'` / `'DejaVu Sans'`, ce que le client embarque — l'écart de chasse de V11 n'est
   donc probablement pas un écart de famille. *Mesure qui trancherait* : `fc-match` sur la machine
   de rendu de la planche, et l'atlas TMP côté client.
8. **Voile interne de la liste (V10)** : l'amplitude dans la référence (3-4/255) est **sous** le
   plancher de bruit du mandat (6/255). L'absence en jeu est certaine (Δ = 0 exact), mais la
   présence en référence est à la limite de l'instrument.
9. **Le cadre #118 n'a pas été ouvert.** `dossier.md` donne le groupe 113-118 ; j'ai lu #113
   (image + source), #117 (source), et #114/#115 **seulement pour savoir si un `.pann` existe dans
   l'état cartes** — ce qui a fondé l'arbitrage V9. #118 (« Ce qui manque encore ») n'a pas été
   lu : c'est le témoin le plus plausible du bloc « Palier 2…5 » de B1, qui reste donc jugé sur
   son seul rendu. *Mesure qui trancherait* : lire #118 et, s'il porte ce bloc, le rendre à
   1080 px.
10. **V9 et A4 ne sont pas tranchés par l'instrument** : ce sont des contradictions entre l'image
   de référence et sa source, qui demandent un ruling, pas une mesure de plus.

---

## Annexes

### 1. Correspondance des repères (temps 1)

| | référence #113 | capture 1080×2400 | capture 1080×1920 |
|---|---|---|---|
| coin haut-gauche du cerne (origine) | (21, 452) | (18, 522) | (18, 421) |
| montants du cerne | x 21..23 / 1056..1058 | x 18..21 / 1058..1061 | idem |
| largeur du cerne (étalon de toutes les %L) | **1038 px** | **1044 px** | **1044 px** |
| échelle du contenu | 1080 px = 300 CSS (×3,6) | idem | idem |
| rapport réf/jeu | — | **1,00** | **1,00** |

Toute grandeur du §3 est donnée en px **et** en % de la largeur du cerne (`%L`). Le cerne est
`inset:5px` de `.hrz6` : l'origine n'est pas le bord du panneau, mais elle est la même des deux
côtés, ce que le contrôle positif n° 2 vérifie.

### 2. Inventaire de la référence #113 — fiches (abrégé aux grandeurs utilisées)

| id | catégorie | bbox (px, origine image) | %L | remplissage | bord | texte |
|---|---|---|---|---|---|---|
| `P.cerne` | cadre | 21,452 → 1058,2078 | l = 100 %L | — | 3 px `#b08d3e` | — |
| `P.enseigne` | plaque | 50,481 → 1029,646 | h = 15,99 %L | `#0c121c` (dégradé) | 1 px `#2a3648`, bas 7 px or | `L'horizon` `#f2c96b` h 48 px ; sous-titre CAPITALES `#b9ad92` h 26 px |
| `P.fen1..3` | fenêtre | y 679..792, x 50/384/718 → 362/696/1030 | h = 10,98 %L | `#0f181f` (jeton `#0a0e16` + halo cyan interne) | 3 px `#2a3648` | chiffre `#7fd4d9` h 43 px + halo ; « /5 » `#8a979c` ; libellé CAPITALES `#8a979c` h 19 px |
| `P.elast` | fenêtre de liste | y 825..1869 | — | `#08090a` au bord → `#0b0d0e` au centre | 3 px `#2a3648` | — |
| `P.ct2` | carte (témoin, état VU) | 50,1078 → 1029,1285 ; encre 980 px | l = 94,41 %L | `#111823` | 3 px `#2a3648` | titre `#eae0c8` capitale 25 px ; clé `#7a838d` ; `VU` `#8a979c` 33×16 px ; **coût « 5 jetons »** `#f2c96b` + `#8a979c`, y 1135..1158 ; conditions `#b9ad92` h 24 px, puce `#d9ab4e` |
| `P.cta` | CTA | y 1902..1995 | h = 9,06 %L | `#16191b` | 3 px `#b08d3e` | `PRENDRE — 3 JETONS` `#f2c96b`, capitale 23 px |
| `P.note` | texte courant | y 2018..2037 | — | — | — | `écarter une carte est définitif`, `#8a979c` + `#f2c96b` |

**Couche globale (crop du panneau seul, `10-couche-globale.py`)** : dominante `#111823` 46,07 % ;
luminance moyenne 0,0242 ; médiane 0,0089 ; part d'encre (L > 0,035) **9,6 %**.

### 3. Inventaire de la capture J03 1080×2400 — fiches

| id | catégorie | bbox | %L | remplissage | bord | texte |
|---|---|---|---|---|---|---|
| `J.cerne` | cadre | 18,522 → 1061,(2222, pied masqué) | l = 100 %L | — | 4 px `#b08d3e` | — |
| `J.enseigne` | plaque | y 551..733 | h = **17,53 %L** | `#0b111b` | 1 px liseré, bas 7 px or | `L'horizon` `#f2c96a` h 47 px ; sous-titre **minuscules** `#b9ad92` h 24 px |
| `J.fen1..3` | fenêtre | y 767..916 | h = **14,37 %L** | **`#0d0d16` plat** | 3 px `#2a3549` | chiffre `#7fd4d9` h 41 px **sans halo** ; « /1 » **`#7fd4d9`** ; libellé CAPITALES **`#b9ad92`** h 18 px ; fen 2 = tiret centré |
| `J.elast` | fenêtre de liste | y 950..1603 | — | `#0d0d0d` plat | 3 px liseré | — |
| `J.ct1` | carte (état VU) | y 979..1139 ; encre 986 px | l = **94,44 %L** | `#0d1622` | liseré | titre `#eae0c8` capitale 25 px ; **description** `#b9ad92` h 23 px ; condition `#b9ad92` h 24 px, puce **`#b9ad92`** 29×17 px ; `VU` `#8a979c` 33×15 px |
| `J.pann` | panneau | y 1636..1887 | h = 24,0 %L | `#0d1622` | liseré | **pas de surtitre** ; titre `#eae0c8` capitale 34 px (= 12,7 CSS) ; corps `#b9ad92` |
| `J.cta` | CTA | y 1920..2005 | h = 8,24 %L | `#16161c` | 3 px `#b08d3d` | `La prendre` `#f2c96a`, capitale 23 px |
| `J.geste2` | geste secondaire | y 2051..2072 | — | — | — | `Plus tard` `#b9ad92` h 22 px (en trop vs #113, **assumé**) |

**Couche globale (même crop)** : dominantes `#0d0d0d` 27,32 % + `#0d1622` 21,24 % ; luminance
moyenne 0,0202 ; médiane 0,0067 ; part d'encre **6,3 %**. ⚠️ **La densité n'est pas un écart** :
elle oppose 4 cartes (référence) à 1 carte (jeu), ce que `dossier.md` assume.

### 4. Scripts — `mesures/`

| fichier | grandeur | contrôle |
|---|---|---|
| `outils.py` | boîte à outils (médiane de fenêtre, luminance WCAG, bbox d'encre) | chaque appel d'ouverture imprime le fichier et sa taille |
| `01-reperes.py` | cerne, échelle, origine | **positif** : largeur du cerne égale à ±6 px ; **négatif** : hauteur, qui doit différer (0,912× à 2400, 0,679× à 1920) |
| `02-rythme.py` | frontières de boîtes (liseré / or) | positif : la largeur du cerne réimprimée comme étalon |
| `03-lignes.py` | bandes d'encre de l'enseigne et des compteurs | positif : le titre de la référence rend exactement `#f2c96b` |
| `04-compteurs.py` | boîtes, chiffres, libellés | positif : fond, liseré, chiffre et libellé de la référence = jetons CSS |
| `05-carte-pann-pied.py` | carte, `.pann`, pied, `.rien`, bloc Palier | positif : 8 jetons CSS retrouvés sur la référence |
| `06-echelles-texte.py` | hauteurs de capitale ligne à ligne | le contrôle annoncé dans son en-tête (titre de carte ÷ clé = 1,621) **a raté** : il rend 1,92, parce que la clé commence par une **minuscule** et qu'on y mesure une hauteur d'x, pas une capitale. L'étalon valide est celui de `12` |
| `07-details.py` | étiquette, puce, « /n », voile, contrastes | le contrôle négatif prévu (clé `capability`) **a raté** (4,63:1, pas un contraste bas) — refait en `08` |
| `08-complements.py` | étiquette isolée, voile, contraste | **négatif refait** : deux aplats quasi égaux rendent 1,08:1, crème sur bleu nuit 13,57:1 ⇒ l'instrument discrimine |
| `09-resolutions.py` | 1920, défilement, pied du cerne | positif : hors fenêtre de liste, les deux J05 1920 sont identiques (0 px) ; négatif : 11 607 px dedans |
| `10-couche-globale.py` | palette, luminance, densité | positif : la dominante des deux crops est bien un fond sombre (L < 0,02) de poids > 27 % |
| `11-matiere.py` | halos (effet mesuré, pas réglage) | positif : halos non nuls et cyan sur la référence ; négatif : Δ = 0 sur un aplat de carte sans halo déclaré |
| `12-derives.py` | rembourrages, centrages, retraits du Palier, corps CSS déduits, « rien de coupé » sondé sur la couleur du texte, compte des sélecteurs `.hrz6` | **positif** : l'étalon capitale ÷ corps = 0,745 redonne 8,58 pour 8,5 et 9,32 pour 9,4 ; **négatif** : appliqué au titre d'enseigne (capitale 45 px), il rend **16,78 pour 17 déclarés**, pas 9 — l'étalon sépare bien deux corps |

**Sorties collées** : `mesures/01-reperes.out.txt` … `mesures/12-derives.out.txt` (une par script,
régénérées en bloc ; chaque script est rejouable tel quel depuis `mesures/`).
**Planches** : `mesures/planche-sous-titres.png` (V4), `mesures/planche-compteurs.png` (V1, V2, V3,
V5, V7), `mesures/planche-cartes.png` (V6, A3).
