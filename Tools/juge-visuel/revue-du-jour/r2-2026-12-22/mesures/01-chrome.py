#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Juge visuel ⊥ — ecran (16) La Revue du jour — r2 2026-12-22
01 — bandeau haut : bande opaque ou non, medaillon de chaleur, hauteurs de
capitale et couleurs des trois blocs de texte.

CONTROLE POSITIF  : largeur 1080 px partout ; centre x du medaillon = 539,5 dans
                    la reference comme dans les quatre captures ; couleur de l'or
                    du montant et du gris du label, attendues EGALES.
CONTROLE NEGATIF  : hauteur de capitale du montant, qu'on sait differente.
Repere d'echelle  : les deux images font 1080 px de large ; toute grandeur du
                    bandeau est donc comparable en px bruts (le bandeau est
                    ancre en haut, identique en 1080x1920 et en 1080x2400 —
                    verifie plus bas).
"""
from PIL import Image

from pathlib import Path

# Racine du depot deduite de l'emplacement du script : aucun chemin personnel
# n'est ecrit dans ce depot public.
RACINE = Path(__file__).resolve().parents[5]
D = str(RACINE / "Tools" / "juge-visuel" / "revue-du-jour") + "/"
P = str(RACINE / "Tools" / "juge-visuel" / "passe-complete-2026-12-22") + "/"
REFF = D + "reference-1080x2102.png"


CAPS = [
    ("034 comptoir-vide 2400", P + "034-revue-du-jour-comptoir-vide-1080x2400.png"),
    ("026 planche 2400", P + "026-la-revue-du-jour-1080x2400.png"),
    ("080 m6 2400", P + "080-m6-la-revue-du-jour-1080x2400.png"),
    ("080 m6 1920", P + "080-m6-la-revue-du-jour-1080x1920.png"),
]


def lum(p):
    return 0.2126 * p[0] + 0.7152 * p[1] + 0.0722 * p[2]


def est_or(p):
    return p[0] > 140 and p[1] > 100 and p[2] < 120 and p[0] - p[2] > 55


def anneau(im):
    """bbox de l'anneau or du medaillon, en ignorant les rangees pleine largeur
    (le lisere du bandeau, qui est or lui aussi)."""
    px = im.load()
    xs, ys = [], []
    for y in range(0, 320):
        row = [x for x in range(380, 700) if est_or(px[x, y])]
        if len(row) > 60:
            continue
        for x in row:
            xs.append(x)
            ys.append(y)
    return (min(xs), min(ys), max(xs), max(ys))


def lisere(im):
    """rangee ou >= 300 des 540 colonnes paires sont 'or' : le filet du bandeau."""
    px = im.load()
    for y in range(0, 400):
        n = sum(1 for x in range(0, im.width, 2) if est_or(px[x, y]))
        if n >= 300:
            return y, n
    return None, 0


def bas_du_bandeau(im):
    """premiere rangee ou la luminance a x=20 saute de plus de 40 : la limite
    basse d'une bande opaque posee sur le decor. None = pas de marche."""
    px = im.load()
    for y in range(5, 400):
        if lum(px[700, y + 2]) - lum(px[700, y - 1]) > 40:
            return y, round(lum(px[700, y - 1]), 1), round(lum(px[700, y + 2]), 1)
    return None


def rugosite(im, x0, y0, x1, y1):
    """plus grand saut horizontal de luminance dans la fenetre : un trait pose
    sur un aplat le fait bondir, un degrade lisse non."""
    px = im.load()
    return round(max(abs(lum(px[x, y]) - lum(px[x - 1, y]))
                     for y in range(y0, y1) for x in range(x0 + 1, x1)), 1)


def lignes(im, x0, x1, y0, y1, seuil, mini=2):
    """runs de rangees ou >= mini px depassent `seuil` en luminance."""
    px = im.load()
    out, cur = [], None
    for y in range(y0, y1):
        n = sum(1 for x in range(x0, x1) if lum(px[x, y]) > seuil)
        if n >= mini:
            cur = [y, y] if cur is None else [cur[0], y]
        else:
            if cur:
                out.append((cur[0], cur[1], cur[1] - cur[0] + 1))
            cur = None
    if cur:
        out.append((cur[0], cur[1], cur[1] - cur[0] + 1))
    return out


def etendue(im, x0, x1, y0, y1, seuil):
    px = im.load()
    xs = [x for x in range(x0, x1) if any(lum(px[x, y]) > seuil for y in range(y0, y1))]
    return (xs[0], xs[-1], xs[-1] - xs[0] + 1) if xs else None


def p98(im, x0, y0, x1, y1):
    px = im.load()
    v = sorted((px[x, y] for y in range(y0, y1) for x in range(x0, x1)), key=lum)
    return v[int(len(v) * 0.98)]


