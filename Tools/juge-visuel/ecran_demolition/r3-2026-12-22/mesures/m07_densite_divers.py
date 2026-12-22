#!/usr/bin/env python3
# m07 — (a) densite du PANNEAU (hors decor, hors bande basse), seuils FIXES, comparable entre images ;
#       (b) l'indicateur de defilement de 140 (present ? largeur ? couleur ?) ;
#       (c) la volute du HUD au-dessus du montant (chrome, compte a part).
# Controle positif : la part "fond de panneau" + "carte" + "texte" fait 100 % par construction.
# Controle negatif : la bande basse, mesuree comme un panneau, doit donner ~0 % de carte.
from PIL import Image

BASE = "/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel"
P = {
    "REF-SITES": f"{BASE}/ecran_demolition/reference-sites-1080x2102.png",
    "CAP-2400":  f"{BASE}/passe-complete-2026-12-22/015-ecran-demolition-1080x2400.png",
    "E06-2400":  f"{BASE}/passe-complete-2026-12-22/139-e06-dmolition-nominal-1080x2400.png",
    "E06-BAS":   f"{BASE}/passe-complete-2026-12-22/140-e06-dmolition-bas-1080x1920.png",
}
def lum(p): return 0.2126*p[0] + 0.7152*p[1] + 0.0722*p[2]

def densite(nom, y0, y1, etiq):
    im = Image.open(P[nom]).convert("RGB"); px = im.load(); w, h = im.size
    n = fondc = carte = texte = 0
    for y in range(y0, y1+1):
        for x in range(0, w):
            L = lum(px[x, y]); n += 1
            if L >= 60: texte += 1
            elif L >= 31: carte += 1          # aplat de carte (#232520 -> L=36)
            else: fondc += 1                  # fond de panneau (L ~ 26-29)
    print(f"   {nom:10s} {etiq:30s} {im.size} y[{y0},{y1}] ({y1-y0+1} px) : "
          f"fond {100*fondc/n:5.2f} %  carte {100*carte/n:5.2f} %  encre claire {100*texte/n:5.2f} %")

print("== (a) densite du panneau ==")
densite("REF-SITES", 607, 1744, "panneau (sous le filet -> bande)")
densite("CAP-2400",  721, 2167, "panneau (sous le filet -> bande)")
densite("E06-2400",  721, 1919, "panneau (sous le filet -> bande)")
print("   -- temoin negatif --")
densite("REF-SITES", 1752, 1800, "bande basse (aucune carte attendue)")

print("\n== (b) indicateur de defilement (140 e06 bas) ==")
im = Image.open(P["E06-BAS"]).convert("RGB"); px = im.load()
print("   image", im.size)
for y in (800, 1000, 1200, 1390):
    bande = [(x, px[x, y]) for x in range(1050, 1080)]
    clairs = [(x, c) for x, c in bande if lum(c) > 45]
    print(f"   y={y} : pixels clairs x>=1050 -> {clairs if clairs else 'aucun'}")
print("   temoin : meme colonne dans 139 (nominal, non defile)")
im2 = Image.open(P["E06-2400"]).convert("RGB"); px2 = im2.load()
for y in (1000, 1400):
    clairs = [(x, px2[x, y]) for x in range(1050, 1080) if lum(px2[x, y]) > 45]
    print(f"   y={y} : {clairs if clairs else 'aucun'}")

print("\n== (c) volute du HUD sur le montant (chrome) ==")
im3 = Image.open(P["E06-2400"]).convert("RGB"); px3 = im3.load()
print("   image", im3.size)
for y in range(60, 100, 6):
    xs = [x for x in range(0, 200) if lum(px3[x, y]) > 60]
    print(f"   y={y} : x encres (L>60) de 0 a 200 -> {xs[:6]}{' ... ' + str(xs[-3:]) if len(xs) > 6 else ''}")
