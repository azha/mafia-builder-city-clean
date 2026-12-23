# Juge visuel ⊥ — ① Intérieur de district — r12 — 2026-12-22

Juge à contexte vierge : ni constructeur, ni juge antérieur de cet écran. Aucun code, aucune note
d'implémentation, aucun rapport de tour précédent ouvert. Captures vérifiées par empreinte :
`812edae2b2fe…` (1080×1920) et `e3d72443d99a…` (1080×2400) — conformes au `dossier.md`.

## Verdict : NON APPROUVÉ

Le chrome tient (médaillon, dock, montant, bandeau haut : tous à leur place et à leur échelle), mais
le seul appel à l'action de l'écran (« Acheter un local ») est posé sans fond sur le ciel 3D et
tombe à **2,00:1** de contraste à 1080×2400 (plancher du dossier : 4,5:1), les badges de la couche
de district sont dessinés **par-dessus leur propre libellé** (jusqu'à 65,5 % de la largeur du mot),
et le filet or qui sépare la barre haute de la ville est à **0,49×** de sa valeur canon.

## Contrôle positif — ce que l'instrument trouve ÉGAL

Échelle : réf 1176 px = 392 CSS ×3,0 ; captures 1080 px. Tout est exprimé en **% de la largeur**.
Facteur jeu/réf = 0,91837.

| # | grandeur | réf | jeu (2400) | delta |
|---|---|---|---|---|
| 1 | encre du libellé « ARGENT » (RGB) | (185, 173, 146) | (185, 173, 146) | **0/255** |
| 2 | encre des libellés du dock « EMPIRE » | (182, 170, 144) | (185, 173, 146) | ≤ 3/255 |
| 3 | contraste « ARGENT » sur son fond | 8,02:1 | 8,53:1 | +0,5 |
| 4 | contraste « EMPIRE » (dock) | 8,30:1 | 8,30:1 | 0,00 |
| 5 | diamètre du médaillon Chaleur | 28,91 % W | 29,63 % W | +0,72 % W |
| 6 | centre horizontal du médaillon | 50,13 % | 49,95 % | −0,18 % W |
| 7 | largeur d'encre du libellé « EMPIRE » | 9,44 % W | 9,54 % W | +0,10 % W |
| 8 | diamètre du rond 1 du dock | 11,73 % W | 11,67 % W | −0,06 % W |
| 9 | hauteur de capitale de « JOUR » | 2,04 % W | 1,94 % W | −4,9 % (≤ 5 %) |
| 10 | fond intérieur du rond 1 du dock | (19, 26, 39) | (23, 31, 45) | ≤ 6/255 |
| 11 | contraste du libellé d'ancre « Réserve » | — | 11,69:1 | ≥ 4,5:1 ✔ |
| 12 | contraste de la bande « La Lisière » | — | 4,85:1 | ≥ 4,5:1 ✔ |
| 13 | soulignement or sous « EMPIRE » : présent, largeur | ~3,8 % W | 3,52 % W | présent des deux côtés |

Contrôle négatif de l'instrument : le même détecteur de « point or » rend 192 px sur la réf et 0 px
sur la capture dans la bande au-dessus des ronds (§3, écart #9) — il discrimine.

## 0. L'écran, tel que la maquette le dit

**But** : on est *dans* son quartier ; on vient voir ses bâtiments, lire ce que la ville dit, et
agir sur un local. **Ordre de lecture** : (1) le médaillon de chaleur, centré, cerclé d'or, le seul
objet circulaire de l'écran ; (2) le montant en or à gauche, deux fois la hauteur de son libellé ;
(3) le bandeau de message, ligne claire sur fond sombre à 13,58:1, qui nomme quelqu'un et donne un
mot d'action en or ; puis le bâtiment héros et sa fiche. **Zones** : barre haute (chrome
monétaire + temps + chaleur), bandeau de message, scène 3D, fiche de bâtiment, dock à 4 ronds.
**Traits d'identité** : un fond nuit bleu-noir piqué de lumières chaudes ; **un or unique**
(217, 171, 78) qui ne sert qu'aux filets, au montant et aux mots d'action ; des capitales grises,
petites et **très espacées** ; des plaques translucides à coins arrondis posées sur la ville ; des
ronds vides, sans icône.

## 4. Lecture globale — l'écran en jeu se lit-il comme la maquette ?

Oui pour le chrome, non pour la ville. Le médaillon, le montant, le dock et les libellés du dock
sont à leur place au pixel près (contrôle positif, 13 grandeurs) : un joueur reconnaît l'écran.
Mais trois choses changent ce qu'il lit. **Un.** Le filet or sous la barre haute, qui est dans la
maquette la frontière franche entre le HUD et la ville, passe de (217, 171, 78) à (106, 85, 42) :
~0,49× sur les trois canaux. La frontière ne se lit plus comme un trait d'or, mais comme une
couture brune ; le même signe se retrouve sur l'anneau des ronds du dock (luminance 50 → 40), ce
qui désigne **une cause unique de classe « espace de composition / opacité transposée », pas
plusieurs réglages**. **Deux.** Le seul geste proposé au joueur neuf, « Acheter un local », est
posé nu sur le ciel : 2,00:1 à 2400, 4,31:1 à 1920, là où tout texte de la maquette est porté par
une plaque sombre (13,58:1 pour le bandeau canon). C'est le point où l'écran cesse de servir son
but. **Trois.** La couche de district, qui n'existe pas dans le canon mais que le dossier assume,
dessine chaque badge **au milieu de son libellé** : « Labo » est recouvert sur 65,5 % de sa
largeur, « Coin de vente » sur 24 %. S'y ajoutent cinq marques flottantes (hexagone menthe de
9,72 % de large, hexagone violet, flèche, goutte orange) dont aucune couleur n'appartient à la
palette canon — elles capturent le regard avant le médaillon et inversent l'ordre de lecture.
Enfin, la barre haute est 23 % plus haute qu'en maquette (filet or à 13,06 % W au lieu de
10,63 % W) : la ville commence plus bas.

