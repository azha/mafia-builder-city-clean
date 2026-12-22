#!/usr/bin/env python3
# 10 — Etat vide a 1080x1920 : la liste deborde (journal : fenetre 545 u, contenu 558,3 u).
# On compare la vue HAUTE (J05_HorizonVide) et la vue BASSE (J05_HorizonVideBas) :
# position de chaque ligne de texte, distance aux bords de decoupe, barre de defilement.
# Seuil ABSOLU (lum > 70) : les fonds en jeu valent 13 (.elast) et 34 (bloc Palier).
# Controle positif : les deux images ont la meme boite .elast (script 03 : y=814..816 et
#   1306..1309) -> les bords de decoupe sont identiques, seul le contenu bouge.
# Controle negatif : une bande au-dessus de .elast (les compteurs) doit etre IDENTIQUE
#   entre les deux images (elle ne defile pas).
import os
from PIL import Image

RAC = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
A = ("J05_1920", "captures/J05_HorizonVide_c176475ed_b64537793ca928205ab61b50e3226110b6f21e243_1080x1920.png")
B = ("J05B_1920", "captures/J05_HorizonVideBas_c176475ed_b64537793ca928205ab61b50e3226110b6f21e243_1080x1920.png")
HAUT, BAS = 817, 1305        # interieur de .elast (bordures 814..816 et 1306..1309)
ECH = 3.6


def lum(p):
    return 0.2126 * p[0] + 0.7152 * p[1] + 0.0722 * p[2]


def lignes(px, y0, y1, x0=60, x1=1020, S=70, mini=3):
    out, cur = [], None
    for y in range(y0, y1):
        n = sum(1 for x in range(x0, x1, 2) if lum(px[x, y]) > S)
        if n >= mini:
            cur = [y, y] if cur is None else [cur[0], y]
        else:
            if cur:
                out.append(tuple(cur))
            cur = None
    if cur:
        out.append(tuple(cur))
    return out


res = {}
for nom, rel in (A, B):
    im = Image.open(os.path.join(RAC, rel)).convert("RGB")
    px = im.load()
    print(f"=== {nom} :: {os.path.basename(rel)} :: taille={im.size}")
    L = lignes(px, HAUT - 10, BAS + 10)
    res[nom] = L
    for a, b in L:
        print(f"   ligne y={a}..{b} (h={b-a+1}px) ; bord haut de decoupe a {a-HAUT} px, "
              f"bord bas a {BAS-b} px")
    # barre de defilement : colonnes claires pres du bord droit interieur
    for x in range(1012, 1030):
        n = sum(1 for y in range(HAUT, BAS) if lum(px[x, y]) > 40)
        if n > 100:
            print(f"   barre de defilement : colonne x={x} claire sur {n} px "
                  f"({n/(BAS-HAUT)*100:.0f}% de la fenetre)")
    # CONTROLE NEGATIF : bande des compteurs
    sig = sum(int(lum(px[x, y])) for y in range(680, 800, 3) for x in range(60, 1020, 7))
    print(f"   CONTROLE NEGATIF signature de la bande des compteurs (y 680..800) = {sig}")

print("\n--- decalage entre la vue haute et la vue basse ---")
for (a1, b1), (a2, b2) in zip(res[A[0]], res[B[0]]):
    print(f"   {a1}..{b1}  ->  {a2}..{b2}   decalage {a2-a1:+d} px ({(a2-a1)/ECH:+.1f} CSS)")
