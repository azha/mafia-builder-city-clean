# m8 — AUTRES RESOLUTIONS (1920 sous chrome) + CONTRASTES de doctrine (>= 4,5:1 petits textes,
# >= 3:1 grands) + l'ASCENSEUR de la liste, qui n'existe pas dans la maquette.
# Controle POSITIF : contraste du titre en or sur le fond de plaque (connu confortable).
# Controle NEGATIF : contraste du district (petit texte gris, le plus bas de l'ecran).
import sys, os
sys.path.insert(0, os.path.dirname(__file__))
from outils import *

print("== m8 : resolutions et contrastes ==")

def est_bord(p):
    r, g, b = p
    return 28 < r < 70 and 36 < g < 80 and 50 < b < 100 and b - r > 18

def mediane_encre(im, boite, pred):
    x0, y0, x1, y1 = boite
    px = im.load(); rs = []; gs = []; bs = []
    for y in range(y0, y1):
        for x in range(x0, x1):
            p = px[x, y]
            if pred(p):
                rs.append(p[0]); gs.append(p[1]); bs.append(p[2])
    if not rs: return None
    med = lambda v: sorted(v)[len(v) // 2]
    return (med(rs), med(gs), med(bs))

print()
print("--- 1. Geometrie, 1920 SOUS CHROME (090/130/131) contre 2400 sous chrome ---")
for cle, chem in [("CAP090-1920", "passe-complete-2026-12-22/090-m1-le-journal-la-rue-1080x1920.png"),
                  ("CAP130-1920", "passe-complete-2026-12-22/130-e01-journal-nominal-1080x1920.png"),
                  ("CAP131-1920", "passe-complete-2026-12-22/131-e01-journal-bas-1080x1920.png")]:
    IMAGES[cle] = chem
    im = ouvrir(cle)
    w, h = im.size
    px = im.load()
    montants = []
    for x in range(w):
        ys = [y for y in range(h) if est_or(px[x, y])]
        if not ys: continue
        best = cur = 1; a = b = ys[0]; ba = bb = a
        for y in ys[1:]:
            if y - b <= 2: b = y; cur = b - a + 1
            else:
                if cur > best: best, ba, bb = cur, a, b
                a = b = y; cur = 1
        if cur > best: best, ba, bb = cur, a, b
        if best > 800: montants.append((x, ba, bb))
    xg, xd = montants[0][0], montants[-1][0]
    yh = min(m[1] for m in montants); yb = max(m[2] for m in montants)
    runs = profil_lignes(im, (xg, yh, xd + 1, yb + 1), est_or, mini=(xd - xg) // 8)
    reglet = [r for r in runs if (r[1] - r[0]) >= 3 and r[2] > 400][0]
    larges = [r for r in runs if r[2] > 450 and r[0] > yh + 400 and r[1] < yb - 10]
    print("   %-12s panneau x %d..%d (larg %d) y %d..%d (haut %d) | bandeau-titre %d px | CTA y %d..%d (haut %d) | pied %d px sous le CTA"
          % (cle, xg, xd, xd - xg, yh, yb, yb - yh, reglet[0] - yh,
             larges[-2][0], larges[-1][1], larges[-1][1] - larges[-2][0], yb - larges[-1][1]))
    # rien hors cadre ? encre non-fond au-dela du cerne lateral
    deborde = 0
    for y in range(yh, yb + 1):
        for x in list(range(0, xg - 3)) + list(range(xd + 4, w)):
            r, g, b = px[x, y]
            if r + g + b > 170: deborde += 1
    print("                 pixels clairs HORS du rect du panneau, a sa hauteur : %d" % deborde)

print()
print("--- 2. ASCENSEUR de liste (EN TROP par rapport a la maquette) ---")
for cle, puits in [("REF125", (50, 825, 1029, 1869)), ("CAP073", (46, 896, 1033, 1931))]:
    im = ouvrir(cle)
    x0, y0, x1, y1 = puits
    # bande verticale juste a l'interieur du bord droit du puits
    px = im.load()
    best = None
    for x in range(x1 - 40, x1 - 2):
        ys = [y for y in range(y0 + 6, y1 - 5) if sum(px[x, y]) / 3.0 > 28]
        if len(ys) > (y1 - y0) * 0.25:
            if best is None: best = [x, x, len(ys)]
            else: best[1] = x; best[2] = max(best[2], len(ys))
    if best:
        c = mediane_fenetre(im, (best[0] + best[1]) // 2, (y0 + y1) // 2, demi=3)
        print("   %-8s ascenseur : x %d..%d (larg %d px), hauteur de la glissiere %d px, RGB %s"
              % (cle, best[0], best[1], best[1] - best[0] + 1, best[2], c))
    else:
        print("   %-8s ascenseur : AUCUN" % cle)

print()
print("--- 3. Contrastes de doctrine (sur l'art reel, pas un gris choisi) ---")
CAS = [
    ("REF125", "titre « Le journal » (grand)",        (307, 514, 762, 573), est_or,                 (80, 540)),
    ("CAP073", "titre « Le journal » (grand)",        (313, 585, 769, 645), est_or,                 (80, 610)),
    ("REF125", "sous-titre de plaque (petit)",        (300, 589, 771, 609), lambda p: est_clair(p, 110), (80, 598)),
    ("CAP073", "sous-titre de plaque (petit)",        (303, 660, 776, 681), lambda p: est_clair(p, 110), (80, 668)),
    ("REF125", "libelle de compteur (petit)",         (143, 761, 938, 775), lambda p: est_clair(p, 95),  (200, 700)),
    ("CAP073", "libelle de compteur (petit)",         (142, 832, 942, 846), lambda p: est_clair(p, 95),  (200, 770)),
    ("REF125", "cartouche de journal (petit, or)",    (119, 886, 959, 906), est_or,                 (540, 1090)),
    ("CAP073", "cartouche de journal (petit, or)",    (112, 958, 968, 979), est_or,                 (540, 1150)),
    ("REF125", "titre de une (grand, serif)",         (119, 959, 930, 990), lambda p: est_clair(p, 150), (540, 1090)),
    ("CAP073", "titre de une (grand, serif)",         (113, 1031, 865, 1062), lambda p: est_clair(p, 150), (540, 1150)),
    ("REF125", "district sous le titre (petit)",      (119, 1070, 400, 1092), lambda p: est_clair(p, 80),  (540, 1090)),
    ("CAP073", "district sous le titre (petit)",      (113, 1142, 400, 1164), lambda p: est_clair(p, 80),  (540, 1150)),
    ("REF125", "libelle du CTA (grand)",              (326, 1935, 749, 1958), est_or,                 (120, 1948)),
    ("CAP073", "libelle du CTA (grand)",              (325, 1999, 751, 2022), est_or,                 (120, 2010)),
    ("REF125", "ligne de pied (petit)",               (104, 2020, 975, 2042), lambda p: est_clair(p, 110), (60, 2030)),
    ("CAP073", "ligne de pied (petit)",               (104, 2079, 976, 2101), lambda p: est_clair(p, 110), (60, 2089)),
]
cache = {}
for cle, nom, boite, pred, fondxy in CAS:
    if cle not in cache: cache[cle] = ouvrir(cle)
    im = cache[cle]
    encre = mediane_encre(im, boite, pred)
    fond = mediane_fenetre(im, fondxy[0], fondxy[1], demi=5)
    if encre is None:
        print("   %-8s %-34s AUCUNE encre trouvee dans %s" % (cle, nom, boite))
        continue
    print("   %-8s %-34s encre %-16s fond %-16s contraste %6.2f:1" % (cle, nom, str(encre), str(fond), contraste(encre, fond)))
