# Juge visuel ⊥ — client2 « cinq points » — r2 — 2026-12-23

## Verdict : NON APPROUVÉ (4 écarts A/B)
Les cinq gestes se lisent. Restent deux recouvrements et deux textes du panneau d'achat.
Pas de maquette : jugement de perception. Scripts et sortie : `mesures/mesures.py`, `mesures/mesures.txt` ; recadrages dans `mesures/`.

## Contrôle positif
- « ‹ » (intérieur du disque, 47×47) : écart 0,0 et 0 pixel >40 entre g1 1920 et g0 (2 résolutions), g1 2400, g5 (2 résolutions).
- `cr(blanc, noir)` = 21,0.
- g2 2400 : `acheter` et `acheter_bas` ont le même sha256 (cd48358a…). Rien ne défile à 2400 ; les deux fichiers 1920 diffèrent.

## Les cinq points
| # | critère | verdict |
|---|---|---|
| 1 | « ‹ » sous le bandeau, unique, plus de « ‹ » propre à la Famille | tient, 2 résolutions |
| 2 | panneau dans le téléphone, tout atteignable | tient : y 265-1638 (dock ≈1700) et 306-2118 (dock ≈2180). À 1920, ascenseur en haut puis en bas, dernière rangée 5,3…9,3 visible, bouton d'achat fixe. Écarts 2 à 4 |
| 3 | « Cuire » en 1re case, puis pupitre | tient : case or, seule active ; pupitre au premier plan sur voile |
| 4 | la phrase se comprend comme un geste | tient : même cadre et texte or que « Allumer le feu », phrase à l'impératif. Pas de verbe de bouton ni de chevron. Écart 1 |
| 5 | rangée choisie, confirmation, annulation | tient : rangée 07 (bord épais, barre gauche, fond), « Accrocher ici » centré en gras, « Annuler » seul (4,68:1) |

## Lecture globale
Palette, hiérarchie et retour sont cohérents d'un écran à l'autre. Les modales g4 et g6 se lisent d'emblée. Le panneau d'achat, sans voile, est le point faible : texte peu compréhensible et titre du quartier à demi couvert sur écran court.

## Écarts A/B
| # | planche | ce que le joueur perçoit | mesure |
|---|---|---|---|
| 1 | g5, 1920 et 2400 | le cadre or de la phrase monte sur le surtitre « CE MATIN, AU VERGE D'OR » : la virgule est barrée, les lettres posent sur le trait | encre du surtitre y 1184-1205 pour un cadre à y 1205 (2400 : 1452-1472 / 1473) : 0 px de marge |
| 2 | g2 et g2_bas, 1920 seul | « La Lisière » coupé à mi-hauteur par le bord haut du panneau | panneau à y=265, lettres d'environ 242 à 272 (bornes lues à l'œil ; `mesures/titre_g2_acheter_1080x1920.png`). Intact à 2400 |
| 3 | g2 | argent « $10,000 » dans le bandeau, prix « 30 000 € » dessous : deux monnaies et deux formats | lecture directe. Cause non vérifiée (client, donnée ou canon) : peut relever d'un arbitrage |
| 4 | g2 | les terrains s'appellent « 5,0 », « 6,0 »… « 9,3 » : on lit des nombres décimaux, sans savoir quel lot on achète | lecture directe, 35 cases |

## Consigné (C), sans suite
- g6 : « Accrocher ici » à 7 px sous la rangée 07, contre 11 px entre rangées.
- g6 : bord bas de « Accrocher ici » presque effacé (1,23-1,38:1 contre 5,77:1 en haut).
- g3 : « Cuire » en minuscules à côté de « BLANCHIR » en capitales.
- g0 1920 : « La Lisière » serré contre « ACHETER UN LOCAL ».
- g1 1920 : « Recruter » s'estompe sous le dock, avec ascenseur visible (contenu hors sujet).

## Arbitrages à remonter (hors verdict)
- g2 : « Labo · 30 000 » présélectionné avec 10 000 en caisse, bouton d'achat pleinement allumé.
- g2 : aucun bouton de fermeture. « ‹ » reste visible au-dessus, mais rien ne dit s'il ferme le panneau ou quitte le quartier.

## Non vérifié / DÉDUIT
- DÉDUIT : le défilement au doigt (deux images fixes montrent deux positions, pas le geste).
- DÉDUIT : toucher « Cuire » ouvre le pupitre. Le test remet le pupitre au premier plan, et le journal liste des objets `BuildingCard*` au-dessus du quartier.
- DÉDUIT : toucher la phrase (g5), « Accrocher ici », « Annuler », « ‹ » ; tailles des zones tactiles.
- DÉDUIT : fermeture du panneau g2.
- La ligne « fenêtre 0 u » du journal contredit les pixels ; elle n'est pas utilisée.
- g6 : chaîne et bâtiments fabriqués par le test. Zone sûre (encoche) et autres tailles d'écran non capturées.
- Décor 3D et étiquettes non jugés (dont le décalage sous le bandeau à 2400).
