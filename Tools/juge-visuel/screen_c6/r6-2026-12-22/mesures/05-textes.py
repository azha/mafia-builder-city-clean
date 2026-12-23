#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""05 — Textes : hauteur de CAPITALE (encre), couleur d'encre (cœur du glyphe)
et contraste encre/fond (WCAG) pour les textes principaux.

Méthode couleur : les glyphes sont fins ; on ne peut pas s'éloigner de 3 px du
bord. On prend donc le CŒUR : la médiane des pixels du 90e centile de
luminance dans la boîte (texte clair sur fond sombre). Le fond est la médiane
d'une fenêtre d'aplat voisine, prise à ≥ 6 px de toute encre.

Contrôle POSITIF : dans la RÉFÉRENCE, l'encre du titre doit tomber sur
#f2c96b (.enseigne b) et celle des compteurs sur #7fd4d9 (.fen b).
Contrôle NÉGATIF : l'or du titre (#f2c96b) et le gris du sous-titre (#b9ad92)
doivent être séparés par l'instrument.
"""
from PIL import Image
import os

D = os.path.dirname(os.path.abspath(__file__))
R = os.path.dirname(D)
STEM = '_ca8b5a874_b64537793ca928205ab61b50e3226110b6f21e243_'
P = {
    'REF': os.path.join(R, 'reference-1080x2102.png'),
    'J03': os.path.join(R, 'captures', 'J03_HorizonPied' + STEM + '1080x2400.png'),
    'J05': os.path.join(R, 'captures', 'J05_HorizonVide' + STEM + '1080x2400.png'),
}
CY = {'REF': 460, 'J03': 529, 'J05': 529}


def lin(c):
    c = c / 255.0
    return c / 12.92 if c <= 0.04045 else ((c + 0.055) / 1.055) ** 2.4


def Y(rgb):
    return 0.2126 * lin(rgb[0]) + 0.7152 * lin(rgb[1]) + 0.0722 * lin(rgb[2])


def contraste(a, b):
    ya, yb = Y(a), Y(b)
    if ya < yb:
        ya, yb = yb, ya
    return (ya + 0.05) / (yb + 0.05)


def coeur(px, box, pct=0.90):
    """médiane RGB des pixels du centile sup. de luminance dans la boîte."""
    x0, y0, x1, y1 = box
    pts = [px[x, y] for y in range(y0, y1 + 1) for x in range(x0, x1 + 1)]
    pts.sort(key=lambda p: 0.2126 * p[0] + 0.7152 * p[1] + 0.0722 * p[2])
    top = pts[int(len(pts) * pct):]
    if not top:
        top = pts[-1:]
    n = len(top) // 2
    return (sorted(p[0] for p in top)[n], sorted(p[1] for p in top)[n], sorted(p[2] for p in top)[n])


def fond(px, cx, cy, rw=12, rh=4):
    vals = [px[x, y] for y in range(cy - rh, cy + rh + 1) for x in range(cx - rw, cx + rw + 1)]
    n = len(vals) // 2
    return (sorted(v[0] for v in vals)[n], sorted(v[1] for v in vals)[n], sorted(v[2] for v in vals)[n])


def encre_rows(px, box, bg, seuil):
    """lignes de la boîte portant >=2 px d'encre « cœur » (écart > seuil au fond)."""
    x0, y0, x1, y1 = box
    ys = []
    for y in range(y0, y1 + 1):
        n = sum(1 for x in range(x0, x1 + 1)
                if max(abs(px[x, y][i] - bg[i]) for i in range(3)) > seuil)
        if n >= 2:
            ys.append(y)
    return (min(ys), max(ys)) if ys else None


HEX = lambda c: '#%02x%02x%02x' % c

