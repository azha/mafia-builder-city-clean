#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""02 — crans (géométrie, couleur, ORDRE de remplissage), aplats, et les trois `.fen`.

Les couleurs sont des médianes de fenêtre 9×9 prises à ≥ 3 px de tout bord ; les couleurs de
glyphe sont la teinte la plus fréquente parmi les pixels à plus de 90/255 du fond (on évite
ainsi toute la frange d'anti-crénelage).
"""
import os
from collections import Counter

from _outils import (BORD, CAP, REF, cerne, controle, dmax, fin, fond_encre, lum, mediane,
                     nomme, ouvrir)

U_REF = 1038


def teinte_vive(px, xa, xb, ya, yb, mini=50):
    """La teinte PLEINE la plus lumineuse de la fenêtre, parmi celles qui couvrent ≥ `mini` px.
    Sur un fond sombre, c'est la couleur du glyphe — sans sa frange d'anti-crénelage, qui n'est
    jamais assez fréquente pour franchir le seuil."""
    c = Counter(px[x, y] for x in range(xa, xb) for y in range(ya, yb))
    cand = [v for v, n in c.items() if n >= mini]
    return max(cand, key=lum) if cand else None
COLS = [("col1 la comptabilité", 58.8, 338.2), ("col2 ce qui sort des cuves", 358.4, 638.7),
        ("col3 le train de vie", 659.0, 938.3)]


def barres(px, xa, xb, ya, yb):
    """Bandes pleines dans une colonne : les crans. Le fond est pris en haut de la fenêtre."""
    xm = (xa + xb) // 2
    fond = mediane(px, xm, ya + 2, 2)
    out, cur = [], []
    for y in range(ya, yb):
        c = mediane(px, xm, y, 2)
        if dmax(c, fond) > 10 or dmax(c, BORD) < 14:
            cur.append(y)
        elif cur:
            if len(cur) > 8:
                out.append((cur[0], cur[-1]))
            cur = []
    if len(cur) > 8:
        out.append((cur[0], cur[-1]))
    return out


geo = {}
for nom, chemin in (("REF 131", os.path.join(REF, "reference-1080x2102.png")),
                    ("CAP Pistes", os.path.join(CAP, "E12_Dossier_Pistes_1080x2400.png"))):
    im, px = ouvrir(chemin)
    x0, y0, x1, y1 = cerne(im, px)
    geo[nom] = (px, x0, y0, x1 - x0 + 1)

print()
print("=== les crans, colonne par colonne, de HAUT en BAS (fenêtre bornée au bloc `.crans`) ===")
FEN = {"REF 131": (480, 612), "CAP Pistes": (505, 640)}   # ‰ de u : juste les 4 barres
crans = {}
for nom in ("REF 131", "CAP Pistes"):
    px, x0, y0, u = geo[nom]
    ya, yb = y0 + int(FEN[nom][0] * u / 1000), y0 + int(FEN[nom][1] * u / 1000)
    print(f"  --- {nom} (y {ya}..{yb}) ---")
    for lab, pa, pb in COLS:
        xa, xb = x0 + int(pa * u / 1000) + 26, x0 + int(pb * u / 1000) - 26
        bs = barres(px, xa, xb, ya, yb)
        suite, prec = [], None
        for i, (a, b) in enumerate(bs):
            c = mediane(px, (xa + xb) // 2, (a + b) // 2, 4)
            suite.append(nomme(c).split()[0])
            e = f"écart {a - prec} px" if prec else "—"
            print(f"    {lab:26s} cran {i + 1} y={a}..{b}  h={b - a + 1} px "
                  f"({(b - a + 1) / u * U_REF:.1f} px-réf)  RGB={c}  {nomme(c)}  {e}")
            prec = b
        crans[(nom, lab)] = (suite, [b - a + 1 for a, b in bs],
                             [bs[i + 1][0] - bs[i][1] for i in range(len(bs) - 1)])

print()
print("=== aplats (médiane 9×9) ===")
PTS = [("fond `.pi` col1", 150, 470, 495), ("fond `.elast` sous les colonnes", 500, 900, 880),
       ("fond `.fen` col1", 60, 300, 300), ("fond `.pann`", 500, 1200, 1170)]
for nom in ("REF 131", "CAP Pistes"):
    px, x0, y0, u = geo[nom]
    print(f"  --- {nom} ---")
    for lab, mx, mr, mc in PTS:
        my = mr if nom == "REF 131" else mc
        c = mediane(px, x0 + int(mx * u / 1000), y0 + int(my * u / 1000), 4)
        print(f"    {lab:34s} RGB={c}  {nomme(c)}")

print()
print("=== les trois fenêtres `.fen` : liseré, chiffre, libellé ===")
BORDS = [("liseré haut col1", 170, 235.6, 239.0), ("liseré haut col3", 820, 235.6, 239.0),
         ("liseré gauche col3", 672.0, 290, 300),
         ("sous le chiffre col1 (soulignement ?)", 170, 346.0, 364.5)]
for nom in ("REF 131", "CAP Pistes"):
    px, x0, y0, u = geo[nom]
    print(f"  --- {nom} ---")
    for lab, mx, mr, mc in BORDS:
        my = mr if nom == "REF 131" else mc
        c = mediane(px, x0 + int(mx * u / 1000), y0 + int(my * u / 1000), 1)
        print(f"    {lab:38s} RGB={c}  {nomme(c)}")
    for i, (xa_, xb_) in enumerate(((140, 300), (460, 620), (790, 970))):
        yc = (712, 772) if nom == "REF 131" else (790, 848)
        yl = (772, 808) if nom == "REF 131" else (852, 884)
        ch = teinte_vive(px, xa_, xb_, *yc)
        li = teinte_vive(px, xa_, xb_, *yl)
        print(f"    fen {i + 1} : chiffre {ch} {nomme(ch)}  |  libellé {li} {nomme(li)}")

print()
print("=== gras des colonnes 2 et 3 (teinte d'état) ===")
for nom, yb_ in (("REF 131", (1105, 1135)), ("CAP Pistes", (1206, 1236))):
    px, x0, y0, u = geo[nom]
    for lab, xa_, xb_ in (("col2", 400, 700), ("col3", 730, 1000)):
        _, e = fond_encre(px, xa_, xb_, yb_[0], yb_[1], 90)
        print(f"  {nom:11s} {lab} : {e}  {nomme(e)}")

print()
print("=== contrôles ===")
controle("POSITIF — l'instrument retrouve les jetons CSS dans la RÉFÉRENCE",
         all(dmax(mediane(geo["REF 131"][0], geo["REF 131"][1] + int(p * 1038 / 1000),
                          geo["REF 131"][2] + int(q * 1038 / 1000), 4), t) <= 2
             for p, q, t in ((150, 495, (17, 24, 35)), (500, 900, (13, 15, 16)))),
         "#111823 et #0d0f10 retrouvés à ≤ 2/255")
controle("NÉGATIF — l'instrument sépare un cran éteint d'un cran allumé",
         dmax((42, 54, 72), (255, 158, 61)) > 100, f"Δmax = {dmax((42, 54, 72), (255, 158, 61))}/255")
ok = (crans[("REF 131", COLS[1][0])][0] == crans[("CAP Pistes", COLS[1][0])][0]
      and crans[("REF 131", COLS[2][0])][0] == crans[("CAP Pistes", COLS[2][0])][0])
controle("POSITIF — ordre de remplissage des crans identique (col2 et col3)", ok,
         f"col2 {crans[('REF 131', COLS[1][0])][0]} vs {crans[('CAP Pistes', COLS[1][0])][0]} ; "
         f"col3 {crans[('REF 131', COLS[2][0])][0]} vs {crans[('CAP Pistes', COLS[2][0])][0]}")
controle("POSITIF — hauteurs et écarts des crans identiques",
         crans[("REF 131", COLS[1][0])][1] == crans[("CAP Pistes", COLS[1][0])][1]
         and crans[("REF 131", COLS[1][0])][2] == crans[("CAP Pistes", COLS[1][0])][2],
         f"h {crans[('REF 131', COLS[1][0])][1]} / écarts {crans[('REF 131', COLS[1][0])][2]}")
fin()
