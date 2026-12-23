# Juge visuel ⊥ — ㉛ La loi / Le parloir — r-2026-12-22 — 2026-12-22

Captures jugées : `planches-client2-2026-12-22/E05_Loi_1080x2400.png`, `_1080x1920.png`,
`E05_Loi_bas_1080x1920.png`. Scripts : `mesures/m00…m13`, sorties collées en annexe 4.

## Verdict : APPROUVÉ (pour ㉛)

Le corps de l'écran ne porte **aucun écart A ni B** : couleurs, bords, pastilles, bloc à filet et
bouton du geste tombent tous dans la tolérance, plusieurs à **0/255** d'écart. Deux écarts B
subsistent, mais ils sont **portés par le chrome partagé** (identiques au pixel sur d'autres
écrans de la même planche) et ne sont pas l'ouvrage de ㉛ ; imputés à cet écran, ils le feraient
basculer en NON APPROUVÉ, d'où leur comptage à part, ci-dessous.

**Comptes** — ㉛ : **0 A · 0 B · 8 C**. Chrome partagé (hors périmètre) : **0 A · 2 B · 2 C**.

## Le cadre homologue — et il y en a deux

La capture est un **compte NEUF** : aucun prévenu, aucun avocat, aucune affaire.

- **Corps (rubrique + 3 options + bloc à filet) : cadre 68 « Lui trouver un avocat ».** Les trois
  options, leurs sous-titres, leurs pastilles et la note sur la filière y sont mot pour mot.
- **Bande basse (le geste) : cadre 67 « Ils ont arrêté un de vos coursiers ».** La source HTML du
  cadre 67 porte exactement `LUI TROUVER UN AVOCAT` + `le commis d'office fait ce qu'il peut`,
  les deux chaînes de la capture ; le cadre 68 porte `PRENDRE LE CABINET`. Juger ce bouton
  contre le 68 aurait fabriqué un faux écart de +37 % de hauteur (m05c) ; contre son vrai
  homologue, le 67, il reste **+5 px, 3,6 %** (m06b).
- **Sans homologue** : le titre « Le parloir », son sous-titre, et les deux états vides
  (VOS AVOCATS / AFFAIRES EN COURS). Aucun cadre « parloir vide » n'existe (dossier §État capturé).
  Les valeurs du HUD (10 000 € · Froid · JOUR 1 · Aube) sont des **données**, pas des écarts.

## Contrôle positif — ce que l'instrument trouve ÉGAL

| grandeur | référence | jeu | écart | script |
|---|---|---|---|---|
| bord de la carte 1 (vert) | `#4f7f3f` | `#4f7f3f` | **0/255** | m02 |
| bord de la carte 2 (gris) | `#303a44` | `#303a44` | **0/255** | m02 |
| bord de la carte 3 (or) | `#8a6a22` | `#8a6a22` | **0/255** | m02 |
| encre « EN PLACE » | `#7fc99a` | `#7fc99a` | **0/255** | m05b |
| encre « DISPONIBLE » | `#8d99a6` | `#8d99a6` | **0/255** | m05b |
| encre « À VOS RISQUES » | `#d9ab4e` | `#d9ab4e` | **0/255** | m05b |
| libellé de rubrique | `#7e8b98` | `#7e8b98` | **0/255** | m09b |
| fond du panneau | `#1a1e23` | `#191d22` | 1/255 | m02 |
| remplissages carte 1/2/3 | `#22301f` / `#1e242b` / `#2e2114` | `#22311c` / `#1c222a` / `#2e2216` | 3 / 2 / 2 | m02 |
| remplissage + bord du bouton | `#241c11` / `#5a4a2a` | `#221c0d` / `#5a492a` | 4 / 1 | m02 |
| filet gauche du bloc note | `#3b4650` | `#3b474f` | 1/255 | m02 |
| épaisseur du filet séparateur | 3 px | 3 px | 0 | m09 |
| épaisseur du filet de bande basse | 7 px | 7 px | 0 | m01/m06 |
| hauteur de capitale du titre (`L`) | 33 px | 34 px | +1 | m04c |
| hauteur d'encre du sous-titre de carte | 23 px | 23 px | 0 | m03b |
| hauteur d'encre du libellé de rubrique | 26 px | 26 px | 0 | m03c |
| retrait bord de carte → titre de carte | 33 px | 32 px | −1 | m04d |
| intitulé du geste (vs cadre 67) | 355 × 61 px | 354 × 67 px | −1 / +6 | m06b |
| aide du geste (vs cadre 67) | 351 px de large, x 637 | 350 px, x 644 | −1 / +7 | m06b |
| contraste de l'aide du bouton | 4,98:1 | 5,01:1 | +0,03 | m02b |
| contraste du sous-titre de carte | 5,39:1 | 5,52:1 | +0,13 | m02b |
| HUD, 1920 contre 2400 | — | — | **0 px différent** | m11 |
| rendus du jour contre références ratifiées | sha256 `1c3b33ad…` / `aac2c2fb…` | idem | **0 px** | m00 |

