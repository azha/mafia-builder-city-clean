# -*- coding: utf-8 -*-
"""m6 — l'autre résolution : rien de coupé, rien hors cadre, rien qui déborde de son parent.

Usage : python3 m6_1920_confinement.py <cap2400.png> <cap1920.png>

Ce qui compte ici n'est pas la fidélité au pixel (l'image a une autre hauteur) mais le
confinement et les proportions en % de la LARGEUR, qui est la même (1080 px) aux deux.

Contrôle POSITIF : la largeur du cerne doit être identique aux deux résolutions (le panneau
ne s'étire qu'en Y). Contrôle NÉGATIF : la hauteur de `.elast` doit, elle, DIFFÉRER.
"""
from outils import ouvrir, est_or, bandes_encre, etendue_x, css, argv, f_cap, f_ref

cap = ouvrir(argv(1, f_cap("E10_Filire_1080x2400.png")), "CAP2400")
c19 = ouvrir(argv(2, f_cap("E10_Filire_1080x1920.png")), "CAP1920")

print("\n== largeur du cerne (doit être IDENTIQUE aux deux résolutions) ==")
for nom, im, y in (("CAP2400", cap, 1340), ("CAP1920", c19, 1000)):
    p = im.load()
    xs = [x for x in range(im.size[0]) if est_or(p[x, y])]
    print("  %-8s y=%d  cerne x %d..%d  largeur %d px = %.1f px CSS = %.2f %% de l'écran"
          % (nom, y, min(xs), max(xs), max(xs) - min(xs) + 1, css(max(xs) - min(xs) + 1),
             100.0 * (max(xs) - min(xs) + 1) / im.size[0]))

print("\n== confinement : rien ne touche les bords de l'écran ==")
for nom, im in (("CAP2400", cap), ("CAP1920", c19)):
    p = im.load()
    W, H = im.size
    g = min(x for x in range(W) if est_or(p[x, im.size[1] // 2]))
    d = W - 1 - max(x for x in range(W) if est_or(p[x, im.size[1] // 2]))
    print("  %-8s marge gauche du cerne %d px (%.1f CSS) ; marge droite %d px (%.1f CSS)"
          % (nom, g, css(g), d, css(d)))

print("\n== les trois fenêtres de compteur : largeurs et écarts (en % de l'écran) ==")
for nom, im, y in (("CAP2400", cap, 806), ("CAP1920", c19, 706)):
    p = im.load()
    col = []
    for x in range(0, 1080):
        r, g, b = p[x, y]
        col.append(1 if (b - r > 8 and 35 < b < 115 and g >= r) else 0)
    runs, cur = [], None
    for i, c in enumerate(col):
        if c:
            cur = [i, i] if cur is None else [cur[0], i]
        else:
            if cur and cur[1] - cur[0] >= 0:
                runs.append(tuple(cur))
            cur = None
    if cur:
        runs.append(tuple(cur))
    bords = [r for r in runs if r[1] - r[0] <= 6]
    print("  %-8s y=%d  bords verticaux détectés aux x : %s" % (nom, y, [r[0] for r in bords]))

print("\n== l'italique de l'état vide reste-t-il dans .elast ? ==")
# bords haut/bas de .elast : premières bandes de bordure bleue autour du bloc central
CAD = {"CAP2400": (cap, 900, 1651), "CAP1920": (c19, 798, 1171)}
for nom, (im, y0, y1) in CAD.items():
    b = bandes_encre(im, 70, 1010, y0 + 6, y1 - 6, seuil=18, mini=3)
    if not b:
        print("  %-8s AUCUNE encre dans .elast" % nom)
        continue
    haut, bas = min(a for a, _ in b), max(c for _, c in b)
    e = etendue_x(im, haut, bas + 1, 40, 1040, seuil=18)
    print("  %-8s .elast y %d..%d ; encre y %d..%d (marge haute %d px, basse %d px) ; x %d..%d (marges %d / %d)"
          % (nom, y0, y1, haut, bas, haut - y0, y1 - bas, e[0], e[1], e[0] - 24, 1056 - e[1]))
    print("           nombre de lignes d'encre : %d (la maquette en pose 2)" % len(b))

print("\n== bas de l'image : y a-t-il de l'encre coupée par le bord ? ==")
for nom, im in (("CAP2400", cap), ("CAP1920", c19)):
    p = im.load()
    H = im.size[1]
    n = sum(1 for x in range(1080) if sum(p[x, H - 1]) / 3 > 45)
    n2 = sum(1 for x in range(1080) if sum(p[x, H - 2]) / 3 > 45)
    print("  %-8s dernière ligne : %d px clairs ; avant-dernière : %d  (attendu 0 / 0)" % (nom, n, n2))
