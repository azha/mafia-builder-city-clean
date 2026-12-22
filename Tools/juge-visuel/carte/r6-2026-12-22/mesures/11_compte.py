from m import *
# ligne du compte sous LA LISIERE : encre or, redressee de 7 degres
def gold(p): return p[0]>150 and p[1]>115 and p[0]-p[2]>55
for n,img in (('P',P),('G',G)):
    cx,cy=px(n,252.3,391.1); r=200
    c=img.crop((int(cx)-r,int(cy)-r,int(cx)+r,int(cy)+r)).rotate(-7,Image.BICUBIC)
    rows=[y for y in range(r-20,r+80) if sum(gold(c.getpixel((x,y))) for x in range(40,360))>=10]
    runs=[]
    for y in rows:
        if runs and y-runs[-1][1]<=1: runs[-1][1]=y
        else: runs.append([y,y])
    for a,b in runs:
        xs=[x for x in range(40,360) for y in range(a,b+1) if gold(c.getpixel((x,y)))]
        ring=sorted((c.getpixel((x,b+3)) for x in range(min(xs),max(xs))),key=sum)
        ink_=sorted((c.getpixel((x,y)) for x in range(40,360) for y in range(a,b+1) if gold(c.getpixel((x,y)))),key=sum)
        print(n,'ligne y',a,b,'hauteur',b-a+1,'largeur',max(xs)-min(xs)+1,'encre med',ink_[len(ink_)//2],'sous la ligne med',ring[len(ring)//2])
