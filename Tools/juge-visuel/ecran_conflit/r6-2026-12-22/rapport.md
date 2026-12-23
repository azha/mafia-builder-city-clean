# Juge visuel ⊥ — ㉙ Le conflit — r6 — 2026-12-22

Juge à contexte vierge. N'a lu ni `Assets/Scripts`, ni les notes d'implémentation, ni les
rapports r1-r5. Référence : `ecran_conflit/reference-1080x2102.png` (cadre 59). Captures :
`planches-client2-2026-12-22/planche_le_conflit_design_system_1080x{2400,1920,1920_bas}.png`.
**Chaque nombre de ce rapport est produit par un script de `mesures/` et collé dans
`mesures/sorties.txt`** (529 lignes, 12 scripts + outils.py). Aucun chiffre « estimé à l'œil » n'y figure.

## Verdict : NON APPROUVÉ

Le squelette, la palette, les boîtes et les contrastes sont justes au pixel ; ce qui se lit
par-dessus ne l'est pas — le blason de famille a perdu sa silhouette **et** son initiale, et la
phrase de décision a perdu ses emphases.

Le verdict repose sur **B1, B2, B4 et B7**, qui ne dépendent d'aucune interprétation : quatre
écarts de forme mesurés sur la même image, à boîte identique. Les quatre écarts de **mots**
(A1, B3, B5, B6) sont consignés mais **à confirmer avant correction** : ils peuvent venir d'une
décision éditoriale amont (voir §6.1).

## Contrôle positif — ce que l'instrument trouve ÉGAL

| grandeur | réf | jeu (1080×2400) | delta | script |
|---|---|---|---|---|
| largeur d'image / rapport X | 1080 | 1080 | ×1,000 | 01 |
| sous-titre, **chaîne identique**, largeur d'encre | 827 px | 828 px | +0,1 % | 04 |
| sous-titre, hauteur de capitale | 19 px | 19 px | 0 | 04 |
| titre, hauteur de capitale | 32 px | 33 px | +1 px | 04 |
| couleur de la plaque crème (médiane 40×40) | (242,236,224) | (242,236,224) | 0/0/0 | 05 |
| hauteur / largeur de la plaque crème | 198 / 980 px | 195 / 988 px | −3 / +8 px | 05 |
| portrait de la plaque : disque | 123×122 px, (221,211,192) | 122×122 px, (221,211,192) | 1 px, 0/0/0 | 10 |
| fond de page (médiane 24×24) | (28,22,16) | (30,22,16) | 2/0/0 | 02 |
| remplissage de carte non sélectionnée / sélectionnée | (36,28,20) / (46,33,20) | (34,28,22) / (46,34,22) | ≤2/≤1/≤2 | 02 |
| boîte du médaillon de famille | 94×108 px | 94×108 px | 0 | 03 |
| boîte du badge · épaisseur et couleur du liseré | 171×51 px · 3 px · (138,106,34) | 170×48 px · 3 px · (138,106,34) | 1/3 px · 0 · 0/0/0 | 06 |
| boîte du bouton CTA · liseré or | 980×105 px · (90,74,42) | 978×106 px · (90,74,42) | 2/1 px · 0/0/0 | 07 |
| contraste du titre / du sous-titre | 13,39:1 / 5,19:1 | 13,51:1 / 5,23:1 | +0,9 % / +0,8 % | 07 |
| couleur de l'encre la plus sombre du texte de la plaque | (42,33,24) | (42,34,22) | 0/1/2 | 06b |
| mot « envoie » (romaine des 2 côtés), chasse | 110 px | 110 px | **0** | 06b |
| mot « chez » / « On » (romaine des 2 côtés), chasse | 76 / 48 px | 75 / 47 px | −1 px | 06b |
| mots « La » / « Coil, » (**gras des 2 côtés**), chasse | 44 / 82 px | 43 / 81 px | −1 px | 06b |
| centre X du cadran de chaleur | 539,5 | 539,5 | 0 | 07b |
| palette : part de la plaque crème | 15,3 % | 15,9 % | +0,6 pt | 07 |
| largeur des cartes, aux 3 captures | — | 988 px = 91,5 % ×3 | identique | 08 |

