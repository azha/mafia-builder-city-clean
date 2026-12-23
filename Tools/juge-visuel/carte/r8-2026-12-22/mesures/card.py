# plaque etat 2 et bouton : boites, couleurs, lignes de texte, tampon
from lib import *
R=op('rv'); C=op('v')
def brd(im,x,y0,y1,f):
    ys=[y for y in range(y0,y1) if f(im.getpixel((x,y)))]; return (ys[0],ys[-1]) if ys else None
gold=lambda p: p[0]>70 and p[0]>p[2]+25 and p[1]>p[2]+12
def hbrd(im,y):
    xs=[x for x in range(0,1080) if gold(im.getpixel((x,y)))]; return (xs[0],xs[-1])
print('plaque x (bords)  ref',hbrd(R,1900-200+300),'jeu',hbrd(C,2075))
print('plaque y (x=600)  ref',brd(R,600,1600,2095,gold),'jeu',brd(C,600,1700,2140,gold))
for dx,dy,tag in ((45,20,'haut-gauche'),(560,250,'centre-bas'),(940,340,'bas-droite')):
    pass
for n,a,b in (('fond haut',(600,1700),(600,1780)),('fond milieu',(625,1900),(645,1965)),('fond bas',(900,2030),(900,2095)),('fond bas-g',(500,2040),(500,2100)),('tampon fond',(665,1810),(690,1880))):
    print(n,'ref',med(R,*a,3),'jeu',med(C,*b,3))
def lines(im,x0,x1,y0,y1):
    out=[];st=None
    for y in range(y0,y1):
        k=sum(1 for p in im.crop((x0,y,x1,y+1)).getdata() if p[0]>130 and p[1]>110)
        if k and st is None: st=y
        if not k and st is not None: out.append((st,y-st)); st=None
    return out
print('lignes texte (y,h) ref',lines(R,70,615,1690,2055),'\n jeu',lines(C,64,635,1765,2110))
print('tampon lignes ref',lines(R,690,960,1800,1940),'\n jeu',lines(C,710,975,1870,2010))
def gbox(im,box):
    a=im.crop(box); M=Image.new('L',a.size); M.putdata([255 if (abs(p[0]-242)<12 and abs(p[1]-201)<12 and abs(p[2]-107)<14) else 0 for p in a.getdata()]); b=M.getbbox(); return tuple(v+box[i%2] for i,v in enumerate(b))
print('tampon bbox ref',gbox(R,(630,1760,1030,1975)),'jeu',gbox(C,(660,1825,1035,2045)))
