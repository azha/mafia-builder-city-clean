exec(open(__file__.replace('jeton_carte.py','mesures.py')).read().split("def t(")[0])
import math
gold=lambda p:p[0]>110 and p[0]-p[2]>45
for n,im,cy in (('ref',R,1342),('jeu',G,1674)):
    xs=[x for x in range(780,990) if gold(im.getpixel((x,cy)))]
    ys=[y for y in range(cy-100,cy+85) if gold(im.getpixel((882,y)))]
    ring=[sum(im.getpixel((int(round(882+73*math.cos(a/720*2*math.pi))),int(round(cy+73*math.sin(a/720*2*math.pi)))))) for a in range(720)]
    m=(max(ring)+min(ring))/2; b=[v>m for v in ring]; k=sum(1 for i in range(720) if b[i] and not b[i-1])
    print(n,'piece x',xs[0],xs[-1]+1,'y',ys[0],ys[-1]+1,'tirets clairs',k)
    lab=[y for y in range(ys[-1]+4,ys[-1]+80) if any(gold(im.getpixel((x,y))) and im.getpixel((x,y))[0]>180 for x in range(825,940))]
    print(n,'ecart piece->LIBRE',lab[0]-(ys[-1]+1))
# carte : bords exterieurs (rupture avec le feutre) sur la rangee mediane et colonne x=400
def outer(im,y,x0,x1,step):
    for x in range(x0,x1,step):
        p=im.getpixel((x,y))
        if p[0]>p[1]*1.1 and p[0]>60: return x
for n,im,y,c0,c1 in (('ref',R,1216,790,1640),('jeu',G,1487,1060,1910)):
    l=outer(im,y,50,200,1); r=outer(im,y,770,600,-1)+1
    t=next(q for q in range(c0,c0+120) if (lambda p:p[0]>p[1]*1.1 and p[0]>60)(im.getpixel((400,q))))
    b=next(q for q in range(c1,c1-120,-1) if (lambda p:p[0]>p[1]*1.1 and p[0]>60)(im.getpixel((400,q))))+1
    print(n,'carte x',l,r,'y(x=400)',t,b,'w',r-l,'h',b-t,' profil bord g',[im.getpixel((l+i,y)) for i in (1,3,6,10,14,18)])