**Validation de la référence** : `rendre-tel.py … 59 … 3.6` relancé sur `ecrans-brennar-6.html`
(atelier `c4612ce2dcaa59bd1fa0a87243be27707bb4f801`) rend un PNG de sha256
`3f66a7249e393e12dc2cdf01df73ac724b459e7d1175c4b721fe06dbae2e10eb`, **identique octet pour
octet** au `reference-1080x2102.png` du dossier. Étiquette du cadre 59 relue par son texte :
« Le premier coup — on n'a jamais croisé personne ». ⚠ Le `dossier.md` (08/10) annonce
`fd52288d…` et l'atelier `5240cec` : **le dossier est périmé sur ce point** ; la référence sur
disque est bien le cadre 59 **courant**.

## 0. L'écran, tel que la maquette le dit

**But** : choisir ce soir une famille rivale et l'homme qu'on y envoie, puis l'envoyer sans
retour possible.
**Ordre de lecture** : (1) la plaque crème — seul aplat clair d'un écran brun-noir, 15,3 % de
l'aire du corps — qui dit la décision en une phrase ; (2) le titre sérif doré et son sous-titre ;
(3) la liste des quatre familles, dont la première porte un liseré or et le badge « CE SOIR » ;
(4) le bandeau bleuté du bas : réplique en italique, puis le bouton.
**Zones** : HUD + décor · bande de titre brune (170 px) · plaque de la décision (198 px) ·
label de section · liste de 4 cartes (162-171 px, gouttières 16/20/20) · bandeau d'action.
**Traits d'identité** : le **blason** (écu à pointe basse) portant l'initiale de la famille ·
la plaque crème unique · les **emphases en gras** qui portent le qui, le chez-qui et le quoi ·
le label de section en petites capitales **très espacées** · le rouge sourd réservé à la cible.

## 4. Lecture globale — l'écran en jeu se lit-il comme la maquette ?

Oui pour la charpente, non pour l'identité. Le but reste lisible et l'ordre de lecture est
conservé : la plaque crème attrape l'œil en premier, le titre ensuite, la liste puis le bouton.
La couche globale est remarquablement fidèle — palette à 0,6 point près, plaque crème et
portrait au RGB exact, badge et CTA aux mêmes boîtes et au même liseré, contrastes égaux à 1 %.

