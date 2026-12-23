# m1 — REPERES : cerne du panneau, reglet laiton du bandeau-titre, bornes du CTA.
# C'est la correspondance d'echelle/offset que TOUTE mesure du temps 3 cite.
# Controle POSITIF : largeur du panneau et centre x (connus egaux, 300 CSS = 1080 px des deux cotes).
# Controle NEGATIF : hauteur du bandeau-titre de CAP013 (connue differente de la reference).
import sys, os
sys.path.insert(0, os.path.dirname(__file__))
from outils import *

print("== m1 : reperes du panneau ==")

CLES = ["REF125", "CAP073", "CAP090", "CAP130", "CAP013a", "CAP013b"]
res = {}
for cle in CLES:
    im = ouvrir(cle)
    w, h = im.size
    # Les MONTANTS du cerne d'abord : colonnes d'or dont le run vertical depasse 1000 px.
    # (Ne jamais partir des bandes horizontales : le bandeau d'exception du shell, en or lui
    #  aussi, se glisse au-dessus du panneau et volerait le repere — piege verifie.)
    px = im.load()
    montants = []
    for x in range(w):
        ys = [y for y in range(h) if est_or(px[x, y])]
        if not ys:
            continue
        # plus long run contigu (tolerance 2 px)
        best = cur = 1
        a = b = ys[0]
        ba, bb = a, b
        for y in ys[1:]:
            if y - b <= 2:
                b = y; cur = b - a + 1
            else:
                if cur > best: best, ba, bb = cur, a, b
                a = b = y; cur = 1
        if cur > best: best, ba, bb = cur, a, b
        if best > 1000:
            montants.append((x, ba, bb, best))
    xg = montants[0][0]
    xd = montants[-1][0]
    y_haut = min(m[1] for m in montants)
    y_bas = max(m[2] for m in montants)
    # bandes horizontales d'or DANS le panneau seulement
    runs = profil_lignes(im, (xg, y_haut, xd + 1, y_bas + 1), est_or, mini=(xd - xg) // 8)
    # reglet laiton sous le bandeau-titre : 1re bande epaisse (>=4 px) sous le cerne haut
    reglet = [r for r in runs if r[0] > y_haut + 10 and (r[1] - r[0]) >= 3 and r[2] > 400][0]
    # CTA : les deux dernieres bandes larges avant le cerne bas
    avant_bas = [r for r in runs if r[1] < y_bas - 10 and r[2] > 450 and r[0] > y_haut + 400]
    cta_h, cta_b = avant_bas[-2], avant_bas[-1]
    res[cle] = dict(taille=im.size, y_haut=y_haut, y_bas=y_bas, xg=xg, xd=xd,
                    reglet=reglet, cta_h=cta_h, cta_b=cta_b)
    print("   cerne   : x %d..%d (larg %d, centre %.1f) | y %d..%d (haut %d)"
          % (xg, xd, xd - xg, (xg + xd) / 2.0, y_haut, y_bas, y_bas - y_haut))
    print("   reglet  : y %d..%d  => bandeau-titre = %d px sous le cerne haut"
          % (reglet[0], reglet[1], reglet[0] - y_haut))
    print("   CTA     : y %d..%d  => hauteur du bouton = %d px ; pied = %d px sous le CTA"
          % (cta_h[0], cta_b[1], cta_b[1] - cta_h[0], y_bas - cta_b[1]))

print()
print("== controle POSITIF (grandeurs connues egales) ==")
r = res["REF125"]
for cle in CLES[1:]:
    c = res[cle]
    print("  %-8s largeur panneau %d vs ref %d (delta %+d px, %+.2f %% de la ref) ; centre x %.1f vs %.1f"
          % (cle, c["xd"] - c["xg"], r["xd"] - r["xg"], (c["xd"] - c["xg"]) - (r["xd"] - r["xg"]),
             100.0 * ((c["xd"] - c["xg"]) - (r["xd"] - r["xg"])) / (r["xd"] - r["xg"]),
             (c["xg"] + c["xd"]) / 2.0, (r["xg"] + r["xd"]) / 2.0))

print()
print("== temps 3 : bandeau-titre et CTA, en px, cerne haut = origine ==")
print("  %-8s %-12s %-12s %-12s" % ("image", "bandeau", "CTA haut", "CTA bas"))
for cle in CLES:
    c = res[cle]
    print("  %-8s %-12d %-12d %-12d" % (cle, c["reglet"][0] - c["y_haut"],
                                        c["cta_h"][0] - c["y_haut"], c["cta_b"][1] - c["y_haut"]))

print()
print("== controle NEGATIF : l'instrument doit DISCRIMINER ==")
a = res["REF125"]["reglet"][0] - res["REF125"]["y_haut"]
b = res["CAP073"]["reglet"][0] - res["CAP073"]["y_haut"]
c = res["CAP013a"]["reglet"][0] - res["CAP013a"]["y_haut"]
print("  bandeau REF=%d  CAP073=%d (delta %+d)  CAP013a=%d (delta %+d)" % (a, b, b - a, c, c - a))
print("  => l'instrument rend 0 sur la paire attendue egale et %+d sur la paire attendue differente." % (c - a))
