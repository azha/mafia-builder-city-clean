# Juge visuel ⊥ — ㉝ Raser un site (`ecran_demolition`) — r-2026-12-22

Juge à contexte vierge. Lus : `.claude/skills/juge-visuel/mandat-juge.md`, `ecran_demolition/dossier.md`,
`ecran_demolition/mandat.md`. **Non lus** : `Assets/Scripts`, notes d'implémentation, `r1-2026-09-07/`,
`r2-2026-09-22/`, `r-groupe-2026-10-07/`, et tout fichier d'un autre juge présent dans le répertoire
temporaire partagé.

## Verdict : NON APPROUVÉ

Un seul MAJEUR : le **filet de 2 px du haut de la bande basse** n'est pas rendu — la bande d'action
n'a plus de frontière visible avec la liste. Tout le reste de l'écran est, à la mesure, la maquette.

**Comptes — A = BLOQUANT 0 · B = MAJEUR 1 · C = MINEUR 4 · ASSUMÉ 3 · ARBITRAGE 0.**
**Chrome partagé, compté à part : ≥ 1** — 1 mesuré, chrome non inventorié (voir §chrome).

## Le cadre homologue — lequel, et pourquoi (mesuré)

La capture est un **compte NEUF** (friction 0, 5 sites, JOUR 1). Son homologue est le **cadre 149**
d'`ecrans-brennar-6.html` (« Vos 4 sites — la liste qui mène à la fiche »), pas le 79 ni le 80 :

| preuve | mesure |
|---|---|
| `reference-1080x2102.png` **est** le cadre 79 | md5 `9db86e44397c462e01800607aa37dac8` = mon rendu `rendre-tel.py … 79 … 3.6`, au bit près |
| `reference-sites-1080x2102.png` **est** le cadre 149 | md5 `6770cd8699c8616846b0e559652e0ad6` = mon rendu du cadre 149, au bit près |
| le 79 n'a **pas** de liste de sites | texte du cadre : titre + compteur + encadré ambre + voix + CTA « site par site » |
| le 149 a la liste **et** le sous-libellé du CTA de la capture | « VOS 4 SITES », CTA « le plus mauvais rapport » — c'est le libellé lu dans la capture |
| le 80 est la **fiche** d'un bâtiment | « Ce bâtiment vous coûte », fiche crème — rien de tel dans la capture |

⚠️ `dossier.md` ligne 28 dit que `reference-1080x2102.png` est le **cadre 80** : c'est **faux**
(md5 ci-dessus). `mandat.md` ligne 20 (nominal corrigé 80 → 79) est exact mais **antérieur au cadre
149**, qui n'existait pas alors. Le dossier n'a pas suivi l'atelier : la page compte **177 cadres**
(elle en comptait 154 au 08/10). **Toutes les comparaisons de ce rapport sont faites contre le
cadre 149.** Le cadre 79 n'a servi que de témoin du gabarit haut (titre + compteur), identique.

## Échelle et repères (temps 1)

| | px image | largeur CSS | facteur |
|---|---|---|---|
| RÉFÉRENCE (cadre 149) | 1080 × 2102 | 300 | ×3,6 |
| CAPTURE 1080×2400 / 1080×1920 | 1080 | 300 | ×3,6 |

