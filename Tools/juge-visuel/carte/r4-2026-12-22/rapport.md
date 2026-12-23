# Juge visuel ⊥ — ③ La Carte de Brennar — r4 — 2026-12-22

Juge à contexte vierge. Je n'ai pas construit cet écran, je ne l'ai jamais jugé, je ne le corrige pas.
Rien d'autre du dépôt client que ce répertoire n'a été ouvert ; la source de la maquette
(`/home/erutheone/project/atelier3d-mafia/ecrans-brennar-6.html`, sha256 `df0eb4562717`) est citée par
`dossier.md` et sert uniquement à **nommer** des valeurs — l'image fait autorité.

**Correspondance des classes** (ruling 21/12 du dossier ↔ mandat) : **A = BLOQUANT** · **B = MAJEUR**
· **C = MINEUR**. `ASSUMÉ` et `ARBITRAGE` sont hors compte A/B/C.

## Verdict : NON APPROUVÉ

**1 A · 3 B · 4 C** — l'écran peint la même ville, au canal près pour le décor, mais il a perdu les
couches qui en font un tableau de bord : **aucune marque de présence du joueur sur aucun quartier**
(A, *sous deux réserves*), **le liseré des noms de quartier est rendu à un niveau moyen fixe au lieu de
suivre son token sombre, si bien qu'il devient un bandeau plus clair que le quartier** (B), et **la
légende du pied a disparu** (B).

*Réserves sur le A* : les pixels ne disent pas (a) si le compte servi possède des bâtiments — §6.1 —
ni (b) si la capture annoncée « 21/12 » est bien un build postérieur à la maquette du 26/09, puisque
la carte y est **identique au pixel** à celle du 26/09 — §6.9. Le verdict ne dépend pas du A : les
écarts 2 et 4 sont inconditionnels.

---

## Contrôle positif — ce que l'instrument trouve ÉGAL

| # | grandeur | maquette #22 | jeu 21/12 | script |
|---|---|---|---|---|
| 1 | sol des quartiers, mode sur l'intérieur érodé à 3 u | `#182634` / `#1d2538` / `#1e2229` / `#1a2333` / `#1c2740` | **12 quartiers à Δ = 0/255** + Les Friches à Δ = 1 | 07 |
| 2 | sol : le mode de la maquette retrouve le token CSS de son archétype | **12/18 à Δ = 0** (les 6 autres portent une nappe, la lueur, ou le dégradé du pied) | — | 07 |
| 3 | nombre, noms et places des quartiers | 18 | **18**, mêmes noms, mêmes places | 07, 24 |
| 4 | fleuve Le Threnny, profil vertical vb y 232→280, **hors la bande du libellé** | `#1c4a5e` | `#1c4a5e`, **Δ max canal 0** | 23 |
| 5 | mer au nord, médiane vb (150,20) | `#243641` | `#253742` — Δ max 2/255 | 19 |
| 6 | tablier des 2 ponts : largeur du trait (stroke 5 u) | attendu 18,1 px, **mesuré 19 px** | attendu 18,5 px, **mesuré 19 px** | 04 |
| 7 | lampes d'or des 2 ponts, comptage famille or | 438 px | 442 px (+0,9 %) | 23 |
| 8 | bord de quartier (`.bord` #080d14 w 1,6 u), coupe Treillis/Marne-Basse vb y=345 | sol L=34, creux L=16 | **même profil, même vb x** | 22 |
| 9 | rue ordinaire (`.rue` w 1,4 u), coupe vb y=300 dans Le Treillis | creux L=15 sur 1,5 u, vb x 33,0–34,0 | creux L=14 sur 1,5 u, **même vb x** | 22 |
| 10 | 3 parcs (`ellipse` #16321f), médiane d'une fenêtre de 2 u | `#1a3e25` / `#16321f` / `#0f2218` | `#1a3f25` / `#16321f` / `#112718` — Δ ≤ 5/255 | 16 |
| 11 | avenue dorée `spine-av` : pic et largeur, coupe vb x=155 | pic à **vb y = 122,0**, largeur mi-hauteur **1,5 u** | pic à **vb y = 122,0**, largeur **1,5 u** | 25 |
| 12 | vignette radiale : chute de luminance du fleuve, centre → bords | **−34,1 % / −36,9 %** | **−34,1 % / −36,6 %** | 16 |
| 13 | rose des vents (position, 4 branches, « N ») | présente vb (272,110) | présente, même place | planche F |
| 14 | encre de « LE PORT » / « LE THRENNY » | `#556b74` / `#a6c9d4` | `#536770` / `#a5c9d5` — Δ ≤ 4/255 | 20 |
| 15 | luminance **médiane** de la zone carte | 33,7 | 33,6 | 19 |
| 16 | palette quantifiée (pas 24), 5 bacs de tête | `#181830` · `#000018` · `#000000` · `#001818` · `#181818` | **mêmes 5 bacs, même ordre** | 19 |
| 17 | rythme vertical, bandes de 20 u | — | identique à **±0,1 sur 11 des 26 bandes** et à ±1,7 sur 17 ; les 6 bandes qui bougent de plus de 2,5 sont celles de la couche d'état et du pied | 19 |
| 18 | les **deux captures** sur la zone carte | — | **0 écart > 6/255 sur 513 540 pixels, Δ max = 0** | 06 |
| 19 | contrôle **NÉGATIF** du même instrument, bandeau y 60..200 | — | **63,3 %** des pixels diffèrent | 06 |
| 20 | repère vérifié 227 u sous le calage (tour vb 449,9..457,0) | résidu **−0,24 / −0,22 u** | résidu **−0,36 / +0,29 u** | 04 |
| 21 | instrument de couleur : `#e0d6bd` @ 90 % sur `#1e2229` **calculé** `#cdc4ae` | **mesuré** `#cdc4ae` (Δ = 0) | — | 20 |

---

## 0. L'écran, tel que la maquette le dit

*(Honnêteté d'instrument : j'ai ouvert la capture avant d'écrire ces lignes. Elles sont reconstruites sur
la seule référence, mais elles ne sont pas aveugles.)*

**But.** Une ville de nuit peinte à plat, vue du dessus. On y vient pour trois choses, dans cet ordre :
voir **où ça chauffe**, **retrouver chez soi**, puis **approcher** un quartier pour y agir.

**Ordre de lecture.** 1) les **écussons** braise/or/cyan numérotés — seuls objets saturés, à contre-emploi
du fond ; 2) les **deux nappes beiges** (Les Bassins, Hautes-Marches) et le **médaillon doré « VOUS ÊTES
ICI »** — deux taches chaudes dans un océan bleu nuit ; 3) les **noms de quartier**, petites capitales
crème espacées posées à plat sur le tissu urbain ; 4) le **fleuve turquoise** qui coupe la planche en deux
rives, et la **légende italique** du pied, qui nomme la ville et enseigne les deux gestes.

