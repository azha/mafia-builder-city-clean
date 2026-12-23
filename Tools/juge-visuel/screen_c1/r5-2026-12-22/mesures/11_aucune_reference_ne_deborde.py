#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""11 — Verification de l'affirmation qui porte F1 et F2 : AUCUNE des quatre
references ne dessine une liste qui deborde.

Le cadre 145 (vocabulaire) remplit son conteneur bien plus que les trois autres :
il faut verifier qu'il n'est pas lui-meme coupe, sans quoi il serait un temoin et
F1/F2 cesseraient d'etre « sans homologue ».

Test : (a) le conteneur se referme-t-il par un bord bas plein ? (b) y a-t-il de
l'encre a moins de 5 px de ce bord (signe d'une coupe) ? (c) y a-t-il un pouce
d'ascenseur dans la gouttiere droite ? (d) y a-t-il une rampe d'extinction au bas ?

Controle positif : la capture CAP2400, elle, DOIT declencher (b), (c) et (d).
Controle negatif : REF125, liste a moitie vide, ne doit declencher aucun des trois.
"""
import os
from PIL import Image

ICI = os.path.dirname(os.path.abspath(__file__))
JV = os.path.abspath(os.path.join(ICI, "..", "..", ".."))
REFS = {
    "REF125 (cadre 125)": "reference-1080x2102.png",
    "REF155 (cadre 155)": "reference-apres-geste-1080x2102.png",
    "REF170 (cadre 170)": "reference-fraicheurs-1080x2102.png",
    "REF145 (cadre 145)": "reference-vocabulaire-1080x2102.png",
}
CAP = os.path.join(JV, "recapture-2026-12-23", "E01_Journal_1080x2400.png")


def runs(vals, tol=1):
    out = []
    for v in vals:
        if out and v - out[-1][1] <= tol:
            out[-1][1] = v
        else:
            out.append([v, v])
    return [tuple(s) for s in out]


def analyse(im, nom, x_sonde=70, x_pouce=1022):
    px = im.load()
    # (a) bords du conteneur de liste : balayage dans la gouttiere gauche
    ys = [y for y in range(800, im.height - 150)
          if px[x_sonde, y][2] > 45 and px[x_sonde, y][2] - px[x_sonde, y][0] > 4]
    r = runs(ys)
    haut, bas = (r[0], r[-1]) if len(r) >= 2 else (None, None)
    print(f"  {nom}")
    print(f"     (a) conteneur : haut={haut} bas={bas}")
    if not bas:
        print("     -> conteneur non trouve, test non concluant")
        return
    bi = bas[0] - 1                       # bord interieur bas
    # (b) encre a moins de 5 px du bord interieur
    n = sum(1 for y in range(bi - 5, bi + 1) for x in range(60, 1020) if max(px[x, y]) > 45)
    # (d) rampe : ou le fond retrouve-t-il sa pleine valeur en remontant ?
    prof = [(d, px[90, bi - d]) for d in (2, 10, 20, 30, 40, 60, 80)]
    # (c) pouce d'ascenseur
    pc = [y for y in range(haut[1] + 2, bi) if max(px[x_pouce, y]) > 60]
    print(f"     (b) encre a <= 5 px du bord interieur ({bi}) : {n} px")
    print(f"     (c) pouce en x={x_pouce} : {runs(pc, 3) if pc else 'AUCUN'}")
    print(f"     (d) fond a x=90 en remontant : "
          + " ".join(f"-{d}:{p}" for d, p in prof))


def main():
    print("OUVERTURES")
    ims = {}
    for nom, f in REFS.items():
        p = os.path.join(JV, "screen_c1", f)
        im = Image.open(p).convert("RGB")
        ims[nom] = im
        print(f"  {nom:20s} {f:38s} {im.size}")
    imc = Image.open(CAP).convert("RGB")
    print(f"  {'CAP2400':20s} {os.path.basename(CAP):38s} {imc.size}")
    print()

    print("== LES QUATRE REFERENCES ==")
    for nom, im in ims.items():
        analyse(im, nom)
    print()
    print("== CONTROLE POSITIF : la capture, elle, deborde ==")
    analyse(imc, "CAP2400 (liste pleine)")


if __name__ == "__main__":
    main()