# (image, libellé, boîte du glyphe/ligne, (cx,cy) d'un aplat de fond, token CSS)
CAS = [
    # --- hauteur de capitale sur une MAJUSCULE isolée ---
    ('REF', "titre « L » de L'horizon", (330, 490, 372, 580), (300, 500), '#f2c96b'),
    ('J03', "titre « L » de L'horizon", (338, 560, 380, 650), (300, 570), '#f2c96b'),
    ('J05', "titre « L » de L'horizon", (338, 560, 380, 650), (300, 570), '#f2c96b'),
    # --- sous-titre (capitales, accents exclus par la boîte) ---
    ('REF', 'sous-titre « CE QUI S\'OUVRE »', (205, 588, 500, 614), (150, 600), '#b9ad92'),
    ('J03', 'sous-titre « CE QUI S\'OUVRE »', (212, 656, 507, 682), (150, 668), '#b9ad92'),
    # --- compteur 1 : chiffres ---
    ('REF', 'compteur 1 chiffres « 02 »', (150, 695, 230, 750), (90, 700), '#7fd4d9'),
    ('J03', 'compteur 1 chiffres « 01 »', (150, 770, 230, 825), (90, 775), '#7fd4d9'),
    ('J05', 'compteur 1 chiffres « 00 »', (150, 770, 230, 825), (90, 775), '#7fd4d9'),
    # --- compteur 1 : dénominateur « /5 » vs « /1 » ---
    ('REF', 'compteur 1 « /5 »', (228, 700, 265, 750), (90, 700), '#8a979c'),
    ('J03', 'compteur 1 « /1 »', (222, 775, 258, 825), (90, 775), '#8a979c'),
    # --- libellé de compteur ---
    ('REF', 'libellé « À PORTÉE »', (140, 755, 270, 780), (90, 700), '#8a979c'),
    ('J03', 'libellé « À PORTÉE »', (140, 823, 270, 848), (90, 775), '#8a979c'),
    # --- titre de carte (serif) ---
    ('REF', 'carte : « L » de Le second', (118, 875, 152, 925), (118, 862), '#eae0c8'),
    ('J03', 'carte : « D » de Des consignes', (109, 944, 148, 994), (109, 935), '#eae0c8'),
    # --- étiquette de carte ---
    ('REF', 'étiquette carte 2 « VU »', (915, 876, 962, 902), (900, 865), '#8a979c'),
    ('J03', 'étiquette carte 1 « VU »', (933, 945, 980, 971), (900, 937), '#8a979c'),
    # --- condition ---
    ('REF', 'condition 1 (texte)', (145, 968, 590, 998), (118, 960), '#b9ad92'),
    ('J03', 'condition 1 (texte)', (130, 1033, 540, 1060), (109, 1026), '#b9ad92'),
    # --- puce de condition ---
    ('REF', 'puce « · » de condition', (122, 968, 140, 998), (118, 960), '#d9ab4e'),
    ('J03', 'puce « · » de condition', (106, 1033, 124, 1060), (109, 1026), '#d9ab4e'),
    # --- CTA ---
    ('REF', 'CTA « P » de PRENDRE', (326, 1930, 356, 1970), (200, 1945), '#f2c96b'),
    ('J03', 'CTA « L » de La prendre', (433, 1945, 462, 1985), (200, 1963), '#f2c96b'),
    # --- pied secondaire ---
    ('REF', 'note du pied (ligne)', (364, 2014, 716, 2042), (200, 2005), '#8a979c'),
    ('J03', 'second geste « Plus tard »', (456, 2046, 623, 2077), (250, 2035), '#8a979c'),
    # --- état vide ---
    ('J05', 'état vide, ligne 1', (317, 1300, 755, 1340), (200, 1200), '#7a838d'),
    ('J05', 'état vide, ligne 2', (317, 1348, 755, 1390), (200, 1200), '#7a838d'),
    # --- panneau pourquoi ---
    ('J05', 'surtitre « POURQUOI C\'EST VIDE »', (85, 1850, 404, 1876), (85, 1835), '#8a979c'),
    ('J03', 'panneau : « C » de Ce qui s\'ouvre', (85, 1725, 125, 1782), (85, 1712), '#eae0c8'),
    ('J05', 'panneau : « L » de Les cartes', (85, 1888, 128, 1944), (85, 1876), '#eae0c8'),
    ('J03', 'panneau, corps (ligne 1)', (90, 1788, 980, 1822), (85, 1712), '#b9ad92'),
    ('J05', 'panneau, corps (ligne 1)', (90, 2005, 980, 2042), (85, 1876), '#b9ad92'),
]

print('=' * 118)
print('05 — TEXTES : encre (cœur du glyphe), hauteur d\'encre, contraste')
print('=' * 118)
ims = {}
for k, p in P.items():
    im = Image.open(p).convert('RGB')
    print('OUVERT %-6s %-34s %s   cerne_y=%d' % (k, os.path.basename(p)[:34], im.size, CY[k]))
    ims[k] = (im, im.load())
print()
print('%-6s %-34s %-10s %-9s %-9s %6s %7s %7s' %
      ('img', 'texte', 'encre', 'token', 'fond', 'dmax', 'h_encre', 'contr.'))
print('-' * 118)
for k, lib, box, fxy, tok in CAS:
    im, px = ims[k]
    bg = fond(px, fxy[0], fxy[1])
    ink = coeur(px, box)
    t = tuple(int(tok[1 + 2 * i:3 + 2 * i], 16) for i in range(3))
    dmax = max(abs(ink[i] - t[i]) for i in range(3))
    er = encre_rows(px, box, bg, 40)
    h = (er[1] - er[0] + 1) if er else 0
    print('%-6s %-34s %-10s %-9s %-9s %6d %7d %7.2f  %s'
          % (k, lib, HEX(ink), tok, HEX(bg), dmax, h, contraste(ink, bg),
             'ÉGAL' if dmax <= 6 else 'ÉCART %d/255' % dmax))

print()
print('CONTRÔLE NÉGATIF — l\'instrument sépare-t-il l\'or du titre du gris du sous-titre ?')
im, px = ims['REF']
a = coeur(px, (330, 490, 372, 580)); b = coeur(px, (205, 588, 500, 614))
print('   titre=%s  sous-titre=%s  ecart max=%d  => %s'
      % (HEX(a), HEX(b), max(abs(a[i] - b[i]) for i in range(3)),
         'DISCRIMINE' if max(abs(a[i] - b[i]) for i in range(3)) > 6 else 'NE DISCRIMINE PAS'))
