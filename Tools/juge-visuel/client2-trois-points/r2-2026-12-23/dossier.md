# Dossier — cinq points à l'écran (client Unity, jeu mobile de gestion, vue portrait)

## Ce qui est à juger (et RIEN d'autre)
1. Le retour « ‹ » dessiné sous le bandeau du haut (commun à tous les écrans), vu sur la Famille (`g1_famille`) et sur le quartier (`g0_district`). La Famille n'a plus de « ‹ » à elle.
2. Le panneau « Acheter un local » (`g2_acheter`, et `g2_acheter_bas` = le même, liste défilée jusqu'en bas). Il doit tenir dans le téléphone, et tout doit s'atteindre au doigt par défilement.
3. « Cuire » : sur la fiche d'un labo, la 1ʳᵉ case dit « Cuire » (`g3_fiche_labo`) ; la toucher ouvre le pupitre du labo (`g4_apres_cuire`).
4. La revue du jour quand il n'y a rien à tenir (`g5_revue_vide`) : la phrase est un geste, on doit comprendre qu'elle se touche.
5. La feuille « où accrocher cette étape » de la filière (`g6_filiere_feuille`), une rangée choisie : modale sur un voile qui couvre aussi le bandeau et le dock (voulu) ; la rangée choisie, la confirmation et l'annulation doivent se distinguer et s'atteindre. La chaîne et les bâtiments de cette planche sont fabriqués par le test.

## Bornes
- **Les fonds de ville et de quartier (le décor 3D, ses étiquettes) sont HORS périmètre** : ils vont changer.
- Classes A et B seulement (A/B = ce qu'un joueur perçoit : fond, matière, élément absent ou de trop, texte, geste, lisibilité). Un écart au pixel ou à la nuance est C : consigné, sans suite.
- **Aucune maquette de référence** pour ces points : jugement de perception (compréhension, lisibilité, geste, recouvrements, texte coupé). Pas d'inventaire maquette ; les étapes de comparaison deviennent un inventaire de la capture seule.
- Les quatre ronds sans pictogramme du dock sont voulus.
- Hors sujet : le reste du contenu des écrans (cartes de la Famille, contenu du pupitre au-delà de son arrivée et de son geste).

## Captures (`captures/`)
Compte neuf, back local, gestes du joueur, 1080×2400 et 1080×1920. Instrument : test `PlanchesTroisPointsCapturePlayModeTests` ; la capture re-rend le quartier, le test rouvre le panneau / remet le pupitre au premier plan avant le rendu (`captures/journal.tsv`). Sur `g6`, le test referme et rouvre la feuille avant chaque rendu.

## Non fourni
Code, notes d'implémentation, rapports antérieurs.
