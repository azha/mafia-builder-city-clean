# Point 2 : le panneau « Acheter un local ».
# a) bbox du panneau (aplat sombre 16,16,20-ish), marges a l'ecran, chevauchement avec le dock.
# b) voile : y a-t-il un assombrissement du decor autour du panneau ? on compare le MEME pixel
#    de decor entre g0_district (sans panneau) et g2_acheter (avec panneau).
# c) recouvrement : le bouton « ACHETER UN LOCAL » du quartier depasse-t-il du panneau ?
# CONTROLE POSITIF : g0 et g2 doivent avoir un decor IDENTIQUE la ou aucun des deux n'est couvert
#    (le test re-rend le quartier) -> si l'ecart y est nul, la comparaison b) est valide.
# CONTROLE NEGATIF : au centre du panneau, g0 et g2 doivent differer enormement.
import os
from PIL import Image
D = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'captures')
def luma(p): return 0.2126*p[0]+0.7152*p[1]+0.0722*p[2]

for res in ('2400','1920'):
    g0=Image.open(os.path.join(D,f'g0_district_1080x{res}.png')).convert('RGB')
    g2=Image.open(os.path.join(D,f'g2_acheter_1080x{res}.png')).convert('RGB')
    W,H=g2.size; a,b=g0.load(),g2.load()
    print(f"\n======== {res} : g0 ouverte en {g0.size} ; g2 ouverte en {g2.size}")
    # bbox du panneau : lignes dont x 200..880 est tres sombre et uniforme
    lig=[]
    for y in range(200,H):
        row=[b[x,y] for x in range(200,880,4)]
        l=[luma(p) for p in row]
        if max(l)<30 and (max(l)-min(l))<6: lig.append(y)
    # etendue x sur une ligne sure
    ysafe=lig[len(lig)//2]
    xs=[x for x in range(W) if luma(b[x,ysafe])<30]
    print(f"  PANNEAU : lignes sombres uniformes de y={min(lig)} a y={max(lig)} ; a y={ysafe} x {min(xs)}..{max(xs)}")
    print(f"     largeur={max(xs)-min(xs)+1} px = {100*(max(xs)-min(xs)+1)/W:.1f} % ; marges g={min(xs)} d={W-1-max(xs)} px")
    # haut/bas reels du panneau par une colonne hors texte (x=60 : marge interne)
    col=[y for y in range(200,H) if luma(b[60,y])<30]
    seg=[];cur=[col[0]]
    for y in col[1:]:
        if y-cur[-1]<=2: cur.append(y)
        else: seg.append(cur); cur=[y]
    seg.append(cur)
    seg=max(seg,key=len)
    print(f"  PANNEAU a x=60 : y {seg[0]}..{seg[-1]}  hauteur={seg[-1]-seg[0]+1} px = {100*(seg[-1]-seg[0]+1)/H:.1f} % de l'ecran")
    print(f"     marge basse sous le panneau = {H-1-seg[-1]} px = {100*(H-1-seg[-1])/H:.1f} % de l'ecran")
    # CONTROLE POSITIF / voile : decor a gauche du panneau (x=10) et a droite (x=1070)
    for x in (6, 1073):
        for y in (int(H*0.45), int(H*0.60)):
            pa,pb=a[x,y],b[x,y]
            print(f"  decor @({x},{y}) : g0={pa}  g2={pb}  ecart luma={luma(pb)-luma(pa):+.1f}")
    # CONTROLE NEGATIF : centre du panneau
    yc=int(H*0.5)
    print(f"  CONTROLE NEGATIF centre @(540,{yc}) : g0={a[540,yc]} g2={b[540,yc]} ecart luma={luma(b[540,yc])-luma(a[540,yc]):+.1f}")
