from m import *
print('reperes (k,ox,oy):',{n:tuple(round(a,2) for a in F[n]) for n in F})
# controle repere: ponts x=92 / 208, haut y=220 / 229.8
def bridge(n,u,v):
    x,y=px(n,u,v); im=IM[n]
    row=[i for i in range(int(x)-25,int(x)+25) if all(abs(a-b)<8 for a,b in zip(im.getpixel((i,int(y))),(0x3a,0x4a,0x63)))]
    return (min(row),max(row)) if row else None
for n in 'RGS':
    for u in (92,208):
        b=bridge(n,u,262); x=px(n,u,262)[0]
        print(n,'pont u=',u,'attendu',round(x,1),'mesure centre',b and (b[0]+b[1])/2,'bord',b)
def line(lbl,u,v,ns='RG',r=2):
    vals=[block(n,u,v,r) for n in ns]
    print(f'{lbl:34s} u=({u},{v}) '+' | '.join(f'{n} {c}' for n,c in zip(ns,vals))+f' | dmax {max(abs(a-b) for a,b in zip(vals[0],vals[-1]))}')
print('-- aplats')
for l,u,v in [('fleuve centre',150,262),('fleuve ouest',50,262),('fleuve est',260,262),('mer',150,25),('parc marne',130,331),('parc marne2',160,330),('pont',92,240),('rose',272,110),('avant port',60,15)]:
    line(l,u,v,'RG',1)
def ground(n,poly_c,w=22,h=22,step=1.0):
    # couleur dominante du sol: mode quantifie sur une fenetre en unites SVG
    k=F[n][0]; x,y=px(n,*poly_c); im=IM[n].crop((int(x-w*k/2),int(y-h*k/2),int(x+w*k/2),int(y+h*k/2)))
    from collections import Counter
    c=Counter((a//4,b//4,c//4) for a,b,c in im.getdata()).most_common(1)[0][0]
    return tuple(v*4+2 for v in c)
print('-- sol dominant par quartier (mode, fenetre 22u)')
for l,u,v in [('LES BASSINS (nappe, neg.)',35,60),('QUAI-NORD',175,55),('SARNES',250,55),('LA COLONNE',60,130),('HAUTES-MARCHES (nappe)',150,125),('VERRIER',260,150),('SAINT-BRAND',45,195),('ENTREPOTS',150,200),('DEPOT-EST',265,200),('TREILLIS',30,315),('MARNE',185,318),('VERRE',255,320),('ORSEL',35,385),('COMPTES',140,385),('LISIERE',240,375),('CHANCELLERIE',40,445),('FRICHES',130,450),('PONT-GRIS',255,450)]:
    a,b=ground('R',(u,v)),ground('G',(u,v)); p=ground('P',(u,v))
    print(f'{l:28s} R {a} P {p} G {b} dmax R/G {max(abs(x-y) for x,y in zip(a,b))}')
