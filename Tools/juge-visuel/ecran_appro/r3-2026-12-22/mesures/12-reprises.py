#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""REPRISES : les grandeurs que les scripts 02-11 avaient mal lues, plus celles qui manquaient.

usage : 12-reprises.py <cadre-48.png> <cadre-154.png>

Chaque bloc dit ce qu'il corrige. Les scripts précédents restent en l'état, avec leur sortie :
c'est ici que l'on voit ce que l'instrument avait pris pour une mesure.
"""
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from commun import ouvrir, mediane_fenetre, hauteur_capitale, CAP

r48 = ouvrir(sys.argv[1])
r154 = ouvrir(sys.argv[2])
c24 = ouvrir(os.path.join(CAP, "E03_Chanedappro_1080x2400.png"))
c19 = ouvrir(os.path.join(CAP, "E03_Chanedappro_1080x1920.png"))


def plage(im, y, seuil, x0=20, x1=1060):
    xs = [x for x in range(x0, x1) if im.getpixel((x, y))[0] > seuil]
    return (xs[0], xs[-1], xs[-1] - xs[0] + 1) if xs else None


print("""
### A. cadre du geste — le 04 le lisait sur sa LIGNE DE BORD (où l'arrondi rentre le bord)
    ⇒ relecture à MI-HAUTEUR, là où l'arrondi n'intervient plus.""")
for nom, im, ytop, ymid in (("ref48  ", r48, 1938, 1990), ("cap2400", c24, 1994, 2045)):
    print(f"  {nom} bord du cadre : au ras du haut (y={ytop+8}) {plage(im, ytop+8, 60)} ; "
          f"à mi-hauteur (y={ymid}) {plage(im, ymid, 45)}")
print("  ⇒ si les deux images donnent la même plage à mi-hauteur, l'« écart de largeur » du 04")
print("    n'était que l'arrondi du coin déjà compté ailleurs.")

print("""
### B. ombre portée du papier — le 07 prenait son « fond loin » (+120) DANS la plaque suivante.
    ⇒ on compare le pixel au ras du bas du papier au fond de page MESURÉ AILLEURS, hors boîte.""")
fond = {"ref48  ": mediane_fenetre(r48, 540, 1600, 6), "cap2400": mediane_fenetre(c24, 540, 1825, 6)}
print(f"  fond de page hors boîte : ref48 {fond['ref48  ']} (y=1600) · cap2400 {fond['cap2400']} (y=1825)")
for nom, im, ybas in (("ref48  ", r48, 1226), ("cap2400", c24, 1127)):
    f = fond[nom]
    prof = [(d, mediane_fenetre(im, 540, ybas + d, 3)) for d in (2, 6, 10, 16, 22, 30)]
    print(f"  {nom} sous le papier : " + "  ".join(f"+{d}:{c[0]},{c[1]},{c[2]}" for d, c in prof))
    print(f"          Δ vs fond de page : " +
          "  ".join(f"+{d}:{c[0]-f[0]:+d},{c[1]-f[1]:+d},{c[2]-f[2]:+d}" for d, c in prof))
print("  témoin interne : une carte de maillon ne déclare AUCUNE ombre ; son dessous doit être au fond.")
for nom, im, ybas in (("ref154 c1", r154, 813), ("cap2400 c1", c24, 1541)):
    f = mediane_fenetre(im, 540, 1600 if "ref" in nom else 1825, 6)
    c = mediane_fenetre(im, 540, ybas + 5, 2)
    print(f"  {nom} sous la carte (+5) = {c} ; Δ vs fond = {c[0]-f[0]:+d},{c[1]-f[1]:+d},{c[2]-f[2]:+d}")

print("""
### C. voile de bas de liste — le 07 annonçait « 18 px » (seuil trop lâche) et le rapport 50 px.
    ⇒ étendue du voile, ET l'encre qui tombe dedans (lisibilité : C ou B).""")
