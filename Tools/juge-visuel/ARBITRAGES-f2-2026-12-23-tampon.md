# ⑤ cadre 6 — le tampon « TRANCHÉE » : écart VOULU (f2, 2026-12-23)

**Décision** : le tampon `.tampon-diag` RÉTRÉCIT et va EN HAUT À DROITE de la carte. Le cadre 6 ratifié le pose au CENTRE, à 19 px CSS, sur le titre ; sur un titre de deux lignes il n'en restait que « Des rou… ».
**Un juge visuel ne compte PAS la position ni la taille du tampon comme un écart.** Angle, couleurs, trait et translucidité de la plaque ne changent pas et restent jugés.

| grandeur | cadre 6 | jeu |
|---|---|---|
| mot | 19 px CSS, `.22em` | 13 px CSS, `.12em` |
| marges du corps | 10/4 | 7/4 |
| position | centre de la carte | centre à 48 px CSS du bord droit, 22 px CSS sous le bord haut (zone du cachet de cire, masqué après le geste) |

**La propriété qui commande** : le tampon ne coupe pas l'encre du titre (test E-1). Si le rendu la viole, on déplace le centre, pas la taille. Distances calculées, non rendues à la date de la décision.
**Spec** : `2026-12-23-geste-visible.md` §6.
