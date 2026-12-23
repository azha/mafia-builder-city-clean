#!/usr/bin/env python3
# 01 - Reperes : taille des images, sha, frontieres horizontales du corps,
#      controle positif (planche 2400 == conflit_coup_choisi sur le corps)
#      controle negatif (reference 22/12 != cadre-59 du 23/09)
import hashlib
from PIL import Image

import os
ICI = os.path.dirname(os.path.abspath(__file__))
R = os.path.dirname(os.path.dirname(os.path.dirname(ICI))) + "/"   # .../Tools/juge-visuel/
IMG = {
    "ref59":   R + "ecran_conflit/reference-1080x2102.png",
    "ref64":   R + "ecran_conflit/reference-manque-1080x2102.png",
    "c59_sep": R + "ecran_conflit/maquette-2026-09-23/cadre-59-1080x2102.png",
    "c63_sep": R + "ecran_conflit/maquette-2026-09-23/cadre-63-1080x2102.png",
    "p2400":   R + "recapture-2026-12-23/planche_le_conflit_design_system_1080x2400.png",
    "p1920":   R + "recapture-2026-12-23/planche_le_conflit_design_system_1080x1920.png",
    "p1920b":  R + "recapture-2026-12-23/planche_le_conflit_design_system_1080x1920_bas.png",
    "choisi":  R + "recapture-2026-12-23/conflit_coup_choisi_deterministe.png",
    "histo":   R + "recapture-2026-12-23/conflit_historique_sans_rang_deterministe.png",
}

ims = {}
print("=== images ouvertes ===")
for k, p in IMG.items():
    im = Image.open(p).convert("RGB")
    ims[k] = im
    sha = hashlib.sha256(open(p, "rb").read()).hexdigest()[:16]
    print(f"{k:8s} {im.size}  sha256={sha}  {p.split('juge-visuel/')[1]}")


def rowmed(im, y, x0=0, x1=None):
    """mediane par canal d'une rangee (echantillon tous les 3 px)"""
    w, h = im.size
    x1 = w if x1 is None else x1
    px = [im.getpixel((x, y)) for x in range(x0, x1, 3)]
    out = []
    for c in range(3):
        v = sorted(p[c] for p in px)
        out.append(v[len(v) // 2])
    return tuple(out)


def frontiere_corps(im, lo, hi, x0=40, x1=1040):
    """1re rangee, entre lo et hi, ou la mediane vire au brun (R > B)"""
    for y in range(lo, hi):
        r, g, b = rowmed(im, y, x0, x1)
        if r > b + 6:
            return y, (r, g, b)
    return None, None


print("\n=== frontiere decor -> corps (1re rangee brune, R>B+6) ===")
for k, lo, hi in [("ref59", 380, 520), ("ref64", 380, 520), ("c63_sep", 380, 520),
                  ("p2400", 420, 600), ("choisi", 420, 600), ("histo", 420, 600),
                  ("p1920", 330, 500), ("p1920b", 330, 500)]:
    y, c = frontiere_corps(ims[k], lo, hi)
    H = ims[k].size[1]
    print(f"{k:8s} y={y}  ({100.0*y/H:.2f} % de la hauteur)  mediane={c}")


print("\n=== CONTROLE POSITIF : corps de p2400 vs choisi (meme etat, shell en moins) ===")
a, b = ims["p2400"], ims["choisi"]
assert a.size == b.size
y0, y1 = 520, 1750          # bande du corps, sous le HUD et au-dessus du bas
diff = 0
tot = 0
for y in range(y0, y1, 2):
    for x in range(0, 1080, 2):
        tot += 1
        pa, pb = a.getpixel((x, y)), b.getpixel((x, y))
        if max(abs(pa[i] - pb[i]) for i in range(3)) > 6:
            diff += 1
print(f"bande y[{y0}:{y1}] echant. 1/4 : {diff} / {tot} px differents (>6/255) = {100.0*diff/tot:.3f} %")

print("\n=== CONTROLE NEGATIF : reference 22/12 vs cadre-59 du 23/09 ===")
a, b = ims["ref59"], ims["c59_sep"]
diff = 0
tot = 0
for y in range(0, 2102, 2):
    for x in range(0, 1080, 2):
        tot += 1
        pa, pb = a.getpixel((x, y)), b.getpixel((x, y))
        if max(abs(pa[i] - pb[i]) for i in range(3)) > 6:
            diff += 1
print(f"image entiere echant. 1/4 : {diff} / {tot} px differents (>6/255) = {100.0*diff/tot:.3f} %")
print("(l'instrument discrimine : il doit trouver ~0 % au positif et >0 % au negatif)")
