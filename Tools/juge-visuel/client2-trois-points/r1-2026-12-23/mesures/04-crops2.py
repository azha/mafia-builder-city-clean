import os
from PIL import Image
D = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'captures')
OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), 'crops')
os.makedirs(OUT, exist_ok=True)
jobs = [
    ('g2_acheter_1080x2400.png', (0, 230, 700, 460), 'c_g2_2400_hautgauche'),
    ('g2_acheter_1080x1920.png', (0, 230, 700, 460), 'c_g2_1920_hautgauche'),
    ('g4_apres_cuire_1080x2400.png', (0, 1620, 1080, 1760), 'c_g4_2400_fantome'),
    ('g4_apres_cuire_1080x1920.png', (0, 1150, 1080, 1290), 'c_g4_1920_fantome'),
    ('g3_fiche_labo_1080x2400.png', (0, 1620, 1080, 1780), 'c_g3_2400_hautfiche'),
    ('g4_apres_cuire_1080x2400.png', (0, 2020, 1080, 2130), 'c_g4_2400_cta'),
    ('g3_fiche_labo_1080x1920.png', (0, 1440, 1080, 1620), 'c_g3_1920_casesbis'),
    ('g0_district_1080x1920.png', (0, 130, 620, 400), 'c_g0_1920_retourbis'),
    ('g1_famille_1080x1920.png', (0, 130, 620, 400), 'c_g1_1920_retourbis'),
]
for n, box, out in jobs:
    im = Image.open(os.path.join(D, n))
    print(f"{n} ouverte en {im.size} ; decoupe {box}")
    im.crop(box).save(os.path.join(OUT, out + '.png'))
