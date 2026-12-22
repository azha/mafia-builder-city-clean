# Juge visuel ⊥ — ⑮ « Les inspections » et ⑰ « Le commissariat » — r2 pixel — 2026-12-22

## Verdict : ⑮ NON APPROUVÉ · ⑰ NON APPROUVÉ
⑮ perd des éléments de la maquette (colonne N, heure/jour, ligne PRIX). ⑰ (état vide seul) n'a que des écarts de titre, de fiche et de chrome.

Images : `mafia-unity-F/Tools/juge-visuel/passe-totale-v3-p2-2026-12-22/` 06-* et 07-* (1080×2400 et 1920), compte neuf. Commit `bdcc67ad` : relayé par la commande, non vérifié ici.
Références : `../reference-⑮-1080x2102.png`, `../reference-⑰-1080x2102.png`, et cadre 33 (base 0) de `atelier3d-mafia/ecrans-brennar-6.html`, rendu dans `preuves/maquette-cadre-33.png`. Toutes les images font 1080 px de large (300 CSS = 1080), donc même échelle.
Les maquettes « vide » et « canon » 900×1752 du dossier `police` sont une autre direction artistique (fond nuit, cartouches) ; elles ne servent pas de témoin.

## Contrôle positif — trouvé ÉGAL (mesures/01 et 03)
- Papier (233,230,216) = (233,230,216). Bande verte (207,224,205) = (207,224,205).
- Colonnes DISTRICT / CHARGE / REGIME / ORIGINES : x 80/462/635/828 (réf) contre 76/457/630/824 (jeu), soit 4-5 px (0,5 %).
- Hauteur d'encre des en-têtes de colonnes : 15 contre 14 px.
- Pas d'une rangée vide à 2400 : bande de 57 px des deux côtés.
- 9 bandes zébrées, 18 districts, mêmes noms, même ordre, même pied de page en texte.
- Perforations et pointillés latéraux présents (œil).
- Hauteur de capitale « LE COUP FOURRÉ » : 33 contre 35 px.
- Contrôle de l'instrument : le cadre 32 re-rendu diffère de la référence ⑮ de 2/255 en moyenne.

## 0. L'écran selon la maquette
⑮ : un registre papier listing de la police. On lit le titre et l'heure, puis le tableau (district, N, charge, régime, origines), puis le pied « tout ou rien ». Le signalement (cadre 33) est un tableau de liège avec une fiche punaisée : SUR, PRIX, EFFET, tampon DÉPOSER.
⑰ : un tableau de liège « ce qu'ils savent », avec six fiches et un bandeau de synthèse.
Identité : papier à bandes et perforations ; liège, fiches, punaises ; HUD à médaillon de chaleur.

## 4. Lecture globale
⑮ se reconnaît : papier, bandes, liège, tampon. Mais le registre a perdu sa colonne de compte et son horodatage, les textes sont collés en haut des bandes, et la fiche de signalement est tassée et sans prix.
⑰ au premier jour se lit (titre, liège, une note). Le titre est collé au liseré à 2400 et la note porte un halo noir lourd.

## 3. Écarts — A/B (perçus par un joueur)
| # | écran | classe | partie | réf → jeu | mesure |
|---|---|---|---|---|---|
| 1 | ⑮ | BLOQUANT (A) | colonne « N » | présente, « 0 » sur les rangées vides → absente | 01, preuves/rangees-ref-jeu.png |
| 2 | ⑮ | MAJEUR (A) | en-tête droit « 12H · JOUR n » | présent → absent | œil |
| 3 | ⑮ | BLOQUANT (A) | fiche, ligne « PRIX 50 · annoncé par le serveur — rien n'est débité aujourd'hui » | présente → absente | cadre 33 |
| 4 | ⑮ | MAJEUR (B) | texte des rangées | à 17 px du haut de bande → 5 px (collé au bord), aux deux résolutions | 01 |
| 5 | ⑮ 1920 | MAJEUR (B) | hauteur de rangée | 57 → 42 px (−26 %) | 01 |
| 6 | ⑮ | MAJEUR (B) | fiche de signalement tassée | haut. ~700 → ~381 px (−46 %, PRIX compris) ; tampon DÉPOSER 136 → 79 px (−42 %) | 02 |
| 7 | ⑮ 2400 | MAJEUR (B) | bande de ville au-dessus du registre | papier à y=401 → y=240 (−40 %) | œil sur la réf, 01 |
| 8 | ⑮ ⑰ | MAJEUR (B) | ombre des fiches | ombre portée douce vers le bas → halo noir épais tout autour (au-dessus plus sombre que dessous, inverse de la réf : 89/61 → 59/80) | 02 |
| 9 | ⑰ 2400 | MAJEUR (B) | titre « CE QU'ILS SAVENT » collé au liseré | écart liseré→titre ~53-57 → ~3 px (43 px à 1920) | 01 |
| 10 | ⑮ ⑰ | MAJEUR (B) | trait gris en boucle, par-dessus ARGENT / montant | rien → présent (x 12-75, y 58-75) | preuves/trait-parasite.png |
| 11 | ⑮ ⑰ | MAJEUR (B) | pivot de l'aiguille sur le mot « Froid » | pivot au-dessus du mot → chevauche les lettres | preuves/jauge-pivot-losange.png |
| 12 | ⑮ ⑰ | MAJEUR (B) | filet doré horizontal (y=142) et losange (y=223) | absents → présents | idem |
| 13 | ⑮ ⑰ | MAJEUR (B) | montant du HUD | 218×39 → 142×26 px (−33 %) | 03 |

