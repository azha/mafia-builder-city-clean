from lib import *
r=R(); a=A(); b=B()
# capitales du canon : CHALEUR (C) et bandeau (S de Sal / a)
for n,box,p in [('CHALEUR',(515,150,665,176),lambda p:p[0]>110 and p[1]>100),('bandeau S',(309,268,334,305),lambda p:p[0]>180)]:
    t=ink(r,box,p); print(n,t,'cap %dpx = %.2f%%W'%(t[3]-t[1],(t[3]-t[1])/11.76))
col=[r.getpixel((300,y)) for y in range(228,348)]
e=[228+i for i in range(1,len(col)) if sum(abs(col[i][c]-col[i-1][c]) for c in range(3))>10]; print('bandeau ref transitions y',e)
t=ink(a,(13,240,24,262),lambda p:p[0]>130); print('La Lisiere L',(t[3]-t[1])/10.8,'%W')
# hexagone turquoise 1920 vs 2400
def hexa(im,box): return ink(im,box,lambda p:p[1]>170 and p[0]<110)
for n,im,box in [('1920',a,(440,340,545,470)),('2400',b,(440,590,545,705))]:
    h=hexa(im,box); print('hex',n,h,'l',h[2]-h[0],'h',h[3]-h[1])
    w=[sum(1 for x in range(458,524) if (lambda p:p[1]>170 and p[0]<110)(im.getpixel((x,y)))) for y in range(h[1],h[1]+10)]; print(' pixels par ligne (haut)',w)
# barre, medaillon
for n,im,x in [('ref',r,300),('jeu',a,300)]:
    k=im.width/100
    ys=[y for y in range(110,180) if (lambda p:p[0]>90 and p[2]<p[0]-30)(im.getpixel((x,y)))]; print('filet barre',n,ys,'%.2f%%W'%(ys[0]/k))
for n,im,y,x0,x1 in [('ref',r,120,440,740),('jeu',a,110,400,680)]:
    xs=[x for x in range(x0,x1) if (lambda p:p[0]>90 and p[2]<p[0]-30)(im.getpixel((x,y)))]; print('medaillon',n,xs[0],xs[-1],'%.2f%%W'%((xs[-1]-xs[0]+1)/im.width*100))
# bouton canon BLANCHIR, marges
for n,x0,x1,y0,y1 in [('BLANCHIR',420,760,1600,1750)]:
    xs=[x for x in range(x0,x1) if sum(r.getpixel((x,1640)))>150]; ys=[y for y in range(y0,y1) if sum(r.getpixel((450,y)))>150]
    print(n,'bords x',xs[:3],xs[-3:],'y',ys[:3],ys[-3:])
for n,im,y,xx in [('fiche ref',r,1500,range(0,120)),('bouton jeu',a,345,range(0,60))]:
    px=[im.getpixel((x,y)) for x in xx]
    print(n,'sauts x',[xx[i] for i in range(1,len(px)) if sum(abs(px[i][c]-px[i-1][c]) for c in range(3))>12][:4])
t=ink(a,(30,40,200,100),lambda p:p[0]>150); print('ARGENT x',t[0],'%.2f%%W'%(t[0]/10.8))
# rayon bouton : debut du bord plat en haut
def bord(p): return all(abs(p[i]-(52,59,69)[i])<8 for i in range(3))
xs=[x for x in range(14,80) if bord(a.getpixel((x,268)))or bord(a.getpixel((x,267)))]; print('bord haut bouton commence x',xs[:3],'(bord gauche 14) -> rayon px approx',xs[0]-14 if xs else None)
# blocs gris 1920 ; texture de reference
for n,im,box in [('bloc 1920',a,(580,150,780,225)),('fond-jour toit',Image.open('fond-jour.png').convert('RGB'),(400,360,520,440))]:
    s=ImageStat.Stat(im.crop(box)); print(n,[int(v) for v in s.mean],[round(v,1) for v in s.stddev])
# fond dock : melange lineaire meme alpha
def lin(v): v/=255; return v/12.92 if v<=.04045 else ((v+.055)/1.055)**2.4
def inv(l): return round(255*(12.92*l if l<=.0031308 else 1.055*l**(1/2.4)-.055))
print('dock melange lineaire',[inv(.152*lin(c)+.848*lin(d)) for c,d in zip((85,135,157),(7,11,18))])
