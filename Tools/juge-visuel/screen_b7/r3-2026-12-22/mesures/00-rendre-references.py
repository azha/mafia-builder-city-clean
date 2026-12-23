#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""00 — rend les cadres de référence manquants (133 « acteurs » et 135 « vide ») à ×3,6.

Seuls les cadres 131 et 143 sont livrés en PNG dans `screen_b7/`. Les états Acteurs et Vide
n'avaient donc pas d'homologue : on les rend ici avec `Tools/rendre-tel.py`, le script canon.

La page de l'atelier est COPIÉE dans le dossier de rendus avant d'être rendue : `rendre-tel.py`
écrit un fichier temporaire à côté de la page, et l'arbre de l'atelier ne doit pas être touché.
Tous les motifs externes de cette page sont des fragments SVG `#id` (vérifié) : la copie se rend
à l'identique.

Contrôle POSITIF, et c'est LE contrôle de tout le rapport : le cadre 131 re-rendu ici doit être
identique à `screen_b7/reference-1080x2102.png` livrée. S'il ne l'est pas, aucun des cadres 133
et 135 rendus ici n'est utilisable.

Usage : 00-rendre-references.py [page.html]   (défaut : ../../../../../atelier3d-mafia/…)
"""
import os
import shutil
import subprocess
import sys

from PIL import Image

from _outils import REF, RND, controle, fin, ouvrir

DEFAUT_PAGE = os.path.abspath(os.path.join(
    os.path.dirname(os.path.abspath(__file__)),
    "..", "..", "..", "..", "..", "..", "atelier3d-mafia", "ecrans-brennar-6.html"))
RENDRE = os.path.abspath(os.path.join(
    os.path.dirname(os.path.abspath(__file__)), "..", "..", "..", "..", "rendre-tel.py"))
CADRES = (131, 133, 135)
ECHELLE = "3.6"


def diff_pct(a, b):
    assert a.size == b.size, (a.size, b.size)
    pa, pb = a.load(), b.load()
    w, h = a.size
    n = sum(1 for y in range(0, h, 2) for x in range(0, w, 2)
            if max(abs(pa[x, y][i] - pb[x, y][i]) for i in range(3)) > 3)
    return 100.0 * n / ((w // 2 + 1) * (h // 2 + 1))


page = sys.argv[1] if len(sys.argv) > 1 else DEFAUT_PAGE
print(f"  page de l'atelier : {page}")
print(f"  rendus (hors dépôt) : {RND}")
os.makedirs(RND, exist_ok=True)
copie = os.path.join(RND, os.path.basename(page))
shutil.copyfile(page, copie)

for n in CADRES:
    sortie = os.path.join(RND, f"cadre-{n}.png")
    r = subprocess.run([sys.executable, RENDRE, copie, str(n), sortie, ECHELLE],
                       capture_output=True, text=True)
    print(f"  cadre {n} -> {r.stdout.strip().splitlines()[-1] if r.stdout.strip() else r.returncode}")
    if r.returncode != 0:
        print(r.stderr[-400:]); sys.exit(r.returncode)

print()
print("=== contrôles ===")
a, _ = ouvrir(os.path.join(REF, "reference-1080x2102.png"))
b, _ = ouvrir(os.path.join(RND, "cadre-131.png"))
d = diff_pct(a, b)
controle("POSITIF — cadre 131 re-rendu == référence livrée", d < 0.05, f"écart {d:.3f} % (seuil 0,05 %)")

c, _ = ouvrir(os.path.join(REF, "reference-vocabulaire-1080x2102.png"))
d2 = diff_pct(a, c)
controle("NÉGATIF — le cadre 143 livré DIFFÈRE du 131", d2 > 2, f"écart {d2:.3f} % (seuil 2 %)")

for n in (133, 135):
    im = Image.open(os.path.join(RND, f"cadre-{n}.png"))
    controle(f"taille du cadre {n}", im.size == (1080, 2102), f"{im.size[0]}x{im.size[1]}")
fin()
