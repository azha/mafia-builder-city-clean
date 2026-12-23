# Point 1 : le retour « < » sous le bandeau du haut.
# Mesure : bbox de l'anneau dore, diametre, centre, marge gauche, et COMPTE des anneaux
#   dores dans la bande (pour detecter un doublon).
# Controle positif : la largeur de l'image doit valoir 1080 sur les 4 captures (echelle commune,
#   donc les px sont directement comparables entre elles).
# Controle negatif : la meme detection appliquee a une bande SANS retour (le dock du bas,
#   y = H-220..H-120) doit rendre 0 pixel dore -> l'instrument ne voit pas de l'or partout.
import os
from PIL import Image
D = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'captures')

def dore(p):
    r, g, b = p[0], p[1], p[2]
    return r > 110 and g > 80 and (r - b) > 55 and g >= b

def bbox_dore(im, box):
    px = im.load()
    x0, y0, x1, y1 = box
    xs, ys, n = [], [], 0
    for y in range(y0, y1):
        for x in range(x0, x1):
            if dore(px[x, y]):
                xs.append(x); ys.append(y); n += 1
    if not xs:
        return None, 0
    return (min(xs), min(ys), max(xs), max(ys)), n

for n in ['g0_district_1080x1920.png','g0_district_1080x2400.png',
          'g1_famille_1080x1920.png','g1_famille_1080x2400.png',
          'g2_acheter_1080x1920.png','g2_acheter_1080x2400.png',
          'g3_fiche_labo_1080x1920.png','g3_fiche_labo_1080x2400.png',
          'g4_apres_cuire_1080x1920.png','g4_apres_cuire_1080x2400.png']:
    im = Image.open(os.path.join(D, n)).convert('RGB')
    W, H = im.size
    print(f"\n== {n} ouverte en {im.size}")
    # bande sous le bandeau : y 130..400 ; moitie gauche seulement (x<540) pour eviter la jauge
    bb, cnt = bbox_dore(im, (0, 130, 400, 420))
    if bb is None:
        print("   AUCUN anneau dore dans x<400, y 130..420")
        continue
    x0,y0,x1,y1 = bb
    print(f"   anneau : bbox=({x0},{y0},{x1},{y1}) largeur={x1-x0+1} hauteur={y1-y0+1} px")
    print(f"            centre=({(x0+x1)/2:.1f},{(y0+y1)/2:.1f})  marge gauche={x0} px = {100*x0/W:.2f} % de l'ecran")
    print(f"            px dores comptes = {cnt}")
    # doublon : y a-t-il un second anneau ailleurs dans la bande haute (x 400..1080, y 130..420) ?
    bb2, cnt2 = bbox_dore(im, (400, 130, 1080, 420))
    print(f"   zone droite de la bande (x 400..1080, y 130..420) : {cnt2} px dores" + (f" bbox={bb2}" if bb2 else ""))
    # controle negatif : dock du bas
    bbn, cntn = bbox_dore(im, (0, H-130, 1080, H-60))
    print(f"   CONTROLE NEGATIF dock bas (y {H-130}..{H-60}) : {cntn} px dores" + (f" bbox={bbn}" if bbn else " -> 0, instrument non sature"))
