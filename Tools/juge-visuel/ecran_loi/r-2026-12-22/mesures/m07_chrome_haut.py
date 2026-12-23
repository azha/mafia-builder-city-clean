# m07 — chrome du haut (HUD partage) : filet, losange, et l'objet clair du coin haut-gauche.
# Controle positif : la valeur ARGENT est une DONNEE (10 000 € vs 24 850 €) — non comptee.
# Controle negatif : une fenetre du decor nu doit rendre AUCUNE ENCRE.
import sys; sys.path.insert(0,"/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel/ecran_loi/r-2026-12-22/mesures")
from outils import *
from PIL import Image
R=ouvrir(REF68); C=ouvrir(CAP24)
def ink(nom,im,box,fond,tol=18):
    r=bbox_encre(im,*box,fond,tol)
    if not r: print(f"  {nom:40s} AUCUNE ENCRE"); return None
    x0,y0,x1,y1,n=r; print(f"  {nom:40s} x {x0}..{x1} (l={x1-x0+1:3d})  y {y0}..{y1} (h={y1-y0+1:3d})  px={n}")
    return r
print("[m07] filet horizontal sous le HUD")
for nom,im,y in (("REF68",R,None),("JEU",C,145)):
    pass
fc=med(C,300,160,700,170)
print("  jeu : mediane de la ligne y=145 sur x 100..400 :", med(C,100,145,400,146), " ligne y=160 :", med(C,100,160,400,161))
print("  ref : mediane de la ligne y=145 sur x 100..400 :", med(R,100,145,400,146))
print("  -> le filet du jeu : lignes y ou la mediane sur x 100..400 est plus claire que #1a1a1a :")
for y in range(130,165):
    m=med(C,100,y,400,y+1)
    if sum(m)>110: print(f"     y={y}  #%02x%02x%02x"%m)
print()
print("[m07b] losange sous la jauge (jeu) / meme fenetre dans la reference")
fd_c=med(C,300,260,700,280); fd_r=med(R,300,260,700,280)
print("  fond du decor : jeu #%02x%02x%02x  ref #%02x%02x%02x"%(fd_c+fd_r))
ink("JEU losange (x 500..580, y 200..250)", C,(500,205,580,250),fd_c)
ink("REF meme fenetre",                     R,(500,205,580,250),fd_r)
print()
print("[m07c] objet clair du coin haut-gauche (jeu)")
f0=med(C,200,60,300,80)
ink("JEU coin (x 0..120, y 30..120)", C,(0,30,120,120),f0)
ink("REF coin (x 0..120, y 30..120)", R,(0,30,120,120),med(R,200,60,300,80))
print("[controle negatif] decor nu (jeu x 700..800 y 300..360) :", end=" "); ink("", C,(700,300,800,360),med(C,700,300,800,360))
# crops pour l'oeil
C.crop((0,0,300,260)).resize((900,780),Image.NEAREST).save("crop_coin_jeu_x3.png")
R.crop((0,0,300,260)).resize((900,780),Image.NEAREST).save("crop_coin_ref_x3.png")
C.crop((440,120,640,280)).resize((800,640),Image.NEAREST).save("crop_losange_jeu_x4.png")
print("  crops ecrits : crop_coin_jeu_x3.png, crop_coin_ref_x3.png, crop_losange_jeu_x4.png")
