# Point 2 : recouvrement. Le bouton « ACHETER UN LOCAL » du quartier et l'etiquette « La Lisiere »
# sont-ils encore visibles autour du panneau ?
# Methode : g0 (sans panneau) et g2 (avec panneau) ont un decor PIXEL-IDENTIQUE (prouve en 08).
# Donc : tout pixel egal entre g0 et g2 est un pixel NON couvert par le panneau.
# On mesure, dans la bbox du bouton du quartier, la part de pixels encore identiques.
# CONTROLE POSITIF : hors de la zone du panneau (x>1047), la part identique doit valoir ~100 %.
# CONTROLE NEGATIF : au centre du panneau, la part identique doit valoir ~0 %.
import os
from PIL import Image
D = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'captures')
def luma(p): return 0.2126*p[0]+0.7152*p[1]+0.0722*p[2]

for res in ('2400','1920'):
    g0=Image.open(os.path.join(D,f'g0_district_1080x{res}.png')).convert('RGB')
    g2=Image.open(os.path.join(D,f'g2_acheter_1080x{res}.png')).convert('RGB')
    a,b=g0.load(),g2.load(); W,H=g0.size
    print(f"\n==== {res} : g0 ouverte en {g0.size} ; g2 ouverte en {g2.size}")
    # bbox du bouton du quartier dans g0 : aplat tres sombre dans le coin haut-gauche sous la bande
    ys=[];xs=[]
    for y in range(255,400):
        for x in range(0,560):
            if luma(a[x,y])<35: xs.append(x);ys.append(y)
    bx=(min(xs),min(ys),max(xs),max(ys))
    print(f"  bouton « ACHETER UN LOCAL » du quartier (g0) : bbox={bx}  {bx[2]-bx[0]+1}x{bx[3]-bx[1]+1} px")
    def part_identique(box):
        x0,y0,x1,y1=box; n=0; t=0
        for y in range(y0,y1+1):
            for x in range(x0,x1+1):
                t+=1
                if a[x,y]==b[x,y]: n+=1
        return n,t
    n,t=part_identique(bx)
    print(f"  pixels encore identiques (donc NON couverts) dans cette bbox : {n}/{t} = {100*n/t:.1f} %")
    # ou exactement ? premiere/derniere ligne encore visible
    vis=[y for y in range(bx[1],bx[3]+1) if sum(1 for x in range(bx[0],bx[2]+1) if a[x,y]==b[x,y])>0.5*(bx[2]-bx[0]+1)]
    if vis: print(f"     lignes du bouton majoritairement VISIBLES : y {min(vis)}..{max(vis)} ({len(vis)} lignes sur {bx[3]-bx[1]+1})")
    cols=[x for x in range(bx[0],bx[2]+1) if sum(1 for y in range(bx[1],bx[3]+1) if a[x,y]==b[x,y])>0.5*(bx[3]-bx[1]+1)]
    if cols: print(f"     colonnes du bouton majoritairement VISIBLES : x {min(cols)}..{max(cols)} ({len(cols)} colonnes sur {bx[2]-bx[0]+1})")
    # etiquette « La Lisiere » : bande y juste au-dessus du bouton
    yl0,yl1 = bx[1]-40, bx[1]-2
    n2,t2=part_identique((0,yl0,520,yl1))
    print(f"  bande de « La Lisiere » (y {yl0}..{yl1}) : {100*n2/t2:.1f} % de pixels non couverts")
    # controles
    nP,tP=part_identique((1050,int(H*0.4),1079,int(H*0.6)))
    print(f"  CONTROLE POSITIF hors panneau (x 1050..1079) : {100*nP/tP:.1f} % identiques")
    nN,tN=part_identique((400,int(H*0.45),700,int(H*0.55)))
    print(f"  CONTROLE NEGATIF centre du panneau : {100*nN/tN:.1f} % identiques")
