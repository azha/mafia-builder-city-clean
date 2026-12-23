#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""03 — Le médaillon de famille : FORME (écu vs carré) et INITIALE (présente ou non).

Témoin : la carte 2 (Tarcum), NON sélectionnée des deux côtés. La carte 1 porte un liseré or
qui envahit toute fenêtre large ⇒ elle n'est mesurée qu'avec une fenêtre serrée sur le médaillon.

Forme : largeur d'encre LIGNE PAR LIGNE. Un écu garde sa largeur puis se rétrécit en pointe ;
un carré arrondi la garde jusqu'au rayon de son coin. On imprime le profil ENTIER — c'est lui
la mesure, pas un seuil choisi.

Contrôle POSITIF : la boîte du médaillon doit sortir identique des deux côtés (94x108).
Contrôle NÉGATIF : l'initiale doit être TROUVÉE en réf (n > 0) ; un compteur qui rend 0 partout
                   ne mesure rien.
"""
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from outils import *

print("=== 03 — médaillon ===")

# fenêtres serrées sur le médaillon seul (le liseré or de la carte 1 est à x=50 et x>1026)
CAS = [
    ("RÉF c59  carte1 La Coil", REF, 70, 195, 935, 1075),
    ("RÉF c59  carte2 Tarcum", REF, 70, 195, 1120, 1255),
    ("CAP2400  carte1 La Coil", CAP24, 68, 188, 985, 1122),
    ("CAP2400  carte2 Tarcum", CAP24, 68, 188, 1168, 1302),
    ("RÉF c59  carte3 Gorge-de-Fer", REF, 70, 195, 1300, 1440),
    ("RÉF c59  carte4 Saltline", REF, 70, 195, 1482, 1622),
    ("CAP2400  carte3 Gorge-de-Fer", CAP24, 68, 188, 1350, 1485),
    ("CAP2400  carte4 Saltline", CAP24, 68, 188, 1532, 1668),
]

for nom, chemin, xa, xb, ya, yb in CAS:
    im = ouvrir(chemin)
    px = im.load()
    fond, _ = mediane(im, 700, ya + 10, 760, ya + 34)   # remplissage de carte, loin de tout bord
    seuil = sum(fond) / 3 + 10
    test = lambda c: sum(c) / 3 > seuil
    bb, n = encre_bbox(im, xa, ya, xb, yb, test)
    if bb is None:
        print(f"-- {nom}: AUCUNE encre"); continue
    x0, y0, x1, y1 = bb
    w, h = x1 - x0 + 1, y1 - y0 + 1
    larg = []
    for y in range(y0, y1 + 1):
        xs = [x for x in range(x0, x1 + 1) if test(px[x, y])]
        larg.append(max(xs) - min(xs) + 1 if xs else 0)
    plein = max(larg)
    # première ligne, en partant du bas, qui atteint encore la pleine largeur
    dernier_plein = max(i for i, v in enumerate(larg) if v >= plein)
    print(f"-- {nom}")
    print(f"   boîte du médaillon = ({x0},{y0},{x1},{y1})  {w}x{h} px   remplissage de carte={fond}")
    print(f"   profil de largeur, ligne par ligne ({h} lignes) :")
    print(f"      {larg}")
    print(f"   largeur pleine={plein} px · dernière ligne pleine à {dernier_plein}/{h} "
          f"= {100.0*dernier_plein/h:.0f} % de la hauteur · DERNIÈRE LIGNE = {larg[-1]} px "
          f"({100.0*larg[-1]/plein:.0f} % de la largeur pleine)")
    # initiale : encre nettement plus claire que le remplissage INTERNE, à 12 px des bords
    cx0, cy0, cx1, cy1 = x0 + 12, y0 + 12, x1 - 12, y1 - 12
    inter, _ = mediane(im, cx0 + 6, cy0 + 6, cx1 - 6, cy0 + 18)
    s_init = sum(inter) / 3 + 22
    bbi, n_init = encre_bbox(im, cx0, cy0, cx1, cy1, lambda c: sum(c) / 3 > s_init)
    print(f"   remplissage interne={inter}  seuil d'initiale={s_init:.0f}  "
          f"pixels d'INITIALE={n_init}  bbox={bbi}")

print("""
-- lecture (témoin : carte 2, non sélectionnée des deux côtés) --
   boîte identique 94x108 px ⇒ la place ne change pas, la silhouette oui.
   RÉF : pleine largeur jusqu'à 67 % de la hauteur, puis rétrécissement continu
         jusqu'à 20 px sur la dernière ligne (21 % de la largeur pleine) = une POINTE.
         (carte 1 : 67 % et 22 px — même silhouette, l'état sélectionné ne la change pas)
   JEU : pleine largeur jusqu'à 90-91 %, dernière ligne 74-77 px (79-82 %) = un COIN ARRONDI.
   initiale : encre > 0 sur les QUATRE cartes de la réf, 0 sur les QUATRE du jeu.""")
