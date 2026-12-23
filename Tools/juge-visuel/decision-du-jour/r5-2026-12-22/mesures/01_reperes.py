"""Tailles, repères panneau (haut de l'arc or), diff 2400/1920, crops natifs."""
import sys
from PIL import Image, ImageChops
R=Image.open('reference-1080x2102.png').convert('RGB');A=Image.open('captures/decision-1080x2400.png').convert('RGB');B=Image.open('captures/decision-1080x1920.png').convert('RGB')
print('tailles',R.size,A.size,B.size)
def gold(p): return p[0]>140 and 110<p[1]<180 and p[2]<100
for n,im in (('ref',R),('j2400',A),('j1920',B)):
    ys=[y for y in range(400,im.height-200) if gold(im.getpixel((540,y)))]
    print(n,'arc or x=540',ys[:14])
for off in (480,):
    a=A.crop((0,943,1080,2150));b=B.crop((0,943-off,1080,2150-off))
    d=ImageChops.difference(a,b).convert('L');h=d.histogram()
    print('diff panneau 2400 vs 1920 offset',off,'bbox',d.point(lambda v:255 if v>6 else 0).getbbox(),'px>6:',sum(h[7:]))
if len(sys.argv)>1:
    S=sys.argv[1]
    R.crop((0,640,1080,2102)).save(S+'/r_bas.png')
    A.crop((0,920,1080,2200)).save(S+'/j_bas.png')
