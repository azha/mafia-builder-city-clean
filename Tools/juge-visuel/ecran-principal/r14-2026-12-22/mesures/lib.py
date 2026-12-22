from PIL import Image, ImageChops, ImageStat, ImageFilter
import statistics as st
D='..'
def op(f):
    im=Image.open(f'{D}/{f}').convert('RGB'); print('ouvre',f,im.size); return im
def R(): return op('ecran-canon-propre.png')
def A(): return op('captures/district-1080x1920.png')
def B(): return op('captures/district-1080x2400.png')
def L(c):
    f=lambda v:(v/255)/12.92 if v/255<=.04045 else ((v/255+.055)/1.055)**2.4
    return .2126*f(c[0])+.7152*f(c[1])+.0722*f(c[2])
def cr(a,b):
    x,y=sorted([L(a),L(b)],reverse=True); return (x+.05)/(y+.05)
def med(im,box):
    px=list(im.crop(box).getdata()); return tuple(int(st.median(p[i] for p in px)) for i in range(3))
def ink(im,box,pred):
    c=im.crop(box); W,H=c.size; px=c.load()
    s=[(x,y) for y in range(H) for x in range(W) if pred(px[x,y])]
    xs=[p[0] for p in s]; ys=[p[1] for p in s]
    return (box[0]+min(xs),box[1]+min(ys),box[0]+max(xs)+1,box[1]+max(ys)+1)
