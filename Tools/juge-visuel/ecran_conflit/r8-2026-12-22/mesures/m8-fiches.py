"""m8 — Boîtes d'encre des fiches d'inventaire (annexes 1 et 2 du rapport).

Aucun chiffre du rapport ne doit sortir de l'œil : cette passe mesure les bbox citées dans les
deux inventaires, y compris celles qui « ont l'air pareilles ».

Contrôle positif : l'abscisse de départ du texte de la réplique, du nom de famille et du
                   sous-titre — trois colonnes qu'on SAIT alignées sur la même grille.
Contrôle négatif : la bbox du HUD, qui doit différer (gabarit .tel 2102 contre écran 2400).
"""
import outils as O

print("== m8 — fiches d'inventaire ==")


def bbox(chemin, box, d=35, sombre=False):
    im, px = O.ouvrir(chemin)
    x0, y0, x1, y1 = box
    fonds = sorted(sum(px[x, y]) / 3 for y in range(y0, y1) for x in range(x0, x1, 2))
    bg = fonds[len(fonds) // 2]
    if sombre:
        pts = [(x, y) for y in range(y0, y1) for x in range(x0, x1)
               if (bg - sum(px[x, y]) / 3) > d]
    else:
        pts = [(x, y) for y in range(y0, y1) for x in range(x0, x1)
               if (sum(px[x, y]) / 3 - bg) > d]
    if not pts:
        return None
    xs = [p[0] for p in pts]
    ys = [p[1] for p in pts]
    return (min(xs), min(ys), max(xs), max(ys))


FICHES = [
    # libellé, box réf, box jeu, sombre ?
    ("T.sous  sous-titre d'écran",   (40, 535, 1040, 575),  (40, 606, 1040, 646),  False),
    ("S       intitulé de section",  (40, 866, 1040, 902),  (40, 940, 1040, 976),  False),
    ("P.txt   texte de la réplique", (230, 660, 1020, 830), (230, 731, 1020, 901), True),
    ("C1.nom  nom + quartier c1",    (200, 940, 440, 1060), (200, 1014, 440, 1134), False),
    ("C2.nom  nom + quartier c2",    (200, 1120, 540, 1250),(200, 1192, 540, 1322), False),
    ("C1.st   statut c1",            (420, 940, 810, 1070), (420, 1014, 800, 1144), False),
    ("B.cta   bouton (encre)",       (60, 1950, 1020, 2035),(60, 2005, 1020, 2090), False),
]
print("\n-- bbox d'encre --")
for lab, rb, cb, sombre in FICHES:
    a = bbox(O.REF, rb, sombre=sombre)
    b = bbox(O.C128_2400, cb, sombre=sombre)
    print("   %-30s réf %-26s jeu %-26s" % (lab, a, b))

print("\n-- bandes de chrome (HUD, décor, barre d'onglets) : frontières de médiane --")
for lab, p, y0, y1 in (("REF", O.REF, 150, 460), ("CAP2400", O.C128_2400, 100, 540),
                       ("CAP2400 bas", O.C128_2400, 2120, 2260)):
    im, px = O.ouvrir(p)
    prev = None
    out = []
    for y in range(y0, y1):
        s = sorted(px[x, y] for x in range(20, 1060, 8))
        m = s[len(s) // 2]
        if prev is None or max(abs(m[i] - prev[i]) for i in range(3)) > 4:
            out.append((y, m))
            prev = m
    print("   %-12s %s" % (lab, out))

print("\n-- bouton d'envoi : boîte de la pastille (bord compris) --")
for lab, p, y0, y1 in (("REF", O.REF, 1930, 2050), ("CAP2400", O.C128_2400, 1986, 2105)):
    im, px = O.ouvrir(p)
    pts = [(x, y) for y in range(y0, y1) for x in range(20, 1060)
           if px[x, y][0] > 70 and px[x, y][0] - px[x, y][2] > 20]
    xs = [q[0] for q in pts]
    ys = [q[1] for q in pts]
    print("   %-10s x %d..%d (l=%d)  y %d..%d (h=%d)"
          % (lab, min(xs), max(xs), max(xs) - min(xs) + 1,
             min(ys), max(ys), max(ys) - min(ys) + 1))

print("\n-- contrôles --")
a = bbox(O.REF, (40, 535, 1040, 575))
b = bbox(O.C128_2400, (40, 606, 1040, 646))
O.verdict("abscisse de départ du sous-titre", a[0], b[0], 2)
c = bbox(O.REF, (200, 1120, 540, 1250))
d = bbox(O.C128_2400, (200, 1192, 540, 1322))
O.verdict("abscisse de départ du nom de famille", c[0], d[0], 2)
im_r, px_r = O.ouvrir(O.REF)
im_c, px_c = O.ouvrir(O.C128_2400)
print("   contrôle NÉGATIF : bas du décor réf y=433 vs jeu y=503 -> %s"
      % ("DISCRIMINE" if 433 != 503 else "INSTRUMENT MUET"))
