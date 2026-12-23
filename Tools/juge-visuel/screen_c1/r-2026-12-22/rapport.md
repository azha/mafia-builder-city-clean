# Juge visuel ⊥ — ㊳ « Le journal & la rue » (`screen_c1`) — r-2026-12-22

Juge à contexte vierge. Non lus, volontairement : `Assets/Scripts`, les notes d'implémentation,
`r1-2026-09-07/`, `r2-2026-09-22/`, `r-groupe-2026-10-07/`.
Mesures : `screen_c1/r-2026-12-22/mesures/*.py`, sorties collées dans `sortie-0*.txt`.

## Verdict : **NON APPROUVÉ**

L'écran est reconnaissable, bien cadré, lisible et conforme en couleurs d'encre ; mais son
**enseigne et ses compteurs ont perdu leur graisse et leur lueur**, ses **trois boîtes de
compteur ne sont plus égales**, son **CTA ne tient plus la colonne**, le **texte secondaire a
changé de famille de teinte**, la **pastille d'angle a disparu de toutes les cartes** et le
**cerne laiton ne se ferme plus**.

**Comptes : A (BLOQUANT) = 0 · B (MAJEUR) = 9 · C (MINEUR) = 11.**
Hors compte : 4 constats de **chrome du shell**, 2 **ASSUMÉ**, 1 **ARBITRAGE**.

