# Juge visuel ⊥ — ㊵ La filière (`screen_c2`) — r2 — 2026-12-22

Juge à contexte vierge. Je n'ai ouvert ni `Assets/Scripts`, ni les notes d'implémentation, ni
`r1-2026-09-06/`, ni `r-groupe-2026-10-07/`, ni `r-2026-12-22/`, ni l'historique git. Aucune porte
Unity prise, aucun éditeur lancé.

- **Captures jugées** : `Tools/juge-visuel/recapture-2026-12-22/E10_Filire_1080x2400.png` et
  `…_1080x1920.png` (1080×2400 et 1080×1920, taille imprimée par chaque script).
- **Référence** : `ecrans-brennar-6.html` de l'atelier, **cadre 140** (index 0-based ; étiquette
  « Vous n'avez pas encore de filière »), rendu par `Tools/rendre-tel.py … 140 … 3.6` → 1080×2102.
  SHA-256 de la page : `df0eb4562717a7e04fcdd6a7355306202812063899b90bc24c8024cf046273c7`
  (177 cadres).
- **Témoin du pied** : **cadre 137**, le seul homologue qui porte une `.note6` comme la capture.
- **Validation de l'instrument** : mon rendu du cadre 137 est **bit à bit identique** à la référence
  commitée `screen_c2/reference-1080x2102.png` — `ImageChops.difference().getbbox()` → `None`,
  max 0, 0 pixel au-dessus de 8/255 sur 2 270 160. Mon rendu du cadre 140 est donc du même bois.
- **Polices réellement résolues sur la machine de ce rendu** (`fc-match`) :
  `DejaVu Sans → DejaVuSans.ttf`, `DejaVu Sans:italic → DejaVuSans-Oblique.ttf`,
  `DejaVu Serif → DejaVuSerif.ttf`, `:italic → DejaVuSerif-Italic.ttf`, `:bold → DejaVuSerif-Bold.ttf`.
  Ce sont les familles que le client embarque ⇒ **aucun arbitrage de FAMILLE** dans ce rapport
  (une différence de **graisse** reste, elle, un défaut : voir `F11`).

## Verdict : NON APPROUVÉ

