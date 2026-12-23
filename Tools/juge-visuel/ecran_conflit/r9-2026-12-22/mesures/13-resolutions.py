#!/usr/bin/env python3
# 13 - Autres resolutions : proportions, gouttiere, ascenseur, ce qui est coupe.
from PIL import Image

import os
ICI = os.path.dirname(os.path.abspath(__file__))
R = os.path.dirname(os.path.dirname(os.path.dirname(ICI))) + "/"   # .../Tools/juge-visuel/
IM = {
    "ref 2102":   R + "ecran_conflit/reference-1080x2102.png",
    "p2400":      R + "recapture-2026-12-23/planche_le_conflit_design_system_1080x2400.png",
    "p1920":      R + "recapture-2026-12-23/planche_le_conflit_design_system_1080x1920.png",
    "p1920_bas":  R + "recapture-2026-12-23/planche_le_conflit_design_system_1080x1920_bas.png",
    "histo 2400": R + "recapture-2026-12-23/conflit_historique_sans_rang_deterministe.png",
    "choisi 2400": R + "recapture-2026-12-23/conflit_coup_choisi_deterministe.png",
}
ims = {k: Image.open(p).convert("RGB") for k, p in IM.items()}
for k, im in ims.items():
    print(f"{k:12s} {im.size}")

print("\n=== ASCENSEUR : colonne claire isolee a droite (x>1040), hors fond ===")
for k, im in ims.items():
    w, h = im.size
    trouve = []
    for x in range(1040, w):
        col = [im.getpixel((x, y)) for y in range(int(h * 0.25), int(h * 0.70), 4)]
        fond = [im.getpixel((x - 14, y)) for y in range(int(h * 0.25), int(h * 0.70), 4)]
        n = sum(1 for a, b in zip(col, fond) if a[0] - b[0] > 12)
        if n > len(col) * 0.5:
            trouve.append(x)
    if trouve:
        x = trouve[len(trouve) // 2]
        ys = [y for y in range(int(h * 0.15), h) if im.getpixel((x, y))[0] - im.getpixel((x - 14, y))[0] > 12]
        print(f"{k:12s} ascenseur x[{trouve[0]}..{trouve[-1]}] largeur={len(trouve)} px  "
              f"y[{ys[0]}..{ys[-1]}] hauteur={ys[-1]-ys[0]+1}  teinte={im.getpixel((x, (ys[0]+ys[-1])//2))}")
    else:
        print(f"{k:12s} aucun ascenseur detecte")

print("\n=== GOUTTIERE : bords gauche/droit des cartes, en % de la largeur ===")
CARTE = {"ref 2102": 1106, "p2400": 1178, "p1920": 1077, "p1920_bas": 847, "histo 2400": 1227, "choisi 2400": 1178}
for k, y in CARTE.items():
    im = ims[k]
    xs = [x for x in range(0, 1080)
          if max(abs(im.getpixel((x, y))[c] - (61, 48, 36)[c]) for c in range(3)) < 22]
    if xs and xs[-1] - xs[0] > 500:
        print(f"{k:12s} y={y}  carte x[{xs[0]}..{xs[-1]}] l={xs[-1]-xs[0]+1}  "
              f"gouttiere gauche={100.0*xs[0]/1080:.2f} %  droite={100.0*(1079-xs[-1])/1080:.2f} %")
    else:
        print(f"{k:12s} y={y}  pas de trait de carte a cette rangee (segments={len(xs)})")

print("\n=== PROPORTIONS VERTICALES (frontiere decor->corps, en % de la hauteur) ===")
for k, im in ims.items():
    w, h = im.size
    for y in range(int(h * 0.15), int(h * 0.30)):
        px = [im.getpixel((x, y)) for x in range(40, 1040, 6)]
        r = sorted(p[0] for p in px)[len(px) // 2]
        b = sorted(p[2] for p in px)[len(px) // 2]
        if r > b + 6:
            print(f"{k:12s} corps a y={y} = {100.0*y/h:.2f} % de la hauteur")
            break

print("\n=== CE QUI EST COUPE AU BAS DE LA ZONE DEFILANTE ===")
# rangee juste au-dessus du bandeau bas : y du filet clair du bandeau
for k, ybande in [("p1920", 1392), ("p1920_bas", 1392), ("histo 2400", 2174), ("p2400", 1893)]:
    im = ims[k]
    ligne = [im.getpixel((x, ybande - 2)) for x in range(51, 1029)]
    clairs = sum(1 for p in ligne if p[0] > 60)
    print(f"{k:12s} derniere rangee du corps y={ybande-2} : {clairs}/978 px clairs (>60) "
          f"-> {'du contenu est tranche par le bord' if clairs > 10 else 'rien de tranche'}")
