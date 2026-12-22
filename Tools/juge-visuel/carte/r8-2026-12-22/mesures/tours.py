# tours claires (.q .tour) : max de luminance du liseré dans une fenetre autour de chaque tour de la ref ; meme point ville dans le jeu
from lib import *
def whites(im,cx,cy,r=20):
    return sum(1 for p in im.crop((cx-r,cy-r,cx+r,cy+r)).getdata() if p[0]>150 and p[2]>170 and p[2]>=p[0])
def run(rk,ck,d,pts):
    R=op(rk);C=op(ck)
    for x,y in pts:
        print((x,y),'ref px_clairs',whites(R,x,y),'| jeu',whites(C,round(1.0225*x+d[0]),round(1.0225*y+d[1])),'| fond ref int',med(R,x,y,3),'jeu',med(C,round(1.0225*x+d[0]),round(1.0225*y+d[1]),3))
run('r','c',(-12,8),[(820,1378),(1046,1405),(340,1642),(596,1565),(494,1725),(705,1679),(301,1856),(82,1915),(111,2032)])
run('rv','v',(-26,8),[(558,660),(1010,712),(110,1034),(328,1262),(325,1373)])
