#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""05 — Reprend les echantillons AMBIGUS de 04 (fenetres non homologues) et
traite le debordement : pouce d'ascenseur, carte coupee au bas de la liste,
fermeture de la carte la ou la puce ANGLE est absente, et le 1920.

Controle positif : le filet d'or (176,141,62) et le bord de plaque (42,54,72),
deja identiques en 01/04, doivent le rester ici.
Controle negatif : pouce d'ascenseur vs fond du conteneur — doivent differer.
"""
import os
from PIL import Image

ICI = os.path.dirname(os.path.abspath(__file__))
JV = os.path.abspath(os.path.join(ICI, "..", "..", ".."))
P = {
    "REF125": os.path.join(JV, "screen_c1", "reference-1080x2102.png"),
    "REF170": os.path.join(JV, "screen_c1", "reference-fraicheurs-1080x2102.png"),
    "CAP2400": os.path.join(JV, "recapture-2026-12-23", "E01_Journal_1080x2400.png"),
    "CAP1920": os.path.join(JV, "recapture-2026-12-23", "E01_Journal_1080x1920.png"),
    "CAP2400b": os.path.join(JV, "recapture-2026-12-23", "E01_Journal_bas_1080x2400.png"),
    "CAP1920b": os.path.join(JV, "recapture-2026-12-23", "E01_Journal_bas_1080x1920.png"),
}


def runs(vals, tol=1):
    out = []
    for v in vals:
        if out and v - out[-1][1] <= tol:
            out[-1][1] = v
        else:
            out.append([v, v])
    return [tuple(s) for s in out]


def med(im, x0, y0, x1, y1):
    px = im.load()
    pts = [px[x, y] for y in range(y0, y1) for x in range(x0, x1)]
    return tuple(sorted(c[i] for c in pts)[len(pts) // 2] for i in range(3))


def bbox_encre(im, x0, y0, x1, y1, seuil):
    px = im.load()
    pts = [(x, y) for y in range(y0, y1) for x in range(x0, x1) if max(px[x, y]) > seuil]
    if not pts:
        return None
    return (min(p[0] for p in pts), min(p[1] for p in pts),
            max(p[0] for p in pts), max(p[1] for p in pts))


def est_or(p):
    r, g, b = p
    return r > 120 and r - b > 45 and g > b


def main():
    ims = {}
    for k, p in P.items():
        im = Image.open(p).convert("RGB")
        ims[k] = im
        print(f"OUVERT {k:9s} {os.path.basename(p):36s} {im.size}")
    print()

    print("== CONTROLE POSITIF (rappel 01/04) ==")
    print("  filet d'or   REF125 (540,643)=", med(ims["REF125"], 538, 642, 543, 645),
          " CAP2400 (540,713)=", med(ims["CAP2400"], 538, 712, 543, 715))
    print("  bord plaque  REF125 (540,483)=", med(ims["REF125"], 538, 482, 543, 485),
          " CAP2400 (540,553)=", med(ims["CAP2400"], 538, 552, 543, 555))
    print()

    print("== 1. TITRE 'Le journal' : bbox d'encre complete (centrage/chasse) ==")
    for k, y0, y1 in (("REF125", 505, 580), ("CAP2400", 578, 650), ("CAP1920", 477, 549)):
        b = bbox_encre(ims[k], 150, y0, 940, y1, 110)
        print(f"  {k:8s} bbox={b}  largeur={b[2]-b[0]+1}  centre_x={(b[0]+b[2])/2}")
    print("  (cerne : REF 21..1058 centre 539,5 ; CAP 18..1061 centre 539,5)")
    print()

    print("== 2. TUILE DE COMPTEUR : etendue verticale + fond PROPRE ==")
    for k, ym in (("REF125", 736), ("CAP2400", 806)):
        im = ims[k]
        px = im.load()
        ys = [y for y in range(640, 830) if px[60, y][2] > 45 and px[60, y][2] - px[60, y][0] > 4]
        print(f"  {k:8s} bords_h a x=60 -> {runs(ys)}")
    # fond propre : coin interne haut-gauche de la tuile 1, loin des chiffres
    print("  fond tuile1 REF125 (x 60..100, y 686..698) =", med(ims["REF125"], 60, 686, 100, 698))
    print("  fond tuile1 CAP2400 (x 60..100, y 757..769) =", med(ims["CAP2400"], 60, 757, 100, 769))
    print()

    print("== 3. FOND DU CONTENEUR DE LISTE : meme point relatif (gouttiere gauche) ==")
    print("  REF125  (x 62..74, y 1490..1510) =", med(ims["REF125"], 62, 1490, 74, 1510))
    print("  CAP2400 (x 58..70, y 1490..1510) =", med(ims["CAP2400"], 58, 1490, 70, 1510))
    print()

    print("== 4. CERNE DORE : couleur au centre exact du trait ==")
    print("  REF125  x=22 (trait 21..23), y 1200..1320 =", med(ims["REF125"], 22, 1200, 23, 1320))
    print("  CAP2400 x=19 (trait 18..21), y 1270..1390 =", med(ims["CAP2400"], 19, 1270, 20, 1390))
    print("  REF125  haut y=453 (452..454) x 300..800 =", med(ims["REF125"], 300, 453, 800, 454))
    print("  CAP2400 haut y=523 (522..525) x 300..800 =", med(ims["CAP2400"], 300, 523, 800, 525))
    print()

    print("== 5. NOTE DE BAS : mot dore 'assister' vs texte gris, separes ==")
    # REF : note y 2018..2041 ; CAP : y 2078..2101. Le mot dore est vers x 200..300.
    for k, y0, y1 in (("REF125", 2018, 2042), ("CAP2400", 2078, 2102)):
        im = ims[k]
        px = im.load()
        ors = [(x, y) for y in range(y0, y1) for x in range(100, 990) if est_or(px[x, y])]
        gris = [px[x, y] for y in range(y0, y1) for x in range(100, 990)
                if max(px[x, y]) > 90 and not est_or(px[x, y])]
        bo = (min(p[0] for p in ors), max(p[0] for p in ors)) if ors else None
        mo = None
        if ors:
            vals = sorted((px[x, y] for x, y in ors), key=lambda p: -sum(p))
            c = vals[: max(1, len(vals) // 4)]
            mo = tuple(sorted(q[i] for q in c)[len(c) // 2] for i in range(3))
        mg = None
        if gris:
            gris.sort(key=lambda p: -sum(p))
            c = gris[: max(1, len(gris) // 4)]
            mg = tuple(sorted(q[i] for q in c)[len(c) // 2] for i in range(3))
        print(f"  {k:8s} dore x{bo} med={mo} (n={len(ors)})  |  gris med={mg} (n={len(gris)})")
    print()

    print("== 6. POUCE D'ASCENSEUR : bbox, couleur, et absence en reference ==")
    for k in ("CAP2400", "CAP2400b", "CAP1920", "CAP1920b"):
        im = ims[k]
        px = im.load()
        ys = [y for y in range(500, im.height - 100) if max(px[1022, y]) > 60]
        print(f"  {k:9s} x=1022 pouce y-runs={runs(ys, 3)}  couleur="
              f"{med(im, 1021, (runs(ys,3)[0][0]+runs(ys,3)[0][1])//2 - 20, 1025, (runs(ys,3)[0][0]+runs(ys,3)[0][1])//2 + 20) if ys else None}")
    px = ims["REF125"].load()
    ys = [y for y in range(500, 2000) if max(px[1022, y]) > 60]
    print(f"  REF125    x=1022 -> {runs(ys,3)}  (attendu : vide — la maquette ne deborde pas)")
    print("  CONTROLE NEGATIF pouce vs fond conteneur CAP2400 :",
          med(ims["CAP2400"], 1021, 980, 1025, 1020), "vs", med(ims["CAP2400"], 1010, 1400, 1018, 1440))
    print()

    print("== 7. FERMETURE DE LA CARTE la ou la puce ANGLE manque ==")
    # REF : puce ANGLE — bords de la pastille (bleu clair) sous le quartier
    im = ims["REF125"]
    px = im.load()
    ys = [y for y in range(1090, 1185) if px[130, y][2] > 45 and px[130, y][2] - px[130, y][0] > 4]
    print(f"  REF125 pastille ANGLE : bords_h a x=130 -> {runs(ys)}")
    print("  REF125  carte 854..1187 | nom 886..906 | quartier 1066..1085")
    print("  CAP2400 carte 924..1192 | nom 961..982 | quartier 1138..1152")
    print("  REF  pad haut (bord->nom) =", 886 - 856, " pad bas (quartier->bord) =", 1185 - 1085)
    print("  CAP  pad haut (bord->nom) =", 961 - 926, " pad bas (quartier->bord) =", 1190 - 1152)
    print()

    print("== 8. DEBORDEMENT : ou la derniere carte est-elle coupee ? ==")
    for k, xb in (("CAP2400", 90), ("CAP1920", 90)):
        im = ims[k]
        px = im.load()
        y0, y1 = (870, 1960) if k == "CAP2400" else (780, 1470)
        ys = [y for y in range(y0, y1) if px[xb, y][2] > 45 and px[xb, y][2] - px[xb, y][0] > 4]
        print(f"  {k:8s} bords de cartes a x={xb} -> {runs(ys)}")
    print("  (conteneur : CAP2400 896..1931 ; CAP1920 795..1451)")
    print()

    print("== 9. 1920 : CTA, note, cerne bas, et le dock ==")
    im = ims["CAP1920"]
    print("  cerne bas 1650..1653 ; CTA 1484..1576 ; hauteur image 1920")
    print("  note de bas bbox =", bbox_encre(im, 100, 1580, 990, 1648, 80))
    print("  bande sous le cerne (y 1660..1700) mediane =", med(im, 100, 1660, 980, 1700))
    print()

    print("== 10. 'LA SEMAINE PASSEE' : bbox reelle des fenetres de 04 ==")
    print("  REF170   bbox =", bbox_encre(ims["REF170"], 650, 1470, 1000, 1515, 90))
    print("  CAP2400b bbox =", bbox_encre(ims["CAP2400b"], 650, 965, 1000, 1010, 90))


if __name__ == "__main__":
    main()
