# La Lisiere : blocs vs rues (percentiles de luminance dans une fenetre commune, lumieres exclues)
from lib import *
def stats(im,box):
    p=[c for c in im.crop(box).getdata() if not (c[0]>150 and c[0]-c[2]>50)]
    p.sort(key=lum); n=len(p); med_=lambda a:tuple(sorted(x[i] for x in a)[len(a)//2] for i in range(3))
    rue=med_(p[n//20:n//7]); bloc=med_(p[n*55//100:n*85//100]); return rue,bloc
def m(tag,k,box,s=None,d=None):
    im=op(k)
    if s: box=tuple(round(s*v+d[i%2]) for i,v in enumerate(box))
    r,b=stats(im,box); print(tag,box,'rue',r,'bloc',b,'CR bloc/rue %.2f'%cr(r,b))
m('ville REF presence','rp',(770,1690,880,1740)); m('ville JEU','c',(770,1690,880,1740),1.0225,(-12,8))
m('ville REF #22','r',(770,1690,880,1740))
m('zoom REF','rv',(620,1240,800,1360)); m('zoom JEU','v',(620,1240,800,1360),1.0225,(-26,8))
m('zoom REF b','rv',(440,1080,520,1200)); m('zoom JEU b','v',(440,1080,520,1200),1.0225,(-26,8))
m('TEMOIN verre REF','rv',(800,770,950,880)); m('TEMOIN verre JEU','v',(800,770,950,880),1.0225,(-26,8))