L'écran se lit comme la maquette — but, ordre de lecture, zones et géométrie sont justes au
demi-pixel CSS près, et l'espace du pied qui était en question est **tenu à ~1 px CSS près** ;
mais six écarts perçus restent : deux dans le panneau (lueur extérieure du cerne 2,2 à 4,0× trop
forte ; suivi typographique entièrement perdu sur la rubrique du socle) et quatre dans le chrome
partagé (trace grise sur la valeur ARGENT, filet d'or plein cadre, pivot du cadran posé sur le mot
d'état, médaillons du dock vides).

**Comptes — A : 0 · B : 6 · C : 8.** Panneau : **2 B**, 5 C. Chrome partagé : **4 B** (dont 1 hors
référence : le dock, que le cadre 140 ne dessine pas), 3 C. Plus **4 ASSUMÉ** et **0 ARBITRAGE**.

---

## Contrôle positif — ce que l'instrument trouve ÉGAL

Grandeurs en **px CSS** (×3,6 des deux côtés). Les largeurs sont comparées **après** correction du
repère en X (×1,00671, cf. Annexe 3) : la référence est rendue dans un `.tel` bordé de 1 px, son
écran fait donc 298 px CSS et non 300.

| # | grandeur | référence | capture 2400 | écart | script |
|---|---|---|---|---|---|
| 1 | largeur du cerne = largeur de l'écran − 10 px CSS | 288,3 (sur 298) | **290,0** (sur 300) | **0,0** après correction | m3 |
| 2 | les **6** bords verticaux des 3 fenêtres de compteur, projetés | 50/359/384/693/718/1027 | 46/358/383/694/719/1030 | résiduel max **0,7 px = 0,20 CSS** | m7 |
| 3 | jeton or du cerne `#b08d3e` | (176, 141, 62) | **(176, 141, 62)** | **0/255** | m3 |
| 4 | jeton cyan du compteur `#7fd4d9` | (127, 212, 217) | **(127, 212, 217)** | **0/255** | m3 |
| 5 | fonds `.elast` / `.fen` / `.pann` / `.enseigne` / `.cta6` | — | — | ≤ **4/255** par canal | m3 |
| 6 | fond du panneau **dans** le cerne, 4 points entre blocs | — | — | ≤ **3/255** par canal | m3 |
| 7 | haut du cerne → bord haut de l'enseigne | 8,5 | 7,9 | −0,56 | m1 |
| 8 | haut du cerne → filet d'or de l'enseigne | 52,8 | 52,6 | −0,14 | m1 |
| 9 | haut du cerne → haut des compteurs | 63,1 | 63,2 | +0,14 | m1 |
| 10 | haut du cerne → haut de `.elast` | 103,6 | 104,2 | +0,56 | m1 |
| 11 | hauteur de l'enseigne (bord → filet) | 44,3 | 44,7 | +0,42 | m1 |
| 12 | hauteur de la rangée de compteurs | 30,8 | 31,1 | +0,28 | m1 |
| 13 | hauteur du CTA | 25,6 | **25,6** | **+0,00** | m1 |
| 14 | largeur d'encre du titre « La filière » (suivi `.2em`) | 415 px | 414 px | **−0,9 %** | m4 |
| 15 | largeur d'encre de « Injecter, puis accrocher une étape » | 896 px | 898 px | **−0,4 %** | m4 |
| 16 | largeur d'encre du libellé « ÉTAPES » (suivi `.16em`) | 95 px | 96 px | **+0,4 %** | m4 |
| 17 | largeur d'encre du « 00 » (suivi `.06em`) | 69 px | 69 px | **−0,7 %** | m4 |
| 18 | largeur d'encre de l'italique « Votre planque est prête. » | 349 px | 345 px | −1,8 % *(mais cf. `F11`)* | m4 |
| 19 | hauteur de capitale : titre / titre `.pann` / sous-titre / rubrique | 13,9 / 13,6 / 5,0 / 6,4 | idem | **0 px** | m4 |
| 20 | contrastes WCAG titre / sous-titre / libellé / italique | 11,92 / 8,45 / 6,43 / 4,99 | 12,01 / 8,52 / 6,43 / 5,05 | ≤ 0,09 | m3 |
| 21 | largeur du cerne, 2400 contre 1920 | — | 290,0 / **290,0** | **0** | m6 |
| 22 | marges gauche/droite du cerne, aux deux résolutions | 5,0 | **5,0 / 5,0** | **0** | m6 |

Contrôles de l'instrument lui-même :
- **positif** — hauteur du cerne de la référence : attendue 451,0 px CSS (`.bln6 height:462px`
  − 2×`inset:5px` − 1 px de bordure), mesurée **451,1** (écart 0,11) ; cadres 137 et 140 donnent la
  même à 0,00 px près ;
- **positif** — l'espace du pied **sans** note (cadre 140, dernier bloc = le CTA) : attendu
  **9,00** px CSS par la CSS (`.pied padding-bottom:14` − `.cerne inset:5`), mesuré **8,89** ;
- **négatif** — le même espace **avec** la note intercalée (capture) : **21,67** px CSS ⇒
  l'instrument discrimine ;
- **négatif** — `.elast` contre `.pann` dans la même image : (13,15,16) contre (14,21,30) ⇒
  l'instrument ne confond pas deux aplats voisins ;
- **négatif** — hauteur du cerne 1920 (341,4 px CSS) contre 2400 (446,7) ⇒ l'instrument voit bien
  le panneau s'étirer ;
- **négatif** — sans la correction du repère en X, les 6 bords des compteurs dérivent
  **linéairement de −4 à +3 px** ; avec elle, résiduel ≤ 0,7 px ⇒ la correction mesure quelque chose.

---

## 0. L'écran, tel que la maquette le dit (sur le cadre 140 SEUL)

**But.** Un joueur vient ici voir **où en est sa filière de blanchiment** et y faire passer
l'argent de la planque. Au cadre 140, il n'a **aucune** filière : l'écran doit donc d'abord lui
dire « il n'y a rien », puis lui dire **par où commencer**, puis lui offrir le geste.

**Ordre de lecture.** (1) **« La filière »** — 13,9 px CSS de capitale, or `#f2c96b`, centré sur une
plaque bordée d'un filet d'or de 2 px : de loin la plus grosse tache claire du haut. (2) la
**rangée de trois compteurs** — `00 / 00 / 00` en cyan `#7fd4d9` lumineux sur fond quasi noir : le
cyan est la seule couleur froide saturée de l'écran, l'œil y tombe juste après le titre. (3) la
**grande boîte vide** au centre, où deux lignes d'italique serif gris disent l'état. (4) le
**socle** — rubrique suivie, titre serif, petit texte — puis (5) le **bouton** d'or au pied.
Hiérarchie : nom de l'écran → chiffres → vide → quoi faire → geste.

**Zones.** chrome haut (argent / cadran de chaleur / jour) · cerne doré qui enferme tout le
panneau · enseigne · rangée de compteurs · zone élastique de la chaîne (ici vide, avec sa phrase) ·
plaque « par où ça commence » · pied (CTA).

**Traits d'identité.** (a) le **cerne doré continu** à 5 px CSS du bord, qui fait de l'écran une
plaque gravée dans le noir ; (b) les **micro-capitales très suivies** (`.34em` au sous-titre,
`.19em` à la rubrique) — l'écran parle en lettres espacées ; (c) le **cyan luminescent** des
compteurs, unique sur l'écran ; (d) la **grande boîte noire presque vide**, sujet même de cet
état ; (e) le **rythme à 9 px CSS** entre tous les blocs — un seul intervalle, répété.

---

## 4. Lecture globale — l'écran en jeu se lit-il comme la maquette ?

Oui, et de près. Le but est immédiat, l'ordre de lecture est **identique** (titre or → trois
compteurs cyan → grande boîte vide et sa phrase → socle → bouton d'or), les cinq zones sont toutes
là, à la bonne place et à la bonne taille : les quatre premières frontières verticales tombent à
**moins de 0,6 px CSS** de la maquette, les six bords des compteurs à **0,2 px CSS**, le CTA à
**0,00**. Les deux jetons qui portent l'identité — l'or `#b08d3e` et le cyan `#7fd4d9` — sortent
**exacts au bit près**, et le fond du panneau à 3/255. Les contrastes sont conservés à 0,09 près et
tous au-dessus de 4,5:1. À 1920 rien ne se casse : le panneau garde la même largeur, la boîte
élastique absorbe seule les 114 px CSS manquants, la phrase y reste centrée à 1 px près, rien n'est
coupé, le dock reste à 163 px.

Ce qui a bougé, par impact perçu. **(1)** Le cerne ne se détache plus sur du bleu nuit mais sur un
**liseré brun clair de 5 px CSS** : à distances appariées au bord du cerne, la lueur extérieure est
rendue **2,2 à 4,0× trop forte** et, surtout, **elle ne décroît plus** — le panneau a l'air posé sur
un halo au lieu d'être gravé dans le noir ; c'est le trait d'identité (a) qui s'émousse. **(2)** La
rubrique « PAR OÙ ÇA COMMENCE » a **perdu tout son suivi** : son écart entre lettres tombe à
3,71 px, c'est-à-dire **dans la plage des textes non suivis du même écran** (4,93 px pour le titre
du socle) — la micro-capitale gravée est devenue un libellé ordinaire, et le trait (b) s'affaiblit.
**(3)** Le chrome partagé porte une **trace grise de 18 × 4,7 px CSS posée sur la valeur ARGENT**,
un **filet d'or plein cadre** sous la barre, et un **pivot d'aiguille qui chevauche le mot d'état**
(dégagement +3,61 px CSS dans la maquette, **−1,39** dans le jeu) — trois objets absents de la
`.barre`, et mesurés **identiques au pixel** sur deux autres écrans du même lot.