Ce qui a bougé est ce que l'œil lit *par-dessus* cette charpente, et une seule cause de forme
en explique l'essentiel : **les parties sont aux bonnes places, mais leur dessin intérieur a
été simplifié**. Le **blason** garde sa boîte au pixel (94×108 des deux côtés) et perd sa
silhouette : la pointe basse devient un coin arrondi (dernière ligne d'encre 20 px → 74 px),
et l'initiale — 369 à 462 px d'encre selon la carte — tombe à **0** sur les quatre. Quatre rectangles bruns identiques et vides (les quatre cartes mesurées), que l'œil lit comme un visuel non
chargé : c'est le trait d'identité le plus coûteux de l'écran. La **plaque** garde sa boîte et
perd ses trois gras : « Lt. Kest » et « leurs installations » passent en romaine, si bien que
la phrase de décision n'a plus de relief et que seul « La Coil » ressort — la hiérarchie interne
de la phrase est inversée. Le **label de section** garde sa place et perd son dessin : +35 % de
hauteur de capitale, −23 % d'interlettrage, et 6 px au lieu de 34 sous la plaque — de libellé
discret il devient un titre qui concurrence le vrai.

Viennent ensuite quatre changements de **mots** — titre, badge, CTA, réplique — dont trois
retirent « ce soir ». Le badge est le seul qui change un **sens** : la maquette dit « CE SOIR »
(la famille choisie pour ce soir), le jeu dit « EN COURS », alors que les quatre familles
affichent « on n'a jamais croisé leur route » et que le bouton « L'ENVOYER » est actif. 4/4
désigne une décision éditoriale unique, pas quatre défauts : à confirmer avant de corriger.

## 3. Écarts — 1 A, 7 B, 10 C

A = BLOQUANT · B = MAJEUR · C = MINEUR (taxonomie A/B/C du ruling user 07/10 : A et B corrigés
fidèlement, C consignés sans tour de juge).

| # | partie (id) | classe | réf | jeu | delta | script | note |
|---|---|---|---|---|---|---|---|
| A1 | `L1.badge` | **BLOQUANT** | « CE SOIR » | « EN COURS » | boîte 171×51 → 170×48, liseré 3 px et (138,106,34) **identiques** : seul le mot change | 06, 09 | « EN COURS » n'est pas un mot de cet écran : **1 occurrence** dans `ecrans-brennar-6.html`, au **cadre 169** (écran ㉚) — 2 dans l'atelier, la seconde étant le jumeau `-sans-pastilles` de la même page ; **0** dans les cadres 54-66 ; « CE SOIR » est aux cadres 54, 59, 60, 61, 65. Contredit les 4× « on n'a jamais croisé leur route » et le CTA actif. **Même cause probable que B3/B5/B6 — §6.1.** |
| B1 | `L*.medaillon` forme | MAJEUR | écu, pointe basse | carré arrondi | pleine largeur jusqu'à **67 %** de la hauteur (les 4 cartes) → **90-91 %** ; dernière ligne d'encre **20-22 px (21-23 %)** → **74-78 px (79-83 %)** | 03 | profil de largeur ligne à ligne, imprimé en entier, pour **4 cartes × 2 images**. Témoin : carte 2, non sélectionnée des 2 côtés. |
| B2 | `L*.medaillon` initiale | MAJEUR | « C » / « T » / « G » / « S » dorés | rien | encre interne **406 / 369 / 462 / 434 px → 0 / 0 / 0 / 0** | 03 | les **quatre** cartes sont mesurées des deux côtés : partie ABSENTE partout. |
| B4 | `P.plaque` emphases | MAJEUR | « Lt. », « Kest », « leurs », « installations. » en gras | en romaine | **chasses 48→41, 84→73, 95→84, 246→217 px** (−12 à −15 %) | 06b | mesuré contre « envoie »/« chez » (romaine des 2 côtés : **110/110**, 76/75) et « La »/« Coil, » (**gras des 2 côtés** : 44/43, 82/81) ⇒ le jeu sait rendre le gras, il ne le met pas là. L'encre corrobore et discrimine en trois paquets (rapport jeu/réf, fenêtres de 28 px des 2 côtés) : romaine des 2 côtés **0,69-0,75** (le plancher d'anti-crénelage du jeu), gras des 2 côtés **0,82-0,88**, les quatre emphases **0,46-0,49**. Mais c'est la **chasse**, insensible à ce plancher, qui tranche. |
| B7 | `S.label` | MAJEUR | cap. **17 px**, 634 px de large | cap. **23 px**, 658 px | **+35 %** de capitale ; ramené à 17 px de capitale, le label du jeu ferait **486 px contre 634** = **−23 %** d'interlettrage ; **+81 % d'encre** (4 304 → 7 776 px) | 04 | et collé à la plaque : **34 px → 6 px (−82 %)** (05). |
| B3 | `T.titre` | MAJEUR | « Le coup de ce soir » | « Le prochain coup » | capitale égale (32→33 px) ⇒ c'est le mot, pas la taille | 04, 09 | « Le prochain coup » : **0 occurrence** dans les **25** pages HTML de l'atelier. **À confirmer — §6.1.** |
| B5 | `B.cta` libellé | MAJEUR | « L'ENVOYER CE SOIR », 408 px | « L'ENVOYER », 225 px | boîte du bouton **inchangée** (980×105 → 978×106) | 10, 09 | « L'ENVOYER CE SOIR » : 9 occurrences dans l'atelier ; « L'ENVOYER » seul n'est pas comptable (c'en est une sous-chaîne) — l'écart est le retrait de « CE SOIR », pas un mot neuf. **À confirmer — §6.1.** |
| B6 | `B.replique` | MAJEUR | « …Je pars ce soir, on saura demain. » — 2 lignes (884 + 152 px) | « …J'y vais, on saura demain. » — 1 ligne (939 px) | — | 10, 09 | « J'y vais » : **0 occurrence** dans l'atelier ; « Je pars ce soir » : 7. **À confirmer — §6.1.** |
| C1 | `L.liste` gouttières | MINEUR | 20 / 20 px | 14 / 14 px | −6 px (−30 %) | 02 | la 1re gouttière de la réf (16 px) est mesurée sous le liseré or de la carte sélectionnée. |
| C2 | `L*.carte` hauteur | MINEUR | 162 / 162 / 163 px | 167 / 167 / 167 px | +5 px (+3,1 %) | 02 | |
| C3 | `T.bande` | MINEUR | bande 170 px ; titre→sous-titre 23 px | bande 207 px ; 5 px | **+22 %** de bande, **−78 %** d'écart interne | 10, 04 | bloc de texte resserré **et** remonté dans une bande plus haute : **88 px** de vide sous le sous-titre contre **37**. N'a pas changé l'ordre de lecture. |
| C4 | retrait gauche | MINEUR | x=51 (écran), x=211/213 (carte) | x=47, x=204/206 | −4 px / −7 px | 04, 10 | systématique et de même signe ⇒ une marge de conteneur, pas 5 défauts. ≤1,5 % de 1080 : à la limite de la tolérance. |
| C5 | `S.label` → carte 1 | MINEUR | 24 px | 18 px | −6 px (−25 %) | 05 | identique aux trois captures. |
| C10 | `T.liseré` → `P.plaque` | MINEUR | 36 px (liseré y=607 → plaque y=643) | 10 px (715 → 725) | −26 px (−72 %) | 05 | même famille que B7 et C5 : le bloc plaque/label/liste est remonté contre ce qui le précède. |
| C6 | `L1` sous-nom | MINEUR | « la ferraille, à / Spine » sur **2 lignes** (3 bandes dans la carte) | sur **1 ligne** (1 bande) | — | 10 | conséquence d'une colonne de contenu plus large ; les cartes 2-4 sont sur 1 ligne des deux côtés. |
| C7 | `B.cta` texte, `B.note` | MINEUR | capitale du libellé 26 px ; note « pas de rappel possible » 259 px | 28 px ; 280 px | +7,7 % ; **+8,1 % à chaîne identique** | 10 | la note est la même chaîne des deux côtés : l'écart est une taille, pas un mot. |
| C8 | `H.cadran` | MINEUR | ⌀ **194 px** ; « CHALEUR » capitale 17 px | ⌀ **184 px** ; capitale 14 px | −10 px (−5,2 %) ; −3 px (−18 %) | 07b | « CHALEUR » est **dans** le cadran des deux côtés (une bbox naïve de l'or le faisait croire débordant : contrôle négatif imprimé). **Chrome partagé** (AppShell) : le `dossier.md` déclare lui-même le HUD de la réf périmé. |
| C9 | `H.losange` | MINEUR | absent | losange or, x=540, y 215..231, sous l'anneau (bas y=201) | EN TROP | 07b | chrome partagé, idem. |
| — | décor de scène | ASSUMÉ | — | — | — | — | `dossier.md` §Écarts assumés (`feat/decor-de-scene`) — rendu proprement, aucun trou. |
| — | valeurs du HUD (ARGENT, JOUR, « Tiède ») | ASSUMÉ | « 24 850 € », « JOUR 12 / Plein jour », bloc serif de 30 px | tirets / absent | — | 07b | compte sans session : DONNÉES, pas une forme. **Aucun libellé de repli technique visible** (pas de clé brute, pas de `???`). |
| — | noms de fiction et « Lt. Kest » | ASSUMÉ | — | identiques | — | — | §C-2 du mandat. |
| — | barre d'onglets EMPIRE/FAMILLE/FILIÈRE/PLUS | ASSUMÉ | hors gabarit (le `.tel` 9:17,5 la coupe) | 646 px = 59,8 %, marge basse 58 px | — | 10 | chrome du shell, hors du gabarit de référence ; rien de coupé. |
| — | famille de police | ARBITRAGE | DejaVu Serif / DejaVu Sans (`fc-match`, dossier §Polices) | indécidable depuis l'image | chasses romaines identiques (110/110) ⇒ compatible | 06b | non corrigible côté client. |

## 5. Autres résolutions

- **1080×2400** — capture principale. **4 cartes entières sur 4** au-dessus du bandeau
  (frontière y=1895) ; barre d'onglets entière (encre y 2320-2341, marge basse 58 px) ;
  **0 px** clair dans la gouttière droite ⇒ pas de barre de défilement : rien à défiler,
  rien de coupé.
- **1080×1920 (arrivée)** — **tient**. **2 cartes entières, la 3ᵉ tronquée à 156 px au lieu de
  167, la 4ᵉ non rendue** : c'est le pli de défilement, pas une coupe — la barre de défilement
  est présente (**3 280 px** clairs en x 1070-1079, contre **0** à 2400) et la capture « bas »
  montre les quatre cartes. Largeur de carte **988 px = 91,5 %**, identique aux trois captures
  (⚠ une mesure naïve l'annonçait à 95,3 % : elle prenait la barre de défilement pour le bord
  de la carte — corrigé dans 08).
- **1080×1920 (défilé)** — **tient**. 4 cartes entières (167 px), gouttières 15/14/15 px,
  bandeau et CTA intacts, rien hors cadre, ordre de lecture conservé après reflux.
- **Aucun écart propre à une résolution.** B7 et C5 sont **mesurés aux trois captures** (05) :
  plaque → label = **6 px** et label → carte 1 = **18 px** à 2400, à 1920 arrivée et à 1920
  défilé, contre 34 et 24 px en réf. Ce n'est donc pas un défaut de reflux.

## 6. Ce que je n'ai pas pu vérifier

1. **D'où viennent les quatre libellés changés (A1, B3, B5, B6).** Les quatre vont dans le même
   sens — retrait de « ce soir » (titre, CTA, réplique) et remplacement du badge. 4/4 ressemble
   à **une** décision éditoriale amont, pas à quatre défauts de rendu. Si la pile sert ces mots,
   l'écart est en amont du client et relève de l'**ARBITRAGE**. *Mesure hors image* : chercher
   les clés servies dans `string_table` au SHA de la pile, et demander si un ruling a retiré
   « ce soir » depuis le 08/10. **⇒ À confirmer avant toute correction.**
2. **L'état réel derrière « EN COURS ».** Si un engagement est vraiment en vol, la capture n'est
   pas l'homologue du cadre 59 et c'est le reste de l'écran (4× « on n'a jamais croisé leur
   route » + CTA actif) qui serait faux. *Mesure* : une capture sur compte neuf sans engagement,
   et `GET /v1/me/engagements` au moment de la capture.
3. **La police embarquée.** Indécidable depuis une image ; les chasses romaines identiques au
   pixel (110/110, 76/75) l'argumentent sans le prouver. *Mesure* : `fc-match` sur la machine de
   rendu et la liste des TTF embarquées côté client.
4. **L'animation.** Une seule capture par état : rien à comparer à T et T+1 s, donc **où tombe
   l'image figée** n'est pas jugeable. La source ne déclare **aucune** règle `animation` sur
   `.cfl6` (0 sur 57 règles ; 290 `@keyframes` dans la page, aucune sur cet écran). ⚠ Le
   `dossier.md` porte « animation : AUCUNE sur un nouvel écran (ruling 2026-08-27) » : **c'est
   la version périmée du ruling** — le mandat (§Pièges connus) dit que le ruling du SOIR du
   27/08 a rétabli l'animation sur les écrans neufs. **J'applique le mandat** : aucun pixel qui
   bouge n'est classé en écart ici.
5. **Le dossier est périmé** sur la référence (sha256 et commit d'atelier), sur les captures
   (« NON FOURNI » alors que trois planches existent) et sur la doctrine d'animation. J'ai
   re-rendu la référence pour trancher le premier point ; les deux autres restent à remettre à
   jour par le propriétaire de l'écran.
6. **Format du rapport.** `dossier.md` impose une table `F1 | gravité | DÉJÀ APPLIQUÉ/NOUVEAU`.
   Je n'ai **pas** pu la remplir : la colonne « DÉJÀ APPLIQUÉ » suppose la lecture des rapports
   précédents, que le même dossier m'interdit (§« Ce qui n'est pas fourni »). J'ai donc suivi
   le format du **mandat** (`.claude/skills/juge-visuel/mandat-juge.md`), qui est LA méthode.
   Les deux formats se contredisent : à trancher par le propriétaire du dossier.
7. **Contraste du label de section** : 4,43:1 en réf, 4,34:1 en jeu — tous deux sous 4,5:1. Le
   jeu copie la maquette : ce n'est pas un défaut client, mais si la doctrine range ce label en
   « petit texte », **la maquette elle-même est en défaut**. À trancher par la DA.
8. **Le chrome partagé (C8, C9)** : jugé ici parce qu'il est visible, mais sa référence est
   déclarée périmée par le dossier lui-même. Son juge est l'écran propriétaire du HUD.
9. Les états 60, 62, 63, 64 n'ont **pas** été capturés : seul le cadre 59 a un homologue (j'ai
   rendu 60/62/63/64 pour vérifier qu'aucun n'est l'homologue de la capture — 62 et 63 sont des
   écrans de liste, sans plaque ni cartes de famille). Le cadre 61 est inatteignable côté client
   (décision L4) — non jugé, conformément au dossier.

