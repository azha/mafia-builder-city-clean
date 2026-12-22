#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""06 — Homologues stricts restants + proprete du masque + contrastes.

1. 'CE MATIN' d'EN-TETE DE CARTE (meme conteneur, meme cran `fresh`) ref vs cap.
2. Le +5 px de rembourrage de carte est-il systematique (cartes 2 et 3) ?
3. Le masque de la liste coupe-t-il proprement (aucune encre sous le bord bas) ?
4. Centrage : sous-titre, CTA, note — meme artefact d'interlettrage que le titre ?
5. Contrastes WCAG des textes principaux, reference ET capture.

Controle positif : le contraste d'un texte contre SON PROPRE fond doit sortir
identique en ref et en capture la ou 04 a trouve encre et fond identiques.
Controle negatif : le quartier gris doit sortir NETTEMENT sous le titre creme.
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
}


def runs(vals, tol=1):
    out = []
    for v in vals:
        if out and v - out[-1][1] <= tol:
            out[-1][1] = v
        else:
            out.append([v, v])
    return [tuple(s) for s in out]


def bbox(im, x0, y0, x1, y1, seuil):
    px = im.load()
    pts = [(x, y) for y in range(y0, y1) for x in range(x0, x1) if max(px[x, y]) > seuil]
    if not pts:
        return None
    return (min(p[0] for p in pts), min(p[1] for p in pts),
            max(p[0] for p in pts), max(p[1] for p in pts))


def lum(c):
    def f(v):
        v /= 255.0
        return v / 12.92 if v <= 0.04045 else ((v + 0.055) / 1.055) ** 2.4
    return 0.2126 * f(c[0]) + 0.7152 * f(c[1]) + 0.0722 * f(c[2])


def contraste(a, b):
    la, lb = lum(a), lum(b)
    hi, lo = max(la, lb), min(la, lb)
    return round((hi + 0.05) / (lo + 0.05), 2)


