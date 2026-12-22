"""Ombre amplifiée (image témoin), inclinaison carte, cachet/ruban, filet de bande."""
from lib import *
R,A=load()
S='/home/erutheone/.cache/claude-tmp/claude-1000/s/576917120918/scratchpad'
def amp(c): return c.point(lambda v:min(255,v*4))
a=amp(R.crop((0,780,1080,1800)));b=amp(A.crop((0,1033,1080,2053)))
c=Image.new('RGB',(2180,1020),(255,0,255));c.paste(a,(0,0));c.paste(b,(1100,0));c.resize((1635,765)).save(S+'/amp.png')
def top(im,x,y0,y1):
    for y in range(y0,y1):
        if cream(im.getpixel((x,y))): return y
for n,im,y0 in (('ref',R,815),('jeu',A,1065)):
    t1,t2=top(im,150,y0,y0+70),top(im,550,y0,y0+70)
    import math;print(n,'haut carte y@150',t1,'y@550',t2,'angle',round(math.degrees(math.atan2(t2-t1,400)),2))
red=lambda p:p[0]>100 and p[1]<80 and p[0]-p[1]>60
a=bbox(R,(590,740,760,930),red);b=bbox(A,(590,995,760,1180),red);print('cachet ref',a,'jeu',b)
for n,im,box in (('ref',R,(611,745,741,795)),('jeu',A,(611,993,741,1045))):
    g=bbox(im,box,gold);print(n,'encre or du ruban au-dessus du cachet',g)
# filet de séparation de la carte : x=400
for n,im,y0,y1,t in (('ref',R,1350,1450,837),('jeu',A,1630,1720,1090)):
    col=[(y,sum(im.getpixel((400,y)))) for y in range(y0,y1)];y,_=min(col,key=lambda q:q[1])
    print(n,'filet carte y',y,'depuis haut carte',y-t,im.getpixel((400,y)))
