# Juge visuel ⊥ — ㊵ La filière (`screen_c2`) — r 2026-12-22

Captures jugées : `planches-client2-2026-12-22/E10_Filire_1080x2400.png` (principale) et
`_1080x1920.png`. Référence d'ÉTAT : **cadre 140** de `ecrans-brennar-6.html`, rendu ici par
`python3 ../rendre-tel.py … 140 … 3.6` → 1080×2102.

## L'homologue du compte neuf : le cadre **140**, mesuré — pas supposé

Deux cadres de la planche sont « vides » (140 « Vous n'avez pas encore de filière », 141 « Aucune
filière montée »). Deux critères les séparent, tous deux mesurés (`mesures/m4_homologue.py`) :

| critère | cadre 140 | cadre 141 | capture |
|---|---|---|---|
| geste au pied (2 rangées or sous le panneau) | **oui** : y 1952-1954 / 2044-2046 | **aucune** | **oui** : y 1958-1960 / 2049-2052 |
| largeur d'encre du libellé du 2ᵉ compteur | **118 px** (« PROPRES ») | 232 px (« /4 PROPRE AU BOUT ») | **118 px** |

⇒ la capture est l'homologue du **cadre 140** (libellé à **0 px** près, geste présent), pas du 141.
Contrôle du rendeur : mon rendu du cadre 137 est **octet pour octet** la référence commitée
(`md5 0de544bca29d47d8f376db84b0594ed5` des deux côtés) — le cadre 140 rendu par le même
appel fait donc foi au même titre.

## Verdict : **NON APPROUVÉ**

Rien n'est faux dans ce que l'écran *dit* — l'inventaire, les encres, le rythme des blocs et les
contrastes sont ceux de la maquette ; trois écarts de **matière** le trahissent, et les trois
tombent sur le même trait d'identité ou à côté : les compteurs ont perdu leur modelé, leurs
chiffres ne sont plus le même dessin, et le cadre or ne se referme plus de façon perceptible.

**Comptes** : **0 A · 3 B · 7 C** · 2 ASSUMÉ vérifiés.
**Non comptés, à trancher** : **3 différences de TEXTE** (sous-titre, phrase de la boîte vide, note
du pied) — données servies ou écarts, je ne tranche pas (voir le bas de la table du §3). Si elles
sont jugées des écarts, le compte devient **0 A · 3 B · 7 C + 3 à classer**.
**Chrome partagé, compté à part** : 1 B · 4 C · 1 partie sans fiche de référence.

## Contrôle positif — ce que l'instrument trouve ÉGAL

Échelle : réf 1080 px pour 300 px CSS (×3,6) ; capture 1080 px pour le même panneau ⇒ **rapport
1,000 en X, les TAILLES se comparent en px bruts** ; seules les positions absolues en Y ne se
comparent pas (2102 contre 2400/1920). Toutes les valeurs ci-dessous : réf → jeu.

