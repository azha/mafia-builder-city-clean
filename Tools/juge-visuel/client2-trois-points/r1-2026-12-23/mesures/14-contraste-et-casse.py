# (A) Lisibilite du retour : contraste de l'ANNEAU dore contre ce qui l'entoure, aux deux
#     resolutions, sur le quartier (g0) et sur la Famille (g1).
#     Contraste WCAG = (L1+0.05)/(L2+0.05) avec L luminance relative sRGB.
#     CONTROLE POSITIF : sur g1 (fond UI noir aux deux resolutions) le contraste doit etre
#       identique a 1920 et a 2400.
#     CONTROLE NEGATIF : le meme calcul anneau-contre-lui-meme doit rendre 1,00.
# (B) Casse des deux cases de la fiche : hauteur d'encre et presence de minuscules
#     (une minuscule descend plus bas / monte moins haut qu'une capitale).
import os, statistics
from PIL import Image
D = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'captures')
def lin(c):
    c/=255.0
    return c/12.92 if c<=0.04045 else ((c+0.055)/1.055)**2.4
def L(p): return 0.2126*lin(p[0])+0.7152*lin(p[1])+0.0722*lin(p[2])
def contraste(a,b):
    la,lb=L(a),L(b)
    return (max(la,lb)+0.05)/(min(la,lb)+0.05)
def med(px,x0,x1,y0,y1):
    v=[px[x,y] for x in range(x0,x1) for y in range(y0,y1)]
    return tuple(int(statistics.median(c[i] for c in v)) for i in range(3))
print("(A) contraste de l'anneau du retour")
for nom in ['g0_district_1080x1920.png','g0_district_1080x2400.png',
            'g1_famille_1080x1920.png','g1_famille_1080x2400.png',
            'g3_fiche_labo_1080x1920.png','g3_fiche_labo_1080x2400.png']:
    im=Image.open(os.path.join(D,nom)).convert('RGB'); px=im.load()
    # l'anneau : couronne doree ; on prend la mediane d'un arc a gauche de l'anneau (x 44..50, y 180..190)
    anneau = med(px,45,51,178,192)
    # le fond juste a cote de l'anneau, a >=6 px du bord : x 135..175
    fond   = med(px,135,175,170,200)
    # l'interieur de l'anneau (le disque), temoin du chevron
    inter  = med(px,96,110,180,192)
    chevron= (234,224,200)
    print(f"  {nom} ouverte en {im.size}")
    print(f"     anneau={anneau} fond voisin={fond} -> contraste anneau/fond = {contraste(anneau,fond):.2f}")
    print(f"     disque interieur={inter} -> contraste chevron/disque = {contraste(chevron,inter):.2f}")
    print(f"     CONTROLE NEGATIF anneau/anneau = {contraste(anneau,anneau):.2f}")
print()
print("(B) casse des deux cases de la fiche")
for res,dy in [('2400',0),('1920',-480)]:
    im=Image.open(os.path.join(D,f'g3_fiche_labo_1080x{res}.png')).convert('RGB'); px=im.load()
    print(f"  g3_fiche_labo_1080x{res}.png ouverte en {im.size}")
    # « Cuire » : encre SOMBRE sur aplat dore, boite x 80..367 y 1970..2073 (+dy)
    srt=lambda p:(0.2126*p[0]+0.7152*p[1]+0.0722*p[2])
    def bande(x0,x1,y0,y1,test):
        ys=[y for y in range(y0,y1) if sum(1 for x in range(x0,x1) if test(px[x,y]))>=3]
        return (min(ys),max(ys),max(ys)-min(ys)+1) if ys else None
    c=bande(100,350,1980+dy,2065+dy, lambda p: srt(p)<90)
    b=bande(420,680,1980+dy,2065+dy, lambda p: srt(p)>110)
    print(f"     « Cuire »    : encre y {c[0]}..{c[1]}  hauteur={c[2]} px")
    print(f"     « BLANCHIR » : encre y {b[0]}..{b[1]}  hauteur={b[2]} px")
    # hauteur de capitale : la 1re lettre de chaque libelle (C et B) = colonne la plus a gauche
    def capit(x0,x1,y0,y1,test,larg=40):
        xs=[x for x in range(x0,x1) if any(test(px[x,y]) for y in range(y0,y1))]
        xa=min(xs)
        ys=[y for y in range(y0,y1) if any(test(px[x,y]) for x in range(xa,xa+larg))]
        return (min(ys),max(ys),max(ys)-min(ys)+1)
    cc=capit(100,350,1980+dy,2065+dy, lambda p: srt(p)<90)
    bb=capit(420,680,1980+dy,2065+dy, lambda p: srt(p)>110)
    print(f"     capitale « C » : y {cc[0]}..{cc[1]} hauteur={cc[2]} px ; capitale « B » : y {bb[0]}..{bb[1]} hauteur={bb[2]} px")
    print(f"     => ecart de hauteur d'encre entre les deux libelles = {c[2]-b[2]:+d} px (casse mixte vs capitales)")
