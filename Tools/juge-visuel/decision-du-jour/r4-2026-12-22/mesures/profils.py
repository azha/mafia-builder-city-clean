import os
from PIL import Image
D=os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
R=Image.open(D+'/reference-1080x2102.png').convert('RGB');G=Image.open(D+'/captures/decision-1080x2400.png').convert('RGB')
print(R.size,G.size)
def runs(im,x,y0,y1,tol=14):
    out=[];s=y0;p=im.getpixel((x,y0))
    for y in range(y0+1,y1):
        c=im.getpixel((x,y))
        if max(abs(c[i]-p[i]) for i in range(3))>tol: out.append((s,y-1,p));s=y;p=c
    out.append((s,y1-1,p));return out
def show(n,im,x,y0,y1,tol=14):
    print(n,[(a,b,c) for a,b,c in runs(im,x,y0,y1,tol) if b-a>=1])
show('REF cta haut x540',R,100,1795,1830)
show('JEU cta haut x100',G,100,1870,1905)
show('REF cta bas',R,100,2030,2065)
show('JEU cta bas',G,100,2105,2140)
show('REF marge carte bas x400',R,400,1568,1610)
show('JEU marge carte bas x400',G,400,1822,1866)
def hrow(n,im,y,x0,x1):
    o=[];
    for x in range(x0,x1):
        c=im.getpixel((x,y));o.append(c)
    s=0
    res=[]
    for i in range(1,len(o)+1):
        if i==len(o) or max(abs(o[i][k]-o[s][k]) for k in range(3))>16:
            res.append((x0+s,x0+i-1,o[s]));s=i
    print(n,[r for r in res if r[1]-r[0]>=1])
hrow('REF cta ext',R,1900,20,70);hrow('JEU cta ext',G,1975,10,60)
hrow('REF cta droit',R,1900,1010,1060);hrow('JEU cta droit',G,1975,1020,1070)
# texture feutre : ecart-type local sur une plage sans element
def tex(n,im,x,y,w=60):
    l=[sum(im.getpixel((i,y)))/3 for i in range(x,x+w)]
    d=[abs(l[i+1]-l[i]) for i in range(len(l)-1)]
    print(n,'texture: somme |dL| sur',w,'px =',round(sum(d),1),'amplitude',round(max(l)-min(l),1))
tex('REF',R,900,1100);tex('JEU',G,900,1360)
