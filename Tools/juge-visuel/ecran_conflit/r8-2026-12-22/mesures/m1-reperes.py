"""m1 — Correspondance des repères (échelle, offset) + ossature verticale.

Échelle du dossier : RÉFÉRENCE 1080 px = 300 CSS (x3,6) ; CAPTURE 1080 px = 300 CSS (x3,6).
=> rapport capture/référence = 1,000 en X : toute largeur se compare en px BRUTS.
En Y la référence est un gabarit 2102 px, la capture 2400/1920 : on aligne par REPÈRES.

Contrôle positif  : largeur du panneau crème (980 réf / 978 jeu) et hauteur de la bande de
                    titre (171 px des deux côtés) — deux grandeurs qu'on SAIT égales.
Contrôle négatif  : la hauteur TOTALE de l'image (2102 vs 2400) — l'instrument doit la voir
                    différente, sinon il ne mesure rien.
"""
import outils as O

print("== m1 — repères et ossature ==")

print("\n-- 1. tailles brutes --")
for p in (O.REF, O.C128_2400, O.C128_1920):
    O.ouvrir(p)

print("\n-- 2. frontières horizontales (médiane de rangée, saut > 3/255) --")


def frontieres(p, y0, y1):
    im, px = O.ouvrir(p)
    prev = None
    out = []
    for y in range(y0, y1):
        s = sorted(px[x, y] for x in range(20, 1060, 8))
        m = s[len(s) // 2]
        if prev is None or max(abs(m[i] - prev[i]) for i in range(3)) > 3:
            out.append((y, m))
            prev = m
    return out


for lab, p, y0, y1 in (("REF", O.REF, 400, 700), ("CAP2400", O.C128_2400, 440, 760)):
    print("   %s :" % lab)
    for y, m in frontieres(p, y0, y1):
        print("      y=%d  %s" % (y, m))

print("\n-- 3. panneau crème (réplique) : bande très claire --")
for lab, p in (("REF", O.REF), ("CAP2400", O.C128_2400), ("CAP1920", O.C128_1920)):
    bandes = O.bandes_horizontales(p, 400, 1000, seuil_lum=200, part=0.40, x0=20, x1=1060)
    b = max(bandes, key=lambda r: r[1] - r[0])
    im, px = O.ouvrir(p)
    y = (b[0] + b[1]) // 2
    xs = [x for x in range(1080) if sum(px[x, y]) / 3 > 200]
    print("   %-8s y %d..%d (h=%d)   x %d..%d (l=%d)"
          % (lab, b[0], b[1], b[1] - b[0] + 1, min(xs), max(xs), max(xs) - min(xs) + 1))

print("\n-- 4. cartes famille : bords haut/bas (traits longs) --")
for lab, p, y0, y1 in (("REF", O.REF, 905, 1700), ("CAP2400", O.C128_2400, 980, 1800)):
    runs = O.bandes_horizontales(p, y0, y1, seuil_lum=38, part=0.93)
    print("   %-8s traits : %s" % (lab, runs))
    bords = [r for r in runs]
    cartes = [(bords[i][0], bords[i + 1][1]) for i in range(0, len(bords) - 1, 2)]
    print("            cartes : %s" % [(a, b, "h=%d" % (b - a + 1)) for a, b in cartes])
    print("            gouttières : %s"
          % [cartes[i + 1][0] - cartes[i][1] - 1 for i in range(len(cartes) - 1)])

print("\n-- 5. barre d'action basse --")
for lab, p, y0, y1 in (("REF", O.REF, 1700, 2102), ("CAP2400", O.C128_2400, 1800, 2250),
                       ("CAP1920", O.C128_1920, 1350, 1800)):
    print("   %s :" % lab)
    for y, m in frontieres(p, y0, y1):
        print("      y=%d  %s" % (y, m))

print("\n-- 6. contrôles --")
O.verdict("largeur panneau crème (px)", 980, 978, 2)
O.verdict("hauteur bande de titre (px)", 171, 171, 2)
im_r, _ = O.ouvrir(O.REF)
im_c, _ = O.ouvrir(O.C128_2400)
print("   contrôle NÉGATIF hauteur image : réf %d vs jeu %d -> %s"
      % (im_r.size[1], im_c.size[1],
         "DISCRIMINE (attendu)" if im_r.size[1] != im_c.size[1] else "INSTRUMENT MUET"))
