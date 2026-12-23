#!/usr/bin/env python3
# m04 — profil horizontal : mediane de la colonne sur quelques rangees, decoupee en runs.
# Donne le bord gauche/droit de l'ecran, de la carte, du geste, et le liseré.
# Controle positif : les deux images font 1080 px de large (imprime).
# Controle negatif : dans la bande du decor, le run doit differer de celui d'une carte.
from PIL import Image
import sys

BASE = "/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel"
CIBLES = {
    "REF-SITES":   f"{BASE}/ecran_demolition/reference-sites-1080x2102.png",
    "CAP-2400":    f"{BASE}/passe-complete-2026-12-22/015-ecran-demolition-1080x2400.png",
    "CAP-1920":    f"{BASE}/passe-complete-2026-12-22/015-ecran-demolition-1080x1920.png",
    "E06-2400":    f"{BASE}/passe-complete-2026-12-22/139-e06-dmolition-nominal-1080x2400.png",
    "E06-1920":    f"{BASE}/passe-complete-2026-12-22/139-e06-dmolition-nominal-1080x1920.png",
}

def med(v):
    v = sorted(v); return v[len(v)//2]

def ligne(nom, ya, yb, etiq, tol=5):
    im = Image.open(CIBLES[nom]).convert("RGB"); px = im.load(); w, h = im.size
    print(f"\n--- {nom} {w}x{h}  rangees y {ya}..{yb}  {etiq}")
    col = []
    for x in range(w):
        col.append(tuple(med([px[x, y][k] for y in range(ya, yb+1)]) for k in range(3)))
    deb = 0; runs = []
    for x in range(1, w+1):
        if x == w or max(abs(col[x][k]-col[deb][k]) for k in range(3)) > tol:
            if x - deb >= 3:
                runs.append((deb, x-1, col[(deb+x-1)//2]))
            deb = x
    for a, b, c in runs:
        print(f"   x {a:4d}..{b:4d} ({b-a+1:4d} px, {100*(b-a+1)/w:6.2f} %)  rgb{c}")

if __name__ == "__main__":
    ligne("REF-SITES", 1090, 1100, "carte 1 (au-dessus du texte)")
    ligne("CAP-2400",  1010, 1020, "carte 1 (au-dessus du texte)")
    ligne("REF-SITES", 1950, 1960, "geste CTA")
    ligne("CAP-2400",  2255, 2265, "geste CTA")
    ligne("REF-SITES",  455,  465, "tete (au-dessus du titre)")
    ligne("CAP-2400",   520,  530, "tete (au-dessus du titre)")
    ligne("REF-SITES", 1770, 1780, "bande basse")
    ligne("CAP-2400",  2180, 2190, "bande basse")
