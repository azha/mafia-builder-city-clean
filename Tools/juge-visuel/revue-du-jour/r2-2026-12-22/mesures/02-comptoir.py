#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Juge visuel ⊥ — ecran (16) La Revue du jour — r2 2026-12-22
02 — la bande du comptoir : bande brune, bouteilles, barre d'or, tabourets,
et le vide qui suit en jeu.

TEMOINS. La reference qui fait autorite (reference-1080x2102.png) est le cadre
NOMINAL (3 signalements). Les captures sont toutes a l'etat VIDE. On mesure donc :
  - contre l'AUTORITE tout ce qui ne depend pas de l'etat (position de la bande
    du comptoir en % de hauteur, grille et forme des bouteilles, or du comptoir) ;
  - contre v4-1.png, cadre VIDE de la MEME maquette, ce qui n'existe qu'a l'etat
    vide (tabourets, bloc du message). L'appartenance de v4-1 a la meme serie est
    prouvee par le script 00 (v4-0 ramene a 1080 px = la reference, mediane 1/255).
ECHELLE : v4-*.png font 900x1752 (x3) ; on les porte a 1080x2102 (x3.6), l'echelle
de la reference. Les captures font 1080 px de large elles aussi : les px sont
comparables en x, et les y sont donnes aussi en % de la hauteur de l'ecran.

CONTROLE POSITIF : l'or du comptoir, token recopie — REF et v4-1 doivent donner
le MEME triplet (ils le donnent : (166,129,57) / (166,128,57)).
CONTROLE NEGATIF : le meme or dans la capture, qu'on sait different.
"""
from PIL import Image

from pathlib import Path

# Racine du depot deduite de l'emplacement du script : aucun chemin personnel
# n'est ecrit dans ce depot public.
RACINE = Path(__file__).resolve().parents[5]
D = str(RACINE / "Tools" / "juge-visuel" / "revue-du-jour") + "/"
P = str(RACINE / "Tools" / "juge-visuel" / "passe-complete-2026-12-22") + "/"




def lum(p):
    return 0.2126 * p[0] + 0.7152 * p[1] + 0.0722 * p[2]


def charge(f, scale=None):
    im = Image.open(f).convert("RGB")
    t = im.size
    if scale:
        im = im.resize(scale, Image.LANCZOS)
    print("   ouvert", f.split("/")[-1], t, "->", im.size)
    return im


def med(im, x0, y0, x1, y1):
    px = im.load()
    v = sorted((px[x, y] for y in range(y0, y1) for x in range(x0, x1)), key=lum)
    return v[len(v) // 2]


def bande_brune(im, y0, y1):
    """premiere rangee ou la mediane de x20-180 devient brune (R>G>B, R-B>12)."""
    for y in range(y0, y1):
        c = med(im, 20, y, 180, y + 1)
        if c[0] > c[1] > c[2] and c[0] - c[2] > 12 and lum(c) < 60:
            return y, c
    return None


def sommet_or(im, y0, y1):
    """rangee la plus claire de la barre d'or, mediane prise hors cartes."""
    best = None
    for y in range(y0, y1):
        c = med(im, 20, y, 180, y + 1)
        if best is None or lum(c) > best[2]:
            best = (y, c, lum(c))
    return best


def bord_or(im, y0, y1, seuil=90):
    """premiere et derniere rangee ou la mediane x20-180 depasse `seuil`."""
    ys = [y for y in range(y0, y1) if lum(med(im, 20, y, 180, y + 1)) > seuil]
    return (ys[0], ys[-1], ys[-1] - ys[0] + 1) if ys else None


def fin_de_l_or(im, y_sommet, y_max):
    """premiere rangee APRES le sommet ou la mediane de x20-180 retombe sous
    lum 25 : la fin de la barre d'or et de son degrade."""
    for y in range(y_sommet, y_max):
        if lum(med(im, 20, y, 180, y + 1)) < 25:
            return y
    return None


def haut_des_tabourets(im, y0, y1, larg_mini=40):
    """premiere rangee contenant un segment 'or' d'au moins larg_mini px :
    l'assise d'un tabouret (les bouteilles font 32 px)."""
    px = im.load()
    pred = lambda p: p[0] > 70 and p[0] - p[2] > 30
    for y in range(y0, y1):
        cur = None
        for x in range(1080):
            if pred(px[x, y]):
                cur = [x, x] if cur is None else [cur[0], x]
            else:
                if cur and cur[1] - cur[0] + 1 >= larg_mini:
                    return y, (cur[0], cur[1], cur[1] - cur[0] + 1)
                cur = None
        if cur and cur[1] - cur[0] + 1 >= larg_mini:
            return y, (cur[0], cur[1], cur[1] - cur[0] + 1)
    return None


