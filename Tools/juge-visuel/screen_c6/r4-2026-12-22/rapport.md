# Juge visuel ⊥ — ㊱ L'horizon des possibles (screen_c6) — r4 — 2026-12-22

## Verdict : NON APPROUVÉ
Un seul écart de classe **A/B** subsiste — le sous-titre de l'enseigne dit « ce qui manque encore »
là où la référence dit « ce qui s'ouvre, et à quel prix » ; tout le reste est C, ASSUMÉ ou ARBITRAGE,
et la géométrie, la typographie et le fond sont fidèles au pixel.

### Règles appliquées (conflits tranchés une fois)
- **Verdict** : règle du `dossier.md` (APPROUVÉ ssi aucun A/B), pas la règle du mandat
  (« NON APPROUVÉ dès qu'un MAJEUR existe »). Aucun MAJEUR ni BLOQUANT n'a été trouvé de toute façon.
- **Table** : une seule table à 7 colonnes (format imposé par `dossier.md`) ; les sections du mandat
  sont conservées autour.
- **`DÉJÀ APPLIQUÉ` / `NOUVEAU`** : les rapports des juges précédents me sont interdits
  (`dossier.md` § Non fourni), donc le critère ne peut pas vouloir dire « déjà vu en r1-r3 ».
  Je l'applique ainsi : **DÉJÀ APPLIQUÉ** = critère écrit dans le mandat ou le dossier
  (tolérances, liste ASSUMÉ, doctrine) ; **NOUVEAU** = critère que j'introduis ici.
- **Ordre de lecture** : j'ai ouvert les 5 captures avant d'écrire le temps 0 ; le temps 0 ci-dessous
  est néanmoins rédigé **depuis les seuls pixels de la référence** et de sa source CSS.
- **Code du client, notes d'implémentation, rapports r1-r3** : non ouverts.

---

## Contrôle positif — ce que l'instrument trouve ÉGAL

| # | grandeur | référence | capture (J03 2400) | script |
|---|---|---|---|---|
| 1 | échelle du contenu | cerne 1626 px = **451,7 CSS** (CSS `inset:5px` sur `height:462px` ⇒ 452) | 1 CSS = 3,6 px des deux côtés | 02 |
| 2 | hauteur de capitale du titre (« L » de *L'horizon*) | **45 px** | **45 px** (Δ 0) | 06 |
| 3 | hauteur de capitale d'un titre de carte | **25 px** | **25 px** (Δ 0) | 06 |
| 4 | hauteur de capitale du CTA | **23 px** | **23 px** (Δ 0) | 06 |
| 5 | or du titre et du CTA | `#f2c96b` (token `.enseigne b`) | `#f2c96a` (Δ 1/255) | 05 |
| 6 | cyan du chiffre de compteur | `#7fd4d9` | `#7fd4d9` (Δ 0) | 05 |
| 7 | crème d'un titre de carte / de panneau | `#eae0c8` | `#eae0c8` (Δ 0) | 05 |
| 8 | fond d'une carte `.ct` | `#111823` (= token) | `#0d1622` (Δ ≤ 4/255) | 05 |
| 9 | fond de la liste `.elast` | `#0d0f10` (= token) | `#0d0d0d` (Δ ≤ 3/255) | 05 |
| 10 | fond du CTA | `#16191b` (= token) | `#16161c` (Δ ≤ 3/255) | 05 |
| 11 | dégradé de fond du panneau, 7 profondeurs (13 → 273 CSS) | `#111823` → `#0c1016` | `#0f1621` → `#0a0e17` — **Δ ≤ 3/255 partout, aucun biais de signe** | 08 |
| 12 | marge latérale des boîtes (CSS `margin:13px`) | bord gauche à **13,1 CSS** | **13,1 CSS** (Δ 0) | 12 |
| 13 | largeur et gouttière des 3 compteurs | 312 px / 23 px | 314 px / 23 px (+0,6 % = le rapport des largeurs de panneau) | 08 |
| 14 | encre du chiffre et de l'étiquette d'un compteur | 41 px / 18 px (accent inclus) | 41 px / 18 px (Δ 0) | 04 |
| 15 | chasse du titre « L'horizon » | 405 px | 419 px (+3,5 % = +1,3 % de la largeur du panneau ⇒ dans la tolérance) | 04 |
| 16 | alignement droit de l'étiquette d'état (`VU`) | 265,3 CSS | 270,8 CSS (Δ 1,7 CSS < 1,5 % du parent) | 12 |
| 17 | contrastes doctrine (petits textes) | — | min mesuré **5,05:1** (`.rien`), puis 6,05 (`VU`), 8,19, 8,48, 8,52, 8,70 — **tous ≥ 4,5:1** | 05 |
| 18 | contrôles négatifs | or faux `#3eb0b0` : 0 ligne/colonne · bordure fausse `#48362a` : 0 groupe · marge du panneau : 0 ligne d'encre · fond de carte vierge : 0 px d'encre | idem | 01, 02, 03, 04, 07 |

---

## 0. L'écran, tel que la maquette le dit

(cadre #113, `reference-1080x2102.png`, lu seul)

- **But** : voir les possibilités ouvertes à la famille, lire **pourquoi** chacune est ou n'est pas
  à portée, et en prendre une — un écran de décision, pas un catalogue d'achat.
- **Ordre de lecture** : (1) « **L'horizon** » en or sérif très espacé, seule tache chaude du haut ;
  (2) la **rangée de trois fenêtres cyan** — les seuls chiffres, les seuls pixels froids lumineux ;
  (3) la **liste de cartes**, qu'on parcourt par les titres crème ; (4) le **CTA cerné d'or** en bas.
- **Zones** : cerne d'or fermé sur 4 côtés → enseigne (titre + capitale espacée) → compteurs (3 fenêtres)
  → liste encadrée, fond plus noir que le panneau → pied (CTA + note).
- **Traits d'identité** : ① la plaque **fermée d'un filet d'or** ; ② les trois chiffres **cyan qui
  rayonnent** sur un fond presque noir ; ③ la liste comme un **tiroir creusé** (fond `#0d0f10`,
  ombre interne) ; ④ le code de **statut par la couleur** — puce or = condition tenue, croix rouge =
  non tenue, bord rouge = carte qui a reculé ; ⑤ une **seule chaleur** (or) pour le titre et l'action.

---

## 4. Lecture globale — l'écran en jeu se lit-il comme la maquette ?

Oui. Le but est intact : on voit ce qui s'ouvre, pourquoi, et on le prend ou on le remet à demain.
L'ordre de lecture est **identique** (titre or → chiffres cyan → carte → CTA or) et chaque grandeur
qui porte cet ordre est égale au pixel : hauteurs de capitale 45/25/23 px des deux côtés, mêmes
couleurs d'encre, même dégradé de fond à 3/255 près sur sept profondeurs. La densité d'encre
(5,65 % en jeu à 1920 contre 6,41 % en référence) et la luminance moyenne du panneau
(29,0 contre 30,3/255) disent la même page.

Les trois écarts de tête, par impact perçu :
1. **Le sous-titre a changé de phrase** — « ce qui manque encore » au lieu de « ce qui s'ouvre, et à
   quel prix ». C'est la deuxième chose que l'œil lit, et c'est la légende du cadre #118 (le cadre
   *maillons manquants*, l. 5872), pas celle du cadre nominal. Seul écart A/B.
2. **Les fenêtres de compteur ont pris 35 % de hauteur** (111 → 150 px) sans que leur encre bouge :
   le chiffre descend, la rangée respire plus. Lecture inchangée.
3. **Les halos cyan ont disparu** — celui du chiffre (`text-shadow`) et celui de la fenêtre
   (`box-shadow inset`). Le trait d'identité ② perd son rayonnement ; mais l'amplitude mesurée est
   de **+16/255 sur le vert** et l'extension de 10 CSS : invisible sans la maquette à côté. C'est le
   seul C que je signale comme relisible en « matière » si l'orchestrateur lit la règle A/B au mot.

Le code de statut par la couleur (trait ④) est **le vrai point aveugle** : aucune capture ne montre
de carte `neuf`, `pris`, `recule`, `non` ni de condition non tenue ; la seule puce visible a perdu
son or (voir É3). Rien ne permet de dire si le code tient ou s'est éteint.

---

## 3. Écarts

| id | gravité | classe | critère | écart | mesure | non vérifié |
|---|---|---|---|---|---|---|
| É1 | MINEUR | **A/B** | NOUVEAU | sous-titre de l'enseigne : « ce qui manque encore » au lieu de « ce qui s'ouvre, et à quel prix » (légende du cadre #118, le cadre des *maillons manquants*, `ecrans-brennar-6.html` l. 5872) | encre réf x 209..863 px / jeu x 323..756 px ; même couleur `#b9ad92`, même boîte, contraste 8,45 → 8,52:1 (sc. 04, 05 ; `journal.tsv` l. 6) | si un cadre a été ratifié pour l'état peuplé **sans prix** ; la substitution conservatrice disponible dans la source est l'étiquette du cadre lui-même, « L'horizon — ce qui s'ouvre » (l. 5855) |
| É2 | MINEUR | C | NOUVEAU | même sous-titre en **bas de casse** là où la référence rend des capitales (CSS `.enseigne i{text-transform:uppercase}` l. 5795) | réf : bloc 589..608 = 20 px (capitales + accent du À) ; jeu : point du « i » isolé 667..670 puis 672..688 = 17 px (hauteur d'x + descendante du « q ») (sc. 04) | — |
| É3 | MINEUR | C | DÉJÀ APPLIQUÉ (tolérance couleur) | puce de condition tenue : beige au lieu d'or | réf `#d9ab4e` (R−B **+139**), jeu `#b9ad92` (R−B **+39**) — recensement par teinte, les deux ont la même luminance (174/173), un « pixel le plus clair » ne les sépare pas (sc. 07) | la croix rouge `#ff5a4d` de condition **non** tenue n'est dans aucune capture ⇒ on ne peut pas dire si le code tenu/non-tenu subsiste |
| É4 | MINEUR | C | DÉJÀ APPLIQUÉ | dénominateur du compteur (`/1`) cyan comme le numérateur, au lieu de gris | réf `#8a979c`, jeu `#7fd4d9`, Δ(−11,+61,+61) (sc. 05 ; CSS l. 5857 `color:#8a979c`) | — |
| É5 | MINEUR | C | DÉJÀ APPLIQUÉ | étiquettes des compteurs (`À PORTÉE`…) beige chaud au lieu de gris-bleu | réf `#8a979c`, jeu `#b9ad92`, Δ(+47,+22,−10), changement de famille froid→chaud ; taille identique (18 px) (sc. 04, 05) | — |
| É6 | MINEUR | C | DÉJÀ APPLIQUÉ (espacement ≤ 10 %) | fenêtre de compteur **35 % plus haute** à encre identique | réf 111 px (30,8 CSS) / jeu 150 px (41,6 CSS) ; l'écart est au-dessus du chiffre (22→45 px) et sous l'étiquette (16→35 px) ; largeurs et gouttières égales (sc. 03, 08) | — |
| É7 | MINEUR | C | NOUVEAU | **halo cyan absent** : celui du chiffre (CSS `text-shadow:0 0 8px #7fd4d999`) et celui de la fenêtre (`box-shadow:inset 0 0 10px #7fd4d91f`) | coupe horizontale à droite du dernier glyphe : réf (19,30,39) → (10,14,22) en 36 px (10 CSS) ; jeu `#0d0d16` **dès le 1ᵉʳ pixel**, amplitude 0/255. Contrôle négatif hors fenêtre : 0/255 des deux côtés (sc. 08, 09) | — |
| É8 | MINEUR | C | DÉJÀ APPLIQUÉ | plaque de l'enseigne 10 % plus haute | réf 13,1→58,9 CSS (45,8) / jeu 13,1→63,6 CSS (50,5) ; tout l'écart est au-dessus de la capitale (8,9 → 14,2 CSS), la capitale elle-même est égale (45 px) (sc. 03, 06) | — |
| É9 | MINEUR | C | NOUVEAU | dans J03, le panneau de consigne n'a **pas de ligne de rappel** (`.pann i`), que portent les quatre `.pann` de la maquette **et** la capture J05 | `journal.tsv` l. 6 (aucune chaîne de rappel) ; jeu : bord du panneau 1637, 1ʳᵉ encre 1673 — 36 px de marge, pas de ligne (sc. 03, 04) | **source seule** : le cadre #113 n'a pas de `.pann`, aucun cadre n'est nommé pour ce panneau |
| É10 | MINEUR | C | NOUVEAU | dans J05, le rappel « pourquoi c'est vide » est en bas de casse et beige, là où la CSS dit capitales et `#8a979c` (l. 5810) | jeu `#b9ad92` (sc. 05) ; casse lue sur l'image et sur `journal.tsv` l. 10 | **source seule** (cadre #117 non rendu en image) |
| É11 | MINEUR | C | ASSUMÉ (liste défilante) | une **barre de défilement** de 4 px apparaît dans l'**état vide** à 1080×1920, pour une course de 12 px | `#827965`, x 1024..1027, 92 % de la hauteur de la fenêtre ; **absente** à 2400 et dans J03 ; course mesurée 11-12 px entre `Vide` et `VideBas`, cohérente avec les 13,4 u du journal (1 u = 0,895 px ici) (sc. 10, 11) | — |
| É12 | — | **ARBITRAGE** | DÉJÀ APPLIQUÉ (chrome hors verdict) | le **pied du cerne d'or est invisible** : la plaque est fermée sur 3 côtés seulement | réf : montants 456..2071 **et** filet bas plein 2076..2078 (456,1 CSS). Jeu : montants 526..2192 (2400) et 425..1712 (1920), **aucun filet bas** ; dans les deux cas les montants s'éteignent **exactement 208 px** au-dessus du bas ⇒ recouvrement par le dock du shell (sc. 02, 08) | si le panneau s'arrête sous le dock par choix du test de planche ou de l'écran lui-même : indécidable depuis l'image |
| A1 | — | ASSUMÉ | DÉJÀ APPLIQUÉ | valeurs, nombre de cartes et bandeau différents (compte neuf, une carte fabriquée) | liste `.elast` à 2400 : 180,5 CSS dont 60,5 occupés ⇒ **66 % de vide**. Rendu propre : fond mesuré `#0d0d0d` (= token `.elast` à 3/255), aucun trou, aucune encre parasite (sc. 03, 04, 05) | — |
| A2 | — | ASSUMÉ | DÉJÀ APPLIQUÉ | pied « La prendre / Plus tard » au lieu de « PRENDRE — 3 JETONS » + note | CTA 23,6 CSS de haut contre 25,8 en réf (−8,5 %), même or, même fond, même capitale (23 px) ; « Plus tard » `#b9ad92`, contraste 8,48:1. **Casse** : le CTA est en casse de phrase là où tous les `.cta6` de la maquette sont en capitales (sc. 03, 05, 06) | — |
| A3 | — | ASSUMÉ | DÉJÀ APPLIQUÉ | ligne `capability.x` absente sous le titre de carte | rendu propre : aucune clé, aucun enum dans les deux captures (`journal.tsv` l. 6 et 10) ; la référence la rend en `#7a838d` à 4,63:1 | — |
| A4 | — | ASSUMÉ | DÉJÀ APPLIQUÉ | étiquette « neuf » en `#f2c96b` et non `#ffd23f` | **non exercé** : la seule carte capturée est `seen` ⇒ `VU` en `#8a979c`, identique à la réf | **aucune capture ne montre une carte `neuf`** ⇒ la garde TD-612/C5F2 n'est pas vérifiable ici |
| A5 | — | ASSUMÉ | DÉJÀ APPLIQUÉ | paragraphe de description dans la carte | 23 px d'encre, `#b9ad92`, contraste 8,19:1, aligné sur le titre (sc. 04, 05) | — |
| A6 | — | **ARBITRAGE** | DÉJÀ APPLIQUÉ | bloc « Palier 2…5 » sous le message de l'état vide | rendu propre : fond `#0d1622`, texte `#eae0c8` à 13,85:1, puces `#eae0c8`, aucun enum, français ; capitale 25 px — **de la taille d'un titre de carte** ; seul le Palier 2 porte une sous-ligne | — |
| A7 | — | **ARBITRAGE** | DÉJÀ APPLIQUÉ | bandeau haut et dock (dont icônes) | hors verdict ㊱. Constats : les 4 pastilles du dock sont **vides** (le canon porte des icônes), l'onglet 3 dit `FILIÈRE` là où le canon dit `MARCHÉ` | — |

Aucun **BLOQUANT**, aucun **MAJEUR**.

---

## 5. Autres résolutions

| capture | tient ? | écarts propres |
|---|---|---|
| **J03 1080×2400** (cible) | référence de l'inventaire | — |
| **J03 1080×1920** | **oui** | la liste se resserre (180,5 → 75,5 CSS) et la carte (60,8 CSS avec ses marges) y tient sans coupe ; pann 69,7 CSS, CTA à 288,1→311,1 CSS, « Plus tard » dessous : tout est au-dessus du dock. Aucune barre de défilement. Proportions en % de largeur **identiques** (bords à 13,1 / 286,1 CSS) |
| **J05 1080×2400** | **oui** | contenu centré dans la liste, rien coupé, pas de barre |
| **J05 1080×1920** | **oui** | la liste déborde de 12 px et montre sa barre (É11). 1ʳᵉ encre à **67 px** sous le bord de découpe, dernière à **58 px** au-dessus : **rien n'est coupé** |
| **J05 1080×1920 « bas »** | **oui** | contenu remonté de **11-12 px** (uniforme sur les 10 lignes, sc. 10) ; 1ʳᵉ encre à 56 px du bord haut, dernière à 69 px du bord bas : **rien n'est coupé aux deux bouts de la course**. Bande des compteurs strictement identique à la vue haute (signature 142115 = 142115) ⇒ seul le contenu de la liste bouge |

---

## 6. Ce que je n'ai pas pu vérifier

1. **Le code de statut des cartes** — `neuf`, `pris`, `recule` (bord rouge + « C'était à portée »),
   `non` (titre éteint), `hs` (opacité .46), « mis de côté », et la **croix rouge** de condition non
   tenue : aucun de ces états n'est dans une capture. ⇒ *Trancherait* : une planche avec un flux
   fabriqué portant une carte par état.
2. **La police réellement utilisée.** La CSS de cet écran nomme directement `DejaVu Serif` /
   `DejaVu Sans` (l. 5781, 5793) — le couple Georgia→Noto annoncé par `dossier.md` ne s'applique pas
   ici. Les capitales sont égales au pixel (45/25/23) et la chasse ne diffère que de 3,5 %, ce qui est
   cohérent avec une même famille, mais une image ne le prouve pas. ⇒ *Trancherait* : `fc-match
   'DejaVu Serif'` sur la machine qui a rendu la maquette.
3. **L'animation.** Le bloc CSS `.hrz6` (l. 5781-5850) ne déclare **aucune** propriété `animation` et
   aucun `@keyframes` ne vise cet écran (292 `@keyframes` dans le fichier, aucun dans ce bloc) : la
   maquette de ㊱ est figée. Le dossier ne fournit pas de paire T/T+1 côté jeu. ⇒ *Trancherait* :
   deux captures du jeu prises à t=0 et t=0+Δ.
4. **Le chiffre de coût.** La référence PNG montre « 3 jetons » et « PRENDRE — 3 JETONS », mais la
   source actuelle n'en porte **plus aucune trace** (0 occurrence de `jetons` et 0 `class="cout"`
   dans les cadres 113-118, alors que la CSS `.ct .cout` l. 5832 survit) : l'image est **antérieure**
   à sa source sur ce point. L'image reste l'autorité (dossier), donc l'absence de coût est classée
   ASSUMÉ — mais je ne peux pas dire laquelle des deux fait foi pour la DA.
5. **Le pied du cerne** (É12) : je mesure que les montants s'éteignent 208 px au-dessus du bas dans
   les 4 captures et qu'aucun filet d'or ne les ferme ; je ne peux pas distinguer, depuis l'image,
   « le panneau passe sous le dock » de « le panneau n'a pas de côté bas ». ⇒ *Trancherait* : une
   capture du même écran **sans** le chrome du shell.
6. **Le geste.** Aucun POST n'a été joué (`journal.tsv` l. 7) : l'état *allumé/éteint* des deux
   gestes et l'écran après « La prendre » ne sont pas jugés.
7. **L'état `vide` à 1080×2400 défilé** : le journal dit « tout tient », et je le confirme (pas de
   barre, rien en bord de découpe), mais il n'y a pas de planche « bas » à cette résolution.

---

## Annexes

### 1. Inventaire de la référence (cadre #113) — fiches courtes

| id | catégorie | bbox (CSS depuis le coin haut-gauche du panneau) | remplissage | bord | effet | texte |
|---|---|---|---|---|---|---|
| `cerne` | chrome du panneau | 5,0 → 456,1 vertical ; 5,0 → 293,1 horizontal | — | 1 px `#b08d3e`, **4 côtés** | lueur externe faible | — |
| `enseigne` | plaque de titre | y 13,1→58,9 ; x 13,1→284,4 | `#0c121c` | `#2a3648`, bas 2 px `#b08d3e` | liseré interne clair | « L'horizon » or `#f2c96b`, capitale **45 px** ; sous-titre capitales `#b9ad92`, 20 px accent compris |
| `fen` ×3 | fenêtre de compteur | y 68,1→98,9 ; largeurs 86,7 CSS, gouttière 6,4 | `#0a0e16` + **halo interne cyan** (+11 G au bord) | `#2a3648` | halo du chiffre, portée **10 CSS** | chiffre `#7fd4d9` 41 px ; `/5` **gris** `#8a979c` ; étiquette `#8a979c` 18 px |
| `elast` | liste (tiroir) | y 108,6→398,1 | `#0d0f10` | `#2a3648` | ombre interne | — |
| `ct` ×4 | carte | hauteur 57,7-58,0 CSS, gouttière 4 | `#111823` | `#2a3648` (rouge `#ff5a4d` si `recule`) | — | titre `#eae0c8` cap. **25 px** ; clé `#7a838d` ; conditions `#b9ad92`, **puce or `#d9ab4e`** |
| `pied` | CTA + note | CTA y 408,3→433,1 (25,8 CSS) | `#16191b` | 1 px `#b08d3e` | — | « PRENDRE — 3 JETONS » or, capitale **23 px** ; note `#8a979c` |

**Couche globale (réf, panneau seul)** : luminance moyenne **30,3/255** ; encre (lum > 60) **6,41 %** ;
palette quantifiée : `#001818` 52,7 % · `#000000` 18,4 % · `#000018` 14,1 % · `#181818` 4,7 % ·
`#183048` 2,4 %.

### 2. Inventaire de la capture (J03 1080×2400) — fiches courtes

| id | catégorie | bbox (CSS) | remplissage | bord | effet | texte |
|---|---|---|---|---|---|---|
| `cerne` | chrome | 5,0 → **468,9** vertical (montants seuls) ; 5,0 → 294,7 | — | 1 px `#b08d3e`, **3 côtés** | — | — |
| `enseigne` | plaque | y 13,1→**63,6** ; x 13,1→286,1 | `#0b111b` | idem réf | idem | titre or capitale 45 px ; sous-titre **bas de casse** `#b9ad92`, 17 px |
| `fen` ×3 | compteur | y 73,1→**114,7** (41,6 CSS) ; largeur 87,2, gouttière 6,4 | `#0d0d16` **plat** | `#2a3648` | **aucun halo** | chiffre `#7fd4d9` 41 px ; `/1` **cyan** ; étiquette **`#b9ad92`** 18 px |
| `elast` | liste | y 123,9→304,4 (180,5 CSS) | `#0d0d0d` | `#2a3648` | — | — |
| `ct` ×1 | carte (`seen`) | y 131,9→176,4 (44,5 CSS) | `#0d1622` | `#2a3648` | — | titre `#eae0c8` cap. 25 px ; **pas de clé** ; description `#b9ad92` ; condition `#b9ad92`, **puce beige** ; `VU` `#8a979c` |
| `pann` | panneau de consigne | y 314,4→384,2 (69,8 CSS) | `#0d1622` | `#2a3648` | — | **pas de rappel** ; titre `#eae0c8` capitale **36 px** ; corps `#b9ad92` |
| `pied` | CTA + lien | CTA y 393,3→416,9 (23,6 CSS) | `#16161c` | 1 px `#b08d3e` | — | « La prendre » or capitale 23 px ; « Plus tard » `#b9ad92` |

**Couche globale (J03 2400, panneau seul)** : luminance **25,9/255** ; encre **4,50 %** ; palette
`#000018` 40,7 % · `#000000` 40,3 % · `#181818` 7,9 % · `#001818` 4,4 % · `#183048` 2,2 %.
À 1080×1920, où la part de vide est comparable à la maquette : luminance **29,0**, encre **5,65 %**
(réf 30,3 / 6,41 %).
**J05 2400** : luminance 25,9, encre 4,81 % ; `rien` italique `#7a838d` capitale 21 px (= CSS
`.rien` 8 px × 0,735), contraste 5,05:1.

### 3. Correspondance des repères

- **Échelle** : 1 CSS = **3,6 px** dans la référence **et** dans les captures (rapport 1,00).
  Preuve : cerne de référence 1626 px pour 452 CSS attendus ; largeur d'une fenêtre de compteur
  312 px (réf) / 314 px (jeu) pour 86,7 CSS.
- **Origine** : haut-gauche du `.hrz6` = **coin extérieur du cerne − 18 px** (CSS `inset:5px`).
  REF `(3, 434)` · captures 2400 `(0, 504)` · captures 1920 `(0, 403)`.
- **Largeur du panneau** : réf **1073 px (298,1 CSS)**, captures **1080 px (300 CSS)** — rapport
  1,0065 ; toute abscisse du temps 3 est donnée en CSS depuis le bord gauche du panneau.
- **Hauteur du panneau** : réf **462 CSS** (style en ligne), captures **527 CSS** (2400) et
  **421 CSS** (1920) ⇒ aucune comparaison verticale absolue : seules les parties à hauteur fixe sont
  appariées, et toujours en CSS depuis le haut du panneau.
- **Témoins** : la carte de J03 est `seen` et abordable ⇒ appariée à la **2ᵉ** carte de la référence
  (« La séquence nommée », `vu`), jamais à la 1ʳᵉ (`neuf`) ni aux 3ᵉ/4ᵉ (`recule`/`non`).

### 4. Scripts — `mesures/*.py`, sortie dans le `.out` de même nom

| script | grandeur | contrôle positif | contrôle négatif |
|---|---|---|---|
| `01_reperes.py` | première localisation de l'or | token `.cerne` `#b08d3e` | or faux `#3eb0b0` |
| `02_cerne_profils.py` | côtés du cerne, filets d'or pleins | 4 côtés trouvés dans la référence | `#3eb0b0` : 0 ligne, 0 colonne |
| `03_boites.py` | bordures horizontales `#2a3648` | enseigne + 3 `.fen` + `.elast` trouvés | `#48362a` : 0 groupe dans les captures |
| `04_encre.py` | lignes d'encre, hauteurs | capitale du titre 45 px ≈ 17 CSS × 0,735 | marge du panneau : 0 ligne |
| `05_couleurs.py` | aplats (médiane), cœurs de glyphe, contrastes | or du titre = `#f2c96b` | `.fen` et `.ct` séparés (tokens distincts) |
| `06_puces_capitales.py` | puces, hauteurs de capitale | puce de référence `#d9ab4e` | fenêtre de fond |
| `07_puce_recensement.py` | teinte de la puce (R−B) | référence : R−B +139 | fond de carte vierge : 0 px d'encre |
| `08_profils.py` | montants du cerne, fond du panneau, halo de `.fen`, découpe des compteurs | halo interne cyan présent en référence | — |
| `09_halo_chiffre.py` | retombée du halo du chiffre | fond de `.fen` loin des glyphes = `#0a0e16` | coupe hors `.fen` : amplitude 0/255 |
| `10_defilement_1920.py` | course, bords de découpe, barre | même boîte `.elast` dans les deux vues | bande des compteurs identique (142115) |
| `11_barre_et_couche_globale.py` | barre de défilement, palette, luminance, densité | bordure `.elast` retrouvée des deux côtés | — |
| `12_geometrie_horizontale.py` | bords verticaux des boîtes | marge CSS 13 px ⇒ 13,1 CSS | bande hors boîte : aucun bord |

Chaque script imprime la taille des images qu'il ouvre.
