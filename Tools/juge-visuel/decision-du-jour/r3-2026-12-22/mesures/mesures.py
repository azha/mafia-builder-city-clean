from PIL import Image
import os
from statistics import median
D=os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
R=Image.open(D+'/reference-1080x2102.png').convert('RGB'); G=Image.open(D+'/captures/decision-1080x2400.png').convert('RGB'); H=Image.open(D+'/captures/decision-1080x1920.png').convert('RGB')
print('ref',R.size,'jeu2400',G.size,'jeu1920',H.size,' echelle: largeur 1080 = 1080 (x1) ; y aligne par parties')
def med(im,x,y,r=3):
    p=[im.getpixel((i,j)) for i in range(x-r,x+r+1) for j in range(y-r,y+r+1)]
    return tuple(int(median(c[k] for c in p)) for k in range(3))
def ink(im,box,thr=40):
    c=im.crop(box); W,h=c.size; px=c.load()
    # fond = mediane des bords gauche/droit par ligne
    pts=[]
    for y in range(h):
        bg=[px[0,y],px[W-1,y]]
        for x in range(W):
            if min(sum(abs(px[x,y][k]-b[k]) for k in range(3)) for b in bg)>thr*3/2: pts.append((x,y))
    if not pts: return None
    xs=[p[0] for p in pts]; ys=[p[1] for p in pts]
    b=(box[0]+min(xs),box[1]+min(ys),box[0]+max(xs)+1,box[1]+max(ys)+1)
    return b,'w=%d h=%d cx=%d'%(b[2]-b[0],b[3]-b[1],(b[0]+b[2])//2)
def t(n,rb,gb,thr=40):
    print(n,'| ref',ink(R,rb,thr),'| jeu',ink(G,gb,thr))
t('ARGENT lib',(30,30,350,70),(20,22,350,52))
t('somme',(30,70,350,130),(30,62,350,108))
t('JOUR',(750,30,1060,68),(800,22,1060,52))
t('moment',(750,70,1060,135),(800,60,1060,108))
t('titre table',(20,740,1060,790),(20,1020,1040,1062))
t('TACTIQUE',(100,920,300,950),(150,1140,360,1180))
t('PORTEE',(140,1436,300,1466),(130,1718,300,1756))
t('moderee',(125,1516,330,1558),(125,1794,320,1834))
t('LIBRE',(790,1440,975,1476),(790,1754,975,1784))
t('small l1',(770,1485,995,1510),(770,1788,995,1814))
t('CTA titre',(70,1855,1010,1900),(60,2000,1020,2048))
t('CTA sous l1',(70,1925,1010,1962),(60,2056,1020,2092))
t('chiffre jeton',(850,1315,915,1365),(850,1650,915,1700),25)
def col(n,rp,gp):
    a=med(R,*rp); b=med(G,*gp); print('%-22s ref%s %s jeu%s %s delta%s'%(n,rp,a,gp,b,tuple(b[k]-a[k] for k in range(3))))
col('CTA haut',(200,1830),(200,1975)); col('CTA bas',(200,2030),(200,2115))
col('cachet',(640,845),(640,1108)); col('or lisere',(540,681),(540,976))
col('carte haut',(400,950),(400,1220)); col('carte bas',(400,1540),(400,1840))
col('pip plein',(168,1492),(171,1775)); col('bord carte ext',(84,1200),(82,1500))
col('feutre sous titre c',(540,810),(540,1080))
col('feutre droite',(900,1000),(900,1300)); col('feutre droite2',(1000,1200),(1000,1500)); col('feutre gauche',(30,1200),(30,1500))
col('feutre bas',(20,1900),(20,1930))
# ombre portee du panneau au-dessus du lisere (x=1000)
for d in (6,20,50,100):
    print('au-dessus lisere -%d: ref'%d,med(R,200,678-d),' jeu',med(G,200,973-d))
def edge(im,x0,y,col_=(176,141,62)):
    for x in range(x0,200):
        p=im.getpixel((x,y))
        if sum(abs(p[k]-col_[k]) for k in range(3))<60: return x
for dy in (2,30,60,90):
    print('coin panneau x a +%d: ref'%dy,edge(R,0,678+dy),'jeu',edge(G,0,973+dy))
# texture feutre : ecart type local
def sd(im,x,y,n=40):
    v=[sum(im.getpixel((i,y))) /3 for i in range(x,x+n)]
    dif=[abs(v[i+1]-v[i]) for i in range(n-1)]; return round(sum(dif)/len(dif),2)
print('grain feutre |diff| ref',sd(R,900,1100),sd(R,40,1400),' jeu',sd(G,900,1400),sd(G,40,1700))
def lum(c):
    f=lambda v: v/255/12.92 if v/255<=0.04045 else ((v/255+0.055)/1.055)**2.4
    return .2126*f(c[0])+.7152*f(c[1])+.0722*f(c[2])
def contrast(n,im,box):
    px=list(im.crop(box).getdata()); px.sort(key=lum)
    lo=px[len(px)//50]; hi=px[-len(px)//50]; mode=max(set(px),key=px.count)
    L=lambda a,b:(max(lum(a),lum(b))+.05)/(min(lum(a),lum(b))+.05)
    far=lo if L(lo,mode)>L(hi,mode) else hi
    print('contraste %-14s encre%s fond%s = %.2f:1'%(n,far,mode,L(far,mode)))
for n,rb,gb in [('CTA sous',(140,1930,940,1958),(90,2060,990,2090)),('jeton small',(790,1488,975,1508),(785,1790,980,1812)),('italique',None,(80,2180-295,1000,1928)),('onglets',None,(200,2320,890,2346)),('ligne small',(190,1715,890,1740),None)]:
    if rb: contrast('ref '+n,R,rb)
    if gb: contrast('jeu '+n,G,gb)
