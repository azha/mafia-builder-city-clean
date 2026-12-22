# -*- coding: utf-8 -*-
"""m7 — trois vérifications ponctuelles : bords des compteurs (réf vs jeu), espace avant le
point-virgule français dans le texte servi, et contenu des médaillons du dock.

Usage : python3 m7_divers.py <ref140.png> <cap2400.png>
"""
from outils import ouvrir, css, argv, f_cap, f_ref, x_vers_capture, K_X
ref = ouvrir(argv(1, f_ref("ref-140-1080.png")), "REF140")
cap = ouvrir(argv(2, f_cap("E10_Filire_1080x2400.png")), "CAP2400")

def bords_verticaux(im, y):
    p = im.load(); col = []
    for x in range(0, 1080):
        r, g, b = p[x, y]
        col.append(1 if (b - r > 8 and 35 < b < 115 and g >= r) else 0)
    runs, cur = [], None
    for i, c in enumerate(col):
        if c: cur = [i, i] if cur is None else [cur[0], i]
        else:
            if cur: runs.append(tuple(cur)); cur = None
    if cur: runs.append(tuple(cur))
    return [r[0] for r in runs if r[1] - r[0] <= 6]

print("\n== 1. bords verticaux des trois fenêtres de compteur ==")
print("  CONTRÔLE DU REPÈRE EN X : la référence est rendue dans un `.tel` BORDÉ de 1 px, donc")
print("  son écran fait 298 px CSS et non 300. x_cap = (x_ref − 3,6) × %0.5f." % K_X)
a = [x for x in bords_verticaux(ref, 735) if 10 < x < 1070]   # hors bordure du `.tel` (0 et 1077)
b = bords_verticaux(cap, 806)
print("  REF140  x :", a)
print("  CAP2400 x :", b)
if len(a) == len(b):
    pred = [x_vers_capture(x) for x in a]
    print("  REF projetée dans le repère de la capture :", ["%.1f" % v for v in pred])
    print("  Δ résiduel (px) :", ["%+.1f" % (b[i] - pred[i]) for i in range(len(a))],
          " max %.1f px = %.2f px CSS" % (max(abs(b[i] - pred[i]) for i in range(len(a))),
                                          css(max(abs(b[i] - pred[i]) for i in range(len(a))))))
    print("  (sans la transformation, l'écart dériverait linéairement de %+d à %+d px)"
          % (b[0] - a[0], b[-1] - a[-1]))

print("\n== 2. espace avant le « ; » dans la 1re ligne de .pann small (capture) ==")
# bandes d'encre colonne par colonne sur la 1re ligne du petit texte
def taches(im, y0, y1, x0, x1, seuil=30):
    p = im.load(); col = []
    for x in range(x0, x1):
        vals = [sum(p[x, y][:3]) / 3 for y in range(y0, y1)]
        bg = sorted(vals)[len(vals) // 4]
        col.append(1 if any(v > bg + seuil for v in vals) else 0)
    runs, cur = [], None
    for i, c in enumerate(col):
        if c: cur = [i + x0, i + x0] if cur is None else [cur[0], i + x0]
        else:
            if cur: runs.append(tuple(cur)); cur = None
    if cur: runs.append(tuple(cur))
    return runs
r = taches(cap, 1832, 1858, 80, 1000)
gaps = sorted(((r[i + 1][0] - r[i][1] - 1), r[i][1]) for i in range(len(r) - 1))
print("  nombre de taches :", len(r))
print("  5 plus grands écarts (px, x de fin de la tache de gauche) :", gaps[-5:])
print("  écart médian (= espace-mot) :", gaps[len(gaps) // 2][0], "px")

print("\n== 3. médaillons du dock : portent-ils un glyphe ? ==")
p = cap.load()
for i, cx in enumerate((257, 445, 632, 820)):
    vals = [sum(p[x, y][:3]) / 3 for y in range(2185, 2290) for x in range(cx - 45, cx + 46)]
    bg = sorted(vals)[len(vals) // 2]
    clair = sum(1 for v in vals if v > bg + 25)
    print("  médaillon %d (x≈%d) : fond médian %.1f ; pixels > fond+25 : %d" % (i + 1, cx, bg, clair))

print("\n== 4. bande de décor entre la barre et le panneau (hors panneau) ==")
# REF : barre bas ~ y 215, panneau haut 434 | CAP : barre bas ~ y 225, panneau haut 505
for nom, im, y0, y1 in (("REF140", ref, 250, 420), ("CAP2400", cap, 270, 490)):
    p = im.load()
    vals = [p[x, y] for y in range(y0, y1, 3) for x in range(10, 1070, 5)]
    n = len(vals)
    moy = tuple(sum(v[i] for v in vals) / n for i in range(3))
    lum = [sum(v) / 3 for v in vals]
    lum.sort()
    print("  %-8s y %d..%d  moyenne RGB (%.1f, %.1f, %.1f)  lum médiane %.1f  p5 %.1f  p95 %.1f  (contraste interne %.1f)"
          % (nom, y0, y1, moy[0], moy[1], moy[2], lum[n // 2], lum[n // 20], lum[19 * n // 20],
             lum[19 * n // 20] - lum[n // 20]))
