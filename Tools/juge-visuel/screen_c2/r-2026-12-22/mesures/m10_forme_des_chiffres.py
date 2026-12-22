#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""m10 — (a) la FORME du « 0 » : modulation du trait (jambage vertical / arc horizontal).
        Une chasse plus étroite peut cacher une autre lettre. Si les rapports diffèrent,
        ce n'est ni de la chasse ni un arbitrage de police (le dossier donne DejaVu des
        deux côtés) : c'est une forme différente.
        (b) le halo des chiffres RE-MESURÉ sur la capture 1080x1920 (B1 n'y était que déduit).

Contrôle positif : les deux « 0 » ont des hauteurs d'encre égales (39 / 38 px, m3) — c'est
la même taille nominale, donc les épaisseurs se comparent.
Contrôle négatif : l'épaisseur mesurée doit être > 0 et < la moitié de la largeur du glyphe,
sinon le détecteur compte autre chose que le trait.
"""
from PIL import Image

REF = '/home/erutheone/.cache/claude-tmp/claude-1000/s/689928088923/scratchpad/cadres/c140.png'
P = '/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel/planches-client2-2026-12-22/'
SEUIL = 100  # mi-chemin entre le halo (≤ 35) et le plein de l'encre (185)


def runs(px, fixe, debut, fin, horizontal=True):
    out = []
    cur = 0
    for v in range(debut, fin):
        p = px[v, fixe] if horizontal else px[fixe, v]
        if sum(p) / 3 > SEUIL:
            cur += 1
        elif cur:
            out.append(cur)
            cur = 0
    if cur:
        out.append(cur)
    return out


for nom, chemin, (yh, yb, xg, xd) in [
        ('REF cadre140', REF, (701, 739, 170, 238)),
        ('CAP 2400', P + 'E10_Filire_1080x2400.png', (744, 781, 171, 235))]:
    im = Image.open(chemin).convert('RGB')
    px = im.load()
    print(f'== {nom} taille={im.size[0]}x{im.size[1]}  « 00 » x {xg}..{xd} y {yh}..{yb}')
    ymil = (yh + yb) // 2
    h = runs(px, ymil, xg - 4, xd + 4)
    print(f'   jambages (runs horizontaux à mi-hauteur y={ymil}) : {h}')
    # arc : colonne au centre du 1er zéro = milieu du 1er et du 2e jambage
    if len(h) >= 2:
        x0 = xg - 4
        c1 = x0 + h[0] // 2
        xc = c1 + (h[0] + h[1]) // 2 + 2
        v = runs(px, xc, yh - 4, yb + 4, horizontal=False)
        print(f'   arcs (runs verticaux au centre du 1er zéro, x={xc}) : {v}')
        if h and v:
            print(f'   modulation = jambage / arc = {h[0]} / {v[0]} = {h[0]/v[0]:.2f}')

print('\n-- (b) halo des chiffres sur la capture 1080x1920 (B1 re-mesuré, pas déduit) --')
im = Image.open(P + 'E10_Filire_1080x1920.png').convert('RGB')
px = im.load()
print(f'   taille={im.size[0]}x{im.size[1]}')
xg, xd, yh, yb = 171, 235, 644, 681
for d in (0, 4, 8, 12, 16, 24):
    if d == 0:
        m = max(sum(px[x, y]) / 3 for y in range(yh, yb) for x in range(xg, xd))
        print(f'   d=0 (sur le glyphe, contrôle négatif) L max = {round(m)}')
        continue
    vals = sorted(sum(px[x, y]) / 3 for x in (xd + d, xg - d) for y in range(yh + 6, yb - 6))
    print(f'   d={d:2d} px du glyphe : L (3e quartile) = {round(vals[int(len(vals)*0.75)])}')
