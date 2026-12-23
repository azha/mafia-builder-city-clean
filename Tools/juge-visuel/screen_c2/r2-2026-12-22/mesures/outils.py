# -*- coding: utf-8 -*-
"""Boîte à outils PIL partagée par les mesures du juge visuel ⊥ — ㊵ screen_c2 — r2 2026-12-22.

Aucune image n'est stockée dans le dossier du rapport : les références se régénèrent par

    python3 <R>/Tools/rendre-tel.py <atelier>/ecrans-brennar-6.html 140 /tmp/ref-140-1080.png 3.6
    python3 <R>/Tools/rendre-tel.py <atelier>/ecrans-brennar-6.html 137 /tmp/ref-137-1080.png 3.6

et se passent aux scripts en argv. Tout script imprime la taille des images qu'il ouvre.
Échelle : 300 px CSS = 1080 px d'image, soit ×3,6 — identique pour la référence et la capture
(dossier.md §Échelle). Toute grandeur est donc convertie en px CSS par /3,6.
"""
import os
import sys
from PIL import Image

ICI = os.path.dirname(os.path.abspath(__file__))
# mesures/ -> r2-.../ -> screen_c2/ -> juge-visuel/
RECAP = os.path.normpath(os.path.join(ICI, "..", "..", "..", "recapture-2026-12-22"))
# les deux références se rendent dans un dossier temporaire passé en argv ; par défaut, ici même
REFS = os.environ.get("JV_REFS", "/tmp")

ECH = 3.6  # px image par px CSS, référence ET capture

# X N'EST PAS L'IDENTITÉ — mesuré, pas déduit.
# `.tel{width:300px; border:1px solid #3a4356}` : l'écran RENDU de la maquette occupe donc
# x 3,6 .. 1076,4, soit 298 px CSS, pendant que la capture Unity en occupe 300 (x 0 .. 1080).
# Vérification : le cerne (inset 5px de chaque côté) fait 288,3 px CSS dans la référence et
# 290,0 dans la capture ; les 6 bords verticaux des compteurs se superposent à ≤ 0,7 px une
# fois la transformation appliquée (voir m7 §1).
BORD_TEL = 3.6          # px image : la bordure du `.tel`
K_X = 300.0 / 298.0     # 1,00671


def x_vers_capture(x_ref):
    """Abscisse de la référence ramenée au repère de la capture."""
    return (x_ref - BORD_TEL) * K_X


def l_vers_capture(l_ref):
    """Largeur de la référence ramenée au repère de la capture."""
    return l_ref * K_X


def ouvrir(chemin, etiquette):
    """Ouvre et IMPRIME la taille — mais jamais le chemin absolu : ce dossier part dans un dépôt
    public, et un chemin absolu y porterait le nom du compte de la machine."""
    im = Image.open(chemin).convert("RGB")
    print("  [%s] %s  %dx%d" % (etiquette, os.path.basename(chemin), im.size[0], im.size[1]))
    return im


def f_cap(nom):
    """Chemin d'une capture, relatif à ce script."""
    return os.path.join(RECAP, nom)


def f_ref(nom):
    """Chemin d'une référence rendue ; JV_REFS ou argv le redéfinit."""
    return os.path.join(REFS, nom)


def css(px):
    return px / ECH


def est_or(p):
    """Or du canon #b08d3e et ses voisins clairs."""
    r, g, b = p[:3]
    return r > 120 and r - b > 45 and 80 < g < r


def est_creme(p):
    r, g, b = p[:3]
    return r > 150 and g > 140 and b > 120 and r - b < 70


def lignes_or(im, seuil=200, pas=2):
    """Bandes de lignes horizontales majoritairement or (bordures du canon)."""
    px = im.load()
    W, H = im.size
    runs, cur = [], None
    for y in range(H):
        c = sum(1 for x in range(0, W, pas) if est_or(px[x, y]))
        if c > seuil:
            cur = [y, y, c] if cur is None else [cur[0], y, max(cur[2], c)]
        else:
            if cur:
                runs.append(tuple(cur))
            cur = None
    if cur:
        runs.append(tuple(cur))
    return runs


def bordures_bleues(im, seuil=150, pas=2):
    """Bandes de lignes horizontales de bordure #2a3648 (bleu > rouge)."""
    px = im.load()
    W, H = im.size
    runs, cur = [], None
    for y in range(H):
        c = 0
        for x in range(0, W, pas):
            r, g, b = px[x, y]
            if b - r > 12 and 40 < b < 110 and g > r:
                c += 1
        if c > seuil:
            cur = [y, y, c] if cur is None else [cur[0], y, max(cur[2], c)]
        else:
            if cur:
                runs.append(tuple(cur))
            cur = None
    if cur:
        runs.append(tuple(cur))
    return runs


def mediane(im, cx, cy, r=6):
    px = im.load()
    vs = [px[x, y] for x in range(cx - r, cx + r + 1) for y in range(cy - r, cy + r + 1)]
    return tuple(sorted(v[i] for v in vs)[len(vs) // 2] for i in range(3))


def bandes_encre(im, x0, x1, y0, y1, seuil=22, mini=2):
    """Bandes de lignes contenant de l'encre (plus claires que le fond local)."""
    px = im.load()
    out, cur = [], None
    for y in range(y0, y1):
        vals = [sum(px[x, y][:3]) / 3 for x in range(x0, x1)]
        bg = sorted(vals)[len(vals) // 4]
        if sum(1 for v in vals if v > bg + seuil) >= mini:
            cur = [y, y] if cur is None else [cur[0], y]
        else:
            if cur:
                out.append(tuple(cur))
            cur = None
    if cur:
        out.append(tuple(cur))
    return out


def etendue_x(im, y0, y1, x0, x1, seuil=25):
    px = im.load()
    xs = []
    for x in range(x0, x1):
        vals = [sum(px[x, y][:3]) / 3 for y in range(y0, y1)]
        bg = sorted(vals)[len(vals) // 4]
        if any(v > bg + seuil for v in vals):
            xs.append(x)
    return (min(xs), max(xs), max(xs) - min(xs) + 1) if xs else None


def lum_rel(c):
    """Luminance relative WCAG d'un sRGB 8 bits."""
    def f(v):
        v /= 255.0
        return v / 12.92 if v <= 0.03928 else ((v + 0.055) / 1.055) ** 2.4
    return 0.2126 * f(c[0]) + 0.7152 * f(c[1]) + 0.0722 * f(c[2])


def contraste(a, b):
    la, lb = lum_rel(a), lum_rel(b)
    hi, lo = max(la, lb), min(la, lb)
    return (hi + 0.05) / (lo + 0.05)


def argv(n, defaut):
    return sys.argv[n] if len(sys.argv) > n else defaut
