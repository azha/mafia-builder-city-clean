# Juge visuel ⊥ — ⑨ File des exceptions (`screen_5`) — r2 — 2026-12-22

> **Écrit AVANT l'ouverture de la capture** pour la section 0 (méthode §0). Horodatage de rédaction :
> cette section a été écrite et sauvegardée sur la référence SEULE, avant tout `Read` ou script PIL
> sur `066-screen-5-exceptions-1080x2400.png`.

Référence faisant autorité : `Tools/juge-visuel/exceptions/reference-⑨-1080x2102.png` (1080×2102, RGB,
×3,6, 300 CSS = 1080 px — ligne ⑨ de `Tools/juge-visuel/INDEX.md`, re-rendue @atelier `c4612ce` le 22/12).
Capture jugée : `Tools/juge-visuel/passe-complete-2026-12-22/066-screen-5-exceptions-1080x2400.png`
(1080×2400 ; INDEX de la passe, ligne 104 : test `Capture.Tests.VuePrincipaleCapturePlayModeTests.Capture_EcranExceptions`,
nom d'origine `screen_5_exceptions_1080x2400.png`, tranche t26, verdict **PASSED**).

**Correspondance des deux vocabulaires** (le mandat classe BLOQUANT/MAJEUR/MINEUR, la commande demande A/B/C) :
**A/B = ce qu'un joueur perçoit sans côte à côte** (BLOQUANT ∪ MAJEUR : fond, matière, élément absent ou en
trop, texte, geste, lisibilité) · **C = pixel ou nuance, visible seulement côte à côte** (MINEUR).
ASSUMÉ et ARBITRAGE sont hors des comptes A/B/C. Les tolérances du mandat sont un plancher de bruit, pas le
seuil A/B : au-dessus du plancher, la classe se décide au temps 4.

---

## Verdict : **NON APPROUVÉ**

Les pièces sont toutes là, aux bonnes couleurs de token et à la bonne échelle horizontale, mais deux
traits d'identité sont cassés — **le rail d'or ne porte plus la file** (il est devenu une bande vide,
104 px sous le médaillon) et **le buste qui parle est étiré en pilule** (carré 216×216 devenu
216×420). S'y ajoute une famille d'écarts **tous de même signe** — motifs du bandeau, bordures de
panneau, queue de la bulle : tout ce que la maquette compose en **translucide** sort en jeu **1,7 à
2,1× trop fort**, une erreur de modèle de mélange et non plusieurs réglages.

**Comptes : 6 écarts A/B · 6 écarts C · 1 ASSUMÉ · 1 ARBITRAGE.**

> **Ce rapport a été corrigé en cours de route.** Un premier B3 affirmait que le bandeau portait
> « cinq rectangles durs, dont deux cyan, absents de la maquette ». **C'était faux** : la fenêtre de
> comparaison côté référence (x 425..445) tombait sur le **liseré du médaillon 2**, et les médaillons
> 2 et 3 de la référence couvrent la moitié du bandeau que la capture, qui n'a qu'un attendant,
> montre à nu. Re-mesuré sur le seul intervalle sans médaillon des deux côtés (script 13), le motif
> **existe dans les deux**, à la même place et à la même largeur (37 contre 39 px) : il est seulement
> 1,8× trop clair. La trace de l'erreur est laissée ici et en §6.8 à dessein.

---

## Contrôle positif — ce que l'instrument trouve ÉGAL

**Dix-sept** grandeurs mesurées égales (script / sortie entre parenthèses) :

| # | grandeur | référence | capture | écart |
|---|---|---|---|---|
| 1 | remplissage crème du CTA | `(217, 204, 169)` | `(217, 204, 169)` | **0/255** (09, 10) |
| 2 | liseré rouge du CTA, couleur | `(147, 64, 44)` | `(147, 64, 44)` | **0/255** (09) |
| 3 | liseré rouge du CTA, épaisseur | 7 px (x 39→46) | 7 px (x 36→43) | 0 px (09) |
| 4 | largeur du CTA | 1003 px, gouttière 36 px du bord de contenu | 1009 px, gouttière 36 px | **+0,6 %**, soit exactement le rapport 1080/1074 ⇒ échelle horizontale 1:1 vérifiée sur un objet réel (09, 11) |
| 5 | bordure des pastilles (pilules) | `(185, 173, 146)` | `(185, 173, 146)` | **0/255** (10) |
| 6 | médaillon de la file, côté | 209 px (liseré, y mi-hauteur) | 209 px | **0 px** (10) |
| 7 | médaillon de la file, forme | **carré 209 × 209** (liseré y 801..1009, x 104..312) | **carré 209 × 209** (liseré y 1150..1358, x 101..309) | **0 px sur les deux axes** (10, 12) |
| 8 | marqueur ▼ du premier | 24 × 23 px, `(240, 198, 104)` | 24 × 23 px, `(242, 201, 106)` | ≤ 3/255, 0 px (05, 09) |
| 9 | hauteur de capitale « Escalades » (même mot) | 30 px | 30 px | **0 px** (08) |
| 10 | hauteur de capitale du nom dans la file | 27 px | 27 px | **0 px** (08) |
| 11 | hauteur de capitale du titre de la bulle | 33 px | 32 px | 1 px, dans la tolérance (08) |
| 12 | ligne du soir : hauteur d'encre et centrage | 33 px, centre x 538,5 | 32 px, centre x 539,5 | 1 px / 1 px (06) |
| 13 | pastille (pilule) : hauteur | 50 px, première et dernière rangée d'encre à +3 / −3 px du bord | 50 px, +3 / −3 px | **0 px** (13) |
| 14 | réplique de la bulle : bande d'encre la plus haute (ascendantes + descendantes) | 48 px | 48 px | **0 px** (13) |
| 15 | motif du bandeau, largeur (zone sans médaillon des deux côtés) | 37 px (x 908..944) | 39 px (x 896..934) | +5 %, dans la tolérance (13) |
| 16 | décalage horizontal de la file entière | centre du médaillon x 208, ▼ x 207,5, buste x 39 | x 205, x 204,5, x 36 | **−3 px uniformes sur trois objets indépendants** = la bordure du cadre `.tel` ⇒ repère, pas écart (05, 06, 10) |
| 17 | fond de la queue, comparé au fond de la bulle **à la même rangée** | plus sombre de (4, 9, 16) | plus sombre de (4, 9, 14) | **Δ des Δ ≤ 2/255** (14) |

