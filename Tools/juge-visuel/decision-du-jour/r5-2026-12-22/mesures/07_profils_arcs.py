"""Profils bruts 1 px (ombre), arcs gauche/droit sur 3 images, couche globale panneau, image amplifiée."""
from lib import *
from PIL import ImageStat
R,A=load();B=Image.open('captures/decision-1080x1920.png').convert('RGB');print('1920',B.size)
L=lambda im,x,y:round(sum(im.getpixel((x,y)))/3)
for n,im,y in (('ref sous carte y=1612',R,1612),('jeu sous carte y=1866',A,1866)):
    print(n,'x=60..780 pas 1, sauts>=2 :',[(x,L(im,x-1,y),L(im,x,y)) for x in range(61,781) if abs(L(im,x,y)-L(im,x-1,y))>=2][:30])
    print('   échantillon tous les 30 px',[L(im,x,y) for x in range(60,781,30)])
for n,im,y,e in (('ref gauche y=1216',R,1216,90),('jeu gauche y=1468',A,1468,92)):
    print(n,'L de x=0 au bord carte, pas 2 :',[L(im,x,y) for x in range(0,e-8,2)])
    print('   saut max 1 px',max(abs(L(im,x,y)-L(im,x-1,y)) for x in range(5,e-12)))
g=lambda p:p[0]>140 and p[1]>95 and p[2]<p[1]-20 and p[0]>p[1]
for n,im,top in (('ref',R,677),('jeu2400',A,943),('jeu1920',B,463)):
    for side,rg in (('G',range(0,45)),('D',range(1035,1080))):
        print(n,side,'px or par ligne dy=20,30,40,50,60,70,80,90 :',[sum(g(im.getpixel((x,top+d))) for x in rg) for d in (20,30,40,50,60,70,80,90)])
for n,im,box in (('ref',R,(12,690,1068,2054)),('jeu',A,(12,956,1068,2130))):
    c=im.crop(box);q=c.quantize(6);pal=q.getpalette();tot=c.width*c.height
    print(n,'panneau',c.size,'palette',[(tuple(pal[i*3:i*3+3]),round(100*k/tot,1)) for k,i in sorted(q.getcolors(),reverse=True)])
    h=c.convert('L').histogram()
    print('   luminance moyenne',round(ImageStat.Stat(c.convert('L')).mean[0],1),'% clair (L>100)',round(100*sum(h[101:])/tot,1))
amp=lambda c:c.point(lambda v:min(255,v*4))
o=Image.new('RGB',(2180,1020),(255,0,255));o.paste(amp(R.crop((0,780,1080,1800))),(0,0));o.paste(amp(A.crop((0,1033,1080,2053))),(1100,0))
o.resize((1090,510)).save('mesures/07_amplifie_x4_ref_jeu.png')
for y in (1075,1150):
    v=[L(A,x,y) for x in range(0,71)]
    print('jeu coin haut-gauche y=%d L x=0..70'%y,v,'saut max',max(abs(v[i+1]-v[i]) for i in range(70)))
