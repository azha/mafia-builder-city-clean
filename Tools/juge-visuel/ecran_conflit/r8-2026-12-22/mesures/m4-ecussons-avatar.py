"""m4 — Écussons des quatre familles et avatar de la réplique.

« Une garde sur les PARAMÈTRES d'un effet n'est pas une garde sur son EFFET » : ici on compte
les PIXELS du trait, rangée par rangée, pour dire si le contour est CONTINU.

Pixel « or » = R > 75 et R - B > 25 (le trait d'écusson), à l'écart des glyphes crème.

Contrôle positif : la boîte englobante de l'écusson (94 x 108 px) — même gabarit des deux côtés.
Contrôle négatif : le NOMBRE de pixels or de l'écusson — doit différer si un ornement s'ajoute.
"""
import outils as O

print("== m4 — écussons et avatar ==")

ECUSSONS = [  # (libellé, y haut réf, y haut jeu)
    ("c1 La Coil (choisie)", 950, 1024),
    ("c2 Tarcum",            1133, 1204),
    ("c3 Gorge-de-Fer",      1315, 1384),
    ("c4 Saltline",          1497, 1564),
]


def or_pts(chemin, x0, x1, y0, y1):
    im, px = O.ouvrir(chemin)
    return [(x, y) for y in range(y0, y1) for x in range(x0, x1)
            if px[x, y][0] > 75 and px[x, y][0] - px[x, y][2] > 25]


print("\n-- boîte englobante et masse du trait --")
for lab, ry, cy in ECUSSONS:
    for nom, chemin, y in (("réf", O.REF, ry), ("jeu", O.C128_2400, cy)):
        pts = or_pts(chemin, 70, 205, y, y + 108)
        xs = [p[0] for p in pts]
        ys = [p[1] for p in pts]
        print("   %-22s %s  x %d..%d (l=%d)  y %d..%d (h=%d)  pixels or = %d"
              % (lab, nom, min(xs), max(xs), max(xs) - min(xs) + 1,
                 min(ys), max(ys), max(ys) - min(ys) + 1, len(pts)))

print("\n-- continuité du contour : rangées SANS aucun pixel or, dans la hauteur de l'écusson --")
for lab, ry, cy in ECUSSONS:
    for nom, chemin, y in (("réf", O.REF, ry), ("jeu", O.C128_2400, cy)):
        im, px = O.ouvrir(chemin)
        vides = [yy for yy in range(y + 1, y + 107)
                 if not any(px[x, yy][0] > 75 and px[x, yy][0] - px[x, yy][2] > 25
                            for x in range(70, 205))]
        print("   %-22s %s  rangées interrompues : %s" % (lab, nom, vides if vides else "aucune"))

print("\n-- profil du haut de l'écusson c1 : segments or par rangée --")
for nom, chemin, y0 in (("réf", O.REF, 950), ("jeu", O.C128_2400, 1024)):
    im, px = O.ouvrir(chemin)
    print("   %s :" % nom)
    for dy in (0, 3, 6, 10, 14, 18, 20, 22, 26, 34):
        y = y0 + dy
        on = [x for x in range(70, 205)
              if px[x, y][0] > 75 and px[x, y][0] - px[x, y][2] > 25]
        runs, cur = [], None
        for x in on:
            if cur and x == cur[1] + 1:
                cur[1] = x
            else:
                if cur:
                    runs.append(tuple(cur))
                cur = [x, x]
        if cur:
            runs.append(tuple(cur))
        print("      dy=%-3d %s" % (dy, runs))

print("\n-- avatar de la réplique : disque et silhouette --")
for nom, chemin, cx, cy in (("réf", O.REF, 150, 740), ("jeu", O.C128_2400, 151, 811)):
    im, px = O.ouvrir(chemin)
    r = 52
    aire = 0
    prof = []
    for dy in range(-r, r + 1):
        xs = [dx for dx in range(-r, r + 1)
              if dx * dx + dy * dy <= r * r and px[cx + dx, cy + dy][0] < 216]
        aire += len(xs)
        if dy % 6 == 0:
            prof.append((dy, (min(xs), max(xs), len(xs)) if xs else None))
    print("   %s centre (%d,%d)  aire de silhouette (r=52) = %d px" % (nom, cx, cy, aire))
    for dy, v in prof:
        if v:
            print("      dy=%-4d étendue %d..%d (%d px large)  encre %d px  -> %s"
                  % (dy, v[0], v[1], v[1] - v[0] + 1, v[2],
                     "PLEIN" if v[2] > 0.75 * (v[1] - v[0] + 1) else "CREUX"))

print("\n-- contrôles --")
pr = or_pts(O.REF, 70, 205, 950, 1058)
pc = or_pts(O.C128_2400, 70, 205, 1024, 1132)
br = (max(p[0] for p in pr) - min(p[0] for p in pr) + 1,
      max(p[1] for p in pr) - min(p[1] for p in pr) + 1)
bc = (max(p[0] for p in pc) - min(p[0] for p in pc) + 1,
      max(p[1] for p in pc) - min(p[1] for p in pc) + 1)
O.verdict("gabarit de l'écusson (l,h)", br, bc, 2)
print("   contrôle NÉGATIF masse du trait : réf %d vs jeu %d (%+.0f %%) -> %s"
      % (len(pr), len(pc), 100.0 * (len(pc) - len(pr)) / len(pr),
         "DISCRIMINE" if abs(len(pc) - len(pr)) > 60 else "INSTRUMENT MUET"))
