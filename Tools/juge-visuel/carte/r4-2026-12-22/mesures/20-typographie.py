# 20 — TYPOGRAPHIE : hauteur de capitale, largeur du mot, couleur de l encre.
#      encre « creme » = lum>140, R>=G>=B, 18 <= R-B <= 62 (ecarte les lampes #f2c96b R-B=135
#      et les tours #dfe9f5 ou B>R). Libelles choisis : sol uni, pas de lampe dans la bande.
from commun import Vue, hexa, lum, dmax
import math
# hauteur de CAPITALE : seuls les libelles SANS accent la donnent (E, O accentues depassent le cap).
CAS=[('LE TREILLIS',48.3,321.6,0.0,11,True),('ORSEL',44.9,396.8,0.0,5,True),
     ('SARNES',253.9,67.0,-10.0,6,True),('LA COLONNE',52.4,133.8,3.0,10,True),
     ('DEPOT-EST*',255.5,196.4,7.0,9,False),('LES ENTREPOTS*',158.8,197.8,7.0,13,False)]
V=[('maquette #22',Vue('reference-1080x2102.png')),('jeu 21/12',Vue('captures/hors-chrome-2026-12-21.png'))]
def creme(c): return lum(c)>140 and c[0]>=c[1]>=c[2] and 18<=c[0]-c[2]<=62
print('\n%-14s %-13s %8s %8s %9s %9s %8s'%('libelle','vue','t_min','t_max','largeur','haut.cap','encre'))
bil=[]
for nom,ax,ay,rot,nch,sansacc in CAS:
    a=math.radians(rot); ca,sa=math.cos(a),math.sin(a)
    demi=3.4*nch/2.0+6
    cells=[]
    for lab,v in V:
        pts=[];cols=[]
        t=-demi
        while t<=demi:
            d=-9.0
            while d<=2.0:
                x=ax+t*ca-d*sa; y=ay+t*sa+d*ca
                if v.dans(x,y):
                    c=v.pix(x,y)
                    if creme(c): pts.append((t,d)); cols.append(c)
                d+=0.15
            t+=0.15
        if len(pts)<60: cells.append(None); print('%-14s %-13s  trop peu d encre (%d)'%(nom,lab,len(pts))); continue
        ts=sorted(p[0] for p in pts); ds=sorted(p[1] for p in pts)
        t0,t1=ts[int(len(ts)*0.005)],ts[int(len(ts)*0.995)]
        d0,d1=ds[int(len(ds)*0.01)],ds[int(len(ds)*0.99)]
        enc=tuple(sorted(c[k] for c in cols)[int(len(cols)*0.85)] for k in range(3))
        cells.append((t0,t1,t1-t0,d1-d0,enc,len(pts)))
        print('%-14s %-13s %8.2f %8.2f %9.2f %9.2f %9s (n=%d)'%(nom,lab,t0,t1,t1-t0,d1-d0,hexa(enc),len(pts)))
    if cells[0] and cells[1]:
        bil.append((nom,cells[0],cells[1],sansacc))
        print('%-14s %-13s %+8.2f %+8.2f %+8.1f%% %+8.1f%%  delta encre max canal = %d'%('','delta jeu-maq',
            cells[1][0]-cells[0][0],cells[1][1]-cells[0][1],100*(cells[1][2]/cells[0][2]-1),
            100*(cells[1][3]/cells[0][3]-1),dmax(cells[1][4],cells[0][4])))
sa=[b for b in bil if b[3]]
print('\n-- bilan --')
print('   (* = libelle accentue : sa bbox d encre inclut l accent, il ne sert PAS a la hauteur de capitale)')
print('   HAUTEUR DE CAPITALE, sur les %d libelles sans accent (%s) :'%(len(sa),', '.join(b[0] for b in sa)))
print('      maquette %.2f u -> jeu %.2f u  soit %+.1f %%'%(
    sum(b[1][3] for b in sa)/len(sa), sum(b[2][3] for b in sa)/len(sa),
    sum(100*(b[2][3]/b[1][3]-1) for b in sa)/len(sa)))
