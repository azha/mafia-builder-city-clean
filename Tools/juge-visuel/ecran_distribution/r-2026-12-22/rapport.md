# Juge visuel ⊥ — ㉘ La distribution (`ecran_distribution`) — r 2026-12-22

Juge à contexte vierge : ni `Assets/Scripts`, ni notes d'implémentation, ni rapport de juge
précédent (`r1-2026-09-07/`, `r2-2026-09-22/`, `r-groupe-2026-10-07/`) n'ont été ouverts.
Source HTML lue en **aide de lecture seule** (bloc `<style>` `.lieg6`), jamais au-dessus de l'image.

Références : `ecran_distribution/reference-1080x2102.png` (cadre **54**) et les cadres d'état
**55-58** rendus pour ce tour :
`python3 Tools/rendre-tel.py ~/project/atelier3d-mafia/ecrans-brennar-6.html <55..58> <hors dépôt> 3.6`
→ « ✅ non rogné », 1080×2102 chacun.
Captures : `planches-client2-2026-12-22/E04_Distribution_1080x2400.png` et `_1080x1920.png`.

## Cadre homologue — lequel ?

**Aucun cadre d'état ne dessine le compte neuf.** Libellés des `<div class="etiquette">` (index
0-based, lus mécaniquement) : 54 « Envoyer — la ficelle à tendre », 55 « En route — ça serpente »,
56 « Livré — mais la route s'use », 57 « La route est coupée », 58 « Ils ont pris Lt. Tull ». Les
quatre rendus 55-58 portent tous un liège **plein** (étiquette source, étiquette destination,
ficelle, `.lecture`, voix) — vérifié sur planche de contact.

⇒ **L'homologue de la capture est le cadre 54**, et seulement pour ses parties **comparables** :
bandeau de titre de zone, liège (cadre, fond, grain), étiquette « D'OÙ ÇA PART », geste, chrome HUD.
Ficelle, 2ᵉ étiquette, lignes `.lecture` et voix du lieutenant **ne sont pas jugées** : elles
n'existent pas sans relais (ASSUMÉ du dossier, avertissement de comparabilité du 07/10).

## Verdict : NON APPROUVÉ

Trois écarts **B**, tous sur l'étiquette punaisée — le seul élément de contenu que l'état neuf
affiche. Le reste (bandeau, cadre du liège, geste, tokens) est au pixel.

| classe | compte |
|---|---|
| **A** (bloquant) | **0** |
| **B** (majeur) | **3** |
| **C** (mineur) | **8** |
| ARBITRAGE | 1 |
| ASSUMÉ (vérifiés rendus proprement) | 3 |
| *chrome partagé, hors verdict de cet écran* | *7 (3 B + 4 C)* |

## Contrôle positif — ce que l'instrument trouve ÉGAL

Échelle : réf 1080 px = 300 CSS (×3,6) ; capture 1080 px = 300 CSS (×3,6) ; **rapport X = 1,000**.
Les px ci-dessous sont des px d'image, directement comparables en X.

