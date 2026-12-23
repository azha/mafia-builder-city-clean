#!/usr/bin/env python3
# 19 - Le decor AU-DESSUS du panneau : la maquette pose des aplats polygonaux ; la capture pose
# une ville en volume. On mesure la bande entiere au-dessus du panneau (REF 0..451 hors bandeau,
# soit 230..445 ; JEU-2400 0..724) : luminance max, part de pixels > 40, part > 70.
# Controle positif : la bande du panneau (y_panneau 0..100) rend, elle, de l'encre des deux cotes.
# Controle negatif : un autre ecran-seul de la meme passe (013-screen-c1) sert de temoin
# "harnais sans decor".
from PIL import Image
R = "/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel"
def lum(p): return (p[0]*299+p[1]*587+p[2]*114)//1000
def bande(chemin, ya, yb, etiq):
    im = Image.open(chemin).convert("RGB"); px = im.load(); w, h = im.size
    n = m40 = m70 = 0; mx = 0; chaud = 0
    for y in range(ya, yb):
        for x in range(0, w, 2):
            p = px[x, y]; v = lum(p); n += 1; mx = max(mx, v)
            if v > 40: m40 += 1
            if v > 70: m70 += 1
            if p[0] > p[2] + 25 and v > 30: chaud += 1   # pixels CHAUDS (fenetres allumees)
    print(f"   {etiq:38s} taille={im.size} y=[{ya},{yb}] lum_max={mx} "
          f">40 : {100.0*m40/n:5.2f}% | >70 : {100.0*m70/n:5.2f}% | chauds : {100.0*chaud/n:5.2f}%")
P = R + "/passe-complete-2026-12-22"
print("=== decor au-dessus du panneau")
bande(R + "/reputation/reference-1080x2102.png", 230, 445, "REF (maquette, aplats)")
bande(P + "/002-screen-b3-reputation-1080x2400.png", 300, 724, "JEU-2400 (㊲)")
bande(P + "/002-screen-b3-reputation-1080x1920.png", 0, 244, "JEU-1920 (㊲)")
bande(P + "/013-screen-c1-1080x2400.png", 300, 724, "CONTROLE- 013 (autre ecran seul)")
print("=== controle+ : bande du panneau (du contenu des deux cotes)")
bande(R + "/reputation/reference-1080x2102.png", 452, 560, "REF panneau 0..108")
bande(P + "/002-screen-b3-reputation-1080x2400.png", 731, 839, "JEU panneau 0..108")
