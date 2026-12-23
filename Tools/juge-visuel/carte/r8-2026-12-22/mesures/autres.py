from lib import *
from PIL import ImageChops
c=op('c');c9=op('c9');r=op('r')
for k,im,b in (('2400',c,(0,2040,330,2150)),('1920',c9,(0,1560,330,1670))):
    a=im.crop(b);M=Image.new('L',a.size);M.putdata([255 if max(abs(p[0]-56),abs(p[1]-61),abs(p[2]-75))<6 else 0 for p in a.getdata()])
    x0,y0,x1,y1=M.getbbox(); f=med(im,b[0]+x0+20,b[1]+y0+20,4)
    print('bouton',k,(x0+b[0],y0+b[1],x1+b[0],y1+b[1]),'wxh',(x1-x0,y1-y0),'fond',f,'CR blanc %.1f'%cr((255,255,255),f))
print('bandes 1920',med(c9,60,900,20),med(c9,1020,900,20),'bords carte : x gauche', next(x for x in range(1080) if sum(abs(a-b) for a,b in zip(c9.getpixel((x,1000)),c9.getpixel((60,1000))))>8))
for n,k,box in (('LE PORT ref','r',(755,250,940,290)),('LE PORT jeu','c',(765,262,945,305))):
    im=op(k).crop(box);p=sorted(im.getdata(),key=lum);print(n,'encre',p[int(len(p)*.93)],'fond',p[len(p)//2],'CR %.1f'%cr(p[int(len(p)*.93)],p[len(p)//2]))
def glob(im,tag):
    s=list(im.resize((270,im.height//4),1).getdata());print(tag,'lum_moy %.4f'%(sum(map(lum,s))/len(s)))
glob(r.crop((0,900,1080,1300)),'bande fleuve ref');glob(c.crop((0,928,1080,1337)),'bande fleuve jeu')
