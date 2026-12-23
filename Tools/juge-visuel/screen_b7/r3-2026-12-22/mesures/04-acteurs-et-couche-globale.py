#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""04 — état ACTEURS contre le cadre 133, et couche globale des trois états.

Le point sensible : `.ac.parti{opacity:.45}` est la seule translucidité D'ÉLÉMENT de l'écran.
C'est là que le piège du projet (maquette composée en sRGB, client en linéaire) se jouerait.
On compare donc le pixel RÉSULTANT, jamais un alpha, et on y adjoint la prédiction sRGB.

La couche globale est prise sur le SEUL rectangle du panneau (liseré compris) : le bandeau HUD
et le dock sont hors périmètre et sont exclus par construction.
"""
import os
from collections import Counter

from PIL import Image

from _outils import (CAP, RND, cerne, contraste, controle, dmax, fin, fond_encre, lum, ouvrir,
                     rendus_presents)

rendus_presents()

print("=== les quatre lignes d'acteur : fond de ligne et couleur du nom ===")
RANGS = {"REF 133": [(381.5, 482.7), (495.2, 596.3), (609.8, 711.0), (723.3, 824.5)],
         "CAP Acteurs": [(386.0, 488.5), (501.9, 603.4), (617.8, 719.3), (733.2, 834.7)]}
mem = {}
for nom, chemin in (("REF 133", os.path.join(RND, "cadre-133.png")),
                    ("CAP Acteurs", os.path.join(CAP, "E12_Dossier_Acteurs_1080x2400.png"))):
    im, px = ouvrir(chemin)
    x0, y0, x1, y1 = cerne(im, px)
    u = x1 - x0 + 1
    print(f"  --- {nom} (u={u}) ---")
    for i, (pa, pb) in enumerate(RANGS[nom]):
        ya, yb = y0 + int(pa * u / 1000) + 8, y0 + int(pb * u / 1000) - 8
        xa, xb = x0 + int(170 * u / 1000), x0 + int(440 * u / 1000)
        fond, enc = fond_encre(px, xa, xb, ya, yb)
        mem[(nom, i)] = (fond, enc)
        print(f"    ligne {i + 1} (y {ya}..{yb})  fond={fond}  nom={enc}"
              f"  contraste={contraste(enc, fond):.2f}:1")
    # zone de droite : la maquette n'y met que le statut, la capture y ajoute un bouton
    xa, xb = x0 + int(670 * u / 1000), x0 + int(910 * u / 1000)
    pa, pb = RANGS[nom][0]
    fond, enc = fond_encre(px, xa, xb, y0 + int(pa * u / 1000) + 8, y0 + int(pb * u / 1000) - 8)
    print(f"    zone DROITE de la ligne 1 : fond={fond} encre={enc} {''}"
          f"  contraste={contraste(enc, fond):.2f}:1")

print()
print("=== `.ac.parti` (opacity .45) : pixel RÉSULTANT vs prédiction sRGB ===")
for nom in ("REF 133", "CAP Acteurs"):
    bg_ligne, _ = mem[(nom, 2)]           # fond d'une ligne NON translucide
    bg_parti, txt_parti = mem[(nom, 3)]
    # fond de `.elast` sous lequel la ligne translucide est composée
    im, px = ouvrir(os.path.join(RND, "cadre-133.png") if nom == "REF 133"
                    else os.path.join(CAP, "E12_Dossier_Acteurs_1080x2400.png"))
    x0, y0, x1, y1 = cerne(im, px)
    u = x1 - x0 + 1
    elast, _ = fond_encre(px, x0 + int(400 * u / 1000), x0 + int(700 * u / 1000),
                          y0 + int(900 * u / 1000), y0 + int(960 * u / 1000))
    pred_fond = tuple(round(.45 * bg_ligne[i] + .55 * elast[i]) for i in range(3))
    pred_txt = tuple(round(.45 * 234 + .55 * elast[0]) if i == 0 else
                     round(.45 * (224, 200)[i - 1] + .55 * elast[i]) for i in range(3))
    print(f"  {nom:12s} fond `.elast`={elast}  fond ligne pleine={bg_ligne}")
    print(f"  {'':12s} fond translucide MESURÉ {bg_parti} / PRÉDIT sRGB {pred_fond}"
          f"  Δmax={dmax(bg_parti, pred_fond)}")
    print(f"  {'':12s} nom  translucide MESURÉ {txt_parti} / PRÉDIT sRGB {pred_txt}"
          f"  Δmax={dmax(txt_parti, pred_txt)}")
    mem[(nom, "pred")] = (pred_fond, pred_txt)

print()
print("=== couche globale sur le SEUL panneau (liseré compris) ===")
TOUS = [("REF 131", os.path.join(RND, "cadre-131.png")),
        ("CAP Pistes", os.path.join(CAP, "E12_Dossier_Pistes_1080x2400.png")),
        ("REF 133", os.path.join(RND, "cadre-133.png")),
        ("CAP Acteurs", os.path.join(CAP, "E12_Dossier_Acteurs_1080x2400.png")),
        ("REF 135", os.path.join(RND, "cadre-135.png")),
        ("CAP Vide", os.path.join(CAP, "E12_Dossier_Vide_1080x2400.png"))]
glob = {}
for nom, chemin in TOUS:
    im, px = ouvrir(chemin)
    x0, y0, x1, y1 = cerne(im, px)
    sous = im.crop((x0, y0, x1 + 1, y1 + 1))
    pts = list(sous.getdata())
    n = len(pts)
    moy = sum(lum(p) for p in pts) / n
    base = sorted(lum(p) for p in pts)[n // 2]
    dens = sum(1 for p in pts if lum(p) > base * 3 + 0.004) / n
    glob[nom] = (moy, dens)
    pal = Counter(sous.quantize(colors=6, method=Image.MEDIANCUT).convert("RGB")
                  .getdata()).most_common(6)
    print(f"  {nom:12s} {sous.size[0]}x{sous.size[1]}  luminance moy.={moy:.4f}  densité={dens:6.2%}")
    print(f"      " + "  ".join(f"{c}:{k / n:.0%}" for c, k in pal))

print()
print("=== contrôles ===")
controle("POSITIF — la ligne 3 (grise, NON translucide) a le même nom des deux côtés",
         dmax(mem[("REF 133", 2)][1], mem[("CAP Acteurs", 2)][1]) <= 2,
         f"{mem[('REF 133', 2)][1]} vs {mem[('CAP Acteurs', 2)][1]}")
controle("NÉGATIF — la ligne 4 (translucide) est nettement plus sombre que la ligne 3",
         lum(mem[("REF 133", 3)][0]) < lum(mem[("REF 133", 2)][0])
         and lum(mem[("CAP Acteurs", 3)][0]) < lum(mem[("CAP Acteurs", 2)][0]),
         f"réf {mem[('REF 133', 3)][0]} < {mem[('REF 133', 2)][0]} ; "
         f"jeu {mem[('CAP Acteurs', 3)][0]} < {mem[('CAP Acteurs', 2)][0]}")
controle("POSITIF — la prédiction sRGB tombe juste sur la RÉFÉRENCE (donc le modèle est bon)",
         dmax(mem[("REF 133", 3)][0], mem[("REF 133", "pred")][0]) <= 2,
         f"Δmax={dmax(mem[('REF 133', 3)][0], mem[('REF 133', 'pred')][0])}/255")
controle("couche globale de l'état VIDE (le moins dépendant des corps) : luminance à ≤ 5 %",
         abs(glob["CAP Vide"][0] - glob["REF 135"][0]) / glob["REF 135"][0] < 0.05,
         f"{glob['REF 135'][0]:.4f} -> {glob['CAP Vide'][0]:.4f}")
fin()
