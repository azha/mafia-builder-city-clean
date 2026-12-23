# m4 — PUITS DE LISTE et CARTE DE UNE : boite du puits, boites des cartes, cartouche de journal
# (nom en or + fraicheur a droite), reglet, titre serif, district, et la PUCE D'ANGLE de la maquette.
# Controle POSITIF : couleur d'encre du cartouche en or (token recopie).
# Controle NEGATIF : hauteur de la 1re carte (REF porte une puce d'angle, la capture non).
import sys, os
sys.path.insert(0, os.path.dirname(__file__))
from outils import *

print("== m4 : puits de liste et carte de une ==")

HAUT = {"REF125": 457, "REF155": 457, "REF170": 457, "CAP073": 526, "CAP090": 526,
        "CAP130": 526, "CAP131": 526, "CAP013a": 526}
ZONE = {"REF125": (800, 1900), "REF155": (800, 1900), "REF170": (800, 1900),
        "CAP073": (870, 1960), "CAP090": (870, 1960), "CAP130": (870, 1960),
        "CAP131": (870, 1960), "CAP013a": (680, 2290)}

def est_bord(p):
    r, g, b = p
    return 28 < r < 70 and 36 < g < 80 and 50 < b < 100 and b - r > 18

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
for cle in ["REF125", "REF155", "REF170", "CAP073", "CAP131", "CAP013a"]:
    im = ouvrir(cle)
    y0, y1 = ZONE[cle]; H = HAUT[cle]
    lignes = profil_lignes(im, (30, y0, 1050, y1), est_bord, mini=300)
    cols = profil_colonnes(im, (30, y0, 1050, y1), est_bord, mini=200)
    puits = (cols[0][0], lignes[0][0], cols[-1][1], lignes[-1][1])
    fond_puits = mediane_fenetre(im, 540, lignes[-1][0] - 40, demi=6)
    print("   PUITS   x %d..%d (larg %d) y %d..%d (haut %d) | %d..%d px sous le cerne haut | fond RGB %s"
          % (puits[0], puits[2], puits[2] - puits[0] + 1, puits[1], puits[3], puits[3] - puits[1] + 1,
             puits[1] - H, puits[3] - H, fond_puits))
    # cartes : bandes de bord interieures au puits
    cartes = [r for r in lignes if puits[1] < r[0] < puits[3] - 2]
    print("   bandes de bord internes y : %s" % ([(a, b) for a, b, _ in cartes],))
    if len(cartes) >= 2:
        print("   1re carte : y %d..%d  hauteur %d px" % (cartes[0][0], cartes[1][1], cartes[1][1] - cartes[0][0] + 1))
    # cartouche en or (nom du journal) + reglet sous lui
    zc = (90, puits[1] + 10, 1010, puits[1] + 200)
    ro = profil_lignes(im, zc, est_or, mini=3)
    if ro:
        cart = ro[0]
        cap_c = cart[1] - cart[0] + 1
        colo = profil_colonnes(im, (90, cart[0], 1010, cart[1] + 1), est_or, mini=2)
        coul_c = mediane_encre(im, (90, cart[0], 1010, cart[1] + 1), est_or)
        reglet = [r for r in ro if (r[1] - r[0]) >= 2 and r[2] > 300]
        print("   CARTOUCHE y %d..%d (cap %d px, %d px sous le cerne) x %d..%d | encre RGB %s"
              % (cart[0], cart[1], cap_c, cart[0] - H, colo[0][0], colo[-1][1], coul_c))
        if reglet:
            cr = profil_colonnes(im, (90, reglet[0][0], 1010, reglet[0][1] + 1), est_or, mini=1)
            print("   REGLET    y %d..%d (ep %d px) x %d..%d (larg %d)"
                  % (reglet[0][0], reglet[0][1], reglet[0][1] - reglet[0][0] + 1, cr[0][0], cr[-1][1],
                     cr[-1][1] - cr[0][0] + 1))
        res[cle] = dict(coul_c=coul_c, cap_c=cap_c)
    # titre serif de la une : pixels tres clairs sous le reglet
    pred_t = lambda p: est_clair(p, 150)
    zt = (90, puits[1] + 60, 1010, puits[1] + 330)
    rt = profil_lignes(im, zt, pred_t, mini=20)
    for i, r in enumerate(rt[:4]):
        ct = profil_colonnes(im, (90, r[0], 1010, r[1] + 1), pred_t, mini=1)
        coul_t = mediane_encre(im, (90, r[0], 1010, r[1] + 1), pred_t)
        print("   ligne de titre %d : y %d..%d (haut %d px) x %d..%d | encre RGB %s"
              % (i + 1, r[0], r[1], r[1] - r[0] + 1, ct[0][0], ct[-1][1], coul_t))
    # interligne du TITRE SERIF : entre les deux lignes de corps (on ecarte le cartouche en or,
    # qui est rt[0] quand il est capte, et les runs parasites de moins de 10 px de haut).
    corps = [r for r in rt if (r[1] - r[0] + 1) >= 10 and r[0] > (ro[0][1] if ro else 0)]
    if len(corps) >= 2:
        print("   INTERLIGNE du titre serif (sommet a sommet des 2 lignes de corps) = %d px"
              % (corps[1][0] - corps[0][0]))
    elif len(rt) >= 2:
        print("   interligne brut (sommet a sommet, cartouche compris) = %d px" % (rt[1][0] - rt[0][0]))
    print()

print("== controle POSITIF : encre du cartouche en or ==")
for cle in res:
    print("  %-8s RGB %s (cap %d px)" % (cle, res[cle]["coul_c"], res[cle]["cap_c"]))
