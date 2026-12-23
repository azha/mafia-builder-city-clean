#!/usr/bin/env python3
# 12 - (a) Contenu des tuiles : chiffre (bbox, hauteur, couleur) et libelle, tuile par tuile,
#      a partir des boites relevees en 03 (REF 50-361 / 384-695 / 718-1029 ; JEU 47-527 / 552-1032).
#      (b) Diff binaire du PANNEAU entre la capture 1080x1920 (t1s) et la capture 1080x2400 :
#      si le panneau est identique a l'offset pres, il n'y a NI reflux NI defilement entre les
#      deux resolutions.
# Repere (01) : REF y0=452 ; JEU-2400 y0=731 ; JEU-1920 y0=251 ; hauteur du panneau 1627.
# Controle positif (b) : le meme diff entre JEU-1920(t0) et JEU-2400 doit, lui, montrer des
# pixels differents (la legende du portrait manque a t0) - l'instrument discrimine donc.
from PIL import Image

R = "/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel"


def lum(p):
    return (p[0] * 299 + p[1] * 587 + p[2] * 114) // 1000


def mesure(nom, chemin, y0, tuiles):
    im = Image.open(chemin).convert("RGB")
    px = im.load()
    print(f"=== {nom} taille={im.size} panneau y0={y0}")
    for i, (xa, xb) in enumerate(tuiles, 1):
        for etiq, ya, yb, seuil in (("chiffre", 258, 320, 90), ("libelle", 322, 356, 70)):
            pts = [(x, y) for y in range(y0 + ya, y0 + yb)
                   for x in range(xa + 4, xb - 4) if lum(px[x, y]) > seuil]
            if not pts:
                print(f"   tuile {i} {etiq:8s} : AUCUNE ENCRE")
                continue
            xs = [p[0] for p in pts]
            ys = [p[1] for p in pts]
            cols = [px[x, y] for x, y in pts]
            cr = sorted(c[0] for c in cols)[len(cols) * 3 // 4]
            cg = sorted(c[1] for c in cols)[len(cols) * 3 // 4]
            cb = sorted(c[2] for c in cols)[len(cols) * 3 // 4]
            print(f"   tuile {i} [{xa},{xb}] {etiq:8s} bbox x=[{min(xs)},{max(xs)}] "
                  f"y_panneau=[{min(ys)-y0},{max(ys)-y0}] h={max(ys)-min(ys)+1} "
                  f"larg={max(xs)-min(xs)+1} couleur=({cr},{cg},{cb})")
    print()


mesure("REF-nominal", f"{R}/reputation/reference-1080x2102.png", 452,
       [(50, 361), (384, 695), (718, 1029)])
mesure("JEU-2400", f"{R}/passe-complete-2026-12-22/002-screen-b3-reputation-1080x2400.png", 731,
       [(47, 527), (552, 1032)])

print("--- (b) diff du panneau entre resolutions (1627 lignes x 1080 colonnes) ---")
a = Image.open(f"{R}/passe-complete-2026-12-22/002-screen-b3-reputation-1080x2400.png").convert("RGB")
b = Image.open(f"{R}/passe-complete-2026-12-22/004-screen-b3-reputation-t1s-1080x1920.png").convert("RGB")
c = Image.open(f"{R}/passe-complete-2026-12-22/002-screen-b3-reputation-1080x1920.png").convert("RGB")
print(f"2400={a.size}  1920-t1s={b.size}  1920-t0={c.size}")
pa, pb, pc = a.load(), b.load(), c.load()
for etiq, src, y0s in (("1920-t1s vs 2400", pb, 251), ("CONTROLE+ 1920-t0 vs 2400", pc, 251)):
    diff = 0
    maxd = 0
    for y in range(0, 1627):
        for x in range(0, 1080, 2):
            p1 = pa[x, 731 + y]
            p2 = src[x, y0s + y]
            d = max(abs(p1[0] - p2[0]), abs(p1[1] - p2[1]), abs(p1[2] - p2[2]))
            if d > 6:
                diff += 1
            maxd = max(maxd, d)
    print(f"  {etiq:28s} pixels differents (>6/255) = {diff} sur {1627*540} ; ecart max = {maxd}")
