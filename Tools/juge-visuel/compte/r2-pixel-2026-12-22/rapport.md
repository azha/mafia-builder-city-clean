# Juge visuel ⊥ — ㉒ Le coffre / ㉓ La vitrine — r2 pixel — 2026-12-22

## Verdict : NON APPROUVÉ (㉒ NON APPROUVÉ · ㉓ NON APPROUVÉ)
㉒ a perdu le geste « FERMER LE COFFRE » et la rangée à interrupteur ; ㉓ a la bonne charpente mais d'autres mots sur presque toutes les cartes.

Images jugées : `mafia-unity-F/Tools/juge-visuel/passe-totale-v3-p2-2026-12-22/` (10, 11, 12, 15 ; 1080x2400 et 1920). Le mandat nommait p1, qui ne contient pas ces écrans.
Commit annoncé bdcc67ad (tête du dépôt F ; le dossier d'images est non suivi, le lien image ↔ commit n'est pas prouvable par les fichiers).
Références : `../r-pixel-2026-12-22/reference/` cadres 95, 98, 99 (atelier `c4612ce`, tête actuelle de la page). Aucun rapport précédent lu (seulement le `dossier.md` de r-pixel, pour l'appariement) ; aucun code Unity lu.

## Contrôle positif (`mesures/mesures.py`, sortie dans `mesures.sortie.txt`)
Écart maximal par canal, sur 255 : rangée adresse 1 · médaillon nom 2 · bandeau LA VITRINE 1 · carte extra 1 · Wexler 5 · case ARGENT 7.
Bandeau LA VITRINE haut de 146 px des deux côtés ; grille 2x2, section « LES EXTRAS », prix 50/80/100/200, solde 50 MARKS, textes des rangées adresse et « ouvre ensuite », cases MARKS/EXTRAS/PALIER, portrait (diamètre 115 px).
Contrôle négatif (carte contre trait or) : 79, l'instrument discrimine.

## 0. L'écran selon la maquette
- ㉒ : savoir qui je suis et ce que j'ai, régler le jeu, fermer la session. Lecture : plaque du nom, quatre cases, rangées, bouton or en pied. Identité : coffre riveté haut et bas, médaillon or, FERMER LE COFFRE.
- ㉓ : acheter des extras en Marks. Lecture : LA VITRINE et solde, cartes, Wexler. Identité : bandeau brun à filet or, cartes prune, comptoir de Wexler.

## 4. Lecture globale
㉓ se reconnaît immédiatement (palette, grille, comptoir). Le discours change : autres noms d'articles, autres refus, rayon Marks « derrière la vitre », réplique de Wexler figée.
㉒ garde la plaque et les cases, mais le pied est vide, les rivets du haut ont disparu et « JOUR — » se lit comme une panne.
Trois écarts de tête : bouton de fermeture absent ; interrupteur d'explication absent ; libellés de la vitrine différents.

## 3. Écarts

| # | écran / partie | classe | maquette | jeu | note |
|---|---|---|---|---|---|
| 1 | ㉒ pied | A | bouton « FERMER LE COFFRE · cette session seulement » | absent (2400 et 1920) | geste perdu ; `preuves/22-pied.png` |
| 2 | ㉒ Le jeu | A | « On vous explique encore » + interrupteur | absent | geste perdu |
| 3 | ㉒ plaque | A | « JOUR 26 · VOTRE COFFRE » | « JOUR — » alors que le bandeau dit JOUR 1 | `preuves/22-plaque-et-cases.png` |
| 4 | ㉒ Le jeu | B | — | rangée « Vos dossiers / pas encore : … » en plus | hors cadre 95 ; arbitrage si voulue |
| 5 | ㉒ langue | B | sous-titre « réglée le jour où vous avez ouvert le compte » | absent, rangée aplatie | |
| 6 | ㉒ plaque | B | rangée de 14 rivets en haut | absente (ceux du bas présents) | |
| 7 | ㉓ titres extras | A | Couleurs de nom · Thème « Nuit au sodium » (2 lignes) · Deuxième dossier · Troisième dossier | Couleurs d'indicatif · Thème : nuit au sodium · Une deuxième partie · Une troisième partie | 1re rangée plus basse de 46 px (titre sur 1 ligne) |
| 8 | ㉓ refus | A | « hors d'atteinte » | « pas assez de Marks » | x3 |
| 9 | ㉓ boutons Marks | A | « PRIX DU MAGASIN », sans mention | « DERRIÈRE LA VITRE » + « Bientôt » | état « magasin indisponible » non dessiné : arbitrage possible |
| 10 | ㉓ Wexler au rayon Marks | A | « Les Marks, c'est dehors qu'on les achète… » (cadre 99) | reste sur « Ce qui est là est à vendre… » | |
| 11 | ㉓ noms et gains des packs | B | « 100 Marks » … « 3 500 Marks » ; « + 100 Marks » | « Liasse de 1 400 Marks » (1400 et 3500 vus) ; « donne 100 Marks » | |
| 12 | ㉓ studio | B | « Soutenir le studio » | « Soutien au studio » | |
| 13 | ㉓ piles de pièces | B | or mat en aplat, tranches ouvertes | dégradé brillant | matière ; `preuves/23-piles-marks.png` |
| 14 | ㉓ bord droit | B | rien | barre de défilement claire | élément en trop |
| 15 | chrome, ARGENT (les deux écrans) | B | rien | glyphe gris parasite « trait à boucle » sur le montant | commun à toutes les images vues ; `preuves/chrome-argent-parasite.png` |
| 16 | ㉓ icône de pièce (prix, solde) | C | anneau intérieur, or vif (217,171,78) | sans anneau, plus sombre | `preuves/23-medaille-prix.png` |
| 17 | ㉓ portrait Wexler | C | silhouette crème (207,196,166) | or kaki (179,153,104) | forme et taille conformes : portrait accepté, teinte à noter |
| 18 | ㉓ comptoir | C | interligne 43 px, panneau ~272 px | 36 px, ~252 px | italique aussi plus penchée |
| 19 | ㉓ pilules de prix | C | 148x60 (estimé sur planche) | 141x57 (estimé) | |
| 20 | ㉒ rangées et cases | C | rangée 127 px, case 81 px | 118 px, 87 px | |
| 21 | ㉒ « verrouillé » | C | (152,121,121) | (152,121,135) | |
| 22 | ㉒ case ARGENT | C | (47,38,23) | (54,42,23) | |

Assumés : valeurs de compte (Anker le Valet, 10 000 €, Français, Jour 1, Froid). Aucun libellé `profil.bloc.*` anglais vu.
Chrome commun non jugé ici (filet or et losange sous la jauge, barre d'onglets aux ronds vides).

## Hors maquette : coffre fermé (15-*)
Aucun cadre de cet état dans `ecrans-brennar-6.html` (recherche « rouvrir », « coffre est ferm ») : fidélité **non jugée**.
Défaut de lisibilité constaté quand même (A) : le titre « Le coffre est fermé. » passe sous le bandeau et la jauge, gris sombre sur noir (luminance max ~34), illisible aux deux résolutions (`preuves/coffre-ferme-titre-masque.png`). L'INDEX dit « rendu sans gardes de chrome » : à confirmer par le chemin joueur que le bandeau reste affiché dans cet état.

## 5. Autres résolutions
- ㉒ 1920 : mêmes écarts, rien de coupé.
- ㉓ 1920 : deuxième rangée coupée par le comptoir à l'ouverture (défilement normal, fondu) ; rien hors cadre.

## 6. Non vérifié
- Cadres 96, 97 (états avec lots back) et 100 (zéro Mark) : états absents des images.
- ㉓ cartes 100 et 600 Marks entières (titres, badge +20 % en entier) : seules des parties sont visibles.
- ㉓ bas de la carte studio sur la maquette et fin de liste : non dessinés dans les cadres lus.
- Cause de l'absence du bouton (#1) : la capture 15 montre qu'un état fermé existe, mais aucune image ne montre comment on y arrive. Un parcours joueur trancherait.
- Gestes, appui, animations, défilement.

## Annexes
Repères : 1080 px de large des deux côtés (300 CSS, x3,6) ; y non comparables en absolu (2102 / 2400 / 1920), alignement par parties.
Instruments : `mesures/mesures.py` ; planches dans `preuves/`.