Doctrine de contraste tenue : tous les textes mesurés ≥ 4,98:1 (seuil 4,5:1 petits textes),
intitulé du geste à 7,97:1 (seuil 3:1).

## 0. L'écran, tel que la maquette le dit

**But** : la police tient quelqu'un à vous ; on vient décider **qui le défend**, en voyant ce que
chaque choix coûte. **Ordre de lecture** : (1) le titre sérif clair, seul texte de cette taille ;
(2) la file des trois options, cadrées et contrastées — la verte « EN PLACE » d'abord, parce
qu'elle est la seule remplie de couleur ; (3) le bouton or de la bande basse, qui dit le geste.
**Zones** : chrome haut (argent, jauge de chaleur, jour/phase) · décor · plaque de titre ·
panneau des options · bloc à filet gauche qui avertit sur la filière · bande basse (voix du
lieutenant + geste). **Traits d'identité** : les trois cartes à **bord coloré par état**
(vert / gris / or), les pastilles à trait fin reprenant la couleur du bord, le bloc à filet
gauche, le bouton or à intitulé capitale + aide grise à droite, et la palette nuit bleutée.

## 4. Lecture globale — l'écran en jeu se lit-il comme la maquette ?

Oui. Le but reste lisible : la file des trois options occupe le même tiers haut du panneau, dans
le même ordre, avec les mêmes bords de couleur et les mêmes pastilles — toutes **à 0/255** de la
maquette. L'ordre de lecture est conservé : titre, puis la carte verte (seule remplie), puis le
bouton or. Les quatre traits d'identité tiennent (bords par état, pastilles, bloc à filet, bouton
or). Le rythme vertical du panneau est décalé par le **contenu d'un compte neuf** — deux états
vides que la maquette n'a jamais eu à montrer s'insèrent avant et après la file — mais ils ne
déplacent rien dans l'ordre : ils bordent la file, ils ne la coupent pas, et ils sont servis en
français, sans trou ni libellé de repli. La couche globale est la même palette : fond de panneau
à 1/255, remplissages à ≤ 4/255, encres de pastille identiques.

Les trois écarts de tête se logent tous dans le **chrome du haut**, pas dans l'écran : un crochet
gris étranger posé sur la valeur d'argent, un titre d'écran crème là où la maquette le veut blanc
froid, et deux ornements or (filet, losange) que la maquette n'a pas. Le premier est le seul qui
gêne vraiment la lecture — il tombe sur un nombre. Aucun des trois n'est propre à ㉛ : la fenêtre
du crochet est **identique au pixel** sur ㉛, ㉑ Journal et Boutique.

## 3. Écarts

