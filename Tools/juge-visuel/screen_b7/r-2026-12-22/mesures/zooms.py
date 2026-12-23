#!/usr/bin/env python3
# recadrages côte à côte (maquette au-dessus / capture dessous)
import os
from PIL import Image
M=os.path.dirname(os.path.abspath(__file__)); P=os.path.join(M,'../../../planches-client2-2026-12-22')
def op(p):
    im=Image.open(p).convert('RGB'); print(os.path.basename(p),im.size); return im
def z(nom,boites):
    cr=[op(p).crop(b) for p,b in boites]
    o=Image.new('RGB',(max(c.width for c in cr),sum(c.height+12 for c in cr)),(255,0,255)); y=0
    for c in cr: o.paste(c,(0,y)); y+=c.height+12
    o.save(f'{M}/zoom-{nom}.png')
z('compteurs',[(f'{M}/cadre-150.png',(40,690,1040,850)),(f'{P}/E12_Dossier_Pistes_1080x2400.png',(40,750,1040,930))])
z('rangees',[(f'{M}/cadre-151.png',(80,850,1000,1090)),(f'{P}/E12_Dossier_Acteurs_1080x2400.png',(80,970,1000,1210))])
z('hud',[(f'{M}/cadre-135.png',(0,0,1080,240)),(f'{P}/E12_Dossier_Vide_1080x2400.png',(0,0,1080,240))])
z('colonnes',[(f'{M}/cadre-%d.png'%i,(60,880,1020,1240)) for i in (131,153)]+[(f'{P}/E12_Dossier_Pistes_1080x2400.png',(60,960,1020,1340))])
z('corps',[(f'{M}/cadre-135.png',(60,1830,700,2060)),(f'{P}/E12_Dossier_Vide_1080x2400.png',(60,1860,700,2090))])
