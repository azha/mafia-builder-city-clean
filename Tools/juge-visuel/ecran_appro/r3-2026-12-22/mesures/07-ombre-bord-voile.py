#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Trois EFFETS que la CSS de l'atelier déclare (ou ne déclare pas), mesurés sur le pixel RÉSULTANT.

usage : 07-ombre-bord-voile.py <cadre-48.png> <cadre-154.png>

CSS de l'atelier (aide de lecture, l'image fait autorité) :
  .appr6 .bon   { border-radius:2px ; box-shadow:0 3px 10px #00000055 }
  .appr6 .noeud { border-radius:3px ; border:1px solid #3a352c ; background:#221f1a }
  .appr6 .abody.gr30-defile { overflow-y:auto ; scrollbar-width:thin ; scrollbar-color:#5a5444 #1d1a16 }
  (aucun mask-image / -webkit-mask dans tout le fichier : la maquette ne déclare AUCUN voile de bas de liste)

CONTRÔLE POSITIF : loin de toute boîte, le fond de page doit être le même à ±6/255 des deux côtés.
"""
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from commun import ouvrir, mediane_fenetre, CAP

r48 = ouvrir(sys.argv[1])
r154 = ouvrir(sys.argv[2])
cap = ouvrir(os.path.join(CAP, "E03_Chanedappro_1080x2400.png"))

print("\n=== CONTRÔLE POSITIF : fond de page loin de toute boîte ===")
print(f"  ref48  (540,1600) = {mediane_fenetre(r48, 540, 1600, 6)}")
print(f"  cap2400(540,1830) = {mediane_fenetre(cap, 540, 1830, 6)}")

print("\n=== ombre portée SOUS le papier du bon (CSS : 0 3px 10px #00000055) ===")
print("  profil vertical au centre (x=540), du bas du papier vers le fond :")
for nom, im, ybas in (("ref48  ", r48, 1226), ("cap2400", cap, 1127)):
    prof = [(d, mediane_fenetre(im, 540, ybas + d, 3)) for d in range(2, 60, 4)]
    loin = mediane_fenetre(im, 540, ybas + 120, 6)
    print(f"  {nom} fond loin (+120) = {loin}")
    print("           " + "  ".join(f"+{d}:{c[0]},{c[1]},{c[2]}" for d, c in prof))
    # assombrissement max par rapport au fond loin
    pire = min(prof, key=lambda t: t[1][0] + t[1][1] + t[1][2])
    print(f"           assombrissement max : {pire[1]} à +{pire[0]} px  "
          f"(Δ vs fond loin : {pire[1][0]-loin[0]:+d},{pire[1][1]-loin[1]:+d},{pire[1][2]-loin[2]:+d})")

print("\n=== bord de carte de maillon (CSS : 1px solid #3a352c = 58,53,44) ===")
print("  profil horizontal traversant le bord GAUCHE d'une carte :")
for nom, im, y, x0 in (("ref154 c5 ", r154, 1350, 44), ("cap2400 c1", cap, 1480, 45)):
    print(f"  {nom} " + " ".join(f"x{x}:{im.getpixel((x,y))[0]},{im.getpixel((x,y))[1]},{im.getpixel((x,y))[2]}"
                                 for x in range(x0, x0 + 12)))

print("\n=== voile de bas de fenêtre de liste (la maquette n'en déclare AUCUN) ===")
print("  cap2400 : profil du fond de carte (x=600) de y=1740 à la sortie de la fenêtre :")
vals = [(y, cap.getpixel((600, y))) for y in range(1740, 1812, 2)]
print("    " + "  ".join(f"{y}:{c[0]}" for y, c in vals))
plat = cap.getpixel((600, 1480))
deb = next((y for y, c in vals if plat[0] - c[0] > 2), None)
fin = next((y for y, c in reversed(vals) if c[0] > 25), None)
print(f"    aplat de carte hors voile = {plat} ; le voile commence vers y={deb} et la carte s'éteint vers y={fin}")
print(f"    étendue du voile ≈ {(fin or 0)-(deb or 0)} px ({((fin or 0)-(deb or 0))/3.6:.1f} CSS) ; "
      f"dernier pixel de carte {cap.getpixel((600,1801))} puis fond {cap.getpixel((600,1805))}")

print("\n=== barre de défilement : largeur, couleur, et ce que la CSS déclare ===")
for y in (1480, 1600):
    xs = [x for x in range(1005, 1035) if cap.getpixel((x, y))[0] > 60]
    if xs:
        print(f"  cap2400 y={y} : barre x {xs[0]}..{xs[-1]} (l={len(xs)} px = {len(xs)/3.6:.2f} CSS) ; "
              f"couleur={cap.getpixel((xs[len(xs)//2], y))}")
print("  CSS déclarée : scrollbar-color:#5a5444 (90,84,68) pour le curseur, #1d1a16 (29,26,22) pour la glissière")
print("  (la référence ne peut PAS la montrer : rendre-maquette.py passe --hide-scrollbars à Chrome)")
