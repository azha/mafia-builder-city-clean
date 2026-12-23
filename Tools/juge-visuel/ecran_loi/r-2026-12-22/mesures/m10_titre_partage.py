# m10 — la couleur creme du titre est-elle propre a ㉛ ou portee par l'entete partage ?
# Controle positif : le libelle de rubrique #7e8b98 doit etre identique sur les trois ecrans.
# Controle negatif : les titres sont des mots differents => leur LARGEUR doit differer.
import sys; sys.path.insert(0,"/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel/ecran_loi/r-2026-12-22/mesures")
from outils import *
P="/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel/planches-client2-2026-12-22/"
def hx(c): return "#%02x%02x%02x"%c
def encre(im,box,part=50):
    px=list(im.crop(box).getdata()); px.sort(key=lambda q:-lum(q)); k=max(1,len(px)//part)
    return tuple(sorted(q[c] for q in px[:k])[k//2] for c in range(3))
for f in ("E05_Loi_1080x2400.png","E01_Journal_1080x2400.png","E07_Boutique_1080x2400.png","E04_Distribution_1080x2400.png"):
    im=ouvrir(P+f)
    b=bbox_encre(im,40,545,760,600,med(im,700,520,900,545),24)
    c=encre(im,(b[0],b[1],b[2]+1,b[3]+1)) if b else None
    print(f"    titre : {hx(c) if c else '—'}   bbox x {b[0]}..{b[2]} y {b[1]}..{b[3]} (l={b[2]-b[0]+1}, h={b[3]-b[1]+1})" if b else "    titre : non trouve")
R=ouvrir(REF68)
print("  REFERENCE cadre 68, titre :", hx(encre(R,(50,478,600,515))))
