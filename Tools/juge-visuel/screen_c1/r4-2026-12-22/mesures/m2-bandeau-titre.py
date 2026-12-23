# m2 — BANDEAU-TITRE : « Le journal » (or, serif) + sous-titre « CE QUI SE DIT CE MATIN ».
# Hauteur de CAPITALE mesuree sur le « L » (ni ascendante ni descendante) ; largeur de la ligne
# (chasse + interlettrage) ; couleur = MEDIANE DES PIXELS D'ENCRE (jamais la mediane d'une fenetre :
# sur un trait fin de serif elle rend le fond — erreur commise au 1er jet, corrigee ici).
# Controle POSITIF : largeur du « L » (meme famille DejaVu Serif des deux cotes, dossier §Polices).
# Controle NEGATIF : largeur du sous-titre CAP073 vs CAP013a (chaine tronquee hors chrome).
import sys, os
sys.path.insert(0, os.path.dirname(__file__))
from outils import *

print("== m2 : bandeau-titre ==")

HAUT   = {"REF125": 457, "CAP073": 526, "CAP090": 526, "CAP130": 526, "CAP013a": 526, "CAP013b": 426}
REGLET = {"REF125": 640, "CAP073": 710, "CAP090": 710, "CAP130": 710, "CAP013a": 602, "CAP013b": 502}

def mediane_encre(im, boite, pred):
    x0, y0, x1, y1 = boite
    px = im.load()
    rs, gs, bs = [], [], []
    for y in range(y0, y1):
        for x in range(x0, x1):
            p = px[x, y]
            if pred(p):
                rs.append(p[0]); gs.append(p[1]); bs.append(p[2])
    med = lambda v: sorted(v)[len(v) // 2]
    return (med(rs), med(gs), med(bs)), len(rs)

res = {}
for cle in ["REF125", "CAP073", "CAP090", "CAP130", "CAP013a", "CAP013b"]:
    im = ouvrir(cle)
    y0, y1 = HAUT[cle] + 10, REGLET[cle] - 4

    # --- ligne de titre : le run de lignes d'or le plus dense dans la zone
    runs = profil_lignes(im, (40, y0, 1040, y1), est_or, mini=2)
    ligne = max(runs, key=lambda r: r[2])
    ty0, ty1 = ligne[0], ligne[1]
    cols = profil_colonnes(im, (40, ty0, 1040, ty1 + 1), est_or, mini=2)
    xa, xb = cols[0][0], cols[-1][1]
    # le « L » = 1er groupe de colonnes
    xL0, xL1 = cols[0][0], cols[0][1]
    lg = profil_lignes(im, (xL0, ty0 - 6, xL1 + 1, ty1 + 7), est_or, mini=2)
    lL = max(lg, key=lambda r: r[2])
    cap = lL[1] - lL[0] + 1
    coul, nenc = mediane_encre(im, (xL0, lL[0], xL1 + 1, lL[1] + 1), est_or)
    fond = mediane_fenetre(im, 80, (ty0 + ty1) // 2, demi=5)

    # --- sous-titre : pixels clairs entre la base du titre et le reglet
    zs = (40, ty1 + 6, 1040, y1)
    pred_s = lambda p: est_clair(p, 110)
    runs_s = profil_lignes(im, zs, pred_s, mini=2)
    if runs_s:
        ls = max(runs_s, key=lambda r: r[2])
        cols_s = profil_colonnes(im, (40, ls[0], 1040, ls[1] + 1), pred_s, mini=1)
        sxa, sxb = cols_s[0][0], cols_s[-1][1]
        cap_s = ls[1] - ls[0] + 1
        coul_s, _ = mediane_encre(im, (sxa, ls[0], sxb + 1, ls[1] + 1), pred_s)
    else:
        sxa = sxb = cap_s = -1; ls = [-1, -1, 0]; coul_s = (0, 0, 0)

    res[cle] = dict(cap=cap, larg_titre=xb - xa + 1, largL=xL1 - xL0 + 1,
                    cap_s=cap_s, larg_s=sxb - sxa + 1, coul=coul, coul_s=coul_s, fond=fond)
    print("   TITRE      x %d..%d (larg %d, centre %.1f) y %d..%d | cap du L = %d px (larg du L %d) | encre RGB %s (%d px)"
          % (xa, xb, xb - xa + 1, (xa + xb) / 2.0, ty0, ty1, cap, xL1 - xL0 + 1, coul, nenc))
    print("   SOUS-TITRE x %d..%d (larg %d) y %d..%d | cap = %d px | encre RGB %s"
          % (sxa, sxb, sxb - sxa + 1, ls[0], ls[1], cap_s, coul_s))
    print("   plaque     fond RGB %s | contraste titre/fond %.2f:1 | sous-titre/fond %.2f:1"
          % (fond, contraste(coul, fond), contraste(coul_s, fond)))
    print("   positions  cap du titre a %d..%d px sous le cerne haut ; reglet a %d px"
          % (ty0 - HAUT[cle], ty1 - HAUT[cle], REGLET[cle] - HAUT[cle]))

print()
print("== controle POSITIF : largeur du glyphe « L » ==")
for cle in res:
    print("  %-8s larg L = %d px (ref %d, delta %+d)" % (cle, res[cle]["largL"], res["REF125"]["largL"],
                                                         res[cle]["largL"] - res["REF125"]["largL"]))
print()
print("== controle NEGATIF : largeur du sous-titre ==")
for cle in res:
    print("  %-8s larg sous-titre = %d px (ref %d, delta %+d)" % (cle, res[cle]["larg_s"], res["REF125"]["larg_s"],
                                                                  res[cle]["larg_s"] - res["REF125"]["larg_s"]))
print()
print("== recapitulatif cap de capitale ==")
for cle in res:
    print("  %-8s titre %d px | sous-titre %d px" % (cle, res[cle]["cap"], res[cle]["cap_s"]))
