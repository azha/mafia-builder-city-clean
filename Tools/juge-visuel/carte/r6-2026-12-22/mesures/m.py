import os,sys,statistics as st,re,math
from PIL import Image,ImageChops,ImageDraw
D=os.path.dirname(os.path.abspath(__file__))+'/..'
def o(p):
    im=Image.open(D+'/'+p).convert('RGB'); print('  ouvre',p,im.size); return im
R=o('reference-1080x2102.png'); C=o('reference-chez-vous-1080x2102.png'); P=o('reference-presence-1080x2102.png')
G=o('captures/carte-1080x2400.png'); S=o('captures/carte-1080x1920.png'); Z=o('captures/chez-vous-1080x2400.png'); Y=o('captures/chez-vous-1080x1920.png')
H='/home/erutheone/project/atelier3d-mafia/ecrans-brennar-6.html'
s=open(H,encoding='utf-8').read(); I=[m.start() for m in re.finditer(r'<div class="cadre">',s)]
seg=s[I[22]:I[23]]
# reperes: px = o + u*s
def slice_(vb,x0,y0,w,h):
    k=max(w/vb[2],h/vb[3]); return (k, x0+(w-vb[2]*k)/2-vb[0]*k, y0+(h-vb[3]*k)/2-vb[1]*k)
F={'R':slice_((0,0,300,520),3.6,219,1072.8,1866),'G':slice_((0,0,300,520),0,232,1080,1920),'S':slice_((0,0,300,520),0,232,1080,1440)}
F['R']=(3.612,-2.3,219.0); F['P']=F['R']  # ajuste sur les ponts mesures (10)
F['C']=slice_((150,260,150,260),3.6,219,1072.8,1866); F['Z']=slice_((150,260,150,260),0,232,1080,1920); F['Y']=slice_((150,260,150,260),0,232,1080,1440)
F['Z']=(F['Z'][0],F['Z'][1]+13.5,F['Z'][2])  # pont mesure en Z (10)
IM=dict(R=R,P=P,C=C,G=G,S=S,Z=Z,Y=Y)
def px(n,u,v): k,ox,oy=F[n]; return (ox+u*k, oy+v*k)
def med(im,x,y,r=3):
    x,y=int(round(x)),int(round(y)); d=list(im.crop((x-r,y-r,x+r+1,y+r+1)).getdata()); return tuple(int(st.median(c)) for c in zip(*d))
def lum(c):
    f=lambda v:(v/255/12.92) if v/255<=.04045 else ((v/255+.055)/1.055)**2.4
    return .2126*f(c[0])+.7152*f(c[1])+.0722*f(c[2])
def cr(a,b):
    a,b=lum(a),lum(b); return (max(a,b)+.05)/(min(a,b)+.05)
def block(n,u,v,r=4):  # mediane d'une fenetre: ecarte rues/points
    return med(IM[n],*px(n,u,v),r=r)