Dégradé du fond de bulle, aussi ÉGAL : réf `(23,33,50)` → `(14,21,34)` ; jeu `(26,36,54)` → `(16,23,36)`
(+3/+3/+4 en haut, +2/+2/+2 en bas — sous ou au plancher de bruit, script 07).

---

## 0. L'écran, tel que la maquette le dit (référence SEULE)

**Le but.** C'est la salle d'attente du patron, le soir. Des subordonnés (et la ville elle-même) se
présentent avec un problème qu'ils ne savent pas trancher seuls ; le joueur vient voir **qui attend**,
**lequel parle en premier**, et **trancher d'un geste** — l'écran propose déjà la réponse la plus probable
et range le reste derrière un appui long.

**Ordre de lecture.**
1. **Le bouton crème** en bas (« RÉPARER LE BÂTIMENT ») : c'est le seul aplat clair massif de la planche,
   encadré d'un liseré rouge brique, sur un écran autrement nocturne. L'œil y tombe avant tout.
2. **La file des trois médaillons** sur le rail doré, au tiers haut : trois bustes sur un bandeau d'or qui
   coupe la photo en deux ; le premier est plus grand, plus opaque, et porte un **▼ or** au-dessus de lui.
3. **La bulle de dialogue** à droite du buste détaché : titre or « Lt. Kane », deux pastilles-étiquettes,
   puis la réplique en grand serif entre guillemets — c'est la voix de celui qui est en tête.
Puis, en quatrième seulement : la ligne de soir en serif clair (« Trois attendent vos ordres — la file est
calme ») et le chrome haut (ARGENT / cadran de chaleur / JOUR 26 · Soirée). La rangée « Escalades archivées »
tout en bas est délibérément la dernière chose vue : texte gris, pas d'aplat, un simple « 1 › » or.

**Zones (de haut en bas).**
- **Chrome haut** : bandeau sombre, ARGENT + montant or à gauche, cadran rond cerclé d'or au centre
  (aiguille, « Tiède » / CHALEUR), JOUR 26 / Soirée à droite en serif clair.
- **Décor photographique** : une façade de nuit aux fenêtres allumées, très assombrie, qui occupe tout le
  tiers haut et se fond dans le noir en haut.
- **Ligne du soir** : une phrase serif crème centrée, posée sur la photo, juste au-dessus du rail.
- **Le rail et la file** : un bandeau d'or horizontal pleine largeur (la lumière de la rue) sur lequel
  reposent trois médaillons arrondis à fond bleu nuit rayonnant (sunburst) ; sous chacun, un **trait de
  gravité** coloré (rouge brique pour les deux premiers, or pour le troisième), un **nom** en serif crème,
  puis une **légende** en petites capitales espacées (archétype · gravité · urgence).
- **Le bloc de celui qui parle** : un buste détaché à gauche (même médaillon, cerclé d'or) et, à sa droite,
  une **bulle** bleu nuit arrondie avec une **queue** pointant vers le buste ; dedans : nom or, sous-titre en
  capitales espacées (« · CUISINIER · AU BÂTIMENT TOUCHÉ »), deux **pastilles** en pilule bordée
  (GRAVE / CRITIQUE), et la réplique en grand serif.
- **Le CTA** : grand pavé crème à liseré rouge brique, double paroi (un anneau extérieur rouge, un intérieur
  clair), libellé en capitales espacées rouge brique, et dessous une ligne de service en rouge atténué
  (« suggéré · appui long — sa main : 5 autres issues › »).
- **La rangée d'archives** : un cartouche bordé, discret, « Escalades archivées » à gauche en serif clair,
  « à relire à tête reposée » en gris au milieu, un compte « 1 » or et un chevron à droite.

**Traits d'identité (ce qui fait que c'est CET écran).**
1. **Le rail d'or horizontal** qui porte la file — une barre de lumière pleine largeur, unique à cet écran.
2. **La hiérarchie du premier** : un médaillon nettement plus grand et plus opaque que les deux autres, et
   un **▼ or** planté au-dessus de lui seul.
