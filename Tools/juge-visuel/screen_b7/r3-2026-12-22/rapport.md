# Juge visuel ⊥ — ㊴ Le dossier (`screen_b7`) — r3 — 2026-12-23

Juge à contexte vierge. N'ont été ouverts : ni `Assets/Scripts`, ni les notes d'implémentation,
ni aucun dossier `r*` de cet écran, ni `corps-reels/`, ni l'historique git. Aucun Unity lancé.

- **Référence** : `ecrans-brennar-6.html` cadres **131** (nominal), 132, **133**, 134, **135**,
  136, **143**. Seuls 131 et 143 étaient livrés en PNG ; **133** et **135** ont été rendus ici
  par `Tools/rendre-tel.py … 3.6` (`mesures/00-rendre-references.py`), sur une COPIE de la page
  — l'arbre de l'atelier n'a pas été écrit.
  *SHA de l'atelier : non lu.* Trois valeurs circulent dans les documents du dossier (entête
  d'`INDEX.md` : `ec4c09a` · ligne du 22/12 : re-rendus `@atelier c4612ce` · `mandat.md` :
  `9f38a24`) ; git est hors périmètre, je ne tranche pas. **Ce que je peux affirmer**, et c'est
  le contrôle qui porte tout le rapport : le cadre **131 re-rendu depuis l'HTML du disque est
  identique à 0,000 %** à `screen_b7/reference-1080x2102.png` livrée (`00.txt`).
- **Captures** : `recapture-2026-12-23/E12_Dossier_{Vide,Pistes,Acteurs}_1080x{2400,1920}.png`
  (pile de dev `@45d6a40b`, compte neuf, **corps fabriqués**, cf. `recapture-2026-12-23/INDEX.md`).
  Les **six** ont été ouvertes et mesurées. Le **2400** fait foi ; le 1920 est jugé en §5.
- **Hors périmètre** (autre session) : bandeau HUD et dock.
- **Cadres 150/151 « PROPOSÉ »** : **jamais utilisés comme référence**, aucune mesure faite
  contre eux. Un seul usage, déclaré : un `grep` de chaînes sur leur source, pour dire quels
  écarts l'atelier a **déjà proposés** (§3, dernière colonne). C'est une information de
  ratification pour l'orchestrateur, pas un jugement de fidélité.
- **Classes A/B/C** : je n'ai trouvé **aucune définition qui sépare A de B** (ni dans
  `.claude/skills/juge-visuel/`, ni dans le socle lisible d'ici). Je m'en tiens donc à la seule
  règle écrite — *« A/B = ce qu'un joueur perçoit (fond, matière, élément absent, texte, geste,
  lisibilité) ; C = pixel ou nuance »* — et je note **A/B** en un seul seau. La gravité
  (MAJEUR / MINEUR) est donnée en plus, décidée au §4.

---

## Verdict : **NON APPROUVÉ**

**8 écarts de classe A/B** hors de la liste ASSUMÉE, dont **3 MAJEURS** : le panneau de thèse ne
répond plus à son propre chapeau, le compteur « 01 PARTIS » a disparu de l'état Acteurs, et la
3ᵉ fenêtre de compteurs est devenue un bouton d'or au milieu de deux fenêtres cyan. **2 écarts
de classe C.** Les **3 écarts ASSUMÉS sont rendus proprement**, celui de la 3ᵉ colonne compris
— ma première lecture le disait « en trou », la mesure l'a démenti et je le retire.

Tout le reste — géométrie, jetons de couleur, crans, translucidité, dégradés, type, rythme à
2400 — tombe dans la tolérance, le plus souvent au pixel.

---

## Contrôle positif — ce que l'instrument trouve ÉGAL

Unité : `u` = largeur extérieure du liseré d'or `.cerne` (réf **1038 px**, captures **1044 px**,
+0,58 % : le seul facteur d'échelle). Toute longueur est ramenée en **px à l'échelle de la
référence** (« px-réf »).

