#!/usr/bin/env python3
# 16 - Contrastes texte/fond des textes principaux, a partir des couleurs mesurees en 08/09/14
# (echantillonnees a >=3 px de tout bord, mediane/centile d'une fenetre). Les fonds sont relus
# ICI dans l'image, pas recopies.
# Repere (01) : REF y0=452 dx=0 ; JEU-2400 y0=731 dx=-3.
# Controle positif : le contraste du titre "Le miroir" doit etre quasi identique des deux cotes
# (meme or (242,201,107)/(242,201,106) sur le meme fond).
from PIL import Image

R = "/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel"


def lin(c):
    c /= 255.0
    return c / 12.92 if c <= 0.04045 else ((c + 0.055) / 1.055) ** 2.4


def L(p):
    return 0.2126 * lin(p[0]) + 0.7152 * lin(p[1]) + 0.0722 * lin(p[2])


def ratio(a, b):
    la, lb = L(a), L(b)
    hi, lo = max(la, lb), min(la, lb)
    return (hi + 0.05) / (lo + 0.05)


CAS = [
    ("REF-nominal", f"{R}/reputation/reference-1080x2102.png", 452, 0),
    ("JEU-2400", f"{R}/passe-complete-2026-12-22/002-screen-b3-reputation-1080x2400.png", 731, -3),
]
# (nom, couleur d'encre mesuree, point de fond a relire (x, y_panneau))
TEXTES = {
    "REF-nominal": [
        ("titre 'Le miroir'", (242, 201, 107), (120, 80)),
        ("sous-titre de plaque", (185, 173, 146), (120, 155)),
        ("libelle de tuile", (138, 151, 156), (70, 336)),
        ("titre de rangee", (185, 173, 146), (980, 583)),
        ("sous-titre de rangee", (122, 131, 141), (980, 616)),
        ("titre boite d'explication", (234, 224, 200), (980, 1288)),
        ("libelle du CTA", (242, 201, 107), (100, 1540)),
    ],
    "JEU-2400": [
        ("titre 'Le miroir'", (242, 201, 106), (120, 80)),
        ("sous-titre de plaque", (185, 173, 146), (120, 165)),
        ("libelle de tuile", (138, 151, 156), (70, 338)),
        ("titre de rangee", (185, 173, 146), (980, 553)),
        ("sous-titre de rangee", (105, 114, 123), (980, 585)),
        ("titre boite d'explication", (234, 224, 200), (980, 1267)),
        ("libelle du CTA", (242, 201, 106), (100, 1538)),
    ],
}

for nom, chemin, y0, dx in CAS:
    im = Image.open(chemin).convert("RGB")
    px = im.load()
    print(f"=== {nom} taille={im.size}")
    for etiq, encre, (fx, fy) in TEXTES[nom]:
        fond = px[fx + dx, y0 + fy]
        print(f"   {etiq:28s} encre={encre} fond_relu={fond} contraste={ratio(encre, fond):.2f}:1")
    print()
