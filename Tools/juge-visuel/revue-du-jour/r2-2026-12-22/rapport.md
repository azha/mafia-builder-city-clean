# Juge visuel ⊥ — ⑯ La Revue du jour (`revue-du-jour`) — r2 — 2026-12-22

Référence qui fait autorité : `Tools/juge-visuel/revue-du-jour/reference-1080x2102.png`
(ligne ⑯ de `Tools/juge-visuel/INDEX.md`, cadre **nominal** de `ecrans-brennar-4.html` #0, ×3,6).
Captures jugées, dans `Tools/juge-visuel/passe-complete-2026-12-22/` :
`034-revue-du-jour-comptoir-vide-1080x2400.png` (test dédié
`RevueDuJourCapturePlayModeTests.Capture_RevueDuJour_1080x2400`, PASSED) ·
`080-m6-la-revue-du-jour-1080x2400.png` et `-1080x1920.png` (parcours joueur neuf, PASSED) ·
`026-la-revue-du-jour-1080x2400.png` (planche des écrans sans image, **verdict du test : FAIL**
selon l'INDEX de la passe).

> ### Avertissement de témoin — à lire avant les comptes
> **Les quatre captures sont à l'état VIDE d'un compte neuf** : JOUR 1, 10 000 €, Aube,
> **0 signalement et 0 routine** (« Vos lieutenants n'ont encore rien à tenir : donnez-leur une
> première règle »). L'autorité, elle, est le cadre **NOMINAL** : 3 signalements, 17 routines.
> **Aucun cadre de la planche ne dessine l'état capturé.** Le plus proche est `v4-1.png`
> — même planche (prouvé par `mesures/00` : v4-0 ramené à 1080 px = l'autorité, médiane |diff|
> **1/255**), mais **0 signalement et 9 routines** (« Vos lieutenants ont tenu la ligne — rien ne
> réclame votre parole », plus la paire crème du pied). Ce n'est donc **pas un homologue**, c'est le
> voisin le plus proche. Les écarts sont donc donnés en **deux paquets séparés** : ceux mesurés
> **contre l'autorité** (ce qui ne dépend pas de l'état) et ceux mesurés **contre v4-1** (l'état
> vide), ces derniers assortis de leur réserve. **Tout le corps nominal reste non jugé** (§6.1).

## Verdict : **NON APPROUVÉ**

À l'état vide, l'écran se lit comme un comptoir coupé en deux : **567 px — 23,6 % de la hauteur —
de quasi-noir** entre la fin de la barre d'or du comptoir et trois tabourets qui flottent détachés,
là où la maquette laisse **23 px** entre cette barre et la plaque du message.
Et, **contre l'autorité seule**, trois écarts tiennent sans aucun témoin d'état : le bandeau haut
opaque, la typo du bandeau à −34 % sur le montant, et les bouteilles du comptoir passées de capsules
floues à rectangles nets deux fois plus contrastés.

## Contrôle positif — ce que l'instrument trouve ÉGAL

| # | grandeur | autorité (ou v4-1) | capture | écart | script |
|---|---|---|---|---|---|
| 1 | largeur d'image | 1080 px | 1080 px (×4) | 0 | 01 |
| 2 | centre x du médaillon de chaleur | 539,5 | 539,5 (×4) | **0** | 01 |
| 3 | diamètre du médaillon | 194 px | 182 px | 12 px = 1,1 % L (< 1,5 %) | 01 |
| 4 | or du montant (p98) | (242, 201, 107) | (242, 201, 106) | **1/255** | 01 |
| 5 | gris du label ARGENT (p98) | (185, 173, 146) | (185, 173, 146) | **0** | 01 |
| 6 | crème serif du moment (p98) | (234, 224, 200) | (234, 224, 200) | **0** | 01 |
| 7 | marge gauche d'ARGENT | x = 47 | x = 45 | 2 px | 01 |
| 8 | marge droite de JOUR | 56 px | 47 px | 9 px = 0,8 % L | 01 |
| 9 | sommet de la barre d'or du comptoir | 43,4 % de la hauteur | 43,9 % (2400) · 43,9 % (1920) | 0,5 pt | 02 |
| 10 | épaisseur de la barre d'or (lum > 90) | 36 rangées | 33 rangées | 3 px | 02 |
| 11 | haut de la bande brune | 35,3 % | 34,0 % (2400 **et** 1920) | 1,3 pt | 02 |
| 12 | bouteille témoin (la seule hors cartes dans l'autorité) | x 138-169, largeur 32 px | x 135-166, largeur **32 px** | 3 px · **0** | 02 |
| 13 | pas de la grille des bouteilles | 127 px (v4-1, 5 intervalles mesurables) | 129,7 px (7 bouteilles) | 2,7 px = 2,1 % | 02 |
| 14 | centre x du tabouret central | 539,5 (v4-1) | 539,5 | **0** | 02 |
| 15 | largeur de la plaque de l'état vide | 1000 px (v4-1) | 1010 px | 10 px = 0,9 % L | 03 |
| 16 | hauteur de capitale du « V » de « Vos » | 40 px (v4-1) | 40 px | **0** | 03 |
| 17 | rangée du label « CE MATIN… » | 22 px (v4-1) | 23 px | 1 px | 03 |
| 18 | hauteur de la 1ʳᵉ ligne du corps | 43 px (v4-1) | 42 px | 1 px | 03 |
| 19 | or du comptoir, autorité vs v4-1 (**témoin d'instrument**) | (166, 129, 57) | (166, 128, 57) | **1/255** | 02 |
| 20 | barre d'onglets ancrée en bas | — | 270 px en 1920 **et** en 2400 ; soulignement à 84 px du bas dans les deux | 0 | 04 |

> **Réserve sur les lignes 9 et 11.** Elles disent que le comptoir en jeu est à la place que lui
> donne **l'autorité**. Mais la maquette **déplace le comptoir selon l'état** : le cadre vide v4-1 le
> pose à **56,2 %** de la hauteur, 12,8 points plus bas, et y colle la plaque du message. Égalité à
> l'autorité ≠ égalité au cadre vide ; voir l'écart #1 et sa note de cause.

## 0. L'écran, tel que la maquette le dit

**But.** On y vient trancher les signalements du jour : chaque lieutenant rapporte un écart à la
routine, et le joueur rend la main (« RENDRE », appui long) ou confirme en bloc la routine du jour.
C'est l'écran de la parole rendue.

**Ordre de lecture.** 1ᵉʳ : la **paire crème** du pied — les deux seules matières claires de l'écran,
91 % de la largeur chacune, (229, 217, 183) et (217, 204, 169) — qui dit ce qu'on peut faire sans
rien lire. 2ᵉ : la **colonne des trois cartes-bulles** bleu nuit (622 × 337-354 px, 57,6 % de la
largeur), nom du lieutenant en or serif, puce « SIGNALE RAREMENT / SOUVENT », pastille J11. 3ᵉ : le
**rail des cadrans or** « RENDRE » au bord droit (groupe 130 × 287 px). Le bandeau haut (argent,
jauge de chaleur, jour/moment) vient en dernier : il est discret et posé **sur le décor, sans fond
propre**.

**Zones.** chrome haut sans bandeau opaque · décor du Verge d'Or (immeuble, étagère brune de
7 bouteilles, barre d'or du comptoir) · colonne des cartes avec médaillons d'avatar (144 × 144 px)
débordant à gauche · rail des cadrans à droite · pied crème (bilan + CTA).

**Traits d'identité.** ① les cartes-bulles bleu nuit à nom or ; ② le rail des cadrans or
« RENDRE » ; ③ les médaillons d'avatar à cheval sur les cartes ; ④ le décor du comptoir vu au
travers, barre d'or comprise ; ⑤ la paire crème du pied. À l'état vide (cadre v4-1), ①②③ cèdent la
place à une **plaque bleu nuit « CE MATIN, AU VERGE D'OR »** posée **immédiatement sous la barre
d'or**, trois tabourets de bar **à cheval sur cette barre**, et ④⑤ restent.

## 4. Lecture globale — l'écran en jeu se lit-il comme la maquette ?

Non — et l'écart tient d'abord à **ce qu'il y a entre les choses**. Le décor arrive juste : bande
brune à 34,0 % de la hauteur contre 35,3 % dans l'autorité, barre d'or à 43,9 % contre 43,4 %,
bouteille témoin à 3 px près et à la largeur exacte, plaque du message à 10 px près de la largeur de
la maquette, **hauteur de capitale du corps égale au pixel** (40 px). Puis le comptoir s'arrête net :
**567 px de quasi-noir** (23,6 % de la hauteur ; 298 px et 15,5 % en 1920) séparent la fin de la
barre d'or des tabourets. Ceux-là — que la maquette pose **à cheval sur la barre d'or**, assise
commençant 77 px au-dessus d'elle — sont en jeu **646 px sous** le sommet de cette barre, posés sur
rien ; la plaque les suit, collée au pied, à **734 px** sous la barre d'or claire contre **23 px**
en maquette. La couche globale le chiffre sans
ambiguïté : **43,5 % de l'aire en quasi-noir contre 13,5 %** dans le cadre vide de la maquette,
luminance moyenne **43,7 contre 86,4**. L'écran en jeu est deux fois plus sombre que sa maquette, et
le noir gagné est du vide, pas de la matière.

Deuxième écart perçu, celui-là **contre l'autorité elle-même** : le haut. La maquette laisse le décor
monter jusqu'au bord et y pose l'argent, la jauge et le jour **sans fond** ; le jeu peint une **bande
bleu nuit opaque de 140 px** fermée par un filet or, et rapetisse la typo du bandeau — montant 41 →
27 px de capitale (−34 %), moment 39 → 28 (−28 %), labels 20 → 17/18 — alors que le médaillon, lui,
garde sa taille (194 → 182, −6 %). Le bandeau cesse d'être un voile posé sur une photo pour devenir
une barre d'application.

Troisième, contre l'autorité aussi : la matière du comptoir. Même grille, même largeur de bouteille —
mais la maquette les dessine en **capsules à sommet arrondi, floues et sourdes** (l'encre s'ouvre de
2 à 30 px sur 10 rangées, écart encre/fond Δlum 26) quand le jeu en fait des **rectangles à coins
droits, nets et deux fois plus contrastés** (32 px dès la première rangée, Δlum 63). L'étagère ne se
lit plus comme des bouteilles derrière un bar mais comme des barres colorées.

Ce qui tient, et qu'il faut dire : la plaque du message est **excellente** (largeur, hauteurs de
capitale, lignes, fond — à l'unité près) ; le décor et la barre d'or sont **à la place que leur donne
l'autorité**, dans les deux résolutions ; les trois tokens de couleur du bandeau sont **identiques au
canal près**.

## 3. Écarts

Classe : grille du mandat. A/B/C : axe de perception du ruling user du 07/10 (A/B = ce qu'un joueur
perçoit ⇒ à corriger fidèlement ; C = pixel ou nuance ⇒ consigné, sans correctif ni tour de juge).

### 3.a — Mesurés contre l'AUTORITÉ (indépendants de l'état)

| # | partie (id) | classe | A/B/C | autorité | jeu | delta | script | note |
|---|---|---|---|---|---|---|---|---|
| 4 | `chrome.fond` — bande opaque | **MAJEUR** | **B** | aucun fond propre : décor visible jusqu'à y = 0, aucune marche de luminance à x = 700 dans les 400 premières rangées, aucune rangée or pleine largeur | bande bleu nuit 0-140 px (marche 28,0 → 142,7 à x = 700) + **filet or à y = 141** (334 colonnes paires sur 540) | +140 px de décor masqué = 5,8 % de la hauteur | 01 | élément du **shell**, commun à tous les écrans : la cause ne tient pas à ⑯ |
| 5 | `chrome.typo` — échelle | **MAJEUR** | **B** | montant 41 px de capitale · moment 39 (fût du « P ») · labels 20 (« A » d'ARGENT et « O » de JOUR) | 27 · 28 · 18 et 17 | **−34 %** · −28 % · −10 / −15 %, médaillon −6 % seulement | 01 | écart **sélectif** : la jauge garde sa taille, les chiffres non ⇒ conteneur de typo différent, pas une mise à l'échelle d'ensemble. Shell. |
| 6 | `comptoir.bouteilles` — forme et contraste | **MAJEUR** | **B** | capsule à sommet arrondi : encre 2 → 30 px sur 10 rangées ; encre (71, 54, 29) / fond (40, 28, 17), Δlum 26 | rectangle à coins droits : 32 px dès la 1ʳᵉ rangée ; encre (113, 87, 39) / fond (34, 23, 14), Δlum 63 | arrondi perdu, contraste **×2,4** | 02 | grille et largeur justes (contrôles 12-13). Les cartes masquent six bouteilles sur sept dans l'autorité : le témoin de forme est la bouteille 1 (x 138-169) |
| 7 | `chrome.fioriture` — trait gris à gauche du montant | EN TROP | **B** | absente | boucle grise, bbox x 12-55, y 65-94, 202 px au-dessus du fond navy (lum 21) | EN TROP | 01 | témoin d'instrument : rugosité 34,2 dans cette fenêtre contre 0,7 dans la même fenêtre vide, plus bas |
| 8 | `comptoir.or` — teinte de la barre | MINEUR | C | (166, 129, 57), lum 131,7 | (196, 153, 69), lum 156,1 | +30/+24/+12, **+19 % de luminance** | 02 | témoin d'instrument : autorité et v4-1 donnent le même triplet à 1/255 |
| 9 | `comptoir.brune` — fond de l'étagère | MINEUR | C | (40, 28, 17) | (34, 23, 14) | −6/−5/−3 | 02 | signe **opposé** à #8 : ce n'est donc pas un décalage d'ensemble d'espace de mélange, mais des valeurs différentes élément par élément |
| 10 | `chrome.ARGENT` — chasse | MINEUR | C | mot 141 px pour 20 px de capitale (7,05 ×) | 105 px pour 18 px (5,83 ×) | −17 % d'approche | 01 | arbitrage possible si la famille de police diffère (§6.3) |

### 3.b — Mesurés contre v4-1 (cadre VIDE de la planche, **état voisin, pas homologue** : 9 routines contre 0)

| # | partie (id) | classe | A/B/C | v4-1 | jeu | delta | script | note |
|---|---|---|---|---|---|---|---|---|
| 1 | `vide.comptoir` — vide sous la barre d'or | **MAJEUR** | **A** | **23 px (1,1 % de la hauteur)** entre le bas de la barre d'or claire (1174-1207) et le haut de la plaque (1230) — le dégradé de l'or n'est même pas éteint | **567 px** de quasi-noir, médiane (13, 14, 17) ; mesure homologue barre claire → plaque : **+734 px, 30,6 %** | +567 px = **23,6 % de la hauteur** ; 1920 : +298 px, 15,5 % | 02 | **cause — deux lectures, les deux mesurées, je ne tranche pas** : (a) le bloc de l'état vide est ancré **en bas** (plaque à 270 px du bord dans les deux résolutions) au lieu de suivre le comptoir ; (b) le comptoir, qui descend à 56,2 % dans le cadre vide de la maquette, **reste en jeu à la place nominale** (43,9 %). Le vide est la somme des deux. |
| 2 | `comptoir.tabourets` — position | **MAJEUR** | **A** | 1ʳᵉ assise à y 1097, soit **77 px au-dessus** du sommet de la barre d'or (1174) : le tabouret est à cheval sur elle | 1ʳᵉ assise à y 1700, soit **+646 px sous** le sommet de la barre (1054) ; 1920 : +377 px | détachés | 02 | trois tabourets de bar posés sur du noir : le motif ne décrit plus un comptoir. Abscisses justes (contrôle 14) |
| 3 | `vide.plaque` — position | **MAJEUR** | **A** | boîte y 1230-1575 (trait gauche 1230-1537, trait bas 1573-1575), **collée sous** la barre d'or : +23 px | boîte y 1820-2130, collée au pied (270 px du bord) : **+734 px** sous la barre d'or claire ; 1920 : +465 px | +29,5 points de hauteur | 02, 03 | même cause que #1 ; la plaque **elle-même** est juste (contrôles 15-18) |
| 11 | `vide.plaque.or` — or du corps | MINEUR | C | (255, 213, 112) | (242, 201, 106) | −13/−12/−6 | 03 | le jeu y met l'or du **montant** (242, 201, 106) ; la maquette un or plus clair |
| 12 | `vide.plaque.label` — gris du sus-titre | MINEUR | C | (201, 187, 157) | (185, 173, 146) | −16/−14/−11 | 03 | même remarque : le jeu reprend le gris d'ARGENT |
| 13 | `vide.plaque.fond` — navy de remplissage | MINEUR | C | (19, 25, 37) | (19, 28, 46) | +9 sur le bleu (seuil d'aplat : 6) | 03 | juste au-dessus du plancher de bruit |
| 14 | `vide.plaque.cadre` — trait | MINEUR | C | un trait, lum ≈ 51 (x 40-42) | **deux** traits concentriques : x 35-38 lum 107 et x 46-49 lum 76 ; rangées 1820-1823 / 1830-1833 en haut, 2117-2119 / 2127-2130 en bas | ×2,1 en clarté, trait doublé, écartement 7 px | 03 | la plaque paraît plus cernée qu'en maquette |
| 15 | `vide.plaque.interligne` | MINEUR | C | 67 et 69 px ; label → ligne 1 : 31 px | 61 et 63 px ; 22 px | −9 % ; −29 % | 03 | les hauteurs de capitale, elles, sont égales au pixel |
| 16 | `vide.plaque.texte` — phrase | ÉTAT | — | « Vos lieutenants ont tenu la ligne — rien ne réclame votre parole » (9 routines) | « Vos lieutenants n'ont encore rien à tenir : donnez-leur une première règle » (0 routine) | — | — | **pas un défaut** : sous-état différent. Consigné parce que « texte » est une catégorie A/B et ne doit pas passer pour un oubli du juge |
| 17 | `pied.creme` — bilan + CTA | ÉTAT | — | présents (bilan 980 × 164, CTA 988 × 308) | absents | — | 05 | le compte capturé a **0 routine** : « CONFIRMER LA ROUTINE · N » n'a pas de sujet. **Non décidable depuis ces images** (§6.2) |

### 3.c — Éléments du shell sans homologue dans la planche ⑯

| # | partie (id) | classe | A/B/C | jeu | script | note |
|---|---|---|---|---|---|---|
| 18 | `shell.onglets` | EN TROP | **B** | barre de 270 px en pied (11,2 % en 2400, 14,1 % en 1920), 4 pastilles vides + libellés | 04 | la planche ⑯ n'en porte aucune : **non jugeable ici**, à rattacher au dossier qui fait autorité sur le shell |
| 19 | `shell.relance` | EN TROP | **B** | bandeau « Lt. Oster attend vos ordres — trancher », y 215-285, dans **034 seule** (6 005 px clairs contre 31 143 sur le décor nu) | 04 | recouvre le décor ; même remarque |
| 20 | `shell.losange` | EN TROP | C | petit losange or sous le médaillon, dans 026 et 080 (anneau or jusqu'à y 231 contre 201 en 034) | 01 | même remarque |

## 5. Autres résolutions

**1080×1920 (`080-m6-…-1080x1920.png`)** — tient. Rien de coupé, rien hors cadre, aucun reflux :
la plaque garde ses trois lignes aux mêmes hauteurs (23 / 42 / 44 / 55 px, identiques au 2400), la
barre d'onglets reste à 270 px du bord et le soulignement à 84 px. Le décor est **proportionnel à la
hauteur** : bande brune à 34,0 % et barre d'or à 43,9 % comme en 2400. **Le vide absorbe toute la
différence de format** : 298 px (15,5 %) au lieu de 567 px (23,6 %) — c'est la preuve que le vide
n'est pas une marge voulue mais le reliquat d'un bloc ancré en bas. Écarts #1-#3 présents, moins
violents.

**1080×2400, trois captures** — `034` (test dédié) et `080` sont identiques au pixel sur tout ce qui
est jugé ici, sauf le bandeau de relance (034) et le losange (080 et 026).

**`026` — à part.** L'onglet marqué est **EMPIRE** (soulignement or centré x 258,5) alors que l'écran
s'atteint par **Plus** (x 820,5 dans 034 et 080). Je ne le compte pas comme un écart de l'écran :
cette capture vient d'un test dont l'INDEX de la passe donne le verdict **FAIL**, elle n'est pas une
mesure recevable. À reprendre sur une capture verte si la question se pose.

## 6. Ce que je n'ai pas pu vérifier

1. **Tout le corps nominal de l'écran** — les trois cartes-bulles, les médaillons d'avatar, le rail
   des cadrans « RENDRE », les pastilles de réserve, la barre « La routine, tenue sans vous · N » et
   le CTA « CONFIRMER LA ROUTINE · N ». C'est l'essentiel de l'encre de l'autorité (les cartes à
   elles seules : 57,6 % de la largeur sur 53 % de la hauteur) et **aucune des quatre captures ne le
   montre**. ⇒ *Ce qui trancherait* : une capture avec au moins un signalement — le `mandat.md` du
   dossier en nomme une, `Assets/Screenshots/revue_du_jour_seuil-force-0.1_1080x2400.png`, absente de
   la passe du 22/12. Les fiches de l'annexe 1 sont mesurées pour que ce tour-là n'ait pas à les
   refaire.
2. **L'absence de la paire crème (bilan + CTA) en jeu** — le compte capturé a 0 routine, donc
   « CONFIRMER LA ROUTINE · N » n'a pas de sujet ; le cadre vide de la maquette, lui, en a 9. Je ne
   peux pas dire depuis l'image si le pied crème manque ou s'il est légitimement vide. ⇒ *Ce qui
   trancherait* : une capture à **0 signalement et N > 0 routines** — exactement l'état de v4-1.
3. **Les familles de police** — un écart de famille serait un ARBITRAGE, pas un défaut ; je mesure
   des hauteurs de capitale, pas des familles. L'écart de chasse #10 en relève peut-être.
   ⇒ *Ce qui trancherait* : `fc-match` sur la CSS de `ecrans-brennar-4.html` et la liste des polices
   embarquées par le client.
4. **La taille des tabourets** — ils se détachent sur fond **brun** en maquette et sur fond
   **quasi-noir** en jeu : aucun seuil ne les mesure de façon homologue (le même prédicat donne 98 px
   de large en maquette et 120 px en jeu, sur des rangées qui ne sont pas la même partie du
   tabouret). Seules leur **position** et leur **abscisse** sont comparées. L'absence de filet or
   cernant l'assise en jeu est une observation **à l'œil, non mesurée**. ⇒ *Ce qui trancherait* : un
   rendu du tabouret seul sur fond identique, ou la source du motif.
5. **Les pastilles vides de la barre d'onglets** — quatre cercles sans icône. La planche ⑯ ne porte
   aucune barre d'onglets : pas d'homologue, pas de verdict.
6. **L'animation** — un PNG fige un instant ; je n'ai pas de deuxième instant pour départager. Rien,
   dans ces images, ne tombe sur une ligne de texte coupée par un balayage. ⇒ *Ce qui trancherait* :
   une seconde capture à t = 0 et la déclaration des `@keyframes` dans la source de la maquette.
7. **L'absence de tabouret dans le cadre nominal de l'autorité** — mesurée indirectement (431 px
   « or » dans la bande brune hors cartes contre 2 973 dans la même fenêtre de v4-1), mais les cartes
   masquent l'essentiel de la bande : je ne peux pas l'affirmer sur toute la largeur.
8. **L'intention côté client** — je n'ai lu ni `Assets/Scripts`, ni notes d'implémentation, ni
   rapport de juge précédent (mandat, §« Ce que tu ne fais pas »). Si l'ancrage bas du bloc vide est
   un choix assumé, il n'est documenté dans aucune image de ce dossier.

## Annexes

### 1. Inventaire de la référence (autorité, cadre nominal)

Fiches produites par `mesures/05-fiches-autorite.py` (contrôle positif : les trois médaillons
d'avatar sortent à la même largeur, 144 px, et à la même abscisse) :

| id | catégorie | bbox (x0, y0, x1, y1) | taille | % de la largeur | remplissage |
|---|---|---|---|---|---|
| P1.carte | carte-bulle | (211, 395, 832, 743) | 622 × 349 | 57,6 % | (25, 31, 47) |
| P2.carte | carte-bulle | (211, 787, 832, 1123) | 622 × 337 | 57,6 % | (25, 31, 42) |
| P3.carte | carte-bulle | (211, 1167, 832, 1520) | 622 × 354 | 57,6 % | (19, 28, 43) |
| P1.avatar | médaillon | (39, 611, 182, 754) | 144 × 144 | 13,3 % | anneau or, fond bleu nuit |
| P2.avatar | médaillon | (39, 991, 182, 1134) | 144 × 144 | 13,3 % | idem |
| P3.avatar | médaillon | (39, 1387, 182, 1529) | 144 × 143 | 13,3 % | idem |
| P3.cadran | groupe cadran + libellés | (884, 1164, 1013, 1450) | 130 × 287 | 12,0 % | disque or, ∅ max 130 px |
| pied.bilan | plaque crème | (61, 1549, 1040, 1712) | 980 × 164 | 90,7 % | (229, 217, 183) |
| pied.cta | plaque crème | (46, 1746, 1033, 2053) | 988 × 308 | 91,5 % | (217, 204, 169) |

*(P1.cadran et P2.cadran sont donnés par le script mais gonflés : la barre d'or du comptoir traverse
leur fenêtre. P3, propre, donne l'emprise réelle du groupe.)*

**Couche globale.** Luminance moyenne **82,9** · part de l'aire au-dessus de lum 60 : **50,1 %** ·
part quasi noire (lum < 20) : **16,8 %**. Palette quantifiée (pas de 32) : (0,0,0) 16,1 % ·
(0,0,32) 15,6 % · **(192,192,160) 12,0 %** (la paire crème) · (0,32,32) 8,3 % · (64,96,96) 5,0 %.

**Rythme vertical** (px, et % de 2102) : médaillon de chaleur 25-218 (∅ 194, centre 539,5 / 121,5) ·
ARGENT 42-61 · montant 77-117 · JOUR 42-66 (capitale 20, le run inclut la jambe du J) · moment
76-128 (capitale du « P » : 39) · carte 1 395 (18,8 %) · carte 2 787 (37,4 %) · carte 3 1167
(55,5 %) · bas de carte 3 1520 (72,3 %) · bande brune 742 (35,3 %) · barre d'or 905-940, sommet 912
(43,4 %) · bilan crème 1553 (73,9 %) · CTA 1746-2053 (83,1 → 97,7 %). Pas des cartes 392 et 380 px ;
pas des médaillons 380 et 396 px.

### 2. Inventaire de la capture (034, état vide, 1080×2400)

**Couche globale.** Luminance moyenne **43,7** · part lum > 60 : **30,8 %** · part quasi noire :
**43,5 %**. Palette : **(0,0,0) 44,2 %** · (0,0,32) 11,7 % · (64,96,96) 9,4 % · (32,0,0) 6,3 % ·
(32,64,64) 3,9 %.

**Rythme vertical** (px, et % de 2400) : bandeau opaque 0-140 (5,8 %) + filet or 141 · médaillon
19-201 (∅ 182, centre 539,5) · ARGENT 28-45 (capitale 18) · montant 71-97 (capitale 27) · JOUR 29-48
(capitale 17) · moment 70-98 (capitale ≈ 28) · bandeau de relance 215-285 · décor 143-816 (28,0 %) ·
bande brune 816-1054 (9,9 %) · bouteilles 917-1030, sept, pas 129,7 px · barre d'or 1054-1133
(3,3 %), sommet 1054 (43,9 %) · **vide 1133-1700 (23,6 %)** · tabourets 1700-1775, segments mesurés
de 42 à 120 px selon la rangée, cx 203 / 539,5 / 876 · plaque 1820-2130 (12,9 %, rayon d'arrondi
≈ 38 px), bord externe x 35-1044 · barre d'onglets 2130-2400 (11,2 %), soulignement or y 2312-2316,
x 802-839 (PLUS).

**En trop par rapport à la planche** : bandeau opaque, filet or, fioriture grise, bandeau de relance,
barre d'onglets, losange. **Absent (état, pas défaut)** : cartes, avatars, cadrans, pastilles, bilan
crème, CTA.

### 3. Correspondance des repères (échelle, offset)

- Autorité : 1080×2102, ×3,6 d'une maquette large de 300 CSS px. `v4-*.png` : 900×1752 (×3), portés à
  **1080×2102** par un `resize` LANCZOS — facteur **×1,2**, offset nul (preuve : `mesures/00`,
  médiane |diff| 1/255 entre v4-0 porté et l'autorité ; 9/255 pour v4-1, qui est un autre cadre —
  l'instrument sépare donc bien les deux cas).
- Captures : 1080 px de large comme l'autorité ⇒ **les x et les largeurs se comparent en px bruts**.
  Les hauteurs diffèrent (2102 / 2400 / 1920) ⇒ **toute grandeur verticale est donnée aussi en % de
  la hauteur d'écran**, l'ancrage du décor en jeu étant proportionnel à la hauteur (vérifié : bande
  brune 34,0 % et barre d'or 43,9 % identiques en 1920 et en 2400, script 04).
- Le shell (bandeau haut, barre d'onglets) est, lui, **ancré en px** : bandeau 0-140 et onglets
  270 px du bas, identiques dans les deux formats.

### 4. Scripts

| fichier | ce qu'il mesure | sortie collée |
|---|---|---|
| `mesures/00-temoin-etat-vide.py` | légitimité de v4-1 comme cadre voisin de l'état vide | `mesures/00-temoin-etat-vide.txt` |
| `mesures/01-chrome.py` | bandeau haut : bande opaque, filet, médaillon, hauteurs de capitale, couleurs, fioriture | `mesures/01-chrome.txt` |
| `mesures/02-comptoir.py` | bande brune, barre d'or, bouteilles (grille, forme, contraste), tabourets, vide | `mesures/02-comptoir.txt` |
| `mesures/03-plaque-vide.py` | plaque de l'état vide : boîte, cadre, lignes, capitales, couleurs | `mesures/03-plaque-vide.txt` |
| `mesures/04-couche-globale.py` | luminance / densité / palette, barre d'onglets, bandeau de relance, 2ᵉ résolution | `mesures/04-couche-globale.txt` |
| `mesures/05-fiches-autorite.py` | fiches des parties nominales de l'autorité (pour le tour suivant) | `mesures/05-fiches-autorite.txt` |

Chaque script imprime la taille des images qu'il ouvre, déduit la racine du dépôt de son propre
chemin (aucun chemin personnel écrit dans ce dépôt public) et porte son contrôle positif ; `00` et
`02` portent en plus un contrôle négatif. **Aucun chiffre de ce rapport ne vient d'une estimation à
l'œil** ; la seule affirmation non mesurée est signalée comme telle (§6.4, absence de filet or sur
l'assise des tabourets).
