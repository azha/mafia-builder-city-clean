# 08 — ce qui separe la maquette #22 de la maquette ULTERIEURE « presence » (26/09) : meme cadre, diff directe
from commun import Vue, dmax, hexa
import geom, os
a=Vue('reference-1080x2102.png'); b=Vue('reference-presence-1080x2102.png')
# carte des differences par tuile de 20x20
T=20; tuiles={}
for ty in range(0,2102//T):
    for tx in range(0,1080//T):
        n=0
        for y in range(ty*T,ty*T+T,2):
            for x in range(tx*T,tx*T+T,2):
                if dmax(a.px[x,y],b.px[x,y])>10: n+=1
        if n>8: tuiles[(tx,ty)]=n
print('  tuiles 20x20 differentes : %d / %d'%(len(tuiles),(2102//T)*(1080//T)))
# regroupement en blocs connexes
vus=set(); blocs=[]
for t in tuiles:
    if t in vus: continue
    pile=[t]; vus.add(t); cur=[]
    while pile:
        c=pile.pop(); cur.append(c)
        for d in ((1,0),(-1,0),(0,1),(0,-1),(1,1),(-1,-1),(1,-1),(-1,1)):
            n=(c[0]+d[0],c[1]+d[1])
            if n in tuiles and n not in vus: vus.add(n); pile.append(n)
    xs=[c[0] for c in cur]; ys=[c[1] for c in cur]
    blocs.append((min(xs)*T,min(ys)*T,max(xs)*T+T,max(ys)*T+T,len(cur)))
blocs.sort(key=lambda b:-b[4])
Q=geom.quartiers()
print('  blocs de difference (px image ; puis en unites vb du repere reference) :')
for x0,y0,x1,y1,n in blocs:
    vb=((x0-a.ox)/a.s,(y0-a.oy)/a.s,(x1-a.ox)/a.s,(y1-a.oy)/a.s)
    # quartier contenant le centre
    cx,cy=(vb[0]+vb[2])/2,(vb[1]+vb[3])/2
    q=[qq['nom'] for qq in Q if geom.dedans(qq['poly'],cx,cy)]
    print('    px(%4d,%4d)-(%4d,%4d) %3d tuiles  vb(%6.1f,%6.1f)-(%6.1f,%6.1f)  %s'%(x0,y0,x1,y1,n,vb[0],vb[1],vb[2],vb[3],q))
