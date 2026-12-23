# Outils communs aux mesures du juge visuel r4 — ecran 38 (screen_c1)
# Aucun numpy sur cette machine : PIL seul.
import os
from PIL import Image

RACINE = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", "..", ".."))

IMAGES = {
    "REF125":   "screen_c1/reference-1080x2102.png",
    "REF155":   "screen_c1/reference-apres-geste-1080x2102.png",
    "REF170":   "screen_c1/reference-fraicheurs-1080x2102.png",
    "REF145":   "screen_c1/reference-vocabulaire-1080x2102.png",
    "CAP073":   "passe-complete-2026-12-22/073-screen-c1-journal-sous-chrome-1080x2400.png",
    "CAP013a":  "passe-complete-2026-12-22/013-screen-c1-1080x2400.png",
    "CAP013b":  "passe-complete-2026-12-22/013-screen-c1-1080x1920.png",
    "CAP090":   "passe-complete-2026-12-22/090-m1-le-journal-la-rue-1080x2400.png",
    "CAP130":   "passe-complete-2026-12-22/130-e01-journal-nominal-1080x2400.png",
    "CAP131":   "passe-complete-2026-12-22/131-e01-journal-bas-1080x2400.png",
}


def ouvrir(cle):
    """Ouvre l'image et IMPRIME sa taille (preuve qu'on a lu le bon fichier)."""
    chemin = os.path.join(RACINE, IMAGES[cle])
    im = Image.open(chemin).convert("RGB")
    print("  ouvert %-8s %-72s %s" % (cle, IMAGES[cle], im.size))
    return im


def est_or(p):
    r, g, b = p
    return r > 150 and g > 110 and b < 130 and r - b > 60


def est_cyan(p):
    r, g, b = p
    return b > 120 and g > 120 and b - r > 40 and g - r > 25


def est_clair(p, seuil=120):
    r, g, b = p
    return (r + g + b) / 3 > seuil


def bbox_encre(im, boite, pred):
    """bbox des pixels qui satisfont pred, dans boite=(x0,y0,x1,y1). None si vide."""
    x0, y0, x1, y1 = boite
    px = im.load()
    xa = ya = 10 ** 9
    xb = yb = -1
    n = 0
    for y in range(y0, y1):
        for x in range(x0, x1):
            if pred(px[x, y]):
                n += 1
                if x < xa: xa = x
                if x > xb: xb = x
                if y < ya: ya = y
                if y > yb: yb = y
    if xb < 0:
        return None
    return (xa, ya, xb, yb, n)


def profil_lignes(im, boite, pred, mini=1):
    """Runs de lignes y qui contiennent >= mini pixels satisfaisant pred."""
    x0, y0, x1, y1 = boite
    px = im.load()
    acc = []
    for y in range(y0, y1):
        n = sum(1 for x in range(x0, x1) if pred(px[x, y]))
        if n >= mini:
            acc.append((y, n))
    runs = []
    for y, n in acc:
        if runs and y - runs[-1][1] <= 1:
            runs[-1][1] = y
            runs[-1][2] = max(runs[-1][2], n)
        else:
            runs.append([y, y, n])
    return runs


def profil_colonnes(im, boite, pred, mini=1):
    x0, y0, x1, y1 = boite
    px = im.load()
    acc = []
    for x in range(x0, x1):
        n = sum(1 for y in range(y0, y1) if pred(px[x, y]))
        if n >= mini:
            acc.append((x, n))
    runs = []
    for x, n in acc:
        if runs and x - runs[-1][1] <= 1:
            runs[-1][1] = x
            runs[-1][2] = max(runs[-1][2], n)
        else:
            runs.append([x, x, n])
    return runs


def mediane_fenetre(im, cx, cy, demi=6):
    """Mediane par canal d'une fenetre centree (aplat) — jamais un pixel seul."""
    px = im.load()
    rs, gs, bs = [], [], []
    for y in range(cy - demi, cy + demi + 1):
        for x in range(cx - demi, cx + demi + 1):
            r, g, b = px[x, y]
            rs.append(r); gs.append(g); bs.append(b)
    med = lambda v: sorted(v)[len(v) // 2]
    return (med(rs), med(gs), med(bs))


def luminance(c):
    def lin(v):
        v = v / 255.0
        return v / 12.92 if v <= 0.04045 else ((v + 0.055) / 1.055) ** 2.4
    r, g, b = c
    return 0.2126 * lin(r) + 0.7152 * lin(g) + 0.0722 * lin(b)


def contraste(c1, c2):
    l1, l2 = luminance(c1), luminance(c2)
    if l1 < l2:
        l1, l2 = l2, l1
    return (l1 + 0.05) / (l2 + 0.05)
