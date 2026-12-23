# 16 — presence / absence des pieces de la maquette, par COMPTAGE de pixels d'une famille de couleur
#      (plus robuste qu'un pixel : un ecusson absent laisse 0 pixel braise dans sa fenetre)
from commun import Vue, hexa, lum
import geom
ECU=[('1 CHASSE','braise',107.9,48.3),('2 CHASSE','braise',113.4,100.8),('3 CHASSE','braise',40.9,165.6),
     ('4 SOUPCON','or',109.1,169.8),('5 VEILLE','cyan',106.0,376.1),('6 CHASSE','braise',172.1,422.7)]
TOURS=[(287.2,351.6,6.1,8.3),(287.6,324.4,5.3,8.0),(266.1,359.0,5.2,7.4),(227.4,321.6,6.0,7.9),
       (224.5,317.5,6.3,7.2),(192.7,400.3,6.3,8.2),(163.1,369.6,5.0,6.6),(133.9,412.8,6.8,8.8),
       (192.5,416.1,5.5,7.7),(92.1,389.9,5.2,8.3),(29.0,497.7,4.7,8.8),(20.2,466.3,6.1,6.6),
       (80.5,449.9,7.0,7.1),(90.7,449.8,5.2,7.0),(95.9,506.9,5.2,6.6)]
PARCS=[(266.7,118.4),(143.2,332.6),(132.9,480.8)]
FAM={'braise':lambda c: c[0]>120 and c[0]-c[2]>55 and c[1]<c[0]-25,       # #e0664a et ses eclats
     'or'    :lambda c: c[0]>150 and c[0]-c[2]>60 and c[1]>c[0]*0.62 and c[1]<c[0],  # #f2c96b / #d9ab4e
     'cyan'  :lambda c: c[2]>140 and c[2]-c[0]>35 and c[1]>120,           # #7fd4d9
     'blanc' :lambda c: min(c)>150}
def compte(v,x0,y0,x1,y1,fam):
    f=FAM[fam]; n=0; tot=0
    y=y0
    while y<=y1:
        x=x0
        while x<=x1:
            if v.dans(x,y):
                tot+=1
                if f(v.pix(x,y)): n+=1
            x+=0.3
        y+=0.3
    return n,tot
V=[('maq #22','reference-1080x2102.png'),('presence','reference-presence-1080x2102.png'),('jeu 21/12','captures/hors-chrome-2026-12-21.png')]
VV=[(n,Vue(f)) for n,f in V]
print('\n--- ECUSSONS : pixels de la famille du bord, fenetre vb 24x30 centree sur l ancre ---')
for nom,fam,x,y in ECU:
    r=[compte(v,x-12,y-26,x+12,y+4,fam)[0] for n,v in VV]
    print('   ecusson %-10s (%-6s) : maq #22 = %5d | presence = %5d | jeu = %5d'%(nom,fam,r[0],r[1],r[2]))
print('\n--- PUNAISE pin-esc vb(72.9,56.5) : famille braise, fenetre 20x22 ---')
r=[compte(v,63,40,83,60,'braise')[0] for n,v in VV]
print('   maq #22 = %d | presence = %d | jeu = %d'%tuple(r))
print('\n--- GROUPE MOI vb(252.3,391.1) : famille or, fenetre 56x56 (halo r=26, pin, texte VOUS ETES ICI) ---')
r=[compte(v,224,363,280,419,'or') for n,v in VV]
for (n,v),(k,t) in zip(VV,r): print('   %-10s %6d pixels or / %6d (%.1f %%)'%(n,k,t,100.0*k/t))
print('\n--- TOURS (rect .tour) : pixels blancs (min canal > 150) dans le rect, par quartier ---')
Q=geom.quartiers()
tot=[0,0,0]; detail={}
for i,(x,y,w,h) in enumerate(TOURS):
    q=[qq['nom'] for qq in Q if geom.dedans(qq['poly'],x+w/2,y+h/2)]
    qn=q[0] if q else '?'
    r=[compte(v,x,y,x+w,y+h,'blanc')[0] for n,v in VV]
    for k in range(3):
        tot[k]+=r[k]
        if r[k]>25: detail.setdefault(k,[]).append(i+1)
    print('   tour %2d %-18s vb(%6.1f,%6.1f) : maq %4d | presence %4d | jeu %4d'%(i+1,qn,x,y,r[0],r[1],r[2]))
print('   TOTAL pixels blancs : maq #22 = %d | presence = %d | jeu = %d'%tuple(tot))
print('   tours VISIBLES (>25 px blancs) : maq #22 = %d | presence = %d | jeu = %d'%tuple(len(detail.get(k,[])) for k in range(3)))
print('   -> presentes dans #22 et dans le jeu, retirees de la maquette presence : %s'
      %sorted(set(detail.get(0,[]))&set(detail.get(2,[]))-set(detail.get(1,[]))))
print('\n--- NAPPE de chaleur (fill #d9ab4e opacity .3) : mediane du sol de LES BASSINS / HAUTES-MARCHES ---')
for x,y,nm in [(60,80,'LES BASSINS'),(175,140,'HAUTES-MARCHES'),(240,400,'LA LISIERE')]:
    r=[]
    for n,v in VV:
        m=v.mediane(x,y,2.0)[0]; r.append(hexa(m))
    print('   %-16s vb(%5.1f,%5.1f) : maq %s | presence %s | jeu %s'%(nm,x,y,r[0],r[1],r[2]))

print('\n--- PARCS (ellipse fill #16321f) : mediane d une fenetre de 2 u au centre ---')
for x,y in PARCS:
    r=[hexa(v.mediane(x,y,2.0)[0]) for n,v in VV]
    print('   parc vb(%6.1f,%6.1f) : maq %s | presence %s | jeu %s  (token #16321f)'%(x,y,r[0],r[1],r[2]))
print('\n--- AVENUE doree spine-av (stroke #f2c96b op .5, flou) : point du trace vb(150 ; 121,5) ---')
for n,v in VV:
    e=[v.pix(150+j*0.3,121.5+k*0.3) for j in range(-6,7) for k in range(-6,7) if v.dans(150+j*0.3,121.5+k*0.3)]
    mx=max(e,key=lum)
    print('   %-10s pixel le plus clair %s (L=%3d)'%(n,hexa(mx),lum(mx)))
print('\n--- VIGNETTE : assombrissement du bord, mesure sur le FLEUVE (aplat uniforme #1c4a5e) ---')
for n,v in VV:
    c=v.mediane(150,258,2.0)[0]; g=v.mediane(22,262,2.0)[0]; d=v.mediane(282,250,2.0)[0]
    print('   %-10s centre %s L=%5.1f | bord gauche %s L=%5.1f | bord droit %s L=%5.1f -> chute %.1f %% / %.1f %%'
          %(n,hexa(c),lum(c),hexa(g),lum(g),hexa(d),lum(d),100*(1-lum(g)/lum(c)),100*(1-lum(d)/lum(c))))
