# -*- coding: utf-8 -*-
# La fiche du labo : son BAS, cherche en remontant depuis le dock (les passes F et D
# echouaient parce qu'une colonne isolee tombe sur du contenu et qu'une moyenne de ligne
# attrape le dock). Methode : 1re ligne, en remontant depuis le haut du dock, ou AU MOINS
# 3 colonnes temoins (x=50, x=540, x=1030) sont sombres ensemble.
# CONTROLE POSITIF : le haut trouve de la meme facon doit valoir 1652/1172 (liseré doré).
# CONTROLE NEGATIF : dans g0 (sans fiche) aucune ligne ne satisfait le test.
import os
from PIL import Image
D = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'captures')
def op(n):
    im=Image.open(os.path.join(D,n)).convert('RGB'); print(f"[{n} ouverte en {im.size}]"); return im
def luma(p): return 0.2126*p[0]+0.7152*p[1]+0.0722*p[2]
for res, ydock in (('2400',2150),('1920',1700)):
    g3=op(f'g3_fiche_labo_1080x{res}.png'); g0=op(f'g0_district_1080x{res}.png'); g4=op(f'g4_apres_cuire_1080x{res}.png')
    for nom,im in (('g3 (fiche)',g3),('g0 (CONTROLE NEGATIF, pas de fiche)',g0)):
        px=im.load()
        test=lambda y: all(luma(px[x,y])<55 for x in (50,540,1030))
        ys=[y for y in range(500,ydock) if test(y)]
        if not ys: print(f"  {res} {nom:38s} : AUCUNE ligne -> 0"); continue
        seg=[];cur=[ys[0]]
        for y in ys[1:]:
            if y-cur[-1]<=2: cur.append(y)
            else: seg.append(cur);cur=[y]
        seg.append(cur); s=max(seg,key=len)
        print(f"  {res} {nom:38s} : y {s[0]}..{s[-1]}  hauteur={s[-1]-s[0]+1} px = {100*(s[-1]-s[0]+1)/im.size[1]:.1f} %")
        if nom.startswith('g3'): F0,F1=s[0],s[-1]
    p4=g4.load()
    pp=[y for y in range(500,ydock+50) if all(p4[x,y]==(22,22,28) for x in range(120,960,3))]
    print(f"  {res} PUPITRE y {min(pp)}..{max(pp)} ({max(pp)-min(pp)+1} px, {100*(max(pp)-min(pp)+1)/g4.size[1]:.1f} %)")
    print(f"  {res} >> FICHE {F1-F0+1} px vs PUPITRE {max(pp)-min(pp)+1} px : ecart {(max(pp)-min(pp)+1)-(F1-F0+1):+d} px")
    print(f"  {res} >> le pupitre descend {max(pp)-F1:+d} px sous le bas de la fiche")
    print(f"  {res} >> bande orpheline = haut du pupitre {min(pp)} - liseré doré de la fiche {1652 if res=='2400' else 1172} = {min(pp)-(1652 if res=='2400' else 1172)} px")
