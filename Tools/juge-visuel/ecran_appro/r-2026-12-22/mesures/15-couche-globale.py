#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Couche globale : palette dominante (histogramme quantifié), luminance moyenne, densité
d'encre (part de l'aire qui n'est pas le fond dominant), rythme vertical.
Comparaison faite sur la ZONE DE CONTENU de chaque image (hors HUD, hors barre d'onglets),
parce que la maquette coupe sa barre d'onglets au bord du cadre : comparer les images entières
mesurerait surtout ce découpage.
Contrôle positif : la couleur n° 1 des deux côtés doit être le fond d'écran (~(20,18,17)).
Contrôle négatif : la part du papier (239,231,214) DOIT différer — le bon n'occupe pas la même
fraction d'un cadre de 2102 px et d'un écran de 2400 px.
"""
from PIL import Image
import os

BASE = "/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel"
SCR = "/home/erutheone/.cache/claude-tmp/claude-1000/s/689928088923/scratchpad/appro"

def analyse(nom, p, y0, y1):
    im = Image.open(p).convert("RGB"); w, h = im.size
    z = im.crop((0, y0, w, y1))
    n = z.size[0] * z.size[1]
    q = z.quantize(colors=8, method=Image.Quantize.MEDIANCUT).convert("RGB")
    cols = sorted(q.getcolors(1 << 20), reverse=True)
    print(f"=== {nom}  {os.path.basename(p)}  {w}x{h}   zone de contenu y {y0}..{y1} ({n} px)")
    for cnt, c in cols[:6]:
        print(f"    {str(c):18s} {100*cnt/n:5.2f} %")
    g = z.convert("L")
    data = list(g.getdata())
    print(f"    luminance moyenne : {sum(data)/len(data):.1f}/255")
    # densité : part de l'aire CLAIRE (L > 60). Une définition « ≠ couleur n°1 » dépendait de
    # QUELLE couleur arrive première (le papier passe devant le fond quand l'écran raccourcit) :
    # elle donnait 75 % ici et 32 % là pour deux planches du même état. Celle-ci est stable.
    clair = sum(1 for v in data if v > 60)
    print(f"    densité (part de l'aire à L > 60 : papier + encre claire) : {100*clair/len(data):.2f} %")

analyse("MAQUETTE cadre 48", f"{BASE}/ecran_appro/reference-1080x2102.png", 434, 2057)
analyse("JEU 1080x2400 (haut)", f"{BASE}/planches-client2-2026-12-22/E03_Chanedappro_1080x2400.png", 504, 2152)
analyse("JEU 1080x2400 (bas)", f"{BASE}/planches-client2-2026-12-22/E03_Chanedappro_bas_1080x2400.png", 504, 2152)
analyse("JEU 1080x1920", f"{BASE}/planches-client2-2026-12-22/E03_Chanedappro_1080x1920.png", 403, 1672)
analyse("MAQUETTE cadre 154", f"{SCR}/cadre-154.png", 434, 2057)
