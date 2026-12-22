# m06 — la bande basse du jeu porte MOT POUR MOT le geste du cadre 67
# (« LUI TROUVER UN AVOCAT » + « le commis d'office fait ce qu'il peut », source HTML),
# pas celui du 68 (« PRENDRE LE CABINET »). Le temoin du geste est donc le cadre 67.
# Controle positif : fond de bande et bord du bouton doivent etre les memes qu'en m05c.
# Controle negatif : chercher l'intitule dans une bande vide (au-dessus du filet) => AUCUNE ENCRE.
import sys; sys.path.insert(0,"/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel/ecran_loi/r-2026-12-22/mesures")
from outils import *
R7=ouvrir(REF67); C=ouvrir(CAP24)
def ink(nom,im,box,fond,tol=18):
    r=bbox_encre(im,*box,fond,tol)
    if not r: print(f"  {nom:32s} AUCUNE ENCRE"); return None
    x0,y0,x1,y1,n=r; print(f"  {nom:32s} x {x0}..{x1} (l={x1-x0+1:3d})  y {y0}..{y1} (h={y1-y0+1:3d})  px={n}")
    return r
pr=profil_lignes(R7,500,580)
print("[m06] frontieres du bas du cadre 67 (y > 1700) :")
for y,a,b in frontieres(pr,4.0):
    if y>1700: print(f"    y={y:5d}  {a} -> {b}")

print()
print("[m06b] bouton du cadre 67 (temoin du geste) vs bouton du jeu")
FR=med(R7,300,1860,700,1880); FC=med(C,300,1930,700,1945)
print("  fond de bande : ref67 #%02x%02x%02x  jeu #%02x%02x%02x"%(FR+FC))
b_r=ink("REF67 boite du bouton", R7,(40,1890,1040,2060),FR,10)
b_c=ink("JEU   boite du bouton", C,(40,1940,1040,2110),FC,10)
cr=med(R7,300,1930,700,1950); cc=med(C,300,1990,700,2005)
print("  remplissage du bouton : ref67 #%02x%02x%02x  jeu #%02x%02x%02x  dmax=%d"%(cr+cc+(max(abs(cr[i]-cc[i]) for i in range(3)),)))
l_r=ink("REF67 intitule",  R7,(80,1915,630,2035),cr)
l_c=ink("JEU   intitule",  C,(80,1965,630,2090),cc)
a_r=ink("REF67 aide",      R7,(636,1915,1012,2035),cr)
a_c=ink("JEU   aide",      C,(636,1965,1016,2090),cc)
print()
print("  hauteur de boite : ref67 %d  jeu %d  delta %+d px (%.1f %%)"%(b_r[3]-b_r[1]+1,b_c[3]-b_c[1]+1,(b_c[3]-b_c[1])-(b_r[3]-b_r[1]),100*((b_c[3]-b_c[1])-(b_r[3]-b_r[1]))/(b_r[3]-b_r[1]+1)))
print("  intitule : ref67 h=%d l=%d  jeu h=%d l=%d"%(l_r[3]-l_r[1]+1,l_r[2]-l_r[0]+1,l_c[3]-l_c[1]+1,l_c[2]-l_c[0]+1))
print("  aide     : ref67 h=%d l=%d x %d..%d  jeu h=%d l=%d x %d..%d"%(a_r[3]-a_r[1]+1,a_r[2]-a_r[0]+1,a_r[0],a_r[2],a_c[3]-a_c[1]+1,a_c[2]-a_c[0]+1,a_c[0],a_c[2]))
print("[controle negatif] fenetre vide au-dessus du filet (ref67 y 1700..1740) :", end=" "); ink("", R7,(300,1700,700,1740),med(R7,300,1700,700,1740))
