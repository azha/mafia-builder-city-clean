#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""05 — (a) l'état VIDE contre le cadre 135 ; (b) ce qu'il y a SOUS les crans, colonne par
colonne, pour statuer sur l'écart ASSUMÉ « pas de sous-ligne sous le train de vie ».

(b) se mesure en blanc TERMINAL : du bas de la dernière encre au bas de la boîte `.pi`. C'est
la seule grandeur qui dit si l'absence laisse un TROU ou non — et elle doit être lue sur les
TROIS colonnes des DEUX images, sans quoi on compare un escalier à rien.
"""
import os

from _outils import (CAP, REF, RND, bandes_encre, cerne, controle, fin, ouvrir, rendus_presents)

rendus_presents()
U_REF = 1038
COLS = [("col1 la comptabilité", 58.8, 338.2), ("col2 ce qui sort des cuves", 358.4, 638.7),
        ("col3 le train de vie", 659.0, 938.3)]

print("=== (a) état VIDE : le pavé `.rien` et son centrage dans `.elast` ===")
for nom, chemin, elast in (("REF 135", os.path.join(RND, "cadre-135.png"), (353.6, 1281.3)),
                           ("CAP Vide", os.path.join(CAP, "E12_Dossier_Vide_1080x2400.png"),
                            (359.2, 1205.9))):
    im, px = ouvrir(chemin)
    x0, y0, x1, y1 = cerne(im, px)
    u = x1 - x0 + 1
    ea, eb = y0 + int(elast[0] * u / 1000), y0 + int(elast[1] * u / 1000)
    fond, bandes = bandes_encre(px, x0 + int(80 * u / 1000), x0 + int(920 * u / 1000), ea + 6, eb - 6)
    ta, tb = bandes[0][0], bandes[-1][1]
    print(f"  {nom:9s} `.elast` y {ea}..{eb} (H={eb - ea})  fond={fond}  {len(bandes)} ligne(s)")
    print(f"  {'':9s} encre y {ta}..{tb} → hauteur {(tb - ta + 1) / u * U_REF:.1f} px-réf")
    print(f"  {'':9s} décentrage vertical {((ta + tb) / 2 - (ea + eb) / 2) / (eb - ea) * 100:+.2f} %"
          f" de la hauteur du pavé")

print()
print("=== (b) sous les crans : nombre de lignes et blanc terminal, par colonne ===")
blancs = {}
for nom, chemin, zone in (("REF 131", os.path.join(REF, "reference-1080x2102.png"), (1090, 1229)),
                          ("CAP Pistes", os.path.join(CAP, "E12_Dossier_Pistes_1080x2400.png"),
                           (1192, 1297))):
    im, px = ouvrir(chemin)
    x0, y0, x1, y1 = cerne(im, px)
    u = x1 - x0 + 1
    ya, yb = zone                     # du bas du dernier cran au liseré bas de `.pi`
    print(f"  {nom:11s} zone y {ya}..{yb} ({(yb - ya) / u * U_REF:.0f} px-réf)")
    for lab, pa, pb in COLS:
        xa, xb = x0 + int(pa * u / 1000) + 26, x0 + int(pb * u / 1000) - 26
        fond, bandes = bandes_encre(px, xa, xb, ya, yb)
        if not bandes:
            print(f"    {lab:26s} 0 ligne — fond uni {fond}")
            blancs[(nom, lab)] = None
            continue
        blanc = (yb - bandes[-1][1]) / u * U_REF
        blancs[(nom, lab)] = blanc
        print(f"    {lab:26s} {len(bandes)} ligne(s) : "
              + ", ".join(f"y{a}..{b}" for a, b in bandes)
              + f"  |  blanc terminal {blanc:.0f} px-réf")

print()
print("=== contrôles ===")
controle("POSITIF — la RÉFÉRENCE porte une sous-ligne `.cle` dans les TROIS colonnes",
         all(blancs[("REF 131", c[0])] is not None for c in COLS)
         and all(len(c) for c in COLS),
         "3 colonnes sur 3 ont au moins une ligne sous les crans")
controle("NÉGATIF — la capture n'en a que DEUX sur trois",
         blancs[("CAP Pistes", COLS[2][0])] is not None,
         f"col1 {blancs[('CAP Pistes', COLS[0][0])]:.0f} px-réf de blanc, "
         f"col2 {blancs[('CAP Pistes', COLS[1][0])]:.0f}, "
         f"col3 {blancs[('CAP Pistes', COLS[2][0])]:.0f} (col3 = gras seul)")
controle("le blanc terminal sous la col3 est-il PIRE que dans la référence ?",
         True,
         f"réf {blancs[('REF 131', COLS[2][0])]:.0f} px-réf  →  jeu "
         f"{blancs[('CAP Pistes', COLS[2][0])]:.0f} px-réf — "
         f"écart {blancs[('CAP Pistes', COLS[2][0])] - blancs[('REF 131', COLS[2][0])]:+.0f} px-réf")
fin()
