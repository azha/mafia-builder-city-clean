# m9 — trois grandeurs qui manquaient a un script : la BOITE de la plaque-titre, le FILET du HUD
# (hors rect de l'ecran, chrome du shell) et la recherche d'un BALAYAGE fige dans le puits.
# Controle POSITIF : boite de la plaque-titre (connue egale maquette/jeu).
# Controle NEGATIF : le filet du HUD (connu present en jeu, absent de la maquette).
import sys, os
sys.path.insert(0, os.path.dirname(__file__))
from outils import *

print("== m9 : plaque-titre, filet du HUD, balayage ==")

def est_bord(p):
    r, g, b = p
    return 28 < r < 70 and 36 < g < 80 and 50 < b < 100 and b - r > 18

print()
print("--- 1. Boite de la plaque-titre (controle POSITIF) ---")
for cle, (y0, y1) in [("REF125", (460, 660)), ("CAP073", (530, 730)), ("CAP013a", (530, 615))]:
    im = ouvrir(cle)
    lignes = profil_lignes(im, (40, y0, 1040, y1), est_bord, mini=300)
    cols = profil_colonnes(im, (40, y0, 1040, y1), est_bord, mini=60)
    if not cols or not lignes:
        print("   %-8s plaque : aucun bord continu dans la fenetre (plaque ecrasee)" % cle)
        continue
    print("   %-8s plaque : x %d..%d (larg %d) bord haut y %d..%d"
          % (cle, cols[0][0], cols[-1][1], cols[-1][1] - cols[0][0] + 1,
             lignes[0][0], lignes[-1][1]))

print()
print("--- 2. FILET du HUD, au-dessus du panneau (controle NEGATIF : absent en maquette) ---")
for cle, (y0, y1) in [("REF125", (0, 452)), ("CAP073", (0, 520)), ("CAP090", (0, 520))]:
    im = ouvrir(cle)
    # un filet = une ligne d'or qui court sur presque toute la largeur de l'image
    runs = profil_lignes(im, (0, y0, 1080, y1), est_or, mini=250)
    if runs:
        for a, b, n in runs:
            cols = profil_colonnes(im, (0, a, 1080, b + 1), est_or, mini=1)
            c = mediane_fenetre(im, 700, (a + b) // 2, demi=1)
            print("   %-8s FILET y %d..%d (ep %d px) x %d..%d (larg %d, soit %.1f %% de l'image) RGB %s"
                  % (cle, a, b, b - a + 1, cols[0][0], cols[-1][1], cols[-1][1] - cols[0][0] + 1,
                     100.0 * (cols[-1][1] - cols[0][0] + 1) / 1080.0, c))
    else:
        print("   %-8s AUCUN filet (>=250 px d'or sur une ligne) au-dessus du panneau" % cle)

print()
print("--- 3. BALAYAGE fige dans le puits de liste (un bleu/cyan qui couperait du texte) ---")
for cle, (x0, y0, x1, y1) in [("REF125", (55, 830, 1025, 1865)),
                              ("CAP073", (50, 900, 1029, 1928)),
                              ("CAP131", (50, 900, 1029, 1928)),
                              ("CAP013a", (45, 685, 1035, 2285))]:
    im = ouvrir(cle); px = im.load()
    pires = []
    for y in range(y0, y1, 2):
        n = sum(1 for x in range(x0, x1, 2) if px[x, y][2] - px[x, y][0] > 45 and px[x, y][2] > 45)
        pires.append((n, y))
    pires.sort(reverse=True)
    larg = len(range(x0, x1, 2))
    print("   %-8s lignes les plus bleutees du puits (compte sur %d points) : %s"
          % (cle, larg, pires[:3]))
print("   (la maquette plafonne a quelques dizaines : frange d'anti-crenelage des serifs ;")
print("    un balayage fige donnerait une bande contigue proche du compte maximal)")

print()
print("--- 4. Les trois captures SOUS CHROME 2400 sont-elles la meme image ? ---")
base = ouvrir("CAP073")
for cle in ["CAP090", "CAP130"]:
    autre = ouvrir(cle)
    a = base.load(); b = autre.load()
    diff = 0; pire = 0
    for y in range(0, 2400, 2):
        for x in range(0, 1080, 2):
            pa, pb = a[x, y], b[x, y]
            d = max(abs(pa[0]-pb[0]), abs(pa[1]-pb[1]), abs(pa[2]-pb[2]))
            if d > 2:
                diff += 1
                if d > pire: pire = d
    print("   CAP073 vs %-8s : %d point(s) different(s) de plus de 2/255 sur 648 000 echantillonnes (ecart max %d/255)"
          % (cle, diff, pire))
    # ou tombent ces points ?
    bandes = {}
    for y in range(0, 2400, 2):
        n = 0
        for x in range(0, 1080, 2):
            p, q = a[x, y], b[x, y]
            if max(abs(p[0]-q[0]), abs(p[1]-q[1]), abs(p[2]-q[2])) > 2: n += 1
        if n: bandes[y] = n
    ys = sorted(bandes); runs = []
    for y in ys:
        if runs and y - runs[-1][1] <= 6: runs[-1][1] = y; runs[-1][2] = max(runs[-1][2], bandes[y])
        else: runs.append([y, y, bandes[y]])
    print("      bandes y ou elles tombent : %s" % ([(r[0], r[1]) for r in runs],))
    print("      => hors du rect du panneau (cerne haut a y 526) : %s"
          % all(r[1] < 526 for r in runs))
