# Decoupes a la resolution NATIVE (aucun reechantillonnage) pour l'oeil.
import os, sys
from PIL import Image
D = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'captures')
OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), 'crops')
os.makedirs(OUT, exist_ok=True)
jobs = [
    ('g0_district_1080x2400.png', (0, 130, 620, 400), 'c_g0_2400_retour'),
    ('g1_famille_1080x2400.png',  (0, 130, 620, 400), 'c_g1_2400_retour'),
    ('g0_district_1080x1920.png', (0, 130, 620, 400), 'c_g0_1920_retour'),
    ('g1_famille_1080x1920.png',  (0, 130, 620, 400), 'c_g1_1920_retour'),
    ('g3_fiche_labo_1080x2400.png', (0, 1930, 1080, 2130), 'c_g3_2400_cases'),
    ('g3_fiche_labo_1080x1920.png', (0, 1450, 1080, 1660), 'c_g3_1920_cases'),
    ('g4_apres_cuire_1080x2400.png', (0, 1640, 1080, 2140), 'c_g4_2400_pupitre'),
    ('g4_apres_cuire_1080x1920.png', (0, 1170, 1080, 1660), 'c_g4_1920_pupitre'),
    ('g2_acheter_bas_1080x1920.png', (0, 1200, 1080, 1420), 'c_g2bas_1920_findeliste'),
    ('g2_acheter_1080x1920.png', (0, 1230, 1080, 1420), 'c_g2_1920_coupe'),
]
for n, box, out in jobs:
    im = Image.open(os.path.join(D, n))
    print(f"{n} ouverte en {im.size} ; decoupe {box}")
    im.crop(box).save(os.path.join(OUT, out + '.png'))
    print(f"   -> crops/{out}.png {(box[2]-box[0])}x{(box[3]-box[1])}")
