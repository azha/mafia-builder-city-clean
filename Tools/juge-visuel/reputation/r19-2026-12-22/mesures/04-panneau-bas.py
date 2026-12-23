#!/usr/bin/env python3
# 04 - Le panneau d'explication du bas (kicker + titre + corps) et le CTA.
# Repere (01) : panneau REF y0=452 ; JEU-2400 y0=731 ; JEU-1920 y0=251 ; hauteur 1627 partout.
# Region etudiee : y_panneau 1130..1620 (du haut du panneau d'explication au bas du CTA).
# Mesure : (a) liserés horizontaux = boites ; (b) bandes d'encre = lignes de texte, avec leur
# etendue en x ; (c) masse d'encre totale dans la boite d'explication.
# Controle positif : le CTA (une ligne de texte or) doit etre trouve dans les deux images.
# Controle negatif : la zone y_panneau 1100..1150 (gouttiere) doit etre vide des deux cotes.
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


for nom, chemin, y0, px0, px1 in CAS:
    im = Image.open(chemin).convert("RGB")
    px = im.load()
    print(f"=== {nom} taille={im.size} panneau y0={y0}")
    xa, xb = px0 + 20, px1 - 20
    ech = list(range(xa, xb, 2))
    n = len(ech)
    lignes = []
    for y in range(y0 + 1120, y0 + 1620):
        vals = [lum(px[x, y]) for x in ech]
        encre = sum(1 for v in vals if v > 55)
        xs = [x for x, v in zip(ech, vals) if v > 55]
        lignes.append((y - y0, encre, (xs[0], xs[-1]) if xs else None))
    # liserés : >=85% d'encre
    seuil = int(0.85 * n)
    runs, cur = [], None
    for yy, e, xr in lignes:
        if e >= seuil:
            cur = [yy, yy] if cur is None else [cur[0], yy]
        else:
            if cur:
                runs.append(tuple(cur))
            cur = None
    if cur:
        runs.append(tuple(cur))
    print(f"  liserés horizontaux (y_panneau) : {runs}")
    # bandes de texte
    bandes, cur = [], None
    for yy, e, xr in lignes:
        if 4 < e < seuil:
            if cur is None:
                cur = [yy, yy, xr[0], xr[1], e]
            else:
                cur = [cur[0], yy, min(cur[2], xr[0]), max(cur[3], xr[1]), max(cur[4], e)]
        else:
            if cur and cur[1] - cur[0] >= 3:
                bandes.append(tuple(cur))
            cur = None
    if cur and cur[1] - cur[0] >= 3:
        bandes.append(tuple(cur))
    print("  bandes de texte (y0,y1,x0,x1,pic d'encre) :")
    for b in bandes:
        print(f"      {b}  hauteur={b[1]-b[0]+1}")
    # masse d'encre entre les deux premiers liserés (= interieur de la boite d'explication)
    if len(runs) >= 2:
        a, b = runs[0][1] + 3, runs[1][0] - 3
        masse = 0
        for y in range(y0 + a, y0 + b):
            masse += sum(1 for x in ech if lum(px[x, y]) > 55)
        aire = (b - a) * n
        print(f"  interieur de la boite d'explication y_panneau[{a},{b}] : encre={masse} "
              f"soit {100.0*masse/aire:.2f}% de l'aire echantillonnee")
    print()