Rien de tout cela ne change ce que le joueur comprend ni l'ordre dans lequel il le lit : **aucun
BLOQUANT**.

---

## 3. Écarts

Format imposé par `dossier.md` §Format du RAPPORT. `critère` : `NOUVEAU` = non listé comme assumé.
`A/B` = ce qu'un joueur perçoit ; `C` = pixel ou nuance (ruling user 07/10). Les identifiants sont
neutres (`F…` pour les écarts, `S…` pour les assumés) afin de ne pas entrer en collision avec les
lettres de classe.

| id | gravité | A/B/C | critère | écart | mesure | ce que je n'ai pas pu vérifier |
|---|---|---|---|---|---|---|
| `F1` | MAJEUR | **B** | NOUVEAU | **lueur extérieure du cerne 2,2 à 4,0× trop forte, et sans décroissance** : la bande de 5 px CSS entre le bord du panneau et le cerne passe du bleu nuit au brun clair, sur tout le pourtour | profil **indexé par la distance au cerne** (les deux images n'ont pas la même origine en X), témoin « sans lueur » pris 5 px CSS **dedans** le cerne, les deux côtés. Amplitude à 1 / 2 / 3 / 4 px CSS — gauche : REF Δ(10,7) (8,6) (6,4) (6,4) ; CAP Δ(24,18) (23,17) (22,16) (20,15) ⇒ **rapports 2,4 · 2,9 · 3,7 · 3,3** (R) et **2,6 · 2,8 · 4,0 · 3,8** (V) ; droite : **2,4 · 2,3 · 3,1 · 3,3** et **2,4 · 2,2 · 2,8 · 3,8**. Le canal bleu est écarté (REF < 3/255 : dénominateur non significatif). Famille de teinte `b−r` : **+4 → −6**. Le fond **dans** le cerne est ÉGAL (≤ 3/255, 4 points) ⇒ c'est l'effet, pas le fond. `m3` | la cause exacte : amplitude du `box-shadow 0 0 12px #b08d3e26`, ou **espace de mélange** (maquette en sRGB, client en linéaire). Le profil plat de la capture penche pour une lueur de rayon/opacité différents plutôt que pour le seul mélange. *Trancherait* : rendre le même voile sur deux fonds de luminance franchement différentes |
| `F2` | MAJEUR | **B** | NOUVEAU | **suivi (letter-spacing) entièrement perdu** sur la rubrique « PAR OÙ ÇA COMMENCE » (`.19em`) | largeur d'encre 323 → **259 px (−20,3 %** après correction du repère) ; **la tache d'encre moyenne est la même** (14,20 → 13,80) et l'écart entre taches tombe de 7,86 à **3,71 px**, soit **−1,15 px CSS** = la totalité du `.19em` (1,064 px CSS). Hauteur de capitale identique (6,4 px CSS, Δ 0). **Critère de séparation d'avec `F7`** : 3,71 px est la plage des textes SANS suivi de cet écran (titre du socle 4,93 ; italique 2,88) ⇒ le registre typographique a changé. `m4` | — |
| `F3` | MAJEUR | **B** | NOUVEAU | *(chrome partagé)* **trace grise en trop posée sur la valeur ARGENT** : un trait qui entre par le bord gauche et se recourbe sur le premier chiffre | bbox x 12..76, y 56..72 = **18,1 × 4,7 px CSS**, couleur (69, 71, 72). Témoin : encre dans x 12..41 / y 40..114 — **REF 1 px** (le bord arrondi du `.tel`) contre **88 px** dans les deux captures. **Chrome partagé MESURÉ** : bbox identique au pixel sur `E03` et `E12` du même lot. `m5` | ce que cet objet est censé être (aucun homologue dans `.barre`, qui n'a que `.aile`, `.mano`, `.aile.droite`) |
| `F4` | MAJEUR | **B** | NOUVEAU | *(chrome partagé)* **filet d'or horizontal plein cadre sous la barre**, absent de la maquette | y = 141 : **744 px d'or, x 93..986** dans les deux captures ; **21 px** dans la référence (et ce sont les deux flancs de l'anneau du cadran, pas un filet). Identique au pixel sur `E03` et `E12`. `m5` | s'il a été ratifié sur un autre écran : le chrome ne m'appartient pas |
| `F5` | MAJEUR | **B** | NOUVEAU | *(chrome partagé)* **le pivot de l'aiguille chevauche le mot d'état** du cadran | pivot or y 115..126 / haut du mot y 139 ⇒ dégagement **+13 px = +3,61 px CSS** dans la maquette ; pivot y 118..129 / mot y 124 ⇒ **−5 px = −1,39 px CSS** dans les deux captures, et à l'identique sur `E03` et `E12`. `m5` | la part due à l'état servi (« Tiède » contre « Froid ») : les deux mots commencent par une capitale serif de même corps et le haut de capitale ne dépend pas de l'accent — mais je n'ai pas de rendu de la maquette avec « Froid » |
| `F6` | MAJEUR | **B** | HORS RÉFÉRENCE | *(chrome partagé)* **les 4 médaillons du dock sont vides** — aucun glyphe | pour chacun (x ≈ 257 / 445 / 632 / 820, y 2185..2290) : **0 pixel** au-dessus du fond médian + 25. `m7` | **le cadre 140 ne dessine aucun dock** : je n'ai pas d'homologue. Ce n'est donc pas un écart à ㊵ mais une observation à router vers le propriétaire du dock. *Trancherait* : le cadre de la maquette qui porte le dock |
| `F7` | MINEUR | **C** | NOUVEAU | **suivi du sous-titre « VOUS N'EN AVEZ PAS ENCORE » rendu à ~55 %** (`.34em`) | largeur 575 → **491 px (−15,2 %)** ; tache d'encre 15,19 → 14,81 ; écart entre taches 12,80 → **9,00 px** = **−1,06 px CSS** sur 2,18 attendus. Hauteur de capitale identique (5,0 px CSS). **C et non B** : 9,00 px reste le double de la plage non suivie (≤ 4,93) ⇒ la ligne se lit encore comme des capitales espacées. `m4` | — *(même cause que `F2`, cf. note sous la table)* |
| `F8` | MINEUR | **C** | NOUVEAU | **l'espace du pied est 1,11 px CSS plus serré** que chez son homologue à note | note (bas d'encre) → bas du cerne : **REF137 10,28** px CSS, **CAP 9,17** aux deux résolutions. CTA → cerne : **REF137 23,06**, **CAP 21,67**. La valeur **structurelle** visée (9 px CSS) est donc tenue **à ~1 px près** ; contrôle positif sur le cadre 140, pied sans note : 8,89. `m2` | le bas de la **boîte de ligne** de la note : je mesure l'encre, et la boîte descend ~1,3 px CSS plus bas. *Trancherait* : le rect du composant |
| `F9` | MINEUR | **C** | NOUVEAU | **halo du « 00 » un peu plus haut** : la bande d'encre du chiffre fait 3 px de plus | 39 → **42 px** (10,8 → 11,7 px CSS, +7,7 %) alors que la **largeur** est identique (−0,7 %) et la couleur exacte ⇒ c'est l'étendue du `text-shadow 0 0 8px #7fd4d999`, pas la chasse. `m4` | — |
| `F10` | MINEUR | **C** | NOUVEAU | **voile rentrant des fenêtres de compteur : amplitude égale, mais en paliers nets** au lieu d'une rampe | amplitude bord→centre : REF **−2,3** de luminance, CAP **−4,3** ; profils X et Y complets **≤ 5/255 par canal**. Le profil vertical de la capture descend par **deux marches** (vert 24 → 19 → 13) là où la référence fait une rampe continue. ⚠️ à ×3 cela ressemble à une plaque arrondie posée dans la fenêtre : la mesure dit que l'amplitude, elle, est la bonne. `m3` | — |
| `F11` | MINEUR | **C** | NOUVEAU | **l'italique de l'état vide est plus grasse** | à **largeur** (−1,8 %) et **hauteur de capitale** (+1 px) quasi égales, l'aire d'encre passe de 2 330 à **2 878 px (+23,5 %)**, et le nombre de taches d'encre séparées tombe de **17 à 9** : les glyphes se touchent. Tous les autres textes du panneau vont dans l'autre sens (−2 à −6 %) ⇒ écart **sélectif**, propre à ce composant. `m4` | si c'est une **graisse** différente, une autre coupe, ou une dilatation de rastérisation. Ce n'est pas une différence de FAMILLE (le dessin des glyphes est le même) ⇒ je ne le classe pas en arbitrage. *Trancherait* : la fonte et le style réellement montés sur ce label |
| `F12` | MINEUR | **C** | NOUVEAU | *(chrome partagé)* **cadran 5,2 % plus petit** | diamètre de l'anneau d'or : **194 → 184 px** = 53,9 → **51,1 px CSS**. `m5` | — |
| `F13` | MINEUR | **C** | NOUVEAU | *(chrome partagé)* **libellé « ARGENT » plus petit et non suivi** | largeur 142 → **107 px (−25,2 %)** ; écart entre lettres **−1,33 px CSS** ; hauteur de capitale 5,8 → **5,3 px CSS (−9,5 %)**. « CHALEUR » : −4,6 % de largeur, −0,59 px CSS d'écart. `m4` | — *(même famille que `F2`/`F7`)* |
| `F14` | MINEUR | **C** | NOUVEAU | *(chrome partagé)* **losange d'or sous le cadran**, absent de `.mano` | bbox x 531..548, y 215..231 = **5,0 × 4,7 px CSS**, identique au pixel sur les deux résolutions et sur `E03`/`E12`. Dans la référence, l'or de cette fenêtre (x 505..574, y 205..218) est **l'arc bas de l'anneau**, pas un losange. `m5` | s'il a été ratifié ailleurs |
| `S1` | ASSUMÉ | — | listé | **« à l'arrivée » en or absent** (texte à servir par le back) ⇒ `.pann` perd une ligne de petit texte | `.pann` : **75,0 → 66,2 px CSS (−8,75)** = exactement une ligne de `6.6px/1.4` (9,24 px CSS) ; 3 lignes d'encre dans la référence, **2** dans la capture. **Rendu proprement** : pas de trou de double espace avant le « ; » — les 5 plus grands intervalles de la ligne valent 10 à 12 px, soit l'espace-mot ordinaire. `m1`, `m7` | — |
| `S2` | ASSUMÉ | — | listé | **« BLANCHIR » au lieu de « INJECTER »** (mot ratifié) | **Rendu proprement** : CTA de hauteur **identique** à la maquette (25,6 px CSS, Δ 0,00), mot centré, bordure et fond aux jetons exacts | — |
| `S3` | ASSUMÉ | — | listé `dossier.md:84` (Q2) | **la note « l'argent passe de la planque à la filière » au pied**, que le cadre 140 ne porte pas (le cadre 137, lui, porte sa `.note6`) | **Rendu proprement** : encre **(138, 151, 156)** — identique à la `.note6` de la maquette ; **centrée** (centre d'encre 540,5 pour un écran centré en 540,0) ; contraste **5,87:1** à 2400 et **5,97:1** à 1920, ≥ 4,5:1. `m2` | ⚠️ cet écart n'est **pas** dans la liste que m'a donnée l'orchestrateur ; je le classe ASSUMÉ sur la seule foi de `dossier.md:84` (« Le libellé reste BLANCHIR … et sa note “l'argent passe de la planque à la filière” »), qui ratifie la note avec le mot. **Si cette ligne ne couvre pas l'état « planque donnée, chaîne vide », la note devient EN TROP** et le compte B passe à 7 |
| `S4` | ASSUMÉ | — | listé | **décor de scène** (le 07/10 : aplat au lieu de l'art peint) | **levé** : la bande de décor a une structure interne comparable — contraste interne p95−p5 **11,7 (réf) contre 8,3 (jeu)**, moyenne RGB (8,1 / 12,0 / 17,7) contre (4,8 / 8,2 / 15,3). Ce n'est plus un aplat. `m7` | la fidélité de l'art lui-même (hors panneau, non jugé ici) |

**Note de cause commune** — `F2`, `F7` et `F13` sont **un seul défaut**, pas trois : le suivi des
micro-capitales. Et il est **sélectif**, ce qui désigne un conteneur (ou un composant) différent,
pas un réglage global : `.16em` sur « ÉTAPES » est **honoré** (+0,11 px CSS), `.2em` sur « La
filière » est **honoré** (+0,25), `.06em` sur « 00 » est **honoré** (+0,28), et les textes sans
suivi le sont aussi (±0,11) ; seuls le sous-titre (−1,06), la rubrique (−1,15) et les libellés du
chrome (−1,33 / −0,59) perdent le leur. C'est une information pour qui corrigera.

---

## 5. Autres résolutions

**1080×1920 — tient.** Aucun écart propre à cette résolution.

- largeur du cerne **identique** à 2400 : 1044 px = 290,0 px CSS = 96,67 % de l'écran ; marges
  gauche et droite 18 px (5,0 px CSS) des deux côtés et aux deux résolutions ;
- les six bords verticaux des compteurs tombent aux **mêmes x** (46 / 358 / 383 / 694 / 719 / 1030) ;
- **reflux conforme** : tout le reflux est absorbé par le bloc élastique, comme le veut
  `.elast{flex:1}` — offsets depuis le haut du cerne jusqu'à `.elast` à **≤ 0,42 px CSS** de la
  référence, puis `.elast` perd **114,0 px CSS** ; aucun bloc fixe n'est comprimé ;
- la phrase de l'état vide reste **centrée dans sa boîte** : marges haute/basse 152 et 151 px
  (341 et 340 à 2400), 2 lignes d'encre comme la maquette, mêmes x (317..756) ;
- l'espace du pied est **le même au pixel près** : note → cerne 33 px = **9,17 px CSS** ;
- rien n'est coupé : dernière et avant-dernière ligne de l'image à **0 pixel clair** ;
- le dock ne mord pas : **163 px** entre le bas du cerne et sa première encre, aux deux résolutions ;
- les écarts `F3` à `F6` et `F14` du chrome sont **identiques au pixel** aux deux résolutions ⇒ ils
  ne dépendent pas de la hauteur.

---

## 6. Ce que je n'ai pas pu vérifier

1. **L'animation.** Le dossier (`dossier.md:76`) exige « AUCUNE animation sur un nouvel écran,
   ruling user 2026-08-27 » ; **le mandat du juge dit expressément que ce ruling a été renversé le
   soir même** et qu'un pixel qui bouge ne se classe pas en écart. Je m'en tiens au mandat et
   **je ne classe rien ici**. Ce que je ne peux pas trancher : le dossier demande deux captures du
   même état à T et T+1 s ; je n'en ai **qu'une par résolution**. Je note seulement que le bloc
   `<style>` de la série 6 de la maquette **ne déclare aucune `@keyframes` ni aucune `animation`**
   (0 et 0 dans ce bloc, alors que la page en compte **292** ailleurs) : la maquette de cet écran
   est figée par construction, et non par un `animation-delay` négatif de capture.
   *Trancherait* : une seconde capture du même état, prise 1 s plus tard.
2. **L'état nominal (filière montée, cadre 137).** Non capturé. Tout ce qui ne vit que là — la
   chaîne d'étapes, les cuves, les liens, le libellé du 2ᵉ compteur (« PROPRES » / « N/M PROPRE AU
   BOUT », B1 du 07/10), la bande d'alerte — n'est **pas jugé**. *Trancherait* : une planche du
   harnais sur un compte avec au moins une étape injectée.
