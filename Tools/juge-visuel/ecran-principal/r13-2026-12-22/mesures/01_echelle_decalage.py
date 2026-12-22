from commun import *
r,a,b=ouvre('ref'),ouvre('a'),ouvre('b')
print('ratio ref h/l',r.height/r.width,'| facteur ref->1080',1080/r.width,'| px capture par CSS',1080/392)
def diff(ba,bb):
    d=ImageChops.difference(a.crop(ba),b.crop(bb)).convert('L'); h=d.histogram(); n=sum(h)
    return 'moy %.2f, part>8/255 %.3f%%'%(sum(k*v for k,v in enumerate(h))/n, 100*sum(h[9:])/n)
print('scene 2400 y[600,1800] vs 1920 decale 240:',diff((0,600,1080,1800),(0,360,1080,1560)))
print('temoin negatif sans decalage:',diff((0,600,1080,1800),(0,600,1080,1800)))
print('barre haute y[0,135] sans decalage (temoin positif):',diff((0,0,1080,135),(0,0,1080,135)))
for y0 in (240,270,330,400,480):
    print('decalage 240, bande 2400 y%d'%y0, diff((0,y0,1080,y0+40),(0,y0-240,1080,y0-200)))
