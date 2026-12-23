#!/usr/bin/env python3
# 11 - Defilement et bords : (a) contenu SOUS le panneau (la reference en a-t-elle ? la capture ?),
# (b) recherche d'une barre de defilement (colonne claire persistante pres d'un bord),
# (c) matiere du decor au-dessus du panneau.
# Repere (01) : panneau REF y=452..2078 ; JEU-2400 y=731..2357 ; JEU-1920 y=251..1877 ; haut 1627.
# Controle positif : la colonne du liseré or du panneau (x=20 REF / x=19 JEU) doit sortir comme
# "colonne claire persistante" - l'instrument sait donc en voir une.
# Controle negatif : une colonne de fond (x=5 au milieu du decor) ne doit pas sortir.
from PIL import Image

R = "/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel"
CAS = [
    ("REF-nominal", f"{R}/reputation/reference-1080x2102.png", 452, 2078),
    ("JEU-2400", f"{R}/passe-complete-2026-12-22/002-screen-b3-reputation-1080x2400.png", 731, 2357),
    ("JEU-1920", f"{R}/passe-complete-2026-12-22/002-screen-b3-reputation-1080x1920.png", 251, 1877),
]


def lum(p):
    return (p[0] * 299 + p[1] * 587 + p[2] * 114) // 1000


for nom, chemin, pty, pby in CAS:
    im = Image.open(chemin).convert("RGB")
    px = im.load()
    w, h = im.size
    print(f"=== {nom} taille={im.size} panneau y=[{pty},{pby}]")
    # (a) sous le panneau
    enc = tot = 0
    mx = 0
    for y in range(pby + 4, h):
        for x in range(0, w, 2):
            v = lum(px[x, y])
            mx = max(mx, v)
            tot += 1
            if v > 70:
                enc += 1
    print(f"  (a) sous le panneau y=[{pby+4},{h-1}] ({h-pby-4} lignes) : encre={enc}/{tot} "
          f"({100.0*enc/tot if tot else 0:.2f}%) lum_max={mx}")
    # (b) barre de defilement : colonnes dont > 60% des lignes DU PANNEAU sont plus claires que
    #     le fond du panneau (lum > 35), hors liserés connus
    nlig = pby - pty
    susp = []
    for x in range(0, w):
        c = sum(1 for y in range(pty + 10, pby - 10, 2) if lum(px[x, y]) > 35)
        if c > 0.60 * (nlig // 2):
            susp.append((x, c))
    print(f"  (b) colonnes claires persistantes dans le panneau : "
          f"{[x for x, c in susp]}")
    # (c) decor au-dessus du panneau
    enc = tot = 0
    mx = 0
    for y in range(max(0, pty - 260), pty - 6):
        for x in range(0, w, 2):
            v = lum(px[x, y])
            mx = max(mx, v)
            tot += 1
            if v > 70:
                enc += 1
    print(f"  (c) decor y=[{max(0,pty-260)},{pty-7}] : encre={enc}/{tot} "
          f"({100.0*enc/tot if tot else 0:.2f}%) lum_max={mx}")
    print()
