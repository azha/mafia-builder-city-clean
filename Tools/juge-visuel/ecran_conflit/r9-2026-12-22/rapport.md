# Juge visuel ⊥ — ㉙ Le conflit (`ecran_conflit`) — r9 — 2026-12-23

Juge à contexte vierge. Lus : `dossier.md`, `mandat.md` du dossier, la ligne ㉙ de
`Tools/juge-visuel/INDEX.md`, `recapture-2026-12-23/INDEX.md`, les images de référence et les
captures. **Non lus** : les dossiers `r1`…`r8` de cet écran, `Assets/Scripts`, l'historique git,
`corps-reels/`. Aucun Unity lancé. Les scripts de `mesures/` ne contiennent aucun chemin de compte.

## Verdict : **NON APPROUVÉ**

L'état nominal « le prochain coup » est, dans les tolérances, la maquette — à une exception près
(la silhouette de l'avatar). L'état « ce qui est rentré » ne l'est pas : il perd le sérif, empile
deux titres, deux répliques et deux CTA, aplatit ses rangées et coupe des mots en deux.

**Comptes** : 7 écarts **A/B** · 11 écarts **C** · 5 **ASSUMÉ** vérifiés rendus proprement ·
1 **ARBITRAGE** · 0 partie **ABSENTE EN JEU** · 1 partie **EN TROP** (l'ascenseur).
Grandeurs trouvées ÉGALES et chiffrées : **23**. Comptes audités par `mesures/16-comptes-du-rapport.py`.

---

## Contrôle positif — ce que l'instrument trouve ÉGAL

État nominal, entre `reference-1080x2102.png` (cadre 59) et
`planche_le_conflit_design_system_1080x2400.png`. X est à l'échelle 1,000 ; Y est ramené au haut du
corps (réf 434, capture 504 — script `01`).

| # | grandeur | référence | capture | delta |
|---|---|---|---|---|
| 1 | haut du corps, en % de la hauteur | 20,65 % | 21,00 % | +0,35 pt |
| 2 | filet séparateur sous le bloc de titre (y relatif) | 170 | 170 | **0 px** |
| 3 | parchemin : largeur × hauteur | 980 × 198 | 978 × 198 | −2 / 0 px |
| 4 | parchemin : couleur de fond | (242, 236, 224) | (242, 236, 224) | **0/255** |
| 5 | disque de l'avatar : diamètre | 123 × 122 | 123 × 122 | **0 px** |
| 6 | hauteur de capitale du titre | 42 px | 43 px | +1 px |
| 7 | couleur du titre | (240, 223, 196) | (240, 223, 196) | **0/255** |
| 8 | sous-titre (chaîne identique) : largeur d'encre | 828 px | 828 px | **0 px** |
| 9 | couleur du sous-titre | (154, 138, 106) | (154, 138, 106) | **0/255** |
| 10 | intertitre : hauteur de capitale | 22 px | 22 px | **0 px** |
| 11 | carte 1 : couleur du bord doré | (138, 106, 34) | (138, 106, 34) | **0/255** |
| 12 | carte 1 : fond | (46, 33, 20) | (46, 34, 22) | ≤ 2/255 |
| 13 | cartes 2-4 : couleur du trait | (61, 48, 36) | (61, 48, 36) | **0/255** |
| 14 | cartes 2-4 : largeur | 970 / 970 / 969 | 968 / 968 / 968 | ≤ 2 px |
| 15 | gouttière gauche = droite (carte 2) | 5,09 % | 5,09 % | **0 pt** |
| 16 | écusson des cartes 2-4 : hauteur | 108 px | 108 px | **0 px** |
| 17 | noms de famille : largeur d'encre (Tarcum / Gorge-de-Fer / Saltline) | 142 / 252 / 145 | 144 / 253 / 145 | ≤ 2 px |
| 18 | carte 3 : haut (y relatif) | 853 | 853 | **0 px** |
| 19 | carte 2 : bas (y relatif) | 835 | 835 | **0 px** |
| 20 | « on n'a jamais croisé leur route » sur 1 ligne (carte 2) | 338 px | 338 px | **0 px** |
| 21 | CTA : cadre, largeur × hauteur, trait | 980 × 93, 3 px | 978 × 94, 3 px | ≤ 2 px |
| 22 | CTA : mention « pas de rappel possible » | 261 px | 261 px | **0 px** |
| 23 | bandeau bas : couleur de fond | (20, 26, 33) | (22, 28, 34) | ≤ 2/255 |

Couche globale du corps : luminance moyenne **58,80 → 58,20** ; part d'encre (lum > 60)
**16,93 % → 16,60 %** (script `08`).
Appariement de l'état « ce qui est rentré » : intertitre « DEPUIS LE DÉBUT, CHEZ TARCUM »
**582 px (maquette) → 587 px (jeu)** — c'est lui qui prouve que je compare les bonnes rangées
(script `20`).

### Les contrôles de l'instrument, et ce qu'ils ont corrigé

- **Discrimination** (script `18`) : deux cadres différents de la même série donnent **48,8 %**
  (cadre 59 vs 64) et **44,0 %** (cadre 59 vs 63) de pixels différents ; deux copies du même cadre
  donnent **0,616 %**. L'instrument sépare donc bien un cadre d'un autre.
- **Le « contrôle positif » brut était trompeur** : la comparaison image à image du corps entre
  `planche_…2400` et `conflit_coup_choisi` donne 2,034 % de pixels différents (script `01`), ce qui
  ressemble à un échec. Le script `17` les localise : **99,75 % d'entre eux sont au contact d'un bord
  de contraste fort** (tramage d'anticrénelage), 17 pixels sur 332 100 seulement sont en aplat, et
  tous les aplats échantillonnés (x = 30, six hauteurs) sont **identiques au pixel**. Ce sont donc
  les 23 grandeurs du tableau ci-dessus — et non un taux de pixels — qui constituent le contrôle
  positif de ce rapport.
- **Le témoin d'état a été vérifié, pas supposé** (script `18`, **corrige une erreur de ma première
  rédaction**) : `dossier.md` laissait croire que `maquette-2026-09-23/` était la génération d'AVANT
  la réécriture d'atelier (852 513 px d'écart annoncés). Mesure : entre `reference-1080x2102.png`
  (22/12) et `maquette-2026-09-23/cadre-59`, le HUD, le bloc de titre, le parchemin et la liste
  donnent **0,000 % — zéro pixel** ; la totalité de l'écart (3 496 px sur l'image entière) tient aux
  **rangées y 2080-2102**, c'est-à-dire au biseau bas du gabarit `.tel`, et `reference-manque` vs
  `cadre-64` donne **exactement le même compte, 3 496 px**. Ce dossier contient donc la génération
  **courante**. ⇒ `cadre-63` est traité comme une **référence d'état valide**, non comme un témoin
  périmé, et les écarts qui en découlent (C9, C10, A7, C11) sont classés au lieu d'être parqués.

