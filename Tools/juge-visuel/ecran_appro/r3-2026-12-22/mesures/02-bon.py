#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Zone « bon de commande » : capture 2400 contre le cadre 48 (reference-1080x2102.png).

usage : 02-bon.py <cadre-48.png>

Ancrage Y : haut de la plaque de titre (ref 434 / cap2400 504 ⇒ offset +70). X : 1:1 (×3,6 des deux côtés).
CONTRÔLE POSITIF : la largeur de l'écran (1080 px = 300 CSS) et le pas des filets pointillés.
"""
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from commun import ouvrir, mediane_fenetre, hauteur_capitale, REF48, CAP

ref = ouvrir(sys.argv[1])
cap = ouvrir(os.path.join(CAP, "E03_Chanedappro_1080x2400.png"))
OFF = 70  # cap_y = ref_y + 70  (haut de plaque : 434 -> 504)
print(f"\nancrage Y zone bon : cap_y = ref_y + {OFF}   (plaque de titre ref 434 / cap 504)")
print("ancrage X : identique (1080 px = 300 CSS des deux côtés)\n")


def bords_h(im, y, pred):
    """Premier et dernier x de la ligne y qui satisfont pred."""
    xs = [x for x in range(im.size[0]) if pred(im.getpixel((x, y)))]
    return (xs[0], xs[-1]) if xs else (None, None)


clair = lambda p: p[0] > 180 and p[1] > 170 and p[2] > 140   # papier crème
print("=== papier du bon : bords, et couleur d'aplat ===")
for nom, im, y in (("ref48 ", ref, 700), ("cap2400", cap, 770)):
    g, d = bords_h(im, y, clair)
    print(f"  {nom} y={y}: x_gauche={g} x_droit={d} largeur={d-g+1} ({(d-g+1)/1080*300:.1f} CSS)"
          f"  aplat={mediane_fenetre(im, (g+d)//2, y, 5)}")

print("\n=== haut / bas du papier (ligne pleine en crème) ===")
def etendue_v(im, x, pred, y0, y1):
    ys = [y for y in range(y0, y1) if pred(im.getpixel((x, y)))]
    return (ys[0], ys[-1]) if ys else (None, None)
for nom, im, y0, y1 in (("ref48 ", ref, 600, 1300), ("cap2400", cap, 650, 1200)):
    h, b = etendue_v(im, 540, clair, y0, y1)
    print(f"  {nom} x=540 : haut={h} bas={b} hauteur={b-h+1}")

print("\n=== rayon d'arrondi du coin haut-gauche du papier ===")
for nom, im, ytop, xg in (("ref48 ", ref, 643, 50), ("cap2400", cap, 713, 50)):
    # distance horizontale entre le bord gauche à y=ytop+1 et le bord gauche loin du coin
    xg_loin, _ = bords_h(im, ytop + 60, clair)
    dec = []
    for dy in range(0, 30):
        a, _ = bords_h(im, ytop + dy, clair)
        if a is not None:
            dec.append((dy, a - xg_loin))
    print(f"  {nom} bord gauche hors coin x={xg_loin} ; retrait par ligne : " +
          " ".join(f"{dy}:{d}" for dy, d in dec[:14]))

print("\n=== 4 filets pointillés : y, bornes x, période, couleur ===")
def filets(im, y0, y1, xg, xd, fond):
    """Lignes où la médiane de la bande est plus sombre que le papier de > 8."""
    out = []
    for y in range(y0, y1):
        m = mediane_fenetre(im, (xg + xd) // 2, y, 0)
        if fond[0] - m[0] > 8:
            out.append(y)
    # regrouper
    grp, cur = [], []
    for y in out:
        if cur and y - cur[-1] > 2:
            grp.append(cur); cur = []
        cur.append(y)
    if cur: grp.append(cur)
    return grp

for nom, im, y0, y1, xg, xd in (("ref48 ", ref, 700, 1000, 88, 992), ("cap2400", cap, 770, 1070, 88, 992)):
    fond = mediane_fenetre(im, 540, y0 + 5, 4)
    grp = filets(im, y0, y1, xg, xd, fond)
    print(f"  {nom} papier={fond} filets aux y : " + ", ".join(f"{g[0]}..{g[-1]}" for g in grp))
    if len(grp) >= 2:
        pas = [grp[i + 1][0] - grp[i][0] for i in range(len(grp) - 1)]
        print(f"          pas entre filets : {pas}")
    for g in grp[:1]:
        y = g[0]
        xs = [x for x in range(60, 1020) if fond[0] - im.getpixel((x, y))[0] > 8]
        if xs:
            # période du pointillé
            trous = [xs[i + 1] - xs[i] for i in range(len(xs) - 1) if xs[i + 1] - xs[i] > 1]
            print(f"          1er filet y={y} : x {xs[0]}..{xs[-1]} ; couleur={im.getpixel(((xs[0]+xs[-1])//2, y))}"
                  f" ; n segments={len(trous)+1}")

print("\n=== perforation basse (dents) ===")
for nom, im, y in (("ref48 ", ref, 1215), ("cap2400", cap, 1116)):
    xs = [x for x in range(40, 1040) if clair(im.getpixel((x, y)))]
    seg, cur = [], []
    for x in xs:
        if cur and x - cur[-1] > 1:
            seg.append(cur); cur = []
        cur.append(x)
    if cur: seg.append(cur)
    print(f"  {nom} y={y} : {len(seg)} dents, 1re {seg[0][0]}..{seg[0][-1]} (l={len(seg[0])}), "
          f"pas={seg[1][0]-seg[0][0] if len(seg)>1 else '-'}")

print("\n=== textes : hauteur de capitale et couleur ===")
# (nom, image, boîte, encre sombre sur papier clair)
cas = [
    ("ref48  'Pyralin'      ", ref, (88, 672, 300, 720)),
    ("cap2400'Pyralin'      ", cap, (88, 742, 300, 790)),
    ("ref48  'BON DE COMMANDE'", ref, (700, 690, 995, 716)),
    ("cap2400'BON DE COMMANDE'", cap, (700, 760, 995, 786)),
    ("ref48  'À QUOI ÇA SERT'", ref, (88, 768, 330, 796)),
    ("cap2400'À QUOI ÇA SERT'", cap, (88, 838, 330, 866)),
    ("ref48  valeur 'pour le brindle'", ref, (735, 766, 995, 800)),
    ("cap2400valeur 'pour le brindle'", cap, (735, 836, 995, 870)),
]
for nom, im, b in cas:
    r = hauteur_capitale(im, b, True, 60)
    # couleur de l'encre : le pixel le plus sombre de la boîte, médiane des 25 plus sombres
    px = [im.getpixel((x, y)) for x in range(b[0], b[2]) for y in range(b[1], b[3])]
    px.sort(key=lambda p: p[0] + p[1] + p[2])
    enc = tuple(sorted(c[k] for c in px[:25])[12] for k in range(3))
    print(f"  {nom}: encre y {r[0]}..{r[1]} h={r[2]} px ({r[2]/3.6:.1f} CSS)  couleur≈{enc}")

print("\n=== valeur 'LE PRIX' (rouge des deux côtés) ===")
for nom, im, b in (("ref48  ", ref, (760, 900, 995, 940)), ("cap2400", cap, (760, 970, 995, 1010))):
    px = [im.getpixel((x, y)) for x in range(b[0], b[2]) for y in range(b[1], b[3])]
    rouges = [p for p in px if p[0] - p[2] > 40 and p[0] > 100]
    rouges.sort(key=lambda p: -(p[0] - p[2]))
    m = tuple(sorted(c[k] for c in rouges[:40])[20] for k in range(3)) if rouges else None
    print(f"  {nom} n px rouges={len(rouges)}  rouge le plus saturé (médiane des 40)={m}")
