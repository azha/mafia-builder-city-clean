import os
from PIL import Image, ImageChops, ImageStat
D=os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
def ouvre(n):
    p={'ref':'ecran-canon-propre.png','a':'captures/district-1080x2400.png','b':'captures/district-1080x1920.png'}[n]
    i=Image.open(os.path.join(D,p)).convert('RGB'); print('ouvert',p,i.size); return i
def med(i,x0,y0,x1,y1):
    return tuple(int(v) for v in ImageStat.Stat(i.crop((x0,y0,x1,y1))).median)
def lum(c):
    f=lambda v:(v/255/12.92) if v/255<=0.04045 else (((v/255)+0.055)/1.055)**2.4
    return 0.2126*f(c[0])+0.7152*f(c[1])+0.0722*f(c[2])
def cr(a,b):
    l=sorted([lum(a),lum(b)],reverse=True); return round((l[0]+0.05)/(l[1]+0.05),2)