**Zones.** (a) bandeau haut (argent · manomètre CHALEUR · jour + moment) ; (b) la **mer** et le port au
nord ; (c) la **rive nord**, 9 quartiers ; (d) le **Threnny** et ses deux ponts ; (e) la **rive sud**,
9 quartiers ; (f) le **pied de carte**, bande dégradée portant la légende.

**Traits d'identité.** ① une palette bleu-nuit/anthracite presque monochrome, percée **uniquement** par
l'or, la braise et le cyan de la couche d'état ; ② le **tissu de rues** gravé et les **lampes** colorées
par archétype (cyan au port, or ailleurs) ; ③ les **noms gravés en creux** — capitales crème **cernées de
noir**, comme incisées dans la peinture ; ④ le **fleuve turquoise**, seule grande masse claire ; ⑤ la
**légende italique** du pied, voix du jeu.

---

## 4. Lecture globale — l'écran en jeu se lit-il comme la maquette ?

La ville est **la même** : 18 quartiers aux mêmes places, 12 sols identiques au canal près, même fleuve,
mêmes ponts, même rose, même vignette au demi-pour-cent, mêmes rues. Le décor ne demande rien.

Mais l'ordre de lecture est **vidé par le haut**. Les deux premières choses que l'œil rencontrait —
écussons et taches chaudes — ont disparu ; la légende du pied aussi. Montent à leur place les **carrés
blancs des quartiers Glass** (799 px, les objets les plus lumineux de la planche) que la maquette du
26/09 avait retirés, et un **bandeau pâle sous chaque nom** : le liseré du texte, au lieu de prendre la
couleur sombre de son token (L 12), est rendu à un niveau à peu près fixe (L 47–61) ; sur des sols de
nuit à L 25–38 il passe **au-dessus** du fond (+14,8 à +27,7, 18/18). Les noms ne sont plus gravés
**dans** la peinture, ils sont posés **sur** un ruban — flagrant sur les trois libellés tournés à 18°.

Conséquence sur le but : « chez soi » n'est **nulle part** (aucun nom en or, aucun « N BÂTIMENTS »,
aucune peinture `mien`) ; « approcher » n'est plus enseigné, la légende ayant disparu ; « où ça chauffe »
reste hors jugement (couche assumée), mais l'écran **affirme** « Chaleur : affichée » sans peindre un
quartier — §6.1. Un joueur voit une **belle carte muette** : il sait où est la ville, pas où il est.

Luminance **moyenne** 38,97 → 34,10 (−12,5 %), **médiane** 33,7 → 33,6 : le fond est intact, c'est le
haut de la distribution — les taches chaudes — qui manque. Écarts de tête : **(1)** aucune marque de
présence ; **(2)** liseré à niveau fixe ; **(3)** légende du pied absente.

---

## 3. Écarts

Toutes les mesures passent par le repère propre à chaque image (`mesures/04-reperes-fin.py`, annexe 3).
Aucune comparaison en px bruts.

