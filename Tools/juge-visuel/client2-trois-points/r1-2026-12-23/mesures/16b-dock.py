# Point 2 : hauteur du dock, et jeu entre le bas du panneau et le haut du dock.
# Le dock est la bande sombre CONTINUE qui touche le bas de l'ecran : on remonte depuis la
# derniere ligne tant que la ligne reste sombre (moyenne < 45).
# CONTROLE POSITIF : le dock doit avoir la MEME hauteur dans g0 (sans panneau) et g2 (avec).
# CONTROLE NEGATIF : la meme remontee appliquee depuis le MILIEU de g0 doit s'arreter tout
#   de suite (le decor y est clair).
import os, statistics
from PIL import Image
D = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'captures')
def luma(p): return 0.2126*p[0]+0.7152*p[1]+0.0722*p[2]
def haut_dock(im, depart=None):
    px=im.load(); W,H=im.size
    y=(depart if depart is not None else H-1)
    while y>0:
        m=statistics.mean(luma(px[x,y]) for x in range(60,1020,6))
        if m>=45: return y+1
        y-=1
    return 0
for nom in ('g0_district_1080x2400.png','g2_acheter_1080x2400.png','g3_fiche_labo_1080x2400.png',
            'g0_district_1080x1920.png','g2_acheter_1080x1920.png','g4_apres_cuire_1080x1920.png'):
    im=Image.open(os.path.join(D,nom)).convert('RGB'); H=im.size[1]
    y=haut_dock(im)
    print(f"{nom} ouverte en {im.size} : bande sombre du bas = y {y}..{H-1}  (hauteur {H-y} px = {100*(H-y)/H:.1f} % de l'ecran)")
im=Image.open(os.path.join(D,'g0_district_1080x2400.png')).convert('RGB')
print(f"CONTROLE NEGATIF remontee depuis le milieu (y=1500) de g0 : s'arrete a y={haut_dock(im,1500)} (soit tout de suite)")
