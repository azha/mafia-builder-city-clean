#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Le médaillon de jauge (contrôle positif : il existe des deux côtés) ; puis ce qui se trouve
SOUS lui — le jeu y pose un losange doré, la maquette rien.
Méthode : « or » = R>110, G>95, B<110 ; bbox de la composante dorée la plus large dans y<260.
"""
from PIL import Image
import os

BASE = "/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel"
SCR = "/home/erutheone/.cache/claude-tmp/claude-1000/s/689928088923/scratchpad/appro"
def est_or(c): return c[0] > 110 and c[1] > 95 and c[2] < 110

IMS = {
    "REF48":   f"{BASE}/ecran_appro/reference-1080x2102.png",
    "REF154":  f"{SCR}/cadre-154.png",
    "CAP2400": f"{BASE}/planches-client2-2026-12-22/E03_Chanedappro_1080x2400.png",
    "CAP1920": f"{BASE}/planches-client2-2026-12-22/E03_Chanedappro_1080x1920.png",
}
for nom, p in IMS.items():
    im = Image.open(p).convert("RGB"); px = im.load(); w, h = im.size
    print(f"=== {nom}  {os.path.basename(p)}  {w}x{h}")
    # anneau : colonne centrale x=540 — premier et dernier y doré de la zone haute
    pts = [(x, y) for y in range(0, 400) for x in range(380, 700) if est_or(px[x, y])]
    ys = [q[1] for q in pts]; xs = [q[0] for q in pts]
    print(f"  médaillon + tout ce qui est doré en x 380..700, y<400 : bbox x {min(xs)}..{max(xs)}  y {min(ys)}..{max(ys)}")
    # lignes dorées de cette zone, par paquets
    lignes = sorted(set(ys)); paquets = []
    for y in lignes:
        if paquets and y - paquets[-1][1] <= 2: paquets[-1][1] = y
        else: paquets.append([y, y])
    print(f"  paquets de lignes dorées : {[tuple(q) for q in paquets]}")
    for a, b in paquets:
        qs = [q for q in pts if a <= q[1] <= b]
        qx = [q[0] for q in qs]
        print(f"     y {a}..{b} ({b-a+1} px de haut)  x {min(qx)}..{max(qx)}  ({len(qs)} px dorés)")
