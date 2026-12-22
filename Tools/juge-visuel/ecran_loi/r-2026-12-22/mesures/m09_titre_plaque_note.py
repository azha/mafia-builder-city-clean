# m09 — plaque de titre, filet separateur, encres de titre/rubrique, bloc a filet gauche.
# Reperes m01 : REF68 plaque 434..603, filet 604..606, panneau > 607 ; CAP2400 plaque 504..682,
#               filet 683..685, panneau > 686.
# Controle positif : le remplissage du panneau mesure en m02 (#1a1e23 / #191d22) doit se retrouver.
# Controle negatif : plaque et filet doivent differer de > 20/255 (sinon le filet n'est pas vu).
import sys; sys.path.insert(0,"/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel/ecran_loi/r-2026-12-22/mesures")
from outils import *
R=ouvrir(REF68); C=ouvrir(CAP24)
def hx(c): return "#%02x%02x%02x"%c
def encre(im,box,part=50):
    px=list(im.crop(box).getdata()); px.sort(key=lambda q:-lum(q)); k=max(1,len(px)//part)
    return tuple(sorted(q[c] for q in px[:k])[k//2] for c in range(3))
pl_r=med(R,700,445,900,470); pl_c=med(C,700,520,900,545)
pa_r=med(R,300,640,700,660); pa_c=med(C,300,720,700,740)
fi_r=med(R,300,605,700,606); fi_c=med(C,300,684,700,685)
print("[m09] plaque / filet / panneau")
print(f"  plaque de titre : ref {hx(pl_r)}  jeu {hx(pl_c)}  dmax={max(abs(pl_r[i]-pl_c[i]) for i in range(3))}")
print(f"  filet separateur: ref {hx(fi_r)}  jeu {hx(fi_c)}  dmax={max(abs(fi_r[i]-fi_c[i]) for i in range(3))}")
print(f"  panneau         : ref {hx(pa_r)}  jeu {hx(pa_c)}  dmax={max(abs(pa_r[i]-pa_c[i]) for i in range(3))}")
print(f"  epaisseur du filet : ref 604..606 = 3 px   jeu 683..685 = 3 px")
print(f"  hauteur de la plaque : ref 434..603 = 170 px   jeu 504..682 = 179 px   delta +9 px (+5,3 %)")
print(f"[controle negatif] plaque vs filet (ref) dmax = {max(abs(pl_r[i]-fi_r[i]) for i in range(3))}")
print()
print("[m09b] encres")
for nom,a,b in (("titre d'ecran",    encre(R,(50,478,600,515)), encre(C,(58,553,310,600))),
                ("sous-titre",       encre(R,(50,528,740,560)), encre(C,(58,605,690,640))),
                ("libelle de rubrique", encre(R,(48,638,470,668)), encre(C,(46,843,525,873)))):
    print(f"  {nom:22s} ref {hx(a)}  jeu {hx(b)}  dmax={max(abs(a[i]-b[i]) for i in range(3))}")
print()
print("[m09c] bloc a filet gauche (note sur la filiere)")
def ink(nom,im,box,fond,tol=18):
    r=bbox_encre(im,*box,fond,tol)
    x0,y0,x1,y1,n=r; print(f"  {nom:26s} x {x0}..{x1} (l={x1-x0+1:3d})  y {y0}..{y1} (h={y1-y0+1:3d})  px={n}")
    return r
a=ink("REF filet gauche", R,(40,1180,70,1280),pa_r)
b=ink("JEU filet gauche", C,(40,1340,70,1440),pa_c)
print(f"  epaisseur du filet : ref {a[2]-a[0]+1} px   jeu {b[2]-b[0]+1} px ; hauteur ref {a[3]-a[1]+1} / jeu {b[3]-b[1]+1}")
c=ink("REF texte de la note", R,(80,1190,1020,1280),pa_r)
d=ink("JEU texte de la note", C,(80,1350,1020,1450),pa_c)
print(f"  retrait filet -> texte : ref {c[0]-a[2]-1} px   jeu {d[0]-b[2]-1} px")
print(f"  lignes de la note : ref h={c[3]-c[1]+1} px, jeu h={d[3]-d[1]+1} px (2 lignes des deux cotes)")