3. **Le couple buste + bulle à queue** : un visage à gauche, une parole à droite — la seule bulle de
   dialogue de ce coin du jeu.
4. **Le CTA crème à double liseré rouge brique** : le seul grand aplat clair, qui porte le geste par défaut
   et annonce les autres issues en appui long.
5. **La palette** : bleu nuit presque noir + or + un rouge brique de gravité + le crème des serifs ; aucune
   couleur vive ailleurs.

**Grille de gravité qui en découle.** Un écart qui supprime le rail, aplatit la hiérarchie du premier,
casse le couple buste/bulle, ou fait passer le CTA après autre chose dans l'ordre de lecture, est A/B
même petit. Un écart de 3 px sur l'interligne d'une légende est C même s'il est mesurable partout.

---

## 4. Lecture globale — l'écran en jeu se lit-il comme la maquette ?

Oui pour le but : on voit tout de suite qu'on est dans une salle d'attente du soir, qu'un subordonné
parle, et qu'un geste crème attend d'être pressé. La palette tient (luminance moyenne 45,2 → 44,4),
les tokens pleins sont exacts à l'octet (crème du CTA, rouge du liseré, bordure des pastilles), les
hauteurs de capitale sont à 0 ou 1 px, et l'échelle horizontale est 1:1 (CTA 1003 → 1009 px pour une
largeur de contenu 1074 → 1080).

Mais **l'ordre de lecture a bougé**, et c'est là que ça se joue. Dans la maquette l'œil tombe sur le
pavé crème, puis sur la file posée sur le rail d'or, puis sur la bulle. Dans la capture il tombe
d'abord sur la **façade**, qui occupe 54,0 % de la hauteur au lieu de 23,8 % (34,3 % une fois le
chrome absent défalqué), puis sur **une bande d'or vide** — le rail, 28 % plus haut (71 → 91 px) et
19 % plus clair à sa crête (`(166,129,57)` → `(196,154,69)`), qui traverse l'écran sans rien porter —
et seulement ensuite sur le CTA, dont la part d'aire tombe de 9,32 % à 6,50 %. Le rail était la barre
de lumière **sur laquelle** se tenait la file ; il est devenu un séparateur décoratif 104 px sous elle.

Deuxième trait cassé : **le couple buste + bulle**. Le buste, carré 216×216 dans la maquette, est en
jeu un rectangle 216×420 — exactement la hauteur de la bulle (y 1570..1989 pour les deux) : il est
étiré pour l'égaler, le sunburst s'allonge, le buste touche le bord bas. Et la queue de la bulle,
qui dans la maquette fond dans le panneau (aucune bordure à la jonction, `(12,17,29)` continu), est
en jeu barrée par un trait de bordure clair `(114,116,119)` : elle se lit comme un losange sombre
posé à côté, pas comme la bulle qui désigne celui qui parle.

Troisième : **tout ce que la maquette compose en translucide sort trop fort**, du même côté et dans
le même rapport. Les motifs du bandeau montent de L=50,5 à L=91,0 (×1,80) sur un fond qui ne bouge
presque pas (L=22,6 → 26,9) ; la bordure de la bulle passe de `(59,68,82)` à `(114,116,119)` (×1,73) ;
celle du cartouche d'archives de `(49,54,61)` à `(114,114,115)` (×2,14) — et ces deux bordures, de
valeurs distinctes et bleutées dans la maquette, se retrouvent en jeu sur **la même valeur neutre**.
Le témoin qui ferme le raisonnement : la bordure *pleine* de la pastille, `(185,173,146)`, est exacte
à **0/255**. Seul le translucide dérive ⇒ c'est le modèle de mélange, pas des réglages.

Les couches globales, elles, concordent : luminance moyenne 45,22 contre 44,39 (−0,83) — l'écran
n'est ni voilé ni surexposé ; mais les deux compositions ne sont pas comparables au px près (chrome
absent, 9:20 contre 9:17,5), donc ce chiffre vaut comme indice, pas comme contrôle.

Trois écarts de tête, par impact perçu : **(1)** le rail vidé de sa file, **(2)** le buste étiré en
pilule, **(3)** la famille du translucide trop fort — dont l'effet le plus visible est que la rangée
d'archives, qui doit être la dernière chose vue, est devenue une boîte nettement cernée.

---

## 3. Écarts

Classe A/B = perçu sans côte à côte · C = pixel ou nuance. Scripts : `mesures/NN-*.py` + `.out`.

