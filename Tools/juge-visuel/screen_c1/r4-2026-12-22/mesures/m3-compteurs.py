# m3 — LES TROIS COMPTEURS (« a la une / dans la rue / en cours ») :
# boite de la tuile (bord bleu acier), fond, chiffres cyan (cap + couleur + contraste),
# libelle sous le chiffre (cap + couleur + contraste).
# Controle POSITIF : couleur du BORD de tuile, token recopie des deux cotes.
# Controle NEGATIF : cap du chiffre CAP013a (hors chrome) contre la reference.
import sys, os
sys.path.insert(0, os.path.dirname(__file__))
from outils import *

print("== m3 : compteurs ==")

# zone des compteurs, en px absolus, deduite du repere m1 (cerne haut) :
#   REF  cerne 457 + 183 (reglet) ... + 340 ;  CAP073 cerne 526 + 184 ... + 340
ZONE = {"REF125": (650, 815), "CAP073": (722, 887), "CAP090": (722, 887), "CAP130": (722, 887),
        "CAP013a": (612, 700), "CAP013b": (511, 599)}
HAUT = {"REF125": 457, "CAP073": 526, "CAP090": 526, "CAP130": 526, "CAP013a": 526, "CAP013b": 426}

def est_bord(p):
    r, g, b = p
    return 30 < r < 60 and 40 < g < 70 and 55 < b < 90 and b - r > 20

def mediane_encre(im, boite, pred):
    x0, y0, x1, y1 = boite
    px = im.load(); rs = []; gs = []; bs = []
    for y in range(y0, y1):
        for x in range(x0, x1):
            p = px[x, y]
            if pred(p):
                rs.append(p[0]); gs.append(p[1]); bs.append(p[2])
    if not rs: return None
    med = lambda v: sorted(v)[len(v) // 2]
    return (med(rs), med(gs), med(bs))

res = {}
for cle in ZONE:
    im = ouvrir(cle)
    y0, y1 = ZONE[cle]
    # --- boite des tuiles : colonnes de bord
    colsb = profil_colonnes(im, (30, y0, 1050, y1), est_bord, mini=(y1 - y0) // 3)
    lignesb = profil_lignes(im, (30, y0, 1050, y1), est_bord, mini=120)
    # --- chiffres cyan
    lc = profil_lignes(im, (30, y0, 1050, y1), est_cyan, mini=20)
    chiffres = max(lc, key=lambda r: r[2])
    cap_ch = chiffres[1] - chiffres[0] + 1
    coul_ch = mediane_encre(im, (30, chiffres[0], 1050, chiffres[1] + 1), est_cyan)
    cols_ch = profil_colonnes(im, (30, chiffres[0], 1050, chiffres[1] + 1), est_cyan, mini=3)
    # --- libelle : pixels clairs sous les chiffres
    pred_l = lambda p: est_clair(p, 95)
    ll = profil_lignes(im, (30, chiffres[1] + 4, 1050, y1), pred_l, mini=15)
    if ll:
        lib = max(ll, key=lambda r: r[2])
        cap_lib = lib[1] - lib[0] + 1
        coul_lib = mediane_encre(im, (30, lib[0], 1050, lib[1] + 1), pred_l)
        cols_lib = profil_colonnes(im, (30, lib[0], 1050, lib[1] + 1), pred_l, mini=1)
        lib_x = (cols_lib[0][0], cols_lib[-1][1])
    else:
        lib = [-1, -1, 0]; cap_lib = -1; coul_lib = None; lib_x = (-1, -1)
    # ATTENTION : ce point est AU-DESSUS du bord haut de la tuile — c'est le fond du
    # PANNEAU, pas la tuile. L'interieur de la tuile (et son halo) : voir m10.
    fond = mediane_fenetre(im, 200, y0 + 8, demi=5)
    coul_bord = mediane_encre(im, (colsb[0][0], y0 + 20, colsb[0][1] + 1, y1 - 20), est_bord)

    res[cle] = dict(cap_ch=cap_ch, cap_lib=cap_lib, coul_ch=coul_ch, coul_lib=coul_lib,
                    fond=fond, bord=coul_bord, colsb=colsb, lignesb=lignesb)
    print("   tuiles  bords x : %s" % ([ (a,b) for a,b,_ in colsb ],))
    print("           bords y : %s  (epaisseur du bord = %d px)"
          % ([ (a,b) for a,b,_ in lignesb ], colsb[0][1] - colsb[0][0] + 1))
    print("   chiffres y %d..%d (cap %d px, %d px sous le cerne haut) | encre RGB %s | groupes x %s"
          % (chiffres[0], chiffres[1], cap_ch, chiffres[0] - HAUT[cle], coul_ch, [(a, b) for a, b, _ in cols_ch]))
    print("   libelle  y %d..%d (cap %d px) x %d..%d | encre RGB %s"
          % (lib[0], lib[1], cap_lib, lib_x[0], lib_x[1], coul_lib))
    print("   fond du PANNEAU au-dessus de la tuile RGB %s (interieur de tuile : voir m10) | bord RGB %s | contraste chiffre %.2f:1 | libelle %.2f:1"
          % (fond, coul_bord, contraste(coul_ch, fond), contraste(coul_lib, fond) if coul_lib else -1))

print()
print("== controle POSITIF : couleur du bord de tuile (token recopie) ==")
for cle in res:
    print("  %-8s bord RGB %s  (ref %s, delta par canal %s)"
          % (cle, res[cle]["bord"], res["REF125"]["bord"],
             tuple(a - b for a, b in zip(res[cle]["bord"], res["REF125"]["bord"]))))
print()
print("== controle NEGATIF : cap du chiffre ==")
for cle in res:
    print("  %-8s cap chiffre %d px (ref %d, delta %+d) | cap libelle %d px (ref %d, delta %+d)"
          % (cle, res[cle]["cap_ch"], res["REF125"]["cap_ch"], res[cle]["cap_ch"] - res["REF125"]["cap_ch"],
             res[cle]["cap_lib"], res["REF125"]["cap_lib"], res[cle]["cap_lib"] - res["REF125"]["cap_lib"]))
