#!/usr/bin/env python3
# m13 — LE PANNEAU DE REFUS (sous la liste) et LE PIED QUI DIT LE PRIX.
# (a) boite du panneau bas : detectee par son liseré, qui court sur presque toute la largeur ;
# (b) encre du panneau : premiere et derniere ligne d'encre -> « vide » sous le texte ;
# (c) couleur du sourcil « ACHETER DU RENSEIGNEMENT » et de la phrase ;
# (d) pied : nombre de lignes de texte, couleur du montant.
# REPERES (m02) : X ref 21..1058 <-> capture 18..1061 ; 1 px CSS = 3,6 px image des deux cotes.
# Controle positif : la LARGEUR du panneau bas doit etre la meme en ref et en capture a l'echelle X
#   (meme gouttiere) ; et le pied de E14b doit rendre 2 lignes la ou E14a en rend 1 (l'instrument
#   doit distinguer les deux etats de la MEME image de reference 173 vs 174).
# Controle negatif : la detection de lignes de texte lancee sur une bande vide rend 0 ligne.
import os
from PIL import Image

BASE = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))

def lum(p): return sum(p) / 3.0

def med_rgb(im, x0, x1, y0, y1):
    px = im.load(); acc = [[], [], []]
    for y in range(y0, y1):
        for x in range(x0, x1):
            for i, v in enumerate(px[x, y]): acc[i].append(v)
    return tuple(sorted(c)[len(c) // 2] for c in acc)

def boite_panneau(im, y0, y1, x0=40, x1=1040):
    px = im.load()
    larg = x1 - x0
    fond = lum(med_rgb(im, x0 + 10, x0 + 30, y0, y0 + 10))
    traits = []
    for y in range(y0, min(y1, im.size[1])):
        n = sum(1 for x in range(x0, x1, 2) if lum(px[x, y]) > fond + 5)
        if n > 0.90 * (larg // 2):
            traits.append(y)
    if len(traits) < 2:
        return None
    return traits[0], traits[-1]

def lignes_texte(im, x0, x1, y0, y1, seuil_delta=28, mini=4):
    px = im.load()
    fond = lum(med_rgb(im, x0, x0 + 20, y0, y1))
    marque = []
    for y in range(y0, min(y1, im.size[1])):
        n = sum(1 for x in range(x0, x1, 2) if abs(lum(px[x, y]) - fond) > seuil_delta)
        marque.append(n >= mini)
    lignes, deb = [], None
    for i, m in enumerate(marque):
        if m and deb is None: deb = i
        elif not m and deb is not None:
            if i - deb >= 5: lignes.append((y0 + deb, y0 + i - 1))
            deb = None
    if deb is not None and len(marque) - deb >= 5: lignes.append((y0 + deb, y0 + len(marque) - 1))
    return lignes, fond

def panneau(path, y0, y1, etiquette, pied=None):
    im = Image.open(path).convert("RGB")
    print("%-22s <- %-34s taille=%s" % (etiquette, os.path.basename(path), im.size))
    b = boite_panneau(im, y0, y1)
    if b is None:
        print("    pas de boite detectee"); return
    h, bas = b
    print("    boite panneau bas : y=%4d..%4d  H=%3d px img = %5.1f px CSS" % (h, bas, bas - h + 1, (bas - h + 1) / 3.6))
    lg, fond = lignes_texte(im, 85, 1010, h + 4, bas - 2)
    print("    fond du panneau lum=%.1f ; %d ligne(s) d'encre :" % (fond, len(lg)))
    for a, bb in lg:
        coul = med_rgb(im, 90, 1000, a, bb + 1)
        ech = []
        px = im.load()
        for y in range(a, bb + 1):
            for x in range(88, 1005):
                if lum(px[x, y]) - fond > 45: ech.append(px[x, y])
        vive = tuple(sorted(c)[len(c) // 2] for c in zip(*ech)) if ech else None
        print("        y=%4d..%4d (H=%2d px img=%4.1f CSS)  couleur vive=%s" % (a, bb, bb - a + 1, (bb - a + 1) / 3.6, vive))
    if lg:
        vide_bas = bas - lg[-1][1]
        print("    VIDE sous la derniere ligne d'encre : %d px img = %.1f px CSS (%.0f %% de la hauteur du panneau)"
              % (vide_bas, vide_bas / 3.6, 100.0 * vide_bas / (bas - h + 1)))
    if pied:
        py0, py1 = pied
        lp, fp = lignes_texte(im, 200, 900, py0, py1)
        print("    PIED : %d ligne(s)" % len(lp))
        for a, bb in lp:
            print("        y=%4d..%4d (H=%2d px img)" % (a, bb, bb - a + 1))
    print()

print("=== REFERENCE : encart (173/174) puis panneau de REFUS (175/176) ===")
panneau(os.path.join(BASE, "reference", "cadre-173.png"), 1560, 1960, "ref 173 encart", pied=(1960, 2060))
panneau(os.path.join(BASE, "reference", "cadre-174.png"), 1560, 1930, "ref 174 encart", pied=(1930, 2060))
panneau(os.path.join(BASE, "reference", "cadre-175.png"), 1690, 1960, "ref 175 REFUS argent", pied=(1960, 2060))
panneau(os.path.join(BASE, "reference", "cadre-176.png"), 1690, 1960, "ref 176 REFUS rien", pied=(1960, 2060))

print("=== CAPTURES 1080x1920 ===")
panneau(os.path.join(BASE, "captures", "E14a_Renseignement_1080x1920.png"), 1270, 1580, "E14a encart", pied=(1580, 1660))
panneau(os.path.join(BASE, "captures", "E14b_Renseignement_1080x1920.png"), 1244, 1555, "E14b encart", pied=(1555, 1660))
panneau(os.path.join(BASE, "captures", "E14c_Renseignement_1080x1920.png"), 1285, 1580, "E14c REFUS argent", pied=(1580, 1660))
panneau(os.path.join(BASE, "captures", "E14d_Renseignement_1080x1920.png"), 1300, 1580, "E14d REFUS rien", pied=(1580, 1660))

print("=== CONTROLE NEGATIF : detection de lignes sur une bande vide (ref 173, y=1400..1500) ===")
im = Image.open(os.path.join(BASE, "reference", "cadre-173.png")).convert("RGB")
lg, f = lignes_texte(im, 85, 1010, 1400, 1500)
print("    taille=%s  fond lum=%.1f  lignes trouvees=%d (attendu 0)" % (im.size, f, len(lg)))
