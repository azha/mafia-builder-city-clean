# m10 — LE HALO DES TUILES DE COMPTEUR.
# m3 echantillonnait le « fond de tuile » a y0+8, soit AU-DESSUS du bord haut de la tuile :
# c'etait le fond du panneau, pas la tuile. On refait la mesure A L'INTERIEUR : profil
# HORIZONTAL a mi-hauteur des chiffres (hors encre) et profil VERTICAL dans la gouttiere entre
# les deux chiffres. Si la maquette pose un halo derriere les chiffres, il se voit la.
# Controle POSITIF : fond du panneau HORS tuile, connu egal (12,18,28) des deux cotes.
# Controle NEGATIF : le fond au plus pres des chiffres contre le fond au coin de la tuile.
import sys, os
sys.path.insert(0, os.path.dirname(__file__))
from outils import *

print("== m10 : halo des tuiles de compteur ==")

# tuile 1 (m3) : REF x 50..361 y 679..792, chiffres x 170..237 y 702..739, libelle y 761..774
# CAP        : x 46..360 y 750..863, chiffres x 173..237 y 773..810, libelle y 832..845
TUILE = {"REF125": dict(boite=(50, 679, 361, 792), chy=(702, 739), gout=205, hors=(80, 540)),
         "CAP073": dict(boite=(46, 750, 360, 863), chy=(773, 810), gout=203, hors=(80, 610)),
         "CAP130": dict(boite=(46, 750, 360, 863), chy=(773, 810), gout=203, hors=(80, 610))}

for cle, d in TUILE.items():
    im = ouvrir(cle)
    x0, y0, x1, y1 = d["boite"]
    cy0, cy1 = d["chy"]
    ymid = (cy0 + cy1) // 2
    hx, hy = d["hors"]
    print("   %-8s tuile x %d..%d, y %d..%d | chiffres y %d..%d" % (cle, x0, y0, x1, y1, cy0, cy1))
    print("            [controle positif] fond du panneau HORS tuile (%d,%d) : RGB %s"
          % (hx, hy, mediane_fenetre(im, hx, hy, demi=5)))
    # profil horizontal a mi-hauteur des chiffres, en evitant les glyphes
    pts = [x0 + 8, x0 + 30, x0 + 60, x0 + 95, x0 + 290 - 60, x0 + 290 - 30, x0 + 290 - 8]
    print("            profil HORIZONTAL a y=%d (hors glyphes) :" % ymid)
    for x in pts:
        print("              x %4d : RGB %s" % (x, mediane_fenetre(im, x, ymid, demi=3)))
    # profil vertical dans la gouttiere entre les deux chiffres
    g = d["gout"]
    print("            profil VERTICAL dans la gouttiere entre les chiffres, x=%d :" % g)
    for y in range(y0 + 8, y1 - 6, 14):
        print("              y %4d : RGB %s" % (y, mediane_fenetre(im, g, y, demi=3)))
    coin = mediane_fenetre(im, x0 + 8, y0 + 8, demi=3)
    pres = mediane_fenetre(im, g, cy0 - 10, demi=3)
    print("            [controle negatif] coin de tuile %s  contre  juste au-dessus des chiffres %s"
          % (coin, pres))
    print("            ecart « pres des chiffres » - « coin », par canal : %s"
          % (tuple(a - b for a, b in zip(pres, coin)),))
    print("            contraste du chiffre cyan (127,212,217) sur ce fond : %.2f:1" % contraste((127, 212, 217), pres))
    print()
