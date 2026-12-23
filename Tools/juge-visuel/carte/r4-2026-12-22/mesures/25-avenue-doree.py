# 25 — l AVENUE doree (.spine-av : stroke #f2c96b, width 1,6 u, opacity .5, filter flou-s)
#      coupe VERTICALE a vb x=155 (le trace y passe vers y=121,4), de y=112 a y=131
from commun import Vue, hexa, lum
V=[('maq #22','reference-1080x2102.png'),('presence','reference-presence-1080x2102.png'),('jeu 21/12','captures/hors-chrome-2026-12-21.png')]
VV=[(n,Vue(f)) for n,f in V]
for n,v in VV:
    row=[];cols=[]
    y=112.0
    while y<=131.0:
        c=v.pix(155,y); row.append('%3d'%lum(c)); cols.append((lum(c),c,y)); y+=0.5
    pic=max(cols)
    base=sorted(cols)[2]
    larg=sum(1 for l,c,y in cols if l>(pic[0]+base[0])/2)*0.5
    print('   %-10s %s'%(n,' '.join(row)))
    print('   %-10s pic %s (L=%.0f) a vb y=%.1f ; fond %.0f ; largeur a mi-hauteur %.1f u'%('',hexa(pic[1]),pic[0],pic[2],base[0],larg))
print('   vb y      '+' '.join('%3.0f'%((112+0.5*i)*10%1000) for i in range(39)))
