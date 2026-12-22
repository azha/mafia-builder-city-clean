# 07 — couleur du SOL de chacun des 18 quartiers (mode d'un echantillon interieur)
#      temoins CSS : .q .sol #1b2536 | tidewater #182634 | glass #1c2740 | verge #20273a
#                    stack #1e2229 | lattice #1a2333 | spine #1d2538 | .q.mien .sol #2b2a2c
from commun import Vue, hexa, dmax
import geom
CSS={'tidewater':(0x18,0x26,0x34),'glass':(0x1c,0x27,0x40),'verge':(0x20,0x27,0x3a),
     'stack':(0x1e,0x22,0x29),'lattice':(0x1a,0x23,0x33),'spine':(0x1d,0x25,0x38)}
MIEN=(0x2b,0x2a,0x2c)
Q=geom.quartiers()
print('quartiers lus : %d'%len(Q))
vues=[Vue('reference-1080x2102.png'),Vue('reference-presence-1080x2102.png'),Vue('captures/hors-chrome-2026-12-21.png')]
print('\n%-18s %-22s | %-18s | %-18s | %-18s'%('quartier','classe','ref #22 (mode)','ref presence','capture 21/12'))
res={}
for q in Q:
    xs=[p[0] for p in q['poly']]; ys=[p[1] for p in q['poly']]
    pts=[]
    nx=ny=0
    x=min(xs)
    while x<max(xs):
        y=min(ys)
        while y<max(ys):
            if geom.erode(q['poly'],x,y,3.0) and abs(y-q['ay'])>6: pts.append((x,y))
            y+=1.0
        x+=1.0
    ligne=[]
    for v in vues:
        h={}
        for (x,y) in pts:
            if not v.dans(x,y): continue
            c=v.pix(x,y); h[c]=h.get(c,0)+1
        if not h: ligne.append(('--',0,0)); continue
        tot=sum(h.values()); c,k=max(h.items(),key=lambda t:t[1])
        ligne.append((hexa(c),100.0*k/tot,tot))
    res[q['nom']]=ligne
    print('%-18s %-22s | %-10s %4.1f%% | %-10s %4.1f%% | %-10s %4.1f%%  (n=%d)'%(
        q['nom'],q['cls'],ligne[0][0],ligne[0][1],ligne[1][0],ligne[1][1],ligne[2][0],ligne[2][1],ligne[2][2]))
print('\n-- CONTROLE POSITIF : le mode du sol de la REFERENCE doit retrouver le token CSS de son archetype --')
ok=0;tot=0
for q in Q:
    arch=[a for a in CSS if a in q['cls']]
    if not arch: continue
    cible=MIEN if 'mien' in q['cls'] else CSS[arch[0]]
    got=res[q['nom']][0][0]
    gt=tuple(int(got[1+2*i:3+2*i],16) for i in range(3))
    d=dmax(gt,cible); tot+=1; ok+= (d<=6)
    print('   %-18s attendu %s  mesure %s  delta max canal = %d  %s'%(q['nom'],hexa(cible),got,d,'OK' if d<=6 else '<<<'))
print('   -> %d/%d dans la tolerance 6/255'%(ok,tot))