---

## 0. L'écran, tel que la maquette le dit

(écrit sur `reference-1080x2102.png` seule, avant d'ouvrir la moindre capture)

- **But** — on vient y désigner **chez quelle famille rivale** envoyer un lieutenant, puis valider.
  Un seul geste compte : le CTA du bas.
- **Ordre de lecture** — (1) le **titre sérif crème**, le plus gros et le plus contrasté (13,4:1) ;
  (2) la **plaque de parchemin**, seule surface claire de l'écran, qui énonce la décision en cours en
  toutes lettres ; (3) la **carte cerclée d'or**, seul objet doré de la liste ; (4) le **CTA**,
  détaché par un bandeau bleu nuit.
- **Zones** — décor de scène (20,6 % du haut) · bloc de titre · plaque de décision · liste des quatre
  familles · bandeau d'action (réplique + CTA).
- **Traits d'identité** — (a) la **plaque de parchemin claire** sur un écran autrement brun-noir ;
  (b) le **sérif crème** pour les titres et les noms propres, le sans-sérif pour le texte courant ;
  (c) l'**écusson** à lettre unique devant chaque famille ; (d) l'**or** réservé à l'élu et au geste ;
  (e) le **bandeau bleu nuit** qui détache l'action du corps brun.

---

## 4. Lecture globale — l'écran en jeu se lit-il comme la maquette ?

**État nominal (« le prochain coup ») : oui, et de très près.** But, ordre de lecture et les cinq
traits d'identité sont là, dans le même ordre et aux mêmes proportions : le filet séparateur tombe à
0 px, le parchemin à 2 px près et à la couleur exacte, les cartes 2-4 à 2 px, la gouttière à 5,09 %
des deux côtés comme dans la maquette, la luminance du corps à 0,6 près. Les trois textes comparables
à chaîne égale (sous-titre, statut d'une carte non élue, mention du CTA) font **exactement** la même
largeur d'encre : la police et le corps sont les bons. Ce qu'un joueur verrait d'autre tient à **un
seul objet** : la silhouette du médaillon, encapuchonnée au lieu d'être un buste (A6).

**État « ce qui est rentré » : non.** Trois des cinq traits d'identité tombent d'un coup. Le **sérif
disparaît** de toute la section — titre, « Lt. Kest », « un envoi » passent en sans-sérif là où la
maquette les met en sérif (A1) — et le titre y change de famille de teinte, du crème au **blanc
froid** (A2). Les rangées perdent **leur bord et leurs coins arrondis** et deviennent des pavés
carrés (A7). L'écran empile ensuite **deux titres** — le bandeau « Le prochain coup … on saura
demain » posé au-dessus de « Ce qui est rentré », ce dernier en capitales **plus hautes** que le
titre d'écran (A4) — **deux répliques** du lieutenant et **deux CTA**, un doré actif au milieu du
défilement, un éteint épinglé en bas (A3). L'œil ne sait plus quel est le geste de l'écran : c'est le
seul endroit du lot où l'ordre de lecture de la maquette est perdu. Enfin, deux pastilles de cible
**coupent leur mot en deux** et le « s » orphelin est tranché par le pli (A5).

**Les trois écarts de tête, par impact perçu** : (1) la section « ce qui est rentré » en sans-sérif
blanc froid (A1 + A2) ; (2) deux répliques et deux CTA simultanés sous un titre périmé (A3 + A4) ;
(3) les mots coupés dans les pastilles (A5). Le quatrième, la silhouette encapuchonnée (A6), est le
seul de l'état nominal.

---

## 3. Écarts

Classe **A/B** = ce qu'un joueur perçoit · **C** = pixel ou nuance (ruling user 07/10).
Un écart par ligne ; une cause commune est signalée en note, jamais par fusion de lignes.

| id | A/B/C | critère | écart | mesure | script |
|---|---|---|---|---|---|
| **A1** | **A/B** | NOUVEAU | **Le sérif disparaît de l'état « ce qui est rentré »** : titre de section, « Lt. Kest » et « un envoi » rendus en DejaVu Sans là où la maquette les met en DejaVu Serif | « Ce qui est rentré » : **407 px** d'encre en jeu contre **423 px** dans cadre 63, à hauteur de capitale égale (44 px) ; empattements absents au grossissement ×3 ; le **même écran** garde le sérif dans son bandeau (« Le prochain coup », 417 px, capitale 42 px) | `12`, crops `titres.png` / `serif.png` |
| **A2** | **A/B** | NOUVEAU | **Le titre de section change de famille de teinte** : crème → blanc froid | encre **(238, 241, 242)** en jeu contre **(240, 223, 196)** dans cadre 63 **et** dans le bandeau du même écran en jeu — l'écart porte sur le canal bleu : **+46/255** | `12` |
| **A3** | **A/B** | NOUVEAU | **Deux répliques et deux CTA simultanément** dans l'état « ce qui est rentré » | cadres de bouton pleine largeur : **2** en jeu (y 1796-1938 doré actif, y 2242-2345 éteint) contre **1** dans cadre 63, **1** dans cadre 59, **1** dans l'état « coup choisi » du jeu ; deux blocs de texte clair en italique, y 1750-1766 **et** y 2186-2202 | `14` |
| **A4** | **A/B** | NOUVEAU | **Le bandeau de titre « Le prochain coup / … On saura demain » est conservé au-dessus de la section** « Ce qui est rentré » — deux couples titre + sous-titre empilés, et la hiérarchie s'inverse | bandeau y 551-592, capitale **42 px** ; titre de section y 719-762, capitale **44 px** — le titre du BAS est le plus haut ; cadre 63 ne porte qu'un seul couple | `11` |
| **A5** | **A/B** | NOUVEAU | **Deux pastilles de cible coupent leur mot en deux** : « leurs informateur / s », « leurs installation / s » | pastilles 3 et 4 : **3 lignes** de texte (pastilles 1, 2, 5 : **2 lignes**) ; la 3ᵉ ligne est le « s » seul, x[534..543] et x[768..777], **10 px de large**, et il n'a que **7 px d'encre** contre **21 px** pour une ligne entière — la boîte finit à y = 2140 et le pli à y = **2142** | `19`, `17`, crop `pastilles.png` |
| **A6** | **A/B** | NOUVEAU | **Silhouette du médaillon encapuchonnée** : tête soudée aux épaules avec un visage plus clair évidé, là où la maquette donne un buste à tête détachée | aire **2 627 px (réf) → 2 977 px (jeu)**, **+13,3 %** ; bbox y[34..111] → y[32..114] ; la réf a **une rangée sans encre à y = 70** (le cou dégagé), le jeu **aucune** ; le jeu a **2 morceaux par rangée de y = 50 à y = 80** (capuche + visage), la réf **1** partout | `09`, crop `avatars.png` |
| **A7** | **A/B** | NOUVEAU | **Les rangées « un envoi » perdent leur liseré et leurs coins arrondis** : pavés carrés sans bord | maquette : bord gauche à x = **56, 55, 53, 52, 52, 51, 50, 50…** sur les 14 premières rangées (coin arrondi, rayon ≈ 6 px) et liseré distinct de **3 px** à mi-hauteur (canal R : 31 31 32 31 32 **51 51 51** 27 27…) ; jeu : bord gauche à x = **51** constant sur 14 rangées, et aucun liseré (canal R : 30 30 30 30 30 30 **34 34 34** 34…) | `19` |
| **C1** | C | NOUVEAU | Pastille « EN COURS » : libellé **décentré vers la droite** | marges encre/cadre **gauche 20 px / droite 11 px** (réf « CE SOIR » : 22 / 25) ; centre de l'encre à **+4,5 px** du centre du cadre (réf : −1,5 px) | `06` |
| **C2** | C | NOUVEAU | Pastille : cadre **plus bas** | hauteur **45 → 42 px** (−6,7 %) ; hauteur de capitale du libellé inchangée (18 px) | `06` |
| **C3** | C | NOUVEAU | Traits **plus épais d'1 px** partout sur les cartes et la pastille | bord doré de la carte 1 **3 → 4 px** ; trait des cartes 2-4 **3 → 4 px** ; trait de la pastille **3 → 4 px**. *Note : une seule cause probable (arrondi d'épaisseur), trois lignes de mesure* | `04`, `06`, `08` |
| **C4** | C | NOUVEAU | Cartes de famille **plus courtes de 2-3 px** | hauteurs **165 / 165 / 166 → 163 / 163 / 163** | `08` |
| **C5** | C | NOUVEAU | **EN TROP** — ascenseur de 4 px au bord droit, sans homologue | x[1071..1074], teinte **(131, 122, 102)** ; présent dans `p1920`, `p1920_bas` et l'état « ce qui est rentré », absent de `p2400` et `conflit_coup_choisi` ; hors de la gouttière des cartes (qui s'arrêtent à x = 1028) | `13` |
| **C6** | C | NOUVEAU | Écusson **2 px plus étroit** | 135 → 133 px de large, hauteur 108 px inchangée | `04`, `10` |
| **C7** | C | NOUVEAU | Intertitre **5 px plus large** à hauteur de capitale égale | 636 → 641 px (+0,8 %), capitale 22 px des deux côtés — approche d'interlettrage, non d'échelle | `07` |
| **C8** | C | NOUVEAU | CTA **éteint** du bandeau bas, état « ce qui est rentré » : contraste **2,82:1** | encre (106, 115, 125) sur fond (42, 46, 56) ; aucun état « CTA éteint » dans les cadres fournis, donc sans témoin | `15` |
| **C9** | C | NOUVEAU | Rangées « un envoi » **plus basses de 16,5 %** | hauteur **127 → 106 px** (4 rangées sur 4) | `12` |
| **C10** | C | NOUVEAU | Rangées « un envoi » : fond **plus clair et moins bleu** | **(27, 34, 42) → (34, 42, 46)** — +7 / +8 / +4 par canal, au-dessus du seuil de 6/255 | `12` |
| **C11** | C | NOUVEAU | Ligne de coût **sur 2 lignes empilées** au lieu d'1 | maquette : **1 ligne de 616 px** (« ça nous a coûté un peu » et « la ville a chauffé pas mal » côte à côte, y[889..912]) ; jeu : **2 lignes** y[1067..1097] de 371 px et y[1125..1155] de 395 px | `20` |
| **S1** | ASSUMÉ | — | Textes sans « ce soir » (le texte du jeu fait foi) | titre « Le coup de ce soir » → « Le prochain coup » (capitale 42 → 43 px, couleur identique) ; CTA « L'ENVOYER CE SOIR » → « L'ENVOYER » (409 → 234 px d'encre, capitale **26 px des deux côtés**) ; pastille « CE SOIR » → « EN COURS » ; réplique « Je pars ce soir » → « J'y vais ». **Rendu proprement** : aucun libellé de repli, aucune troncature, aucune boîte vide | `07`, `10` |
| **S2** | ASSUMÉ | — | Réflux de la réplique : **2 lignes → 1 ligne** | réf y[1826..1856] 885 px + y[1869..1893] 153 px ; jeu une seule ligne y[1930..1960] de 939 px. Rendu proprement | `10` |
| **S3** | ASSUMÉ | — | Statut de la carte 1 **sur 2 lignes** au lieu d'1 | réf 1 ligne x[453..790] (338 px) ; jeu 2 lignes x[502..774] (273 px) et x[718..773] (56 px), fer à droite ; cadre de pastille **824 → 807** (−17 px), largeur **171 → 186** (+15 px) ; l'écart statut↔pastille reste **34 → 33 px**. Rendu proprement (pas de chevauchement, pas de troncature). **Voir §6-A** : l'encre libre (452 px) dépasse la chaîne (338 px), mais la frontière de colonne n'est pas observable — je ne peux pas réfuter que les 15-17 px pris par la pastille suffisent | `06` |
| **S4** | ASSUMÉ | — | Décor de scène (lot CLIENT-2) | zone de décor **20,65 % → 21,00 %** de la hauteur ; même frontière au pixel dans les trois captures 2400 et les deux 1920. Rendu proprement | `13` |
| **S5** | ASSUMÉ | — | Rivaux en noms de fiction (La Coil, Tarcum, Gorge-de-Fer, Saltline) | les quatre présents, dans l'ordre de la maquette, largeurs d'encre à ≤ 2 px. Rendu proprement | `10` |
| **R1** | ARBITRAGE | — | Contrastes sous le seuil de doctrine **hérités de la maquette**, non introduits par le client | sous-titre de carte et statut : **4,30:1 (réf) → 4,26:1 (jeu)** ; intertitre : **4,42:1 → 4,34:1** — encre identique au pixel (144, 133, 112) et (138, 127, ~106) des deux côtés. Relève de la DA sur l'art de la maquette : corriger côté client ferait diverger de la référence | `15` |

---

## 5. Autres résolutions

- **1080×2400 (`planche_…2400`, `conflit_coup_choisi`)** — l'inventaire du temps 2 tient
  intégralement. Haut du corps à 21,00 %, gouttière 5,09 % / 5,09 %, aucun ascenseur (le contenu
  tient), dernière rangée du corps sans encre tranchée (0/978 px clairs).
- **1080×1920 (`planche_…1920`)** — proportions conservées : haut du corps à **20,99 %** (contre
  21,00 % à 2400), gouttière 5,19 %. Le CTA reste visible **sans défiler** (bandeau bas épinglé).
  La liste défile et la carte Gorge-de-Fer est tranchée par le pli (19/978 px clairs sur la dernière
  rangée) — **comportement de défilement, pas un écart** : la capture `_bas` montre les quatre cartes
  entières.
- **1080×1920 bas (`planche_…1920_bas`)** — les quatre familles complètes, rien de tranché
  (0/978 px clairs), rien hors cadre, le bandeau d'action intact. Le bloc de titre défile avec le
  contenu, comme dans la maquette où il est dans le corps. **Écart propre à 1920** : l'ascenseur C5
  n'apparaît qu'ici et dans l'état « ce qui est rentré ».
- **Pli à hauteur fixe** : le haut du bandeau bas tombe à **y = 2142** dans les deux états 2400
  (`conflit_coup_choisi` et `conflit_historique_sans_rang`) — c'est contre lui que A5 est mesuré.
- **Pas de 3ᵉ résolution fournie.**

---

## 6. Ce que je n'ai pas pu vérifier

- **(A) La largeur déclarée de la colonne de statut de la carte 1.** C'est le point qui décide si le
  retour à la ligne S3 est couvert par l'ASSUMÉ du brief ou s'il est un écart à part entière.
  Mesuré : l'encre du sous-titre finit à x = 355, le cadre de pastille commence à x = 807, soit
  **452 px libres** pour une chaîne qui en fait **338**. Mais l'encre ne donne qu'une **borne
  supérieure** du bord gauche de la colonne (≤ 502 en jeu, ≤ 453 en réf) : une colonne à bord fixe
  perdant les 16 px que la pastille a pris suffirait à expliquer le retour. *Ce qui trancherait, hors
  image* : la largeur préférée déclarée pour l'élément de statut, ou une capture du même état avec un
  libellé de pastille de la longueur de « CE SOIR ».
- **(B) `cadre-63` n'a pas été re-rendu le 22/12.** Les deux cadres de ce dossier qui ont une
  référence du 22/12 (59 et 64) y sont identiques hors biseau bas — c'est ce qui autorise à s'en
  servir (voir « contrôles de l'instrument »). Mais pour 63 lui-même, c'est une **inférence sur la
  génération du dossier**, pas une mesure directe. *Ce qui trancherait* : re-rendre les cadres 60, 62
  et 63 à l'atelier `c4612ce`. Si 63 avait été réécrit depuis, A7, C9, C10 et C11 seraient à reprendre
  (A1 et A2 tiendraient quand même : ils sont énoncés **à l'intérieur** de la capture).
- **(C) États non capturés** : cadre 60 (« le septième coup — la vendetta est visible »), cadre 62
  (« ce qui est en cours ») et cadre 64 (`reference-manque-1080x2102.png`, « ce qu'on ne peut pas
  faire ») — la référence d'état existe pour 64, **aucune capture en jeu ne lui correspond**. Le refus
  409 traduit et le libellé de l'état « manque » restent non jugés.
- **(D) Les pastilles de cible et la rangée de lieutenant** (« Lt. Kest · Gros bras · Depuis peu »)
  n'ont d'homologue dans aucun cadre fourni ; A5 est donc énoncé comme défaut de rendu intrinsèque
  (coupure de mot + ligne tranchée), pas comme écart à une maquette.
- **(E) Le losange doré sous la jauge** (capture, vers y ≈ 223) : non attribué au bandeau HUD (hors
  périmètre) ou au corps — ma fenêtre de mesure happe l'anneau de la jauge dans les deux images.
  Non classé.
- **(F) La famille de police ne se lit pas depuis une image seule.** A1 s'appuie sur l'absence
  d'empattements au grossissement ×3 et sur la chasse à hauteur de capitale égale, pas sur un
  `fc-match`. *Ce qui trancherait* : l'actif de police réellement assigné à ces libellés.
- **(G) La silhouette de l'avatar (A6) peut être une donnée**, pas une forme : si le médaillon est
  dérivé du lieutenant, un autre lieutenant donnerait une autre silhouette. *Ce qui trancherait* :
  une capture du même écran avec un lieutenant différent.
- **(H) Le HUD et le dock sont hors périmètre** par le brief : leurs valeurs vides (« ARGENT » sans
  montant, « JOUR — », jauge sans palier nommé) n'ont été ni mesurées ni classées.
- **(I) L'animation n'est pas jugée** : le mandat (§ Pièges, ruling du soir du 2026-08-27, rétabli)
  prime sur `dossier.md` l. 79-80, qui porte encore la version périmée « AUCUNE animation ». Aucun
  pixel mouvant n'a été classé en écart, et aucune paire T / T+1 n'a été exigée.

---

## Annexes

### 1. Inventaire de la référence (`reference-1080x2102.png`, cadre 59)

| id | catégorie | bbox (px) | forme / remplissage | texte |
|---|---|---|---|---|
| `D` | décor | (0, 0, 1079, 433) | bleu nuit, silhouettes de toits | — |
| `T.titre` | titre | (51, 479, 507, 520) | — | « Le coup de ce soir », sérif, capitale 42 px, (240, 223, 196), 13,39:1 |
| `T.sous` | texte courant | (51, 542, 878, 567) | — | sous-titre, capitale 26 px, (154, 138, 106), 5,19:1 |
| `T.filet` | séparateur | y 604-607 | trait (61, 48, 36) | — |
| `P` | plaque | (50, 643, 1029, 840) | parchemin plein (242, 236, 224), 980 × 198 | — |
| `P.ava` | médaillon | (89, 679, 211, 800) | cercle Ø 123, disque (221, 211, 192), silhouette 2 627 px | — |
| `P.txt` | texte | x 243→, 2 lignes | sérif noir, gras sur « Lt. Kest », bordeaux sur « La Coil » | — |
| `L.inter` | intertitre | (51, 874, 686, 895) | — | « LES QUATRE FAMILLES DE BRENNAR », capitale 22 px, 4,42:1 |
| `C1` | carte élue | (57, 919, 1022, 1087) | fond (46, 33, 20), bord **doré (138, 106, 34)** 3 px | — |
| `C1.ecu` | écusson | (85, 950, 219, 1057) | 135 × 108 | « C » |
| `C1.nom` | titre de carte | (212, 957, 344, 983) | sérif, capitale 27 px | « La Coil » |
| `C1.sous` | texte | (212, 1000, 354, 1051) | 2 lignes, 4,30:1 | « la ferraille, à / Spine » |
| `C1.stat` | texte | (453, 997, 790, 1019) | **1 ligne**, 338 px | « on n'a jamais croisé leur route » |
| `C1.past` | pastille | (824, 982, 994, 1026) | 171 × 45, trait doré 3 px, encre (217, 171, 78) 7,36:1 | « CE SOIR », capitale 18 px |
| `C2..C4` | cartes | y 1105-1269 / 1287-1451 / 1469-1634 | 970 px de large, fond (36, 28, 20), trait (61, 48, 36) 3 px | Tarcum / Gorge-de-Fer / Saltline |
| `B` | bandeau | y 1780-2102 | fond (20, 26, 33) | — |
| `B.rep` | réplique | 2 lignes, y 1826-1893 | italique claire | « Dites-moi seulement chez qui. Je pars ce soir, on saura demain. » |
| `B.cta` | CTA | (50, 1944, 1029, 2036) | 980 × 93, trait doré 3 px, fond (36, 28, 17) | « L'ENVOYER CE SOIR » (capitale 26 px) + « pas de rappel possible » (261 px) |

Référence d'état `cadre-63` : titre sérif crème (240, 223, 196) capitale 44 px · ligne de coût
**1 ligne de 616 px** · 4 rangées « un envoi » de **127 px**, fond (27, 34, 42), **liseré 3 px** et
**coins arrondis (rayon ≈ 6 px)** · **1** réplique, **1** CTA.

**Couche globale (corps y 434-1780)** : luminance moyenne 58,80 ; part d'encre 16,93 %.

### 2. Inventaire de la capture (`planche_le_conflit_design_system_1080x2400.png`)

Même découpage, même ordre, **aucune partie absente, une partie en trop** (C5, l'ascenseur — qui
n'apparaît toutefois qu'à 1920 et dans l'état « ce qui est rentré »). Valeurs : voir le contrôle
positif pour les 23 grandeurs appariées ; les seules fiches qui diffèrent au-delà de la tolérance
sont `P.ava` (A6), `C1.past` (C1, C2) et les traits de carte (C3, C4).
**Couche globale (corps y 504-1893)** : luminance moyenne 58,20 ; part d'encre 16,60 %.

Fiches sans homologue dans la maquette, propres à l'état « ce qui est rentré »
(`conflit_historique_sans_rang_deterministe.png`) : bandeau de titre conservé (y 551-592), CTA en
cours de défilement (y 1796-1938), rangée de lieutenant (y 1971-1989), rangée de 5 pastilles de
cible (boîtes jusqu'à y 2140, pli à 2142).

### 3. Correspondance des repères

| | px de l'image | largeur CSS | facteur | haut du corps |
|---|---|---|---|---|
| RÉFÉRENCE | 1080 × 2102 | 300 | ×3,6 | y = 434 (20,65 %) |
| CAPTURE 2400 | 1080 × 2400 | 300 | ×3,6 | y = 504 (21,00 %) |
| CAPTURE 1920 | 1080 × 1920 | 300 | ×3,6 | y = 403 (20,99 %) |

**Échelle X = 1,000** (les deux font 1080 px de large) — aucune normalisation horizontale.
**Offset Y = +70 px** entre la référence et les captures 2400 ; toute mesure verticale du temps 3 est
donnée *relative au haut du corps*, jamais en px absolus.
Référence lue : sha256 `3f66a7249e393e12…`. `dossier.md` (08/10) annonce `fd52288d…` : `INDEX.md`
l. 9 explique la re-rendue du 22/12 @ atelier `c4612ce`. Non bloquant, consigné.

### 4. Scripts — `mesures/`, sortie collée dans le `.out` de même nom

Chaque script imprime la taille des images qu'il ouvre et ne contient aucun chemin de compte
(la racine est dérivée de `__file__`).

| script | ce qu'il mesure | contrôle |
|---|---|---|
| `01-reperes.py` | tailles, sha256, frontière décor→corps des 9 images | positif : corps de `p2400` vs `conflit_coup_choisi` (à lire avec `17`) · négatif : réf vs `cadre-59` |
| `02-ou-different.py` | où `p2400` et `conflit_coup_choisi` divergent | profil par rangée : corps identique, divergence sous le dock |
| `03-structures.py` | frontières verticales à x = 540 dans 3 images | — |
| `04-carte1.py` | bords, écusson, textes et pastille de la carte 1 | positif : chaîne de statut à 338 px des deux côtés |
| `05-pastille-et-retour-ligne.py`, `06-pastille-propre.py` | cadre de pastille par ses 4 traits, statut ligne à ligne, arithmétique du retour à la ligne (`06` corrige les fenêtres de `05`, contaminées par le bord de carte) | positif : chaîne sur 1 ligne dans les cartes 2-4 de la capture |
| `07-parties.py` | titre, sous-titre, intertitre, parchemin, bandeau, CTA | positif : largeur du sous-titre identique (828 px) |
| `08-avatar-cartes-couche.py`, `09-avatar-correct.py` | cartes 2-4, couche globale, silhouette (`09` corrige `08`, qui échantillonnait le parchemin au lieu du disque : la teinte se prend par histogramme **dans** le cercle) | négatif : 0/300 px d'encre sur le parchemin nu |
| `10-cartes-cta-replique.py` | cartes 2-4, écussons, libellé du CTA, réplique | positif : mention du CTA identique (261 px) |
| `11-historique.py`, `12-historique-couleurs.py` | état « ce qui est rentré » : titres, polices, rangées | positif : « Le prochain coup » identique (417 px, capitale 42 px) dans les deux états du jeu |
| `13-resolutions.py` | ascenseur, gouttière, proportions, ce qui est tranché | positif : gouttière 5,09 % en réf **et** en capture |
| `14-doublons-et-losange.py` | nombre de CTA et de répliques par image | positif : 1 cadre de bouton dans cadre 59, cadre 63 et « coup choisi » |
| `15-contrastes.py` | contrastes sur l'art réel, réf **et** capture | positif : encre identique des deux côtés, donc écart de contraste nul |
| `17-controles-et-pli.py` | localisation des 2 % du contrôle positif ; fraîcheur du dossier `maquette-2026-09-23` ; pli | 99,75 % des écarts sur un bord ; 0,000 % hors biseau bas ; pli identique dans les deux états |
| `18-temoin-et-pastilles.py` | discrimination de l'instrument, profil du biseau, boîtes des pastilles | 48,8 % / 44,0 % entre cadres différents contre 0,616 % entre copies |
| `19-pastilles-et-rangees.py` | lignes de texte des 5 pastilles, liseré et rayon des rangées | positif : pastilles 1, 2, 5 à 2 lignes contre 3 pour 3 et 4 |
| `20-ligne-cout.py` | ligne de coût, 1 ligne contre 2 | positif : intertitre apparié à 582 / 587 px |
| `16-comptes-du-rapport.py` | auto-audit : comptes de l'en-tête contre la table | accord tête/table, et 23 lignes de contrôle positif |

Les crops de lecture (`avatars.png`, `titres.png`, `serif.png`, `pastilles.png`) ont été produits
dans le répertoire temporaire de session, pas dans le dépôt.