**Rapport X = 1,000 : c'est NORMAL**, toute grandeur en X se compare en px image sans conversion.
En Y la référence est un gabarit de 2102 px (9:17,5) contre 2400 (9:20) et 1920 (9:16) : **aucune
mesure en Y absolue** — tout est pris en **écart à un repère local**. Repère d'ancrage : le haut du
panneau (fin du décor) — **y=434 (réf) · y=504 (cap 2400) · y=403 (cap 1920)**. Ce que la
normalisation NE couvre pas : les rapports internes (hauteur d'une carte, interligne) restent des
défauts réels — ce sont eux qui donnent C1 et C2.

## Contrôle positif — ce que l'instrument trouve ÉGAL

Aplats (médiane de fenêtre, ≥ 3 px de tout bord) et géométries, réf → jeu :

| # | grandeur | réf | jeu | Δ |
|---|---|---|---|---|
| 1 | fond de panneau | (28,29,25) | (29,30,28) | ≤ 3/255 |
| 2 | remplissage carte de site | (35,37,32) | (34,38,34) | ≤ 2/255 |
| 3 | bord de carte de site | (60,62,53) | (61,61,53) | ≤ 1/255 |
| 4 | plaque de la bande basse | (20,26,33) | (22,28,34) | ≤ 2/255 |
| 5 | remplissage du CTA | (36,28,17) | (34,28,13) | ≤ 4/255 |
| 6 | bord du CTA | (90,74,42) | (90,73,42) | ≤ 1/255 |
| 7 | encre du titre | (238,243,249) | (238,243,249) | 0 |
| 8 | encre grise (sous-titre, sous-ligne, intertitre, « libre ») | (143,146,133) | (143,146,133) | 0 |
| 9 | or « quelqu'un y travaille » | (217,171,78) | (217,171,77) | 1/255 |
| 10 | écart entre deux cartes de site | 18 px | 18 px | 0 |
| 11 | séparateur de titre → carte compteur | 36 px | 36 px | 0 |
| 12 | dernière carte → haut de la bande basse | 32 px | 32 px | 0 |
| 13 | haut du panneau → encre du titre | 45 px | 45 px | 0 |
| 14 | bas du CTA → bas de la plaque | 54 px | 54 px | 0 |
| 15 | largeur des cartes / marge gauche | 980 px / 50 | 988 px / 46 | +0,8 % / 4 px = 0,37 % du parent |
| 16 | rayon d'arrondi des cartes | ~7 px | ~6 px | 1 px |
| 17 | hauteur de capitale « Ç » du titre de carte | 31 px | 31 px | 0 |
| 18 | hauteur de capitale d'un nom de site | 24 px | 25 px | 1 px |
| 19 | hauteur de capitale de l'intertitre VOS N SITES | 17 px | 18 px | 1 px |
| 20 | hauteurs des 2 lignes du libellé CTA | 32 / 27 px | 33 / 27 px | ≤ 1 px |
| 21 | retrait du texte dans le CTA (bord → encre) | 43 px | 40 px | 3 px |
| 22 | densité d'encre du panneau / luminance moyenne | 8,14 % / 37,8 | 7,62 % / 38,6 | −0,5 pt / +0,8 |
| 23 | contraste des petits textes gris sur la carte | 4,88:1 | 4,84:1 | ≥ 4,5:1 tenu |
| 24 | hauteur du décor (haut du panneau) en % de la hauteur | 20,65 % | 21,00 % (2400) · 20,99 % (1920) | ≤ 0,35 pt |
| 25 | lignes de texte **dans** la carte de site (nom / sous-ligne) | 32 / 24 px | 33 / 23 px (2400) · 32 / 24 px (1920) | ≤ 1 px |
| 26 | écart entre deux cartes, aux trois résolutions | 18 px | 18 px (2400) · 18 px (1920) | 0 |
| 27 | colonne de texte de la carte compteur (bord → encre) | 47 px | 43 px | 4 px = 0,37 % du parent |

## 0. L'écran, tel que la maquette le dit (écrit sur le cadre 149)

**But** : montrer ce que l'accumulation de bâtiments coûte à l'organisation, et mener le joueur vers
le site qu'il faudrait raser. On vient y mesurer une gêne, puis choisir où frapper.

**Ordre de lecture** : (1) le **titre sérif clair** en haut du panneau, seule encre à (238,243,249)
sur 300 px de large ; (2) la **carte-compteur** — un chiffre énorme (39 px de haut, 3× la chasse du
texte courant) coloré, c'est le seul chiffre de l'écran ; (3) la **liste des sites**, rythme régulier
de cartes identiques sous un intertitre en petites capitales espacées ; (4) le **CTA or** en bas,
seul bloc à bord chaud (90,74,42) de l'écran.

**Zones** : bandeau de chrome + décor (0 → 434) · bandeau de titre (434 → 604, fermé par un filet
(58,60,52)) · panneau de contenu : compteur, encadré d'alerte ambre si la friction mord, intertitre,
liste · **bande basse fixe** (1745 → 2097), ouverte par un **filet de 2 px (44,54,64)** et portant
la voix du lieutenant puis le CTA.

**Traits d'identité** : (a) la palette **verte-grise froide** des cartes (35,37,32) sur panneau
(28,29,25), qui n'appartient qu'à cet écran du groupe ; (b) le **chiffre-héros** de la friction ;
(c) le **rythme de liste** à pas constant (165 px, écart 18) ; (d) la **bande basse détachée** —
plaque bleutée (20,26,33) **séparée du contenu par un filet clair**, où vit le geste ; (e) l'**or**
réservé au CTA et au statut « quelqu'un y travaille ».

## 4. Lecture globale — l'écran en jeu se lit-il comme la maquette ?

Oui, et de près. Le but est immédiat : on voit qu'on vient mesurer une gêne et choisir un site.
L'ordre de lecture est **identique** — titre sérif clair, puis le chiffre-héros (41 px contre 39),
puis la liste, puis le CTA or ; aucune hiérarchie n'est inversée. Les couches globales se
superposent : densité d'encre 7,62 % contre 8,14 %, luminance moyenne 38,6 contre 37,8, et les
neuf aplats et encres du contrôle positif sont à ≤ 4/255. Le rythme de liste est tenu (écart entre
cartes 18 px au pixel près), les marges aussi (0,37 % du parent).

Trois écarts de tête, par impact perçu. **(1)** La **bande basse a perdu son filet** : en maquette
une ligne claire (44,54,64) de 2 px CSS court sur toute la largeur et détache la plaque du geste ;
en jeu la plaque arrive sans transition sur un contenu de luminance presque égale (Δ ≈ 4/255), et
la bande ne se lit plus comme un plateau séparé — c'est le seul trait d'identité entamé.
**(2)** Le **retrait interne des cartes de site n'est pas tenu** : la carte fait 164 px en 2400
(+11,6 %) et 122 px en 1920 (−17,0 %) pour 147 au gabarit, alors que le **texte** qu'elle contient
est identique au pixel près aux trois tailles et que l'écart **entre** cartes vaut 18 px partout —
la liste respire trop en 2400, trop peu en 1920 ; écart visible seulement côte à côte.
**(3)** L'**interligne du libellé du CTA** gagne 6 px (39 contre 33) sans que la boîte bouge.
Rien de tout cela ne change ce qu'un joueur vient faire ici.

L'état capturé (friction 0) n'a **aucun cadre homologue** dans la maquette : le titre d'état vide,
le « 0 » vert et la carte « Ça tourne rond » ne sont comparés à rien — ce sont des données, pas des
écarts (§6).

## 3. Écarts

| # | partie (id) | classe | réf | jeu | delta | script | note |
|---|---|---|---|---|---|---|---|
| B1 | `bande.filet` (filet haut de la bande basse) | **MAJEUR** | 7 px image (1,94 px CSS) de (44,54,64) = `#2c3640`, **x=[3,1076]** (1074 px = toute la largeur du panneau, liseré du téléphone exclu), y=1745-1751 | **aucune ligne** : panneau (23,24,23) → plaque (22,28,34) d'un coup, y=1922 (2400), y=1442 (1920 et bas) | partie ABSENTE aux 3 résolutions | `m2`, `m3`(a), `m5`, `m7`(b,c) | **Ce que le filet porte, mesuré** : en maquette la plaque seule ne se distingue PAS du panneau — contraste plaque/panneau **1,02:1** ; c'est le filet qui fait la frontière, à **1,45:1**. En jeu il ne reste que 1,04:1 : la bande d'action n'a **aucune** frontière visible. `dossier.md` ligne 93 énonce que la bande **garde** « son filet de 2 px `#2c3640` » : c'est la contrepartie ratifiée de la voix absente, et c'est elle qui manque. Ruling user du 07/10 : « élément absent » relève de A/B. |
| C1 | `liste.carte` (retrait interne) | MINEUR | hauteur 147 px, retraits **39 / 39**, pas 165, écart 18 | **2400** : 164 px, retraits 49 / 46, pas 182, écart 18 · **1920** : 122 px, retraits 31 / 25, pas 140, écart 18 | +11,6 % en 2400, **−17,0 % en 1920** | `m3`(b), `m7`(a), `m8` | Le **texte ne bouge pas** : ligne du nom 32 / 33 / 32 px, sous-ligne 24 / 23 / 24 px, capitale du nom 24 / 25 / 25 px (réf / 2400 / 1920). L'écart **entre** cartes vaut 18 px aux trois. Seul le **retrait interne** varie, et il varie **dans les deux sens** selon la résolution (élastique là où le gabarit est fixe) ; il perd aussi sa symétrie en 1920 (31 en haut, 25 en bas, contre 39 / 39). |
| C2 | `cta.libelle` (interligne) | MINEUR | lignes à 1942 et 1975 → pas 33 px | lignes à 1992 et 2031 → pas 39 px | +6 px (+18 %) | `m4` | La boîte, elle, est égale : retraits haut/bas 31/42 contre 32/41. Le libellé passe à 2 lignes des **deux** côtés (donnée identique). |
| C3 | `titre.h1` (hauteur de capitale) | MINEUR | capitale 32 px, ligne 43 px | capitale 34 px, ligne 45 px | +2 px (+6,3 %) | `m1`, `m4` | Au plancher de bruit de l'instrument (±1 px par bord d'anti-crénelage) ; la capitale « Ç » du titre de carte, elle, est à 31 contre 31. À consigner, pas à corriger. |
| C4 | `liste.ascenseur` — **propre au 1080×1920** | MINEUR (EN TROP) | aucun ascenseur (la maquette ne défile pas) | trait vertical clair (131,122,103), **x=1072-1075** (4 px = 1,1 px CSS), long de **668 px**, qui se déplace entre la capture haute (y=617-1296) et la capture basse | partie EN TROP | `m7`(d), `m8` | Contrôle négatif tenu : **0 pixel** dans la même colonne en 1080×2400, où la liste tient sans défiler. Affordance de plateforme imposée par un écran plus court que le gabarit (9:16 contre 9:17,5). |
| S1 | `bande.voix` (voix du lieutenant) | ASSUMÉ | « Lt. Rin : … » sur 2 lignes, y=1800-1816 | absente | — | `m0` | Rendu **proprement** : pas de trou ni de libellé de repli ; la plaque est bien là (20,26,33 → 22,28,34, Δ≤2) et le CTA garde ses retraits. Seule la **moitié visuelle** de la décision f2 manque : le filet (B1). |
| S2 | `panneau.ambre` (`.dm-penal`) | ASSUMÉ | encadré (138,106,34)/(46,33,20), y=859-985 | absent | — | `m0` | Cohérent avec friction = 0 / `penalty_active` faux. Rien ne subsiste à sa place : l'intertitre suit la carte compteur à 44 px contre 42 en réf. |
| S3 | `decor` (bande haute) | ASSUMÉ | médiane (6,10,16), étendue de luminance **16,0** | médiane (4,7,14), étendue **6,7** | relief ÷ 2,4 | `m2` | Lot décor CLIENT-2 (dossier). Rendu proprement : un dégradé existe (étendue 6,7 ≠ aplat strict), pas de trou, pas de damier. |

