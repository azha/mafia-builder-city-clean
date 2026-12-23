#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Temps 3 — metrologie des TEXTES : hauteur d'encre, largeur d'encre, fut median, aire d'encre.

Methode : dans une boite donnee, on groupe les lignes qui portent de l'encre (L > seuil),
puis on mesure le groupe demande. Le fut median = mediane des longueurs de runs horizontaux
d'encre : il separe la GRAISSE (fut) de la CHASSE/l'interlettrage (largeur totale).

CONTROLE POSITIF : le libelle du CTA « Y PRETER ATTENTION » — meme chaine, meme casse des
                   deux cotes ; il doit sortir EGAL.
CONTROLE NEGATIF : le sous-titre « CE QUI SE DIT CE MATIN » — meme chaine, et l'oeil voit un
                   interlettrage different ; il doit sortir DIFFERENT. Un instrument qui rend
                   les deux egaux ne mesure rien.
"""
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from lib_mes import ouvrir

J = "/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel/"
REF = J + "screen_c1/reference-1080x2102.png"
C24 = J + "planches-client2-2026-12-22/E01_Journal_1080x2400.png"
C19 = J + "planches-client2-2026-12-22/E01_Journal_1080x1920.png"
B24 = J + "planches-client2-2026-12-22/E01_Journal_bas_1080x2400.png"
SEUIL = 70

_cache = {}
def img(p):
    if p not in _cache: _cache[p] = ouvrir(p)
    return _cache[p]

def groupes_encre(p, boite):
    im = img(p); g = im.convert("L"); px = g.load()
    x0, y0, x1, y1 = boite
    out = []
    for y in range(y0, y1):
        n = sum(1 for x in range(x0, x1) if px[x, y] > SEUIL)
        if n:
            if out and y - out[-1][1] <= 2: out[-1][1] = y
            else: out.append([y, y])
    return [tuple(v) for v in out]

def mesure(p, boite, rang=0):
    """rang = index du groupe de lignes d'encre dans la boite."""
    im = img(p); g = im.convert("L"); px = g.load()
    x0, y0, x1, y1 = boite
    gr = groupes_encre(p, boite)
    if rang >= len(gr): return None
    a, b = gr[rang]
    xs, aire, runs = [], 0, []
    for y in range(a, b + 1):
        n = 0
        for x in range(x0, x1):
            if px[x, y] > SEUIL:
                xs.append(x); aire += 1; n += 1
            else:
                if n: runs.append(n)
                n = 0
        if n: runs.append(n)
    runs.sort()
    return dict(y0=a, y1=b, haut=b - a + 1, x0=min(xs), x1=max(xs),
                larg=max(xs) - min(xs) + 1, aire=aire,
                fut=runs[len(runs) // 2] if runs else 0, nruns=len(runs))

def ligne(nom, ref, cap, cap19=None):
    def f(m): return "—" if m is None else f"h={m['haut']:3d} l={m['larg']:4d} fut={m['fut']:3d} aire={m['aire']:6d}"
    print(f"  {nom:34s} REF  {f(ref)}")
    print(f"  {'':34s} 2400 {f(cap)}")
    if cap19: print(f"  {'':34s} 1920 {f(cap19)}")
    if ref and cap:
        dh = cap['haut'] - ref['haut']; dl = cap['larg'] - ref['larg']
        df = cap['fut'] - ref['fut']; da = cap['aire'] - ref['aire']
        print(f"  {'':34s} ->   Dhaut={dh:+d} px ({dh/ref['haut']:+.1%})  "
              f"Dlarg={dl:+d} px ({dl/ref['larg']:+.1%})  "
              f"Dfut={df:+d} px ({df/max(ref['fut'],1):+.1%})  Daire={da/ref['aire']:+.1%}")
    print()

print("=" * 90)
print("1. ENSEIGNE")
ligne("titre « Le journal »",
      mesure(REF, (60, 500, 1020, 585)), mesure(C24, (60, 560, 1020, 645)), mesure(C19, (60, 460, 1020, 545)))
ligne("sous-titre « CE QUI SE DIT… » [C-NEG]",
      mesure(REF, (60, 585, 1020, 635)), mesure(C24, (60, 640, 1020, 710)), mesure(C19, (60, 540, 1020, 610)))

print("=" * 90)
print("2. COMPTEURS  (3e boite : « 00 » / « EN COURS » — le SEUL homologue exact de valeur)")
ligne("chiffres « 00 » (3e boite)",
      mesure(REF, (725, 690, 1025, 750)), mesure(C24, (735, 770, 1030, 830)), mesure(C19, (735, 670, 1030, 730)))
ligne("libelle « EN COURS » (3e boite)",
      mesure(REF, (725, 750, 1025, 788)), mesure(C24, (735, 830, 1030, 908)), mesure(C19, (735, 730, 1030, 808)))

print("=" * 90)
print("3. PIED")
ligne("CTA « Y PRETER ATTENTION » [C-POS]",
      mesure(REF, (55, 1910, 1025, 1990)), mesure(C24, (97, 1936, 983, 2015)), mesure(C19, (97, 1456, 983, 1535)))
ligne("ligne d'aide « on peut assister… »",
      mesure(REF, (55, 2000, 1025, 2070)), mesure(C24, (55, 2030, 1025, 2110)), mesure(C19, (55, 1550, 1025, 1630)))

print("=" * 90)
print("4. CARTE « A LA UNE » — chaine homologue « LE CLAIRON DE BRENNAR »")
print("   REF : 1re carte, y 880-925.   2400 : 2e carte (meme journal), y 1000-1045.")
ligne("cartouche « LE CLAIRON DE BRENNAR »",
      mesure(REF, (110, 875, 700, 925)), mesure(C24, (100, 1325, 700, 1372)), None)

print("=" * 90)
print("5. BREVE « DANS LA RUE » — titre de breve (REF 1re ligne / 2400_bas 2e ligne, toutes deux NON actives)")
print("   Temoin : la REF a sa 1re breve en .actif ; on compare donc normal <-> normal.")
ligne("titre de breve (normal)",
      mesure(REF, (150, 1340, 800, 1385)), mesure(B24, (140, 1405, 800, 1450)), None)