| # | grandeur | référence | jeu (2400) | delta | sortie |
|---|---|---|---|---|---|
| 1 | cadre 131 re-rendu vs référence livrée | — | — | **0,000 %** | `00.txt` |
| 2 | marge haute de l'enseigne (13 CSS), sur les **9** images | 22,2 ‰ | 22,0 ‰ | −0,1 px-réf | `01.txt` |
| 3 | les 8 bords verticaux des 3 colonnes `.pi` | 58,8 / 338,2 / 358,4 / 638,7 / 659,0 / 938,3 ‰ | 57,5 / 338,1 / 358,2 / 637,9 / 659,0 / 938,7 ‰ | **≤ 1,3 ‰ = ≤ 1,4 px-réf** | `01.txt` |
| 4 | bords des fenêtres `.fen` 1 et 2 | 27,9 / 325,6 / 349,7 / 647,4 ‰ | 26,8 / 325,7 / 349,6 / 647,5 ‰ | ≤ 1,1 ‰ | `01.txt` |
| 5 | les **4** crans × **3** colonnes : hauteurs et écarts | 21 / 21 / 22 / 22 px · 9 / 8 / 8 px | 21 / 21 / 22 / 22 px · 9 / 8 / 8 px | **identiques** | `02.txt` |
| 6 | couleur des crans | #2a3648 · #ff9e3d · #7db36a | (42,53,73) · (255,158,61) · (125,179,106) | Δmax **1 / 0 / 0** | `02.txt` |
| 7 | sens de remplissage (`column-reverse`, allumés en **bas**) | col2 : 1 éteint + 3 orange · col3 : 3 éteints + 1 vert | **cran par cran, à l'identique** | — | `02.txt` |
| 8 | aplats `.pi` #111823, `.elast` #0d0f10, `.fen` #0a0e16, `.pann` #111823 | (17,24,35) (13,15,16) (9,14,22) (17,24,35) | (13,22,34) (13,13,13) (13,13,22) (13,22,34) | Δmax **≤ 4/255** | `02.txt` |
| 9 | gras d'état des colonnes 2 et 3 | #ff9e3d · #7db36a | (255,158,61) · (125,179,106) | **Δ 0 / 0** | `02.txt` |
| 10 | chiffres des fenêtres 1 et 2, et les 3 libellés | #7fd4d9 · #8a979c | (127,212,217) · (138,151,156) | **Δ 0** | `02.txt` |
| 11 | encre du titre « Le dossier » | 48,0 px-réf, #f2c96b, 11,83:1 | 47,7 px-réf, Δ1, 11,92:1 | **−0,6 %** | `03.txt` |
| 12 | encre du chiffre d'une fenêtre | 41,0 px-réf | 40,8 px-réf | −0,5 % | `03.txt` |
| 13 | les **5 bandes** du `.pann`, une à une | 18,0 / 48,0 / 48,0 / 24,0 / 24,0 px-réf | 18,9 / 48,7 / 47,7 / 23,9 / 23,9 | **≤ +4,9 %** | `03.txt` |
| 14 | gouttières de 9 CSS (fen→elast, elast→pann, pann→CTA), à 2400 | 33 px-réf | 36 / 36 / 35 px | ≤ +3 px-réf | `06.txt` |
| 15 | les 3 lignes d'acteur pleines : hauteur, écart, nom | 101,2 ‰ · 12,5 ‰ · #eae0c8 | 101,5–102,5 ‰ · 13,4 ‰ · (234,224,200) | ≤ 1,3 ‰ · **Δ 0** | `01.txt` `04.txt` |
| 16 | **`.ac.parti`, opacity .45 — pixel RÉSULTANT** fond / nom | (14,19,24) / (113,109,99) | (13,15,19) / (114,109,97) | **Δmax 3 / 2** vs prédiction sRGB | `04.txt` |
| 17 | **profil du fond de `.dos6`** (2 dégradés radiaux rgba + 1 linéaire), 12 points | 17,24,35 → 15,19,21 | 15,22,34 → 13,18,21 | **≤ 3/255 par canal, partout** | `07.txt` |
| 18 | profil du halo du chiffre (`text-shadow 0 0 8px #7fd4d999`), 10 points | 16,27,35 → 28,45,54 | 20,30,36 → 28,46,51 | ≤ 4/255 | `07.txt` |
| 19 | état Vide : pavé `.rien`, 3 lignes, et son centrage | 110,0 px-réf, +0,06 % | 109,4 px-réf, **+0,00 %** | −0,6 % | `05.txt` |
| 20 | couche globale de l'état Vide : luminance / densité | 0,0206 / 6,83 % | 0,0208 / 7,44 % | **+1 %** / +0,6 pt | `04.txt` |
| 21 | rien de coupé, **6 captures sur 6** : marge sous la dernière encre de `.elast`, puis sous le pied | — | 211/101 · 54/64 · 276/101 · 91/65 · 370/142 · 180/142 px | toutes **> 0** | `06.txt` |
| 22 | le TYPE ne rétrécit pas à 1920 : encre du titre | — | **48 px à 2400 ET à 1920** (rapport 1,00) | 0 % | `06.txt` |

