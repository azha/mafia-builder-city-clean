# -*- coding: utf-8 -*-
# Les decoupes citees dans le rapport. Toutes a la resolution NATIVE ; celles qui portent
# le suffixe _x2 sont agrandies ×2 au PLUS PROCHE VOISIN (aucun lissage, aucun pixel invente).
import os
from PIL import Image
D = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'captures')
O = os.path.join(os.path.dirname(os.path.abspath(__file__)), 'crops')
os.makedirs(O, exist_ok=True)
jobs = [
 ('g4_apres_cuire_1080x2400.png',(20,1640,1060,1760),'c_g4_2400_bandeorph',1),
 ('g2_acheter_1080x2400.png',(0,230,700,460),'c_g2_2400_hautgauche',1),
 ('g2_acheter_1080x2400.png',(40,1140,1050,1290),'c_g2_2400_r1',1),
 ('g2_acheter_bas_1080x1920.png',(0,1200,1080,1420),'c_g2bas_1920_findeliste',1),
 ('g3_fiche_labo_1080x2400.png',(0,1930,1080,2130),'c_g3_2400_cases',1),
 ('g0_district_1080x1920.png',(0,185,560,300),'c_g0_1920_lalisiere',2),
 ('g2_acheter_1080x1920.png',(0,185,560,300),'c_g2_1920_lalisiere',2),
 ('g2_acheter_1080x2400.png',(0,185,560,340),'c_g2_2400_lalisiere',2),
]
for n,box,out,k in jobs:
    im=Image.open(os.path.join(D,n))
    print(f"{n} ouverte en {im.size} ; decoupe {box} ; agrandissement ×{k} (plus proche voisin)")
    c=im.crop(box)
    if k!=1: c=c.resize((c.size[0]*k,c.size[1]*k), Image.NEAREST)
    c.save(os.path.join(O,out+'.png'))
    print(f"   -> crops/{out}.png {c.size}")
