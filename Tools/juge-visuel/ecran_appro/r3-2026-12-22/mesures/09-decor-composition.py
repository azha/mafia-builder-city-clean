#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Décor de scène (l'ASSUMÉ « aplat #0d0d0d » du dossier) et COMPOSITION (deux plaques empilées).

usage : 09-decor-composition.py <cadre-48.png> <cadre-154.png>

Le dossier (08/10) assume « aplat #0d0d0d au lieu du dégradé chaud ». On vérifie si cette
raison tient encore sur la recapture du 23/12 : un aplat donne le MÊME pixel partout.
CONTRÔLE POSITIF : sur le cadre 48, le décor est un dégradé — l'écart haut/bas doit être > 0.
"""
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from commun import ouvrir, mediane_fenetre, CAP

r48 = ouvrir(sys.argv[1])
r154 = ouvrir(sys.argv[2])
c24 = ouvrir(os.path.join(CAP, "E03_Chanedappro_1080x2400.png"))

print("\n=== décor de scène : la bande entre le bandeau et la plaque de titre ===")
print("  (bande HUD hors périmètre ; on ne lit que le FOND de la bande de décor)")
for nom, im, y0, y1 in (("ref48  ", r48, 200, 430), ("cap2400", c24, 200, 500)):
    prof = [(y, mediane_fenetre(im, 540, y, 6)) for y in range(y0, y1, (y1 - y0) // 6)]
    print(f"  {nom} x=540 : " + "  ".join(f"y{y}:{c[0]},{c[1]},{c[2]}" for y, c in prof))
    ec = max(sum(c) for _, c in prof) - min(sum(c) for _, c in prof)
    print(f"          amplitude du dégradé (somme RGB) = {ec}  "
          f"({'APLAT' if ec <= 6 else 'dégradé / décor'})")
    # écart gauche/droite : un décor silhouetté n'est pas uniforme horizontalement
    yl = (y0 + y1) // 2
    h = [mediane_fenetre(im, x, yl, 5) for x in (80, 300, 540, 780, 1000)]
    print(f"          y={yl}, x 80/300/540/780/1000 : " + " ".join(f"{c}" for c in h))

print("\n=== fond du corps d'écran (sous la plaque de titre, hors boîtes) ===")
for nom, im, pts in (("ref48  ", r48, [(540, 1300), (540, 1500), (540, 1700)]),
                     ("ref154 ", r154, [(540, 1460), (540, 1480)]),
                     ("cap2400", c24, [(540, 1150), (540, 1820), (540, 1840)])):
    print(f"  {nom} " + "  ".join(f"({x},{y})={mediane_fenetre(im, x, y, 5)}" for x, y in pts))

print("\n=== COMPOSITION : la capture empile DEUX plaques de titre ===")
print("  la maquette n'a qu'UNE plaque par cadre :")
print("    cadre 48  : .entete « Commander de la matière première » puis .abody > .bon        (aucune chaîne)")
print("    cadre 154 : .entete « La chaîne »                       puis .abody.gr30-defile   (aucun bon, AUCUNE bande basse)")
print("  la capture : plaque « Commander… » + bon + plaque « La chaîne » + liste + bande basse")
mesures = [
    ("plaque 1 « Commander de la matière première »", 504, 665),
    ("papier du bon", 713, 1127),
    ("plaque 2 « La chaîne »", 1164, 1330),
    ("fenêtre de la liste des maillons", 1330, 1803),
    ("bande basse (voix + geste)", 1854, 2152),
]
for nom, a, b in mesures:
    print(f"  cap2400 {nom:48s} y {a}..{b}  h={b-a} px  ({(b-a)/2400*100:4.1f} % de l'écran)")
print(f"  ref48   papier du bon                                  y 643..1226  h=583 px  "
      f"(27,7 % du gabarit 2102) — dont 169 px de bandeau « pénurie » ABSENT en jeu (ASSUMÉ, donnée)")
print(f"  ref154  liste (5 maillons + 4 liaisons) sous sa plaque y 604..2102  h=1498 px (71,3 % du gabarit)")

print("\n=== deux plaques : même gabarit ? ===")
for nom, a, b in (("cap2400 plaque 1", 504, 665), ("cap2400 plaque 2", 1164, 1330)):
    print(f"  {nom} h={b-a} px ; aplat={mediane_fenetre(c24, 540, a+20, 6)} ; "
          f"filet bas={mediane_fenetre(c24, 540, b-2, 0)}")
print(f"  ref48  plaque h={604-434} px ; ref154 plaque h={604-434} px (identiques dans la maquette)")

print("\n=== cohérence de texte (POUR LE JUGE DONNÉES, pas tranché ici) ===")
print("  le bon dit « il en reste peu · 1–10 L » ; la voix dit « L'étagère est vide. Sans Pyralin,")
print("  je ne rallume pas. » — deux énoncés du même stock dans le même écran. Non tranché : un juge")
print("  visuel ne sait pas lequel la donnée servie justifie.")