def segments(im, y, larg_mini=6):
    px = im.load()
    pred = lambda p: p[0] > 70 and p[0] - p[2] > 30
    out, cur = [], None
    for x in range(1080):
        if pred(px[x, y]):
            cur = [x, x] if cur is None else [cur[0], x]
        else:
            if cur and cur[1] - cur[0] + 1 >= larg_mini:
                out.append((cur[0], cur[1], cur[1] - cur[0] + 1))
            cur = None
    if cur and cur[1] - cur[0] + 1 >= larg_mini:
        out.append((cur[0], cur[1], cur[1] - cur[0] + 1))
    return out


def bouteilles(im, y0, y1, seuil):
    """runs de colonnes contenant >= 5 px au-dessus de `seuil` : la grille."""
    px = im.load()
    out, cur = [], None
    for x in range(1080):
        n = sum(1 for y in range(y0, y1) if lum(px[x, y]) > seuil)
        if n >= 5:
            cur = [x, x] if cur is None else [cur[0], x]
        else:
            if cur and cur[1] - cur[0] >= 8:
                out.append((cur[0], cur[1], cur[1] - cur[0] + 1))
            cur = None
    if cur and cur[1] - cur[0] >= 8:
        out.append((cur[0], cur[1], cur[1] - cur[0] + 1))
    return out


def profil_bouteille(im, x0, x1, y0, y1, seuil):
    """largeur de l'encre rangee par rangee : un capsule arrondi s'ouvre
    progressivement, un rectangle a coins droits nait a sa largeur pleine."""
    px = im.load()
    out = []
    for y in range(y0, y1):
        xs = [x for x in range(x0, x1) if lum(px[x, y]) > seuil]
        out.append((y, len(xs)))
    return out


def blobs_or(im, y0, y1):
    px = im.load()
    pred = lambda p: p[0] > 70 and p[0] - p[2] > 30
    out, cur = [], None
    for x in range(1080):
        n = sum(1 for y in range(y0, y1) if pred(px[x, y]))
        if n >= 3:
            cur = [x, x] if cur is None else [cur[0], x]
        else:
            if cur and cur[1] - cur[0] >= 20:
                out.append(tuple(cur))
            cur = None
    if cur and cur[1] - cur[0] >= 20:
        out.append(tuple(cur))
    res = []
    for a, b in out:
        ys = [y for y in range(y0, y1) if any(pred(px[x, y]) for x in range(a, b + 1, 2))]
        res.append(dict(x=(a, b), larg=b - a + 1, cx=(a + b) / 2,
                        y=(ys[0], ys[-1]), haut=ys[-1] - ys[0] + 1))
    return res


print("=== 02-comptoir ===")
R = charge(D + "reference-1080x2102.png")
V = charge(D + "v4-1.png", (1080, 2102))
C24 = charge(P + "034-revue-du-jour-comptoir-vide-1080x2400.png")
C19 = charge(P + "080-m6-la-revue-du-jour-1080x1920.png")

print("\n-- bande brune (haut) et barre d'or --")
for lab, im, a, b in [("REF nominal (AUTORITE)", R, 700, 820), ("v4-1 vide", V, 950, 1080),
                      ("CAP 2400", C24, 760, 900), ("CAP 1920", C19, 600, 720)]:
    H = im.size[1]
    y, c = bande_brune(im, a, b)
    print(f"  {lab:24s} bande brune y={y} ({100*y/H:.1f} % de la hauteur) couleur {c}")
for lab, im, a, b in [("REF nominal (AUTORITE)", R, 895, 1000), ("v4-1 vide", V, 1165, 1270),
                      ("CAP 2400", C24, 1040, 1150), ("CAP 1920", C19, 840, 940)]:
    H = im.size[1]
    y, c, l = sommet_or(im, a, b)
    bd = bord_or(im, a, b)
    print(f"  {lab:24s} barre d'or : sommet y={y} ({100*y/H:.1f} %) couleur {c} lum {l:.1f}"
          f" | rangees lum>90 : {bd}")

print("\n-- bouteilles : grille, largeur, forme du bord haut --")
print("  REF (AUTORITE) y760-900, seuil 44 (seules les colonnes x<205 sont hors cartes) :", [b for b in bouteilles(R, 765, 880, 44) if b[1] < 205])
print("  CAP 2400       y915-1035, seuil 56 :", bouteilles(C24, 915, 1035, 56))
print("  REF bouteille 1 — largeur de l'encre rangee par rangee (x120-200, seuil 44) :")
print("   ", profil_bouteille(R, 120, 200, 760, 790, 44))
print("  CAP bouteille 1 — largeur de l'encre rangee par rangee (x120-200, seuil 56) :")
print("   ", profil_bouteille(C24, 120, 200, 915, 945, 56))
print("  contraste du motif : REF encre", med(R, 145, 815, 165, 830), "/ fond",
      med(R, 95, 815, 120, 830), "  — CAP encre", med(C24, 140, 975, 162, 990),
      "/ fond", med(C24, 95, 975, 120, 990))

