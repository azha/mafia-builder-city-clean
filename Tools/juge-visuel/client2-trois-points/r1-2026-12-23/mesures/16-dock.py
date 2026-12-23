# Point 2 : le panneau tient-il AU-DESSUS du dock (rien sous la ligne de flottaison) ?
# Le dock est la bande du bas : on la trouve par sa 1re ligne UNIFORME en x apres le panneau.
# CONTROLE POSITIF : le dock doit etre trouve a la meme distance du bas d'ecran dans g0
#   (sans panneau) et dans g2 (avec panneau).
# CONTROLE NEGATIF : au milieu de l'ecran aucune ligne ne doit etre « uniforme » dans g0 (decor).
import os, statistics
from PIL import Image
D = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'captures')
def luma(p): return 0.2126*p[0]+0.7152*p[1]+0.0722*p[2]
def haut_dock(im):
    px=im.load(); W,H=im.size
    for y in range(H-400,H):
        v=[luma(px[x,y]) for x in range(60,1020,6)]
        if statistics.pstdev(v)<1.2 and statistics.mean(v)>8:
            return y, statistics.mean(v)
    return None,None
for nom, basp in [('g0_district_1080x2400.png',None),('g2_acheter_1080x2400.png',2118),
                  ('g0_district_1080x1920.png',None),('g2_acheter_1080x1920.png',1638)]:
    im=Image.open(os.path.join(D,nom)).convert('RGB'); H=im.size[1]
    y,m=haut_dock(im)
    print(f"{nom} ouverte en {im.size} : haut du dock y={y} (a {H-y} px du bas, luma {m:.1f})"
          + (f" ; bas du panneau y={basp} -> jeu = {y-basp} px" if basp else ""))
# controle negatif
im=Image.open(os.path.join(D,'g0_district_1080x2400.png')).convert('RGB'); px=im.load()
import statistics as st
n=sum(1 for y in range(900,1500) if st.pstdev([luma(px[x,y]) for x in range(60,1020,6)])<1.2)
print(f"CONTROLE NEGATIF : lignes 'uniformes' au milieu du decor (y 900..1500) = {n}")
