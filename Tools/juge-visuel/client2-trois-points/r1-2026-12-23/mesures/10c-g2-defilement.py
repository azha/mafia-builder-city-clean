# Point 2 : atteignabilite. On compte les rangees de la grille sur TOUT le panneau,
# dans chaque etat, puis on localise l'ascenseur (run vertical continu a droite des cases).
# CONTROLE POSITIF : a 2400, 7 rangees / 35 cases (deja etabli en 10b) ; l'etat « bas » a 1920
#   doit retrouver les 7 rangees -> rien d'inatteignable.
# CONTROLE NEGATIF : la meme recherche d'ascenseur dans g1_famille (pas de liste defilante
#   a cet endroit) doit rendre un run court.
import os
from PIL import Image
D = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'captures')
FOND=(13,13,22)
def est_fond(p,t=4): return abs(p[0]-FOND[0])<=t and abs(p[1]-FOND[1])<=t and abs(p[2]-FOND[2])<=t
def rangees(im,y0,y1,x=160):
    px=im.load(); dans=False; out=[]; deb=None
    for y in range(y0,y1):
        ok=not est_fond(px[x,y])
        if ok and not dans: deb=y;dans=True
        elif not ok and dans:
            if y-deb>40: out.append((deb,y-1))
            dans=False
    if dans and deb is not None and y1-1-deb>40: out.append((deb,y1-1))
    return out
for nom,y0,y1 in [('g2_acheter_1080x2400.png',1150,2130),
                  ('g2_acheter_1080x1920.png',1100,1650),
                  ('g2_acheter_bas_1080x1920.png',600,1650)]:
    im=Image.open(os.path.join(D,nom)).convert('RGB')
    rr=rangees(im,y0,y1)
    print(f"\n{nom} ouverte en {im.size} : {len(rr)} rangees de grille entre y {y0} et {y1}")
    for a,b in rr: print(f"    y {a}..{b}  h={b-a+1}")
# ascenseur
print("\n--- ascenseur (run vertical continu de px clairs entre les cases et le bord du panneau) ---")
for nom in ('g2_acheter_1080x1920.png','g2_acheter_bas_1080x1920.png','g2_acheter_1080x2400.png','g1_famille_1080x1920.png'):
    im=Image.open(os.path.join(D,nom)).convert('RGB'); px=im.load(); H=im.size[1]
    meilleur=(0,None,None,None)
    for x in range(993,1020):
        run=0;deb=None;best=(0,None,None)
        for y in range(250,H-200):
            p=px[x,y]
            clair = p[0]>80 and p[1]>70
            if clair:
                if deb is None: deb=y
                run=y-deb+1
                if run>best[0]: best=(run,deb,y)
            else: deb=None;run=0
        if best[0]>meilleur[0]: meilleur=(best[0],best[1],best[2],x)
    print(f"  {nom} ouverte en {im.size} : run le plus long = {meilleur[0]} px a x={meilleur[3]}, y {meilleur[1]}..{meilleur[2]}")
