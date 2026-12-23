#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""14 — Remplissage de la QUEUE comparé au fond de la BULLE **a la meme rangee y**
(le script 07 les avait pris a 30 px d'ecart, sur un fond en degrade : non homologue).
Controle positif : cote reference, queue et bulle doivent sortir proches (la maquette les peint
du meme fond) ; si l'instrument les separe deja la, il ne mesure pas ce qu'on croit.
"""
import os
from PIL import Image
ICI = os.path.dirname(os.path.abspath(__file__))
R = os.path.abspath(os.path.join(ICI, "..", "..", ".."))
REF = os.path.join(R, "exceptions", "reference-\u2468-1080x2102.png")
CAP = os.path.join(R, "passe-complete-2026-12-22", "066-screen-5-exceptions-1080x2400.png")
ims = {}
for k, p in (("REF", REF), ("CAP", CAP)):
    im = Image.open(p).convert("RGB"); ims[k] = im
    print("%s : %s taille=%s" % (k, os.path.basename(p), im.size))
print()
def med(im, cx, cy, n=7):
    px = im.load(); v = [[], [], []]; h = n // 2
    for dx in range(-h, h+1):
        for dy in range(-h, h+1):
            c = px[cx+dx, cy+dy]
            for i in range(3): v[i].append(c[i])
    return tuple(sorted(a)[len(a)//2] for a in v)
# y pris au CENTRE de la queue, de chaque cote ; x bulle choisi hors texte (marge droite interne)
for k, (yq, xq, xb) in (("REF", (1568, 275, 1010)), ("CAP", (1920, 272, 1015))):
    q = med(ims[k], xq, yq); b = med(ims[k], xb, yq)
    print("  %s  y=%d : queue(x=%d)=%s   bulle(x=%d)=%s   delta par canal=%s"
          % (k, yq, xq, q, xb, b, tuple(b[i]-q[i] for i in range(3))))
