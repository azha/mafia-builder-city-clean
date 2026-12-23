# -*- coding: utf-8 -*-
"""m3 — aplats, jetons de couleur, et les deux effets suspects (voile des compteurs, lueur du cerne).

Usage : python3 m3_couleurs_et_effets.py <ref140.png> <cap2400.png>

Contrôle POSITIF : le chiffre des compteurs doit valoir #7fd4d9 et l'or du cerne #b08d3e,
jetons recopiés de la CSS — dans la référence COMME dans la capture.
Contrôle NÉGATIF : le fond de `.elast` (#0d0f10) et celui de `.pann` (#111823) ne doivent PAS
se confondre ; un instrument qui les trouve égaux ne discrimine pas.
Repères : haut du cerne REF 453,0 / CAP 523,5 (m1) ⇒ offset +70,5 px pour les blocs du haut.
"""
from outils import ouvrir, mediane, css, argv, contraste, f_cap, f_ref

OFF = 70.5  # CAP − REF, haut des blocs (m1)
ref = None
print("== images ouvertes ==")
ref = ouvrir(argv(1, f_ref("ref-140-1080.png")), "REF140")
cap = ouvrir(argv(2, f_cap("E10_Filire_1080x2400.png")), "CAP2400")

print("\n== aplats appariés (médiane d'une fenêtre 13x13, ≥3 px de tout bord) ==")
ECH = [("fond .enseigne  (#0b111b/0d131e)", (120, 500), (120, 571)),
       ("fond .fen       (#0a0e16)", (100, 720), (100, 791)),
       ("fond .elast     (#0d0f10)", (540, 950), (540, 1020)),
       ("fond .pann      (#111823)", (540, 1900), (540, 1908)),
       ("fond .cta6      (#16191b)", (200, 2000), (200, 2010)),
       ("chiffre 00      (#7fd4d9)", (176, 720), (175, 791)),
       ("or du cerne     (#b08d3e)", (22, 1300), (19, 1340))]
for nom, (rx, ry), (cx, cy) in ECH:
    r = 0 if "cerne" in nom else 4   # le cerne fait 1 px CSS : une fenêtre 13x13 y mêlerait ses deux bords
    a, b = mediane(ref, rx, ry, r), mediane(cap, cx, cy, r)
    d = tuple(b[i] - a[i] for i in range(3))
    tag = "ÉGAL" if max(abs(v) for v in d) <= 6 else "ÉCART"
    print("  %-34s REF %-15s CAP %-15s Δ %-16s %s" % (nom, a, b, d, tag))

print("\n  CONTRÔLE POSITIF — jetons recopiés de la CSS :")
print("    #7fd4d9 =", (127, 212, 217), " mesuré REF", mediane(ref, 176, 720, 2), " CAP", mediane(cap, 175, 791, 2))
print("    #b08d3e =", (176, 141, 62), " mesuré REF", mediane(ref, 21, 1300, 0), " CAP", mediane(cap, 19, 1340, 0))
print("  CONTRÔLE NÉGATIF — .elast vs .pann dans la MÊME image (doivent différer) :")
print("    REF", mediane(ref, 540, 950, 4), "vs", mediane(ref, 540, 1900, 4),
      " | CAP", mediane(cap, 540, 1020, 4), "vs", mediane(cap, 540, 1908, 4))

print("\n== effet 1 — l'intérieur d'une fenêtre de compteur (profil X sur la ligne du 00) ==")
print("  la CSS ne pose qu'un voile rentrant uniforme : box-shadow:inset 0 0 10px #7fd4d91f")
pr, pc = ref.load(), cap.load()
print("  %6s %-18s %-18s" % ("x", "REF140 y=720", "CAP2400 y=791"))
for x in range(56, 360, 14):
    print("  %6d %-18s %-18s" % (x, pr[x, 720], pc[x, 791]))

print("\n  amplitude bord→centre du voile, hors chiffre (x=70 vs x=120) :")
for nom, p, y in (("REF140", pr, 720), ("CAP2400", pc, 791)):
    a, b = p[70, y], p[120, y]
    print("    %-8s bord %s  centre %s  Δlum %+.1f" % (nom, a, b, sum(b) / 3 - sum(a) / 3))

print("\n== effet 2 — ce qui occupe les 5 px CSS entre le bord du panneau et le cerne ==")
print("  (bande gauche, mi-hauteur du panneau ; la CSS n'y met que le fond de .bln6)")
print("  %6s %-18s %-18s %8s" % ("x", "REF140 y=1300", "CAP2400 y=1340", "Δ lum"))
for x in range(2, 20, 2):
    a, b = pr[x, 1300], pc[x, 1340]
    print("  %6d %-18s %-18s %8.1f" % (x, a, b, sum(b) / 3 - sum(a) / 3))
print("  famille de teinte : REF bleu (b>r) / CAP ?  —  REF b−r = %d ; CAP b−r = %d"
      % (pr[12, 1300][2] - pr[12, 1300][0], pc[12, 1340][2] - pc[12, 1340][0]))

print("\n== contrastes des textes principaux (WCAG, sur l'art réel) ==")
T = [("titre La filière / fond .enseigne", (420, 530), (120, 500), (420, 601), (120, 571)),
     ("sous-titre / fond .enseigne", (300, 598), (120, 500), (300, 669), (120, 571)),
     ("label ÉTAPES / fond .fen", (170, 766), (100, 720), (170, 837), (100, 791)),
     ("italique .rien / fond .elast", (420, 1196), (540, 950), (420, 1253), (540, 1020))]