def main():
    ims = {}
    for k, p in P.items():
        im = Image.open(p).convert("RGB")
        ims[k] = im
        print(f"OUVERT {k:9s} {os.path.basename(p):36s} {im.size}")
    print()

    print("== 1. 'CE MATIN' en-tete de CARTE (homologue strict : meme conteneur, cran fresh) ==")
    print("  REF125  bbox =", bbox(ims["REF125"], 800, 880, 1000, 912, 110))
    print("  CAP2400 bbox =", bbox(ims["CAP2400"], 800, 955, 1000, 988, 110))
    print("  (bord droit de la carte : REF ~997, CAP ~1001)")
    print("  rappel breve : REF 'CE MATIN' et CAP 'CE MATIN' — meme conteneur breve")
    print("  REF125  breve bbox =", bbox(ims["REF125"], 800, 1245, 1000, 1272, 110))
    print("  CAP2400b breve bbox =", bbox(ims["CAP2400b"], 800, 1828, 1010, 1856, 110))
    print()

    print("== 2. REMBOURRAGE DE CARTE : le +5 px est-il systematique ? ==")
    # cartes du CAP2400 : bords hauts 924, 1208, 1541, 1825 ; chercher le nom (dore) dessous
    for nom_img, bords in (("CAP2400", [(924, 926), (1208, 1210), (1541, 1543)]),
                           ("CAP2400b", None)):
        if bords is None:
            continue
        im = ims[nom_img]
        px = im.load()
        for (ha, hb) in bords:
            b = bbox(im, 112, hb + 4, 700, hb + 70, 110)
            print(f"  {nom_img} carte bord_bas={hb} -> nom dore bbox={b}  "
                  f"pad_haut={b[1] - hb - 1 if b else '?'}")
    im = ims["REF125"]
    b = bbox(im, 112, 857, 700, 925, 110)
    print(f"  REF125  carte bord_bas=856 -> nom dore bbox={b}  pad_haut={b[1]-857}")
    print()

    print("== 3. MASQUE DE LA LISTE : encre sous le bord bas du conteneur ? ==")
    for k, ybord, ycta in (("CAP2400", 1931, 1964), ("CAP1920", 1451, 1484)):
        im = ims[k]
        px = im.load()
        n = sum(1 for y in range(ybord + 1, ycta - 1) for x in range(60, 1020)
                if max(px[x, y]) > 45)
        print(f"  {k:8s} pixels > 45 entre le bord bas ({ybord}) et le CTA ({ycta}) : {n}")
    im = ims["REF125"]
    px = im.load()
    n = sum(1 for y in range(1870, 1901) for x in range(60, 1020) if max(px[x, y]) > 45)
    print(f"  REF125   meme bande (1870..1900) : {n}  (temoin)")
    print()

    print("== 4. CENTRAGE : artefact d'interlettrage (ink centre vs centre du panneau) ==")
    print("  panneau : REF centre 539.5 (21..1058) | CAP centre 539.5 (18..1061)")
    for nom, k, x0, y0, x1, y1, s in (
            ("titre",      "REF125", 150, 505, 940, 580, 110),
            ("titre",      "CAP2400", 150, 578, 940, 650, 110),
            ("sous-titre", "REF125", 150, 585, 940, 612, 110),
            ("sous-titre", "CAP2400", 150, 656, 940, 684, 110),
            ("CTA texte",  "REF125", 150, 1926, 940, 1962, 110),
            ("CTA texte",  "CAP2400", 150, 1988, 940, 2025, 110),
            ("note",       "REF125", 60, 2014, 1020, 2045, 80),
            ("note",       "CAP2400", 60, 2074, 1020, 2105, 80)):
        b = bbox(ims[k], x0, y0, x1, y1, s)
        print(f"  {nom:11s} [{k:8s}] bbox={b} largeur={b[2]-b[0]+1} centre={(b[0]+b[2])/2}")
    print()

    print("== 5. CONTRASTES WCAG (encre mesuree par 04 / fond mesure par 04-05) ==")
    cas = [
        ("titre or / fond de plaque",      (242, 201, 107), (13, 19, 28), (242, 201, 106), (13, 18, 28)),
        ("sous-titre / fond de plaque",    (185, 173, 146), (13, 19, 28), (185, 173, 146), (13, 18, 28)),
        ("chiffre cyan / fond de tuile",   (127, 212, 217), (14, 22, 30), (127, 212, 217), (18, 24, 32)),
        ("libelle / fond de tuile",        (138, 151, 156), (14, 22, 30), (138, 151, 156), (18, 24, 32)),
        ("nom du journal / fond de carte", (242, 201, 107), (17, 24, 35), (242, 201, 106), (13, 22, 34)),
        ("titre de carte / fond de carte", (234, 224, 200), (17, 24, 35), (234, 224, 200), (13, 22, 34)),
        ("quartier / fond de carte",       (122, 131, 141), (17, 24, 35), (122, 131, 141), (13, 22, 34)),
        ("CE MATIN / fond de carte",       (242, 201, 107), (17, 24, 35), (242, 201, 106), (13, 22, 34)),
        ("fading / fond de carte",         (185, 173, 146), (17, 24, 35), (185, 173, 146), (13, 22, 34)),
        ("CTA texte / fond du bouton",     (242, 201, 107), (22, 25, 27), (242, 201, 106), (22, 22, 28)),
        ("note grise / fond du panneau",   (138, 151, 156), (10, 11, 12), (138, 151, 156), (13, 13, 13)),
        ("note doree / fond du panneau",   (242, 201, 107), (10, 11, 12), (242, 201, 106), (13, 13, 13)),
    ]
    print(f"  {'cas':34s} {'REF':>7s} {'CAP':>7s}  delta")
    for nom, er, fr, ec, fc in cas:
        a, b = contraste(er, fr), contraste(ec, fc)
        print(f"  {nom:34s} {a:7.2f} {b:7.2f}  {b-a:+.2f}")
    print("  CONTROLE NEGATIF : titre creme vs quartier gris sur fond de carte ->",
          contraste((234, 224, 200), (17, 24, 35)), "vs", contraste((122, 131, 141), (17, 24, 35)))


if __name__ == "__main__":
    main()
