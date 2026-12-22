#!/usr/bin/env python3
# m05 — titron (VOS N SITES), etiquettes d'etat (libre / quelqu'un y travaille), contraste.
# Fenetres ELARGIES : m03 avait coupe la ligne du titron en la faisant commencer au bord de la zone.
# Controle positif : la couleur de l'etiquette "pris" doit valoir #d9ab4e (217,171,78) des deux cotes.
# Controle negatif : l'etiquette "libre" (#8f9285) doit en differer franchement.
from PIL import Image

BASE = "/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel"
CIBLES = {
    "REF-SITES": f"{BASE}/ecran_demolition/reference-sites-1080x2102.png",
    "CAP-2400":  f"{BASE}/passe-complete-2026-12-22/015-ecran-demolition-1080x2400.png",
    "E06-2400":  f"{BASE}/passe-complete-2026-12-22/139-e06-dmolition-nominal-1080x2400.png",
}

def lum(p): return 0.2126*p[0] + 0.7152*p[1] + 0.0722*p[2]
def rl(c):
    c = c/255.0
    return c/12.92 if c <= 0.04045 else ((c+0.055)/1.055)**2.4
def Lrel(p): return 0.2126*rl(p[0]) + 0.7152*rl(p[1]) + 0.0722*rl(p[2])
def contraste(a, b):
    la, lb = Lrel(a), Lrel(b)
    hi, lo = max(la, lb), min(la, lb)
    return (hi+0.05)/(lo+0.05)

def bbox(im, x0, x1, y0, y1, seuil):
    px = im.load()
    pts = [(x, y) for y in range(y0, y1+1) for x in range(x0, x1+1) if lum(px[x, y]) > seuil]
    if not pts: return None
    xs = [p[0] for p in pts]; ys = [p[1] for p in pts]
    return min(xs), max(xs), min(ys), max(ys), len(pts)

def encre_mediane(im, x0, x1, y0, y1, seuil):
    """couleur des N pixels les plus clairs : le coeur du glyphe, pas la frange."""
    px = im.load()
    pts = sorted(((lum(px[x, y]), px[x, y]) for y in range(y0, y1+1) for x in range(x0, x1+1)
                  if lum(px[x, y]) > seuil), key=lambda t: -t[0])
    if not pts: return None
    n = max(1, len(pts)//10)
    coeur = [p for _, p in pts[:n]]
    return tuple(sorted(c[k] for c in coeur)[len(coeur)//2] for k in range(3))

def fond(im, x0, x1, y0, y1):
    px = im.load()
    vals = [px[x, y] for y in range(y0, y1+1) for x in range(x0, x1+1)]
    return tuple(sorted(v[k] for v in vals)[len(vals)//2] for k in range(3))

def mesure(nom, etiq, x0, x1, y0, y1, seuil=90, fx=None):
    im = Image.open(CIBLES[nom]).convert("RGB")
    bb = bbox(im, x0, x1, y0, y1, seuil)
    if bb is None:
        print(f"   {nom:10s} {etiq:28s} AUCUNE ENCRE dans x[{x0},{x1}] y[{y0},{y1}]")
        return
    bx0, bx1, by0, by1, n = bb
    enc = encre_mediane(im, x0, x1, y0, y1, seuil)
    fo = fond(im, *(fx if fx else (x0, x1, y0, y1)))
    print(f"   {nom:10s} {etiq:28s} bbox x {bx0:4d}..{bx1:4d} ({bx1-bx0+1:4d} px) "
          f"y {by0:5d}..{by1:5d} (h={by1-by0+1:3d} px)  encre rgb{enc}  fond rgb{fo}  "
          f"contraste {contraste(enc, fo):4.2f}:1")

print("IMAGES :", {k: Image.open(v).size for k, v in CIBLES.items()})
print("\n== titron VOS N SITES (fenetre elargie) ==")
mesure("REF-SITES", "VOS 4 SITES", 48, 400, 1000, 1070, 90, fx=(400, 900, 1020, 1050))
mesure("CAP-2400",  "VOS 5 SITES", 40, 400,  915,  995, 90, fx=(400, 900, 940, 975))
mesure("E06-2400",  "VOS 5 SITES", 40, 400,  915,  995, 90, fx=(400, 900, 940, 975))

print("\n== sous-ligne de carte (petit texte, doctrine >= 4,5:1) ==")
mesure("REF-SITES", "carte1 sous-ligne", 88, 860, 1150, 1185, 90, fx=(600, 860, 1180, 1200))
mesure("CAP-2400",  "carte1 sous-ligne", 83, 860, 1110, 1145, 90, fx=(650, 860, 1150, 1180))

print("\n== etiquette d'etat a droite ==")
mesure("REF-SITES", "carte1 'libre'",            880, 1020, 1120, 1170, 90, fx=(880, 1020, 1085, 1105))
mesure("REF-SITES", "carte2 'quelqu-un travaille'", 700, 1020, 1280, 1330, 90, fx=(700, 1020, 1250, 1270))
mesure("CAP-2400",  "carte1 'quelqu-un travaille'", 700, 1020, 1075, 1125, 90, fx=(700, 1020, 1020, 1050))
mesure("CAP-2400",  "carte2 'libre'",            880, 1020, 1310, 1360, 90, fx=(880, 1020, 1260, 1290))

print("\n== chiffre du compteur (dm-glob .gros) ==")
mesure("REF-SITES", "chiffre 7",  85, 160, 690, 770, 70, fx=(140, 165, 700, 760))
mesure("CAP-2400",  "chiffre 0",  85, 160, 795, 875, 70, fx=(140, 165, 800, 860))

print("\n== titre de tete / sous-titre ==")
mesure("REF-SITES", "titre h3 ligne 1", 48, 1020, 470, 525, 90, fx=(600, 1020, 470, 520))
mesure("CAP-2400",  "titre h3 ligne 1", 40, 1020, 540, 598, 90, fx=(700, 1020, 540, 590))
mesure("REF-SITES", "sous-titre",       48, 1020, 535, 572, 90, fx=(700, 1020, 535, 570))
mesure("CAP-2400",  "sous-titre",       40, 1020, 655, 695, 90, fx=(700, 1020, 655, 690))
