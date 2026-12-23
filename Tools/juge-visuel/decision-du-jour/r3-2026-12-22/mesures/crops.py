from PIL import Image
import os
D=os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
R=Image.open(D+'/reference-1080x2102.png').convert('RGB'); G=Image.open(D+'/captures/decision-1080x2400.png').convert('RGB')
print('ref',R.size,'jeu',G.size)
def pair(name,br,bg,s=1):
    a=R.crop(br); b=G.crop(bg)
    W=a.width+b.width+20; H=max(a.height,b.height)
    c=Image.new('RGB',(W,H),(255,0,255)); c.paste(a,(0,0)); c.paste(b,(a.width+20,0))
    c.resize((int(W*s),int(H*s))).save(D+'/mesures/crop_%s.png'%name)
pair('hud',(0,0,1080,260),(0,0,1080,260),0.9)
pair('top_card',(60,720,760,960),(60,990,760,1230),1.4)
pair('card_bottom',(60,1380,1080,1610),(60,1650,1080,1880),1)
pair('jeton',(760,1250,1000,1580),(760,1590,1000,1880),2)
