# 09 — la capture ramenee dans le repere de la reference, puis diff : OU l'ecran differe-t-il ?
#      affine : x_cap = (s_c/s_r)*x_ref + (ox_c - ox_r*s_c/s_r) ; idem en y
from commun import Vue, dmax, REPERES
from PIL import Image
import geom, os
D=os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
ref=Vue('reference-1080x2102.png'); cap=Vue('captures/hors-chrome-2026-12-21.png')
k=cap.s/ref.s
c=cap.ox-ref.ox*k; f=cap.oy-ref.oy*k
print('  facteur k=%.6f  decalage c=%.3f f=%.3f'%(k,c,f))
ali=cap.im.transform(ref.im.size,Image.AFFINE,(k,0,c,0,k,f),resample=Image.BICUBIC)
ali.save(os.path.join(D,'mesures','capture-alignee.png'))
print('  ECRIT mesures/capture-alignee.png %s'%(ali.size,))
ap=ali.load()
# CONTROLE POSITIF de l'alignement : le pont A (vb x=92) doit tomber au meme x dans les deux
def centre_pont(px,y):
    xs=[x for x in range(300,370) if abs(px[x,y][0]-58)<26 and abs(px[x,y][1]-74)<26 and abs(px[x,y][2]-99)<26]
    return (min(xs)+max(xs))/2.0 if xs else None
for y in (1100,1150,1200):
    print('  CONTROLE alignement y=%d : centre pont A  reference=%s  capture alignee=%s'%(y,centre_pont(ref.px,y),centre_pont(ap,y)))
T=20; tuiles={}
Y0,Y1=int(ref.Y(0)),int(ref.Y(519))
for ty in range(Y0//T,Y1//T):
    for tx in range(0,1080//T):
        n=0
        for y in range(ty*T,ty*T+T,2):
            for x in range(tx*T,tx*T+T,2):
                if dmax(ref.px[x,y],ap[x,y])>22: n+=1
        if n>12: tuiles[(tx,ty)]=n
print('  zone carte y=%d..%d ; tuiles 20x20 nettement differentes : %d'%(Y0,Y1,len(tuiles)))
vus=set(); blocs=[]
for t in tuiles:
    if t in vus: continue
    pile=[t]; vus.add(t); cur=[]
    while pile:
        q=pile.pop(); cur.append(q)
        for d in ((1,0),(-1,0),(0,1),(0,-1),(1,1),(-1,-1),(1,-1),(-1,1)):
            nn=(q[0]+d[0],q[1]+d[1])
            if nn in tuiles and nn not in vus: vus.add(nn); pile.append(nn)
    xs=[q[0] for q in cur]; ys=[q[1] for q in cur]
    blocs.append((min(xs)*T,min(ys)*T,max(xs)*T+T,max(ys)*T+T,len(cur)))
blocs.sort(key=lambda b:-b[4])
Q=geom.quartiers()
print('  blocs (px reference) / (unites vb) / quartier du centre :')
for x0,y0,x1,y1,n in blocs[:40]:
    vb=((x0-ref.ox)/ref.s,(y0-ref.oy)/ref.s,(x1-ref.ox)/ref.s,(y1-ref.oy)/ref.s)
    cx,cy=(vb[0]+vb[2])/2,(vb[1]+vb[3])/2
    q=[qq['nom'] for qq in Q if geom.dedans(qq['poly'],cx,cy)]
    print('    px(%4d,%4d)-(%4d,%4d) %4d tuiles  vb(%6.1f,%6.1f)-(%6.1f,%6.1f)  %s'%(x0,y0,x1,y1,n,vb[0],vb[1],vb[2],vb[3],q))
