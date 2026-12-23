# Juge visuel — ㊴ Le dossier (screen_b7) — r-2026-12-22

## Verdict : NON APPROUVÉ
Corps d'écran : 0 A, 4 B, 9 C. Chrome partagé (compté à part) : 0 A, 2 B, 2 C, plus 1 constat sans témoin (dock). La composition 1080x2400 est fidèle ; les B sont : contenu masqué (1080x1920 seulement), un libellé de bouton décentré, les mots du cran « quiet ».

## Appariement (mesuré, `mesures/appariement.py`)
Rendus : `rendre-tel.py`, index 0-based, x3,6, depuis une copie de la page en scratchpad. Contrôle : cadres 131 et 143 re-rendus = références stockées (différence moyenne 0,000).

| capture | cadre | score | second |
|---|---|---|---|
| Vide | **135** | 0,643 | 134 : 0,357 |
| Pistes | **150** | 0,605 | 131 : 0,448 |
| Acteurs | **151** | 0,566 | 133 : 0,466 |

150 et 151 sont étiquetés « PROPOSÉ » dans la page et absents de la ligne ㊴ de l'INDEX (131-136) : à arbitrer / INDEX à mettre à jour. Ils diffèrent de 131/133 par la fenêtre cliquable avec chevron, le bouton de renseignement éteint et sa note.

Échelle : 1:1 (titre 48 px de haut des deux côtés, largeur 459/458 ; chiffre 39/39).

## Contrôle positif — ÉGAL (`mesures/mesures.py`, Vide 2400 vs cadre 135)
| grandeur | réf | jeu |
|---|---|---|
| titre « Le dossier » l x h | 459x48 | 458x48 |
| sous-titre l x h | 366x21 | 366x22 |
| chiffre « 00 » hauteur | 39 | 39 |
| libellé FRANCHIES | 147x15 | 146x15 |
| surtitre de carte | 533x15 | 535x16 |
| titre de carte | 626x45 | 625x47 |
| largeur du corps de carte | 893 | 894 |
| cyan des chiffres | (127,212,217) | idem |
| fond panneau central | (12,14,15) | (13,13,13) |
| fond carte | (16,22,32) | (13,22,34) |
| fond bloc titre | (12,18,28) | (11,17,28) |
| filet or | (176,141,62) | (176,141,61) |

