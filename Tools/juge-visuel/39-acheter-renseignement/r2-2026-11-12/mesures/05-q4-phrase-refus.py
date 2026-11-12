#!/usr/bin/env python3
"""Q4 — la phrase du refus « pas assez d'argent » (E14c) est-elle celle de la maquette (cadre-175) ?

Et, en temoin de la meme famille, la phrase « rien a reveler » (E14d vs cadre-176).

On mesure, sur la bande d'encre du panneau trouvee par 04-q3-panneau-refus.py :
  - la boite d'encre de la phrase (x0..x1, y0..y1) et sa LARGEUR
  - la hauteur de CAPITALE (ici : hauteur de l'encre des lettres sans jambage ni hampe,
    prise sur la colonne du premier mot) — approchee par la hauteur du corps principal
  - la couleur de l'encre : mediane des pixels les PLUS satures de la bande
  - la couleur du surtitre
et on EXPORTE les bandes en PNG cote a cote, pour que le MOT soit lu, pas devine.

CONTROLE POSITIF : le surtitre de cadre-175 et celui de cadre-176 sont le MEME texte
  (« ACHETER DU RENSEIGNEMENT ») -> meme largeur d'encre a <= 2 px.
CONTROLE NEGATIF : la phrase de cadre-175 et celle de cadre-176 sont DIFFERENTES
  -> largeurs d'encre nettement differentes.
"""
import os
from PIL import Image

D = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
M = os.path.dirname(os.path.abspath(__file__))


def ouvrir(p):
    im = Image.open(p).convert("RGB")
    print(f"    OUVERT {os.path.relpath(p, D)} -> {im.size[0]}x{im.size[1]}")
    return im


def boite_encre(im, y0, y1, x0=70, x1=1010, seuil=18):
    px = im.load()
    fond = sorted(sum(px[x, y]) for y in range(y0, y1 + 1) for x in range(x0, x1, 7))
    fond = fond[len(fond) // 2] / 3.0
    xs, ys = [], []
    for y in range(y0, y1 + 1):
        for x in range(x0, x1):
            if abs(sum(px[x, y]) / 3.0 - fond) > seuil:
                xs.append(x)
                ys.append(y)
    if not xs:
        return None, None
    return (min(xs), min(ys), max(xs), max(ys)), fond


def teinte(im, bbox, fond, seuil=40):
    px = im.load()
    x0, y0, x1, y1 = bbox
    cand = [px[x, y] for y in range(y0, y1 + 1) for x in range(x0, x1 + 1)
            if sum(px[x, y]) / 3.0 - fond > seuil]
    if not cand:
        return None
    cand.sort(key=lambda c: -sum(c))
    n = max(1, len(cand) // 20)
    top = cand[:n]
    return tuple(sorted(c[k] for c in top)[len(top) // 2] for k in range(3))


CAS = [
    ("REF cadre-175  surtitre", f"{D}/reference/cadre-175.png", 1839, 1854),
    ("REF cadre-175  phrase  ", f"{D}/reference/cadre-175.png", 1881, 1926),
    ("JEU E14c/1920  surtitre", f"{D}/captures/E14c_Renseignement_1080x1920.png", 1437, 1452),
    ("JEU E14c/1920  phrase  ", f"{D}/captures/E14c_Renseignement_1080x1920.png", 1483, 1528),
    ("JEU E14c/2400  phrase  ", f"{D}/captures/E14c_Renseignement_1080x2400.png", 1963, 2008),
    ("REF cadre-176  surtitre", f"{D}/reference/cadre-176.png", 1839, 1854),
    ("REF cadre-176  phrase  ", f"{D}/reference/cadre-176.png", 1881, 1926),
    ("JEU E14d/1920  surtitre", f"{D}/captures/E14d_Renseignement_1080x1920.png", 1437, 1452),
    ("JEU E14d/1920  phrase  ", f"{D}/captures/E14d_Renseignement_1080x1920.png", 1483, 1528),
    ("JEU E14d/2400  phrase  ", f"{D}/captures/E14d_Renseignement_1080x2400.png", 1963, 2008),
]

print("=== Q4 — la phrase du refus ===\n")
res = {}
bandes = []
for nom, f, y0, y1 in CAS:
    print(f"  [{nom}]")
    im = ouvrir(f)
    bb, fond = boite_encre(im, y0 - 4, y1 + 4)
    t = teinte(im, bb, fond)
    larg = bb[2] - bb[0] + 1
    haut = bb[3] - bb[1] + 1
    print(f"      encre bbox x={bb[0]}..{bb[2]} (largeur {larg} px, {100*larg/1080:.2f} % de 1080)"
          f"  y={bb[1]}..{bb[3]} (hauteur {haut} px)")
    print(f"      fond du panneau lum={fond:.1f}  ·  teinte de l'encre={t}")
    res[nom.strip()] = dict(bb=bb, larg=larg, haut=haut, teinte=t)
    bandes.append((nom.strip(), im.crop((bb[0] - 8, bb[1] - 6, bb[2] + 8, bb[3] + 6))))
    print()

# planche de lecture : les bandes empilees, pour LIRE les mots
lw = max(b.size[0] for _, b in bandes)
lh = sum(b.size[1] + 14 for _, b in bandes)
planche = Image.new("RGB", (lw, lh), (0, 0, 0))
y = 0
for _, b in bandes:
    planche.paste(b, (0, y))
    y += b.size[1] + 14
planche.save(f"{M}/q4-bandes.png")
print(f"  planche de lecture ecrite : mesures/q4-bandes.png -> {planche.size[0]}x{planche.size[1]}")
print("  ordre des bandes (haut -> bas) :")
for nom, _ in bandes:
    print(f"    - {nom}")

print("\n=== COMPARAISON ===")
for a, b, lib in (
        ("REF cadre-175  surtitre", "JEU E14c/1920  surtitre", "surtitre 175 vs E14c"),
        ("REF cadre-175  phrase", "JEU E14c/1920  phrase", "PHRASE   175 vs E14c/1920"),
        ("REF cadre-175  phrase", "JEU E14c/2400  phrase", "PHRASE   175 vs E14c/2400"),
        ("REF cadre-176  phrase", "JEU E14d/1920  phrase", "PHRASE   176 vs E14d/1920"),
        ("REF cadre-176  phrase", "JEU E14d/2400  phrase", "PHRASE   176 vs E14d/2400")):
    A, B = res[a], res[b]
    print(f"  {lib:26s} largeur {A['larg']:4d} -> {B['larg']:4d} px "
          f"({100*(B['larg']-A['larg'])/A['larg']:+5.1f} %) · hauteur {A['haut']:3d} -> {B['haut']:3d} px"
          f" · teinte {A['teinte']} -> {B['teinte']}")

print("\n=== CONTROLES DE L'INSTRUMENT ===")
s175 = res["REF cadre-175  surtitre"]["larg"]
s176 = res["REF cadre-176  surtitre"]["larg"]
p175 = res["REF cadre-175  phrase"]["larg"]
p176 = res["REF cadre-176  phrase"]["larg"]
print(f"  positif  surtitre identique dans les deux cadres : {s175} px vs {s176} px "
      f"-> delta={abs(s175-s176)} px (attendu <= 2)")
print(f"  negatif  phrases differentes dans les deux cadres : {p175} px vs {p176} px "
      f"-> delta={abs(p175-p176)} px (attendu >> 2) -> discrimine : {abs(p175-p176) > 20}")