## Annexes

### 1. Correspondance des repères

| | px de l'image | largeur CSS | facteur | rapport |
|---|---|---|---|---|
| RÉFÉRENCE (cadre 59) | 1080 × 2102 | 300 | ×3,6 | — |
| CAPTURES 1080×2400 / 1920 | 1080 | 300 | ×3,6 | **X : ×1,000** |

En Y la référence est un gabarit 9:17,5 : **aucune ordonnée absolue n'est comparée**. Toute
mesure verticale est soit une **hauteur d'objet**, soit un **écart entre deux repères de la même
image**, soit un **%**. Repères d'ancrage : bas de la plaque crème (réf y=840 / jeu y=919),
haut de la carte 1 (919 / 970), frontière corps→bandeau bas (1780 / 1895), liseré bas de la
bande de titre (604 / 711).

### 2. Fiches de la référence (cadre 59)

| id | catégorie | bbox px | % largeur | forme / remplissage | texte |
|---|---|---|---|---|---|
| `H.cadran` | jauge | ⌀194, centre (539,5 ; 121,5) | 18,0 % | anneau or | « Tiède » cap. 30, « CHALEUR » cap. 17 |
| `T.bande` | bande | y 434..603, h=170 | — | brun (32,24,15), liseré bas (61,48,36) | — |
| `T.titre` | titre | (51,479,506,520) | 42,2 % | — | cap. 32, contraste 13,39:1 |
| `T.soustitre` | texte | (51,543,877,566) | 76,6 % | — | cap. 19, contraste 5,19:1 |
| `P.plaque` | plaque | x 50..1029, y 643..840 | 90,7 % | aplat (242,236,224) | 2 lignes, h 29 / 27 |
| `P.portrait` | médaillon | (89,679,211,800) | 11,4 % | disque (221,211,192) | — |
| `S.label` | texte | (52,874,685,895) | 58,7 % | — | cap. 17, contraste 4,43:1 |
| `L1..L4.carte` | carte | x 50..1029/1032 ; h 171/162/162/163 | 90,7 % | (46,33,20) sél. / (36,28,20) | — |
| `L*.medaillon` | blason | 94×108 | 8,7 % | **écu** : plein jusqu'à 67 %, pointe 20 px | initiale 369 px d'encre |
| `L1.badge` | badge | (824,979,994,1029) 171×51 | 15,8 % | liseré or 3 px (138,106,34) | « CE SOIR » |
| `B.bandeau` | bande | y 1780.. | — | bleuté (20,26,33) | — |
| `B.replique` | texte | 2 lignes, 884 + 152 px | 81,9 / 14,1 % | italique | — |
| `B.cta` | bouton | 980×105, liseré (90,74,42) | 90,7 % | — | libellé or 408 px, cap. 26 |
| `B.note` | texte | (727,1980,985,2002) | 24,0 % | — | « pas de rappel possible », 259 px |

