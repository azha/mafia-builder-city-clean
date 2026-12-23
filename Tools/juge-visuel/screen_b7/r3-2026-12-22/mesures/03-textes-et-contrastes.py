#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""03 — hauteurs d'ENCRE, couleurs de texte et contrastes réels.

Méthode : on ne vise pas un mot « à la main ». On balaye une boîte entière (l'enseigne, une
fenêtre `.fen`, une colonne `.pi`, le `.pann`, le pied) et on IMPRIME toutes les bandes d'encre
qu'elle contient, dans l'ordre. Le rapport cite une bande par son RANG, qui est vérifiable
dans cette sortie — pas une fenêtre choisie après coup autour du résultat voulu.
"""
import os

from _outils import (CAP, REF, RND, bandes_encre, cerne, contraste, controle, fin, fond_encre,
                     nomme, ouvrir, rendus_presents)

rendus_presents()
U_REF = 1038


def bloc(nom, px, x0, y0, u, lab, pa, pb, qa, qb, seuil=45):
    xa, xb = x0 + int(pa * u / 1000), x0 + int(pb * u / 1000)
    ya, yb = y0 + int(qa * u / 1000), y0 + int(qb * u / 1000)
    fond, bandes = bandes_encre(px, xa, xb, ya, yb, seuil)
    print(f"  {nom:11s} {lab:34s} fond={fond}  {len(bandes)} bande(s)")
    out = []
    for i, (a, b) in enumerate(bandes):
        _, enc = fond_encre(px, xa, xb, a, b + 1, 70)
        h = (b - a + 1) / u * U_REF
        ct = contraste(enc, fond) if enc else 0
        out.append((h, enc, ct))
        print(f"  {'':11s}   bande {i + 1} : y {a}..{b}  encre {h:6.1f} px-réf"
              f"  RGB={enc} {nomme(enc) if enc else ''}  contraste {ct:5.2f}:1")
    return out


CAS = [("REF 131", os.path.join(REF, "reference-1080x2102.png"), 131),
       ("CAP Pistes", os.path.join(CAP, "E12_Dossier_Pistes_1080x2400.png"), 0)]
# bornes verticales (‰ de u) de chaque boîte, par image — relevées par 01-reperes-et-rythme
BOITES = {
    "REF 131": {"enseigne": (24, 232), "fen col1": (238, 340), "colonne 1": (406, 742),
                "pann": (1080, 1355), "pied (CTA + note)": (1390, 1560)},
    "CAP Pistes": {"enseigne": (24, 236), "fen col1": (241, 365), "colonne 1": (432, 736),
                   "pann": (1048, 1327), "pied (CTA + note)": (1366, 1540)},
}
LARG = {"enseigne": (40, 960), "fen col1": (40, 330), "colonne 1": (70, 330),
        "pann": (40, 960), "pied (CTA + note)": (40, 1000)}
# seuil d'encre : plus haut là où la boîte porte une ombre interne (`.fen`, `.cta6`), qui rend
# le fond non uniforme et ferait passer la boîte entière pour de l'encre
SEUIL = {"fen col1": 95, "pied (CTA + note)": 95}
# comparables bande à bande : seulement les boîtes dont le CONTENU est le même des deux côtés
COMPARABLES = ("enseigne", "pann")

mes = {}
for nom, chemin, _ in CAS:
    im, px = ouvrir(chemin)
    x0, y0, x1, y1 = cerne(im, px)
    u = x1 - x0 + 1
    print(f"  --- {nom} (u={u}) ---")
    for lab, (qa, qb) in BOITES[nom].items():
        pa, pb = LARG[lab]
        mes[(nom, lab)] = bloc(nom, px, x0, y0, u, lab, pa, pb, qa, qb, SEUIL.get(lab, 45))

print()
print("=== comparaison bande à bande (px à l'échelle de la référence) ===")
for lab in COMPARABLES:
    a, b = mes[("REF 131", lab)], mes[("CAP Pistes", lab)]
    print(f"  {lab}")
    for i in range(max(len(a), len(b))):
        ha = f"{a[i][0]:6.1f}" if i < len(a) else "   ---"
        hb = f"{b[i][0]:6.1f}" if i < len(b) else "   ---"
        ca = a[i][1] if i < len(a) else None
        cb = b[i][1] if i < len(b) else None
        d = f"{(b[i][0] - a[i][0]) / a[i][0] * 100:+6.1f} %" if i < len(a) and i < len(b) else "  —"
        print(f"    bande {i + 1} : réf {ha} px / jeu {hb} px  ({d})   couleur {ca} -> {cb}")

print()
print("=== la ligne « Les livres : … » (capture seule — absente du cadre 131) ===")
im, px = ouvrir(os.path.join(CAP, "E12_Dossier_Pistes_1080x2400.png"))
x0, y0, x1, y1 = cerne(im, px)
u = x1 - x0 + 1
r = bloc("CAP Pistes", px, x0, y0, u, "zone sous les colonnes", 150, 860, 745, 800)

print()
print("=== contrôles ===")
t_ref, t_cap = mes[("REF 131", "enseigne")], mes[("CAP Pistes", "enseigne")]
controle("POSITIF — l'enseigne donne le MÊME nombre de bandes des deux côtés",
         len(t_ref) == len(t_cap), f"réf {len(t_ref)} / jeu {len(t_cap)} "
         "(titre, l'accent de MÉLANGENT, 2 lignes de sous-titre, le filet d'or)")
controle("POSITIF — le titre « Le dossier » a la même hauteur d'encre (tol. 5 %)",
         abs(t_cap[0][0] - t_ref[0][0]) / t_ref[0][0] < 0.05,
         f"{t_ref[0][0]:.1f} -> {t_cap[0][0]:.1f} px-réf "
         f"({(t_cap[0][0] - t_ref[0][0]) / t_ref[0][0] * 100:+.1f} %)")
controle("NÉGATIF — une ligne du sous-titre est plus BASSE que le titre",
         t_ref[1][0] < t_ref[0][0] and t_cap[1][0] < t_cap[0][0],
         f"réf {t_ref[1][0]:.1f} < {t_ref[0][0]:.1f} ; jeu {t_cap[1][0]:.1f} < {t_cap[0][0]:.1f}")
controle("POSITIF — la ligne « Les livres » est lisible (≥ 4,5:1, petit texte)",
         r and r[0][2] >= 4.5, f"{r[0][2]:.2f}:1" if r else "non trouvée")
fin()
