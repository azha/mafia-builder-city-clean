#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Juge visuel ⊥ — ecran (16) La Revue du jour — r2 2026-12-22
03 — la plaque de l'etat vide (« CE MATIN, AU VERGE D'OR ») : boite, bord,
lignes de texte, hauteurs de capitale, couleurs.

TEMOIN : v4-1.png, cadre VIDE de la MEME maquette (la reference qui fait autorite
est le cadre NOMINAL et ne porte pas cette plaque). v4-1 porte a 1080x2102.
CONTROLE POSITIF : hauteur de capitale du « V » de « Vos », attendue EGALE
                   (40 px des deux cotes) ; largeur de la plaque, attendue a
                   moins de 1,5 % de la largeur d'ecran.
CONTROLE NEGATIF : interligne, qu'on sait differente.
"""
from PIL import Image

from pathlib import Path

# Racine du depot deduite de l'emplacement du script : aucun chemin personnel
# n'est ecrit dans ce depot public.
RACINE = Path(__file__).resolve().parents[5]
D = str(RACINE / "Tools" / "juge-visuel" / "revue-du-jour") + "/"
P = str(RACINE / "Tools" / "juge-visuel" / "passe-complete-2026-12-22") + "/"




def lum(p):
    return 0.2126 * p[0] + 0.7152 * p[1] + 0.0722 * p[2]


def charge(f, scale=None):
    im = Image.open(f).convert("RGB")
    t = im.size
    if scale:
        im = im.resize(scale, Image.LANCZOS)
    print("   ouvert", f.split("/")[-1], t, "->", im.size)
    return im


def lignes(im, x0, x1, y0, y1, seuil, mini=3):
    px = im.load()
    out, cur = [], None
    for y in range(y0, y1):
        n = sum(1 for x in range(x0, x1) if lum(px[x, y]) > seuil)
        if n >= mini:
            cur = [y, y] if cur is None else [cur[0], y]
        else:
            if cur:
                out.append((cur[0], cur[1], cur[1] - cur[0] + 1))
            cur = None
    if cur:
        out.append((cur[0], cur[1], cur[1] - cur[0] + 1))
    return out


def bords(im, y):
    """pics de luminance sur les 80 px de chaque bord : le ou les traits du cadre."""
    px = im.load()
    g = [(x, round(lum(px[x, y]), 1)) for x in range(20, 70)]
    d = [(x, round(lum(px[x, y]), 1)) for x in range(1010, 1060)]
    pg = [t for t in g if t[1] > 35]
    pd = [t for t in d if t[1] > 35]
    return pg, pd


def p98(im, x0, y0, x1, y1):
    px = im.load()
    v = sorted((px[x, y] for y in range(y0, y1) for x in range(x0, x1)), key=lum)
    return v[int(len(v) * 0.98)]


def med(im, x0, y0, x1, y1):
    px = im.load()
    v = sorted((px[x, y] for y in range(y0, y1) for x in range(x0, x1)), key=lum)
    return v[len(v) // 2]


print("=== 03-plaque-vide ===")
V = charge(D + "v4-1.png", (1080, 2102))
C24 = charge(P + "034-revue-du-jour-comptoir-vide-1080x2400.png")
C19 = charge(P + "080-m6-la-revue-du-jour-1080x1920.png")

print("\n-- lignes de texte (x90-1000) --")
print("  v4-1   :", lignes(V, 90, 1000, 1240, 1570, 110))
print("  CAP2400:", lignes(C24, 90, 1000, 1820, 2140, 110))
print("  CAP1920:", lignes(C19, 90, 1000, 1300, 1650, 110))
print("  'V' de Vos (x92-118) : v4-1", lignes(V, 92, 118, 1290, 1390, 110, 1),
      " CAP2400", lignes(C24, 92, 118, 1870, 1970, 110, 1))

print("\n-- cadre de la plaque (rangee a mi-hauteur) --")
pg, pd = bords(V, 1400)
print("  v4-1    bord gauche", pg, "\n          bord droit ", pd)
pg, pd = bords(C24, 1980)
print("  CAP2400 bord gauche", pg, "\n          bord droit ", pd)

print("\n-- couleurs --")
print("  fond navy de la plaque : v4-1", med(V, 300, 1250, 700, 1280),
      " CAP2400", med(C24, 300, 1830, 700, 1860))
print("  or du corps (p98)      : v4-1", p98(V, 95, 1337, 900, 1380),
      " CAP2400", p98(C24, 95, 1908, 900, 1950))
print("  gris du label (p98)    : v4-1", p98(V, 95, 1285, 700, 1307),
      " CAP2400", p98(C24, 95, 1864, 700, 1887))

print("\n-- boite de la plaque : etendue verticale lue SUR le trait du cadre --")


def boite(im, xcol, seuil, y0, y1, lab):
    px = im.load()
    ys = [y for y in range(y0, y1) if lum(px[xcol, y]) > seuil]
    print(f"  {lab:9s} colonne x={xcol}, lum>{seuil} : y {ys[0]}-{ys[-1]}"
          f"  hauteur {ys[-1]-ys[0]+1} px")


def traits_horizontaux(im, y0, y1, seuil, lab):
    """rangees ou >= 500 des 700 colonnes x200-900 depassent `seuil` :
    les traits haut et bas du cadre de la plaque."""
    px = im.load()
    ys = [y for y in range(y0, y1)
          if sum(1 for x in range(200, 900) if lum(px[x, y]) > seuil) >= 500]
    print(f"  {lab:9s} traits horizontaux (lum>{seuil}) : {ys}")
    return ys


tv = traits_horizontaux(V, 1200, 1620, 38, "v4-1")
tc = traits_horizontaux(C24, 1750, 2200, 55, "CAP2400")
t9 = traits_horizontaux(C19, 1280, 1700, 55, "CAP1920")
boite(V, 41, 38, 1230, 1590, "v4-1")
boite(C24, 36, 60, 1700, 2200, "CAP2400")
boite(C19, 36, 60, 1200, 1700, "CAP1920")
print("  -> rayon d'arrondi approche = (debut du trait vertical) - (trait horizontal haut)")

print("\n-- position du bloc vide dans l'ecran --")
print("  v4-1    : plaque y1240-1565 ; suivie de la barre routine (1600-1755)"
      " et du CTA (1790-2055) — mesures du profil de rangees, script 04")
for lab, im, haut, bas in [("CAP2400", C24, 1820, 2130), ("CAP1920", C19, 1340, 1650)]:
    H = im.size[1]
    print(f"  {lab} : plaque y{haut}-{bas} ; marge basse jusqu'au bord {H - bas} px ;"
          f" rien dessous que la barre d'onglets")
