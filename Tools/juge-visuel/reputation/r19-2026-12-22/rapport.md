# Juge visuel ⊥ — ㊲ La réputation (`reputation`) — r19 — 2026-12-22

Juge à contexte vierge. Références lues : `reference-1080x2102.png` (nominal, cadre 120),
`reference-derive-1080x2102.png` (cadre 121), `reference-indetermine-1080x2102.png` (cadre 144).
Captures jugées : `passe-complete-2026-12-22/002-screen-b3-reputation-1080x2400.png`,
`…-1080x1920.png`, `004-screen-b3-reputation-t1s-1080x1920.png`.
Aucun rapport de juge antérieur, aucun `constats-a-rejuger*.md`, aucun code Unity, aucun historique
git n'a été ouvert. Tous les chiffres de ce rapport sortent des scripts de `mesures/`.

## Verdict : NON APPROUVÉ

Le squelette est au pixel près — mais trois contenus de la maquette ne sont pas rendus : le
3ᵉ compteur (**ENFREINTES**), le **kicker** et les **trois lignes de corps** du panneau
d'explication ; l'écran dit donc moins que la maquette, la boîte du bas reste vide aux deux tiers,
et les sous-titres des quatre vertus passent sous le seuil de lisibilité que la maquette tenait.

**Comptes : A = 3 · B = 1 · C = 10** (A/B = ce qu'un joueur perçoit ; C = pixel ou nuance).

## Contrôle positif — ce que l'instrument trouve ÉGAL

Repère : le panneau à liseré or fait **1627 px de haut dans les 3 images** (mes. 01) et la largeur
est 1080 partout ⇒ les y sont comparables en px bruts après l'offset
(REF y0=452 · JEU-2400 y0=731 · JEU-1920 y0=251 ; dx = −3 px).

1. Hauteur du panneau : **1627 px** réf = jeu (01) — écart 0.
2. Filet or sous la plaque de titre : y_panneau **211→218** des deux côtés (02, 06) — écart 0.
3. Couleur du liseré or : **(176,141,62)** réf vs **(176,141,61)** jeu (06) — Δ1.
4. Couleur des liserés de sous-panneaux : **(42,54,72)** vs **(42,53,73)** (06) — Δ1.
5. Titre « Le miroir » : hauteur d'encre **47 px** des deux côtés, or **(242,201,107)** vs
   **(242,201,106)** (08) — Δ1.
6. Libellé du CTA : hauteur **29 px**, largeur **610 → 606 px** (0,7 %), même or (08).
7. Chiffres des tuiles : cyan **(127,212,217)** identique, hauteurs **39** et **41 px**
   identiques (12).
8. Libellés des tuiles : **(138,151,156)**, hauteur **18 px**, largeurs 233→234 et 154→155 px (12).
9. Les 4 rangées : **2 lignes de texte chacune** des deux côtés ; hauteurs d'encre
   21/20 · 21/19 · 22→23/20 · 26→27/16→17 ; titres **(185,173,146)** identiques (09).
10. « Il vous écoute » : hauteur **26 px**, largeur **240 → 242 px**, vert **(125,179,106)**
    identique (13).
11. Titre de la boîte d'explication : **(234,224,200)** identique, largeur 613 → 607 px (1 %) (08).
12. Avatar — teint **(185,173,146)** et col **(234,224,200)** identiques (13).
13. Contrastes des textes principaux : 11,94→11,55 · 8,37→8,19 · 6,26→6,43 · 8,02→8,19 ·
    13,70→13,85 · 11,22→11,44 (16) — tous à ≤ 0,4 près.
14. Rythme des boîtes (06) : plaque 29→28 · tuiles 250→251 · carte 396→398 · bas de carte
    1159→1161 · boîte d'explication 1195→1197 — tous à ≤ 3 px.

## 0. L'écran, tel que la maquette le dit

**But** : se voir dans le miroir que tient un lieutenant — combien de règles on lui a données,
combien il en a *absorbées*, combien on en a soi-même enfreintes — et comprendre pourquoi il n'est
**pas encore jugeable**.

**Ordre de lecture** : (1) la plaque **« Le miroir »** en or serif, seul texte chaud et le plus
grand de l'écran ; (2) la **rangée de trois compteurs** cyan — trois nombres sur fond sombre, le
seul endroit saturé ; (3) la **carte principale** à deux colonnes : le portrait encadré d'or à
gauche, les **quatre vertus** à droite ; (4) le **panneau d'explication** qui tranche le malentendu
(« pas jugeable » ≠ « moyen ») ; (5) le **CTA** or en bas, pleine largeur.

**Zones** : bandeau de chrome (argent / médaillon de chaleur / jour) · plaque de titre + filet or ·
3 tuiles de compteurs · carte à deux colonnes (plaque portrait + 4 rangées à pastille) · panneau
d'explication (kicker, titre, corps) · CTA.

**Traits d'identité** : ① le **triptyque de compteurs** (données / absorbées sur 4 / enfreintes) ;
② le portrait **encadré d'or** avec son verdict d'une ligne en couleur (vert « Il vous écoute »,
orange « Il se ferme », or « Il se tient à carreau ») ; ③ les **quatre vertus** à pastille, éteintes
ou allumées, qui sont la jauge réelle ; ④ le **panneau d'explication** qui porte l'argument
éditorial de l'écran ; ⑤ la palette bleu nuit + or + un seul accent (cyan des nombres).

## 4. Lecture globale — l'écran en jeu se lit-il comme la maquette ?

Oui pour la charpente, non pour le propos. Le panneau, ses six boîtes, son filet or, ses couleurs et
ses hauteurs de capitale sont **superposables à la maquette** (14 grandeurs égales ci-dessus) ; la
palette et la luminance du panneau sont les mêmes (luminance moyenne 31,7 → 29,6 ; densité d'encre
8,06 % → 7,45 %, mes. 14). Les quatre vertus, le portrait, le verdict vert, le CTA : tout y est, à la
bonne place.

Mais **le triptyque de compteurs est devenu un diptyque** : la maquette pose 3 tuiles de 312 px, le
jeu 2 tuiles de 481 px (mes. 03). Le compteur manquant est **ENFREINTES** — celui qui, dans l'état
« dérive », affiche le `01` qui justifie l'écran entier. Un joueur ne peut pas savoir qu'il manque,
et c'est précisément ce qui le rend grave : l'écran se lit comme s'il n'y avait que deux grandeurs.

Et **le panneau du bas est vide aux deux tiers** : sur les cinq lignes de la maquette (kicker +
titre + 3 lignes de corps), seul le titre est rendu ; la boîte garde sa hauteur (267 → 259 px) et son
encre tombe de **11,44 % à 3,96 %** (14), laissant ~160 px de vide sous le titre. L'argument
éditorial — « ses quatre voyants sont éteints parce qu'il n'a **rien pris de vous** », «
indéterminé, jamais au milieu d'une jauge » — n'est pas à l'écran : 0 pixel d'encre, luminance
maximale 20/255 (05). La zone n'est pas sombre, elle est vide.

Les trois écarts de tête, par impact perçu : **① la tuile ENFREINTES absente**, **② le corps du
panneau d'explication absent**, **③ le kicker absent**. Vient ensuite un écart de **lisibilité**
(B1) : les sous-titres des quatre vertus (« la comptabilité tenue », « la justice envers les
siens »…) tombent de 4,63:1 à **3,72:1** contre leur fond, le même signe sur les quatre — la
maquette tenait le seuil AA 4,5:1, le jeu passe dessous. Tout le reste tient de la nuance.

Point demandé explicitement — **le défilement**. Sur les captures livrées : **aucun indice**. Pas de
barre de défilement (l'instrument sait en voir une : il sort les colonnes de liseré 18-21 / 46-49 /
1030-33, mes. 11), rien sous le panneau (0 % d'encre), rien de coupé, et le panneau est **identique
au pixel près entre 1080×1920 et 1080×2400** (181 px différents sur 878 580, écart max 26 — mes. 12).
La référence, elle, ne défile pas : son liseré or se referme à y=2076 et le texte sous le cadre
appartient à la légende de la planche d'atelier, hors téléphone (chrome 217 + panneau 1627 + marge
24 = 1868 px dans un cadre de 2102).
**Mais ces captures sont prises écran seul** — et le compte qui compte est celui de la place **sous
chrome** : le panneau de ㊲ a une hauteur **fixe de 1627 px** (identique aux deux résolutions) et se
pose à 43 px du bas. Or, sur les captures sous chrome de la même passe, le chrome haut descend à
**y=289** (037, la capture laissée par le test sous-chrome de ㊲ lui-même) voire **y=334** (040 à
1080×1920), et la barre d'onglets du bas occupe les **88** derniers px (037 et 040). À 1080×1920, il
reste donc **1920 − 334 − 88 = 1498 px** (ou 1543 avec le chrome de 037) pour un panneau qui en
demande **1627** : il manque **85 à 129 px**. ⇒ À cette résolution, sous chrome, l'écran **ne peut
pas** tout montrer d'un coup — il devra défiler ou se faire couper là où la maquette montre tout.
Ce constat est **DÉDUIT** (aucune capture de ㊲ sous chrome n'existe dans cette passe, voir §6.1) :
il est chiffré, pas observé.

## 3. Écarts

| # | partie (id) | classe | gravité | réf | jeu | delta | script | note |
|---|---|---|---|---|---|---|---|---|
| A1 | `tuiles.enfreintes` | **A** | BLOQUANT | 3 tuiles, x=[50,361] [384,695] [718,1029], larg. **312 px** chacune | **2 tuiles**, x=[47,527] [552,1032], larg. **481 px** | 3ᵉ tuile ABSENTE ; les 2 restantes +54 % de large | 03, 17 | trait d'identité ① amputé ; c'est la tuile qui porte `01 ENFREINTES` dans l'état « dérive ». Garde binaire (17) : sur **l'image entière**, le cyan des compteurs **(127,212,217)** ne forme que **2 groupes** (x 256-320 et 742-806, y 1003-1041) — le 3ᵉ compteur n'est pas déplacé ailleurs, il n'existe pas |
| A2 | `explication.corps` | **A** | BLOQUANT | 3 lignes, y_panneau 1339-1427, **15,95 %** d'encre, lum_max 202 | **0,00 %** d'encre, lum_max **20** | texte ABSENT (pas « sombre » : absent) | 05 | contrôle+ du même script : le titre de la boîte est trouvé plein des deux côtés (15,35 % / 15,76 %) |
| A3 | `explication.kicker` | **A** | BLOQUANT | « PAS JUGEABLE » N'EST PAS « MOYEN », y 1228-1243, **13,70 %** d'encre | **0,06 %** | ABSENT | 04, 05 | même cause probable que A2 : le gabarit de la boîte est rendu, ses deux textes secondaires ne le sont pas |
| C1 | `tuiles.fond` | C | MINEUR | halo intérieur : bord **(17,26,33)** → centre **(19,31,40)** | **(13,13,22)** plat du bord au centre | écart bord→centre 4 → **0** ; Δ fond (4,13,11) | 15 | contrôle− : l'aplat de la carte rend 0 des deux côtés ⇒ l'instrument ne fabrique pas de halo |
| **B1** | `rangees.sous-titre` | **B** | MAJEUR | **(122,131,141)**, contraste **4,63:1** | **(105,114,123)**, contraste **3,72:1** | Δ ≈ (17,17,18) **systématique sur les 4 rangées** | 14, 16 | écart de même signe partout ⇒ un token, pas 4 erreurs. **Lisibilité** : la maquette passe le seuil AA 4,5:1 (4,63), le jeu le franchit à la baisse (3,72) sur les 4 sous-titres — « lisibilité » est dans la liste A/B du ruling du 07/10, donc B et non C. Mesuré au 75ᵉ ET au 90ᵉ centile : même plateau, ce n'est pas une frange d'anti-crénelage |
| C3 | `rangees.boite` | C | MINEUR | boîtes y 548-649 / 663-764 / 779-879 / 894-995, **h=102** | 521-614 / 628-721 / 735-828 / 843-935, **h=94** | −8 px de hauteur (1,0 % de la carte), bloc 27 px plus haut | 07, 09 | gouttière 14 px identique des deux côtés |
| C4 | `plaque.sous-titre` | C | MINEUR | y 137-176 ; écart titre→sous-titre **29 px** | y 148-187 ; écart **37 px** | +11 px / +8 px | 08 | le titre, lui, n'a bougé que de +3 px ⇒ c'est l'interligne du bloc, pas la boîte |
| C5 | `explication.titre` | C | MINEUR | y 1269-1307 (74 px sous le haut de boîte) | y 1250-1284 (53 px) | −19 px | 08 | conséquence géométrique de A3 : sans kicker, le titre remonte |
| C6 | `portrait.avatar` | C | MINEUR | tête 133×127 px, buste 110×62 | tête 141×138, buste 121×78 | +6 à +25 % selon la pièce | 13 | teint et col identiques au canal près |
| C7 | `textes.chasse` | C | ARBITRAGE | légende du portrait larg. **226 px** (h=18) ; chiffre de tuile larg. 69 px | **247 px** (h=19) ; 66 px | +9 % / −4 % à hauteur de capitale égale | 08, 12, 13 | famille de police différente (maquette : Noto via Chrome ; client : DejaVu) — non corrigible côté client |
| C8 | `panneau.largeur` | C | MINEUR | x=[21,1058], larg. **1038** ; CTA y 1500-1595 | x=[18,1061], larg. **1044** ; CTA y 1496-1592 | +6 px (0,58 %) ; CTA 4 px plus haut | 01, 06 | sous la tolérance de 1,5 % du parent |
| C9 | `portrait.legende` (1080×1920, t=0) | C | MINEUR | légende « LT. …, VOTRE LIEUTENANT » présente | **absente à t=0** ; contenu de la plaque 47 px plus haut | 2 lignes manquantes sur la planche figée | 12, 13 | **transitoire à t=0 en 1080×1920, résolu à t=1 s** : la capture t=1 s de la même résolution la rend et s'aligne au pixel près sur 1080×2400 (181 px / 878 580) ; la capture 1080×2400 du même pas la porte déjà à t=0. La cause (animation, ordre de montage) n'est pas désignée par la mesure |
| C10 | `colonne-droite.note` | C | MINEUR | « ce qu'il a absorbé de vos règles » sur **3 lignes**, x=[797,969] | **2 lignes**, x=[802,1002] | +33 px de largeur de bloc | 08 | reflux de la même chaîne, ordre de lecture inchangé |
| C11 | `decor` (au-dessus du panneau) | C | MINEUR | aplats polygonaux : lum_max **66**, 0,56 % de pixels > 40, **0 %** de pixels chauds | ville en volume : lum_max **55**, 0,18 % > 40, **0 %** de pixels chauds | Δ lum_max 11 ; aucune des deux bandes ne dépasse 70 | 19 | la matière diffère (silhouettes à facettes vs volumes), mais **mesurée, la bande est quasi noire des deux côtés** — l'impression de « fenêtres allumées » ne résiste pas au compte : 0 pixel chaud. Contrôle+ du même script : la 1ʳᵉ bande du panneau rend 7,87 % / 7,75 % de part et d'autre |

**Annotation d'atelier — absente en jeu, et c'est l'issue propre.** `mandat.md` ne déclare **aucun
écart assumé** pour cet écran ; mais la maquette porte, sous le verdict, une ligne de dette
« lieutenant.name — non projeté (L0.4) » (réf : y 1024-1042, larg. 336 px, couleur (122,131,141)).
Elle est **absente en jeu** — et à sa place, la légende de la plaque porte un nom
(« LT. OSTER, … » là où la maquette écrit « LT. HARA, … »). Donc : une annotation d'atelier qui ne
fuit pas dans le jeu, et **aucun libellé de repli visible** nulle part. Ce que je **ne peux pas**
dire depuis une image : d'où vient ce nom — il ne figure pas non plus dans les corps enregistrés du
dossier (`corps-reels/GET_lieutenants*.json` portent Lt. Quist, Lt. Varne, Lt. Marr). *Mesure qui
trancherait* : la réponse `/v1/lieutenants` du compte capturé. Le nom lui-même est une **donnée**,
pas un écart.

## 5. Autres résolutions

- **1080×2400** (capture principale) : tient. Panneau 731→2357, marge basse 43 px, rien de coupé.
- **1080×1920** : tient. Le panneau est **ancré en bas** avec la même marge de 43 px et la même
  hauteur fixe de 1627 px ; la différence de hauteur d'écran est absorbée par le décor au-dessus,
  pas par le contenu. Diff du panneau contre 1080×2400 : **181 px sur 878 580 (0,02 %)**, écart max
  26 — contrôle+ du même script : la même diff contre la capture t=0 rend 32 552 px et un écart max
  de 221, l'instrument discrimine donc (mes. 12). **Aucun écart propre à cette résolution**, hors C9
  qui est une phase d'animation.
- **1080×1920 à t=1 s** : identique à 1080×2400 dans le panneau (mes. 08 : toutes les bbox
  coïncident). C'est cette capture qui innocente C9.

## 6. Non vérifié

1. **Le bandeau haut** (ARGENT 24 850 € · médaillon « Tiède / CHALEUR » · JOUR 12 / Plein jour).
   Il est dans les trois références et **absent des trois captures** — mais ces captures sont prises
   **écran seul** : dans la même passe, `039-…-sous-chrome` (4,26 % d'encre dans la bande haute),
   `017-la-famille` (3,86 %) et `026-la-revue-du-jour` (48,22 %) rendent le chrome, lum_max 224
   (mes. 10). ⇒ **Je ne peux pas trancher** si ㊲ perd son chrome ou si ce test ne le monte pas.
   ⚠️ **Et la passe a essayé.** `INDEX.md` ligne 57 : l'étape **037** porte le test
   `Capture.Tests.VuePrincipaleCapturePlayModeTests.**Capture_EcranReputation_SousChrome**`, tranche
   t20, verdict **FAIL** — l'image qu'il a laissée est `037-menu-plus-1080x2400.png`, c'est-à-dire
   **le menu Plus**, pas ㊲. La capture sous chrome de cet écran n'a donc pas « manqué au
   programme » : elle a **échoué**, et le pas qui échoue est celui qui ouvre l'écran depuis le menu.
   Ce que l'image montre quand même : l'entrée **« LA RÉPUTATION »** est bien présente dans le menu
   (section « CE QUI SE DIT »), et le chrome du chemin joueur descend à y=289 avec une barre
   d'onglets de 88 px (mes. 18) — les deux nombres du calcul de place du §4.
   *Mesure qui trancherait* : faire repasser `Capture_EcranReputation_SousChrome` au vert et juger
   `screen_b3_reputation_sous_chrome_1080x2400.png` **et** son homologue 1080×1920.
2. **Le décor derrière le panneau** : classé C11 après mesure (mes. 19) — la matière diffère, mais
   les deux bandes sont quasi noires (lum_max 66 vs 55, 0 pixel chaud de part et d'autre).
   *Mesure qui trancherait* la part de DA : un arbitrage écrit sur le fond de chrome, pas une image.
3. **Les états `dérive` et `indéterminé`**, pour lesquels le dossier fournit pourtant deux
   références : aucune capture en jeu. Ne sont donc **pas jugés** : les pastilles allumées (or
   (242,201,107) dans la réf), le liseré or des rangées actives (mes. 07 sur
   `reference-indetermine` : rangées 1 et 3 bordées d'or), le titre orange « Vous vous en écartez »,
   le verdict « Il se ferme », le compteur `01 ENFREINTES`. *Mesure qui trancherait* : une capture
   par état, mêmes résolutions.
4. **La famille de police** : indécidable depuis une image. *Mesure qui trancherait* : `fc-match`
   sur la CSS de `ecrans-brennar-6.html` + la liste des polices embarquées du client (C7).
5. **Le défilement.** Sur les captures livrées (écran seul) : aucun indice — mais une image fixe ne
   prouve pas l'absence d'un conteneur défilant, et le calcul de place du §4 dit l'inverse pour
   1080×1920 **sous chrome** (il manque 85 à 129 px au panneau de 1627 px). Les deux faits ne se
   contredisent pas : ils portent sur deux montages différents. *Mesures qui trancheraient* :
   (a) la capture sous chrome de ㊲ aux deux résolutions (§6.1) ; (b) une capture après un geste de
   glissement vertical. Tant qu'elles manquent, « l'écran défile » reste **DÉDUIT**, et « l'écran ne
   défile pas » n'est vrai que du montage écran seul.
6. **Pourquoi** les trois contenus manquent (gabarit sans ces éléments, chaînes vides, ou données
   non projetées) : hors de l'instrument — et hors du mandat d'un juge.

## Annexes

### 1. Inventaire de la référence (cadre nominal, coordonnées panneau)

| id | catégorie | bbox (x, y_panneau) | remplissage / bord | texte |
|---|---|---|---|---|
| `panneau` | panneau | x 21-1058 (1038 px), y 0-1627 | bord or **(176,141,62)**, 3 px | — |
| `plaque.titre` | plaque | x 50-1029, y 29-211 | bord **(42,54,72)** | « Le miroir » or (242,201,107), h cap **47** ; sous-titre (185,173,146) h 40 |
| `filet` | séparateur | pleine largeur, y 211-218 | or (176,141,62) | — |
| `tuile.1/2/3` | tuile | y 250-364, x 50-361 / 384-695 / 718-1029 (**312 px**) | fond à halo (17,26,33)→(19,31,40) | « 00 » cyan (127,212,217) h 39-41 ; libellés (138,151,156) h 18 |
| `carte` | carte | x 50-1029, y 396-1162 | fond (7,9,10), bord (42,54,72) | — |
| `portrait` | plaque | x 86-499, y 425-1081 | bord **or** | légende (138,151,156) 2 lignes ; verdict vert **(125,179,106)** h 26 ; dette (122,131,141) h 19 |
| `rangee.1-4` | rangée | x 543-1003, y 548-649 / 663-764 / 779-879 / 894-995 (**h 102**) | fond (17,24,35), bord (42,54,72) | titre (185,173,146) h 21 ; sous-titre (122,131,141) h 20 ; pastille éteinte |
| `explication` | panneau | x 50-1029, y 1195-1468 | fond (12,17,25) | kicker h 16 ; titre (234,224,200) h 39 ; corps 3 lignes h 23-24 — **encre 11,44 %** |
| `cta` | bouton | x 50-1029, y 1500-1595 | bord or, fond (22,25,27) | libellé or h 29, larg. 610 |

Couche globale du panneau : palette (17,24,35) 35,4 % · (11,14,18) 17,5 % · (15,21,29) 17,3 % ·
(15,24,31) 11,0 % · (72,72,63) 10,9 % · (13,17,22) 7,8 % ; luminance moyenne **31,7** ; densité
d'encre **8,06 %** (mes. 14).

### 2. Inventaire de la capture (1080×2400, coordonnées panneau)

Identique à l'annexe 1 **sauf** : `panneau` x 18-1061 (1044 px) · `tuile.1/2` seulement, x 47-527 /
552-1032 (**481 px**), fond **plat (13,13,22)** · `rangee.1-4` y 521-614 / 628-721 / 735-828 /
843-935 (**h 94**), sous-titre **(105,114,123)** · `portrait` y 427-1085, pas de ligne de dette ·
`explication` y 1197-1464, **titre seul**, encre **3,96 %** · `cta` y 1496-1592.
Couche globale : palette (13,22,34) 45,7 % · (13,13,15) 16,9 % · (21,22,28) 13,7 % · (13,18,24)
13,1 % · (87,85,71) 10,1 % ; luminance moyenne **29,6** ; densité d'encre **7,45 %**.
**Rien EN TROP dans le panneau** : aucune partie de la capture n'y est sans contrepartie dans la
maquette (le décor au-dessus du panneau, lui, est traité en C11 ; le bandeau haut en §6.1).

### 3. Correspondance des repères

Panneau à liseré or, hauteur **1627 px** dans les 4 images (mes. 01) ; largeur d'image 1080 partout.
`y_panneau = y − y0` avec **y0 = 452 (réf) / 731 (jeu 2400) / 251 (jeu 1920)** ; **dx = −3 px**.
Échelle : **1,000** (aucune remise à l'échelle n'est nécessaire — c'est ce qui autorise les
comparaisons en px bruts de ce rapport ; la référence et la capture ne diffèrent que par la hauteur
d'écran, absorbée au-dessus du panneau).

### 4. Scripts

`mesures/01-reperes.py` · `02-rythme.py` · `03-tuiles.py` · `04-panneau-bas.py` · `05-trous.py` ·
`06-coupe-verticale.py` · `07-carte.py` · `08-textes.py` · `09-rangees.py` · `10-chrome-haut.py` ·
`11-defilement-et-bords.py` · `12-tuiles-contenu-et-diff.py` · `13-etat-lieutenant.py` ·
`14-couche-globale.py` · `15-fond-des-tuiles.py` · `16-contrastes.py` · `17-cyan-partout.py` ·
`18-place-sous-chrome.py` · `19-decor.py`.
**La sortie de chacun est collée à côté de lui**, dans `mesures/<nom>.txt` (19 fichiers, tous
produits par `python3 -I <script>` lancé depuis `mesures/`, tous en code de retour 0). Chaque script
imprime la taille des images qu'il ouvre — c'est ce qui prouve qu'il a lu les bons fichiers — et
porte son contrôle positif ; 01, 03, 04, 05, 07, 08, 09, 11, 12, 15, 17, 18 et 19 portent en plus un
contrôle négatif. Aucune image n'est enregistrée dans ce dossier.
