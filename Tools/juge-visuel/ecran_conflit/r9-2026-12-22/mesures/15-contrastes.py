#!/usr/bin/env python3
# 15 - Contrastes des textes (doctrine : >= 4,5:1 petits textes, >= 3:1 grands),
#      mesures sur l'art reel : encre = pixel le plus clair de la bande, fond = mediane du voisinage.
from PIL import Image

import os
ICI = os.path.dirname(os.path.abspath(__file__))
R = os.path.dirname(os.path.dirname(os.path.dirname(ICI))) + "/"   # .../Tools/juge-visuel/
ref = Image.open(R + "ecran_conflit/reference-1080x2102.png").convert("RGB")
cap = Image.open(R + "recapture-2026-12-23/planche_le_conflit_design_system_1080x2400.png").convert("RGB")
his = Image.open(R + "recapture-2026-12-23/conflit_historique_sans_rang_deterministe.png").convert("RGB")
print("ref", ref.size, " cap", cap.size, " histo", his.size)


def contraste(c1, c2):
    def L(c):
        s = []
        for v in c:
            v /= 255.0
            s.append(v / 12.92 if v <= 0.04045 else ((v + 0.055) / 1.055) ** 2.4)
        return 0.2126 * s[0] + 0.7152 * s[1] + 0.0722 * s[2]
    a, b = L(c1), L(c2)
    return (max(a, b) + 0.05) / (min(a, b) + 0.05)


def mesure(lib, im, x0, x1, y0, y1, fx0, fx1, fy0, fy1, petit=True):
    px = [im.getpixel((x, y)) for x in range(x0, x1) for y in range(y0, y1)]
    px.sort(key=lambda p: p[0] + p[1] + p[2])
    encre = px[-1]
    f = [im.getpixel((x, y)) for x in range(fx0, fx1) for y in range(fy0, fy1)]
    fond = tuple(sorted(p[c] for p in f)[len(f) // 2] for c in range(3))
    c = contraste(encre, fond)
    seuil = 4.5 if petit else 3.0
    print(f"  {lib:44s} encre={str(encre):16s} fond={str(fond):16s} {c:5.2f}:1  "
          f"seuil {seuil} -> {'OK' if c >= seuil else 'SOUS LE SEUIL'}")


print("\n=== REFERENCE (cadre 59) ===")
mesure("sous-titre de carte 'la ferraille, a Spine'", ref, 212, 355, 1000, 1020, 600, 700, 1040, 1060)
mesure("statut 'on n'a jamais croise leur route'", ref, 453, 790, 997, 1019, 600, 700, 1040, 1060)
mesure("intertitre 'LES QUATRE FAMILLES'", ref, 51, 686, 874, 895, 700, 800, 874, 895)
mesure("libelle de pastille 'CE SOIR'", ref, 846, 969, 994, 1011, 833, 841, 994, 1011)
mesure("mention du CTA 'pas de rappel possible'", ref, 726, 986, 1980, 2002, 600, 700, 1960, 1975)

print("\n=== CAPTURE 1080x2400 (meme etat) ===")
mesure("sous-titre de carte 'la ferraille, a Spine'", cap, 214, 355, 1078, 1098, 600, 700, 1110, 1130)
mesure("statut (ligne 1) 'on n'a jamais croise leur'", cap, 502, 774, 1055, 1077, 600, 700, 1110, 1130)
mesure("intertitre 'LES QUATRE FAMILLES'", cap, 52, 692, 948, 969, 700, 800, 948, 969)
mesure("libelle de pastille 'EN COURS'", cap, 827, 981, 1069, 1086, 814, 822, 1069, 1086)
mesure("mention du CTA 'pas de rappel possible'", cap, 728, 988, 2036, 2058, 600, 700, 2015, 2030)

print("\n=== CAPTURE « ce qui est rentre » ===")
mesure("titre de section 'Ce qui est rentre'", his, 53, 459, 719, 762, 600, 700, 719, 762, petit=False)
mesure("pastille de cible 'leurs informateurs'", his, 440, 640, 2060, 2120, 445, 465, 2045, 2055)
mesure("rangee 'un envoi'", his, 85, 250, 1265, 1295, 400, 500, 1265, 1295)
mesure("CTA du bandeau bas, etat eteint 'L'ENVOYER'", his, 90, 330, 2270, 2310, 400, 500, 2270, 2310)
