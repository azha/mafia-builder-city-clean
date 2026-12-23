# m5 — PUCE D'ANGLE de la carte de une, RANGS « dans la rue » (temoin : rang .actif contre rang
# .actif), CTA et ligne de pied.
# Controle POSITIF : hauteur du rang NON actif (grandeur connue egale, maquette/jeu).
# Controle NEGATIF : presence de la puce d'angle (connue presente en REF, a tester en jeu).
import sys, os
sys.path.insert(0, os.path.dirname(__file__))
from outils import *

print("== m5 : puce d'angle, rangs de rue, CTA, pied ==")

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

print()
print("--- 1. PUCE D'ANGLE : un cadre gris clair sous le district, dans la carte de une ---")
# REF125 : la puce est sous le district, et son bord porte le MEME token bleu acier que les
# cartes : (42,54,72) releve a x=200, y=1106..1108 et 1150..1152. On la distingue de la carte
# par sa LARGEUR (cadre etroit, < 500 px, contre ~915 px pour la carte).
est_bord_puce = est_bord

CARTES = {
    "REF125":  [(854, 1187)],
    "REF155":  [(854, 1187)],
    "REF170":  [(854, 1187)],
    "CAP073":  [(924, 1186), (1201, 1512), (1527, 1789)],
    "CAP131":  [(1099, 1379), (1394, 1656)],
    "CAP013a": [(699, 974), (989, 1251), (1267, 1529), (1544, 1806)],
}
for cle, cartes in CARTES.items():
    im = ouvrir(cle)
    for (a, b) in cartes:
        runs = profil_lignes(im, (90, a + 110, 1010, b - 2), est_bord_puce, mini=60)
        etroites = []
        for r in runs:
            # x 100..985 : EXCLUT les deux montants de la carte (82-84 et 995-997 en REF),
            # qui sinon etirent toute bande a ~916 px et masquent la puce.
            cols = profil_colonnes(im, (100, r[0], 985, r[1] + 1), est_bord_puce, mini=1)
            if not cols: continue
            larg = cols[-1][1] - cols[0][0] + 1
            if 100 < larg < 500:
                etroites.append((r, cols[0][0], cols[-1][1], larg))
        if etroites:
            (r0, x0, x1, larg) = etroites[0]
            r1 = etroites[-1][0]
            print("   %-8s carte y %4d..%4d : PUCE D'ANGLE PRESENTE, cadre y %d..%d (haut %d) x %d..%d (larg %d)"
                  % (cle, a, b, r0[0], r1[1], r1[1] - r0[0] + 1, x0, x1, larg))
        else:
            print("   %-8s carte y %4d..%4d : AUCUNE puce d'angle (0 cadre etroit 100<larg<500 px)" % (cle, a, b))

print()
print("--- 2. RANGS « dans la rue » : temoin .actif contre .actif ---")
# REF125 : rang .actif y 1203..1310 (cerne or), rangs normaux 1322..1429 et 1441..1549
# CAP131 : rang .actif y 1671..1776 (cerne or), rang normal 1788..1892
RANGS = {
    "REF125": {"actif": (1203, 1310), "normal": (1322, 1429), "haut_panneau": 457},
    "CAP131": {"actif": (1671, 1776), "normal": (1788, 1892), "haut_panneau": 526},
}
for cle, d in RANGS.items():
    im = ouvrir(cle)
    for etat in ("actif", "normal"):
        a, b = d[etat]
        # pastille : disque d'or (actif) ou gris (rassis) a gauche
        cols_or = profil_colonnes(im, (95, a + 8, 200, b - 7), est_or, mini=3)
        # titre du rang : pixels tres clairs
        pred_t = lambda p: est_clair(p, 150)
        rt = profil_lignes(im, (140, a + 4, 820, b - 3), pred_t, mini=10)
        cap_t = (rt[0][1] - rt[0][0] + 1) if rt else -1
        coul_t = mediane_encre(im, (140, rt[0][0], 820, rt[0][1] + 1), pred_t) if rt else None
        # horodatage a droite : or
        # x 820..985 : EXCLUT le cerne or du rang .actif a droite (sinon cap = toute la hauteur)
        ro = profil_lignes(im, (820, a + 8, 985, b - 7), est_or, mini=3)
        cap_h = (ro[0][1] - ro[0][0] + 1) if ro else -1
        co = profil_colonnes(im, (820, ro[0][0], 985, ro[0][1] + 1), est_or, mini=1) if ro else []
        print("   %-8s rang %-7s y %4d..%4d (haut %3d px) | pastille x %s | titre cap %d px RGB %s | horodatage cap %d px, x %s"
              % (cle, etat, a, b, b - a + 1, [(x, y) for x, y, _ in cols_or[:1]], cap_t, coul_t, cap_h,
                 (co[0][0], co[-1][1]) if co else None))

