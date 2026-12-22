from lib import *
for k,y in (('c',2070),('c9',1590)):
    im=op(k); xs=[x for x in range(0,500) if max(abs(a-b) for a,b in zip(im.getpixel((x,y)),(56,61,75)))<4]
    e=xs[0]
    for x in xs:
        if x-e<=2: e=x
        else: break
    ys=[v for v in range(y-60,y+90) if max(abs(a-b) for a,b in zip(im.getpixel((40,v)),(56,61,75)))<4]
    print(k,'bouton x',xs[0],e,'y',ys[0],ys[-1])
for k,box in (('r',(755,255,940,282)),('c',(768,268,942,297))):
    p=sorted(op(k).crop(box).getdata(),key=lum); print(k,'LE PORT top2%',p[int(len(p)*.98)],'fond',p[len(p)//2],'CR %.2f'%cr(p[int(len(p)*.98)],p[len(p)//2]))