print('   LARGEUR DU MOT, sur les %d libelles (accent sans effet horizontal) : %+.1f %%'%(
    len(bil), sum(100*(b[2][2]/b[1][2]-1) for b in bil)/len(bil)))
print('   CONTROLE POSITIF : CSS .carte .nomq font-size 6.6px -> capitale attendue ~0,70 em = 4,6 unites')
print('   encre du jeu, constante mesuree = #b9ad92 = var(--creme-2) ; token de la maquette = fill #e0d6bd (opacity .9)')
print('\n-- LE PORT (.mer-t fill #9fc3d0 op .7) et LE THRENNY (.fleuve-t fill #bfe0ea op .85) --')
def bleu(c): return lum(c)>110 and c[2]>=c[0]
for nom,ax,ay,demi,dd in [('LE PORT',236,16,40,(-8,3)),('LE THRENNY',150,257,55,(-8,3))]:
    for lab,v in V:
        pts=[];cols=[]
        t=-demi
        while t<=demi:
            d=dd[0]
            while d<=dd[1]:
                x=ax+t; y=ay+d
                if v.dans(x,y):
                    c=v.pix(x,y)
                    if bleu(c): pts.append((t,d)); cols.append(c)
                d+=0.15
            t+=0.15
        if len(pts)<40: print('   %-11s %-13s trop peu d encre'%(nom,lab)); continue
        ts=sorted(p[0] for p in pts); ds=sorted(p[1] for p in pts)
        enc=tuple(sorted(c[k] for c in cols)[int(len(cols)*0.85)] for k in range(3))
        print('   %-11s %-13s largeur %6.2f u  hauteur cap %5.2f u  encre %s (n=%d)'%(nom,lab,
            ts[int(len(ts)*0.995)]-ts[int(len(ts)*0.005)],ds[int(len(ds)*0.99)]-ds[int(len(ds)*0.01)],hexa(enc),len(pts)))

print('\n-- CONTRASTE des textes d eau, encre contre leur fond immediat (plancher dossier 4,5:1) --')
from commun import contraste
for nom,ax,ay,demi,dh,db in [('LE PORT',236,16,34,-6,2),('LE THRENNY',150,257,52,-7,2)]:
    for lab,v in V:
        ech=[]
        t=-demi
        while t<=demi:
            d=dh
            while d<=db:
                x=ax+t; y=ay+d
                if v.dans(x,y): ech.append(v.pix(x,y))
                d+=0.2
            t+=0.2
        ech.sort(key=lum)
        enc=ech[int(len(ech)*0.98)]; fond=ech[int(len(ech)*0.25)]
        print('   %-11s %-13s encre %s / fond %s -> %.2f:1  %s'%(nom,lab,hexa(enc),hexa(fond),contraste(enc,fond),
              'OK' if contraste(enc,fond)>=4.5 else '<<< SOUS LE PLANCHER'))

print('\n-- CONTROLE DE L INSTRUMENT : composition de l encre de la maquette, calculee puis mesuree --')
sol=(0x1e,0x22,0x29)            # .q.stack .sol, sous DEPOT-EST et LES ENTREPOTS
tok=(0xe0,0xd6,0xbd)            # .carte .nomq fill
a=0.9                           # .carte .nomq opacity
calc=tuple(round(a*tok[k]+(1-a)*sol[k]) for k in range(3))
print('   %s a %.0f %% sur %s  ->  calcule %s'%(hexa(tok),100*a,hexa(sol),hexa(calc)))
for b in bil:
    if not b[3]:
        print('   mesure sur %-15s %s  ->  ecart max canal = %d'%(b[0],hexa(b[1][4]),dmax(b[1][4],calc)))
