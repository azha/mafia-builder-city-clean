# -*- coding: utf-8 -*-
"""m4 — hauteurs de capitale et SUIVI (letter-spacing) des textes, référence contre capture.

Usage : python3 m4_textes_et_suivi.py <ref140.png> <cap2400.png>

On mesure l'ENCRE : hauteur de la bande d'encre d'une ligne, et sa largeur d'un bout à l'autre.
Deux textes de même contenu et de même hauteur de capitale dont les largeurs diffèrent ne
diffèrent que par le suivi (ou la chasse) — on sépare les deux en mesurant aussi le GAP moyen
entre taches d'encre consécutives.

Contrôle POSITIF : « La filière » (letter-spacing .2em) et « Injecter, puis accrocher une étape »
(aucun letter-spacing) doivent sortir ÉGAUX — même contenu, même police embarquée.
Contrôle NÉGATIF : deux textes de contenus différents (la note du pied) ne sont PAS comparés.
Repère : offset CAP − REF = +70,5 px pour tout ce qui précède .elast (m1).
"""
from outils import ouvrir, etendue_x, bandes_encre, css, argv, f_cap, f_ref, l_vers_capture, K_X

ref = ouvrir(argv(1, f_ref("ref-140-1080.png")), "REF140")
cap = ouvrir(argv(2, f_cap("E10_Filire_1080x2400.png")), "CAP2400")

# (libellé, CSS letter-spacing, bande y REF, bande y CAP, fenêtre x)
T = [("titre « La filière »          (.2em)", (505, 566), (576, 637), (60, 1020)),
     ("sous-titre VOUS N’EN…        (.34em)", (585, 611), (656, 682), (60, 1020)),
     ("label « ÉTAPES »             (.16em)", (753, 779), (824, 850), (60, 350)),
     ("chiffre « 00 » fenêtre 1     (.06em)", (696, 744), (767, 815), (60, 350)),
     ("eyebrow PAR OÙ ÇA COMMENCE   (.19em)", (1672, 1702), (1714, 1744), (60, 1020)),
     ("titre .pann « Injecter… »     (aucun)", (1717, 1773), (1759, 1815), (60, 1020)),
     ("italique « Votre planque… »   (aucun)", (1178, 1218), (1233, 1273), (60, 1020)),
     ("HUD « ARGENT »       (chrome)", (36, 64), (21, 50), (18, 400)),
     ("HUD « CHALEUR »      (chrome)", (164, 192), (151, 180), (420, 660))]

print("\n  Largeurs comparées APRÈS correction du repère en X (×%.5f, cf. m7 §1)." % K_X)
print("  %-38s %18s %18s %9s %8s" % ("texte", "REF (x0..x1, larg)", "CAP (x0..x1, larg)", "Δ larg", "Δ %"))
for nom, (ra, rb), (ca, cb), (x0, x1) in T:
    a = etendue_x(ref, ra, rb, x0, x1, seuil=25)
    b = etendue_x(cap, ca, cb, x0, x1, seuil=25)
    attendu = l_vers_capture(a[2])   # la référence est rendue à 298/300 (m7 §1)
    d = b[2] - attendu
    print("  %-38s %18s %18s %9.1f %7.1f%%"
          % (nom, "%d..%d %d" % a, "%d..%d %d" % b, d, 100.0 * d / attendu))

print("\n== hauteur d'encre des mêmes lignes (hauteur de capitale, à l'anticrénelage près) ==")
for nom, (ra, rb), (ca, cb), (x0, x1) in T:
    ba = bandes_encre(ref, x0, x1, ra, rb, seuil=25, mini=2)
    bb = bandes_encre(cap, x0, x1, ca, cb, seuil=25, mini=2)
    ha = (max(y for _, y in ba) - min(y for y, _ in ba) + 1) if ba else 0
    hb = (max(y for _, y in bb) - min(y for y, _ in bb) + 1) if bb else 0
    print("  %-38s REF %3d px (%.1f CSS)   CAP %3d px (%.1f CSS)   Δ %+d px"
          % (nom, ha, css(ha), hb, css(hb), hb - ha))


def gap_moyen(im, y0, y1, x0, x1, seuil=30):
    px = im.load()
    col = []
    for x in range(x0, x1):
        vals = [sum(px[x, y][:3]) / 3 for y in range(y0, y1)]
        bg = sorted(vals)[len(vals) // 4]
        col.append(1 if any(v > bg + seuil for v in vals) else 0)
    runs, cur = [], None
    for i, c in enumerate(col):
        if c:
            cur = [i, i] if cur is None else [cur[0], i]
        else:
            if cur:
                runs.append(tuple(cur))
            cur = None
    if cur:
        runs.append(tuple(cur))
    gaps = [runs[i + 1][0] - runs[i][1] - 1 for i in range(len(runs) - 1)]
    larg = [r[1] - r[0] + 1 for r in runs]
    return len(runs), (sum(larg) / len(larg)), (sum(gaps) / len(gaps) if gaps else 0)

print("\n== suivi : largeur moyenne des taches d'encre vs écart moyen entre elles ==")
print("  (si la tache est la même et l'écart plus petit, c'est le SUIVI qui manque, pas la chasse)")
for nom, (ra, rb), (ca, cb), (x0, x1) in T:
    na, la, ga = gap_moyen(ref, ra, rb, x0, x1)
    nb, lb, gb = gap_moyen(cap, ca, cb, x0, x1)
    print("  %-38s REF n=%2d tache %5.2f écart %5.2f | CAP n=%2d tache %5.2f écart %5.2f | Δécart %+.2f px = %+.2f CSS"
          % (nom, na, la, ga, nb, lb, gb, gb - ga, css(gb - ga)))


def encre(im, y0, y1, x0, x1, seuil=30):
    """Aire d'encre : nombre de pixels au-dessus du fond local. Proxy de la GRAISSE."""
    px = im.load()
    n = 0
    for x in range(x0, x1):
        vals = [sum(px[x, y][:3]) / 3 for y in range(y0, y1)]
        bg = sorted(vals)[len(vals) // 4]
        n += sum(1 for v in vals if v > bg + seuil)
    return n

print("\n== graisse : aire d'encre à contenu et hauteur de capitale égaux ==")
print("  (seuls les textes de CONTENU identique sont comparables ; le reste est marqué n/c)")
for nom, (ra, rb), (ca, cb), (x0, x1) in T:
    na = encre(ref, ra, rb, x0, x1)
    nb = encre(cap, ca, cb, x0, x1)
    print("  %-38s REF %6d px  CAP %6d px  Δ %+6.1f %%" % (nom, na, nb, 100.0 * (nb - na) / na))
