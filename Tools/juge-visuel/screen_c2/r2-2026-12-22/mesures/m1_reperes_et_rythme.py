# -*- coding: utf-8 -*-
"""m1 — correspondance des repères (échelle, offset) + rythme vertical des blocs.

Usage : python3 m1_reperes_et_rythme.py <ref140.png> <ref137.png> <cap2400.png> <cap1920.png>

Contrôle POSITIF  : la hauteur du cerne de la référence doit valoir 451 px CSS
                    (.bln6 height:462px − 2×inset 5px − 2×½bordure 1px) — grandeur connue d'avance.
Contrôle NÉGATIF  : la hauteur du cerne de la capture 1920 doit, elle, DIFFÉRER de celle du 2400
                    (le panneau s'étire) ; un instrument qui les trouve égales ne mesure rien.
"""
import sys
from outils import ouvrir, lignes_or, bordures_bleues, css, argv, f_cap, f_ref

IM = [("REF140", argv(1, f_ref("ref-140-1080.png"))),
      ("REF137", argv(2, f_ref("ref-137-1080.png"))),
      ("CAP2400", argv(3, f_cap("E10_Filire_1080x2400.png"))),
      ("CAP1920", argv(4, f_cap("E10_Filire_1080x1920.png")))]

print("== images ouvertes ==")
imgs = {n: ouvrir(p, n) for n, p in IM}

print("\n== lignes OR (bordures du canon) ==")
oro = {}
for n, im in imgs.items():
    # seuil 450 : le filet d'or du chrome (372 px) n'est PAS une bordure du panneau
    oro[n] = lignes_or(im, seuil=450)
    print(" ", n, oro[n])

print("\n== lignes de BORDURE #2a3648 ==")
bb = {}
for n, im in imgs.items():
    bb[n] = bordures_bleues(im)
    print(" ", n, bb[n])


def centre(run):
    return (run[0] + run[1]) / 2.0


print("\n== repères : cerne (1re et dernière bande or pleine largeur) ==")
rep = {}
for n in imgs:
    haut, bas = oro[n][0], oro[n][-1]
    rep[n] = (centre(haut), centre(bas))
    h = rep[n][1] - rep[n][0]
    print("  %-8s cerne haut y=%.1f  bas y=%.1f  hauteur %.1f px = %.1f px CSS"
          % (n, rep[n][0], rep[n][1], h, css(h)))

print("\n  CONTRÔLE POSITIF — REF140 attendu 451,0 px CSS (462 − 10 − 1) : écart %.2f px CSS"
      % (css(rep["REF140"][1] - rep["REF140"][0]) - 451.0))
print("  CONTRÔLE POSITIF — REF137 doit valoir exactement REF140 (même .bln6 462px) : écart %.2f px"
      % ((rep["REF137"][1] - rep["REF137"][0]) - (rep["REF140"][1] - rep["REF140"][0])))
print("  CONTRÔLE NÉGATIF — CAP1920 vs CAP2400, hauteurs de cerne : %.1f vs %.1f px (doivent DIFFÉRER)"
      % (rep["CAP1920"][1] - rep["CAP1920"][0], rep["CAP2400"][1] - rep["CAP2400"][0]))

print("\n== rythme vertical : offsets depuis le HAUT du cerne, en px CSS ==")
# (étiquette, source, index) ; 'or' = bandes or, 'bl' = bandes de bordure bleue
PLAN = {
    "REF140":  [("enseigne bord haut", "bl", 1), ("enseigne filet or bas", "or", 1),
                ("compteurs bord haut", "bl", 2), ("compteurs bord bas", "bl", 3),
                ("elast bord haut", "bl", 4), ("elast bord bas", "bl", 5),
                ("pann bord haut", "bl", 6), ("pann bord bas", "bl", 7),
                ("CTA bord haut", "or", 2), ("CTA bord bas", "or", 3)],
    "CAP2400": [("enseigne bord haut", "bl", 0), ("enseigne filet or bas", "or", 1),
                ("compteurs bord haut", "bl", 2), ("compteurs bord bas", "bl", 3),
                ("elast bord haut", "bl", 4), ("elast bord bas", "bl", 5),
                ("pann bord haut", "bl", 6), ("pann bord bas", "bl", 7),
                ("CTA bord haut", "or", 2), ("CTA bord bas", "or", 3)],
    "CAP1920": [("enseigne bord haut", "bl", 0), ("enseigne filet or bas", "or", 1),
                ("compteurs bord haut", "bl", 1), ("compteurs bord bas", "bl", 2),
                ("elast bord haut", "bl", 3), ("elast bord bas", "bl", 4),
                ("pann bord haut", "bl", 5), ("pann bord bas", "bl", 6),
                ("CTA bord haut", "or", 2), ("CTA bord bas", "or", 3)],
}
vals = {}
for n, plan in PLAN.items():
    src = {"or": oro[n], "bl": bb[n]}
    vals[n] = {}
    for lib, s, i in plan:
        try:
            vals[n][lib] = centre(src[s][i]) - rep[n][0]
        except IndexError:
            vals[n][lib] = None

print("  %-24s %10s %10s %8s | %10s %8s" % ("repère", "REF140", "CAP2400", "Δ CSS", "CAP1920", "Δ CSS"))
for lib, _, _ in PLAN["REF140"]:
    a, b, c = vals["REF140"][lib], vals["CAP2400"][lib], vals["CAP1920"][lib]
    print("  %-24s %10.1f %10.1f %8.2f | %10.1f %8.2f"
          % (lib, css(a), css(b), css(b - a), css(c), css(c - a)))

print("\n== hauteurs de blocs (px CSS) ==")
for lib, h, b_ in [("enseigne (bord haut→filet or)", "enseigne bord haut", "enseigne filet or bas"),
                   ("compteurs", "compteurs bord haut", "compteurs bord bas"),
                   ("elast", "elast bord haut", "elast bord bas"),
                   ("pann", "pann bord haut", "pann bord bas"),
                   ("CTA", "CTA bord haut", "CTA bord bas")]:
    a = vals["REF140"][b_] - vals["REF140"][h]
    b = vals["CAP2400"][b_] - vals["CAP2400"][h]
    c = vals["CAP1920"][b_] - vals["CAP1920"][h]
    print("  %-30s REF140 %6.1f  CAP2400 %6.1f (Δ %+.2f)  CAP1920 %6.1f (Δ %+.2f)"
          % (lib, css(a), css(b), css(b - a), css(c), css(c - a)))
