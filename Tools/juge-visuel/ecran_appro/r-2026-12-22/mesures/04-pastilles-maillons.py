#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Les pastilles d'état des maillons (« Rien ne bloque ») : le cadre contient-il son texte ?
Méthode : dans une fenêtre, « clair » = L > fond + 25. Les MONTANTS du cadre sont les colonnes
dont la hauteur claire ≥ 80 % de la hauteur claire maximale ; le reste est de l'encre de texte.
On compare ensuite la bbox de l'encre à celle du cadre.
Contrôle positif : dans la RÉFÉRENCE (cadre 154), l'encre doit être STRICTEMENT dans son cadre.
Contrôle négatif : la fenêtre exclut x > 1008 (ascenseur de la liste) — sinon l'instrument
confondrait l'ascenseur et un montant de cadre (il l'a fait au premier jet).
"""
from PIL import Image
import os

BASE = "/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel"
SCR = "/home/erutheone/.cache/claude-tmp/claude-1000/s/689928088923/scratchpad/appro"

def pastille(nom, chemin, etq, x0, y0, x1, y1):
    im = Image.open(chemin).convert("L"); w, h = im.size
    px = im.load()
    vals = sorted(px[x, y] for y in range(y0, y1) for x in range(x0, x1))
    fond = vals[len(vals)//2]
    cols = {}
    clair = []
    for y in range(y0, y1):
        for x in range(x0, x1):
            if px[x, y] > fond + 25:
                clair.append((x, y)); cols[x] = cols.get(x, 0) + 1
    if not clair:
        print(f"  [{etq}] vide"); return
    hmax = max(cols.values())
    montants = sorted(x for x, n in cols.items() if n >= 0.80 * hmax)
    xg, xd = montants[0], montants[-1]
    ys = [p[1] for p in clair]
    # encre = pixels clairs qui ne sont pas sur un montant ni sur les traverses haute/basse
    yb, yh = min(ys), max(ys)
    mset = set(montants)
    # bande centrale (30 %..70 % de la hauteur) : les ARCS des coins arrondis n'y entrent pas —
    # sans cette bande, l'instrument prend un coin pour de l'encre (il l'a fait au deuxième jet).
    ha = yb + 0.30 * (yh - yb); hb = yh - 0.30 * (yh - yb)
    encre = [(x, y) for x, y in clair if x not in mset and ha <= y <= hb]
    ex = [p[0] for p in encre]; ey = [p[1] for p in encre]
    deborde = [x for x in ex if x > xd - 2]
    print(f"  [{etq}]  image {w}x{h}  fond L={fond}")
    print(f"      cadre  : x {xg}..{xd} (largeur {xd-xg+1})   y {yb}..{yh} (hauteur {yh-yb+1})")
    print(f"      encre  : x {min(ex)}..{max(ex)}   y {min(ey)}..{max(ey)} (hauteur {max(ey)-min(ey)+1})")
    print(f"      marge gauche encre-cadre : {min(ex)-xg} px   marge droite : {xd-max(ex)} px"
          f"   → {len(deborde)} px d'encre au niveau ou au-delà du montant droit")

print("=== RÉFÉRENCE cadre 154 (maquette)")
pastille("REF154", f"{SCR}/cadre-154.png", "Rien ne bloque — Réserve Nock", 720, 1320, 1008, 1390)
pastille("REF154", f"{SCR}/cadre-154.png", "Ne livre plus — Soudure Varne", 755, 720, 1008, 790)
pastille("REF154", f"{SCR}/cadre-154.png", "Engorgé — Billard Marr", 760, 850, 1008, 915)
print("=== JEU capture « bas » 1080x2400")
CAP = f"{BASE}/planches-client2-2026-12-22/E03_Chanedappro_bas_1080x2400.png"
pastille("CAPBAS", CAP, "maillon 1 Outillage Halde (coupé en haut)", 745, 1428, 1008, 1482)
pastille("CAPBAS", CAP, "maillon 2 Pressing Varne", 745, 1555, 1008, 1620)
pastille("CAPBAS", CAP, "maillon 3 Réserve Nock", 740, 1675, 1008, 1740)
print("\nCONTRÔLE POSITIF attendu : REF154 → marges gauche ET droite > 0, 0 px au-delà du montant.")
