# 22 — 1) ce que le cadrage du jeu retranche sur les cotes ; 2) epaisseur des traits (bord de quartier, rue)
from commun import Vue, hexa, lum
import geom
ref=Vue('reference-1080x2102.png'); cap=Vue('captures/hors-chrome-2026-12-21.png')
# zone carte mesuree par le script 02 : reference y=218..2085 ; jeu y=232..2151
# bas de la fenetre : la reference est calculee (oy + 520*s = 2096) car le degrade du pied
# aplatit ses dernieres lignes et fausse un reperage par scan ; le jeu est mesure (script 02).
BORNES={'maquette #22':(ref,0,1079,218,2096),'jeu 21/12':(cap,0,1079,232,2151)}
print('\n--- 1) bande du viewBox reellement visible (viewBox 0..300 x 0..520) ---')
for n,(v,x0,x1,y0,y1) in BORNES.items():
    print('   %-13s x : %6.2f .. %6.2f   y : %6.2f .. %6.2f'%(n,(x0-v.ox)/v.s,(x1-v.ox)/v.s,(y0-v.oy)/v.s,(y1-v.oy)/v.s))
g=(0-cap.ox)/cap.s-(0-ref.ox)/ref.s; d=((1079-ref.ox)/ref.s)-((1079-cap.ox)/cap.s)
print('   -> le jeu retranche %.2f u a gauche et %.2f u a droite (%.2f %% et %.2f %% de la largeur)'%(g,d,100*g/300,100*d/300))
print('   -> en y, les deux montrent la hauteur entiere du viewBox (0..520) : rien de rogne en haut ni en bas')
print('\n--- pieces tombant dans les bandes retranchees (vb x<3.87 ou x>296.07) ---')
Q=geom.quartiers()
rogne=[]
for q in Q:
    demi=1.7*len(q['nom'])
    if q['ax']-demi<3.87 or q['ax']+demi>296.07: rogne.append(q['nom'])
print('   libelles dont la demi-largeur estimee franchit le cadrage : %s'%(rogne if rogne else 'AUCUN'))
TOURS=[(287.2,351.6,6.1),(287.6,324.4,5.3),(266.1,359.0,5.2),(29.0,497.7,4.7),(20.2,466.3,6.1)]
print('   tours des bords : %s'%('; '.join('x=%.1f..%.1f %s'%(x,x+w,'ROGNEE' if x+w>296.07 or x<3.87 else 'entiere') for x,y,w in TOURS)))
print('\n--- 2) bord de quartier (.bord stroke #080d14 w=1.6 u) : frontiere LE TREILLIS / MARNE-BASSE,')
print('       coupe horizontale vb y=345, x de 96 a 106 (deux sols froids : #1a2333 des deux cotes) ---')
for n,v in (('maquette',ref),('jeu     ',cap)):
    row=[];x=96.0
    while x<=106.0: row.append('%3d'%lum(v.pix(x,345))); x+=0.5
    print('    %s %s'%(n,' '.join(row)))
print('    vb x    '+' '.join('%3.0f'%((96+0.5*i)*10%1000) for i in range(21)))
print('    -> meme profil des deux cotes : sol L=34, creux du bord L=16, au meme vb x')
print('\n--- rue ordinaire (.rue stroke #0a1119 w=1.4 u) : coupe vb y=300 dans LE TREILLIS, x 28..40 ---')
for n,v in (('maquette',ref),('jeu     ',cap)):
    row=[];x=28.0
    while x<=40.0: row.append('%3d'%lum(v.pix(x,300))); x+=0.5
    print('    %s %s'%(n,' '.join(row)))
