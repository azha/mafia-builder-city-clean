# Point 3b : l'arrivee du pupitre (g4) par-dessus la fiche (g3).
# Mesure 1 : le TITRE DORE de la fiche reste visible au-dessus du pupitre (fantome tronque).
#   Detection : pixels dores (r>110, g>80, r-b>55) dans la bande au-dessus du titre blanc du pupitre.
# CONTROLE POSITIF : la MEME detection sur g3 (fiche seule) doit trouver le titre dore ENTIER,
#   avec une hauteur d'encre franchement superieure -> l'instrument sait lire ce titre.
# CONTROLE NEGATIF : la meme detection dans la bande 200 px AU-DESSUS du panneau (decor 3D)
#   doit rendre tres peu de px dores et AUCUNE ligne pleine.
import os
from PIL import Image
D = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'captures')

def dore(p):
    r,g,b = p
    return r>110 and g>80 and (r-b)>55 and g>=b

def profil_dore(im, x0, x1, y0, y1):
    px = im.load(); lignes = []
    for y in range(y0,y1):
        n = sum(1 for x in range(x0,x1) if dore(px[x,y]))
        lignes.append((y,n))
    return lignes

def bande_encre(lignes, seuil=3):
    ys = [y for y,n in lignes if n >= seuil]
    return (min(ys), max(ys), max(ys)-min(ys)+1, sum(n for y,n in lignes if n>=seuil)) if ys else None

for n, ytop, ybot, label in [
    ('g3_fiche_labo_1080x2400.png', 1620, 1800, 'g3 2400 titre de fiche (CONTROLE POSITIF)'),
    ('g3_fiche_labo_1080x1920.png', 1140, 1320, 'g3 1920 titre de fiche (CONTROLE POSITIF)'),
    ('g4_apres_cuire_1080x2400.png', 1620, 1740, 'g4 2400 fantome au-dessus du pupitre'),
    ('g4_apres_cuire_1080x1920.png', 1150, 1270, 'g4 1920 fantome au-dessus du pupitre'),
]:
    im = Image.open(os.path.join(D,n)).convert('RGB')
    print(f"\n== {label} — {n} ouverte en {im.size}")
    lig = profil_dore(im, 260, 820, ytop, ybot)
    b = bande_encre(lig)
    if b:
        print(f"   encre doree : y {b[0]}..{b[1]}  hauteur={b[2]} px  total={b[3]} px dores")
        for y,c in lig:
            if c: print(f"      y={y} : {c} px")
    else:
        print("   aucune encre doree")
    # controle negatif : decor 200 px plus haut
    lig2 = profil_dore(im, 260, 820, ytop-260, ytop-60)
    b2 = bande_encre(lig2)
    print(f"   CONTROLE NEGATIF decor (y {ytop-260}..{ytop-60}) : " + (f"{b2[3]} px dores sur {b2[2]} lignes" if b2 else "0 px dore"))
