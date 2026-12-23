# Juge visuel ⊥ — ㊱ L'horizon des possibles (screen_c6) — r6 — 2026-12-22

Dossier : `Tools/juge-visuel/screen_c6/r6-2026-12-22/` · Référence : `reference-1080x2102.png`
(cadre **#113**) · CSS canon : `mesures/css-hrz6.css` · Captures : `J03_*` (une carte, flux
fabriqué) et `J05_*` (état vide servi), 1080×2400 et 1080×1920 · Client `a8b5a874`, back `64537793`.
Scripts : `mesures/*.py` ; **sorties collées dans `mesures/sorties/*.txt`**, un fichier par script.

> **Index des cadres — vérifié, pas supposé.** Le fichier porte 182 `div class="cadre…"` dont
> **5 `cadre-b`**. En n'énumérant que les 177 `class="cadre"` (0-based) : **#113** « L'horizon — ce
> qui s'ouvre », #114 « Le rabatteur a reculé », #115 « Prendre le second couteau », #116 « Sans les
> textes », **#117** « Rien à l'horizon », #118 « Ce qui manque encore ». L'énumération naïve décale
> de **+5**. Les **six** cadres sont extraits : `mesures/cadre-113.html` … `cadre-118.html`.

---

## Verdict : **NON APPROUVÉ**

**Un seul écart de classe A/B**, et il est petit : le panneau d'explication de J03 est rendu **sans
son surtitre**, alors que les **quatre** `.pann` du groupe 113-118 le portent et que le client sait
le rendre (il le fait en J05). `dossier.md` : « *L'écran est APPROUVÉ s'il ne reste aucun A/B* » —
un élément absent est dans la liste A/B, donc le verdict bascule, même pour 18 px d'encre.

Tout le reste est d'une fidélité remarquable : plusieurs tokens à **0 ⁄255**, le rythme vertical au
pixel, les deux voiles translucides du fond à **≤ 3 ⁄255**, et le halo des compteurs — refait
proprement — **conforme**.

> ⚠️ **Un écart que j'ai cru voir et que ma propre mesure a détruit.** J'avais d'abord classé
> MAJEUR ⁄ A/B un halo de compteurs « 2 à 4× trop fort », sur un profil **vertical**. Ce profil porte
> deux confusions : sous la ligne de base il entre dans les rangs du **libellé**, et l'écart E4
> descend les chiffres de 6 px, si bien que réf et jeu n'y entrent pas à la même distance. Le profil
> **horizontal** à mi-hauteur des chiffres (`13`) n'a ni l'un ni l'autre — et il dit **conforme**
> (ligne 21 du contrôle positif). Le chiffre est passé en contrôle positif, pas au verdict.

---

## Contrôle positif — ce que l'instrument trouve ÉGAL