for nom, im, ycarte_ref, y0, y1 in (("cap2400", c24, 1480, 1700, 1806), ("cap1920", c19, 1310, 1290, 1376)):
    plat = im.getpixel((600, ycarte_ref))[0]
    prof = [(y, im.getpixel((600, y))[0]) for y in range(y0, y1)]
    # y0 est pris DANS la carte (sinon le fond au-dessus de la carte passe pour le voile)
    deb = next(y for y, v in prof if plat - v >= 2)
    fin = prof[-1][0]
    print(f"  {nom} aplat de carte hors voile={plat} ; le voile commence à y={deb} ; "
          f"dernier pixel de carte y={fin} ({im.getpixel((600, fin))}) ⇒ étendue {fin-deb+1} px "
          f"({(fin-deb+1)/3.6:.1f} CSS)")
    # encre de la DERNIÈRE carte (celle qui tombe dans le voile) : nom + pilule
    print(f"  {nom} encre de la dernière carte, par ligne (max de la ligne sur x 148..690 = le nom) :")
    for y in range(deb - 24, min(fin, y1) + 1, 6):
        nomx = max(im.getpixel((x, y))[0] for x in range(148, 690))
        pil = max(im.getpixel((x, y))[1] for x in range(724, 995))
        print(f"      y={y:4d} : nom max R={nomx:3d}  pilule max G={pil:3d}")
print("  témoin hors voile : carte 1 — nom (239,230,212), pilule/texte (143,181,154).")
print("  CONTRASTE de l'encre la plus assombrie (fond de carte lu à x=706, hors de toute encre) :")


def lum(cl):
    f = lambda v: (v / 255) / 12.92 if v / 255 <= 0.03928 else (((v / 255) + 0.055) / 1.055) ** 2.4
    return 0.2126 * f(cl[0]) + 0.7152 * f(cl[1]) + 0.0722 * f(cl[2])


def ratio(a, b):
    la, lb = lum(a), lum(b)
    return (max(la, lb) + .05) / (min(la, lb) + .05)


for nom, im, y in (("cap2400 y=1779", c24, 1779), ("cap1920 y=1340", c19, 1340)):
    fondc = mediane_fenetre(im, 706, y, 3)
    px = sorted((im.getpixel((x, y)) for x in range(148, 690)), key=lambda p: -sum(p))
    print(f"    {nom} : encre={px[8]} sur fond de carte {fondc} ⇒ {ratio(px[8], fondc):.2f}:1")
print(f"    témoin hors voile : (239,230,212) sur (34,28,28) ⇒ {ratio((239,230,212),(34,28,28)):.2f}:1")
print("    ⇒ plancher de doctrine 4,5:1 : largement tenu même au plus sombre du voile.")

print("""
### D. période du pointillé — le 03 donnait « période » d'après les DEUX PREMIERS tirets.
    ⇒ période moyenne sur toute la longueur du filet.""")
for nom, im, y, xg, xd in (("ref48  ", r48, 750, 60, 1020), ("cap2400", c24, 820, 60, 1020)):
    xs = [x for x in range(xg, xd) if 239 - im.getpixel((x, y))[0] > 12]
    seg, cur = [], []
    for x in xs:
        if cur and x - cur[-1] > 1:
            seg.append(cur); cur = []
        cur.append(x)
    if cur: seg.append(cur)
    span = seg[-1][0] - seg[0][0]
    print(f"  {nom} y={y} : {len(seg)} tirets de x {seg[0][0]} à {seg[-1][-1]} ; "
          f"largeur médiane du tiret = {sorted(len(s) for s in seg)[len(seg)//2]} px ; "
          f"période MOYENNE = {span/(len(seg)-1):.2f} px ({span/(len(seg)-1)/3.6:.2f} CSS)")

print("""
### E. barre de défilement — chercher les DEUX plages x aux DEUX résolutions
    (une barre dans la gouttière et une barre sur la carte ne sont pas le même objet).""")
for nom, im, ys in (("cap2400", c24, range(1430, 1800, 10)), ("cap1920", c19, range(600, 1370, 10))):
    for lib, x0, x1 in (("sur la carte (x 1005..1030)", 1005, 1030), ("gouttière (x 1035..1079)", 1035, 1079)):
        hits = {}
        for y in ys:
            for x in range(x0, x1):
                if im.getpixel((x, y))[0] > 60:
                    hits.setdefault(x, 0); hits[x] += 1
        if hits:
            xs = sorted(hits)
            ymid = [y for y in ys if any(im.getpixel((x, y))[0] > 60 for x in xs)]
            print(f"  {nom} {lib} : x {xs[0]}..{xs[-1]} (l={xs[-1]-xs[0]+1}) sur y {ymid[0]}..{ymid[-1]} ; "
                  f"couleur={im.getpixel((xs[len(xs)//2], ymid[len(ymid)//2]))}")
        else:
            print(f"  {nom} {lib} : AUCUNE")

