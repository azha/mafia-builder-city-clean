#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Zone « La chaîne » : capture 2400 contre le cadre 154 (㉚ la chaîne vue du graphe).

usage : 05-chaine.py <cadre-154.png>

Ancrage Y : haut de la plaque « La chaîne » (ref154 434 / cap2400 1164 ⇒ offset +730).
TÉMOIN de carte : la 5ᵉ carte du cadre 154 (« Réserve Nock », pastille VERTE, pastille
« Rien ne bloque », titre sur 2 lignes) — l'homologue d'état des 5 cartes de la capture,
qui sont toutes vertes. Prendre la 1ʳᵉ (rouge « Ne livre plus ») serait le mauvais témoin.
CONTRÔLE POSITIF : la largeur de la colonne de cartes ; CONTRÔLE NÉGATIF : la pastille de la
1ʳᵉ carte du 154 (rouge) doit sortir une couleur DIFFÉRENTE de celle du témoin vert.
"""
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from commun import ouvrir, mediane_fenetre, hauteur_capitale, CAP

ref = ouvrir(sys.argv[1])
cap = ouvrir(os.path.join(CAP, "E03_Chanedappro_1080x2400.png"))
OFF = 730  # cap_y = ref_y + 730
print(f"\nancrage Y zone chaîne : cap_y = ref_y + {OFF}  (plaque « La chaîne » ref154 434 / cap 1164)")

print("\n=== plaque « La chaîne » ===")
for nom, im, y0 in (("ref154 ", ref, 434), ("cap2400", cap, 1164)):
    print(f"  {nom} aplat plaque {mediane_fenetre(im, 540, y0+20, 6)}")
for nom, im, b in (("ref154  titre « La chaîne »", ref, (50, 470, 500, 530)),
                   ("cap2400 titre « La chaîne »", cap, (50, 1200, 500, 1260))):
    r = hauteur_capitale(im, b, False, 60)
    px = [im.getpixel((x, y)) for x in range(b[0], b[2]) for y in range(b[1], b[3])]
    px.sort(key=lambda p: -(p[0] + p[1] + p[2]))
    print(f"  {nom}: encre y {r[0]}..{r[1]} h={r[2]} px ({r[2]/3.6:.1f} CSS) couleur≈"
          f"{tuple(sorted(c[k] for c in px[:60])[30] for k in range(3))}")
for nom, im, b in (("ref154  sous-titre", ref, (50, 538, 900, 578)),
                   ("cap2400 sous-titre", cap, (50, 1268, 900, 1308))):
    r = hauteur_capitale(im, b, False, 40)
    px = [im.getpixel((x, y)) for x in range(b[0], b[2]) for y in range(b[1], b[3])]
    px.sort(key=lambda p: -(p[0] + p[1] + p[2]))
    print(f"  {nom}: encre y {r[0]}..{r[1]} h={r[2]} px couleur≈"
          f"{tuple(sorted(c[k] for c in px[:60])[30] for k in range(3))}")

print("\n=== intitulé « LES MAILLONS » ===")
for nom, im, b in (("ref154 ", ref, (40, 636, 400, 672)), ("cap2400", cap, (40, 1366, 400, 1402))):
    r = hauteur_capitale(im, b, False, 30)
    xs = [x for x in range(b[0], b[2]) for y in range(b[1], b[3]) if im.getpixel((x, y))[0] > 80]
    px = [im.getpixel((x, y)) for x in range(b[0], b[2]) for y in range(b[1], b[3])]
    px.sort(key=lambda p: -(p[0] + p[1] + p[2]))
    print(f"  {nom}: encre y {r[0]}..{r[1]} h={r[2]} px ; x {min(xs)}..{max(xs)} ; couleur≈"
          f"{tuple(sorted(c[k] for c in px[:40])[20] for k in range(3))}")

print("\n=== cartes de maillon : bbox, aplat, rayon, écart ===")


def cartes(im, y0, y1, fond_max=30):
    """Une carte = bande de lignes dont le pixel (x=540) est plus clair que le fond de page."""
    ys = [y for y in range(y0, y1) if im.getpixel((60, y))[0] > fond_max]
    grp, cur = [], []
    for y in ys:
        if cur and y - cur[-1] > 2:
            grp.append(cur); cur = []
        cur.append(y)
    if cur: grp.append(cur)
    return [(g[0], g[-1]) for g in grp if len(g) > 40]


for nom, im, y0, y1 in (("ref154 ", ref, 650, 1450), ("cap2400", cap, 1380, 1810)):
    cs = cartes(im, y0, y1)
    print(f"  {nom} {len(cs)} cartes : " + ", ".join(f"y {a}..{b}(h={b-a+1})" for a, b in cs))
    if len(cs) > 1:
        print(f"          écart entre cartes : {[cs[i+1][0]-cs[i][1]-1 for i in range(len(cs)-1)]} px")
    for a, b in cs[:1]:
        xs = [x for x in range(0, 1080) if im.getpixel((x, (a + b) // 2))[0] > 30]
        print(f"          1re carte : x {xs[0]}..{xs[-1]} (l={xs[-1]-xs[0]+1}, {(xs[-1]-xs[0]+1)/3.6:.1f} CSS) ; "
              f"aplat={mediane_fenetre(im, 600, (a+b)//2, 5)}")
        # rayon : retrait du bord gauche sur les 1res lignes
        dec = []
        for dy in range(0, 16):
            r = [x for x in range(0, 1080) if im.getpixel((x, a + dy))[0] > 30]
            dec.append(r[0] - xs[0] if r else None)
        print(f"          retrait du coin haut-gauche par ligne : {dec}")

print("\n=== TÉMOIN : 5ᵉ carte du 154 (verte) contre les cartes de la capture ===")
# pastille ronde
print("  pastille ronde :")
for nom, im, b in (("ref154 c5 (verte) ", ref, (80, 1310, 135, 1375)),
                   ("ref154 c1 (rouge) ", ref, (80, 710, 135, 775)),
                   ("cap2400 c1 (verte)", cap, (80, 1440, 135, 1505))):
    pts = [(x, y) for x in range(b[0], b[2]) for y in range(b[1], b[3])
           if max(im.getpixel((x, y))) > 90 and im.getpixel((x, y))[1] > 40]
    if pts:
        xs = [p[0] for p in pts]; ys = [p[1] for p in pts]
        cx, cy = (min(xs) + max(xs)) // 2, (min(ys) + max(ys)) // 2
        print(f"    {nom} bbox x {min(xs)}..{max(xs)} y {min(ys)}..{max(ys)} "
              f"Ø={max(xs)-min(xs)+1}×{max(ys)-min(ys)+1} ; centre={mediane_fenetre(im, cx, cy, 3)}")
    else:
        print(f"    {nom} aucune pastille trouvée")

print("  étiquette « Rien ne bloque » :")
for nom, im, b in (("ref154 c5 ", ref, (700, 1300, 1040, 1390)), ("cap2400 c1", cap, (700, 1430, 1040, 1520))):
    pts = [(x, y) for x in range(b[0], b[2]) for y in range(b[1], b[3])
           if im.getpixel((x, y))[1] > 90 and im.getpixel((x, y))[1] - im.getpixel((x, y))[0] > 15]
    xs = [p[0] for p in pts]; ys = [p[1] for p in pts]
    print(f"    {nom} bbox x {min(xs)}..{max(xs)} (l={max(xs)-min(xs)+1}) y {min(ys)}..{max(ys)} "
          f"(h={max(ys)-min(ys)+1}) ; bord={mediane_fenetre(im, (min(xs)+max(xs))//2, min(ys)+1, 0)}")
    r = hauteur_capitale(im, (min(xs) + 20, min(ys) + 10, max(xs) - 20, max(ys) - 10), False, 50)
    px = [im.getpixel((x, y)) for x in range(min(xs) + 20, max(xs) - 20) for y in range(min(ys) + 10, max(ys) - 10)]
    px.sort(key=lambda p: -(p[0] + p[1] + p[2]))
    print(f"    {nom} texte : h={r[2]} px ({r[2]/3.6:.1f} CSS) couleur≈"
          f"{tuple(sorted(c[k] for c in px[:40])[20] for k in range(3))} ; "
          f"fond de l'étiquette={mediane_fenetre(im, (min(xs)+max(xs))//2, min(ys)+8, 2)}")

print("\n  nom du maillon (sérif gras) :")
for nom, im, b in (("ref154 c5 ", ref, (148, 1300, 690, 1390)), ("cap2400 c1", cap, (148, 1430, 690, 1520))):
    r = hauteur_capitale(im, b, False, 60)
    px = [im.getpixel((x, y)) for x in range(b[0], b[2]) for y in range(b[1], b[3])]
    px.sort(key=lambda p: -(p[0] + p[1] + p[2]))
    xs = [x for x in range(b[0], b[2]) for y in range(b[1], b[3]) if im.getpixel((x, y))[0] > 150]
    print(f"    {nom} encre y {r[0]}..{r[1]} ; x min={min(xs)} ; couleur≈"
          f"{tuple(sorted(c[k] for c in px[:60])[30] for k in range(3))}")
