#!/usr/bin/env python3
"""Q2 — indice de defilement : present quand la liste deborde, ABSENT quand elle tient.

Deux grandeurs, mesurees separement :

 A) DEBORDEMENT (fait objectif, lu dans les pixels) :
    hauteur du contenu (haut de la rangee 1 -> bas de la boite pointillee de la rangee 4,
    + la meme marge interieure en bas qu'en haut) comparee a la hauteur du hublot.
    On lit le contenu sur la planche ou la rangee 4 est entiere ; a 1080x1920 pour E14a/E14b
    la rangee 1 et la rangee 4 ne sont jamais sur la meme planche, donc on additionne :
    (haut r1 -> bas r4) = (hublot_h - marge_bas_sur_la_planche_bas) + decalage de defilement.
    Plus simple et suffisant : le contenu DEBORDE si et seulement si la planche du haut et
    la planche du bas different (le defilement a eu un effet), ou si la rangee 4 est coupee
    sur la planche du haut. On mesure LES DEUX et on exige qu'ils concordent.

 B) INDICE : l'ascenseur. Colonne de gouttiere x=1024..1028 (etablie par 00-sonde.py),
    dans le hublot. Teinte du pouce mesuree ; etendue verticale mesuree.
    On cherche AUSSI un fondu de fin : gradient vertical du fond du hublot sur les 40 px
    au-dessus du bord de clip, la ou aucune rangee ne couvre (colonne x=1010).

CONTROLE POSITIF : E14a_1080x1920 (planche haut) — l'oeil voit un ascenseur -> doit sortir PRESENT.
CONTROLE NEGATIF : E14c_1080x1920 — l'oeil n'en voit pas -> doit sortir ABSENT.
"""
import os
from PIL import Image

D = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
FOND_HUBLOT = (13, 13, 13)
POINTILLE = (22, 27, 37)
GOUTTIERE = range(1022, 1030)


def ouvrir(p):
    im = Image.open(p).convert("RGB")
    print(f"    OUVERT {os.path.relpath(p, D)} -> {im.size[0]}x{im.size[1]}")
    return im


def proche(c, ref, tol=2):
    return all(abs(c[k] - ref[k]) <= tol for k in range(3))


def hublot(px, H):
    xs = range(1006, 1014)
    ys = [y for y in range(H) if sum(1 for x in xs if proche(px[x, y], FOND_HUBLOT)) >= 6]
    if not ys:
        return None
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


def pouce(px, hy0, hy1):
    """Lignes de la gouttiere nettement plus claires que le fond du hublot."""
    ys = []
    ech = {}
    for y in range(hy0, hy1 + 1):
        vals = [px[x, y] for x in GOUTTIERE]
        lum = max(sum(v) / 3 for v in vals)
        if lum > 30:
            ys.append(y)
            ech[y] = max(vals, key=lambda v: sum(v))
    if not ys:
        return None, None
    return (min(ys), max(ys)), ech[ys[len(ys) // 2]]


def fondu_de_fin(px, hy0, hy1):
    """Gradient vertical du fond du hublot sur les 40 px au-dessus du bord bas du clip,
    mesure a x=1010 (gouttiere vide de toute rangee)."""
    ech = [sum(px[1010, y]) / 3 for y in range(hy1 - 40, hy1 + 1)]
    return min(ech), max(ech), max(ech) - min(ech)


ETATS = ["E14a", "E14b", "E14c", "E14d"]
RES = ["1080x1920", "1080x2400"]
md5 = {}
print("=== Q2 — indice de defilement ===\n")
tab = {}
for e in ETATS:
    for r in RES:
        fh = f"{D}/captures/{e}_Renseignement_{r}.png"
        fb = f"{D}/captures/{e}_Renseignement_bas_{r}.png"
        print(f"  [{e} · {r}]")
        imh = ouvrir(fh)
        imb = ouvrir(fb)
        ph, pb = imh.load(), imb.load()
        identiques = list(imh.getdata()) == list(imb.getdata())
        hub = hublot(ph, imh.size[1])
        hy0, hy1 = hub
        # rangee 4 coupee sur la planche du haut ?
        n_traits = 0
        bandes = []
        for y in range(hy0, hy1 + 1):
            n = sum(1 for x in range(80, 1000, 2) if proche(ph[x, y], POINTILLE))
            if n >= 120:
                if bandes and y == bandes[-1][1] + 1:
                    bandes[-1][1] = y
                else:
                    bandes.append([y, y])
        n_traits = len(bandes)
        deborde_par_coupe = (n_traits < 2)
        deborde_par_defilement = not identiques
        po_h, teinte_h = pouce(ph, hy0, hy1)
        po_b, teinte_b = pouce(pb, hy0, hy1)
        f_min, f_max, f_amp = fondu_de_fin(ph, hy0, hy1)
        print(f"      hublot y={hy0}..{hy1} (h={hy1-hy0+1} px)")
        print(f"      planches haut/bas identiques au pixel : {identiques}")
        print(f"      rangee 4 coupee sur la planche du haut : {deborde_par_coupe} "
              f"({n_traits} trait(s) pointille(s))")
        print(f"      => DEBORDE : par coupe={deborde_par_coupe} · par defilement={deborde_par_defilement}"
              f"  [concordants: {deborde_par_coupe == deborde_par_defilement}]")
        print(f"      ascenseur planche haut : {po_h}  teinte={teinte_h}")
        print(f"      ascenseur planche bas  : {po_b}  teinte={teinte_b}")
        print(f"      fondu de fin (x=1010, 40 px au-dessus du clip) : "
              f"lum {f_min:.1f}..{f_max:.1f} amplitude={f_amp:.1f}")
        tab[(e, r)] = (deborde_par_coupe or deborde_par_defilement,
                       po_h is not None, po_b is not None, f_amp)
        print()

print("=== SYNTHESE ===")
print("  etat · resolution | deborde | ascenseur haut | ascenseur bas | fondu(amp) | verdict")
for (e, r), (deb, ah, ab, amp) in tab.items():
    if deb:
        v = "OK (indice present)" if (ah and ab) else "MANQUE un indice"
    else:
        v = "OK (aucun indice parasite)" if not (ah or ab) else "INDICE PARASITE"
    print(f"  {e} · {r:9s} | {str(deb):7s} | {str(ah):14s} | {str(ab):13s} | {amp:10.1f} | {v}")

print("\n=== CONTROLES DE L'INSTRUMENT ===")
print(f"  positif E14a/1080x1920 ascenseur attendu PRESENT -> {tab[('E14a','1080x1920')][1]}")
print(f"  negatif E14c/1080x1920 ascenseur attendu ABSENT  -> {tab[('E14c','1080x1920')][1]}")
