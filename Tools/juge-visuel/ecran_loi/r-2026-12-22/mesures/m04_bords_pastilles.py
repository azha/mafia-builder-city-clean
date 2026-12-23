# m04 — bords des cartes par COULEUR de bordure (la ref porte le chassis du telephone sur les
# bords de l'image : un seuil sur le fond y mord, m03 l'a montre). Pastilles mesurees a l'interieur
# de la carte (x < 1032) pour la meme raison.
# Controle positif : la couleur cherchee est celle mesuree en m02 (#4f7f3f / #303a44 / #8a6a22).
# Controle negatif : chercher le vert sur la ligne de la carte 3 doit donner 0 pixel.
import sys; sys.path.insert(0,"/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel/ecran_loi/r-2026-12-22/mesures")
from outils import *
R=ouvrir(REF68); C=ouvrir(CAP24)
def etendue(im,y,coul,tol=14):
    px=im.load(); xs=[x for x in range(im.size[0]) if max(abs(px[x,y][c]-coul[c]) for c in range(3))<=tol]
    return (min(xs),max(xs),len(xs)) if xs else None
V=(79,127,63); G=(48,58,68); O=(138,106,34)
print("[m04] etendue horizontale de la bordure de chaque carte")
for nom,coul,yr,yc in (("carte1 (vert)",V,825,1022),("carte2 (gris)",G,846,1047),("carte3 (or)",O,999,1198)):
    a=etendue(R,yr,coul); b=etendue(C,yc,coul)
    print(f"  {nom:14s} ref x {a[0]}..{a[1]} (l={a[1]-a[0]+1}, n={a[2]})   jeu x {b[0]}..{b[1]} (l={b[1]-b[0]+1}, n={b[2]})   dx0={b[0]-a[0]:+d}  dlargeur={(b[1]-b[0])-(a[1]-a[0]):+d}")
print("[controle negatif] vert cherche sur la ligne de la carte 3 (ref) :", etendue(R,999,V))
print()
print("[m04b] pastilles — encre dans la carte (x limite a 1032)")
def ink(nom,im,box,fond):
    r=bbox_encre(im,*box,fond)
    x0,y0,x1,y1,n=r; print(f"  {nom:36s} x {x0}..{x1} (l={x1-x0+1:3d})  y {y0}..{y1} (h={y1-y0+1:3d})  px={n}")
    return r
rc1=med(R,300,702,700,714); cc1=med(C,300,905,700,917)
rc2=med(R,300,855,700,867); cc2=med(C,300,1056,700,1068)
rc3=med(R,300,1008,700,1020); cc3=med(C,300,1207,700,1219)
a=ink("REF pastille EN PLACE",   R,(700,715,1032,805),rc1); b=ink("JEU pastille EN PLACE",   C,(700,915,1032,1005),cc1)
print(f"      -> marge droite ref = {etendue(R,825,V)[1]-a[3+0] if False else ''}")
ink("REF pastille DISPONIBLE",R,(700,865,1032,960),rc2); ink("JEU pastille DISPONIBLE",C,(700,1065,1032,1160),cc2)
ink("REF pastille A VOS RISQUES",R,(650,1015,1032,1110),rc3); ink("JEU pastille A VOS RISQUES",C,(650,1215,1032,1310),cc3)
print()
print("[m04c] hauteur de CAPITALE isolee (premiere lettre, sans jambage)")
TR=med(R,300,440,700,460); TC=med(C,300,515,700,535)
ink("REF 'L' de 'Lui trouver un avocat'", R,(48,460,92,545),TR)
ink("JEU 'L' de 'Le parloir'",            C,(56,535,100,615),TC)
print()
print("[m04d] marges du contenu (bord gauche de la carte 1 -> encre du titre de carte)")
gr=etendue(R,825,V); gc=etendue(C,1022,V)
print(f"  ref : bord carte x={gr[0]}, encre 'C' x=89  => retrait {89-gr[0]} px")
print(f"  jeu : bord carte x={gc[0]}, encre 'C' x=84  => retrait {84-gc[0]} px")
