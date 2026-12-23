# 14 — la plaque sous un libelle, mesuree point par point (pas de mediane) :
#      coupe PERPENDICULAIRE a t=0 et coupe PARALLELE a d=-4,5 unites (au-dessus des capitales)
from commun import Vue, hexa, lum
import math
CAS=[('PLACE DES COMPTES',147.2,398.9,18.0),
     ('LE VERRE',254.9,323.0,18.0),
     ('ORSEL',44.9,396.8,0.0),
     ('DEPOT-EST',255.5,196.4,7.0),
     ('LE THRENNY (sur le fleuve, fond clair)',150.0,257.0,0.0),
     ('LE PORT (sur la mer)',236.0,16.0,0.0)]
V=[('maquette',Vue('reference-1080x2102.png')),('jeu     ',Vue('captures/hors-chrome-2026-12-21.png'))]
for nom,ax,ay,rot in CAS:
    a=math.radians(rot); ca,sa=math.cos(a),math.sin(a)
    print('\n=== %s  (anc %.1f,%.1f rot %+.0f) — coupe PERPENDICULAIRE en t=0, d de -12 a +12'%(nom,ax,ay,rot))
    for lab,v in V:
        row=[]
        d=-12.0
        while d<=12.0001:
            x=ax-d*sa; y=ay+d*ca
            row.append('%3d'%lum(v.pix(x,y)) if v.dans(x,y) else ' --')
            d+=1.0
        print('   %s %s'%(lab,' '.join(row)))
    print('   d        '+' '.join('%3d'%d for d in range(-12,13)))
    print('   --- coupe PARALLELE a d=-4,5 (juste au-dessus des capitales), t de -40 a +40 ---')
    for lab,v in V:
        row=[]
        t=-40.0
        while t<=40.0001:
            x=ax+t*ca+4.5*sa; y=ay+t*sa-4.5*ca
            row.append('%3d'%lum(v.pix(x,y)) if v.dans(x,y) else ' --')
            t+=4.0
        print('   %s %s'%(lab,' '.join(row)))
    print('   t        '+' '.join('%3d'%t for t in range(-40,41,4)))
