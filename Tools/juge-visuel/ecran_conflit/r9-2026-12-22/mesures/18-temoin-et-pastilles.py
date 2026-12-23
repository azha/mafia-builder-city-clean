#!/usr/bin/env python3
# 18 - (a) OU, dans le bandeau bas, la reference du 22/12 differe-t-elle des copies
#          « maquette-2026-09-23 » ? + controles de discrimination de l'instrument.
#      (b) Pastilles de cible : boite relevee par ses bords, rangees d'encre du « s » orphelin,
#          pli (haut du bandeau bas) releve a y=2142 par le script 17/12.
import os
from PIL import Image

ICI = os.path.dirname(os.path.abspath(__file__))
R = os.path.dirname(os.path.dirname(os.path.dirname(ICI))) + "/"

ref = Image.open(R + "ecran_conflit/reference-1080x2102.png").convert("RGB")
c59 = Image.open(R + "ecran_conflit/maquette-2026-09-23/cadre-59-1080x2102.png").convert("RGB")
r64 = Image.open(R + "ecran_conflit/reference-manque-1080x2102.png").convert("RGB")
c64 = Image.open(R + "ecran_conflit/maquette-2026-09-23/cadre-64-1080x2102.png").convert("RGB")
c63 = Image.open(R + "ecran_conflit/maquette-2026-09-23/cadre-63-1080x2102.png").convert("RGB")
his = Image.open(R + "recapture-2026-12-23/conflit_historique_sans_rang_deterministe.png").convert("RGB")
for n, im in [("ref59", ref), ("c59", c59), ("ref64", r64), ("c64", c64), ("c63", c63), ("histo", his)]:
    print(f"{n:7s} {im.size}")


def dif(a, b, y0, y1, pas=1):
    n = d = 0
    for y in range(y0, y1, pas):
        for x in range(0, 1080, 2):
            n += 1
            pa, pb = a.getpixel((x, y)), b.getpixel((x, y))
            if max(abs(pa[i] - pb[i]) for i in range(3)) > 6:
                d += 1
    return d, n


print("\n=== (a1) CONTROLES DE DISCRIMINATION (l'instrument separe-t-il deux cadres differents ?) ===")
for lib, a, b in [("ref59 vs ref64  (deux cadres differents)", ref, r64),
                  ("c59   vs c63    (deux cadres differents)", c59, c63),
                  ("ref59 vs c59    (meme cadre, deux copies)", ref, c59),
                  ("ref64 vs c64    (meme cadre, deux copies)", r64, c64)]:
    d, n = dif(a, b, 0, 2102, 2)
    print(f"  {lib} : {d}/{n} = {100.0*d/n:.3f} %")

print("\n=== (a2) ref59 vs c59 : profil par rangee DANS le bandeau bas ===")
for y in range(1700, 2102, 10):
    d, n = dif(ref, c59, y, min(y + 10, 2102))
    if d:
        print(f"  y[{y}..{y+9}] : {d}/{n} px = {100.0*d/n:5.1f} %")

print("\n=== (a3) ref59 vs c59 : ou en x, sur une rangee qui differe ===")
for y in [1990, 2050, 2090]:
    xs = [x for x in range(0, 1080)
          if max(abs(ref.getpixel((x, y))[i] - c59.getpixel((x, y))[i]) for i in range(3)) > 6]
    if xs:
        print(f"  y={y} : {len(xs)} px differents, x de {xs[0]} a {xs[-1]} ; "
              f"ref={ref.getpixel((xs[0], y))} c59={c59.getpixel((xs[0], y))}")
    else:
        print(f"  y={y} : aucun px different")

print("\n=== (b) PASTILLES DE CIBLE : boite, encre, pli ===")
PLI = 2142   # haut du bandeau bas, releve au script 12 (x=540 : (22,18,20) -> (42,53,64))
print(f"  pli (haut du bandeau bas) = y {PLI} — meme valeur que dans l'etat « coup choisi »")
inter = his.getpixel((425, 2090))      # gouttiere entre deux pastilles
print(f"  couleur de la gouttiere entre pastilles (x=425) = {inter}")
for xcol, lib in [(460, "pastille 3 « leurs informateurs »"), (690, "pastille 4 « leurs installations »"),
                  (80, "pastille 1 « leurs gros bras »")]:
    ys = [y for y in range(2000, PLI)
          if max(abs(his.getpixel((xcol, y))[k] - inter[k]) for k in range(3)) > 5]
    print(f"  {lib}: boite x={xcol} de y={ys[0]} a y={ys[-1]} (h={ys[-1]-ys[0]+1}) ; "
          f"{'TRANCHEE par le pli' if ys[-1] >= PLI - 1 else 'entiere'}")

print("\n=== (b2) LIGNES DE TEXTE DE LA PASTILLE 3 (x 435..645) ===")
lig = []
for y in range(2030, PLI):
    n = sum(1 for x in range(435, 645) if his.getpixel((x, y))[0] > 110)
    if n:
        if lig and y - lig[-1][1] <= 4:
            lig[-1][1] = y
            lig[-1][2] = max(lig[-1][2], n)
        else:
            lig.append([y, y, n])
for i, (a, z, n) in enumerate(lig, start=1):
    xs = [x for x in range(435, 645) if any(his.getpixel((x, y))[0] > 110 for y in range(a, z + 1))]
    print(f"  ligne {i}: y[{a}..{z}] h={z-a+1}  x[{xs[0]}..{xs[-1]}] largeur={xs[-1]-xs[0]+1}")
print(f"  pli a y={PLI} : la derniere ligne est "
      f"{'TRANCHEE' if lig and lig[-1][1] >= PLI - 1 else 'entiere (hauteur ' + str(lig[-1][1]-lig[-1][0]+1) + ' px contre ' + str(lig[0][1]-lig[0][0]+1) + ' px pour la 1re)'}")

print("\n=== (b3) CONTROLE : meme mesure sur la pastille 1 (mot non coupe) ===")
lig1 = []
for y in range(2030, PLI):
    n = sum(1 for x in range(60, 235) if his.getpixel((x, y))[0] > 110)
    if n:
        if lig1 and y - lig1[-1][1] <= 4:
            lig1[-1][1] = y
        else:
            lig1.append([y, y])
print(f"  pastille 1 « leurs gros bras » : {len(lig1)} ligne(s) de texte "
      f"{[(a, z) for a, z in lig1]}")
print(f"  pastille 3 « leurs informateurs » : {len(lig)} ligne(s) de texte")
