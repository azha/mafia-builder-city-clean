from m import *
T=[tuple(map(float,q)) for q in re.findall(r'<rect class="tour" x="([\d.]+)" y="([\d.]+)" width="([\d.]+)" height="([\d.]+)"',seg)]
def pale(n,u,v,w,h):
    a=px(n,u,v);b=px(n,u+w,v+h)
    return sum(1 for r,g,bb in IM[n].crop((int(a[0])-2,int(a[1])-2,int(b[0])+2,int(b[1])+2)).getdata() if r>170 and g>185 and bb>195)
for n in 'RPG': print('tours 22, pixels pales',n,[pale(n,*t) for t in T])
def bridge_ends(n,u,v):
    x,y=px(n,u,v); im=IM[n]
    isb=lambda p:all(abs(a-b)<9 for a,b in zip(p,(0x3a,0x4a,0x63)))
    out=[]
    for dx in range(-40,41):
        col=[j for j in range(max(0,int(y)-200),min(im.height,int(y)+200)) if isb(im.getpixel((int(x)+dx,j)))]
        out.append((len(col),dx,col))
    good=[(dx,col) for c,dx,col in out if c==max(o[0] for o in out) or c>.8*max(o[0] for o in out)]
    xs=[int(x)+dx for dx,c in good]
    # bords x sur la rangee mediane
    ys=[j for dx,c in good for j in c]
    return (min(ys),max(ys),min(xs),max(xs))
for n in 'RPGS':
    for u,v0,v1 in ((92,220,288.6),(208,229.8,287.9)):
        y0,y1,a,b=bridge_ends(n,u,(v0+v1)/2)
        print(n,'pont',u,'haut attendu',round(px(n,u,v0)[1]),'mesure',y0,'| bas attendu',round(px(n,u,v1)[1]),'mesure',y1)
for n in 'CZY':
    k=F[n][0]; x,y=px(n,208,275); im=IM[n]
    row=[i for i in range(int(x)-80,int(x)+80) if all(abs(a-b)<9 for a,b in zip(im.getpixel((i,int(y))),(0x3a,0x4a,0x63)))]
    # bas du pont
    cx=(min(row)+max(row))/2 if row else None
    col=[j for j in range(232,int(y)+200) if row and all(abs(a-b)<9 for a,b in zip(im.getpixel((min(row)+3,j)),(0x3a,0x4a,0x63)))]
    print(n,'pont 208 centre x attendu',round(x,1),'mesure',cx,'largeur',row and max(row)-min(row)+1,'| bas attendu',round(px(n,208,287.9)[1]),'mesure',col and max(col))
