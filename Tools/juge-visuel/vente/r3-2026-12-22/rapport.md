# Juge visuel ⊥ — ㉟ La vente — r3 — 2026-12-22

Capture jugée : `Tools/juge-visuel/passe-complete-2026-12-22/035-la-vente-1080x2400.png` (1080×2400),
test `Shell.Tests.PlancheEcransCapturePlayModeTests.Capture_PlancheDesHuitEcrans_1080x2400`, verdict
du test PASSED (ligne 035 de l'INDEX de la passe ; client `ff2dc8a2`, pile back `18101ae6`).

Références (elles font autorité) : `vente/reference-1080x2102.png` (cadre **107**, nominal) ·
`vente/reference-ecoulement-clientele-1080x2102.png` (cadre **171**) ·
`vente/reference-ramasser-1080x2102.png` (cadre **109**).

**État montré par la capture — identifié avant toute mesure.** Sous-titre « QUI VEND, ET CE QU'IL Y A
DANS LA CAISSE », trois compteurs AU TRAVAIL / CAISSES PLEINES / GRILLÉS, aucune carte sélectionnée,
aucun encart d'avertissement : c'est l'**état nominal de la liste**, donc le cadre **107**. La carte
porte en plus une ligne d'écoulement (« ça part vite ») : pour tout ce qui est *interne à la carte*,
le témoin est **Oskar du cadre 171** — même pastille barrée, même « La Lisière », même « au tarif »,
même statut au travail. Le cadre 109 (« LE RAMASSAGE ») n'est pas l'homologue : son sous-titre, sa
carte sélectionnée et son encart rouge sont absents de la capture.

---

## Verdict : NON APPROUVÉ

Le filet or du plateau passe sur le pied des lettres du sous-titre, les trois compteurs ont perdu
leur largeur égale et la moitié de la graisse de leurs chiffres, et le texte « des faits » a changé
de famille de teinte — tout cela sans qu'aucun témoin manquant ni aucune valeur de corps n'entre en
ligne de compte.

**Comptes : 6 écarts A · 8 écarts B · 6 écarts C · 1 ASSUMÉ (vérifié propre) · 1 ARBITRAGE.**

Le verdict ne repose pas sur les écarts contestables : **A1, B1, B2, B3, B4 et B6 suffisent à eux
seuls**, et aucun d'eux ne dépend d'un témoin manquant ni d'une valeur de corps.

---

## Contrôle positif — ce que l'instrument trouve ÉGAL

Toutes ces grandeurs sont produites par les scripts de `mesures/` (sortie complète dans
`mesures/sorties.txt`). 33 verdicts `EGAL` au total.

| # | grandeur | réf | jeu | tolérance |
|---|---|---|---|---|
| 1 | largeur extérieure du cadre or du panneau | 1038 px | 1044 px | ≤ 16 px (1,5 % de 1080) |
| 2 | couleur du filet or du plateau | (176,141,62) | (176,141,61) | ≤ 6/255 |
| 3 | couleur du cadre or en haut du panneau | (176,141,62) | (176,141,62) | ≤ 6/255 |
| 4 | hauteur de capitale du titre « La vente » | 46 px | 46 px | ≤ 2 px |
| 5 | couleur du titre | (242,201,107) | (242,201,106) | ≤ 6/255 |
| 6 | largeur d'encre du titre | 370 px | 362 px | ≤ 16 px |
| 7 | couleur du sous-titre | (185,173,146) | (185,173,146) | ≤ 6/255 |
| 8 | épaisseur du filet or | 7 px | 8 px | ≤ 2 px |
| 9 | cyan du chiffre des compteurs | (127,212,217) | (127,212,217) | ≤ 6/255 |
| 10 | hauteur du chiffre des compteurs | 39 px | 37 px | ≤ 2 px |
| 11 | fond du panneau de liste (médiane de fenêtre, zone vide) | (12,14,15) | (13,13,13) | ≤ 6/255 |
| 12 | bord fin des plaques et des cartes | (42,54,72) | (42,53,73) | ≤ 6/255 |
| 13 | remplissage de la carte de dealer | (17,24,35) | (13,22,34) | ≤ 6/255 |
| 14 | marge haute du panneau de liste | 29 px | 25 px | ≤ 16 px (1,5 % du parent) ⚠ |
| 15 | couleur du nom du dealer | (234,224,200) | (234,224,200) | ≤ 6/255 |
| 16 | vert du statut « au travail » | (125,179,106) | (125,179,106) | ≤ 6/255 |
| 17 | couleur de la ligne d'écoulement | (185,173,146) | (185,173,146) | ≤ 6/255 |
| 18 | pastille d'icône du dealer | 55×35 px | 55×35 px | ≤ 2 px |
| 19 | largeur d'un plot de jauge de caisse | 36 px | 36 px | ≤ 2 px |
| 20 | largeur du plot de marge doré | 10 px | 11 px | ≤ 2 px |
| 21 | diamètre extérieur de la jauge ronde du bandeau | 194 px | 184 px | ≤ 16 px (1,5 % du parent) ⚠ |
| 22 | centre horizontal du panneau et de la jauge ronde | x = 539,5 | x = 539,5 | ≤ 16 px |
| 23 | retrait de la carte dans le panneau de liste | 32 px | 29 px | ≤ 16 px |

⚠ **Deux réserves honnêtes sur ces deux lignes.** #14 et #21 passent au critère « ≤ 1,5 % du parent »
du mandat, pas au critère relatif : 29 → 25 px fait −14 % (au-delà des 10 % de la tolérance
d'espacement) et 194 → 184 px fait −5,2 %. Je les garde en ÉGAL parce que le mandat autorise les
deux lectures et que ni l'une ni l'autre ne se voit, mais je ne les compte pas comme des
équivalences fortes.

Contrôles négatifs (l'instrument doit discriminer, et il discrimine) : hauteur d'image 2102 vs 2400
→ `ECART` ; largeur d'encre du sous-titre 868 vs 592 → `ECART` ; écart de largeur entre les trois
tuiles 0 px vs 105 px → `ECART` ; hauteur de carte 149 vs 439 → `ECART` ; luminance du cadre or en
bas 142,7 vs 36,8 → `ECART` ; centre horizontal du titre 533,5 vs 539,5 au seuil de 2 px → `ECART`.

**Une discrimination qui valide le modèle de couleur** : sur la carte, la ligne d'écoulement est au
bon beige (185,173,146 des deux côtés) alors que la ligne « lieu · coin · marge » juste au-dessus
est fausse — un décalage global de l'instrument aurait sali les deux.

**Deux mesures que j'ai dû refaire parce qu'elles mesuraient mon instrument, pas l'écran.**
(a) Le fond du panneau de liste, lu sur **un** pixel, donnait (7,8,9) contre (13,13,13) et ressemblait
à un écart ; la médiane d'une fenêtre dans une zone vide des deux côtés donne (12,14,15) contre
(13,13,13) — **égal**, et la ligne a été retirée des écarts. (b) Le « halo » des compteurs, mesuré
par des anneaux de 58 à 115 px de rayon, échantillonnait le plateau de titre et le filet or, parce
que la tuile ne fait que 114 px de haut en réf et 81 px en jeu ; repris en profil horizontal **dans**
la tuile, il dit le contraire du premier résultat (voir C6).

---

## 0. L'écran, tel que la maquette le dit

**But.** Voir d'un coup qui vend, où, à quel tarif, dans quel état — et combien d'argent dort chez
chacun. C'est un tableau de bord de six vendeurs, pas une fiche.

**Ordre de lecture.** (1) « La vente », or sérif, 46 px de capitale, centré sur un plateau sombre
fermé par un filet or pleine largeur ; (2) les **trois compteurs** cyan, chiffres gras de 39 px sur
trois tuiles de largeur strictement égale (312/312/312) — le rythme ternaire accroche l'œil avant
tout texte ; (3) la **liste des six cartes**, chacune lue de gauche à droite en trois colonnes :
pastille → nom + lieu/coin/marge → statut + caisse ; (4) au pied, le bouton or **AFFECTER UN
DEALER** et sa note en une ligne.

**Zones.** Bandeau haut (argent, jauge de chaleur, jour/moment) sur un décor de toits · panneau
cerclé d'or contenant : plateau de titre, bandeau des trois compteurs, panneau de liste, pied
(bouton + note).

**Traits d'identité.** (a) titre or sérif + sous-titre en capitales **largement interlettrées**
couvrant 83,6 % de la largeur du panneau, posé **à 35 px au-dessus** du filet or ; (b) trois
compteurs cyan **de largeur égale**, chiffre gras et suffixe de fraction **démis** (« ⁄6 » à 69 % de
la hauteur, en gris-bleu) ; (c) des cartes **en colonnes**, courtes (117-149 px), où le statut et la
jauge de caisse sont **calés à droite** ; (d) deux registres de texte secondaire distincts — le
gris-bleu froid (138,151,156) des faits (lieu, coin, marge) et le beige chaud (185,173,146) du
commentaire (écoulement, sous-titre, note) ; (e) un cadre or **d'intensité constante** qui se ferme
en bas.

---

## 4. Lecture globale — l'écran en jeu se lit-il comme la maquette ?

Le but reste lisible et la palette tient : fond, or, cyan, vert et beige sont au bon pixel (contrôle
positif 2-3, 5, 9, 15-17), la luminance moyenne ne bouge que de 26,7 à 21,0 et la densité d'encre de
5,8 % à 3,4 % — l'écran est reconnaissable au premier coup d'œil.

L'ordre de lecture, lui, a glissé. Le titre tient son rang — même hauteur de capitale, même or —
mais le plateau qui le porte a perdu 35 % de sa hauteur (159 → 103 px) et le sous-titre est descendu
**jusque sur le filet** : la ligne de base tombe exactement sur le haut de l'or (0 px de blanc,
contre 35 dans la maquette) et l'encre descend 5 px **à l'intérieur** du trait. Le sous-titre n'est
plus posé au-dessus d'un filet, il est **assis dessus** : la virgule de « VEND, » et les queues des
deux « Q » sont tracées dans l'or. C'est le premier défaut que l'œil rencontre, et c'est un défaut
de lisibilité.

Le deuxième regard, celui des compteurs, se heurte à un rythme cassé : trois tuiles de 313, 380 et
275 px là où la maquette en pose trois de 312 — la rangée n'est plus ternaire, elle est dimensionnée
au contenu — avec des chiffres dont le fût tombe de 10 px à 5 à hauteur égale, des libellés passés
du gris-bleu au beige, et un fond de tuile qui n'est plus un aplat. La barre des compteurs ne pèse
plus assez pour être le deuxième arrêt de l'œil.

Le troisième regard est le plus touché, **sous réserve du témoin manquant** (non vérifié n° 3) : la
maquette, dans les trois cadres dont je dispose, lit une carte en trois colonnes et la boucle en
149 px ; le jeu empile six lignes sur 439 px, désindente la ligne « lieu · coin · marge » **sous** la
pastille, étiquette les jauges (« Caisse … plus rien », « Marge ») et loge dans la carte un bouton
RAMASSER pointillé que la maquette place, quand elle le place, en plaque pleine largeur au pied du
panneau (cadre 109, bords y 1952-2046). Une carte de la maquette est une ligne qu'on balaye ; celle
du jeu est un formulaire qu'on lit. Avec six dealers, ce ne serait plus la même page — à moins qu'un
cadre 108 non rendu ne décrive précisément cette carte dépliée.

Les trois écarts de tête, par impact perçu : **(1)** le sous-titre assis dans le filet or ;
**(2)** les compteurs, qui perdent à la fois leur largeur égale et la moitié de leur graisse ;
**(3)** le texte « des faits » passé du gris-bleu froid au beige chaud, qui efface la distinction
fait / commentaire propre à cet écran. La carte en pile serait en tête des trois si son témoin
était là.

---

## 3. Écarts

Classe selon le ruling du 07/10 : **A/B** = ce qu'un joueur perçoit · **C** = pixel ou nuance ·
**ASSUMÉ** = listé au mandat · **ARBITRAGE** = non corrigible côté client.
Repère : ancre = coin haut-gauche du cadre or, réf (21,452) → jeu (18,522) ; échelle horizontale
1044/1038 = 1,0058 ; toute distance verticale lue **en interne** à sa zone (voir `mesures/01`).

| # | partie | classe | réf | jeu | delta | script | note |
|---|---|---|---|---|---|---|---|
| A1 | `P1.sous-titre` / filet or | **A** | ligne de base y=605, filet dès y=640 : **35 px de blanc** ; encre non-or du « Q » jusqu'à y=608, soit 32 px au-dessus du filet : jambage **DÉGAGÉ** | ligne de base y=635 = haut du filet : **0 px de blanc** ; encre non-or jusqu'à y=639, soit **5 px à l'intérieur de l'or** : jambage **TRACÉ DANS LE FILET** | −35 px | `02` | lisibilité : le sous-titre est posé *sur* le trait, virgule de « VEND, » et queues des « Q » noyées dans l'or. Mesure refaite : une première fenêtre s'arrêtant avant le filet avait fabriqué un faux « 4 px » |
| A2 | `P3.carte` disposition | **A** | 3 colonnes ; nom x=212, meta x=213, écoulement x=212 (tous alignés, en retrait de la pastille) ; carte 149 px | pile ; nom x=192 mais meta x=102 et écoulement x=101 (désindentés **sous** la pastille) ; carte 439 px | retrait 0 → 90 px ; hauteur +290 px (×2,95) | `04` | **cause commune A2-A5, témoin 108 non rendu** : voir non vérifié n° 3. Témoin utilisé : Oskar du cadre 171, seule réf à porter la ligne d'écoulement |
| A3 | `P3.carte.caisse` | **A** | 4 plots **calés à droite** sous le statut, x 808..966 | ligne étiquetée « Caisse … plus rien » **à gauche**, plots x 205..363 | −603 px en x | `04` | même cause commune. Le plot fait 36 px des deux côtés : c'est la place, pas la taille, qui change |
| A4 | `P3.carte.ramasser` | **A** | **aucun bouton dans la carte** (107 et 171) ; en 109 une plaque pleine largeur au pied du panneau, bords y 1952..2046 | bouton pointillé **dans** la carte, encre (100,1130)-(979,1241), 880×112 px | EN TROP | `04` | même cause commune |
| A5 | `P3.carte.statut` | **A** | « AU TRAVAIL » — capitales, 166 px pour 10 signes (16,6 px/signe), hauteur de capitale 16 px ; les **trois** références concordent | « au travail » — bas de casse, 124 px (12,4 px/signe), hauteur d'ascendante 21 px | −42 px de chasse ; casse changée | `04` | le vert est exact (125,179,106) : seul le texte change. Tomberait aussi si 108 montrait une carte dépliée |
| A6 | `C0.trait-gris` | **A** | rien (11 px épars de frange de glyphe dans la même bande) | trait gris coudé plein, bbox (12,57)-(75,72), 64×16 px, 264 px, couleur (71,72,73) | EN TROP | `05` | **chrome partagé.** Chevauche le « 1 » du montant, dont l'encre commence à x=49 |
| B1 | texte secondaire « des faits » | **B** | gris-bleu **froid** (138,151,156) — ligne « lieu · coin · marge » et libellés des 3 compteurs | beige **chaud** (185,173,146) | +47 / +22 / −10 par canal | `03`,`04` | **une seule cause** : le token froid remplacé par le chaud. La ligne d'écoulement, elle, est juste — la maquette tient deux registres, le jeu n'en tient qu'un |
| B2 | interlettrage | **B** | sous-titre 868 px (83,6 % du panneau) · « ARGENT » 141 px · statut 166 px · libellé compteur 155 px | 592 px (56,7 %) · 107 px · 124 px · 135 px | −32 % · −24 % · −25 % · −13 % | `02`,`03`,`05` | **une seule cause** ; mesuré à hauteur de capitale égale ou supérieure, donc pas un effet de substitution de police |
| B3 | `P2.compteur.chiffre` graisse | **B** | fûts du « 0 » de 10 et 9 px, à 39 px de hauteur de chiffre | fûts de 5 et 5 px, à 37 px de hauteur | **−50 % de fût à hauteur égale** | `03` | l'**effet** (compteurs deux fois plus maigres) est perçu et mesuré ; la **cause** ne l'est pas : je ne peux pas séparer, depuis une image, une graisse abaissée d'une famille substituée (le chiffre du jeu paraît sérif). Le taux de remplissage (45,8 % vs 26,8 %) ne prouve rien ici : il compare « 03 » à « 01 » |
| B4 | `P2.compteurs` rythme | **B** | 312 / 312 / 312 px, écarts 23/23, marges 29/29 ; hauteur 114 px | 313 / 380 / 275 px, écarts 22/22, marges 17/17 ; hauteur 81 px | écart max 0 → 105 px ; hauteur −33 px | `03` | tuiles dimensionnées au contenu au lieu d'un tiers chacune |
| B5 | `C0.montant` | **B** | « 24 850 € », hauteur de chiffre 41 px | « 10 000 € », hauteur de chiffre 27 px | −14 px (−34 %) | `05` | **chrome partagé** ; « JOUR n » suit : 26 → 21 px. La hauteur de chiffre ne dépend pas de la chaîne |
| B6 | `P1.plateau` | **B** | plateau 481..639 = 159 px | 532..634 = 103 px | −56 px (−35 %) | `02` | cause probable de A1 : le filet est remonté sur le texte |
| B7 | `C0.filet-bandeau` | **B** | **aucun** filet or dans tout le bandeau (y < 452) | filet or y 141..142, x 93..986 (744 px), (176,141,61) | EN TROP | `05` | **chrome partagé** |
| B8 | `C0.losange` | **B** | rien sous la jauge (y 219..260 : aucun pixel or) | losange or (531,219)-(548,231), 18×13 px, 142 px | EN TROP | `05` | **chrome partagé** |
| C1 | cadre or du panneau | **C** | (176,141,62) constant du haut au bas ; ligne basse pleine y 2076..2078 | (176,141,62) jusqu'à y≈2100 puis extinction : (133,106,50) à 2200, (41,36,32) à 2300 ; ligne basse présente mais à (41,36,32) | −106 de luminance en bas | `05` | le cadre **se ferme** (y 2379..2381) : ce n'est pas un trou, c'est une matière |
| C2 | suffixe de fraction | **C** | « ⁄6 » à 69 % de la hauteur du chiffre, gris-bleu (138,151,156) | « ⁄1 » à 89 %, dans le **même** cyan (127,212,217) | +20 pts ; rang perdu | `03` | hiérarchie interne du compteur aplatie |
| C3 | marge intérieure au cadre or | **C** | **29 px** à gauche et à droite, pour les trois blocs (plateau, compteurs, panneau de liste) | **17 px** pour les trois | −12 px | `03`,`06` | écart **non sélectif** : les trois blocs bougent ensemble, donc un seul réglage de gouttière, pas trois |
| C4 | blanc sous les compteurs | **C** | 33 px (symétrique des 33 px au-dessus) | 58 px (au-dessus : 30 px) | +25 px | `03` | symétrie rompue |
| C5 | libellé de compteur, corps | **C** | hauteur de capitale 14 px | 18 px | +4 px (+29 %) | `03` | plus gros **et** moins interlettré : la tuile se remplit autrement |
| C6 | fond de la tuile de compteur | **C** | **aplat** : (10,15,23) au bord gauche, (10,14,22) au bord droit et à 20 px du chiffre — amplitude −0,8 de luminance | **dégradé en travers** : (14,20,32) à gauche, (29,30,34) à droite — amplitude **+10,5** de luminance | +11,3 d'amplitude | `03` | mesuré **à l'intérieur** de la tuile ; une première mesure par anneaux de 58-115 px de rayon débordait d'une tuile haute de 81 px et avait conclu l'inverse |
| — | `P5.cta` **AFFECTER UN DEALER** | **ASSUMÉ** | bouton or, bordures y 1902..1904 et 1993..1995 (94 px), libellé 436×24 px | absent | — | `05` | **rendu proprement** : aucune encre entre y=2123 et y=2300, pas de bouton vide, pas de libellé de repli ; la place est reprise par le panneau de liste (1045 → 1313 px), pas laissée en trou |
| — | famille de police | **ARBITRAGE** | rendu navigateur : Noto Serif / Noto Sans (mandat §Polices) | client : DejaVu | — | — | non corrigible côté client. **N'explique pas B2/B3** : à hauteur de capitale égale, une substitution ne retire ni 32 % de chasse ni la moitié d'un fût |

---

## 5. Autres résolutions

**Aucune autre résolution n'est disponible.** La passe du 22/12 ne contient qu'un seul PNG pour cet
écran (`035-la-vente-1080x2400.png`) ; il n'existe **pas** de `1080×1920`. Le temps 5 du mandat n'a
donc pas pu être exécuté : rien n'a pu être vérifié sur le reflux, les coupes ou les débordements à
une seconde hauteur. Voir « non vérifié ».

Sur la seule résolution disponible (1080×2400) : rien n'est coupé par le bord de l'écran, rien ne
déborde de son parent. Le cadre or se ferme à y=2379..2381, soit 19 px avant le bas de l'image ; la
troisième tuile de compteur s'arrête à x=1044 contre un bord intérieur de panneau à x=1057.

---

## 6. Non vérifié

1. **La résolution 1080×1920.** Absente de la passe. ⇒ *mesure qui trancherait* : relancer le test de
   capture en 1080×1920 et verser le PNG. C'est la seule façon de savoir si la carte de 439 px
   (A2) coupe la liste ou pousse quelque chose hors cadre sur un écran plus court.
2. **Les valeurs du corps de capture.** La capture montre 1 dealer, « 01/1 AU TRAVAIL », « 00 CAISSES
   PLEINES », « 00 GRILLÉS », 10 000 € / Froid / Jour 1 / Aube ; la maquette montre 6 dealers,
   « 03/6 », « 01 », « 01 », 24 850 € / Tiède / Jour 12. Ce sont deux jeux de données, pas deux
   rendus de la même donnée : **je ne juge donc que la forme**. En conséquence **ne sont pas
   vérifiés** : les rangées grisées (GRILLÉ, PAS LÀ), une caisse pleine, le rythme à six cartes et
   les 12 px qui les séparent, et la mention de clientèle (« des habitués », « clientèle accrochée »,
   « resté à sec ») que le cadre 171 porte et que ce corps ne produit pas. ⇒ *mesure qui trancherait*
   : une capture sur un corps à six dealers d'états variés.
3. **Les cadres d'état non rendus — c'est la réserve la plus lourde, elle porte A2 à A5.** L'INDEX
   déclare pour ㉟ les cadres 107, 108, 109, 110, 111, 112 et 171 ; le dossier n'en livre que
   **trois** PNG (107, 109, 171), et la maquette HTML **n'existe nulle part dans R** — compté, pas
   déduit :

   ```
   $ find R -iname "ecrans-brennar*" | wc -l
   0
   $ ls R/Tools/juge-visuel/vente/ | grep -ciE "\.html|\.css"
   0
   ```

   là où d'autres dossiers du même arbre (`famille/`, `screen_c6/`) livrent bien leur
   `reference-source.html`. Je ne peux donc pas lire le cadre 108 pour trancher. Si l'un
   des cadres 108 (« La caisse de Oskar »), 110, 111 ou 112 dessine une carte **dépliée** avec des
   lignes « Caisse » / « Marge » et un bouton RAMASSER interne, **A2, A3, A4 et A5 tombent d'un
   coup** — c'est une seule cause, pas quatre. ⇒ *mesure qui trancherait* : rendre 108 et 110-112 à
   ×3,6 et les verser au dossier.
3 bis. **La note de pied du cadre 107** (« une caisse est déjà en haut de l'échelle — et rien ne la
   vide », 713×24 px). Elle n'existe que dans le cadre 107 — mesuré : en y 2000..2070, ref171 ne
   porte que son bouton (960×47) et ref109 que la queue de « RAMASSER — IMPOSSIBLE » (511×8). Et son
   texte parle d'une caisse **pleine**, alors que la capture affiche « 00 CAISSES PLEINES ». Son
   absence relève donc du point 2, pas d'un écart de forme : je ne la classe pas. ⇒ *mesure* : une
   capture avec au moins une caisse pleine.
4. **La barre d'onglets EMPIRE / FAMILLE / FILIÈRE / PLUS.** La référence s'arrête à y=2102 ; le
   cadre or s'y ferme à 2076..2078 et la bande suivante (y 2095..2101, (58,67,86)) est coupée. La
   barre n'a donc **aucun homologue visible** : ni sa présence, ni sa position à l'intérieur du cadre
   or, ni le fait que ses quatre pastilles soient **vides d'icône** (mesuré : 0 px de luminance > 60
   dans une fenêtre de 85×90 au centre de chacune des deux premières, contre un intérieur en aplat
   (20,28,41)) ne sont jugeables ici. Je consigne la mesure, je ne la classe pas. ⇒
   *mesure qui trancherait* : rendre le cadre 107 sur sa hauteur CSS entière, ou verser la référence
   d'un écran voisin qui montre la barre.
5. **La police.** Une famille ne se lit pas depuis une image. ⇒ *mesure* : `fc-match Georgia` et
   `fc-match sans-serif` sur la machine de rendu, et la CSS du cadre 107 (`letter-spacing`,
   `font-weight`) — c'est elle qui dirait si B2 et B3 sont un réglage ou une substitution. Mes
   mesures disent seulement qu'à hauteur de capitale égale la chasse et la graisse chutent, ce
   qu'une substitution ne produit pas.
6. **L'animation.** Une seule image, et la maquette HTML absente de R : je ne peux dire ni si la
   source déclare des `@keyframes`, ni où tombe l'image figée. Aucun élément de la capture n'a l'air
   tronqué par un balayage ; je ne classe donc aucun pixel mobile en écart.

---

## Annexes

### 1. Inventaire de la référence (cadre 107, complété par 171 pour la carte)

| id | catégorie | bbox (px) | % largeur panneau | forme / remplissage | texte |
|---|---|---|---|---|---|
| `C0` | bandeau haut | 0,0 – 1080,452 | — | décor de toits, pas de filet | « ARGENT » 141×21 · « 24 850 € » 219×41 · jauge ronde Ø 194 · « JOUR 12 » 145×26 · « Plein jour » |
| `P0` | panneau cerclé | 21,452 – 1058,2078 | 100 % (1038 px) | bord or 3 px (176,141,62) constant, centre x=539,5 | — |
| `P1` | plateau de titre | 50,481 – 1029,639 | 94,4 % (980 px), marge 29 px | fond (11,17,27), bord (42,54,72), **fermé par un filet or 7 px** | « La vente » 370×46 (242,201,107) · sous-titre 868×20 (185,173,146), 83,6 % |
| `P2.1-3` | compteurs | 50,679 – 1029,792 | 3 × 30,1 %, marge 29 px | tuiles **égales** 312 px, écarts 23 px, h 114 px | « 03 » 67×39 cyan gras · « ⁄6 » 33×27 gris-bleu · « AU TRAVAIL » 155×14 (138,151,156) |
| `P3` | panneau de liste | 50,825 – 1029,1869 | 94,4 % (980 px), marge 29 px | fond (12,14,15) médiane de fenêtre | 6 cartes, écart 12 px |
| `P3.carte` | carte (171, Oskar) | 82,854 – 997,1002 | 88,2 % (916 px), retrait 32 px | fond (17,24,35), bord (42,54,72), **h 149 px** | pastille 55×35 en colonne · nom x=212 (234,224,200) · meta x=213 (138,151,156) · écoulement x=212 (185,173,146) · statut à droite 166×16 (125,179,106) · 4 plots de 36 px x 808..966 |
| `P5.cta` | bouton | 50,1902 – 1029,1995 | 94,4 % (980 px) | bord or, h 94 px | « AFFECTER UN DEALER » 436×24 |
| `P5.note` | note de pied | 184,2018 – 896,2041 | 68,6 % | — | 713×24 |

**Couche globale (réf)** : palette (18,22,28) 94,3 % · (87,76,48) 1,7 % · (67,59,38) 1,6 % ·
(88,90,85) 1,2 % · (49,58,67) 0,7 % · (54,73,78) 0,6 % ; luminance moyenne **26,7** ; part d'encre
(lum > 60) **5,8 %** ; rythme vertical : 452 (panneau) → 640 (filet) → 679/792 (compteurs) → 825
(liste) → 1902 (bouton) → 2076 (fermeture).

### 2. Inventaire de la capture

| id | catégorie | bbox (px) | % largeur panneau | forme / remplissage | texte |
|---|---|---|---|---|---|
| `C0` | bandeau haut | 0,0 – 1080,522 | — | décor, **+ filet or y 141-142 (744 px)**, **+ trait gris (12,57)-(75,72)**, **+ losange or (531,219)-(548,231)** | « ARGENT » 107×19 · « 10 000 € » 143×27 · jauge Ø 184 · « JOUR 1 » 79×21 · « Aube » |
| `P0` | panneau cerclé | 18,522 – 1061,2381 | 100 % (1044 px) | bord or 4 px, (176,141,62) en haut → (41,36,32) en bas, centre x=539,5 | — |
| `P1` | plateau de titre | 35,532 – 1044,634 | 96,7 % (1010 px), marge 17 px | fond (11,17,27), bord (42,53,73), **filet or 8 px collé au texte** | « La vente » 362×46 (242,201,106) · sous-titre 592×18 (185,173,146), 56,7 % |
| `P2.1-3` | compteurs | 35,672 – 1044,752 | 30,0 / 36,4 / 26,3 %, marge 17 px | tuiles **inégales** 313/380/275, écarts 22, h 81 px | « 01 » 60×37 cyan maigre · « ⁄1 » 27×33 **même cyan** · « AU TRAVAIL » 135×18 (185,173,146) |
| `P3` | panneau de liste | 35,810 – 1044,2122 | 96,7 % (1010 px), marge 17 px | fond (13,13,13) médiane de fenêtre | **1 carte**, puis 847 px de panneau vide (corps à 1 dealer) |
| `P3.carte` | carte (Sunniva) | 64,835 – 1015,1273 | 91,2 % (952 px), retrait 29 px | fond (13,22,34), bord (42,53,73), **h 439 px** | pastille 55×35 **en ligne** · nom x=192 · meta x=102 (185,173,146) · écoulement x=101 · statut « au travail » 124×21 · ligne « Caisse » 4 plots de 36 px x 205..363 · ligne « Marge » plot 11 px · **bouton pointillé 880×112** |
| `P5` | pied | 2123 – 2300 | — | **vide** (0 px d'encre) | ni bouton, ni note |
| `C9` | barre d'onglets | ≈ 2179 – 2341 | — | 4 pastilles rondes, intérieur en aplat (20,28,41) contre un fond voisin (13,19,29), **0 px de lum > 60 à l'intérieur : aucune icône** ; soulignement or sous EMPIRE | libellés EMPIRE/FAMILLE/FILIÈRE/PLUS, encre (208,2312)-(853,2341), 646×30 |

**Couche globale (jeu)** : palette (15,18,24) 96,2 % · (92,77,44) 1,4 % · (88,86,77) 1,1 % ·
(66,58,41) 0,9 % · (54,70,75) 0,3 % · (50,59,67) 0,2 % ; luminance moyenne **21,0** ; part d'encre
**3,4 %** ; rythme vertical : 522 → 635 → 672/752 → 810 → (rien) → 2381.

### 3. Correspondance des repères

Ancre = coin haut-gauche du cadre or. **réf (21, 452) → jeu (18, 522)** ; offset vertical +70 px.
Largeur extérieure du panneau 1038 → 1044 px, **échelle horizontale 1,0058** ⇒ les abscisses se
comparent en px bruts. L'image de jeu est 298 px plus haute : toute distance verticale citée au
temps 3 est lue **à l'intérieur** de sa zone (plateau, bandeau de compteurs, carte, pied), jamais en
y absolu. Toutes les mesures du temps 3 citent ce repère.

### 4. Scripts

Dans `mesures/` ; sortie intégrale collée dans `mesures/sorties.txt`. Chacun imprime la taille des
images qu'il ouvre et porte au moins un contrôle positif et un contrôle négatif.

| fichier | ce qu'il mesure | contrôle positif | contrôle négatif |
|---|---|---|---|
| `outils.py` | fonctions communes (PIL seul, numpy indisponible) | — | — |
| `01-reperes-et-echelle.py` | cadre or, échelle, offset, couleurs-repères | largeur du panneau, filet or | hauteur de l'image |
| `02-plateau-titre.py` | plateau, titre, sous-titre, **collision avec le filet** | hauteur de capitale du titre | largeur d'encre du sous-titre |
| `03-compteurs.py` | tuiles, chiffres, graisse, suffixe, libellés, fond de tuile | cyan du chiffre | inégalité de largeur des tuiles |
| `04-carte-dealer.py` | panneau de liste, cartes, disposition, textes, jauges, bouton | nom, statut, écoulement, pastille, plots | hauteur de la carte |
| `05-pied-cadre-chrome.py` | pied, dégradé du cadre, bandeau, éléments en trop, couche globale | cadre or en haut | luminance du cadre en bas |
| `06-etendues-horizontales.py` | étendues en x des zones, marges au cadre, centres, pastilles d'onglets | centre du panneau | centre du titre |