## chrome partagé (compté à part)

Le bandeau haut et la barre d'onglets de ㉝ sont **identiques au pixel** à ceux de ㉞ (`E05_Loi`) à
1080×2400 : **0 / 40 500** pixels différents sur y=[0,150], **0 / 66 960** sur y=[2152,2400]
(`m3`(c)). Tout écart y est donc du chrome, pas de cet écran. **Compte : ≥ 1 — le chrome n'a pas
été inventorié** (échelle des textes du bandeau, médaillons de la barre d'onglets, anneau de la
jauge : non mesurés, hors mandat de cet écran).

| # | partie | classe | mesure |
|---|---|---|---|
| CH1 | `chrome.filet-or` | chrome, MINEUR | En jeu, **2 lignes pleine largeur** dont la médiane est or : y=141 et 142, (172,138,60), étendue x=[93,986] soit 894 px. Dans la maquette, **aucune** ligne du bandeau (y∈[3,235]) n'a une médiane or, et la ligne la plus claire y plafonne à 17,0 de luminance moyenne. Partie EN TROP. (`m6`) |

## 5. Autres résolutions

- **1080×2400** — résolution d'inventaire. Les 5 cartes (y=995 → 1890), le CTA et la bande basse tiennent
  **entiers dans le cadre**, aucune carte coupée ; le CTA est au-dessus de la barre d'onglets
  (bas du CTA y=2098, barre à 2152).
