import os
from PIL import Image, ImageDraw
D=os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
R=Image.open(D+'/reference-1080x2102.png').convert('RGB');G=Image.open(D+'/captures/decision-1080x2400.png').convert('RGB')
print(R.size,G.size)
def pair(name,br,bg,z=1):
    a=R.crop(br);b=G.crop(bg)
    c=Image.new('RGB',(a.width+b.width+20,max(a.height,b.height)),(255,0,255))
    c.paste(a,(0,0));c.paste(b,(a.width+20,0))
    c.resize((int(c.width*z),int(c.height*z))).save(D+'/mesures/'+name+'.png')
pair('p-titre',(0,660,1080,920),(0,925,1080,1185))
pair('p-coin',(0,660,200,820),(0,925,200,1085),3)
pair('p-carte',(40,830,760,1620),(40,1080,760,1870))
pair('p-jeton',(740,1240,1030,1600),(740,1560,1030,1920),2)
pair('p-cta',(0,1780,1080,2080),(0,1855,1080,2155))
