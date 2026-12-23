#!/usr/bin/env python3
# centrage vertical du libellé RENSEIGNEMENT dans son bouton (1re rangée)
import os
from PIL import Image
M=os.path.dirname(os.path.abspath(__file__)); P=os.path.join(M,'../../../planches-client2-2026-12-22')
for n,p,y0,y1 in (('ref',f'{M}/cadre-151.png',850,960),('2400',f'{P}/E12_Dossier_Acteurs_1080x2400.png',975,1085),('1920',f'{P}/E12_Dossier_Acteurs_1080x1920.png',875,985)):
    im=Image.open(p).convert('RGB'); print(n,im.size)
    x=760
    lignes=[y for y in range(y0,y1) if sum(im.getpixel((x-28 if n!='ref' else x-20,y)))>0]
    txt=[y for y in range(y0,y1) if any(sum(im.getpixel((i,y)))>240 for i in range(760,940))]
    col=[(y,im.getpixel((935,y))) for y in range(y0,y1)]
    bords=[y for y,c in col if 55<=c[2]<=85 and c[0]<50]
    print(' bords bouton y:',bords,' encre libellé y:',(txt[0],txt[-1]) if txt else None)
