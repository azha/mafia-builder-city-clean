#!/usr/bin/env python3
# hauteur des chiffres du montant (masque couleur or) ; encre à l'intérieur des 4 ronds du dock
import os
from PIL import Image
M=os.path.dirname(os.path.abspath(__file__)); P=os.path.join(M,'../../../planches-client2-2026-12-22')
def op(p):
    im=Image.open(p).convert('RGB'); print('lu',os.path.basename(p),im.size); return im
for n,im in (('ref',op(f'{M}/cadre-135.png')),('jeu',op(f'{P}/E12_Dossier_Vide_1080x2400.png'))):
    c=im.crop((30,68,340,130)); m=Image.new('L',c.size)
    m.putdata([255 if p[0]>170 and p[1]>130 and p[2]<150 and p[0]-p[2]>60 else 0 for p in c.getdata()])
    b=m.getbbox(); print(n,'montant or : x,y,l,h',(b[0]+30,b[1]+68,b[2]-b[0],b[3]-b[1]))
j=op(f'{P}/E12_Dossier_Vide_1080x2400.png')
# centres des ronds (repérés sur la capture)
for x in (256,443,629,816):
    px=list(j.crop((x-30,2207,x+30,2267)).convert('L').getdata())
    print('rond x',x,'luminance min/max au centre 60x60 :',min(px),max(px))
