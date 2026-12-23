# Point 3 : les cibles du doigt et la taille des textes.
# a) fiche g3 : bbox du panneau, bbox des deux cases « Cuire » / « BLANCHIR », hauteur de
#    capitale de leurs libelles.
# b) pupitre g4 : bbox de la barre « Allumer le feu », hauteur de capitale de son libelle.
# c) temoin interne : la case « Cuire » est la cible de doigt dont on SAIT qu'elle est la bonne
#    taille (c'est elle qu'on vient de toucher) -> toute cible plus petite est mesuree CONTRE elle.
# CONTROLE POSITIF : les deux resolutions doivent rendre les MEMES tailles en px (meme largeur
#    1080, meme echelle) -> un ecart entre 1920 et 2400 serait un defaut de l'instrument.
# CONTROLE NEGATIF : la hauteur de capitale du titre dore de la fiche (34 px, deja mesuree en 05)
#    doit ressortir nettement plus grande que celle de la barre du pupitre.
import os
from PIL import Image
D = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'captures')

def ink_rows(im, x0,x1,y0,y1, test, seuil=3):
    px=im.load(); out=[]
    for y in range(y0,y1):
        n=sum(1 for x in range(x0,x1) if test(px[x,y]))
        if n>=seuil: out.append((y,n))
    return out
def ink_cols(im, x0,x1,y0,y1, test, seuil=1):
    px=im.load(); out=[]
    for x in range(x0,x1):
        n=sum(1 for y in range(y0,y1) if test(px[x,y]))
        if n>=seuil: out.append(x)
    return out

for res, dy in [('2400',0), ('1920',-480)]:
    g3=Image.open(os.path.join(D,f'g3_fiche_labo_1080x{res}.png')).convert('RGB')
    g4=Image.open(os.path.join(D,f'g4_apres_cuire_1080x{res}.png')).convert('RGB')
    W,H=g3.size
    print(f"\n======== {res} — g3 ouverte en {g3.size} ; g4 ouverte en {g4.size}")
    p3=g3.load()
    # --- fiche : bbox du panneau. Le panneau est sombre bleute ; le decor au-dessus/cote est clair.
    # on prend la ligne y = haut+60 et on cherche l'etendue des px dont la luma < 60
    yb = 1652+60+dy
    xs=[x for x in range(0,W) if (0.2126*p3[x,yb][0]+0.7152*p3[x,yb][1]+0.0722*p3[x,yb][2])<60]
    print(f"  FICHE a y={yb} : x {min(xs)}..{max(xs)}  largeur={max(xs)-min(xs)+1} px = {100*(max(xs)-min(xs)+1)/W:.1f} %")
    ys=[y for y in range(1652+dy, H) if (0.2126*p3[540,y][0]+0.7152*p3[540,y][1]+0.0722*p3[540,y][2])<60]
    # bas du panneau = derniere ligne continue
    bas=ys[0]
    for y in ys:
        if y-bas>3: break
        bas=y
    print(f"  FICHE a x=540 : y {1652+dy}..{bas}  hauteur={bas-1652-dy+1} px = {100*(bas-1652-dy+1)/H:.1f} % de l'ecran")
    # --- case CUIRE : aplat dore clair
    est_or = lambda p: p[0]>170 and p[1]>130 and p[2]<120 and (p[0]-p[2])>70
    ybouton = (1930+dy, 2110+dy)
    rows = ink_rows(g3, 0, W, ybouton[0], ybouton[1], est_or, 20)
    cols = ink_cols(g3, 0, W, rows[0][0], rows[-1][0], est_or, 5)
    print(f"  CASE « Cuire » (aplat dore) : x {min(cols)}..{max(cols)} ({max(cols)-min(cols)+1} px) , y {rows[0][0]}..{rows[-1][0]} ({rows[-1][0]-rows[0][0]+1} px)")
    print(f"     = {100*(max(cols)-min(cols)+1)/W:.1f} % de large x {100*(rows[-1][0]-rows[0][0]+1)/H:.2f} % de haut")
    # libelle « Cuire » : encre SOMBRE sur l'aplat dore
    xb0,xb1,yb0,yb1 = min(cols)+20, max(cols)-20, rows[0][0]+10, rows[-1][0]-10
    est_sombre = lambda p: (0.2126*p[0]+0.7152*p[1]+0.0722*p[2]) < 90
    r = ink_rows(g3, xb0,xb1, yb0,yb1, est_sombre, 3)
    print(f"  libelle « Cuire » : encre y {r[0][0]}..{r[-1][0]} -> hauteur d'encre = {r[-1][0]-r[0][0]+1} px")
    # --- barre « Allumer le feu » dans g4 : libelle dore clair sur bande (42,46,56)
    p4=g4.load()
    ybar=(2060+dy,2110+dy)
    est_bande = lambda p: p==(42,46,56)
    lr=[y for y in range(1708+dy,2131+dy) if sum(1 for x in range(120,960,3) if est_bande(p4[x,y]))>250]
    if lr:
        print(f"  BARRE « Allumer le feu » (aplat 42,46,56) : y {min(lr)}..{max(lr)}  hauteur={max(lr)-min(lr)+1} px = {100*(max(lr)-min(lr)+1)/H:.2f} % de l'ecran")
        xs2=[x for x in range(0,W) if est_bande(p4[x,(min(lr)+max(lr))//2])]
        print(f"     x {min(xs2)}..{max(xs2)}  largeur={max(xs2)-min(xs2)+1} px = {100*(max(xs2)-min(xs2)+1)/W:.1f} %")
        est_lib = lambda p: p[0]>110 and (p[0]-p[2])>40
        r2=ink_rows(g4, 300,780, min(lr),max(lr)+1, est_lib, 3)
        if r2:
            print(f"  libelle « Allumer le feu » : encre y {r2[0][0]}..{r2[-1][0]} -> hauteur d'encre = {r2[-1][0]-r2[0][0]+1} px")
    else:
        print("  BARRE non trouvee par l'aplat (42,46,56)")
