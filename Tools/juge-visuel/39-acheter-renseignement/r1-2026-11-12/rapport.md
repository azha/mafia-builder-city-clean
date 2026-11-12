# Juge visuel ⊥ — ㊴ « Le dossier » / acheter du renseignement — r1 — 2026-11-12

Juge à contexte vierge. Je n'ai ouvert ni `Assets/Scripts`, ni les notes d'implémentation, ni aucun
rapport de juge antérieur. Référence = les 4 images `reference/cadre-17{3,4,5,6}.png`.

## Verdict : **NON APPROUVÉ**

Le geste lui-même est juste — bouton, état éteint, mot après l'achat, prix, couleurs du refus sont au
token près — mais à **1080×1920** (résolution d'art natif) la 4ᵉ ligne d'acteur, celle qui porte la
lecture « ici le geste n'est pas offert », est **coupée par le viewport dans les 4 états** (15 à 68 %
visibles), et le panneau de refus de E14d est **à moitié vide**.

---

## Contrôle positif — ce que l'instrument trouve ÉGAL

Échelle posée par `dossier.md` et vérifiée par `m02` ; 1 px CSS = 3,6 px image **des deux côtés**.

| # | grandeur | référence | capture | écart | script |
|---|---|---|---|---|---|
| 1 | largeur du cadre or du panneau | 1038 px img (x=21..1058) | 1044 px img (x=18..1061) | +6 px img = +1,7 px CSS (**+0,6 %**) | m02 |
| 2 | bord du bouton allumé | (176, 141, 62) | (176, 141, 61) | Δ1/255 | m11 |
| 3 | libellé du bouton | (242, 201, 107) | (242, 201, 106) | Δ1/255 | m11 |
| 4 | hauteur de capitale du libellé | 16 px img = 4,4 px CSS | 15–16 px img = 4,2–4,4 | ≤ 1 px img | m11 |
| 5 | bouton **éteint** — trait | (42, 54, 72) | (42, 53, 73) | Δ≤1/255 | m11 |
| 6 | bouton **éteint** — libellé | (122, 131, 141) | (122, 131, 141) | **exact** | m11 |
| 7 | « IL TIENT » | (125, 179, 106) | (125, 179, 106) | **exact** | m12 |
| 8 | « IL A PEUR » | (255, 158, 61) | (255, 158, 61) | **exact** | m12 |
| 9 | « INJOIGNABLE » | (138, 151, 156) | (138, 151, 156) | **exact** | m12 |
| 10 | « ON LE REGARDE » (couleur) | (242, 201, 107) | (242, 201, 106) | Δ1/255 | m12 |
| 11 | refus « pas assez d'argent » — rouge | (255, 90, 77) | (255, 90, 77) | **exact** | m13 |
| 12 | refus « rien à révéler » — orange | (255, 158, 61) | (255, 158, 61) | **exact** | m13 |
| 13 | sourcil « ACHETER DU RENSEIGNEMENT » | (138, 151, 156), cap 16 px img | (138, 151, 156), cap 16 px img | **exact** | m13 |
| 14 | montant « 8 000 € » du pied | (242, 201, 107), contraste 10,99:1 | (239, 199, 105), contraste 11,40:1 | Δ≤3/255 — **or confirmé** (r>g>b) | m14, m15 |
| 15 | texte gris du pied | (138, 151, 156), contraste **5,92:1** | (138, 151, 156), contraste **6,01:1** | **exact** — doctrine ≥ 4,5:1 tenue | m15 |
| 16 | nombre de lignes du pied | 1 (173/175/176) · **2** (174) | 1 (E14a/c/d) · **2** (E14b) | identique, état par état | m13 |
| 17 | rangée achetée : plus de bouton | aucun trait de bouton (cadre-174 r1) | aucun trait de bouton (E14b r1) | identique | m11 |
| 18 | rangée « PARTI » : jamais de bouton | 0 px or, 4 cadres | 0 px or, 4 captures | identique | m10, m11 |
| 19 | rangée 2 éteinte seulement en E14d | allumée 173/174/175, éteinte 176 | allumée a/b/c, éteinte d | identique | m11 |
| 20 | bord droit de la rangée | x=997 → mappé 1000 | x=1004 | +1,1 px CSS | m09 |
| 21 | marge bouton → bord de rangée | 31 px img = 8,6 px CSS | 29 px img = 8,1 px CSS | −0,5 px CSS | m09 + m11 |
| 22 | gouttière (contenu dans le rect or) | — | **0 ligne de débordement** sur 6 captures | conforme | m17 |
| 23 | garde anti-vide | — | 77,3 – 90,2 % de pixels non noirs | ≥ 5 % tenu | m01 |
| 24 | palette dominante | bleus nuit (11,14,18) / (17,24,35) | bleus nuit (13,22,34) / (15,20,27) | **même famille** | m16 |

