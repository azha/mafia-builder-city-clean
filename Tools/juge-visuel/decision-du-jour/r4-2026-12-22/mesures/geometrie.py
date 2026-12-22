import os,statistics as st
from PIL import Image
D=os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
R=Image.open(D+'/reference-1080x2102.png').convert('RGB');G=Image.open(D+'/captures/decision-1080x2400.png').convert('RGB')
print(R.size,G.size)
def ink(im,box,pred):
    x0,y0,x1,y1=box;pts=[(x,y) for y in range(y0,y1) for x in range(x0,x1) if pred(im.getpixel((x,y)))]
    if not pts: return None
    xs=[p[0] for p in pts];ys=[p[1] for p in pts];return (min(xs),min(ys),max(xs)+1,max(ys)+1,'w=%d h=%d'%(max(xs)-min(xs)+1,max(ys)-min(ys)+1))
gold=lambda c:c[0]>190 and c[1]>150 and c[2]<150 and c[0]-c[2]>70
dark=lambda c:sum(c)/3<110
lum=lambda c:sum(c)/3>105
def p(n,rb,gb,pred): print(f'{n:28s} REF {ink(R,rb,pred)}  JEU {ink(G,gb,pred)}')
p('titre surtitre',(20,735,1060,790),(20,985,1060,1040),gold)
p('titre lettre C seule',(100,735,150,790),(45,985,82,1040),gold)
p('jeton piece (or)',(790,1250,975,1425),(790,1570,975,1736),lambda c:c[0]>110 and c[0]-c[2]>55)
p('chiffre 1',(850,1310,915,1375),(850,1625,915,1690),dark)
p('LIBRE',(760,1438,1010,1478),(760,1735,1010,1768),gold)
p('sous-texte jeton',(760,1484,1010,1575),(760,1770,1010,1855),lum)
p('pastille pleine portee1',(150,1470,185,1510),(155,1740,188,1775),lambda c:c[0]>110 and c[0]-c[1]>50 and c[1]<110)
p('CTA titre',(100,1850,990,1900),(100,1955,990,2010),dark)
p('CTA sous-titre l1',(60,1925,1020,1962),(60,2018,1020,2056),lambda c:c[0]<130 and c[2]<60)
p('PORTEE',(135,1435,280,1470),(135,1700,285,1736),lambda c:sum(c)/3<170)
p('moderee',(135,1518,290,1558),(135,1778,290,1812),lambda c:sum(c)/3<130)
p('TACTIQUE',(105,920,260,950),(100,1180,235,1212),lambda c:c[0]>90 and sum(c)/3<190)
p('losange coin',(155,872,205,918),(135,1130,190,1175),lambda c:c[0]>90 and sum(c)/3<150)
p('cachet',(600,775,750,915),(600,1020,750,1160),lambda c:c[0]>90 and c[0]-c[1]>60 and c[2]<80)
# couleurs texte
def darkest(im,box,key):
    px=[im.getpixel((x,y)) for y in range(box[1],box[3]) for x in range(box[0],box[2])]
    px.sort(key=key);s=px[:max(5,len(px)//40)]
    return tuple(int(st.median(c[i] for c in s)) for i in range(3))
def L(c):
    f=lambda v:(v/255/12.92) if v/255<=.04045 else ((v/255+.055)/1.055)**2.4
    return .2126*f(c[0])+.7152*f(c[1])+.0722*f(c[2])
def CR(a,b):
    x,y=sorted([L(a),L(b)],reverse=True);return round((x+.05)/(y+.05),2)
def txt(n,rb,rbg,gb,gbg,lightink=False):
    k=(lambda c:-sum(c)) if lightink else (lambda c:sum(c))
    for tag,im,b,bg in (('REF',R,rb,rbg),('JEU',G,gb,gbg)):
        i=darkest(im,b,k);g=im.getpixel(bg);print(n,tag,'encre',i,'fond',g,'contraste',CR(i,g))
txt('sous-texte jeton',(780,1488,990,1565),(775,1530),(780,1775,990,1848),(775,1810),True)
txt('CTA sous-titre',(140,1930,940,1958),(100,1945),(90,2022,990,2048),(70,2035))
txt('TACTIQUE',(115,924,245,944),(100,935),(110,1185,220,1206),(100,1200))
# positions relatives au haut du tapis
print('--- y relatifs au haut du tapis (ref 680, jeu 943)')
