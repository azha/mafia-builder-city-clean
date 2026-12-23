import os,statistics as st
from PIL import Image
D=os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
R=Image.open(D+'/reference-1080x2102.png').convert('RGB');G=Image.open(D+'/captures/decision-1080x2400.png').convert('RGB')
print(R.size,G.size)
def med(im,x,y,r=3):
    px=[im.getpixel((i,j)) for i in range(x-r,x+r+1) for j in range(y-r,y+r+1)]
    return tuple(int(st.median(p[c] for p in px)) for c in range(3))
def cmp(n,rp,gp,r=3):
    a=med(R,*rp,r);b=med(G,*gp,r);print(f'{n:34s} ref{rp} {a}  jeu{gp} {b}  d={tuple(b[i]-a[i] for i in range(3))}')
# controle positif
cmp('CTRL or bordure tapis',(540,682),(540,948),2)
cmp('CTRL cachet rouge',(640,845),(640,1092))
# feutre : memes positions relatives au haut du tapis (683 / 943)
for x in (20,45,60,740,800,900,1000,1060):
  for dy in (120,300,500,700,850):
    cmp(f'feutre x={x} dy={dy}',(x,683+dy),(x,943+dy))
print('-- marge carte (entre bord brun et filet or)')
cmp('marge bas',(400,1592),(400,1846),2)
cmp('marge gauche mi',(86,1200),(83,1440),2)
cmp('marge haut',(400,848),(400,1103),2)
cmp('fond carte bas',(400,1540),(400,1795))
cmp('fond carte haut',(400,940),(400,1190))
