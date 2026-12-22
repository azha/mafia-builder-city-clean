#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Contrôle de l'instrument : le cadre 125 re-rendu == la référence ratifiée du dossier ?
Contrôle POSITIF  : cadre 125 re-rendu vs screen_c1/reference-1080x2102.png  -> doit etre 0 px
Contrôle NEGATIF  : cadre 129 (« Rien ce matin ») vs la meme reference        -> doit etre > 0 px
"""
from PIL import Image, ImageChops
import sys, hashlib, os

REF = "/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel/screen_c1/reference-1080x2102.png"
SCR = "/home/erutheone/.cache/claude-tmp/claude-1000/s/689928088923/scratchpad/ref-journal"

def sha(p):
    return hashlib.sha256(open(p, "rb").read()).hexdigest()[:16]

def diff(a, b):
    ia, ib = Image.open(a).convert("RGB"), Image.open(b).convert("RGB")
    print(f"  ouvre {os.path.basename(a)} {ia.size}  sha256:{sha(a)}")
    print(f"  ouvre {os.path.basename(b)} {ib.size}  sha256:{sha(b)}")
    assert ia.size == ib.size, (ia.size, ib.size)
    d = ImageChops.difference(ia, ib).convert("L")
    n = sum(1 for v in d.getdata() if v > 3)
    bbox = d.point(lambda v: 255 if v > 3 else 0).getbbox()
    print(f"  pixels differents (>3/255) : {n}   bbox {bbox}")
    return n

print("== CONTROLE POSITIF : cadre 125 re-rendu vs reference ratifiee ==")
p = diff(f"{SCR}/cadre-125.png", REF)
print("== CONTROLE NEGATIF : cadre 129 (Rien ce matin) vs reference ratifiee ==")
n = diff(f"{SCR}/cadre-129.png", REF)
print()
print(f"VERDICT instrument : positif={p} (attendu 0)   negatif={n} (attendu >0)")
sys.exit(0 if (p == 0 and n > 0) else 1)
