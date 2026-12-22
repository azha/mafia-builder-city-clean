"""Boîte à outils commune — PIL seul, pas de numpy."""
import os
from PIL import Image

RACINE = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
CAP = os.path.join(RACINE, 'captures')

FICHIERS = {
    'REF113': os.path.join(RACINE, 'reference-1080x2102.png'),
    'HUD': os.path.join(RACINE, 'hud-canon-1176.png'),
    'J03_2400': os.path.join(CAP, 'J03_HorizonPied_cfc63dcce_b64537793ca928205ab61b50e3226110b6f21e243_1080x2400.png'),
    'J03_1920': os.path.join(CAP, 'J03_HorizonPied_cfc63dcce_b64537793ca928205ab61b50e3226110b6f21e243_1080x1920.png'),
    'J05_2400': os.path.join(CAP, 'J05_HorizonVide_cfc63dcce_b64537793ca928205ab61b50e3226110b6f21e243_1080x2400.png'),
    'J05_1920': os.path.join(CAP, 'J05_HorizonVide_cfc63dcce_b64537793ca928205ab61b50e3226110b6f21e243_1080x1920.png'),
    'J05_BAS_1920': os.path.join(CAP, 'J05_HorizonVideBas_cfc63dcce_b64537793ca928205ab61b50e3226110b6f21e243_1080x1920.png'),
}


def ouvrir(cle):
    im = Image.open(FICHIERS[cle]).convert('RGB')
    print('  [ouvert] %-13s %-55s %s' % (cle, os.path.basename(FICHIERS[cle]), im.size))
    return im


def hexa(c):
    return '#%02x%02x%02x' % tuple(c)


def dehex(s):
    s = s.lstrip('#')
    return tuple(int(s[i:i + 2], 16) for i in (0, 2, 4))


def mediane_fenetre(im, x0, y0, x1, y1):
    """Médiane par canal d'une fenêtre (bornes incluses)."""
    px = im.load()
    canaux = [[], [], []]
    for y in range(y0, y1 + 1):
        for x in range(x0, x1 + 1):
            p = px[x, y]
            for k in range(3):
                canaux[k].append(p[k])
    out = []
    for k in range(3):
        c = sorted(canaux[k])
        out.append(c[len(c) // 2])
    return tuple(out)


def proche(a, b, tol):
    return all(abs(a[k] - b[k]) <= tol for k in range(3))


def lum(c):
    """Luminance relative WCAG."""
    def f(v):
        v /= 255.0
        return v / 12.92 if v <= 0.04045 else ((v + 0.055) / 1.055) ** 2.4
    return .2126 * f(c[0]) + .7152 * f(c[1]) + .0722 * f(c[2])


def contraste(a, b):
    la, lb = lum(a), lum(b)
    if la < lb:
        la, lb = lb, la
    return (la + .05) / (lb + .05)


def bbox_encre(im, x0, y0, x1, y1, fond, tol=18):
    """bbox des pixels qui s'écartent du fond de plus de tol (somme |Δ| par canal)."""
    px = im.load()
    xs, ys = [], []
    for y in range(y0, y1 + 1):
        for x in range(x0, x1 + 1):
            p = px[x, y]
            if sum(abs(p[k] - fond[k]) for k in range(3)) > tol:
                xs.append(x); ys.append(y)
    if not xs:
        return None
    return (min(xs), min(ys), max(xs), max(ys))


def profil_lignes(im, x0, y0, x1, y1, fond, tol=18):
    """Pour chaque ligne y : nombre de pixels d'encre."""
    px = im.load()
    out = []
    for y in range(y0, y1 + 1):
        n = 0
        for x in range(x0, x1 + 1):
            p = px[x, y]
            if sum(abs(p[k] - fond[k]) for k in range(3)) > tol:
                n += 1
        out.append((y, n))
    return out