---

## 0. L'écran, tel que la maquette le dit

**But** — Le joueur vient voir *qui parle et qui a peur*, et **acheter un renseignement** sur l'un des
acteurs qui le connaissent. C'est un écran de décision d'achat répétée : une liste de gens, un prix
unique affiché une fois, et un geste par ligne.

**Ordre de lecture** — (1) le titre or **Le dossier**, seul texte sérif de grande taille, posé sur une
plaque à filet or ; (2) la rangée des **trois compteurs** (04 / 01 / 01), chiffres cyan et or de forte
capitale ; (3) la **liste d'acteurs**, où l'œil tombe d'abord sur les trois pavés or
« RENSEIGNEMENT » alignés en colonne droite — ce sont les seuls aplats encadrés de la liste ; (4) le
**pied** qui dit le prix, discret, gris avec le montant en or.

**Zones** — chrome HUD (argent / chaleur / jour) hors panneau · plaque de titre · bandeau de trois
compteurs · **boîte-liste** (4 rangées + une large réserve vide) · **panneau du bas** qui change de
rôle selon l'état (encart « ceux qui ne sont pas sur la liste », ou **panneau de refus**) · pied de prix.

**Traits d'identité** (ce qui fait *cet* écran) — ① la colonne droite de boutons or, verticalement
alignés et de même gabarit ; ② la 4ᵉ rangée **en pointillés, sans bouton, avec PARTI en rouge** : le
seul endroit où le geste est visiblement refusé par nature ; ③ la boîte-liste **largement plus haute
que ses 4 rangées** — la réserve vide fait partie du calme de l'écran ; ④ le panneau du bas qui
**épouse son texte** (sourcil gris + une phrase sérif colorée) ; ⑤ le prix au pied, gris-or, hors
panneau de contenu.

C'est ③ et ② qui décident la gravité de l'écart de tête : la réserve vide de la maquette existe
justement pour que la rangée « PARTI » soit posée au calme, entière, lisible d'un coup d'œil.

---

## 4. Lecture globale — l'écran en jeu se lit-il comme la maquette ?

Oui pour le geste, non pour la liste. Le but reste évident, l'ordre de lecture est préservé (titre →
compteurs → colonne de boutons or → pied), la palette reste la même famille de bleus nuit (m16) et
la densité d'encre ne bouge guère (8,4 % réf / 10,2 % jeu sur le panneau). **Les trois boutons or
sont là, alignés, du bon or, avec le bon libellé ; le bouton éteint de E14d est éteint au pixel près ;
le mot « ON LE REGARDE » remplace bien le bouton après l'achat, au même bord droit ; le pied passe
bien de une à deux lignes.** Sur le cœur du lot, l'écran est fidèle.

Ce qui casse, c'est le **rythme vertical**. Le bloc d'en-tête (titre + compteurs) prend **32,5 %** de
la hauteur du panneau en jeu contre **23,0 %** sur la maquette ; la boîte-liste, elle, tombe de
**44,0 % à 30,0 %** (m16). La réserve vide de la maquette — trait d'identité ③ — a entièrement
disparu, et la liste mord sur sa 4ᵉ rangée. Un joueur en 1080×1920 ne voit plus, selon l'état, ni
« PARTI », ni l'identifiant, ni parfois la rangée du tout : **l'acteur injoignable par nature
disparaît de la lecture**, et un ascenseur apparaît là où la maquette était calme. En 1080×2400 la
réserve revient et la rangée est entière — le défaut est donc bien un défaut de budget vertical, pas
de composant.

