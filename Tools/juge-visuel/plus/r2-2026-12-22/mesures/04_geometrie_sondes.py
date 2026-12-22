from commun import *
r,a,b=load(R),load(A),load(B)
def runs(im,y,pred,x0=0,x1=1080,mn=100):
    out=[];s=None
    for x in range(x0,x1+1):
        ok=x<x1 and pred(im.getpixel((x,y)))
        if ok and s is None:s=x
        if not ok and s is not None:
            if x-s>=mn: out.append((s,x-1,x-s))
            s=None
    return out
marine=lambda p:all(abs(p[i]-(16,21,33)[i])<=4 for i in range(3))
for n,im,h in (('1920',a,1672),('2400',b,2150)):
    px=im.load(); seen=set(); boxes=[]
    for y in range(460,h):
        for s in runs(im,y,marine,mn=200):
            # nouvelle boite si la rangee du dessus n'est pas marine a son debut+30
            if not marine(px[s[0]+30,y-1]) and marine(px[s[0]+30,y+5]):
                yy=y
                while marine(px[s[0]+30,yy+1]): yy+=1
                boxes.append((s[0],y,s[1],yy))
    print(n,'boutons',len(boxes),'x',sorted({(q[0],q[2],q[2]-q[0]+1) for q in boxes}))
    print('  y0',sorted({q[1] for q in boxes}),'h',sorted({q[3]-q[1]+1 for q in boxes}))
cre=lambda p:p[0]>195 and p[1]>185 and p[2]>140
print('ref carte y=600 x',runs(r,560,cre,mn=300))
# sondes d'absence dans le corps capture
def count(im,box,tg,tol=14):
    return sum(1 for p in im.crop(box).getdata() if all(abs(p[i]-tg[i])<=tol for i in range(3)))
for n,tg in (('vert lampe',(40,105,66)),('liseré lampe/plaque or clair',(232,200,122)),('laiton plaque',(196,160,82)),('bord sous-main',(107,42,32)),('bord bureau 7a4a22',(122,74,34)),('rouge chevron',(147,64,44)),('creme picto',(247,238,214)),('encre picto',(31,42,58))):
    print('%-28s ref %6d | cap1920 %6d | cap2400 %6d'%(n,count(r,(0,96,1080,2060),tg),count(a,(0,232,1080,1672),tg),count(b,(0,232,1080,2152),tg)))
# degrade bois
def prof(im,y0): return [(o,im.getpixel((10,y0+o))) for o in range(0,73,4)]
yr=next(y for y in range(279,300) if r.getpixel((10,y))[0]<100); yc=next(y for y in range(395,420) if a.getpixel((10,y))[0]>60)
print('debut bois ref',yr,'cap',yc)
for n,im,y0 in (('ref',r,yr),('cap',a,yc)):
    end=next(y for y in range(y0,y0+120) if sum(abs(im.getpixel((10,y))[i]-(43,18,12)[i]) for i in range(3))<=2)
    print(n,'hauteur bois',end-y0,prof(im,y0))
print('bas menu / bas ecran utile',)
for n,im,last in (('1920',a,1631),('2400',b,1688)):
    y=last+2
    while sum(abs(im.getpixel((10,y))[i]-(43,18,12)[i]) for i in range(3))<=3: y+=1
    print(n,'fin cuir',y,'vide sous dernier bouton',y-last-1)
print('interligne ref cartes',[696-677-1,843-825-1,991-972-1],'cap',[546-534-1,763-751-1])
# onglets
for n,im,y in (('1920',a,1762),('2400',b,2242)):
    print(n,'ronds onglets centre',[med(im,(x-4,y-4,x+4,y+4)) for x in (259,446,634,821)],'trait actif',med(im,(805,y+70,835,y+73)))
