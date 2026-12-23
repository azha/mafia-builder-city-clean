#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Filets pointillés, perforation, bandeau rouge ASSUMÉ, et le ROUGE des valeurs.

usage : 03-bon-filets-rouge.py <cadre-48.png>

Le détecteur du 02 échantillonnait UNE colonne : il tombait dans un trou du pointillé.
Ici on compte l'encre sur TOUTE la largeur du papier — c'est ce qui discrimine.
CONTRÔLE POSITIF : le pas des filets (68 px en ref) ; CONTRÔLE NÉGATIF : une ligne vide
du papier (y de pleine marge) doit donner 0 pixel d'encre.
"""
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from commun import ouvrir, mediane_fenetre, CAP

ref = ouvrir(sys.argv[1])
cap = ouvrir(os.path.join(CAP, "E03_Chanedappro_1080x2400.png"))
OFF = 70
PAPIER = (239, 231, 214)


def encre_par_ligne(im, y0, y1, xg, xd, seuil=12):
    out = []
    for y in range(y0, y1):
        n = sum(1 for x in range(xg, xd) if PAPIER[0] - im.getpixel((x, y))[0] > seuil)
        out.append((y, n))
    return out


def groupes(lst, mini, maxi):
    """Lignes dont le compte d'encre est dans [mini,maxi] — un filet couvre presque toute la largeur."""
    ys = [y for y, n in lst if mini <= n <= maxi]
    grp, cur = [], []
    for y in ys:
        if cur and y - cur[-1] > 2:
            grp.append(cur); cur = []
        cur.append(y)
    if cur: grp.append(cur)
    return grp


print("\n=== filets pointillés : lignes couvrant > 300 px de la largeur du papier ===")
for nom, im, y0, y1 in (("ref48 ", ref, 700, 1000), ("cap2400", cap, 770, 1070)):
    lst = encre_par_ligne(im, y0, y1, 88, 992)
    g = groupes(lst, 300, 10 ** 9)
    ys = [x[0] for x in g]
    print(f"  {nom} filets y = {ys}  (n={len(g)})")
    if len(g) > 1:
        print(f"          pas : {[ys[i+1]-ys[i] for i in range(len(ys)-1)]}")
    if g:
        y = g[0][0] + 1
        xs = [x for x in range(60, 1020) if PAPIER[0] - im.getpixel((x, y))[0] > 12]
        seg, cur = [], []
        for x in xs:
            if cur and x - cur[-1] > 1:
                seg.append(cur); cur = []
            cur.append(x)
        if cur: seg.append(cur)
        print(f"          1er filet y={y} : x {xs[0]}..{xs[-1]} ; {len(seg)} tirets de {len(seg[0])} px, "
              f"période {seg[1][0]-seg[0][0] if len(seg)>1 else '-'} px ; couleur du tiret "
              f"{im.getpixel((seg[len(seg)//2][len(seg[0])//2+seg[len(seg)//2][0]-seg[len(seg)//2][0]], y)) if seg else '-'}"
              f" / médiane {mediane_fenetre(im, seg[len(seg)//2][0]+1, y, 0)}")

print("\n  CONTRÔLE NÉGATIF (ligne de pleine marge du papier, sans encre) :")
for nom, im, y in (("ref48 ", ref, 735), ("cap2400", cap, 805)):
    n = sum(1 for x in range(88, 992) if PAPIER[0] - im.getpixel((x, y))[0] > 12)
    print(f"    {nom} y={y} : {n} px d'encre (attendu 0)")

print("\n=== perforation basse : dents du bord inférieur ===")
for nom, im, y0, y1 in (("ref48 ", ref, 1195, 1232), ("cap2400", cap, 1096, 1133)):
    for y in range(y0, y1):
        xs = [x for x in range(40, 1040) if im.getpixel((x, y))[0] > 180]
        seg, cur = [], []
        for x in xs:
            if cur and x - cur[-1] > 1:
                seg.append(cur); cur = []
            cur.append(x)
        if cur: seg.append(cur)
        if len(seg) > 5:
            print(f"  {nom} y={y} : {len(seg)} dents, largeur dent={len(seg[1])}, "
                  f"période={seg[2][0]-seg[1][0]}, 1re à x={seg[0][0]}, dernière finit x={seg[-1][-1]}")
            break

print("\n=== bandeau rouge « Il y a une pénurie en ville » (ASSUMÉ absent en jeu) ===")
rouge_vif = lambda p: p[0] > 120 and p[0] - p[1] > 50 and p[0] - p[2] > 50
for nom, im, y0, y1 in (("ref48 ", ref, 1000, 1230), ("cap2400", cap, 1070, 1130)):
    pts = [(x, y) for y in range(y0, y1) for x in range(60, 1020) if rouge_vif(im.getpixel((x, y)))]
    if pts:
        xs = [p[0] for p in pts]; ys = [p[1] for p in pts]
        print(f"  {nom} bbox rouge = ({min(xs)},{min(ys)})-({max(xs)},{max(ys)}) "
              f"h={max(ys)-min(ys)+1} ; aplat={mediane_fenetre(im, 540, (min(ys)+max(ys))//2, 6)} ; n={len(pts)}")
    else:
        print(f"  {nom} aucun pixel de bandeau rouge dans y {y0}..{y1} (n=0)")

print("\n=== le ROUGE de la valeur « le prix monte » (même texte des deux côtés = bon témoin) ===")
for nom, im, b in (("ref48  ", ref, (760, 898, 1000, 942)), ("cap2400", cap, (760, 968, 1000, 1012))):
    px = [im.getpixel((x, y)) for x in range(b[0], b[2]) for y in range(b[1], b[3])]
    # cœur du glyphe : les pixels les plus éloignés du papier
    px.sort(key=lambda p: (PAPIER[0] - p[0]) + (PAPIER[1] - p[1]) + (PAPIER[2] - p[2]), reverse=True)
    coeur = px[:120]
    med = tuple(sorted(c[k] for c in coeur)[60] for k in range(3))
    print(f"  {nom} cœur du glyphe (médiane de 120 px) = {med}")

print("\n=== autres valeurs du bon : couleur (DONNÉE : la teinte dépend de l'état servi) ===")
cas = [
    ("ref48   'il n'y a plus rien · 11-50 L'", ref, (520, 830, 1000, 872)),
    ("cap2400 'il en reste peu · 1-10 L'    ", cap, (590, 900, 1000, 942)),
    ("ref48   'il vous fait attendre exprès'", ref, (510, 966, 1000, 1010)),
    ("cap2400 'il vous prend encore au sérieux'", cap, (440, 1036, 1000, 1078)),
]
for nom, im, b in cas:
    px = [im.getpixel((x, y)) for x in range(b[0], b[2]) for y in range(b[1], b[3])]
    px.sort(key=lambda p: (PAPIER[0] - p[0]) + (PAPIER[1] - p[1]) + (PAPIER[2] - p[2]), reverse=True)
    med = tuple(sorted(c[k] for c in px[:120])[60] for k in range(3))
    print(f"  {nom} = {med}")
