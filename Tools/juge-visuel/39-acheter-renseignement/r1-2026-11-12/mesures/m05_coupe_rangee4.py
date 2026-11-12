#!/usr/bin/env python3
# m05 — LA 4e RANGEE (« Avocat / ia.actor.7e90 / PARTI », l'acteur PARTI, celui qui n'a pas de bouton) :
#        est-elle entiere, et jusqu'ou est-elle dessinee ?
# Methode :
#   (a) bas du viewport de la liste = dernier y ou l'on trouve de l'encre de rangee (bordure pointillee
#       de la rangee 4) avant le panneau suivant ;
#   (b) haut de la rangee 4 = premier y de cette bordure pointillee ;
#   (c) hauteur d'une rangee entiere = mediane des rangees 1..3 (mesurees par m03) ;
#   -> part visible de la rangee 4 = (bas_viewport - haut_rangee4) / hauteur_rangee.
# Controle positif : sur les 4 REFERENCES, la part visible doit valoir 100 % (la rangee 4 y est entiere,
#   suivie de vide). Si l'instrument rend 100 % sur la reference et < 100 % sur la capture, il discrimine.
import os
from PIL import Image

BASE = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))

def lum(p):
    return (p[0] + p[1] + p[2]) / 3.0

def encre_rangee(im, y, x0, x1, fond_seuil):
    """nb de pixels de la bande x dont la luminance depasse le fond du viewport"""
    px = im.load()
    return sum(1 for x in range(x0, x1, 2) if lum(px[x, y]) >= fond_seuil)

def analyse(path, y_apres_r3, y_max, x0, x1, h_rangee, etiquette):
    im = Image.open(path).convert("RGB")
    w, h = im.size
    print("%-28s <- %-34s taille=%s" % (etiquette, os.path.basename(path), im.size))
    px = im.load()
    # fond du viewport : mediane d'une fenetre vide juste sous la rangee 3
    fen = sorted(lum(px[x, y_apres_r3]) for x in range(x0, x1, 2))
    fond = fen[len(fen) // 2]
    seuil = fond + 6
    ys = [y for y in range(y_apres_r3, min(y_max, h)) if encre_rangee(im, y, x0, x1, seuil) >= 4]
    if not ys:
        print("    aucune encre de rangee 4 trouvee"); return
    haut, bas = ys[0], ys[-1]
    vis = bas - haut + 1
    print("    fond viewport lum=%.1f seuil=%.1f" % (fond, seuil))
    print("    rangee 4 : haut y=%d  derniere encre y=%d  -> %d px img visibles" % (haut, bas, vis))
    print("    hauteur d'une rangee entiere (r1..r3) = %d px img" % h_rangee)
    print("    PART VISIBLE DE LA RANGEE 4 = %.1f %%" % (100.0 * vis / h_rangee))
    print()

print("### CONTROLE POSITIF — REFERENCES (rangee 4 entiere attendue : 100 %) ###")
for f in ("cadre-173.png", "cadre-174.png", "cadre-175.png", "cadre-176.png"):
    analyse(os.path.join(BASE, "reference", f), 1203, 1560, 80, 1000, 108, "ref " + f)

print("### CAPTURES 1080x1920 ###")
for f, e in (("E14a_Renseignement_1080x1920.png", "E14a 1920"),
             ("E14b_Renseignement_1080x1920.png", "E14b 1920"),
             ("E14c_Renseignement_1080x1920.png", "E14c 1920"),
             ("E14d_Renseignement_1080x1920.png", "E14d 1920")):
    analyse(os.path.join(BASE, "captures", f), 1200, 1340, 80, 1000, 100, e)

print("### CAPTURES 1080x2400 ###")
for f, e in (("E14a_Renseignement_1080x2400.png", "E14a 2400"),
             ("E14b_Renseignement_1080x2400.png", "E14b 2400"),
             ("E14c_Renseignement_1080x2400.png", "E14c 2400"),
             ("E14d_Renseignement_1080x2400.png", "E14d 2400")):
    analyse(os.path.join(BASE, "captures", f), 1301, 1460, 80, 1000, 100, e)