Les points **16, 17 et 18** méritent d'être dits ensemble : le piège connu du projet — maquette
composée en **sRGB**, client en **linéaire** — **n'a joué nulle part sur cet écran**, et ce n'est
pas l'argument d'un seul cas. Les quatre compositions à alpha de `.dos6` ont été lues sur le
pixel résultant : l'opacité d'élément (.45), les deux dégradés radiaux `rgba` du fond, le
dégradé linéaire, et le halo du `text-shadow`. Le pire écart est de **4/255**. Le modèle sRGB
est en outre validé à part sur la **référence** (prédiction à Δmax 1/255, `04.txt`) : ce n'est
donc pas un cas où encre et fond se confondent et où un modèle faux tomberait juste.

---

## 0. L'écran, tel que la maquette le dit

**But.** Savoir *ce qu'ils ont sur vous* : où en est chacune des pistes que la police peut
suivre, et qui, parmi les gens achetés, parle encore. On n'y agit presque pas — un seul geste,
acheter du renseignement, et il porte sur un **acteur**, jamais sur une piste.

**Ordre de lecture.** (1) L'enseigne **« Le dossier »**, 17 CSS de serif or espacé, seul élément
clair de la moitié haute, soulignée d'un filet d'or de 2 px ; (2) la **rangée de trois fenêtres
cyan**, trois chiffres tabulaires lumineux (`text-shadow` cyan) sur un fond quasi noir ; (3) le
**pavé central** `.elast`, encadré, le plus sombre de l'écran (#0d0f10) : c'est là que vit la
matière — trois colonnes, ou une liste de visages, ou une phrase seule ; (4) le **panneau de
thèse** `.pann`, titre serif 13 CSS ; (5) le **CTA** d'or, en bas.

**Zones.** chrome (hors périmètre) · enseigne · compteurs (3 fenêtres) · pavé élastique (l'état)
· panneau de thèse · pied (CTA + note).

**Traits d'identité** — ce à quoi on reconnaît *cet* écran :
1. **Trois colonnes jamais moyennées**, chacune avec son échelle de 4 crans empilés et remplis
   **par le bas**. La maquette en fait sa thèse écrite (cadre 131) et son témoin (cadre 143 :
   « l'écran les montre **tous** pour qu'aucune valeur servie ne soit sans dessin »).
2. **Le vocabulaire est visible** : sous chaque gras français, la clé servie en petit gris
   (`watched`, `visible`, `quiet`).
3. **Trois fenêtres cyan strictement identiques.** C'est leur uniformité qui fait lire la rangée
   comme un tableau de bord, et non comme une barre d'onglets.
4. **Un seul geste, et il est sur un acteur** : « sur un acteur, pas sur une piste — on n'achète
   pas un dossier ».
5. **Le dernier cran n'est pas un cran, c'est un événement** : rouge/orange (`audited`,
   `glaring`, `subpoenaed`).

---

## 4. Lecture globale — l'écran en jeu se lit-il comme la maquette ?

Oui, et de très près. Le but est immédiat, l'ordre de lecture est **inchangé**, les quatre zones
sont à leur place à moins de 1,4 px-réf, et le trait d'identité n°1 — les trois colonnes et
leurs crans — est rendu **au pixel et au jeton** : mêmes hauteurs de barres, mêmes écarts, mêmes
couleurs, même sens de remplissage, sur les douze barres. La couche globale concorde (sur l'état
vide, le moins dépendant des corps fabriqués : luminance 0,0206 contre 0,0208, densité 6,8 %
contre 7,4 %) et aucune famille de teinte n'a basculé. Le pavé `.rien` de l'état vide est centré
à **0,00 %** près.

Ce qui a bougé pour un joueur, par impact décroissant :

1. **Le panneau de thèse ne tient plus sa promesse.** Le chapeau dit toujours « POURQUOI TROIS
   COLONNES » et le titre toujours « On peut être propre sur deux et pris sur la troisième »,
   mais le corps ne répond plus : la phrase de la maquette — « Les moyenner effacerait la seule
   chose utile : **par où ça fuit** » — a cédé la place à une indication de navigation. Le trait
   d'identité n°1 perd son énoncé, et l'incohérence chapeau/corps se voit **sans la maquette**.
2. **La rangée de compteurs n'est plus homogène** (trait d'identité n°3). La 3ᵉ fenêtre est
   devenue un bouton : liseré d'or #b08d3e là où la maquette met #2a3648, chiffre d'**or**
   #f2c96b là où ses deux voisines sont **cyan** #7fd4d9 (Δ 115/255 sur R), chevron, et la 1ʳᵉ
   fenêtre porte un soulignement d'or de 8 px. Une fenêtre sur trois d'une autre famille de
   couleur se voit au premier regard.
