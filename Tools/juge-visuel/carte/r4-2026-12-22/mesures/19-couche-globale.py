# 19 — couche globale : palette quantifiee, luminance moyenne, densite d encre, rythme vertical
#      Compare sur la MEME fenetre vb (x 5..295, y 2..514) des deux cotes, chacune via son repere.
from commun import Vue, hexa, lum
from PIL import Image
ref=Vue('reference-1080x2102.png'); cap=Vue('captures/hors-chrome-2026-12-21.png')
def grille(v,pas=1.0):
    out=[]
    y=2.0
    while y<=514.0:
        x=5.0
        while x<=295.0:
            if v.dans(x,y): out.append(v.pix(x,y))
            x+=pas
        y+=pas
    return out
for n,v in (('maquette #22',ref),('jeu 21/12',cap)):
    ech=grille(v)
    L=[lum(c) for c in ech]
    moy=sum(L)/len(L)
    enc=sum(1 for l in L if l>moy+18)
    h={}
    for c in ech:
        q=(c[0]//24*24,c[1]//24*24,c[2]//24*24); h[q]=h.get(q,0)+1
    top=sorted(h.items(),key=lambda t:-t[1])[:6]
    print('\n== %s : %d points'%(n,len(ech)))
    print('   luminance moyenne = %.2f ; mediane = %.1f ; part d encre (L>moy+18) = %.2f %%'%(moy,sorted(L)[len(L)//2],100.0*enc/len(L)))
    print('   palette quantifiee (pas 24) : '+' | '.join('%s %4.1f%%'%(hexa(c),100.0*k/len(ech)) for c,k in top))
print('\n== rythme vertical : luminance mediane par bande de 20 unites vb ==')
print('%6s %10s %10s %8s'%('vb y','maquette','jeu','delta'))
for y0 in range(0,520,20):
    r=[];c=[]
    y=y0
    while y<y0+20:
        x=5.0
        while x<=295.0:
            if ref.dans(x,y): r.append(lum(ref.pix(x,y)))
            if cap.dans(x,y): c.append(lum(cap.pix(x,y)))
            x+=2.0
        y+=2.0
    r.sort();c.sort()
    print('%3d-%3d %10.1f %10.1f %8.1f'%(y0,y0+20,r[len(r)//2],c[len(c)//2],c[len(c)//2]-r[len(r)//2]))
print('\n== CONTROLE POSITIF : le fleuve (fill url(#k1-eau)) au centre vb(150,265) et la mer vb(150,20) ==')
for n,v in (('maquette',ref),('jeu     ',cap)):
    print('   %s fleuve %s ; mer %s ; fond bas-gauche vb(6,516) %s'%(n,hexa(v.mediane(150,265,2)[0]),hexa(v.mediane(150,20,2)[0]),hexa(v.mediane(6,516,1)[0])))