## 0. L'écran selon la maquette
But : lire ce que les autorités ont sur vous (trois pistes) et qui parle. Ordre de lecture : titre or ; trois compteurs ; panneau central (colonnes à jauges, ou liste d'acteurs, ou phrase de vide) ; carte explicative ; achat de renseignement éteint. Identité : cerne or, titre serif or espacé, compteurs cyan, jauges à 4 crans colorés, carte à grand titre serif.

## 4. Lecture globale
En 2400, oui : mêmes zones, même ordre, mêmes couleurs et mêmes textes de structure dans les trois états, hors le mot du cran train de vie (B4). En 1920, les états Pistes et Acteurs ne se lisent pas en entier : la carte et le bouton gardent leur hauteur et le panneau central, seul à se réduire, perd la phrase d'explication et le 4e acteur.
Écarts de tête : (1) Pistes 1920 tronqué ; (2) Acteurs 1920 sans le 4e acteur ; (3) « RENSEIGNEMENT » décentré vers le haut ; et le mot du train de vie (B4).

## 3. Écarts du corps d'écran
| # | classe | résolution / état | écart | mesure | script |
|---|---|---|---|---|---|
| B1 | B | 1920 Pistes | Panneau central coupé : sous-libellés des colonnes (« pas encore sur la table », « Ça se remarque ») et phrase « Les livres : personne ne regarde par là… » invisibles sans défiler ; mots de bande estompés | fenêtre 284 px contre 665 en 2400 | hud_et_coupe.py, cote-Pistes.png |
| B2 | B | 1920 Acteurs | 4e rangée (« Avocat — PARTI ») entièrement masquée alors que le compteur dit 04 ; seul indice : une fine barre de défilement | fenêtre 368 px contre 749 | hud_et_coupe.py, cote-Acteurs.png |
| B3 | B | Acteurs, 2 résolutions | Libellé « RENSEIGNEMENT » non centré verticalement dans ses boutons | 2400 : bouton y 994-1057, encre 1011-1025 (environ 14 px au-dessus, 29 dessous) ; réf : centré (884-937, encre 903-916) | bouton.py, zoom-rangees.png |
| B4 | B | Pistes, 2 résolutions | Cran « quiet » du train de vie : « Rien ne dépasse » au lieu de « discret », et aucun sous-libellé sous cette seule colonne | référence vocabulaire 143 (et cadre 131) ; mot servi ou non : à confirmer par le juge-données | zoom-colonnes.png |
| C1 | C | tous | Compteurs plus hauts, chiffres et libellés plus aérés | 152 contre 114 px (Vide), 151 contre 135 (Pistes) | mesures.py |
| C2 | C | tous | Halo cyan des chiffres et lueur intérieure des compteurs absents | fond compteur 2 : (14,22,30) contre (13,13,22), delta 9 | mesures.py, zoom-compteurs.png |
| C3 | C | tous | Interligne resserré (corps de carte) | bloc 3 lignes 89 contre 78 px | mesures.py, zoom-corps.png |
| C4 | C | Vide, Pistes | Italique : oblique plus serrée que la réf | bloc Vide 110 contre 92 px | mesures.py |
| C5 | C | Vide | Panneau central moins haut (compteurs et bloc titre plus hauts) | 966 (bords 825-1791) contre 862 px | mesures.py, hud_et_coupe.py |
| C6 | C | tous | Bloc titre un peu plus haut, sous-titre plus espacé du titre | Vide : 167 contre 184 px | mesures.py |
| C7 | C | Pistes | Sous-titre sur une ligne (réf : deux), proche des bords | lecture visuelle | cote-Pistes.png |
| C8 | C | tous | Initiale « l » des corps de carte plus maigre | à l'oeil, non mesuré | zoom-corps.png |
| C9 | C | 1920 | Barre de défilement visible, absente de la maquette | à l'oeil | cote-Acteurs.png |

### Arbitrages (non comptés)
- Sous-libellé « Ça se remarque » au lieu de « visible » (valeur brute dans la maquette).
- Police : rendu Chrome contre police embarquée ; chasses quasi identiques.

### Données (assumé : corps fabriqués, non servis)
- « 00/2 », « 01/2 » (réf /3, /1) et train de vie allumé en Pistes. En Vide, « /2 » voisine avec le texte « les trois pistes » : à faire vérifier par le juge-données.
- Non compté : `journal.tsv` déclare la comptabilité `clean` (143 : « rien à signaler ») mais la capture Pistes affiche « pas encore sur la table ». Corps fabriqué ou affichage : au juge-données.

## Chrome partagé (bandeau haut, dock), compté à part
| # | classe | écart | mesure |
|---|---|---|---|
| H1 | B | Montant du bandeau nettement plus petit | chiffres du montant (masque or) : 219x41 contre 143x27 (-34 %) ; libellé ARGENT 21 contre 19 px |
| H2 | B | Glyphe gris parasite (trait en boucle) par-dessus « ARGENT / 10 000 € » | zoom-hud.png, toutes captures |
| HC1 | C | Filet or horizontal traversant le bandeau et losange sous la jauge, absents de la réf | zoom-hud.png |
| HC2 | C | Cadre or commence plus bas en 2400 (plus de décor) | y 452 contre 522 |

### Sans témoin (non compté)
- Dock : quatre ronds sans icône (centre 60x60 : luminance 23-37, simple dégradé, `hud_or.py`). Aucun cadre apparié ne porte de dock.

## 5. Autres résolutions
- 1080x2400 : tient, rien de coupé ni hors cadre ; seul B3.
- 1080x1920 : Vide tient (fenêtre 484 px, phrase entière). Pistes : B1. Acteurs : B2 et B3. Cartes, bouton, note et dock entiers.

## 6. Non vérifié
- Si le panneau central défile réellement au doigt (une capture fixe ne le dit pas) : essai en jeu.
- Aucune capture `_bas` pour E12.
- Animations de la maquette (halos) : deux captures à T et T+1 s trancheraient.
- Dock et icônes : aucune référence dans les cadres appariés.
- Le repère actif du dock est sous EMPIRE alors que l'écran s'atteint par PLUS : artefact de capture ou écart réel, à vérifier en jeu.
- États non capturés : cadres 132, 134, 152, 153.
- La page sur disque n'a pas été comparée à un commit d'atelier (pas de git) ; seuls 131 et 143 sont prouvés identiques aux références.
- `dossier.md` est resté au gabarit (échelle et écarts assumés non remplis ; sa règle « animation : aucune » est périmée).

## Annexes
1-2. Inventaires réf / jeu, par parties (x utile 50-1030 dans les deux) : bloc titre (titre, sous-titre, filet or) ; 3 compteurs ; panneau central ; carte (surtitre, titre, corps à gras or) ; bouton éteint + note (Pistes) ou note seule (Acteurs) ; bandeau ; dock (jeu seul). Fiches chiffrées : sorties `mesures/*.sortie.txt` ; vues : `cote-*.png`, `zoom-*.png`.
3. Repères : échelle 1:1 ; décalage vertical capture 2400 = +70 px au cadre or, +80 à +112 px plus bas.
4. Scripts : `appariement.py`, `planches.py`, `zooms.py`, `mesures.py`, `bouton.py`, `hud_et_coupe.py`, `hud_or.py`.