3. **La ligne `dossier.md:84` et la note du pied** (voir `S3`). Je classe ASSUMÉ une note que
   l'orchestrateur ne m'a pas listée ; c'est la seule décision de classement que je prends sur une
   lecture de texte et non sur une mesure. *Trancherait* : un oui de f2 sur « la note accompagne
   BLANCHIR **aussi** quand la chaîne est vide ».
4. **Le chrome partagé** (`F3`-`F6`, `F12`-`F14`). Qu'il soit partagé est **mesuré** (bboxes
   identiques au pixel sur `E03` et `E12` du même lot) ; ce que je ne sais pas, c'est s'il a été
   ratifié ailleurs, ni ce que la trace grise de `F3` est censée être. *Trancherait* : le registre
   des arbitrages de chrome, ou le cadre de la maquette qui dessine le dock.
5. **La cause de `F1`** (amplitude de la lueur contre espace de mélange). L'image seule ne les
   sépare pas. *Trancherait* : rendre le même voile sur deux fonds de luminance franchement
   différentes — un modèle faux tombe juste là où l'encre et le fond se confondent.
6. **La graisse de l'italique** (`F11`) : l'image dit « plus d'encre à même dessin », pas quelle
   coupe est montée.
7. **Le bas de la boîte de ligne de la note** (`F8`) : je mesure l'encre, pas le rect.
8. **La valeur servie** (10 000 €, Jour 1, Froid) contre celle de la maquette (24 850 €, Jour 12,
   Tiède) : c'est de l'**état**, pas un écart. Je ne l'ai pas comparé — et je ne le pouvais pas.
