# -*- coding: utf-8 -*-
# RECTIFICATIFS (2e passe) : les blocs B, C et D de 20-rectifs.py avaient encore un biais.
#  B : a 2400 la bande sombre sous le bandeau se confond avec le bouton -> on fixe la bbox
#      du bouton sur la capture 1920 (pas de bande) et on la REUTILISE a 2400.
#  C : « luma > 120 » attrape le decor clair a 1920 -> on teste la CREME du libelle.
#  D : la fiche n'est pas detectee par « >80 % sombre » -> on imprime le profil et on
#      prend la frontiere avec le decor.
import os, statistics
from PIL import Image
D = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'captures')
def op(n):
    im=Image.open(os.path.join(D,n)).convert('RGB'); print(f"[{n} ouverte en {im.size}]"); return im
def luma(p): return 0.2126*p[0]+0.7152*p[1]+0.0722*p[2]

print("="*78)
print("B'. BOUTON « ACHETER UN LOCAL » : bbox etablie sur 1920 (aucune bande sombre derriere),")
print("    puis la MEME bbox appliquee a 2400. CONTROLE POSITIF : a 2400 le bouton doit se")
print("    retrouver au meme y (la rangee du retour est a la meme place sur les 12 captures).")
g0b=op('g0_district_1080x1920.png'); p=g0b.load()
def run_sombre(px,y):
    best=0;cur=0;deb=None;bd=None
    for x in range(0,600):
        if luma(px[x,y])<30:
            if cur==0: deb=x
            cur+=1
            if cur>best: best=cur;bd=deb
        else: cur=0
    return best,bd
corps=[(y,)+run_sombre(p,y) for y in range(200,460)]
corps=[(y,n,d) for y,n,d in corps if n>=300]
BY0,BY1=corps[0][0],corps[-1][0]
BX0=int(statistics.median(d for y,n,d in corps)); BW=int(statistics.median(n for y,n,d in corps))
print(f"  bbox du bouton (1920) : x {BX0}..{BX0+BW-1} ({BW} px) , y {BY0}..{BY1} ({BY1-BY0+1} px)")
print(f"     = {100*BW/1080:.1f} % de la largeur d'ecran")
g0c=op('g0_district_1080x2400.png'); p2=g0c.load()
ok=sum(1 for y in (BY0+5,BY0+50,BY1-5) if run_sombre(p2,y)[0]>=300)
print(f"  CONTROLE POSITIF a 2400, 3 lignes temoins de la meme bbox sont sombres : {ok}/3")
for res,HAUTPAN in (('2400',306),('1920',265)):
    g0=op(f'g0_district_1080x{res}.png'); g2=op(f'g2_acheter_1080x{res}.png')
    a,b=g0.load(),g2.load()
    n=t=0
    for y in range(BY0,BY1+1):
        for x in range(BX0,BX0+BW):
            t+=1
            if a[x,y]==b[x,y]: n+=1
    rows=[y for y in range(BY0,BY1+1) if sum(1 for x in range(BX0,BX0+BW) if a[x,y]==b[x,y])>0.5*BW]
    print(f"  {res} : haut du panneau y={HAUTPAN} ; bouton y {BY0}..{BY1}")
    print(f"     surface du bouton encore DECOUVERTE = {n}/{t} = {100*n/t:.1f} %")
    print(f"     rangees du bouton majoritairement visibles = {len(rows)} sur {BY1-BY0+1}"+(f" (y {min(rows)}..{max(rows)})" if rows else ""))

print()
print("="*78)
print("C'. « La Lisiere » : encre CREME seule (r>195, g>185, b>160, 15 < r-b < 60).")
print("    CONTROLE POSITIF : le meme test doit trouver l'encre de « ACHETER UN LOCAL » juste")
print("    dessous dans g0. CONTROLE NEGATIF : 0 px creme dans une fenetre de ciel (x 700..1000).")
creme=lambda p: p[0]>195 and p[1]>185 and p[2]>160 and 15<(p[0]-p[2])<60
for res,HAUTPAN in (('2400',306),('1920',265)):
    g0=op(f'g0_district_1080x{res}.png'); g2=op(f'g2_acheter_1080x{res}.png')
    for nom,im in (('g0 sans panneau',g0),('g2 panneau ouvert',g2)):
        px=im.load()
        r=[(y,sum(1 for x in range(8,420) if creme(px[x,y]))) for y in range(190,300)]
        e=[(y,n) for y,n in r if n>=5]
        print(f"  {res} {nom:20s} : encre creme y {e[0][0]}..{e[-1][0]} (h={e[-1][0]-e[0][0]+1}, {sum(n for _,n in e)} px)" if e else f"  {res} {nom:20s} : aucune")
    px=g0.load()
    pos=sum(1 for y in range(300,380) for x in range(40,500) if creme(px[x,y]))
    neg=sum(1 for y in range(190,300) for x in range(700,1000) if creme(px[x,y]))
    print(f"     CONTROLE POSITIF encre de « ACHETER UN LOCAL » = {pos} px creme ; CONTROLE NEGATIF ciel = {neg} px")

print()
print("="*78)
print("D'. FICHE DU LABO : frontiere avec le decor, prise sur la colonne x=120 (dans le panneau,")
print("    hors de tout contenu) ET verifiee a x=960. CONTROLE POSITIF : meme hauteur aux deux")
print("    resolutions. CONTROLE NEGATIF : 40 px au-dessus, la colonne est claire (decor).")
for res in ('2400','1920'):
    g3=op(f'g3_fiche_labo_1080x{res}.png'); g4=op(f'g4_apres_cuire_1080x{res}.png')
    px=g3.load(); H=g3.size[1]
    for X in (120,960):
        ys=[y for y in range(H//2,H) if luma(px[X,y])<50]
        seg=[];cur=[ys[0]]
        for y in ys[1:]:
            if y-cur[-1]<=2: cur.append(y)
            else: seg.append(cur);cur=[y]
        seg.append(cur); s=max(seg,key=len)
        print(f"  {res} FICHE a x={X} : y {s[0]}..{s[-1]} hauteur={s[-1]-s[0]+1} px = {100*(s[-1]-s[0]+1)/H:.1f} %")
        if X==120:
            F0,F1=s[0],s[-1]
            neg=[y for y in range(s[0]-40,s[0]) if luma(px[X,y])<50]
            print(f"     CONTROLE NEGATIF 40 lignes au-dessus : {len(neg)} sombre(s)")
    p4=g4.load()
    pp=[y for y in range(H//2,H) if all(p4[x,y]==(22,22,28) for x in range(120,960,3))]
    print(f"  {res} PUPITRE : y {min(pp)}..{max(pp)} hauteur={max(pp)-min(pp)+1} px = {100*(max(pp)-min(pp)+1)/H:.1f} %")
    print(f"  {res} >> orpheline au-dessus (a x=120) = {min(pp)-F0} px ; debord sous la fiche = {max(pp)-F1:+d} px ; ecart de hauteur = {(max(pp)-min(pp)+1)-(F1-F0+1):+d} px")
    # au centre du panneau, le haut de la fiche est le liseré doré mesuré en 06b
    HC = 1652 if res=='2400' else 1172
    print(f"  {res} >> orpheline au CENTRE (liseré doré y={HC}) = {min(pp)-HC} px = {100*(min(pp)-HC)/H:.2f} % de la hauteur")
