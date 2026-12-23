# Juge visuel ⊥ — ㉔ L'autonomie (bipeur) — r2-pixel — 2026-12-22

## Verdict : NON APPROUVÉ
0 écart A, 6 écarts B (le mandat du skill dit BLOQUANT/MAJEUR = A/B, MINEUR = C).
A = l'écran ne se lit plus (élément absent ou en trop, texte coupé, geste perdu). B = vu au premier regard par un joueur
(forme, proportion, hiérarchie). C = pixel ou nuance, visible seulement côte à côte.

## Ce qui est jugé
- Jeu : client 491c7235, `Logs/planches-bipeur/` (12 PNG), copiés dans `jeu/`. mtimes 23:23-23:24, postérieurs au commit (23:22:16). sha256 : `mesures/00_sha256.out`.
- Référence : `atelier3d-mafia/ecrans-brennar-6.html`, cadres 25-30 (index 0-based), rendus en 1080×2102 (×3,6) par `mesures/00_rendre_refs.py` dans `ref/`. HEAD (c4612ce) = 9f38a24 au pixel sur les six cadres.
- Contrôle de la référence : `ref-cadre-25` diffère de `../reference-1080x2102.png` seulement sur le texte du HUD (haut) et le bord bas du `.tel` (`ref/controle-25.png`). Le corps du bipeur est identique.
- Non ouverts : rapports et mesures des tours précédents, `Assets/Scripts`.

## Contrôle positif — trouvé ÉGAL (`mesures/05`, `03`)
| grandeur | réf | jeu 2400 |
|---|---|---|
| boîtier (aplat) | 55,60,67 | 55,60,68 |
| fond LCD | 18,31,12 | 18,32,13 |
| BIP (aplat) | 159,212,78 | 159,212,77 |
| fond de carte | 15,28,10 | 13,28,13 |
| encre du titre LCD | 185,232,122 | 185,232,122 |
| encre du corps | 159,212,78 | 159,212,77 |
| bandeau d'alerte | 212,240,138 | 212,240,138 |
| titre « DE LT. KANE » (l × h) | 248×21 | 247×21 |
| mot « PRODUCTION. » (l × h) | 220×22 | 220×22 |
| largeur du cadre noir LCD | x 46-1033 | x 43-1036 (3 px) |
| textes, touches molles, 12 touches, structure des 6 états | identiques, aux données près | |

Contrôle négatif : fond LCD contre BIP = 181/255 d'écart, et cadre 25 contre cadre 30 = 406 417 px différents. L'instrument discrimine.

## 0. L'écran selon la maquette
Un bipeur « BRENNAR · GSM » à LCD vert. On y lit les messages des lieutenants et on répond en tapant un chiffre.
Ordre de lecture : écran LCD (titre et cartes), puis la consigne du bas, puis les touches molles et le clavier.
Identité : LCD vert à capitales sans accents, barres de réseau et batterie, diode BIP allumée, chiffres 1/2 mis en avant, clavier physique.
États : 25 liste, 26 message, 27 même personne, 28 options, 29 réponse, 30 vide.

## 4. Lecture globale
L'objet est reconnu au premier coup d'œil : palette, LCD, clavier, textes et six états sont là, sans rien de coupé.
Quatre choses se voient pourtant :
1. Le LCD est tassé : cartes et options nettement moins hautes, interlignes serrés, grand vide sous le contenu.
2. La consigne « TAPEZ 1 OU 2 » a perdu ses grands chiffres, qui disent le geste.
3. Les barres de réseau pendent à l'envers.
4. Le bandeau d'alerte annonce une autre conséquence que la maquette.

Dans le HUD partagé, un trait barre le montant ; en 1080×1920, une bande grise s'ajoute sous lui.

