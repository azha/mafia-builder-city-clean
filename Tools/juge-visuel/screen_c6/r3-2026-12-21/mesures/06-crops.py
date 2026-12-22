#!/usr/bin/env python3
# 06 - decoupes a l'identique (aucun redimensionnement) pour trancher famille de police,
#      presence/absence d'etiquette, et casse. Chaque decoupe garde l'echelle 1:1.
from PIL import Image
import os

D = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
M = os.path.dirname(os.path.abspath(__file__))
def op(rel):
    p = os.path.join(D, rel)
    im = Image.open(p).convert("RGB")
    print(f"--- {os.path.basename(p)} {im.size[0]}x{im.size[1]}")
    return im

REF = op("reference-1080x2102.png")
J03 = op("captures/J03_HorizonPied_cbdae41a5_b64537793ca928205ab61b50e3226110b6f21e243_1080x2400.png")
J05 = op("captures/J05_HorizonVide_cbdae41a5_b64537793ca928205ab61b50e3226110b6f21e243_1080x2400.png")

C = [
 ("ref-carte1", REF, (80, 854, 1004, 1063)),
 ("jeu-carte1", J03, (80, 979, 1004, 1250)),
 ("ref-soustitre", REF, (180, 575, 900, 620)),
 ("jeu-soustitre", J03, (180, 655, 900, 700)),
 ("jeu-soustitre-vide", J05, (180, 655, 900, 700)),
 ("ref-pied", REF, (40, 1890, 1040, 2090)),
 ("jeu-pied", J03, (40, 1905, 1040, 2110)),
 ("jeu-vide-elast", J05, (46, 950, 1035, 1420)),
 ("jeu-haut-cadre", J03, (0, 480, 1080, 560)),
 ("jeu-bas-cadre", J03, (0, 2330, 1080, 2400)),
 ("ref-bas-cadre", REF, (0, 2040, 1080, 2102)),
 ("jeu-bandeau", J03, (0, 0, 1080, 250)),
 ("jeu-carte-droite", J03, (820, 979, 1010, 1250)),
 ("ref-carte-droite", REF, (820, 854, 1010, 1063)),
]
for nom, im, box in C:
    c = im.crop(box)
    out = os.path.join(M, f"crop-{nom}.png")
    c.save(out)
    print(f"  {nom}: {box} -> {c.size[0]}x{c.size[1]}  {os.path.basename(out)}")
