from PIL import Image, ImageDraw
D='..'
r=Image.open(D+'/reference-1080x2102.png').convert('RGB')
c=Image.open(D+'/captures/carte-1080x2400.png').convert('RGB')
r2=Image.open(D+'/reference-chez-vous-1080x2102.png').convert('RGB')
c2=Image.open(D+'/captures/chez-vous-1080x2400.png').convert('RGB')
p=Image.open(D+'/reference-presence-1080x2102.png').convert('RGB')
for n,i in [('r',r),('c',c),('r2',r2),('c2',c2),('p',p)]: print(n,i.size)
S=1.0225; 
def cap(x,y): return (round(x*S-12), round(y*S+8))
def pair(name,box,a=r,b=c,f=cap,z=2):
    x0,y0,x1,y1=box; A=a.crop(box); B=b.crop(f(x0,y0)+f(x1,y1)).resize(A.size)
    W,H=A.size; o=Image.new('RGB',(W*2+10,H),(255,0,255)); o.paste(A,(0,0)); o.paste(B,(W+10,0))
    o.resize((o.width*z,o.height*z)).save(name)
pair('p_tours.png',(560,1500,740,1760),z=2)
pair('p_verre.png',(780,1330,1070,1440),z=2)
pair('p_label.png',(0,1840,360,1990),z=2)
pair('p_lis.png',(740,1520,1070,1760),z=2)
g=lambda x,y:(x,y)
o=Image.new('RGB',(1090,800),(255,0,255)); o.paste(r2.crop((300,800,840,1600)),(0,0)); o.paste(c2.crop((280,800,830,1600)),(540,0)); o.save('p_bord.png')