1. Largeur du panneau or : **1038 → 1044 px** (+0,58 % de l'écran).
2. Largeur des 3 boîtes de compteur : **312 → 314/315 px** ; écart entre boîtes **23 → 23 px**.
3. Hauteur des boîtes de compteur : **114 → 115 px**.
4. Les 4 écarts entre blocs : règle→compteurs **33→33**, compteurs→chaîne **33→34**,
   chaîne→note **34→33**, note→geste **33→34 px**.
5. Hauteur du bouton de geste : **95 → 95 px**.
6. Hauteur de capitale du titre (le `L` seul) : **45 → 46 px**.
7. Hauteur des chiffres « 00 » : **39 → 38 px** ; hauteur du libellé « ÉTAPES » : **18 → 18 px**.
8. Largeur d'encre du libellé « ÉTAPES » : **95 → 96 px** (même mot, même chasse).
9. Encres, canal par canal : or du titre **(242,201,107) → (242,201,106)** · cyan des chiffres
   **(127,212,217)** identique · gris des libellés **(138,151,156)** identique · gris de la phrase
   **(122,131,141)** identique · crème du titre de note **(234,224,200)** identique · gris clair du
   corps **(185,173,146)** identique.
10. Or du filet du panneau : **(176,141,62)** identique, à toutes les hauteurs échantillonnées.
11. Phrase de la boîte vide **centrée** dans sa boîte : réf centre 1220,5 pour une boîte de centre
    1219 (Δ 1,5 px) ; jeu 1258,5 pour 1259 (Δ 0,5 px).
12. Fond de la boîte de note : **(16,23,34) → (13,22,34)**.
13. Couche globale du panneau : L moyenne **25,2 → 24,7** ; densité d'encre (L>60) **4,8 % → 4,8 %**.
14. Contrastes : le plus faible des deux côtés est la phrase italique, **4,99:1 → 5,05:1** ; tous
    les autres textes ≥ 5,98:1 (le plus bas : l'œil-de-bœuf de la note). La règle (≥ 4,5:1 petits textes) tient des deux côtés.
15. Dessin du `L` de « La filière » : jambage **12 → 12 px**, empattement bas **38 → 39 px** — la
    même lettre, au trait près (c'est ce qui prouve que C1 est de la chasse et non une forme ;
    et c'est le contrôle qui fait ressortir B3, où le même test échoue).
16. Jambages verticaux des « 00 » : **10 → 10 px** (seule la barre horizontale diffère, cf. B3).
17. Inventaire : toutes les parties du cadre 140 sont présentes, dans le même ordre, aucune absente
    (ce qui manque en jeu est un EFFET — la lueur des compteurs, B1 — pas une partie).
    En trop : la note du geste (ASSUMÉ Q2) et le **dock**, qui n'a pas de fiche de référence
    (cf. chrome, Ch6) — le cadre 140 n'en montre que le haut, coupé par le gabarit du téléphone.

## 0. L'écran, tel que la maquette le dit (cadre 140, avant d'ouvrir la capture)

**But** : savoir où en est la filière de blanchiment — et, quand il n'y en a pas, apprendre par où
elle commence. **Ordre de lecture** : (1) le titre or « La filière » sur sa plaque, souligné d'une
règle or pleine largeur — c'est le seul or de cette taille ; (2) la rangée des trois compteurs
cyan, qui donne l'état en trois chiffres ; (3) la grande boîte vide et sa phrase italique centrée,
qui occupe à elle seule la moitié de la hauteur et dit l'absence ; (4) au pied, la note éditoriale
puis le bouton or, seul geste disponible. **Zones** : chrome haut (argent, chaleur, jour) · plaque
de titre · rangée de compteurs · boîte de chaîne (vide ici) · note au pied · geste. **Traits
d'identité** : l'or du titre sur bleu nuit ; le trio de compteurs cyan **modelés** (chaque chiffre
posé sur une lueur, chaque boîte vignettée) ; la grande boîte vide tenue par un cadre fin ; le
cadre or qui **ceinture** tout le panneau, refermé en bas ; un seul bouton, en or, tout en bas.

## 4. Lecture globale — l'écran en jeu se lit-il comme la maquette ?

Oui, et de près. Le but se lit immédiatement, l'ordre de lecture est strictement le même (titre or,
puis les trois chiffres cyan, puis la boîte vide et sa phrase, puis le geste), les quatre écarts
entre blocs sont à ±1 px, les six encres sont identiques au canal près, et la densité d'encre du
panneau est la même à 0,1 point. Un joueur qui connaît la maquette reconnaît l'écran sans hésiter.

Ce qui a changé tient en un mot : la **matière**, et elle a changé deux fois sur la rangée des
compteurs — le trait d'identité n° 2. D'abord le modelé : les boîtes de la maquette sont des
plaques *éclairées*, vignettées (L 22 au bord, 15 au centre) et portant une lueur sous chaque
nombre (L 35 à 4 px du glyphe, encore 22 à 16 px, sur un fond de 15) ; en jeu la même boîte mesure
**16 partout**, à toute distance du glyphe — trois trous noirs à la place de trois plaques (B1).
Ensuite le dessin du chiffre : à hauteur de capitale égale (39 / 38 px) et à jambage égal
(10 / 10 px), la barre horizontale du « 0 » passe de **7 px à 4 px** — modulation 1,43 → 2,50, un
zéro de famille contrastée là où la maquette en pose un d'épaisseur presque constante (B3). Le
contrôle qui le prouve est le `L` du titre, lui identique au trait près (12/12, 38/39) : ce n'est
donc ni ma mesure ni une substitution globale de police, c'est le style des compteurs seuls.

Troisième : le cadre or. Il se referme — mon premier détecteur, aveugle sous L 60, avait conclu
trop vite — mais 327 px sous le bouton au lieu de 30, autour du dock, et après s'être éteint de
(176,141,62) à (41,36,32) : le bord bas est posé à **1,21:1** de contraste contre **5,66:1** dans
la maquette. Un joueur ne le voit pas ; il voit un cadre qui se dissout (B2). Enfin, visible
seulement côte à côte : tous les blocs de texte sont **tassés** de 11 à 23 % (interlignage de la
phrase 43 → 33 px, titre→sous-titre 78 → 68, chiffre→libellé 56 → 50, corps de note 33 → 29) — un
seul modèle de hauteur de ligne derrière quatre mesures, pas quatre bugs.

La gravité se tient là : aucun écart ne change ce que l'écran dit, ni l'ordre dans lequel on le
lit, ni la lisibilité (tous les contrastes montent). Trois écarts changent ce dont il est fait.

## 3. Écarts

| id | gravité | critère | écart | mesure (réf → jeu) | script | ce que je n'ai pas pu vérifier |
|---|---|---|---|---|---|---|
| **B1** | MAJEUR | NOUVEAU | les 3 compteurs ont perdu leur modelé : la lueur sous le nombre ET le vignettage de la boîte | lueur à 4/8/12/16/24 px du glyphe : **L 35/30/25/22/16 → 16/16/16/16/16** (fond 15 → 16) ; vignettage vertical de la boîte **L 22 (bord) → 15 (centre)** contre **16 partout** | `m2`, `m6` | — |
| **B2** | MAJEUR | NOUVEAU | le cadre or s'éteint avant de se refermer : son bord bas existe mais n'est plus perceptible, et il ceinture le dock | réf : bord bas **y 2076-2078**, couleur (176,141,62), **30 px** sous le bouton, **contraste 5,66:1**. Jeu : bord bas **y 2379-2381**, couleur (41,36,32), **327 px** sous le bouton, **contraste 1,21:1** ; le montant s'éteint de (176,141,62) à y 2133 à (41,36,32) à y 2253. 1920 : identique (bord bas y 1899-1901, 1,21:1). Le dock est **à l'intérieur** du cadre (libellés y 2324-2341 < 2379), alors que le cadre 140 ferme le panneau **au-dessus** de l'élément arrondi qui suit | `m9`, `m11` | si le cadre doit ou non ceinturer le dock : le cadre 140 est coupé par le gabarit du téléphone 24 px sous son bord bas — il montre que la maquette ferme avant, pas ce qu'elle ferait avec 300 px de plus |
| **B3** | MAJEUR | NOUVEAU | les chiffres des compteurs ne sont pas le même dessin : barre horizontale deux fois plus fine | à hauteur de capitale égale (**39 → 38 px**) et jambage égal (**10 → 10 px**), l'arc du « 0 » passe de **7 px à 4 px** ⇒ modulation jambage/arc **1,43 → 2,50**. Contrôle sur le `L` du titre : **identique** (12/12, 38/39) ⇒ ce n'est pas une substitution globale de police. Absorbe l'ancien C9 (largeur du « 00 » 69 → 65 px : conséquence du dessin, pas de la chasse) | `m10`, `m6` | **nommer la famille** : impossible depuis une image (cf. §6) |
| **C1** | MINEUR | NOUVEAU | chasse du titre resserrée — **de la chasse, pas une forme** : le dessin du `L` est identique (jambage 12/12, empattement 38/39) | « La filière », hauteur de capitale **45 → 46 px** (égale) mais largeur **415 → 382 px** (−33, −8 % ; ≈ −3,7 px par approche sur 9) | `m3`, `m6` | — |
| **C2** | MINEUR | NOUVEAU | plaque de titre comprimée | hauteur **166 → 148 px** (−11 %) ; titre→sous-titre **78 → 68 px** ; sous-titre→règle or **34 → 23 px** (−32 %) | `m1`, `m3` | la chasse du sous-titre : textes différents, non comparable |
| **C3** | MINEUR | NOUVEAU | chiffre et libellé du compteur rapprochés | pas vertical **56 → 50 px** (−11 %) | `m3` | — |
| **C4** | MINEUR | NOUVEAU | interlignage de la phrase italique resserré | **43 → 33 px** (−23 %) à hauteur d'encre égale (29 → 28) | `m3` | — |
| **C5** | MINEUR | NOUVEAU | interlignage du corps de la note resserré | **33 → 29 px** (−12 %) | `m3` | — |
| **C6** | MINEUR | NOUVEAU | marge interne haute du panneau | bord du panneau → plaque **27 → 15 px** (−44 % de l'espacement ; 1,2 % de la largeur du panneau) | `m1` | — |
| ~~C7~~ | **RETIRÉ** | — | fond des boîtes de compteur « plus sombre » | **(12,19,27) → (13,13,22)** : ΔG −6 est **dans** la tolérance de 6/255 ⇒ **ÉGAL**. La vraie différence de ces boîtes est le modelé (B1), pas l'aplat | `m2` | — |
| **C8** | MINEUR | NOUVEAU | libellé du geste un peu plus grand | hauteur de capitale **23 → 25 px** (+8,7 %) — mesurée sur une capitale isolée, le `J` de INJECTER ayant un jambage qui fausse la bbox de ligne | `m6` | — |
| ~~C9~~ | **ABSORBÉ** | — | « 00 » plus étroit (69 → 65 px) | conséquence du dessin (B3), pas de la chasse. À retenir quand même : le libellé « ÉTAPES » fait **95 → 96 px** ⇒ écart **sélectif**, la chasse est juste sur les libellés et fausse sur le titre (C1) : deux styles distincts, pas un réglage global | `m3` | — |
| **Q2** | ASSUMÉ | DÉJÀ APPLIQUÉ | le geste dit BLANCHIR, pas INJECTER, et porte sa note | rendu proprement : bouton **95 px** comme la réf, libellé or (242,201,106) centré (540 contre 539,5), note « l'argent passe de la planque à la filière » à **6,02:1**, aucun libellé de repli | `m3` | — |
| **B1-07/10** | ASSUMÉ | DÉJÀ APPLIQUÉ | 2ᵉ compteur « PROPRES » sans dénominateur | **118 px** contre **118 px** au cadre 140 (et 232 px au cadre 141) ⇒ la forme servie est la bonne | `m4` | — |

### Les trois différences de TEXTE — **non comptées, à trancher par qui en a le droit**

Je ne tranche pas : le brief dit « les données ne sont pas des écarts », ce qui vise clairement les
valeurs du compte (10 000 € / JOUR 1 / Aube / Froid / « Garde-meubles Sallo »), et met hors champ
la **feuille** « accrocher une étape » — une feuille, pas une phrase. Étendre l'un ou l'autre à ces
trois textes serait mon arbitrage, pas le vôtre. Chacun est **rendu proprement** (pas de trou, pas
de libellé de repli, contrastes mesurés) ; seul leur CONTENU diffère.

| # | partie | référence (cadre 140) | jeu | mesure |
|---|---|---|---|---|
| T1 | sous-titre de la plaque | « VOUS N'EN AVEZ PAS ENCORE » | « AUCUN NŒUD POUR VOUS » | hauteur d'encre 18 → 18 px, contraste 8,37 → 8,38:1 ; largeurs 575 → 423 px **non comparables** (textes différents) |
| T2 | phrase de la boîte vide | « Votre planque est prête. / La filière, elle, reste à monter. » | « Votre planque, Garde-meubles Sallo, tient de quoi blanchir. » | 2 lignes des deux côtés, encre (122,131,141) identique, centrée dans les deux cas ; contient un nom servi ⇒ **penche « donnée »** |
| T3 | note du pied | « PAR OÙ ÇA COMMENCE / Injecter, puis accrocher une étape » + 3 lignes de corps, dont un fragment **en or** (242,201,107) | « CE QUE LA FILIÈRE NE DIT PAS / Vous n'avez encore aucun nœud » + 2 lignes de corps, **aucun or** | **5 lignes d'encre → 4** (corps : 3 lignes → 2) ; l'emphase or du corps **n'a pas d'équivalent en jeu** ; contrastes 6,05 / 13,85 / 8,19:1. Le titre de la réf nomme la feuille hors champ ⇒ **penche « hors champ »**, mais la perte de l'emphase or est, elle, un fait de rendu |

### Chrome partagé — compté à part

Les cinq grandeurs ci-dessous sortent **identiques au pixel et au compte** sur E10, E05, E02 et E07
(`m8_chrome_partage.py`) ⇒ bandeau partagé, aucun de ces écarts n'appartient à ㊵. Contrôle négatif
du même script : le cadre or du panneau, lui, n'existe que sur E10 (colonnes 18-21) et « AUCUN » sur
les trois autres — l'instrument distingue bien ce qui est propre à l'écran.

| id | gravité | écart | mesure |
|---|---|---|---|
| **Ch1** | MAJEUR (chrome) | un trait gris en crochet traverse le premier chiffre de la somme | encre **x 13..41**, 87 px au seuil 60 (y 55-80 au seuil fond+25) — même bbox, même compte sur les 4 planches ; rien à cet endroit dans la maquette |
| **Ch2** | MINEUR (chrome) | filet or sous le bandeau, absent de la maquette | **y 141-142, x 130..949** ; réf : aucune rangée or avant le panneau |
| **Ch3** | MINEUR (chrome) | libellé « ARGENT » plus petit et moins espacé (même mot des deux côtés) | hauteur de capitale **21 → 19 px** (−10 %) ; largeur **142 → 107 px** (−25 %) |
| **Ch4** | MINEUR (chrome) | « JOUR … » plus petit | hauteur de capitale **26 → 21 px** (−19 %) ; textes « JOUR 12 » / « JOUR 1 », tout-capitales et chiffres des deux côtés ⇒ la hauteur se compare, pas la largeur |
| **Ch5** | MINEUR (chrome) | médaillon de chaleur plus petit | Ø or **193 → 182 px** (−5,7 %) ; l'or descend à y 231 contre 218 (losange sous le médaillon, absent de la maquette) |
| **Ch6** | SANS FICHE | le dock (EMPIRE / FAMILLE / FILIÈRE / PLUS) n'a **pas d'homologue jugeable** | le cadre 140 ferme le panneau à y 2076 et ne montre, de l'élément suivant, qu'une amorce arrondie coupée par le gabarit du téléphone (y 2085-2102) : je ne peux comparer ni sa forme, ni ses libellés, ni sa place. En jeu, il est **dans** le cadre or (libellés y 2324-2341, bord bas y 2379) — c'est le fait mesuré de B2 |

## 5. Autres résolutions — 1080×1920

**Tient.** Mêmes parties, même ordre, rien de coupé, rien hors cadre, rien qui déborde de son
parent. Toutes les hauteurs d'encre sont celles du 1080×2400 : titre **51**, chiffres **38**,
phrase **28 / 23**, geste **25 px**. Les boîtes fixes gardent leur hauteur (compteurs 115, note
241, geste 95) ; c'est la **boîte de chaîne** qui absorbe la différence (**784 → 405 px**) — le bon
élément flexible. **B1 re-mesuré sur le 1920, pas déduit** : halo des chiffres L = 16 à 4, 8, 12,
16 et 24 px du glyphe (contrôle négatif d=0 : L max 185) — même absence qu'en 2400. **B2 re-mesuré
aussi** : bord bas y 1899-1901, (41,36,32), contraste 1,21:1, dock dedans (libellés y 1844-1861).
Les écarts C1…C6 et C8 sont identiques aux deux résolutions. Aucun écart propre à 1920.
*Note d'instrument* : mon découpeur de lignes a d'abord lu le libellé « ÉTAPES » à 15 px en 1920
contre 18 en 2400 ; vérification rangée par rangée, c'est l'accent du `É` (y 693-695) détaché de la
capitale par une rangée vide, que la tolérance de fusion (≤ 2) n'a pas recollée. Vraie mesure :
**18 → 19 px**, ÉGAL. Rien de propre à 1920.

## 6. Ce que je n'ai pas pu vérifier

- **L'animation.** Une seule capture par résolution : pas de couple T / T+1 s, donc je ne peux dire
  ni si l'écran anime, ni où tombe son image figée. Ce que j'ai mesuré en revanche : le bloc de
  style `.bln6` qui rend les cadres 137-142 déclare **0 `@keyframes` et 0 `animation:`** (le fichier
  en compte 292 ailleurs) ⇒ la maquette de CET écran est statique, aucune attente de mouvement n'en
  découle. *La mesure qui trancherait* : deux captures du même état à 1 s d'intervalle.
- **La chasse du sous-titre** (« VOUS N'EN AVEZ PAS ENCORE » contre « AUCUN NŒUD POUR VOUS ») et
  celle de l'œil-de-bœuf de la note : textes différents, largeurs non comparables. *Trancherait* :
  une capture d'un état dont le sous-titre a le même texte que le cadre, ou la valeur de
  `letter-spacing` des deux côtés.
- **La famille de police.** Je ne la lis pas dans une image, et c'est la limite exacte de B3 : je
  mesure que le « 0 » du jeu n'est **pas le même dessin** (arc 7 → 4 px à jambage et hauteur
  égaux), je ne peux pas dire si c'est une autre famille, une autre graisse ou une autre variante
  du même fichier. Le `L` du titre, lui, est identique au trait près — donc ce n'est pas une
  substitution globale, et ce n'est **pas** l'arbitrage du dossier (lequel couvre une substitution
  dans la MAQUETTE ; ici la maquette a rendu la famille déclarée). *Trancherait* : le nom de police
  réellement liée au style des compteurs côté client, et `fc-match` relancé côté atelier.
- **Le ruling « animation » du dossier est périmé.** `screen_c2/dossier.md:76` écrit « animation :
  AUCUNE sur un nouvel écran (ruling user 2026-08-27) » et réclame deux captures à T et T+1 s. Le
  mandat du juge porte un ruling **postérieur** (soir du 2026-08-27, recopié le 2026-09-07) qui
  l'inverse : l'animation est voulue sur les écrans neufs, un pixel qui bouge n'est pas un écart.
  **J'ai appliqué le mandat**, pas le dossier — et je n'ai classé aucun écart sur ce motif.
- **L'état nominal** (filière montée, cadre 137) : non capturé par le harnais. Rien de ce rapport ne
  dit comment la chaîne, ses nœuds et le voyant d'écart se rendent — c'est le gros du cadre 137.
  *Trancherait* : une planche sur un compte avec au moins un nœud injecté.
- **Le décor de scène** : présent dans la capture (bande supérieure peinte, plus l'aplat du dossier),
  mais je ne le compare pas à la maquette — les fenêtres de mesure ne couvrent pas le même contenu
  (L moyenne 20,6 → 16,7 et densité 4,4 % → 2,4 % sur la bande haute, valeurs **non concluantes**,
  les textes du bandeau y pèsent). *Trancherait* : un découpage du seul décor, hors chrome.
- **Les états non capturés** du geste (appui, désactivé) et le `deviation_active` : hors capture.

## Annexes

**1. Correspondance des repères (temps 1).** Réf `c140.png` 1080×2102 (×3,6, 300 px CSS = 1080 px) ;
captures 1080×2400 et 1080×1920 (même densité). Rapport **1,000 en X** ⇒ les tailles se comparent en
px bruts ; les positions absolues en Y ne se comparent pas. Origines : panneau or réf x 21..1058 /
y 452..**2078** ; jeu 2400 x 18..1061 / y 522..**2381** ; jeu 1920 x 18..1061 / y 421..**1901**
(bords bas de m9 ; `m1` s'arrête, lui, à l'extinction du montant — y 2193 / 1713 — parce que son
détecteur est aveugle sous L 60 : c'est une borne d'instrument, pas une borne de panneau).
Ce que la normalisation ne couvre pas : les rapports **internes** (interlignages, marges,
modelés) restent des défauts réels — ce sont justement les écarts listés plus haut.

**2. Inventaire vertical apparié** (réf → jeu 2400, en px) : panneau.haut 452→522 · plaque.haut
481→540 · règle or 640→680 (ép. 7→8) · compteurs 679-792 → 720-834 · chaîne 825-1613 → 868-1651 ·
note 1647-1919 → 1684-1924 · geste 1952-2046 → 1958-2052 · panneau.bas 2076-2078 → **2379-2381,
à 1,21:1 de contraste au lieu de 5,66:1** (cf. B2) · dock : amorce coupée sous le panneau en réf
→ y 2324-2341 **dans** le panneau en jeu.
Lignes d'encre : titre 511-560 → 572-622 · sous-titre 589-606 → 640-657 · chiffres 701-739 →
744-781 · libellé 757-774 → 794-811 · phrase 1185-1213 / 1228-1256 → 1231-1258 / 1264-1286 ·
note : 5 lignes réf (1676-1698, 1721-1769, 1790-1813 **en or**, 1823-1846, 1856-1875) → 4 en jeu (1716-1737, 1759-1794, 1819-1842, 1848-1866, aucune en or) · geste 1985-2013 → 1992-2016 · note du geste :
absente en réf, 2073-2096 en jeu (ASSUMÉ Q2).

**3. Scripts** — `mesures/`, chacun imprime la taille des images qu'il ouvre, porte ses contrôles
et a sa sortie collée dans `mesures/<nom>.out` : `m1_structure.py` (repères et structure verticale)
· `m2_compteurs.py` (boîtes et profils des compteurs) · `m3_encres.py` (lignes de texte, hauteurs,
encres, contrastes) · `m4_homologue.py` (140 contre 141 : rangées or, lignes et **largeur du
libellé**, + md5 du rendeur) · `m5_chrome_et_couche.py` (bandeau, tenue du cadre or, couche globale)
· `m6_halo_et_capitales.py` (profil du halo, **hauteurs de capitale isolée**, dessin du `L`) ·
`m7_1920_et_boites.py` (1920 et modelé des boîtes) · `m8_chrome_partage.py` (ce qui est du bandeau
partagé et non de ㊵, avec son contrôle négatif) · `m9_pied_du_panneau.py` (le bord bas et sa
force) · `m10_forme_des_chiffres.py` (modulation du « 0 », halo re-mesuré en 1920) ·
`m11_source_et_dock.py` (`@keyframes` de la famille `.bln6`, place du dock, artefact du `É`).
Aucun chiffre de ce rapport n'est produit hors de ces scripts.

**4. Les deux pièges payés dans ce tour, écrits pour le suivant.**

*(a) Un détecteur aveugle rend « absent » ce qui est seulement éteint.* Mes trois premiers
détecteurs du cadre or (`r>140 & g>100 & b<120`, `L>60`, `r>90`) ne voient rien sous L ≈ 60. Le
bord bas du panneau est à (41,36,32), L = 36 : tous l'ont manqué, et j'ai d'abord écrit « aucun
bord bas », qui est **faux**. Ce qui l'a démasqué : éclaircir le pied ×5 et le **regarder**, puis
mesurer « chaud et plus clair que le fond du MÊME x 40 px plus haut ». Et la première version de ce
détecteur relatif a raté le bord bas **connu** de la référence, parce qu'elle prenait son fond sur
la rangée testée — c'est le contrôle positif qui l'a dit, pas moi. ⇒ sur une image sombre, tout
« absent » doit passer par un contrôle positif sur une occurrence connue, et par l'œil éclairci.

*(b) Une bbox de ligne n'est pas une hauteur de capitale.* La ligne « INJECTER » fait 29 px et
« BLANCHIR » 25 : lu comme ça, le jeu rapetisse. Mais le `J` de DejaVu descend sous la ligne de
base ; mesurée sur une **capitale isolée**, la hauteur fait **23 → 25 px** — le jeu grossit, signe
inverse. Et le même seuil trop bas gonfle les LARGEURS d'encre là où la référence pose un halo
(« 00 » lu 187 px au seuil fond+25 contre 69 px au seuil 60) : une mesure de chasse prise là aurait
été fausse de 170 %. ⇒ une grandeur de texte se mesure sur un glyphe choisi, à un seuil posé
au-dessus de tout effet.