9. **Hygiène du dossier (vérifiée, pas supposée).** Aucun identifiant de compte, aucun jeton,
   aucune adresse dans les captures jugées ni ici. Les scripts ont été **repris** après une
   première rédaction pour que ni eux ni leurs sorties ne portent de chemin absolu : ils résolvent
   les captures depuis `__file__` et `ouvrir()` n'imprime que le **nom de fichier**. Vérification :
   `grep -rc "<nom de compte>\|<id de session>" *.py *.out` → **0 partout** (26 et 8 occurrences
   avant la reprise).

---

## Annexes

### 1. Inventaire de la référence (cadre 140, 1080×2102) — couche globale

Panneau de 288 px CSS de large (sur un écran rendu de 298) sur 452 de haut, enfermé dans un cerne
or `#b08d3e` de 1 px à 5 px du bord. Fond : dégradé `178deg #111823 → #0b1016 → #0d0f10` plus deux
voiles radiaux (or 15 % en haut, cyan 7 % en bas). Six parties empilées par un
`flex-direction:column`, séparées par **un seul intervalle de 9 px CSS**, marges latérales 13 px CSS :

| id | catégorie | bbox (px CSS depuis le haut du cerne) | remplissage | texte |
|---|---|---|---|---|
| `P.cerne` | cadre | 0 → 451,1 | — | bord 1 px `#b08d3e`, lueur extérieure 12 px `#b08d3e26` |
| `P.enseigne` | plaque | 8,5 → 52,8 | `#0b111b→#0d131e` | « La filière » 13,9 CSS de capitale, or `#f2c96b`, suivi `.2em` ; sous-titre 5,0 CSS, `#b9ad92`, suivi `.34em` ; filet bas 2 px or |
| `P.compteurs` | rangée | 63,1 → 93,9 | 3 fenêtres `#0a0e16`, bord `#2a3648`, voile rentrant cyan | « 00 » 10,8 CSS `#7fd4d9` + halo ; libellé 5,3 CSS `#8a979c` suivi `.16em` |
| `P.elast` | boîte | 103,6 → 321,9 (218,3 de haut) | `#0d0f10`, voile rentrant noir 22 px | 2 lignes d'italique serif 8,1 CSS, `#7a838d`, centrées |
| `P.pann` | plaque | 331,9 → 406,9 (75,0 de haut) | `#111823` | rubrique 6,4 CSS suivie `.19em` ; titre serif 13,6 CSS ; 3 lignes de petit texte `6.6/1.4` dont un segment or |
| `P.cta` | bouton | 416,7 → 442,2 (25,6 de haut) | `#16191b`, bord 1 px or | « INJECTER » or, suivi `.11em` |
| `P.pied` | — | 442,2 → 451,1 | — | **9,0 px CSS** de garde sous le dernier bloc |

