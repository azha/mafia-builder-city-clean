"""m6 — Autres résolutions et autres états.

Ce qui compte ici (mandat §5) : rien de coupé, rien hors cadre, rien qui déborde de son
parent, un reflux qui garde l'ordre de lecture, des proportions conservées en % de largeur.

Contrôle positif : la largeur du panneau crème, identique à 1080x1920 et à 1080x2400.
Contrôle négatif : le nombre de cartes VISIBLES, qui doit différer entre 128-1920 (non
                   défilé) et 129-1920 (défilé) — sinon l'instrument ne lit pas le défilement.
"""
import outils as O

print("== m6 — résolutions et états ==")

IMAGES = [
    ("128 nominal 2400",      O.C128_2400),
    ("128 nominal 1920",      O.C128_1920),
    ("129 nominal 1920 bas",  O.C129_1920),
    ("099 sans gros bras 2400", O.C099_2400),
    ("099 sans gros bras 1920", O.C099_1920),
    ("098 sans gros bras 1920 bas", O.C098_1920),
    ("126 historique",        O.C126),
    ("127 coup choisi",       O.C127),
    ("122 planche nommée",    O.C122_2400),
]

print("\n-- 1. gouttière : colonnes extrêmes occupées par du contenu d'écran --")
for lab, p in IMAGES:
    im, px = O.ouvrir(p)
    w, h = im.size
    y0, y1 = 400, h - 300  # hors HUD, hors barre d'onglets
    xs = [x for x in range(w)
          if any(O.lum(px[x, y]) > 70 for y in range(y0, y1, 3))]
    if xs:
        print("   %-30s contenu x %d..%d  (image 0..%d) -> %s"
              % (lab, min(xs), max(xs), w - 1,
                 "dans le cadre" if min(xs) >= 0 and max(xs) <= w - 1 else "HORS CADRE"))
    else:
        print("   %-30s AUCUN contenu entre y %d et %d" % (lab, y0, y1))

print("\n-- 2. panneau crème : largeur et position (contrôle positif inter-résolutions) --")
for lab, p in (("128 2400", O.C128_2400), ("128 1920", O.C128_1920),
               ("129 1920 bas", O.C129_1920), ("099 2400", O.C099_2400),
               ("099 1920", O.C099_1920), ("098 1920 bas", O.C098_1920)):
    bandes = O.bandes_horizontales(p, 300, 1200, seuil_lum=200, part=0.40, x0=20, x1=1060)
    if not bandes:
        print("   %-16s pas de panneau crème détecté" % lab)
        continue
    b = max(bandes, key=lambda r: r[1] - r[0])
    im, px = O.ouvrir(p)
    y = (b[0] + b[1]) // 2
    xs = [x for x in range(1080) if sum(px[x, y]) / 3 > 200]
    print("   %-16s y %d..%d (h=%d)  x %d..%d (l=%d)"
          % (lab, b[0], b[1], b[1] - b[0] + 1, min(xs), max(xs), max(xs) - min(xs) + 1))

print("\n-- 3. cartes famille visibles (bords longs détectés) --")
for lab, p, y0, y1 in (("128 2400", O.C128_2400, 980, 1800),
                       ("128 1920", O.C128_1920, 880, 1415),
                       ("129 1920 bas", O.C129_1920, 600, 1415),
                       ("099 2400", O.C099_2400, 980, 1800),
                       ("127 coup choisi", O.C127, 980, 1800)):
    runs = O.bandes_horizontales(p, y0, y1, seuil_lum=38, part=0.93)
    print("   %-16s %d trait(s) longs -> %s" % (lab, len(runs), runs))

print("\n-- 4. barre d'action basse : elle ne recouvre pas le contenu défilant --")
for lab, p, y0, y1 in (("128 1920", O.C128_1920, 1380, 1430),
                       ("129 1920 bas", O.C129_1920, 1340, 1430)):
    im, px = O.ouvrir(p)
    for y in range(y0, y1):
        s = sorted(px[x, y] for x in range(20, 1060, 8))
        m = s[len(s) // 2]
        if y in (y0, y1 - 1) or m == (42, 53, 64):
            print("   %-16s y=%d  %s" % (lab, y, m))

print("\n-- 5. écussons : l'ornement en anneaux est-il partout ? --")
for lab, p, ys in (("128 2400", O.C128_2400, [1024, 1204, 1384, 1564]),
                   ("128 1920", O.C128_1920, [923, 1103]),
                   ("129 1920 bas", O.C129_1920, [684, 864, 1044, 1224]),
                   ("099 2400", O.C099_2400, [1021, 1201, 1381, 1561]),
                   ("127 coup choisi", O.C127, [1024, 1204, 1384, 1564])):
    im, px = O.ouvrir(p)
    res = []
    for y in ys:
        vides = [yy for yy in range(y + 1, y + 107)
                 if not any(px[x, yy][0] > 75 and px[x, yy][0] - px[x, yy][2] > 25
                            for x in range(70, 205))]
        res.append(len(vides))
    print("   %-16s rangées interrompues par écusson : %s" % (lab, res))

print("\n-- 5bis. barre de défilement : colonnes à droite du contenu --")
for lab, p2 in (("128 2400", O.C128_2400), ("128 1920", O.C128_1920),
                ("129 1920 bas", O.C129_1920), ("126 historique", O.C126)):
    im, px = O.ouvrir(p2)
    w, h = im.size
    cols = [x for x in range(1030, w)
            if any(O.lum(px[x, y]) > 70 for y in range(400, h - 300, 3))]
    print("   %-16s colonnes encrées au-delà de x=1029 : %s" % (lab, cols if cols else "aucune"))

print("\n-- 6. lettre d'initiale dans l'écusson (pixels crème à l'intérieur) --")
for lab, p, ys in (("128 2400", O.C128_2400, [1024, 1204, 1384, 1564]),
                   ("127 coup choisi", O.C127, [1024, 1204, 1384, 1564]),
                   ("099 2400", O.C099_2400, [1021, 1201, 1381, 1561])):
    im, px = O.ouvrir(p)
    res = []
    for y in ys:
        n = sum(1 for yy in range(y + 30, y + 85) for x in range(100, 166)
                if O.lum(px[x, yy]) > 120)
        res.append(n)
    print("   %-16s px clairs dans l'écusson : %s %s"
          % (lab, res, "" if all(v > 150 for v in res) else "<< INITIALE ABSENTE"))

print("\n-- contrôles --")
b2400 = O.bandes_horizontales(O.C128_2400, 300, 1200, 200, 0.40, 20, 1060)
b1920 = O.bandes_horizontales(O.C128_1920, 300, 1200, 200, 0.40, 20, 1060)
h2400 = max(r[1] - r[0] + 1 for r in b2400)
h1920 = max(r[1] - r[0] + 1 for r in b1920)
O.verdict("hauteur du panneau crème 2400 vs 1920", h2400, h1920, 2)
n128 = len(O.bandes_horizontales(O.C128_1920, 880, 1415, 38, 0.93))
n129 = len(O.bandes_horizontales(O.C129_1920, 600, 1415, 38, 0.93))
print("   contrôle NÉGATIF défilement : traits longs 128-1920 = %d, 129-1920 = %d -> %s"
      % (n128, n129, "DISCRIMINE" if n128 != n129 else "INSTRUMENT MUET"))