| # | grandeur | réf (cadre 54) | jeu (2400) | écart | script |
|---|---|---|---|---|---|
| 1 | cadre du liège, bande interne | `(74,55,34)` | `(74,55,34)` | **0/255** | `02` §1 |
| 2 | cadre du liège, trait sombre | `(42,30,18)` | `(42,30,18)` | **0/255** | `02` §1 |
| 3 | encre du titre de zone | `(240,223,196)` | `(240,223,196)` | **0/255** | `10` |
| 4 | cœur du sous-titre de zone | `(154,138,106)` → 5,19:1 | `(154,138,106)` → 5,23:1 | **0/255** | `10` |
| 5 | **largeur du geste** | x 46→1033 = **988 px** | x 46→1033 = **988 px** | **0 px**, marges 46/46 | `11` R2 |
| 6 | or du libellé du geste | `(217,171,76)` | `(217,171,77)` | 1/255 | `04` §8bis |
| 7 | bord du geste | `(90,74,42)` | `(90,73,42)` | 1/255 | `11` R2 |
| 8 | fond du bandeau de titre | `(32,24,15)` | `(34,22,13)` | ≤ 2/255 | `03` §7 |
| 9 | fond du geste | `(36,28,17)` | `(34,28,13)` | ≤ 4/255 | `11` R2 |
| 10 | capitale « A » du titre d'étiquette | 24 px (6,7 CSS) | 24 px | **0 px** | `07` §16bis |
| 11 | capitale « D » de « D'OÙ ÇA PART » | 17 px | 17 px | **0 px** | `08` §22 |
| 12 | capitale du libellé du geste | 25 px (6,9 CSS) | 25 px | **0 px** | `04` §8bis |
| 13 | capitale du titre de zone | 33 px (9,2 CSS) | 34 px (9,4 CSS) | 1 px | `04` §7bis |
| 14 | bandeau de titre : pleine largeur | x 3→1076 | x 0→1079 | plein cadre des deux côtés | `11` R4 |
| 15 | bandeau de titre : hauteur | 170 px (y 434-603) | 179 px (y 504-682) | +9 px = 0,8 % de la largeur | `03` §7 |
| 16 | épaisseur du cadre du liège | 39 px (14+3+21 px) | 36 px (15+3+18 px) | −3 px (0,8 CSS) | `11` R1 |
| 17 | fond du liège au centre (R médian) | 128 | 125 | 3/255 | `07` §18bis |

