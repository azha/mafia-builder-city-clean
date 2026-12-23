#!/usr/bin/env python3
# 11 - Etat « ce qui est rentre » : conflit_historique_sans_rang_deterministe.png
#      (a) constats INTRINSEQUES, sans reference ; (b) contre cadre-63 du 23/09 (TEMOIN DATE).
from PIL import Image

import os
ICI = os.path.dirname(os.path.abspath(__file__))
R = os.path.dirname(os.path.dirname(os.path.dirname(ICI))) + "/"   # .../Tools/juge-visuel/
his = Image.open(R + "recapture-2026-12-23/conflit_historique_sans_rang_deterministe.png").convert("RGB")
c63 = Image.open(R + "ecran_conflit/maquette-2026-09-23/cadre-63-1080x2102.png").convert("RGB")
cho = Image.open(R + "recapture-2026-12-23/conflit_coup_choisi_deterministe.png").convert("RGB")
print("histo", his.size, " cadre63 (temoin date 23/09)", c63.size, " choisi", cho.size)


def med(im, x0, x1, y0, y1):
    px = [im.getpixel((x, y)) for x in range(x0, x1) for y in range(y0, y1)]
    return tuple(sorted(p[c] for p in px)[len(px) // 2] for c in range(3))


def ink(im, x0, x1, y0, y1, bg, T):
    cs = [x for x in range(x0, x1)
          if any(max(abs(im.getpixel((x, y))[i] - bg[i]) for i in range(3)) > T for y in range(y0, y1))]
    rs = [y for y in range(y0, y1)
          if any(max(abs(im.getpixel((x, y))[i] - bg[i]) for i in range(3)) > T for x in range(x0, x1))]
    return (cs[0], rs[0], cs[-1], rs[-1]) if cs and rs else None


print("\n=== (a1) DEUX NIVEAUX DE TITRE DANS LA MEME CAPTURE ===")
# bandeau de titre persistant (meme bloc que l'etat « coup choisi ») puis titre de section
for lib, y0, y1, bg in [("'Le prochain coup' (bandeau)", 540, 600, (34, 22, 13)),
                        ("'Ce qui est rentre' (section)", 705, 765, (36, 26, 18))]:
    b = ink(his, 40, 700, y0, y1, bg, 45)
    print(f"  {lib:32s} x[{b[0]}..{b[2]}] l={b[2]-b[0]+1}  y[{b[1]}..{b[3]}] hauteur de capitale={b[3]-b[1]+1}")
print("  CONTROLE : dans l'etat « coup choisi », le meme bandeau donne :")
b = ink(cho, 40, 700, 540, 600, (34, 22, 13), 45)
print(f"            'Le prochain coup' x[{b[0]}..{b[2]}] l={b[2]-b[0]+1} hauteur de capitale={b[3]-b[1]+1}")

print("\n=== (a2) EMPATTEMENTS : meme role (titre d'ecran), deux familles ? ===")
print("  rapport largeur/hauteur-de-capitale, a nombre de caracteres connu")
for lib, im, y0, y1, bg, n in [("'Le prochain coup'  (16 car.)", his, 540, 600, (34, 22, 13), 16),
                               ("'Ce qui est rentre' (18 car.)", his, 705, 765, (36, 26, 18), 18),
                               ("'Ce qui est rentre' cadre63   ", c63, 465, 530, (32, 24, 15), 18)]:
    b = ink(im, 40, 700, y0, y1, bg, 45)
    l, h = b[2] - b[0] + 1, b[3] - b[1] + 1
    print(f"  {lib}  l={l:3d} h_cap={h:3d}  chasse moyenne={l/float(n):.2f} px/car  l/h={l/float(h):.2f}")

print("\n=== (a3) PASTILLES DE CIBLE (bas de la zone defilante) : le texte sort-il de sa boite ? ===")
# fond de la zone : panneau sombre ; les pastilles sont des boites plus claires
fondp = med(his, 20, 45, 2060, 2090)
print(f"  fond du panneau autour des pastilles = {fondp}")
# bornes verticales d'une pastille : colonne traversant la 3e pastille
for xcol, lib in [(540, "pastille 3 'leurs informateurs'"), (770, "pastille 4 'leurs installations'"),
                  (150, "pastille 1 'leurs gros bras'")]:
    ys = [y for y in range(2020, 2175)
          if max(abs(his.getpixel((xcol, y))[k] - fondp[k]) for k in range(3)) > 6]
    runs = []
    for y in ys:
        if runs and y - runs[-1][1] <= 2:
            runs[-1][1] = y
        else:
            runs.append([y, y])
    print(f"  {lib}: x={xcol} segments verticaux {[tuple(t) for t in runs]}")

print("\n=== (a3bis) ENCRE SOUS LE BAS DE LA PASTILLE ===")
# boite relevee ci-dessus ; on compte l'encre claire (texte) au-dessous du bord bas
for x0, x1, lib in [(430, 650, "pastille 3"), (663, 881, "pastille 4"), (51, 240, "pastille 1")]:
    boite = [y for y in range(2020, 2175)
             if max(abs(his.getpixel(((x0 + x1) // 2, y))[k] - fondp[k]) for k in range(3)) > 6]
    ybas = boite[-1]
    sous = [(x, y) for y in range(ybas + 1, min(ybas + 40, 2175)) for x in range(x0, x1)
            if his.getpixel((x, y))[0] > fondp[0] + 25]
    if sous:
        xs = [p[0] for p in sous]
        ys = [p[1] for p in sous]
        print(f"  {lib}: bas de la boite y={ybas} ; encre SOUS la boite = {len(sous)} px, "
              f"x[{min(xs)}..{max(xs)}] y[{min(ys)}..{max(ys)}] -> depasse de {max(ys)-ybas} px")
    else:
        print(f"  {lib}: bas de la boite y={ybas} ; aucune encre sous la boite")

print("\n=== (a4) COMBIEN DE REPLIQUES ET DE CTA A L'ECRAN ? ===")
# une replique = ligne en italique claire ; un CTA = cadre dore large
def dore(p):
    return p[0] > 70 and p[0] > p[2] + 25
for lib, im in [("historique", his), ("coup choisi", cho)]:
    cadres = []
    for y in range(500, 2400):
        xs = [x for x in range(40, 1040) if dore(im.getpixel((x, y)))]
        if len(xs) > 800:
            cadres.append(y)
    runs = []
    for y in cadres:
        if runs and y - runs[-1][1] <= 6:
            runs[-1][1] = y
        else:
            runs.append([y, y])
    print(f"  {lib}: traits dores pleine largeur (>800 px) aux rangees {[tuple(t) for t in runs]}")

print("\n=== (b) CONTRE LE TEMOIN DATE cadre-63 (23/09) : rangees de l'historique ===")
print("  cadre63 : cartes 'un envoi' - bords et fond")
for yt, yb in [(1007, 1127), (1152, 1272), (1297, 1418), (1443, 1563)]:
    yc = (yt + yb) // 2
    fond = med(c63, 300, 500, yc - 12, yc + 12)
    xs = [x for x in range(0, 1080) if max(abs(c63.getpixel((x, yc))[k] - med(c63, 5, 25, yc - 6, yc + 6)[k]) for k in range(3)) > 7]
    print(f"    y[{yt}..{yb}] h={yb-yt+1}  fond={fond}  x[{xs[0]}..{xs[-1]}]")
print("  capture : cartes 'un envoi'")
for yt, yb in [(1240, 1322), (1367, 1449), (1495, 1577), (1622, 1704)]:
    yc = (yt + yb) // 2
    fond = med(his, 300, 500, yc - 12, yc + 12)
    print(f"    y[{yt}..{yb}] h={yb-yt+1}  fond={fond}")
