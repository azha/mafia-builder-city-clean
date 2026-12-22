from PIL import Image
D='..'
O=lambda n:Image.open(D+'/'+n).convert('RGB')
r=O('reference-1080x2102.png'); p=O('reference-presence-1080x2102.png'); c=O('captures/carte-1080x2400.png'); s=O('captures/carte-1080x1920.png')
r2=O('reference-chez-vous-1080x2102.png'); c2=O('captures/chez-vous-1080x2400.png'); s2=O('captures/chez-vous-1080x1920.png')
for i in (r,p,c,s,r2,c2,s2): print(i.size,end=' ')
print()
def med(i,x,y,w=3):
    px=list(i.crop((x-w,y-w,x+w+1,y+w+1)).getdata())
    return tuple(sorted(v[k] for v in px)[len(px)//2] for k in range(3))
S=1.0225; m=lambda x,y:(round(x*S-12),round(y*S+8))
print('== aplats ref/cap carte (position appariee x*1.0225-12, y*1.0225+8)')
for n,pt in [('fleuve',(540,1100)),('fleuve g',(100,1140)),('port',(300,250)),('port bas',(620,340)),('parc',(470,1420)),('pont',(330,1185)),('bassins',(100,540)),('hautes',(560,775)),('entrepots',(600,1000)),('saint-brand',(280,985)),('comptes',(400,1700)),('lisiere',(980,1600)),('friches',(640,1880)),('verrier',(1000,760))]:
    a=med(r,*pt); q=med(p,*pt); b=med(c,*m(*pt)); print(f'{n:12s} ref{a} pres{q} cap{b} d={[b[k]-q[k] for k in range(3)]}')
print('== tours: pixels clairs bleutes (B>180,R>150,G>170) en blocs, fenetre 40x50')
def bright(i,box): return sum(1 for v in i.crop(box).getdata() if v[0]>150 and v[1]>170 and v[2]>190)
for pt in [(820,1380),(1046,1405),(595,1565),(340,1642),(495,1725),(705,1680),(300,1856),(80,1915)]:
    x,y=pt; a=(x-20,y-24,x+20,y+24); x2,y2=m(x,y); print(pt,'ref',bright(r,a),'pres',bright(p,a),'cap',bright(c,(x2-20,y2-24,x2+20,y2+24)))
print('== halo de libelle: part de pixels tres sombres (max<30) dans l anneau 1..4px autour des glyphes')
def ring(i,box,cond):
    cr=i.crop(box); W,H=cr.size; d=cr.load()
    g={(x,y) for x in range(W) for y in range(H) if cond(d[x,y])}
    R=set()
    for x,y in g:
        for dx in range(-4,5):
            for dy in range(-4,5):
                q=(x+dx,y+dy)
                if 0<=q[0]<W and 0<=q[1]<H: R.add(q)
    near={(x+dx,y+dy) for x,y in g for dx in(-1,0,1) for dy in(-1,0,1)}
    R-=near
    return len(g), round(sum(1 for q in R if max(d[q])<30)/max(1,len(R)),2)
txt=lambda v: v[0]>150 and v[1]>140 and v[2]<v[0] and v[2]>110
for n,box in [('LE TREILLIS',(55,1355,285,1390)),('ORSEL',(95,1628,220,1662))]:
    x0,y0,x1,y1=box; print(n,'ref',ring(r,box,txt),'cap',ring(c,m(x0,y0)+m(x1,y1),txt))
gold=lambda v: v[0]>170 and v[1]>130 and v[2]<150
print('chez-vous COMPTES ref',ring(r2,(10,1190,340,1345),txt),'cap',ring(c2,(0,1245,375,1420),txt))
print('chez-vous LE VERRE ref',ring(r2,(580,580,920,735),txt),'cap',ring(c2,(550,610,945,790),txt))
print('== bord chez vous: profil horizontal a travers le bord gauche de La Lisiere')
for n,i,y,x0,x1 in [('ref',r2,1100,340,440),('cap',c2,1100,320,430)]:
    print(n,[(x,i.getpixel((x,y))) for x in range(x0,x1,4)])
print('== carte-pied chez vous fond / bouton / bord')
for n,i,pts in [('ref',r2,[(560,1700),(560,2040),(700,1940),(36,1850)]),('cap',c2,[(560,1780),(560,2095),(730,2000),(33,1930)])]:
    print(n,[med(i,*q,w=1) for q in pts])
def bbox(i,box,cond):
    cr=i.crop(box); xs=[];ys=[]; d=cr.load()
    for x in range(cr.width):
        for y in range(cr.height):
            if cond(d[x,y]): xs.append(x);ys.append(y)
    return (min(xs)+box[0],min(ys)+box[1],max(xs)+box[0],max(ys)+box[1]) if xs else None
ttx=lambda v:v[0]>130 and v[1]>120 and v[2]<v[0]-15
print('== LE PORT / THRENNY encre (ref, cap2400, cap1920)')
for n,i,b in [('ref port',r,(750,250,960,290)),('2400 port',c,(765,265,960,300)),('1920 port',s,(700,255,850,285)),('ref threnny',r,(390,1115,690,1160)),('2400 thr',c,(400,1150,690,1195)),('1920 thr',s,(430,920,650,955))]:
    bb=bbox(i,b,lambda v:v[2]>110 and v[1]>100); print(n,bb, bb and (bb[2]-bb[0]+1,bb[3]-bb[1]+1))
print('== bord gauche: encre de libelle en x<20 (2400)')
print('CHANCELLERIE cap',bbox(c,(0,1900,200,1990),ttx),'ref',bbox(r,(0,1845,200,1920),lambda v:v[0]>90 and v[1]>85 and v[2]<v[0]-5))
print('== pilule chaleur',bbox(c,(0,2095,300,2150),lambda v:abs(v[0]-57)<8 and abs(v[1]-62)<10), 'texte',bbox(c,(20,2108,185,2134),lambda v:v[0]>180 and v[1]>180))
print('nav EMPIRE',bbox(c,(200,2318,320,2350),lambda v:v[0]>120 and v[1]>110), med(c,102,2115,1))