- **1080×1920** — tient. Reflux correct : la bande basse reste **fixée** (haut à y=1442) et le CTA
  **entier et au-dessus de la ligne de flottaison** ; la liste défile sous elle, la 4ᵉ carte étant
  coupée par le bord du cadre de défilement — comportement de liste, pas un débordement : rien ne
  sort de son parent. Écarts propres à cette résolution : **C4** (ascenseur, x=1072-1075, 668 px)
  et la moitié basse de **C1** — les cartes y font **122 px** (retraits 31/25) contre 147 au
  gabarit, soit −17,0 %, pour un texte inchangé ; le pas tombe à 140 px contre 165.
- **1080×1920 « bas »** — tient. La liste défilée montre les 5 sites entiers, puis le CTA ; le haut
  de la bande basse est au même y=1442 qu'avant défilement (bande fixe confirmée). B1 s'y vérifie
  aussi (aucune ligne de filet).

## 6. Ce que je n'ai pas pu vérifier

1. **L'état « friction 0 » n'a pas de cadre dans la maquette.** Le titre « Rien ne se gêne : vos
   sites tournent sans se marcher dessus. », le sous-titre « Rien à raser pour l'instant. », la
   carte « Ça tourne rond / Aucun endroit ne se gêne. » et le **0 vert (127,201,154)** (contre un
   7 rouge (217,122,106) en maquette, 7,84:1 contre 5,12:1 de contraste) ne sont **comparés à
   rien** : je constate qu'ils sont cohérents et lisibles, je ne peux pas dire qu'ils sont fidèles.
   ⇒ **Ce qui trancherait** : un cadre « friction 0 » rendu par l'atelier, ou un ruling DA sur la
   couleur du compteur au repos.