## 3. Écarts
| # | partie | classe | réf | jeu | script / image |
|---|---|---|---|---|---|
| B1 | Barres de réseau (12 captures sur 12) | B | montantes : une seule base (y=433 au cadre 25, 413 au 26), sommets étagés | **inversées** : sommet commun y=398, bases 408→430 | 03, 06 ; `ref/zoom-entete.png` |
| B2 | Cartes, options, réponse : hauteur et interligne (cadres 25-29, deux résolutions) | B | carte liste 142 px ; options 2 et 3 du cadre 28 143 px ; message du 29 179 px ; boîte REPONSE 132 px | 114 (-20 %) ; 108 (-24 %) ; 154 (-14 %) ; 110 (-17 %). Cadre 26 : message -12 % | 03 (lignes) ; `ref/planche-25..29.png` |
| B3 | « TAPEZ 1 OU 2 » (cadre 26) | B | « 1 » et « 2 » agrandis : h=29 contre lettres 22 (CSS `.saisie b` 12px contre 9px) | même corps que les lettres : h=22 | 03 ; `ref/zoom-saisie.png` |
| B4 | Texte du bandeau (cadre 27) | B | « ! SANS REPONSE, 1 S APPLIQUERA SEULE » | « ! SANS REPONSE, CE MESSAGE EXPIRE » : conséquence opposée. **À renvoyer au juge-données** : si le serveur fait bien expirer, c'est la maquette qu'il faut corriger | planche-27 |
| B5 | Raccord HUD / boîtier, **1080×1920 seul** (6 captures sur 6) — chrome partagé | B | HUD puis séparateur puis boîtier | HUD arrêté à y=192, **bande grise de 40 px** (y 192-232), barre noire 232-246, boîtier. La jauge chevauche la bande | 04, 06 ; `ref/zoom-hud1920.png` |
| B6 | « ARGENT » / « 10 000 € » — chrome partagé | B | rien entre le libellé et le montant | **trait gris à boucle** par-dessus (vu sur les planches ; zoom sur cadre 25). Peut être une animation figée à cet endroit | 06 ; `ref/zoom-argent.png` |
| C1 | Diode BIP (25, 27) | C | halo vert et coins arrondis | aplat rectangulaire sans halo | zoom-entete |
| C2 | Carte sélectionnée (27) | C | lueur autour de la carte | bord clair seul | zoom-batterie-carte |
| C3 | Touches molles, OK, clavier | C | ombre portée sous les touches | à plat (liseré seul). Touche 1 plus sombre (dmax 9) | zoom-softkeys, 05 |
| C4 | Largeur des colonnes du clavier | C (limite B) | 285 / 284 / 285 | 273 / **308** / 273 : colonne centrale 13 % plus large | 04 |
| C5 | Pastilles « SA MARGE » (26) | C | ~49 px de haut, ~100 de large | ~42 et ~78 | zoom-marge (estimé) |
| C6 | « TAPEZ … OU » | C | graisse normale | gras, chasse plus courte | zoom-saisie |
| C14 | Position du filet sous le titre (25, 27) | C | y=456 avec diode BIP, 436 sans | 434 dans les deux cas | 03 |
| C15 | Retour à la ligne de l'option 1 (28) | C | « LUI RENDRE SA / MARGE », 2 lignes | 1 ligne | planche-28 |
| C7 | Espace avant la ligne « 0 RETOUR » (28) | C | ~29 px | ~19 px, comme les autres rangées | 03 |
| C8 | État vide (30) : retour à la ligne | C | « … AGISSENT / DANS LEUR MARGE » | « … DANS LEUR / MARGE » (mot orphelin) | planche-30 |
| C9 | Enveloppe des cartes | C | glyphe ✉ petit | enveloppe dessinée plus grande | planche-25 |
| C10 | « ▲▼ » et « BRENNAR · GSM » | C | flèches accolées, point serré | flèches écartées, espaces autour du point | planches |
| C11 | Pointillé du pied de LCD | C | tirets courts | tirets ~2× plus longs | planche-25 |
| C12 | Coins du LCD et de l'écran | C | arrondi net avec ombre | pixels verts hors de l'arrondi en haut à gauche, pas d'ombre | zoom-entete |
| C13 | Séparateur HUD / boîtier (2400) | C | filet clair fin | barre noire de 14 px | 04, zoom-hud2400 |

B2 est probablement une seule cause (interligne et marges internes) : la hauteur de capitale est égale, seuls les espaces diffèrent.

### ASSUMÉ
- « 1/2 » à la place de « Choisir A/B » : ratifié, texte juste à l'écran.
- Valeurs des cadres 25-29 fabriquées par le test (ENVOYE 1 contre 2, « MIS EN ATTENTE. », CYCLES) : non jugées.
- Famille de police et glyphes : arbitrage (rendu différent). Chasse et capitale mesurées sur le LCD : égales.

### Chrome partagé hors table
- Barre d'onglets à médaillons vides : ASSUMÉ, `ARBITRAGES-user-2026-09-07.md` point 15 (« Ronds du dock sans icône »). Absente des cadres.
- HUD différent du cadre (tailles des libellés, filet doré, losange, jauge) : non inventorié, à juger sur l'écran HUD.

## 5. Autres résolutions
- 1080×2400 : tient. Rien de coupé ni hors cadre. Écarts B1, B2, B3, B4, B6.
- 1080×1920 : tient pour le bipeur (LCD raccourci, clavier entier, six états sans chevauchement). Écart propre : B5.

## 6. Non vérifié
- Cadre 27 : la maquette porte le bandeau sous la 1re carte seule, le jeu sous deux cartes. Le nombre peut venir des rapports fabriqués : non classé. Comportement réel à l'expiration (B4) : non vérifiable à l'image.
- Touches molles du cadre 30 : la petite touche gauche sans libellé est conforme à la maquette.
- États pressés, gestes, défilement d'une liste longue, animations : non capturés.
- Cadres 26, 28, 29 : pas de zoom natif sur toute leur surface ; jugés sur planches à 540 px de large et lignes mesurées.
- Palette globale, luminance et densité (mandat §2) : non mesurées, seuls des aplats ponctuels l'ont été.

## Annexes
- Repères : 300 CSS = 1080 px, même largeur que le jeu. Alignement par parties, ancrage sur le haut du LCD (réf y≈330-456, jeu ≈330-434).
- Inventaire commun : HUD, diode BIP, marque, LCD (réseau, titre, batterie, filet, contenu, pied), touches molles (gauche, OK, droite), clavier 4×3 ; en jeu, plus la barre d'onglets.
- Scripts et sorties : `mesures/00` à `06`. Planches réf | 2400 | 1920 : `ref/planche-25..30.png`.
