#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""04 — Textes : hauteur de capitale, chasse, retrait gauche, rythme titre/sous-titre.

Le sous-titre « On choisit une famille, on choisit qui y envoyer. On saura demain. » est
IDENTIQUE des deux côtés : c'est à la fois le contrôle POSITIF (même chaîne, même famille
DejaVu Sans ⇒ même largeur attendue) et l'étalon de chasse.

Contrôle NÉGATIF : la hauteur du sous-titre et celle du titre doivent différer nettement
(deux tailles de police) ; sinon l'instrument ne mesure pas des glyphes.
"""
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from outils import *

print("=== 04 — textes ===")


def bbox_encre(im, x0, x1, y0, y1, s):
    px = im.load()
    xa = ya = 10**9; xb = yb = -1; n = 0
    for y in range(y0, y1):
        for x in range(x0, x1):
            if sum(px[x, y]) / 3 > s:
                n += 1
                xa = min(xa, x); xb = max(xb, x); ya = min(ya, y); yb = max(yb, y)
    return (None if n == 0 else (xa, ya, xb, yb)), n


def premier_glyphe(im, x0, x1, y0, y1, s):
    """bbox du 1er glyphe (colonne vide après lui) — le 'L' de « Le … » : hauteur de capitale."""
    px = im.load()
    cols = [sum(1 for y in range(y0, y1) if sum(px[x, y]) / 3 > s) for x in range(x0, x1)]
    d = None; f = None
    for i, c in enumerate(cols):
        if c > 0 and d is None:
            d = i
        elif c == 0 and d is not None:
            f = i - 1; break
    if d is None:
        return None
    gx0, gx1 = x0 + d, x0 + (f if f is not None else len(cols) - 1)
    bb, _ = bbox_encre(im, gx0, gx1 + 1, y0, y1, s)
    return bb


CAS = [
    # nom, image, zone x, zone y, seuil
    ("RÉF titre « Le coup de ce soir »", REF, 40, 900, 470, 530, 70),
    ("CAP titre « Le prochain coup »", CAP24, 40, 900, 545, 597, 70),
    ("RÉF sous-titre (même chaîne)", REF, 40, 1000, 538, 572, 60),
    ("CAP sous-titre (même chaîne)", CAP24, 40, 1000, 596, 626, 60),
    ("RÉF label LES QUATRE FAMILLES", REF, 40, 1000, 870, 900, 60),
    ("CAP label LES QUATRE FAMILLES", CAP24, 40, 1000, 922, 956, 60),
    # Le nom et le sous-nom de carte SE TOUCHENT verticalement (bande continue de 65 px) :
    # une fenêtre en y les mélange. Ils sont inventoriés par 10-fiches.py, en bandes.
]

mem = {}
for nom, ch, x0, x1, y0, y1, s in CAS:
    im = ouvrir(ch)
    bb, n = bbox_encre(im, x0, x1, y0, y1, s)
    g = premier_glyphe(im, x0, x1, y0, y1, s)
    if bb is None:
        print(f"-- {nom}: AUCUNE encre"); continue
    print(f"-- {nom}")
    print(f"   bbox encre totale = {bb}   largeur={bb[2]-bb[0]+1} px  hauteur={bb[3]-bb[1]+1} px  n={n}")
    if g:
        print(f"   1er glyphe = {g}  hauteur de capitale = {g[3]-g[1]+1} px   retrait gauche x={g[0]}")
    mem[nom] = (bb, g)

print("\n-- contrôle positif : sous-titre, chaîne identique --")
a = mem["RÉF sous-titre (même chaîne)"][0]; b = mem["CAP sous-titre (même chaîne)"][0]
print(f"   réf largeur={a[2]-a[0]+1}  jeu largeur={b[2]-b[0]+1}  delta={(b[2]-b[0])-(a[2]-a[0])} px "
      f"({100*((b[2]-b[0]+1)/(a[2]-a[0]+1)-1):+.1f} %)")
print(f"   réf x0={a[0]}  jeu x0={b[0]}  delta retrait={b[0]-a[0]} px")

print("\n-- label de section : largeur ramenée à hauteur de capitale égale --")
lr, gr = mem["RÉF label LES QUATRE FAMILLES"]
lc, gc = mem["CAP label LES QUATRE FAMILLES"]
wr, hr = lr[2] - lr[0] + 1, gr[3] - gr[1] + 1
wc, hc = lc[2] - lc[0] + 1, gc[3] - gc[1] + 1
print(f"   réf : largeur={wr} px à hauteur de capitale {hr} px")
print(f"   jeu : largeur={wc} px à hauteur de capitale {hc} px  ({100.0*(hc/hr-1):+.0f} % de capitale)")
print(f"   jeu ramené à {hr} px de capitale : {wc*hr/hc:.0f} px contre {wr} px en réf "
      f"= {100.0*((wc*hr/hc)/wr-1):+.0f} %")
print("   (même chaîne, même famille : à capitale égale, une largeur plus COURTE = interlettrage plus serré)")

print("\n-- rythme titre → sous-titre (bas d'encre du titre → haut d'encre du sous-titre) --")
tr = mem["RÉF titre « Le coup de ce soir »"][0]; sr = mem["RÉF sous-titre (même chaîne)"][0]
tc = mem["CAP titre « Le prochain coup »"][0]; sc = mem["CAP sous-titre (même chaîne)"][0]
print(f"   réf : {sr[1]-tr[3]} px    jeu : {sc[1]-tc[3]} px    delta = {(sc[1]-tc[3])-(sr[1]-tr[3])} px")
