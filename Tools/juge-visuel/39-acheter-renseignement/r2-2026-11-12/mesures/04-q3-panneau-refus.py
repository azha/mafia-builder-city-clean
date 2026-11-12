#!/usr/bin/env python3
"""Q3 — le panneau de refus epouse-t-il sa phrase comme la maquette ?

Reperes : les traits horizontaux PLEINS de la couleur de bordure
  reference (42,54,72) · capture (42,53,73)
sont trouves par un balayage plein-largeur (>=85 % de x in [70,1010]).
Dans les deux cadres de refus (175/176) et les deux captures de refus (E14c/E14d), les trois
derniers traits sont : bas du hublot de la liste · HAUT du panneau de refus · BAS du panneau.

Grandeurs mesurees dans le panneau :
  - hauteur HORS-TOUT du panneau (bord a bord)
  - bande d'encre du SURTITRE et bande d'encre de la PHRASE (lignes ou l'encre s'ecarte
    de la mediane de la ligne de plus de 18/255 sur au moins 8 px)
  - marge HAUTE  (bord haut du panneau -> encre du surtitre)
  - INTERLIGNE   (bas du surtitre -> haut de la phrase)
  - marge BASSE  (bas de la phrase -> bord bas du panneau)   <- « peu de vide en dessous »

Echelle : 1080 px = 300 CSS des DEUX cotes (dossier.md), rapport 1,000 en X. Les hauteurs
internes d'un panneau sont donc directement comparables en px, et exprimees aussi en % de
la largeur de l'ecran (1080 px).

CONTROLE POSITIF : largeur du panneau (bord gauche -> bord droit), que la maquette et le jeu
    posent sur la meme grille -> doit sortir egale a <= 2 px.
CONTROLE NEGATIF : le panneau de cadre-173 (« CEUX QUI NE SONT PAS SUR LA LISTE », 3 blocs de
    texte) doit sortir NETTEMENT plus haut que celui de cadre-175 (2 blocs). Un instrument qui
    rend les deux pareils ne mesure pas la hauteur.
"""
import os
from PIL import Image

D = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))


def ouvrir(p):
    im = Image.open(p).convert("RGB")
    print(f"    OUVERT {os.path.relpath(p, D)} -> {im.size[0]}x{im.size[1]}")
    return im


def traits_pleins(im, bord, tol=4):
    px = im.load()
    xs = list(range(70, 1010, 3))
    out = []
    for y in range(im.size[1]):
        n = sum(1 for x in xs if all(abs(px[x, y][k] - bord[k]) <= tol for k in range(3)))
        if n > 0.85 * len(xs):
            out.append(y)
    bandes = []
    for y in out:
        if bandes and y == bandes[-1][1] + 1:
            bandes[-1][1] = y
        else:
            bandes.append([y, y])
    return [tuple(b) for b in bandes]


def bords_lateraux(im, bord, y, tol=6):
    px = im.load()
    xs = [x for x in range(im.size[0]) if all(abs(px[x, y][k] - bord[k]) <= tol for k in range(3))]
    return (min(xs), max(xs)) if xs else None


