#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""m11 — (a) la source de la maquette déclare-t-elle des @keyframes pour CETTE famille ?
        (b) où est le dock dans la capture, par rapport au pied du panneau ?
        (c) la rangée de l'accent du É (artefact de découpage noté en §5).

Contrôle positif (a) : le fichier entier doit compter des @keyframes (292) — si le compte
global sortait à 0, c'est que je ne lis pas le bon fichier.
Contrôle positif (b) : la rangée du libellé du dock doit sortir encrée dans les deux
résolutions.
"""
import re
from PIL import Image

PAGE = '/home/erutheone/project/atelier3d-mafia/ecrans-brennar-6.html'
P = '/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel/planches-client2-2026-12-22/'


def lum(p):
    return sum(p) / 3


s = open(PAGE, encoding='utf-8').read()
print(f'== source {PAGE.split("/")[-1]} : {len(s)} octets')
print(f'   @keyframes dans TOUT le fichier (contrôle positif) : {len(re.findall(r"@keyframes", s))}')
i = [m.start() for m in re.finditer(r'\.bln6', s)]
deb = s.rfind('<style', 0, i[0])
fin = s.find('</style>', i[0])
blk = s[deb:fin]
print(f'   bloc <style> de la famille .bln6 (offsets {deb}..{fin}, {fin-deb} octets) : '
      f'@keyframes = {len(re.findall(r"@keyframes", blk))} ; '
      f'déclarations « animation: » = {len(re.findall(r"animation ?:", blk))}')
cad = [m.start() for m in re.finditer(r'<div class="cadre">', s)]
seg = s[cad[137]:cad[142]]
print(f'   markup des cadres 137-141 : @keyframes = {len(re.findall(r"@keyframes", seg))} ; '
      f'« animation: » = {len(re.findall(r"animation ?:", seg))}')

print('\n== dock et pied du panneau')
for f, ybord in [('E10_Filire_1080x2400.png', 2379), ('E10_Filire_1080x1920.png', 1899)]:
    im = Image.open(P + f).convert('RGB')
    px = im.load()
    w, h = im.size
    print(f'   {f} taille={w}x{h}  bord bas du panneau (m9) y={ybord}')
    enc = []
    for y in range(ybord - 330, h):
        n = sum(1 for x in range(0, w, 2) if lum(px[x, y]) > 60)
        if n > 20:
            if enc and y - enc[-1][1] <= 3:
                enc[-1][1] = y
            else:
                enc.append([y, y])
    print(f'      rangées encrées sous le geste : {[(a, b) for a, b in enc]} '
          f'⇒ le libellé du dock est AU-DESSUS du bord bas du panneau : '
          f'{all(b < ybord for a, b in enc)}')

print('\n== artefact de découpage du É (ÉTAPES), capture 1920')
im = Image.open(P + 'E10_Filire_1080x1920.png').convert('RGB')
px = im.load()
print(f'   taille={im.size[0]}x{im.size[1]}')
for y in range(690, 715):
    n = sum(1 for x in range(48, 358) if lum(px[x, y]) > 60)
    if n:
        print(f'      y {y} : {n} px d\'encre')
