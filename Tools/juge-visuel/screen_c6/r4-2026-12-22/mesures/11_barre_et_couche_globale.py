#!/usr/bin/env python3
# 11 — (a) barre de defilement : colonnes claires le long du bord droit interieur de .elast,
#          dans les 5 captures + la reference (la maquette a overflow:hidden : aucune barre).
#      (b) couche globale : palette quantifiee, luminance moyenne, densite d'encre, sur la
#          zone du PANNEAU seul (hors bandeau et hors dock), en % de l'aire.
# Controle positif (a) : la REFERENCE ne doit montrer AUCUNE colonne claire (overflow:hidden).
# Controle positif (b) : les deux couches globales doivent partager la meme famille de fond
#   (bleu nuit tres sombre) ; un instrument qui rend des palettes disjointes serait suspect.
import os
from collections import Counter
from PIL import Image

RAC = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
CAS = [
    # nom, fichier, y0 panneau, y1 panneau, .elast (y0,y1)
    ("REF", "reference-1080x2102.png", 434, 2097, 825, 1869),
    ("J03_2400", "captures/J03_HorizonPied_c176475ed_b64537793ca928205ab61b50e3226110b6f21e243_1080x2400.png", 504, 2192, 914, 1602),
    ("J03_1920", "captures/J03_HorizonPied_c176475ed_b64537793ca928205ab61b50e3226110b6f21e243_1080x1920.png", 403, 1712, 814, 1122),
    ("J05_2400", "captures/J05_HorizonVide_c176475ed_b64537793ca928205ab61b50e3226110b6f21e243_1080x2400.png", 504, 2192, 914, 1789),
    ("J05_1920", "captures/J05_HorizonVide_c176475ed_b64537793ca928205ab61b50e3226110b6f21e243_1080x1920.png", 403, 1712, 814, 1309),
    ("J05B_1920", "captures/J05_HorizonVideBas_c176475ed_b64537793ca928205ab61b50e3226110b6f21e243_1080x1920.png", 403, 1712, 814, 1309),
]


def lum(p):
    return 0.2126 * p[0] + 0.7152 * p[1] + 0.0722 * p[2]


for nom, rel, py0, py1, ey0, ey1 in CAS:
    im = Image.open(os.path.join(RAC, rel)).convert("RGB")
    px = im.load()
    w, h = im.size
    print(f"=== {nom} :: {os.path.basename(rel)} :: taille={im.size}")
    # (a) barre : colonnes du bord droit interieur de .elast
    trouve = []
    xd = 1027 if nom != "REF" else 1024
    for x in range(xd - 18, xd + 6):
        n = sum(1 for y in range(ey0 + 8, ey1 - 8) if lum(px[x, y]) > 40)
        if n > 0.5 * (ey1 - ey0 - 16):
            c = px[x, (ey0 + ey1) // 2]
            trouve.append((x, n, c))
    if trouve:
        for x, n, c in trouve:
            print(f"  (a) colonne claire x={x} sur {n} px "
                  f"({n/(ey1-ey0-16)*100:.0f}% de la fenetre) couleur #{c[0]:02x}{c[1]:02x}{c[2]:02x}")
        print(f"  (a) largeur de la barre = {len(trouve)} px")
    else:
        print("  (a) AUCUNE colonne claire (pas de barre de defilement visible)")
    # (b) couche globale sur le panneau
    cnt = Counter()
    lums = []
    n = 0
    for y in range(py0, min(py1, h), 3):
        for x in range(0, w, 3):
            p = px[x, y]
            cnt[(p[0] // 24 * 24, p[1] // 24 * 24, p[2] // 24 * 24)] += 1
            lums.append(lum(p))
            n += 1
    print(f"  (b) panneau y={py0}..{py1} ; {n} echantillons ; luminance moyenne="
          f"{sum(lums)/len(lums):.1f}/255 ; part d'encre (lum>60) = "
          f"{100*sum(1 for L in lums if L > 60)/len(lums):.2f}%")
    print("  (b) palette quantifiee (pas de 24) :")
    for c, k in cnt.most_common(5):
        print(f"      #{c[0]:02x}{c[1]:02x}{c[2]:02x}  {100*k/n:5.2f}%")