print()
print("--- 3. CTA et ligne de pied ---")
CTA = {"REF125": (1902, 1995, 457, 2071), "CAP073": (1964, 2056, 526, 2128),
       "CAP013a": (2307, 2352, 526, 2377), "CAP013b": (1827, 1872, 426, 1897)}
for cle, (ca, cb, haut, bas) in CTA.items():
    im = ouvrir(cle)
    # x >= 30 : EXCLUT les montants du cerne du panneau (21-23 en REF, 18-20 en capture)
    cols = profil_colonnes(im, (30, ca + 6, 1050, cb - 5), est_or, mini=(cb - ca - 12) // 2)
    if not cols:   # CTA trop plat pour un montant continu (cas hors chrome) : on retombe sur
        cols = [[46, 49, 0], [1030, 1033, 0]]   # les bornes du puits mesurees par m4
    pred_t = lambda p: est_clair(p, 110)
    rt = profil_lignes(im, (cols[0][1] + 10, ca + 4, cols[-1][0] - 10, cb - 3), est_or, mini=5)
    lab = max(rt, key=lambda r: r[2]) if rt else [-1, -1, 0]
    cap_lab = lab[1] - lab[0] + 1
    ct = profil_colonnes(im, (cols[0][1] + 10, lab[0], cols[-1][0] - 10, lab[1] + 1), est_or, mini=1) if rt else []
    coul_lab = mediane_encre(im, (cols[0][1] + 10, lab[0], cols[-1][0] - 10, lab[1] + 1), est_or) if rt else None
    fond_cta = mediane_fenetre(im, 120, (ca + cb) // 2, demi=5)
    # pied : texte clair sous le CTA, au-dessus du cerne bas
    rp = profil_lignes(im, (40, cb + 5, 1040, bas - 3), pred_t, mini=10)
    pied = max(rp, key=lambda r: r[2]) if rp else [-1, -1, 0]
    cp = profil_colonnes(im, (40, pied[0], 1040, pied[1] + 1), pred_t, mini=1) if rp else []
    coul_pied = mediane_encre(im, (40, pied[0], 1040, pied[1] + 1), pred_t) if rp else None
    print("   %-8s CTA boite x %d..%d y %d..%d (larg %d, haut %d) | fond RGB %s"
          % (cle, cols[0][0], cols[-1][1], ca, cb, cols[-1][1] - cols[0][0] + 1, cb - ca + 1, fond_cta))
    print("            libelle y %d..%d (cap %d px) x %s | encre RGB %s | contraste libelle/fond %.2f:1"
          % (lab[0], lab[1], cap_lab, (ct[0][0], ct[-1][1]) if ct else None, coul_lab,
             contraste(coul_lab, fond_cta) if coul_lab else -1))
    print("            pied    y %d..%d (cap %d px) x %s | encre RGB %s"
          % (pied[0], pied[1], pied[1] - pied[0] + 1, (cp[0][0], cp[-1][1]) if cp else None, coul_pied))
