# -*- coding: utf-8 -*-
# RECTIFICATIFS r1 — reprend les grandeurs que les scripts 06/08/09/15 avaient faussees
# (fenetre de recherche trop large, colonne prise dans un coin arrondi, souligne compte
# dans le titre). Chaque bloc porte son controle.
import os, statistics
from PIL import Image
D = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'captures')
def op(n):
    im=Image.open(os.path.join(D,n)).convert('RGB'); print(f"[{n} ouverte en {im.size}]"); return im
def luma(p): return 0.2126*p[0]+0.7152*p[1]+0.0722*p[2]

print("="*78)
print("A. HAUT REEL DU PANNEAU « Acheter un local » (g2)")
print("   Methode : 1re ligne ou g0 (sans panneau) et g2 (avec) different sur x 200..880.")
print("   Le decor est pixel-identique partout ailleurs (08) : la 1re difference EST le panneau.")
print("   CONTROLE POSITIF : sous cette ligne, la difference doit persister sans interruption.")
print("   CONTROLE NEGATIF : au-dessus, 0 difference sur au moins 50 lignes.")
for res in ('2400','1920'):
    g0=op(f'g0_district_1080x{res}.png'); g2=op(f'g2_acheter_1080x{res}.png')
    a,b=g0.load(),g2.load(); H=g0.size[1]
    diff=[y for y in range(140,H) if sum(1 for x in range(200,880,2) if a[x,y]!=b[x,y])>50]
    haut=diff[0]
    cont=all((haut+k) in diff for k in range(0,200))
    au_dessus=[y for y in range(haut-60,haut) if sum(1 for x in range(200,880,2) if a[x,y]!=b[x,y])>50]
    # bas reel
    bas=diff[-1]
    print(f"  {res} : HAUT du panneau y={haut} ; BAS y={bas} ; hauteur={bas-haut+1} px = {100*(bas-haut+1)/H:.1f} % de l'ecran")
    print(f"     CONTROLE POSITIF 200 lignes continues sous le haut : {'OK' if cont else 'NON'}")
    print(f"     CONTROLE NEGATIF 60 lignes au-dessus : {len(au_dessus)} ligne(s) differente(s)")
    xs=[x for x in range(1080) if a[x,haut+80]!=b[x,haut+80]]
    print(f"     largeur a y={haut+80} : x {min(xs)}..{max(xs)} = {max(xs)-min(xs)+1} px = {100*(max(xs)-min(xs)+1)/1080:.1f} %")

print()
print("="*78)
print("B. BOUTON « ACHETER UN LOCAL » DU QUARTIER : bbox par LIGNES PLEINES d'aplat sombre")
print("   (l'ancienne bbox de 09 partait du bord de la fenetre de recherche : elle gonflait.)")
print("   Une ligne du bouton = au moins 300 px consecutifs de luma < 30 dans x 0..560.")
print("   CONTROLE POSITIF : largeur constante sur le corps du bouton.")
print("   CONTROLE NEGATIF : 0 ligne pleine 60 px au-dessus du bouton.")
for res in ('2400','1920'):
    g0=op(f'g0_district_1080x{res}.png'); g2=op(f'g2_acheter_1080x{res}.png')
    a,b=g0.load(),g2.load()
    def run_sombre(y):
        best=0;cur=0;deb=None;bd=None
        for x in range(0,600):
            if luma(a[x,y])<30:
                if cur==0: deb=x
                cur+=1
                if cur>best: best=cur; bd=deb
            else: cur=0
        return best,bd
    lignes=[(y,)+run_sombre(y) for y in range(200,460)]
    corps=[(y,n,d) for y,n,d in lignes if n>=300]
    y0,y1=corps[0][0],corps[-1][0]
    larg=statistics.median(n for y,n,d in corps); x0=statistics.median(d for y,n,d in corps)
    print(f"  {res} : BOUTON y {y0}..{y1} (h={y1-y0+1}) ; largeur mediane={int(larg)} px a partir de x={int(x0)}")
    neg=[y for y in range(y0-60,y0) if run_sombre(y)[0]>=300]
    print(f"     CONTROLE NEGATIF 60 lignes au-dessus : {len(neg)} ligne(s) pleine(s)")
    # part encore visible quand le panneau est ouvert
    n=t=0
    for y in range(y0,y1+1):
        for x in range(int(x0),int(x0+larg)):
            t+=1
            if a[x,y]==b[x,y]: n+=1
    print(f"     encore DECOUVERT avec le panneau ouvert : {n}/{t} = {100*n/t:.1f} %")
    vis=[y for y in range(y0,y1+1) if sum(1 for x in range(int(x0),int(x0+larg)) if a[x,y]==b[x,y])>0.5*larg]
    print(f"     lignes du bouton majoritairement visibles : {len(vis)} sur {y1-y0+1}" + (f" (y {min(vis)}..{max(vis)})" if vis else ""))

print()
print("="*78)
print("C. ETIQUETTE « La Lisiere » : est-elle COUPEE par le panneau ?")
print("   Encre de l'etiquette = px clairs (luma>120) sur x 10..400 dans la bande sous le bandeau.")
print("   CONTROLE POSITIF : dans g0 (sans panneau) la bande d'encre doit exister entiere.")
print("   CONTROLE NEGATIF : 30 px plus haut (dans le bandeau) -> pas de bande d'encre.")
for res in ('2400','1920'):
    g0=op(f'g0_district_1080x{res}.png'); g2=op(f'g2_acheter_1080x{res}.png')
    for nom,im in (('g0 (sans panneau)',g0),('g2 (panneau ouvert)',g2)):
        px=im.load()
        r=[(y,sum(1 for x in range(10,400) if luma(px[x,y])>120)) for y in range(200,300)]
        enc=[(y,n) for y,n in r if n>=8]
        if enc: print(f"  {res} {nom:22s} : encre y {enc[0][0]}..{enc[-1][0]} (h={enc[-1][0]-enc[0][0]+1} px, {sum(n for _,n in enc)} px)")
        else:   print(f"  {res} {nom:22s} : AUCUNE encre")
    px=g0.load()
    neg=[y for y in range(150,185) if sum(1 for x in range(10,400) if luma(px[x,y])>120)>=8]
    print(f"     CONTROLE NEGATIF bande du bandeau y 150..185 : {len(neg)} ligne(s) d'encre")