## 3bis. Écarts — C (pixel / nuance, consignés)
| # | écran | partie | réf → jeu |
|---|---|---|---|
| C1 | ⑮⑰ | interlettrage ARGENT / JOUR / CHALEUR | très espacé → serré |
| C2 | ⑮⑰ | phase (« Nuit » / « Aube ») et anneau de jauge | un peu plus petits (estimé à l'œil) |
| C3 | ⑮ | marge au-dessus du titre du registre | 39 → 19 px |
| C4 | ⑮ | interligne du pied de page | 37 → 27 px |
| C5 | ⑮ | graisse du texte du tableau | plein → plus maigre et grisé (œil) |
| C6 | ⑮ | filet sous « LE COUP FOURRÉ » | présent → absent |
| C7 | ⑮ | fond du tampon DÉPOSER | uni → assombri sur les côtés |
| C8 | ⑮ 1920 | bande de liège de 40 px entre HUD et registre | absente → présente |
| C9 | ⑰ (et sous-titre) | interligne du titre | 62 → 46 px |
| C10 | ⑰ | teinte du liège | (99,74,39) → (110,83,44) |

## Arbitrages (hors verdict)
- Polices : la maquette est rendue en serif substitué, le jeu en DejaVu (titres ~13 % plus larges à capitale égale).
- ⑮ : « Le coup fourré » est un cadre séparé dans la maquette, et il est empilé sous le registre en jeu.
- ⑰ : la note vide « Le commissariat n'a encore rien sur vous… » n'a pas de cadre dans `brennar-6`. L'ancienne maquette vide dit un autre texte (« rien retenu de vous — ni conviction, ni patrouille »).

## Signalé, non classé
- Barre d'onglets : quatre médaillons ronds vides, sans icône. Les cadres ⑮/⑰ ne dessinent pas de barre, donc pas de témoin ; à juger contre la maquette de navigation.
- ⑮ : « SUR Atelier Vesk — La Lisière » contre « un bâtiment de La Lisière » ; la cible préremplie relève du juge-donnees.

## 5. Autres résolutions
- 2400 : écarts 4, 7 et 9. Rien de coupé.
- 1920 : écarts 4 et 5, C8. Rien de coupé ni hors cadre ; la fiche tient au-dessus des onglets.

## 6. Non jugé / non vérifié
- ⑰ peuplé : six fiches, vignettes, tampons, pastilles de patrouille, descente, bandeau « aucun ne dort ».
- ⑮ peuplé : rangées à charge, origines ▓, régime ARRIERE, rangées à deux lignes.
- Retour de bâton (cadre 34), lots (cadre 35), états après le geste DÉPOSER, refus, chargement, erreur.
- Défilement, toucher, animations (images fixes).
- Couleurs et aiguille liées à l'heure ou à la chaleur (Nuit/Tiède contre Aube/Froid).

## Annexes
- Scripts et sorties : `mesures/00-rendre-cadres.py`, `01`, `02`, `03` (chacun imprime les tailles lues).
- Le cadre 31 re-rendu diffère de la référence ⑰ (métriques de police, liseré +4 px) ; la référence ⑰ fournie reste le témoin, l'écart 9 tient dans les deux.
- Inventaire détaillé par fiches : non produit, les tableaux ci-dessus en tiennent lieu.