| # | partie (id) | classe | réf | jeu | delta | script | note |
|---|---|---|---|---|---|---|---|
| C1 | `P.cartes` largeur | MINEUR (C) | x 56..1023 (968 px) | x 52..1027 (976 px) | +8 px de large, −4 px à gauche (1,1 CSS/côté) | m04 | sous la tolérance de 1,5 % du parent (16 px) |
| C2 | `P.cartes` hauteur / écart | MINEUR (C) | h 135 px, écart 18 px | h 129 px, écart 22 px | −6 px (−4,4 %) / +4 px (**+22 %**) | m01 | l'écart inter-cartes sort de la tolérance d'espacement (10 %) ; cause commune probable avec C1 : un conteneur de carte différent |
| C3 | `P.pastilles` | MINEUR (C) | l 194/232/286, h 51/51/52, marge droite 33 | l 184/222/277, h 49/49/49, marge 31 | −9 à −10 px de large, −2/−3 px de haut, −2 px de marge | m05 | écart **systématique sur les trois** ⇒ un seul gabarit de pastille, pas trois réglages |
| C4 | `P.plaque-titre` | MINEUR (C) | 170 px | 179 px | +9 px (+5,3 %) | m09 | |
| C5 | `P.note` boîte de texte | MINEUR (C) | encre 841 px de large, filet 7 px, retrait 36 px | 909 px, filet 8 px, retrait 30 px | +68 / +1 / −6 px | m09c | la boîte plus large déplace la coupure de ligne d'un mot (« de gens » passe à la 1ʳᵉ ligne) |
| C6 | `P.geste` boîte du bouton | MINEUR (C) | 139 px (cadre **67**) | 144 px | +5 px (+3,6 %) ; interligne de l'intitulé 61 → 67 px | m06b | contre le cadre 68 l'écart aurait été +37 % — mauvais témoin |
| C7 | `P.carte.titre` | MINEUR (C) | h 26 px | h 25 px | −1 px | m03b | à la limite de bruit |
| C8 | `P.sous-titre` encre | MINEUR (C) | `#8d99a6` | `#8a979c` | dmax 10/255 | m09b | mesure contaminée : les deux textes n'ont pas les mêmes glyphes, donc pas le même anticrénelage ; à ne pas durcir sans une chaîne identique |
| — | **chrome partagé — hors périmètre de ㉛** | | | | | | |
| K1 | `HUD.crochet` | MAJEUR (B) | **absent** | trait gris + boucle, x 12..86, y 56..84, 606 px, posé sur « 10 000 € » | partie **EN TROP** | m07c, m12, m13 | fenêtre (0,40)-(200,110) **identique au pixel** sur ㉛, Journal et Boutique (0 px différent) ⇒ objet de l'enveloppe, pas de ㉛ |
| K2 | `HUD.titre-ecran` | MAJEUR (B) | `#eef3f9` (blanc froid) | `#f0dfc4` (crème chaud) | **dmax 53/255**, changement de famille | m09b, m10 | même crème exact sur E04 Distribution ⇒ porté par l'entête partagé (`EnteteDEcran`) |
| K3 | `HUD.filet` | MINEUR (C) | **absent** | filet `#b08d3d` plein cadre, y 141-142 (2 px) | partie EN TROP | m07, m08 | même filet, même y, sur Journal et Boutique |
| K4 | `HUD.losange` | MINEUR (C) | **absent** | losange or 18 × 17 px, x 531..548, y 215..231 | partie EN TROP | m07b, m08 | même losange, même position, sur Journal et Boutique |

**ASSUMÉS vérifiés rendus proprement** (dossier § Écarts assumés) : la voix du lieutenant
(`.pl-dit`) est absente de la bande basse et le geste remonte contre le filet haut — **32 px**
entre le filet (1915..1921) et le bouton (1954), sans trou ni libellé de repli (m01/m05c) ; les
deux états vides sont servis en français, avec la phrase qui dit d'où naît une affaire ; la vitre
du prévenu, le compte à rebours et « ce qu'il sait » ne sont pas comparables (compte neuf).

## 5. Autres résolutions

- **1080×1920 (haut)** : tient. Le HUD est **identique au pixel** à la 2400 (0 px, m11). Le
  décor est raccourci (fin à y 403 au lieu de 504) et la plaque de titre garde exactement le même
  développement sous lui : **179 px** des deux côtés. Le corps défile ; la rubrique « AFFAIRES EN
  COURS » tombe sous la ligne de flottaison, ce qui est un pli de défilement, pas une coupe.
- **1080×1920 (bas)** : tient. Tout le bas est atteint — la dernière ligne (« Une affaire naît
  d'une descente — rien ici n'en crée. ») finit à y 1334, soit **101 px** au-dessus du filet de
  la bande basse (y 1435) : rien n'est coupé, rien ne déborde (m11d).
- Bande basse et barre d'onglets au même gabarit aux deux résolutions : bouton de 144 px
  (1474..1617 à 1920, 1954..2097 à 2400). Aucun écart propre à une résolution.

## 6. Ce que je n'ai pas pu vérifier

1. **Le libellé « ARGENT » du HUD** (interlettrage visiblement plus serré et teinte plus grise
   qu'en maquette) : observé à l'œil sur les crops `mesures/crop_coin_*.png`, **non chiffré** —
   mon séparateur gris/or confond ce libellé avec le crochet (le contrôle négatif de m12 a
   échoué, 391 px gris dans la référence). Trancherait : une mesure dédiée de l'encre du libellé,
   bornée en y, sur un écran sans crochet.
2. **La famille de police** : indécidable depuis une image. Le dossier donne le `fc-match` du
   rendu (DejaVu Sans / DejaVu Serif, mêmes familles que le client) ⇒ tout reste d'écart de
   famille serait un ARBITRAGE, pas un défaut. Les hauteurs de capitale, elles, sont mesurées
   et égales.
3. **L'état « affaire active »** (vitre du prévenu, compte à rebours, « ce qu'il sait », cadres
   67 et 69-72) : non construit, non capturé, hors champ par consigne. Trancherait : une capture
   d'un compte porteur d'une affaire — qui naît d'une descente.
