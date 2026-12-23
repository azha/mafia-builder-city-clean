# 17 — le PIED de carte (legende de la maquette) et le BOUTON « Chaleur » du jeu
#      .carte-pied : texte italique Georgia 9.5px, couleur var(--creme-2) #b9ad92,
#                    sur linear-gradient(180deg,transparent,#0a0f18ee), padding 8px 14px 12px
from commun import Vue, hexa, lum, contraste
ref=Vue('reference-1080x2102.png'); cap=Vue('captures/hors-chrome-2026-12-21.png')
print('\n--- 1) le texte du pied existe-t-il ? pixels clairs (lum>120) dans la bande vb y=495..513, x=10..290, BOUTON EXCLU ---')
for n,v in (('maquette #22',ref),('jeu 21/12',cap)):
    k=0;tot=0;cols=[]
    y=495.0
    while y<=513.0:
        x=10.0
        while x<=290.0:
            dans_bouton = (7.0<=x<=56.0 and 505.5<=y<=516.5)   # bbox du bouton « Chaleur », script 18
            if v.dans(x,y) and not dans_bouton:
                tot+=1; c=v.pix(x,y)
                if lum(c)>120: k+=1; cols.append(c)
            x+=0.3
        y+=0.3
    med=tuple(sorted(c[i] for c in cols)[len(cols)//2] for i in range(3)) if cols else None
    print('   %-13s %6d / %6d pixels clairs (%.2f %%)  mediane de l encre %s'%(n,k,tot,100.0*k/tot,hexa(med) if med else '--'))
print('\n--- 2) le degrade du pied : luminance mediane d une ligne, vb y=470 a 515 ---')
for n,v in (('maquette #22',ref),('jeu 21/12',cap)):
    out=[]
    for y in range(470,516,5):
        ech=[]
        x=10.0
        while x<=290.0:
            if v.dans(x,y): ech.append(lum(v.pix(x,y)))
            x+=1.0
        ech.sort(); out.append('%5.1f'%ech[len(ech)//2])
    print('   %-13s %s'%(n,' '.join(out)))
print('   %-13s %s'%('vb y',' '.join('%5d'%y for y in range(470,516,5))))
print('\n--- 3) le bouton « Chaleur : affichee » : voir le script 18 (composante connexe, bbox juste) ---')
