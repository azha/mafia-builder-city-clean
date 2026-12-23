#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Perforation du bon, COINS (bord ET remplissage, séparément), contrastes des textes.

Coins : on ne cherche pas « un rayon », on imprime pour chaque ligne du haut de la forme le
premier x du BORD (le trait, clair) et le premier x du REMPLISSAGE (l'aplat intérieur). Une
forme correctement arrondie a les deux qui reculent ensemble ; un remplissage carré sous un
bord arrondi laisse une épaule dans le coin — c'est ce que 06 avait pris pour « rayon 0 ».

Contraste : WCAG, sur des couleurs MESURÉES — l'encre est la médiane des 5 % de pixels les plus
clairs (sur fond sombre) ou les plus sombres (sur papier) d'une zone qui contient VRAIMENT du
texte, jamais une fenêtre choisie au hasard dans un aplat.
"""
import os, sys

ICI = os.path.dirname(os.path.abspath(__file__))
R = os.path.abspath(os.path.join(ICI, os.pardir, os.pardir, os.pardir)) + "/"   # …/Tools/juge-visuel/
from PIL import Image


def temoins():
    """Dossier des témoins rendus (cadre-154.png) : 1er argument, ou $TEMOINS (cf. 00-provenance.md)."""
    d = sys.argv[1] if len(sys.argv) > 1 else os.environ.get("TEMOINS", "")
    if not d or not os.path.isdir(d):
        print("usage : " + os.path.basename(__file__) + " <dossier-des-temoins>   (ou TEMOINS=…)")
        sys.exit(2)
    return d.rstrip("/") + "/"


S = temoins()
REF = Image.open(R + "ecran_appro/reference-1080x2102.png").convert("RGB")
MAQ = Image.open(S + "cadre-154.png").convert("RGB")
C24 = Image.open(R + "recapture-2026-12-22/E03_Chanedappro_1080x2400.png").convert("RGB")
print("images :", REF.size, MAQ.size, C24.size)


def med(im, x0, y0, x1, y1):
    px = list(im.crop((x0, y0, x1, y1)).getdata())
    return tuple(sorted(c[k] for c in px)[len(px) // 2] for k in range(3))


def encre_claire(im, x0, y0, x1, y1):
    px = list(im.crop((x0, y0, x1, y1)).getdata())
    px.sort(key=lambda c: -(c[0] + c[1] + c[2]))
    k = max(1, len(px) // 20)
    return tuple(sorted(c[i] for c in px[:k])[k // 2] for i in range(3))


def encre_sombre(im, x0, y0, x1, y1):
    px = list(im.crop((x0, y0, x1, y1)).getdata())
    px.sort(key=lambda c: c[0] + c[1] + c[2])
    k = max(1, len(px) // 20)
    return tuple(sorted(c[i] for c in px[:k])[k // 2] for i in range(3))


def lum(c):
    def f(u):
        u /= 255.0
        return u / 12.92 if u <= 0.04045 else ((u + 0.055) / 1.055) ** 2.4
    return 0.2126 * f(c[0]) + 0.7152 * f(c[1]) + 0.0722 * f(c[2])


def contraste(a, b):
    la, lb = lum(a), lum(b)
    return (max(la, lb) + 0.05) / (min(la, lb) + 0.05)


print()
print("=== PERFORATION BASSE DU PAPIER ===")
for nom, im, y0, y1, x0, x1 in (("REF cadre48", REF, 1205, 1232, 50, 1030),
                                ("CAPTURE 2400", C24, 1106, 1133, 51, 1029)):
    g = im.convert("L")
    lignes = [(y, sum(1 for x in range(x0, x1) if g.getpixel((x, y)) > 200)) for y in range(y0, y1)]
    dents = [y for y, n in lignes if 0 < n < (x1 - x0) * 0.9]
    ym = (dents[0] + dents[-1]) // 2
    row = [g.getpixel((x, ym)) > 200 for x in range(x0, x1)]
    deb = [i for i in range(1, len(row)) if row[i] and not row[i - 1]]
    per = [deb[i + 1] - deb[i] for i in range(len(deb) - 1)]
    print(f"  {nom:13s} : bande de dents y {dents[0]}..{dents[-1]} (h={len(dents)}), "
          f"{len(deb)} dents, période médiane {sorted(per)[len(per)//2]} px, "
          f"couverture {100*lignes[len(lignes)//2][1]//(x1-x0)} %")

print()
print("=== COINS : premier x du BORD puis du REMPLISSAGE, ligne par ligne ===")


def coin(im, nom, ytop, xref, fond_L, bord_L, interieur_L, n=14):
    g = im.convert("L")
    print(f"  {nom}")
    for k in range(n):
        y = ytop + k
        xb = next((x for x in range(xref - 6, xref + 40) if g.getpixel((x, y)) >= bord_L), None)
        xi = next((x for x in range(xref - 6, xref + 40) if g.getpixel((x, y)) >= interieur_L), None)
        print(f"     y0+{k:2d}  bord x={xb}   remplissage x={xi}   "
              f"(L du fond ici = {g.getpixel((xref - 4, y))})")


coin(REF, "papier du bon — RÉFÉRENCE (bord = papier, L>=190)", 643, 50, 22, 190, 190, 10)
coin(C24, "papier du bon — JEU", 713, 51, 22, 190, 190, 10)
coin(MAQ, "carte de maillon — MAQUETTE c154 (bord L>=45, remplissage L>=27)", 1290, 51, 20, 45, 27, 13)
coin(C24, "carte de maillon — JEU", 1418, 51, 20, 45, 27, 13)
coin(REF, "bouton EN COMMANDER — RÉFÉRENCE (bord doré L>=60)", 1935, 50, 25, 60, 45, 12)
coin(C24, "bouton EN COMMANDER — JEU", 1991, 51, 27, 60, 45, 12)

print()
print("=== CONTRASTES (encre mesurée dans une zone qui contient du texte / fond mesuré) ===")
PAP = (239, 231, 214)
CAS = [
    ("titre d'écran",            encre_claire(C24, 52, 549, 949, 595), med(C24, 60, 520, 200, 540)),
    ("sous-titre d'écran",       encre_claire(C24, 52, 615, 908, 637), med(C24, 60, 520, 200, 540)),
    ("« La chaîne » (plaque)",   encre_claire(C24, 99, 1209, 337, 1245), med(C24, 700, 1180, 900, 1200)),
    ("sous-titre de la plaque",  encre_claire(C24, 98, 1272, 844, 1297), med(C24, 700, 1180, 900, 1200)),
    ("LES MAILLONS",             encre_claire(C24, 52, 1371, 303, 1390), med(C24, 600, 1365, 800, 1385)),
    ("nom du maillon (serif)",   encre_claire(C24, 153, 1449, 680, 1478), med(C24, 300, 1425, 500, 1435)),
    ("pilule « Rien ne bloque »", encre_claire(C24, 748, 1470, 970, 1496), med(C24, 800, 1518, 900, 1528)),
    ("voix du lieutenant",       encre_claire(C24, 52, 1897, 975, 1929), med(C24, 300, 1870, 500, 1890)),
    ("geste EN COMMANDER",       encre_claire(C24, 90, 2020, 440, 2060), med(C24, 600, 2020, 700, 2040)),
    ("libellé du bon (sur papier)", encre_sombre(C24, 91, 841, 321, 859), PAP),
    ("valeur noire du bon",        encre_sombre(C24, 605, 909, 988, 931), PAP),
]
for nom, enc, fond in CAS:
    print(f"  {nom:30s} encre={str(enc):16s} fond={str(fond):16s} contraste={contraste(enc, fond):.2f}:1")
print("  seuils de doctrine : >= 3:1 (grands textes), >= 4,5:1 (petits textes)")
