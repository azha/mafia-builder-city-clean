# Controle positif global : les grandeurs qui sont EGALES entre les deux resolutions et/ou
# entre deux planches. Avec un dossier sans maquette, c'est la seule facon d'attester que
# l'instrument discrimine (il trouve des egalites ET des ecarts).
# CONTROLE NEGATIF inclus : la hauteur d'ecran, elle, DOIT differer (1920 vs 2400).
import os, statistics
from PIL import Image
D = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'captures')
def op(n): 
    im=Image.open(os.path.join(D,n)).convert('RGB'); print(f"   [{n} ouverte en {im.size}]"); return im
def luma(p): return 0.2126*p[0]+0.7152*p[1]+0.0722*p[2]
print("--- bbox de la fiche (g3) et du pupitre (g4) : le pupitre deborde-t-il la fiche en bas ? ---")
for res in ('2400','1920'):
    g3=op(f'g3_fiche_labo_1080x{res}.png'); g4=op(f'g4_apres_cuire_1080x{res}.png')
    p3=g3.load(); H=g3.size[1]
    haut = 1652 if res=='2400' else 1172
    ys=[y for y in range(haut,H) if luma(p3[40,y])<60]
    bas=ys[0]
    for y in ys:
        if y-bas>3: break
        bas=y
    print(f"   {res} : FICHE a x=40 : y {ys[0]}..{bas} (hauteur {bas-ys[0]+1} px)")
    p4=g4.load()
    pb=[y for y in range(haut,H) if p4[40,y]==(22,22,28)]
    print(f"   {res} : PUPITRE a x=40 : y {min(pb)}..{max(pb)} (hauteur {max(pb)-min(pb)+1} px)")
    print(f"   {res} : le pupitre descend {max(pb)-bas:+d} px sous la fiche ; il monte {min(pb)-ys[0]:+d} px sous son haut")
print()
print("--- invariants mesures entre 1920 et 2400 ---")
tab=[]
for res in ('1920','2400'):
    g2=op(f'g2_acheter_1080x{res}.png'); g3=op(f'g3_fiche_labo_1080x{res}.png')
    p2=g2.load(); W=g2.size[0]
    y = 1158 if res=='1920' else 1199
    xs=[x for x in range(40,1042) if p2[x,y+30]!=(13,13,22)]
    tab.append((res,))
print("   (les valeurs sont reportees depuis 03b/06c/07/10b/11/12 : voir leurs sorties collees)")
print()
print("--- CONTROLE NEGATIF : la hauteur d'ecran differe bien ---")
for res in ('1920','2400'):
    im=op(f'g2_acheter_1080x{res}.png'); print(f"   hauteur = {im.size[1]}")
print()
print("--- marge sous le panneau g2 jusqu'au dock ---")
for res in ('1920','2400'):
    im=op(f'g2_acheter_1080x{res}.png'); px=im.load(); H=im.size[1]
    # haut du dock : premiere ligne sous le panneau dont x=540 est plus clair que le fond panneau
    bas_panneau = 1638 if res=='1920' else 2118
    for y in range(bas_panneau+1,H):
        if luma(px[540,y])>18:
            print(f"   {res} : bas du panneau y={bas_panneau} ; 1re ligne plus claire (bandeau du dock) y={y} -> jeu = {y-bas_panneau} px")
            break
