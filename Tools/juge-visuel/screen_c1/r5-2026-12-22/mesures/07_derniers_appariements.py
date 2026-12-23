#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""07 — Derniers appariements : rembourrage BAS de carte sur un quartier a
jambage identique, etendue de la plaque de titre et du filet d'or, et le 1920
en % de la hauteur du panneau (seule unite comparable entre resolutions).

Controle positif : la largeur du panneau (REF 1038 / CAP 1044) et le centre
539,5 doivent ressortir ici comme en 01.
Controle negatif : les positions ABSOLUES en y du 1920 et du 2400 doivent
differer ; leurs % doivent se rapprocher.
"""
import os
from PIL import Image

ICI = os.path.dirname(os.path.abspath(__file__))
JV = os.path.abspath(os.path.join(ICI, "..", "..", ".."))
P = {
    "REF125": os.path.join(JV, "screen_c1", "reference-1080x2102.png"),
    "CAP2400": os.path.join(JV, "recapture-2026-12-23", "E01_Journal_1080x2400.png"),
    "CAP1920": os.path.join(JV, "recapture-2026-12-23", "E01_Journal_1080x1920.png"),
}


def bbox(im, x0, y0, x1, y1, seuil):
    px = im.load()
    pts = [(x, y) for y in range(y0, y1) for x in range(x0, x1) if max(px[x, y]) > seuil]
    if not pts:
        return None
    return (min(p[0] for p in pts), min(p[1] for p in pts),
            max(p[0] for p in pts), max(p[1] for p in pts))


def est_or(p):
    r, g, b = p
    return r > 120 and r - b > 45 and g > b


def runs(vals, tol=1):
    out = []
    for v in vals:
        if out and v - out[-1][1] <= tol:
            out[-1][1] = v
        else:
            out.append([v, v])
    return [tuple(s) for s in out]


def main():
    ims = {}
    for k, p in P.items():
        im = Image.open(p).convert("RGB")
        ims[k] = im
        print(f"OUVERT {k:9s} {os.path.basename(p):36s} {im.size}")
    print()

    print("== CONTROLE POSITIF : largeur et centre du panneau (cerne) ==")
    for k, y in (("REF125", 1265), ("CAP2400", 1327), ("CAP1920", 1037)):
        im = ims[k]
        px = im.load()
        xs = [x for x in list(range(0, 60)) + list(range(1020, 1080)) if est_or(px[x, y])]
        r = runs(xs, 2)
        print(f"  {k:8s} y={y} cerne x={r}  largeur={r[-1][1]-r[0][0]+1}  "
              f"centre={(r[0][0]+r[-1][1])/2}")
    print()

    print("== 1. REMBOURRAGE BAS DE CARTE sur un quartier a JAMBAGE ('p') ==")
    print("  REF125  carte1 quartier 'Depot-Est' ink =",
          bbox(ims["REF125"], 112, 1060, 400, 1090, 70), " bord bas carte = 1185")
    print("  CAP2400 carte2 quartier 'Place des Comptes' ink =",
          bbox(ims["CAP2400"], 112, 1470, 500, 1522, 70), " bord bas carte = 1523")
    print("  (REF : sous le quartier vient la pastille ANGLE 1106..1152, puis 1185)")
    print()

    print("== 2. PLAQUE DE TITRE : boite complete + filet d'or (etendue x) ==")
    for k, yh, yb, yf in (("REF125", 481, 646, 643), ("CAP2400", 551, 716, 713),
                          ("CAP1920", 450, 615, 611)):
        im = ims[k]
        px = im.load()
        xs = [x for x in range(20, 1060)
              if px[x, yh][2] > 45 and px[x, yh][2] - px[x, yh][0] > 4]
        r = runs(xs, 3)
        xo = runs([x for x in range(20, 1060) if est_or(px[x, yf])], 3)
        print(f"  {k:8s} bord haut y={yh} x={r[0][0]}..{r[-1][1]} (l={r[-1][1]-r[0][0]+1}) | "
              f"filet d'or y={yf} x={xo[0][0]}..{xo[-1][1]} (l={xo[-1][1]-xo[0][0]+1})")
    print()

    print("== 3. REPERES EN % DE LA HAUTEUR DU PANNEAU ==")
    #        cerne_h, plaque, filet, tuile_h, tuile_b, liste_h, liste_b, cta_h, cta_b, note, cerne_b
    reps = {
        "REF125":  (452, 481, 640, 679, 792, 825, 1867, 1902, 1995, 2018, 2077),
        "CAP2400": (522, 551, 710, 750, 863, 896, 1929, 1964, 2056, 2078, 2133),
        "CAP1920": (421, 450, 608, 648, 761, 795, 1449, 1484, 1576, 1598, 1653),
    }
    noms = ("cerne haut", "plaque haut", "filet d'or", "tuile haut", "tuile bas",
            "liste haut", "liste bas", "CTA haut", "CTA bas", "note", "cerne bas")
    for k, v in reps.items():
        h = v[-1] - v[0]
        print(f"  {k:8s} hauteur du panneau = {h} px")
        print("     " + "  ".join(f"{n}={100*(y-v[0])/h:.1f}%" for n, y in zip(noms, v)))
    print()
    print("  CONTROLE NEGATIF : y absolus differents (cerne haut 452 / 522 / 421) ;")
    print("  les % ci-dessus doivent se rapprocher pour l'en-tete et s'ecarter pour la liste")
    print("  (la liste est la seule zone elastique : c'est elle qui absorbe la hauteur).")
    print()

    print("== 4. EN-TETE EN PX (zone NON elastique) : haut du cerne comme origine ==")
    for k, v in reps.items():
        print(f"  {k:8s} " + "  ".join(f"{n}=+{y-v[0]}" for n, y in zip(noms[:5], v[:5])))
    print("== 5. PIED EN PX : bas du cerne comme origine ==")
    for k, v in reps.items():
        print(f"  {k:8s} " + "  ".join(f"{n}=-{v[-1]-y}" for n, y in zip(noms[5:], v[5:])))


if __name__ == "__main__":
    main()
