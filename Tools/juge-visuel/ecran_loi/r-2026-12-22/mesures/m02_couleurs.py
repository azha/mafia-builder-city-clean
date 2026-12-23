# m02 — couleurs d'aplat (medianes de fenetre, >= 3 px de tout bord) + contrastes.
# Reperes (m01) : REF68 panneau y=434, carte1 692..826, carte2 845..979, carte3 998..1132,
#                 CTA 1938..2042 ; CAP2400 panneau y=504, carte1 895..1023, carte2 1046..1174,
#                 carte3 1197..1325, CTA 1954..2097. Echelle X = 1,000 (m01).
# Controle positif : le bord de la carte 1 doit valoir le jeton #4f7f3f cote reference (dossier §Echelle).
# Controle negatif : bord carte 1 (vert) vs bord carte 3 (or) doivent differer de > 40/255.
import sys; sys.path.insert(0,"/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel/ecran_loi/r-2026-12-22/mesures")
from outils import *
R=ouvrir(REF68); C=ouvrir(CAP24)
def hx(c): return "#%02x%02x%02x"%c
mes=[]
def duo(nom, rbox, cbox):
    a=med(R,*rbox); b=med(C,*cbox)
    d=max(abs(a[i]-b[i]) for i in range(3))
    mes.append((nom,a,b,d))
    print(f"  {nom:34s} ref {hx(a)} {str(a):16s} jeu {hx(b)} {str(b):16s} dmax={d:3d}")
    return a,b
print("[m02] aplats — ref / jeu / delta max par canal")
duo("fond du panneau",            (300,640,700,660),   (300,720,700,740))
duo("carte1 remplissage (vert)",  (300,702,700,714),   (300,905,700,917))
duo("carte1 bord (haut)",         (300,825,700,826),   (300,1022,700,1023))
duo("carte2 remplissage",         (300,855,700,867),   (300,1056,700,1068))
duo("carte2 bord (haut)",         (300,846,700,847),   (300,1047,700,1048))
duo("carte3 remplissage (brun)",  (300,1008,700,1020), (300,1207,700,1219))
duo("carte3 bord (haut)",         (300,999,700,1000),  (300,1198,700,1199))
duo("CTA remplissage",            (300,1960,700,1975), (300,1990,700,2005))
duo("CTA bord (haut)",            (300,1939,700,1940), (300,1955,700,1956))
duo("filet gauche du bloc note",  (52,1200,56,1250),   (50,1360,54,1420))
print()
print("[controle positif] jeton du bord vert #4f7f3f (dossier) vs mesure ref :", hx(med(R,300,825,700,826)))
v=med(R,300,825,700,826); o=med(R,300,999,700,1000)
print("[controle negatif] bord vert ref", hx(v), "vs bord or ref", hx(o), "=> dmax =", max(abs(v[i]-o[i]) for i in range(3)))
print()
print("[m02b] contrastes (doctrine : >= 4,5:1 petits textes, >= 3:1 grands)")
def ctr(nom, im, txtbox, fondbox, clair=True):
    px=list(im.crop(txtbox).getdata()); px.sort(key=lambda p:-lum(p) if clair else lum(p))
    k=max(1,len(px)//50); enc=tuple(sorted(p[c] for p in px[:k])[k//2] for c in range(3))
    f=med(im,*fondbox)
    print(f"  {nom:40s} encre {hx(enc)} fond {hx(f)} => {contraste(enc,f):.2f}:1")
ctr("REF  sous-titre carte2 (petit)",   R,(88,920,620,945),(300,855,700,867))
ctr("JEU  sous-titre carte2 (petit)",   C,(84,1120,620,1145),(300,1056,700,1068))
ctr("JEU  'Vous n avez encore engage'", C,(46,760,670,800),(300,720,700,740))
ctr("JEU  intitule CTA (grand)",        C,(84,1990,450,2030),(300,2050,700,2070))
ctr("JEU  aide du CTA (petit)",         C,(650,1990,1000,2015),(300,2050,700,2070))
ctr("REF  aide du CTA (petit)",         R,(620,1975,1000,2005),(300,1960,700,1975))
