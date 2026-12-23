from commun import *
a=load(A); 
m=lambda p:all(abs(p[i]-(16,21,33)[i])<=4 for i in range(3))
def runs(x):
    out=[];s=None
    for y in range(400,1673):
        ok=y<1672 and m(a.getpixel((x,y)))
        if ok and s is None:s=y
        if not ok and s is not None:
            if y-s>40: out.append((s,y-1))
            s=None
    return out
L=runs(60); Rr=runs(1000)
full=[r for r in L if m(a.getpixel((540,r[0]+4)))]
dbl=[r for r in L if r not in full]
print('rangees',len(L),'pleines',len(full),'doubles',len(dbl),'runs x=1000',len(Rr),'TOTAL',2*len(dbl)+len(full))
def ext(y):
    xs=[x for x in range(1080) if m(a.getpixel((x,y)))]
    g=[[xs[0],xs[0]]]
    for x in xs[1:]:
        if x-g[-1][1]<=3: g[-1][1]=x
        else: g.append([x,x])
    return [(s,e,e-s+1) for s,e in g if e-s>100]
print('mi-hauteur rangee double',ext(480),'pleine',ext(850))
def bbox(box,pred):
    xs=[];ys=[]
    for y in range(box[1],box[3]):
        for x in range(box[0],box[2]):
            if pred(a.getpixel((x,y))): xs.append(x);ys.append(y)
    return (min(xs),min(ys),max(xs),max(ys))
print('trait chrome',bbox((0,50,42,90),lambda p:max(p)-min(p)<20 and p[0]>45))
blk=[y for y in range(100,300) if a.getpixel((10,y))==(0,0,0)]; print('bande noire y',blk[0],blk[-1])
