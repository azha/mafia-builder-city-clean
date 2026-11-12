#!/usr/bin/env python3
"""Q2 (detail) — l'ascenseur est-il un indice VISIBLE, et ne mord-il pas sur les rangees ?

NOTE D'INSTRUMENT (une premiere version de ce script a ete jetee) : balayer x de 1000 a 1040
attrape la BORDURE du conteneur de la liste (x=1030..1033, teinte (42,53,73), lum 56) et rend
un « pouce » meme la ou il n'y en a pas — le controle negatif a rougi et a sauve la mesure.
La gouttiere utile est x=1020..1029, STRICTEMENT a l'interieur du hublot, et le balayage en y
doit rester dans le hublot (sinon la bordure HAUTE du conteneur, y=849..852, est comptee).

Grandeurs : largeur du pouce (px et % de 1080), teinte, contraste WCAG contre le fond du
hublot, ecart au bord droit des rangees, et deplacement du pouce entre la planche du haut et
la planche du bas (un indice qui ne bouge pas ne dit pas ou l'on est).

CONTROLE POSITIF : E14a/1920 et E14b/1920 (listes qui debordent) doivent donner un pouce.
CONTROLE NEGATIF : E14c/1920 et E14a/2400 (listes qui tiennent) ne doivent en donner AUCUN.
"""
import os
from PIL import Image

D = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
FOND = (13, 13, 13)
GOUTTIERE = range(1020, 1030)


def ouvrir(p):
    im = Image.open(p).convert("RGB")
    print(f"    OUVERT {os.path.relpath(p, D)} -> {im.size[0]}x{im.size[1]}")
    return im


def proche(c, r, t=2):
    return all(abs(c[k] - r[k]) <= t for k in range(3))


def hublot(im):
    px = im.load()
    xs = range(1006, 1014)
    ys = [y for y in range(im.size[1]) if sum(1 for x in xs if proche(px[x, y], FOND)) >= 6]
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


def lum_rel(c):
    def f(v):
        v /= 255.0
        return v / 12.92 if v <= 0.04045 else ((v + 0.055) / 1.055) ** 2.4
    return 0.2126 * f(c[0]) + 0.7152 * f(c[1]) + 0.0722 * f(c[2])


def contraste(a, b):
    la, lb = lum_rel(a), lum_rel(b)
    return (max(la, lb) + 0.05) / (min(la, lb) + 0.05)


def pouce(im):
    """Retourne (x0,x1,y0,y1,teinte) du pouce DANS le hublot, ou None."""
    px = im.load()
    hy0, hy1 = hublot(im)
    ys = [y for y in range(hy0, hy1 + 1)
          if max(sum(px[x, y]) / 3 for x in GOUTTIERE) > 30]
    if not ys:
        return None
    yc = ys[len(ys) // 2]
    xs = [x for x in GOUTTIERE if sum(px[x, yc]) / 3 > 30]
    return (min(xs), max(xs), min(ys), max(ys), px[(min(xs) + max(xs)) // 2, yc], (hy0, hy1))


def bord_droit_encre(im, yc):
    px = im.load()
    for x in range(1019, 900, -1):
        if not proche(px[x, yc], FOND):
            return x
    return None


CAS = [
    ("E14a/1920 haut", "E14a_Renseignement_1080x1920.png", True),
    ("E14a/1920 bas ", "E14a_Renseignement_bas_1080x1920.png", True),
    ("E14b/1920 haut", "E14b_Renseignement_1080x1920.png", True),
    ("E14b/1920 bas ", "E14b_Renseignement_bas_1080x1920.png", True),
    ("E14c/1920 haut", "E14c_Renseignement_1080x1920.png", False),
    ("E14d/1920 haut", "E14d_Renseignement_1080x1920.png", False),
    ("E14a/2400 haut", "E14a_Renseignement_1080x2400.png", False),
    ("E14b/2400 haut", "E14b_Renseignement_1080x2400.png", False),
    ("E14c/2400 haut", "E14c_Renseignement_1080x2400.png", False),
    ("E14d/2400 haut", "E14d_Renseignement_1080x2400.png", False),
]
print("=== Q2 (detail) — l'ascenseur ===\n")
obtenu = {}
for nom, f, attendu in CAS:
    print(f"  [{nom}]  (deborde attendu : {attendu})")
    im = ouvrir(f"{D}/captures/{f}")
    p = pouce(im)
    obtenu[nom.strip()] = p is not None
    if p is None:
        print("      AUCUN pouce dans le hublot")
    else:
        x0, x1, y0, y1, t, hub = p
        lg, ht = x1 - x0 + 1, y1 - y0 + 1
        bd = bord_droit_encre(im, (y0 + y1) // 2)
        print(f"      pouce x={x0}..{x1} ({lg} px = {100*lg/1080:.2f} % de 1080) · "
              f"y={y0}..{y1} ({ht} px)")
        print(f"      hublot y={hub[0]}..{hub[1]} (h={hub[1]-hub[0]+1}) · "
              f"le pouce couvre {100*ht/(hub[1]-hub[0]+1):.0f} % de la course "
              f"=> contenu ~{(hub[1]-hub[0]+1)*(hub[1]-hub[0]+1)/ht:.0f} px")
        print(f"      teinte={t} · contraste WCAG contre le fond {FOND} = {contraste(t, FOND):.1f}:1")
        print(f"      bord droit de l'encre des rangees : x={bd} · ecart au pouce = {x0-bd} px "
              f"(aucun recouvrement : {x0 > bd})")
    print()

print("=== Deplacement du pouce entre la planche du haut et celle du bas ===")
for e in ("E14a", "E14b"):
    ph = pouce(ouvrir(f"{D}/captures/{e}_Renseignement_1080x1920.png"))
    pb = pouce(ouvrir(f"{D}/captures/{e}_Renseignement_bas_1080x1920.png"))
    print(f"  {e}/1920 : pouce y={ph[2]}..{ph[3]} -> y={pb[2]}..{pb[3]} · "
          f"deplacement = {pb[2]-ph[2]} px (l'indice BOUGE : {pb[2] != ph[2]})")

print("\n=== CONTROLES DE L'INSTRUMENT ===")
ok = True
for nom, f, attendu in CAS:
    k = nom.strip()
    bon = (obtenu[k] == attendu)
    ok &= bon
    print(f"  {k:15s} attendu pouce={str(attendu):5s} obtenu={str(obtenu[k]):5s}  {'OK' if bon else '<< ECHEC'}")
print(f"  -> l'instrument discrimine sur les 10 cas : {ok}")