print()
print("="*78)
print("D. FICHE DU LABO (g3) : haut et bas pris AU CENTRE, pas dans un coin arrondi")
print("   Une ligne appartient a la fiche si >80 % de x 120..960 a une luma < 60.")
print("   CONTROLE POSITIF : les deux resolutions doivent rendre la MEME hauteur.")
print("   CONTROLE NEGATIF : 80 px au-dessus du haut trouve, 0 ligne de fiche.")
for res in ('2400','1920'):
    g3=op(f'g3_fiche_labo_1080x{res}.png'); px=g3.load(); H=g3.size[1]
    def est_fiche(y):
        v=[luma(px[x,y]) for x in range(120,960,4)]
        return sum(1 for u in v if u<60)/len(v) > 0.80
    ys=[y for y in range(H//2,H) if est_fiche(y)]
    # plus long segment continu
    seg=[];cur=[ys[0]]
    for y in ys[1:]:
        if y-cur[-1]<=2: cur.append(y)
        else: seg.append(cur); cur=[y]
    seg.append(cur); seg=max(seg,key=len)
    print(f"  {res} : FICHE y {seg[0]}..{seg[-1]}  hauteur={seg[-1]-seg[0]+1} px = {100*(seg[-1]-seg[0]+1)/H:.1f} % de l'ecran")
    neg=[y for y in range(seg[0]-80,seg[0]) if est_fiche(y)]
    print(f"     CONTROLE NEGATIF 80 lignes au-dessus : {len(neg)}")
    g4=op(f'g4_apres_cuire_1080x{res}.png'); p4=g4.load()
    pp=[y for y in range(H//2,H) if all(p4[x,y]==(22,22,28) for x in range(120,960,3))]
    print(f"     PUPITRE y {min(pp)}..{max(pp)} hauteur={max(pp)-min(pp)+1} px = {100*(max(pp)-min(pp)+1)/H:.1f} %")
    print(f"     >> bande orpheline au-dessus = {min(pp)-seg[0]} px ; debord sous la fiche = {max(pp)-seg[-1]:+d} px ; ecart de hauteur = {(max(pp)-min(pp)+1)-(seg[-1]-seg[0]+1):+d} px")

print()
print("="*78)
print("E. TITRES : hauteur de CAPITALE seule (le souligne de la fiche est exclu)")
print("   CONTROLE POSITIF : la ligne vide qui separe les lettres du souligne doit etre trouvee.")
print("   CONTROLE NEGATIF : hauteur mesuree identique aux deux resolutions.")
for res,dy in (('2400',0),('1920',-480)):
    g3=op(f'g3_fiche_labo_1080x{res}.png'); g4=op(f'g4_apres_cuire_1080x{res}.png')
    p3=g3.load(); p4=g4.load()
    est_or=lambda p: p[0]>110 and p[1]>80 and (p[0]-p[2])>55
    r=[(y,sum(1 for x in range(320,780) if est_or(p3[x,y]))) for y in range(1690+dy,1760+dy)]
    pleines=[y for y,n in r if n>400]      # le souligne : presque toute la largeur
    lettres=[y for y,n in r if 3<=n<=400]
    vides=[y for y,n in r if n<3 and lettres[0]<y<pleines[-1]]
    print(f"  {res} g3 « SOUDURE VARNE » : lettres y {lettres[0]}..{lettres[-1]} = {lettres[-1]-lettres[0]+1} px")
    print(f"       souligne y {pleines[0]}..{pleines[-1]} ({len(pleines)} px) ; ligne(s) vide(s) entre les deux : {vides} -> CONTROLE POSITIF {'OK' if vides else 'NON'}")
    est_clair=lambda p: luma(p)>120
    # g4 : titre blanc, hauteur de la capitale « S » (1re colonne d'encre, 30 px de large)
    rr=[(y,sum(1 for x in range(300,800) if est_clair(p4[x,y]))) for y in range(1715+dy,1760+dy)]
    e=[y for y,n in rr if n>=3]
    xs=[x for x in range(300,800) if any(est_clair(p4[x,y]) for y in range(e[0],e[-1]+1))]
    xa=min(xs)
    cap=[y for y in range(e[0],e[-1]+1) if any(est_clair(p4[x,y]) for x in range(xa,xa+26))]
    print(f"  {res} g4 titre du pupitre : encre totale y {e[0]}..{e[-1]} ({e[-1]-e[0]+1} px, virgule comprise)")
    print(f"       capitale « S » (x {xa}..{xa+25}) : y {cap[0]}..{cap[-1]} = {cap[-1]-cap[0]+1} px")
    # reste visible du titre de la fiche dans g4
    est_or_voile=lambda p: p[0]>40 and (p[0]-p[2])>15
    rv=[y for y in range(1690+dy,1715+dy) if sum(1 for x in range(320,780) if est_or_voile(p4[x,y]))>=3]
    print(f"       titre de la FICHE encore visible dans g4 : y {rv[0]}..{rv[-1]} = {rv[-1]-rv[0]+1} px, soit {100*(rv[-1]-rv[0]+1)/(lettres[-1]-lettres[0]+1):.0f} % des lettres")
