#!/usr/bin/env python3
# 08 - Les textes : boite d'encre (donc hauteur de capitale reelle), couleur dominante de l'encre.
# Repere (01) : panneau REF y0=452 x0=21 ; JEU y0=731 (2400) / 251 (1920) x0=18 ; dx = -3.
# Toutes les zones sont donnees en coordonnees PANNEAU ; pour le jeu on applique dx=-3 en x.
# Couleur d'encre = mediane des pixels du quart le plus lumineux de la zone (evite la frange).
# Controle positif : le liseré or (176,141,62) releve en 06 doit ressortir identique sur le CTA.
# Controle negatif : une zone vide ("creux de la carte") doit rendre une bbox None.
from PIL import Image

R = "/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel"
CAS = [
    ("REF-nominal", f"{R}/reputation/reference-1080x2102.png", 452, 0),
    ("JEU-2400", f"{R}/passe-complete-2026-12-22/002-screen-b3-reputation-1080x2400.png", 731, -3),
    ("JEU-1920-t1s", f"{R}/passe-complete-2026-12-22/004-screen-b3-reputation-t1s-1080x1920.png", 251, -3),
]
# (nom, x0, x1, y0, y1) en coordonnees panneau (repere REF)
ZONES = [
    ("titre 'Le miroir'", 60, 1020, 40, 120),
    ("sous-titre", 60, 1020, 125, 200),
    ("legende portrait (LT. ...)", 90, 500, 430, 540),
    ("titre colonne droite", 530, 790, 430, 530),
    ("note 'ce qu'il a absorbe'", 795, 1010, 430, 540),
    ("rangee 1 - titre", 600, 1000, 560, 605),
    ("rangee 1 - sous-titre", 600, 1000, 605, 640),
    ("etat du lieutenant (vert)", 90, 500, 960, 1030),
    ("ligne 'lieutenant.name'", 90, 500, 1030, 1075),
    ("titre boite d'explication", 80, 1010, 1250, 1315),
    ("libelle du CTA", 60, 1020, 1520, 1570),
    ("CONTROLE- creux de la carte", 560, 1000, 1000, 1140),
]


def lum(p):
    return (p[0] * 299 + p[1] * 587 + p[2] * 114) // 1000


for nom, chemin, y0, dx in CAS:
    im = Image.open(chemin).convert("RGB")
    px = im.load()
    print(f"=== {nom} taille={im.size} panneau y0={y0} dx={dx}")
    for z, xa, xb, ya, yb in ZONES:
        pts = []
        for y in range(y0 + ya, y0 + yb):
            for x in range(xa + dx, xb + dx):
                p = px[x, y]
                pts.append((lum(p), x, y, p))
        if not pts:
            continue
        pts.sort()
        seuil = max(60, pts[-1][0] - (pts[-1][0] - pts[0][0]) // 2)
        clairs = [t for t in pts if t[0] >= seuil]
        if len(clairs) < 20:
            print(f"   {z:30s} : AUCUNE ENCRE (lum_max={pts[-1][0]})")
            continue
        xs = [t[1] for t in clairs]
        ys = [t[2] for t in clairs]
        # couleur : mediane par canal du quart le plus lumineux
        q = clairs[len(clairs) * 3 // 4:]
        cr = sorted(t[3][0] for t in q)[len(q) // 2]
        cg = sorted(t[3][1] for t in q)[len(q) // 2]
        cb = sorted(t[3][2] for t in q)[len(q) // 2]
        print(f"   {z:30s} : bbox x=[{min(xs)-dx},{max(xs)-dx}] y_panneau=[{min(ys)-y0},{max(ys)-y0}] "
              f"h={max(ys)-min(ys)+1} couleur=({cr},{cg},{cb}) n={len(clairs)}")
    print()
