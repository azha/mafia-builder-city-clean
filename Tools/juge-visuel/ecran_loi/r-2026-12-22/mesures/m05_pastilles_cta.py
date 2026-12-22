# m05 — pastilles et bande basse, bornees a l'INTERIEUR de la carte (m04 : la ref porte le chassis
# du telephone au-dela de x=1023, qui polluait la bbox).
# Bords de carte mesures en m04 : ref 56..1023, jeu 52..1027.
# Controle positif : la hauteur de la pastille 'DISPONIBLE' doit etre celle de 'A VOS RISQUES'
#                    (meme gabarit de pastille) des deux cotes.
# Controle negatif : une fenetre prise dans le remplissage nu de la carte doit rendre AUCUNE ENCRE.
import sys; sys.path.insert(0,"/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel/ecran_loi/r-2026-12-22/mesures")
from outils import *
R=ouvrir(REF68); C=ouvrir(CAP24)
def ink(nom,im,box,fond,tol=18):
    r=bbox_encre(im,*box,fond,tol)
    if not r: print(f"  {nom:34s} AUCUNE ENCRE"); return None
    x0,y0,x1,y1,n=r; print(f"  {nom:34s} x {x0}..{x1} (l={x1-x0+1:3d})  y {y0}..{y1} (h={y1-y0+1:3d})  px={n}")
    return r
rc1=med(R,300,702,700,714); cc1=med(C,300,905,700,917)
rc2=med(R,300,855,700,867); cc2=med(C,300,1056,700,1068)
rc3=med(R,300,1008,700,1020); cc3=med(C,300,1207,700,1219)
print("[m05] pastilles (boite = trait + libelle)")
p=[]
p.append(("EN PLACE",   ink("REF EN PLACE",   R,(700,700,1019,820),rc1), ink("JEU EN PLACE",   C,(700,900,1023,1018),cc1)))
p.append(("DISPONIBLE", ink("REF DISPONIBLE", R,(700,852,1019,972),rc2), ink("JEU DISPONIBLE", C,(700,1053,1023,1170),cc2)))
p.append(("A VOS RISQ", ink("REF A VOS RISQ", R,(650,1005,1019,1125),rc3), ink("JEU A VOS RISQ",C,(650,1205,1023,1320),cc3)))
print("  --- largeur / hauteur / marge droite (bord carte - x1 pastille) ---")
for nom,a,b in p:
    mr_r=1023-a[2]; mr_c=1027-b[2]
    print(f"  {nom:12s} ref l={a[2]-a[0]+1:3d} h={a[3]-a[1]+1:3d} marge droite={mr_r:3d} | jeu l={b[2]-b[0]+1:3d} h={b[3]-b[1]+1:3d} marge droite={mr_c:3d} | dl={(b[2]-b[0])-(a[2]-a[0]):+d} dh={(b[3]-b[1])-(a[3]-a[1]):+d} dmarge={mr_c-mr_r:+d}")
print("[controle negatif] fenetre dans le remplissage nu de la carte 2 (jeu) :", end=" "); ink("", C,(600,1140,700,1160),cc2)
print()
print("[m05b] couleur de l'encre des pastilles (mediane du 2 % le plus clair)")
def encre(im,box):
    px=list(im.crop(box).getdata()); px.sort(key=lambda q:-lum(q)); k=max(1,len(px)//50)
    return tuple(sorted(q[c] for q in px[:k])[k//2] for c in range(3))
for nom,rb,cb in (("EN PLACE",(800,730,1010,790),(815,930,1015,990)),
                  ("DISPONIBLE",(765,880,1010,945),(780,1082,1015,1145)),
                  ("A VOS RISQUES",(710,1030,1010,1095),(725,1230,1015,1295))):
    a=encre(R,rb); b=encre(C,cb)
    print(f"  {nom:14s} ref #%02x%02x%02x  jeu #%02x%02x%02x  dmax={max(abs(a[i]-b[i]) for i in range(3))}"%(a+b))
print()
print("[m05c] bande basse — bouton d'action")
FRb=med(R,300,1800,700,1820); FCb=med(C,300,1930,700,1945)
print("  fond de la bande basse : ref #%02x%02x%02x  jeu #%02x%02x%02x"%(FRb+FCb))
ink("REF boite du bouton", R,(40,1920,1040,2060),FRb,10)
ink("JEU boite du bouton", C,(40,1940,1040,2110),FCb,10)
cr=med(R,300,1960,700,1975); cc=med(C,300,1990,700,2005)
ink("REF intitule du bouton", R,(80,1950,620,2035),cr)
ink("JEU intitule du bouton", C,(80,1965,620,2090),cc)
ink("REF aide du bouton",     R,(625,1950,1010,2035),cr)
ink("JEU aide du bouton",     C,(625,1965,1015,2090),cc)
