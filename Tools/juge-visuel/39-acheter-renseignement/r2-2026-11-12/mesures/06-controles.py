#!/usr/bin/env python3
"""Controles — les grandeurs que l'instrument trouve EGALES, et la preuve qu'il sait voir
une difference quand il y en a une.

CONTROLE NEGATIF GLOBAL (le plus important) : la reference et la capture ne sont pas la meme
image. Le HUD doit DIFFERER (« 24 850 € / JOUR 12 / Plein jour » cote maquette,
« 10 000 € / JOUR 1 / Aube » cote jeu, HUD de compte neuf assume par dossier.md).
Si cette bande sortait identique, tout le reste du rapport serait a jeter.
"""
import os
from PIL import Image

D = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
M = os.path.dirname(os.path.abspath(__file__))


def ouvrir(p):
    im = Image.open(p).convert("RGB")
    print(f"    OUVERT {os.path.relpath(p, D)} -> {im.size[0]}x{im.size[1]}")
    return im


def proche(c, ref, tol):
    return all(abs(c[k] - ref[k]) <= tol for k in range(3))


def boite_pointillee(im, couleur, y0, y1, tol=3, mini=120):
    """Trouve la boite pointillee de la rangee 4 : bandes y ou >=mini px de [80,1000:2] sont
    a la couleur du tiret."""
    px = im.load()
    lignes = [y for y in range(y0, y1)
              if sum(1 for x in range(80, 1000, 2) if proche(px[x, y], couleur, tol)) >= mini]
    bandes = []
    for y in lignes:
        if bandes and y == bandes[-1][1] + 1:
            bandes[-1][1] = y
        else:
            bandes.append([y, y])
    return [tuple(b) for b in bandes]


print("=== CONTROLE NEGATIF GLOBAL : la maquette et la capture sont deux images distinctes ===")
r = ouvrir(f"{D}/reference/cadre-175.png")
c = ouvrir(f"{D}/captures/E14c_Renseignement_1080x1920.png")
bande_r = r.crop((0, 0, 1080, 200)).resize((270, 50))
bande_c = c.crop((0, 0, 1080, 200)).resize((270, 50))
dr = list(bande_r.getdata())
dc = list(bande_c.getdata())
ecart = sum(abs(a[k] - b[k]) for a, b in zip(dr, dc) for k in range(3)) / (3 * len(dr))
print(f"  ecart moyen par canal sur la bande HUD (y 0..200) : {ecart:.2f}/255")
print(f"  -> images distinctes : {ecart > 3}")

print("\n=== Le pointille de la rangee 4 : maquette vs jeu ===")
# teinte du tiret cote maquette
px = r.load()
print("  sondage du tiret cote maquette (x=400, y 1200..1230) :",
      sorted({px[400, y] for y in range(1200, 1231)}, key=lambda t: -sum(t))[:3])
for coul, im, nom, y0, y1 in ((None, r, "REF cadre-175", 1196, 1360),):
    pass

# dans la maquette, le pointille est plus clair que le fond de la rangee ; on le cherche
cands = {}
for y in range(1200, 1340):
    for x in range(80, 1000, 7):
        cands[px[x, y]] = cands.get(px[x, y], 0) + 1
top = sorted(cands.items(), key=lambda kv: -kv[1])[:6]
print("  couleurs dominantes de la zone rangee 4 cote maquette :", top)
PY_TIRET_REF = None
for coul, _ in top:
    b = boite_pointillee(r, coul, 1200, 1340, tol=3, mini=60)
    if len(b) >= 2 and 80 <= (b[-1][1] - b[0][0]) <= 140:
        PY_TIRET_REF = (coul, b)
        break
print("  boite pointillee cote maquette :", PY_TIRET_REF)

b_jeu = boite_pointillee(c, (22, 27, 37), 1195, 1340, tol=2, mini=120)
print("  boite pointillee cote jeu (E14c/1920) :", b_jeu,
      f"-> hauteur {b_jeu[-1][1]-b_jeu[0][0]+1} px" if len(b_jeu) >= 2 else "")

print("\n=== Hauteur des rangees 1-3 (ecart ASSUME -8 %, dossier.md) ===")


def rangees(im, bord, tol=4):
    px = im.load()
    xs = list(range(70, 1010, 3))
    out = []
    for y in range(im.size[1]):
        n = sum(1 for x in xs if proche(px[x, y], bord, tol))
        if n > 0.85 * len(xs):
            out.append(y)
    bandes = []
    for y in out:
        if bandes and y == bandes[-1][1] + 1:
            bandes[-1][1] = y
        else:
            bandes.append([y, y])
    return [tuple(b) for b in bandes]


tr_r = rangees(r, (42, 54, 72))
tr_c = rangees(c, (42, 53, 73))
print("  maquette, traits :", tr_r[1:8])
print("  jeu,      traits :", tr_c[1:8])
hr = [tr_r[i + 1][1] - tr_r[i][0] + 1 for i in (2, 4, 6)]
hc = [tr_c[i + 1][1] - tr_c[i][0] + 1 for i in (2, 4, 6)]
print(f"  hauteur des rangees 1/2/3 : maquette {hr} px · jeu {hc} px")
print(f"  rapport moyen : {sum(hc)/sum(hr):.3f}  ({100*(sum(hc)/sum(hr)-1):+.1f} %)")

print("\n=== Couleur de la bordure (meme token des deux cotes) ===")
print(f"  maquette (42,54,72)  ·  jeu (42,53,73)  ->  ecart max par canal = 1/255")
