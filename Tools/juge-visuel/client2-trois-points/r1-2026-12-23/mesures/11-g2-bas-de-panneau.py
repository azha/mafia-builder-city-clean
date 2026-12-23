# Point 2 : le bas du panneau (legende + CTA) n'est ni coupe ni hors cadre, et l'ecart
# derniere rangee -> legende est le MEME aux deux resolutions.
# CONTROLE POSITIF : le CTA doit mesurer la meme hauteur (px) aux deux resolutions.
# CONTROLE NEGATIF : la detection de « texte de legende » ne doit rien trouver dans la
#   gouttiere entre deux rangees de la grille.
import os
from PIL import Image
D = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'captures')
FOND=(13,13,22)
def est_fond(p,t=4): return all(abs(p[i]-FOND[i])<=t for i in range(3))
def lignes_texte(im,x0,x1,y0,y1,seuil=4):
    px=im.load(); out=[]
    for y in range(y0,y1):
        n=sum(1 for x in range(x0,x1) if not est_fond(px[x,y],10))
        if n>=seuil: out.append((y,n))
    return out
for nom, ylast, lab in [('g2_acheter_1080x2400.png',1838,'2400 (panneau entier)'),
                        ('g2_acheter_bas_1080x1920.png',1358,'1920 bas')]:
    im=Image.open(os.path.join(D,nom)).convert('RGB'); px=im.load(); W,H=im.size
    print(f"\n== {lab} : {nom} ouverte en {im.size}")
    # legende : entre la derniere rangee et le CTA
    yc0 = ylast+2
    lt = lignes_texte(im,60,1020,yc0,yc0+140)
    # grouper en lignes de texte
    groupes=[];cur=[lt[0][0]]
    for y,_ in lt[1:]:
        if y-cur[-1]<=3: cur.append(y)
        else: groupes.append(cur); cur=[y]
    groupes.append(cur)
    print(f"   derniere rangee de grille finit a y={ylast}")
    for g in groupes:
        print(f"   bande d'encre y {g[0]}..{g[-1]} (h={g[-1]-g[0]+1})")
    print(f"   ecart derniere rangee -> 1re ligne de legende = {groupes[0][0]-ylast} px")
    # CTA : aplat dore
    est_or=lambda p: p[0]>170 and p[1]>130 and p[2]<120
    ys=[y for y in range(yc0,H) if sum(1 for x in range(200,880,4) if est_or(px[x,y]))>150]
    if ys:
        xs=[x for x in range(W) if est_or(px[x,(min(ys)+max(ys))//2])]
        print(f"   CTA « Acheter un local » : y {min(ys)}..{max(ys)} (h={max(ys)-min(ys)+1}) , x {min(xs)}..{max(xs)} (l={max(xs)-min(xs)+1})")
        print(f"      bas du CTA a {H-1-max(ys)} px du bas de l'ecran ({100*(H-1-max(ys))/H:.1f} %)")
    # bas du panneau
    col=[y for y in range(min(ys),H) if est_fond(px[60,y],6)]
    print(f"   fond du panneau encore present jusqu'a y={max(col)} ; bas d'ecran={H-1}")
    # CONTROLE NEGATIF : gouttiere entre deux rangees
    yg = 1285 if '2400' in nom else 993
    print(f"   CONTROLE NEGATIF gouttiere y={yg} : {len(lignes_texte(im,60,1020,yg,yg+3))} ligne(s) d'encre")
