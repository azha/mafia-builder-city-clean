exec(open(__file__.replace('verdict.py','mesures.py')).read().split("def t(")[0])
def L(c): 
    f=lambda v: v/255/12.92 if v/255<=0.04045 else ((v/255+0.055)/1.055)**2.4
    return .2126*f(c[0])+.7152*f(c[1])+.0722*f(c[2])
CR=lambda a,b:(max(L(a),L(b))+.05)/(min(L(a),L(b))+.05)
print('--1 filets pleine largeur entre carte et CTA (>60% des px de x=60..1020 different de la rangee -4)')
def filets(im,y0,y1):
    out=[]
    for y in range(y0,y1):
        n=sum(1 for x in range(60,1020,4) if sum(im.getpixel((x,y)))-sum(im.getpixel((x,y-5)))>40)
        if n>144: out.append(y)
    return out
print('ref',filets(R,1610,1795),' jeu',filets(G,1885,1955))
print('--2 barre onglets (jeu)')
for x in (259,446,634,821):
    px=[G.getpixel((i,j)) for i in range(x-45,x+46) for j in range(2196,2290) if (i-x)**2+(j-2242)**2<45**2]
    print('disque cx',x,'min',min(px,key=sum),'max',max(px,key=sum))
for y in (2135,2150,2180,2200,2250,2300,2396): print(' fond x=40 y',y,med(G,40,y))
print('--3 titre / cachet : par rangee, n px rouges et n px or dans x 610..740')
red=lambda p:p[0]>80 and p[0]>p[1]*2 and p[1]<80
for n,im,a,b in (('ref',R,745,800),('jeu',G,1022,1066)):
    r=[(y,sum(red(im.getpixel((x,y))) for x in range(610,740))) for y in range(a,b)]
    top=next(y for y,c in r if c>5); 
    gold=[y for y in range(a-15,b) if any((lambda p:p[0]>190 and p[1]>150 and p[2]<150)(im.getpixel((x,y))) for x in range(200,600))]
    print(n,'haut cachet',top,' titre or y',gold[0],gold[-1]+1,' recouvrement_px',max(0,gold[-1]+1-top))
    print('  rangees rouges',[(y,c) for y,c in r if y%4==0])
print('--4 HUD')
def bbox(im,box,test):
    pts=[(x,y) for x in range(box[0],box[2]) for y in range(box[1],box[3]) if test(im.getpixel((x,y)))]
    xs=[p[0] for p in pts]; ys=[p[1] for p in pts]; return (min(xs),min(ys),max(xs)+1,max(ys)+1),len(pts)
grey=lambda p:abs(p[0]-p[1])<12 and abs(p[1]-p[2])<12 and 45<p[0]<130
for n,im in (('2400',G),('1920',H)): print(' paraphe',n,bbox(im,(0,50,90,80),grey),'couleur',med(im,25,71,1))
print(' encre somme',bbox(G,(40,55,200,105),lambda p:p[0]>180 and p[1]>140 and p[2]<150))
gold=lambda p:p[0]>130 and p[1]>100 and p[2]<110 and p[0]-p[2]>60
print(' losange',bbox(G,(510,205,570,240),gold))
print(' filet or y',[ (y,G.getpixel((200,y))) for y in range(139,146)])
print('--profils verticaux feutre a decalage egal sous le lisere (ref 678, jeu 973)')
for d in (30,100,300,500,700,900,1000,1100):
    print(' +%4d'%d,'x=30 ref',med(R,30,678+d),'jeu',med(G,30,973+d),'| x=1050 ref',med(R,1050,678+d),'jeu',med(G,1050,973+d))
print('--ombres : profil au-dessus du lisere, luminance moyenne de la rangee x 30..1050')
def row(im,y): 
    v=[sum(im.getpixel((x,y)))/3 for x in range(30,1050,3)]; return round(sum(v)/len(v),1)
for d in (8,20,40,80,120,200): print(' -%d ref %s jeu %s'%(d,row(R,678-d),row(G,973-d)))
print(' ombre carte: ratio lum sous carte / lum feutre x=1000 meme rangee')
for d in (10,30):
    print('  +%d ref %.2f jeu %.2f'%(d,L(med(R,400,1603+d))/L(med(R,1000,1603+d)),L(med(G,400,1877+d))/L(med(G,1000,1877+d))))
print('--contrastes (mediane decile sombre / mediane du reste)')
def ctr(im,box,dark_ink):
    px=sorted(im.crop(box).getdata(),key=L); n=len(px)
    def m(s): return tuple(int(median(c[k] for c in s)) for k in range(3))
    ink,bg=(m(px[:n//10]),m(px[n//2:])) if dark_ink else (m(px[-n//10:]),m(px[:n//2]))
    return ink,bg,round(CR(ink,bg),2)
for n,rb,gb,dk in [('CTA titre',(140,1862,940,1900),(145,2007,935,2040),1),('CTA sous',(140,1932,940,1958),(92,2062,990,2088),1),('jeton small',(790,1488,975,1508),(785,1791,980,1812),0),('LIBRE',(825,1447,935,1468),(835,1756,928,1778),0),('TACTIQUE',(115,926,243,944),(172,1149,318,1172),1)]:
    print(' ',n,'ref',ctr(R,rb,dk),'jeu',ctr(G,gb,dk))
print('  italique jeu',ctr(G,(80,1897,1000,1930),0),' onglets jeu',ctr(G,(200,2320,890,2346),0),' laisser ref',ctr(R,(295,1660,790,1692),0))
print('--1920 vs 2400 : panneau recale sur le lisere (2400 y973, 1920 y493)')
from PIL import ImageChops
def diff(a,b):
    d=ImageChops.difference(a,b).convert('L'); h=d.histogram(); tot=a.width*a.height
    return 'px>6: %.2f%%'%(100*sum(h[7:])/tot), d.point(lambda v:255 if v>24 else 0).getbbox()
for y in (493,):
    print(' lisere 1920',H.getpixel((200,y+4)),'2400',G.getpixel((200,977)))
    print(' zone 0..1140 sous lisere',diff(G.crop((0,985,1080,2125)),H.crop((0,505,1080,1645))))
    print(' onglets (bas 250px)',diff(G.crop((0,2150,1080,2400)),H.crop((0,1670,1080,1920))))
    print(' HUD 0..240',diff(G.crop((0,0,1080,240)),H.crop((0,0,1080,240))))
print('--global')
for n,im,box in (('ref',R,None),('jeu2400',G,None),('ref panneau',R,(0,678,1080,2102)),('jeu panneau',G,(0,973,1080,2400))):
    c=im.crop(box) if box else im
    s=c.resize((c.width//4,c.height//4)); q=s.quantize(6).convert('RGB')
    cols=sorted(q.getcolors(100),reverse=True); tot=s.width*s.height
    lum=sum(s.convert('L').getdata())/tot
    g=s.convert('L'); p=g.load(); dens=sum(1 for x in range(s.width-1) for y in range(s.height) if abs(p[x,y]-p[x+1,y])>20)/tot
    print(' ',n,'lum %.1f densite_bords %.3f'%(lum,dens),[(col,round(100*k/tot)) for k,col in cols])
