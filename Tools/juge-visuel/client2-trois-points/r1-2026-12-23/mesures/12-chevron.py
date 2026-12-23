# Point 1 : (a) UN SEUL chevron « < » par ecran ; (b) la bande qui porte le retour.
# (a) gabarit : le glyphe clair a l'interieur de l'anneau (bbox mesuree ici), puis balayage de
#     TOUTE l'image par egalite exacte sur 24 pixels echantillonnes du gabarit.
#     CONTROLE POSITIF : le gabarit doit se retrouver lui-meme -> le compte vaut au moins 1.
#     CONTROLE NEGATIF : le meme gabarit cherche dans g2 ... il doit s'y trouver 1 fois aussi
#     (meme bandeau) ; cherche dans une image recadree sans le coin, 0 fois.
# (b) bande : mediane d'une fenetre 120x40 a droite de l'anneau (x 200..320), comparee au
#     decor immediatement SOUS la bande.
import os
from PIL import Image
D = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'captures')
ref = Image.open(os.path.join(D,'g1_famille_1080x2400.png')).convert('RGB')
print('gabarit pris dans g1_famille_1080x2400.png, ouverte en', ref.size)
pr = ref.load()
# bbox de l'encre claire a l'interieur de l'anneau
clair = lambda p: p[0]>150 and p[1]>145 and p[2]>130
xs=[];ys=[]
for y in range(150,220):
    for x in range(55,115):
        if clair(pr[x,y]): xs.append(x);ys.append(y)
bx=(min(xs),min(ys),max(xs),max(ys))
print(f"  chevron : bbox={bx}  {bx[2]-bx[0]+1}x{bx[3]-bx[1]+1} px ; hauteur = {100*(bx[3]-bx[1]+1)/2400:.2f} % de la hauteur d'ecran")
# gabarit : 24 points repartis
import random
random.seed(7)
pts=[]
for _ in range(400):
    x=random.randint(bx[0],bx[2]); y=random.randint(bx[1],bx[3])
    pts.append((x-bx[0],y-bx[1],pr[x,y]))
    if len(pts)>=40: break
TW,TH = bx[2]-bx[0]+1, bx[3]-bx[1]+1
def compte(im):
    px=im.load(); W,H=im.size; n=0; pos=[]
    for y in range(0,H-TH):
        for x in range(0,W-TW):
            ok=True
            for dx,dy,c in pts:
                if px[x+dx,y+dy]!=c: ok=False;break
            if ok: n+=1; pos.append((x,y))
    return n,pos
for nom in ['g1_famille_1080x2400.png','g1_famille_1080x1920.png','g0_district_1080x2400.png',
            'g0_district_1080x1920.png','g2_acheter_1080x2400.png','g3_fiche_labo_1080x2400.png',
            'g4_apres_cuire_1080x2400.png']:
    im=Image.open(os.path.join(D,nom)).convert('RGB')
    n,pos=compte(im)
    print(f"  {nom} ouverte en {im.size} : {n} occurrence(s) du gabarit, aux coins {pos[:5]}")
# controle negatif : image privee du coin
im=ref.crop((200,0,1080,2400))
n,pos=compte(im)
print(f"  CONTROLE NEGATIF g1 recadree sans le coin ({im.size}) : {n} occurrence(s)")
print("\n--- (b) la bande qui porte le retour ---")
import statistics
for nom in ['g0_district_1080x1920.png','g0_district_1080x2400.png','g1_famille_1080x1920.png',
            'g1_famille_1080x2400.png','g3_fiche_labo_1080x1920.png','g3_fiche_labo_1080x2400.png']:
    im=Image.open(os.path.join(D,nom)).convert('RGB'); px=im.load()
    def med(x0,x1,y0,y1):
        v=[px[x,y] for x in range(x0,x1) for y in range(y0,y1)]
        return tuple(int(statistics.median(c[i] for c in v)) for i in range(3))
    bande = med(200,320,160,210)
    sous  = med(200,320,250,290)
    print(f"  {nom} ouverte en {im.size} : bande a droite de l'anneau={bande} ; 40 px plus bas={sous}")
