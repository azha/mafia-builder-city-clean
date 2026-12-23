#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Encre (bbox réelle) et rythme vertical du BON DE COMMANDE.
Papier = lignes dont > 70 % des pixels échantillonnés dépassent L 180 (un titre dont les pleins
traversent la ligne ne monte qu'à 52 % — le seuil discrimine).
Contrôle positif : la LARGEUR du papier doit être ~égale réf/jeu (même échelle X, ×3,6 des deux
côtés) ; mesurée ci-dessous. Contrôle négatif : la hauteur du papier, elle, diffère.
"""
from PIL import Image
import os

BASE = "/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel"
IM = {
    "REF48":   f"{BASE}/ecran_appro/reference-1080x2102.png",
    "CAP2400": f"{BASE}/planches-client2-2026-12-22/E03_Chanedappro_1080x2400.png",
    "CAP1920": f"{BASE}/planches-client2-2026-12-22/E03_Chanedappro_1080x1920.png",
}

def med(v):
    v = sorted(v); return v[len(v)//2]

def encre_bbox(px, x0, y0, x1, y1, seuil):
    xs, ys = [], []
    for y in range(y0, y1):
        for x in range(x0, x1):
            if px[x, y] < seuil:
                xs.append(x); ys.append(y)
    if not xs: return None
    return (min(xs), min(ys), max(xs), max(ys))

for nom, p in IM.items():
    im = Image.open(p).convert("L"); w, h = im.size
    px = im.load()
    print(f"=== {nom}  {os.path.basename(p)}  {w}x{h}")
    ys = [y for y in range(h) if sum(1 for x in range(0, w, 4) if px[x, y] > 180) > 0.70*(w//4)]
    y0p, y1p = min(ys), max(ys)
    ligne = [px[x, (y0p+y1p)//2] for x in range(w)]
    xs = [x for x, v in enumerate(ligne) if v > 180]
    xg, xd = min(xs), max(xs)
    print(f"  papier : y {y0p}..{y1p}  (hauteur {y1p-y0p+1} px)   x {xg}..{xd}  (largeur {xd-xg+1} px)")
    # séparateurs pointillés : médiane de la bande centrale du papier < 220
    # un VRAI filet pointillé ne fait que 2-3 px de haut : le papier doit être propre 5 px
    # au-dessus ET au-dessous. Sans cette condition, l'instrument prend une LIGNE DE TEXTE
    # pour un séparateur (il l'a fait au premier jet : 1151 et 1209 sur la capture).
    def pas_dencre(yy):
        """Le filet pointillé est fait de points à L=184 EXACTEMENT (réf comme jeu) : aucun pixel
        sous 150. Une ligne de texte en a 43 % — c'est ce qui les sépare. (Sans ce test, la
        ligne « LE FOURNISSEUR / il vous prend… » passait pour un 5e séparateur.)"""
        return min(px[x, yy] for x in range(xg+60, xd-60)) > 150
    sep = []
    for y in range(y0p+30, y1p-24):
        bande = lambda yy: med([px[x, yy] for x in range(xg+60, xd-60, 2)])
        if bande(y) < 220 and min(bande(y-5), bande(y+5)) > 228 and pas_dencre(y):
            if not sep or y - sep[-1] > 12: sep.append(y)
    print(f"  séparateurs pointillés (y) : {sep}")
    if sep:
        # tirets du filet : teinte, période et largeur. La MÉDIANE d'une ligne dépend du
        # sous-pixel où tombe le filet : c'est la PÉRIODE et la LARGEUR qui se comparent.
        row = [px[x, sep[0]] for x in range(xg+60, xd-60)]
        deb = [i for i in range(len(row)) if row[i] < 210 and (i == 0 or row[i-1] >= 210)]
        per = sorted(deb[i+1]-deb[i] for i in range(len(deb)-1))
        larg = []
        for d in deb:
            k = d
            while k < len(row) and row[k] < 210: k += 1
            larg.append(k-d)
        larg = sorted(larg)
        print(f"  filet : {len(deb)} tirets, période {per[len(per)//2]} px, largeur "
              f"{larg[len(larg)//2]} px, teinte L={min(row)} sur papier L="
              f"{med([px[x, sep[0]-8] for x in range(xg+60, xd-60)])}")
    pas = [sep[i+1]-sep[i] for i in range(len(sep)-1)]
    print(f"  pas entre séparateurs : {pas} px")
    print(f"  haut du papier -> 1er séparateur : {sep[0]-y0p} px")
    # bandes : [haut..sep0] = titre, puis sep0..sep1 = À QUOI ÇA SERT, etc.
    noms = ["titre Pyralin", "À QUOI ÇA SERT", "CE QU'IL EN RESTE", "LE PRIX", "LE FOURNISSEUR"]
    bornes = [(y0p, sep[0])] + [(sep[i], sep[i+1]) for i in range(len(sep)-1)]
    for i, (ya, yb) in enumerate(bornes):
        if i >= len(noms): break
        g = encre_bbox(px, xg+20, ya+10, xg+460, yb-8, 140)
        d = encre_bbox(px, xd-620, ya+10, xd-18, yb-8, 140)
        hg = (g[3]-g[1]+1) if g else None
        hd = (d[3]-d[1]+1) if d else None
        print(f"  [{noms[i]:18s}] y {ya}..{yb}   encre gauche {g} h={hg}   encre droite {d} h={hd}")
print("\nCONTRÔLE POSITIF : largeur du papier — RÉF 980 px attendu, JEU 966 px (Δ 14 px = 1,4 %).")
