#!/usr/bin/env python3
# m08 — (a) l'encadre ambre .dm-penal (#2e2114, bord #8a6a22) est-il VRAIMENT absent de la capture ?
#       (b) la volute du HUD touche-t-elle le premier chiffre du montant ? (chrome)
# Controle positif : la meme recherche sur la REFERENCE doit trouver l'encadre (il y est).
# Controle negatif : elle ne doit rien trouver dans la bande basse de la reference.
from PIL import Image

BASE = "/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel"
P = {
    "REF-SITES": f"{BASE}/ecran_demolition/reference-sites-1080x2102.png",
    "CAP-2400":  f"{BASE}/passe-complete-2026-12-22/015-ecran-demolition-1080x2400.png",
    "E06-2400":  f"{BASE}/passe-complete-2026-12-22/139-e06-dmolition-nominal-1080x2400.png",
}
def lum(p): return 0.2126*p[0] + 0.7152*p[1] + 0.0722*p[2]
def proche(p, c, tol): return all(abs(p[k]-c[k]) <= tol for k in range(3))

PENAL, BORD = (46, 33, 20), (138, 106, 34)

def cherche(nom, y0, y1, etiq, tol=8):
    im = Image.open(P[nom]).convert("RGB"); px = im.load(); w, h = im.size
    n1 = sum(1 for y in range(y0, y1+1) for x in range(0, w, 2) if proche(px[x, y], PENAL, tol))
    n2 = sum(1 for y in range(y0, y1+1) for x in range(0, w, 2) if proche(px[x, y], BORD, tol))
    tot = ((y1-y0+1) * len(range(0, w, 2)))
    print(f"   {nom:10s} {etiq:38s} {im.size}  y[{y0},{y1}] : aplat #2e2114 = {n1:6d} px "
          f"({100*n1/tot:5.2f} %)   bord #8a6a22 = {n2:5d} px ({100*n2/tot:5.2f} %)")

print("== (a) encadre ambre .dm-penal ==")
cherche("REF-SITES", 607, 1744, "panneau de la reference (attendu: present)")
cherche("CAP-2400",  721, 2167, "panneau de la capture 015")
cherche("E06-2400",  721, 1919, "panneau de la planche 139")
cherche("REF-SITES", 1752, 2096, "bande basse de la reference (temoin negatif)")

print("\n== (b) volute du HUD et premier chiffre du montant (139, chrome) ==")
im = Image.open(P["E06-2400"]).convert("RGB"); px = im.load()
print("   image", im.size)
for y in (62, 68, 74, 80, 92, 104):
    xs = [x for x in range(0, 240) if lum(px[x, y]) > 60]
    if not xs:
        print(f"   y={y:3d} : aucune encre"); continue
    # segments contigus (tolerance 3 px)
    segs = []; a = xs[0]; p = xs[0]
    for x in xs[1:]:
        if x - p > 3: segs.append((a, p)); a = x
        p = x
    segs.append((a, p))
    print(f"   y={y:3d} : segments encres {segs[:7]}")
