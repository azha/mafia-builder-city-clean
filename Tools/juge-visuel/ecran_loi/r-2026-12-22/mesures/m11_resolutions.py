# m11 — temps 5 : la 1080x1920 tient-elle ? (rien de coupe hors defilement, memes proportions)
# Controle positif : le HUD (y < 205) doit etre IDENTIQUE au pixel entre 1920 et 2400.
# Controle negatif : le bas des deux images (bande basse) doit differer (hauteurs differentes).
import sys; sys.path.insert(0,"/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel/ecran_loi/r-2026-12-22/mesures")
from outils import *
from PIL import ImageChops
A=ouvrir(CAP24); B=ouvrir(CAP19); D=ouvrir(CAP19B)
def dif(a,b,box,label):
    x=ImageChops.difference(a.crop(box),b.crop(box)).convert("L"); n=sum(1 for v in x.getdata() if v>4)
    print(f"  {label:48s} px differents (>4) = {n}")
    return n
dif(A,B,(0,0,1080,205),"[controle positif] HUD 0..205 : 2400 vs 1920")
dif(A,B,(0,1700,1080,1900),"[controle negatif] corps 1700..1900 : 2400 vs 1920")
print()
print("[m11b] bande basse et barre d'onglets a 1920")
for nom,im in (("1920 haut",B),("1920 bas",D)):
    pr=profil_lignes(im,500,580)
    fr=[y for y,a,b in frontieres(pr,8.0) if y>1400]
    print(f"  {nom}: frontieres y>1400 : {fr}")
print("  (2400 : filet de bande 1915, bouton 1954..2097, barre d'onglets a partir de 2152)")
print()
print("[m11c] ascenseur a 1920 (colonne de droite)")
for nom,im in (("1920 haut",B),("1920 bas",D),("2400",A)):
    col=[y for y in range(300,im.size[1]-300) if sum(med(im,1066,y,1078,y+1))>60]
    print(f"  {nom}: lignes claires en x 1066..1078 : {len(col)}" + (f" (y {col[0]}..{col[-1]})" if col else ""))
print()
print("[m11d] 1920 bas — le contenu du bas est-il entier ? (bbox de l'encre sous le bloc note)")
f=med(D,300,1240,700,1260)
r=bbox_encre(D,40,1200,1040,1400,f)
print(f"  'AFFAIRES EN COURS' + 2 lignes : x {r[0]}..{r[2]} y {r[1]}..{r[3]} px={r[4]}  (filet de bande a y=1435 : {1435-r[3]} px de marge)")
