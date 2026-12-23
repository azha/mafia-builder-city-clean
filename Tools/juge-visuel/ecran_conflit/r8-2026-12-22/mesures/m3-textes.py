"""m3 — Textes : hauteurs de capitale, boîtes d'encre, nombre de lignes, largeur du badge.

La hauteur de CAPITALE (ce que l'œil voit) se mesure sur une capitale isolée, pas sur une
taille nominale. Les LIBELLÉS eux-mêmes sont lus à l'œil sur les planches côte à côte
(annexe 4 du rapport) ; ici on mesure ce qui les trahit : la longueur d'encre et le nombre
de lignes.

Contrôle positif : hauteur de capitale du 'L' de « LES QUATRE FAMILLES… » — même chaîne des
                   deux côtés, doit être égale à 1 px près.
Contrôle négatif : largeur d'encre du badge de la carte choisie — « CE SOIR » vs « EN COURS »,
                   l'instrument DOIT les séparer.
"""
import outils as O

print("== m3 — textes ==")


def boite(chemin, box, d=40, lab=""):
    im, px = O.ouvrir(chemin)
    x0, y0, x1, y1 = box
    fonds = sorted(sum(px[x, y]) / 3 for y in range(y0, y1) for x in range(x0, x1))
    bg = fonds[len(fonds) // 2]
    pts = [(x, y) for y in range(y0, y1) for x in range(x0, x1)
           if (sum(px[x, y]) / 3 - bg) > d]
    if not pts:
        print("   %-40s AUCUNE ENCRE dans %s" % (lab, box))
        return None
    xs = [p[0] for p in pts]
    ys = [p[1] for p in pts]
    return (min(xs), min(ys), max(xs), max(ys))


print("\n-- hauteurs de capitale (capitale isolée) --")
CAPS = [
    ("'L' de « Le … »  (titre)",        (48, 470, 85, 528),   (48, 541, 85, 599)),
    ("'O' de « On choisit… »",          (48, 538, 76, 572),   (48, 609, 76, 645)),
    ("'L' de « LES QUATRE… »",          (48, 868, 70, 900),   (48, 942, 70, 974)),
    ("'T' de « Tarcum »",               (210, 1146, 244, 1190),(210, 1218, 244, 1262)),
    ("'C' de l'écusson c1",             (110, 985, 155, 1035), (110, 1060, 155, 1110)),
]
for lab, rb, cb in CAPS:
    a = boite(O.REF, rb, lab="REF " + lab)
    b = boite(O.C128_2400, cb, lab="CAP " + lab)
    if a and b:
        ha, hb = a[3] - a[1] + 1, b[3] - b[1] + 1
        print("   %-34s réf h=%-3d  jeu h=%-3d  delta %+d px (%.0f %%)"
              % (lab, ha, hb, hb - ha, 100.0 * (hb - ha) / ha))

print("\n-- lignes de texte : colonne de statut des 4 cartes (x 620..800, hors badge) --")
CARTES = [("c1 (choisie)", 922, 997), ("c2", 1105, 1177), ("c3", 1287, 1357), ("c4", 1469, 1537)]
for lab, ry, cy in CARTES:
    lr = O.lignes_encre(O.REF, (620, ry + 4, 800, ry + 160))
    lc = O.lignes_encre(O.C128_2400, (620, cy + 4, 800, cy + 158))
    print("   %-14s réf %d ligne(s) %s" % (lab, len(lr), [(r[0], r[1], r[2], r[3]) for r in lr]))
    print("   %-14s jeu %d ligne(s) %s" % ("", len(lc), [(r[0], r[1], r[2], r[3]) for r in lc]))

print("\n-- badge de la carte choisie --")
br = boite(O.REF, (800, 960, 1010, 1050), d=25, lab="REF badge")
bc = boite(O.C128_2400, (795, 1035, 1010, 1125), d=25, lab="CAP badge")
print("   réf boîte %s  l=%d h=%d" % (br, br[2] - br[0] + 1, br[3] - br[1] + 1))
print("   jeu boîte %s  l=%d h=%d" % (bc, bc[2] - bc[0] + 1, bc[3] - bc[1] + 1))
print("   delta largeur %+d px  ; bord gauche du badge %+d px (vers la gauche = moins de place"
      " pour le statut)" % ((bc[2] - bc[0]) - (br[2] - br[0]), bc[0] - br[0]))

print("\n-- libellé du bouton d'envoi : longueur d'encre --")
lr = O.lignes_encre(O.REF, (70, 1950, 700, 2030))
lc = O.lignes_encre(O.C128_2400, (70, 2005, 700, 2085))
print("   réf %s" % [(r[0], r[1], r[2], r[3], "l=%d" % (r[3] - r[2] + 1)) for r in lr])
print("   jeu %s" % [(r[0], r[1], r[2], r[3], "l=%d" % (r[3] - r[2] + 1)) for r in lc])

print("\n-- citation du lieutenant : nombre de lignes --")
lr = O.lignes_encre(O.REF, (40, 1800, 1040, 1920))
lc = O.lignes_encre(O.C128_2400, (40, 1905, 1040, 1985))
print("   réf %d ligne(s) %s" % (len(lr), [(r[0], r[1], r[2], r[3]) for r in lr]))
print("   jeu %d ligne(s) %s" % (len(lc), [(r[0], r[1], r[2], r[3]) for r in lc]))

print("\n-- titre de l'écran : longueur d'encre --")
lr = O.lignes_encre(O.REF, (40, 465, 1040, 530), d=40)
lc = O.lignes_encre(O.C128_2400, (40, 536, 1040, 601), d=40)
print("   réf %s" % [(r[0], r[1], r[2], r[3], "l=%d" % (r[3] - r[2] + 1)) for r in lr])
print("   jeu %s" % [(r[0], r[1], r[2], r[3], "l=%d" % (r[3] - r[2] + 1)) for r in lc])

print("\n-- contrôles --")
a = boite(O.REF, (48, 868, 70, 900))
b = boite(O.C128_2400, (48, 942, 70, 974))
O.verdict("hauteur capitale 'L' de LES QUATRE…", a[3] - a[1] + 1, b[3] - b[1] + 1, 1)
dl = (bc[2] - bc[0]) - (br[2] - br[0])
print("   contrôle NÉGATIF largeur d'encre du badge : delta %+d px -> %s"
      % (dl, "DISCRIMINE" if abs(dl) > 6 else "INSTRUMENT MUET"))
