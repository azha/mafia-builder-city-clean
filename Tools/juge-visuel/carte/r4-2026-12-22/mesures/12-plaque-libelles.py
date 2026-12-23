# 12 — y a-t-il une PLAQUE claire sous les noms de quartier dans le jeu ?
#      profil perpendiculaire a la ligne de texte, de -18 a +12 unites vb autour de la ligne de base,
#      moyenne sur 7 abscisses reparties le long du libelle. Mediane par canal pour eviter les glyphes.
from commun import Vue, hexa, lum, contraste
import geom, math
Q=geom.quartiers()
# rotation de chaque libelle (lue dans la source)
import re
s=geom.source(); seg=s[geom.CADRE22[0]:geom.CADRE22[0]+geom.CADRE22[1]]
ROT={}
for m in re.finditer(r'<text class="nomq" x="([\d.]+)" y="([\d.]+)" transform="rotate\((-?[\d.]+)',seg):
    ROT[(float(m.group(1)),float(m.group(2)))]=float(m.group(3))
vues=[('maquette #22','reference-1080x2102.png'),('jeu 21/12','captures/hors-chrome-2026-12-21.png')]
V=[(n,Vue(f)) for n,f in vues]
print()
for q in Q:
    a=math.radians(ROT[(q['ax'],q['ay'])])
    ca,sa=math.cos(a),math.sin(a)
    demi=2.9*len(q['nom'])/2.0
    print('%-18s (anc vb %.1f,%.1f ; rot %+.0f deg)'%(q['nom'],q['ax'],q['ay'],math.degrees(a)))
    for nom,v in V:
        prof=[]
        for d in range(-18,13,2):
            ech=[]
            for t in [-demi*0.8,-demi*0.5,-demi*0.2,0,demi*0.2,demi*0.5,demi*0.8]:
                x=q['ax']+t*ca-d*sa; y=q['ay']+t*sa+d*ca
                if v.dans(x,y): ech.append(v.pix(x,y))
            if not ech: prof.append(None); continue
            med=tuple(sorted(c[k] for c in ech)[len(ech)//2] for k in range(3))
            prof.append(med)
        print('   %-13s'%nom + ' '.join('%3d'%(lum(p)) if p else ' --' for p in prof))
    print('   %-13s'%'(d en unites)' + ' '.join('%3d'%d for d in range(-18,13,2)))
