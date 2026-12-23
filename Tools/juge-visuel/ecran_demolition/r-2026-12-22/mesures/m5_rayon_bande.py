#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""m5 — rayon d'arrondi des cartes de site, haut de la bande basse aux 3 captures,
couleur de l'intertitre. Controle positif : le meme profil de coin, pris des deux cotes, doit
donner le meme rayon a 2 px pres (tolerance du mandat) — mesure, pas valeur attendue.
"""
from PIL import Image

S = "/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel/ecran_demolition/"
P = "/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel/planches-client2-2026-12-22/"
IM = {"REF149": S + "reference-sites-1080x2102.png",
      "CAP2400": P + "E06_Dmolition_1080x2400.png",
      "CAP1920": P + "E06_Dmolition_1080x1920.png",
      "CAPBAS1920": P + "E06_Dmolition_bas_1080x1920.png"}
o = {}
for k, v in IM.items():
    o[k] = Image.open(v).convert("RGB")
    print(f"ouvert {k:10s} {v.split('/')[-1]:32s} {o[k].size[0]}x{o[k].size[1]}")


def rayon(im, ytop, xleft, fond):
    """profil du coin haut-gauche : premier x 'non-fond' pour les 24 premieres lignes."""
    px = im.load()
    prof = []
    for dy in range(0, 24):
        y = ytop + dy
        x = xleft
        while x < xleft + 40 and max(abs(px[x, y][i] - fond[i]) for i in range(3)) < 6:
            x += 1
        prof.append(x - xleft)
    stable = prof[-1]
    r = max(i for i, v in enumerate(prof) if v > stable) + 1 if any(v > stable for v in prof) else 0
    return prof, r


print("\n-- rayon du coin haut-gauche, carte de site 1 --")
p, r = rayon(o["REF149"], 1070, 44, o["REF149"].load()[20, 1150])
print(f"  REF149  profil={p}  rayon~{r} px image ({r/3.6:.1f} px CSS)")
p, r = rayon(o["CAP2400"], 995, 40, o["CAP2400"].load()[20, 1080])
print(f"  CAP2400 profil={p}  rayon~{r} px image ({r/3.6:.1f} px CSS)")


def med(im, x0, y0, x1, y1):
    px = im.load()
    pts = [px[x, y] for y in range(y0, y1) for x in range(x0, x1)]
    return tuple(sorted(p[i] for p in pts)[len(pts) // 2] for i in range(3))


print("\n-- haut de la bande basse (1re ligne dont la mediane vire au bleu : b-g >= 5) --")
for k, y0, y1 in [("REF149", 1700, 1800), ("CAP2400", 1880, 1990),
                  ("CAP1920", 1380, 1500), ("CAPBAS1920", 1380, 1500)]:
    im = o[k]
    t = None
    for y in range(y0, y1):
        m = med(im, 6, y, 1074, y + 1)
        if m[2] - m[1] >= 5:
            t = (y, m)
            break
    print(f"  {k:10s} -> {t}")

print("\n-- intertitre 'VOS N SITES' : couleur du texte --")
def couleur(im, x0, y0, x1, y1, s=60):
    px = im.load()
    pts = [px[x, y] for y in range(y0, y1) for x in range(x0, x1) if sum(px[x, y]) / 3 > s]
    return tuple(sorted(p[i] for p in pts)[int(len(pts) * .9)] for i in range(3)), len(pts)

print("  REF", couleur(o["REF149"], 48, 1025, 330, 1046))
print("  CAP", couleur(o["CAP2400"], 48, 948, 330, 969))