4. **Le mouvement** : une seule capture par résolution. Je ne peux pas dire si un pixel bouge.
   ⚠️ **Conflit de doctrine daté** : `dossier.md` § Règles applicables exige « animation : AUCUNE
   sur un nouvel écran (ruling user 2026-08-27) » et deux captures à T et T+1 s ; le mandat du
   juge (`mandat-juge.md`, § Pièges, daté du 2026-09-07) dit que **cette consigne est la version
   périmée du milieu de journée du 27/08** et que c'est la version du soir — animation voulue —
   qui vaut. J'applique le mandat : je ne classe aucun pixel mouvant en écart. La maquette, elle,
   ne déclare **aucune** `@keyframes` sur le préfixe `.parl6` (0 règle `.parl6` portant
   `animation` sur 290 `@keyframes` dans la page) : l'écran de référence est figé. Le dossier
   reste à remettre à jour — ce n'est pas au juge de le faire.
5. **La provenance déclarée des références** : `dossier.md` annonce `reference-1080x2102.png`
   sha256 `4a4d8e29e703266e…` ; le fichier présent fait `1c3b33adb224a99d…`. Ce n'est pas un
   écart de rendu — mon rendu du jour depuis l'atelier `c4612ce` lui est **identique à 0 px et au
   sha256 près** (m00) — mais la ligne du dossier est périmée. Trancherait : relire le journal de
   re-rendu du 08/10.
6. **L'imputation du chrome partagé (K1-K4)** : je montre que ces objets sont identiques d'un
   écran à l'autre, donc qu'ils ne naissent pas de ㉛ ; je ne peux pas dire **quel** écran ou quel
   composant les pose. Trancherait : un tour de juge sur l'enveloppe (HUD + barre d'onglets)
   contre son propre canon, une fois, et non écran par écran.
7. **La barre d'onglets** (EMPIRE / FAMILLE / FILIÈRE / PLUS, y ≥ 2152) n'a pas d'homologue : le
   gabarit de la maquette s'arrête à 2102 px. Non comptée, ni en égal ni en écart.

## Annexes

### 1. Inventaire de la référence (cadre 68 + bande basse du cadre 67)

| id | catégorie | bbox px | forme | remplissage | bord | texte |
|---|---|---|---|---|---|---|
| `R.hud` | chrome | 0..~219 en y | bandeau | décor peint | — | ARGENT / 24 850 € / Tiède / JOUR 12 / Plein jour |
| `R.decor` | fond | y 219..433 | aplat peint | `#06090e` | — | — |
| `R.plaque` | plaque de titre | y 434..603 (170 px) | rect | `#1a1f26` | filet bas 3 px `#333c46` | « Lui trouver un avocat » `#eef3f9`, capitale 33 px ; sous-titre `#8d99a6` |
| `R.rubrique` | libellé | encre x 50..466, y 640..665 | — | — | — | « QUI PEUT LE DÉFENDRE », h 26 px, `#7e8b98`, interlettré |
| `R.carte1` | carte (actif) | x 56..1023, y 692..826 (968 × 135) | arrondi | `#22301f` | 3 px `#4f7f3f` | « Commis d'office » h 26 ; « gratuit — … » h 23 |
| `R.carte1.pastille` | pastille | 194 × 51, marge droite 33 | pilule à trait | — | trait fin | « EN PLACE » `#7fc99a` |
| `R.carte2` | carte | x 55..1024, y 845..979 | arrondi | `#1e242b` | 3 px `#303a44` | « Un cabinet » ; pastille « DISPONIBLE » `#8d99a6`, 232 × 51 |
| `R.carte3` | carte (risque) | x 56..1023, y 998..1132 | arrondi | `#2e2114` | 3 px `#8a6a22` | « La filière » ; pastille « À VOS RISQUES » `#d9ab4e`, 286 × 52 |
| `R.note` | bloc à filet gauche | filet x 50..56 (7 px), y 1180..1279 ; texte x 93..933 | trait + paragraphe | `#1a1e23` | filet `#3b4650` | 2 lignes, h 60 px |
| `R.bande` | bande basse | filet y 1780..1786 (7 px, cadre 68) / 1745..1751 (cadre 67) | — | `#141a21` | — | voix `.pl-dit` du lieutenant |
| `R.geste` | bouton (cadre **67**) | x 50..1029, y 1904..2042 (139 px) | arrondi | `#241c11` | `#5a4a2a` | « LUI TROUVER UN AVOCAT » 355 × 61 (2 lignes) ; aide 351 px, x 637 |

