# Outils communs des mesures du juge r8 (PIL seul, pas de numpy).
# Chaque script qui importe ceci IMPRIME la taille des images qu'il ouvre (preuve de lecture).
import os
from PIL import Image

# .../Tools/juge-visuel  (3 crans au-dessus de mesures/)
RACINE = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", "..", ".."))

REF = os.path.join(RACINE, "ecran_conflit/reference-1080x2102.png")
REF_MANQUE = os.path.join(RACINE, "ecran_conflit/reference-manque-1080x2102.png")
PASSE = os.path.join(RACINE, "passe-complete-2026-12-22")

C128_2400 = os.path.join(PASSE, "128-le-conflit-design-system-1080x2400.png")
C128_1920 = os.path.join(PASSE, "128-le-conflit-design-system-1080x1920.png")
C129_1920 = os.path.join(PASSE, "129-le-conflit-design-system-bas-1080x1920.png")
C122_2400 = os.path.join(PASSE, "122-le-conflit-1080x2400.png")
C099_2400 = os.path.join(
    PASSE, "099-j02-rivauxconflit-cff2dc8a2-b18101ae6efc1855994fefd2045df99f40915bc47-1080x2400.png")
C099_1920 = os.path.join(
    PASSE, "099-j02-rivauxconflit-cff2dc8a2-b18101ae6efc1855994fefd2045df99f40915bc47-1080x1920.png")
C098_1920 = os.path.join(
    PASSE, "098-j02-rivauxconflitbas-cff2dc8a2-b18101ae6efc1855994fefd2045df99f40915bc47-1080x1920.png")
C126 = os.path.join(PASSE, "126-conflit-historique-sans-rang-deterministe.png")
C127 = os.path.join(PASSE, "127-conflit-coup-choisi-deterministe.png")

_cache = {}


def ouvrir(chemin):
    """Ouvre et IMPRIME la taille — un script qui n'imprime pas n'a pas prouvé sa lecture."""
    if chemin not in _cache:
        im = Image.open(chemin).convert("RGB")
        print("   [ouvert] %-62s %s" % (os.path.basename(chemin), im.size))
        _cache[chemin] = (im, im.load())
    return _cache[chemin]


def lum(c):
    return c[0] * 0.299 + c[1] * 0.587 + c[2] * 0.114


def mediane(chemin, box):
    """Médiane par canal d'une fenêtre d'aplat (jamais un pixel seul)."""
    im, px = ouvrir(chemin)
    x0, y0, x1, y1 = box
    canaux = [[], [], []]
    for y in range(y0, y1):
        for x in range(x0, x1):
            c = px[x, y]
            for i in range(3):
                canaux[i].append(c[i])
    return tuple(sorted(v)[len(v) // 2] for v in canaux)


def encre(chemin, box, sombre=False):
    """Couleur du CŒUR du glyphe : 2e centile le plus clair (ou le plus sombre)."""
    im, px = ouvrir(chemin)
    x0, y0, x1, y1 = box
    ps = [px[x, y] for y in range(y0, y1) for x in range(x0, x1)]
    ps.sort(key=lum, reverse=not sombre)
    k = max(1, len(ps) // 50)
    coeur = ps[:k]
    return tuple(sorted(c[i] for c in coeur)[len(coeur) // 2] for i in range(3))


def lignes_encre(chemin, box, d=25):
    """Bandes de lignes de texte : (y0, y1, x0, x1) de chaque run de rangées encrées."""
    im, px = ouvrir(chemin)
    x0, y0, x1, y1 = box
    fonds = sorted(sum(px[x, y]) / 3 for y in range(y0, y1) for x in range(x0, x1, 3))
    bg = fonds[len(fonds) // 2]
    runs, cur = [], None
    for y in range(y0, y1):
        xs = [x for x in range(x0, x1) if (sum(px[x, y]) / 3 - bg) > d]
        if xs:
            if cur is None:
                cur = [y, y, min(xs), max(xs)]
            else:
                cur[1] = y
                cur[2] = min(cur[2], min(xs))
                cur[3] = max(cur[3], max(xs))
        else:
            if cur:
                runs.append(tuple(cur))
                cur = None
    if cur:
        runs.append(tuple(cur))
    return runs


def bandes_horizontales(chemin, y0, y1, seuil_lum, part=0.90, x0=70, x1=1010):
    """Rangées où une barre horizontale longue (>= part de la largeur) dépasse seuil_lum."""
    im, px = ouvrir(chemin)
    runs, cur = [], None
    largeur = (x1 - x0) // 2
    for y in range(y0, y1):
        n = sum(1 for x in range(x0, x1, 2) if lum(px[x, y]) > seuil_lum)
        if n > part * largeur:
            if cur is None:
                cur = [y, y]
            else:
                cur[1] = y
        else:
            if cur:
                runs.append(tuple(cur))
                cur = None
    if cur:
        runs.append(tuple(cur))
    return runs


def _canal(v):
    v = v / 255.0
    return v / 12.92 if v <= 0.03928 else ((v + 0.055) / 1.055) ** 2.4


def luminance_relative(c):
    return 0.2126 * _canal(c[0]) + 0.7152 * _canal(c[1]) + 0.0722 * _canal(c[2])


def contraste(a, b):
    la, lb = luminance_relative(a), luminance_relative(b)
    if la < lb:
        la, lb = lb, la
    return (la + 0.05) / (lb + 0.05)


def verdict(nom, attendu, obtenu, tol):
    ok = all(abs(attendu[i] - obtenu[i]) <= tol for i in range(len(attendu))) \
        if isinstance(attendu, tuple) else abs(attendu - obtenu) <= tol
    print("   %-46s attendu %-18s obtenu %-18s tol %-4s -> %s"
          % (nom, attendu, obtenu, tol, "OK" if ok else "DISCRIMINE"))
    return ok
