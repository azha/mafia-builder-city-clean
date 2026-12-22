import os
from PIL import Image
D=os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
R=Image.open(D+'/reference-1080x2102.png').convert('RGB');G=Image.open(D+'/captures/decision-1080x2400.png').convert('RGB')
print(R.size,G.size)
def ink(im,b):
    pts=[(x,y) for y in range(b[1],b[3]) for x in range(b[0],b[2]) if sum(im.getpixel((x,y)))/3<110]
    xs=[p[0] for p in pts];ys=[p[1] for p in pts];return (min(xs),min(ys),max(xs),max(ys),'h=%d'%(max(ys)-min(ys)+1))
print('D du titre carte REF',ink(R,(200,1040,235,1095)),'JEU',ink(G,(174,1365,212,1420)))
for n,im,y0 in (('REF',R,1390),('JEU',G,1650)):
    best=min(((sum(im.getpixel((400,y))),y) for y in range(y0,y0+40)));print(n,'filet separateur x=400 y=%d'%best[1],im.getpixel((400,best[1])))