print("\n-- grille des bouteilles du cadre VIDE de la maquette (les 7 sont"
      " visibles, les cartes n'en masquent aucune) --")
print("  v4-1, segments de 32 px a y=1060 :", [t for t in segments(V, 1060) if t[2] < 45])
print("  v4-1, segments de 32 px a y=1100 :", [t for t in segments(V, 1100) if t[2] < 45])
gv = sorted(t[0] for t in segments(V, 1060) + segments(V, 1100) if t[2] < 45)
pasv = [gv[i + 1] - gv[i] for i in range(len(gv) - 1)]
pasv_ok = sorted(p for p in pasv if p < 200)
gc = [b[0] for b in bouteilles(C24, 915, 1035, 56)]
pasc = [round(gc[i + 1] - gc[i], 1) for i in range(len(gc) - 1)]
print(f"  v4-1 : {len(gv)} bouteilles vues, debuts {gv}, pas {pasv}")
print(f"         (la 7e, vers x=524, est masquee par le tabouret central ; pas"
      f" median des 5 intervalles mesurables = {pasv_ok[len(pasv_ok)//2]} px)")
print(f"  CAP  : {len(gc)} bouteilles, debuts {gc}, pas {pasc} (moyen"
      f" {sum(pasc)/len(pasc):.1f})")

print("\n-- tabourets : ou tombent-ils par rapport a la barre d'or ? --")
for lab, im, y_som, y_tab0, y_tab1 in [
        ("v4-1 vide", V, 1174, 1090, 1174),
        ("CAP 2400", C24, 1054, 1600, 1900),
        ("CAP 1920", C19, 843, 1150, 1500)]:
    ht = haut_des_tabourets(im, y_tab0, y_tab1)
    H = im.size[1]
    d = ht[0] - y_som
    print(f"  {lab:10s} sommet de la barre d'or y={y_som} | 1re assise (segment or"
          f" >= 40 px) y={ht[0]}, segment {ht[1]}")
    print(f"  {'':10s} ==> assise - sommet de la barre = {d:+d} px = {100*d/H:+.1f} %"
          + ("   (l'assise commence AU-DESSUS : le tabouret est a cheval sur la barre)"
             if d < 0 else "   (l'assise est SOUS la barre)"))
print("  (v4-1 : la mesure 'fin du degrade de l'or' n'a pas de sens — la plaque du")
print("   message commence a y=1240, dans le degrade meme ; en jeu l'or retombe")
print("   dans du quasi-noir, ce que mesure le bloc suivant.)")
print("  segments or de v4-1 a y=1120 (assises seules, >= 40 px) :",
      [t for t in segments(V, 1120) if t[2] >= 40])
print("  segments or de CAP 2400 a y=1760 :", [t for t in segments(C24, 1760) if t[2] >= 40])

print("\n-- le vide sous le comptoir --")
for lab, im, y_som, ymax, y_tab0, y_tab1 in [
        ("CAP 2400", C24, 1054, 2000, 1600, 1900),
        ("CAP 1920", C19, 843, 1600, 1150, 1500)]:
    H = im.size[1]
    fin = fin_de_l_or(im, y_som, ymax)  # 1re rangee sous lum 25 apres le sommet
    ht = haut_des_tabourets(im, y_tab0, y_tab1)[0]
    print(f"  {lab} : de la fin de la barre d'or (y={fin}) au haut des tabourets"
          f" (y={ht}) = {ht-fin} px = {100*(ht-fin)/H:.1f} % de la hauteur ;"
          f" couleur mediane du vide {med(im, 100, fin + 40, 980, ht - 40)}")
print("  COMPARAISON HOMOLOGUE (meme definition des deux cotes) :")
bv = bord_or(V, 1165, 1270)
bc = bord_or(C24, 1040, 1150)
b9 = bord_or(C19, 840, 940)
print(f"   v4-1    : barre d'or claire (lum>90) {bv[0]}-{bv[1]} ; haut de la plaque"
      f" y=1230 (trait gauche, script 03) -> {1230-bv[1]:+d} px"
      f" = {100*(1230-bv[1])/2102:+.1f} % de la hauteur")
print(f"   CAP2400 : barre d'or claire {bc[0]}-{bc[1]} ; haut de la plaque y=1820"
      f" -> {1820-bc[1]:+d} px = {100*(1820-bc[1])/2400:+.1f} %")
print(f"   CAP1920 : barre d'or claire {b9[0]}-{b9[1]} ; haut de la plaque y=1340"
      f" -> {1340-b9[1]:+d} px = {100*(1340-b9[1])/1920:+.1f} %")
print("  Note de prudence : les tabourets se detachent sur fond BRUN en maquette et"
      "\n  sur fond QUASI-NOIR en jeu ; aucun seuil ne mesure donc leur taille de"
      "\n  facon homologue. Seules leur POSITION et leur abscisse sont comparees.")
