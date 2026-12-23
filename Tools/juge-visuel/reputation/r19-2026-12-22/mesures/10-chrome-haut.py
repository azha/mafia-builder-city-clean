#!/usr/bin/env python3
# 10 - Le bandeau haut (ARGENT / medaillon de chaleur / JOUR). La reference en montre un ;
# la capture de ㊲ montre le decor seul. Avant d'en faire un ecart, on verifie que le HARNAIS
# de capture sait rendre ce bandeau : on mesure la meme bande sur d'autres captures de la MEME
# passe (meme client, meme jour).
# Bande mesuree : y 0..(haut du panneau - 10), x 0..1079. Encre = lum > 70 (le decor de ville
# est sous 70 ; controle ci-dessous).
# Controle positif : sur la reference, la bande doit etre pleine d'encre (le bandeau y est).
# Controle negatif : la bande y 230..430 de la reference (decor de ville seul) doit etre quasi vide.
from PIL import Image

R = "/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel"
CAS = [
    ("REF-nominal", f"{R}/reputation/reference-1080x2102.png", 452),
    ("JEU-2400 (㊲)", f"{R}/passe-complete-2026-12-22/002-screen-b3-reputation-1080x2400.png", 731),
    ("JEU-1920 (㊲)", f"{R}/passe-complete-2026-12-22/002-screen-b3-reputation-1080x1920.png", 251),
    ("autre ecran 039 'sous chrome'", f"{R}/passe-complete-2026-12-22/039-screen-2a-fiche-sous-chrome-1080x2400.png", None),
    ("autre ecran 013 c1", f"{R}/passe-complete-2026-12-22/013-screen-c1-1080x2400.png", None),
    ("autre ecran 017 la famille", f"{R}/passe-complete-2026-12-22/017-la-famille-1080x2400.png", None),
    ("autre ecran 026 revue du jour", f"{R}/passe-complete-2026-12-22/026-la-revue-du-jour-1080x2400.png", None),
]


def lum(p):
    return (p[0] * 299 + p[1] * 587 + p[2] * 114) // 1000


for nom, chemin, y0 in CAS:
    im = Image.open(chemin).convert("RGB")
    px = im.load()
    w, h = im.size
    yb = (y0 - 10) if y0 else 420
    enc = 0
    tot = 0
    mx = 0
    for y in range(0, min(yb, 420), 2):
        for x in range(0, w, 2):
            v = lum(px[x, y])
            mx = max(mx, v)
            tot += 1
            if v > 70:
                enc += 1
    print(f"{nom:32s} taille={im.size} bande y=[0,{min(yb,420)}] encre={enc:6d}/{tot:6d} "
          f"({100.0*enc/tot:5.2f}%) lum_max={mx}")

print()
print("--- controle negatif : bande de decor seul (y 230..430) de la reference ---")
im = Image.open(f"{R}/reputation/reference-1080x2102.png").convert("RGB")
px = im.load()
enc = tot = 0
mx = 0
for y in range(230, 430, 2):
    for x in range(0, 1080, 2):
        v = lum(px[x, y])
        mx = max(mx, v)
        tot += 1
        if v > 70:
            enc += 1
print(f"REF decor seul : encre={enc}/{tot} ({100.0*enc/tot:.2f}%) lum_max={mx}")