Correspondance des classes (ruling user 07/10, `CLAUDE.md` du dépôt client) : **A** = BLOQUANT,
**B** = MAJEUR (tous deux « ce qu'un joueur perçoit » ⇒ corrigés fidèlement), **C** = MINEUR
(pixel ou nuance ⇒ consigné, ni correctif ni tour de juge). ASSUMÉ, ARBITRAGE et chrome du shell
sont hors du compte A/B/C.

---

## Contrôle positif — ce que l'instrument trouve ÉGAL

Sans cette section le rapport n'est pas recevable. 22 grandeurs, toutes produites par un script.

| # | grandeur | RÉFÉRENCE | JEU | écart | script |
|---|---|---|---|---|---|
| P1 | **l'instrument lui-même** : cadre 125 re-rendu vs la référence ratifiée | sha256 `04ec254178eaadc2` | sha256 `04ec254178eaadc2` | **0 px** | `00-instrument.py` |
| P2 | contrôle négatif de l'instrument : cadre 129 vs la même référence | — | — | **768 384 px** (bbox 50,589→1030,2097) | `00-instrument.py` |
| P3 | teinte du laiton `.cerne` / filet de l'enseigne | (176, 141, 62) | (176, 141, 61) | **1/255** | `01-reperes.py` D |
| P4 | bord des plaques et panneaux | (42, 54, 72) | (42, 53, 73) | **≤ 1/255** | `01-reperes.py` B |
| P5 | cyan des chiffres de compteur | (127, 212, 217) | (127, 212, 217) | **0/255** | `03-matiere.py` |
| P6 | crème des titres (grand titre + titre de brève) | (234, 224, 200) | (234, 224, 200) | **0/255** | `03-matiere.py` |
| P7 | or des cartouches / horodatages / « assister » | (242, 201, 107) | (242, 201, 106) | **1/255** | `03-matiere.py` |
| P8 | encre du sous-titre de l'enseigne | (185, 173, 146) | (185, 173, 146) | **0/255** | `03-matiere.py` |
| P9 | libellé du CTA « Y PRÊTER ATTENTION » | h 30 px, chasse 424 px, fût 7 px | h 30 px, chasse 427 px, fût 7 px | **+0 / +0,7 % / +0** | `02-textes.py` |
| P10 | ligne d'aide « on peut assister… » | h 24 px, chasse 872 px, fût 3 px | h 24 px, chasse **872 px**, fût 3 px | **0 px sur les trois** | `02-textes.py` |
| P11 | cartouche « LE CLAIRON DE BRENNAR » | h 21 px, chasse 515 px, fût 6 px | h 20 px, chasse **515 px**, fût 6 px | **−1 px / 0 / 0** | `02-textes.py` |
| P12 | hauteur du bouton CTA | 94 px (y 1902-1995) | 93 px (y 1928-2020) | **1 px** | `01-reperes.py` A |
| P13 | fond du CTA | (22, 25, 27) | (22, 22, 28) | **≤ 3/255** | `03-matiere.py` |
| P14 | écart entre deux boîtes de compteur (teinte + largeur) | (34, 35, 35) · 22 px | (35, 35, 34) · 21 px | **1/255 · 1 px** | `03-matiere.py` |
| P15 | vide « filet de l'enseigne → compteurs » | 32 px | 32 px (2400) · 33 px (1920) | **≤ 1 px** | `04-rythme-absences.py` A |
| P16 | vide « compteurs → panneau de liste » | 32 px | 33 px (2400) · 32 px (1920) | **≤ 1 px** | `04-rythme-absences.py` A |
| P17 | filet or sous l'enseigne (épaisseur) | 7 px | 8 px (2400) · 7 px (1920) | **≤ 1 px** | `01-reperes.py` A |
| P18 | aile or de la brève `.actif` | 7 px, (242, 201, 107) | 8 px, (242, 201, 106) | **1 px · 1/255** | `07-sondes.py` P18 |
| P19 | largeur hors-tout du cerne laiton | 1 038 px (x 21-1058) | 1 044 px (x 18-1061) | **+0,56 % de la largeur** | `01-reperes.py` B |
| P20 | part du décor au-dessus du cadre | 452 / 2102 = **21,5 %** | 522 / 2400 = **21,75 %** · 421 / 1920 = **21,9 %** | **≤ 0,4 pt** | `01-reperes.py` A |
| P21 | matière du décor hors panneau @(540, 300) | (10, 15, 22) | (6, 10, 19) | **≤ 5/255** | `03-matiere.py` |
| P22 | contrastes (doctrine ≥ 4,5:1 / ≥ 3:1) | titre 11,73 · s.-titre 8,31 · chiffres 11,19 · libellé 6,34 · district 4,38 | 11,60 · 8,22 · 10,57 · 8,11 · 6,39 | **tous au-dessus de la doctrine des deux côtés** | `03-matiere.py` |
| P23 | largeur de l'**enseigne** et du **panneau de liste** (gouttière) | 980 px (x 50-1029) = 90,7 % | 988 px (x 46-1033) = 91,5 % | **+8 px = +0,74 % de la largeur** | `07-sondes.py` P23 (contrôle : enseigne et panneau mesurés séparément tombent sur la même valeur) |

Contrôles d'instrument supplémentaires, tous passés :
* **discrimination des matières** : dans la seule référence, fond de carte (17, 24, 35) vs écart
  entre compteurs (34, 35, 35) → delta (17, 11, 0) ≫ 6/255 (`03-matiere.py`) ;
* **contrôle négatif du métrologue de texte** : le sous-titre, même chaîne des deux côtés, sort
  à −23,1 % de chasse et −40 % de fût — l'instrument ne rend pas tout égal (`02-textes.py`) ;
* **contrôle négatif du profileur de dégradé** : la boîte compteur de la *référence* varie de
  8/255 en x et 10/255 en y, le CTA des deux côtés sort plat à 0/255 (`05-lueur-compteurs.py`) ;
* **invariance de résolution** : boîtes de compteur (291/351/304), largeur du CTA (894), hauteur
  du CTA (93) et hauteur de l'enseigne (183/184) sont **identiques au pixel** à 1920 et 2400 —
  ces grandeurs sont donc **fixes**, et se comparent en px à la référence sans excuse de gabarit.

---

## Échelle — reçue du dossier, re-vérifiée, jamais déduite

| | px de l'image | largeur CSS | facteur |
|---|---|---|---|
| RÉFÉRENCE (cadre 125) | 1080 | 300 | ×3,6 |
| CAPTURES (1080×2400 et 1080×1920) | 1080 | 300 | ×3,6 |
| **rapport capture ÷ référence** | | | **1,000 en X** |

Ce rapport de **1,000 en X est NORMAL** : les deux côtés rendent 300 px CSS sur 1080 px.
Vérification indépendante : le cerne laiton fait 1 038 px de large dans la référence et 1 044 px
en jeu (+0,56 % de la largeur de l'écran) ⇒ **toute mesure en X se compare directement en px**.

En **Y**, la référence est un gabarit de 2102 px (9:17,5) et les captures font 2400 / 1920 (9:20) :
les grandeurs en Y se comparent **soit en % de la hauteur** (le décor : P20), **soit en px quand
la grandeur est prouvée FIXE** par l'identité 1920 ≡ 2400 (contrôle d'invariance ci-dessus).

**Ce que la normalisation NE couvre pas** : les rapports **internes** (trois boîtes égales entre
elles, CTA aligné sur les compteurs, fût d'un glyphe rapporté à sa hauteur de capitale) restent
des défauts réels après toute normalisation. Tous les écarts B ci-dessous sont de ce type.

---

## 0. L'écran, tel que la maquette le dit

*(écrit sur la référence seule ; voir §6 pour l'ordre réel des lectures)*

**But.** Prendre la température de la ville au matin : ce qui fait la une, ce qui se dit dans la
rue, ce qui est en cours — puis décider d'y prêter attention. C'est un écran de **veille**, pas
d'action : il ne propose qu'un seul geste, et ce geste est passif (« assister »).

**Ordre de lecture.**
1. **« Le journal »** — grand sérif or, très chassé, seul élément de ce corps sur l'écran, posé
   dans une plaque qui lui est réservée et soulignée d'un filet laiton de 7 px ;
2. **les trois compteurs cyan** (01 / 03 / 00) — la seule couleur froide de l'écran, en gros
   chiffres gras sur un halo, en **trois boîtes strictement égales** : un bulletin de situation ;
3. **la carte « à la une »** — cartouche or du journal + horodatage, filet, gros titre crème
   sérif sur deux lignes, district en ardoise froide, puis une **pastille d'angle** encadrée ;
4. **les brèves de la rue** — rangées compactes, puce colorée à gauche, titre, district,
   horodatage à droite ; la première porte une **aile or** et un cadre or (`.actif`) ;
5. **le CTA** pleine colonne et sa ligne d'aide.

**Zones.** chrome HUD (argent / jauge de chaleur / jour) · décor peint (21,5 % du haut) ·
cadre laiton **fermé** (haut y 452-454, bas y 2076-2078) · enseigne · bandeau de compteurs ·
panneau de liste (une + brèves, avec du vide assumé en bas) · pied (CTA + aide).

**Traits d'identité** (5) : **le cerne laiton fermé** qui fait de l'écran une plaque ·
**l'enseigne grasse et chassée** · **le trio de compteurs égaux, cyan, à halo** ·
**la carte de une « journal + angle »** · **l'ardoise froide des métadonnées contre la crème
chaude des titres**.

**Témoin d'état.** La capture est un **compte NEUF** : 05 à la une / 05 dans la rue / 00 en cours,
cinq brèves, toutes « CE MATIN », cinq unes « LA SEMAINE PASSÉE ». **Le cadre de l'état homologue
est le cadre 125 lui-même** (même sous-titre « ce qui se dit ce matin », mêmes trois compteurs
à la une / dans la rue / en cours, même CTA, même ligne d'aide) ; il dessine un joueur établi
(01 / 03 / 00, JOUR 12). Aucun cadre ne dessine un compte neuf. Ne sont **pas** les homologues :
le **129** (« Rien ce matin », 00/00/00, état vide), les **126-128** (autre vue du journal :
sous-titres « ce qui arrive à la ville » / « ce qui ne partira pas » / « ce que vous avez
compris », compteurs *en cours / définitif / compris*), le **130** (planche de maillons
manquants, compteurs 01/04/03), les **155-158** (**après** le geste — ils ne diffèrent entre eux
qu'à y 2018-2042, la ligne de confirmation selon la bande), le **145** (vocabulaire).
Le **170** (« les trois fraîcheurs ») est le **témoin de fraîcheur** : même écran que 125, avec
CE MATIN / HIER / LA SEMAINE PASSÉE et trois nuances de puce.
**Les données ne sont pas des écarts** et ne sont pas comptées.

---

## 4. Lecture globale — l'écran en jeu se lit-il comme la maquette ?

Oui pour le but et pour les zones : on reconnaît immédiatement *Le journal*, on lit le bulletin,
on voit la une puis la rue, et le seul geste reste au même endroit. Les encres sont **les bonnes
au pixel** (P5-P8), les contrastes tiennent partout, le décor est désormais là et conforme, rien
n'est coupé ni hors cadre à aucune des deux résolutions.

Ce qui a bougé, c'est **la hiérarchie typographique et le rythme**. L'enseigne a perdu près de la
moitié de son fût (11 → 6 px) à hauteur de capitale égale : le titre héros ne pèse plus. Les
chiffres des compteurs perdent leur gras (10 → 6 px) **et** leur halo cyan (+22/255 → 0/255), si
bien que la deuxième chose que l'œil rencontrait dans la maquette ne s'impose plus. Dans le même
mouvement, le trio de boîtes cesse d'être un trio : 291 / 351 / 304 px au lieu de trois fois 312,
largeurs manifestement calées sur la longueur des libellés — l'œil voit une boîte du milieu plus
grosse. En bas, le CTA se rétracte de 980 à 894 px et n'est plus aligné sur les panneaux qui le
surmontent (46 → 1033) ; il flotte, à 64 px au lieu de 32 de la liste.

Deux pertes de matière achèvent le tableau : **toutes les métadonnées** (district d'une une,
district d'une brève, libellé de compteur) passent de l'ardoise froide (122, 131, 141) à la crème
chaude (185, 173, 146) — la maquette distinguait le dit du su, le jeu ne distingue plus ; et la
**pastille d'angle** manque sur 4 cartes de une sur 4, laissant 36 px de vide à sa place.

Enfin le trait d'identité le plus simple : **le cerne laiton ne se ferme pas**. Le filet pleine
largeur de la référence (y 2076-2078) n'existe sur aucune des quatre planches ; les montants
descendent, s'éteignent en dégradé (pleins jusqu'à y 2166, éteints à y 2249) et enveloppent la
barre d'onglets du shell. La plaque de la maquette devient un cadre ouvert par le bas.

Gravité : rien ici n'empêche de lire ni ne change le sens (**0 BLOQUANT**) ; mais neuf écarts se
voient **au premier regard, sans côte à côte**, et deux d'entre eux touchent des traits
d'identité. D'où NON APPROUVÉ.

---

## 3. Écarts

Format imposé par `dossier.md`, enrichi de la classe A/B/C.
**Colonne « critère »** : `DÉJÀ APPLIQUÉ | NOUVEAU` est **NON DÉCIDABLE** pour ce juge — statuer
exigerait de lire les rapports r1 / r2 / r-groupe, que le mandat interdit (§ *Ce que tu ne fais
pas*). La colonne porte donc `NON DÉCIDABLE (⊥)` partout, et c'est l'orchestrateur qui tranche.

### B — MAJEUR (9) — vus au premier regard

| id | gravité | critère | écart | mesure | non vérifié |
|---|---|---|---|---|---|
| `B1` | MAJEUR | NON DÉCIDABLE (⊥) | Le titre **« Le journal »** est posé beaucoup plus **maigre et plus serré** : l'élément héros ne pèse plus. | fût médian **11 → 6 px (−45,5 %)** · chasse d'encre **457 → 386 px (−15,5 %)** · aire d'encre **−36,5 %** · hauteur **61 → 60 px (ÉGALE)**. Identique à 1920 et 2400 ⇒ fixe. `02-textes.py` §1 | — (l'excuse « famille substituée » est écartée : voir la note ⚑ sous la table) |
| `B2` | MAJEUR | NON DÉCIDABLE (⊥) | Le **sous-titre « CE QUI SE DIT CE MATIN »** perd son interlettrage d'enseigne. | fût **5 → 3 px (−40 %)** · chasse **472 → 363 px (−23,1 %)** · hauteur **20 → 20 px (ÉGALE)** · aire **−34,8 %**. Même chaîne, même casse des deux côtés. `02-textes.py` §1 | — |
| `B3` | MAJEUR | NON DÉCIDABLE (⊥) | Les **chiffres des compteurs** perdent leur graisse : le bulletin ne s'impose plus en 2ᵉ lecture. | « 00 » (3ᵉ boîte, **seul homologue exact de valeur**) : fût **10 → 6 px (−40 %)** · chasse **69 → 62 px (−10,1 %)** · aire **−39,8 %** · hauteur **39 → 40 px (ÉGALE)**. `02-textes.py` §2 | — |
| `B4` | MAJEUR | NON DÉCIDABLE (⊥) | Le **halo cyan derrière les chiffres** est absent : un effet de la maquette qui ne produit **aucun** pixel en jeu. | fond mesuré à 60 / 30 / 14 / 6 px du bord du glyphe : réf (10,14,22) → (9,14,22) → (16,25,32) → **(22,36,44)**, montée **+22/255** sur V ; jeu **(22,22,28) × 4**, montée **+0/255**. `05-lueur-compteurs.py` D | — |
| `B5` | MAJEUR | NON DÉCIDABLE (⊥) | Les **trois boîtes de compteur ne sont plus égales** : elles sont calées sur la longueur du libellé, pas sur le tiers de colonne. | réf **312 / 312 / 312 px** ; jeu **291 / 351 / 304 px** (identiques au px à 1920 **et** 2400). Écart max–min : **0 → 60 px = 5,6 % de la largeur d'écran**. `04-rythme-absences.py` B | — |
| `B6` | MAJEUR | NON DÉCIDABLE (⊥) | Le **CTA ne tient plus la colonne** et n'est plus aligné sur les panneaux qu'il clôt. **Écart sélectif** : l'enseigne, les compteurs et le panneau de liste gardent tous la gouttière (P23) — le CTA seul la quitte, ce qui désigne un conteneur différent pour le pied. | largeur **980 → 894 px (−86 px, −8,0 % de la largeur d'écran)** ; réf : CTA x 50-1029 **à fleur** de l'enseigne, des compteurs et du panneau (tous x 50-1029) ; jeu : CTA x **93-986** contre tous les autres blocs x **46-1033** ⇒ **47 px de retrait à gauche, 47 à droite**. Identique à 1920 et 2400. `04-rythme-absences.py` B | — |
| `B7` | MAJEUR | NON DÉCIDABLE (⊥) | **Tout le texte secondaire change de famille de teinte** : l'ardoise froide de la maquette devient la crème chaude réservée au sous-titre. La maquette séparait les métadonnées des titres ; le jeu ne les sépare plus. | district d'une une **(122,131,141) → (185,173,146)** · district d'une brève **(122,131,141) → (185,173,146)** · libellé de compteur **(138,151,156) → (185,173,146)**. Teinte B−R : **+19 / +18 → −39** (froid → chaud). ΔR **+47 à +63/255**. `03-matiere.py` | — |
| `B8` | MAJEUR | NON DÉCIDABLE (⊥) | La **pastille d'angle** (« ANGLE ACCIDENT ») est **absente de toutes les cartes « à la une »** visibles. | réf : pavé encadré **x 117-377 (261 px = 24,2 % de la largeur) × y 1106-1152 (47 px)**, libellé h 15 px, présent aussi aux cadres **155** et **170**. Jeu : groupes d'encre de chaque carte = cartouche, filet, titre (2-3 lignes), district, **puis plus rien** — **0 pastille sur 4 cartes** (2400 ×3, 2400_bas ×1), 34 à 37 px de vide à sa place. `04-rythme-absences.py` C2 | ⚠ **oui** : voir §6-1 — si `GET /v1/news/feed` ne sert **pas** d'angle pour ces articles, l'écart retombe en ASSUMÉ ; s'il en sert un, il **monte en BLOQUANT** |
| `B9` | MAJEUR | NON DÉCIDABLE (⊥) | Le **cerne laiton ne ferme pas l'écran** : le filet du bas n'existe pas, les montants s'éteignent en dégradé et enveloppent la barre d'onglets du shell. | réf : filet pleine largeur **y 2076-2078** (880/880 px or sur x 100-980). Jeu : **AUCUN** filet pleine largeur sous le CTA sur les **4** planches (2400, 1920, 2400_bas, 1920_bas). Montant gauche x=20 : plein (176,141,62) jusqu'à **y 2166**, dégradé jusqu'à **y 2249**, résiduel (51,43,33) jusqu'à **y 2376**. `01-reperes.py` E, `04-rythme-absences.py` C1 | si le cadre doit volontairement envelopper la barre d'onglets : arbitrage DA, aucun cadre de la maquette ne montre le shell (§6-8) |

⚑ **Pourquoi B1, B2 et B3 ne sont PAS un ARBITRAGE de police.** Le mandat-juge veut qu'un écart de
**famille** soit un arbitrage, et qu'« un écart de chasse à hauteur égale relève du même
arbitrage ». Ici la mesure **ferme cette porte**, sans avoir à croire le dossier sur parole :

* **le sérif, lui, est identique** — le cartouche « LE CLAIRON DE BRENNAR » est un sérif gras des
  deux côtés et sort à **chasse 515 / 515 px**, **fût 6 / 6 px**, hauteur 21 / 20 px. Une chaîne de
  21 caractères ne retombe pas au pixel près sur la même chasse avec une autre famille. Ce
  cartouche est **sur la même capture, 400 px sous le titre** : la même famille sérif y rend donc
  **gras et chassé** quand le titre rend **maigre et serré** ;
* **le sans aussi** — ligne d'aide : chasse **872 / 872 px**, fût **3 / 3 px** ; libellé du CTA :
  chasse 424 / 427 px, fût **7 / 7 px**.

⇒ Même famille, même rastériseur, mêmes hauteurs de capitale. L'écart de `B1`, `B2` et `B3` porte
sur la **graisse** et l'**interlettrage demandés**, pas sur la police servie : **défaut, pas
arbitrage.** (Sur la déclaration de polices du dossier, voir §6-11 : son compte n'est pas
reproductible — ce qui ne change rien à la conclusion, qui repose sur la mesure ci-dessus.)

### C — MINEUR (11) — mesurables, visibles seulement côte à côte

| id | gravité | critère | écart | mesure | non vérifié |
|---|---|---|---|---|---|
| `C1` | MINEUR | NON DÉCIDABLE (⊥) | L'enseigne est plus haute, tout le surplus étant **sous** le sous-titre. | bloc d'enseigne **166 → 184 px (+10,8 %)** (2400 : 184, 1920 : 183 ⇒ fixe) ; vide sous-titre → filet **31 → 49 px (+58 %)**. `04-rythme-absences.py` A | — |
| `C2` | MINEUR | NON DÉCIDABLE (⊥) | Le vide entre le cerne et l'enseigne est presque divisé par deux. | **26 → 14 px** (2400) / **15 px** (1920). `04-rythme-absences.py` A | — |
| `C3` | MINEUR | NON DÉCIDABLE (⊥) | La boîte de compteur est bien plus haute (cause partagée avec C4). | **114 → 158 px (+38,6 %)**, identique à 1920 et 2400 ⇒ fixe. `01-reperes.py` A | — |
| `C4` | MINEUR | NON DÉCIDABLE (⊥) | Le **libellé** de compteur est plus grand mais plus maigre (le contraire du chiffre). | « EN COURS » : hauteur **15 → 18 px (+20 %)** · chasse **131 → 145 px (+10,7 %)** · fût **4 → 3 px**. `02-textes.py` §2 | — |
| `C5` | MINEUR | NON DÉCIDABLE (⊥) | **Écart sélectif** : le vide « liste → CTA » est doublé alors que tous les autres vides de l'écran sont honorés — désigne un conteneur différent pour le pied. | **32 → 64 px** (identique à 1920 et 2400), quand « filet → compteurs » = 32/32 et « compteurs → liste » = 32/33 (P15, P16). `04-rythme-absences.py` A | — |
| `C6` | MINEUR | NON DÉCIDABLE (⊥) | Les **brèves** sont plus plates et plus espacées : le rythme de la rue change. | hauteur de rangée **108 / 108 / 109 → 98 / 99 / 99 / 99 / 99 px (−9,3 %)** ; vide entre rangées **11 → 18 px (+64 %)**. Témoin respecté : rangées **normales** des deux côtés. `07-sondes.py` C6 | — |
| `C7` | MINEUR | NON DÉCIDABLE (⊥) | Les **fonds perdent leur bleu nuit** et deviennent neutres. | carte et brève **(17,24,35) → (22,22,28)** (ΔB **−7**, B−R **+18 → +6**) · boîte compteur **(11,16,24) → (22,22,28)** (ΔR **+11**) · panneau de liste (10,11,12) → (13,13,13) (dans la tolérance). `03-matiere.py` | — |
| `C8` | MINEUR | NON DÉCIDABLE (⊥) | Le **dégradé interne** de la boîte de compteur est absent : la boîte est un aplat parfait. | amplitude du canal V dans la boîte, hors encre : réf **8/255 en x**, **10/255 en y** ; jeu **0/255** sur les deux axes. Contrôle positif : le CTA sort plat (0/255) des deux côtés. `05-lueur-compteurs.py` A, B, C | — |
| `C9` | MINEUR (EN TROP) | NON DÉCIDABLE (⊥) | Un **ascenseur** est posé **sur** la carte, à 6 px de son bord droit. La maquette n'a aucun état défilé. | barre **x 996-999 (4 px) × y 978-1336 (359 px)**, teinte **(130, 122, 103)** ; bord droit de la carte à x 1030-1033. `04-rythme-absences.py` D1 | aucun cadre de la maquette ne montre une liste défilée ⇒ rien à comparer (§6-6) |
| `C10` | MINEUR | NON DÉCIDABLE (⊥) | Tous les bords passent de 3 à 4 px (dans la tolérance de ±2 px ; consigné parce que **systématique**). | plaques, panneaux, boîtes, cartes : **3 → 4 px** ; cerne haut **3 → 4 px** ; filet de l'enseigne **7 → 8 px**. `01-reperes.py` A, B | — |
| `C11` | MINEUR | NON DÉCIDABLE (⊥) | Retraits internes du panneau de liste. | retrait haut du panneau **26 → 21 px** ; vide « carte de une → 1ʳᵉ brève » **15 → 18 px**. `07-sondes.py` C11 | — |

### ASSUMÉ (2) — vérifiés « rendus proprement », hors compte

| id | écart | vérification |
|---|---|---|
| `S-A1` | **Valeurs** du HUD et des compteurs (10 000 € · Froid · JOUR 1 · Aube ; 05 / 05 / 00 ; « LA SEMAINE PASSÉE ») contre 24 850 € · Tiède · JOUR 12 ; 01 / 03 / 00. Données d'un **compte neuf**. | Rendu propre : **aucun libellé de repli**, aucun `null`, aucun trou, aucun enum brut à l'écran, **français partout** (« LA SEMAINE PASSÉE », « CE MATIN », « À LA UNE », « DANS LA RUE », « EN COURS », « Aube », « Froid »). Les chiffres cyan sont au bon format 2 positions (05 / 05 / 00). **Non compté.** |
| `S-A2` | **Décor de scène** — le dossier (08/10) l'inscrivait en ASSUMÉ parce que le lot `feat/decor-de-scene` n'était pas sur le cumul. | **Le waiver est périmé : le décor est là et il est conforme.** Part du décor au-dessus du cadre **21,5 % (réf) / 21,75 % (2400) / 21,9 % (1920)** ; matière @(540,300) **(10,15,22) → (6,10,19)**, Δ ≤ 5/255 ; cerne laiton présent en haut et sur les montants, teinte à 1/255. **Ce point passe donc au contrôle positif (P20, P21), sauf le filet du bas → `B9`.** |

### ARBITRAGE (1) — pas tranchable côté client

| id | écart | pourquoi |
|---|---|---|
| `R1` | Le compteur annonce **05 à la une** et **4 cartes distinctes sont visibles** sur les planches (3 sur la planche haute, 1 de plus sur `_bas`), toutes en **pleine taille** (311-312 px chacune) : la liste déborde de **1 422,3 u** à 2400 et **1 872,1 u** à 1920 (`journal.tsv`), et à 1920 la fenêtre (538 px) ne montre **qu'une carte entière plus le haut de la deuxième**, sans aucune brève. | **Aucun cadre de la maquette ne dessine plus d'UNE seule une** (125, 155, 158, 170 : une une + 2-3 brèves). Le comportement de l'écran sous cette donnée n'est donc **pas arbitré** : empiler des unes pleine taille au-dessus des brèves est un choix DA, pas un écart mesurable à la maquette. À trancher par le propriétaire de l'écran (hiérarchie une/rue, carte réduite au-delà de la 1ʳᵉ, ou en-tête de section). **Non compté.** |

### Chrome du shell (4) — hors du rect de ㊳, hors compte

Le `dossier.md` pose que le chrome de l'AppShell est **hors du rect de l'écran**. Ces quatre
constats sont donc consignés ici et **ne sont pas comptés dans A/B/C de ㊳** : ils relèvent du
gate de l'Accueil / de l'AppShell, où ils apparaîtront sur les onze écrans à la fois.

| id | constat | mesure |
|---|---|---|
| `S1` | Un **filet or pleine largeur** traverse le HUD, derrière le médaillon ; absent de la référence. Il passe **à la limite de la ligne de base de « Froid »**. | jeu : y **141-142**, or de x **143 à 936** (642 px, le médaillon l'occulte) ; encre de « Froid » bbox **(505, 105) → (575, 144)** ⇒ le filet tombe **dans** la bande du glyphe, 2 px sous la base. Référence : **aucun** filet or plein entre y 0 et 452. `04-rythme-absences.py` D2 |
| `S2` | Un **losange or** sous le médaillon ; absent de la référence. | bbox **(525, 200) → (554, 231)**, 206 px d'or. `04-rythme-absences.py` D3 |
| `S3` | Une **fioriture grise** à gauche **recouvre** l'encre or de « 10 000 € ». | fioriture bbox **(12, 56) → (69, 72)** ; encre or bbox **(49, 71) → (191, 97)** ⇒ recouvrement **x 49-69 × y 71-72**. Référence : aucune fioriture. `07-sondes.py` S3 |
| `S4` | Les **quatre médaillons d'onglets** (EMPIRE / FAMILLE / FILIÈRE / PLUS) sont **vides**. | **0 px d'encre > 55/255** dans 110 × 100 px autour de chacun des quatre centres (x ≈ 258, 445, 632, 820 ; y 2200-2300). `04-rythme-absences.py` D4 |

---

## 5. Autres résolutions

**1080×1920 (`E01_Journal_1080x1920.png` + `_bas`) — TIENT.** Rien de coupé hors de son parent,
rien hors cadre, rien d'illisible ; le CTA et la ligne d'aide restent **au-dessus** de la ligne de
flottaison (CTA y 1448-1540, aide y 1562-1585, sur 1920) ; l'ordre de lecture est conservé.
Le reflux porte **entièrement** sur la fenêtre de liste, seul bloc élastique : **1045 px (réf) →
917 px (2400) → 538 px (1920)**. Le titre de la 2ᵉ carte est tronqué par le bord **bas de la
fenêtre défilante**, ce qui est le comportement normal d'une liste défilée et non un écart : la
planche `_bas` en montre la suite.

**Aucun écart propre à une résolution.** C'est le résultat inverse qui est instructif : les
grandeurs fautives sont **identiques au pixel** à 1920 et 2400 — boîtes 291/351/304, CTA 894 px
large et 93 px haut, enseigne 183/184 px, vide liste→CTA 64 px. Elles sont donc **fixes**, pas
des conséquences du gabarit : `B5`, `B6`, `C1`, `C3`, `C5` sont des défauts, pas de l'élasticité.

Effet de cascade, chiffré : les blocs fixes au-dessus de la liste ont grossi de
**+18 (C1) + 44 (C3) + 32 (C5) = +94 px**, pris en entier sur le seul bloc élastique.

**Planches `_bas`.** Elles rendent visibles les cinq brèves de la rue, la rangée `.actif` avec
son aile or (P18), et confirment `B8` (aucune pastille sur la 4ᵉ carte) et `B9` (aucun filet
laiton bas). À 1920 `_bas`, le haut de la fenêtre montre un liseré or sans contenu : c'est le
bord bas de la rangée active presque sortie du cadre — artefact de position de défilement, pas
un écart.

---

## 6. Ce que je n'ai pas pu vérifier

1. **`B8` — la pastille d'angle est-elle absente ou vide ?** Je ne sais pas, depuis l'image, si le
   back sert un angle pour ces cinq articles. **La mesure qui trancherait** : le corps de
   `GET /v1/news/feed` sur le compte capturé (`journal.tsv`, `compte neuf sha256:5d286319`) —
   un champ d'angle non nul ⇒ `B8` devient **BLOQUANT** ; un angle absent de toutes les lignes ⇒
   `B8` retombe en **ASSUMÉ**. Rien dans l'image ne permet de choisir.
2. **États non capturés — les trois fraîcheurs.** Le compte neuf ne sert que « CE MATIN » sur les
   brèves ; les puces et horodatages « HIER » et « LA SEMAINE PASSÉE » du cadre **170** (trois
   nuances de puce) restent **non jugés**. *Mesure qui trancherait* : une planche sur un compte
   dont le flux porte des brèves d'âges différents.
3. **État après le geste.** Les cadres **155-158** (après « Y PRÊTER ATTENTION », ligne de
   confirmation selon la bande *full / reduced / minimal / none*) n'ont **aucune** capture. Mesuré :
   ces quatre cadres ne diffèrent entre eux **qu'à y 2018-2042** (5 901 / 6 711 / 7 673 px), c'est-à-dire
   **la seule ligne d'aide** — il n'y a donc qu'une chaîne à vérifier, mais elle ne l'est pas ici.
4. **Les autres vues du journal.** Les cadres **126-128** (« ce qui arrive à la ville », « ce qui
   ne partira pas », « ce que vous avez compris » — compteurs *en cours / définitif / compris*,
   jauges à trois segments, cerne rouge `ça ne partira pas`, couplages) décrivent une **autre vue**
   du même écran, non capturée. Non jugée.
5. **Animation.** La maquette **ne déclare aucune animation pour cet écran** : 119 règles CSS
   `.jrn6`, **0** portant `animation` ; le bloc HTML du cadre 125 contient **0** occurrence de
   `animation`. Il n'y a donc **ni `@keyframes` à exiger, ni image figée à situer**, et aucune
   paire T / T+1 n'était nécessaire — aucune n'est fournie. *(Le `dossier.md` L82 porte encore
   « animation : AUCUNE sur un nouvel écran (ruling 2026-08-27) » : le mandat-juge §Pièges
   signale ce ruling comme **renversé le soir même** ; je ne classe donc aucun pixel mobile en
   écart. Ici la question est sans objet, la source étant statique.)*
6. **L'ascenseur `C9`** ne peut pas être comparé : aucun cadre de la maquette ne montre une liste
   défilée. Je constate sa présence et sa géométrie, je ne peux pas dire si sa teinte
   (130, 122, 103) ou sa position sur la carte sont celles voulues.
7. **Famille de police depuis une image** : indécidable en principe. La question est **rendue sans
   objet** par la mesure : fût **7/7**, **3/3**, **6/6** et chasse **424/427**, **872/872**,
   **515/515** sur trois chaînes identiques (⚑ sous la table B).
8. **`B9` — intention du cadre.** Je mesure que le filet bas n'existe pas et que les montants
   enveloppent la barre d'onglets ; je ne peux pas dire si envelopper le shell est voulu. *Mesure
   qui trancherait* : un cadre de la maquette montrant l'écran **sous** la barre d'onglets du
   shell — il n'en existe aucun dans `ecrans-brennar-6.html`.
9. **Ordre des temps.** Le §0 est écrit **depuis la référence seule**, mais il a été **rédigé après**
   que j'aie ouvert la capture (j'ai lu la référence, puis la capture, puis écrit). Je le signale :
   le mandat demande le §0 **avant** l'ouverture de la capture, et cet ordre n'a pas été tenu.
10. **Chrome du shell.** `S1`-`S4` sont consignés mais non jugés sur ㊳ : ils appartiennent à
    l'AppShell et doivent être tranchés une fois, sur l'écran qui en est propriétaire.
11. **Le compte de polices du `dossier.md` n'est pas reproductible — à corriger dans le dossier.**
    Le dossier (L42) écrit « familles des règles `.jrn6` du fichier : 'DejaVu Sans' ×42,
    'DejaVu Serif' ×14, aucune autre ». Je mesure sur `ecrans-brennar-6.html` : **2** déclarations
    `font-family` dans les règles préfixées `.jrn6`, **toutes deux `'DejaVu Sans',sans-serif`** ;
    et sur la page entière **69 × `Georgia,serif`** et **69 × `'DejaVu Sans',sans-serif`**. Le
    sérif de cet écran vient donc d'une règle partagée **`Georgia,serif`**, substituée au rendu —
    ce que disait `screen_c1/mandat.md` (2026-09-23 : `fc-match Georgia` → Noto Serif), et non le
    dossier (2026-10-08). **Cela ne change pas le verdict** : le cartouche sérif sort identique au
    pixel des deux côtés (⚑ sous la table B), donc le sérif *réellement rendu* est le même.
    *Mesure qui trancherait définitivement* : `fc-match Georgia` et `fc-match 'DejaVu Serif'` sur
    la machine de rendu, plus la liste des polices embarquées par le client.
12. **Le `dossier.md` est en retard sur ces planches — à mettre à jour.** Il décrit les planches
    `planches-par-ecran-2026-10-08` (« 05 à la une, 00 dans la rue, 00 en cours », HEAD client
    `884db988`) et se prévient lui-même (L54) d'être antérieur au décor de CLIENT-2. Les planches
    jugées ici sont `planches-client2-2026-12-22` : **05 / 05 / 00**, décor présent, cinq brèves
    capturées. Il attribue aussi au cadre 125 les compteurs « 01/04/03 » — mesuré, le cadre 125
    affiche **01 / 03 / 00** ; 01/04/03 sont les compteurs du cadre **130**. Enfin sa L82
    (« animation : AUCUNE sur un nouvel écran ») reprend le ruling **renversé** (cf. §6-5).
    Aucun de ces trois points ne change une mesure de ce rapport : j'ai relu l'état et les cadres
    **depuis les pixels et depuis le texte des étiquettes** (`06-source-maquette.py` §3).

---

## Annexes

### 1. Correspondance des repères (échelle, offset) — citée par toute mesure du §3

Repère maître : le **laiton `.jrn6 .cerne`**, rgb(176, 141, 62), retrouvé par le script (non
supposé). Offset en Y entre la référence et la capture 2400 : **+70 px** au cerne haut
(452 → 522). Offset référence → 1920 : **−31 px** (452 → 421). Aucune mesure du §3 n'utilise un Y
absolu : toutes sont des **hauteurs**, des **vides** ou des **largeurs**, donc insensibles à l'offset.

| repère | RÉFÉRENCE | 2400 | 1920 |
|---|---|---|---|
| cerne laiton haut | 452-454 | 522-525 | 421-424 |
| bord haut de l'enseigne | 481-483 | 540-542 | 440-442 |
| filet or de l'enseigne | 640-646 | 716-723 | 616-622 |
| boîte compteurs (haut / bas) | 679-681 / 790-792 | 756-758 / 911-913 | 656-658 / 811-813 |
| panneau de liste (haut / bas) | 825-827 / 1867-1869 | 947-949 / 1860-1863 | 846-849 / 1380-1383 |
| CTA (haut / bas) | 1902-1904 / 1993-1995 | 1928-1930 / 2018-2020 | 1448-1450 / 1538-1540 |
| ligne d'aide | 2018-2041 | 2042-2065 | 1562-1585 |
| **cerne laiton bas** | **2076-2078** | **ABSENT** | **ABSENT** |
| montants du cerne (x) | 21-23 / 1056-1058 | 18-21 / 1058-1061 | 18-21 / 1058-1061 |

### 2. Inventaire de la référence (cadre 125) — fiches

| id | catégorie | parent | bbox (px) | % largeur | forme / remplissage | bord | effet | texte |
|---|---|---|---|---|---|---|---|---|
| `HUD` | chrome | écran | (0,0)-(1080,~230) | 100 % | aplat sur décor | — | — | « ARGENT » + « 24 850 € » or · jauge · « JOUR 12 » / « Plein jour » |
| `DEC` | décor | écran | (0,~230)-(1080,452) | 100 % | toits peints, (10,15,22) | — | — | — |
| `CAD` | cerne | écran | (21,452)-(1058,2078) | 96,0 % | cadre **fermé**, trait 3 px | (176,141,62) | — | — |
| `ENS` | enseigne | `CAD` | (50,481)-(1029,646) | 90,6 % | plaque, fond (14,20,30) | 3 px (42,54,72) + filet or 7 px | — | « Le journal » h 61 px fût 11 px (242,201,107) ; sous-titre h 20 px chasse 472 px (185,173,146) |
| `CPT1-3` | compteurs | `CAD` | 3 × 312 px, y 679-792 | 3 × 28,9 % | boîtes **égales**, fond (11,16,24), **dégradé interne 8-10/255** | 3 px (42,54,72) | **halo cyan +22/255** | chiffres h 39 px fût 10 px (127,212,217) ; libellés h 15 px (138,151,156) |
| `LST` | panneau | `CAD` | (50,825)-(1029,1869) | 90,6 % | fond (10,11,12), **vide assumé en bas (317 px)** | 3 px | — | — |
| `UNE` | carte | `LST` | (82,854)-(1029,1187) | — | fond (17,24,35) | 3 px | — | cartouche or h 21 px chasse 515 px ; filet or ; titre crème (234,224,200) 2 lignes ; district (122,131,141) |
| `ANG` | pastille | `UNE` | (117,1106)-(377,1152) | 24,2 % | pavé encadré 261 × 47 px | 3 px (42,54,72) | — | « ANGLE ACCIDENT » h 15 px |
| `BRV1` | brève `.actif` | `LST` | y 1203-1310, h 108 px | — | fond (17,24,35) | cadre or + **aile or 7 px (242,201,107)** | — | titre crème h 22 px ; district ; « CE MATIN » or |
| `BRV2-3` | brèves | `LST` | y 1322-1429, 1441-1549 | — | idem, vides de 11 px | 3 px (42,54,72) | — | puces de fraîcheur (cadre 170) |
| `CTA` | bouton | `CAD` | (50,1902)-(1029,1995) | **90,6 %** | **à fleur des compteurs**, fond (22,25,27) | 3 px (176,141,62) | — | « Y PRÊTER ATTENTION » h 30 px chasse 424 px fût 7 px |
| `AID` | texte courant | `CAD` | y 2018-2041 | 80,7 % | — | — | — | h 24 px chasse 872 px fût 3 px, « assister » en or |

**Couche globale (référence)** : palette dominante = bleu nuit (7-35/255) ≈ 80 % de l'aire, laiton
(176,141,62) et or clair (242,201,107) en filets, crème (234,224,200) pour les titres, ardoise
(122,131,141) pour les métadonnées, cyan (127,212,217) pour les seuls compteurs. Rythme vertical :
frontières à 452 / 646 / 679 / 825 / 1869 / 1902 / 2078, **vides de 32 px** entre blocs.

### 3. Inventaire de la capture (1080×2400) — fiches, lues depuis ses pixels

| id | catégorie | bbox (px) | forme / remplissage | écart vs réf |
|---|---|---|---|---|
| `HUD` | chrome | (0,0)-(1080,~250) | + **filet or y 141-142** + **losange (525,200)-(554,231)** + **fioriture (12,56)-(69,72)** | `S1`, `S2`, `S3` |
| `DEC` | décor | (0,~250)-(1080,522) | toits peints, (6,10,19), **21,75 % de la hauteur** | ÉGAL (P20, P21) |
| `CAD` | cerne | (18,522)-(1061,**ouvert**) | montants pleins → y 2166, éteints → y 2249, **pas de filet bas** | **`B9`** |
| `ENS` | enseigne | (46,540)-(1033,723), h **184 px** | fond (17,21,30) ; titre h 60 px **fût 6 px** chasse **386 px** ; sous-titre chasse **363 px** | **`B1`**, **`B2`**, `C1`, `C2` |
| `CPT1-3` | compteurs | **291 / 351 / 304 px**, y 756-913 (h **158 px**) | fond **(22,22,28) parfaitement plat** ; chiffres h 40 px **fût 6 px** ; libellés h 18 px **(185,173,146)** | **`B3`**, **`B4`**, **`B5`**, **`B7`**, `C3`, `C4`, `C7`, `C8` |
| `LST` | panneau | (46,947)-(1033,1863), h **917 px** | fond (13,13,13), **plein, défilé** ; + **ascenseur (996,978)-(999,1336)** | `C9`, `C11` |
| `UNE×3` | cartes | h **312 / 311 / coupée** | fond (22,22,28) ; cartouche or, filet, titre crème **3 lignes**, district **(185,173,146)**, **aucune pastille** | **`B7`**, **`B8`**, `C7` |
| `BRV×5` | brèves (planche `_bas`) | h **98-99 px**, vides **18 px** | `.actif` : cadre or + **aile or 8 px (242,201,106)** ✔ | `C6`, P18 |
| `CTA` | bouton | **(93,1928)-(986,2020)**, **894 × 93 px** | fond (22,22,28), bord or 3 px ; **en retrait de 43 px** des compteurs | **`B6`**, `C5` |
| `AID` | texte courant | y 2042-2065, chasse **872 px** | — | ÉGAL (P10) |
| `ONG` | chrome | y ~2180-2340 | 4 médaillons **vides** + libellés ; **enveloppés par le cerne** | `S4`, `B9` |

**Couche globale (capture)** : même palette d'encre **au pixel** (P5-P8), même dominante bleu nuit
pour le décor, mais les **fonds de l'écran sont neutralisés** (B−R +18 → +6, `C7`), les **effets
sont absents** (halo `B4`, dégradé `C8`) et le **secondaire est passé au chaud** (`B7`).
Rythme : frontières à 522 / 723 / 756 / 947 / 1863 / 1928 / **—**, vides de 32-33 px **sauf**
liste→CTA à **64 px** (`C5`).

### 4. Scripts — `mesures/`, sorties collées

| script | ce qu'il mesure | contrôles | sortie |
|---|---|---|---|
| `00-instrument.py` | le cadre 125 re-rendu == la référence ratifiée | **positif 0 px / négatif 768 384 px** · EXIT=0 | à l'écran (P1, P2) |
| `01-reperes.py` | filets or pleine largeur, bords verticaux, teinte du laiton, filet du bas | positif : teinte laiton · le filet bas sort ABSENT en jeu | `sortie-01.txt` |
| `02-textes.py` | hauteur d'encre, chasse, **fût médian**, aire — 8 chaînes | **positif** : libellé CTA · **négatif** : sous-titre | `sortie-02.txt` |
| `03-matiere.py` | médianes 13×13 des 8 remplissages, teinte B−R, contrastes | positif : laiton, cyan, crème · **discrimination** : 2 matières de la seule référence | `sortie-03.txt` |
| `04-rythme-absences.py` | rythme vertical, largeurs des compteurs et du CTA, ABSENTS, EN TROP, invariance 1920/2400 | positif : vides de 32 px · invariance = contrôle de fixité | `sortie-04.txt` |
| `05-lueur-compteurs.py` | profils du dégradé de boîte et du **halo** autour des chiffres | **positif** : CTA plat des deux côtés (0/255) · **négatif** : boîte de la référence (8-10/255) | `sortie-05.txt` |
| `06-source-maquette.py` | source HTML/CSS : polices déclarées, `@keyframes`, cadres relus **par leur texte** | positif : `.cadre` = `.etiquette` = **177** (sinon la numérotation 0-based ne vaut rien) | `sortie-06.txt` |
| `07-sondes.py` | sondes ponctuelles : P18, P23, C6, C11, S3 | positif : enseigne et panneau mesurés séparément donnent la même largeur (980 / 988) | `sortie-07.txt` |
| `lib_mes.py` | primitives (chaque ouverture imprime la taille de l'image) | — | — |

Tous les scripts impriment la **taille de chaque image ouverte**. Aucun chiffre de ce rapport n'est
estimé à l'œil ; les seules phrases non chiffrées sont les jugements de lecture du §4.
