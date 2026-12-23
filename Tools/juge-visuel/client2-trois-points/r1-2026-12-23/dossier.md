# Dossier — trois points jamais vus à l'écran (client Unity, jeu mobile de gestion, vue portrait)

## Ce qui est à juger (et RIEN d'autre)
1. Le retour « ‹ » dessiné sous le bandeau du haut (commun à tous les écrans), vu sur la Famille (`g1_famille`) et sur le quartier (`g0_district`). La Famille n'a plus de « ‹ » à elle.
2. Le panneau « Acheter un local » (`g2_acheter`, et `g2_acheter_bas` = le même, liste défilée jusqu'en bas). Il doit tenir dans le téléphone, et tout doit s'atteindre au doigt par défilement.
3. « Cuire » : sur la fiche d'un labo, la 1ʳᵉ case dit « Cuire » (`g3_fiche_labo`) ; la toucher ouvre le pupitre du labo (`g4_apres_cuire`).

## Bornes
- **Les fonds de ville et de quartier (le décor 3D, ses étiquettes) sont HORS périmètre** : ils vont changer.
- Classes A et B seulement (A/B = ce qu'un joueur perçoit : fond, matière, élément absent ou de trop, texte, geste, lisibilité). Un écart au pixel ou à la nuance est C : consigné, sans suite.
- **Aucune maquette de référence** pour ces trois points : jugement de perception (compréhension, lisibilité, geste, recouvrements, texte coupé). Pas d'inventaire maquette ; les étapes de comparaison deviennent un inventaire de la capture seule.
- Les quatre ronds sans pictogramme du dock sont voulus.
- Hors sujet : le reste du contenu des écrans (cartes de la Famille, contenu du pupitre au-delà de son arrivée et de son geste).

## Captures (`captures/`)
Compte neuf, back local, gestes du joueur, 1080×2400 et 1080×1920. Instrument : test `PlanchesTroisPointsCapturePlayModeTests` ; la capture re-rend le quartier, le test rouvre le panneau / remet le pupitre au premier plan avant le rendu (`journal.tsv`).

## Non fourni
Code, notes d'implémentation, rapports antérieurs.
