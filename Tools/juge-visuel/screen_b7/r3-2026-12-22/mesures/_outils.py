#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Outils communs aux mesures du juge visuel ⊥ — ㊴ screen_b7 r3.

Aucun chemin absolu : la racine `Tools/juge-visuel` est déduite de l'emplacement de ce fichier.
Les rendus de cadres de l'atelier (cadres 133 et 135, non livrés en PNG) vont dans un dossier
temporaire, jamais dans le dépôt : `JUGE_RENDUS` s'il est posé, sinon `<tmp>/juge-b7-rendus`.
"""
import os
import sys
import tempfile
from collections import Counter

from PIL import Image

ICI = os.path.dirname(os.path.abspath(__file__))
RACINE = os.path.abspath(os.path.join(ICI, "..", "..", ".."))        # Tools/juge-visuel
REF = os.path.join(RACINE, "screen_b7")
CAP = os.path.join(RACINE, "recapture-2026-12-23")
RND = os.environ.get("JUGE_RENDUS", os.path.join(tempfile.gettempdir(), "juge-b7-rendus"))

OR = (176, 141, 62)        # #b08d3e — liseré `.cerne`
BORD = (42, 54, 72)        # #2a3648 — liseré des boîtes
JETONS = {
    "#2a3648 cran éteint": (42, 54, 72), "#f2c96b or": (242, 201, 107),
    "#ff9e3d orange": (255, 158, 61), "#7db36a vert": (125, 179, 106),
    "#ff5a4d rouge": (255, 90, 77), "#111823 fond pi/pann": (17, 24, 35),
    "#0d0f10 fond elast": (13, 15, 16), "#0a0e16 fond fen": (10, 14, 22),
    "#b08d3e liseré": (176, 141, 62), "#7fd4d9 cyan": (127, 212, 217),
    "#8a979c gris clair": (138, 151, 156), "#7a838d gris sombre": (122, 131, 141),
    "#eae0c8 ivoire": (234, 224, 200),
}

_VERDICTS = []


def controle(nom, ok, detail):
    """Un contrôle imprimé PASS/FAIL. Le script sort en 1 si l'un d'eux échoue."""
    _VERDICTS.append(ok)
    print(f"  [{'PASS' if ok else 'FAIL'}] {nom} : {detail}")


def fin():
    if not all(_VERDICTS):
        print("⛔ un contrôle a échoué — la mesure de ce script n'est pas recevable")
        sys.exit(1)
    print(f"  ({len(_VERDICTS)} contrôle(s), tous PASS)")


def ouvrir(chemin):
    im = Image.open(chemin).convert("RGB")
    print(f"  ouvert {os.path.basename(chemin):42s} {im.size[0]}x{im.size[1]}")
    return im, im.load()


def est_or(p, tol=40):
    r, g, b = p
    return abs(r - 176) <= tol and abs(g - 141) <= tol and abs(b - 62) <= tol and r > g > b


def est_bord(p, tol=26):
    r, g, b = p
    return all(abs(p[i] - BORD[i]) <= tol for i in range(3))


def cerne(im, px):
    """Rect EXTÉRIEUR du liseré d'or `.cerne` — le repère unique de toutes les mesures.
    Colonnes d'or longues d'abord (robuste : le filet d'or de l'enseigne est court)."""
    w, h = im.size
    seuil_y = int(h * 0.18)
    n_min = (h - seuil_y) * 0.30 / 3
    cols = [x for x in range(w)
            if sum(1 for y in range(seuil_y, h, 3) if est_or(px[x, y])) > n_min]
    assert cols, "aucune colonne d'or : le liseré n'a pas été trouvé"
    x0, x1 = cols[0], cols[-1]
    ys = [y for y in range(seuil_y, h) if est_or(px[x0 + 1, y])]
    return x0, ys[0], x1, ys[-1]


def mediane(px, cx, cy, r=4):
    v = [px[x, y] for x in range(cx - r, cx + r + 1) for y in range(cy - r, cy + r + 1)]
    return tuple(sorted(c[i] for c in v)[len(v) // 2] for i in range(3))


def dmax(a, b):
    return max(abs(a[i] - b[i]) for i in range(3))


def nomme(c):
    k = min(JETONS, key=lambda j: dmax(c, JETONS[j]))
    d = dmax(c, JETONS[k])
    return f"{k} (Δmax={d})" if d <= 18 else f"hors jetons (le plus proche : {k}, Δmax={d})"


def lum(c):
    def f(v):
        v /= 255.0
        return v / 12.92 if v <= 0.03928 else ((v + 0.055) / 1.055) ** 2.4
    return 0.2126 * f(c[0]) + 0.7152 * f(c[1]) + 0.0722 * f(c[2])


def contraste(a, b):
    la, lb = sorted((lum(a), lum(b)), reverse=True)
    return (la + 0.05) / (lb + 0.05)


def fond_encre(px, xa, xb, ya, yb, seuil=70):
    c = Counter(px[x, y] for x in range(xa, xb) for y in range(ya, yb))
    fond = c.most_common(1)[0][0]
    ce = Counter(px[x, y] for x in range(xa, xb) for y in range(ya, yb)
                 if dmax(px[x, y], fond) > seuil)
    return fond, (ce.most_common(1)[0][0] if ce else None)


def bandes_encre(px, xa, xb, ya, yb, seuil=45, mini=3):
    """Bandes horizontales contenant de l'encre (≥ `mini` px hors fond) : une ligne de texte
    = une bande. Sert à compter les lignes et à mesurer une hauteur d'encre."""
    c = Counter(px[x, y] for x in range(xa, xb) for y in range(ya, yb))
    fond = c.most_common(1)[0][0]
    out, cur = [], []
    for y in range(ya, yb):
        if sum(1 for x in range(xa, xb) if dmax(px[x, y], fond) > seuil) >= mini:
            cur.append(y)
        elif cur:
            out.append((cur[0], cur[-1])); cur = []
    if cur:
        out.append((cur[0], cur[-1]))
    return fond, out


def lignes_h(px, x0, x1, y0, y1, seuil=0.55):
    """Groupes de lignes horizontales pleines de #2a3648 : les frontières de boîtes."""
    out, cur = [], []
    for y in range(y0, y1):
        n = sum(1 for x in range(x0, x1, 2) if est_bord(px[x, y]))
        if n / ((x1 - x0) / 2) > seuil:
            cur.append(y)
        elif cur:
            out.append((cur[0], cur[-1])); cur = []
    if cur:
        out.append((cur[0], cur[-1]))
    return out


def colonnes_v(px, x0, x1, y0, y1, seuil=0.45):
    out, cur = [], []
    for x in range(x0, x1):
        n = sum(1 for y in range(y0, y1, 2) if est_bord(px[x, y]))
        if n / ((y1 - y0) / 2) > seuil:
            cur.append(x)
        elif cur:
            out.append((cur[0], cur[-1])); cur = []
    if cur:
        out.append((cur[0], cur[-1]))
    return [c for c in out if c[1] - c[0] <= 8]


def rendus_presents(cadres=(131, 133, 135)):
    manque = [n for n in cadres if not os.path.exists(os.path.join(RND, f"cadre-{n}.png"))]
    if manque:
        print(f"⛔ rendus manquants pour les cadres {manque} dans {RND}")
        print("   lancer d'abord : python3 00-rendre-references.py")
        sys.exit(2)
