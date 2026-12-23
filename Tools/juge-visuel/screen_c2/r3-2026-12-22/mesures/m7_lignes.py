#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""m7 — Toutes les LIGNES d'encre du panneau, trouvées automatiquement (pas de bande devinée).

Pour chaque rangée de pixels du cerne, on compte les pixels dont la luminance dépasse d'au
moins `SEUIL` la médiane de la rangée (= son fond). Les blocs de rangées consécutives non
vides sont les lignes de texte. Pour chaque ligne : hauteur d'encre, largeur d'encre, centre,
position (depuis le haut ET depuis le bas du cerne), encre médiane.

C'est l'inventaire des temps 1 et 2 : il ne présuppose AUCUN appariement — une ligne en trop
ou absente se voit tout de suite.

Contrôle positif : le nombre de lignes du haut du panneau (titre, sous-titre, 3 compteurs,
2 italiques) doit être le même dans les deux images.
Contrôle négatif : le bas doit DIFFÉRER (3 lignes de `small` + 1 CTA en réf ; 2 lignes de
`small` + 1 CTA + 1 note6 en jeu).
"""
import os
import sys

# --- chemins : rien d'absolu en dur (dépôt public). Le dépôt est déduit de __file__ ;
# --- le rendu de la RÉFÉRENCE est passé en argv[1] ou par la variable REF140.
# --- ÉTAPE 0, à faire une fois :
# ---   python3 Tools/rendre-tel.py <atelier>/ecrans-brennar-6.html 140 /tmp/cadre140.png 3.6
# ---   python3 Tools/rendre-tel.py <atelier>/ecrans-brennar-6.html 137 /tmp/cadre137.png 3.6
ICI = os.path.dirname(os.path.abspath(__file__))
RACINE = os.path.abspath(os.path.join(ICI, *[os.pardir] * 5))
RECAP = os.path.join(RACINE, "Tools", "juge-visuel", "recapture-2026-12-23")
P_CAP2400 = os.path.join(RECAP, "E10_Filire_1080x2400.png")
P_CAP1920 = os.path.join(RECAP, "E10_Filire_1080x1920.png")
P_REF_COMMIT = os.path.join(RACINE, "Tools", "juge-visuel", "screen_c2",
                            "reference-1080x2102.png")
P_REF140 = (sys.argv[1] if len(sys.argv) > 1 else os.environ.get("REF140", ""))
P_REF137 = (sys.argv[2] if len(sys.argv) > 2 else os.environ.get("REF137", ""))
if not os.path.exists(P_REF140):
    sys.exit("⛔ rendu du cadre 140 introuvable — voir ÉTAPE 0 en tête de ce fichier "
             "(argv[1] ou $REF140)")

from PIL import Image

REF = (P_REF140, 21, 452, 1058, 2078)
CAP24 = (P_CAP2400, 18, 522, 1061, 2133)
CAP19 = (P_CAP1920, 18, 421, 1061, 1653)

SEUIL = 26      # luminance au-dessus du fond de la rangée
MIN_PX = 14     # pixels d'encre minimum pour qu'une rangée compte


def lum(c):
    return .2126 * c[0] + .7152 * c[1] + .0722 * c[2]


def lignes(im, cx0, cy0, cx1, cy1, marge=36):
    px = im.load()
    x0, x1 = cx0 + marge, cx1 - marge   # on exclut cerne et filets latéraux
    res = []
    for y in range(cy0 + 6, cy1 - 5):
        row = [lum(px[x, y]) for x in range(x0, x1)]
        fond = sorted(row)[len(row) // 2]
        n = sum(1 for v in row if v - fond > SEUIL)
        res.append(n)
    blocs = []
    y = 0
    while y < len(res):
        if res[y] >= MIN_PX:
            z = y
            while z < len(res) and res[z] >= MIN_PX:
                z += 1
            blocs.append((cy0 + 6 + y, cy0 + 6 + z - 1))
            y = z
        else:
            y += 1
    return blocs, x0, x1


def detail(im, x0, x1, ya, yb, cx0):
    px = im.load()
    pts = []
    for y in range(ya, yb + 1):
        row = [lum(px[x, y]) for x in range(x0, x1)]
        fond = sorted(row)[len(row) // 2]
        for i, v in enumerate(row):
            if v - fond > SEUIL:
                pts.append((x0 + i, y))
    if not pts:
        return None
    xs = [p[0] for p in pts]
    pts.sort(key=lambda p: -lum(px[p[0], p[1]]))
    top = pts[:max(1, len(pts) // 5)]
    med = tuple(sorted(px[p[0], p[1]][i] for p in top)[len(top) // 2] for i in range(3))
    return min(xs) - cx0, max(xs) - cx0, med


def main():
    for nom, (p, cx0, cy0, cx1, cy1) in (("REF140", REF), ("CAP2400", CAP24), ("CAP1920", CAP19)):
        im = Image.open(p).convert("RGB")
        W = cx1 - cx0 + 1
        H = cy1 - cy0 + 1
        print(f"\n===== {nom} — {p.split('/')[-1]} — {im.size[0]}x{im.size[1]} — "
              f"cerne W={W} H={H} =====")
        bl, x0, x1 = lignes(im, cx0, cy0, cx1, cy1)
        print(f"  {len(bl)} ligne(s) d'encre")
        print("   #  y_abs        dy_haut  dy_bas   h_px  h_%W    x[..]_%W        larg_%W  encre")
        for i, (ya, yb) in enumerate(bl):
            d = detail(im, x0, x1, ya, yb, cx0)
            if d is None:
                continue
            a, b, med = d
            h = yb - ya + 1
            print(f"  {i:2d}  {ya:5d}-{yb:<5d} {ya-cy0:7d} {ya-cy1:7d} {h:5d} {100*h/W:6.2f} "
                  f" [{100*a/W:6.2f}..{100*b/W:6.2f}] {100*(b-a+1)/W:7.2f}  "
                  f"#%02x%02x%02x" % med)


if __name__ == "__main__":
    main()
