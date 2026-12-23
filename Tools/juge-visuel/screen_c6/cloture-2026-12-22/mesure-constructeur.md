# ㊱ screen_c6 — clos SANS APPROBATION (borne de tours) — 2026-12-22

Ruling f2 22/12 05h45 : pas de r7. Rapports visuels : r3-2026-12-21, r4, r5, r6-2026-12-22 (4 NON APPROUVÉ).
**Ce qui suit est la mesure du CONSTRUCTEUR, non jugée.** Client `c2686a77`, back `64537793`, captures `captures/`.
Vert : typecheck --tout rc=0 + contrôle positif ; S4 et M1 rouges sur faute injectée (sur `bc8ee02e` : passed=21 failed=2 /23) ; rejeu scopé sur `c2686a77` passed=71 failed=0 skipped=1 (/72, `[Ignore]` TD-659).

| écart r6 | correctif | mesure (`mes.py`, px y depuis le haut du cerne ; réf → jeu 2400 / 1920) |
|---|---|---|
| E1 (A/B) surtitre du panneau | nom de la carte | présent aux 2 résolutions (vu sur planche) |
| E3 titre d'enseigne bas | -2,8 px CSS | haut de l'encre 54 → 55 / 54 (était 64) |
| — sous-titre (témoin) | aucun | haut 125 → 125 / 125 |
| E4 chiffres bas | -1,5 px CSS | 242..278 → 242..278 / 241..278 (était 247..284) |
| — libellés (témoin) | aucun | haut 297 → 296 / 296 |
| E5 condition moins rentrée | retrait 9 px CSS, puce grasse | depuis le bord de carte : puce 44 → 42, texte 69 → 66 (x absolu jeu 117 / 141, bord 75 ; était 35 / 54) |
| E6 casse du bouton | capitales | « LA PRENDRE » |
| E7 bouton bas | padding 8 | hauteur 94 → 93 / 93 (était 86) |

## Restes en dette (non re-jugés)
1. **E2** : vide de la liste élastique avec une seule carte (605 px à 2400 avant ce lot) — aucun code : la CSS canon (`.elast{flex:1}`) fait de même.
2. **E5 résiduel** : 2-3 px (< 1 px CSS) de retrait en moins.
3. Arbitrages r6 : A1 chrome partagé · A3 sous-titre « à quel prix » · A4 « Plus tard » sans cerne.
4. r6 §6 : quatre des cinq états de carte jamais capturés ; liste défilante jamais capturée.
