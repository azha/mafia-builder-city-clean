#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""06b — Graisse des emphases de la plaque, mot par mot (segmentation par trous de colonnes).

Les deux plaques portent le même début de phrase : « On envoie Lt. Kest chez La Coil, sur leurs
installations. » (le retour à la ligne diffère, pas les mots). À taille et famille égales, le
GRAS se voit sur DEUX grandeurs : la CHASSE du mot et sa DENSITÉ d'encre.

Contrôle POSITIF  : « envoie » et « chez » sont en romaine des deux côtés ⇒ chasses égales.
Contrôle NÉGATIF  : « La » et « Coil, » sont en gras des deux côtés ⇒ chasses égales AUSSI,
                    ce qui prouve que le jeu sait rendre le gras et que l'instrument ne confond
                    pas « plus étroit » avec « plus clair ».
"""
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from outils import *

print("=== 06b — graisse, mot par mot ===")


def mots(im, x0, x1, y0, y1, seuil=150, trou=8):
    px = im.load()
    cols = [sum(1 for y in range(y0, y1) if sum(px[x, y]) / 3 < seuil) for x in range(x0, x1)]
    out = []; d = None; vide = 0
    for i, c in enumerate(cols):
        if c > 0:
            if d is None:
                d = i
            vide = 0
        elif d is not None:
            vide += 1
            if vide >= trou:
                out.append((x0 + d, x0 + i - vide)); d = None; vide = 0
    if d is not None:
        out.append((x0 + d, x1 - 1))
    return out


MOTS_REF_L1 = ["On", "envoie", "Lt.", "Kest", "chez", "La", "Coil,"]
MOTS_CAP_L1 = ["On", "envoie", "Lt.", "Kest", "chez", "La", "Coil,", "sur", "leurs"]
MOTS_REF_L2 = ["sur", "leurs", "installations."]
MOTS_CAP_L2 = ["installations."]

for nom, ch, y0, y1, etq in (
        ("RÉF  plaque ligne 1", REF, 696, 730, MOTS_REF_L1),
        ("CAP  plaque ligne 1", CAP24, 786, 816, MOTS_CAP_L1),
        ("RÉF  plaque ligne 2", REF, 746, 778, MOTS_REF_L2),
        ("CAP  plaque ligne 2", CAP24, 825, 856, MOTS_CAP_L2)):
    im = ouvrir(ch); px = im.load()
    ms = mots(im, 230, 1015, y0, y1)
    print(f"-- {nom}  ({len(ms)} mots détectés, {len(etq)} attendus)")
    for i, (a, b) in enumerate(ms):
        n = sum(1 for y in range(y0, y1) for x in range(a, b + 1) if sum(px[x, y]) / 3 < 150)
        lab = etq[i] if i < len(etq) else "?"
        print(f"   {lab:>16s}  x {a}..{b}  chasse={b-a+1:3d} px  encre={n:5d}  "
              f"densité={n/((b-a+1)*(y1-y0)):.3f}")

# --- rapport jeu/réf, mot à mot, à FENÊTRE DE MÊME HAUTEUR des deux côtés ---
print("\n-- rapport jeu/réf de l'encre, mot à mot (fenêtres de 28 px des deux côtés) --")
H = 28
REFW = {"On": (242, 289, 699), "envoie": (303, 412, 699), "Lt.": (427, 474, 699),
        "Kest": (491, 574, 699), "chez": (588, 663, 699), "La": (678, 721, 699),
        "Coil,": (736, 817, 699), "sur": (242, 296, 748), "leurs": (308, 402, 748),
        "installations.": (417, 662, 748)}
CAPW = {"On": (239, 285, 789), "envoie": (300, 409, 789), "Lt.": (425, 465, 789),
        "Kest": (483, 555, 789), "chez": (570, 644, 789), "La": (660, 702, 789),
        "Coil,": (718, 798, 789), "sur": (816, 868, 789), "leurs": (882, 965, 789),
        "installations.": (239, 455, 828)}
GRAS_REF = {"Lt.", "Kest", "La", "Coil,", "leurs", "installations."}
GRAS_MAQ = {"La", "Coil,"}          # les seuls restés gras dans le jeu, à l'œil ET à la chasse
imr = ouvrir(REF); imc = ouvrir(CAP24)
pr, pc_ = imr.load(), imc.load()
def encre(px, x0, x1, y0):
    return sum(1 for y in range(y0, y0 + H) for x in range(x0, x1 + 1) if sum(px[x, y]) / 3 < 150)
for m in REFW:
    a = encre(pr, REFW[m][0], REFW[m][1], REFW[m][2])
    b = encre(pc_, CAPW[m][0], CAPW[m][1], CAPW[m][2])
    role = "gras réf → romaine jeu" if (m in GRAS_REF and m not in GRAS_MAQ) else (
           "gras des 2 côtés" if m in GRAS_MAQ else "romaine des 2 côtés")
    print(f"   {m:>16s}  encre réf={a:5d}  jeu={b:5d}  rapport jeu/réf={b/a:.2f}   {role}")
print("""   ⇒ les mots romains des deux côtés tombent vers 0,69-0,75 : c'est le PLANCHER
     d'anti-crénelage du jeu (encre la plus sombre identique, (42,33,24) vs (42,34,22) ;
     à seuil 190 les comptes se rejoignent, à seuil 110 ils divergent de 33 %).
     Les quatre emphases tombent vers 0,45-0,49, soit bien SOUS ce plancher — mais c'est la
     CHASSE, insensible au plancher, qui tranche B4 ; la densité ne fait que corroborer.""")

print("\n-- plancher d'anti-crénelage, mesuré par balayage de seuil (mot « envoie ») --")
for nom, ch, x0, x1, y0, y1 in (("RÉF", REF, 303, 413, 696, 730), ("CAP", CAP24, 300, 410, 786, 816)):
    im = ouvrir(ch); px = im.load()
    vals = sorted(sum(px[x, y]) / 3 for y in range(y0, y1) for x in range(x0, x1))
    print(f"   {nom} « envoie » : " + " ".join(
        f"<{t}:{sum(1 for v in vals if v < t)}" for t in (110, 130, 150, 170, 190)))

print("""
-- lecture --
   romaine des 2 côtés : « envoie » 110/110 px · « chez » 76/75 px · « On » 48/47 px   (ÉGAL)
   gras    des 2 côtés : « La » 44/43 px · « Coil, » 82/81 px                           (ÉGAL)
   emphases perdues    : « Lt. » 48→41 (−15 %) · « Kest » 84→73 (−13 %)
                         « leurs » 95→84 (−12 %) · « installations. » 246→217 (−12 %)
                         rapports d'encre jeu/réf : voir le tableau ci-dessus.
                         (« leurs » passe de la ligne 2 à la ligne 1 : le retour à la ligne
                          diffère parce que la chaîne du jeu est plus courte — pas un écart.)""")
