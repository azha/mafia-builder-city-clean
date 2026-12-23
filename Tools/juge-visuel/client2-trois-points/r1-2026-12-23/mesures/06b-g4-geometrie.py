# Point 3b, geometrie SERREE : fenetres restreintes au bas d'ecran (les memes teintes existent
# dans le bandeau du haut : c'est ce qui avait fausse 06).
# CONTROLE POSITIF : le bord dore de la fiche doit etre a la MEME ligne en g3 et g4.
# CONTROLE NEGATIF : l'aplat du pupitre (22,22,28) ne doit pas exister dans la MEME fenetre de g3.
import os
from PIL import Image
D = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'captures')
def bbox(im,c,tol,box):
    px=im.load(); x0,y0,x1,y1=box; xs=[];ys=[];n=0
    for y in range(y0,y1):
        for x in range(x0,x1):
            p=px[x,y]
            if abs(p[0]-c[0])<=tol and abs(p[1]-c[1])<=tol and abs(p[2]-c[2])<=tol:
                xs.append(x);ys.append(y);n+=1
    return ((min(xs),min(ys),max(xs),max(ys)),n) if xs else (None,0)

for res, ybas in [('2400',1600),('1920',1120)]:
    g3=Image.open(os.path.join(D,f'g3_fiche_labo_1080x{res}.png')).convert('RGB')
    g4=Image.open(os.path.join(D,f'g4_apres_cuire_1080x{res}.png')).convert('RGB')
    H=g4.size[1]; W=g4.size[0]
    print(f"\n==== {res} : g3 ouverte en {g3.size} ; g4 ouverte en {g4.size} ; fenetre y {ybas}..{H}")
    bp,np_=bbox(g4,(22,22,28),1,(0,ybas,W,H))
    print(f"  PUPITRE aplat(22,22,28) : bbox={bp}  {bp[2]-bp[0]+1}x{bp[3]-bp[1]+1} px  ({100*(bp[2]-bp[0]+1)/W:.1f} % de large)  {np_} px")
    bn,nn=bbox(g3,(22,22,28),1,(0,ybas,W,H))
    print(f"  CONTROLE NEGATIF meme aplat dans g3, meme fenetre : {nn} px" + (" -> 0" if nn==0 else f" bbox={bn}"))
    b3,n3=bbox(g3,(176,141,61),6,(0,ybas,W,ybas+120))
    b4,n4=bbox(g4,(74,59,26),4,(0,ybas,W,ybas+120))
    print(f"  FICHE bord dore g3 : bbox={b3} ({n3} px)")
    print(f"  FICHE meme bord voile g4 : bbox={b4} ({n4} px)")
    print(f"  CONTROLE POSITIF ligne du bord : g3 y={b3[1]}  g4 y={b4[1]}  ecart={abs(b3[1]-b4[1])} px")
    # bbox bas de la fiche en g3
    b3b,_=bbox(g3,(176,141,61),6,(0,ybas,W,H))
    print(f"  FICHE (g3) etendue x du bord dore : {b3[0]}..{b3[2]}  largeur={b3[2]-b3[0]+1} px = {100*(b3[2]-b3[0]+1)/W:.1f} % de l'ecran")
    print(f"  >> BANDE ORPHELINE (haut du pupitre - haut de la fiche) = {bp[1]-b4[1]} px = {100*(bp[1]-b4[1])/H:.2f} % de la hauteur")
    print(f"  >> PUPITRE deborde-t-il la fiche ? pupitre x {bp[0]}..{bp[2]} vs fiche x {b3[0]}..{b3[2]}  (gauche {bp[0]-b3[0]:+d} px, droite {bp[2]-b3[2]:+d} px)")