2. **L'animation.** Une seule capture par résolution : je n'ai **ni T ni T+1**, donc je ne peux pas
   dire où tombe l'image figée ni si un balayage coupe une ligne. Je rappelle que le mandat en
   vigueur **veut** l'animation sur un écran neuf (ruling du soir du 2026-08-27) et qu'un pixel qui
   bouge n'est donc pas un écart — la ligne « animation : AUCUNE » de `dossier.md` (ligne 86) est
   **périmée** et je ne l'ai pas appliquée. ⇒ **Ce qui trancherait** : deux captures à T et T+1 s,
   et la liste des `@keyframes` déclarés par la source du cadre 149.
3. **La police.** Mon rendu de référence est md5-identique à l'image de référence, donc la famille
   de la maquette est hors de doute ; mais la famille **du client** ne se lit pas dans une image.
   Les hauteurs de capitale concordent à ≤ 2 px et les encres sont identiques au bit, donc je ne
   lève **aucun ARBITRAGE** de police. ⇒ **Ce qui trancherait** : `fc-match` sur la machine du jeu.
4. **La barre d'onglets** (médaillons vides, EMPIRE/FAMILLE/FILIÈRE/PLUS) est **hors du cadre** de
   la maquette (le `.tel` s'arrête avant) : non jugeable contre le cadre 149. Chrome partagé.
5. **Le losange or et le trait or du bandeau haut** : ma fenêtre de sonde trouve des pixels or
   **des deux côtés** (l'anneau du médaillon y passe en réf), donc je **n'affirme pas** qu'ils sont
   en trop. Seul CH1 est établi. ⇒ **Ce qui trancherait** : un rendu du chrome seul, médaillon masqué.
6. **Un seul état capturé.** Ni appui, ni fiche ouverte, ni le résultat du geste (cadres 80-84 de la
   maquette) : je ne juge pas le chemin, seulement l'écran d'entrée.
7. **La capture `_bas_1080x2400`** n'était pas au dossier de ce tour ; le bas en 2400 n'est donc
   jugé que sur la capture non défilée (où tout tient).
8. **Ordre des temps.** J'ai vu la capture **avant** d'écrire le §0 (les trois captures ont été
   ouvertes pendant l'orientation) : le §0 a été écrit sur le cadre 149 et ses mesures, mais je
   signale la contamination possible de ma « première lecture ».

## Annexes

1. **Inventaire de la référence (cadre 149)** — bandeau+décor y=[3,434), médiane (6,10,16),
   étendue 16,0 · bandeau de titre y=[434,604), titre (238,243,249) capitale 32, sous-titre
   (143,146,133) · séparateur y=604-607 (58,60,52), mesuré au moins sur x=[40,1040] · carte compteur y=[643,830],
   bord (60,62,53), fond (35,37,32), chiffre (217,122,106) h=39 · encadré ambre y=[859,985], bord
   (138,106,34), fond (46,33,20) · intertitre y=1027-1043 (143,146,133) · 4 cartes y=1070→1713,
   h=147, pas 165, écart 18, x=[50,1029], rayon ~7 · **filet** y=1745-1751 (44,54,64) · plaque
   y=[1752,2097] (20,26,33) · voix y=1800-1816 · CTA y=[1904,2043], bord (90,74,42), fond
   (36,28,17), libellé 2 lignes 32/27, retrait gauche 43. Couche globale : densité 8,14 %,
   luminance 37,8.
2. **Inventaire de la capture (1080×2400)** — chrome+décor y=[0,504), médiane (4,7,14), étendue
   6,7, **filet or y=141-142 (172,138,60)** · bandeau de titre y=[504,717), titre (238,243,249)
   capitale 34 sur 2 lignes, sous-titre (143,146,133) · séparateur y=717-721 (59,61,53) · carte
   compteur y=[757,906], bord (61,61,53), fond (34,38,34), chiffre (127,201,154) h=41 · *pas
   d'encadré ambre* · intertitre y=950-967 (143,146,133) · 5 cartes y=995→1890, h=164, pas 182,
   écart 18, x=[46,1033], rayon ~6 · *pas de filet* · plaque y=[1922,2152] (22,28,34) · *pas de
   voix* · CTA y=[1954,2098], bord (90,73,42), fond (34,28,13), libellé 2 lignes 33/27, retrait
   gauche 40 · barre d'onglets y=[2152,2400]. Couche globale : densité 7,62 %, luminance 38,6.
3. **Correspondance des repères** — échelle X 1,000 (1080 px = 300 CSS = ×3,6 des deux côtés) ;
   ancrage Y sur le haut du panneau : **réf 434 ↔ cap2400 504 ↔ cap1920 403** (offset +70 / −31).
   Cet offset n'est **pas** un écart : rapporté à la hauteur de l'image il vaut 20,65 % / 21,00 % /
   20,99 % — le décor occupe la même fraction de l'écran partout (contrôle positif 24). Toute mesure
   du §3 est un écart local à ce repère, jamais un y absolu.
4. **Scripts** — `mesures/m0_profils.py` (profil vertical des 3 images), `m1_geometrie.py` (bords X,
   hauteurs de capitale), `m2_bords_filet_couleurs.py` (bords, filet, décor, aplats, contrastes),
   `m3_filet_padding_chrome.py` (balayage du filet aux 4 images, retraits de carte, chrome E06 vs
   E05, couche globale), `m4_lignes_texte_hud.py` (lignes d'encre, CTA, encres, filet or),
   `m5_rayon_bande.py` (rayon, haut de bande aux 3 captures), `m6_ornements.py` (ornements or),
   `m7_1920_frontiere_colonne.py` (cartes en 1920, extension et contraste du filet, ascenseur,
   colonne de texte du compteur), `m8_cartes_1920.py` (retraits et capitales de carte aux 3 tailles).
   Chacun imprime la taille des images qu'il ouvre et lit la référence **dans le dépôt**
   (`ecran_demolition/reference-sites-1080x2102.png`), pas une copie temporaire.
   Sorties collées dans `mesures/sorties.txt`.