| # | partie (id) | classe | réf | jeu | delta | script | note |
|---|---|---|---|---|---|---|---|
| 1 | marque de présence du joueur sur ses quartiers | **A / BLOQUANT** | maquette 26/09 : **3 quartiers marqués** — pixels de la famille or dans la bande du nom / du sous-libellé : Marne-Basse **475 / 498**, La Lisière **403 / 518**, Les Friches **0 / 477** ; Marne-Basse passe en outre de `#1a2333` à **`#2b2a2c`** (token `.q.mien .sol`) | **0 quartier marqué** : Marne-Basse **0 / 0**, Les Friches **14 / 19**, La Lisière **64 / 36** — au niveau du bruit de lampes (Le Treillis, qui ne possède rien, en compte **70 / 0**) ; sol de La Lisière `#20273a`, token `verge` nu | 3 → 0 | 24, 07 | casse le but « repérer chez soi ». Témoin = `reference-presence` (ruling user 24/09 : « présence et nombre, sans icône »), **pas** #22. Le dossier assume « valeurs, **nombre et noms de bâtiments** du compte différents de la maquette » : la donnée est donc présumée servie, c'est son **rendu** qui manque |
| 2 | `q.nomq` / `fleuve-t` — niveau du liseré de texte | **B / MAJEUR** | liseré **à la couleur de son token** : `#080d14` (L 12,4) sur les quartiers — niveau mesuré **9,5 à 24** sur 17 des 18 ; `#0f2a3a` (L 37,4) sur le fleuve — mesuré **L 40** | liseré **à niveau à peu près fixe**, L **47,2 à 61,0** sur les 18 quartiers et **L 58–63** sur le fleuve, **quel que soit le fond** | sur les sols de nuit (L 25–38) il passe **au-dessus** du fond : **+14,8 à +27,7**, **18/18, même signe** ; sur le fleuve (L 65) il reste sous le fond mais **+18 à +23** trop clair | 12, 13, 14 | une seule cause, de la classe « **liseré de texte rendu à une valeur moyenne au lieu de la couleur de son token** » (le profil 14 donne une cloche d'environ 7 u centrée sur la ligne de base ; l'objet qui la produit n'est pas lisible depuis l'image). Effet perçu : les noms ne sont plus **gravés dans** la peinture, ils sont **posés sur** un bandeau pâle — flagrant sur les trois libellés tournés à 18°. Contraste encre/entourage **5,41–10,85:1** (plus La Lisière à 2,73:1 sous le halo d'or, et 2 non calculables sous le pied) **→ 4,86–6,01:1** ; le plancher 4,5:1 reste tenu partout. Planches B et H |
| 3 | `q.tour` — carrés peints des 3 quartiers Glass | **B / MAJEUR** | maquette 26/09 : **0 tour visible** (44 px blancs au total sur les 15 rectangles) | **10 tours visibles**, 799 px blancs | **10 tours en trop** (n° 2,4,5,6,7,8,9,10,13,14) ; #22 en montrait les mêmes 10 (728 px) | 16 | le ruling 24/09 les sort de la peinture ; ce sont les objets les plus lumineux de la rive sud et ils tirent l'œil avant les noms |
| 4 | `carte-pied` — légende « Brennar, la nuit — … touchez un quartier » | **B / MAJEUR** | **6,38 %** de pixels clairs dans la bande vb y 495..513 (boîte du bouton exclue) ; encre `#b9ad92` | **0,35 %**, médiane `#8d7b45` : ce sont des **lampes**, pas des glyphes | −94 % | 17 | seul texte qui nomme la ville et enseigne les deux gestes. Le **dégradé** du pied semble partir avec lui — le rythme vertical du jeu remonte de **+5,1** (vb 460–480) et **+2,5** (480–500), ses deux plus fortes remontées — mais cette attribution n'est **pas isolée** : les tours et les lampes de la zone jouent dans la même bande |
| 5 | `q.nomq` — encre des noms de quartier | C / MINEUR | résultante **mesurée** `#cdc4ae` sur Dépôt-Est et Les Entrepôts (`#e0d6bd` @ 90 % sur `#1e2229` : calcul `#cdc4ae`, Δ max canal = 0) | **`#b9ad92` constant sur les 18** (= `var(--creme-2)`) | Δ par canal **19 / 23 / 28** (tolérance 6) | 13, 20 | un token pour un autre ; l'écart ne bouge pas d'un libellé à l'autre |
| 6 | `q.nomq` — hauteur de capitale | C / MINEUR | **4,57 u** (moyenne des 4 libellés **sans accent** : Le Treillis, Orsel, Sarnes, La Colonne) | **4,12 u** | **−9,8 %** (tolérance 5 %) ; largeur du mot **+4,0 %** sur 6 libellés | 20 | plus bas **et** plus large ⇒ famille différente (ARBITRAGE, ligne 11) **plus** un corps d'environ 9 % plus petit. Les libellés accentués sont écartés : l'accent gonfle la bbox d'encre |
| 7 | `fleuve-t` — « LE THRENNY » | C / MINEUR | capitale 5,40 u ; largeur 72,90 u | 4,80 u ; 62,85 u | **−11,1 % / −13,8 %** | 20 | réduction homothétique, pas un effet de chasse |
| 8 | `carte-wrap` — cadrage du viewBox | C / MINEUR | 300×520 « slice » dans 1080 × 1878 px ⇒ **3,612 px/u** ; vb x **0,65..299,38** visible | « slice » dans 1080 × **1920** px ⇒ **3,693 px/u** ; vb x **3,87..296,07** | contenu **+2,23 %** ; **3,22 u rognées à gauche, 3,30 u à droite** (1,07 % / 1,10 % de la largeur) ; en y, les deux montrent le viewBox entier | 04, 22 | **rien n'est coupé** : aucun libellé, aucune tour ne franchit le cadrage. ⚠️ contredit `dossier.md` (« contenu à ×3,6 des deux côtés, rapport 1,00 ») — **corrigé ici**, et c'est pourquoi aucune mesure du rapport n'est faite en px bruts |
| 9 | `bouton-chaleur` — forme (sa **présence** ne se compte pas, cf. dossier) | ARBITRAGE | aucun bouton sur la carte | plaque **178 × 35 px = 48,2 × 9,5 u** (16,1 % de la largeur), fond `#383d4b`, encre `#e8e8e9`, sans-serif, coins arrondis, calée à **7,4 u** du bord gauche et **4,6 u** du bas ; contraste **8,85:1** | — | 18 | ni l'encre (`#e8e8e9` ≠ `--creme #eae0c8`) ni la plaque (`#383d4b` ≠ `--lisere #2a3648`) ne sont des tokens de la charte, et la police est sans-serif : cela se voit sans côte à côte. **Mais aucune maquette ne le dessine** : c'est une question DA, pas un défaut mesurable contre une référence — d'où ARBITRAGE plutôt que B ou C, et hors compte |
| 10 | `mer-t` — « LE PORT » sous le plancher de contraste | ARBITRAGE | encre `#556b74` sur fond `#0d171e` ⇒ **3,23:1** | encre `#536770` sur `#0e171e` ⇒ **3,05:1** | −0,18 | 20 | **la maquette elle-même est sous le plancher 4,5:1** du dossier. Fidélité et plancher se contredisent : arbitrage DA, pas un défaut client |
| 11 | famille de police des textes de carte | ARBITRAGE | Chrome : Georgia → Noto Serif | DejaVu embarqué côté client | chasse +4,0 % à hauteur −9,8 % | 20 | non corrigible côté client ; la **hauteur**, elle, est comptée ligne 6 |
| 12 | nappes de chaleur `warm` (Les Bassins, Hautes-Marches) | ASSUMÉ → ARBITRAGE | `#524e3b` / `#564d3e` (mode du sol) | `#182634` / `#1d2538`, tokens nus | Δ max canal **58 / 57** | 07, 16 | « nappe … de chaleur » est nommée dans la liste des assumés du dossier, et 16 des 18 quartiers sont `h-cold` dans la maquette : une carte toute froide est un état que la maquette autorise. L'observation gênante (« Chaleur : affichée ») est en §6.1 |
| 13 | `q.lueur` et groupe `moi` (halo + punaise + « VOUS ÊTES ICI · ⌂ 4 ») | ASSUMÉ → ARBITRAGE | halo d'or r = 26 u, punaise, texte ; **2206 / 2671** px or dans les bandes du nom et du sous-libellé | **64 / 36** px or (lampes) | — | 24, 16 | nommés dans la liste des assumés (« punaises », « lueur ») **et** remplacés par le ruling 24/09 (« sans icône ») : juger la punaise serait juger contre un témoin périmé. Le sol `q.mien` n'est **pas** compté ici : il appartient à la ligne 1, où la maquette du 26/09 le garde |
| 14 | `ecusson` ×6 (chasse / soupçon / veille) | ASSUMÉ → ARBITRAGE | 254 à 648 px de la famille du bord par écusson | 0 à 198 (résidu = lampes ; **0** pour le cyan du n° 5 et pour le n° 6) | — | 16 | couche d'ÉTAT, listée au dossier. **Rendu proprement** : aucun libellé de repli, aucun trou, aucune ancre vide — le quartier est simplement nu |
| 15 | `pin-esc` — punaise d'évasion des Bassins | ASSUMÉ → ARBITRAGE | **823** px braise | **0** | −100 % | 16 | idem ; rendu proprement |
| 16 | valeurs, nombre et noms de bâtiments du compte | ASSUMÉ | « 24 850 € », « JOUR 26 / Nuit » | « 9 627 820,00 € », « JOUR 50 » | — | 21 | listé au dossier ; vu sur la **seule capture sous chrome** (26/09) |

**Causes communes.** Les lignes 2 et 5 touchent le même objet (`.carte .nomq`) et vont dans le même sens
— une carte dont les noms sont posés *sur* la peinture au lieu d'être gravés *dedans*. Les lignes 1, 12,
13, 14, 15 tiennent toutes à la **couche d'état** ; seule la 1 échappe à la clause assumée, pour la raison
dite en note.

---

## 5. Autres résolutions

Le dossier ne fournit qu'une résolution, **1080×2400**, sur deux captures.

- **`hors-chrome-2026-12-21.png`** — capture de référence de ce rapport. Zone carte `y = 232..2151`
  (1920 px), bandes `#1c1c22` au-dessus et au-dessous. Rien hors cadre, rien qui déborde de son parent,
  rien de coupé sur les bords malgré le rognage de 1,07 % / 1,10 % (script 22).
- **`sous-chrome-2026-09-26.png`** — **la carte y est rigoureusement identique** : 0 écart > 6/255 sur
  513 540 pixels échantillonnés, **Δ max = 0** (script 06). Le même instrument trouve **63,3 %** de pixels
  différents dans le bandeau haut : il discrimine. Aucun écart du §3 n'est propre à une capture.
- **1080×1920 : aucune capture** ⇒ non vérifié (§6.3). Je ne déduis rien de ce que cette résolution
  donnerait : le cadrage y dépend de la hauteur réelle du conteneur de carte, pas de celle de l'écran.

### Le chrome — vu sur la seule capture sous chrome (26/09), antérieure aux changements du client

Chaque ligne est à re-mesurer sur une capture à jour ; aucune n'entre dans le compte A/B/C.

- la carte y commence à **y = 231 px** (origine du repère, script 04) contre **218 px** dans la maquette,
  où `.barre` fait 60 px CSS = 216 px : le bandeau du jeu est donc **un peu plus haut**, mais je ne
  mesure pas sa hauteur propre (la frontière bandeau/carte n'a pas été relevée en pixels) ;
- aile droite : « JOUR 50 » puis **un tiret `—`** là où la maquette porte le moment (« Nuit ») — allure
  de **valeur manquante** ; c'est la ligne que je signalerais en premier ;
- « ARGENT » sans l'interlettrage `.22em` de `.aile .lib` ; l'or de la valeur est juste (`#f2c96a` contre
  `#f2c96b`, Δ 1) mais la valeur est **soulignée d'une barre d'or** absente de la maquette ;
- manomètre : anneau **rouge lumineux** là où la maquette pose un cercle de laiton `#b08d3e` sur fond
  `#06090f` ; mot d'état « Brûlant » en rouge (maquette : « Tiède » en crème) — en partie piloté par la
  donnée, donc non tranché ici ;
- un **filet rouge** traverse tout le bandeau à mi-manomètre et un **losange d'or** est posé sous le
  manomètre : ni l'un ni l'autre n'existent dans `.barre` ;
- un trait gris en crochet traîne au bord gauche, sous le libellé ARGENT (visible sur
  `planche-I-chrome.png`), sans contrepartie dans la maquette ;
- dock « EMPIRE / FAMILLE / FILIÈRE / PLUS » : hors maquette (c'est le shell), non jugé.

---

## 6. Ce que je n'ai pas pu vérifier

| # | ce que l'instrument ne voit pas | la mesure **hors image** qui trancherait |
|---|---|---|
| 1 | **La condition de la clause assumée** : « là où la donnée du compte ne la porte pas ». Les pixels ne disent pas si le back sert la chaleur par quartier, les convictions, le domicile et le nombre de bâtiments. **Observation gênante** : les deux captures portent « **Chaleur : affichée** » en bas à gauche, et la capture sous chrome un manomètre « **Brûlant** », sans qu'un seul quartier soit teinté. Si la donnée de chaleur par quartier **est** servie, l'écart 12 n'est pas un assumé ; si elle ne l'est pas, c'est le **libellé du bouton** qui ment. | La charge utile de la route joueur qui alimente la carte, au SHA de la capture ; ou une capture sur un compte dont on sait qu'il a des quartiers chauds et des quartiers possédés. **C'est ce qui ferait basculer les écarts 1 et 12 entre défaut et ARBITRAGE.** |
| 2 | **Le chrome courant.** Aucune capture avec chrome au code du 21/12 ; celle du 26/09 est antérieure (dossier). | Une capture 1080×2400 **avec chrome** au code courant. |
| 3 | **1080×1920.** Aucune capture ; je ne déduis pas le cadrage qu'on y aurait. | Une capture à cette résolution. |
| 4 | **Les états voisins** : cadre #23 « un quartier touché » et cadre #24 « approcher : chez vous » (fourni comme référence, jamais capturé). Le geste « toucher », le pincement, la fiche ENTRER et les 4 pastilles d'action ne sont jugés par personne. | Une capture après un appui sur un quartier, et une après un pincement. |
| 5 | **La famille de police** ne se lit pas depuis une image. | `fc-match Georgia` sur la machine qui a rendu la maquette, et le nom de l'asset TMP embarqué côté client. |
| 6 | **L'objet qui produit le liseré à niveau fixe** de l'écart 2 : contour de texte mal coloré, plaque, ombre portée claire ? Les pixels donnent la polarité, la largeur (≈ 7 u) et le profil en cloche, pas l'objet. | — (relève du code ; hors mandat du juge) |
| 7 | **L'animation.** La source du cadre #22 ne déclare **ni `@keyframes` ni une seule propriété `animation`** (0 occurrence dans ses 137 459 octets) : rien à arbitrer côté maquette. Si le client anime la carte (dérive, pulsation, pan), une image figée ne le dit pas. | Une seconde capture du jeu à t > 0, comparée à celle-ci. |
| 8 | **Quel ruling vaut aujourd'hui.** Je juge les tours Glass et les marques de présence contre `reference-presence` (26/09, ruling user 24/09), parce que `dossier.md` la donne comme « maquette **ultérieure** ». Je ne peux pas savoir si ce ruling a été renversé depuis. | Le dernier ruling user sur les marques de présence et sur les carrés des quartiers Glass. |
| 9 | **Quel build est devant moi.** Δ max = 0 entre une capture du 26/09 et une annoncée « code courant 21/12 » coupe dans les deux sens : c'est un excellent contrôle d'instrument, mais les écarts 1 et 3 sont **exactement** ce que la maquette du 26/09 a introduit — une carte inchangée depuis le 26/09 n'a jamais eu l'occasion de les prendre. | Le SHA du build qui a produit `hors-chrome-2026-12-21.png`, comparé à celui du 26/09. |
| 10 | **Le contraste du bouton « Chaleur » dans ses autres états** (« masquée », pressé). | Une capture de chaque état. |
| 11 | **Le texte exact que le pied devrait porter.** La légende de la maquette dit « dix-huit quartiers » ; si le compte en sert un autre nombre, le libellé est une question de contenu, pas de pixels. | La clé i18n servie pour la légende de la carte. |

---

## Annexes

### 1. Inventaire de la référence (cadre #22, 1080×2102)

**Échelle.** `viewBox="0 0 300 520"`, `preserveAspectRatio="xMidYMid slice"` dans une fenêtre
1080 × 1878 px (c'est la **hauteur** qui pilote le `slice` : 1878/520 = 3,612 ; 300 × 3,612 = 1083,6
déborde de 1,8 px de chaque côté) ⇒ **3,612 px/unité**, origine `(−2,35 ; 218,17)`. Toutes les bbox sont
en **unités de viewBox** (1 u = 1/300 de la largeur de l'écran = 0,333 %).

| id | catégorie | parent | bbox / ancre (u) | forme | remplissage | bord | effet | texte | relations |
|---|---|---|---|---|---|---|---|---|---|
| `barre` | chrome | écran | y 0..60 CSS (216 px) | bandeau | fond de scène assombri | — | — | ARGENT / CHALEUR / JOUR | hors `carte-wrap` |
| `carte.fond` | fond | svg | 0,0–300,520 | rect | `#0a1119` | — | vignette radiale `#000` 0→.75 à r 70 % | — | sous tout |
| `mer` | fond | svg | y 0..~42 | bande | dégradé `k1-mer` ; lune radiale `#9fc3d0` .22 au centre haut | — | — | — | au-dessus du fond |
| `port` | décor | mer | quais x 45/115/193, w 6, h 28 | rects | `#2a3648` | `#0a1119` .6 | — | — | 3 quais, 2 bateaux, lampes `#f2c96b` |
| `mer-t` | texte | mer | ancre (236,16) | — | `#9fc3d0` op .7 | — | — | « LE PORT », interlettrage .34em | centré ; contraste 3,23:1 |
| `q.*` ×18 | quartier | svg | polygones (voir `geom.py`) | aires courbes | `tidewater #182634` · `spine #1d2538` · `stack #1e2229` · `lattice #1a2333` · `glass #1c2740` · `verge #20273a` · `mien #2b2a2c` | `.bord` `#080d14` w 1,6 | — | — | 9 au nord, 9 au sud |
| `q.rue` | trait | quartier | — | lignes | `#0a1119` w 1,4 ; `av` w 2,4 | — | — | — | creux L=15 sur 1,5 u |
| `q.lum` | ponctuation | quartier | r ≈ 0,5..1 | cercles | or / cyan / orange selon l'archétype, op .85 | — | — | — | 71 à 118 par quartier |
| `q.tour` ×15 | médaillon | quartiers Glass | 4,7..7,0 × 6,6..8,8 | rects | `#2a3a5a` | `#dfe9f5` .5 | `drop-shadow 0 0 2 #dfe9f5aa` | — | **10 visibles ; retirés par la maquette du 26/09** |
| `q.nomq` ×18 | texte | quartier | ancres en annexe 4 | — | `#e0d6bd` op .9 → résultante `#cdc4ae` | **`paint-order:stroke` `#080d14` w 2,4**, liseré −8,5 à −37,7 L | — | capitales **4,57 u**, interlettrage .24em, serif | rotations −10 à +18° |
| `nappe.warm` ×2 | voile | quartier | Les Bassins, Hautes-Marches | aire | `#d9ab4e` op .3, flou | — | — | — | résultantes `#524e3b` / `#564d3e` |
| `fleuve` | masse | svg | y ≈ 220..292 | bande courbe | `k1-eau`, centre `#1c4a5e` | `#0a1119` w 1,5 | — | — | coupe la planche |
| `reflets` | trait | fleuve | — | pointillés 2/9 | `#9fc3d0` op .25 | — | — | — | 1,46 % de pixels clairs |
| `fleuve-t` | texte | fleuve | ancre (150,257) | — | `#bfe0ea` op .85 | stroke `#0f2a3a` w 2 | — | « LE THRENNY » italique, capitale **5,40 u**, largeur **72,90 u** | contraste 8,03:1 |
| `pont` ×2 | connecteur | fleuve | x 92 (y 220→288,6) · x 208 (y 229,8→287,9) | traits | `#3a4a63` w 5 → **19 px** | `ray` `#0a1119` w 1,2, tirets 2/2 | — | — | lampes d'or : 438 px |
| `spine-av` | trait | svg | M0 132 → 300 113 | courbe | `#f2c96b` op .5 w 1,6, flou | — | — | — | pic à vb y 122,0, largeur 1,5 u |
| `parc` ×3 | décor | quartier | (266,118) (143,333) (133,481) | ellipses | `#16321f` | `#0a1119` w 1 | — | — | + arbres `#1f4a2c` |
| `ecusson` ×6 | médaillon | svg | (107,48) (113,101) (41,166) (109,170) (106,376) (172,423) | blasons | `#0e1421` | braise `#e0664a` / or `#d9ab4e` / cyan `#7fd4d9` w 1,4 | halo `drop-shadow 0 0 5` | n° + CHASSE / SOUPÇON / VEILLE | 254 à 648 px colorés chacun |
| `pin-esc` | punaise | Les Bassins | (72,9 ; 56,5) | drapeau | — | `#e0664a` w 1,6 | halo 3 px | — | 823 px braise |
| `moi` | médaillon | La Lisière | (252,3 ; 391,1) | halo r 26 + punaise + œil | `#f2c96b` op .2 / `#f2c96b` | `#6b4a12` w 1 | flou | « VOUS ÊTES ICI · ⌂ 4 » | 2206 / 2671 px or |
| `rose` | repère | svg | (272,110) | étoile 4 branches | `#c9bfa5` op .7 | — | — | « N » | haut-droite |
| `carte-pied` | texte | carte-wrap | bande vb y ≈ 495..513 | bande | dégradé transparent → `#0a0f18ee` | — | — | légende italique `#b9ad92`, 2 lignes | **5,95 %** de pixels clairs |

**Couche globale (référence).** Luminance moyenne **38,97**, médiane **33,7** ; part d'encre
(L > moy + 18) **17,74 %** ; palette quantifiée (pas 24) : `#181830` 20,1 % · `#000018` 16,1 % ·
`#000000` 15,2 % · `#001818` 10,2 % · `#181818` 7,9 % · `#484830` 4,0 %. Grandes frontières : mer/terre
vb y ≈ 42, terre/fleuve ≈ 222, fleuve/terre ≈ 288, terre/pied ≈ 495.

**Maquette ultérieure `reference-presence` (26/09).** Même cadre, mêmes repères. Ses seules différences
avec #22 (script 08, blocs connexes) : Marne-Basse, La Lisière et Les Friches reçoivent la marque de
présence ; les tours Glass sortent de la peinture ; la bande du pied change. Rien d'autre ne bouge.

### 2. Inventaire de la capture (hors-chrome 21/12, 1080×2400)

Échelle propre : **3,693 px/unité**, origine `(−14,28 ; 231,13)`. Zone carte `y = 232..2151`.

Les pièces **mesurées** dans la capture se retrouvent à l'identique : ce sont exactement les 21 lignes du
contrôle positif. Les pièces non mesurées pièce à pièce (lampes des quartiers, bateaux du port, branches
de la rose) sont **vues** présentes et à leur place sur les planches, sans mesure individuelle. Les
différences mesurées sont :

| id | état dans la capture |
|---|---|
| marques de présence (nom or + « N BÂTIMENTS ») | **absentes sur les 18** — ≤ 70 px or par bande, au niveau du bruit de lampes |
| `q.mien` (sol `#2b2a2c`) | **absent** — aucun quartier ne le porte |
| `moi` (halo, punaise, « VOUS ÊTES ICI ») | **absent** — 64 / 36 px or contre 2206 / 2671 |
| `q.nomq` / `fleuve-t` liseré | **à niveau fixe** (L 47–61) au lieu de la couleur du token : +14,8 à +27,7 L au-dessus du sol sur les 18 quartiers, et L 58–63 sur le fleuve |
| `q.nomq` encre | **`#b9ad92`** constant (au lieu de `#cdc4ae`) |
| `q.nomq` corps | capitale **4,12 u** (−9,8 %), chasse +4,0 % |
| `q.tour` | **10 visibles**, 799 px blancs — 10 de plus que la maquette du 26/09 |
| `carte-pied` | **absent**, dégradé compris — 0,90 % de pixels clairs |
| `nappe.warm` ×2 | **absentes** — sols nus `#182634` / `#1d2538` |
| `ecusson` ×6, `pin-esc` | **absents** — 0 px cyan, 0 px braise sur le n° 6, 0 px braise sur la punaise |
| `bouton-chaleur` | **EN TROP** (présence non comptée, cf. dossier) — 48,2 × 9,5 u en bas à gauche, « Chaleur : affichée » |

**Couche globale (jeu).** Luminance moyenne **34,10** (−12,5 %), médiane **33,6** (−0,1) ; part d'encre
**12,81 %** (−4,9 pts) ; palette : `#181830` 28,4 % · `#000018` 16,0 % · `#000000` 13,9 % · `#001818`
13,4 % · `#181818` 8,3 % · `#003048` 3,8 % — **mêmes bacs, même ordre**. Rythme vertical identique à ±0,1
sur **11 des 26 bandes**, et à ±1,7 sur 17 ; les **6 bandes qui bougent de plus de 2,5** sont vb 40–60
(−10,4), 80–100 (−6,7), 360–380 (−6,4), 380–400 (−4,2), 400–420 (−7,4) — nappes, écussons, halo —
et 460–480 (**+5,1**), la seule remontée forte, du côté du pied disparu.

### 3. Correspondance des repères

Repères pris dans la source de la maquette, mesurés par croisement à mi-luminance (sous-pixel).
Le `slice` étant isotrope, l'échelle est posée **une fois** sur deux quais éloignés (vb x = 118 et 196)
et seules les **origines** sont ajustées ensuite.

| image | échelle | origine x | origine y |
|---|---|---|---|
| `reference-*-1080x2102.png` | **3,6120 px/u** | **−2,35 px** | **218,17 px** |
| `captures/*-1080x2400.png` | **3,6926 px/u** | **−14,28 px** | **231,13 px** |

- origine y : extrémités du pont A (vb y 220,0 et 288,6, base de 249 / 254 px) ⇒ deux candidates à
  **0,74 px** (maquette) et **0,57 px** (jeu) l'une de l'autre ⇒ erreur d'échelle < 0,3 % ;
- **contrôle éloigné** : la tour vb (80,5..87,5 ; 449,9..457,0), 227 u sous le pont A, retombe à
  **−0,24 / −0,22 u** (maquette) et **−0,36 / +0,29 u** (jeu) — soit moins de 1,4 px dans les deux cas ;
- contrôle positif d'échelle : largeur du tablier (stroke 5 u) attendue 18,1 / 18,5 px, **mesurée 19 px
  des deux côtés** ;
- contrôle d'alignement affine (script 09) : le centre du pont A tombe à **x = 330,0 px dans les deux
  images** à y = 1100, 1150 et 1200 ;
- rapport d'échelle jeu/maquette = **1,0223** (+2,23 %). `dossier.md` annonçait 1,00 : corrigé ici.

`mesures/capture-alignee.png` est la capture ramenée dans le repère de la référence (affine
k = 1,022315 ; c = −11,878 ; f = 8,102). Les bandes noires d'environ 12 px sur ses côtés sont le rognage
de l'écart 8, pas un défaut de la capture.

### 4. Scripts

Tous dans `mesures/`, PIL seul (pas de numpy). Chacun imprime la taille des images qu'il ouvre.
`geom.py` imprime en plus la taille et le sha256 de la source de la maquette.

| script | ce qu'il mesure | contrôle |
|---|---|---|
| `commun.py` | repères, échantillonnage, contraste WCAG | — |
| `geom.py` | polygones des 18 quartiers (Béziers aplaties depuis `<path class="sol">`), sha256 de la source | — |
| `02-bornes.py` | bornes de la zone carte dans chaque image | — |
| `04-reperes-fin.py` | échelle isotrope + origines | + contrôle éloigné à 227 u, + largeur du tablier |
| `05-verif-reperes-eloignes.py` | repère vérifié sur ORSEL, 177 u au sud | — |
| `06-controle-captures.py` | égalité des deux captures sur la carte | + 0/513 540 · − 63,3 % dans le bandeau |
| `07-sols.py` | mode du sol des 18 quartiers (intérieur érodé à 3 u) | + 12/18 retrouvent le token CSS |
| `08-diff-maquettes.py` | #22 contre la maquette présence, blocs de différence | — |
| `09-diff-jeu.py` | capture alignée contre #22, blocs de différence | + pont A à x = 330,0 des deux côtés |
| `10`, `11`, `21` | planches visuelles (vue d'ensemble, 8 zones, chrome) | — |
| `12`, `13`, `14` | liseré des libellés : profils, niveau, contraste | + 13,47:1 (tokens) · − 1,54:1 |
| `16-couche-etat.py` | présence/absence par comptage de famille de couleur ; parcs, avenue, vignette | — |
| `17`, `18` | pied de carte et son dégradé ; bouton « Chaleur » | + contraste du bouton |
| `19-couche-globale.py` | palette, luminance, densité, rythme | + fleuve et mer |
| `20-typographie.py` | hauteur de capitale, chasse, encre, contraste des textes d'eau | + `#e0d6bd` @ 90 % calculé = mesuré |
| `22-bords-et-traits.py` | rognage latéral, bord de quartier, rue | — |
| `23-fleuve-et-reflets.py` | dégradé du fleuve, reflets, lampes des ponts | — |
| `24-presence-or.py` | marques de présence : or dans la bande du nom et du sous-libellé, 18 × 3 | + familles or/crème discriminées |
| `25-avenue-doree.py` | pic et largeur de l'avenue dorée | — |

**Planches** (à ouvrir pour les écarts 2, 1, 4 et 3) : `planche-01-vue-densemble.png` (maquette | jeu aligné
| diff amplifiée), `planche-A-libelles-sud.png`, `planche-B-place-comptes.png`, `planche-C-la-lisiere.png`,
`planche-D-pied.png`, `planche-E-port.png`, `planche-F-rose.png`, `planche-G-threnny.png`,
`planche-H-verre.png`, `planche-I-chrome.png`, `diff-amplifiee.png`.

#### Sorties collées

Les blocs **04**, **06**, **17**, **18**, **22**, **24** sont la sortie brute des scripts. Les blocs
**07**, **13**, **16**, **20**, **25** sont des **extraits remis en page** (lignes choisies, commentaire
de lecture ajouté entre parenthèses) : relancer le script pour la sortie entière.

```
$ python3 06-controle-captures.py
OUVERT captures/hors-chrome-2026-12-21.png            (1080, 2400)
OUVERT captures/sous-chrome-2026-09-26.png            (1080, 2400)
  pixels compares = 513540 ; ecarts > 6/255 = 0 (0.0000 %) ; delta max = 0
  premier ecart : None
  echantillon : []
  CONTROLE NEGATIF (bandeau y=60..200) : 23922/37800 pixels differents (63.3 %)
```

```
$ python3 04-reperes-fin.py
   -- reference-1080x2102.png
      quai2 (vb x=118) centre=423.87  bords 411.87/435.86
      quai3 (vb x=196) centre=705.60  bords 693.55/717.65
      => echelle isotrope s = 3.6120 px/unite ; origine x = -2.35 px
      pont A colonne x=330 : haut (vb 220,0) y=1012.44 ; bas (vb 288,6) y=1260.96
      origines y candidates : 217.80 (haut) 218.54 (bas) -> retenue 218.17 ; dispersion 0.74 px sur une base de 249 px
      CONTROLE ELOIGNE tour vb(80,5..87,5 ; 449,9..457,0), 227 u sous le pont A :
         bords verticaux mesures y=1842.34..1868.04 -> vb 449.66..456.78 (attendu 449,90..457,00 ; residu -0.24 / -0.22 u)
   -- captures/hors-chrome-2026-12-21.png
      quai2 (vb x=118) centre=421.45  bords 409.34/433.55
      quai3 (vb x=196) centre=709.46  bords 697.31/721.62
      => echelle isotrope s = 3.6926 px/unite ; origine x = -14.28 px
      pont A colonne x=325 : haut (vb 220,0) y=1043.21 ; bas (vb 288,6) y=1297.09
      origines y candidates : 230.85 (haut) 231.42 (bas) -> retenue 231.13 ; dispersion 0.57 px sur une base de 254 px
      CONTROLE ELOIGNE tour vb(80,5..87,5 ; 449,9..457,0), 227 u sous le pont A :
         bords verticaux mesures y=1891.07..1919.69 -> vb 449.54..457.29 (attendu 449,90..457,00 ; residu -0.36 / +0.29 u)
=== REPERES RETENUS ===
  reference-1080x2102.png                       x_px = -2.35 + 3.6120*vbx   y_px = 218.17 + 3.6120*vby
  captures/hors-chrome-2026-12-21.png           x_px = -14.28 + 3.6926*vbx   y_px = 231.13 + 3.6926*vby
  rapport d echelle capture/reference = 1.0223  (+2.23 %)
=== CONTROLE POSITIF : largeur du tablier (stroke-width 5 unites) ===
  reference-1080x2102.png                      attendu 18.1 px ; mesure 19 px (y=1121)
  captures/hors-chrome-2026-12-21.png          attendu 18.5 px ; mesure 19 px (y=1154)
```

```
$ python3 24-presence-or.py
                      bande du NOM (d -6..+2)        bande SOUS-LIBELLE (d +3..+10)
quartier            maq #22 presence      jeu |  maq #22 presence      jeu
LES BASSINS               0        0        0 |        0        0        0
QUAI-NORD                 0        0        0 |        0        0        0
SARNES                    0        0        0 |        0        0        0
LA COLONNE                8        8       57 |       11       11       18
HAUTES-MARCHES           28       28       64 |       11       11       10
VERRIER                   0        1       10 |       21       21       25
SAINT-BRAND               2        2       31 |       29       29       28
LES ENTREPÔTS             0        0        0 |       32       32       32
DÉPÔT-EST                 0        0        1 |        9        9        9
LE TREILLIS              22       22       70 |        0        0        0
MARNE-BASSE               0      475        0 |        0      498        0
LE VERRE                  0        0        0 |        0        0        0
ORSEL                    11       11       67 |       48       48       53
PLACE DES COMPTES         0        0        0 |        0        0        0
LA LISIÈRE             2206      403       64 |     2671      518       36
LA CHANCELLERIE           0        0        0 |        0       38        0
LES FRICHES               0        0       14 |       11      477       19
PONT-GRIS                 0        0       13 |        0        0        0
   (denominateur commun : 3795 points par bande du nom pour LE TREILLIS)
   oro(#f2c96b)=True  oro(#d9ab4e)=True  oro(#b9ad92)=False  oro(#e0d6bd)=False
```

```
$ python3 13-halo-libelles.py          (EXTRAIT : colonne « halo moins sol », en luminance)
LES BASSINS -8.5 / +23.4      QUAI-NORD -19.9 / +15.6       SARNES -13.4 / +25.8
LA COLONNE -17.2 / +21.6      HAUTES-MARCHES -37.7 / +27.7  VERRIER -22.5 / +20.8
SAINT-BRAND -17.4 / +17.3     LES ENTREPÔTS -17.6 / +16.4   DÉPÔT-EST -14.2 / +19.4
LE TREILLIS -18.2 / +15.8     MARNE-BASSE -17.6 / +26.8     LE VERRE -19.5 / +17.8
ORSEL -16.0 / +21.6           PLACE DES COMPTES -22.4/+14.8 LA LISIÈRE +23.2 / +19.3
LA CHANCELLERIE -13.1 / +24.3 LES FRICHES -9.2 / +21.6      PONT-GRIS -14.5 / +23.5
  liseré plus SOMBRE que le sol : maquette 17/18 ; jeu : halo plus CLAIR que le sol 18/18
  sous 4,5:1 — maquette : 1 (LA LISIÈRE) ; jeu : 0 ()
  CONTROLE POSITIF : #e0d6bd sur #080d14 = 13.47:1 (le couple de tokens de la maquette)
  CONTROLE NEGATIF : #e0d6bd sur #b9ad92 = 1.54:1
== LE LISERE SUIT-IL LE FOND, OU EST-IL A NIVEAU FIXE ? ==
  -> niveau du lisere mesure dans le JEU  : 47.2 a 61.0 sur les 18 sols de nuit (L 25 a 38)
  -> niveau du lisere dans la MAQUETTE    :  9.5 a 24 sur 17 des 18 (token #080d14 = L 12.4)
```

```
$ python3 14-profil-plaque.py          (EXTRAIT : « LE THRENNY », coupe perpendiculaire a t=0,
                                        fond = fleuve L=65, token du lisere #0f2a3a = L 37,4)
   maquette  65  65  65  65  65  65  40 179  40 126  40  40  40  53  65  65 ...
   jeu       65  65  65  65  65  65  63  86 194 167  58  40 189  58  65  65 ...
   d        -12 -11 -10  -9  -8  -7  -6  -5  -4  -3  -2  -1   0   1   2   3
   (le lisere de la maquette tombe a L 40 ; celui du jeu reste a L 58-63, au meme niveau
    que sur les quartiers : c'est bien un niveau FIXE, pas une polarite inversee)
```

```
$ python3 16-couche-etat.py            (EXTRAITS)
   ecusson 5 VEILLE   (cyan  ) : maq #22 =   254 | presence =   254 | jeu =     0
   ecusson 6 CHASSE   (braise) : maq #22 =   260 | presence =   260 | jeu =     0
--- PUNAISE pin-esc vb(72.9,56.5) : famille braise, fenetre 20x22 ---
   maq #22 = 823 | presence = 839 | jeu = 0
   TOTAL pixels blancs : maq #22 = 728 | presence = 44 | jeu = 799
   tours VISIBLES (>25 px blancs) : maq #22 = 10 | presence = 0 | jeu = 10
   -> presentes dans #22 et dans le jeu, retirees de la maquette presence : [2, 4, 5, 6, 7, 8, 9, 10, 13, 14]
--- VIGNETTE : assombrissement du bord, mesure sur le FLEUVE (aplat uniforme #1c4a5e) ---
   maq #22    centre L= 65.7 | bord gauche L= 43.3 | bord droit L= 41.4 -> chute 34.1 % / 36.9 %
   jeu 21/12  centre L= 65.7 | bord gauche L= 43.3 | bord droit L= 41.6 -> chute 34.1 % / 36.6 %
```

```
$ python3 20-typographie.py            (EXTRAITS)
   HAUTEUR DE CAPITALE, sur les 4 libelles sans accent (LE TREILLIS, ORSEL, SARNES, LA COLONNE) :
      maquette 4.57 u -> jeu 4.12 u  soit -9.8 %
   LARGEUR DU MOT, sur les 6 libelles (accent sans effet horizontal) : +4.0 %
   LE PORT     maquette #22  encre #556b74 / fond #0d171e -> 3.23:1  <<< SOUS LE PLANCHER
   LE PORT     jeu 21/12     encre #536770 / fond #0e171e -> 3.05:1  <<< SOUS LE PLANCHER
   LE THRENNY  maquette #22  encre #a6c9d4 / fond #102e3f -> 8.03:1  OK
   LE THRENNY  jeu 21/12     encre #a5c9d5 / fond #184154 -> 6.20:1  OK
   #e0d6bd a 90 % sur #1e2229  ->  calcule #cdc4ae
   mesure sur DEPOT-EST*      #cdc4ae  ->  ecart max canal = 0
   mesure sur LES ENTREPOTS*  #cdc4ae  ->  ecart max canal = 0
```

```
$ python3 17-pied-et-bouton.py
--- 1) le texte du pied existe-t-il ? pixels clairs (lum>120) dans la bande vb y=495..513, x=10..290, BOUTON EXCLU ---
   maquette #22    3332 /  52190 pixels clairs (6.38 %)  mediane de l encre #b9ad92
   jeu 21/12        181 /  52190 pixels clairs (0.35 %)  mediane de l encre #8d7b45

$ python3 18-bouton-chaleur.py
  composante la plus grande : 5366 px ; bbox (13,2101)-(190,2135) = 178 x 35 px
  en unites vb : (7.4,506.4)-(55.3,515.6) = 48.2 x 9.5 unites (16.1 % de la largeur de la carte)
  fond = #383d4b ; encre = #e8e8e9 ; contraste = 8.85:1 ; plancher dossier 4,5:1 -> OK
```

```
$ python3 22-bords-et-traits.py
--- 1) bande du viewBox reellement visible (viewBox 0..300 x 0..520) ---
   maquette #22  x :   0.65 .. 299.38   y :  -0.05 .. 519.89
   jeu 21/12     x :   3.87 .. 296.07   y :   0.24 .. 519.92
   -> le jeu retranche 3.22 u a gauche et 3.30 u a droite (1.07 % et 1.10 % de la largeur)
   -> en y, les deux montrent la hauteur entiere du viewBox (0..520) : rien de rogne en haut ni en bas
   libelles dont la demi-largeur estimee franchit le cadrage : AUCUN
   tours des bords : x=287.2..293.3 entiere; ... ; x=20.2..26.3 entiere
```

```
$ python3 25-avenue-doree.py           (EXTRAIT ; la parenthese finale est une lecture, pas une sortie)
   maq #22    pic #a48b54 (L=140) a vb y=122.0 ; fond 18 ; largeur a mi-hauteur 1.5 u
   jeu 21/12  pic #887751 (L=120) a vb y=122.0 ; fond 25 ; largeur a mi-hauteur 1.5 u
   (le niveau absolu differe parce que la maquette pose l avenue SUR la nappe warm de
    Hautes-Marches, absente du jeu : +63 de contraste local cote maquette, +84 cote jeu)
```

```
$ python3 07-sols.py                   (EXTRAIT remis en page)
  LES BASSINS    #524e3b -> #182634   (nappe absente, delta max canal 58)
  HAUTES-MARCHES #564d3e -> #1d2538   (nappe absente, delta max canal 57)
  LA LISIERE     #534a38 -> #20273a   (ni mien, ni lueur, ni presence)
  LA CHANCELLERIE / PONT-GRIS : le mode de la maquette est #b9ad92, c'est-a-dire l'encre
    du carte-pied qui les recouvre — ce n'est PAS une mesure de leur sol
  les 12 autres : mode identique au jeu, delta 0/255 ; LES FRICHES delta 1/255
```