def med(im, x0, y0, x1, y1):
    px = im.load()
    v = sorted((px[x, y] for y in range(y0, y1) for x in range(x0, x1)), key=lum)
    return v[len(v) // 2]


print("=== 01-chrome ===")
R = Image.open(REFF).convert("RGB")
print("REFERENCE", REFF.split("/")[-1], R.size)
assert R.width == 1080
b = anneau(R)
print("  medaillon : bbox", b, "diam x", b[2] - b[0] + 1, "diam y", b[3] - b[1] + 1,
      "centre x", (b[0] + b[2]) / 2, "centre y", (b[1] + b[3]) / 2)
print("  filet or pleine largeur :", lisere(R), "  marche basse du bandeau :", bas_du_bandeau(R))
print("  bloc gauche (x40-300, seuil 130) :", lignes(R, 40, 300, 30, 140, 130, 3))
print("  bloc droit  (x760-1050, seuil 150) :", lignes(R, 760, 1050, 20, 160, 150))
print("  'P' de Plein (x777-783, fut de la capitale) :", lignes(R, 777, 783, 40, 160, 150, 1))
print("  HAUTEURS DE CAPITALE isolees sur une lettre sans jambage :")
print("    'A' d'ARGENT (x47-70) :", lignes(R, 47, 70, 35, 70, 120, 1),
      "   'O' de JOUR (x897-915) :", lignes(R, 897, 915, 35, 75, 120, 1))
print("    (le run 42-66 de 'JOUR 12' inclut la jambe du J : il ne donne PAS la"
      " hauteur de capitale)")
print("  etendue ARGENT :", etendue(R, 30, 350, 42, 62, 120),
      " montant :", etendue(R, 30, 350, 77, 117, 130),
      " JOUR :", etendue(R, 820, 1060, 42, 62, 120))
print("  couleurs : or du montant", p98(R, 45, 75, 290, 120),
      " label ARGENT", p98(R, 45, 38, 200, 65),
      " serif du moment", p98(R, 760, 75, 1050, 130))
print("  fond du bandeau (x700-900, y10-130) mediane :", med(R, 700, 10, 900, 130),
      "   decor juste dessous (y150-210) :", med(R, 700, 150, 900, 210))

for nom, f in CAPS:
    C = Image.open(f).convert("RGB")
    print("CAPTURE", nom, f.split("/")[-1], C.size)
    assert C.width == 1080
    b = anneau(C)
    print("  medaillon : bbox", b, "diam x", b[2] - b[0] + 1,
          "centre x", (b[0] + b[2]) / 2)
    print("  filet or pleine largeur :", lisere(C), "  marche basse du bandeau :", bas_du_bandeau(C))
    print("  bloc gauche (x30-230, seuil 130) :", lignes(C, 30, 230, 15, 115, 130, 3))
    print("  bloc droit  (x880-1050, seuil 150) :", lignes(C, 880, 1050, 10, 120, 150))
    print("  etendue ARGENT :", etendue(C, 30, 350, 28, 45, 120),
          " montant :", etendue(C, 60, 350, 71, 97, 130),
          " JOUR :", etendue(C, 900, 1060, 29, 48, 120))
    print("    'A' d'ARGENT (x45-66) :", lignes(C, 45, 66, 20, 55, 120, 1),
          "   'O' de JOUR (x965-980) :", lignes(C, 965, 980, 20, 60, 120, 1))
    print("  couleurs : or du montant", p98(C, 45, 65, 220, 100),
          " label ARGENT", p98(C, 35, 24, 160, 48),
          " serif du moment", p98(C, 900, 62, 1050, 102))
    print("  fond du bandeau (x700-900, y10-130) mediane :", med(C, 700, 10, 900, 130),
          "   decor juste dessous (y150-210) :", med(C, 700, 150, 900, 210))
    print("  fioriture a gauche du montant : rugosite (x2-40) — CAPTURE y55-85 :",
          rugosite(C, 2, 55, 40, 85), " / CAPTURE y100-130 (temoin vide) :",
          rugosite(C, 2, 100, 40, 130), " / REFERENCE y60-110 (homologue) :",
          rugosite(R, 2, 60, 40, 110))
    pxc = C.load()
    tr = [(x, y) for y in range(50, 95) for x in range(0, 56) if lum(pxc[x, y]) > 45]
    print("  fioriture : bbox des px lum>45 (fond navy ~21) x",
          min(t[0] for t in tr), "-", max(t[0] for t in tr), " y",
          min(t[1] for t in tr), "-", max(t[1] for t in tr), " n =", len(tr),
          " (commence au bord x=0 de l'ecran)")
