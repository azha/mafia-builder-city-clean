#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""04 — Hauteurs de CAPITALE (glyphe par glyphe) et couleurs d'encre.

Methode hauteur : dans une bande nommee par 03, on decoupe les colonnes en
glyphes ; on imprime les n premiers glyphes avec leur bbox. On compare ensuite
une MAJUSCULE a sa MAJUSCULE homologue (meme lettre quand c'est possible).

Methode couleur : mediane des 25 % de pixels les plus clairs de la bbox du
glyphe (l'encre), jamais un pixel isole ; pour un aplat, mediane d'une fenetre
prise a >= 3 px de tout bord.

Controle positif : le filet d'or de la plaque de titre (176,141,62) vu par 03
doit ressortir identique ici par la voie « aplat ».
Controle negatif : le fond de la plaque de titre et le filet d'or NE doivent PAS
sortir egaux (sinon l'echantillonneur ne discrimine rien).
"""
import os
from PIL import Image

ICI = os.path.dirname(os.path.abspath(__file__))
JV = os.path.abspath(os.path.join(ICI, "..", "..", ".."))
P = {
    "REF125": os.path.join(JV, "screen_c1", "reference-1080x2102.png"),
    "REF170": os.path.join(JV, "screen_c1", "reference-fraicheurs-1080x2102.png"),
    "CAP2400": os.path.join(JV, "recapture-2026-12-23", "E01_Journal_1080x2400.png"),
    "CAP2400b": os.path.join(JV, "recapture-2026-12-23", "E01_Journal_bas_1080x2400.png"),
}


def runs(vals, tol=1):
    out = []
    for v in vals:
        if out and v - out[-1][1] <= tol:
            out[-1][1] = v
        else:
            out.append([v, v])
    return [tuple(s) for s in out]


def glyphes(im, x0, y0, x1, y1, seuil, n=4):
    px = im.load()
    cols = [x for x in range(x0, x1)
            if sum(1 for y in range(y0, y1) if max(px[x, y]) > seuil) >= 1]
    out = []
    for a, b in runs(cols)[:n]:
        ys = [y for y in range(y0, y1)
              for x in range(a, b + 1) if max(px[x, y]) > seuil]
        if ys:
            out.append((a, b, min(ys), max(ys), max(ys) - min(ys) + 1))
    return out


def encre_mediane(im, x0, y0, x1, y1, seuil):
    """mediane par canal des pixels d'encre (> seuil) de la fenetre"""
    px = im.load()
    pts = [px[x, y] for y in range(y0, y1) for x in range(x0, x1)
           if max(px[x, y]) > seuil]
    if not pts:
        return None, 0
    # garder le quart le plus clair : le coeur du trait, hors frange
    pts.sort(key=lambda p: -(p[0] + p[1] + p[2]))
    coeur = pts[: max(1, len(pts) // 4)]
    med = tuple(sorted(c[i] for c in coeur)[len(coeur) // 2] for i in range(3))
    return med, len(pts)


def aplat(im, cx, cy, d=6):
    px = im.load()
    pts = [px[x, y] for y in range(cy - d, cy + d + 1) for x in range(cx - d, cx + d + 1)]
    return tuple(sorted(c[i] for c in pts)[len(pts) // 2] for i in range(3))


def main():
    ims = {}
    for k, p in P.items():
        im = Image.open(p).convert("RGB")
        ims[k] = im
        print(f"OUVERT {k:9s} {os.path.basename(p):36s} {im.size}")
    print()

    print("== CONTROLE POSITIF / NEGATIF de l'echantillonneur d'aplat ==")
    print("  REF125 filet d'or (540,643) =", aplat(ims["REF125"], 540, 643, 1),
          " fond de plaque (540,500) =", aplat(ims["REF125"], 540, 500))
    print("  CAP2400 filet d'or (540,713)=", aplat(ims["CAP2400"], 540, 713, 1),
          " fond de plaque (540,570) =", aplat(ims["CAP2400"], 540, 570))
    print("  (positif : les deux filets d'or identiques ; negatif : filet != fond)")
    print()

    # (nom, img, x0,y0,x1,y1, seuil, nb glyphes)
    bandes = [
        ("Le journal  — 'L'",            "REF125", 295, 513, 800, 574, 110, 2),
        ("Le journal  — 'L'",            "CAP2400", 295, 585, 800, 645, 110, 2),
        ("sous-titre CE QUI…",           "REF125", 290, 589, 800, 609, 110, 3),
        ("sous-titre CE QUI…",           "CAP2400", 290, 660, 800, 681, 110, 3),
        ("compteur chiffres",            "REF125", 160, 701, 300, 740, 110, 2),
        ("compteur chiffres",            "CAP2400", 150, 772, 300, 811, 110, 2),
        ("compteur libelle A LA UNE",    "REF125", 140, 761, 300, 775, 110, 3),
        ("compteur libelle A LA UNE",    "CAP2400", 140, 832, 300, 846, 110, 3),
        ("nom du journal (caps)",        "REF125", 115, 886, 400, 907, 90, 3),
        ("nom du journal (caps)",        "CAP2400", 115, 961, 400, 983, 90, 3),
        ("titre de carte ligne 1",       "REF125", 115, 957, 400, 991, 90, 3),
        ("titre de carte ligne 1",       "CAP2400", 115, 1032, 400, 1074, 90, 3),
        ("quartier de carte",            "REF125", 115, 1066, 400, 1086, 70, 3),
        ("quartier de carte",            "CAP2400", 115, 1138, 400, 1153, 70, 3),
        ("breve titre 'Un tramway'",     "REF125", 155, 1225, 500, 1262, 90, 3),
        ("breve titre 'Un tramway'",     "CAP2400b", 150, 1810, 500, 1848, 90, 3),
        ("breve quartier 'La Lisiere'",  "REF125", 155, 1262, 500, 1290, 70, 3),
        ("breve quartier 'La Lisiere'",  "CAP2400b", 150, 1849, 500, 1875, 70, 3),
        ("CE MATIN de la breve",         "REF125", 845, 1245, 975, 1272, 110, 3),
        ("CE MATIN de la breve",         "CAP2400b", 845, 1828, 980, 1856, 110, 3),
        ("CTA 'Y PRETER…'",              "REF125", 328, 1928, 760, 1960, 110, 2),
        ("CTA 'Y PRETER…'",              "CAP2400", 328, 1990, 760, 2023, 110, 2),
    ]
    print("== GLYPHES : (x0,x1,y0,y1,hauteur) ==")
    for nom, k, x0, y0, x1, y1, s, n in bandes:
        g = glyphes(ims[k], x0, y0, x1, y1, s, n)
        print(f"  {nom:30s} [{k:8s}] {g}")
    print()

    print("== COULEURS D'ENCRE (mediane du quart le plus clair) ==")
    encres = [
        ("titre 'Le journal'",        "REF125", 300, 513, 780, 574, 110),
        ("titre 'Le journal'",        "CAP2400", 300, 585, 780, 645, 110),
        ("sous-titre",                "REF125", 290, 589, 790, 609, 110),
        ("sous-titre",                "CAP2400", 290, 660, 790, 681, 110),
        ("chiffre compteur",          "REF125", 160, 701, 300, 740, 110),
        ("chiffre compteur",          "CAP2400", 150, 772, 300, 811, 110),
        ("libelle compteur",          "REF125", 140, 761, 300, 775, 100),
        ("libelle compteur",          "CAP2400", 140, 832, 300, 846, 100),
        ("nom du journal",            "REF125", 115, 886, 640, 907, 90),
        ("nom du journal",            "CAP2400", 115, 961, 500, 983, 90),
        ("titre de carte",            "REF125", 115, 957, 940, 991, 90),
        ("titre de carte",            "CAP2400", 115, 1032, 840, 1074, 90),
        ("quartier de carte",         "REF125", 115, 1066, 400, 1086, 70),
        ("quartier de carte",         "CAP2400", 115, 1138, 400, 1153, 70),
        ("breve titre",               "REF125", 155, 1225, 500, 1262, 90),
        ("breve titre",               "CAP2400b", 150, 1810, 500, 1848, 90),
        ("breve quartier",            "REF125", 155, 1262, 500, 1290, 70),
        ("breve quartier",            "CAP2400b", 150, 1849, 500, 1875, 70),
        ("CE MATIN (breve selec)",    "REF125", 845, 1245, 975, 1272, 110),
        ("CE MATIN (breve selec)",    "CAP2400b", 845, 1828, 980, 1856, 110),
        ("CE MATIN (carte)",          "REF125", 835, 886, 970, 908, 110),
        ("CE MATIN (carte)",          "CAP2400", 840, 961, 975, 984, 110),
        ("LA SEMAINE PASSEE ref170",  "REF170", 710, 1482, 975, 1505, 90),
        ("LA SEMAINE PASSEE cap_bas", "CAP2400b", 700, 976, 975, 1000, 90),
        ("CTA texte",                 "REF125", 328, 1928, 760, 1960, 110),
        ("CTA texte",                 "CAP2400", 328, 1990, 760, 2023, 110),
        ("note de bas",               "REF125", 105, 2018, 985, 2042, 80),
        ("note de bas",               "CAP2400", 105, 2078, 985, 2102, 80),
    ]
    for nom, k, x0, y0, x1, y1, s in encres:
        med, n = encre_mediane(ims[k], x0, y0, x1, y1, s)
        print(f"  {nom:28s} [{k:8s}] {med}  (n={n})")
    print()

    print("== APLATS (fonds, bords) ==")
    aplats = [
        ("fond de plaque de titre",   "REF125", 540, 500),
        ("fond de plaque de titre",   "CAP2400", 540, 570),
        ("fond de tuile compteur",    "REF125", 205, 700),
        ("fond de tuile compteur",    "CAP2400", 203, 771),
        ("fond de carte de presse",   "REF125", 700, 1100),
        ("fond de carte de presse",   "CAP2400", 700, 1165),
        ("fond du conteneur liste",   "REF125", 540, 1700),
        ("fond du conteneur liste",   "CAP2400", 65, 1500),
        ("fond du bouton CTA",        "REF125", 200, 1950),
        ("fond du bouton CTA",        "CAP2400", 200, 2012),
        ("fond de breve selec",       "REF125", 600, 1256),
        ("fond de breve selec",       "CAP2400b", 600, 1840),
        ("cerne dore (gauche)",       "REF125", 22, 1265),
        ("cerne dore (gauche)",       "CAP2400", 19, 1327),
        ("ascenseur (pouce)",         "CAP2400", 1022, 1000),
        ("bord droit conteneur",      "CAP2400", 1031, 1500),
    ]
    for nom, k, cx, cy in aplats:
        print(f"  {nom:28s} [{k:8s}] ({cx},{cy}) -> {aplat(ims[k], cx, cy, 3)}")


if __name__ == "__main__":
    main()
