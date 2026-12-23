#!/usr/bin/env python3
# 03 - Les tuiles de compteurs : combien, ou, quelle largeur.
# Repere (01/02) : panneau REF y0=452 x0=21 ; JEU y0=731 (2400) / 251 (1920) x0=18.
# Bande des tuiles = y_panneau 240..370 (entre le filet or a 211-217 et la carte principale).
# Methode : pour chaque x, compter les lignes "claires" (liseré vertical de tuile) dans la bande.
# Controle positif : la bande choisie contient bien les chiffres cyan (on compte les pixels cyan).
# Controle negatif : hors bande (y_panneau 100) le meme detecteur ne doit trouver aucune tuile.
from PIL import Image

R = "/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel"
CAS = [
    ("REF-nominal", f"{R}/reputation/reference-1080x2102.png", 452, 21, 1058),
    ("REF-derive", f"{R}/reputation/reference-derive-1080x2102.png", 452, 21, 1058),
    ("JEU-2400", f"{R}/passe-complete-2026-12-22/002-screen-b3-reputation-1080x2400.png", 731, 18, 1061),
    ("JEU-1920", f"{R}/passe-complete-2026-12-22/002-screen-b3-reputation-1080x1920.png", 251, 18, 1061),
]


def lum(p):
    return (p[0] * 299 + p[1] * 587 + p[2] * 114) // 1000


def est_cyan(p):
    r, g, b = p
    return b > 120 and g > 120 and r < g - 40 and r < b - 40


for nom, chemin, y0, px0, px1 in CAS:
    im = Image.open(chemin).convert("RGB")
    px = im.load()
    print(f"=== {nom} taille={im.size} (panneau y0={y0})")
    ya, yb = y0 + 240, y0 + 370
    n = yb - ya
    # colonnes "liseré de tuile" : > 80% des lignes de la bande sont claires
    cols = []
    for x in range(px0, px1 + 1):
        c = sum(1 for y in range(ya, yb) if lum(px[x, y]) > 48)
        cols.append((x, c))
    bords = [x for x, c in cols if c >= int(0.80 * n)]
    # regroupe les bords en liserés
    groupes, cur = [], None
    for x in bords:
        if cur is None or x > cur[1] + 3:
            if cur:
                groupes.append(cur)
            cur = [x, x]
        else:
            cur[1] = x
    if cur:
        groupes.append(cur)
    print(f"  liserés verticaux dans la bande des tuiles (x) : {groupes}")
    # boites = paires consecutives
    boites = []
    for i in range(0, len(groupes) - 1):
        g1, g2 = groupes[i], groupes[i + 1]
        larg = g2[1] - g1[0] + 1
        if larg > 120:
            boites.append((g1[0], g2[1], larg))
    print(f"  boites candidates (x0, x1, largeur) : {boites}")
    cyan = sum(1 for y in range(ya, yb) for x in range(px0, px1, 2) if est_cyan(px[x, y]))
    print(f"  controle positif - pixels cyan dans la bande (echant. 1/2 en x) : {cyan}")
    # controle negatif : meme detecteur sur une bande vide (y_panneau 1050..1120, creux de la carte)
    ya2, yb2 = y0 + 1050, y0 + 1120
    n2 = yb2 - ya2
    cols2 = [sum(1 for y in range(ya2, yb2) if lum(px[x, y]) > 48) for x in range(px0, px1 + 1)]
    b2 = sum(1 for c in cols2 if c >= int(0.80 * n2))
    print(f"  controle negatif - colonnes 'liseré' dans une bande sans tuile : {b2}")
    print()
