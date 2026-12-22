# chrome haut (ASSUME) : inventaire chiffre, ref ramenee a 1080
from commun import *
r,b=ouvre('ref'),ouvre('b'); k=1080/1176
def gold(c): return c[0]>110 and c[0]-c[2]>50 and c[1]>80
def span(i,x0,x1,y0,y1):
    p=i.load(); s=[(x,y) for x in range(x0,x1) for y in range(y0,y1) if gold(p[x,y])]
    return (min(q[0] for q in s),min(q[1] for q in s),max(q[0] for q in s)+1,max(q[1] for q in s)+1)
m=span(r,480,700,5,150); n=span(b,430,650,5,135)
print('medaillon haut: ref(px1080)',[round(v*k,1) for v in m],'jeu',n,'(largeur CSS 64 = %.1f)'%(64*1080/392))