Repère : origine = coin haut-gauche du **cerne d'or** (`01`) — réf `(21, 460)`, captures `(18, 529)`
à 2400, `(18, 429)` à 1920. Échelle **1,0058**. « % » = part de la **hauteur de cerne visible**
(réf 1610 px ; captures 1680 px à 2400, 1300 px à 1920 — le pied du cerne y est éteint par le voile
du dock, cf. A1 : c'est la hauteur *visible*, pas forcément celle du panneau).

| # | grandeur | référence | jeu | écart | script |
|---|---|---|---|---|---|
| 1 | largeur du cerne (échelle) | 1038 px | 1044 px | **+0,58 %** (≤ 1,5 %) | 01 |
| 2 | filet d'or de l'enseigne | y_rel **180..186**, **7 px**, `(176,141,62)` | y_rel **180..186**, **7 px**, `(176,141,61)` | **0 px ⁄ 1 ⁄255** | 05b |
| 3 | bord des boîtes `#2a3648` | `(42, 54, 72)` | `(42, 53, 73)` | ≤ 1 ⁄255 | 02 |
| 4 | fond de carte `.ct` `#111823` | `(17, 24, 35)` **exact** | `(13, 22, 34)` | ≤ 4 ⁄255 | 03 |
| 5 | fond de liste `.elast` `#0d0f10` | `(13, 15, 16)` **exact** | `(12, 12, 12)` | ≤ 4 ⁄255 | 03 |
| 6 | fond de fenêtre `.fen` `#0a0e16` (5ᵉ centile) | `(9, 13, 22)` | `(13, 14, 23)` | ≤ 3 ⁄255 | 11 |
| 7 | fond du CTA `.cta6` `#16191b` | `(22, 25, 27)` **exact** | `(22, 22, 28)` | ≤ 3 ⁄255 | 03 |
| 8 | encre du titre `#f2c96b` | `#f2c96b` | `#f2c96a` | 1 ⁄255 | 05 |
| 9 | **chasse du titre** « L'horizon » | **405 px** | **405 px** | **0 px** | 05b |
| 10 | capitale du titre (« L ») | 45 px | 45 px | **0 px** | 05 |
| 11 | capitale du sous-titre | y_rel **129..146**, h **18** | y_rel **129..146**, h **18** | **0 px** | 05b |
| 12 | chasse du sous-titre | 657 px | 656 px | 1 px | 05b |
| 13 | **accent du « À » du sous-titre** | présent, y_rel 124, x 628..633 | **présent**, y_rel 125, x 632..636 | — | 12 B |
| 14 | hauteur de l'enseigne | 166 px | 165 px | 1 px | 08 |
| 15 | hauteur de la bande des compteurs | 114 px | 114 px | **0 px** | 08 |
| 16 | haut de `.elast` | y_rel 365 | y_rel 366 | 1 px | 08 |
| 17 | haut de la carte 1 | y_rel 394 | y_rel 395 | 1 px | 08 |
| 18 | haut de l'encre du titre de carte | y_rel **420** | y_rel **420** | **0 px** | 04 |
| 19 | encre des chiffres `#7fd4d9` | `#7fd4d9` | `#7fd4d9` | **0 ⁄255** | 05 |
| 20 | hauteur des chiffres | 39 px | 38 px | 1 px | 07 |
| **21** | **HALO des compteurs** — profil **horizontal** à mi-hauteur des chiffres, hors libellé et hors décalage vertical | levée G à 2 ⁄ 4 ⁄ 8 ⁄ 12 ⁄ 16 ⁄ 20 ⁄ 25 px : **c1 g.** 28 ⁄ 25 ⁄ 19 ⁄ 14 ⁄ 9 ⁄ 5 ⁄ 2 · **c3 d.** 19 ⁄ 16 ⁄ 12 ⁄ 8 ⁄ 4 ⁄ 2 ⁄ 1 | **c1 g.** 20 ⁄ 17 ⁄ 14 ⁄ 10 ⁄ 7 ⁄ 4 ⁄ 1 · **c3 d.** 27 ⁄ 25 ⁄ 20 ⁄ 15 ⁄ 10 ⁄ 6 ⁄ 2 | **≤ 9 ⁄255**, **signe variable selon le compteur et le côté** (la réf est la plus forte à gauche du compteur 1), **extinction à la même distance, 25-30 px** | 13 A/B |
| 22 | halo : l'effet porte-t-il sur le GLYPHE ou sur la BOÎTE ? | levée nulle à 8-92 % de la fenêtre, loin de l'encre | **idem, (0,0,0) à (1,1,0)** | hypothèse « effet sur le bloc » **écartée des deux côtés** | 13 D |
| 23 | lueur interne de `.fen` au ras du bord | levée `(5, 9, 8)` | levée `(4, 7, 6)` | ≤ 2 ⁄255 | 13 C |
| 24 | dénominateur « /n » | **h 26 × l 32** | **h 26 × l 32** | **0 px** | 08 |
| 25 | libellés des compteurs (3) | l 128 ⁄ 165 ⁄ 164, h 18 ⁄ 22 ⁄ 15 | l 127 ⁄ 164 ⁄ 163, h 19 ⁄ 21 ⁄ 15 | ≤ 1 px | 04 |
| 26 | encre des libellés `#8a979c` | `#8a979c` | `#8a979c` | **0 ⁄255** | 05 |
| 27 | capitale du titre de carte (serif) | 26 px | 25 px | 1 px | 05 |
| 28 | étiquette « VU » — **bon témoin : carte 2 de la réf**, pas la carte 1 (« neuf », `#ffd23f`) | `#8a979c`, h 15, **l 33** | `#8a979c`, h 15, **l 33** | **0** | 09 A |
| 29 | encre des conditions `#b9ad92` | `#b9ad92`, h 23 | `#b9ad92`, h 23 | **0** | 05 |
| 30 | couleur de la puce de condition | `(217, 171, 78)` = `#d9ab4e` **exact** | `(217, 171, 77)` | 1 ⁄255 | 12 D |
| 31 | retrait du **titre** dans la carte | 36 px du bord | 34 px du bord | 2 px | 09 B |
| 32 | capitale du CTA | 23 px | 23 px | **0 px** | 05 |
| 33 | boîte du CTA en x | 50..1029 | 47..1032 | bord à bord | 06 |
| 34 | centrage du titre | centre 534,0 | centre **540,0** (panneau : 539,5) | 0,6 % | 05b |
| 35 | centrage de « La prendre » ⁄ « Plus tard » | — | centre **539,5** = centre exact | **0** | 04 |
| 36 | contraste de tous les textes mesurés | — | **min 5,08:1** ; « VU » 6,05 ; libellés 6,35 | doctrine ≥ 4,5 ✔ | 05 |
| 37 | **fond du panneau — les deux voiles translucides** (or α 0,15 en haut, cyan α 0,07 en bas, sur `#111823→#0b1016→#0d0f10`) | profil de 19 points sur la marge gauche | même profil, même forme non monotone | **≤ 3 ⁄255 sur les 19 points** | 10 |
| 38 | centrage vertical de l'état vide (J05) | canon `align-items:center` | 2400 : 2 px ; 1920 : 1,5 px | — | 04 + 08 |
| 39 | débords | — | lignes d'encre entières, **aucune encre dans les 40 px sous le cerne**, 4 captures | — | 09 C |

> **Le piège du socle est refermé, pas contourné.** « Unity compose en LINÉAIRE, la maquette HTML en
> sRGB : recopier une opacité est un changement d'unité silencieux. » Deux voiles translucides
> (α 0,15 et 0,07) sur un dégradé à trois arrêts sont mesurés **sur le pixel résultant** et sur
> **toute la hauteur** du panneau — pas seulement là où encre et fond se confondent. Écart maximal :
> **3 ⁄255**. Le contrôle négatif du script 10 confirme que le profil **varie** (14 ⁄255 sur le bleu) :
> on ne mesure pas un aplat. À 95 % de la hauteur le fond vaut `(15,19,21)` en réf et `(14,19,22)` en
> jeu, et **non** le `#0d0f10 = (13,15,16)` du dégradé nu — c'est la levée du voile cyan, présente
> des deux côtés. Le modèle de mélange du client est **juste**.

Contrôles **négatifs** passés : `#111823` séparé de `#0d0f10` (19 ⁄255, `03`) · or du titre séparé du
gris du sous-titre (57 ⁄255, `05`) · étiquette « neuf » séparée de « vu » (117 ⁄255, `09`) · `.elast`
2400 ≠ 1920 (766 ≠ 386 px, `08`) · aucun aplat classé « bord » (`02`, `06`) · aucune ligne d'or
pleine largeur hors enseigne (`05b`) · levée nulle loin de l'encre (`13 D`) · vide de `.elast` sans
aucune encre (`04`, `14`).

---

## 0. L'écran, tel que la maquette le dit

**But.** Voir ce qui peut s'ouvrir pour la famille — des *possibilités* nommées, chacune avec ses
conditions —, savoir laquelle est à portée, et en prendre une ou l'écarter. Ce n'est pas une
boutique : on y lit un état du monde.

**Ordre de lecture.** 1) **« L'horizon »**, or serif, capitale 45 px, souligné d'un filet d'or de
7 px — seul élément chaud du haut. 2) Les **trois compteurs cyan** `#7fd4d9`, chiffres 39 px, seuls
pixels froids et vifs : combien est à portée, pris, reculé. 3) La **pile de cartes**, plaques
`#111823` sur liste `#0d0f10`, titre serif puis conditions à puce d'or. 4) Le **CTA d'or** cerné.