Couche globale : palette (y 430-1640) (37,28,20) 37,8 % · (33,25,17) 17,2 % · (53,41,29) 16,0 % ·
**(205,196,181) 15,3 %** · (28,21,15) 10,1 % · (35,28,20) 3,6 %.

### 3. Fiches de la capture (1080×2400) — mêmes parties, écarts en gras

| id | bbox px | % largeur | écart |
|---|---|---|---|
| `H.cadran` | ⌀**184**, centre (539,5 ; 109,5) | 17,0 % | **C8** ; « Tiède » absent (DONNÉES) |
| `T.bande` | y 504..710, h=**207** | — | **C3** |
| `T.titre` | (48,551,464,593) | 38,6 % | **B3** ; cap. 33, contraste 13,51:1 |
| `T.soustitre` | (47,598,874,622) | 76,7 % | ÉGAL (cap. 19, 828 px) |
| `P.plaque` | x 46..1033, y 725..919 | 91,5 % | ÉGAL |
| `P.portrait` | (86,761,207,882) | 11,3 % | ÉGAL |
| `S.label` | (49,925,706,952) | 60,9 % | **B7** ; cap. 23, contraste 4,34:1 |
| `L1..L4.carte` | x 46..1033 ; h 167 ×4 | 91,5 % | **C1, C2** |
| `L*.medaillon` | 94×108 | 8,7 % | **B1, B2** : plein jusqu'à 90-91 %, base 74 px, initiale **0 px** |
| `L1.badge` | (832,1029,1001,1076) 170×48 | 15,7 % | **A1** ; liseré et couleur égaux |
| `B.bandeau` | y 1895.. | — | (22,28,34), ÉGAL |
| `B.replique` | 1 ligne, 939 px | 86,9 % | **B6** |
| `B.cta` | 978×106, liseré (90,74,42) | 90,6 % | boîte ÉGALE ; **B5** sur le libellé (225 px), **C7** sur la capitale (28) |
| `B.note` | (708,2034,987,2057) | 25,9 % | **C7** : même chaîne, 280 px |
| `N.onglets` | (208,2320,853,2341) | 59,8 % | EN TROP vs gabarit — ASSUMÉ (chrome du shell) |
| `H.losange` | x≈535-545, y 215..231 | — | **C9** EN TROP |

