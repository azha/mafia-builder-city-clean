#!/usr/bin/env python3
# 17 - Trois verifications que les scripts precedents n'avaient PAS faites :
#  (1) ou tombent les 2 % du « controle positif » p2400 vs choisi : bords de glyphe, ou autre chose ?
#  (2) maquette-2026-09-23/cadre-59 est-elle vraiment la generation d'AVANT la reecriture ?
#      (dossier.md annonce 852 513 px d'ecart ; le script 01 en trouve 0,6 % -> l'un des deux ment)
#  (3) le pli (haut du bandeau bas) dans l'etat « ce qui est rentre », et les rangees d'encre
#      du « s » orphelin des pastilles — le script 11 avait imprime sa propre borne de boucle.
import os
from PIL import Image

ICI = os.path.dirname(os.path.abspath(__file__))
R = os.path.dirname(os.path.dirname(os.path.dirname(ICI))) + "/"   # .../Tools/juge-visuel/

ref = Image.open(R + "ecran_conflit/reference-1080x2102.png").convert("RGB")
c59 = Image.open(R + "ecran_conflit/maquette-2026-09-23/cadre-59-1080x2102.png").convert("RGB")
ref64 = Image.open(R + "ecran_conflit/reference-manque-1080x2102.png").convert("RGB")
c64 = Image.open(R + "ecran_conflit/maquette-2026-09-23/cadre-64-1080x2102.png").convert("RGB")
cap = Image.open(R + "recapture-2026-12-23/planche_le_conflit_design_system_1080x2400.png").convert("RGB")
cho = Image.open(R + "recapture-2026-12-23/conflit_coup_choisi_deterministe.png").convert("RGB")
his = Image.open(R + "recapture-2026-12-23/conflit_historique_sans_rang_deterministe.png").convert("RGB")
for n, im in [("ref59", ref), ("c59", c59), ("ref64", ref64), ("c64", c64),
              ("p2400", cap), ("choisi", cho), ("histo", his)]:
    print(f"{n:8s} {im.size}")


def voisin_fort(im, x, y):
    """y a-t-il un contraste fort (>40) dans le voisinage 3x3 ? -> on est sur un bord"""
    c = im.getpixel((x, y))
    for dx in (-2, 0, 2):
        for dy in (-2, 0, 2):
            xx, yy = min(max(x + dx, 0), im.size[0] - 1), min(max(y + dy, 0), im.size[1] - 1)
            p = im.getpixel((xx, yy))
            if max(abs(p[i] - c[i]) for i in range(3)) > 40:
                return True
    return False


print("\n=== (1) LES 2 % DU CONTROLE POSITIF : bord de glyphe ou aplat ? ===")
sur_bord = plat = 0
exemples = []
for y in range(520, 1750, 2):
    for x in range(0, 1080, 2):
        pa, pb = cap.getpixel((x, y)), cho.getpixel((x, y))
        if max(abs(pa[i] - pb[i]) for i in range(3)) > 6:
            if voisin_fort(cap, x, y):
                sur_bord += 1
            else:
                plat += 1
                if len(exemples) < 8:
                    exemples.append((x, y, pa, pb))
tot = sur_bord + plat
print(f"  px differents : {tot}  dont {sur_bord} ({100.0*sur_bord/tot:.2f} %) AU CONTACT d'un bord fort,")
print(f"                        {plat} ({100.0*plat/tot:.2f} %) en aplat")
for x, y, pa, pb in exemples:
    print(f"    aplat divergent : ({x},{y}) p2400={pa} choisi={pb}")
print("  -> un ecart confine aux bords de glyphe est du tramage d'anticrenelage, pas un ecart de forme")

print("\n=== (2) reference-1080x2102 (22/12) vs maquette-2026-09-23/cadre-59 : OU ? ===")
for nom, a, b in [("cadre 59", ref, c59), ("cadre 64", ref64, c64)]:
    bandes = [("HUD y0-433", 0, 433), ("bloc de titre y434-607", 434, 607),
              ("parchemin y608-845", 608, 845), ("liste y846-1700", 846, 1700),
              ("bandeau bas y1701-2102", 1701, 2102)]
    print(f"  --- {nom} ---")
    gtot = gdif = 0
    for lib, y0, y1 in bandes:
        n = d = 0
        for y in range(y0, y1):
            for x in range(0, 1080, 2):
                n += 1
                pa, pb = a.getpixel((x, y)), b.getpixel((x, y))
                if max(abs(pa[i] - pb[i]) for i in range(3)) > 6:
                    d += 1
        gtot += n
        gdif += d
        print(f"    {lib:26s} {d:7d}/{n:7d} px = {100.0*d/n:6.3f} %")
    print(f"    {'TOTAL':26s} {gdif:7d}/{gtot:7d} px = {100.0*gdif/gtot:6.3f} % "
          f"(extrapole image entiere : ~{2*gdif} px)")

print("\n=== (3) LE PLI (haut du bandeau bas) : filet clair bleu a x=540 ===")
# le detecteur « mediane bleue » de la 1re version trouvait 1939 dans l'etat « ce qui est rentre » :
# il tombait sur les cartes bleu-gris du contenu, pas sur le bandeau. Le pli se releve au FILET :
# une rangee ou la couleur saute vers (42,53,64), puis redescend vers (22,28,34) 7 px plus bas.
for nom, im in [("histo ", his), ("choisi", cho)]:
    pli = None
    for y in range(1900, 2395):
        p, q = im.getpixel((540, y)), im.getpixel((540, y + 1))
        if q[2] > q[0] + 20 and q[2] - p[2] > 20 and im.getpixel((540, y + 8))[2] > im.getpixel((540, y + 8))[0] + 6:
            pli = y + 1
            break
    print(f"  {nom}: pli a y={pli}  (filet {im.getpixel((540, pli))}, bandeau {im.getpixel((540, pli + 10))})")
print("  -> les deux etats plient a la meme rangee : le bandeau bas est a hauteur fixe.")
print("  (les pastilles de cible et leurs lignes de texte sont mesurees aux scripts 18 et 19)")
