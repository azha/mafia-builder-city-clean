# Juge visuel ⊥ — ㊴ Le dossier (`screen_b7`) — r2 — 2026-12-22

Juge à contexte vierge. Aucun rapport r* de cet écran lu, aucun `Assets/Scripts`, aucun historique
git, aucune porte Unity. Référence = celle de l'INDEX : `ecrans-brennar-6.html` cadres **131-136**
(image rendue du **131**) et **143** (image rendue, vocabulaire). Les cadres **150/151 sont
« PROPOSÉ »** : aucune mesure n'est prise contre eux.

Classes : **A = BLOQUANT · B = MAJEUR · C = MINEUR** (ruling user 07/10 : A/B = ce qu'un joueur
perçoit ⇒ corrigé fidèlement ; C = pixel ou nuance ⇒ consigné).

## Verdict : NON APPROUVÉ
L'écran est, en matière et en mesure, la maquette — fond, rythme, crans, tokens de couleur sont
transportés **à l'exact** ; il échoue sur six choses qu'un joueur voit : une collision de la plaque
de titre avec le cadre à 1080×1920, une sous-ligne manquante sous la troisième colonne, un halo de
compteur réduit à un liseré, un ornement du chrome qui croise le montant, une phrase en trop sans
ancrage, et un dénominateur qui ne suit pas le contenu.

**Conditionnel** : ce verdict porte sur les **6 écarts A/B résiduels**. Dix parties de la capture
n'ont **aucun homologue** dans 131-136 (fenêtre dorée, CTA éteint, boutons par ligne…) ; elles sont
listées en **ARBITRAGE**, hors des comptes, parce que les classer A/B ordonnerait leur retrait et
les valider reviendrait à juger contre 150/151, ce que le mandat interdit.

**Comptes : A = 0 · B = 6 · C = 4 · ARBITRAGE = 10 · ASSUMÉ annoncé = 1 (non rendu).**

---

## Contrôle positif — ce que l'instrument trouve ÉGAL

Toutes les grandeurs sont ramenées en **px CSS** (facteur ×3,6, voir annexe 3).

