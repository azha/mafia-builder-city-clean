# -*- coding: utf-8 -*-
# B1, piece maitresse : au-dessus du pupitre, la bande de la fiche est VIDE sur ~54 lignes,
# puis 2 lignes portent les SOMMETS des lettres du titre, tranches net par le panneau.
# Preuve 1 : profil max-mediane par ligne -> 54 lignes plates (son propre controle negatif),
#            puis 2 lignes qui sortent.
# Preuve 2 : le meme titre, rendu en caracteres, dans g3 (entier) et dans g4 (2 lignes).
import os, statistics
from PIL import Image
D = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'captures')
def op(n):
    im=Image.open(os.path.join(D,n)).convert('RGB'); print(f"[{n} ouverte en {im.size}]"); return im
def luma(p): return 0.2126*p[0]+0.7152*p[1]+0.0722*p[2]
for res, y0,y1, yt0,yt1 in (('2400',1650,1712,1700,1742),('1920',1170,1232,1220,1262)):
    g4=op(f'g4_apres_cuire_1080x{res}.png'); g3=op(f'g3_fiche_labo_1080x{res}.png')
    p4=g4.load()
    print(f"-- {res} PREUVE 1 : profil max-mediane de g4, x 300..780, y {y0}..{y1}")
    plates=0
    for y in range(y0,y1):
        row=[p4[x,y] for x in range(300,780)]
        l=[luma(p) for p in row]; med=statistics.median(l); mx=max(l)
        if mx-med<4: plates+=1
        else: print(f"     y={y} : mediane={med:6.1f} max={mx:6.1f} ecart={mx-med:6.1f}  <= encre")
    print(f"     lignes PLATES (ecart<4) dans la bande : {plates} sur {y1-y0} -> controle negatif integre")
    def art(im,x0,x1,ya,yb,lab,step=5):
        px=im.load(); print(f"-- {res} PREUVE 2 : {lab}  (1 colonne = {step} px)")
        for y in range(ya,yb):
            s=''.join(' ' if luma(px[x,y])<25 else ('.' if luma(px[x,y])<60 else ('o' if luma(px[x,y])<120 else '#')) for x in range(x0,x1,step))
            print(f'  {y:5d}|{s}|')
    art(g4,320,780,yt0+2,yt0+12,"g4 : ce qui depasse du pupitre")
    art(g3,320,780,yt0,yt0+8,"g3 : le MEME titre, entier (8 premieres lignes)")
