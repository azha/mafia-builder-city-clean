# geometrie du dock, temoins positifs (ref ramenee a 1080 par 0.9184)
from commun import *
r,a,b=ouvre('ref'),ouvre('a'),ouvre('b'); k=1080/1176
gold=lambda c:c[0]>140 and 100<c[1]<190 and c[2]<100 and c[0]-c[2]>60
creme=lambda c:c[0]>120 and c[1]>110 and c[2]>80 and c[0]-c[2]>10
def bb(i,box,t):
    p=i.load(); s=[(x,y) for x in range(box[0],box[2]) for y in range(box[1],box[3]) if t(p[x,y])]
    return (min(q[0] for q in s),min(q[1] for q in s),max(q[0] for q in s)+1,max(q[1] for q in s)+1) if s else None
def sc(t): return tuple(round(v*k,1) for v in t)
def show(n,rb,bbx,t):
    x=bb(r,rb,t); y=bb(b,bbx,t)
    print(f'{n}: ref(px1080) {sc(x)} w={(x[2]-x[0])*k:.1f} h={(x[3]-x[1])*k:.1f} | jeu {y} w={y[2]-y[0]} h={y[3]-y[1]}')
show('pointe',(240,1980,330,2000),(220,1825,300,1842),gold)
for n,rx,bx in (('EMPIRE',(200,360),(190,330)),('FAMILLE',(400,570),(370,520)),('FILIERE',(610,765),(560,710)),('PLUS',(835,955),(770,870))):
    show(n,(rx[0],2000,rx[1],2040),(bx[0],1838,bx[1],1868),creme)
# ronds : bord gauche/droit par profil horizontal au centre
def bords(i,y,x0,x1):
    p=i.load(); L=[lum(p[x,y]) for x in range(x0,x1)]
    g=[(abs(L[j+2]-L[j]),j+x0+1) for j in range(len(L)-2)]
    return g
def edge(i,y,x0,x1): return max(bords(i,y,x0,x1))[1]
print('rond1 ref  bords x', edge(r,1916,200,240)*k, edge(r,1916,330,370)*k)
print('rond1 jeu  bords x', edge(b,1762,185,215), edge(b,1762,305,335))
for n,i,pt in (('ref rond centre',r,(282,1916)),('jeu rond centre',b,(259,1762)),('ref rond haut-gauche',r,(262,1896)),('jeu rond haut-gauche',b,(241,1744))):
    print(n,med(i,pt[0]-3,pt[1]-3,pt[0]+4,pt[1]+4))
print('libelle couleur max ref',max(r.crop((220,2000,340,2040)).getdata(),key=sum),'jeu',max(b.crop((200,1838,320,1868)).getdata(),key=sum))
print('CR libelle dock: 1920',cr((185,173,146),med(b,340,1845,370,1860)),'2400',cr((185,173,146),med(a,340,2325,370,2340)))