Couche globale : nuit bleutée, panneau `#1a1e23`, trois accents (vert `#4f7f3f`, gris `#303a44`,
or `#8a6a22`), un seul texte au-dessus de 26 px de capitale (le titre), rythme vertical régulier
de 153 px entre les hauts de cartes.

### 2. Inventaire de la capture (E05_Loi_1080x2400)

Mêmes fiches, lues depuis les pixels de la capture : `C.hud` 0..204 **plus** `C.hud.crochet`
(x 12..86, y 56..84), `C.hud.filet` (y 141-142, `#b08d3d`) et `C.hud.losange` (x 531..548,
y 215..231) — trois parties **EN TROP** ; `C.decor` y 204..503 ; `C.plaque` y 504..682 (179 px),
filet 3 px `#313d47`, titre « Le parloir » `#f0dfc4` capitale 34 px ; **`C.vides1`**
« VOS AVOCATS » + « Vous n'avez encore engagé personne. » (EN TROP vs maquette, ASSUMÉ) ;
`C.rubrique` « QUI PEUT VOUS DÉFENDRE » x 47..519, h 26 px, `#7e8b98` ; `C.carte1` x 52..1027,
y 895..1023 (976 × 129), `#22311c` / `#4f7f3f`, pastille « EN PLACE » `#7fc99a` 184 × 49 ;
`C.carte2` y 1046..1174, `#1c222a` / `#303a44`, « DISPONIBLE » 222 × 49 ; `C.carte3` y 1197..1325,
`#2e2216` / `#8a6a22`, « À VOS RISQUES » 277 × 49 ; `C.note` filet x 46..53 (8 px), texte
x 84..992, 2 lignes h 55 ; **`C.vides2`** « AFFAIRES EN COURS » + 2 lignes (EN TROP, ASSUMÉ) ;
`C.bande` filet y 1915..1921 (7 px) ; `C.geste` x 46..1033, y 1954..2097 (144 px), intitulé
354 × 67, aide 350 px x 644 ; `C.onglets` y ≥ 2152 (hors gabarit de la maquette).

Couche globale : même nuit bleutée, mêmes trois accents aux mêmes valeurs, deux textes au-dessus
de 26 px (le titre, et l'intitulé du geste comme en maquette), rythme des hauts de cartes 151 px
(réf 153).

### 3. Correspondance des repères

- Échelle, **donnée par le dossier, jamais déduite** : référence 1080 px = 300 CSS = ×3,6 ;
  capture 1080 px = 300 CSS = ×3,6 ⇒ **rapport X = 1,000**, et le rendu étant uniforme, rapport
  Y = 1,000 aussi : les px se comparent directement, les hauteurs d'image (2102 / 2400 / 1920)
  ne sont que des gabarits.
- Offset vertical, ancré sur le haut du panneau (fin du décor) : **réf y 434 ↔ jeu y 504**
  (2400) ↔ **y 403** (1920). Toute distance du temps 3 est prise *depuis cet ancrage* ou entre
  deux bords mesurés, jamais en y absolu.
- Témoin du geste : cadre **67**, ancré sur le filet de bande (réf y 1745 ↔ jeu y 1915).

### 4. Scripts

`mesures/outils.py` (helpers) · `m00_identite_refs.py` · `m01_reperes.py` · `m02_couleurs.py` ·
`m03_geometrie.py` · `m04_bords_pastilles.py` · `m05_pastilles_cta.py` · `m06_bande_basse_67.py` ·
`m07_chrome_haut.py` · `m08_chrome_partage.py` · `m09_titre_plaque_note.py` ·
`m10_titre_partage.py` · `m11_resolutions.py` · `m12_crochet.py` · `m13_crochet_partage.py`.
Chacun imprime la taille des images qu'il ouvre et porte son contrôle positif ; m00, m02, m04,
m05, m06, m10, m11, m13 portent aussi un contrôle négatif. Deux contrôles ont **échoué et sont
déclarés** : m03 (le châssis du téléphone de la maquette mord la bbox aux bords de l'image —
repris par m04 avec une détection par couleur de bordure) et m12 (le libellé « ARGENT » est gris
comme le crochet — d'où le point 1 du § 6).