for nom, (ex, ey), (fx, fy), (ex2, ey2), (fx2, fy2) in T:
    pxr, pxc = ref.load(), cap.load()
    er = max((pxr[x, y] for x in range(ex - 25, ex + 25) for y in range(ey - 6, ey + 6)), key=sum)
    ec = max((pxc[x, y] for x in range(ex2 - 25, ex2 + 25) for y in range(ey2 - 6, ey2 + 6)), key=sum)
    fr, fc = mediane(ref, fx, fy, 4), mediane(cap, fx2, fy2, 4)
    print("  %-36s REF %.2f:1   CAP %.2f:1" % (nom, contraste(er, fr), contraste(ec, fc)))


print("\n== géométrie horizontale du cerne et du panneau (contrôle positif de largeur) ==")
def bornes_or(im, y):
    from outils import est_or
    p = im.load()
    xs = [x for x in range(im.size[0]) if est_or(p[x, y])]
    return (min(xs), max(xs), max(xs) - min(xs) + 1) if xs else None
for nom, im, y in (("REF140", ref, 1300), ("CAP2400", cap, 1340)):
    b = bornes_or(im, y)
    print("  %-8s cerne x %d..%d  largeur %d px = %.1f px CSS" % (nom, b[0], b[1], b[2], css(b[2])))
print("  attendu CSS : 300 − 2×5 (inset) = 290 px CSS de bord extérieur à bord extérieur")

print("\n== effet 1 bis — profil VERTICAL dans une fenêtre de compteur (x=100, hors chiffre) ==")
pr2, pc2 = ref.load(), cap.load()
print("  %8s %-18s | %8s %-18s" % ("y REF", "REF140", "y CAP", "CAP2400"))
for k in range(0, 112, 7):
    yr, yc = 681 + k, 752 + k
    print("  %8d %-18s | %8d %-18s" % (yr, pr2[100, yr], yc, pc2[100, yc]))

print("\n== fond du panneau DANS le cerne, en 4 points, loin de tout bloc ==")
INT = [("entre enseigne et compteurs", (30, 663), (30, 733)),
       ("entre compteurs et .elast", (30, 808), (30, 880)),
       ("entre .elast et .pann", (30, 1630), (30, 1670)),
       ("entre .pann et le CTA", (30, 1935), (30, 1945))]
pire = 0
for nom, (rx, ry), (cx, cy) in INT:
    a, b = mediane(ref, rx, ry, 3), mediane(cap, cx, cy, 3)
    d = tuple(b[i] - a[i] for i in range(3))
    pire = max(pire, max(abs(v) for v in d))
    print("  %-30s REF %-15s CAP %-15s Δ %s" % (nom, a, b, d))
print("  écart maximal sur les 4 points et les 3 canaux : %d/255 ⇒ le FOND du panneau est ÉGAL" % pire)

print("\n== effet 2 bis — AMPLITUDE de la lueur extérieure du cerne, à distances CSS APPARIÉES ==")
print("  La référence et la capture n'ont pas la même origine en X (bordure du `.tel`, cf. m7 §1) :")
print("  on indexe donc le profil par la DISTANCE au bord intérieur du cerne, en px CSS.")
print("  Bord extérieur du cerne : REF x=21 / CAP x=18 (gauche) ; REF x=1058 / CAP x=1061 (droite).")
print("  La CSS pose `box-shadow: inset 0 0 0 1px #0b1016, 0 0 12px #b08d3e26` : la lueur est DEHORS.")
pr3, pc3 = ref.load(), cap.load()
for cote, xr0, xc0, sens in (("gauche", 21, 18, -1), ("droite", 1058, 1061, +1)):
    print("  — côté %s —" % cote)
    print("    %8s %-18s %-18s %8s" % ("d (CSS)", "REF140 y=1300", "CAP2400 y=1340", "Δ lum"))
    base_r = base_c = None
    for d_css in (0.5, 1.0, 1.5, 2.0, 2.5, 3.0, 3.5, 4.0):
        dx = int(round(d_css * 3.6))
        a, b = pr3[xr0 + sens * dx, 1300], pc3[xc0 + sens * dx, 1340]
        print("    %8.1f %-18s %-18s %8.1f" % (d_css, a, b, sum(b) / 3 - sum(a) / 3))
    # témoin « sans lueur » : 5 px CSS DEDANS le cerne
    ir, ic = pr3[xr0 - sens * 18, 1300], pc3[xc0 - sens * 18, 1340]
    print("    témoin 5 CSS DEDANS (pas de lueur) : REF %s  CAP %s" % (ir, ic))
    for d_css in (1.0, 2.0, 3.0, 4.0):
        dx = int(round(d_css * 3.6))
        a, b = pr3[xr0 + sens * dx, 1300], pc3[xc0 + sens * dx, 1340]
        da = tuple(a[i] - ir[i] for i in range(3))
        db = tuple(b[i] - ic[i] for i in range(3))
        rap = ["%.1f" % (db[i] / da[i]) if da[i] >= 3 else "n/s" for i in range(3)]
        print("    amplitude à %.0f CSS : REF Δ%s  CAP Δ%s  rapport %s   (n/s = REF < 3/255)"
              % (d_css, da, db, rap))
