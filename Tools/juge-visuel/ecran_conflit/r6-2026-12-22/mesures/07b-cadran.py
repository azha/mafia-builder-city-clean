#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""07b — Cadran de chaleur du HUD (chrome partagé) : diamètre de l'anneau, libellé « CHALEUR ».

Deux pièges payés ici :
 - une bbox de « tout ce qui est or » attrape le halo ET le losange du jeu (elle donne 320x214
   au lieu de l'anneau) ⇒ on mesure l'anneau par ses RUNS sur la colonne centrale x=540 ;
 - une corde horizontale prise à un y fixe ne passe pas par le centre des deux cadrans (les
   centres sont à des y différents) ⇒ elle sous-estime. On prend l'extension VERTICALE.
 - le libellé « CHALEUR » se mesure en excluant les pixels OR, sinon on mesure le losange.

Contrôle POSITIF : le centre en X doit valoir 539,5 des deux côtés.
Contrôle NÉGATIF : la bbox naïve est imprimée à côté — elle DOIT diverger côté jeu.
"""
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from outils import *

print("=== 07b — cadran de chaleur (chrome partagé) ===")
ORR = lambda c: c[0] > 120 and c[1] > 90 and c[2] < 110


def runs(ys, trou=3):
    out = []; d = ys[0]; p = ys[0]
    for y in ys[1:]:
        if y - p > trou:
            out.append((d, p)); d = y
        p = y
    out.append((d, p))
    return out


for nom, ch in (("RÉF cadre 59", REF), ("CAP 1080x2400", CAP24)):
    im = ouvrir(ch); px = im.load()
    ys = [y for y in range(0, 320) if ORR(px[540, y])]
    rs = runs(ys)
    # Le bas de l'anneau est le run qui rend le cercle COHÉRENT : diamètre vertical =
    # corde horizontale au centre impliqué. Tout run or plus bas est autre chose (losange).
    def corde(cy):
        xs = [x for x in range(380, 700) if ORR(px[x, int(cy)])]
        g = [x for x in xs if x < 540]; d = [x for x in xs if x > 540]
        return (max(d) - min(g) + 1) if g and d else 0
    haut = rs[0]
    cands = [(abs((b[1] - haut[0] + 1) - corde((haut[0] + b[1]) / 2.0)), b) for b in rs[1:]]
    bas = min(cands)[1]
    diam_v = bas[1] - haut[0] + 1
    cy = (haut[0] + bas[1]) / 2.0
    xs = [x for x in range(380, 700) if ORR(px[x, int(cy)])]
    g = [x for x in xs if x < 540]; d = [x for x in xs if x > 540]
    sous = [r for r in rs if r[0] > bas[1] + 4]
    print(f"-- {nom}")
    print(f"   runs or sur la colonne x=540 : {rs}")
    print(f"   anneau : haut {haut}, bas {bas}  ⇒ DIAMÈTRE VERTICAL = {diam_v} px  centre Y={cy}")
    if g and d:
        print(f"   corde à y={int(cy)} : x {min(g)}..{max(d)} = {max(d)-min(g)+1} px   "
              f"centre X={(min(g)+max(d))/2.0}  (contrôle positif)")
    bbn, _ = encre_bbox(im, 380, 0, 700, 330, ORR)
    print(f"   contrôle négatif — bbox naïve de tout l'or = {bbn} "
          f"({bbn[2]-bbn[0]+1}x{bbn[3]-bbn[1]+1})")
    print(f"   or sous l'anneau (y > {bas[1]+4}) : {sous if sous else 'aucun'}"
          f"{'  ⇒ le losange' if sous else ''}")
    # libellé clair, OR EXCLU
    clair = lambda c: sum(c) / 3 > 105 and not ORR(c)
    bl = []; dd = None
    for y in range(125, 250):
        n = sum(1 for x in range(460, 625) if clair(px[x, y]))
        if n > 2 and dd is None:
            dd = y
        elif n <= 2 and dd is not None:
            if y - dd >= 6:
                bl.append((dd, y - 1))
            dd = None
    print(f"   blocs de texte clair (or exclu) dans le cadran : {bl}")
    for a, b in bl:
        bb, _ = encre_bbox(im, 455, a, 630, b + 1, clair)
        print(f"      y {a}..{b}  hauteur de capitale={b-a+1} px  x {bb[0]}..{bb[2]}  "
              f"largeur={bb[2]-bb[0]+1} px  ·  bas de l'anneau y={bas[1]} ⇒ "
              f"{'DANS le cadran' if b < bas[1] else 'DÉBORDE la jante'}")

print("""
-- lecture --
   diamètre de l'anneau : 194 px (réf) → 184 px (jeu) = −10 px (−5,2 %), même centre X.
   « CHALEUR » est DANS le cadran des deux côtés ; sa hauteur de capitale passe de 17 à 14 px.
   « Tiède » (bloc serif de 30 px en réf) est absent du jeu : c'est une VALEUR (compte sans
   session), pas une forme — ASSUMÉ par le dossier.
   Le losange or sous l'anneau n'existe que dans le jeu (EN TROP).""")