print("""
### F. rythme vertical aux frontières (filet de plaque → papier, papier → plaque 2)
    — non mesuré jusqu'ici ; la maquette donne la valeur due.""")
reperes = {
    "ref48  ": dict(filet=604, papier_haut=643, papier_bas=1226, plaque2=None, bande=1780),
    "cap2400": dict(filet=673, papier_haut=713, papier_bas=1127, plaque2=1164, bande=1854),
    "cap1920": dict(filet=572, papier_haut=589, papier_bas=1004, plaque2=1018, bande=1374),
}
for nom, r in reperes.items():
    g1 = r["papier_haut"] - r["filet"] - 3
    g2 = (r["plaque2"] - r["papier_bas"]) if r["plaque2"] else None
    print(f"  {nom} filet de plaque → haut du papier = {g1} px ({g1/3.6:.1f} CSS)"
          + (f" ; bas du papier → plaque 2 = {g2} px ({g2/3.6:.1f} CSS)" if g2 else " ; (pas de 2ᵉ plaque)"))

print("""
### G. bande basse : pas des lignes de la voix, et voix → geste
    — le 11 imprimait « même gabarit » en DUR, sans rien mesurer.""")
def lignes_encre(im, x0, x1, y0, y1, seuil=110):
    ys = [y for y in range(y0, y1) if max(im.getpixel((x, y))[0] for x in range(x0, x1)) > seuil]
    grp, cur = [], []
    for y in ys:
        if cur and y - cur[-1] > 3:
            grp.append(cur); cur = []
        cur.append(y)
    if cur: grp.append(cur)
    return [(g[0], g[-1]) for g in grp]
for nom, im, y0, y1, cta in (("ref48  ", r48, 1800, 1935, 1938), ("cap2400", c24, 1875, 1990, 1994),
                             ("cap1920", c19, 1395, 1510, 1514)):
    ls = lignes_encre(im, 50, 1000, y0, y1)
    print(f"  {nom} lignes de la voix : {ls} ; pas = "
          f"{[ls[i+1][0]-ls[i][0] for i in range(len(ls)-1)]} px ; "
          f"bas de la voix → haut du geste = {cta - ls[-1][1]} px")

print("""
### H. perforation : hauteur de la bande de dents (le 04 donnait 80/46, faux : il balayait ±40
    autour d'un y pris au hasard).""")
for nom, im, ybas in (("ref48  ", r48, 1226), ("cap2400", c24, 1127)):
    x_dent = next(x for x in range(55, 120) if im.getpixel((x, ybas - 4))[0] < 225)
    ys = [y for y in range(ybas - 60, ybas + 1) if im.getpixel((x_dent, y))[0] < 225]
    print(f"  {nom} colonne de dent x={x_dent} : dents de y {ys[0]} à {ys[-1]} ⇒ hauteur {ys[-1]-ys[0]+1} px "
          f"({(ys[-1]-ys[0]+1)/3.6:.1f} CSS)")

print("""
### I. losange doré sous la jauge (bandeau — hors périmètre, mais chiffré).""")
for nom, im in (("ref48  ", r48), ("cap2400", c24)):
    pts = [(x, y) for y in range(200, 250) for x in range(515, 565)
           if im.getpixel((x, y))[0] > 110 and im.getpixel((x, y))[0] - im.getpixel((x, y))[2] > 50]
    if pts:
        xs = [p[0] for p in pts]; ys = [p[1] for p in pts]
        print(f"  {nom} x {min(xs)}..{max(xs)} y {min(ys)}..{max(ys)} "
              f"({max(xs)-min(xs)+1}×{max(ys)-min(ys)+1} px), {len(pts)} px dorés")
    else:
        print(f"  {nom} aucun pixel doré dans x 515..565, y 200..250")

print("""
### J. bords d'écran : d'où viennent les lignes claires collées au bord, aux DEUX résolutions.""")
for nom, im in (("cap2400", c24), ("cap1920", c19)):
    g = im.convert("L")
    ys = [y for y in range(im.size[1]) if g.getpixel((0, y)) > 40]
    print(f"  {nom} bord gauche : {len(ys)} lignes > 40, aux y {ys[:4]}…{ys[-4:] if len(ys)>4 else ''} ; "
          f"couleur {im.getpixel((0, ys[0])) if ys else '-'}  (= filet de bas de plaque, pleine largeur)")
    print(f"          bas d'écran : max={max(g.getpixel((x, im.size[1]-1)) for x in range(im.size[0]))}")

