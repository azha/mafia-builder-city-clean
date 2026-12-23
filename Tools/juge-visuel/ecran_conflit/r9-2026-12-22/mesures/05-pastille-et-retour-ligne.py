#!/usr/bin/env python3
# 05 - Pastille (cadre dore + libelle) et arithmetique du retour a la ligne de la carte 1.
#      Le cadre est detecte par sa teinte DOREE (R>90 et R>B+40), pas par un ecart au fond :
#      c'est ce qui evite de happer le bord de la carte ou le texte voisin.
from PIL import Image

import os
ICI = os.path.dirname(os.path.abspath(__file__))
R = os.path.dirname(os.path.dirname(os.path.dirname(ICI))) + "/"   # .../Tools/juge-visuel/
ref = Image.open(R + "ecran_conflit/reference-1080x2102.png").convert("RGB")
cap = Image.open(R + "recapture-2026-12-23/planche_le_conflit_design_system_1080x2400.png").convert("RGB")
print("ref", ref.size, " cap", cap.size)


def dore(p):
    return p[0] > 90 and p[0] > p[2] + 40


def seg_x(im, y, x0, x1, pred):
    xs = [x for x in range(x0, x1) if pred(im.getpixel((x, y)))]
    out = []
    for x in xs:
        if out and x - out[-1][1] <= 3:
            out[-1][1] = x
        else:
            out.append([x, x])
    return out


print("\n=== BORDS GAUCHE/DROIT DE LA CARTE 1, a mi-hauteur ===")
for nom, im, y in [("ref", ref, 1000), ("cap", cap, 1075)]:
    s = seg_x(im, y, 0, 1080, dore)
    print(f"{nom}  y={y}  segments dores : {[tuple(t) for t in s]}")

print("\n=== CADRE DE LA PASTILLE : segments dores sur la rangee mediane de la pastille ===")
for nom, im, y, x0, x1 in [("ref CE SOIR", ref, 1004, 760, 1012), ("cap EN COURS", cap, 1080, 760, 1012)]:
    s = seg_x(im, y, x0, x1, dore)
    print(f"{nom:13s} y={y}  segments : {[tuple(t) for t in s]}")

print("\n=== CADRE DE LA PASTILLE : bornes verticales (colonne du trait gauche) ===")
for nom, im, xcol, y0, y1 in [("ref CE SOIR", ref, 826, 960, 1050), ("cap EN COURS", cap, 808, 1030, 1130)]:
    ys = [y for y in range(y0, y1) if dore(im.getpixel((xcol, y)))]
    print(f"{nom:13s} x={xcol}  y de {ys[0]} a {ys[-1]}  hauteur={ys[-1]-ys[0]+1}")


def ink(im, x0, x1, y0, y1, bg, T):
    cs, rs = [], []
    for x in range(x0, x1):
        if any(max(abs(im.getpixel((x, y))[i] - bg[i]) for i in range(3)) > T for y in range(y0, y1)):
            cs.append(x)
    for y in range(y0, y1):
        if any(max(abs(im.getpixel((x, y))[i] - bg[i]) for i in range(3)) > T for x in range(x0, x1)):
            rs.append(y)
    return (cs[0], rs[0], cs[-1], rs[-1]) if cs and rs else None


print("\n=== LIBELLE DE LA PASTILLE : encre, a l'INTERIEUR du cadre (3 px de retrait) ===")
# cadres releves ci-dessus ; fond interieur echantillonne au coin haut-gauche interieur
CADRES = [("ref CE SOIR", ref, 826, 993, 978, 1031), ("cap EN COURS", cap, 808, 992, 1047, 1113)]
for nom, im, fx0, fx1, fy0, fy1 in CADRES:
    fond = im.getpixel((fx0 + 5, fy0 + 5))
    b = ink(im, fx0 + 4, fx1 - 3, fy0 + 4, fy1 - 3, fond, 45)
    print(f"{nom:13s} cadre x[{fx0}..{fx1}] y[{fy0}..{fy1}] (l={fx1-fx0+1} h={fy1-fy0+1}) fond={fond}")
    print(f"{'':13s} encre x[{b[0]}..{b[2]}] y[{b[1]}..{b[3]}] (l={b[2]-b[0]+1} h={b[3]-b[1]+1})")
    print(f"{'':13s} MARGES  gauche={b[0]-fx0}  droite={fx1-b[2]}  haut={b[1]-fy0}  bas={fy1-b[3]}")

print("\n=== SOUS-TITRE DE LA CARTE 1 (fenetre bornee a x<430, hors statut) ===")
for nom, im, y0, y1, bg in [("ref", ref, 996, 1055, (46, 33, 20)), ("cap", cap, 1072, 1132, (46, 34, 22))]:
    b = ink(im, 200, 430, y0, y1, bg, 22)
    print(f"{nom}  encre x[{b[0]}..{b[2]}] y[{b[1]}..{b[3]}]  largeur={b[2]-b[0]+1} hauteur={b[3]-b[1]+1}")

print("\n=== ARITHMETIQUE : la ligne unique tiendrait-elle dans la capture ? ===")
# largeur d'encre de la chaine sur 1 ligne, mesuree dans la MEME image (carte 2)
L1 = 338  # mesure du script 04 : identique ref (338) et capture (338)
for nom, sous_droite, pastille_gauche in [("ref", 356, 826), ("cap", 355, 808)]:
    libre = pastille_gauche - sous_droite
    print(f"{nom}  encre du sous-titre finit a x={sous_droite} ; cadre de pastille commence a x={pastille_gauche}")
    print(f"{nom}  espace libre = {libre} px ; la chaine sur 1 ligne mesure {L1} px -> "
          f"{'TIENT' if libre >= L1 else 'NE TIENT PAS'} (marge {libre - L1:+d} px)")