Ce que je **ne** reproche **pas** : la clarté générale de la scène. Luminance moyenne de la zone 3D
82,5/255 (réf, « Soirée » J12) contre 108,3/255 (jeu, « Aube » J1), et la palette passe de
25 % de tons chauds à 0 % : c'est mesuré, mais les deux images diffèrent par la **phase** et par le
**cadrage** (gros plan sur un bâtiment / district entier). Deux variables ⇒ ne départage rien.

## 3. Écarts

| # | partie (id) | classe | réf | jeu | delta | script | note |
|---|---|---|---|---|---|---|---|
| 1 | `cta.acheter` — contraste | **BLOQUANT (A)** | n/a (toute encre canon ≥ 13,58:1) | **2,00:1** @2400 ; **4,31:1** @1920 | −2,5 / −0,19 sous le plancher 4,5:1 | `05` | Encre (234, 224, 200) sur ciel (146, 161, 180). Seul geste de l'écran pour un compte neuf. Échoue aux **deux** résolutions. Cause de classe : texte sans plaque ni voile, posé sur la 3D vivante — le fond n'est pas maîtrisé. |
| 2 | `chrome.filet-or` — couleur | **MAJEUR (A)** | (217, 171, 78) | (106, 85, 42) | −111 / −86 / −36 (≈ 0,49×) | `03`, `04` | Trait d'identité. Ratio quasi uniforme sur 3 canaux ⇒ **erreur de modèle** (espace de mélange / opacité transposée), pas un réglage de teinte. Même signe sur l'anneau du dock (#10). |
| 3 | `district.badge` sur `district.libelle` | **MAJEUR (B)** | n/a | badge or **sur** le mot | « Labo » 36×8 px = **65,5 %** de la largeur du libellé ; « Coin de vente » 40×25 px = **24,0 %** ; « Planque » 14×9 px = 14,6 % | `05` | Le badge est ancré au **centre** du libellé, pas au-dessus. « Réserve » : 0 % (recouvrement nul) ⇒ écart **sélectif** : les ancres ne sont pas toutes posées par le même conteneur. |
| 4 | `district.marques` — palette et taille | **MAJEUR (B)** | absentes du canon | hexagone (67, 127, 129) **105 px = 9,72 % W** ; hexagone (167, 156, 218) ; goutte (238, 149, 57) ; flèche et carrés clairs | hors palette canon (nuit + or 217/171/78 + crème) | `04` | Le canon ne documente pas la couche de marques : je ne juge **ni leur présence ni leur sémantique**, seulement leur **matière** et leur **taille**, qui sont les deux choses qu'un joueur voit en premier. Menthe et violet n'existent nulle part dans la maquette. |
| 5 | `chrome.barre-haute` — hauteur | **MAJEUR (B)** | filet or à y=125 → **10,63 % W** | y=141 → **13,06 % W** | **+2,43 % W** (= +26 px @1080) | `03`, `04` | Au-delà de la tolérance (1,5 % du parent) ; décale toute la ville vers le bas. Identique à 1920 (y=141) ⇒ hauteur en px, pas proportionnelle. |
| 6 | `colonne-gauche` — marges gauches | MINEUR (B) | une seule marge d'encre : 4,34 % W | **trois** : « La Lisière » 0,93 % W, « Acheter un local » 3,24 % W, « ARGENT » 4,07 % W | écarts de 3,14 et 0,83 % W dans la même colonne | `02`, `05` | Trois conteneurs différents dans un empilement que l'œil lit comme une colonne. |
| 7 | `chrome.capitales` — interlettrage | MINEUR (C) | « CHALEUR » **20,41 % W** pour 30 px de capitale ; « ARGENT » 11,39 % W | 14,81 % W pour 30 px ; 9,91 % W | **−27 %** et −13 % de largeur **à hauteur de capitale égale** | `03` | Hauteur de capitale conservée (30 px / 30 px) ⇒ ce n'est pas la taille, c'est l'espacement. Trait d'identité typographique du chrome. |
| 8 | `argent.montant` — hauteur d'encre | MINEUR (C) | 7,23 % W | 6,48 % W | **−10,4 %** | `02` | Au-delà de la tolérance de capitale (5 %). Mesuré sur l'encre or seule, chiffres + €. |
| 9 | `dock.pagination` — point or | MINEUR (B) | point or 16×16 px (**1,36 % W**) à x=46,4 %, au-dessus du rang des ronds ; 192 px or | **0 px or** dans la bande équivalente | **ABSENT EN JEU** | `06` | Petit, mais c'est un élément entier qui manque, et c'est le seul signe qu'il y a d'autres pages. |
| 10 | `dock.anneau` — luminance du trait | MINEUR (C) | (45, 51, 61), lum 50 | (35, 41, 51), lum 40 | −10/255, **−20 %** | `06` | Même signe que #2 ⇒ même cause probable. |
| 11 | `dock.souligne-empire` — épaisseur | MINEUR (C) | 11 px = 0,94 % W | 5 px = 0,46 % W | −0,48 % W | `06` | Présent et à la bonne largeur (contrôle positif #13) ; seule l'épaisseur diffère. |
| 12 | bande de district « La Lisière » | **ASSUMÉ** ✔ | absente du canon | présente, contraste **4,85:1**, texte `interior.name` | — | `05` | Rendu proprement : au-dessus du plancher 4,5:1, pas de libellé de repli. (Marge gauche : voir #6.) |
| 13 | aucun fil de ratio sous l'argent | **ASSUMÉ** ✔ | fil or + rail gris présents | absents | — | `01` (crop) | Conforme à D2 option b. |
| 14 | « CHALEUR » + bande « Froid » | **ASSUMÉ** ✔ | « CHALEUR » + « Tiède » | « CHALEUR » + « Froid » | — | crops | Aucun pourcentage, aucun « Heat ». |
| 15 | dock Empire · Famille · Filière · Plus, ronds **vides** | **ASSUMÉ** ✔ | idem | idem, 0 icône | — | `06` | Aucune icône, aucun « Marché ». |
| 16 | phase seule « Aube », sans heure | **ASSUMÉ** ✔ | « Soirée » | « Aube » | — | crops | Ni heure ni « Matin » ⇒ reste dans l'assumé. |
| 17 | lien « Acheter un local » — forme | ARBITRAGE | n/a (postérieur au canon) | mot **souligné**, aligné à gauche, sans plaque | — | `05` | La maquette n'a aucun lien souligné : ses gestes sont des pilules (COLLECTER) ou un mot or dans un bandeau (« lire »). Forme à trancher côté DA ; sa **lisibilité**, elle, est l'écart #1. |
| 18 | luminance et palette de la scène | ARBITRAGE | 82,5/255 ; 25 % de tons chauds (121,111,101) + (101,89,85) | 108,3/255 ; **0 %** de ton chaud dans le top 5 | +31 % de luminance | `03`, `04` | **Deux variables** : phase (Soirée J12 / Aube J1) **et** cadrage. Non imputable au client sur ces images. |

## 5. Autres résolutions

**1080×1920** — l'inventaire tient : rien de coupé, rien hors cadre, aucun débordement. Le filet or
est au **même y=141** qu'à 2400 (donc à la même fraction de largeur) : la barre haute ne reflue pas,
elle est fixée en px — l'écart #5 est identique aux deux résolutions. Le dock et les 4 libellés sont
entiers. **Écart propre à 1920** : aucun. **Écart propre à 2400** : le contraste de
« Acheter un local » tombe à **2,00:1** contre 4,31:1 à 1920, parce qu'à 2400 le mot se retrouve sur
la façade claire d'un immeuble de fond au lieu d'un ciel plus sombre — la même mise en page donne
deux lisibilités selon ce que la caméra place derrière. C'est ce qui fait de #1 un défaut de
**conception** (texte sans fond maîtrisé) et non un défaut de teinte.

## 6. Non vérifié

1. **La phase et l'heure du jour** — le canon est « Soirée J12 », les captures « Aube J1 ». Ce qui
   trancherait : une capture en jeu à phase « Soirée », ou une planche de maquette « Aube ».
2. **Le cadrage caméra** — le canon est un gros plan sur un bâtiment avec fiche ouverte, les
   captures un district entier sans fiche. Ce qui trancherait : une capture en jeu **fiche ouverte**
   sur un bâtiment.
3. **La fiche de bâtiment** (titre, sous-titre, 3 cases, 3 boutons) et l'**anneau crème de
   sélection** — absents des captures, non jugeables ; la moitié des écarts assumés du dossier
   porte dessus.
4. **Le bandeau de message** (« … attend vos ordres », mot d'action or, un seul à la fois, 5 s puis
   fondu) — la zone est vide dans les deux captures. Je ne peux pas distinguer « après le fondu » de
   « jamais affiché ». Ce qui trancherait : une capture à t = 0 s après l'entrée dans le district.
5. **La descente, le gyrophare, les états `escalated`** — non capturés.
6. **Les familles de police** — aucune `fc-match` fournie ; je ne compare que des hauteurs de
   capitale et des largeurs d'encre. Ce qui trancherait : `fc-match` sur la CSS de
   `hud-brennar-canon.html` et la liste des polices embarquées côté client.
7. **Les animations** — une capture PNG fige l'image ; le mandat interdit de classer un pixel qui
   bouge. Je n'ai pas lu la source HTML pour ses `@keyframes` (8 Mo, hors budget de temps) : je ne
   dis rien de l'animation du médaillon, du filet, ni des marques.
8. **La couche de marques** — le canon ne la documente pas. Je juge sa matière et sa taille
   (#4), **pas** sa présence ni la correspondance marque ↔ bâtiment. Ce qui trancherait : une
   planche d'atelier pour la couche de marques.
9. **L'ordre de superposition exact** badge/libellé — je mesure le recouvrement, pas qui est
   au-dessus ; sur « Labo » le badge masque les glyphes, donc le badge est devant.

## Annexes

### 1. Correspondance des repères
Réf 1176 px = 392 CSS × 3,0 ; captures 1080 px ; facteur jeu/réf = 1080/1176 = **0,91837**.
Aucune comparaison en px bruts : toute grandeur est en % de la largeur de l'écran. Repère vertical
commun : le filet or de la barre haute (réf y=125 ; jeu y=141), **qui est lui-même un écart** (#5) —
les mesures verticales sont donc prises **par partie**, jamais par décalage global.

### 2. Scripts (`mesures/`)
| script | ce qu'il mesure |
|---|---|
| `01-crops.py` | découpes de contrôle (argent, bande + lien, libellés, dock) |
| `02-mesures.py` | encre de ARGENT / montant / JOUR / phase, bbox du médaillon |
| `03-suite.py` | filet or (profil de ligne), interlettrage des capitales, palette et luminance |
| `04-suite2.py` | filet or (lignes voisines), dock, marques flottantes, palette quantifiée |
| `05-contraste-recouvrement.py` | contrastes encre/fond (encre = 12 % px les plus clairs), recouvrement badge/libellé |
| `06-dock.py` | anneau et diamètre des ronds, point or de pagination, soulignement |

Chaque script imprime la taille des images qu'il ouvre (`TAILLES …`) en première ligne.

### 3. Sorties collées (extraits décisifs)

```
== 1bis. profil de la ligne or (lignes voisines, x 20..120) ==
ref y= 125 (217, 171, 78)        c24 y= 141 (106, 85, 42)       c19 y= 141 (109, 90, 54)

== CONTRASTE encre/fond (encre = 12% px les + clairs de la boite du texte) ==
ref 'ARGENT'              encre=(185, 173, 146) fond=(17, 24, 35)   contraste=8.02:1
c24 'ARGENT'              encre=(185, 173, 146) fond=(13, 16, 29)   contraste=8.53:1
ref 'EMPIRE' (dock)       encre=(182, 170, 144) fond=(10, 16, 25)   contraste=8.3:1
c24 'EMPIRE' (dock)       encre=(185, 173, 146) fond=(14, 20, 31)   contraste=8.3:1
c24 'La Lisiere'          encre=(199, 190, 169) fond=(66, 74, 85)   contraste=4.85:1
c24 'Acheter un local'    encre=(234, 224, 200) fond=(146, 161, 180) contraste=2.0:1
c19 'Acheter un local'    encre=(234, 224, 200) fond=(92, 104, 121)  contraste=4.31:1
c24 libelle 'Reserve'     encre=(238, 241, 242) fond=(37, 48, 67)   contraste=11.69:1
ref 'Sal a un rapport'    encre=(234, 221, 197) fond=(15, 21, 35)   contraste=13.58:1

== RECOUVREMENT libelle / badge (c24) ==
Labo          | texte (464,783,518,800, 55x18) | badge or (473,756,508,790, 36x35)
   recouvrement = 36x8 px (65.5% de la largeur du libelle)
Reserve       | recouvrement = 0x0 px (0.0%)
Planque       | recouvrement = 14x9 px (14.6%)
Coin de vente | recouvrement = 40x25 px (24.0%)

== point or de pagination au-dessus du dock ==
ref bande au-dessus des ronds px or = 192 (538, 1848, 553, 1863)
c24 bande au-dessus des ronds px or = 0

== 2. TRACKING des capitales du chrome (encre) ==
ref ARGENT  larg 11.39% W  haut 1.62% W      c24 ARGENT  larg 9.91% W  haut 1.76% W
ref CHALEUR larg 20.41% W  haut 2.55% W      c24 CHALEUR larg 14.81% W haut 2.78% W

== 5bis. LUMINANCE / palette ==
ref 3D  lum moy 82.5/255  [(65,61,62) 24%, (32,40,52) 23%, (70,85,101) 18%, (121,111,101) 14%, (101,89,85) 11%]
c24 3D  lum moy 108.3/255 [(82,96,112) 22%, (55,64,78) 22%, (111,119,133) 20%, (156,172,188) 16%, (102,117,134) 13%]
```
