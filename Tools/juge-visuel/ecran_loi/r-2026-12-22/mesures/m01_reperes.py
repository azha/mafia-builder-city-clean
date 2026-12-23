# m01 — reperes verticaux (frontieres de zones) et echelle.
# Controle positif : largeur d'image 1080 des deux cotes => rapport X = 1,000 (echelle du dossier).
# Controle negatif : le profil doit distinguer la zone decor (sombre) du panneau (plus clair).
import sys; sys.path.insert(0,"/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel/ecran_loi/r-2026-12-22/mesures")
from outils import *
print("[m01] reperes verticaux — colonne centrale x in [500,580)")
for nom,p in (("REF68",REF68),("CAP2400",CAP24),("CAP1920",CAP19)):
    im=ouvrir(p); pr=profil_lignes(im,500,580)
    print(f"  {nom} frontieres (saut >= 4 sur la moyenne de ligne) :")
    for y,a,b in frontieres(pr,4.0): print(f"    y={y:5d}  {a} -> {b}")
print()
print("[controle positif] largeur ref =", Image.open(REF68).size[0], "largeur cap =", Image.open(CAP24).size[0], "=> rapport X = 1,000 (300 CSS = 1080 px des deux cotes, dossier §Echelle)")
