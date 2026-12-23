# Point 3b : bornes du pupitre par LIGNES PLEINES (toute la largeur x 120..960 egale a l'aplat
# (22,22,28)) — insensible aux pixels isoles du decor voile, qui avaient fausse 06b a 1920.
# CONTROLE POSITIF : le nombre de lignes pleines doit etre > 300 (le pupitre est haut).
# CONTROLE NEGATIF : zero ligne pleine dans g3 (pas de pupitre).
import os
from PIL import Image
D = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'captures')
def lignes_pleines(im, c, x0=120, x1=960):
    px=im.load(); W,H=im.size; out=[]
    for y in range(H):
        ok=True
        for x in range(x0,x1,3):
            p=px[x,y]
            if p!=c: ok=False; break
        if ok: out.append(y)
    return out
for res in ('2400','1920'):
    g4=Image.open(os.path.join(D,f'g4_apres_cuire_1080x{res}.png')).convert('RGB')
    g3=Image.open(os.path.join(D,f'g3_fiche_labo_1080x{res}.png')).convert('RGB')
    H=g4.size[1]
    L=lignes_pleines(g4,(22,22,28)); L3=lignes_pleines(g3,(22,22,28))
    print(f"\n== {res} : g4 ouverte en {g4.size} ; g3 ouverte en {g3.size}")
    print(f"   lignes pleines d'aplat (22,22,28) dans g4 : {len(L)}  de y={min(L)} a y={max(L)}")
    print(f"   CONTROLE NEGATIF dans g3 : {len(L3)} ligne(s)")
    # bornes x du pupitre sur une ligne sure
    y=min(L)+30; px=g4.load()
    xs=[x for x in range(0,1080) if px[x,y]==(22,22,28)]
    print(f"   a y={y} le pupitre occupe x {min(xs)}..{max(xs)}  largeur={max(xs)-min(xs)+1} px = {100*(max(xs)-min(xs)+1)/1080:.1f} % de l'ecran")
    print(f"   haut du pupitre y={min(L)}  bas y={max(L)}  hauteur={max(L)-min(L)+1} px = {100*(max(L)-min(L)+1)/H:.1f} % de la hauteur d'ecran")
    # coin : carre ou arrondi ? on compare la largeur a y=haut+2 et a y=haut+30
    for dy in (1,2,4,8,30):
        yy=min(L)+dy
        xs2=[x for x in range(0,1080) if px[x,yy]==(22,22,28)]
        print(f"      y={yy} (haut+{dy}) : x {min(xs2)}..{max(xs2)} ({max(xs2)-min(xs2)+1} px) -> coin {'ARRONDI' if (max(xs2)-min(xs2)+1) < (max(xs)-min(xs)+1)-4 else 'CARRE'}")
