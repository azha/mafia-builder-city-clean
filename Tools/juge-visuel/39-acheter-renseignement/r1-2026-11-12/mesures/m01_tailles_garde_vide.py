#!/usr/bin/env python3
# m01 — tailles de TOUTES les images lues + garde anti-vide (>= 5 % de pixels non noirs)
# Controle positif : les 4 references doivent faire 1080x2102 (dossier.md), les captures 1080x1920 / 1080x2400.
# Controle negatif : une image entierement noire fabriquee a la volee doit donner 0,00 % -> l'instrument discrimine.
import os
from PIL import Image

BASE = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))

def part_non_noir(im, seuil=16):
    im = im.convert("RGB")
    n = 0
    tot = 0
    px = im.load()
    w, h = im.size
    for y in range(0, h, 2):
        for x in range(0, w, 2):
            r, g, b = px[x, y]
            tot += 1
            if r > seuil or g > seuil or b > seuil:
                n += 1
    return 100.0 * n / tot

print("== tailles lues ==")
for d in ("reference", "captures"):
    for f in sorted(os.listdir(os.path.join(BASE, d))):
        p = os.path.join(BASE, d, f)
        im = Image.open(p)
        print("%-24s %-40s %s %s  non-noir=%.2f%%" % (d, f, im.size, im.mode, part_non_noir(im)))

print()
print("== controle negatif : image noire 1080x1920 ==")
noir = Image.new("RGB", (1080, 1920), (0, 0, 0))
print("noire 1080x1920 ->", noir.size, "non-noir=%.2f%%" % part_non_noir(noir))
print("== controle positif : image blanche 1080x1920 ==")
blanc = Image.new("RGB", (1080, 1920), (255, 255, 255))
print("blanche 1080x1920 ->", blanc.size, "non-noir=%.2f%%" % part_non_noir(blanc))
