# 23 — le fleuve : degrade vertical (url #k1-eau) et les reflets (.reflets stroke #9fc3d0 dasharray 2 9, op .25)
from commun import Vue, hexa, lum, dmax
ref=Vue('reference-1080x2102.png'); cap=Vue('captures/hors-chrome-2026-12-21.png')
print('\n--- degrade vertical du fleuve, vb x=150, y de 232 a 286 ---')
for n,v in (('maquette',ref),('jeu     ',cap)):
    print('    %s %s'%(n,' '.join(hexa(v.mediane(150,y,0.8)[0]) for y in range(232,287,6))))
print('    vb y     '+' '.join('%7d'%y for y in range(232,287,6)))
print('\n--- ecart max par canal sur ce profil ---')
print('    %s'%max(dmax(ref.mediane(150,y,0.8)[0],cap.mediane(150,y,0.8)[0]) for y in range(232,287,6)))
print('\n--- reflets : pixels plus clairs que le fleuve (+12 lum) dans la bande vb y=240..280, x=20..280 ---')
for n,v in (('maquette',ref),('jeu     ',cap)):
    base=lum(v.mediane(150,260,2)[0]); k=0;tot=0
    y=240.0
    while y<=280.0:
        x=20.0
        while x<=280.0:
            if v.dans(x,y):
                tot+=1
                if lum(v.pix(x,y))>base+12: k+=1
            x+=0.4
        y+=0.4
    print('    %s base L=%.1f ; %d / %d pixels plus clairs (%.2f %%)'%(n,base,k,tot,100.0*k/tot))
print('\n--- lampes d or des deux ponts (.pont circle fill #f2c96b) : comptage famille or ---')
def oro(c): return c[0]>150 and c[0]-c[2]>60 and c[1]<c[0]
for n,v in (('maquette',ref),('jeu     ',cap)):
    tot=0
    for xc in (92,208):
        y=220.0
        while y<=289.0:
            x=xc-4.0
            while x<=xc+4.0:
                if v.dans(x,y) and oro(v.pix(x,y)): tot+=1
                x+=0.3
            y+=0.3
    print('    %s %d pixels or sur les deux tabliers'%(n,tot))