| # | grandeur | référence | capture | script |
|---|---|---|---|---|
| 1 | hauteur du `.dos6` (déclarée `height:462px` en ligne dans la maquette) | 461,7 CSS | — (ancre l'échelle) | 02 |
| 2 | largeur du cerne doré | 1038 px = 288,3 CSS | 1044 px = 290,0 CSS (**0,6 %**) | 02 |
| 3 | couleur du cerne `#b08d3e` | (176,141,62) | (176,141,62) **exact** | 01 |
| 4 | marge trait doré → plaque de titre | 27 px = **7,50 CSS** | 27 px = **7,50 CSS** (2400 ×3, Vide 1920) | 10 |
| 5 | marges latérales de la plaque | 7,22 CSS | 6,94 CSS (Δ 0,28 CSS) | 10 |
| 6 | crans : hauteurs des 4 barres | 21/21/22/22 px | 21/21/22/22 px **identique** | 04 |
| 7 | crans : écarts entre barres | 8/7/7 px | 8/7/7 px **identique** | 04 |
| 8 | cran éteint `#2a3648` | (42,54,72) | (42,53,73) | 04 |
| 9 | cran orange `#ff9e3d` | (255,158,61) | (255,158,61) **exact** | 04 |
| 10 | cran vert `#7db36a` | (125,179,106) | (125,179,106) **exact** | 04 |
| 11 | « Le dossier » hauteur de capitale | 44 px = 12,22 CSS | 45 px = 12,50 CSS (**+2,3 %**) | 05 |
| 12 | « Le dossier » couleur `#f2c96b` | (242,201,107) | (242,201,106) | 05 |
| 13 | sous-titre : hauteur, couleur, **repli sur « PAS »** | 24 px, (185,173,146) | 24 px, (185,173,146) **exact** | 05 |
| 14 | `.fen b` « 01 » : hauteur et couleur `#7fd4d9` | 40 px, (127,212,217) | 40 px, (127,212,217) **exact** | 05/06 |
| 15 | `.fen>span` couleur `#8a979c` | (138,151,156) | (138,151,156) **exact** | 05 |
| 16 | `.pi i` titres des colonnes **2 et 3** | (138,151,156) ; 17 et 14 px | (138,151,156) ; 17 et 14 px **exact** | 05 |
| 17 | `.pi b` « discret » | 21 px, (125,179,106) | 21 px, (125,179,106) **exact** | 05 |
| 18 | `.pann b` (2 lignes serif) | 47 px = 13,06 CSS, (234,224,200) | 47 px = 13,06 CSS, (234,224,200) **exact** | 05 |
| 19 | hauteur du bloc CTA | 23 px | 23 px | 05 |
| 20 | rythme des marges 13 / 9 / 9 / 9 CSS | 13,06 / 9,1 / 9,2 / 10,0 | 13,06 / 9,1 / 9,7 / 10,0 | 02 |
| 21 | couche globale : fond dominant, luminance, densité | (16,21,28) 92,9 % · 32,2 · 19,0 % | (15,21,28) 91,8 % · 30,3 · 18,3 % | 11 |
| 22 | **modèle de mélange** : `.ac.parti` opacité .45 | attendu sRGB (112,108,98) | mesuré **(114,109,97)** | 07 |
| 23 | statuts des acteurs (3 tokens) | (125,179,106)/(255,158,61)/(138,151,156) | **les trois exacts** | 07 |
| 24 | contenu hors du cadre doré | — | **0 px**, 3 états × 2 résolutions | 09 |

**Ligne 22 — à retenir** : la translucidité .45 de la ligne « parti » sort à ±2/255 de la valeur
sRGB attendue. Le piège connu du projet (« Unity compose en linéaire ») **ne joue pas ici** ; la
chaîne de couleur de cet écran est juste, y compris sur une opacité.

---

## 0. L'écran, tel que la maquette le dit (sur la référence SEULE)

**But** — voir *ce que la police a sur vous*, et apprendre que ça ne se moyenne pas.
L'écran existe pour qu'un joueur distingue trois surveillances qui ne communiquent pas.

**Ordre de lecture** — 1) la plaque **« Le dossier »** (serif or 17 px CSS, très interlettré, seule
chose dorée du haut, soulignée d'un filet or de 2 px) ; 2) la **rangée de trois compteurs** cyan
(chiffres de 14 px CSS avec halo, les seuls chiffres de l'écran) ; 3) les **trois colonnes** avec
leurs échelles de crans — c'est le cœur, et c'est là que la couleur parle (or, orange, vert) ;
4) le **panneau d'explication** en serif clair ; 5) le **CTA** or en bas.

**Zones** — chrome haut (argent / manomètre de chaleur / jour) · plaque de titre · rangée de
compteurs · panneau élastique (les colonnes ou la liste d'acteurs, ou le vide) · panneau « pourquoi »
· pied (CTA + note).

**Traits d'identité** — (a) trois colonnes **de même largeur**, jamais fusionnées ; (b) l'échelle de
4 crans empilés **du bas vers le haut**, dont la couleur est l'état ; (c) la palette à trois feux —
or / orange / vert — sur un bleu nuit presque noir (fond dominant à 93 % de l'aire) ; (d) les
compteurs cyan en **halo**, seule lumière froide de l'écran ; (e) un cadre doré continu qui ceinture
tout.

---

## 4. Lecture globale — l'écran en jeu se lit-il comme la maquette ?

Oui, et de près. Le but est intact : trois surveillances séparées, une échelle par piste, une phrase
qui dit pourquoi on ne les moyenne pas. L'ordre de lecture est le même — plaque, compteurs, colonnes,
panneau, pied — et la couche globale le confirme sans ambiguïté : même fond dominant, luminance
moyenne 30,3 contre 32,2, densité d'encre 18,3 % contre 19,0 %, mêmes frontières verticales jusqu'à
48 % de la hauteur. Les trois feux sont au token près. Le trait d'identité (b), l'échelle de crans,
est reproduit au pixel : mêmes hauteurs, mêmes écarts, mêmes couleurs, même empilement par le bas.

Ce qui bouge, dans l'ordre de ce qu'un joueur perd :

**1. À 1080×1920, la plaque de titre colle au cadre doré** (0,28 CSS de jour au lieu de 7,50). Le
premier élément lu perd sa respiration et le cadre cesse d'être un cadre : il devient le bord de la
plaque. L'écart est **sélectif** — l'état Vide, à la même résolution, garde ses 7,50 CSS — donc ce
n'est pas la résolution qui écrase, c'est le contenu plein qui chasse la marge vers le haut.

**2. La troisième colonne est muette sous son libellé.** Les deux autres portent une sous-ligne, elle
non : le bloc de trois perd sa symétrie exactement là où la maquette en fait un trio. Aucune encre
dans la bande (le pixel le plus clair y vaut (42,53,73), c'est-à-dire le bord de la tuile).

**3. Les compteurs ont perdu leur halo.** Entre les deux zéros du compteur du milieu, la référence
monte à 52,6/255 ; la capture reste à 14,0 sur le même fond. Les chiffres sont du bon cyan, mais ce
sont des chiffres posés, plus des chiffres allumés — le trait d'identité (d) s'est aplati.

Viennent ensuite un ornement du chrome qui croise le montant « 10 000 € », une phrase en italique
que rien ne rattache à une colonne, et un dénominateur « /2 » qui ne change pas entre un écran à
trois colonnes et un écran vide. Rien n'est coupé, rien ne sort du cadre, à aucune des deux
résolutions.

---

## 3. Écarts

### A — BLOQUANT
*(aucun)*

### B — MAJEUR

| # | partie (id) | classe | réf | jeu | delta | script | note |
|---|---|---|---|---|---|---|---|
| B1 | `enseigne` ↔ `cerne`, marge haute, **1080×1920** | ÉCART | 27 px = **7,50 CSS** | **1 px = 0,28 CSS** (Pistes, Acteurs) | **−6,5 CSS, −96 %** | `10-marges-1920.py` | Écart **sélectif** : Vide 1920 rend 27 px, et les trois états à 2400 rendent 27 px. Désigne un conteneur dont la marge haute est sacrifiée quand le contenu est plein, pas la résolution. |
| B2 | `pi[3] .cle` (« le train de vie d'un lieutenant ») | **ABSENT EN JEU** | sous-ligne présente sur les 3 colonnes (`watched` / `visible` / `quiet`) | sous-ligne sur col 1 et col 2, **rien** sur col 3 | 1 ligne sur 3 manquante | `03`, `05` | Vérification binaire : bande y=1236..1296, x=715..1000, pixel le plus clair **(42,53,73)** = le bord de la tuile ; colonne 2, même bande : (122,131,141). Aucune encre. |
| B3 | `fen b` — halo cyan des chiffres | ÉCART | **52,6/255** entre les deux zéros (`text-shadow 0 0 8px #7fd4d999`, soit 28,8 px) | **14,0/255** au même point | halo réduit à un liseré de ~4 px | `12-fen-crans-cerne.py` §A bis | Fond local identique (13,7 réf / 14,0 jeu) : l'écart n'est pas un fond, c'est l'étendue de l'effet. Les chiffres eux-mêmes sont au token exact. |
| B4 | chrome haut — ornement gris en trop | **EN TROP** | absent (la réf montre le coin arrondi du téléphone) | volute `#494b4c`, x=13..75, y=57..72 | croise le « 1 » doré, qui commence à y=71 | `08` | **Chrome partagé (AppShell), pas ㊴** : présent à l'identique dans les trois états. Le correctif appartient au propriétaire du chrome. |
| B5 | `elast` — ligne en italique sous les colonnes | **EN TROP** | aucune contrepartie dans le cadre 131 | « Les livres : personne ne regarde par là. Pour l'instant. » | 1 bloc de texte | vue + `09` | Rien à l'écran ne rattache la phrase à l'une des trois colonnes ; « les livres » vise la 1ʳᵉ (« la comptabilité »), mais le lien n'est pas dessiné. |
| B6 | `fen[1] b span` — le dénominateur | ÉCART | `/3` (cadre 131) et `/3` (cadre 135) | **`/2` dans l'état Pistes (3 colonnes affichées) ET `/2` dans l'état Vide (0 colonne affichée)** | constant là où le contenu change | `06` + vues | Le nombre ne suit pas le contenu : l'un des deux états ment. **Les corps sont fabriqués par le test** ⇒ à trancher par le juge données, pas imputé ici. |

### C — MINEUR

| # | partie (id) | classe | réf | jeu | delta | script | note |
|---|---|---|---|---|---|---|---|
| C1 | `.crans u` — rayon d'arrondi | ÉCART | 1ʳᵉ ligne 245 px vs ligne médiane 247 px (retrait 2 px = `border-radius:1px`) | 250 px / 250 px (**retrait 0**) | rayon 1 CSS → 0 | `12` §B | Invisible à cette taille ; consigné parce que mesurable. |
| C2 | `.fen` — hauteur de la rangée de compteurs | ÉCART | 31,67 CSS | **38,33 CSS (Pistes)** ; 32,22 CSS (Vide, Acteurs) | +21 % sur le seul état Pistes | `08` | Cause unique : « ACTEURS QUI TIENNENT » passe sur deux lignes et étire les trois `fen` (flex). Les deux autres états sont à +1,7 %. |
| C3 | `cerne` — fermeture basse | ÉCART | trait doré horizontal bas à y=2076..2078 (rectangle **fermé**) | **aucun trait bas** ; les montants s'éteignent en fondu (y≈2165 → 2250 à 2400 ; 1718 à 1920) | le cadre ne se referme pas | `12` §C, `01` | Le fondu passe sous la barre d'onglets : lecture plausible (le cadre file derrière le chrome), mais la réf ferme. |
| C4 | `.pi .cle` — contraste | ÉCART | `#7a838d` sur `#111823` = **4,64:1** | 4,35 à 4,73:1 selon l'échantillonnage | au ras du plancher | `08` | Le plancher de doctrine pour un petit texte est 4,5:1 ; la maquette elle-même est à 4,64. Consigné, **non imputé**. |

### ASSUMÉ annoncé — **non rendu**

| écart annoncé | ce que les six captures montrent |
|---|---|
| « Rien ne dépasse » là où la maquette dit « discret » | **« Rien ne dépasse » n'apparaît dans aucune des six captures.** La colonne 3 affiche **« discret »** — le mot exact de la maquette — dans son token exact (125,179,106), hauteur de capitale identique (21 px). Ce qui manque, c'est la **sous-ligne** (B2), dont le créneau est vide. L'ASSUMÉ, tel qu'énoncé, n'est pas dans ces images : il ne peut donc pas être « vérifié rendu proprement ». |

### ARBITRAGE — parties sans homologue dans 131-136 (hors comptes)

Chacune échoue l'appariement contre la référence ratifiée, et chacune reprend mot pour mot un libellé
des cadres **150/151 « PROPOSÉ »**. Aucune n'est mesurée contre eux. Elles demandent une ratification
DA, pas un correctif client.

| # | partie | contre 131-136 | ce qui est mesuré (rendu propre ?) |
|---|---|---|---|
| AR1 | 3ᵉ compteur devenu **fenêtre** : bord `#b08d3e` (176,141,61), chiffre **doré** (242,201,106) au lieu du cyan, chevron `›` (x=1009..1016, h≈14 px) / `‹` dans Acteurs | EN TROP | Rendu propre. Dans l'état Vide (00 acteur) la fenêtre s'éteint : bord `#2a3648`, chiffre cyan — cohérent. Écho de 150/151 « la fenêtre des acteurs mène à eux » / « la fenêtre des pistes ramène ». |
| AR2 | soulignement doré sous le 1ᵉʳ compteur, y=903..910 (2,2 CSS) | EN TROP | Rendu propre (indicateur d'onglet actif). |
| AR3 | **CTA éteint** + note « éteint : le prix n'est pas servi » | EN TROP | Le variant `.cta6.eteint` **existe** dans la CSS de la maquette mais n'est employé par **aucun** des cadres 131-136 (0 occurrence) ; il l'est par 150/151 (3 occurrences). Rendu **au token exact** : couleur (122,131,141) = `#7a838d`, bord `#2a3648`, contraste **4,73:1** — lisible. **Trou honnêtement documenté** par la maquette elle-même (cadre 136, L3 « Dire le prix du renseignement — on achète sans savoir combien ; aucun champ ne le porte »). À garder et à saluer. |
| AR4 | boutons **RENSEIGNEMENT** par ligne d'acteur, éteints | EN TROP (133 n'a aucun bouton) | Texte (122,131,141) sur bord `#2a3648`, **5,03:1**. Absent sur la ligne « parti » — vérifié : aucune colonne de bord `#2a3648` entre x=700 et 990 sur cette ligne. Cohérent. |
| AR5 | dans Acteurs, le compteur **« 01 partis »** du cadre 133 est remplacé par la fenêtre de retour | ABSENT EN JEU | Le compte des partis n'est plus affiché ; la **ligne** PARTI, elle, est là (tiretée, opacité .45). Conséquence directe d'AR1. |
| AR6 | sous-lignes **en français** (« pas encore sur la table », « Ça se remarque ») à la place des clés d'énum (`watched`, `visible`, `quiet`) | ÉCART | La doctrine du projet interdit l'énum brut à l'écran : le client est ici **plus juste que la maquette**. Mais la 3ᵉ reste vide → B2. |
| AR7 | colonne 1 : libellé « — », titre atténué `#7a838d` (122,131,141), 4 crans éteints | ÉCART | État « pas de valeur », rendu cohérent. **Les colonnes 2 et 3 rendent `#8a979c` exactement comme la réf** : ce n'est pas un jeton échangé, c'est un état. |
| AR8 | `.pann small` réécrit (« …ne se mélangent pas. Pour voir **qui parle**, la fenêtre des acteurs, en haut à droite. ») | ÉCART de texte | Suit AR1 : la phrase existe pour expliquer la fenêtre. |
| AR9 | `ia.actor.4f21` affiché brut | ÉGAL à la maquette | Le cadre 133 affiche les mêmes identifiants ; le cadre 136 (L2) le documente comme maillon manquant. Trou assumé **par la maquette**. |
| AR10 | contraste de la ligne `.parti` : « PARTI » à **2,04:1** | ÉGAL à la maquette | Reproduit l'opacité `.45` de `.ac.parti` au pixel près : attendu sRGB (123,48,42), mesuré (124,43,39). Le nom « Avocat » sort à 3,72:1 (grand texte, plancher 3:1 — passe). Le manque de contraste est **celui de la maquette** ⇒ arbitrage DA, pas défaut client. |

---

## 5. Autres résolutions

| résolution | état | tient / écarts propres |
|---|---|---|
| 1080×2400 | Vide, Pistes, Acteurs | **Tient.** 13 / 17 / 17 blocs d'encre, 0 px hors du cadre doré, marge haute 27 px partout. |
| 1080×1920 | **Vide** | **Tient.** 13 blocs (identique à 2400), 0 px hors cadre, marge haute **27 px conservée**. |
| 1080×1920 | **Pistes** | **B1** : marge haute à **1 px**. 18 blocs contre 17 à 2400 — différence d'**instrument** (le titre de colonne sur deux lignes se sépare au seuil de regroupement de 10 px), pas de contenu : les deux images portent les mêmes parties, vérifié à l'œil. 0 px hors cadre. |
| 1080×1920 | **Acteurs** | **B1** : marge haute à **1 px**. 17 blocs, identique à 2400. Les 4 lignes d'acteurs et la note de pied sont entières. 0 px hors cadre. |

Rien de coupé, rien hors cadre, rien qui déborde de son parent, à aucune des deux résolutions dans
aucun des trois états. Le reflux garde l'ordre de lecture.

---

## 6. Ce que je n'ai pas pu vérifier

1. **Aucune image de référence rendue pour les cadres 132 à 136.** L'INDEX n'a fait rendre que 131 et
   143. Les états **Acteurs** et **Vide** n'ont donc été comparés qu'aux **tokens de la source
   HTML/CSS**, jamais à des pixels ratifiés : géométrie des lignes d'acteurs, hauteur du bloc vide,
   position du texte centré ne sont **pas** jugés. *Mesure qui trancherait* : rendre 133 et 135 avec
   `rendre-tel.py` (×3,6, index 0-based), comme 131 et 143.
2. **`.pi .cle` — hauteur d'encre 14 px (réf) contre 18 px (jeu) : non comparable.** Les chaînes
   diffèrent (`watched` contre `pas encore sur la table`) et n'ont ni les mêmes ascendantes ni les
   mêmes descendantes. *Mesure qui trancherait* : une capture du même état sémantique, ou la
   hauteur de capitale sur une majuscule commune.
3. **Animation.** Une seule capture par état : je ne peux ni constater ni exclure un mouvement, ni
   dire où tombe une image figée. Je n'ai classé aucun pixel comme écart sur ce motif. *Mesure qui
   trancherait* : un couple T / T+1 s par état. — À noter : le `dossier.md` de cet écran est le
   gabarit **non rempli** (chevrons partout) et porte encore la règle « animation : AUCUNE sur un
   nouvel écran (2026-08-27) », **renversée le soir même** ; c'est le `mandat-juge.md` qui fait foi.
4. **Chasse de « ARGENT » dans la barre haute** : paraît moins interlettrée que dans la référence —
   **estimé à l'œil, non mesuré**, donc non classé. Chrome partagé.
5. **Le dénominateur `/2` (B6)** : les corps sont fabriqués par le test. Je constate la contradiction
   entre deux images ; je ne peux pas dire quel état ment. *Mesure qui trancherait* : la réponse
   `GET /v1/me/forensic` servie à chacune des deux captures — c'est le domaine du juge données.
6. **Police.** La CSS de la maquette demande `DejaVu Sans` / `DejaVu Serif`, que le client embarque
   aussi : je n'ai relevé **aucun** écart de famille, et les hauteurs de capitale concordent à ±1 px.
   Mais je lis une image, pas une police. *Mesure qui trancherait* : `fc-match` sur la machine du
   rendu.
7. **Le fondu bas du cadre (C3)** passe sous la barre d'onglets. Je ne peux pas dire, depuis l'image,
   si le cadre est volontairement ouvert ou s'il est masqué par un parent.

---

## Annexes

### 1. Inventaire de la référence (cadre 131) — fiches

Échelle : 1080 px = 300 px CSS ⇒ **×3,6**. Origine des y : haut du `.dos6` = y=434 (trait doré du
cerne à 452, moins l'`inset:5px`).

| id | catégorie | bbox px | en CSS (depuis le haut du `.dos6`) | remplissage / bord | texte |
|---|---|---|---|---|---|
| `cerne` | cadre | (21,452)-(1058,2078) | inset 5 ; 1 px | bord `#b08d3e` (176,141,62) | — |
| `enseigne` | plaque | y 481..669 | 13,06 → 65,3 ; h 52,2 | bord `#2a3648` ; filet bas or 2 px (7 px image) | `Le dossier` serif or, capitale 44 px ; sous-titre 24 px (185,173,146), replié sur « PAS » |
| `fen[1..3]` | compteurs | y 702..815 | 74,4 → 105,8 ; h **31,67** | fond `#0a0e16`, bord `#2a3648`, halo cyan inset | chiffres 40 px (127,212,217) **avec halo (52,6/255 entre glyphes)** ; libellés 14 px (138,151,156) |
| `elast` | panneau | y 848..1542 | 115,0 → 307,8 ; h 192,8 | fond `#0d0f10`, bord `#2a3648` | — |
| `pi[1..3]` | colonnes | y 877..1232 ; x 84..372 / 396..684 / 708..996 | h 98,6 ; largeurs égales | fond `#111823` (17,24,35), bord `#2a3648` | titres (138,151,156) ; libellés or/orange/vert ; `.cle` 14 px |
| `crans` | échelle | 4 barres | h 21/21/22/22 px ; écarts 8/7/7 | éteint (42,54,72) ; allumés (242,201,107) / (255,158,61) / (125,179,106) | — ; empilement **par le bas** |
| `pann` | panneau | y 1578..1869 | 317,8 → 398,6 ; h 80,8 | fond `#111823`, bord `#2a3648` | titre 47 px (234,224,200) ; corps (185,173,146) + or |
| `cta6` | CTA | y 1902..1995 | 407,8 → 433,6 ; h 25,8 | bord **or**, fond `#16191b` | 23 px (242,201,107) ; **11,22:1** |
| `note6` | texte | y 2020..2041 | — | — | 22 px, or (242,201,107) |

**Couche globale (réf)** — fond dominant (16,21,28) **92,9 %** ; puis (91,95,90) 2,2 %, (42,54,71)
1,9 %, (102,85,50) 1,3 %, (167,147,86) 0,9 %, (249,156,60) 0,8 %. Luminance moyenne **32,2/255**,
densité d'encre **19,0 %**. 31 frontières verticales (annexe script 11).

### 2. Inventaire de la capture (Pistes 1080×2400) — fiches

Origine des y : haut du `.dos6` = y=504 (trait doré à 522 − 18).

| id | bbox px | en CSS | écart vs réf |
|---|---|---|---|
| `cerne` | x 18..1061 ; y 522..~2250 (fondu) | largeur 290,0 | +0,6 % en largeur ; **pas de trait bas** (C3) |
| `enseigne` | y 551..744 | 13,06 → 66,7 ; h 53,6 | +1,4 CSS (+2,7 %) |
| `fen[1..3]` | y 777..914 | 75,8 → 113,9 ; h **38,33** | **+21 %** (C2) ; `fen[1]` souligné d'or (AR2) ; `fen[3]` **doré + chevron** (AR1) ; **halo absent** (B3) |
| `elast` | y 947..1585 | 123,6 → 300,3 ; h 176,7 | −16,1 CSS (contenu plus court) |
| `pi[1..3]` | y 978..1300 ; x 80..372 / 396..686 / 708..1000 | h 89,4 | largeurs égales ✓ ; `pi[1]` en état « — » (AR7) ; **`pi[3]` sans sous-ligne (B2)** |
| `crans` | 4 barres | 21/21/22/22 ; écarts 8/7/7 | **identique** ; largeurs 245/250/245 ; **rayon 0** (C1) |
| *(en trop)* | y ≈1330..1355 | — | ligne en italique « Les livres… » (**B5**) |
| `pann` | y 1621..1918 | 310,3 → 392,8 ; h 82,5 | +1,7 CSS ; texte réécrit (AR8) |
| `cta6` | y 1954..2050 | 402,8 → 429,4 ; h 26,7 | **éteint** (AR3) : (122,131,141), bord `#2a3648`, **4,73:1** |
| `note6` | y 2076..2097 | — | or (242,201,106) ; texte « éteint : le prix n'est pas servi » |
| *(chrome)* | x 13..75 ; y 57..72 | — | volute `#494b4c` en trop, croise le « 1 » (**B4**) |

**Couche globale (capture Pistes)** — fond dominant (15,21,28) **91,8 %** ; (41,51,70) 3,6 %,
(90,94,93) 2,7 %, (250,156,60) 0,9 %, (152,149,99) 0,5 %, (141,111,53) 0,5 %. Luminance moyenne
**30,3/255**, densité d'encre **18,3 %**. 32 frontières. *Contrôle négatif de l'instrument* : l'état
Vide rend une densité de **10,6 %** — l'histogramme discrimine bien.

### 3. Correspondance des repères (échelle, offset)

| | px de l'image | largeur CSS de référence | facteur |
|---|---|---|---|
| RÉFÉRENCE | 1080 | 300 | **×3,600** |
| CAPTURE | 1080 | 300 | **×3,600** |
| | | rapport capture ÷ référence | **1,000** |

Le rapport **horizontal** est de 1,000 : la largeur est la même des deux côtés, toute mesure en x est
donc directement comparable. Le rapport **vertical** ne l'est pas (2102 contre 2400 et 1920) : le
`.dos6` de la maquette est posé à `height:462px` et la mesure le retrouve à **461,7 CSS** (y 434 à
2096 ÷ 3,6) — c'est l'ancre qui valide l'échelle. Toutes les mesures du §3 sont ramenées en px CSS
avant conclusion, et les positions verticales sont exprimées depuis le haut du `.dos6`
(réf y=434 ; captures 2400 y=504 ; captures 1920 y=403).

**Ce que la normalisation NE couvre pas** : les rapports **internes** restent des défauts réels après
normalisation. B1 (7,50 CSS → 0,28 CSS), B3 (52,6 → 14,0 sur le même fond) et C2 (31,67 → 38,33 CSS)
sont de ceux-là.

### 4. Scripts — `mesures/`

| script | ce qu'il mesure | contrôles |
|---|---|---|
| `01-reperes.py` | tailles des 8 images, bbox du cerne, échelle | pos. : les 8 images font 1080 de large · nég. : les hauteurs diffèrent · **note honnête** : le détecteur ne borne pas le cerne des captures, faute de trait bas (c'est C3) |
| `02-structure.py` | bords `#2a3648` : enseigne, fen, elast, pi, pann, cta | pos. **calculé** : largeur du cerne 1038 vs 1044 px → 0,6 % |
| `03-pistes.py` | bbox des colonnes, bandes, lignes d'encre | pos. : fond `.pi` = `#111823` des deux côtés · nég. : le cran allumé se distingue de l'éteint |
| `04-crans.py` | crans : hauteur, écart, largeur, couleur médiane | pos. : cran éteint = (42,54,72) · nég. : cran orange ≠ cran éteint |
| `05-textes.py` | hauteurs de capitale et couleurs (titre, sous-titre, `.pi i` ×3, `.pi b`, `.cle`, `.fen`, `.pann b`, CTA, note) | pos. : `.enseigne b` = `#f2c96b` · nég. : `.pi i` = `#8a979c`, plus froid |
| `06-compteurs.py` | bords, chiffres, or des `fen` dans les 4 images | pos. : `fen1`/`fen2` rendent `#7fd4d9` comme la réf · nég. : le cerne `#b08d3e` en est très loin |
| `07-acteurs.py` | statuts, silhouettes, ligne `.parti`, boutons | pos. : `.ac b` = `#eae0c8` · nég. : la ligne `.parti` sort nettement plus sombre |
| `08-contrastes-et-restes.py` | 13 contrastes WCAG sur l'art réel, ornement du chrome, hauteur des `fen` | pos. : le titre passe 11,9–12,0:1 des deux côtés · nég. : `.parti` tombe à 2,04:1 |
| `09-resolutions.py` | blocs d'encre et dépassement latéral, 3 états × 2 résolutions | pos. : même nombre de blocs 2400/1920 · nég. : les positions absolues diffèrent |
| `10-marges-1920.py` | **B1** — marge cerne → plaque, 7 images | pos. : la référence rend 7,50 CSS · nég. : les deux hauteurs se séparent |
| `11-couche-globale.py` | palette quantifiée, luminance, densité, rythme | pos. : même fond dominant · nég. : Vide 10,6 % vs Pistes 18,3 % de densité |
| `12-fen-crans-cerne.py` | **B3** halo des compteurs · **C1** rayon des crans · **C3** fermeture du cadre | pos. : fond du `fen` comparable au centre · nég. : la réf rend un retrait de rayon non nul |

La sortie de chaque script est collée à côté de lui, sous `mesures/<script>.sortie.txt` (12 fichiers,
tous régénérés d'un coup, code de retour 0 pour les douze). Chaque script imprime la taille des images
qu'il ouvre, et aucune image n'est recopiée dans ce dossier. Les chemins sont dérivés de `__file__`.
Aucun identifiant de compte n'est écrit : les seuls identifiants cités (`ia.actor.4f21`, `9c07`,
`1b44`, `7e90`) sont ceux de la **maquette publique**, cadre 133.
