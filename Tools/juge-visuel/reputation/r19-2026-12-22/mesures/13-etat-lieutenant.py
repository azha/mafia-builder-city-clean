#!/usr/bin/env python3
# 13 - "Il vous ecoute" (etat du lieutenant) et la ligne "lieutenant.name - non projete (L0.4)" :
# bandes d'encre exactes dans la plaque portrait, hauteur de capitale, largeur, couleur.
# Plaque portrait relevee en 07 : REF y_panneau 425..1081 ; JEU 427..1085 (x 80..505).
# Repere (01) : REF y0=452 dx=0 ; JEU-2400 y0=731 dx=-3.
# Controle positif : la legende du haut de plaque (LT. ...) doit sortir des deux cotes.
# Controle negatif : la bande y_panneau 900..960 (bas de l'avatar) n'est pas du texte -> on
# verifie seulement qu'elle n'est pas confondue avec une ligne de texte (hauteur > 40 px).
from PIL import Image

R = "/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel"
CAS = [
    ("REF-nominal", f"{R}/reputation/reference-1080x2102.png", 452, 0),
    ("REF-indetermine", f"{R}/reputation/reference-indetermine-1080x2102.png", 452, 0),
    ("JEU-2400", f"{R}/passe-complete-2026-12-22/002-screen-b3-reputation-1080x2400.png", 731, -3),
]


def lum(p):
    return (p[0] * 299 + p[1] * 587 + p[2] * 114) // 1000


for nom, chemin, y0, dx in CAS:
    im = Image.open(chemin).convert("RGB")
    px = im.load()
    print(f"=== {nom} taille={im.size}")
    xa, xb = 86 + dx, 500 + dx
    bandes, cur = [], None
    for y in range(y0 + 432, y0 + 1080):
        xs = [x for x in range(xa, xb) if lum(px[x, y]) > 60]
        if xs:
            cur = [y - y0, y - y0, min(xs), max(xs)] if cur is None else \
                  [cur[0], y - y0, min(cur[2], min(xs)), max(cur[3], max(xs))]
        else:
            if cur:
                bandes.append(tuple(cur))
            cur = None
    if cur:
        bandes.append(tuple(cur))
    for y1, y2, x1, x2 in bandes:
        pts = [px[x, y] for y in range(y0 + y1, y0 + y2 + 1) for x in range(x1, x2 + 1)
               if lum(px[x, y]) > 80]
        if pts:
            cr = sorted(p[0] for p in pts)[len(pts) * 3 // 4]
            cg = sorted(p[1] for p in pts)[len(pts) * 3 // 4]
            cb = sorted(p[2] for p in pts)[len(pts) * 3 // 4]
        else:
            cr = cg = cb = -1
        print(f"   bande y_panneau=[{y1},{y2}] h={y2-y1+1} x=[{x1-dx},{x2-dx}] "
              f"larg={x2-x1+1} couleur=({cr},{cg},{cb}) {'(avatar/graphique)' if y2-y1+1 > 60 else ''}")
    print()