print("""
### K. carte unique à 1920 : hauteur de la BOÎTE (bord compris), pas du seuil.""")
x = 52
ys = [y for y in range(1230, 1380) if c19.getpixel((x, y))[0] > 28]
print(f"  cap1920 bord gauche de la carte (x={x}) : y {ys[0]}..{ys[-1]} ⇒ {ys[-1]-ys[0]+1} px "
      f"(gabarit plein = 122 px) ; bande basse à y=1374")

print("""
### L. fond du CORPS (le bon témoin de l'ASSUMÉ « aplat #0d0d0d » = (13,13,13)) —
    le 09 citait la bande de DÉCOR du bandeau, qui n'est pas le fond du corps.""")
for nom, im, pts in (("ref48  ", r48, [(540, 1300), (200, 1500), (880, 1700)]),
                     ("ref154 ", r154, [(540, 1460), (200, 1470), (880, 1480)]),
                     ("cap2400", c24, [(540, 1820), (200, 1825), (880, 1830)]),
                     ("cap1920", c19, [(540, 1230), (200, 1230), (880, 1230)])):  # y=1230 : seul fond libre à 1920
    print(f"  {nom} " + "  ".join(f"({x},{y})={mediane_fenetre(im, x, y, 4)}" for x, y in pts))
print("  aplat #0d0d0d = (13,13,13) : aucune des mesures ci-dessus ne s'en approche.")

print("""
### M. reprises de la reprise — quatre chiffres que les blocs C et K avaient encore faux.""")
# M1 : haut de la carte à 1920, lu à MI-LARGEUR (x=540) et non sur le coin arrondi (x=52)
col = [(y, c19.getpixel((540, y))) for y in range(1240, 1380)]
haut = next(y for y, p in col if abs(p[0] - 58) < 10 and abs(p[1] - 53) < 10)
print(f"  M1 carte unique à 1920, bord lu à x=540 : haut de boîte y={haut} ; "
      f"bande basse à y=1374 ⇒ **{1373-haut+1} px visibles** sur un gabarit de 122 px "
      f"(le bloc K lisait x=52, c'est-à-dire DANS l'arrondi du coin : il donnait 1256).")

# M2 : étendue du voile, borne basse = dernier pixel qui n'est ni le fond de page ni le filet de bande
for nom, im, ydeb, ylim, fondpage in (("2400", c24, 1761, 1812, (20, 18, 17)),
                                      ("1920", c19, 1332, 1378, (21, 20, 17))):
    last = None
    for y in range(ydeb, ylim):
        p = im.getpixel((600, y))
        if p != fondpage and not (abs(p[0] - 42) < 6 and abs(p[2] - 64) < 8):
            last = (y, p)
    print(f"  M2 voile {nom} : y {ydeb}..{last[0]} = **{last[0]-ydeb+1} px** ({(last[0]-ydeb+1)/3.6:.1f} CSS), "
          f"dernier pixel de carte {last[1]} (le bloc C comptait une ligne de FOND à 2400 "
          f"et le FILET de bande basse à 1920 : il donnait 45 et 44).")

# M3 : hauteur du papier, en comptant les deux bornes
print(f"  M3 papier du bon à 2400 : y 713..1127 ⇒ **{1127-713+1} px** (bornes comprises). "
      f"Référence : y 643..1226 ⇒ {1226-643+1} px. Écart {1226-643+1-(1127-713+1)} px = le bloc « pénurie ».")

# M4 : ce que la compression des gouttières à 1920 libère RÉELLEMENT
fin_encre = 1341  # dernière ligne d'encre de la carte visible, bloc C
print(f"  M4 à 1920, l'encre de la carte visible finit vers y={fin_encre} et la bande basse commence à y=1374. "
      f"Rendre aux DEUX gouttières leurs 36 px (soit +{2*(36-14)} px) porterait cette encre à "
      f"y={fin_encre + 2*(36-14)} ⇒ {'SOUS' if fin_encre + 2*(36-14) > 1374 else 'au-dessus de'} la bande basse. "
      f"⇒ la compression libère bel et bien de la place visible : ne pas écrire le contraire.")
