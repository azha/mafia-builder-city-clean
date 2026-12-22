# 06 — CONTROLE : les deux captures portent-elles la MEME carte ? (zone carte seule : y 240..2140)
#      Si oui, la capture 26/09 peut temoigner du chrome sans contredire la carte du 21/12.
from commun import Vue, dmax
a=Vue('captures/hors-chrome-2026-12-21.png')
b=Vue('captures/sous-chrome-2026-09-26.png')
n=0; ec=0; mx=0; prem=None; pires=[]
for y in range(240,2141,2):
    for x in range(0,1080,2):
        n+=1
        d=dmax(a.px[x,y],b.px[x,y])
        if d>mx: mx=d
        if d>6:
            ec+=1
            if prem is None: prem=(x,y,a.px[x,y],b.px[x,y])
            if len(pires)<8: pires.append((x,y,a.px[x,y],b.px[x,y],d))
print('  pixels compares = %d ; ecarts > 6/255 = %d (%.4f %%) ; delta max = %d'%(n,ec,100.0*ec/n,mx))
print('  premier ecart :',prem)
print('  echantillon :',pires)
# CONTROLE NEGATIF : la meme comparaison dans le bandeau du haut doit, elle, differer
n2=0;ec2=0
for y in range(60,200,2):
    for x in range(0,1080,2):
        n2+=1
        if dmax(a.px[x,y],b.px[x,y])>6: ec2+=1
print('  CONTROLE NEGATIF (bandeau y=60..200) : %d/%d pixels differents (%.1f %%)'%(ec2,n2,100.0*ec2/n2))
