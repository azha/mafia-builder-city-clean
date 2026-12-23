#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""14 — Les écarts E4 (titre), E5 (chiffres), E6 (retrait/puce) se retrouvent-ils
à 1080x1920 ? (mesurés jusqu'ici à 2400 seulement). Repère : cerne (18, 429).
Contrôle POSITIF : le filet d'or doit être à y_rel 180..186 comme à 2400.
Contrôle NÉGATIF : la zone du vide de .elast ne doit porter aucune encre."""
from PIL import Image
import os
D = os.path.dirname(os.path.abspath(__file__)); R = os.path.dirname(D)
S = '_ca8b5a874_b64537793ca928205ab61b50e3226110b6f21e243_'
P = os.path.join(R, 'captures', 'J03_HorizonPied' + S + '1080x1920.png')
im = Image.open(P).convert('RGB'); px = im.load(); cy = 429
print('OUVERT %s %s  cerne_y=%d' % (os.path.basename(P)[:40], im.size, cy))
GOLD = (0xb0,0x8d,0x3e); BG_ENS = (13,19,30); BG_FEN = (13,14,23); BG_CT = (13,22,34)
rows=[y for y in range(cy,cy+280) if sum(1 for x in range(60,1020,4) if max(abs(px[x,y][i]-GOLD[i]) for i in range(3))<60)>200]
print('CONTRÔLE POSITIF filet d\'or : y_rel %d..%d (%d px)'%(rows[0]-cy,rows[-1]-cy,len(rows)))
def grp(y0,y1,bg,x0=60,x1=1020,s=45,n=4):
    g,cur=[],None
    for y in range(y0,y1):
        c=sum(1 for x in range(x0,x1) if max(abs(px[x,y][i]-bg[i]) for i in range(3))>s)
        if c>=n: cur=[y,y] if cur is None else [cur[0],y]
        elif cur is not None and y-cur[1]>4: g.append(cur);cur=None
    if cur: g.append(cur)
    return [(a-cy,b-cy) for a,b in g]
ens=grp(cy+24,cy+179,BG_ENS)
print('E4  enseigne : titre y_rel %s ; sous-titre y_rel %s'%(ens[0],ens[1]))
xs=[x for x in range(60,1020) if any(max(abs(px[x,y][i]-BG_ENS[i]) for i in range(3))>45 for y in range(cy+ens[1][0],cy+ens[1][1]+1))]
x0=min(xs); ys=[y for y in range(cy+ens[1][0]-6,cy+ens[1][1]+6) if any(max(abs(px[x,y][i]-BG_ENS[i]) for i in range(3))>45 for x in range(x0,x0+18))]
print('E4  bas du titre %d -> capitale du sous-titre %d  => ÉCART COMPARABLE = %d px (réf 29, J03@2400 19)'%(ens[0][1],min(ys)-cy,min(ys)-cy-ens[0][1]))
ch=grp(cy+230,cy+330,BG_FEN,x0=60,x1=350,s=60,n=2)
print('E5  compteur 1 : %s  (réf chiffres 241..279 / libellé 297..318 ; J03@2400 247..284 / 296..316)'%ch)
if len(ch)>=2: print('E5  écart chiffres->libellé = %d px (réf 17, J03@2400 11)'%(ch[1][0]-ch[0][1]-1))
YC=cy+508  # ligne de condition de la carte 1 a 1920 (y_rel 508..525)
bordg=[x for x in range(40,120) if max(abs(px[x,YC][i]-(42,53,73)[i]) for i in range(3))<=30]
print('E6  bord gauche de la carte (y_rel 500) : %s'%bordg)
pu=[x for x in range(100,125) if any(max(abs(px[x,y][i]-BG_CT[i]) for i in range(3))>60 for y in range(cy+505,cy+528))]
tx=[x for x in range(125,200) if any(max(abs(px[x,y][i]-BG_CT[i]) for i in range(3))>60 for y in range(cy+505,cy+528))]
b=bordg[0] if bordg else 75
print('E6  puce x=%s (retrait %d px, réf 44) ; texte x=%s (retrait %d px, réf 69)'%((min(pu),max(pu)) if pu else None,(min(pu)-b) if pu else -1,(min(tx),max(tx)) if tx else None,(min(tx)-b) if tx else -1))
vide=[y for y in range(cy+600,cy+740) if sum(1 for x in range(90,990) if max(abs(px[x,y][i]-(12,12,12)[i]) for i in range(3))>40)>=5]
print('CONTRÔLE NÉGATIF vide de .elast (y_rel 600..740) : %d ligne(s) d\'encre => %s'%(len(vide),'VIDE (ok)' if not vide else 'NON VIDE'))
