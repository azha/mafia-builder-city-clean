#!/usr/bin/env python3
# 09 - Les 4 rangees "ce qu'il a absorbe" : boite, lignes de texte (hauteur d'encre), pastille.
# Boites relevees par 07 (coupe x=990, coordonnees panneau) :
#   REF  r1 548-649  r2 663-764  r3 779-879  r4 894-995   (h=102)
#   JEU  r1 521-614  r2 628-721  r3 735-828  r4 843-935   (h=94)
# Repere (01) : REF y0=452 dx=0 ; JEU-2400 y0=731 dx=-3.
# Controle positif : les 4 rangees doivent rendre 2 lignes de texte chacune des deux cotes.
# Controle negatif : la bande entre deux rangees (gouttiere de 14 px) doit etre vide.
from PIL import Image

R = "/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel"
CAS = [
    ("REF-nominal", f"{R}/reputation/reference-1080x2102.png", 452, 0,
     [(548, 649), (663, 764), (779, 879), (894, 995)]),
    ("JEU-2400", f"{R}/passe-complete-2026-12-22/002-screen-b3-reputation-1080x2400.png", 731, -3,
     [(521, 614), (628, 721), (735, 828), (843, 935)]),
]


def lum(p):
    return (p[0] * 299 + p[1] * 587 + p[2] * 114) // 1000


for nom, chemin, y0, dx, boites in CAS:
    im = Image.open(chemin).convert("RGB")
    px = im.load()
    print(f"=== {nom} taille={im.size}")
    for i, (a, b) in enumerate(boites, 1):
        # lignes de texte a droite de la pastille
        xa, xb = 615 + dx, 1000 + dx
        bandes, cur = [], None
        for y in range(y0 + a + 4, y0 + b - 3):
            xs = [x for x in range(xa, xb) if lum(px[x, y]) > 70]
            if xs:
                cur = [y - y0, y - y0, min(xs), max(xs)] if cur is None else \
                      [cur[0], y - y0, min(cur[2], min(xs)), max(cur[3], max(xs))]
            else:
                if cur:
                    bandes.append(tuple(cur))
                cur = None
        if cur:
            bandes.append(tuple(cur))
        print(f"  rangee {i} boite y_panneau[{a},{b}] h={b-a+1} : {len(bandes)} ligne(s)")
        for y1, y2, x1, x2 in bandes:
            # couleur dominante de la ligne
            pts = [px[x, y] for y in range(y0 + y1, y0 + y2 + 1) for x in range(x1, x2 + 1)
                   if lum(px[x, y]) > 90]
            if pts:
                cr = sorted(p[0] for p in pts)[len(pts) * 3 // 4]
                cg = sorted(p[1] for p in pts)[len(pts) * 3 // 4]
                cb = sorted(p[2] for p in pts)[len(pts) * 3 // 4]
            else:
                cr = cg = cb = -1
            print(f"      y=[{y1},{y2}] h={y2-y1+1} x=[{x1-dx},{x2-dx}] larg={x2-x1+1} "
                  f"couleur=({cr},{cg},{cb})")
        # pastille : zone x 555..600, au tiers haut de la boite
        xa2, xb2 = 550 + dx, 612 + dx
        pts = [(x, y) for y in range(y0 + a, y0 + b) for x in range(xa2, xb2)
               if lum(px[x, y]) > 45]
        if pts:
            xs = [p[0] for p in pts]
            ys = [p[1] for p in pts]
            cx, cy = (min(xs) + max(xs)) // 2, (min(ys) + max(ys)) // 2
            print(f"      pastille bbox x=[{min(xs)-dx},{max(xs)-dx}] y=[{min(ys)-y0},{max(ys)-y0}] "
                  f"diam={max(xs)-min(xs)+1}x{max(ys)-min(ys)+1} centre={px[cx, cy]}")
        else:
            print("      pastille : ABSENTE au seuil lum>45")
    # controle negatif : gouttiere
    g = boites[0][1] + 5
    vide = sum(1 for x in range(615 + dx, 1000 + dx) if lum(px[x, y0 + g]) > 70)
    print(f"  controle negatif gouttiere y_panneau={g} : {vide} pixel(s) d'encre")
    print()