Deuxième chose vue sans côte à côte : en E14d le **panneau de refus est à moitié vide** (51 % de sa
hauteur sous la dernière ligne d'encre, contre 17 % sur la maquette) — il ne lit plus comme un cartel
qui épouse sa phrase mais comme une boîte dont le contenu manque. Et l'encart voisin, lui, garde son
padding juste (12 % réf / 13 % jeu) : l'écart est **sélectif**, il désigne le conteneur du refus seul.

**Les trois écarts de tête, par impact perçu** : ① la 4ᵉ rangée coupée en 1080×1920 ; ② le panneau de
refus à moitié vide ; ③ la phrase du refus 402 (défaut déjà tranché par f2).

---

## 3. Écarts — table unique (le compte se prend ICI)

Format imposé par `dossier.md`. Classe A/B ou C selon le ruling du 07/10.

| id | gravité | A/B ou C | critère | écart | mesure | ce que je n'ai pas pu vérifier |
|---|---|---|---|---|---|---|
| **F1** | **BLOQUANT** | **A/B** | NOUVEAU | **La 4ᵉ rangée (« Avocat / ia.actor.7e90 / PARTI », l'acteur sans bouton) est coupée par le bas du viewport de la liste, dans les 4 états, à 1080×1920.** La maquette la dessine entière avec 222 px img (cadres 173/174) à 356 px img (175/176) de réserve vide en dessous. | **Réf** : rangée 4 = y 1210..1317, **108/108 px img = 100 % visible** dans les 4 cadres (m05, contrôle positif). **Capture 1920** : haut de rangée y=1206, bas du viewport **E14a 1247 / E14b 1220 / E14c 1262 / E14d 1273** ⇒ **42 % / 15 % / 57 % / 68 %** visibles (m08). Contenu, encre mesurée boîte à boîte (m07, contrôle positif sur la rangée 3, contrôle négatif sur le vide) : **E14a « PARTI » = 0 px** (réf 629) et identifiant **entièrement hors viewport** ; **E14b nom, identifiant ET « PARTI » tous hors viewport** ; **E14c identifiant = 0 px** (réf 648) ; **E14d identifiant = 86 px** (réf 648, −87 %). **À 1080×2400 : 100 % visible**, les 3 contenus présents (encre 1119 / 639 / 573 contre réf 1197 / 648 / 629). Classe de cause mesurée (m16) : la boîte-liste tombe de **44,0 % à 30,0 %** de la hauteur du panneau, l'en-tête montant de **23,0 % à 32,5 %**. | Si la liste défile, je n'ai **aucune capture défilée** : je ne peux pas dire si la rangée redevient lisible au doigt. Mesure qui trancherait : une capture de la liste défilée en bas à 1080×1920. |
| **F3** | **MAJEUR** | **A/B** | NOUVEAU | **Le panneau de refus est à moitié vide sous sa phrase** (E14d, texte conforme). La maquette fait épouser le panneau à son texte ; en jeu il garde une hauteur plancher et laisse un trou. | **Réf cadre-176** : panneau H = 191 px img = **53,1 px CSS**, vide sous la dernière encre = 33 px img = **9,2 px CSS (17 %)**. **E14d 1920** : H = 252 px img = **70,0 px CSS** (+31 %), vide = 128 px img = **35,6 px CSS (51 %)** — **+26,4 px CSS, ×3,9**. **E14d 2400** : H = 250 px img, vide = 126 px img (**50 %**) ⇒ **pas un artefact de résolution**. Écart **sélectif** : l'encart voisin garde son padding (réf 12 % / jeu 13 %, m13), donc le conteneur du refus seul est en cause. Témoin vérifié : cadre-175 et cadre-176 ont la **même** géométrie de panneau (191 px img), l'homologue est bon. | Pourquoi ce plancher de hauteur existe (valeur, conteneur) : hors image. |
| **F4** | **MAJEUR** | **A/B** | **DÉJÀ CONNU (f2)** | La phrase du panneau de refus « pas assez d'argent » (E14c) est « Ceci exige un achat qui n'a pas abouti. Finalisez-le pour continuer. » au lieu de « vous n'avez pas de quoi le payer » (cadre-175). | 3 lignes d'encre en jeu (y 1373..1419, 1428..1473, 1484..1519) contre **1** en référence (y 1881..1926) ; identique aux deux résolutions (m13, crop `c2400`). La **couleur** est juste : (255, 90, 77) des deux côtés. | Inscrit une fois sur consigne de l'orchestrateur, non instruit davantage. |
| **F2** | MINEUR | A/B | NOUVEAU | **Un ascenseur apparaît à droite de la liste**, absent de la maquette. | Colonne x=1026, couleur (130, 121, 101) : **82 % (E14a) / 96 % (E14d)** de la hauteur de liste à 1080×1920 ; **0 %** à 1080×2400 ; **0 %** dans la référence aux colonnes homologues (m18, contrôle positif + contrôle négatif). | — *(note : même cause que F1 ; c'est le symptôme du débordement, il disparaît avec F1 — ligne séparée par consigne de forme, pas un défaut indépendant)* |
| **F5** | MINEUR | **C** | NOUVEAU | Le bouton « RENSEIGNEMENT » est **plus haut et un peu plus étroit** que sur la maquette ; il occupe davantage de sa rangée. | Réf H = **54–55 px img = 15,0–15,3 px CSS**, L = 259 px img = 71,9 px CSS. Jeu H = **64–65 px img = 17,8–18,1 px CSS (+18 %)**, L = 250 px img = 69,4 px CSS (−3,5 %). Part de la rangée : **50,0 % → 64,3 %** (m11). Couleurs et hauteur de capitale ÉGALES (contrôle positif 2–4). | — |
| **F7** | MINEUR | **C** | NOUVEAU | La rangée d'acteur est un peu moins haute qu'en maquette. | Réf **108 px img = 30,0 px CSS** ; jeu **99–100 px img = 27,5–27,8 px CSS** (−8 %), écart 2,2–2,5 px CSS, soit 0,87 % de la largeur du panneau (m03, m09). | — |
| **F6** | **ARBITRAGE** | — | NOUVEAU | Chasse des libellés différente **à hauteur de capitale égale** — substitution de police (cf. `dossier.md` : Georgia → Noto Serif, Segoe UI → Noto Sans en maquette ; DejaVu embarqué côté client). | « ON LE REGARDE » : réf 260 px img = 72,2 px CSS → jeu 214 px img = 59,4 px CSS (**−18 %**) ; « IL TIENT » : réf 93 px img → jeu 110 px img (**+18 %**). **Signes opposés** ⇒ ce n'est pas une seule largeur de fonte, c'est l'interlettrage par élément. Hauteur de capitale : 17 vs 16 px img, et 15 vs 16 px img — ÉGALES. Le bord droit reste aligné sur celui du bouton remplacé (réf 962 vs 966 ; jeu 974 vs 975), **l'ordre de lecture est préservé** (m12). | La famille de police réellement rendue par le client ne se lit pas dans une image. Mesure qui trancherait : `fc-match` sur les polices embarquées du build. |

**Comptes pris dans la table ci-dessus** — 7 lignes : **1 BLOQUANT · 2 MAJEUR · 3 MINEUR · 1 ARBITRAGE**.
Par classe : **A/B = 4** (F1, F2, F3, F4) · **C = 2** (F5, F7) · **ARBITRAGE = 1** (F6, hors A/B-C).
Par critère : **NOUVEAU = 6** · **DÉJÀ CONNU (f2) = 1** (F4).

### Verdict par état

| état | A/B ? | findings |
|---|---|---|
| **E14a** (prix servi, 3 boutons allumés) | **OUI** | F1, F2 (+ C : F5, F7) |
| **E14b** (après l'achat, « ON LE REGARDE », pied à 2 lignes) | **OUI** | F1, F2 (+ C : F5, F7) |
| **E14c** (refus « pas assez d'argent ») | **OUI** | F1, F2, **F4 (déjà connu f2)** (+ C : F5, F7) |
| **E14d** (refus « rien à révéler », rangée 2 éteinte) | **OUI** | F1, F2, **F3** (+ C : F5, F7) |

Aucun écran n'est sans A/B ⇒ aucun n'est approuvable en l'état.

### Écarts de classe C — consignés, ni correctif ni tour

- **F5** hauteur du bouton (+18 %, part de rangée 50,0 → 64,3 %).
- **F7** hauteur de rangée (−8 %, 30,0 → 27,5 px CSS).
- Sourcil de l'**encart** (hors périmètre ㊴) : (138,151,156) réf contre (131,143,148) en E14a/E14b — Δ 7–8/255, juste au-dessus du seuil de 6/255 (m13). Le sourcil du **panneau de refus**, lui, est exact.
- Pied : hauteur de la ligne d'encre 19 px img réf contre 23 px img en jeu (+1,1 px CSS) (m13).

### Écarts ASSUMÉS — vérifiés « rendus proprement »

| écart assumé | vérification |
|---|---|
| HUD 10 000 € / jour 1 / Aube / Froid | présent, aucun libellé de repli, aucun trou ; le montant est **en or** (doctrine tenue) |
| barre d'onglets du shell (EMPIRE / FAMILLE / FILIÈRE / PLUS) | présente sous le panneau ; **ne recouvre rien** — 0 ligne de débordement du rect or (m17) |
| compteur « 01/2 » (maquette « 01/1 ») | présent, lisible, même gabarit |
| polices substituées | ⇒ F6, ARBITRAGE |

**Aucun mot système brut à l'écran** du côté du lot jugé (doctrine). Les chaînes `ia.actor.4f21` …
`ia.actor.7e90` sont **dans la maquette elle-même** (cadres 173–176, mesurées présentes) : je les
constate conformes à la référence et ne les rouvre pas — hors périmètre ㊴ et non imputables à ce lot.

---

## 5. Autres résolutions

**1080×2400 (téléphone visé, 20:9) — tient, sauf F3.**
Rangée 4 **entière** dans les 4 états (y 1307..1406, 100/100 px img ; encre nom/identifiant/« PARTI »
= 1119 / 639 / 573 px contre 1197 / 648 / 629 en réf — m07) ; **aucun ascenseur** (m18) ; réserve vide
de la liste rétablie ; gouttière conforme, 0 débordement (m17) ; pied à 2 lignes en E14b, montant or,
contrastes 5,97:1 (m15). **Seul F3 persiste** : panneau de refus H = 250 px img, 50 % de vide sous la
phrase — à l'identique du 1920, ce qui prouve que F3 n'est pas un effet de résolution. F4 identique
aux deux résolutions.

**1080×1920 (art natif) — ne tient pas.** F1 et F2 sont **propres à cette résolution** et figurent
dans leur intitulé. Rien d'autre n'y est coupé, hors cadre ni débordant (m17).

---

## 6. Ce que je n'ai pas pu vérifier

1. **La famille de police réellement rendue par le client** — illisible depuis une image. Mesure hors
   image qui trancherait : `fc-match` / inspection des polices embarquées du build
   `b2e063995808d427ae8c9abfbd9109a10b7aac20`. (C'est ce qui fige F6 en ARBITRAGE.)
2. **La liste défile-t-elle, et jusqu'où ?** Aucune capture défilée n'est fournie. Mesure qui
   trancherait : une capture de la liste défilée en bas à 1080×1920. Cela ne retirerait pas F1 — la
   maquette montre les 4 acteurs **sans geste** — mais cela en dirait la sévérité exacte.
3. **L'animation.** Les captures sont figées à t=0 (consigne du dossier) et je n'ai classé **aucun**
   pixel mobile en écart. Je n'ai pas la CSS extraite du cadre et ne peux donc **pas** dire si la
   source déclare des `@keyframes` ; je constate seulement que l'image figée ne coupe aucune ligne de
   texte par un balayage. Mesure qui trancherait : un `grep @keyframes` sur le fragment des cadres
   173–176 déposé dans `mesures/` par l'orchestrateur — il ne l'a pas été.
4. **Le geste lui-même** (l'appui) : seul son **résultat** est capturé. Rien ne me dit si la zone
   tactile couvre bien le pavé or mesuré.
5. **Les données sont fabriquées** (`dossier.md` §captures) : je juge le rendu, jamais la justesse des
   valeurs (4 acteurs, 8 000 €, « on le regarde »).
6. **Limites d'instrument assumées, à ne pas lire comme des mesures** :
   - `m05` a surestimé la rangée 4 (134 %) en débordant sur le panneau suivant ; **remplacé** par m07+m08.
   - `m06` a **échoué son contrôle positif** sur 3 références sur 4 → ses chiffres ne sont **pas** utilisés.
   - `m08` ne reproduit pas le bas de boîte-liste de la référence (+94 px) ; ses valeurs ne sont
     retenues **que** sur les captures, où deux signaux indépendants concordent (m04 par la largeur,
     et le relevé brut de colonne) et où la mesure décisive est celle du **contenu** (m07).
   - `m09` a attrapé la boîte de **rangée** au lieu du bouton ; **remplacé** par m11.
   - `m10` mêlait le bord or et les étiquettes d'état orange ; **remplacé** par m11.
   - `m14` sous-estimait le contraste du pied (médiane prise sur les franges d'anti-crénelage) et
     faisait croire à 4,32:1 ; `m15` (90ᵉ centile du cœur de glyphe) rend **6,01:1** et la référence
     **5,92:1** ⇒ **aucun défaut de contraste**. Ce finding a été retiré avant rédaction.
   - le contrôle positif de gouttière sur la **référence** est invalide (le cadre de téléphone de la
     maquette est hors du rect or) ; seules les captures concluent, le contrôle négatif discriminant
     bien (1295 lignes en faute sur un rect volontairement faux).

---

## Annexes

### 1. Inventaire de la référence (fiches — extrait porteur)

| id | catégorie | parent | bbox (px img) | forme | remplissage | bord | texte | relations |
|---|---|---|---|---|---|---|---|---|
| `P.or` | panneau | écran | (21, 456, 1058, 2072) | rect, liseré | (17,24,35) | or (176,141,62) | — | contient tout le contenu |
| `L.box` | boîte-liste | `P.or` | y 828..1540 (173/174) · 828..1674 (175/176) | rect | (13,15,17) | fin, bleu | — | 23,0 % → 67,0 % (ou 75,3 %) de `P.or` |
| `L.r1..r3` | rangée | `L.box` | y 854..961 · 972..1079 · 1091..1198 ; x ..997 | rect | (17,24,35) | (42,54,72) | — | pas 118 px img, gouttière 11 px img |
| `L.r4` | rangée « partie » | `L.box` | y 1210..1317 | rect **pointillé** | (14,19,24) | (26,32,41) | « Avocat », « ia.actor.7e90 », **PARTI** | **100 % dessinée**, réserve vide 222–356 px img dessous |
| `L.cta` | bouton | `L.r*` | x 708..966, H 54–55 | rect | fond de rangée | **or (176,141,62)** | « RENSEIGNEMENT » (242,201,107), cap 16 px img | **50,0 %** de la hauteur de rangée ; 31 px img du bord droit |
| `L.cta.off` | bouton éteint | `L.r2` (176) | idem | rect | fond de rangée | **(42,54,72)** | (122,131,141), cap 15 px img | même boîte que l'allumé |
| `L.mot` | mot après achat | `L.r1` (174) | x 703..962, cap 17 px img | texte nu | — | — | « ON LE REGARDE » (242,201,107) | **remplace** le bouton, même bord droit |
| `B.refus` | panneau de refus | `P.or` | y 1769..1959, H 191 px img | rect | (22,23,26) | fin, bleu | sourcil (138,151,156) cap 16 ; phrase sérif cap 46–47 | **épouse son texte** : 33 px img de vide dessous (17 %) |
| `B.encart` | encart | `P.or` | y 1635..1959 (173), H 325 | rect | (23,24,27) | fin, bleu | 5 lignes | 40 px img de vide dessous (12 %) |
| `F.pied` | pied | `P.or` | y 2019..2037 (+1987..2005 en 174) | texte | — | — | gris (138,151,156) + montant **or** (242,201,107) | 96,7 % de `P.or` |

**Couche globale (cadre-173)** : palette (11,14,18) 27,0 % · (17,24,35) 25,3 % · (14,19,26) 17,4 % ·
(16,22,30) 8,9 % · (20,24,29) 8,5 % · (74,70,59) 8,5 % ; luminance moyenne **28,3/255** ; densité
d'encre (lum > 45) **8,4 %** ; rythme : liste 23,0 → 67,0 %, panneau bas 72,9 → 92,9 %, pied 96,7 %.

### 2. Inventaire de la capture (fiches — extrait porteur, E14a/E14d 1080×1920)

| id | catégorie | bbox (px img) | écart au pendant réf |
|---|---|---|---|
| `P.or` | panneau | (18, 425, 1061, 1739) | largeur +0,6 % ; **hauteur 1315 px img contre 1617** (budget vertical) |
| `L.box` | boîte-liste | y 853..1247 (E14a) … 1273 (E14d) | **30,0 %** de `P.or` contre 44,0 % — réserve vide **disparue** |
| `L.r1..r3` | rangée | y 875..973 · 985..1084 · 1096..1194 ; x ..1004 | H 99–100 px img contre 108 (**F7**) |
| `L.r4` | rangée « partie » | y 1206..**coupée** | **F1** : 15–68 % visibles ; « PARTI » / identifiant manquants selon l'état |
| `L.asc` | **ascenseur (EN TROP)** | x≈1026, 82–96 % de la hauteur de liste | **F2** — aucun pendant en référence |
| `L.cta` | bouton | x 726..975, H 64–65 | **F5** : +18 % de hauteur ; couleurs et capitale ÉGALES |
| `L.cta.off` | bouton éteint | idem, trait (42,53,73), libellé (122,131,141) | **ÉGAL** |
| `L.mot` | mot après achat | x 761..974, cap 16 px img | **F6** (chasse) ; couleur et bord droit ÉGAUX |
| `B.refus` | panneau de refus | E14d y 1310..1561, H 252 px img | **F3** : 51 % de vide sous la phrase contre 17 % |
| `B.encart` | encart | E14a y 1280..1561, H 282 px img | 13 % de vide — **ÉGAL** (écart sélectif) |
| `F.pied` | pied | y 1598..1620 (+1571..1593 en E14b) | couleur et contraste **ÉGAUX** ; 89,2 % de `P.or` |

**Couche globale (E14a)** : palette (13,22,34) 33,5 % · (15,20,27) 16,7 % · (13,13,18) 16,5 % ·
(23,27,31) 9,6 % · (19,22,28) 8,1 % · (129,114,85) 6,8 % ; luminance moyenne **30,6/255** ; densité
**10,2 %** ; rythme : liste 32,5 → 62,5 %, panneau bas 65,0 → 86,4 %, pied 89,2 %.

### 3. Correspondance des repères

- **X** : référence x = 21..1058 (1038 px img) ↔ capture x = 18..1061 (1044 px img).
  `x_capture = 18 + (x_réf − 21) × 1,00578` ; offset −3 px img, facteur 1,0058 (**+0,6 %**, sous tolérance).
- **Y** : **pas de rapport d'échelle** (réf 2102 ; captures 1920 / 2400) — comme l'impose `dossier.md`.
  Tout le temps 4 est exprimé en **% de la hauteur du panneau or** (réf 1617 px img ; capture 1315 à
  1920, 1694 à 2400). Les grandeurs internes (hauteurs de boîte, de rangée, de capitale) sont comparées
  en **px CSS**, 1 px CSS = 3,6 px image **des deux côtés**.
- Ancres de rangée : rangée 4, réf y = 1210 (h = 108) ↔ capture 1920 y = 1206 (h = 100) ↔ capture
  2400 y = 1307 (h = 100).

### 4. Scripts — `mesures/*.py`

Chacun imprime la taille des images qu'il ouvre et porte son contrôle positif (et négatif quand
l'enjeu le mérite). Lancés avec `python3 -I`.

| script | ce qu'il mesure | statut |
|---|---|---|
| `m01_tailles_garde_vide.py` | tailles des 12 images, garde anti-vide | retenu |
| `m02_echelle_cadre_or.py` | **repères** : cadre or, échelle X | retenu |
| `m03_liste_et_rangees.py` | plages des rangées | retenu |
| `m04_viewport_liste.py` | bornes de la boîte-liste par la largeur | retenu |
| `m05_coupe_rangee4.py` | 1ʳᵉ tentative rangée 4 | **écarté** (déborde sur le panneau suivant) |
| `m06_bas_viewport.py` | bas de viewport par saut de luminance | **écarté** (contrôle positif échoué 3/4) |
| `m07_rangee4_contenu.py` | **encre des 3 contenus de la rangée 4** | retenu — porte F1 |
| `m08_viewport_et_rangee4.py` | bas de viewport + part visible | retenu sur captures seulement |
| `m09_boutons.py` | (visait le bouton, a pris la rangée) | retenu pour la **boîte de rangée** |
| `m10_bouton_or.py` | détection or | **écarté** (mêle bord et étiquettes) |
| `m11_bouton_boite.py` | **boîte du bouton par ses deux traits**, états allumé/éteint | retenu |
| `m12_mot_apres_achat.py` | « ON LE REGARDE » et étiquettes d'état | retenu |
| `m13_panneau_refus_et_pied.py` | **panneaux du bas, vide sous le texte, lignes du pied** | retenu — porte F3, F4 |
| `m14_pied_et_contrastes.py` | montant or, 1ʳᵉ estimation de contraste | **corrigé par m15** |
| `m15_contraste_pied_robuste.py` | contraste au 90ᵉ centile | retenu — **innocente le pied** |
| `m16_couche_globale.py` | palette, luminance, densité, **rythme vertical** | retenu |
| `m17_2400_et_gouttiere.py` | panneaux à 2400, gouttière | retenu (captures) |
| `m18_ascenseur.py` | ascenseur « en trop » | retenu — porte F2 |
