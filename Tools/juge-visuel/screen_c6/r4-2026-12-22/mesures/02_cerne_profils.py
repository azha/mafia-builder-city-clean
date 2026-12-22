#!/usr/bin/env python3
# 02 — Profils d'or : lignes et colonnes ou l'or #b08d3e (token CSS .cerne / .enseigne border-bottom
# / .cta6 border) couvre une grande part de la largeur ou de la hauteur.
# Controle positif : la REFERENCE doit rendre 4 cotes du cerne (CSS inset:5px, border 1px).
# Controle negatif : seuil applique a un or FAUX (#3eb0b0) -> aucune ligne/colonne.
import os
from PIL import Image

RAC = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
IMGS = [
    ("REF", "reference-1080x2102.png"),
    ("J03_2400", "captures/J03_HorizonPied_c176475ed_b64537793ca928205ab61b50e3226110b6f21e243_1080x2400.png"),
    ("J03_1920", "captures/J03_HorizonPied_c176475ed_b64537793ca928205ab61b50e3226110b6f21e243_1080x1920.png"),
    ("J05_2400", "captures/J05_HorizonVide_c176475ed_b64537793ca928205ab61b50e3226110b6f21e243_1080x2400.png"),
    ("J05_1920", "captures/J05_HorizonVide_c176475ed_b64537793ca928205ab61b50e3226110b6f21e243_1080x1920.png"),
    ("J05B_1920", "captures/J05_HorizonVideBas_c176475ed_b64537793ca928205ab61b50e3226110b6f21e243_1080x1920.png"),
]
OR = (176, 141, 62)
FAUX = (62, 176, 176)
TOL = 34


def estor(p, c=OR):
    return abs(p[0] - c[0]) <= TOL and abs(p[1] - c[1]) <= TOL and abs(p[2] - c[2]) <= TOL


def groupes(indices, trou=3):
    g = []
    for i in indices:
        if g and i - g[-1][-1] <= trou:
            g[-1].append(i)
        else:
            g.append([i])
    return [(x[0], x[-1]) for x in g]


for nom, rel in IMGS:
    ch = os.path.join(RAC, rel)
    im = Image.open(ch).convert("RGB")
    px = im.load()
    w, h = im.size
    print(f"=== {nom} :: {os.path.basename(ch)} :: taille={im.size}")
    for cible, lib in ((OR, "or #b08d3e"), (FAUX, "NEG #3eb0b0")):
        lignes = []
        for y in range(h):
            n = sum(1 for x in range(0, w, 4) if estor(px[x, y], cible))
            if n > 180:   # >66% des 270 echantillons de la largeur
                lignes.append((y, n))
        colonnes = []
        for x in range(w):
            n = sum(1 for y in range(0, h, 4) if estor(px[x, y], cible))
            if n > h // 4 // 2:   # >50% de la hauteur echantillonnee
                colonnes.append((x, n))
        print(f"  [{lib}] lignes pleines (y,n) :", lignes)
        print(f"  [{lib}] colonnes pleines (x,n) :", colonnes)
        print(f"  [{lib}] groupes lignes :", groupes([y for y, _ in lignes]))
        print(f"  [{lib}] groupes colonnes :", groupes([x for x, _ in colonnes]))
