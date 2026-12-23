# 02 — bornes verticales/horizontales de la zone carte dans chaque image
from PIL import Image
import os
D=os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
def op(rel):
    im=Image.open(os.path.join(D,rel)).convert('RGB'); print('OUVERT %-46s %s'%(rel,im.size)); return im
def scan_rows(im,label,bg=None):
    px=im.load(); w,h=im.size
    rows=[]
    for y in range(h):
        s=[px[x,y] for x in range(0,w,8)]
        mn=min(min(c) for c in s); mx=max(max(c) for c in s)
        rows.append((mn,mx))
    # ligne "unie" = ecart max-min faible et couleur proche du bord
    print('--',label)
    first=None;last=None
    for y in range(h):
        mn,mx=rows[y]
        uni = (mx-mn)<=12
        if not uni and first is None: first=y
        if not uni: last=y
    print('   premiere ligne NON unie y=%s ; derniere y=%s'%(first,last))
    for y in [first-2,first-1,first,first+1,first+2,last-2,last-1,last,last+1,last+2]:
        if 0<=y<h: print('      y=%4d min=%3d max=%3d  px(540)=%s px(8)=%s'%(y,rows[y][0],rows[y][1],px[540,y],px[8,y]))
    return first,last
cap=op('captures/hors-chrome-2026-12-21.png')
sc=op('captures/sous-chrome-2026-09-26.png')
ref=op('reference-1080x2102.png')
scan_rows(cap,'hors-chrome')
scan_rows(sc,'sous-chrome')
scan_rows(ref,'reference #22')
