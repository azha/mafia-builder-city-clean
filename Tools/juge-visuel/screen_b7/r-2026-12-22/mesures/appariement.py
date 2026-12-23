#!/usr/bin/env python3
# contrôle des références + appariement capture <-> cadre (corrélation de gradient, zone sous le HUD)
import os
from PIL import Image, ImageChops, ImageFilter, ImageStat
M=os.path.dirname(os.path.abspath(__file__)); V=os.path.dirname(os.path.dirname(M)); P=os.path.join(os.path.dirname(V),'planches-client2-2026-12-22')
def op(p):
    im=Image.open(p).convert('RGB'); print('lu',os.path.basename(p),im.size); return im
C={i:op(f'{M}/cadre-{i}.png') for i in (131,132,133,134,135,136,137,143,150,151,152,153)}
for n,i in (('reference-1080x2102.png',131),('reference-vocabulaire-1080x2102.png',143)):
    r=op(f'{V}/{n}'); d=ImageChops.difference(r,C[i]).convert('L')
    print(f'CONTROLE {n} vs cadre {i}: moyenne {ImageStat.Stat(d).mean[0]:.3f}  pixels>8 : {sum(d.histogram()[9:])/(r.width*r.height):.3%}')
def sig(im,y0,y1):
    return im.crop((0,y0,1080,y1)).convert('L').filter(ImageFilter.FIND_EDGES).filter(ImageFilter.GaussianBlur(5)).resize((270,(y1-y0)//4))
def corr(a,b):
    x=list(a.getdata()); y=list(b.getdata()); n=len(x); mx=sum(x)/n; my=sum(y)/n
    return sum((p-mx)*(q-my) for p,q in zip(x,y))/((sum((p-mx)**2 for p in x)*sum((q-my)**2 for q in y))**.5)
for v in ('Vide','Pistes','Acteurs'):
    c=op(f'{P}/E12_Dossier_{v}_1080x2400.png')
    s={}
    for i,r in C.items():
        # meilleur décalage vertical +-200 px
        s[i]=max((corr(sig(c,260+d,1700+d),sig(r,260,1700)),d) for d in range(-200,201,20))
    o=sorted(s.items(),key=lambda t:-t[1][0])
    print(v,'  '.join(f'{i}:{a:.3f}(dy{d})' for i,(a,d) in o))