### 2. Inventaire de la capture (1080×2400) — ce qui diffère de l'inventaire ci-dessus

Toutes les fiches ci-dessus se retrouvent, aux mêmes offsets à ≤ 0,6 px CSS près, avec les mêmes
remplissages (≤ 4/255) et les mêmes jetons (or et cyan exacts). Différences de fiche :
- `P.cerne` — **lueur extérieure 2,2 à 4,0× plus forte, chaude, et sans décroissance** (`F1`) ;
- `P.enseigne` — sous-titre **−15,2 %** de largeur à hauteur de capitale égale (`F7`) ;
- `P.compteurs` — voile en paliers nets (`F10`), halo du chiffre 3 px plus haut (`F9`) ;
- `P.elast` — italique **+23,5 % d'encre** à largeur égale (`F11`) ;
- `P.pann` — **66,2** au lieu de 75,0 px CSS (une ligne de moins, `S1`) ; rubrique **−20,3 %** (`F2`) ;
- `P.cta` — mot « BLANCHIR » (`S2`), boîte identique au centième ;
- `P.pied` — **une partie en plus** : la note `.note6` (`S3`), d'où 21,67 px CSS de CTA à cerne ;
- **en trop, hors panneau** : trace grise (`F3`), filet d'or (`F4`), losange (`F14`), dock à 4
  médaillons vides (`F6`).

