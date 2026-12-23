#!/usr/bin/env python3
# 01 - Reperes : taille des images, bbox du panneau a liseré or, echelle/offset.
# Controle positif : la largeur des 4 images doit etre 1080 (meme largeur => comparaison en px bruts
# legitime UNE FOIS l'offset vertical pose).
# Controle negatif : la hauteur doit differer (2102 / 2400 / 1920).
from PIL import Image
import os

R = "/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel"
IMGS = {
    "REF-nominal":   f"{R}/reputation/reference-1080x2102.png",
    "REF-derive":    f"{R}/reputation/reference-derive-1080x2102.png",
    "REF-indet":     f"{R}/reputation/reference-indetermine-1080x2102.png",
    "JEU-2400":      f"{R}/passe-complete-2026-12-22/002-screen-b3-reputation-1080x2400.png",
    "JEU-1920":      f"{R}/passe-complete-2026-12-22/002-screen-b3-reputation-1080x1920.png",
    "JEU-1920-t1s":  f"{R}/passe-complete-2026-12-22/004-screen-b3-reputation-t1s-1080x1920.png",
}

def est_or(p):
    r, g, b = p[0], p[1], p[2]
    return r > 110 and 80 < g < 230 and b < 140 and r - b > 55 and r >= g


def bbox_or(im):
    """bbox des pixels 'or' = liseré du panneau + titres. On cherche les colonnes/lignes
    ou une LONGUE serie verticale/horizontale d'or existe (un liseré, pas un glyphe)."""
    w, h = im.size
    px = im.convert("RGB").load()
    # colonnes : compte d'or par colonne
    colonnes = []
    for x in range(w):
        n = sum(1 for y in range(0, h, 4) if est_or(px[x, y]))
        colonnes.append(n)
    lignes = []
    for y in range(h):
        n = sum(1 for x in range(0, w, 4) if est_or(px[x, y]))
        lignes.append(n)
    # un liseré vertical de panneau : > 50% de la hauteur du panneau -> seuil sur h/4 echantillons
    seuil_c = max(colonnes) * 0.6
    seuil_l = max(lignes) * 0.6
    cs = [x for x, n in enumerate(colonnes) if n >= seuil_c]
    ls = [y for y, n in enumerate(lignes) if n >= seuil_l]
    return (cs[0], ls[0], cs[-1], ls[-1]), colonnes, lignes


for nom, chemin in IMGS.items():
    im = Image.open(chemin)
    print(f"{nom:14s} {os.path.basename(chemin):52s} taille={im.size}")

print()
print("--- liseré or du panneau (colonnes extremes a forte densite d'or) ---")
for nom, chemin in IMGS.items():
    im = Image.open(chemin)
    (x0, y0, x1, y1), col, lig = bbox_or(im)
    print(f"{nom:14s} panneau x=[{x0},{x1}] larg={x1-x0+1}  "
          f"premiere/derniere ligne or dense y=[{y0},{y1}] haut={y1-y0+1}")
