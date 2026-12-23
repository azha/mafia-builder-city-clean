# 18 — le bouton « Chaleur : affichee » du jeu (absent de la maquette : on mesure sa FORME)
#      plus grande composante connexe de pixels gris clair dans le quart bas-gauche de la capture
from commun import Vue, hexa, lum, contraste
cap=Vue('captures/hors-chrome-2026-12-21.png'); px=cap.px
def gris(c): return min(c)>55 and max(c)-min(c)<26
X0,X1,Y0,Y1=0,420,2060,2152
marq={}
for y in range(Y0,Y1):
    for x in range(X0,X1):
        if gris(px[x,y]): marq[(x,y)]=0
vus=set(); best=None
for p in marq:
    if p in vus: continue
    pile=[p]; vus.add(p); cur=[]
    while pile:
        q=pile.pop(); cur.append(q)
        for d in ((1,0),(-1,0),(0,1),(0,-1)):
            n=(q[0]+d[0],q[1]+d[1])
            if n in marq and n not in vus: vus.add(n); pile.append(n)
    if best is None or len(cur)>len(best): best=cur
xs=[q[0] for q in best]; ys=[q[1] for q in best]
x0,x1,y0,y1=min(xs),max(xs),min(ys),max(ys)
print('  composante la plus grande : %d px ; bbox (%d,%d)-(%d,%d) = %d x %d px'%(len(best),x0,y0,x1,y1,x1-x0+1,y1-y0+1))
print('  en unites vb : (%.1f,%.1f)-(%.1f,%.1f) = %.1f x %.1f unites (%.1f %% de la largeur de la carte)'
      %((x0-cap.ox)/cap.s,(y0-cap.oy)/cap.s,(x1-cap.ox)/cap.s,(y1-cap.oy)/cap.s,(x1-x0+1)/cap.s,(y1-y0+1)/cap.s,100.0*(x1-x0+1)/cap.s/300))
fond=cap.px[x0+8,(y0+y1)//2]
enc=[px[x,y] for y in range(y0,y1+1) for x in range(x0,x1+1) if lum(px[x,y])>170]
m=tuple(sorted(c[i] for c in enc)[len(enc)//2] for i in range(3))
print('  fond = %s ; encre = %s ; contraste = %.2f:1 ; plancher dossier 4,5:1 -> %s'%(hexa(fond),hexa(m),contraste(m,fond),'OK' if contraste(m,fond)>=4.5 else 'NON'))
print('  coins : (%d,%d)=%s  (%d,%d)=%s  -> %s'%(x0,y0,hexa(px[x0,y0]),x1,y1,hexa(px[x1,y1]),
      'coins carres' if gris(px[x0,y0]) and gris(px[x1,y1]) else 'coins non remplis (arrondis)'))
print('  marge gauche = %d px = %.1f unites ; marge basse = %d px = %.1f unites'%(x0-0,(x0-cap.ox)/cap.s,2152-y1,(2152-y1)/cap.s))
print('\n  -- comparaison de forme avec un bouton de la maquette (aucun sur cet ecran) : --')
print('  la maquette ne porte aucun bouton sur la carte ; reperes de style de la serie :')
print('   .carte-pied  : texte centre, italique, #b9ad92, degrade vers #0a0f18ee, pleine largeur')
print('   le bouton du jeu : plaque opaque %s, encre %s, police sans-serif, cale en bas a gauche'%(hexa(fond),hexa(m)))
