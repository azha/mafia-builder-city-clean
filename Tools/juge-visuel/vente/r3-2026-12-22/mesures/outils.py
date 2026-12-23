# Outils communs des mesures du juge visuel r3 — ㉟ La vente.
# PIL seul (numpy indisponible sur cette machine).
from PIL import Image

RAC = '/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel/'
REF107 = RAC + 'vente/reference-1080x2102.png'                      # cadre nominal
REF171 = RAC + 'vente/reference-ecoulement-clientele-1080x2102.png'  # cadre ecoulement/clientele
REF109 = RAC + 'vente/reference-ramasser-1080x2102.png'              # cadre ramassage
CAP    = RAC + 'passe-complete-2026-12-22/035-la-vente-1080x2400.png'


def ouvrir(*chemins):
    """Ouvre et IMPRIME la taille de chaque image : preuve qu'on a lu les bons fichiers."""
    ims = []
    for c in chemins:
        im = Image.open(c).convert('RGB')
        print('[OUVERT] %-78s %s' % (c.replace(RAC, '.../juge-visuel/'), im.size))
        ims.append(im)
    return ims


def lum(p):
    return 0.2126 * p[0] + 0.7152 * p[1] + 0.0722 * p[2]


def boite(im, x0, y0, x1, y1, pred):
    """bbox des pixels satisfaisant pred -> (xmin,ymin,xmax,ymax,largeur,hauteur,n)."""
    px = im.load()
    xs = []
    ys = []
    for y in range(y0, y1):
        for x in range(x0, x1):
            if pred(px[x, y]):
                xs.append(x)
                ys.append(y)
    if not xs:
        return None
    return (min(xs), min(ys), max(xs), max(ys),
            max(xs) - min(xs) + 1, max(ys) - min(ys) + 1, len(xs))


def encre(im, x0, y0, x1, y1, seuil=90):
    return boite(im, x0, y0, x1, y1, lambda p: lum(p) > seuil)


def couleur_encre(im, x0, y0, x1, y1, n=25):
    """Mediane par canal des n pixels les plus clairs : la couleur du glyphe,
    jamais sa frange d'anti-crenelage."""
    px = im.load()
    ps = [px[x, y] for y in range(y0, y1) for x in range(x0, x1)]
    ps.sort(key=lum, reverse=True)
    ps = ps[:n]
    return tuple(sorted(c)[len(c) // 2] for c in zip(*ps))


def mediane_fenetre(im, x0, y0, x1, y1):
    """Mediane par canal d'un aplat (jamais un pixel seul)."""
    px = im.load()
    ps = [px[x, y] for y in range(y0, y1) for x in range(x0, x1)]
    return tuple(sorted(c)[len(c) // 2] for c in zip(*ps))


def est_or(p):
    return p[0] > 120 and p[1] > 90 and p[2] < 110 and p[0] > p[2] + 50


def est_bord(p):            # bord fin des plaques/cartes, token ~ (42,54,72)
    return abs(p[0] - 42) < 16 and abs(p[1] - 54) < 16 and abs(p[2] - 72) < 18


def segments(im, y, pred, x0=0, x1=1080, mini=3):
    """Suites horizontales de pixels satisfaisant pred sur la ligne y."""
    px = im.load()
    out = []
    cur = None
    for x in range(x0, x1):
        if pred(px[x, y]):
            if cur is None:
                cur = x
        else:
            if cur is not None:
                if x - cur >= mini:
                    out.append((cur, x - 1, x - cur))
                cur = None
    if cur is not None and x1 - cur >= mini:
        out.append((cur, x1 - 1, x1 - cur))
    return out


def transitions(im, x, y0, y1, seuil=8):
    """Ruptures de couleur le long d'une colonne : localise les bords horizontaux."""
    px = im.load()
    out = []
    prev = None
    for y in range(y0, y1):
        v = px[x, y]
        if prev is None or abs(sum(v) - sum(prev)) > seuil:
            out.append((y, v))
        prev = v
    return out


def verdict(nom, a, b, tol, unite=''):
    d = abs(a - b)
    print('   %-52s ref=%-9s jeu=%-9s delta=%-8s tol=%-6s %s'
          % (nom, '%g%s' % (a, unite), '%g%s' % (b, unite), '%g%s' % (round(d, 2), unite),
             '%g%s' % (tol, unite), 'EGAL' if d <= tol else 'ECART'))
    return d <= tol