3. **L'état Acteurs ne dit plus combien sont partis.** Ce bouton occupe, dans cet état, la place
   du compteur « 01 PARTIS » du cadre 133 — et y affiche le chiffre de l'autre onglet. Le cadre
   134 fait pourtant de « parti » sa thèse (« une perte définitive »). La ligne reste visible
   dans la liste, en pointillé et translucide ; c'est le **compte** qui manque.

Rien d'autre ne déplace la lecture. Le CTA éteint, les boutons par ligne et la note de pied sont
cohérents entre eux et avec un maillon manquant que la maquette déclare (cadre 136, L3 : « on
achète sans savoir combien ; aucun champ ne le porte ») — mais **aucun cadre ratifié ne les
montre**, et ils restent donc des écarts à arbitrer, pas des acquis.

---

## 3. Écarts

Classe : **A/B** = ce qu'un joueur perçoit · **C** = pixel ou nuance.
Dernière colonne : `150/151` = l'écart porte une chaîne que l'un des deux cadres **PROPOSÉ**
contient déjà (grep de chaînes, sortie en Annexe 5) — information de ratification, pas une mesure.

| # | partie | classe | gravité | référence | jeu | mesure | sortie | déjà proposé ? |
|---|---|---|---|---|---|---|---|---|
| **E1** | `.pann small`, état Pistes | **A/B** | **MAJEUR** | « …le train de vie **sont suivis séparément**. Les moyenner effacerait la seule chose utile : **par où ça fuit**. » | « …le train de vie **ne se mélangent pas**. Pour voir **qui parle**, la fenêtre des acteurs, en haut à droite. » | 2ᵉ phrase remplacée ; les 5 bandes du `.pann` restent aux mêmes hauteurs (≤ +4,9 %) — c'est le **texte** qui change, pas la boîte | `03.txt`, Annexe 1 | **150** (`qui parle`, `en haut à droite`) |
| **E2** | `.fen` n°3, état **Acteurs** | **A/B** | **MAJEUR** | `01` / **PARTIS** (cadre 133) | `01/2` / **PISTES CHAUDES**, en or + chevron | compteur supprimé ; le 3ᵉ chiffre vient de l'autre onglet | lecture directe + `01.txt` | **non** — ni 150 ni 151 ne contiennent « partis » : la proposition le laisse tomber aussi |
| **E3** | `.fen` n°3 (liseré, chiffre, chevron) et soulignement de la `.fen` active — **une seule intention : une fenêtre cliquable** | **A/B** | **MAJEUR** | liseré #2a3648 · chiffre #7fd4d9 · pas de chevron · pas de soulignement | liseré **#b08d3e** (Δmax 0 au jeton) · chiffre **#f2c96b** (Δ 115/255 sur R, 56 sur B) · chevron · soulignement d'or #f2c96b de 8 px sous la `.fen` 1 | 4 mesures concordantes | `02.txt` `03.txt` | **150** (porte un `›`) |
| **E4** | libellé de la `.fen` n°3, état Pistes | **A/B** | MINEUR | « QUI TIENNENT », 1 ligne | « **ACTEURS** QUI TIENNENT », **2 lignes** | la rangée `.fen` passe de 106,9 ‰ à **128,4 ‰** (+22 px-réf) et décale de **+26 px-réf** tout ce qui suit dans `.elast` | `01.txt` | **150** (`qui tiennent`) |
| **E5** | lignes acteurs : bouton `RENSEIGNEMENT` | **A/B** | MINEUR | aucun bouton de ligne (133/134 n'ont **pas de `.pied`**) | 3 boutons éteints, #7a838d sur #0a0e16, **5,03:1** | en trop ; repousse le statut vers la gauche | `04.txt` | **151** (`renseignement`) |
| **E6** | note de pied, état **Acteurs** | **A/B** | MINEUR | absente | « le renseignement s'achète **acteur par acteur** — éteint tant que **le prix n'est pas servi** : on n'achète pas sans savoir combien » | en trop | lecture directe | **151** (`acteur par acteur`) |
| **E7** | CTA + sa note, état Pistes | **A/B** | MINEUR | `.cta6` **allumé** : #f2c96b sur #16191b, **11,22:1** | `.cta6.eteint` : #7a838d sur #111823, **4,73:1** — jetons **exacts** de la classe CSS | variante rendue sans faute, mais **aucun cadre ratifié ne l'emploie** : le cadre 136 (L3) explique le manque, il ne ratifie pas l'extinction | `03.txt` | **non** |
| **E8** | sous-ligne de la colonne 2 | **A/B** | MINEUR | la **clé servie** `visible` (cadre 143 : montrer les 12 clés) | « Ça se remarque » (glose française) | clé remplacée par du texte | `05.txt`, crop | **non** — **conflit de canon** : le cadre 143 montre les clés, la doctrine du dossier interdit « l'enum brut à l'écran ». À trancher hors image |
| **E9** | `.pi i`, titre de colonne | **C** | MINEUR | #8a979c (138,151,156) — **5,93:1** | #7a838d (122,131,141) — **4,73:1** | **Δmax 16/255** ; c'est le gris de la sous-ligne employé pour le titre ; reste ≥ 4,5:1 | `03.txt` | — |
| **E10** | gouttières entre blocs, **1920 seulement, états Pistes et Acteurs** | **C** | MINEUR | 9 CSS = 33 px-réf | **18 px** (contre 36 px à 2400) — rapport **0,50** sur les 5 gouttières des deux états | l'état **Vide garde 35–36 px** (rapport 0,97 / 1,00) ⇒ compression **déclenchée par le contenu**, pas par la résolution ; le type, lui, ne bouge pas (titre 48 px aux deux) | `06.txt` | — |

### Écarts ASSUMÉS — vérifiés « rendus proprement »

| écart assumé | vérification | verdict |
|---|---|---|
| dénominateur `/2` (pistes vivantes) | rendu comme la maquette rend `/3` : petit, gris #8a979c (Δ 0), collé au chiffre | ✅ |
| ligne « Les livres : personne ne regarde par là. Pour l'instant. » sous les colonnes | italique serif #8a979c (Δ 0) sur #0d0f10, **contraste 6,47:1**, encre 25,9 px-réf, non coupée (marge 211 px à 2400, **54 px** à 1920) | ✅ |
| pas de sous-ligne sous la colonne du train de vie | **blanc terminal sous la col3 : 68 px-réf en référence → 69 px-réf en jeu (+1 px)**. L'absence ne creuse donc **aucun trou de plus** que la maquette n'en laisse sous sa propre col3. *Nuance consignée (C, non comptée) :* en référence les colonnes 2 et 3 finissent à la même hauteur ; en jeu la col2 descend 39 px-réf plus bas — la maquette avait déjà un bas en escalier (col1, 33 px-réf), mais pas sur les mêmes colonnes | ✅ |

> **Correction assumée.** Ma première lecture classait ce dernier point « rendu en trou », à
> l'œil. Le blanc terminal, mesuré des deux côtés sur les trois colonnes (`05.txt`), le dément :
> je retire le finding.

---

## 5. Autres résolutions — 1080×1920 (les 3 états ouverts et mesurés)

**Tient.** Rien de coupé, rien hors cadre, rien qui déborde, ordre de lecture identique, et la
note de pied reste au-dessus du liseré bas — marges mesurées sur les **six** captures (§contrôle
positif, point 21) : la plus serrée est **54 px** (fin de la ligne « Les livres » → bas de la
zone utile de `.elast`, Pistes 1920) et **64 px** sous le pied.

**Ce qui change (E10).** Le panneau perd 379 px de haut (1292 contre 1671) et la compression
n'est **pas** uniforme :

| | 2400 | 1920 | rapport |
|---|---|---|---|
| colonnes `.pi` : haut → 1ᵉʳ cran, puis 1ᵉʳ cran → bas | 101 px · 221 px | 101 px · 221 px | **1,00** |
| encre du titre « Le dossier » | 48 px | 48 px | **1,00** |
| gouttières entre blocs, **Pistes et Acteurs** | 36 / 36 / 35 px | 18 / 18 / 18 px | **0,50** |
| gouttières entre blocs, **Vide** | 36 / 35 px | 35 / 35 px | **0,97 / 1,00** |
| boîte du `.pann` (Pistes) · boîte du CTA | 297 px · 97 px | 257 px · 76 px | 0,87 · 0,78 |

Lecture : ce qui dérive de la **largeur** est invariant (colonnes, crans, type) ; ce sont les
**paddings et les gouttières** qui se resserrent, **et seulement quand le contenu ne tient pas**
— l'état Vide, qui a de la place, garde la gouttière de la maquette. Effet perçu : à 1920, les
états pleins sont plus denses que la maquette ne le prescrit (gouttière de 3,45 % de la largeur
à 2400, conforme aux 9 CSS, contre 1,7 % à 1920). Aucun contenu n'en pâtit.

---

## 6. Ce que je n'ai pas pu vérifier

1. **La colonne « — / pas encore sur la table » (4 crans éteints) n'a aucun témoin ratifié.**
   Aucun des cadres 131–136 / 143 ne montre une piste **sans valeur servie** (le 135 vide
   l'écran entier). Je vérifie seulement qu'elle est rendue proprement : tiret centré, sous-ligne
   #7a838d (Δ 0), 4 crans #2a3648 aux cotes exactes de la maquette. ⇒ *Ce qui trancherait* : un
   cadre d'atelier pour l'état « piste non servie ». (La chaîne « pas encore sur la table » est
   présente dans le cadre 150 PROPOSÉ.)
2. **Les cadres 132, 134 et 136 n'ont pas de capture homologue.** Le dernier cran rouge #ff5a4d
   et la classe `.pi.bout` (liseré rouge) ne sont donc **jamais exercés** par les trois captures
   fournies : le **trait d'identité n°5 n'est pas jugeable**. ⇒ *Ce qui trancherait* : une
   capture avec au moins une piste au dernier cran.
3. **La graisse réellement chargée côté client.** `.dos6` nomme explicitement `'DejaVu Sans'` et
   `'DejaVu Serif'`, et `fc-match` sur la machine de rendu donne `DejaVuSans.ttf` /
   `DejaVuSerif.ttf` : la famille est donc **la même des deux côtés** — l'écart de police n'est
   pas un arbitrage ici, et les hauteurs d'encre sont des comparaisons valides (elles tombent à
   ≤ 0,6 %). Mais une graisse substituée à hauteur égale ne se voit pas depuis une image.
   ⇒ *Ce qui trancherait* : la liste des polices embarquées par le client.
4. **Les corps sont fabriqués** : valeurs des compteurs, crans allumés, noms et statuts d'acteurs
   ne sont pas des écarts de rendu et n'ont pas été comparés comme tels. Le seul endroit où j'ai
   dû le trancher est E2 : « 01 PARTIS » manque comme **compteur**, pas comme donnée.
5. **Animation.** `dossier.md` est un gabarit non rempli, et sa ligne « animation : AUCUNE sur un
   nouvel écran (ruling 2026-08-27) » est le ruling **périmé** que `mandat-juge.md` rétracte :
   je n'ai donc classé aucun pixel mobile en écart. La question ne se pose du reste pas côté
   maquette — le bloc de style `.dos6` ne déclare **aucun `@keyframes`** (0 occurrence sur les
   292 de la page). Côté jeu, aucune capture n'a de second tirage : **je ne peux rien dire** de
   ce qui bougerait à l'écran. ⇒ *Ce qui trancherait* : deux captures du même état à T et T+1 s.
6. **Le geste.** Ce qu'ouvre le chevron, ce que fait un bouton `RENSEIGNEMENT` : non jugeable sur
   une image fixe.
7. **La ratification des cadres 150/151** est hors de mon instrument. Je ne les ai ni mesurés, ni
   rendus, ni lus au-delà de leur étiquette et du `grep` déclaré en Annexe 5.
8. **`dossier.md` ne fournit pas l'échelle** (tableau en `<…>`, écarts assumés « à remplir »).
   Les trois nombres ont dû être pris dans `mandat.md` puis **re-vérifiés sur l'image** (§Annexe 3).

---

## Annexes

### 1. Inventaire de la référence — fiches des parties mesurées

Jetons recopiés de la feuille `.dos6` de `ecrans-brennar-6.html` (et re-trouvés dans l'image, `02.txt`) :

| id | catégorie | bbox horizontale (‰ de u) | remplissage | bord | texte |
|---|---|---|---|---|---|
| `cerne` | liseré de panneau | 0 … 1000 | — | 1 px **#b08d3e**, inset 5 CSS | — |
| `enseigne` | plaque | 27,9 … 969,2 | dégradé `rgba(11,17,27,.91)→rgba(13,19,30,.85)` | #2a3648, bas **2 px #b08d3e** | b 17 px/1 DejaVu Serif **#f2c96b** · i 6,4 px **#b9ad92** |
| `fen` ×3 | fenêtre de compteur | 27,9–325,6 / 349,7–647,4 / 671,5–969,2 | **#0a0e16** + `inset 0 0 10px #7fd4d91f` | 1 px **#2a3648** | b 14 px **#7fd4d9** + `text-shadow 0 0 8px #7fd4d999` · span 5,4 px **#8a979c** |
| `elast` | pavé | 27,9 … 969,2 | **#0d0f10** + `inset 0 0 22px #00000099` | 1 px #2a3648 | — |
| `pi` ×3 | colonne de piste | 58,8–338,2 / 358,4–638,7 / 659,0–938,3 | **#111823** | 1 px #2a3648 (#ff5a4d si `.bout`) | i 5,4 px **#8a979c** · b 7,6 px serif (teinte d'état) · `.cle` 5,2 px **#7a838d** |
| `crans u` ×4 | barre | largeur de la colonne − 12 CSS | #2a3648 / teinte d'état | — | — ; `column-reverse`, h 6 CSS, gap 2 CSS |
| `ac` ×4 | ligne d'acteur | 27,9 … 969,2 (dans `.elast`) | **#111823** ; `.parti` **opacity .45** + pointillé | 1 px #2a3648 | b 8 px **#eae0c8** · span 5,6 px #7a838d · `.st` 5,8 px (teinte d'état) |
| `pann` | panneau de thèse | 27,9 … 969,2 | **#111823** + `inset 0 0 18px #00000066` | 1 px #2a3648 | i 5,6 px #8a979c · b 13 px serif **#eae0c8** · small 6,6 px **#b9ad92**, `u` **#f2c96b** |
| `cta6` | bouton | 27,9 … 969,2 | **#16191b** | 1 px **#b08d3e** | 8,5 px **#f2c96b** ; `.eteint` : #111823 / #2a3648 / **#7a838d** |

Textes de référence cités mot à mot — cadre 131 : « la comptabilité, les rejets et le train de
vie sont <u>suivis séparément</u>. Les moyenner effacerait la seule chose utile : <u>par où ça
fuit</u>. » ; cadre 133, compteurs : « 04 acteurs connus · 01 qui ont peur · **01 partis** ».

### 2. Inventaire de la capture — ce qui diffère des fiches ci-dessus

Toutes les fiches de l'Annexe 1 se retrouvent aux mêmes bbox (≤ 1,4 px-réf) et aux mêmes jetons
(≤ 4/255), **sauf** : `fen` n°3 (liseré #b08d3e, chiffre #f2c96b, chevron — E3) · `fen` n°1
(soulignement #f2c96b de 8 px — E3) · `pi i` (#7a838d — E9) · `pi .cle` col2 (texte au lieu de la
clé — E8) et col3 (absente — ASSUMÉ) · `cta6` en variante `.eteint` (E7). **En trop, sans
contrepartie dans la maquette** : ligne « Les livres » (ASSUMÉ) · bouton `RENSEIGNEMENT` par
ligne d'acteur (E5) · note de pied de l'état Acteurs (E6).

**Couche globale**, panneau seul (liseré compris) :

| état | taille | luminance moy. | densité d'encre | 3 premières couleurs |
|---|---|---|---|---|
| RÉF 131 | 1038×1613 | 0,0417 | 12,39 % | (17,24,34) 27 % · (11,14,18) 23 % · (15,21,28) 21 % |
| JEU Pistes | 1044×1671 | 0,0364 | 13,25 % | (13,22,34) 32 % · (13,13,14) 19 % · (13,18,26) 18 % |
| RÉF 133 | 1038×1613 | 0,0242 | 7,68 % | (17,24,35) 32 % · (13,16,18) 20 % · (11,14,17) 14 % |
| JEU Acteurs | 1044×1671 | 0,0282 | 9,82 % | (13,22,34) 35 % · (15,20,27) 20 % · (13,13,14) 20 % |
| RÉF 135 | 1038×1613 | 0,0206 | 6,83 % | (13,15,16) 36 % · (14,20,29) 31 % · (11,13,14) 20 % |
| JEU Vide | 1044×1671 | 0,0208 | 7,44 % | (13,13,13) 49 % · (13,22,34) 20 % · (14,20,28) 17 % |

Mêmes familles dominantes, aucun basculement de palette. Les écarts de Pistes (−13 % de
luminance) et d'Acteurs (+17 %) s'expliquent par les corps : une colonne sans donnée assombrit,
trois boutons en plus densifient. L'état Vide, le moins dépendant des corps, concorde à **+1 %**.

### 3. Correspondance des repères

| | liseré `.cerne` | largeur `u` | hauteur |
|---|---|---|---|
| RÉFÉRENCE (×3,6 de 300 CSS) | x 21..1058, y 458..2070 | **1038 px** | 1613 px |
| CAPTURES 1080×2400 | x 18..1061, y 528..2198 | **1044 px** | 1671 px |
| CAPTURES 1080×1920 | x 18..1061, y 427..1718 | **1044 px** | 1292 px |

Facteur capture ÷ référence **en largeur : 1,0058**. C'est le seul normalisateur légitime, et il
est NORMAL. La hauteur **n'est pas normalisable** : `.elast` est `flex:1` et absorbe la
différence de format (9:17,5 pour la maquette, 9:20 et 9:16 pour les captures) ⇒ toute
comparaison verticale se fait **de frontière à frontière**, jamais en y absolu. Ce que la
normalisation ne couvre pas : les rapports **internes** (E4, E10) restent des écarts réels.
Origine de toutes les mesures : coin haut-gauche du liseré.

### 4. Scripts — `mesures/`, et leur sortie `NN.txt` à côté

Aucun chemin absolu, aucun nom d'utilisateur : la racine vient de l'emplacement du script
(`_outils.py`), et les rendus de cadres vont hors du dépôt (`JUGE_RENDUS`, sinon le dossier
temporaire du système). Chaque script imprime la taille de chaque image qu'il ouvre et termine
par ses contrôles en **PASS / FAIL** ; un FAIL fait sortir le script en erreur.

| fichier | mesure | contrôles | sortie |
|---|---|---|---|
| `_outils.py` | repères, jetons, encre, contraste — pas de mesure propre | — | — |
| `00-rendre-references.py` | rend les cadres 131 (témoin), 133 et 135 | **+** 131 re-rendu = référence (0,000 %) · **−** 143 ≠ 131 (42,618 %) · tailles | `00.txt` |
| `01-reperes-et-rythme.py` | repères et frontières des **9** images, appariement réf/jeu | **+** marge d'enseigne identique partout · **+** largeurs égales · **−** `.fen` de Pistes plus haute que celle de Vide | `01.txt` |
| `02-couleurs-et-crans.py` | 12 crans (h, écart, couleur, ordre), aplats, les 3 `.fen` | **+** jetons CSS retrouvés dans la référence · **−** éteint vs allumé séparés de 213/255 · **+** ordre et cotes des crans identiques | `02.txt` |
| `03-textes-et-contrastes.py` | toutes les bandes d'encre de 5 boîtes, couleurs et contrastes | **+** même nombre de bandes dans l'enseigne · **+** titre à ≤ 5 % · **−** sous-titre < titre · **+** « Les livres » ≥ 4,5:1 | `03.txt` |
| `04-acteurs-et-couche-globale.py` | 4 lignes d'acteur, translucidité .45 **contre prédiction sRGB**, palette/luminance/densité | **+** ligne 3 identique · **−** ligne 4 plus sombre · **+** prédiction sRGB juste sur la référence · **+** luminance de l'état Vide à ≤ 5 % | `04.txt` |
| `05-vide-et-colonnes.py` | pavé `.rien` et centrage ; lignes et **blanc terminal** des 3 colonnes | **+** 3 sous-lignes dans la référence · **−** 2 sur 3 dans la capture | `05.txt` |
| `06-resolutions.py` | gouttières et blocs 1920 vs 2400 par état, coupes sur **6** captures, encre de l'enseigne | **+** largeurs égales · **−** hauteurs distinctes · **+** 6 contrôles « rien de coupé » | `06.txt` |
| `07-profils.py` | profils des dégradés `rgba` du fond, de l'ombre interne de `.fen`, du halo du chiffre | **−** le fond VARIE (c'est un dégradé) · **+** les deux profils se suivent à ≤ 3/255 | `07.txt` |

Aucune image n'est écrite dans ce dossier.

### 5. Recoupement 150/151 — `grep` de chaînes, déclaré

Seul usage fait de ces deux cadres `PROPOSÉ`. Recherche de présence de chaîne dans leur source,
sans rendu, sans mesure, sans comparaison de pixels.

| chaîne | cadre 150 (« les pistes ») | cadre 151 (« les acteurs ») |
|---|---|---|
| `qui parle` | **oui** | **oui** |
| `en haut à droite` | **oui** | non |
| `qui tiennent` | **oui** | non |
| `Les livres` | **oui** | non |
| `pas encore sur la table` | **oui** | non |
| `›` (chevron) | **oui** | non |
| `RENSEIGNEMENT` / `renseignement` | **oui** / non | non / **oui** |
| `acteur par acteur` | non | **oui** |
| `Ça se remarque` | **non** | **non** |
| `partis` / `PARTIS` | **non** | **non** |
| `par où ça fuit` · `suivis séparément` | **non** | **non** |

Lecture, pour l'orchestrateur seul : si l'atelier ratifie 150/151, **E1, E3, E4, E5, E6**
deviennent ASSUMÉS. **E2, E7, E8** ne le deviennent pas — et E2 en particulier : la proposition
ne restitue pas le compte « partis », elle l'abandonne comme le jeu. E9 et E10 sont de classe C
et n'ont rien à voir avec ces cadres.
