# contour or de la Lisiere (etat 2) : position, epaisseur, lueur ; comparaison apres ajustement
from lib import *
R=op('rv'); C=op('v')
G=lambda p: abs(p[0]-242)<14 and abs(p[1]-201)<14 and abs(p[2]-107)<16
def run(im,x0,y0,dx,dy,n):
    st=None
    for i in range(n):
        g=G(im.getpixel((x0+dx*i,y0+dy*i)))
        if g and st is None: st=i
        if not g and st is not None:
            if i-st>5: return (x0+dx*st+y0*0 if dx else y0+st, i-st)
            st=None
    return None
T=lambda x,y:(round(1.0225*x-26),round(1.0225*y+8))
devs=[]
for side,xs in (('haut',(500,560,620,680,760,840,900,960,1010)),('bas',(470,560,660,760,860,960,1040))):
    for x in xs:
        rng=(820,1010) if side=='haut' else (1350,1470)
        a=run(R,x,rng[0],0,1,rng[1]-rng[0]); b=run(C,T(x,0)[0],round(1.0225*rng[0]+8),0,1,int(1.0225*(rng[1]-rng[0])))
        if a and b:
            pred=1.0225*(a[0]+a[1]/2)+8; got=b[0]+b[1]/2; print(side,'x_ref',x,'ref y=%d ep=%d'%a,'jeu y=%d ep=%d'%b,'ecart_centre=%.0f'%(got-pred))
for y in (1100,1180,1260,1330):
    a=run(R,330,y,1,0,140); b=run(C,round(1.0225*330-26),T(0,y)[1],1,0,143)
    print('gauche y_ref',y,'ref x,ep',a,'jeu x,ep',b)
print('lueur : profil au-dessus du bord haut, x_ref=700 (distance au bord -> RGB ref | jeu)')
a=run(R,700,820,0,1,190); b=run(C,T(700,0)[0],846,0,1,194)
for d in (3,6,10,15,22,30): print(d, med(R,700,a[0]-d,1), med(C,T(700,0)[0],b[0]-d,1))
