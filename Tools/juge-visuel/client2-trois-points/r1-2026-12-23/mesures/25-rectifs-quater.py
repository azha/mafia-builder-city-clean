# -*- coding: utf-8 -*-
# RECTIFICATIFS (4e passe), suite a l'audit des controles.
#  H. Le VOILE de g4, mesure proprement (06 ne fournit plus de chiffre).
#  I. « La Lisiere » : fenetre purgee du chevron creme du retour.
#  J. Bas de la fiche sur la colonne x=540 seule (ni corde de coin, ni moyenne de ligne).
#  K. Un second chevron, cherche SANS egalite exacte (un « < » redessine echapperait au gabarit).
import os, statistics
from PIL import Image
D = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'captures')
def op(n):
    im=Image.open(os.path.join(D,n)).convert('RGB'); print(f"[{n} ouverte en {im.size}]"); return im
def luma(p): return 0.2126*p[0]+0.7152*p[1]+0.0722*p[2]

print("="*78)
print("H. VOILE DE g4 : le MEME pixel dans g3 (sans pupitre) et g4 (avec).")
print("   CONTROLE : l'anneau du retour n'est PAS voile (il est au-dessus de la couche) ->")
print("   ses px dores doivent etre IDENTIQUES dans g3 et g4. C'est le temoin negatif du voile.")
for res, yl in (('2400',1653),('1920',1173)):
    g3=op(f'g3_fiche_labo_1080x{res}.png'); g4=op(f'g4_apres_cuire_1080x{res}.png')
    a,b=g3.load(),g4.load()
    pts=[(40,yl-13,'decor, hors fiche'),(1040,yl-13,'decor, hors fiche (droite)'),
         (540,yl,'lisere dore de la fiche'),(540,yl+49,'interieur de la fiche, pres du haut'),
         (85,150,'ANNEAU DU RETOUR (temoin)'),(60,185,'ANNEAU DU RETOUR (temoin)')]
    for x,y,lab in pts:
        pa,pb=a[x,y],b[x,y]
        r=[(pb[i]+0.5)/(pa[i]+0.5) for i in range(3)]
        egal = 'IDENTIQUE' if pa==pb else ''
        print(f"  {res} ({x:4d},{y:4d}) {lab:36s} g3={str(pa):16s} g4={str(pb):16s} facteur R/V/B = {r[0]:.2f}/{r[1]:.2f}/{r[2]:.2f} {egal}")
    # compte des px dores de l'anneau dans les deux
    dore=lambda p: p[0]>110 and p[1]>80 and (p[0]-p[2])>55 and p[1]>=p[2]
    na=sum(1 for yy in range(120,300) for xx in range(0,260) if dore(a[xx,yy]))
    nb=sum(1 for yy in range(120,300) for xx in range(0,260) if dore(b[xx,yy]))
    print(f"  {res} px dores du coin du retour : g3={na}  g4={nb}  -> {'EGAUX, anneau NON voile' if na==nb else 'DIFFERENTS'}")

print()
print("="*78)
print("I. « La Lisiere » : encre creme, fenetre y 205..300 (le chevron creme du retour,")
print("   bbox y 176..198, en est EXCLU ; l'or de l'anneau n'est pas creme : r-b=115 > 60).")
print("   CONTROLE POSITIF : l'encre de « ACHETER UN LOCAL » dans g0. NEGATIF : le ciel.")
creme=lambda p: p[0]>195 and p[1]>185 and p[2]>160 and 15<(p[0]-p[2])<60
for res, hautpan in (('2400',306),('1920',265)):
    g0=op(f'g0_district_1080x{res}.png'); g2=op(f'g2_acheter_1080x{res}.png')
    res_={}
    for nom,im in (('g0',g0),('g2',g2)):
        px=im.load()
        r=[(y,sum(1 for x in range(8,420) if creme(px[x,y]))) for y in range(205,300)]
        e=[(y,n) for y,n in r if n>=5]
        res_[nom]=(e, sum(n for _,n in e))
        print(f"  {res} {nom} : encre creme y {e[0][0]}..{e[-1][0]} (h={e[-1][0]-e[0][0]+1}) total={res_[nom][1]} px")
    e0=res_['g0'][0]
    cachees=[y for y,n in e0 if y>=hautpan]
    print(f"  {res} haut du panneau y={hautpan} ; derniere ligne d'encre dans g0 = y{e0[-1][0]}")
    print(f"      -> lignes d'encre du libelle recouvertes : {len(cachees)} sur {len(e0)}"
          f"  ({100*len(cachees)/len(e0):.0f} % des lignes) ; encre perdue = {res_['g0'][1]-res_['g2'][1]} px"
          f" = {100*(res_['g0'][1]-res_['g2'][1])/res_['g0'][1]:.0f} %")
    px=g0.load()
    print(f"      CONTROLE POSITIF « ACHETER UN LOCAL » = {sum(1 for y in range(300,380) for x in range(40,500) if creme(px[x,y]))} px"
          f" ; CONTROLE NEGATIF ciel = {sum(1 for y in range(205,300) for x in range(700,1000) if creme(px[x,y]))} px")

