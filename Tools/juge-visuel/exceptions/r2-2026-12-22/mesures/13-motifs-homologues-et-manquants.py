#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""13 — Reprise de B3 sur un HOMOLOGUE PROPRE, + les trois fiches manquantes.

Pourquoi cette reprise : au script 07 j'avais compare le bandeau de la reference a x 425..445
et conclu « motifs absents de la maquette ». FAUX : a ces x la reference porte le MEDAILLON 2
(navy x 405..561) et le MEDAILLON 3 (x 656..804), qui couvrent la moitie du bandeau. La capture,
elle, n'a qu'un medaillon (x 101..309). Le seul intervalle ou NI l'une NI l'autre n'a de medaillon
est x 320..400, 565..650 et 810..1070.  => on compare dans x 810..1070.

  (a) motif du bandeau, profil vertical complet, a x homologue (hors medaillon des deux cotes)
  (b) pastille : marges d'encre a l'interieur de la pilule
  (c) CTA : tous les pixels du liseré rouge vers l'interieur (anneau interne ?)
  (d) replique de la bulle : hauteur de capitale et pas de ligne
  (e) fond REEL sous le nom du premier, aux rangees du texte (et non 100 px plus bas)
Controle positif : le bandeau hors motif doit sortir de meme luminance des deux cotes
(c'est un aplat sombre commun) ; s'il differe deja, la comparaison des motifs ne vaut rien.
"""
import os
from PIL import Image

ICI = os.path.dirname(os.path.abspath(__file__))
R = os.path.abspath(os.path.join(ICI, "..", "..", ".."))          # Tools/juge-visuel
REF = os.path.join(R, "exceptions", "reference-\u2468-1080x2102.png")
CAP = os.path.join(R, "passe-complete-2026-12-22", "066-screen-5-exceptions-1080x2400.png")
ims = {}
for k, p in (("REF", REF), ("CAP", CAP)):
    im = Image.open(p).convert("RGB"); ims[k] = im
    print("%s : %s taille=%s mode=%s" % (k, os.path.basename(p), im.size, im.mode))
print()


def lum(c):
    return 0.2126 * c[0] + 0.7152 * c[1] + 0.0722 * c[2]


def med(im, cx, cy, n=5):
    px = im.load(); v = [[], [], []]; h = n // 2
    for dx in range(-h, h + 1):
        for dy in range(-h, h + 1):
            c = px[cx + dx, cy + dy]
            for i in range(3):
                v[i].append(c[i])
    return tuple(sorted(a)[len(a) // 2] for a in v)


print("=== CONTROLE POSITIF : bandeau HORS motif, zone commune x 840..890 ===")
print("  REF (mi-bandeau y=860) =", med(ims["REF"], 865, 860),
      "   CAP (mi-bandeau y=1360) =", med(ims["CAP"], 865, 1360))
print("  -> si ces deux aplats coincident, la comparaison des motifs est honnete")
print()

print("=== (a) MOTIF du bandeau, zone commune : REF x 910..940 / CAP x 900..932 ===")
print("  largeur du motif, a mi-hauteur :")
for k, (y, x0, x1) in (("REF", (860, 880, 970)), ("CAP", (1360, 870, 960))):
    px = ims[k].load()
    fond = lum(med(ims[k], 865, y))
    xs = [x for x in range(x0, x1) if lum(px[x, y]) - fond > 8]
    print("     %s : x %d..%d  largeur %d px" % (k, xs[0], xs[-1], xs[-1] - xs[0] + 1))
print("  profil vertical au centre du motif :")
for k, (xc, y0, y1, pas) in (("REF", (925, 715, 930, 7)), ("CAP", (916, 1290, 1465, 7))):
    px = ims[k].load()
    print("     --- %s x=%d ---" % (k, xc))
    for y in range(y0, y1, pas):
        print("        y=%4d %s  L=%5.1f" % (y, px[xc, y], lum(px[xc, y])))
print()

print("=== (b) PASTILLE : marges d'encre dans la pilule ===")
# REF pastille 1 : x 337..470, y 1365..1414 ; CAP pastille 1 : x 331..468, y ~1703..1755
def pilule(im, x0, x1, y0, y1):
    px = im.load()
    # bord haut / bas de la pilule (bordure claire) sur la colonne centrale
    xc = (x0 + x1) // 2
    ys = [y for y in range(y0, y1) if lum(px[xc, y]) > 90]
    haut, bas = ys[0], ys[-1]
    # encre du texte : colonnes interieures
    yt = [y for y in range(haut + 3, bas - 2)
          if any(lum(px[x, y]) > 90 for x in range(x0 + 14, x1 - 14))]
    return haut, bas, (yt[0], yt[-1]) if yt else None


for k, (x0, x1, y0, y1) in (("REF", (337, 470, 1350, 1430)), ("CAP", (331, 468, 1690, 1770))):
    h, b, t = pilule(ims[k], x0, x1, y0, y1)
    if t:
        print("  %s : pilule y %d..%d (h=%d) ; encre y %d..%d ; marge haute=%d px, marge basse=%d px"
              % (k, h, b, b - h + 1, t[0], t[1], t[0] - h, b - t[1]))
    else:
        print("  %s : pilule y %d..%d, AUCUNE encre trouvee" % (k, h, b))
print()

print("=== (c) CTA : tous les pixels du bord gauche vers l'interieur (anneau interne ?) ===")
for k, (y, x0, x1) in (("REF", (1790, 34, 74)), ("CAP", (2130, 31, 71))):
    px = ims[k].load()
    print("  --- %s y=%d ---" % (k, y))
    print("     " + " ".join("%d:%s" % (x, px[x, y]) for x in range(x0, x1, 2)))
print()

print("=== (d) REPLIQUE de la bulle : bandes d'encre claire (pas de ligne, hauteur) ===")
for k, (x0, x1, y0, y1) in (("REF", (340, 1000, 1425, 1650)), ("CAP", (335, 1000, 1760, 1990))):
    px = ims[k].load()
    ys = [y for y in range(y0, y1) if sum(1 for x in range(x0, x1) if lum(px[x, y]) > 110) > 3]
    segs = []
    d = ys[0]
    for i in range(1, len(ys)):
        if ys[i] != ys[i - 1] + 1:
            segs.append((d, ys[i - 1], ys[i - 1] - d + 1)); d = ys[i]
    segs.append((d, ys[-1], ys[-1] - d + 1))
    pas = [segs[i + 1][0] - segs[i][0] for i in range(len(segs) - 1)]
    print("  %s : bandes %s" % (k, segs))
    print("        pas de ligne : %s" % pas)
print()

print("=== (e) fond REEL sous le nom, AUX RANGEES DU TEXTE ===")
for k, (x0, x1, y0, y1) in (("REF", (125, 291, 1047, 1074)), ("CAP", (64, 358, 1398, 1427))):
    px = ims[k].load()
    vals = {}
    for y in range(y0, y1):
        for x in range(x0, x1):
            c = px[x, y]
            if lum(c) < 100:                      # fond, pas le glyphe creme
                vals[c] = vals.get(c, 0) + 1
    top = sorted(vals.items(), key=lambda t: -t[1])[:5]
    tot = sum(vals.values())
    print("  %s : %d px de fond ; 5 valeurs les plus frequentes :" % (k, tot))
    for c, n in top:
        print("     %s  %6d px (%4.1f %%)  L=%5.1f" % (c, n, 100.0 * n / tot, lum(c)))
    clairs = sum(n for c, n in vals.items() if lum(c) > 35)
    print("     part du fond plus claire que L=35 : %.1f %%" % (100.0 * clairs / tot))


def lin(u):
    u /= 255.0
    return u / 12.92 if u <= 0.04045 else ((u + 0.055) / 1.055) ** 2.4


def Lr(c):
    return 0.2126 * lin(c[0]) + 0.7152 * lin(c[1]) + 0.0722 * lin(c[2])


def contraste(a, b):
    la, lb = Lr(a), Lr(b)
    if la < lb:
        la, lb = lb, la
    return (la + 0.05) / (lb + 0.05)


print()
print("  contraste du creme de nom (217,204,169) sur les fonds REELS :")
print("     REF (17,15,12)  : %.2f:1" % contraste((217, 204, 169), (17, 15, 12)))
print("     CAP (33,22,12)  : %.2f:1" % contraste((217, 204, 169), (33, 22, 12)))
print("     CAP (82,58,27)  : %.2f:1" % contraste((217, 204, 169), (82, 58, 27)))
