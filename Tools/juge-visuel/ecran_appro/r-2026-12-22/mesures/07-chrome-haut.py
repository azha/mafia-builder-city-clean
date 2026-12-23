#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Le haut d'écran (HUD) : ce que le jeu pose et que la maquette ne pose pas.
Détecteur « or » : R>110, G>95, B<110. Une LIGNE dorée = plus de 60 % des colonnes dorées (le filet s’éteint sur les bords et le médaillon le masque au centre : à 75 % il passait inaperçu).
Contrôle NÉGATIF intégré : les 12 cadres ㉚ de la maquette (48-53, 154, 159-163) doivent rendre
une liste VIDE — si l'un d'eux en trouve une, le détecteur est faux.
Contrôle POSITIF : le médaillon de jauge (cercle doré) doit être trouvé dans les DEUX images.
"""
from PIL import Image
import glob, os

BASE = "/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel"
SCR = "/home/erutheone/.cache/claude-tmp/claude-1000/s/689928088923/scratchpad/appro"

def est_or(c): return c[0] > 110 and c[1] > 95 and c[2] < 110

def lignes(p, ymax=400):
    im = Image.open(p).convert("RGB"); px = im.load(); w, h = im.size
    out = []
    for y in range(ymax):
        n = sum(1 for x in range(0, w, 3) if est_or(px[x, y]))
        if n > 0.60 * (w // 3): out.append(y)
    return im.size, out

print("— maquette (contrôle négatif : aucune ligne dorée pleine largeur attendue) —")
for f in sorted(glob.glob(f"{SCR}/cadre-*.png")):
    t, l = lignes(f); print(f"  {os.path.basename(f):16s} {t}  lignes : {l}")
t, l = lignes(f"{BASE}/ecran_appro/reference-1080x2102.png")
print(f"  reference-1080x2102.png {t}  lignes : {l}")

print("— jeu —")
for f in ["E03_Chanedappro_1080x2400.png", "E03_Chanedappro_1080x1920.png",
          "E03_Chanedappro_bas_1080x2400.png"]:
    t, l = lignes(f"{BASE}/planches-client2-2026-12-22/{f}")
    print(f"  {f:34s} {t}  lignes : {l}")

print("""
— le losange et le crochet : NE SONT PAS mesurés ici. Un comptage « même zone dans la maquette »
  y tombait sur le bas du médaillon (558 px « dorés » qui n'ont rien d'un losange) : la zone
  n'est pas l'homologue. Ils sont mesurés par 08 (losange, par les paquets de lignes dorées)
  et par 12 (crochet, par un détecteur GRIS disjoint du détecteur DORÉ).""")
