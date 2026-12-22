from m import *
pts=[(215,370),(225,385),(235,362),(215,415),(240,418),(285,410),(290,360),(265,375),(285,385),(250,400),(230,405),(275,395)]
print('-- sol La Lisiere, point a point (mode 8u)')
from collections import Counter
def g(n,u,v):
    k=F[n][0];x,y=px(n,u,v);w=8*k
    c=Counter((a//4,b//4,c//4) for a,b,c in IM[n].crop((int(x-w/2),int(y-w/2),int(x+w/2),int(y+w/2))).getdata()).most_common(1)[0][0]
    return tuple(v*4+2 for v in c)
for n in 'PGCZ':
    V=[g(n,u,v) for u,v in pts if not (n=='C' and (u,v) in [(265,375),(250,400)])]
    print(n,'min',tuple(map(min,zip(*V))),'max',tuple(map(max,zip(*V))),'med',tuple(int(st.median(c)) for c in zip(*V)),'R-B med',int(st.median(c[0]-c[2] for c in V)))
print('-- contour La Lisiere (pixel le plus or sur la normale)')
bpts={'haut 1':(205.7,363.4,0,1),'gauche':(204.6,393,1,0),'gauche bas':(203.6,424.7,1,0)}
def gold(n,u,v,dx,dy):
    k=F[n][0];x,y=px(n,u,v);best=None
    for t in range(-30,31):
        p=IM[n].getpixel((int(x+t*dx),int(y+t*dy)))
        sc=p[0]+p[1]-2*p[2]
        if best is None or sc>best[0]: best=(sc,p,t)
    return best
def count_gold(n,box):
    x0,y0=px(n,box[0],box[1]);x1,y1=px(n,box[2],box[3])
    d=IM[n].crop((int(x0),int(y0),int(x1),int(y1))).getdata()
    return sum(1 for r,gg,b in d if abs(r-242)<16 and abs(gg-201)<16 and abs(b-107)<22)
for name,(u,v,dx,dy) in {'bord ouest y=376':(209,376,1,0),'bord ouest y=395':(205,395,1,0),'bord ouest y=410':(201,410,1,0),'bord nord x=240':(240,355,0,1),'bord nord x=265':(265,356.5,0,1),'bord sud x=240':(240,423,0,1)}.items():
    a=gold('C',u,v,dx,dy);b=gold('Z',u,v,dx,dy)
    print(name,'ref#24',a[1],'jeu',b[1])
print('pixels or-vif (242,201,107) dans la boite Lisiere u 195..300 x 345..430  C',count_gold('C',(195,345,300,430)),' Z',count_gold('Z',(195,345,300,430)))
