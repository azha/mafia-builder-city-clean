# Juge visuel ⊥ — ㉙ Le conflit (`ecran_conflit`) — r8 — 2026-12-22

Juge à contexte vierge. N'ont été lus : `dossier.md`, `mandat.md`, les deux images de référence,
`INDEX.md` (racine et passe), les captures listées ci-dessous. N'ont **pas** été lus : `Assets/`,
les notes d'implémentation, les rapports r1→r7 de cet écran, l'historique git. Aucune porte Unity,
aucun lancement d'Unity.

**Référence faisant autorité** : `Tools/juge-visuel/ecran_conflit/reference-1080x2102.png`
(cadre 59, « Le premier coup — on n'a jamais croisé personne ») et
`reference-manque-1080x2102.png` (cadre 64, « Ce qu'on ne peut pas faire »).

**Captures jugées** (dans `Tools/juge-visuel/passe-complete-2026-12-22/`) :

| # | fichier | rôle ici |
|---|---|---|
| 128 | `128-le-conflit-design-system-1080x2400.png` | **témoin principal** — état nominal, même état que le cadre 59 |
| 128 | `128-le-conflit-design-system-1080x1920.png` | 2ᵉ résolution, non défilé |
| 129 | `129-le-conflit-design-system-bas-1080x1920.png` | 2ᵉ résolution, défilé en bas |
| 122 | `122-le-conflit-1080x2400.png` | **la planche nommée par `dossier.md`** (`planche_le_conflit_1080x2400.png`) |
| 099 | `099-…-rivauxconflit-…-1080x2400.png` / `-1080x1920.png` | état « aucun gros bras » (sans référence) |
| 098 | `098-…-rivauxconflitbas-…-1080x1920.png` | idem, défilé |
| 126 | `126-conflit-historique-sans-rang-deterministe.png` | état « ce qui est rentré » (sans référence) |
| 127 | `127-conflit-coup-choisi-deterministe.png` | état « coup choisi » (sans référence propre ; comparable au cadre 59) |

---

## Verdict : NON APPROUVÉ

La planche que le dossier nomme comme LA capture de cet écran (122) montre un corps d'écran
**entièrement vide** — 0 pixel d'encre sur 1 650 rangées — alors que son test est marqué PASSED ;
et sur la planche pleine (128), le contour des quatre écussons est **rompu et doublé d'anneaux**
que la maquette n'a pas, tandis que les quatre libellés qui portent le « ce soir » de la maquette
ont disparu des quatre endroits où elle les écrit.

Comptes : **A = 1 · B = 7 · C = 5** (A/B = ce qu'un joueur perçoit ; C = pixel ou nuance).

---

## Contrôle positif — ce que l'instrument trouve ÉGAL

Toutes ces grandeurs sont mesurées entre la **référence** et **128-…-1080x2400**, à l'échelle du
dossier (1080 px = 300 CSS des deux côtés ⇒ **comparaison en px bruts en X**).

| # | grandeur | référence | jeu | écart | script |
|---|---|---|---|---|---|
| 1 | largeur du panneau crème | 980 px | 978 px | −2 px (0,2 %) | m1 |
| 2 | hauteur du panneau crème | 198 px | 198 px | 0 | m1 |
| 3 | hauteur de la bande de titre | 171 px | 171 px | 0 | m1 |
| 4 | gouttière entre cartes famille | 18 px | 18 px | 0 | m1 |
| 5 | fond de corps | (39,28,19) | (39,28,19) | 0/255 | m2 |
| 6 | fond du panneau crème | (242,236,224) | (242,236,224) | 0/255 | m2 |
| 7 | bord de la carte choisie | (138,106,34) | (138,106,34) | 0/255 | m2 |
| 8 | bord de carte normale | (61,48,36) | (61,48,36) | 0/255 | m2 |
| 9 | bord du bouton d'envoi | (90,74,42) | (90,74,42) | 0/255 | m2 |
| 10 | encre du titre | (240,223,196) | (240,223,196) | 0/255 | m2 |
| 11 | encre du nom de famille | (239,230,212) | (239,230,212) | 0/255 | m2 |
| 12 | encre du statut rival | (144,133,112) | (144,133,112) | 0/255 | m2 |
| 13 | encre de la citation | (205,214,224) | (205,214,224) | 0/255 | m2 |
| 14 | encre du libellé de bouton | (217,171,78) | (217,171,77) | 1/255 | m2 |
| 15 | gabarit de l'écusson | 94 × 108 px | 94 × 108 px | 0 | m4 |
| 16 | disque de l'avatar | 123 × 122 px | 123 × 122 px | 0 | m4 |
| 17 | hauteur de capitale « T » (Tarcum) | 26 px | 26 px | 0 | m3 |
| 18 | hauteur de capitale « C » (écusson) | 31 px | 31 px | 0 | m3 |
| 19 | écart bas du bouton → bas du panneau | 54 px | 54 px | 0 | m1 |
| 19b | boîte du bouton d'envoi | 980 × 105 px | 978 × 104 px | −2 / −1 px | m8 |
| 19c | abscisse de départ du nom de famille | x = 211 | x = 213 | +2 px | m8 |
| 20 | palette du corps : part sombre / part crème | 85,2 % / 10,7 % | 85,6 % / 10,8 % | +0,4 / +0,1 pt | m7 |
| 21 | luminance moyenne du corps | 54,07 | 54,56 | +0,5 | m7 |
| 22 | densité d'encre du corps (lum > 60) | 15,01 % | 15,23 % | +0,22 pt | m7 |
| 23 | rythme vertical (8 frontières sur 9) | — | — | ≤ 0,5 % de la hauteur de corps | m7 |

**Le piège sRGB/linéaire ne se manifeste pas ici** : dix aplats translucides ou superposés
(panneau crème, disque d'avatar, fonds d'écusson choisi et normal, fonds de carte choisie et
normale, barre basse, bouton, bande de titre, filets) tombent tous à **≤ 4/255 par canal**, sans
biais de signe. Le client ne recopie pas une opacité CSS à tort sur cet écran.

Contrôles de l'instrument : hauteur d'image 2102 vs 2400 → DISCRIMINE (m1) ; encre/fond du titre
séparés de 206/255 → DISCRIMINE (m2) ; largeur d'encre du badge +15 px → DISCRIMINE (m3) ; masse
du trait d'écusson +32 % → DISCRIMINE (m4) ; 131 615 px clairs sur 128 vs 0 sur 122 → DISCRIMINE
(m5) ; cartes visibles 128-1920 ≠ 129-1920 → DISCRIMINE (m6).

---

## 0. L'écran, tel que la maquette le dit

**But.** Choisir chez quelle famille rivale on envoie un lieutenant *cette nuit*, puis l'envoyer.
Le geste est unique, daté et irréversible : « on saura demain », « pas de rappel possible ».

**Ordre de lecture.** 1) La **bande de titre** brune, « Le coup de ce soir » en serif crème de
32 px de capitale, seul grand corps de l'écran. 2) Le **panneau crème** — la seule grande surface
claire de la page (10,7 % de l'aire du corps), qui énonce la décision en cours en une phrase :
« On envoie **Lt. Kest** chez **La Coil**, sur **leurs installations** ». 3) La **liste des quatre
familles**, dont la première est cerclée d'or et porte un badge — c'est là que le choix se fait.
Puis, tout en bas, la **barre d'action** bleu nuit : la réplique du lieutenant, et le bouton d'or.

**Zones.** (a) bandeau HUD + décor de district (chrome) ; (b) bande de titre + sous-titre, séparée
par un filet ; (c) corps défilant : panneau crème, intitulé de section, quatre cartes ; (d) barre
d'action basse, détachée par un filet bleu, qui porte la citation et le CTA.

**Traits d'identité.** ① le **panneau crème** posé sur un écran par ailleurs noir-brun — c'est
l'unique tache claire ; ② les **quatre écussons** à initiale, contour d'or **continu**, en colonne
à gauche ; ③ la **carte choisie** cerclée d'or avec son badge et son halo, les trois autres
éteintes ; ④ la **barre bleu nuit** qui change de famille de couleur pour isoler le geste ;
⑤ la cadence d'une nuit — « **ce soir** » répété au titre, au badge et au bouton, « on saura
demain » au sous-titre et à la citation.

---

## 4. Lecture globale — l'écran en jeu se lit-il comme la maquette ?

Sur la planche pleine (128), **oui, à peu de chose près** : le but est lisible, l'ordre de lecture
est le même (titre → panneau crème → quatre cartes → bouton), les traits d'identité ①, ③ (moins
son halo, F6) et ④ sont là, et la couche globale est quasiment superposable — palette 85,2/10,7 % contre 85,6/10,8 %,
luminance moyenne 54,07 contre 54,56, densité d'encre 15,01 % contre 15,23 %, huit frontières
verticales sur neuf à moins de 0,5 % de la hauteur du corps. Les couleurs sont recopiées à
0–4/255 près, partout. C'est un portage fidèle.

Trois choses, pourtant, changent ce qu'un joueur voit.

**(1) La capture qui porte le nom de l'écran est vide.** `122-le-conflit-1080x2400.png`, que
`dossier.md` désigne comme la planche attendue, montre le HUD, le décor, la bande de titre, son
filet, le fond de corps et la barre d'onglets — et **rien d'autre** : zéro titre, zéro panneau
crème, zéro carte, zéro bouton. Son test est marqué PASSED. Quel que soit le banc qui l'a
produite, l'écran y est injouable, et c'est la seule planche que le dossier nomme.

**(2) Le trait ② est cassé.** Les quatre écussons ne sont plus des contours fermés : le haut est
un bâton suspendu, les deux coins sont deux **anneaux détachés**, et le trait est **interrompu sur
2 à 3 rangées** entre l'anneau et le flanc — sur les quatre cartes, aux deux résolutions, dans
chacun des états où l'écran est garni (128, 129, 099, 127). +23 à +32 % de masse d'or par écusson. À la première lecture, la colonne de
gauche n'est plus une file de blasons mais une file d'objets démontés.

**(3) Le trait ⑤ a disparu.** La maquette dit « ce soir » quatre fois ; le jeu ne le dit nulle
part : « Le coup de ce soir » → « Le prochain coup », badge « CE SOIR » → « EN COURS »,
« L'ENVOYER CE SOIR » → « L'ENVOYER », « Je pars ce soir » → « J'y vais ». Le sous-titre et la
citation gardent « on saura demain », donc la cadence d'une nuit n'est plus portée que par
l'issue, plus par l'engagement. Et « EN COURS » sur la famille choisie **dit autre chose** que
« CE SOIR » : il annonce un coup déjà parti, alors que le bouton d'envoi est encore là.

Effet de bord du (3) : le badge « EN COURS » est 15 px plus large, mange 17 px à la colonne de
statut, et le statut de la **carte choisie** — la seule des quatre — **passe sur deux lignes**.

---

## 3. Écarts

Format imposé par `dossier.md`. Colonne **A/B/C** : ruling user du 07/10 (A/B = ce qu'un joueur
perçoit ⇒ à corriger ; C = pixel ou nuance ⇒ consigné). `critère` est **NOUVEAU** partout : le
mandat m'interdit de lire les rapports r1→r7, je ne peux donc pas savoir ce qui a déjà été relevé.

| id | gravité | A/B/C | critère | écart | mesure | ce que je n'ai pas pu vérifier |
|---|---|---|---|---|---|---|
| `F1` | BLOQUANT | A | NOUVEAU | **La planche nommée par le dossier (122) a un corps d'écran entièrement vide** : ni titre, ni sous-titre, ni panneau crème, ni les quatre cartes, ni la citation, ni le bouton d'envoi. Seuls subsistent le HUD, le décor, la bande de titre vide, son filet et la barre d'onglets. | m5 : **0** px de luminance > 70 sur y 500..2150 (891 000 px échantillonnés) ; pixel le plus clair du corps = le filet lui-même, (61,49,34). Même compteur sur 128 : **131 615** px (14,77 %). Les 10 boîtes de parties attendues sont toutes à 0. | si ce banc (`PlancheChantierCCapturePlayModeTests`) est censé monter l'écran garni ; la garde anti-vide du dossier (« pixels hors du fond dominant > 0 ») passe quand même, le HUD et les onglets suffisent à la satisfaire |
| `F2` | MAJEUR | B | NOUVEAU | **Contour des écussons rompu, et doublé de deux anneaux détachés** aux coins hauts. La maquette trace un contour d'or continu (bâton haut de 80 px, coins arrondis, flancs ininterrompus). | m4, écusson c1 : réf dy=0 → **1 segment** `(92,171)` ; jeu dy=0 → **3 segments** `(94,101) (109,158) (165,173)` ; jeu dy=20 → **aucun pixel d'or**. Rangées interrompues : réf **0** sur les 4 écussons ; jeu **2, 3, 3, 3**. Masse d'or : c1 1 499 → 1 979 (+32 %), c2 1 329 → 1 655 (+25 %), c3 1 419 → 1 742 (+23 %), c4 1 380 → 1 708 (+24 %). Gabarit identique (94×108). Présent aussi sur 128-1920, 129, 099, 127 (m6 §5). | — |
| `F3a` | MAJEUR | B | NOUVEAU | **Titre : « Le coup de ce soir » → « Le prochain coup »** | m3 : encre du titre réf x 51..506 (l=456) ; jeu x 52..468 (l=417). Hauteur de capitale 32 → 33 px. | si un ruling DA postérieur au 08/10 a retiré « ce soir » — le dossier ne liste aucun écart assumé de libellé |
| `F3b` | MAJEUR | B | NOUVEAU | **Badge de la famille choisie : « CE SOIR » → « EN COURS »** — le sens change : la maquette marque la cible *choisie pour cette nuit*, le jeu annonce un coup *déjà en cours*, alors que « L'ENVOYER » est encore proposé. | m3 : boîte d'encre réf (824,979)–(994,1029) l=171 ; jeu (807,1054)–(992,1101) l=186, soit **+15 px** et bord gauche **−17 px**. | idem F3a ; et si un état « déjà envoyé » distinct existe, non capturé |
| `F3c` | MAJEUR | B | NOUVEAU | **Bouton d'envoi : « L'ENVOYER CE SOIR » → « L'ENVOYER »** | m3 : encre du libellé réf x 95..503 (l=409) ; jeu x 93..326 (**l=234**, −43 %). Géométrie du bouton conservée (m8 : réf x 50..1029 y 1938..2042, h 105 ; jeu x 51..1028 y 1994..2097, h 104 ; bord (90,74,42) identique). | idem F3a |
| `F3d` | MAJEUR | B | NOUVEAU | **Citation : « …Je pars ce soir, on saura demain. » → « …J'y vais, on saura demain. »** — passe de 2 lignes à 1. | m3 : réf **2** lignes (1826–1856 x 52..935 ; 1869–1893 x 50..201) ; jeu **1** ligne (1930–1960 x 52..990). Conséquence mesurée : barre basse 310 px → 257 px, seule frontière du rythme hors tolérance (+3,1 % de la hauteur du corps, m7). | idem F3a |
| `F4` | MAJEUR | B | NOUVEAU | **Le statut de la carte choisie passe sur deux lignes** (« on n'a jamais croisé leur / route »), seule des quatre cartes ; la maquette le tient sur une ligne, comme les trois autres. | m3 : c1 réf **1** ligne (997–1015, x 620..790) ; c1 jeu **2** lignes (1055–1072 x 621..774 ; 1083–1098 x 718..773). c2/c3/c4 : 1 ligne des deux côtés, x 654..799 contre 656..799. Cause mesurée : les 17 px pris par le badge (F3b). | — |
| `F5` | MAJEUR | B | NOUVEAU | **Sur la capture 127, les quatre initiales des écussons sont absentes** (écussons vides), alors que le contour, la géométrie et le reste de l'écran sont identiques à 128. | m6 §6 : px clairs (lum > 120) dans l'écusson — 128 : **359, 314, 401, 362** ; 127 : **0, 0, 0, 0** ; 099 : 314, 317, 383, 362. Les 8 traits longs de cartes de 127 sont au pixel près ceux de 128. | si c'est l'écran ou le banc de `ConflitHistoryVisualPlayModeTests` : non reproduit par 128 au même état. Trancherait : relancer 127 et recomparer |
| `F6` | MINEUR | C | NOUVEAU | **Le halo d'or extérieur de la carte choisie est absent.** La maquette pose une frange de 4 px au-dessus du bord ; le jeu n'a que le bord. | m1 : au seuil 38, réf carte 1 = **918**..1089 contre **922**..1086 au seuil 60 ⇒ 4 px de halo ; jeu 997..1158 aux deux seuils. Profil x=540 : réf y 918–921 = (50,37,19)→(68,51,23) sur fond (34,25,17) ; jeu y 993–996 = (35,26,18) = le fond. | — |
| `F7` | MINEUR | C | NOUVEAU | **Le glyphe d'avatar diffère** : la maquette dessine un buste plein (tête ovale pleine, encolure marquée) ; le jeu dessine une silhouette encapuchonnée dont la tête est **creuse** et 1,6× plus large. | m4 : réf dy=0 étendue 26 px / encre 26 px (**PLEIN**) ; jeu dy=0 étendue 45 px / encre 23 px (**CREUX**), idem à dy = −6, 6, 12. Aire totale 2 582 → 2 877 px (+11 %). Disque (123×122) et couleurs (221,211,192) / (207,196,166) identiques. | — |
| `F8` | MINEUR | C | NOUVEAU | **Cartes et badge 2–3 px plus bas que la maquette.** | m1 : hauteur de carte réf 164/164/165 px → jeu 162/162/162/162 px (−2 à −3 px, soit 0,2–0,3 % de la largeur du panneau). m3 : badge h 51 → 48 px. Gouttières 18 px inchangées. | — |
| `F9` | MINEUR | C | NOUVEAU | **Hauteurs de capitale +1 px sur trois textes** (titre 32→33, sous-titre 19→20, intitulé de section 17→18). Deux autres (Tarcum, initiale d'écusson) sont égales. | m3. Titre +3,1 % (dans la tolérance de 5 %) ; sous-titre +5,3 % et intitulé de section +5,9 % — juste au-dessus du seuil, sur des textes de 19 et 17 px où 1 px pèse. | la famille de police depuis une image seule — le dossier établit DejaVu Sans/Serif des deux côtés, donc **pas d'arbitrage de police ici** |
| `F10` | MINEUR | C | NOUVEAU | **Sur la capture 126, la rangée de cibles (« leurs gros bras », « leur argent », « leurs informateurs », « leurs installations », « leur tête ») est coupée par le bas de la zone défilante**, le « s » final de deux puces tombant dans le fondu. | m6 §1 : contenu dans le cadre (x 51..1074, dont l'ascenseur 1071–1074). Poignée d'ascenseur 511..1571 ; le hublot se ferme sur un fondu (y 2137..2140 = (13,13,13)) juste avant le filet de la barre basse à y=2142 ⇒ la poignée n'est **pas** en bas de course, donc la suite existe. Aucune capture défilée n'accompagne 126. | que la rangée soit atteignable : trancherait une capture « 126-bas » comme 129 l'est pour 128 |
| `A1` | ASSUMÉ | — | — | Décor de scène (silhouette de district derrière le HUD) + losange et filet d'or du bandeau, absents de la maquette. | Bande de décor : luminance médiane réf 8,6 contre jeu 7,8 ; p95 16,3 contre 10,8. Aucun trou, aucune tache claire, aucun libellé de repli. **Rendu proprement.** | — |
| `A2` | ASSUMÉ | — | — | Valeurs de HUD d'un compte neuf (128 : « ARGENT — », « JOUR — », pas de mot d'humeur ; 099/122 : 10 000 €, JOUR 1, Aube, Froid). DONNÉES, pas forme. | Le gabarit du HUD est le même dans les trois cas ; aucun libellé technique visible. | si l'état « — » de 128 est voulu ou un HUD non alimenté par ce banc |
| `A3` | ASSUMÉ | — | — | Noms de rivaux de fiction (La Coil, Tarcum, Gorge-de-Fer, Saltline) et cible dite « leurs installations », sans adresse ni butin nommé. | Conformes au cadre 59 réécrit, au mot près (m3 : largeurs d'encre des statuts 654..991 contre 656..993). | — |
| `A4` | ASSUMÉ | — | — | Barre d'onglets du shell (EMPIRE / FAMILLE / FILIÈRE / PLUS) sous l'écran, absente du gabarit `.tel`. | Chrome : elle ne recouvre pas le contenu (m6 §4 : le hublot s'arrête à y=1412, le filet de barre basse commence à 1413 aux deux résolutions). | — |

**Rien n'a été trouvé EN TROP** dans le corps de 128 par rapport au cadre 59, hors l'ornement de
F2 : la liste des parties est exactement celle de la maquette, dans le même ordre.

---

## 5. Autres résolutions

| capture | verdict | détail |
|---|---|---|
| **128-1080x1920** (non défilé) | **tient** | Panneau crème 978 px de large, 198 px de haut — identiques au 2400 (m6 §2). Le corps défile : 2 cartes pleines + la 3ᵉ sous un fondu propre (y 1400→1412, (22,19,16)→(14,13,13)), puis le filet de la barre basse à 1413. Contenu dans le cadre, x 51..1074 (1071–1074 = l'ascenseur). La barre basse et le bouton gardent leur géométrie (bouton x 51..1028 y 1514..1617, 978×104 — identique au 2400 ; 54 px sous le bouton). Ordre de lecture conservé. |
| **129-1080x1920** (défilé) | **tient** | Les **quatre** familles visibles (9 traits longs contre 6 en 128-1920 — contrôle négatif du défilement). Poignée d'ascenseur 601..1405 sur un hublot finissant à 1412 ⇒ **fin de contenu atteinte** : après Saltline, il n'y a rien d'autre. Panneau crème toujours 978 px de large. |
| **099-1080x2400 / -1920, 098-1920** | **tient** (état sans référence) | État « aucun de vos lieutenants n'est du genre Gros bras », CTA « RECRUTER UN NOUVEAU LIEUTENANT ». Panneau crème 978×195, cartes aux mêmes abscisses (994/1174/1354/1534), bouton x 51..1028 y 1994..2097 — le libellé long **ne déborde pas**. Les quatre cartes portent une 3ᵉ ligne d'humeur absente du cadre 59 : **non jugeable**, le cadre 60 qui la montrerait n'est pas fourni. F2 présent (4 rangées interrompues par écusson). |
| **126** | **tient, avec F10** | Contenu dans le cadre. Pas de référence fournie pour « Ce qui est rentré » (cadre 63) ⇒ aucune mesure de fidélité possible ; seuls les contrôles structurels ont été faits. |
| **127** | **ne tient pas : F5** | Géométrie au pixel près celle de 128 (mêmes 8 traits longs), mais les 4 initiales d'écusson manquent (0 px clair contre 359/314/401/362). |
| **122** | **ne tient pas : F1** | Voir F1. |

---

## 6. Ce que je n'ai pas pu vérifier

1. **L'état « Ce qu'on ne peut pas faire » (cadre 64), pourtant référence d'autorité du dossier,
   n'a aucune capture.** Les trois plaques « Savoir qui elles sont / Leur parler / Les faire
   suivre » et leur « rien derrière » n'apparaissent dans aucune des neuf captures ; 129 prouve
   que le défilement de l'état nominal se termine après Saltline, donc ce bloc n'est pas plus bas.
   Je ne peux pas dire s'il est absent du client ou simplement non capturé.
   *Trancherait* : une capture de cet état, sous le shell, aux deux résolutions.
2. **Les cadres 60, 62, 63 (« la vendetta est visible », « Ce qui est en cours », « Ce qui est
   rentré ») sont annoncés comme références d'état mais aucun fichier n'est fourni.** 126 et la
   3ᵉ ligne d'humeur de 099 relèvent de ces cadres : jugés structurellement seulement.
   *Trancherait* : rendre ces cadres comme les 59 et 64 l'ont été (`Tools/rendre-tel.py … 3.6`).
3. **Le « ce soir » retiré (F3a–F3d) est-il un écart ou un arbitrage DA ?** `dossier.md` (08/10)
   décrit la réécriture du cadre 59 chaîne par chaîne, et le client la suit **exactement** pour
   « sur leurs installations », « la ferraille, à Spine », « on n'a jamais croisé leur route »,
   « on choisit qui y envoyer », « pas de rappel possible » — mais pas pour « ce soir ». Aucun
   écart assumé de libellé n'est listé. Je ne lis ni le code ni les rulings.
   *Trancherait* : la table de chaînes du back au SHA de la pile, ou un ruling daté postérieur
   au 2026-10-08.
4. **F5 (initiales absentes sur 127) : écran ou banc ?** Non reproduit par 128 au même état.
   *Trancherait* : relancer `Capture_CoupChoisi_Deterministe` et recomparer.
5. **F1 (122 vide) : écran ou banc ?** Le test est marqué PASSED et sa garde anti-vide est
   satisfaite par le chrome seul. *Trancherait* : savoir si `PlancheChantierCCapturePlayModeTests`
   monte le contrôleur garni — hors de mon périmètre (je ne lis pas `Assets/`).
6. **La bande de titre est-elle fixe ou défilante ?** Elle est présente en 128-1920 et absente en
   129-1920 : elle défile. La maquette est une image fixe et ne peut pas le dire.
   *Trancherait* : le cadre 62 ou 63 rendu, où la liste est plus longue que le hublot.
7. **Aucune paire T / T+1 s** d'un même état n'est fournie : je ne peux rien mesurer sur le
   mouvement. (Sans objet pour le verdict : le ruling du soir du 2026-08-27, rappelé par le
   mandat, **autorise** l'animation ; un pixel qui bouge n'est pas un écart. La ligne
   « animation : AUCUNE » de `dossier.md` recopie la version périmée du ruling.)
8. **La police**, depuis une image, ne se lit pas. Le dossier établit par `fc-match` que le rendu
   et le client partagent DejaVu Sans / DejaVu Serif ⇒ **aucun ARBITRAGE de police n'est ouvert
   ici** ; les +1 px de capitale (F9) sont du rendu, pas de la famille.
9. **Le décor de scène** est déclaré assumé mais sans image de référence : j'ai seulement vérifié
   qu'il est sombre, continu et sans trou (A1) — pas qu'il est *le bon* décor.

---

## Annexes

### 1. Inventaire de la référence (cadre 59)

Échelle : 1080 px = 300 CSS, ×3,6. Les % sont donnés sur la **largeur du panneau** (980 px) ou sur
la **hauteur du corps** (y 434..2090, 1 656 px).

| id | catégorie | parent | bbox px | forme / remplissage | texte | relations |
|---|---|---|---|---|---|---|
| `H` | chrome | écran | 0,0–1080,220 | HUD sombre, jauge circulaire cerclée d'or | ARGENT / 24 850 € · JOUR 12 / Plein jour · Tiède / CHALEUR | traverse la gouttière |
| `D` | décor | écran | 0,220–1080,433 | silhouettes de district, lum médiane 8,6 | — | sous `H` |
| `T` | bande de titre | corps | 0,434–1080,604 (0–10,3 %) | aplat (32,24,15), filet bas (61,48,36) | « Le coup de ce soir », capitale 32 px, serif, encre (240,223,196) | 45 px sous le haut de bande |
| `T.sous` | texte | `T` | 51,543–877,566 | — | « On choisit une famille, on choisit qui y envoyer. On saura demain. », capitale 19 px, encre (154,138,106) | 23 px sous le titre |
| `P` | panneau | corps | 50,643–1029,840 (12,6–24,5 %) | rect arrondi, aplat **(242,236,224)**, 980×198 | — | 37 px sous le filet (y 606) |
| `P.av` | médaillon | `P` | 89,679–211,800 | disque 123×122, fond (221,211,192), buste **plein** (207,196,166) | — | 39 px du bord gauche du panneau |
| `P.txt` | texte | `P` | 242,699–817,775 | — | « On envoie **Lt. Kest** chez **La Coil**, sur **leurs installations**. » serif, encre (42,33,24) | 2 lignes |
| `S` | intitulé | corps | 52,874–685,895 (26,6 %) | — | « LES QUATRE FAMILLES DE BRENNAR », capitale 17 px, interlettrée, encre (138,127,107) | 34 px sous `P` |
| `C1` | carte | corps | 50,922–1029,1086 (29,5 %) | rect arrondi, fond (46,33,20), **bord 3 px (138,106,34)**, halo extérieur 4 px | — | h 165 px |
| `C1.ec` | écusson | `C1` | 85,950–178,1057 | 94×108, fond (74,54,24), **contour d'or continu** (0 rangée interrompue) | « C », capitale 31 px | 35 px du bord gauche |
| `C1.nom` | texte | `C1` | 212,957–353,1051 | — | « La Coil » serif, encre (239,230,212) ; « la ferraille, à Spine » (144,133,112) | — |
| `C1.st` | texte | `C1` | 454,997–790,1019 | — | « on n'a jamais croisé leur route », **1 ligne**, capitale 17 px | aligné à droite de la colonne |
| `C1.bg` | badge | `C1` | 824,979–994,1029 | pilule, bord (138,106,34), l=171 h=51 | « CE SOIR », encre (217,171,78) | 35 px du bord droit |
| `C2..C4` | cartes | corps | 1105–1268 / 1287–1450 / 1469–1633 | fond (36,28,20), bord 3 px (61,48,36) | Tarcum / Gorge-de-Fer / Saltline, statuts sur 1 ligne x 656..993 | gouttières 18 px |
| `B` | barre | écran | 0,1780–1080,2097 (81,3–100 %) | aplat **(20,26,33)**, filet haut (44,54,64) | — | h 310 px jusqu'au bord du gabarit |
| `B.cit` | texte | `B` | 50,1826–935,1893 | — | « Dites-moi seulement chez qui. Je pars ce soir, on saura demain. » italique, **2 lignes**, encre (205,214,224) | — |
| `B.cta` | bouton | `B` | 50,1938–1029,2042 (980×105) | rect arrondi, fond (36,28,17), bord 3 px (90,74,42) | encre x 95..986 ; « L'ENVOYER CE SOIR » (217,171,78), l. d'encre 409 px · « pas de rappel possible » (154,138,106) | 54 px au-dessus du bord du gabarit |

**Couche globale (corps)** : palette (32,26,20) 85,2 % · (240,234,221) 10,7 % · (74,51,24) 1,1 % ·
(93,72,43) 0,7 % · (140,103,36) 0,7 % · (57,67,87) 0,6 % · (42,53,67) 0,5 % · (148,135,104) 0,5 %.
Luminance moyenne 54,07, médiane 29,48. Densité d'encre 15,01 %.

### 2. Inventaire de la capture (128-…-1080x2400)

Même découpage. **Toute partie visible a sa fiche, y compris celles qui « ont l'air pareilles ».**

| id | bbox px | ce qui change par rapport à la fiche de référence |
|---|---|---|
| `H` | 0,0–1080,142 | valeurs en « — » (A2) ; filet d'or (172,138,60) à y=141 et losange en plus (A1) |
| `D` | 0,143–1080,503 | plus haute (écran plus long) ; lum médiane 7,8 (A1) |
| `T` | 0,504–1080,674 | **h 171 px, identique** ; aplat (34,22,13), filet (61,49,34) ; **texte « Le prochain coup »** (F3a), capitale 33 px |
| `T.sous` | 52,615–879,639 | identique au mot et à la couleur près (0/255) ; capitale 20 px |
| `P` | 51,714–1028,911 | 978×198, (242,236,224) — **égal** |
| `P.av` | 90,750–212,871 | disque 123×122 identique ; **silhouette creuse et encapuchonnée** (F7) |
| `P.txt` | 243,772–819,848 | texte identique, encre (42,34,22) |
| `S` | 52,948–691,969 | identique ; capitale 18 px (F9) |
| `C1` | 51,997–1028,1158 | h **162** px (F8) ; fond (46,34,22), bord (138,106,34) — **égal** ; **pas de halo** (F6) |
| `C1.ec` | 87,1024–180,1131 | 94×108 — égal ; **contour rompu + 2 anneaux**, 2 rangées sans trait, +32 % d'or (F2) ; « C » capitale 31 px |
| `C1.st` | 502,1055–774,1098 | **2 lignes** (F4) ; réf 454,997–790,1019, 1 ligne |
| `C1.bg` | 807,1054–992,1101 | **l=186 (+15), h=48 (−3)**, « EN COURS » (F3b) |
| `C2..C4` | 1177–1338 / 1357–1518 / 1537–1698 | h 162 px ; fonds, bords, textes et statuts **égaux** ; écussons touchés par F2 |
| `B` | 0,1893–1080,2150 | h **257** px (citation sur 1 ligne, F3d) ; aplat (22,28,34), filet (42,53,64) — égal |
| `B.cit` | 52,1930–990,1960 | **1 ligne**, « …J'y vais, on saura demain. » (F3d) |
| `B.cta` | 51,1994–1028,2097 (978×104) | fond (34,28,13), bord (90,74,42) — égal ; encre x 93..988 ; **« L'ENVOYER »**, l. d'encre 234 px (F3c) |
| `O` | 0,2152–1080,2400 | **EN TROP par rapport au gabarit `.tel`** : barre d'onglets du shell — chrome, ASSUMÉ (A4) |

**Couche globale (corps)** : palette (33,26,20) 85,6 % · (240,234,221) 10,8 % · (89,73,44) 1,0 % ·
(107,99,85) 0,7 % · (72,54,26) 0,6 % · (138,106,34) 0,6 % · (42,53,64) 0,4 % · (147,134,107) 0,4 %.
Luminance moyenne 54,56, médiane 29,11. Densité d'encre 15,23 %.

### 3. Correspondance des repères

- **X** : référence 1080 px = 300 CSS (×3,6) ; capture 1080 px = 300 CSS (×3,6) ⇒ rapport
  **1,000**. Toute largeur se compare **en px bruts**. Décalage mesuré du bord gauche du contenu :
  réf x=50, jeu x=51 ⇒ **+1 px**.
- **Y** : la référence est un gabarit de 2102 px, la capture fait 2400 (ou 1920). On n'aligne
  **pas** par le pixel absolu mais par repères, et on exprime en % de la hauteur du corps :
  - haut de la bande de titre : réf **434** ↔ jeu **504** (offset +70) — origine des % ;
  - panneau crème : réf 643 ↔ jeu 714 (+71) ;
  - intitulé de section : réf 874 ↔ jeu 948 (+74) ;
  - haut de la carte 1 : réf 922 ↔ jeu 997 (+75) ;
  - filet de la barre basse : réf 1780 ↔ jeu 1893 (+113) — **seul offset qui dérive**, et il est
    expliqué : la citation passe de 2 lignes à 1 (F3d).
  - hauteur de corps : réf 1 656 px (434..2090) ; jeu 1 646 px (504..2150).
- Toute mesure du §3 cite ce tableau par l'intermédiaire de son script (`m1`..`m7`).

### 4. Scripts

Dans `mesures/`, chacun imprime la taille de chaque image ouverte, porte un contrôle positif et
un contrôle négatif, et a sa sortie collée à côté :

| script | ce qu'il mesure | sortie |
|---|---|---|
| `outils.py` | fonctions communes (médiane de fenêtre, cœur de glyphe, lignes d'encre, bandes, contraste WCAG) | — |
| `m1-reperes.py` | échelle, frontières horizontales, panneau crème, cartes, barre basse | `sorties-m1.txt` |
| `m2-couleurs.py` | 11 aplats, 6 bords, 11 encres, 11 contrastes | `sorties-m2.txt` |
| `m3-textes.py` | hauteurs de capitale, lignes de statut, badge, libellés, citation | `sorties-m3.txt` |
| `m4-ecussons-avatar.py` | continuité du contour d'écusson, masse d'or, profil du haut, silhouette d'avatar | `sorties-m4.txt` |
| `m5-planche-122.py` | encre du corps de 122, partie par partie, contre 128 | `sorties-m5.txt` |
| `m6-resolutions-etats.py` | gouttière, panneau, cartes visibles, ascenseur, écussons et initiales sur les 9 captures | `sorties-m6.txt` |
| `m7-couche-globale.py` | palette quantifiée, luminance, densité, rythme vertical | `sorties-m7.txt` |
| `m8-fiches.py` | bbox d'encre des fiches d'inventaire, bandes de chrome, boîte du bouton | `sorties-m8.txt` |

**Contrastes mesurés sur la capture** (m2) — tous au-dessus du seuil de doctrine : titre 13,51:1 ·
sous-titre 5,23:1 · intitulé de section 4,66:1 · nom de famille 13,60:1 · quartier 4,64:1 · statut
rival 4,64:1 · badge 7,29:1 · citation 11,68:1 · libellé de bouton 7,97:1 · note de bouton 5,01:1 ·
réplique sur crème 13,33:1. Les trois plus serrés (4,64 / 4,66 / 5,01) tiennent, mais de peu.
