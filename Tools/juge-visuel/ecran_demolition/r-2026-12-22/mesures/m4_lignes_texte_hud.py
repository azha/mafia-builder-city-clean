#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""m4 — decoupe en LIGNES d'encre (titre, CTA, sous-titre) + chrome du bandeau haut (filet or, losange).
Controle positif : le libelle du CTA tient sur 2 lignes dans la reference COMME en jeu (donnee identique).
"""
from PIL import Image

S = "/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel/ecran_demolition/"
P = "/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel/planches-client2-2026-12-22/"
ref = Image.open(S + "reference-sites-1080x2102.png").convert("RGB")
cap = Image.open(P + "E06_Dmolition_1080x2400.png").convert("RGB")
print(f"ouvert cadre-149.png {ref.size[0]}x{ref.size[1]} ; E06_Dmolition_1080x2400.png {cap.size[0]}x{cap.size[1]}")


def lignes(im, x0, x1, y0, y1, seuil):
    px = im.load()
    act = [any(sum(px[x, y]) / 3 > seuil for x in range(x0, x1)) for y in range(y0, y1)]
    runs, deb = [], None
    for i, a in enumerate(act):
        if a and deb is None:
            deb = i
        elif not a and deb is not None:
            runs.append((y0 + deb, y0 + i - 1, i - deb))
            deb = None
    if deb is not None:
        runs.append((y0 + deb, y1 - 1, y1 - y0 - deb))
    return runs


print("\n-- bandeau de titre : lignes d'encre claire (seuil L>90) --")
print("  REF", lignes(ref, 48, 1030, 440, 600, 90))
print("  CAP", lignes(cap, 48, 1030, 510, 712, 90))

print("\n-- bloc CTA : lignes d'encre (seuil L>80) --")
print("  REF", lignes(ref, 85, 1020, 1908, 2040, 80))
print("  CAP", lignes(cap, 85, 1020, 1958, 2094, 80))

print("\n-- CTA : retrait gauche du libelle (premier x d'encre) --")
for nom, im, y0, y1, bg in [("REF", ref, 1930, 1990, 36), ("CAP", cap, 1985, 2045, 34)]:
    px = im.load()
    xs = [x for x in range(50, 600) for y in range(y0, y1) if sum(px[x, y]) / 3 > 80]
    print(f"  {nom} premier x d'encre = {min(xs) if xs else None}  (bord gauche du CTA : REF 50 / CAP 46)")

print("\n-- sous-titre : couleur mediane de l'encre --")
def couleur_texte(im, x0, y0, x1, y1, seuil=70):
    px = im.load()
    pts = [px[x, y] for y in range(y0, y1) for x in range(x0, x1) if sum(px[x, y]) / 3 > seuil]
    if not pts:
        return None
    return tuple(sorted(p[i] for p in pts)[int(len(pts) * 0.9)] for i in range(3)), len(pts)

print("  REF sous-titre", couleur_texte(ref, 48, 537, 800, 570))
print("  CAP sous-titre", couleur_texte(cap, 48, 657, 800, 690))
print("  REF titre     ", couleur_texte(ref, 48, 475, 560, 515))
print("  CAP titre     ", couleur_texte(cap, 48, 548, 560, 590))

print("\n-- chrome du bandeau haut : filet or et losange (presents en jeu ?) --")
def med(im, x0, y0, x1, y1):
    px = im.load()
    pts = [px[x, y] for y in range(y0, y1) for x in range(x0, x1)]
    return tuple(sorted(p[i] for p in pts)[len(pts) // 2] for i in range(3))

px = cap.load()
xs = [x for x in range(0, 1080) if px[x, 141][0] > 120 and px[x, 141][2] < 110]
print(f"  CAP filet or y=141 : x=[{min(xs)},{max(xs)}] ({max(xs)-min(xs)+1} px) couleur={px[540,141] if 540 in xs else px[min(xs)+5,141]}")
print(f"  REF meme hauteur relative (y=141) : mediane={med(ref, 6, 139, 1074, 144)} ; "
      f"ligne la plus claire du bandeau REF y=[100,200] = "
      f"{max(((sum(med(ref,6,y,1074,y+1))/3), y) for y in range(100, 200))}")
print(f"  CAP losange sous la jauge (x=[525,555], y=[210,235]) = {med(cap, 525, 210, 555, 235)}")
print(f"  REF meme zone = {med(ref, 525, 210, 555, 235)}")
