# Point 2 : le dock est-il intact quand le panneau est ouvert ? Test d'identite g0 vs g2
# (le decor est pixel-identique, prouve en 08/09) sur la bande du dock.
# CONTROLE POSITIF : 100 % identique = le panneau ne mord pas sur le dock.
# CONTROLE NEGATIF : la bande juste au-dessus (ou le panneau est) doit etre ~0 % identique.
import os
from PIL import Image
D = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'captures')
for res, ydock, ypan in (('2400',2130,1900),('1920',1650,1400)):
    g0=Image.open(os.path.join(D,f'g0_district_1080x{res}.png')).convert('RGB')
    g2=Image.open(os.path.join(D,f'g2_acheter_1080x{res}.png')).convert('RGB')
    a,b=g0.load(),g2.load(); W,H=g0.size
    print(f"{res} : g0 ouverte en {g0.size} ; g2 ouverte en {g2.size}")
    for y0,y1,lab in ((ydock,H,'bande du dock'),(ypan,ypan+100,'bande du panneau (CONTROLE NEGATIF)')):
        n=t=0
        for y in range(y0,y1):
            for x in range(0,W,2):
                t+=1
                if a[x,y]==b[x,y]: n+=1
        print(f"   y {y0}..{y1-1} {lab:40s} : {100*n/t:.1f} % identiques")
    # 1re ligne, en remontant depuis le bas, ou g0 != g2  => bas reel du panneau
    for y in range(H-1,0,-1):
        if sum(1 for x in range(0,W,4) if a[x,y]!=b[x,y])>50:
            print(f"   bas reel de ce que le panneau couvre : y={y} ; haut du dock intact a partir de y={y+1}")
            break
