# Juge visuel ⊥ — ⑤ La décision du jour — r2 — 2026-12-22

Juge à contexte vierge : ni constructeur, ni juge précédent de cet écran. Aucun fichier du dépôt client
ouvert hors ce répertoire. Scripts : `mesures/m1_global.py`, `mesures/m2_cible.py`,
`mesures/m3_correctifs.py` (sortie `mesures/m3.out`) ; chacun imprime la taille des images qu'il ouvre.
Images ouvertes : les 2 captures, la référence, les **5** états `v4-4..v4-8`.

> **Trois chiffres d'un premier jet ont été retirés** après re-mesure : la carte n'est **pas** écrasée
> (fenêtre de détection tronquée), sa largeur n'est **pas** hors tolérance, et l'écart de papier valait
> +26..32 parce que les fenêtres n'étaient pas homologues sur une carte dégradée. Valeurs corrigées
> ci-dessous, mesurées au même % de hauteur de carte.

## Verdict : NON APPROUVÉ

L'action secondaire « LAISSER SUR LE ZINC » n'existe dans aucune des deux captures, le fond nocturne
est remplacé par un panneau de feutrine verte (21,4 % de l'aire), et le surtitre est sorti de la carte
pour passer sous le jeton rouge : l'écran ne se lit pas comme la maquette.

## Contrôle positif — ce que l'instrument trouve ÉGAL

| grandeur | réf | jeu (2400) | delta | source |
|---|---|---|---|---|
| **proportion de la carte H/L** | 1,212 | **1,220** (et 1,220 en 1920) | +0,7 % | m3 §C1 |
| **largeur de la carte** | 632 px = **58,5 %** | 626 px = **58,0 %** | −0,5 pt ✓ | m3 §C1 |
| **hauteur de la carte** | 766 px | **764 px** | −2 px ✓ | m3 §C1 |
| jeton rouge (enseigne ♦), médiane | (166, 51, 33) | (171, 53, 34) | ≤ 5/255 ✓ | m1 |
| contraste du **titre** du CTA | 4,26:1 | 5,54:1 | ≥ 4,5 côté jeu ✓ | m3 §C3 |
| pastille ronde rouge présente, au même coin de carte | oui | oui | — | lecture |
| jeton de budget « 1 / LIBRE / votre décision structurelle de la session » | présent | présent | — | lecture |
| intitulé du CTA « LES LIRE MAINTENANT » | présent | présent | — | lecture |
| sous-ligne du CTA « appui long — la carte est tranchée ; le sujet, lui, reste à traiter » | présente | présente, mot pour mot | — | lecture |
| légende « Tactique — trancher ne touche pas à votre décision structurelle. » | présente, italique | présente, italique | — | lecture |
| jauges PORTÉE ●●○ / modérée et URGENCE ●○○ / faible | présentes | présentes, mêmes remplissages | — | lecture |
| séparateur fin au-dessus des jauges | présent | présent | — | lecture |
| bandeau haut : ARGENT · cadran CHALEUR · JOUR + moment | 3 blocs | 3 blocs, mêmes places | — | lecture |
| décor (toit, enseigne « LE VERGE D'OR ») | présent | présent, même cadrage | — | lecture |

**Contrôle négatif** : ciel réf (44, 61, 79) vs jeu (38, 60, 83) — Soirée J26 contre Aube J1 :
l'instrument voit bien une différence là où elle est attendue (données du compte neuf).

**Témoins** (les 5 états ratifiés, tous ouverts) : `v4-4` nominal, `v4-5` état vide (aucune carte),
`v4-6` décision structurelle déjà prise, `v4-7` carte tranchée, `v4-8` carte déjà laissée une fois.
**0 état sur 5** montre de la feutrine verte. Le surtitre est **dans la carte** dans les **4** états qui
ont une carte. L'action secondaire est présente dans les **3** états actionnables (« LAISSER SUR LE
ZINC » en v4-4 et v4-8, « LAISSER COURIR » en v4-6) ; v4-7 est post-décision et porte « VOIR LES
RAPPORTS » à la place. L'homologue de la capture est bien `v4-4` = la référence.

## 0. L'écran, tel que la maquette le dit

**But** : lire la carte à fort levier du jour, voir ce qu'elle pèse, et la trancher — maintenant ou
plus tard.

**Ordre de lecture** : (1) la **carte de papier crème** posée de travers au centre, seul aplat clair
d'un écran nocturne ; (2) dans la carte, le **surtitre rouge** « CE QUI PÈSE LE PLUS AUJOURD'HUI » puis
le **titre noir** en serif ; (3) sur le flanc droit, le **jeton d'or « 1 / LIBRE »** ; (4) en bas,
**deux** actions hiérarchisées — « LAISSER SUR LE ZINC » (plaque sombre, discrète) puis « LES LIRE
MAINTENANT » (plaque de papier sur bandeau d'or, en pied d'écran).

**Zones** : bandeau HUD · décor nocturne du toit · carte + pastille rouge · colonne du jeton de budget ·
légende italique · pied à deux actions.

**Traits d'identité** : la carte claire **isolée sur la nuit** (rien ne la porte) · le papier crème
chaud et vignetté · le rouge sombre comme unique accent de la carte · **deux** sorties, dont une
« je remets à plus tard » · le pied d'écran en **papier sur or**.

## 4. Lecture globale — l'écran en jeu se lit-il comme la maquette ?

Non. Trois choses changent ce qu'un joueur voit et ce qu'il peut faire.

D'abord la **matière du fond** : la maquette pose la carte sur la nuit, rien dessous ; le jeu glisse
sous elle un grand panneau de **feutrine verte** (21,4 % de l'aire en 2400, 26,7 % en 1920 ; **0,0 %**
dans la référence et dans les 5 états) dont le bord haut coupe l'écran à 41 % de la hauteur. Le vert
n'existe nulle part dans la série ratifiée. Le trait d'identité « carte isolée sur la nuit » est perdu,
et avec lui la raison pour laquelle l'œil tombait d'abord sur la carte.

Ensuite **l'ordre de lecture bascule en haut** : le surtitre, qui appartient à la carte dans les quatre
états ratifiés (rouge, 23 % de la largeur), devient en jeu une **bannière d'or en pleine largeur**
(89,8 %) posée au-dessus de la carte. C'est elle qu'on lit en premier, pas la carte ; et elle passe
**sous le jeton rouge sur 85 px** (7,9 % de la largeur), qui mange « AUJOURD'HUI ». Le haut de la
carte, vidé de son surtitre, reste blanc sur plus d'un tiers de sa hauteur.

Enfin, et c'est le plus grave, **une des deux sorties a disparu** : « LAISSER SUR LE ZINC / elle revient
à la prochaine session, au même rang » est absent des deux captures (0 pixel de texte clair dans tout
l'espace entre le bas de la carte et le CTA, contre 1 987 px dans la référence). Le seul geste restant
est de trancher. Ce n'est pas un écart de pixel : c'est une action retirée.

S'y ajoutent, au premier regard : le pied qui passe du **papier crème sur or** au **laiton plein**, avec
une sous-ligne tombée à **2,96:1** (plancher 4,5:1 du ruling) ; un **trait gris parasite** qui traverse
« 10 000 € » dans le bandeau haut ; et une **barre d'onglets** aux quatre médaillons **vides** sous le
CTA, que la série ratifiée ne montre pas.

## 3. Écarts

Classe **A/B** = perçu par un joueur (à corriger fidèlement) · **C** = pixel ou nuance (consigné).

| # | partie (id) | classe | réf | jeu | delta | script |
|---|---|---|---|---|---|---|
| 1 | `pied.secondaire` — « LAISSER SUR LE ZINC » | **A** (bloquant) | plaque bordée + 2 lignes ; texte clair bbox (312, 1664)–(760, 1686), **1 987 px** ≥185/255 | **ABSENT EN JEU** | **−1 action sur 2** ; **0 px** dans toute la bande carte→CTA, aux **deux** résolutions ; présente dans 3 états ratifiés sur 3 actionnables | m1 §A4, m2 §A4b |
| 2 | `fond.feutrine` — panneau vert | **A** | aucun vert : **0,0 %** de l'aire (référence **et** 5 états) ; fond derrière la carte (20, 23, 25) | feutrine **21,4 %** (2400) / **26,7 %** (1920) ; (27, 72, 50) | **ΔG = +49/255**, famille nuit → vert ; frontière à 41,0 % (2400) / 26,2 % (1920) de la hauteur | m1 §A1, m2 §A1b |
| 3 | `carte.surtitre` — sorti de la carte | **A** | **dans** la carte, rouge (147, 64, 44) sur papier, 2 lignes, bbox x = 252..500 = **23,0 %** de la largeur | **hors** carte, or (242, 201, 106) sur vert, 1 ligne, bbox x = 58..1028 = **89,8 %** | **+66,8 pt** de largeur ; change le 1ᵉʳ élément lu | m1 §A3, m2 §A3b |
| 4 | `carte.surtitre` ∩ `pastille` — recouvrement | **A** | **5 px** rouges dans la bande du surtitre (aucun recouvrement) | **85 px**, x = 632..716 | **7,9 %** de la largeur ; « AUJOURD'HUI » entamé | m2 §A3c |
| 5 | `pied.cta` — matière de la plaque | **B** | papier crème (216, 201, 167) sur bandeau d'or ; titre rouge sombre (147, 64, 44) | **laiton** (200, 166, 87) ; titre quasi noir (59, 42, 13) | Δ fond (−16, −35, −80) ; famille **papier → métal** ; le bandeau d'or qui portait la plaque disparaît | m3 §C3 |
| 6 | `pied.cta.sousligne` — lisibilité | **B** | encre (157, 84, 62) sur crème, **3,40:1** | encre (79, 59, 22) sur laiton, **2,96:1** | **−0,44**, et **sous le plancher 4,5:1** du ruling 21/12 (la référence l'était déjà : écart à ne pas corriger en recopiant la maquette) | m3 §C3 |
| 7 | `hud.argent` — trait gris parasite | **B** | rien à gauche du montant : la fenêtre x<45 ne contient que le bord arrondi du bandeau, bbox (0, 60)–(4, 119) | crochet gris **bbox (13, 70)–(44, 72)**, 96 px ; étendu sur x<100 : bbox (13, 57)–(99, 97), 615 px, traversant « 10 000 € » | élément **EN TROP**, ~86 × 40 px ; forme d'aiguille ⇒ classe de cause : un élément/effet au mauvais parent | m3 §C4, `mesures/crops/` |
| 8 | `barre.onglets` — EN TROP, médaillons vides | **B** | absente du cadre ratifié et des 5 états | 4 pastilles **vides** + EMPIRE / FAMILLE / FILIÈRE / PLUS ; **628 px** d'encre (seuil 35) sous le CTA, identiques aux 2 résolutions | partie en trop ; **aucune icône** dans les 4 cercles | m3 §C6, `mesures/crops/jeu-bas.png` |
| 9 | `carte.papier` — aplat plus clair | **C** | à 22/45/68 % de la hauteur de carte : (230, 218, 186) / (223, 210, 176) / (215, 202, 166) | (243, 232, 204) / (236, 223, 190) / (229, 215, 177) | **+13 à +18/255**, 3 fenêtres homologues sur 3, **même signe** (tolérance 6/255) | m3 §C5 |
| 10 | `carte.entete` — ♦ et « TACTIQUE » | **C** | ♦ sur une ligne, « TACTIQUE » dessous (4 états sur 4) | ♦ et « TACTIQUE » sur la **même** ligne | *estimé à l'œil, non chiffré* | — |
| 11 | `hud.diamant` — ♦ or sous le cadran | **C** | absent | petit ♦ or isolé sous le cadran CHALEUR | *estimé à l'œil, non chiffré* | — |
| 12 | `hud.argent` — interlettrage de « ARGENT » | **C** | lettres espacées (tracking large) | tracking resserré | *estimé à l'œil, non chiffré* | — |
| 13 | `carte.surtitre` — apostrophe | **C** | « AUJOURD’HUI » (apostrophe typographique) | « AUJOURD'HUI » (apostrophe droite) | 1 glyphe, *estimé à l'œil* | — |
| 14 | titre, argent, jour, cadran | **ASSUMÉ** | « Des rapports d'autonomie attendent votre lecture » / 24 850 € / JOUR 26 Soirée / Tiède | « Des rapports à lire » / 10 000 € / JOUR 1 Aube / Froid | données du compte neuf, listées au dossier. **Rendu proprement** : aucun libellé de repli, aucun trou, le titre tient sur 2 lignes sans débordement | lecture |
| 15 | familles de police | **ARBITRAGE** | Noto (Chrome) | DejaVu (client) | listé au dossier ; hauteurs de capitale non mesurées (§6) | — |

**Compte : 4 écarts A · 4 écarts B · 5 écarts C** (+ 1 ASSUMÉ, 1 ARBITRAGE).

## 5. Autres résolutions

- **1080×2400** (principale) : inventaire ci-dessus. Rien de coupé, rien hors cadre, CTA au-dessus de
  la ligne de flottaison.
- **1080×1920** : **ce n'est pas un rendu indépendant sous le décor.** De y = 600 à 1900, la capture
  1920 est **pixel pour pixel** la capture 2400 décalée de 480 px : **28 824 / 28 830 points identiques
  = 100,0 %** (m3 §C2). Seul le haut (bandeau + décor) diffère. Elle confirme donc les écarts #1 à #9
  mais n'apporte **aucune** preuve indépendante de reflux. Écart propre à cette résolution : la
  feutrine monte plus haut (bord à **26,2 %** de la hauteur contre 41,0 %, soit **26,7 %** de l'aire).
  La carte **ne s'écrase pas** : H/L = 1,220 aux deux résolutions contre 1,212 à la référence. Rien
  n'est coupé ni hors cadre ; l'absence de l'action secondaire y est confirmée (0 px de texte clair).

## 6. Ce que je n'ai pas pu vérifier

- **Hauteurs de capitale** et chasse des textes : non mesurées (contrainte de 10 min). Trancherait : un
  profil de rangs d'encre sur chaque ligne de titre, référence et capture, ramené en % de largeur.
- **Familles de police** : indécidable depuis une image. Trancherait : `fc-match` sur la CSS de
  `ecrans-brennar-4.html` (arbitrage déjà posé au dossier).
- **Écarts #10 à #13** : constatés à l'œil sur les images et les crops, **non produits par un script**
  ⇒ classés C non vérifiés. Trancheraient : bbox des deux lignes d'en-tête de carte ; bbox du ♦ sous le
  cadran ; pas d'interlettrage mesuré entre les lettres de « ARGENT ».
- **Les médaillons vides de la barre d'onglets** : je ne peux pas distinguer « icônes absentes » de
  « icônes hors du cadre ratifié ». Trancherait : une capture de l'Accueil seul, hors surimpression.
- **Le trait gris du bandeau haut** : mesuré présent en jeu et absent de la référence, mais je ne peux
  pas dire s'il est permanent ou saisi en cours d'animation d'entrée. Trancherait : une seconde capture
  du même écran à t ≠ 0.
- **Animation** : une capture PNG ne la montre pas. Je ne classe aucun pixel figé comme écart ; je note
  seulement **où tombe l'image figée** — aucun balayage ne coupe une ligne de texte dans les deux
  captures.
- **États v4-5..v4-8 en jeu** : ouverts comme témoins de la série ratifiée, mais aucune capture en jeu
  de ces états n'est fournie ; je ne juge que l'état nominal.

## Annexes

1. **Inventaire de la référence** — bandeau HUD (3 blocs, fond (20, 30, 43), coin arrondi) · décor
   nocturne · carte crème **632 × 766 px (58,5 % × 36,4 %)**, bbox (90, 720)–(722, 1486), double filet
   rouge sombre, inclinée · pastille ronde rouge (166, 51, 33) au coin haut droit · en-tête ♦ puis
   « TACTIQUE » sur deux lignes · surtitre rouge 2 lignes bbox (252, 864)–(500, 914) · titre serif noir
   4 lignes · séparateur · jauges PORTÉE / URGENCE · colonne droite : médaillon or (212, 182, 115)
   « 1 », « LIBRE », 3 lignes grises · légende italique grise · **plaque sombre bordée « LAISSER SUR LE
   ZINC » + sous-ligne**, texte clair bbox (312, 1664)–(760, 1686) · bandeau d'or puis plaque de papier
   (216, 201, 167) « LES LIRE MAINTENANT » (147, 64, 44) + sous-ligne (157, 84, 62). Couche globale :
   **0,0 % de vert**, fond hors carte (20, 23, 25), ciel (44, 61, 79).
2. **Inventaire de la capture (1080×2400)** — bandeau HUD plat (13, 15, 29) + **trait gris parasite**
   bbox (13, 57)–(99, 97) · petit **♦ or isolé** sous le cadran (**en trop**) · décor d'aube ·
   **panneau de feutrine verte** (27, 72, 50) de y = 983 au bas · **bannière d'or du surtitre**
   x = 58..1028, coupée par la pastille sur x = 632..716 · carte crème **626 × 764 px (58,0 % ×
   31,8 %)**, bbox (86, 1104)–(712, 1868), papier (243, 232, 204), tiers haut vide · en-tête ♦ +
   « TACTIQUE » sur **une** ligne · titre serif 2 lignes · séparateur · jauges · colonne droite
   identique · légende italique · **aucune action secondaire** · plaque de laiton y = 1979..2126,
   (200, 166, 87), « LES LIRE MAINTENANT » (59, 42, 13) + sous-ligne (79, 59, 22) · **barre d'onglets**
   4 pastilles vides + 4 libellés. Couche globale : **21,4 % de vert**, ciel (38, 60, 83).
3. **Correspondance des repères** — référence et captures font **toutes 1080 px de large** : toute
   grandeur horizontale est comparable en px bruts **et** en % sans facteur d'échelle. Les hauteurs ne
   le sont pas (9:17,5 contre 9:20 et 9:16) : chaque grandeur verticale est donnée en % de la hauteur
   de son image, et l'appariement se fait **par parties**, jamais par y. Les couleurs de papier sont
   échantillonnées au **même % de hauteur de carte** dans les deux images (22 / 45 / 68 %), la carte
   étant dégradée du haut vers le bas. Facteur de la référence : ×3,6 depuis 300 px CSS (dossier) ;
   les états `v4-*` sont à ×3 (900 px) et n'ont servi que de **témoins qualitatifs**.
4. **Scripts** — `mesures/m1_global.py` (contrôles positif et négatif, fond, carte, surtitre, action
   secondaire, CTA, bas d'écran) · `mesures/m2_cible.py` (aire verte, profil d'encre, couleurs de texte
   par extrêmes de luminance, recouvrement, artefact du HUD) · `mesures/m3_correctifs.py` →
   **`mesures/m3.out`** (fenêtres élargies anti-troncature, identité 1920 ↔ 2400, CTA mesuré **dans** la
   plaque, artefact à gauche du montant, papier au même %, barre d'onglets). Crops :
   `mesures/crops/ref-hud-gauche.png`, `mesures/crops/jeu-hud-gauche.png`, `mesures/crops/jeu-bas.png`.
   Les chiffres de m1 et m2 encore cités ci-dessus sont ceux que m3 n'a pas invalidés ; les trois
   invalidés sont nommés en tête de rapport.