### 3. Correspondance des repères (toute mesure du §3 la cite)

- **Échelle** : 300 px CSS = 1080 px d'image, **×3,6**, des deux côtés (`dossier.md` §Échelle).
  Ce rapport de 1,000 est **NORMAL** ; il ne couvre **pas** les rapports internes, qui restent des
  défauts réels après normalisation.
- **X n'est PAS l'identité — c'est mesuré, pas déduit.** Le `.tel` de la maquette porte
  `border:1px solid #3a4356` : l'écran **rendu** occupe x 3,6 à 1076,4, soit **298 px CSS**, quand
  la capture Unity en occupe **300** (x 0 à 1080). D'où
  **x_capture = (x_référence − 3,6) × 300/298**, soit ×1,00671.
  *Confirmation sur 6 repères indépendants* : les bords des compteurs de la référence
  (50 / 359 / 384 / 693 / 718 / 1027) se projettent en 46,7 / 357,8 / 383,0 / 694,0 / 719,2 / 1030,3
  contre 46 / 358 / 383 / 694 / 719 / 1030 mesurés ⇒ **résiduel ≤ 0,7 px (0,20 px CSS)**, là où la
  comparaison brute dérive linéairement de −4 à +3 px. Toutes les largeurs du §3 et du contrôle
  positif passent par cette correction ; `F1`, dont les échantillons sont à 5 px du bord, est
  mesuré **à distances appariées au cerne**, pas à x égal.
