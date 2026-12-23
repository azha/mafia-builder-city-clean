#!/usr/bin/env python3
# côte à côte cadre | 1080x2400 | 1080x1920
import os
from PIL import Image
M=os.path.dirname(os.path.abspath(__file__)); P=os.path.join(M,'../../../planches-client2-2026-12-22')
for v,i in (('Vide',135),('Pistes',150),('Acteurs',151)):
    ims=[Image.open(f'{M}/cadre-{i}.png'),Image.open(f'{P}/E12_Dossier_{v}_1080x2400.png'),Image.open(f'{P}/E12_Dossier_{v}_1080x1920.png')]
    print(v,[x.size for x in ims])
    o=Image.new('RGB',(3280,2400),(255,0,255))
    for k,x in enumerate(ims): o.paste(x.convert('RGB'),(k*1100,0))
    o.save(f'{M}/cote-{v}.png')
