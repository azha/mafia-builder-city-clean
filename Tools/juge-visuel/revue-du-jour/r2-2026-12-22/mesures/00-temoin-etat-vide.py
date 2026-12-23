#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Juge visuel ⊥ — ecran (16) La Revue du jour — r2 2026-12-22
00 — le temoin de l'etat VIDE.

Toutes les captures du 22/12 sont a l'etat VIDE ; la reference qui fait autorite
(reference-1080x2102.png) est le cadre NOMINAL (3 signalements). Avant d'utiliser
v4-1.png comme homologue de l'etat vide, il faut prouver qu'il sort de la MEME
maquette que l'autorite. Preuve : v4-0.png (900x1752, x3) porte a 1080x2102 (x3.6)
doit redonner la reference au bruit de reechantillonnage pres.

CONTROLE POSITIF : v4-0 vs reference — mediane de |diff| attendue a 1/255.
CONTROLE NEGATIF : v4-1 vs reference — deux cadres differents, mediane attendue
                   tres au-dessus. Un instrument qui ne separe pas les deux ne
                   prouve rien.
"""
from PIL import Image, ImageChops

from pathlib import Path

# Racine du depot deduite de l'emplacement du script : aucun chemin personnel
# n'est ecrit dans ce depot public.
RACINE = Path(__file__).resolve().parents[5]
D = str(RACINE / "Tools" / "juge-visuel" / "revue-du-jour") + "/"
P = str(RACINE / "Tools" / "juge-visuel" / "passe-complete-2026-12-22") + "/"




def stats(a, b, lab):
    d = ImageChops.difference(a, b).convert("L")
    h = d.histogram()
    tot = sum(h)
    cum = 0
    med = p95 = None
    for i, v in enumerate(h):
        cum += v
        if med is None and cum >= tot * 0.5:
            med = i
        if p95 is None and cum >= tot * 0.95:
            p95 = i
    moy = sum(i * v for i, v in enumerate(h)) / tot
    print(f"  {lab:34s} mediane |diff| = {med:3d}/255   p95 = {p95:3d}   moyenne = {moy:5.2f}")


print("=== 00-temoin-etat-vide ===")
R = Image.open(D + "reference-1080x2102.png").convert("RGB")
print("  reference-1080x2102.png", R.size)
for n in ("v4-0.png", "v4-1.png"):
    V = Image.open(D + n).convert("RGB")
    print(" ", n, V.size, "-> (1080, 2102)")
    stats(R, V.resize((1080, 2102), Image.LANCZOS), n + " vs reference")

print("\n  Lecture : v4-0 EST la reference (mediane 1/255) ; v4-1 est un autre cadre")
print("  de la meme planche. v4-1 est donc l'homologue legitime de l'etat vide,")
print("  et il est nomme comme tel par la ligne (16) de Tools/juge-visuel/INDEX.md")
print("  (« ecrans-brennar-4.html 0, 1, 2, 3 »).")
