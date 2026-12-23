from PIL import Image
import sys,os
D=os.path.dirname(os.path.abspath(__file__))+'/..'
def o(p):
    im=Image.open(D+'/'+p).convert('RGB'); print(p,im.size); return im
R=o('reference-1080x2102.png'); C=o('reference-chez-vous-1080x2102.png'); P=o('reference-presence-1080x2102.png')
G=o('captures/carte-1080x2400.png'); Z=o('captures/chez-vous-1080x2400.png'); S=o('captures/carte-1080x1920.png')
def pair(a,ba,b,bb,name,k=3):
    x=a.crop(ba);y=b.crop(bb)
    x=x.resize((x.width*k,x.height*k),0);y=y.resize((y.width*k,y.height*k),0)
    c=Image.new('RGB',(max(x.width,y.width),x.height+y.height+10),(255,0,255)); c.paste(x,(0,0)); c.paste(y,(0,x.height+10)); c.save(D+'/mesures/'+name)
pair(R,(0,420,720,730),G,(0,430,720,740),'z-labels.png',2)
pair(R,(0,0,1080,232),G,(0,0,1080,232),'z-hud.png',1)
pair(P,(720,1520,1080,1780),G,(720,1580,1080,1840),'z-lisiere.png')
pair(P,(300,1320,780,1460),G,(300,1380,780,1500),'z-marne.png')
pair(C,(0,1650,1080,2085),Z,(0,1780,1080,2130),'z-card.png',1)
