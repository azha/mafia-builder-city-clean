#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""02 — CTA au 2400 (fenetre corrigee), carte de presse, et la BREVE SELECTIONNEE.

Temoin choisi : la breve « Un tramway en panne / La Lisiere / CE MATIN », etat
SELECTIONNE (cerne dore), presente a l'IDENTIQUE dans REF125 (1re breve) et dans
la capture _bas (derniere ligne). Meme texte, meme etat => homologue exact.

Controle positif : la largeur du cerne dore de cette breve doit sortir ~identique.
Controle negatif : le fond d'une breve NON selectionnee (REF125 ligne 2) ne doit
PAS etre dore sur son bord gauche.
"""
import os
from PIL import Image

ICI = os.path.dirname(os.path.abspath(__file__))
JV = os.path.abspath(os.path.join(ICI, "..", "..", ".."))
P = {
    "REF125": os.path.join(JV, "screen_c1", "reference-1080x2102.png"),
    "CAP2400": os.path.join(JV, "recapture-2026-12-23", "E01_Journal_1080x2400.png"),
    "CAP1920": os.path.join(JV, "recapture-2026-12-23", "E01_Journal_1080x1920.png"),
    "CAP2400b": os.path.join(JV, "recapture-2026-12-23", "E01_Journal_bas_1080x2400.png"),
    "CAP1920b": os.path.join(JV, "recapture-2026-12-23", "E01_Journal_bas_1080x1920.png"),
}


def est_or(p):
    r, g, b = p
    return r > 120 and r - b > 45 and g > b


def runs(vals, tol=2):
    out = []
    for v in vals:
        if out and v - out[-1][1] <= tol:
            out[-1][1] = v
        else:
            out.append([v, v])
    return [tuple(s) for s in out]


def filet_or_h(im, y0, y1, xg, xd, frac=0.8):
    px = im.load()
    larg = xd - xg
    return runs([y for y in range(y0, y1)
                 if sum(1 for x in range(xg, xd) if est_or(px[x, y])) > frac * larg])


def filet_or_v(im, x0, x1, yg, yd, frac=0.8):
    px = im.load()
    haut = yd - yg
    return runs([x for x in range(x0, x1)
                 if sum(1 for y in range(yg, yd) if est_or(px[x, y])) > frac * haut])


def encre_bbox(im, x0, y0, x1, y1, seuil):
    """bbox des pixels dont le max de canal depasse seuil (encre claire)"""
    px = im.load()
    xs, ys = [], []
    for y in range(y0, y1):
        for x in range(x0, x1):
            if max(px[x, y]) > seuil:
                xs.append(x)
                ys.append(y)
    if not xs:
        return None
    return (min(xs), min(ys), max(xs), max(ys))


def main():
    ims = {}
    for k, p in P.items():
        im = Image.open(p).convert("RGB")
        ims[k] = im
        print(f"OUVERT {k:9s} {os.path.basename(p):36s} {im.size}")
    print()

    print("== CTA : fenetre corrigee ==")
    for k, y0, y1 in (("REF125", 1860, 2080), ("CAP2400", 1920, 2130),
                      ("CAP1920", 1440, 1650), ("CAP2400b", 1920, 2130)):
        f = filet_or_h(ims[k], y0, y1, 200, 900)
        print(f"  {k:9s} filets_h={f}  hauteur_boite="
              f"{(f[-1][1] - f[0][0]) if len(f) >= 2 else '?'}")
    print()

    print("== BREVE SELECTIONNEE 'Un tramway en panne' : cerne dore ==")
    # REF125 : la breve 1 est autour de y 1205-1305 ; CAP_bas : derniere ligne
    for k, y0, y1 in (("REF125", 1180, 1330), ("CAP2400b", 1770, 1930),
                      ("CAP1920b", 1290, 1440)):
        im = ims[k]
        fh = filet_or_h(im, y0, y1, 300, 900)
        if len(fh) >= 2:
            ymid = (fh[0][1] + fh[-1][0]) // 2
            fv = filet_or_v(im, 40, 1040, fh[0][1] + 6, fh[-1][0] - 6, 0.85)
            print(f"  {k:9s} h={fh} (haut={fh[-1][1]-fh[0][0]+1})  "
                  f"v a y~{ymid}: {fv}")
        else:
            print(f"  {k:9s} h={fh}  (pas deux filets)")
    print()

    print("== CONTROLE NEGATIF : breve NON selectionnee (REF125 ligne 2, y~1320-1430) ==")
    print(f"  filets_h = {filet_or_h(ims['REF125'], 1320, 1440, 300, 900)}  (attendu : vide)")
    print()

    print("== BREVE : puce ronde doree (bbox de l'encre doree a gauche) ==")
    for k, y0, y1, x0, x1 in (("REF125", 1225, 1270, 100, 150),
                              ("CAP2400b", 1818, 1862, 100, 150),
                              ("CAP1920b", 1337, 1381, 100, 150)):
        im = ims[k]
        px = im.load()
        xs = [(x, y) for y in range(y0, y1) for x in range(x0, x1) if est_or(px[x, y])]
        if xs:
            bx = (min(a for a, _ in xs), min(b for _, b in xs),
                  max(a for a, _ in xs), max(b for _, b in xs))
            print(f"  {k:9s} bbox={bx}  d={bx[2]-bx[0]+1}x{bx[3]-bx[1]+1}")
        else:
            print(f"  {k:9s} aucune puce doree trouvee")
    print()

    print("== CARTE DE PRESSE : filet dore sous le nom du journal ==")
    # REF125 : nom 'LE CLAIRON DE BRENNAR' y~880-910, filet juste dessous
    for k, y0, y1 in (("REF125", 900, 950), ("CAP2400", 980, 1030),
                      ("CAP1920", 880, 930), ("CAP2400b", 1000, 1040)):
        print(f"  {k:9s} {filet_or_h(ims[k], y0, y1, 200, 900, 0.9)}")
    print()

    print("== CARTE DE PRESSE : bords de la carte (x=90 colonne, bleu) ==")
    for k, y0, y1 in (("REF125", 840, 1200), ("CAP2400", 920, 1210), ("CAP1920", 815, 1100)):
        im = ims[k]
        px = im.load()
        ys = [y for y in range(y0, y1) if px[90, y][2] > 45 and px[90, y][2] - px[90, y][0] > 4]
        print(f"  {k:9s} x=90 -> {runs(ys)}")
    print()

    print("== ASCENSEUR (scroll) : colonne claire a droite dans la liste ==")
    for k, y0, y1 in (("CAP2400", 900, 1930), ("CAP1920", 800, 1450),
                      ("CAP2400b", 900, 1930), ("REF125", 830, 1865)):
        im = ims[k]
        px = im.load()
        cols = []
        for x in range(1005, 1035):
            n = sum(1 for y in range(y0, y1) if max(px[x, y]) > 60)
            if n > 40:
                cols.append((x, n))
        print(f"  {k:9s} colonnes>60 dans [1005..1034] : {cols}")


if __name__ == "__main__":
    main()
