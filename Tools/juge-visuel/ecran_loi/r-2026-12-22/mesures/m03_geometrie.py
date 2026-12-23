# m03 — geometrie : bords des cartes, pastilles, retraits, hauteurs de capitale.
# Reperes de m01. Echelle 1,000 en X et en Y (3,6 px/CSS des deux cotes) => px comparables.
# Controle positif : la largeur de l'image (1080) et le bord gauche du filet du bandeau bas.
# Controle negatif : la hauteur de capitale d'un titre de carte doit differer de celle d'un
#                    sous-titre de carte (sinon l'instrument ne mesure pas l'encre).
import sys; sys.path.insert(0,"/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel/ecran_loi/r-2026-12-22/mesures")
from outils import *
R=ouvrir(REF68); C=ouvrir(CAP24)
def bords_h(im,y,fond,tol=18):
    "x premier/dernier pixel qui s'ecarte du fond sur la ligne y"
    px=im.load(); xs=[x for x in range(im.size[0]) if abs(px[x,y][0]-fond[0])+abs(px[x,y][1]-fond[1])+abs(px[x,y][2]-fond[2])>tol]
    return (min(xs),max(xs),len(xs)) if xs else None
FR=med(R,300,640,700,660); FC=med(C,300,720,700,740)
print("[m03] bord des cartes (ligne de bordure)")
for nom,y_r,y_c in (("carte1",825,1022),("carte2",846,1047),("carte3",999,1198)):
    a=bords_h(R,y_r,FR); b=bords_h(C,y_c,FC)
    print(f"  {nom}: ref x {a[0]}..{a[1]} (l={a[1]-a[0]+1})   jeu x {b[0]}..{b[1]} (l={b[1]-b[0]+1})   dx0={b[0]-a[0]:+d} dl={(b[1]-b[0])-(a[1]-a[0]):+d}")
print()
print("[m03b] encre des textes (bbox + hauteur) — fond = remplissage local")
def ink(nom,im,box,fond):
    r=bbox_encre(im,*box,fond)
    if not r: print(f"  {nom:38s} AUCUNE ENCRE"); return None
    x0,y0,x1,y1,n=r
    print(f"  {nom:38s} x {x0}..{x1}  y {y0}..{y1}  h={y1-y0+1:3d}  l={x1-x0+1:4d}  px={n}")
    return r
rc1=med(R,300,702,700,714); cc1=med(C,300,905,700,917)
rc2=med(R,300,855,700,867); cc2=med(C,300,1056,700,1068)
ink("REF 'Commis d office' (titre carte)", R,(80,715,560,765),rc1)
ink("JEU 'Commis d office' (titre carte)", C,(80,915,560,965),cc1)
ink("REF 'gratuit — il fait...' (ss-titre)",R,(80,765,560,800),rc1)
ink("JEU 'gratuit — il fait...' (ss-titre)",C,(80,965,560,1000),cc1)
ink("REF pastille EN PLACE (boite)",       R,(700,720,1040,800),rc1)
ink("JEU pastille EN PLACE (boite)",       C,(700,920,1040,1000),cc1)
ink("REF 'Un cabinet' (titre carte 2)",    R,(80,870,560,915),rc2)
ink("JEU 'Un cabinet' (titre carte 2)",    C,(80,1070,560,1115),cc2)
print()
print("[m03c] libelle de rubrique et titre d'ecran")
FR2=med(R,300,620,700,640); FC2=med(C,300,700,700,715)
ink("REF rubrique 'QUI PEUT LE DEFENDRE'", R,(40,630,700,670),FR2)
ink("JEU rubrique 'QUI PEUT VOUS DEFENDRE'",C,(40,840,700,875),FC2)
TR=med(R,300,440,700,460); TC=med(C,300,515,700,535)
ink("REF titre 'Lui trouver un avocat'",   R,(40,460,700,540),TR)
ink("JEU titre 'Le parloir'",              C,(40,535,700,610),TC)
print()
print("[controle positif] largeurs d'image :", R.size[0], C.size[0], "(rapport X = 1,000)")
print("[controle negatif] titre de carte vs sous-titre de carte : voir h= ci-dessus (doivent differer)")
