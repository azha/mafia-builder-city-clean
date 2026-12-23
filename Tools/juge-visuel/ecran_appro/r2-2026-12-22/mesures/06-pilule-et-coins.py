#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""La PILULE « Rien ne bloque » et les COINS (carte de maillon, papier du bon, bouton).

Homologue strict : la carte « Rien ne bloque » du cadre 154 (5ᵉ maillon, Réserve Nock) et
la 1ʳᵉ carte de la capture (Clés-Minute Rook) — même état (vert, « Rien ne bloque »),
même rang dans sa liste ? NON : rang 5 côté maquette, rang 1 côté jeu — mais la maquette ne
donne qu'UNE carte verte, et les cartes n'ont pas d'état `.actif` qui dépende du rang
(les 5 cartes du cadre 154 ont le même fond mesuré, cf. 04-chaine.py).

Contrôle positif : le diamètre de la pastille (33 px maquette / 32 px jeu, cf. 04) et le
remplissage de la carte.
"""
import os, sys

ICI = os.path.dirname(os.path.abspath(__file__))
R = os.path.abspath(os.path.join(ICI, os.pardir, os.pardir, os.pardir)) + "/"   # …/Tools/juge-visuel/
from PIL import Image

def temoins():
    """Dossier des témoins rendus (cadre-154.png, cadre-159.png) : 1er argument, ou $TEMOINS.
    Les rendre avec, depuis une COPIE de la page (cf. mesures/00-provenance.md) :
        python3 Tools/rendre-tel.py <copie>/ecrans-brennar-6.html 154 <dir>/cadre-154.png 3.6"""
    d = sys.argv[1] if len(sys.argv) > 1 else os.environ.get("TEMOINS", "")
    if not d or not os.path.isdir(d):
        print("usage : " + os.path.basename(__file__) + " <dossier-des-temoins>   (ou TEMOINS=…)")
        sys.exit(2)
    return d.rstrip("/") + "/"


S = temoins()


CAS = (
    ("MAQUETTE cadre154 carte5", S + "cadre-154.png", 1292, 1413),
    ("CAPTURE 2400 carte1", R + "recapture-2026-12-22/E03_Chanedappro_1080x2400.png", 1420, 1541),
)


def vert(px):
    r, g, b = px
    return g > r + 12 and g > b + 8 and g > 90


def bbox_vert(im, y0, y1, x0=600, x1=1060):
    xs, ys = [], []
    for y in range(y0, y1):
        for x in range(x0, x1):
            if vert(im.getpixel((x, y))):
                xs.append(x); ys.append(y)
    return (min(xs), min(ys), max(xs), max(ys)) if xs else None


def epaisseur_bord(im, x0, x1, ymid):
    """épaisseur du trait vertical gauche de la pilule à la ligne ymid."""
    n = 0
    x = x0
    while x < x1 and vert(im.getpixel((x, ymid))):
        n += 1
        x += 1
    return n


def rayon(im, bb, test, cote=18):
    """rayon ~ : pour chaque ligne du haut, 1er x qui satisfait `test` ; le rayon est le
    nombre de lignes avant que ce x n'atteigne son minimum."""
    x0, y0, x1, y1 = bb
    prof = []
    for k in range(cote):
        xs = [x for x in range(x0 - 4, x0 + cote + 6) if test(im.getpixel((x, y0 + k)))]
        prof.append(xs[0] - x0 if xs else None)
    base = min(v for v in prof if v is not None)
    r = 0
    for k, v in enumerate(prof):
        if v is not None and v <= base:
            r = k
            break
    return r, prof


def med(im, x0, y0, x1, y1):
    px = list(im.crop((x0, y0, x1, y1)).getdata())
    return tuple(sorted(c[k] for c in px)[len(px) // 2] for k in range(3))


for nom, path, y0, y1 in CAS:
    im = Image.open(path).convert("RGB")
    print(f"=== {nom} : {path.split('/')[-1]} {im.size} ===")
    bb = bbox_vert(im, y0, y1)
    print(f"  pilule (bbox de l'encre verte) = {bb}  l={bb[2]-bb[0]+1} h={bb[3]-bb[1]+1}")
    ymid = (bb[1] + bb[3]) // 2
    print(f"  épaisseur du bord gauche (ligne {ymid}) = {epaisseur_bord(im, bb[0], bb[0]+12, ymid)} px")
    print(f"  couleur du bord (médiane 3x8 sur le trait gauche) = {med(im, bb[0], ymid-4, bb[0]+3, ymid+4)}")
    r, prof = rayon(im, bb, vert)
    print(f"  coin haut-gauche de la pilule : retrait par ligne = {prof[:12]}  => rayon ~{r} px")
    # texte de la pilule : encre verte à l'intérieur, hors du cadre
    ib = bbox_vert(im, bb[1] + 8, bb[3] - 7, bb[0] + 10, bb[2] - 9)
    if ib:
        print(f"  texte « Rien ne bloque » bbox = {ib}  l={ib[2]-ib[0]+1} h={ib[3]-ib[1]+1}")
        print(f"  encre du texte = {med(im, ib[0], ib[1], ib[2]+1, ib[3]+1)}")
        print(f"  padding gauche (bord->texte) = {ib[0]-bb[0]} px, droite = {bb[2]-ib[2]} px")
    # coin de la carte : la carte est plus claire que le fond
    fondL = im.convert("L").getpixel((20, y0 + 40))

    def clair(px):
        return (px[0] + px[1] + px[2]) / 3 > fondL + 6

    rc, profc = rayon(im, (52, y0, 1028, y1), clair, cote=20)
    print(f"  coin haut-gauche de la CARTE : retrait par ligne = {profc[:14]} => rayon ~{rc} px")
    print("    ⚠ mesure GROSSIÈRE : elle confond le bord et le remplissage. Le coin de la carte du")
    print("      jeu rend 0 ici alors que son BORD est bien arrondi — c'est son REMPLISSAGE qui est")
    print("      carré. 10-perforation-coins-contrastes.py sépare les deux ; c'est lui qui fait foi.")
    print()