print()
print("="*78)
print("J. BAS DE LA FICHE sur la colonne x=540 SEULE (le centre, ni corde de coin ni moyenne).")
print("   CONTROLE POSITIF : le haut trouve doit tomber sur le lisere dore deja mesure (1652/1172).")
print("   CONTROLE NEGATIF : la meme colonne dans g0 (pas de fiche) -> aucune bande sombre longue.")
for res in ('2400','1920'):
    g3=op(f'g3_fiche_labo_1080x{res}.png'); g0=op(f'g0_district_1080x{res}.png'); g4=op(f'g4_apres_cuire_1080x{res}.png')
    H=g3.size[1]
    for nom,im in (('g3',g3),('g0 (CONTROLE NEGATIF)',g0)):
        px=im.load()
        ys=[y for y in range(H//2,H-200) if luma(px[540,y])<55]
        if not ys: print(f"  {res} {nom} : aucune"); continue
        seg=[];cur=[ys[0]]
        for y in ys[1:]:
            if y-cur[-1]<=25: cur.append(y)   # tolere les lignes de texte claires
            else: seg.append(cur);cur=[y]
        seg.append(cur); s=max(seg,key=len)
        print(f"  {res} {nom:22s} : bande sombre y {s[0]}..{s[-1]} ({s[-1]-s[0]+1} px)")
        if nom=='g3': F0,F1=s[0],s[-1]
    print(f"  {res} CONTROLE POSITIF haut trouve {F0} vs lisere dore {1652 if res=='2400' else 1172} : ecart {abs(F0-(1652 if res=='2400' else 1172))} px")
    p4=g4.load()
    pp=[y for y in range(H//2,H) if all(p4[x,y]==(22,22,28) for x in range(120,960,3))]
    print(f"  {res} FICHE y {F0}..{F1} = {F1-F0+1} px ({100*(F1-F0+1)/H:.1f} %) ; PUPITRE {min(pp)}..{max(pp)} = {max(pp)-min(pp)+1} px")
    print(f"  {res} >> le pupitre descend {max(pp)-F1:+d} px sous la fiche ; il est {(max(pp)-min(pp)+1)-(F1-F0+1):+d} px plus court")

print()
print("="*78)
print("K. UN SECOND CHEVRON ? Detection LACHE : toute tache creme de 60 a 600 px dont la bbox")
print("   fait 8..40 px de large et 14..50 px de haut, sur TOUTE l'image g1_famille.")
print("   (le gabarit exact de 12 ne verrait pas un « < » redessine : ce test, si.)")
print("   CONTROLE POSITIF : le chevron connu (79,176)-(90,198) doit figurer dans la liste.")
from collections import deque
for nom in ('g1_famille_1080x2400.png','g1_famille_1080x1920.png'):
    im=op(nom); px=im.load(); W,H=im.size
    vu=set(); trouves=[]
    for y in range(140,H-120):
        for x in range(W):
            if (x,y) in vu or not creme(px[x,y]): continue
            q=deque([(x,y)]); vu.add((x,y)); pts=[]
            while q:
                a_,b_=q.popleft(); pts.append((a_,b_))
                for da,db in ((1,0),(-1,0),(0,1),(0,-1),(1,1),(1,-1),(-1,1),(-1,-1)):
                    c,d=a_+da,b_+db
                    if 0<=c<W and 140<=d<H-120 and (c,d) not in vu and creme(px[c,d]):
                        vu.add((c,d)); q.append((c,d))
            if 60<=len(pts)<=600:
                xs=[p[0] for p in pts]; ys=[p[1] for p in pts]
                w,h=max(xs)-min(xs)+1, max(ys)-min(ys)+1
                if 8<=w<=40 and 14<=h<=50:
                    trouves.append((len(pts),(min(xs),min(ys),max(xs),max(ys))))
    print(f"  {len(trouves)} tache(s) creme de gabarit compatible ; dont dans le coin du retour (x<140, y<240) :")
    coin=[t for t in trouves if t[1][0]<140 and t[1][1]<240]
    for n_,bb in coin: print(f"     {n_} px bbox={bb}")
    print(f"     CONTROLE POSITIF le chevron (79,176,90,198) est dans la liste : {'OUI' if any(bb==(79,176,90,198) for _,bb in trouves) else 'NON'}")
    print(f"     (les {len(trouves)-len(coin)} autres sont des lettres du corps de l'ecran, hors du coin du retour)")
