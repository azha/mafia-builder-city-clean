import os
from PIL import Image
D=os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
R=Image.open(D+'/reference-1080x2102.png').convert('RGB');G=Image.open(D+'/captures/decision-1080x2400.png').convert('RGB')
print(R.size,G.size)
def lisse(im,x,y):
    w=[im.getpixel((x,j)) for j in range(y-6,y+7)];return tuple(round(sum(p[i] for p in w)/len(w)) for i in range(3))
for x in (4,15,30,45,60,68,735,750,770,790,800,820,1000):
    print('x=%4d y=tapis+420  REF %s  JEU %s'%(x,lisse(R,x,1103),lisse(G,x,1366)))
# marge creme de carte, profil horizontal au milieu
for n,im,y,x0 in (('REF',R,1200,70),('JEU',G,1440,66)):
    print(n,'bord gauche carte',[im.getpixel((x,y)) for x in range(x0,x0+45,3)])
