# 04 — CORRESPONDANCE DES REPERES (slice => echelle isotrope ; on n'ajuste que les origines)
# Reperes lus dans la source de la maquette, cadre #22 (viewBox "0 0 300 520") :
#   quai2 : <rect x=115 y=16.0 w=6 h=28>    quai3 : <rect x=193 y=17.9 w=6 h=28>   -> echelle x
#   pontA : <line x1=92 y1=220.0 y2=288.6>                                          -> origine y
#   CONTROLE ELOIGNE : <rect class="tour" x=80.5 y=449.9 w=7.0 h=7.1> (227 u sous le pont A)
# Methode : bords sous-pixel par croisement a mi-luminance sur un profil 1D.
from PIL import Image
import os
D=os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
def op(rel):
    im=Image.open(os.path.join(D,rel)).convert('RGB'); print('OUVERT %-46s %s'%(rel,im.size)); return im
def lum(c): return 0.2126*c[0]+0.7152*c[1]+0.0722*c[2]
def crossings(prof,x0):
    lo=min(prof); hi=max(prof); mid=(lo+hi)/2; out=[]
    for i in range(1,len(prof)):
        a,b=prof[i-1],prof[i]
        if (a-mid)*(b-mid)<0: out.append(x0+i-1+(mid-a)/(b-a))
    return out
def centre_h(im,y,x0,x1):
    px=im.load(); c=crossings([lum(px[x,y]) for x in range(x0,x1)],x0)
    return ((c[0]+c[-1])/2.0,c[0],c[-1]) if len(c)>=2 else None
def bornes_v(im,x,y0,y1):
    px=im.load(); c=crossings([lum(px[x,y]) for y in range(y0,y1)],y0)
    return (c[0],c[-1]) if len(c)>=2 else None
CAS=[('reference-1080x2102.png',  dict(q2=(310,395,460), q3=(310,670,740), pAx=330, pAh=(1000,1035), pAb=(1240,1290), tourx=293, toury=(1830,1870))),
     ('captures/hors-chrome-2026-12-21.png', dict(q2=(330,390,455), q3=(330,670,740), pAx=325, pAh=(1030,1065), pAb=(1275,1325), tourx=290, toury=(1878,1932)))]
R={}
for rel,P in CAS:
    im=op(rel); print('   --',rel)
    c2=centre_h(im,P['q2'][0],P['q2'][1],P['q2'][2]); print('      quai2 (vb x=118) centre=%.2f  bords %.2f/%.2f'%c2)
    c3=centre_h(im,P['q3'][0],P['q3'][1],P['q3'][2]); print('      quai3 (vb x=196) centre=%.2f  bords %.2f/%.2f'%c3)
    s=(c3[0]-c2[0])/(196-118); ox=c2[0]-118*s
    print('      => echelle isotrope s = %.4f px/unite ; origine x = %.2f px'%(s,ox))
    yA0=crossings([lum(im.load()[P['pAx'],y]) for y in range(*P['pAh'])],P['pAh'][0])[0]
    yA1=crossings([lum(im.load()[P['pAx'],y]) for y in range(*P['pAb'])],P['pAb'][0])[-1]
    oy1=yA0-220.0*s; oy2=yA1-288.6*s; oy=(oy1+oy2)/2
    print('      pont A colonne x=%d : haut (vb 220,0) y=%.2f ; bas (vb 288,6) y=%.2f'%(P['pAx'],yA0,yA1))
    print('      origines y candidates : %.2f (haut) %.2f (bas) -> retenue %.2f ; dispersion %.2f px sur une base de %.0f px'
          %(oy1,oy2,oy,abs(oy1-oy2),yA1-yA0))
    R[rel]=(s,ox,oy)
    b=bornes_v(im,P['tourx'],*P['toury'])
    print('      CONTROLE ELOIGNE tour vb(80,5..87,5 ; 449,9..457,0), 227 u sous le pont A :')
    print('         bords verticaux mesures y=%.2f..%.2f -> vb %.2f..%.2f (attendu 449,90..457,00 ; residu %+.2f / %+.2f u)'
          %(b[0],b[1],(b[0]-oy)/s,(b[1]-oy)/s,(b[0]-oy)/s-449.90,(b[1]-oy)/s-457.00))
print()
print('=== REPERES RETENUS ===')
for rel,(s,ox,oy) in R.items():
    print('  %-44s  x_px = %.2f + %.4f*vbx   y_px = %.2f + %.4f*vby'%(rel,ox,s,oy,s))
rr=R['reference-1080x2102.png']; cc=R['captures/hors-chrome-2026-12-21.png']
print('  rapport d echelle capture/reference = %.4f  (%+.2f %%)'%(cc[0]/rr[0],100*(cc[0]/rr[0]-1)))
print()
print('=== CONTROLE POSITIF : largeur du tablier (stroke-width 5 unites) ===')
for rel,(s,ox,oy) in R.items():
    im=Image.open(os.path.join(D,rel)).convert('RGB'); px=im.load()
    y=int(round(oy+250*s)); xs=[x for x in range(int(ox+80*s),int(ox+105*s))
                                if abs(px[x,y][0]-58)<26 and abs(px[x,y][1]-74)<26 and abs(px[x,y][2]-99)<26]
    print('  %-44s attendu %.1f px ; mesure %d px (y=%d)'%(rel,5*s,max(xs)-min(xs)+1,y))