Le point 4 est un **faux écart évité** : la médiane naïve donnait 4,68 vs 4,14:1 (seuil doctrine
4,5 raté) — c'est la couverture d'anti-crénelage qui diffère, pas la couleur ; le cœur du glyphe est
le même token des deux côtés. **Doctrine contraste** (vérifiée sur le jeu, sans homologue strict :
la maquette met un indice à droite du geste là où le jeu met la règle d'achat au-dessus) : règle
d'achat `(122,134,139)` sur `(22,28,34)` = **4,59:1** ≥ 4,5 — tenue (`10`).

## 0. L'écran, tel que la maquette le dit (cadre 54, avant ouverture de la capture)

**But** : décider d'où part la marchandise, où elle va, par quel chemin — puis l'envoyer.
**Ordre de lecture** : (1) le **liège**, grande plaque brune pleine largeur au tiers central, avec
deux étiquettes de papier clair posées de travers et la ficelle tendue entre elles ; (2) le **titre
de zone** « L'envoi de ce soir », sérif clair sur bandeau brun ; (3) la **lecture** du trajet en
trois lignes, puis la voix du lieutenant, puis le **geste** or « ENVOYER CE SOIR ».
**Zones** : chrome HUD → bandeau de titre (plein cadre) → liège héros → lecture en mots → réplique →
geste.
**Traits d'identité** : (a) le **liège pleine largeur**, élément le plus large de l'écran, plus large
que le geste ; (b) les **étiquettes de papier penchées**, comme punaisées, taillées à la longueur de
leur texte, avec un **rôle en petites capitales grises** sous le nom ; (c) la **ficelle** et sa
punaise rouge ; (d) brun/crème du liège contre bleu nuit du chrome ; (e) le geste or, bordé, en bas.

## 1-2. Couche globale (mesurée des deux côtés, `11` G1/G2)

Zone comparable = sous le bandeau de titre, au-dessus du geste / de la bande basse
(réf y 604-1938 ; jeu y 683-1866), échantillon 1 px sur 2 en x et en y.

| | familles (part de l'aire) | L moyenne | p95 / p99 | part L > 60 |
|---|---|---|---|---|
| RÉF zone | **brun/liège 60 %**, noir 35 %, bleu nuit 3 %, autre 3 % | 85 | 231 / 231 | **56,7 %** |
| JEU zone | noir **63 %**, brun/liège **31 %**, autre 4 %, bleu nuit 1 % | 48 | 224 / 224 | **27,9 %** |

**Fond nu** (le décor que chaque image laisse voir sans rien dessus) :

| | L moyenne | p95 / p99 | part L > 60 |
|---|---|---|---|
| RÉF sous le HUD (y 232-430) — *témoin* | 12 | 20 / 20 | **0,6 %** |
| JEU sous le HUD (y 240-500) | 8 | 13 / 14 | **0,0 %** |
| JEU décor nu sous le liège (y 1200-1850) | 14 | 31 / 51 | **0,0 %** |

⇒ Le décor de ville du jeu **n'éclaire rien** : pas un pixel au-dessus de L = 60 là où la maquette
en a 0,6 %. Il est un peu plus varié (p99 51 contre 20) et strictement aussi sombre. Il ne troue pas
l'écran et ne concurrence pas le liège : c'est ce qui me fait classer S2 ASSUMÉ **sur mesure**, et
non sur la ligne du dossier (qui ne parlait que d'un aplat).

## 4. Lecture globale — l'écran en jeu se lit-il comme la maquette ?

Oui pour l'essentiel, et la différence tient en une phrase : **l'étiquette a cessé d'être un bout de
papier pour devenir un bandeau d'interface.** Le but reste lisible (« Pas encore de relais », la
règle, le geste d'achat), l'ordre de lecture tient (liège → titre → geste : dans la zone, le liège
reste le seul objet clair et chaud, 31 % de l'aire contre 63 % de noir), la palette est la bonne, et
les tokens sont recopiés au pixel — le cadre du liège est *identique à 0/255*, ce qui interdit
d'imputer quoi que ce soit à un espace de mélange.

Ce qui bouge est localisé sur la seule partie de contenu que l'état neuf affiche. L'étiquette est
**horizontale** (la maquette la penche de 2,4° — `transform:rotate(-2.4deg)` dans la source),
**centrée** et **étirée** au lieu d'être taillée à son texte, et son rôle « D'OÙ ÇA PART », gris
discret dans la maquette (`#6d6250`, 4,82:1), y est **au même noir que le nom** (13,52:1). Les trois
ensemble font perdre le geste de la punaise : on lit une barre de titre posée sur un fond texturé,
pas une note épinglée. C'est le trait d'identité (b) — d'où la classe B.

Second point, plus discret : le liège **n'est plus l'élément le plus large**. Dans la maquette il
déborde tout (1074 px, marges 3 px) et dépasse le geste (988 px) ; en jeu il rentre dans la
gouttière (966 px, marges 57 px) et passe **sous** le geste (988 px, marges 46 px, identiques des
deux côtés). Le rapport des largeurs s'inverse. La doctrine gouttière du projet explique le retrait
— ARBITRAGE, pas défaut — mais l'inversion mérite l'œil de qui tranche, et 57 ≠ 46 px (écart
sélectif : deux conteneurs différents, C2).

Enfin la zone est **deux fois moins dense** qu'en maquette (56,7 % → 27,9 % de l'aire au-dessus de
L = 60) : le liège y perd la moitié de sa hauteur (818 → 432 px). C'est l'effet de l'état sans
relais, que nul cadre ne dessine — je le consigne (C8) sans l'imputer, parce que la lecture, elle,
n'en est pas retournée : le liège reste premier.

## 3. Écarts

| # | partie (id) | classe | réf | jeu | delta | script | note |
|---|---|---|---|---|---|---|---|
| B1 | `liege.etq` — inclinaison | **MAJEUR (B)** | bord haut du papier : y=704 (x=90), y=674 (x=810) → **−30 px / 720 px = 2,4°** | **0 px / 780 px = 0,0°** | perte de l'inclinaison | `03` §5 | trait d'identité (b). Source : `.lieg6 .fiche.gauche{transform:rotate(-2.4deg)}` — la mesure et la règle disent le même nombre |
| B2 | `liege.etq.role` — encre de « D'OÙ ÇA PART » | **MAJEUR (B)** | cœur `(109,98,80)` = `#6d6250`, **4,82:1** sur le papier | cœur `(34,22,0)` — **le noir du titre**, **13,52:1** | **(−75,−76,−80)** | `08` §23, `10` | hiérarchie interne aplatie : le rôle pèse autant que le nom. Classe de cause : un seul token d'encre pour les deux lignes |
| B3 | `liege.etq` — cadrage et taille du papier | **MAJEUR (B)** | rôle calé à **25 px** du bord gauche du papier, marge droite **563 px** ; texte 729 px dans un papier de 792 px = **92 %** | rôle **centré** (marges **343/341 px**) ; texte 686 px dans un papier de 863 px = **79 %** | gauche → centre ; papier non ajusté au texte | `04` §6bis (+6 px/côté : l'instrument rentre de 6 px dans le papier) ; largeur papier jeu recoupée par `02` §4 (863 px) | même chaîne des deux côtés ⇒ témoin propre. Source : `.lieg6 .fiche` est `position:absolute` sans largeur (taillée au texte), son `i` n'a pas de `text-align` |
| C1 | `liege` — ombre interne | MINEUR (C) | R médian 122 au bord → 131 à 110 px (**Δ 9/255**, portée ≈ 60 px) | 108 au bord → 127 à 200 px (**Δ 19/255**, portée ≈ 110 px) | ombre **2,1×** plus profonde | `08` §20 | le fond du liège est égal (contrôle 17) : c'est l'ombre, pas la teinte |
| C2 | `liege` — marges contre celles du geste | MINEUR (C) | liège 3 px, geste 46 px | liège **57 px**, geste **46 px** | 11 px entre deux conteneurs | `11` R1/R2 | écart **sélectif** ⇒ le liège et le geste ne sont pas dans le même conteneur. Le retrait lui-même : ARB1 |
| C3 | `liege.etq` — papier | MINEUR (C) | `(239,230,212)` (`#efe6d4`) | `(234,224,200)` | (−5,−6,**−12**) | `02` §4 | seul le canal bleu sort de la tolérance |
| C4 | `liege.etq.titre` — encre | MINEUR (C) | `(36,31,28)` (`#241f1c`) | `(34,22,0)` | (−2,−9,**−28**) | `10` | noir neutre → noir chaud ; invisible seul |
| C5 | `geste` — hauteur du bouton | MINEUR (C) | 105 px (29,2 CSS) | 94 px (26,1 CSS) | −11 px (−10 %) | `04` §8bis | largeur, marges, or, bord et capitale égaux (contrôles 5, 6, 7, 12) |
| C6 | `liege` — grain | MINEUR (C) | 5,7 % des px à plus de 6 sous le médian, amplitude 23 | 4,2 %, amplitude 15 | grain −35 % | `07` §18bis | les points existent bien des deux côtés |
| C7 | `liege.etq.role` — chasse | MINEUR (C) | « D'OÙ ÇA PART » sur **190 px** | sur **167 px** | **−12 %** à hauteur de capitale **égale** (17 px, contrôle 11) | `04` §6bis, `08` §22 | **pas un arbitrage** : la source donne `'DejaVu Sans'` des deux côtés (le client embarque la même) et un token `letter-spacing:.9px` sur `.lieg6 .fiche i` ⇒ corrigible côté client |
| C8 | `liege` — hauteur et densité de la zone | MINEUR (C) | 818 px = **76 %** de la largeur ; liège = **60 %** de l'aire de la zone ; L>60 sur **56,7 %** | 432 px = **40 %** ; liège = **31 %** ; L>60 sur **27,9 %** | −47 % de hauteur, densité ÷ 2 | `11` R3, G1 | **non strictement comparable** : aucun cadre ne dessine le liège vide, sa hauteur suit son contenu. Consigné parce que mesuré, pas imputé ; l'ordre de lecture n'en est pas changé |
| ARB1 | `liege` — pleine largeur | ARBITRAGE | **1074 px (298,3 CSS)**, marges 3/3, **plus large que le geste** (988 px) | **966 px (268,3 CSS)**, marges 57/57, **plus étroit que le geste** (988 px) | −108 px (−10 %) ; rapport liège/geste **inversé** | `11` R1/R2 | la doctrine « le contenu reste dans le rect du fond, seul le chrome traverse » contredit la maquette, qui fait déborder le liège. Le bandeau de titre, lui, traverse des deux côtés (contrôle 14) : la règle est appliquée de façon cohérente. À trancher par l'user |
| S1 | état sans relais (ficelle, 2ᵉ étiquette, `.lecture`, voix) | ASSUMÉ | cadre 54 les dessine | absents | — | lecture des cadres 54-58 | aucun des cadres 54-58 ne dessine l'état sans relais ⇒ non comparable. Rendu proprement : le liège garde cadre, fond et grain, aucun trou. **Observé, non jugé** : le créneau du nom porte une phrase (« Aucune route tendue pour l'instant. ») au-dessus du rôle — aucun cadre ne dit ce qui doit s'y trouver |
| S2 | décor de scène derrière la zone | ASSUMÉ | fond nu : L moy 12, p99 20, **0,6 %** de px L>60 | fond nu : L moy 14, p99 51, **0,0 %** | ne s'éclaire pas | `11` G2 | classé sur mesure, pas sur la ligne du dossier (qui ne couvre qu'un aplat) : l'instrument a un témoin (le fond nu de la maquette) et discrimine |
| S3 | **667 px (28 % de la hauteur)** de décor nu entre liège et bande basse (550 px = 29 % en 1920) | ASSUMÉ | la maquette y met `.lecture` + voix | vide | — | `11` R5 | conséquence directe de S1 ; mesuré en S2 : ce vide reste sombre et calme |

### Chrome partagé — compté à part, hors verdict de cet écran

| # | grandeur | réf (cadre 54) | jeu | delta | script |
|---|---|---|---|---|---|
| X1 **B** | valeur d'argent (8 glyphes des deux côtés) | 1ᵉʳ chiffre **40 px** ; bande h 41 px, l 219 px | 1ᵉʳ chiffre **27 px** ; bande h 27 px, l 143 px | **−32 %** (deux dimensions concordantes) | `11` X2, `05` §12 |
| X2 **B** | trait or de 2 px traversant tout le HUD à y = 141 | **absent** (0 px d'or) | **327 px d'or** sur x 60-420, `(176,141,61)` | en trop | `11` X |
| X3 **B** | marque grise en crochet, x 12-46, y 40-72, `(69,71,72)` | **absente** (0 px) | **105 px** | en trop | `11` X |
| X4 C | « ARGENT » | capitale 20 px, mot sur 141 px | capitale 18 px, mot sur 107 px | hauteur −10 %, **chasse −24 %** | `11` X2, `05` §12 |
| X5 C | « JOUR n » (grappe J-O) | 26 px | 21 px | −19 % | `11` X2 |
| X6 C | losange or sous le médaillon (x=540, y 215-231) | absent | présent | en trop | `06` §17 |
| X7 C | anneau du médaillon (x=540) | 194 px (53,9 CSS) | 184 px | −5 % | `06` §17 |

X1/X4/X5 sont de **même signe et d'amplitudes différentes** (−10 %, −19 %, −32 %) : ce n'est pas un
facteur d'échelle, c'est un autre dessin de HUD. X2 et X3 sont **mesurés identiques** (327 px / 105 px,
mêmes bbox) sur `E04` 2400 **et** 1920, `E01`, `E05`, `E06` ⇒ chrome partagé, à juger sur le lot
chrome. X1, X4-X7 n'ont été mesurés que sur `E04` 2400.

## 5. Autres résolutions

**1080×1920 : tient.** Mêmes parties, mêmes tailles en px absolus — liège y 636→1067 (**432 px**,
comme en 2400), étiquette **122 px** (comme en 2400), geste **94 px** (comme en 2400), bande basse et
barre d'onglets complètes, dernière encre à **58 px** du bas (identique en 2400). Rien de coupé, rien
hors cadre, rien qui déborde ; seul le décor nu se réduit, l'ordre de lecture est conservé.
Aucun écart propre à cette résolution. X2 et X3 y sont mesurés identiques (`11` X).

## 6. Non vérifié

1. **Les états 55-58** (en route, livré, route coupée, coursier pris) : la planche ne porte qu'un
   compte neuf sans relais. Ficelle, punaise, 2ᵉ étiquette, lignes `.lecture` et voix du lieutenant
   **n'ont pas été jugées**. ⇒ *Mesure* : une planche sur un compte possédant un relais **ouvert**.
2. **Animation** : une seule capture par résolution. Impossible de dire si l'écran bouge, ni où tombe
   une image figée. ⇒ *Mesure* : deux captures du même état à **t=0** et t+1 s, et la présence de
   `@keyframes` dans la source. (Le `dossier.md` exige « aucune animation sur un écran neuf » au titre
   d'un ruling du **2026-08-27 midi** ; le mandat du juge, daté du **2026-09-07**, dit que ce ruling a
   été renversé le soir même et qu'un pixel qui bouge n'est pas un écart. J'applique le mandat.)
3. **Famille de police** : indécidable depuis une image. Le bloc `.lieg6` déclare `'DejaVu Sans'` /
   `'DejaVu Serif'` et le dossier dit le client embarquer les mêmes ; toutes les hauteurs de capitale
   comparées sont égales (contrôles 10-13). C7 est donc traité comme un token, pas une substitution.
   ⇒ *Mesure qui trancherait pour de bon* : `fc-match` sur la machine du rendu + le letter-spacing du
   client.
4. **Barre d'onglets** (EMPIRE / FAMILLE / FILIÈRE / PLUS) : la référence est un gabarit de 2102 px
   qui la rogne ⇒ **aucun témoin**, je ne la juge pas. ⇒ *Mesure* : le cadre du chrome partagé.
5. **La marque grise en crochet du HUD (X3)** : je constate qu'elle est en trop par rapport au cadre
   54 et identique sur cinq planches ; je ne sais pas si c'est un ornement voulu du chrome client ou
   un élément rogné. ⇒ *Mesure* : la maquette du HUD partagé, pas le cadre 54.
6. **Cause de B1/B3** : je mesure l'effet, pas sa cause — je ne lis pas le code. La classe de cause
   compatible avec les deux : une étiquette traitée comme une rangée pleine largeur plutôt que comme
   un bloc tourné ajusté à son contenu.

## Annexes

**3. Correspondance des repères** (toutes transitions imprimées par `11` R1/R2, seuil 12/255) —
RÉF : liège x 3→1076 (cadre 14+3+21 px), y 607→1424 ; bandeau de titre y 434→603, x 3→1076 ;
geste x 46→1033, y 1938→2042 ; pas de bande basse (le geste est dans le flux).
JEU 2400 : liège x 57→1022 (cadre 15+3+18 px), y 737→1168 ; bandeau y 504→682, x 0→1079 ;
geste x 46→1033, y 2004→2097 ; bande basse y 1836→2151 ; barre d'onglets à partir de y 2152.
JEU 1920 : liège y 636→1067 ; geste y 1524→1617 ; bande basse à partir de y 1618.
Facteur commun ×3,6, rapport X = 1,000 ; en Y, comparaison en % de la largeur ou en épaisseurs.

**4. Scripts** (`mesures/`, chacun imprime la taille des images qu'il ouvre et porte son contrôle) —
`01-reperes.py`, `02-parties.py`, `03-etiquette-titre-geste.py`, `04-textes.py`,
`05-chrome-fond-1920.py`, `06-complements.py`, `07-complements-bis.py`, `08-vignettage-liege.py`,
`09-marque-coin.py`, `10-contrastes.py`, `11-couche-globale.py`.
⚠️ **`06` s'interrompt sur une erreur après son §18** (garde `max()` sur liste vide) : seuls ses §16
et §17 sont exploités, et son §16 est **remplacé** par `07` §16bis (la fenêtre de `06` mordait sur le
liège, plus sombre que le seuil d'encre, et donnait un faux « A » de 65 px).
⚠️ **`03` §6 et §8 sont périmés** : §6 ne tenait pas compte de la rotation (bandes de texte fausses),
§8 ratait le bord or du geste. Remplacés par `04` §6bis et `04` §8bis / `11` R2.
Rendus des cadres 55-58 : hors dépôt (`~/.cache/claude-tmp/.../scratchpad/ref-etats/`),
reproductibles par la commande citée en tête.
