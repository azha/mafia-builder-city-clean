#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""m3 — (a) balayage du filet haut de bande basse sur TOUTE la largeur et aux 3 captures,
(b) retraits internes des cartes, (c) chrome partage (HUD + barre d'onglets) E06 vs E05,
(d) couche globale (densite d'encre, luminance).
Controle positif : le filet DOIT etre trouve dans la reference par le meme balayage (sinon l'instrument ne mesure rien).
"""
from PIL import Image

S = "/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel/ecran_demolition/"
P = "/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel/planches-client2-2026-12-22/"
IM = {
    "REF149": S + "reference-sites-1080x2102.png",
    "CAP2400": P + "E06_Dmolition_1080x2400.png",
    "CAP1920": P + "E06_Dmolition_1080x1920.png",
    "CAPBAS1920": P + "E06_Dmolition_bas_1080x1920.png",
    "LOI2400": P + "E05_Loi_1080x2400.png",
}
ouv = {}
for k, v in IM.items():
    im = Image.open(v).convert("RGB")
    ouv[k] = im
    print(f"ouvert {k:10s} {v.split('/')[-1]:34s} taille={im.size[0]}x{im.size[1]}")


def med(im, x0, y0, x1, y1):
    px = im.load()
    pts = [px[x, y] for y in range(y0, y1) for x in range(x0, x1)]
    return tuple(sorted(p[i] for p in pts)[len(pts) // 2] for i in range(3))


print("\n(a) balayage : lignes dont la mediane depasse (30,35,45) juste au-dessus de la plaque bleue")
for k, y0, y1 in [("REF149", 1700, 1800), ("CAP2400", 1860, 1990), ("CAP1920", 1380, 1500),
                  ("CAPBAS1920", 1380, 1500)]:
    im = ouv[k]
    trouve = []
    for y in range(y0, y1):
        m = med(im, 6, y, 1074, y + 1)
        if m[2] >= 45 and m[1] >= 35:
            trouve.append((y, m))
    print(f"  {k:10s} y=[{y0},{y1}] -> {len(trouve)} ligne(s) de filet : {trouve[:3]}{' ...' if len(trouve)>3 else ''}")
    # extension X du filet dans la reference
    if trouve:
        y = trouve[0][0]
        px = im.load()
        xs = [x for x in range(0, 1080) if px[x, y][2] >= 45]
        print(f"             extension X du filet : x=[{min(xs)},{max(xs)}] ({max(xs)-min(xs)+1} px)")

print("\n(b) retraits internes des cartes de site (bord de carte -> encre)")
def encre_lignes(im, x0, x1, y0, y1, seuil=60):
    px = im.load()
    out = [y for y in range(y0, y1)
           if any(sum(px[x, y]) / 3 > seuil for x in range(x0, x1))]
    return (out[0], out[-1]) if out else None

for k, haut, bas, xa, xb in [("REF149", 1070, 1217, 88, 700), ("CAP2400", 995, 1159, 83, 700)]:
    im = ouv[k]
    e = encre_lignes(im, xa, xb, haut + 4, bas - 4)
    print(f"  {k:8s} carte [{haut},{bas}] hauteur={bas-haut}  encre={e}  "
          f"retrait_haut={e[0]-haut}  retrait_bas={bas-e[1]}")

print("\n(c) chrome partage : E06 vs E05 a 1080x2400")
a, b = ouv["CAP2400"], ouv["LOI2400"]
pa, pb = a.load(), b.load()
for nom, y0, y1 in [("bandeau haut (0-150)", 0, 150), ("barre d'onglets (2152-2400)", 2152, 2400)]:
    diff = sum(1 for y in range(y0, y1, 2) for x in range(0, 1080, 2)
               if max(abs(pa[x, y][i] - pb[x, y][i]) for i in range(3)) > 8)
    tot = len(range(y0, y1, 2)) * len(range(0, 1080, 2))
    print(f"  {nom:30s} pixels differents = {diff}/{tot} ({100*diff/tot:.2f} %)")

print("\n(d) couche globale : densite d'encre (part des pixels a >1,6x la luminance du fond) et luminance moyenne")
for k, y0, y1 in [("REF149", 434, 2097), ("CAP2400", 504, 2152), ("CAP1920", 403, 1720)]:
    im = ouv[k]
    px = im.load()
    vals = [sum(px[x, y]) / 3 for y in range(y0, y1, 3) for x in range(10, 1070, 3)]
    fond = sorted(vals)[len(vals) // 2]
    encre = sum(1 for v in vals if v > fond * 1.6)
    print(f"  {k:8s} panneau y=[{y0},{y1}] fond_median={fond:.1f} "
          f"luminance_moy={sum(vals)/len(vals):.1f} densite_encre={100*encre/len(vals):.2f} %")
