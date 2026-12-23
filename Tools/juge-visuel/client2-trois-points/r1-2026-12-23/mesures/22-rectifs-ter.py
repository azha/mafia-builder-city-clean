# -*- coding: utf-8 -*-
# RECTIFICATIFS (3e passe) : bbox de la fiche par COMPTE de pixels sombres sur toute sa
# largeur (une colonne isolee tombe toujours sur du contenu) ; puis les grandeurs que le
# rapport affirmait sans les avoir comptees.
import os, statistics
from PIL import Image
D = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'captures')
def op(n):
    im=Image.open(os.path.join(D,n)).convert('RGB'); print(f"[{n} ouverte en {im.size}]"); return im
def luma(p): return 0.2126*p[0]+0.7152*p[1]+0.0722*p[2]

print("="*78)
print("F. FICHE DU LABO : bande de lignes dont >=85 % de x 40..1040 est sombre (luma<60).")
print("   CONTROLE POSITIF : meme hauteur aux deux resolutions.")
print("   CONTROLE NEGATIF : la meme mesure dans g0 (pas de fiche) doit rendre 0 ligne.")
for res in ('2400','1920'):
    g3=op(f'g3_fiche_labo_1080x{res}.png'); g4=op(f'g4_apres_cuire_1080x{res}.png'); g0=op(f'g0_district_1080x{res}.png')
    H=g3.size[1]
    def bande(im):
        px=im.load(); out=[]
        for y in range(H//2,H):
            v=[luma(px[x,y]) for x in range(40,1040,5)]
            if sum(1 for u in v if u<60)/len(v) >= 0.85: out.append(y)
        if not out: return None
        seg=[];cur=[out[0]]
        for y in out[1:]:
            if y-cur[-1]<=4: cur.append(y)
            else: seg.append(cur);cur=[y]
        seg.append(cur); return max(seg,key=len)
    s=bande(g3); s0=bande(g0)
    print(f"  {res} FICHE : y {s[0]}..{s[-1]}  hauteur={s[-1]-s[0]+1} px = {100*(s[-1]-s[0]+1)/H:.1f} % de l'ecran")
    print(f"     CONTROLE NEGATIF meme mesure dans g0 : {'0 ligne' if s0 is None else f'{len(s0)} lignes y {s0[0]}..{s0[-1]}'}")
    p4=g4.load()
    pp=[y for y in range(H//2,H) if all(p4[x,y]==(22,22,28) for x in range(120,960,3))]
    print(f"     PUPITRE : y {min(pp)}..{max(pp)} hauteur={max(pp)-min(pp)+1} px = {100*(max(pp)-min(pp)+1)/H:.1f} %")
    print(f"     >> le pupitre descend {max(pp)-s[-1]:+d} px sous la fiche ; il est {(max(pp)-min(pp)+1)-(s[-1]-s[0]+1):+d} px plus haut/court qu'elle")

print()
print("="*78)
print("G. GRANDEURS AFFIRMEES SANS COMPTE — on les compte.")
g2=op('g2_acheter_1080x2400.png'); px=g2.load()
# G1 : part de la grille dans le panneau
HAUT,BAS = 306,2118
grille = 1838-1199+1
print(f"  G1 grille « Terrain vague » : y 1199..1838 = {grille} px ; panneau y {HAUT}..{BAS} = {BAS-HAUT+1} px")
print(f"      -> la grille occupe {100*grille/(BAS-HAUT+1):.1f} % de la hauteur du panneau (et non « plus de la moitie »)")
# G2 : nombre de rangees de types (lignes larges au-dessus de la grille)
FOND=(13,13,22)
estf=lambda p,t=4: all(abs(p[i]-FOND[i])<=t for i in range(3))
rows=[];dans=False;deb=None
for y in range(400,1180):
    ok = not estf(px[540,y])
    if ok and not dans: deb=y;dans=True
    elif not ok and dans:
        if y-deb>30: rows.append((deb,y-1))
        dans=False
print(f"  G2 rangees de types au-dessus de la grille : {len(rows)} -> {[f'{a}..{b}' for a,b in rows]}")
# G3 : rayon d'arrondi d'une case de la grille (largeur a +1,+2,+4,+8 px du haut)
y0=1293
larg=[]
for dy in (1,2,3,5,8,12,20,30):
    xs=[x for x in range(60,260) if not estf(px[x,y0+dy])]
    larg.append((dy,min(xs),max(xs),max(xs)-min(xs)+1))
print(f"  G3 case (y0={y0}) largeur selon la profondeur : {[(d,w) for d,_,_,w in larg]}")
pleine=max(w for _,_,_,w in larg)
ray=[d for d,_,_,w in larg if w>=pleine-1]
print(f"      -> largeur pleine {pleine} px atteinte a +{min(ray)} px : rayon d'arrondi mesure ~{min(ray)} px")
# G4 : glissiere de l'ascenseur a 1920
g1920=op('g2_acheter_1080x1920.png'); gbas=op('g2_acheter_bas_1080x1920.png')
pa,pb=g1920.load(),gbas.load()
def pouce(p,H):
    best=(0,None,None);deb=None;run=0
    for y in range(250,H-200):
        c=p[999,y]
        if c[0]>80 and c[1]>70:
            if deb is None: deb=y
            run=y-deb+1
            if run>best[0]: best=(run,deb,y)
        else: deb=None;run=0
    return best
A=pouce(pa,1920); B=pouce(pb,1920)
print(f"  G4 pouce haut : {A[0]} px, y {A[1]}..{A[2]} ; pouce bas : {B[0]} px, y {B[1]}..{B[2]}")
print(f"      glissiere = y {A[1]}..{B[2]} = {B[2]-A[1]+1} px ; course du pouce = {B[1]-A[1]} px")
# G5 : les 4 ronds du dock (ASSUME du dossier) : sont-ils rendus proprement ?
g0=op('g0_district_1080x2400.png'); p0=g0.load()
for cx in (258,446,634,822):
    v=[p0[x,2250] for x in range(cx-60,cx+60,6)]
    print(f"  G5 rond du dock a x~{cx} : luma min/max sur une corde = {min(luma(u) for u in v):.1f}/{max(luma(u) for u in v):.1f}")
