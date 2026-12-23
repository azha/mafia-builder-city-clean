from PIL import Image
import os,statistics
D=os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
N=dict(r='reference-1080x2102.png',rv='reference-chez-vous-1080x2102.png',rp='reference-presence-1080x2102.png',
 c='captures/carte-1080x2400.png',c9='captures/carte-1080x1920.png',v='captures/chez-vous-1080x2400.png',v9='captures/chez-vous-1080x1920.png')
def op(k):
    im=Image.open(os.path.join(D,N[k])).convert('RGB'); print('#',N[k],im.size); return im
def med(im,x,y,r=4):
    p=list(im.crop((x-r,y-r,x+r+1,y+r+1)).getdata()); return tuple(int(statistics.median(c)) for c in zip(*p))
def lum(c):
    f=lambda v: v/12.92 if v<=10.3 else ((v/255+.055)/1.055)**2.4
    f=lambda v: (v/255)/12.92 if v/255<=.04045 else ((v/255+.055)/1.055)**2.4
    return .2126*f(c[0])+.7152*f(c[1])+.0722*f(c[2])
def cr(a,b):
    x,y=sorted([lum(a),lum(b)],reverse=True); return (x+.05)/(y+.05)