def bandes_encre(im, y0, y1, x0=75, x1=1005, seuil=18, mini=8):
    px = im.load()
    lignes = []
    for y in range(y0, y1 + 1):
        row = [px[x, y] for x in range(x0, x1)]
        med = sorted(sum(c) for c in row)[len(row) // 2] / 3.0
        n = sum(1 for c in row if abs(sum(c) / 3.0 - med) > seuil)
        if n >= mini:
            lignes.append(y)
    bandes = []
    for y in lignes:
        if bandes and y - bandes[-1][1] <= 6:
            bandes[-1][1] = y
        else:
            bandes.append([y, y])
    return [tuple(b) for b in bandes if b[1] - b[0] >= 3]


def fiche(nom, chemin, bord, etiquette_bas_du_hublot=True):
    im = ouvrir(chemin)
    tr = traits_pleins(im, bord)
    hub_bas, pan_haut, pan_bas = tr[-3], tr[-2], tr[-1]
    lat = bords_lateraux(im, bord, pan_haut[0] + 1)
    h_hors_tout = pan_bas[1] - pan_haut[0] + 1
    interieur = (pan_haut[1] + 1, pan_bas[0] - 1)
    bandes = bandes_encre(im, interieur[0], interieur[1])
    print(f"      bas du hublot y={hub_bas}  ·  panneau y={pan_haut[0]}..{pan_bas[1]}"
          f"  (hors-tout {h_hors_tout} px)")
    print(f"      bords lateraux du panneau x={lat}  (largeur {lat[1]-lat[0]+1} px)")
    print(f"      ecart hublot -> panneau : {pan_haut[0] - hub_bas[1] - 1} px")
    print(f"      bandes d'encre dans le panneau : {bandes}")
    if len(bandes) >= 2:
        sur, phr = bandes[0], bandes[-1]
        m_haut = sur[0] - pan_haut[1] - 1
        inter = phr[0] - sur[1] - 1
        m_bas = pan_bas[0] - phr[1] - 1
        print(f"      surtitre encre y={sur[0]}..{sur[1]} (h={sur[1]-sur[0]+1} px)")
        print(f"      phrase   encre y={phr[0]}..{phr[1]} (h={phr[1]-phr[0]+1} px)")
        print(f"      marge HAUTE={m_haut} px · INTERLIGNE={inter} px · marge BASSE={m_bas} px")
        print(f"      marge BASSE en % de la hauteur hors-tout : {100*m_bas/h_hors_tout:.1f} %")
        print(f"      phrase coupee par le bord ? haut={phr[0] <= pan_haut[1]+1} "
              f"bas={phr[1] >= pan_bas[0]-1}")
        return dict(nom=nom, h=h_hors_tout, lat=lat, sur=sur, phr=phr,
                    m_haut=m_haut, inter=inter, m_bas=m_bas, nb=len(bandes))
    print(f"      !! moins de 2 bandes d'encre ({len(bandes)})")
    return dict(nom=nom, h=h_hors_tout, lat=lat, nb=len(bandes))


BR, BJ = (42, 54, 72), (42, 53, 73)
print("=== Q3 — panneau de refus ===\n")
R = {}
print("  [REF cadre-175 — refuse : pas assez d'argent]")
R["ref175"] = fiche("ref175", f"{D}/reference/cadre-175.png", BR)
print("\n  [REF cadre-176 — refuse : rien a reveler]")
R["ref176"] = fiche("ref176", f"{D}/reference/cadre-176.png", BR)
print("\n  [JEU E14c 1080x1920]")
R["c19"] = fiche("c19", f"{D}/captures/E14c_Renseignement_1080x1920.png", BJ)
print("\n  [JEU E14c 1080x2400]")
R["c24"] = fiche("c24", f"{D}/captures/E14c_Renseignement_1080x2400.png", BJ)
print("\n  [JEU E14d 1080x1920]")
R["d19"] = fiche("d19", f"{D}/captures/E14d_Renseignement_1080x1920.png", BJ)
print("\n  [JEU E14d 1080x2400]")
R["d24"] = fiche("d24", f"{D}/captures/E14d_Renseignement_1080x2400.png", BJ)

print("\n=== CONTROLE NEGATIF : panneau long de cadre-173 ===")
print("  [REF cadre-173 — « CEUX QUI NE SONT PAS SUR LA LISTE »]")
R["ref173"] = fiche("ref173", f"{D}/reference/cadre-173.png", BR)

print("\n=== COMPARAISON ===")
print(f"  {'paire':28s} {'h ref':>7s} {'h jeu':>7s} {'delta':>7s} "
      f"{'mBas ref':>9s} {'mBas jeu':>9s} {'delta':>7s}")
for ref, jeu, lib in (("ref175", "c19", "cadre-175 vs E14c/1920"),
                      ("ref175", "c24", "cadre-175 vs E14c/2400"),
                      ("ref176", "d19", "cadre-176 vs E14d/1920"),
                      ("ref176", "d24", "cadre-176 vs E14d/2400")):
    a, b = R[ref], R[jeu]
    print(f"  {lib:28s} {a['h']:7d} {b['h']:7d} {b['h']-a['h']:+7d} "
          f"{a['m_bas']:9d} {b['m_bas']:9d} {b['m_bas']-a['m_bas']:+7d}")

print("\n=== CONTROLES DE L'INSTRUMENT ===")
print(f"  positif  largeur du panneau : ref175={R['ref175']['lat'][1]-R['ref175']['lat'][0]+1} px"
      f"  ·  E14c/1920={R['c19']['lat'][1]-R['c19']['lat'][0]+1} px"
      f"  ·  delta={abs((R['c19']['lat'][1]-R['c19']['lat'][0])-(R['ref175']['lat'][1]-R['ref175']['lat'][0]))} px")
print(f"  negatif  hauteur hors-tout : cadre-173 (3 blocs)={R['ref173']['h']} px"
      f"  vs cadre-175 (2 blocs)={R['ref175']['h']} px"
      f"  -> discrimine : {R['ref173']['h'] - R['ref175']['h'] > 100}")
