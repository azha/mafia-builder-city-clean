# -*- coding: utf-8 -*-
"""m5 — le chrome : ce que la capture porte en plus (ou autrement) que la `.barre` du cadre 140.

Usage : python3 m5_chrome.py <ref140.png> <cap2400.png> <cap1920.png>

La `.barre` de la maquette ne contient que trois enfants : .aile (ARGENT / valeur), .mano
(le cadran + Tiède + CHALEUR) et .aile.droite (JOUR / moment). Tout autre pixel de la bande
haute de la capture est EN TROP au sens du mandat §3.

Contrôle POSITIF : la bande x 12..41, y 40..114 est VIDE d'encre dans la référence (le seul
pixel clair y est le bord arrondi du `.tel`, à x ≤ 12) — s'il en sort quelque chose, l'instrument
ment. Contrôle NÉGATIF : la même bande dans la capture doit, elle, être NON vide.
"""
from outils import ouvrir, est_or, est_creme, css, argv, f_cap, f_ref

ref = ouvrir(argv(1, f_ref("ref-140-1080.png")), "REF140")
cap = ouvrir(argv(2, f_cap("E10_Filire_1080x2400.png")), "CAP2400")
c19 = ouvrir(argv(3, f_cap("E10_Filire_1080x1920.png")), "CAP1920")

