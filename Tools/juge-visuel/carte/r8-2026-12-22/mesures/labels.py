# encre des noms (cap/bbox), cerne (part de l'anneau 2-4 px qui est quasi noir), contraste encre/anneau
from lib import *
from PIL import ImageFilter,ImageChops
ims={k:op(k) for k in ('r','rp','c','rv','v')}
def m(k,box,gold=False):
    a=ims[k].crop(box); W,H=a.size; px=list(a.getdata())
    if gold: ink=[255 if (p[0]>170 and p[1]>135 and p[2]<160 and p[0]-p[2]>60) else 0 for p in px]
    else: ink=[255 if (p[0]>120 and p[2]>110 and 0<=p[0]-p[2]<75 and p[0]>=p[1]) else 0 for p in px]
    M=Image.new('L',a.size); M.putdata(ink)
    ring=ImageChops.subtract(M.filter(ImageFilter.MaxFilter(9)),M.filter(ImageFilter.MaxFilter(3)))
    R=[p for p,q in zip(px,ring.getdata()) if q]; I=[p for p,q in zip(px,ink) if q]
    dark=sum(1 for p in R if max(p)<28)/len(R)
    top=sorted(I,key=lum)[int(len(I)*.8)]
    med_=sorted(R,key=lum)[len(R)//2]
    return 'bbox=%s w=%d h=%d n=%d encre=%s anneau_med=%s noir=%.0f%% CR=%.1f'%(M.getbbox(),M.getbbox()[2]-M.getbbox()[0],M.getbbox()[3]-M.getbbox()[1],len(I),top,med_,100*dark,cr(top,med_))
L=[('colonne','r',(60,670,310,718),(55,704,305,748)),('hautes','r',(408,662,750,712),(415,698,752,744)),
('treillis','r',(55,1355,290,1388),(50,1403,285,1436)),('verre','r',(828,1335,1010,1418),(842,1383,1020,1466)),
('pontgris','r',(795,1875,998,1928),(805,1930,1008,1990)),('friches','r',(405,1890,650,1948),(408,1945,652,2007)),
('depot','r',(820,895,1020,945),(830,930,1032,982)),('saintbrand','r',(65,900,312,945),(60,938,308,980)),
('marne','rp',(405,1372,700,1408),(415,1420,695,1456))]
for n,k,b1,b2 in L:
    print(n,'REF',m(k,b1,n=='marne')); print(n,'JEU',m('c',b2))
