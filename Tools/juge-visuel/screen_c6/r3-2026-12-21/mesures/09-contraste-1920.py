#!/usr/bin/env python3
# 09 - contrastes (encre de PIC contre fond median, WCAG) + ce qui est coupe en 1080x1920.
# Controle positif : #f2c96b sur #16191b, valeurs du jeton CSS, calculees a la main = 9,70:1.
# Controle negatif : un gris 50 % sur lui-meme doit donner 1,00:1.
from PIL import Image
import os

D = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
def op(rel):
    p = os.path.join(D, rel)
    im = Image.open(p).convert("RGB")
    print(f"--- {os.path.basename(p)} {im.size[0]}x{im.size[1]}")
    return im
def rl(c):
    c = c/255.0
    return c/12.92 if c <= 0.04045 else ((c+0.055)/1.055)**2.4
def L(p): return 0.2126*rl(p[0]) + 0.7152*rl(p[1]) + 0.0722*rl(p[2])
def ratio(a, b):
    la, lb = L(a)+0.05, L(b)+0.05
    return max(la, lb)/min(la, lb)
def lum(p): return 0.2126*p[0]+0.7152*p[1]+0.0722*p[2]
def mesure(im, x0, x1, y0, y1, nom, seuil=30):
    px = im.load()
    v = sorted((px[x, y] for y in range(y0, y1) for x in range(x0, x1)), key=lum)
    fond = v[len(v)//2]
    encre = [p for p in v if lum(p) > lum(fond)+seuil]
    if not encre:
        print(f"   {nom}: pas d'encre"); return
    pic = encre[-max(1, len(encre)//50)]
    print(f"   {nom}: encre_pic={pic} fond={fond} contraste={ratio(pic, fond):.2f}:1")

print("controles :")
print("   #f2c96b sur #16191b :", f"{ratio((242,201,107),(22,25,27)):.2f}:1")
print("   gris sur lui-meme   :", f"{ratio((128,128,128),(128,128,128)):.2f}:1")
print()

J03 = op("captures/J03_HorizonPied_cbdae41a5_b64537793ca928205ab61b50e3226110b6f21e243_1080x2400.png")
mesure(J03, 120, 850, 1023, 1069, "titre de carte")
mesure(J03, 115, 960, 1084, 1159, "description de carte")
mesure(J03, 115, 790, 1175, 1210, "condition")
mesure(J03, 130, 280, 862, 880, "libelle du compteur 1 (A PORTEE)")
mesure(J03, 150, 260, 812, 853, "chiffre du compteur 1")
mesure(J03, 320, 760, 667, 690, "sous-titre d'enseigne")
mesure(J03, 430, 650, 1950, 1980, "libelle du CTA")
mesure(J03, 450, 630, 2051, 2073, "« Plus tard »")
mesure(J03, 200, 860, 2312, 2342, "libelles du dock")
mesure(J03, 80, 800, 1673, 1718, "titre du panneau explicatif")
print()
J05 = op("captures/J05_HorizonVide_cbdae41a5_b64537793ca928205ab61b50e3226110b6f21e243_1080x2400.png")
mesure(J05, 240, 840, 985, 1085, "« Rien ne s'ouvre... »")
mesure(J05, 120, 280, 1149, 1176, "« Palier 2 »")
mesure(J05, 155, 945, 1199, 1229, "ligne « on ne sait pas encore... »")
print()

print("1080x1920 : bornes de la fenetre de liste et de ce qu'elle contient")
for nom, rel in (("J03_1920", "captures/J03_HorizonPied_cbdae41a5_b64537793ca928205ab61b50e3226110b6f21e243_1080x1920.png"),
                 ("J03_1920B","captures/J03_HorizonPiedBas_cbdae41a5_b64537793ca928205ab61b50e3226110b6f21e243_1080x1920.png"),
                 ("J05_1920", "captures/J05_HorizonVide_cbdae41a5_b64537793ca928205ab61b50e3226110b6f21e243_1080x1920.png"),
                 ("J05_1920B","captures/J05_HorizonVideBas_cbdae41a5_b64537793ca928205ab61b50e3226110b6f21e243_1080x1920.png")):
    im = op(rel); px = im.load(); w, h = im.size
    # bord du cadre de liste : bordure #2a3648 detectee sur la colonne x=62
    ys = [y for y in range(600, h-200) if abs(px[62, y][0]-42) < 9 and abs(px[62, y][1]-53) < 9
          and abs(px[62, y][2]-73) < 11]
    grp = []
    for y in ys:
        if grp and y - grp[-1][-1] <= 2: grp[-1].append(y)
        else: grp.append([y])
    print(f"   {nom} bordures #2a3648 sur x=62 :", [(g[0], g[-1]) for g in grp])
    # encre coupee au bord haut / bas de la fenetre de liste
