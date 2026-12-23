import os
from PIL import Image
D=os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
def load(n):
    im=Image.open(os.path.join(D,n)).convert('RGB'); print(n,'taille',im.size); return im
R='reference-1080x2102.png'; A='captures/menu-plus-1080x1920.png'; B='captures/menu-plus-1080x2400.png'
def med(im,box):
    px=list(im.crop(box).getdata()); return tuple(sorted(p[i] for p in px)[len(px)//2] for i in range(3))
def lum(c):
    f=lambda v:(v/255/12.92) if v/255<=0.04045 else (((v/255)+0.055)/1.055)**2.4
    return 0.2126*f(c[0])+0.7152*f(c[1])+0.0722*f(c[2])
def cr(a,b):
    x,y=sorted([lum(a),lum(b)],reverse=True); return (x+0.05)/(y+0.05)
