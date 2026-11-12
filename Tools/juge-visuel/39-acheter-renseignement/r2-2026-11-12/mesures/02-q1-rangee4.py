#!/usr/bin/env python3
"""Q1 — la 4e rangee (« Avocat · PARTI ») est-elle lisible ENTIERE sur l'une des deux planches ?

Signatures etablies par 01-sonde-rangee4.py sur E14c_1080x1920 :
  - fond du hublot (viewport) de la liste ............ (13, 13, 13)
  - remplissage de la rangee 4 (etat PARTI) .......... (13, 15, 19)
  - trait pointille de la rangee 4 ................... (22, 27, 37)
  - bordure pleine des rangees 1-3 ................... (42, 53, 73)

Methode : la rangee 4 est ENTIERE si son trait pointille HAUT et son trait pointille BAS
existent tous les deux, et si le hublot de la liste les contient strictement (aucun des
deux ne touche le bord de clip).

CONTROLE POSITIF  : E14c_1080x1920, ou l'oeil voit la rangee 4 complete -> doit sortir ENTIERE.
CONTROLE NEGATIF  : E14a_1080x1920 (planche du HAUT), ou l'oeil voit la rangee 4 coupee
                    -> doit sortir COUPEE. Un instrument qui rend les deux pareils ne mesure rien.
"""
import os
from PIL import Image

D = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))

FOND_HUBLOT = (13, 13, 13)
REMPL_R4 = (13, 15, 19)
POINTILLE = (22, 27, 37)


def ouvrir(p):
    im = Image.open(p).convert("RGB")
    print(f"    OUVERT {os.path.relpath(p, D)} -> {im.size[0]}x{im.size[1]}")
    return im


def proche(c, ref, tol=2):
    return all(abs(c[k] - ref[k]) <= tol for k in range(3))


def hublot(px, W, H):
    """Etendue verticale du fond (13,13,13) sur la gouttiere x=1008..1012 (a droite des
    rangees, a gauche de l'ascenseur)."""
    xs = range(1006, 1014)
    ys = [y for y in range(H) if sum(1 for x in xs if proche(px[x, y], FOND_HUBLOT)) >= 6]
    if not ys:
        return None
    # plus longue plage continue
    best = cur = [ys[0], ys[0]]
    for y in ys[1:]:
        if y == cur[1] + 1:
            cur[1] = y
        else:
            if cur[1] - cur[0] > best[1] - best[0]:
                best = cur
            cur = [y, y]
    if cur[1] - cur[0] > best[1] - best[0]:
        best = cur
    return tuple(best)


def traits_pointilles(px, W, y0, y1):
    """Lignes y ou >= 150 px de [80,1000] sont de la couleur du pointille (tirets)."""
    out = []
    for y in range(y0, y1 + 1):
        n = sum(1 for x in range(80, 1000, 2) if proche(px[x, y], POINTILLE))
        if n >= 120:
            out.append(y)
    # regroupe en bandes
    bandes = []
    for y in out:
        if bandes and y == bandes[-1][1] + 1:
            bandes[-1][1] = y
        else:
            bandes.append([y, y])
    return [tuple(b) for b in bandes]


def remplissage_r4(px, W, y0, y1):
    """Lignes y ou l'interieur de la rangee 4 (13,15,19) occupe largement [80,1000]."""
    ys = [y for y in range(y0, y1 + 1)
          if sum(1 for x in range(120, 1000, 4) if proche(px[x, y], REMPL_R4)) >= 150]
    if not ys:
        return None
    return (min(ys), max(ys))


def juger(path):
    im = ouvrir(path)
    W, H = im.size
    px = im.load()
    hub = hublot(px, W, H)
    if hub is None:
        print("      !! hublot introuvable")
        return
    hy0, hy1 = hub
    bandes = traits_pointilles(px, W, hy0, hy1)
    rempl = remplissage_r4(px, W, hy0, hy1)
    verdict = "COUPEE"
    detail = ""
    if len(bandes) >= 2 and rempl:
        haut, bas = bandes[0], bandes[-1]
        h = bas[1] - haut[0] + 1
        marge_haut = haut[0] - hy0
        marge_bas = hy1 - bas[1]
        if marge_haut >= 2 and marge_bas >= 2:
            verdict = "ENTIERE"
        detail = (f"boite pointillee y={haut[0]}..{bas[1]} (h={h} px) · "
                  f"marge au clip haut={marge_haut} px bas={marge_bas} px")
    elif len(bandes) == 1:
        detail = f"UN SEUL trait pointille (y={bandes[0][0]}..{bandes[0][1]}) · remplissage={rempl}"
    else:
        detail = f"aucun trait pointille · remplissage={rempl}"
    print(f"      hublot y={hy0}..{hy1} (h={hy1-hy0+1} px) · {detail}")
    print(f"      => rangee 4 : {verdict}")
    return verdict


ETATS = ["E14a", "E14b", "E14c", "E14d"]
RES = ["1080x1920", "1080x2400"]
res_glob = {}
print("=== Q1 — rangee 4 « Avocat · PARTI » ===")
for e in ETATS:
    for r in RES:
        for suffixe, nom in (("", "haut"), ("_bas", "bas")):
            f = f"{D}/captures/{e}_Renseignement{suffixe}_{r}.png"
            print(f"\n  [{e} · {r} · planche {nom}]")
            res_glob[(e, r, nom)] = juger(f)

print("\n=== SYNTHESE : « entiere sur AU MOINS une des deux planches » ===")
for e in ETATS:
    for r in RES:
        h = res_glob[(e, r, "haut")]
        b = res_glob[(e, r, "bas")]
        ok = "OUI" if (h == "ENTIERE" or b == "ENTIERE") else "NON"
        print(f"  {e} · {r} : haut={h:8s} bas={b:8s} -> atteignable ENTIERE = {ok}")

print("\n=== CONTROLES DE L'INSTRUMENT ===")
print(f"  positif  E14c/1920/haut attendu ENTIERE -> {res_glob[('E14c','1080x1920','haut')]}")
print(f"  negatif  E14a/1920/haut attendu COUPEE  -> {res_glob[('E14a','1080x1920','haut')]}")