- **Ancre Y** : **deux** ancres, pas une — haut du cerne (**REF 453,0 · CAP2400 523,5 ·
  CAP1920 422,5**) et bas du cerne (**2077,0 · 2131,5 · 1651,5**). Le §3 mesure **depuis le haut du
  cerne** pour les blocs fixes du haut et **depuis le bas du cerne** pour le pied. Je ne compare
  **pas** les blocs fixes « en % de la hauteur » : la référence est un gabarit de 2102 px pour
  2400/1920 et cela fabriquerait des écarts qui n'existent pas. C'est `.elast` (`flex:1`) qui
  absorbe la différence, et c'est mesuré comme tel.
- **Offset de travail** CAP2400 − REF140 en Y, pour les blocs qui précèdent `.elast` : **+70,5 px**.

### 4. Scripts — `mesures/*.py`, sorties collées dans `mesures/m*.out`

| script | ce qu'il mesure | sortie |
|---|---|---|
| `outils.py` | boîte à outils PIL partagée : détecteurs or/crème, bandes d'encre, médianes, contraste WCAG, **la transformation en X** et la résolution des chemins depuis `__file__` | — |
| `m1_reperes_et_rythme.py` | échelle, ancres, rythme vertical des 10 frontières, hauteurs de blocs | `m1.out` |
| `m2_pied.py` | **la mesure demandée** : dernier bloc du pied → bas du cerne, sur 4 images | `m2.out` |
| `m3_couleurs_et_effets.py` | aplats et jetons, fond du panneau en 4 points, voile des compteurs, **lueur extérieure à distances appariées**, contrastes, largeur du cerne | `m3.out` |
| `m4_textes_et_suivi.py` | hauteurs de capitale, largeurs corrigées, tache contre écart (le suivi), **aire d'encre** (la graisse) | `m4.out` |
| `m5_chrome.py` | trace grise, filet d'or, losange, cadran, pivot contre mot d'état, dock, **et le même relevé sur `E03` et `E12`** | `m5.out` |
| `m6_1920_confinement.py` | confinement, proportions et découpe à 1080×1920 | `m6.out` |
| `m7_divers.py` | **contrôle du repère en X**, espace avant le « ; », médaillons du dock, bande de décor | `m7.out` |

Chaque script **imprime la taille des images qu'il ouvre**, porte au moins un contrôle positif et,
quand l'enjeu le méritait, un contrôle négatif. Aucun chiffre de ce rapport n'est estimé à l'œil.
Aucune image n'est stockée ici ; les deux références se régénèrent dans un dossier temporaire, que
les scripts prennent en `argv` ou dans `JV_REFS` :

    python3 <R>/Tools/rendre-tel.py <atelier>/ecrans-brennar-6.html 140 <tmp>/ref-140-1080.png 3.6
    python3 <R>/Tools/rendre-tel.py <atelier>/ecrans-brennar-6.html 137 <tmp>/ref-137-1080.png 3.6
    JV_REFS=<tmp> python3 mesures/m1_reperes_et_rythme.py      # idem m2 … m7
