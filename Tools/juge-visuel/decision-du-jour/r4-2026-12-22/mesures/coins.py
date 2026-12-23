import os
from PIL import Image
D=os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
R=Image.open(D+'/reference-1080x2102.png').convert('RGB')
for f,top in (('decision-1080x2400',943),('decision-1080x1920',463)):
    G=Image.open(D+'/captures/'+f+'.png').convert('RGB');print(f,G.size)
    for x in (4,12,1068):
        print(' x=%d'%x,[(dy,G.getpixel((x,top+dy))) for dy in (-20,-8,-2,4,12,25,40)])
    # or present sur l arc ?
    for x in (8,20,35,60,100):
        g=[y for y in range(top-4,top+120) if all(abs(a-b)<=12 for a,b in zip(G.getpixel((x,y)),(176,141,62)))]
        print(' or JEU x=%d : %d px'%(x,len(g)),g[:2])
print('REF',R.size)
for x in (8,20,35,60,100):
    g=[y for y in range(676,800) if all(abs(a-b)<=12 for a,b in zip(R.getpixel((x,y)),(176,141,62)))]
    print(' or REF x=%d : %d px'%(x,len(g)),g[:2])
G=Image.open(D+'/captures/decision-1080x2400.png').convert('RGB')
G.crop((0,0,1080,260)).save(D+'/mesures/z-hud.png');G.crop((0,2140,1080,2360)).save(D+'/mesures/z-onglets.png')
