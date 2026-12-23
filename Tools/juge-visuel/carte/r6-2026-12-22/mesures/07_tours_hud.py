from m import *
def pale(n,u,v,w,h):
    a=px(n,u,v);b=px(n,u+w,v+h); im=IM[n]
    d=im.crop((int(a[0])-2,int(a[1])-2,int(b[0])+2,int(b[1])+2)).getdata()
    # contour pale bleute du rect .tour (#dfe9f5)
    return sum(1 for r,g,bb in d if r>170 and g>185 and bb>195)
for n,cad,ref in (('G',22,'R'),('Z',24,'C')):
    sg=s[I[cad]:I[cad+1]]
    T=[tuple(map(float,m_)) for m_ in re.findall(r'<rect class="tour" x="([\d.]+)" y="([\d.]+)" width="([\d.]+)" height="([\d.]+)"',sg)]
    H_,W_=2152,1080
    vis=[t for t in T if 0<px(n,t[0],t[1])[0]<1080 and 232<px(n,t[0],t[1])[1]<1750]
    print(f'cadre {cad}: {len(T)} tours dans la source, {len(vis)} dans la zone visible ; avec contour pale ref={sum(pale(ref,*t)>15 for t in vis)} jeu={sum(pale(n,*t)>15 for t in vis)}')
    print('   pixels pales par tour ref',[pale(ref,*t) for t in vis][:12],'jeu',[pale(n,*t) for t in vis][:12])
# HUD : capitales par hauteur de montant (L, chiffres) et position pivot/val
for l,im,box in [('ref pivot-val',R,(505,100,580,140)),('jeu pivot-val',G,(505,95,580,135))]:
    im.crop(box).resize((300,160),0).save(D+'/mesures/z-'+l.split()[0]+'-pivot.png')
# difference reference / presence (ce que la maquette ulterieure remplace)
d=ImageChops.difference(R,P).convert('L').point(lambda v:255 if v>12 else 0)
from PIL import ImageFilter
small=d.resize((108,210),Image.BOX).point(lambda v:255 if v>20 else 0)
a=small.load(); seen=set()
for y in range(210):
    for x in range(108):
        if a[x,y] and (x,y) not in seen:
            q=[(x,y)];seen.add((x,y));c=[]
            while q:
                i,j=q.pop();c.append((i,j))
                for di in (-1,0,1):
                    for dj in (-1,0,1):
                        t=(i+di,j+dj)
                        if 0<=t[0]<108 and 0<=t[1]<210 and t not in seen and a[t]: seen.add(t);q.append(t)
            xs,ys=zip(*c); print('diff ref22/presence zone',(min(xs)*10,min(ys)*10,max(xs)*10+10,max(ys)*10+10))
# luminance moyenne et densite, zone carte
for n,b in [('R',(0,219,1080,2085)),('G',(0,232,1080,2152)),('P',(0,219,1080,2085))]:
    L=list(IM[n].crop(b).convert('L').getdata()); print(n,'luma moy carte',round(sum(L)/len(L),1),'part claire >90',round(100*sum(v>90 for v in L)/len(L),2),'%')
