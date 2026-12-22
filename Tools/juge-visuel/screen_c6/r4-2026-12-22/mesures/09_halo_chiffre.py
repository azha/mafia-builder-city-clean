#!/usr/bin/env python3
# 09 — Halo du chiffre de compteur (CSS .fen b text-shadow 0 0 8px #7fd4d999) et halo interne
# de .fen (box-shadow inset 0 0 10px #7fd4d91f). On coupe HORIZONTALEMENT a mi-hauteur du
# chiffre, a droite du dernier glyphe, et on lit la retombee vers le fond.
# Controle positif : dans la REFERENCE le fond de .fen loin de tout glyphe = #0a0e16 (token).
# Controle negatif : la meme coupe 60 px SOUS la boite .fen (hors .fen) ne doit montrer
#   aucune retombee cyan.
import os
from PIL import Image

RAC = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
CAS = [
    # nom, fichier, y de coupe (mi-hauteur du chiffre), x de depart (bord droit du chiffre),
    #   x de fin, y de la coupe de controle negatif
    ("REF", "reference-1080x2102.png", 721, 216, 340, 860),
    ("J03_2400", "captures/J03_HorizonPied_c176475ed_b64537793ca928205ab61b50e3226110b6f21e243_1080x2400.png", 832, 216, 340, 980),
    ("J05_2400", "captures/J05_HorizonVide_c176475ed_b64537793ca928205ab61b50e3226110b6f21e243_1080x2400.png", 832, 216, 340, 980),
]
for nom, rel, ycut, xa, xb, yneg in CAS:
    im = Image.open(os.path.join(RAC, rel)).convert("RGB")
    px = im.load()
    print(f"=== {nom} :: {os.path.basename(rel)} :: taille={im.size}")
    print(f"  coupe y={ycut} de x={xa} a x={xb} (apres le dernier glyphe du compteur 1) :")
    ech = [(x, px[x, ycut]) for x in range(xa, xb, 6)]
    print("    " + "  ".join(f"{x}:#{c[0]:02x}{c[1]:02x}{c[2]:02x}" for x, c in ech))
    g = [c[1] for _, c in ech]
    print(f"    G max={max(g)} G min={min(g)}  amplitude du halo = {max(g)-min(g)}/255")
    print(f"  CONTROLE NEGATIF coupe y={yneg} (hors .fen) :")
    ech2 = [(x, px[x, yneg]) for x in range(xa, xb, 12)]
    print("    " + "  ".join(f"{x}:#{c[0]:02x}{c[1]:02x}{c[2]:02x}" for x, c in ech2))
    g2 = [c[1] for _, c in ech2]
    print(f"    G max={max(g2)} G min={min(g2)}  amplitude = {max(g2)-min(g2)}/255")