Couche globale : palette (y 505-1700) (35,28,22) 39,4 % · (34,23,15) 19,9 % ·
**(206,198,182) 15,9 %** · (54,42,29) 15,0 % · (28,20,15) 6,5 % · (33,28,22) 3,2 %.

### 4. Scripts — `mesures/`, sorties collées dans `mesures/sorties.txt`

| script | ce qu'il mesure | contrôles |
|---|---|---|
| `outils.py` | médiane de fenêtre, luminance/contraste WCAG, profils, bbox d'encre | chaque ouverture imprime la taille de l'image |
| `01-reperes.py` | échelle X, bords, frontières | + largeurs 1080/1080 ; − hauteurs 2102/2400 |
| `02-cartes.py` | bbox, hauteurs, gouttières, remplissages des 4 cartes | + fond de page ; − « exactement 4 runs » |
| `03-medaillon.py` | forme (profil de largeur **imprimé en entier**) et initiale, **4 cartes × 2 images** | + boîte 94×108 égale ×8 ; − initiale trouvée sur les 4 cartes de la réf |
| `04-textes.py` | capitales, chasses, retraits, interlettrage du label, rythme du titre | + sous-titre, chaîne identique : 827/828 px |
| `05-rythme.py` | plaque crème, liseré→plaque, plaque→label→carte, **aux 4 images** | + couleur de plaque égale ; − 0 plaque dans la bande de titre |
| `06-plaque-badge-cta.py` | lignes de la plaque, badge (fenêtre serrée), CTA par son liseré | + liseré 3 px et (138,106,34) des 2 côtés |
| `06b-graisse-mots.py` | **graisse mot par mot** : chasse, rapport d'encre jeu/réf, balayage de seuil | + « envoie » 110/110 et rapport 0,69 ; − « La »/« Coil, » gras des 2 côtés, rapport 0,82-0,88 |
| `07-bandeau-cta-contraste.py` | bandeau bas, CTA, contrastes, palette | + liseré or (90,74,42) identique |
| `07b-cadran.py` | cadran par **cohérence cercle** (diamètre vertical = corde) | + centre X 539,5 ; − bbox naïve de l'or (320×214 côté jeu) |
| `08-autres-resolutions.py` | cartes entières/tronquées, onglets, défilement | + 91,5 % aux 3 captures ; − 2/4 à 1920 contre 4/4 défilé |
| `09-source.py` | occurrences dans les 25 pages de l'atelier, `@keyframes` | + « CE SOIR » > 0 ; − chaîne inventée = 0 partout |
| `10-fiches.py` | portrait, bande de titre, libellé CTA, note, réplique, onglets | + portrait identique ; − bande de titre, connue différente |

Reproductible par `cd <…>/r6-2026-12-22/mesures && python3 -I 0N-….py`.
