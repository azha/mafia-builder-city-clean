# 13 — POLARITE du liseré des noms de quartier.
#   maquette : .carte .nomq { paint-order:stroke ; stroke:#080d14 ; stroke-width:2.4 }  -> liseré SOMBRE
#   mesure : mediane des pixels NON-encre (lum<100) dans la bande d in [-3,+3] autour de la ligne de base,
#            comparee au sol du quartier mesure plus loin (d in [-14,-10]).
#            liseré sombre => halo - sol < 0 ; plaque claire => halo - sol > 0.
#   contraste : encre (lum>150, mediane) contre ce halo immediat. Plancher dossier 4,5:1.
from commun import Vue, hexa, lum, contraste
import geom, math, re
Q=geom.quartiers()
s=geom.source(); seg=s[geom.CADRE22[0]:geom.CADRE22[0]+geom.CADRE22[1]]
ROT={}
for m in re.finditer(r'<text class="nomq" x="([\d.]+)" y="([\d.]+)" transform="rotate\((-?[\d.]+)',seg):
    ROT[(float(m.group(1)),float(m.group(2)))]=float(m.group(3))
V=[('maquette #22',Vue('reference-1080x2102.png')),('jeu 21/12',Vue('captures/hors-chrome-2026-12-21.png'))]
def ech(v,q,a,d0,d1,demi):
    ca,sa=math.cos(a),math.sin(a); out=[]
    t=-demi
    while t<=demi:
        d=d0
        while d<=d1:
            x=q['ax']+t*ca-d*sa; y=q['ay']+t*sa+d*ca
            if v.dans(x,y) and 0<=v.X(x)<v.w-1 and 0<=v.Y(y)<v.h-1: out.append(v.pix(x,y))
            d+=0.25
        t+=0.25
    return out
def med(l):
    if not l: return None
    return tuple(sorted(c[k] for c in l)[len(l)//2] for k in range(3))
print('\n%-18s | %-38s | %-38s'%('quartier','maquette #22   sol / halo / encre / C','jeu 21/12      sol / halo / encre / C'))
bil=[]
for q in Q:
    a=math.radians(ROT[(q['ax'],q['ay'])]); demi=2.6*len(q['nom'])/2.0
    cells=[]
    for nom,v in V:
        sol=med([c for c in ech(v,q,a,-14,-10,demi) if lum(c)<100])
        bande=ech(v,q,a,-3,3,demi)
        halo=med([c for c in bande if lum(c)<100])
        enc=med([c for c in bande if lum(c)>150])
        C=contraste(enc,halo) if (enc and halo) else float('nan')
        cells.append((sol,halo,enc,C))
    bil.append((q['nom'],cells))
    def f(c):
        return '%s %s %s %6.2f:1'%(hexa(c[0]) if c[0] else '   --  ',hexa(c[1]) if c[1] else '   --  ',hexa(c[2]) if c[2] else '   --  ',c[3])
    print('%-18s | %s | %s'%(q['nom'],f(cells[0]),f(cells[1])))
print('\n%-18s %12s %12s'%('quartier','halo-sol maq','halo-sol jeu'))
nm=nj=0
for nom,c in bil:
    dm=lum(c[0][1])-lum(c[0][0]) if c[0][0] and c[0][1] else None
    dj=lum(c[1][1])-lum(c[1][0]) if c[1][0] and c[1][1] else None
    if dm is not None and dm<0: nm+=1
    if dj is not None and dj>0: nj+=1
    print('%-18s %12s %12s'%(nom,'%+.1f'%dm if dm is not None else '--','%+.1f'%dj if dj is not None else '--'))
print('  liseré plus SOMBRE que le sol : maquette %d/18 ; jeu : halo plus CLAIR que le sol %d/18'%(nm,nj))
ko=[n for n,c in bil if c[1][3]==c[1][3] and c[1][3]<4.5]
kom=[n for n,c in bil if c[0][3]==c[0][3] and c[0][3]<4.5]
print('  sous 4,5:1 — maquette : %d (%s) ; jeu : %d (%s)'%(len(kom),', '.join(kom),len(ko),', '.join(ko)))
print('\n  CONTROLE POSITIF : #e0d6bd sur #080d14 = %.2f:1 (le couple de tokens de la maquette)'%contraste((0xe0,0xd6,0xbd),(0x08,0x0d,0x14)))
print('  CONTROLE NEGATIF : #e0d6bd sur #b9ad92 = %.2f:1'%contraste((0xe0,0xd6,0xbd),(0xb9,0xad,0x92)))

print('\n== LE LISERÉ SUIT-IL LE FOND, OU EST-IL A NIVEAU FIXE ? ==')
print('   on ajoute les deux textes d eau, dont le FOND est bien plus clair que les sols de nuit :')
print('   .fleuve-t stroke #0f2a3a (L=%.1f) sur le fleuve #1c4a5e ; .mer-t sans stroke sur la mer'%lum((0x0f,0x2a,0x3a)))
class Faux:  # meme interface que les quartiers, pour reutiliser ech()
    def __init__(self,nom,ax,ay): self.d=dict(nom=nom,ax=ax,ay=ay)
for nom,ax,ay in [('LE THRENNY',150,257),('LE PORT',236,16)]:
    q=dict(nom=nom,ax=ax,ay=ay)
    for lab,v in V:
        sol=med([c for c in ech(v,q,0.0,-16,-11,30) if lum(c)<120])
        bande=ech(v,q,0.0,-3,3,30)
        halo=med([c for c in bande if lum(c)<120])
        enc=med([c for c in bande if lum(c)>=120])
        print('   %-11s %-13s sol %s L=%5.1f | liseré %s L=%5.1f | ecart %+6.1f'
              %(nom,lab,hexa(sol),lum(sol),hexa(halo),lum(halo),lum(halo)-lum(sol)))
print('\n   -> niveau du liseré mesuré dans le JEU : sols de nuit %.1f a %.1f ; sur le fleuve : voir ci-dessus'
      %(min(lum(c[1][1]) for _,c in bil),max(lum(c[1][1]) for _,c in bil)))
print('   -> niveau du liseré dans la MAQUETTE : %.1f a %.1f (token #080d14 = L %.1f)'
      %(min(lum(c[0][1]) for _,c in bil),max(lum(c[0][1]) for _,c in bil),lum((0x08,0x0d,0x14))))