**Zones.** chrome du shell (hors écran) · cerne d'or · enseigne · bande de trois compteurs · liste
élastique · pied (CTA + note).

**Traits d'identité.** (a) le **cerne d'or** `#b08d3e` à 5 px du bord ; (b) le **filet d'or de 7 px**
qui scelle l'enseigne ; (c) le **cyan `#7fd4d9`** des compteurs, seule couleur froide ; (d) la
**matière à trois étages** — carte `#111823` sur liste `#0d0f10` sur panneau dégradé voilé d'or en
haut, de cyan en bas ; (e) la **puce d'or `#d9ab4e`** devant chaque condition tenue, la **croix rouge
`#ff5a4d`** devant celles qui manquent.

**Grammaire du panneau d'explication** (`.pann`), que la suite met en cause : **trois** fentes —
une **étiquette** en petites capitales grises (`<i>`), une **phrase** en grand serif (`<b>`), un
**corps** (`<small>`). Les quatre `.pann` du groupe les remplissent toutes les trois.

---

## 4. Lecture globale — l'écran en jeu se lit-il comme la maquette ?

Oui, à un manque près. Le but est lisible sans glose, l'ordre de lecture est **le même**, et les
cinq traits d'identité sont mesurés égaux : cerne, filet de 7 px à la même ligne, cyan `#7fd4d9`
exact **avec son halo conforme** (≤ 9 ⁄255 d'écart, extinction à la même distance), trois étages de
matière à ≤ 4 ⁄255, puce d'or à 1 ⁄255 — et jusqu'aux deux voiles translucides du fond, à ≤ 3 ⁄255.

Le seul écart que **perçoit** un joueur est un **manque**, et il est discret : le panneau
d'explication n'a que **deux registres au lieu de trois**. Sa phrase-étiquette « Ce qui s'ouvre, et
pourquoi » occupe la fente du **grand serif** (capitale 35 px), où elle fait écho au sous-titre de
l'écran, et la fente de l'**étiquette grise** reste vide. Ce n'est pas une nuance de pixel : les
**quatre** `.pann` du groupe 113-118 portent leur `<i>`, le cadre **#115** — qui est le vrai
homologue structurel de J03, le seul à réunir `.cartes` + `.pann` + `.pied` — le porte aussi, et le
client **sait** le rendre puisqu'il le fait en J05. **E1, classe A/B (élément absent).** Gravité
**MINEUR** et non MAJEUR : 18 px d'encre grise ne se voient pas au premier regard ; c'est la règle du
dossier (« APPROUVÉ s'il ne reste aucun A/B »), pas la magnitude, qui fait basculer le verdict.

Ce qui n'est **pas** un écart, et qu'il faut dire pour qu'on ne le « corrige » pas : (i) à 1080×2400
la liste ne se remplit qu'à **21,0 %** et laisse **605 px (36,0 %)** de boîte vide — mais la CSS
canon produirait exactement cela avec une seule carte (`.elast{flex:1}`, `.cartes` sans
`flex-grow`), la boîte garde son fond et son bord, et le nombre de cartes est ASSUMÉ ; (ii) le titre
du panneau d'explication est plus gros que celui de la carte — rapport **1,40**, exactement celui
qu'impose la CSS canon (13 ⁄ 9,4 = 1,38) ; (iii) l'accent du « À » du sous-titre **est bien là**
(y_rel 125) ; (iv) **le halo des compteurs est conforme** — voir l'avertissement en tête.

---

## 3. Écarts — table imposée par `dossier.md`

**Convention de la colonne « critère »**, définie ici faute d'accès aux rapports r1-r5 (non fournis) :
`DÉJÀ APPLIQUÉ` = l'écart découle d'une règle déjà en vigueur dans ce dossier (ligne ASSUMÉE, ruling
cité, chrome partagé) ; `NOUVEAU` = non couvert par `dossier.md`, levé ici pour la première fois.

| id | gravité | classe | critère | écart | mesure | non vérifié |
|---|---|---|---|---|---|---|
| **E1** | MINEUR | **A/B** | NOUVEAU | **Le panneau d'explication est rendu sans son surtitre `.pann i`** : deux registres au lieu de trois, et la phrase-étiquette passe dans la fente du grand serif | J03 **2400** : **3 lignes** d'encre (titre serif capitale 35 à y_rel 1201..1246 ; corps 1263..1291 et 1297..1318). J03 **1920** : **2 lignes** (821..866, 883..938) — **aucun surtitre aux deux résolutions**. J05 : **5 lignes**, surtitre « POURQUOI C'EST VIDE » compris (`#8a979c`, capitale 19 px, contraste **6,05:1**) aux deux résolutions. **Homologues : 4 `.pann` sur 4** dans le groupe — #114 `<i>le rabatteur</i>`, **#115 `<i>le second couteau</i>` (seul cadre à réunir `.cartes` + `.pann` + `.pied` : l'homologue structurel exact de J03)**, #116 `<i>ce que le serveur envoie vraiment</i>`, #117 `<i>pourquoi c'est vide</i>`. (`09 D`, `04`, `14`, `cadre-114..117.html`) | **quel texte** devrait tenir la fente `<i>` : aucun cadre ne nomme CE panneau. **Chemin de réfutation** : je n'ai pas lu le contrat de l'écran (LOT-HORIZON ⁄ ruling du 22/12) — **s'il spécifie ce panneau sans surtitre, ce finding tombe** |
| **E2** | MINEUR | C | DÉJÀ APPLIQUÉ | **Vide de la liste** : `.elast` garde sa hauteur élastique avec une seule carte | réf : 1045 px, cartes 947 → **rempli à 90,6 %**, vide 98 px (6,1 %). Jeu 2400 : 766 px, carte 161 → **rempli à 21,0 %**, **vide 605 px = 36,0 %** ; 1920 : 225 px = 17,3 %. Fond du vide **≤ 4 ⁄255** du token, bord 1 ⁄255, rien de coupé. **La CSS canon ferait de même avec une carte** ⇒ conséquence de l'écart ASSUMÉ sur le nombre de cartes, pas du client (`08`, `03`, `09`) | la liste **pleine** et la « liste défilante » de la ligne ASSUMÉE : aucune capture |
| **E3** | MINEUR | C | NOUVEAU | **Le titre de l'enseigne est posé 10 px plus bas**, et son écart au sous-titre se resserre d'autant | mesuré **comparable** (bas du titre → haut de la **capitale** du sous-titre, jamais → un accent) : réf **29 px** ; J03 **19 px à 2400 ET à 1920** ; J05 **20 px** → **−34 %**. Le sous-titre et le filet d'or sont à la **même ligne au pixel** (capitale y_rel 129..146 ; filet 180..186) et le bloc fait la même hauteur (166 ⁄ 165) ⇒ **redistribution interne**. *Même cause que E4.* (`12 A`, `05b`, `14`) | — |
| **E4** | MINEUR | C | NOUVEAU | **Les chiffres de compteur sont posés 6 px plus bas**, et leur écart au libellé se resserre d'autant | chiffres y_rel **241..279 → 247..284** (2400) et **246..286** (1920) ; écart chiffres→libellé **17 px → 11 px** (2400), **9 px** (1920) ; le libellé ne bouge pas (y_rel 297 ⁄ 296). *Même signe et même mécanique que E3 : le texte descend dans une boîte à hauteur fixe et mange l'espace du dessous — **une seule cause pour E3 et E4**.* (`12 C`, `14`) | — |
| **E5** | MINEUR | C | NOUVEAU | **La ligne de condition est moins rentrée, et sa puce plus petite** | retrait depuis le bord gauche de la carte (x 82 réf ⁄ 75 jeu) : puce **44 → 35 px** (−20 %), texte **69 → 54 px** (−22 %) — **identique à 1920** (puce x 110, texte x 129, bord 75). Le retrait du **titre** et de la **description** est juste (36 ⁄ 34 px) ⇒ **écart sélectif : c'est le conteneur de la LIGNE de condition**, pas la carte. Puce : boîte d'encre **5 × 4 px → 3 × 3 px**, couleur juste à 1 ⁄255. Canon `.cnd6 span{padding-left:9px}` = 32,4 px ; mesuré ≈ 20 px (`09 B`, `12 D`, `14`) | — |
| **E6** | MINEUR | C | DÉJÀ APPLIQUÉ | **Le CTA perd la capitalisation du canon** (`.cta6{text-transform:uppercase}`) : « La prendre » en casse mixte | capitale **23 px des deux côtés** (0 px), encre `#f2c96b → #f2c96a`, boîte bord à bord, interlettrage conservé. **Tranché : pas d'écart à porter au verdict** — `dossier.md` écrit lui-même les nouveaux libellés « **La prendre ⁄ Plus tard** » en casse mixte, donc la casse est **à l'intérieur** de l'écart ASSUMÉ. Relevé pour mémoire (`05`, `06`) | — |
| **E7** | MINEUR | C | NOUVEAU | **Boîte du CTA 8 px plus basse** | hauteur bord à bord : réf **94 px** (y_rel **1442..1535**) ⁄ jeu **86 px** (y_rel 1391..1476 à 2400 ; 85 px à 1920) → **−8,5 % de la boîte**, 0,48 % du panneau. Texte identique (capitale 23 px) ⇒ c'est le **rembourrage** (canon `.cta6{padding:8px}` = 28,8 px) (`08`) | — |

**Aucun BLOQUANT. Aucun MAJEUR. Un seul A/B (E1) ⇒ NON APPROUVÉ** par la règle du dossier.

**Écart RETIRÉ en cours de rapport** — *halo des compteurs « 2 à 4× trop fort »* : mesuré d'abord
verticalement (`07`, puis `11`), il disparaît au profil horizontal (`13`), qui est le seul sans le
libellé ni le décalage de E4. Il est passé en contrôle positif, ligne 21. Le script `07` porte en
tête la mention de son contrôle de fond **échoué** (8 et 7 ⁄255, fond pris dans la lueur interne de
`.fen`) pour qu'on ne le relise pas comme une mesure valide.

### ASSUMÉS — vérifiés « rendus proprement »

| ligne de `dossier.md` | constat |
|---|---|
| valeurs ⁄ nombre de cartes ⁄ bandeau différents | **propre** : boîte de liste à son fond et son bord canon, carte en haut, rien d'étiré, rien de coupé (E2) |
| pied « La prendre ⁄ Plus tard » | **propre** : les deux gestes lisibles, centrés au pixel (539,5), contrastes **11,44:1** et **8,21:1** (voir E6, E7) |
| aucun prix en jetons | **vérifié sur les 4 captures** : aucun chiffre de coût, ni carte ni bouton ; pas de « 0 » ni de libellé de repli |
| panneau « Ce qui s'ouvre, et pourquoi » | fond et proportions au canon (1,40 contre 1,38) — mais **pas rendu proprement** : voir **E1** |
| ligne `capability.x` absente | **vérifié** : aucune clé technique, aucune chaîne à point, dans les 4 captures |
| paragraphe de description dans la carte | **propre** : encre `#b9ad92`, contraste 8,19:1, non tronqué |
| compteur « déjà prises » à « — » | tiret rendu (barre d'encre de 7 px), centré, pas de « 0 » menteur ; son halo suit **la même loi** que celui des chiffres — étendu à seuil 12 ⁄255 : **87 px en réf (pour « 01 ») contre 78 px en jeu (pour « — »)**, donc pas de disque disproportionné (`13 E`) |
| pied du cerne masqué par le dock | confirmé : les montants d'or s'éteignent sous le voile du dock — ARBITRAGE |
| étiquette « neuf » en `#f2c96b` | **NON VÉRIFIABLE** : aucune capture ne montre une carte « neuf » (§6.2) |

### ARBITRAGES

| id | objet | constat |
|---|---|---|
| **A1** | **Chrome partagé du shell** (hors verdict ㊱ par `dossier.md`) | bandeau : un **glyphe gris en crochet** traverse « 10 000 € » là où `hud-canon-1176.png` pose une barre de progression ; dock : **4 cercles vides, aucune icône**, contre quatre glyphes au canon ; 3ᵉ onglet « **FILIÈRE** » contre « MARCHÉ » |
| **A2** | **Police** | indécidable depuis une image. Indice fort : **chasse du titre identique au pixel (405 px)**, capitales à ≤ 1 px ⇒ aucun écart de famille *perceptible*. Trancherait : `fc-match 'Georgia'` sur la machine de rendu + l'asset réellement lié côté client |
| **A3** | **Le sous-titre promet un prix que l'écran ne donne pas** | « CE QUI S'OUVRE, ET À QUEL PRIX » est rendu fidèlement (chasse 657 ⁄ 656) ; or la décision du 08/10 supprime **tout** affichage de coût. Contradiction **canon ⟷ contrat**, pas un défaut du client : le texte vient du cadre #113. À trancher hors de cet écran |
| **A4** | **« Plus tard » n'a ni cadre ni soulignement** | sa nature de *geste* n'est portée que par le libellé ; le canon n'a à cet endroit qu'une **note** `.note6`. `dossier.md` dit « aucun cadre nommé pour ce pied » — exact pour un pied à **deux** gestes ; **#115 en montre un à un seul geste** (`.pied` + `.cta6` « PRENDRE »), et c'est le plus proche qui existe |

---

## 5. Autres résolutions

**1080×2400 (cible), J03 et J05 : tient.** Rien de coupé — toutes les lignes d'encre du script 04
sont entières dans leur boîte, et le script 09 C ne trouve **aucune encre dans les 40 px sous le
cerne** (en dessous, c'est le dock : A1). Proportions : enseigne 9,8 %, compteurs 6,8 %,
`.elast` 45,6 %, `.pann` 11,6 %, CTA 5,1 %.

**1080×1920, J03 et J05 : tient.** Mêmes constats. Les blocs à hauteur fixe sont **identiques au
pixel** à ceux de 2400 (enseigne 166 ⁄ 165, compteurs 114, carte 1 161 px, `.pann` 195 px, CTA
85 ⁄ 86 px) ; seule `.elast` absorbe la différence — **386 px contre 766 px** en J03, **515 contre
895** en J05 : comportement élastique du canon (`.elast{flex:1}`, tout le reste `flex:none`),
conservation des **px**, pas des **%**.

**Écarts re-mesurés à 1920, pas déduits** (`mesures/sorties/14-1920.txt`) : **E1** (2 lignes de
`.pann` en J03 contre 5 en J05), **E3** (écart comparable 19 px, identique à 2400), **E4** (chiffres
y_rel 246..286 ; écart au libellé 9 px), **E5** (puce x 110, texte x 129, bord de carte 75 —
retraits identiques à 2400), **E7** (CTA 85 px). **E6** est une casse, invariante par résolution.
**E2** est le seul à changer de magnitude : le vide de la liste passe de **17,3 % à 1920** à
**36,0 % à 2400 (la cible)** — c'est l'unique écart propre à une résolution.

**État vide (J05), aux deux résolutions :** `.rien` est **centré verticalement** dans `.elast` comme
le veut le canon — 2400 : boîte abs 897..1787 (centre **1342**), texte 1306..1382 (centre **1344**)
→ **2 px** ; 1920 : boîte 795..1309 (centre **1052**), texte 1016..1091 (centre **1053,5**) →
**1,5 px**. Structure et textes conformes au cadre **#117**, surtitre compris.

---

## 6. Ce que je n'ai pas pu vérifier

1. **Le contrat de l'écran** (LOT-HORIZON §2, ruling d'orchestrateur du 22/12) n'est pas au dossier.
   C'est le **chemin de réfutation de E1**, le seul finding qui porte le verdict : s'il spécifie ce
   panneau **sans** surtitre, E1 tombe et l'écran est APPROUVÉ. *Trancherait* : le texte du contrat.
2. **Quatre des cinq états de carte.** Une seule est à l'écran (`vu`, abordable). Non vérifiés :
   l'étiquette « **neuf** » — donc **la ligne ASSUMÉE sur `#f2c96b` vs `#ffd23f` n'est pas
   vérifiable** —, la carte « éteinte » (`.ct.hs{opacity:.46}`, `.cta6.eteint`), la carte reculée
   (bord `#ff5a4d` + ligne `.recul`), la carte prise (`.ct.pris`), et la **croix rouge** des
   conditions manquantes. *Trancherait* : une capture d'un flux à 4 cartes en états mêlés — c'est
   exactement le cadre **#113**.
3. **J03 n'a été comparé au pixel qu'au cadre #113**, qui n'a **pas** de `.pann`. Son homologue
   structurel est **#115** (`.cartes` + `.pann` + `.pied`), dont **aucune planche rendue n'existe**
   au dossier : la géométrie du couple carte + panneau + pied n'est donc pas vérifiée contre une
   image. *Trancherait* : un rendu de **#115** à 1080 de large.
4. **La liste défilante** (ligne ASSUMÉE) : aucune capture ne déborde. *Trancherait* : une capture
   avec assez de cartes.
5. **La géométrie de l'état vide contre #117** : aucune planche rendue de #117 non plus ; j'ai
   comparé **structure, textes et CSS** — pas des pixels contre des pixels.
6. **L'animation.** Mesure qui désamorce la question *pour cet écran* : la CSS déclare **290
   `@keyframes` au total mais ZÉRO dans le bloc `.hrz6`**, aucune propriété `animation` sur un
   sélecteur `.hrz6`, aucun style inline animé dans les cadres #113 ⁄ #117 ⇒ **la maquette de ㊱ est
   immobile**, une capture figée est ici la bonne comparaison, et il n'y a pas d'image figée mal
   tombée à juger. *Trancherait côté client* : une paire T ⁄ T+1.
7. **La source HTML est plus récente que la planche de référence.** Le PNG montre « PRENDRE —
   3 JETONS » et « 3 jetons » par carte ; or **aucun des six cadres 113-118 ne contient de `.cout`**
   et #113 porte un `.cta6` réduit à « PRENDRE ». La planche fait autorité (`dossier.md`), mais je ne
   peux pas me servir de la CSS pour juger ce qui a disparu de la source. *Trancherait* : le SHA de
   `ecrans-brennar-6.html` au rendu du PNG.
8. **La provenance de trois chaînes à l'écran.** `journal.tsv` (relu avec `Read`, pas via `rtk`)
   liste les textes de J03 **sans** « *Mise de côté, elle revient demain.* », « *La prendre* » ni
   « *Plus tard* », pourtant bien à l'écran. Servies ou écrites en dur ? *Trancherait* : une ligne de
   journal, ou la clé i18n de chacune.
9. **Le halo du « — »** n'a pas d'homologue de glyphe dans #113 (qui montre « 01 ») : seule la
   **fenêtre** est comparable, et elle l'est (87 px ⁄ 78 px d'étendue, `13 E`).
10. **Les zones de toucher** : une image ne dit pas où l'on peut appuyer (A4).
11. **Le chrome** (A1) est signalé, non mesuré contre le canon HUD : `dossier.md` l'exclut du verdict.

---

## Annexes

### 1. Inventaire de la référence (cadre #113)

Repère : y_rel au cerne `(21, 460)` ; panneau 1038 px de large ; 1080 px = 300 CSS (×3,6).

| id | catégorie | parent | bbox (y_rel) | remplissage ⁄ forme | texte |
|---|---|---|---|---|---|
| `P.cerne` | cerne | panneau | 0..1609, x 21..1058 | trait 1 px `#b08d3e` + liseré noir, rayon 3 | — |
| `P.fond` | fond | panneau | 0..1609 | dégradé 3 arrêts + **voile or** (haut) + **voile cyan** (bas) ; profil 19 pts | — |
| `P.enseigne` | plaque | panneau | 21..186 (10,3 %) | dégradé, bord `#2a3648`, **bas : or 7 px à 180..186** | — |
| `P.ens.titre` | titre | enseigne | **53..100**, x 332..736 | — | « L'horizon » serif, capitale **45**, `#f2c96b`, chasse **405** |
| `P.ens.stitre` | texte | enseigne | 125..149 (accent 124), x 208..864 | — | « CE QUI S'OUVRE, ET À QUEL PRIX », capitale **18**, `#b9ad92`, chasse **657** |
| `P.fen1..3` | jauge | panneau | 219..332 (7,1 %) | `#0a0e16` (5ᵉ c. `(9,13,22)`), bord `#2a3648`, lueur interne levée `(5,9,8)` | chiffres y_rel **241..279**, h 39, `#7fd4d9`, halo éteint à 25-30 px ; « /5 » h 26 × l 32 ; libellés 297..318 |
| `P.elast` | liste | panneau | 365..1409 (**64,9 %**) | `#0d0f10` **exact**, bord `#2a3648`, ombre interne | — |
| `P.ct1..4` | carte | elast | 394..604 · 618..827 · (3 : bord rouge) · 1132..1340 | `#111823` **exact** ; h ≈ **210 px** | titre serif capitale **26** `#eae0c8` ; clé `#7a838d` ; conditions `#b9ad92` h 23, **puce 5 × 4 px `#d9ab4e`** à 44 px du bord, texte à 69 px |
| `P.ct.etiq` | médaillon | carte | c1 : 420..435, l 59 · c2 : 644..658, x 926..958 | — | c1 « NEUF » `#ffd23f` ; **c2 « VU » `#8a979c`, h 15, l 33 (le bon témoin)** |
| `P.cta` | CTA | pied | **1442..1535 (94 px)**, x 50..1029 | `#16191b` **exact**, bord 1 px `#b08d3e` | « PRENDRE — 3 JETONS », capitale **23**, `#f2c96b` |
| `P.note` | texte | pied | 1558..1577 | — | « écarter une carte est **définitif** », `#8a979c` + `#f2c96b` |

**Couche globale (réf).** Palette : fond `#111823→#0d0f10` voilé, encres `#eae0c8` ⁄ `#b9ad92` ⁄
`#8a979c`, accents `#f2c96b` ⁄ `#b08d3e` ⁄ `#d9ab4e` ⁄ `#7fd4d9` ⁄ `#ff5a4d`. Densité : `.elast`
**remplie à 90,6 %**. Rythme (y_rel) : 21 · 186 · 219 · 332 · 365 · 394 · 618 · 1132 · 1409 · 1442 ·
1535. **Pas de `.pann` dans #113** — c'est #114, #115, #116 et #117 qui en portent un, tous avec
leur surtitre `<i>`.

### 2. Inventaire de la capture (J03, 1080×2400)

Repère : cerne `(18, 529)` ; 1044 px × 1680 px visibles.

| id | catégorie | bbox (y_rel) | mesuré | verdict |
|---|---|---|---|---|
| `J.cerne` | cerne | 0..1679, x 18..1061 | `#b08d3e` ; pied éteint sous le dock | ÉGAL ⁄ A1 |
| `J.fond` | fond | 0..1679 | profil des 2 voiles à **≤ 3 ⁄255** | **ÉGAL** |
| `J.enseigne` | plaque | 22..186 (9,8 %) | h 165 ; filet d'or **180..186**, 7 px | ÉGAL |
| `J.titre` | titre | **64..110**, x 338..742 | capitale 45, chasse **405**, centre 540,0 | **E3** (y) ⁄ ÉGAL (chasse) |
| `J.stitre` | texte | 129..149 (accent **125**), x 212..867 | capitale 18, chasse 656 | ÉGAL |
| `J.fen1` | jauge | 220..333 | « 01 » y_rel **247..284** h 38 ; « /1 » **h 26 × l 32** ; libellé 296..316 ; halo éteint à 25-30 px | **E4** ⁄ halo ÉGAL |
| `J.fen2` | jauge | 220..333 | « — » (ASSUMÉ), barre d'encre 7 px, halo d'étendue 78 px | ASSUMÉ, rendu propre |
| `J.fen3` | jauge | 220..333 | « 00 » h 38 ; levée horizontale à ≤ 9 ⁄255 de la réf | ÉGAL |
| `J.elast` | liste | 366..1131 (45,6 %) | fond `(12,12,12)` ; **rempli à 21,0 %** | **E2** |
| `J.ct1` | carte | 395..555, h 161 | `#111823` à 4 ⁄255 ; titre capitale 25 à 34 px du bord ; description ; 1 condition, **puce 3 × 3 à 35 px**, texte à 54 px | ÉGAL ⁄ **E5** |
| `J.ct1.etiq` | médaillon | 421..435, x 938..970 | « VU » `#8a979c`, h 15, l 33 | **ÉGAL** (témoin : carte 2 de la réf) |
| `J.pann` | plaque | 1164..1358, h 195 | `#111823` à 4 ⁄255 ; **3 lignes, fente `<i>` VIDE** ; titre capitale 35 | **E1** |
| `J.cta` | CTA | 1391..1476, **h 86**, x 47..1032 | `#16191b` à 3 ⁄255 ; « La prendre » capitale 23 | **E6**, **E7** |
| `J.geste2` | geste | 1522..1543, x 456..623 | « Plus tard » `#b9ad92`, centre 539,5, contraste 8,21 | ASSUMÉ ⁄ A4 |
| `J.vide` | — | 556..1131 | **605 px vides (36,0 %)** | **E2** |

**Couche globale (jeu).** Mêmes familles, tous les tokens ≤ 4 ⁄255. Rythme (y_rel) : 22 · 186 · 220 ·
333 · 366 · 395 · 1131 · 1164 · 1358 · 1391 · 1476 — superposable à la référence jusqu'à la carte 1
(≤ 1 px) ; au-delà, la différence est le **contenu** (une carte au lieu de quatre, plus le panneau
ASSUMÉ).

### 3. Correspondance des repères

| image | origine (cerne) | largeur | hauteur de cerne **visible** | échelle |
|---|---|---|---|---|
| `reference-1080x2102.png` | (21, 460) | 1038 | 1610 | **1,000** |
| `J03 ⁄ J05 … 1080x2400` | (18, 529) | 1044 | 1680 (pied éteint par le dock) | **1,0058** |
| `J03 ⁄ J05 … 1080x1920` | (18, 429) | 1044 | 1300 (idem) | **1,0058** |

Toute mesure verticale est en **y_rel** à cette origine ; toute hauteur de bloc aussi en **% de la
hauteur de cerne visible** — seule unité comparable entre 2102, 2400 et 1920.

### 4. Scripts — `mesures/*.py`, sorties dans `mesures/sorties/*.txt`

| script | grandeur | contrôle positif | contrôle négatif |
|---|---|---|---|
| `01-reperes.py` | cerne, échelle, offsets | largeur : ratio 1,0058 | hauteur diffère 1920 ⁄ 2400 |
| `02-rythme.py` | frontières horizontales | bord = `#2a3648` exact | aplat non classé « bord » |
| `03-couleurs.py` | aplats contre tokens CSS | `.ct`, `.elast`, `.cta6` à **0 ⁄255** en réf | `#111823` ≠ `#0d0f10` (19 ⁄255) |
| `04-lignes.py` | lignes d'encre par zone | libellés même largeur | zone du vide ⇒ **0 ligne** |
| `05-textes.py` | encre, capitale, contraste | titre `#f2c96b`, compteurs `#7fd4d9` | or ≠ gris (57 ⁄255) |
| `05b-enseigne.py` | filet d'or, chasse, centrage | filet à y_rel 180..186, 7 px, partout | aucune ligne d'or hors enseigne |
| `06-geometrie-x.py` | colonnes de bord | cerne retrouvé aux x du script 01 | coupe dans un aplat ⇒ 2 bords |
| `07-compteurs.py` | « /n » (bon) ; halo (**À ÉCARTER**) | ⚠️ **son contrôle de fond ÉCHOUE (8 et 7 ⁄255)** : fond pris dans la lueur interne de `.fen` ⇒ **ses mesures de halo ne valent rien**, remplacées par `13` | profil hors `.fen` PLAT |
| `08-boites.py` | hauteurs, remplissage, CTA | filet d'or à y_rel 180..186 | `.elast` 766 ≠ 386 px |
| `09-temoin-et-debords.py` | bon témoin, retraits, débords | « neuf » sort à `#ffd23f` | « neuf » ≠ « vu » (117 ⁄255) |
| `10-fond-du-panneau.py` | voiles translucides (pixel résultant) | forme non monotone des deux côtés | le profil **varie** (14 ⁄255) |
| `11-halo.py` | halo, profil **vertical** | 5ᵉ centile de `.fen` sur le token, ≤ 3 ⁄255 | marge hors `.fen` stable — ⚠️ **conclusion biaisée** : les rangs du libellé et le décalage de E4 y entrent ; voir `13` |
| `12-finitions.py` | écart comparable, accent, chiffres, puce | J05 témoin interne du même sous-titre | colonne avant le sous-titre vide |
| `13-halo-horizontal.py` | **halo, mesure discriminante** (horizontale, ni libellé ni décalage) | fond sur le token | levée nulle loin de l'encre ⇒ pas d'effet « sur le bloc » |
| `14-1920.py` | E1, E3, E4, E5, E7 à 1080×1920 | filet d'or à y_rel 179..186 | vide de `.elast` sans encre |

Chaque script imprime la taille des images qu'il ouvre. Relançables : `python3 -I <script>.py` depuis
`mesures/`. Canon extrait : `cadre-113.html` … `cadre-118.html`, `css-hrz6.css`, `css-inline.css`.
