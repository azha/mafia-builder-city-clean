# Juge visuel ⊥ — ㉔ L'autonomie — r-pixel — 2026-12-22

## Verdict : NON APPROUVÉ — A 5 · B 1 · C 0
L'écran en jeu n'est pas le bipeur de la maquette : il ne reste que le fond de boîtier, avec une boîte sombre générique posée dessus.

## La capture 029 (test en FAIL)
L'`INDEX.md` de la passe ne donne pas de raison. Le log de la tranche t15 montre un seul « écran en défaut » : `l_accueil` (feuille `AccueilHlCard` introuvable). L'autonomie a été capturée normalement (`mesures/fail-029-extrait.log`). **Le FAIL ne dit rien de cet écran et l'image est recevable.**
Autres captures du même écran : aucune dans la passe (recherche `c7|rapport|burner|inbox|message|autonom` dans l'INDEX). Les deux `a01 … tetenonrapports` (109) sont l'Accueil (image 2400 ouverte), pas cet écran.

## Contrôle positif — ce qui est ÉGAL (`mesures/03`, `04`)
Dégradé du boîtier, marge gauche, à six hauteurs (écart maximal par canal) : 2 % → 1 ; 20 % → 2 ; 40 % → 3 ; 60 % → 2 ; 80 % → 2 ; 95 % → 3 /255. Haut du boîtier : (57,62,70) contre (58,62,71). Aplat du bandeau : (11,17,27) contre (12,14,28). Capitale « ARGENT » : 20 contre 19 px. Première ligne du boîtier à x=20 : y=233 contre 240 (0,6 % de la largeur, `mesures/07`).

## 0. L'écran selon la maquette (cadre 30, état vide)
On y vient lire et trancher les messages des lieutenants, sur un bipeur. Ordre de lecture : « AUCUN MESSAGE » au centre de l'écran vert, puis le sous-texte, puis « MESSAGES 0 » et les touches. Identité : écran LCD vert à chasse fixe, marque BRENNAR·GSM, touches OK/OPTIONS, clavier à 12 touches.

## 4. Lecture globale
Non. Le joueur voit une petite carte gris-noir « RAPPORTS D'AUTONOMIE » en haut, avec deux lignes grises minuscules, et plus de la moitié de l'écran vide dessous. Ni téléphone, ni écran vert (56,6 % de pixels à dominante verte sur le corps de la référence, 0,0 % en jeu), ni touches. La luminance moyenne est proche (34,5 contre 36,2) parce que le fond de boîtier est juste ; tout ce qui devait être posé dessus manque.

## 3. Écarts
Cause commune probable à A1-A5 et B1 : l'habillage « bipeur » n'est pas monté dans cet état.

| # | partie | classe | réf (cadre 30) | jeu | delta | script | note |
|---|---|---|---|---|---|---|---|
| A1 | Écran LCD | A | cadre vert 90,2 % x 108,7 % de la largeur, fond (20,35,14), bord sombre, lignes de balayage | feuille (22,22,28) de 46,9 % x 50,0 %, centrée en haut, bords vifs | largeur -48 %, hauteur -54 %, famille de teinte changée | 03, 06 | fond, matière, forme |
| A2 | En-tête d'écran | A | « MESSAGES 0 » vert, centré, barres de signal, batterie, filet | « RAPPORTS D'AUTONOMIE » blanc (238,241,242), sans-serif, aligné à gauche | signal, batterie, filet et compteur absents ; autre titre | 03 | texte remplacé |
| A3 | Message d'état vide | A | « AUCUN MESSAGE » (capitale 31 px) et « VOS LIEUTENANTS AGISSENT / DANS LEUR MARGE » (capitale 19 px), centrés | « Aucun rapport pour l'instant : il en viendra quand vous aurez confié une tâche à un lieutenant. », gris (138,151,156), capitale 9 px | héros absent ; corps -53 % ; texte différent | 03, 04 | lisibilité : environ 0,8 % de la largeur en capitale, malgré un contraste de 5,99:1 |
| A4 | Rangée de commandes | A | touche latérale vide, OK ronde, OPTIONS | absente | - | capture | geste absent |
| A5 | Clavier | A | 12 touches (1-9, *, 0, #), 3 x 4, sur le bas | absent, fond nu | - | 03, capture | geste et identité |
| B1 | Marque | B | « B R E N N A R · G S M » gris, en haut à droite du boîtier | absente | - | capture | identité |

### Assumé
Bandeau et onglets (chrome commun), ronds d'onglets vides, 10 000 € / Jour 1 / Aube / Froid. **Signalé au lot chrome, hors compte** : un trait gris en volute chevauche « ARGENT » et le montant, x 12-100, y 45-98 (`captures/zoom-haut-gauche.png`). Identique au pixel près sur les captures 028 et 030 : chrome commun. Même lot : les colonnes x=0 et x=1079 diffèrent de leur voisine ici comme sur 028 et 030 (`mesures/07`). Aucun écart C propre à cet écran.

### Arbitrage
La police à chasse fixe de la maquette (rendue par substitution sur cette machine) contre la police embarquée : la famille seule relève de l'arbitrage ; les tailles et l'absence d'écran LCD restent des écarts.

## 5. Autres résolutions
1080x2400 seulement. **1080x1920 non jugée** : aucune capture.

## 6. Non vérifié
- États des cadres 25-29 (liste, message ouvert, même personne, OPTIONS, réponse) et geste BIP : aucune capture. Une capture sur un compte avec rapports trancherait.
- La capture monte l'écran en surimpression par le harnais, pas par le chemin joueur. La boîte 600x640 vue par un joueur reste à confirmer par une entrée depuis l'Accueil.
- Animations et appui des touches : image fixe.
- Fraîcheur : les références 25, 26 et 29 du dossier ne diffèrent du rendu neuf que sur les 75 dernières lignes (y 2027-2102). Le rendu neuf y laisse dépasser des fragments de texte hors du téléphone (`captures/bas-ancien-neuf.png`, ancien en haut) : artefact de rendu, pas un changement de maquette. Les références du dossier restent bonnes ; cette bande n'a servi à aucune mesure.

## Annexes
1. Inventaire de la référence : bandeau ; boîtier à dégradé (le liseré latéral (58,67,86) est le cadre du téléphone de l'atelier, présent aussi sur `plus/reference` : non compté) ; marque ; LCD (signal, « MESSAGES 0 », batterie, filet, titre vide, sous-texte sur deux lignes) ; commandes ; 12 touches. Palette du corps : `mesures/06_global.out`.
2. Inventaire de la capture : bandeau (assumé, volute) ; losange or (chrome) ; boîtier à dégradé ; feuille sombre (titre, deux lignes de corps) ; vide ; 4 ronds d'onglets et libellés (assumé) ; colonnes de bord.
3. Repères : les deux images font 1080 de large, échelle 1:1 en largeur ; boîtier de y=233 (réf) et y=240 (jeu) au bas ; grandeurs en % de la largeur.
4. Scripts et sorties : `mesures/01` à `07` (`.py` et `.out`).
