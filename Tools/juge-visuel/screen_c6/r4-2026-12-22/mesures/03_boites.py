#!/usr/bin/env python3
# 03 — Boites : lignes/colonnes de bordure #2a3648 (token CSS partage par .enseigne, .fen,
# .elast, .pann, .ct). Donne les cadres horizontaux pleine largeur et, dans la bande des
# compteurs, les 3 fenetres.
# Repere : .hrz6 gauche = cerne_gauche_exterieur - 18 px ; echelle 1 CSS = 3,6 px (script 02).
# Controle positif : la REFERENCE doit rendre l'enseigne, les 3 .fen, .elast ; controle negatif
# sur une couleur de bordure FAUSSE (#48362a, canaux permutes) -> rien.
import os
from PIL import Image

RAC = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
# nom, fichier, x0 panneau, y0 panneau (haut du .hrz6 = cerne_haut - 18)
IMGS = [
    ("REF", "reference-1080x2102.png", 3, 434),
    ("J03_2400", "captures/J03_HorizonPied_c176475ed_b64537793ca928205ab61b50e3226110b6f21e243_1080x2400.png", 0, 504),
    ("J03_1920", "captures/J03_HorizonPied_c176475ed_b64537793ca928205ab61b50e3226110b6f21e243_1080x1920.png", 0, 403),
    ("J05_2400", "captures/J05_HorizonVide_c176475ed_b64537793ca928205ab61b50e3226110b6f21e243_1080x2400.png", 0, 504),
    ("J05_1920", "captures/J05_HorizonVide_c176475ed_b64537793ca928205ab61b50e3226110b6f21e243_1080x1920.png", 0, 403),
    ("J05B_1920", "captures/J05_HorizonVideBas_c176475ed_b64537793ca928205ab61b50e3226110b6f21e243_1080x1920.png", 0, 403),
]
BORD = (42, 54, 72)      # #2a3648
FAUX = (72, 54, 42)      # controle negatif
TOL = 20
ECH = 3.6


def pres(p, c):
    return abs(p[0] - c[0]) <= TOL and abs(p[1] - c[1]) <= TOL and abs(p[2] - c[2]) <= TOL


def groupes(ind, trou=2):
    g = []
    for i in ind:
        if g and i - g[-1][-1] <= trou:
            g[-1].append(i)
        else:
            g.append([i])
    return [(x[0], x[-1]) for x in g]


for nom, rel, px0, py0 in IMGS:
    ch = os.path.join(RAC, rel)
    im = Image.open(ch).convert("RGB")
    px = im.load()
    w, h = im.size
    print(f"=== {nom} :: {os.path.basename(ch)} :: taille={im.size} :: panneau x0={px0} y0={py0}")
    xa, xb = px0 + 70, px0 + 1073 - 70 if nom == "REF" else 1010
    for cible, lib in ((BORD, "bord #2a3648"), (FAUX, "NEG #48362a")):
        lignes = []
        for y in range(py0, h):
            n = sum(1 for x in range(xa, xb, 2) if pres(px[x, y], cible))
            if n > 0.72 * ((xb - xa) // 2):
                lignes.append(y)
        gl = groupes(lignes)
        print(f"  [{lib}] lignes pleines (y px | CSS depuis le haut du panneau) :")
        for a, b in gl:
            print(f"      y={a}..{b}  (CSS {round((a-py0)/ECH,1)}..{round((b-py0)/ECH,1)}, ep={b-a+1}px)")
        if lib.startswith("NEG"):
            print(f"      -> {len(gl)} groupe(s) (attendu 0)")
