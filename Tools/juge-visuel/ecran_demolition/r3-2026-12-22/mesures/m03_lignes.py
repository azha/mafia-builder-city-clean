#!/usr/bin/env python3
# m03 — lignes de texte : detecte les bandes de rangees encrees dans une zone, puis mesure
# la bbox du PREMIER glyphe de la ligne (une capitale dans tous les cas vises) = hauteur de capitale.
# Controle positif : sur REF-SITES, la hauteur de capitale du nom de site doit valoir
#   9 px CSS * 3,6 * 0,729 (cap/em DejaVu Serif) ~= 23,6 px.
# Controle negatif : le sous-titre (6,4 px CSS DejaVu Sans) doit ressortir NETTEMENT plus bas (~16 px).
from PIL import Image
import sys

BASE = "/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel"
CIBLES = {
    "REF-SITES":   f"{BASE}/ecran_demolition/reference-sites-1080x2102.png",
    "REF-79":      f"{BASE}/ecran_demolition/reference-1080x2102.png",
    "CAP-2400":    f"{BASE}/passe-complete-2026-12-22/015-ecran-demolition-1080x2400.png",
    "CAP-1920":    f"{BASE}/passe-complete-2026-12-22/015-ecran-demolition-1080x1920.png",
    "E06-2400":    f"{BASE}/passe-complete-2026-12-22/139-e06-dmolition-nominal-1080x2400.png",
    "E06-1920":    f"{BASE}/passe-complete-2026-12-22/139-e06-dmolition-nominal-1080x1920.png",
}

def lum(p):
    return 0.2126*p[0] + 0.7152*p[1] + 0.0722*p[2]

def lignes(im, x0, x1, y0, y1, seuil):
    px = im.load()
    out, deb = [], None
    for y in range(y0, y1 + 1):
        n = sum(1 for x in range(x0, x1) if lum(px[x, y]) > seuil)
        if n >= 2 and deb is None:
            deb = y
        elif n < 2 and deb is not None:
            if y - deb >= 4:
                out.append((deb, y - 1))
            deb = None
    if deb is not None and y1 - deb >= 4:
        out.append((deb, y1))
    return out

def premier_glyphe(im, x0, x1, ya, yb, seuil):
    px = im.load()
    cols = [x for x in range(x0, x1) if any(lum(px[x, y]) > seuil for y in range(ya, yb + 1))]
    if not cols:
        return None
    gx0 = cols[0]
    gx1 = gx0
    for x in cols[1:]:
        if x - gx1 <= 2:
            gx1 = x
        else:
            break
    ys = [y for y in range(ya, yb + 1) if any(lum(px[x, y]) > seuil for x in range(gx0, gx1 + 1))]
    return gx0, gx1, ys[0], ys[-1]

def zone(nom, x0, x1, y0, y1, seuil=110, etiq=""):
    im = Image.open(CIBLES[nom]).convert("RGB")
    print(f"\n--- {nom} {im.size}  zone x[{x0},{x1}] y[{y0},{y1}] seuil={seuil}  {etiq}")
    for ya, yb in lignes(im, x0, x1, y0, y1, seuil):
        g = premier_glyphe(im, x0, x1, ya, yb, seuil)
        if g is None:
            continue
        gx0, gx1, gy0, gy1 = g
        print(f"   ligne y {ya:5d}..{yb:5d} (h={yb-ya+1:3d})   1er glyphe x {gx0:4d}..{gx1:4d} "
              f"y {gy0:5d}..{gy1:5d}  CAPITALE = {gy1-gy0+1:3d} px  ({(gy1-gy0+1)/3.6:5.2f} px CSS)")

if __name__ == "__main__":
    # REFERENCE : tete + titron + cartes
    zone("REF-SITES", 48, 1010, 434, 610, etiq="tete (titre + sous-titre)")
    zone("REF-SITES", 48, 1010, 1030, 1072, etiq="titron VOS 4 SITES")
    zone("REF-SITES", 85, 900, 1073, 1213, etiq="carte 1 (nom + sous-ligne)")
    zone("REF-SITES", 85, 900, 1238, 1378, etiq="carte 2")
    zone("REF-SITES", 85, 760, 1907, 2039, etiq="geste CTA")
    zone("REF-SITES", 85, 1010, 646, 826, etiq="dm-glob")
    # CAPTURE
    zone("CAP-2400", 48, 1010, 504, 716, etiq="tete (titre + sous-titre)")
    zone("CAP-2400", 48, 1010, 950, 996, etiq="titron VOS 5 SITES")
    zone("CAP-2400", 85, 900, 998, 1204, etiq="carte 1")
    zone("CAP-2400", 85, 900, 1230, 1436, etiq="carte 2")
    zone("CAP-2400", 85, 760, 2212, 2341, etiq="geste CTA")
    zone("CAP-2400", 85, 1010, 761, 901, etiq="dm-glob")