print("\n== 1. trace grise EN TROP dans l'aile gauche (sur la valeur ARGENT) ==")
for nom, im in (("REF140", ref), ("CAP2400", cap), ("CAP1920", c19)):
    p = im.load()
    pts = []
    for y in range(45, 100):
        for x in range(0, 130):
            r, g, b = p[x, y]
            if (r + g + b) / 3 > 50 and max(r, g, b) - min(r, g, b) < 28 and b >= r - 6:
                pts.append((x, y))
    if pts:
        xs = [a for a, _ in pts]
        ys = [b for _, b in pts]
        med = sorted(p[x, y] for x, y in pts)[len(pts) // 2]
        print("  %-8s n=%4d  bbox x %d..%d  y %d..%d  (%.1f x %.1f px CSS)  couleur %s"
              % (nom, len(pts), min(xs), max(xs), min(ys), max(ys),
                 css(max(xs) - min(xs) + 1), css(max(ys) - min(ys) + 1), med))
    else:
        print("  %-8s n=   0  (rien)" % nom)
print("  CONTRÔLE POSITIF — encre dans x 12..41 / y 40..114 :")
for nom, im in (("REF140", ref), ("CAP2400", cap), ("CAP1920", c19)):
    p = im.load()
    n = sum(1 for y in range(40, 115) for x in range(12, 42) if sum(p[x, y]) / 3 > 55)
    print("    %-8s %d px  (attendu : 0 pour REF140, > 0 pour les captures)" % (nom, n))

print("\n== 2. filet d'or horizontal sous la barre ==")
for nom, im, y in (("REF140", ref, 141), ("CAP2400", cap, 141), ("CAP1920", c19, 141)):
    p = im.load()
    xs = [x for x in range(im.size[0]) if est_or(p[x, y])]
    print("  %-8s y=%d : %4d px d'or%s" % (nom, y, len(xs),
          ("  x %d..%d" % (min(xs), max(xs))) if xs else ""))

print("\n== 3. losange d'or sous le cadran ==")
for nom, im in (("REF140", ref), ("CAP2400", cap), ("CAP1920", c19)):
    p = im.load()
    pts = [(x, y) for y in range(205, 240) for x in range(505, 575) if est_or(p[x, y])]
    if pts:
        xs = [a for a, _ in pts]
        ys = [b for _, b in pts]
        print("  %-8s n=%3d bbox x %d..%d y %d..%d" % (nom, len(pts), min(xs), max(xs), min(ys), max(ys)))
    else:
        print("  %-8s n=  0  (rien)" % nom)

print("\n== 4. médaillon : largeur de l'anneau d'or sur sa ligne médiane ==")
for nom, im in (("REF140", ref), ("CAP2400", cap), ("CAP1920", c19)):
    p = im.load()
    best = (0, None)
    for y in range(40, 200):
        if est_or(p[200, y]):      # ligne du filet d'or du chrome : ce n'est pas l'anneau
            continue
        xs = [x for x in range(400, 700) if est_or(p[x, y])]
        if xs and (max(xs) - min(xs)) > best[0]:
            best = (max(xs) - min(xs) + 1, (y, min(xs), max(xs)))
    print("  %-8s diamètre max %d px = %.1f px CSS  (y=%d, x %d..%d)"
          % (nom, best[0], css(best[0]), best[1][0], best[1][1], best[1][2]))

print("\n== 5. pivot de l'aiguille contre le mot d'état (collision ?) ==")
for nom, im in (("REF140", ref), ("CAP2400", cap), ("CAP1920", c19)):
    p = im.load()
    piv = [y for y in range(100, 145) if sum(1 for x in range(525, 560) if est_or(p[x, y])) >= 5]
    mot = [y for y in range(100, 200) if sum(1 for x in range(500, 600) if est_creme(p[x, y])) >= 18]
    pb, mt = (max(piv) if piv else None), (min(mot) if mot else None)
    if pb is None or mt is None:
        print("  %-8s non mesurable" % nom)
        continue
    d = mt - pb
    print("  %-8s pivot (or) y %d..%d ; haut du mot d'état y %d ; dégagement %+d px = %+.2f px CSS %s"
          % (nom, min(piv), pb, mt, d, css(d), "" if d > 0 else "  ⇒ CHEVAUCHEMENT"))

print("\n== 6. le dock empiète-t-il sur le panneau ? ==")
for nom, im in (("CAP2400", cap), ("CAP1920", c19)):
    p = im.load()
    H = im.size[1]
    bas_cerne = max(y for y in range(H // 2, H) if sum(1 for x in range(0, 1080, 2) if est_or(p[x, y])) > 450)
    # première ligne d'encre du dock sous le panneau
    enc = [y for y in range(bas_cerne + 4, H)
           if sum(1 for x in range(100, 980) if sum(p[x, y]) / 3 > 45) > 8]
    print("  %-8s bas du cerne y=%d ; 1re encre du dock y=%s ; marge %s px"
          % (nom, bas_cerne, (min(enc) if enc else "aucune"),
             (min(enc) - bas_cerne) if enc else "-"))

print("\n== 7. le chrome est-il bien PARTAGÉ ? (mêmes mesures sur deux autres écrans du même lot) ==")
print("  si les bboxes sont identiques au pixel, « chrome partagé » est MESURÉ, non déduit.")
for autre in ("E03_Chanedappro_1080x2400.png", "E12_Dossier_Vide_1080x2400.png"):
    try:
        im = ouvrir(f_cap(autre), autre.split("_")[0])
    except Exception as e:
        print("   (absent : %s)" % e)
        continue
    p = im.load()
    pts = []
    for y in range(45, 100):
        for x in range(0, 130):
            r, g, b = p[x, y]
            if (r + g + b) / 3 > 50 and max(r, g, b) - min(r, g, b) < 28 and b >= r - 6:
                pts.append((x, y))
    xs = [a for a, _ in pts]; ys = [b for _, b in pts]
    filet = [x for x in range(im.size[0]) if est_or(p[x, 141])]
    los = [(x, y) for y in range(205, 240) for x in range(505, 575) if est_or(p[x, y])]
    piv = [y for y in range(100, 145) if sum(1 for x in range(525, 560) if est_or(p[x, y])) >= 5]
    mot = [y for y in range(100, 200) if sum(1 for x in range(500, 600) if est_creme(p[x, y])) >= 18]
    print("    trace grise bbox x %d..%d y %d..%d (n=%d)" % (min(xs), max(xs), min(ys), max(ys), len(pts)))
    print("    filet d'or y=141 : %d px, x %d..%d" % (len(filet), min(filet), max(filet)))
    print("    losange bbox x %d..%d y %d..%d" % (min(x for x, _ in los), max(x for x, _ in los),
                                                  min(y for _, y in los), max(y for _, y in los)))
    print("    pivot y %d..%d ; haut du mot y %d ; dégagement %+d px"
          % (min(piv), max(piv), min(mot), min(mot) - max(piv)))
