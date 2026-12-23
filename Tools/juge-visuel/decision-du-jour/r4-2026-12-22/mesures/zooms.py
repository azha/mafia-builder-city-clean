import os
from PIL import Image
D=os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
R=Image.open(D+'/reference-1080x2102.png').convert('RGB');G=Image.open(D+'/captures/decision-1080x2400.png').convert('RGB')
print(R.size,G.size)
def pair(n,br,bg,z):
    a=R.crop(br);b=G.crop(bg);c=Image.new('RGB',(a.width+b.width+6,max(a.height,b.height)),(255,0,255))
    c.paste(a,(0,0));c.paste(b,(a.width+6,0));c.resize((c.width*z,c.height*z),Image.NEAREST).save(D+'/mesures/'+n+'.png')
pair('z-cartecoin',(70,1520,170,1610),(70,1780,170,1870),6)
pair('z-ctacoin',(30,1795,120,1850),(20,1868,110,1923),8)
pair('z-ctabas',(30,2000,120,2062),(20,2085,110,2147),8)
pair('z-droite',(980,680,1080,800),(980,940,1080,1060),5)
