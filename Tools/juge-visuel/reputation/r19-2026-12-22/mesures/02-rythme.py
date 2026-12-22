#!/usr/bin/env python3
# 02 - Rythme vertical : profil d'ENCRE par ligne dans le panneau, et frontieres (liserés
# horizontaux pleine largeur des sous-panneaux).
# Repere pose par 01 : panneau REF y0=452 x0=21..1058 ; JEU-2400 y0=731 x0=18..1061 ;
# JEU-1920 y0=251. Hauteur du panneau = 1627 px dans les 3 cas (controle positif de 01).
# y_panneau = y - y0  => comparable px a px.
# Controle positif attendu : la frontiere "filet or sous la plaque de titre" au meme y_panneau.
# Controle negatif attendu : les frontieres du bas divergent si du contenu manque.
from PIL import Image

R = "/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel"
CAS = [
    ("REF-nominal", f"{R}/reputation/reference-1080x2102.png", 452, 21, 1058),
    ("JEU-2400", f"{R}/passe-complete-2026-12-22/002-screen-b3-reputation-1080x2400.png", 731, 18, 1061),
    ("JEU-1920", f"{R}/passe-complete-2026-12-22/002-screen-b3-reputation-1080x1920.png", 251, 18, 1061),
]


def lum(p):
    return (p[0] * 299 + p[1] * 587 + p[2] * 114) // 1000


for nom, chemin, y0, px0, px1 in CAS:
    im = Image.open(chemin).convert("RGB")
    print(f"=== {nom}: {chemin.split('/')[-1]} taille={im.size} panneau y0={y0} x=[{px0},{px1}]")
    px = im.load()
    xa, xb = px0 + 12, px1 - 12
    n_ech = len(range(xa, xb, 2))
    profil = []
    for y in range(y0 + 4, y0 + 1627 - 4):
        vals = [lum(px[x, y]) for x in range(xa, xb, 2)]
        vals_tri = sorted(vals)
        med = vals_tri[len(vals_tri) // 2]
        encre = sum(1 for v in vals if v > 60)       # pixels clairs = texte/liseré
        profil.append((y - y0, med, encre))
    # frontieres : lignes ou >= 88% des echantillons sont de l'encre (liseré horizontal continu)
    seuil = int(0.88 * n_ech)
    runs, cur = [], None
    for yy, med, encre in profil:
        if encre >= seuil:
            cur = [yy, yy] if cur is None else [cur[0], yy]
        else:
            if cur:
                runs.append((cur[0], cur[1]))
            cur = None
    if cur:
        runs.append((cur[0], cur[1]))
    print(f"  n_echantillons/ligne={n_ech} seuil_liseré={seuil}")
    print(f"  liserés horizontaux pleine largeur (y_panneau debut-fin) : {runs}")
    # bandes d'encre (texte) : regroupe les lignes ou encre > 2% et < 88%
    bandes, cur = [], None
    for yy, med, encre in profil:
        if 0.02 * n_ech < encre < seuil:
            cur = [yy, yy, encre] if cur is None else [cur[0], yy, max(cur[2], encre)]
        else:
            if cur and cur[1] - cur[0] >= 4:
                bandes.append((cur[0], cur[1], cur[2]))
            cur = None
    if cur and cur[1] - cur[0] >= 4:
        bandes.append((cur[0], cur[1], cur[2]))
    print(f"  bandes d'encre (debut, fin, pic) : {bandes}")
    print()
