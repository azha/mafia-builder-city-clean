# carte des ecarts : ref recalee (fit.py) contre capture, |diff| x3
import sys; from lib import *
from PIL import ImageChops
for rk,ck,d,out in (('r','c',(-12,8),'diff_ville'),('rv','v',(-26,8),'diff_zoom')):
    R=op(rk); C=op(ck); s=1.0225
    W=R.transform(C.size,Image.AFFINE,(1/s,0,-d[0]/s,0,1/s,-d[1]/s),2)
    ImageChops.difference(W,C).point(lambda v:v*3).crop((0,232,1080,2152)).save(sys.argv[1]+'/'+out+'.png')
