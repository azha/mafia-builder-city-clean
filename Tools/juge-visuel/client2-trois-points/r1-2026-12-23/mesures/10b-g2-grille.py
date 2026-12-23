# Point 2 (corrige) : on compte les cases par les GOUTTIERES. Le fond du panneau vaut
# exactement (13,13,22) ; une case est un intervalle horizontal qui n'est PAS ce fond.
# CONTROLE POSITIF : la gouttiere entre deux cases doit faire la meme largeur partout (~16 px).
# CONTROLE NEGATIF : la meme mesure sur une ligne de fond pur (entre deux rangees) doit
#   rendre 0 case.
import os
from PIL import Image
D = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'captures')
FOND=(13,13,22)
def est_fond(p,t=4): return abs(p[0]-FOND[0])<=t and abs(p[1]-FOND[1])<=t and abs(p[2]-FOND[2])<=t
def cases(px,y,x0=40,x1=1042,mini=90):
    runs=[];deb=None
    for x in range(x0,x1):
        if not est_fond(px[x,y]):
            if deb is None: deb=x
        else:
            if deb is not None and x-deb>=mini: runs.append((deb,x-1))
            deb=None
    if deb is not None and x1-deb>=mini: runs.append((deb,x1-1))
    return runs
def rangees(im,y0,y1,x=160):
    px=im.load(); dans=False; out=[]; deb=None
    for y in range(y0,y1):
        ok = not est_fond(px[x,y])
        if ok and not dans: deb=y; dans=True
        elif not ok and dans:
            if y-deb>40: out.append((deb,y-1))
            dans=False
    if dans and deb is not None and y1-deb>40: out.append((deb,y1-1))
    return out
def inv(nom,y0,y1,lab):
    im=Image.open(os.path.join(D,nom)).convert('RGB'); px=im.load()
    print(f"\n-- {lab} : {nom} ouverte en {im.size}, bande y {y0}..{y1}")
    rr=rangees(im,y0,y1); tot=0; detail=[]
    for a,b in rr:
        r=cases(px,(a+b)//2); tot+=len(r)
        g=[r[i+1][0]-r[i][1]-1 for i in range(len(r)-1)]
        detail.append((a,b,len(r),r))
        print(f"   rangee y {a}..{b} (h={b-a+1}) : {len(r)} cases, gouttieres={g}, x={[f'{u}..{v}' for u,v in r]}")
    print(f"   => {len(rr)} rangees, {tot} cases")
    return rr,tot,detail,im
rr,n,d,im24 = inv('g2_acheter_1080x2400.png',1180,1900,'2400 panneau entier')
px=im24.load()
yv=(d[0][1]+d[1][0])//2
print(f"   CONTROLE NEGATIF ligne de fond pur y={yv} : {len(cases(px,yv))} case(s)")
rrH,nH,dH,_ = inv('g2_acheter_1080x1920.png',1130,1420,'1920 haut')
rrB,nB,dB,_ = inv('g2_acheter_bas_1080x1920.png',880,1340,'1920 bas')
print(f"\n   1920 : rangees visibles en haut={len(rrH)}, en bas={len(rrB)}  ; a 2400 = {len(rr)}")
