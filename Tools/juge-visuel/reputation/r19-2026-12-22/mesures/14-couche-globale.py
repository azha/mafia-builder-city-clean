#!/usr/bin/env python3
# 14 - Couche globale du PANNEAU (la zone comparable : meme largeur, meme hauteur 1627) :
# palette quantifiee, luminance moyenne, densite d'encre ; plus la masse d'encre de la boite
# d'explication (REF y_panneau 1198..1465 / JEU 1201..1460) ; plus la couleur des sous-titres de
# rangee au 90e centile (coeur des traits, hors frange d'anti-crenelage).
# Repere (01) : REF y0=452 ; JEU-2400 y0=731.
# Controle positif : la couleur dominante doit etre le meme bleu nuit des deux cotes.
# Controle negatif : la part d'encre de la boite d'explication doit differer (texte manquant).
from PIL import Image

R = "/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel"
CAS = [
    ("REF-nominal", f"{R}/reputation/reference-1080x2102.png", 452, 0, (1198, 1465)),
    ("JEU-2400", f"{R}/passe-complete-2026-12-22/002-screen-b3-reputation-1080x2400.png", 731, -3, (1201, 1460)),
]


def lum(p):
    return (p[0] * 299 + p[1] * 587 + p[2] * 114) // 1000


for nom, chemin, y0, dx, (ba, bb) in CAS:
    im = Image.open(chemin).convert("RGB")
    print(f"=== {nom} taille={im.size}")
    pan = im.crop((18 + (3 if dx == 0 else 0), y0, 1062 + (0 if dx else -3), y0 + 1627))
    px = pan.load()
    w, h = pan.size
    print(f"   panneau decoupe : {pan.size}")
    q = pan.quantize(colors=6, method=Image.MEDIANCUT).convert("RGB")
    cnt = {}
    for x, y, in [(x, y) for y in range(0, h, 3) for x in range(0, w, 3)]:
        c = q.getpixel((x, y))
        cnt[c] = cnt.get(c, 0) + 1
    tot = sum(cnt.values())
    print("   palette (6 couleurs quantifiees) :")
    for c, n in sorted(cnt.items(), key=lambda t: -t[1]):
        print(f"      {c}  {100.0*n/tot:5.1f}%")
    s = 0
    n = 0
    enc = 0
    for y in range(0, h, 2):
        for x in range(0, w, 2):
            v = lum(px[x, y])
            s += v
            n += 1
            if v > 55:
                enc += 1
    print(f"   luminance moyenne = {s/n:.1f} ; densite d'encre (lum>55) = {100.0*enc/n:.2f}%")
    # boite d'explication
    im2 = im.convert("RGB")
    p2 = im2.load()
    enc = tot2 = 0
    for y in range(y0 + ba + 4, y0 + bb - 4):
        for x in range(80 + dx, 1005 + dx, 2):
            tot2 += 1
            if lum(p2[x, y]) > 55:
                enc += 1
    print(f"   boite d'explication y_panneau[{ba},{bb}] (h={bb-ba}) : encre={enc}/{tot2} "
          f"({100.0*enc/tot2:.2f}%)")
    # sous-titres de rangee, 90e centile
    rangees = [(607, 626), (723, 741), (837, 856), (952, 967)] if dx == 0 else \
              [(576, 595), (684, 702), (790, 809), (897, 913)]
    for i, (a, b) in enumerate(rangees, 1):
        pts = [p2[x, y] for y in range(y0 + a, y0 + b + 1) for x in range(620 + dx, 1000 + dx)
               if lum(p2[x, y]) > 60]
        if not pts:
            print(f"   sous-titre rangee {i} : aucune encre")
            continue
        k = int(len(pts) * 0.90)
        cr = sorted(p[0] for p in pts)[k]
        cg = sorted(p[1] for p in pts)[k]
        cb = sorted(p[2] for p in pts)[k]
        print(f"   sous-titre rangee {i} : 90e centile = ({cr},{cg},{cb}) sur {len(pts)} px")
    print()