| # | partie (id) | classe | réf | jeu | delta | script | note |
|---|---|---|---|---|---|---|---|
| **B1** | `file.rail` × `file.medl1` | **A/B** | le médaillon **repose sur** le rail : bas du liseré y 1009 > haut du rail y 923, soit **+86 px de chevauchement** ; le trait de gravité tombe 28 px SOUS le bas du rail | le médaillon est **au-dessus** : bas du liseré y 1358, haut du rail y 1462, soit **−104 px d'écart** ; le trait de gravité est 83 px AU-DESSUS du haut du rail ; le rail court de bord à bord sans rien porter | **190 px de bascule** (liseré contre liseré, mesure homologue) | 03, 10, 12 | trait d'identité n° 1 et n° 2. Le bandeau sombre et le rail gardent leur ordre (photo → bandeau → rail → noir) : c'est **la file** qui a été remontée hors du rail, pas le rail qui a été déplacé. Renforcé par C1. ⚠️ **Ce que ce finding suppose** : la capture diffère de la référence par **deux variables** (chrome absent, 9:20 contre 9:17,5), et c'est le finding le plus susceptible de dépendre de la hauteur disponible. Ce qui me fait quand même le poser : la relation mesurée est **interne au bandeau**, pas globale — le bas du médaillon s'enfonce de **289 px** sous le haut du bandeau dans la maquette (1009 − 720) contre **62 px** en jeu (1358 − 1296), alors que le bandeau ne perd que 37 px de hauteur. Un reflux de hauteur ne produit pas ça. Une capture sous chrome le confirmerait définitivement (§6.1). |
| **B2** | `bulle.buste` | **A/B** | **carré 216 × 216** (liseré d'or, ratio h/l = **1,000**) | **216 × 420** (ratio **1,944**) ; sunburst allongé, buste contre le bord bas | hauteur ×1,94 | 04 | la hauteur du buste (y 1570..1989) **égale au px près** celle de la bulle (y 1570..1989) ⇒ classe de cause : le médaillon est étiré pour égaler son voisin au lieu de garder son rapport. La largeur, elle, est exacte (216 = 216). |
| **B3** | `file.bandeau.motifs` | **A/B** | motif de bandeau (zone **sans médaillon des deux côtés**, x 908..944) : **37 px** de large, crête **L = 50,5** `(64,49,25)`, sur un bandeau à L = 22,6 `(29,20,12)` ⇒ rapport motif/fond **2,23** | même motif, même place (x 896..934), **39 px** de large, crête **L = 91,0** `(115,88,39)`, bandeau à L = 26,9 `(36,24,13)` ⇒ rapport **3,38** | crête **×1,80** ; rapport au fond **×1,52** ; hauteur du motif 120 → 140 px (+17 %) | 13 | **ni absent, ni en trop, ni une teinte étrangère** — l'écart est d'**amplitude**, du même signe et du même ordre que B6 et B7 ⇒ **une seule cause de classe : le translucide composé en linéaire au lieu du sRGB de la maquette**. Conséquence perçue, mesurée au script 13(e) : derrière le nom du premier, **27,3 %** du fond est plus clair que L = 35, contre **7,9 %** dans la maquette ; le contraste du nom y tombe de 11,99:1 à **6,65:1** (reste lisible). La maquette pose le nom sous le rail, sur un fond propre `(16,14,10)` ; le jeu le pose dans le bandeau, en travers de deux motifs (conséquence de B1). |
| **B5** | `file.medl1.nom` + `.legende` | **A/B** | nom **centré** sur sa propre ligne (centre x 208 = centre du médaillon 208), puis légende `CUISINIER · GRAVE · CRITIQUE` **centrée sur 2 lignes** (y 1097..1142) | **une seule ligne** `Lt. Voss· CUISINIER` (y 1398..1426) : le « · » est **collé** au s final, la légende est à droite du nom sur la même ligne, le nom commence à x 64 alors que le médaillon commence à x 101 ; **gravité et urgence absentes** de la légende (balayage ligne par ligne : une seule bande d'encre, y 1399..1426, puis plus rien jusqu'au rail à y 1462 — réf : deux bandes, y 1100..1110 et y 1125..1140) | 2 lignes de légende → 0 ; 1 séparateur orphelin | 06, 12, zoom | texte. Le « · » **initial** est la forme du sous-titre de la BULLE (`· CUISINIER · AU BÂTIMENT TOUCHÉ`), pas celle de la légende de file (`CUISINIER · GRAVE · CRITIQUE`, sans « · » de tête) : la file semble servie par la chaîne du sous-titre. Écart sélectif ⇒ information pour qui corrigera. |
| **B6** | `bulle.bordure` + `archives.cartouche.bordure` | **A/B** | bulle `(59, 68, 82)` L=66,9 · cartouche `(49, 54, 61)` L=53,3 — **deux valeurs distinctes, bleutées, discrètes** | bulle `(114, 116, 119)` L=115,6 · cartouche `(114, 114, 115)` L=114,0 — **une seule valeur, neutre, deux fois plus claire** | ×1,73 et ×2,14 ; +55/+48/+37 et +65/+60/+54 par canal | 10 | **une seule cause pour deux lignes** : la bordure *pleine* (pastille, `(185,173,146)`) est exacte à 0/255, seules les bordures *translucides* dérivent, toutes du même signe et vers le neutre ⇒ erreur de **modèle de mélange** (composition linéaire contre sRGB de la maquette), pas deux réglages. Effet perçu : la rangée d'archives, dernière chose à voir, est devenue une boîte nettement cernée. |
| **B7** | `bulle.queue` | **A/B** | la queue **fond dans la bulle** : à sa hauteur, x 287..296 est continu `(12,17,29)` / `(14,19,31)` — **aucune bordure** à la jonction, alors que la bordure de cette bulle vaut `(59,68,82)` partout ailleurs | la bordure `(114,116,119)` (3–4 px, x 288..291) **court sans interruption devant** la queue, qui se lit comme un losange posé à côté du panneau | un trait en travers de la jonction | 07, 08, 14, zoom | la queue **existe** et n'est **pas** mal remplie : bbox réf 32×137 (y 1500..1636) contre jeu 38×141 (y 1850..1990), **même position relative** (83 % de la hauteur de bulle des deux côtés), et son fond est **plus sombre que la bulle du même écart dans les deux images** (Δ (4,9,16) réf / (4,9,14) jeu, script 14 — j'avais d'abord lu un écart de fond, mesuré à 30 px d'intervalle sur un dégradé : **non homologue, retiré**). Ce qui reste est **structurel** : la maquette interrompt sa bordure à la jonction, le jeu non. B6 ne fait qu'amplifier l'effet en éclaircissant ce trait. ⇒ répond « **non** » à la question du mandat « la queue masque-t-elle bien le coin bas-gauche à 14 ? » : le coin arrondi reste visible, la queue est à côté. |
| **C1** | `file.rail` | C | hauteur **71 px** (y 923..993), crête `(166,129,57)` | hauteur **91 px** (y 1462..1552), crête `(196,154,69)` | +28 % de hauteur, +19 % de luminance de crête | 03 | seul, c'est une nuance ; combiné à B1 (plus rien dessus) c'est ce qui fait que la bande attire l'œil. |
| **C2** | `file.bandeau` | C | hauteur **203 px** (y 720..922) | hauteur **166 px** (y 1296..1461) | −18 % | 03 | bandeau + rail cumulés : 274 → 257 px (−6 %), donc le couple est à peu près conservé ; c'est la répartition interne qui bouge. |
| **C3** | `cta` | C | **1003 × 209 px**, soit **9,32 %** de l'aire d'écran | **1009 × 167 px**, soit **6,50 %** | hauteur −20 %, part d'aire −30 % | 09, 11 | la seule ancre claire de l'écran perd un tiers de son poids relatif. Largeur et couleurs exactes (contrôle positif 1-4). |
| **C4** | `cta.libelle` | C | hauteur de capitale **31 px** (`RÉPARER LE BÂTIMENT`, 19 signes) | **25 px** (`PRENDRE ACTE DE L'ÉTAT DU LABO`, 30 signes) | −6 px, −19 % | 09 | ⚠️ témoin imparfait : le libellé servi est 1,6× plus long et tient sur une ligne ; une réduction automatique pour tenir est une explication suffisante. Ne pas corriger sans re-mesurer sur un libellé de longueur comparable. |
| **C5** | `bulle.replique` | C | pas de ligne **61 / 63 px** (3 lignes, bandes d'encre 39 / 48 / 46 px) | pas de ligne **53 / 56 / 55 px** (4 lignes, bandes 37 / 48 / 37 / 36 px) | interligne **−12 %** | 13 | la bande d'encre la plus haute est identique (48 px = 48 px, contrôle positif 14) ⇒ c'est bien l'**interligne** qui se resserre, pas le corps. C'est ce qui permet à la bulle de loger 4 lignes dans 420 px là où la maquette en loge 3 dans 457. |
| **C6** | `cta.liseré interne` | C | du liseré rouge on passe directement au crème : `(147,64,44)` → `(214,198,164)` → `(216,202,167)`, sans filet | un **filet plus sombre** `(197,173,143)` / `(199,176,145)` à 4–8 px en dedans du liseré rouge, avant le crème `(217,204,169)` | Δ ≈ (20, 31, 26) sur un aplat crème | 13 | trait d'identité n° 4 (le pavé à double paroi) : la paroi rouge est exacte (7 px, `(147,64,44)`, contrôles 2-3), c'est le raccord interne qui laisse un filet. Visible côte à côte seulement. |
| **ASSUMÉ** | `archives.legende` | ASSUMÉ | légende `à relire à tête reposée` à x 520..845, compte `1` or à x ≈ 940, chevron à x ≈ 1000 | légende `rien à relire` à x ≈ 820..970, collée au chevron x ≈ 1000..1040 ; pas de compte (0) | légende +300 px vers la droite | 08 | décision CLIENT ⑨-6b `b3b7b85d` du mandat (« un seul ressort »). **Elle tient** : la rangée se lit toujours « intitulé à gauche / état à droite », pas de trou, pas de libellé de repli, pas de chiffre orphelin à 0. Le milieu de la rangée reste vide — visible côte à côte seulement. |
| **ARBITRAGE** | polices | ARBITRAGE | rendu Chrome : Noto Serif / Noto Sans (substitués à Georgia / sans-serif) | DejaVu embarqué par le client | famille | — | non corrigible côté client (mandat §Polices). Les **hauteurs de capitale**, elles, sont comparées et égales (contrôle positif 9-12). |

> **Il n'y a pas de B4.** Le trait de gravité cyan `(127,212,217)` y figurait ; il en a été **retiré**
> faute de témoin homologue — la gravité servie est LÉGÈRE, que la maquette ne dessine jamais, et
> l'argument « seule couleur froide de l'écran » tombe puisque le motif de bandeau de la référence
> est lui aussi froid en haut (`(62,69,58)` à x 540, y 813). Il est passé en §6.5, non vérifié.
> La numérotation est laissée telle quelle pour que le retrait reste lisible.

---

## 5. Autres résolutions

**Aucune autre capture de cet écran dans la passe du 22/12.** `Tools/juge-visuel/passe-complete-2026-12-22/INDEX.md`
ligne 104 ne porte qu'une entrée pour l'étape 066, en 1080×2400 ; aucun fichier `*exceptions*1080x1920*`
n'existe dans le dossier. Le temps 5 du mandat n'a donc **pas pu être exécuté** : rien n'est dit ici
sur le reflux en 9:16, ni sur les deux questions que le mandat pose explicitement à 1080×1920
(la queue masque-t-elle le coin bas-gauche de la bulle ? les phrases longues de l'après tiennent-elles
sur deux lignes ?). Voir §6.2.

---

## 6. Ce que je n'ai pas pu vérifier

1. **Le chrome haut est absent de la capture** (ARGENT / cadran de chaleur / JOUR · Soirée). Mesuré :
   y 0..480 est un aplat `(9,14,23)` sans aucun pixel plus clair (script 02). Le nom d'origine du
   fichier, `screen_5_exceptions_1080x2400.png`, **ne porte pas** `sous_chrome`, alors que la ligne ⑨
   de `INDEX.md` et le mandat attendent `screen_5_exceptions_sous_chrome_1080x2400.png`. Je traite donc
   cette absence comme une **condition de prise de vue, pas comme un écart**, et je n'ai fait entrer
   les 216 px du chrome dans aucun décalage vertical. ⇒ *Ce qui trancherait* : la capture sous chrome
   du même SHA.
2. **Pas de 1080×1920** (voir §5). ⇒ *Ce qui trancherait* : relancer le test de capture avec la paire
   de résolutions, comme le font les tests `…_DeuxResolutions` des autres écrans de la même passe.
3. **La famille de police** ne se lit pas depuis une image. ⇒ *Ce qui trancherait* : `fc-match` sur la
   CSS de `ecrans-brennar-4.html` (absente de cet arbre) confrontée à la police embarquée du client.
4. **Les états que cette capture ne montre pas** : 0 carte (plaque « Ce soir, au Verge d'Or », cadre 16),
   la carte tranchée / l'après (cachet, surtitre « {nom} retourne au travail », cadre 17), le « +N »
   au-delà de trois attendants, et surtout **deux ou trois attendants côte à côte** — la file servie
   ici n'en a qu'un (« Un seul attend vos ordres »). Donc trois décisions CLIENT du mandat restent
   **non testées** : le « +N », l'absence de halo or sur le premier (rien à côté de quoi se
   distinguer), et le rapport de taille 58/44 + opacité 1/.78 entre le premier et les suivants.
   ⇒ *Ce qui trancherait* : une capture sur un compte servant ≥ 4 cartes, et une sur 0 carte.
5. **La couleur de gravité « LÉGÈRE »** — ex-B4, retiré des écarts. Mesure : le trait sous le
   médaillon est **cyan `(127,212,217)`**, 11 px, là où la référence montre **brique `(122,61,41)`**
   pour GRAVE et **or** pour MODÉRÉE. Mais la gravité servie n'est pas la même : la maquette ne
   dessine **jamais** « légère », donc **je n'ai pas d'homologue** et je ne peux pas dire que c'est un
   écart. Je le consigne parce que c'est l'objet le plus clair de la zone file et la seule couleur
   franchement saturée de l'écran. ⇒ *Ce qui trancherait* : un cadre de maquette avec une carte
   « légère », ou la table des tokens de gravité de l'atelier. Si cette table pose un froid pour
   « légère », il n'y a rien du tout ; sinon, c'est un écart de palette à part entière.
6. **Les pixels qui bougent.** Je n'ai classé aucun écart d'animation (phase du sunburst, etc.) : le
   ruling en vigueur veut l'animation, et un rendu figé n'est pas un artefact. Je ne peux pas dire
   depuis l'image si la capture a été prise à t=0 ; aucun de mes findings ne repose sur une phase.
7. **Le cadrage de la photo de décor.** La façade occupe 54,0 % de la hauteur en jeu contre 23,8 %
   dans la référence (34,3 % chrome défalqué) ; le bloc de contenu, lui, passe de 66,5 % à 55,5 %.
   C'est le **reflux attendu** d'un fond en « cover » sur un viewport plus haut (9:20 contre 9:17,5)
   amputé de son chrome, et je ne le classe donc **pas** en écart. Mais je ne peux pas vérifier
   depuis l'image que c'est bien le même asset au même `background-size`. ⇒ *Ce qui trancherait* :
   la source du fond et sa règle de cadrage.
8. **Deux instruments de ce rapport n'ont rien mesuré ; je les désamorce ici pour que personne ne
   reprenne leurs chiffres.**
   - **La « texture » du bandeau** : l'écart-type de luminance sur une fenêtre donne 7,45 côté
     référence contre 7,21 côté jeu — il mesurait le **dégradé vertical propre du bandeau**, pas la
     transparence de la photo. Non discriminant. Je ne sais donc **pas** dire si le bandeau de la
     capture laisse passer la photo.
   - **La première version de B3** (« cinq rectangles durs, dont deux cyan, absents de la maquette ;
     |dL| 82/px contre 44,8/px ») était **fausse sur les trois points**. Les fenêtres de comparaison
     côté référence tombaient sur les **médaillons 2 et 3** (navy x 405..561 et x 656..804), qui
     couvrent la moitié du bandeau ; le « 44,8/px » était la pente du **liseré d'or du médaillon 2**
     à x 430, et la « dérive vers `(42,44,48)` » son **sunburst**. La capture n'ayant qu'un attendant,
     elle montre à nu ce que la référence cache. Et le seul motif comparable à nu des deux côtés
     (x ≈ 900-940) est **chaud dans les deux**. La dureté des bords n'est **pas** re-mesurée : à
     amplitude 1,8× supérieure, une pente plus raide est arithmétiquement attendue, et je ne sais pas
     l'en séparer. Ce qui reste de B3 est la seule chose mesurée sur un homologue propre :
     l'amplitude. ⇒ *Ce qui trancherait sur les motifs cyan de la capture (x 525 et x 775)* : une
     capture servant **zéro ou un** attendant **dans la maquette** aussi, ou les cadres 16/18 où le
     bandeau est à nu.

---

## Annexes

### 1. Inventaire de la référence (couche globale + repères)

Cadre `.tel` de l'atelier : bordure `(58,67,86)` de **3 px** sur les quatre côtés ⇒ le contenu d'écran
est **x 3..1076, y 4..2097 (1074 × 2094 px)**. Ce cadre n'est pas une partie de l'écran.

Rythme vertical (script 01, frontières au profil de lignes) : chrome y 4..220 · décor photo
220..719 · bandeau sombre 720..922 (dégradé `(49,36,24)` → `(29,21,14)`) · **rail d'or 923..993**
(crête `(166,129,57)` à y≈929, descente à `(74,52,18)`) · noms 1047..1073, légendes 1097..1142 ·
bulle 1190..1646 (fond dégradé `(23,33,50)` → `(14,21,34)`, bordure `(59,68,82)`) · buste détaché
1431..1646 (carré **216×216**, liseré d'or) · queue y 1500..1636 · CTA 1683..1891 (crème
`(217,204,169)`, liseré `(147,64,44)` 7 px) · cartouche d'archives ≈1935..2053 (bordure `(49,54,61)`).

Palette dominante (quantification 16 couleurs sur le contenu seul, script 10) : `(19,17,14)` 10,2 % ·
`(21,29,45)` 8,6 % · `(42,30,20)` 8,4 % · **`(217,203,168)` 8,3 %** (le crème du CTA) · `(8,11,18)` 7,8 % ·
`(17,24,37)` 7,5 %. Luminance moyenne **45,22**.

### 2. Inventaire de la capture (couche globale + repères)

Pas de cadre : le contenu est **x 0..1079, y 0..2399 (1080 × 2400 px)**. Aucun chrome (§6.1).

Rythme vertical (script 02) : noir plat 0..~480 · décor photo ~500..1295 · bandeau sombre
1296..1461 (`(41,28,16)` → `(26,17,9)`, **+ cinq motifs** de 33-39 px, pas de 125 px, trois chauds
`(119,75,40)` et deux froids `(81,118,113)` — la référence porte les siens aux mêmes x, mais ses
médaillons 2 et 3 en cachent trois, cf. B3 et §6.8) · **rail d'or 1462..1552**
(crête `(196,154,69)`, descente à `(61,44,18)`) · médaillon 1130..1358 (carré 209), trait de gravité
cyan 1369..1379, nom + légende 1398..1426 · bulle 1570..1989 (fond `(26,36,54)` → `(16,23,36)`,
bordure `(114,116,119)`), buste détaché **216 × 420**, queue 1850..1990 · CTA 2047..2213 (mêmes
couleurs qu'en référence) · cartouche d'archives 2242..2363 (bordure `(114,114,115)`).

Palette dominante (script 10) : `(8,12,20)` 12,1 % · `(8,13,22)` 9,6 % · `(23,32,48)` 8,6 % ·
`(19,25,37)` 8,1 % · `(21,19,23)` 7,4 % · `(9,14,24)` 7,2 %. Luminance moyenne **44,39**.
Le crème sort des 8 premières couleurs : sa part d'aire tombe de 9,32 % à 6,50 % (C3).

### 3. Correspondance des repères

- **Échelle horizontale : 1,0056** (1080 px de capture pour 1074 px de contenu de référence), soit
  **+0,56 %** — sous le plancher de bruit de 1,5 %. Vérifiée sur un objet réel : la largeur du CTA
  (1003 → 1009 px) et sa gouttière latérale (36 px des deux côtés, mesurée depuis le bord de contenu).
  ⇒ **les comparaisons en px bruts sont licites horizontalement**, et c'est ce qui autorise B2
  (216 = 216 en largeur, 216 → 420 en hauteur).
- **Offset horizontal : −3 px** (le cadre `.tel`), retrouvé à l'identique sur trois objets
  indépendants (centre du médaillon, centre du ▼, bord gauche du buste) ⇒ contrôle positif 16,
  et non un écart de mise en page.
- **Pas d'offset vertical global** : la référence fait 2094 px de contenu avec chrome, la capture
  2400 px sans chrome. L'appariement vertical se fait **zone par zone**, jamais par un décalage
  unique. Les 306 px de hauteur en plus + les 216 px de chrome absent (522 px) vont pour 60 px à une
  compression du bloc de contenu (1392 → 1332 px) et pour le reste au décor photo (§6.7).

### 4. Scripts

Tous dans `mesures/`, chacun imprime la taille des images qu'il ouvre et porte son contrôle ; sortie
collée dans le `.out` de même nom.

| script | ce qu'il mesure | contrôle |
|---|---|---|
| `01-rythme-reference.py` | profil de lignes et frontières de la référence, cadre `.tel` | positif : largeur 1080 / hauteur 2102 attendues |
| `02-rythme-capture.py` | idem sur la capture, aplat du haut | positif : 1080×2400 · négatif : écart-type des moyennes de lignes 41,83 > 20 ⇒ le profil discrimine |
| `03-rail-et-file.py` | extension verticale du rail sur trois colonnes témoins | positif : or du rail médian identique à x=30 et x=1040 |
| `04-medaillons.py` | bbox d'encre des médaillons, du buste, de la bulle | positif : le buste de référence sort **carré** (ratio 1,000) ⇒ l'instrument mesure bien une forme |
| `05-liseres-queue-marqueur.py` | ▼, trait de gravité, premier essai de queue | **partiellement contaminé** (fenêtres incluant le rail et le buste) — repris au 06 et au 07 |
| `06-corrections-et-textes.py` | reprise propre de (a)(b)(c), textes, photo | — |
| `07-queue-bulle-bandeau.py` | queue vs bulle, dégradé de bulle, profil du bandeau | positif **échoué et dit comme tel** : le fond de bulle n'est pas un aplat mais un dégradé (information, pas défaut). ⚠️ le profil de bandeau côté référence traverse les **médaillons 2 et 3** — à ne pas lire comme un profil de bandeau (§6.8) |
| `08-bandeau-queue-textes.py` | texture et dureté du bandeau, bordure devant la queue, hauteurs de capitale | positif : « Escalades » 30 px = 30 px · **(a1) non discriminant** et **(a3) mesuré sur un médaillon, pas sur le bandeau** — les deux désamorcés en §6.8. Ce qui reste valable : (b) la bordure devant la queue et (c) les hauteurs de capitale |
| `09-cta-cartouche-pastilles.py` | coupes du CTA, cartouche, pastilles, ▼ | positif : largeur du CTA à +0,6 % ⇒ échelle 1:1 |
| `10-bordures-palette.py` | bordures 1 px comparées entre elles, carré du médaillon, palette | positif : crème du CTA identique |
| `11-lisibilite-et-parts.py` | contraste local du nom, parts d'aire et de hauteur | positif : contraste du libellé du CTA 4,37:1, mêmes couleurs des deux côtés |
| `12-verif-b1-b5.py` | **re-mesure homologue** de B1 (liseré contre liseré) et de B5 (balayage ligne par ligne sous le nom) — écrit APRÈS s'être aperçu que le premier chiffre de B1 appariait un liseré de référence à un trait de gravité de capture | positif : les deux liserés ressortent à 209 px de hauteur, cohérents avec les 209 px de largeur du script 10 |
| `13-motifs-homologues-et-manquants.py` | **re-mesure de B3 sur le seul intervalle sans médaillon des deux côtés**, + les trois fiches qui manquaient (pastille, liseré interne du CTA, interligne de la réplique) + le fond réel sous le nom | positif : le bandeau hors motif sort à `(29,20,12)` contre `(36,24,13)` — assez proche pour que la comparaison des motifs soit honnête, et l'écart résiduel est dit dans B3 |
| `14-queue-fill-meme-y.py` | remplissage de la queue contre celui de la bulle **à la même rangée** — écrit en audit final, après s'être aperçu que le 07 comparait deux rangées distantes de 30 px sur un fond en dégradé | positif : côté référence, queue et bulle sortent du même écart que côté jeu ⇒ **le finding « queue mal remplie » est retiré**, seul le trait de bordure reste |

Aucune image n'est déposée dans ce dossier (seuls des scripts et leurs sorties) ; les recadrages de
contrôle ont été faits dans le répertoire temporaire de session et ne sont pas conservés. Les scripts
dérivent la racine de `__file__` et n'impriment que des noms de fichiers : **aucun chemin de machine,
aucun identifiant de compte** dans ce dossier (dépôt public).
