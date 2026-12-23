#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""m8 — pourquoi la carte de site change de hauteur selon la resolution :
retraits internes et hauteur de capitale du nom, en 1920 (capture 'bas', cartes entieres) vs 2400 vs reference.
Controle positif : le nom de site doit garder la meme hauteur de capitale si seul le retrait bouge.
Controle negatif : largeur de l'ascenseur, colonne par colonne (doit etre nulle en 2400).
"""
from PIL import Image
S="/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel/ecran_demolition/"
P="/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel/planches-client2-2026-12-22/"
o={k:Image.open(v).convert("RGB") for k,v in
   {"REF149":S+"reference-sites-1080x2102.png","CAP2400":P+"E06_Dmolition_1080x2400.png",
    "CAPBAS1920":P+"E06_Dmolition_bas_1080x1920.png"}.items()}
for k,im in o.items(): print(f"ouvert {k:11s} {im.size[0]}x{im.size[1]}")

def encre(im,x0,x1,y0,y1,s=60):
    px=im.load(); l=[y for y in range(y0,y1) if any(sum(px[x,y])/3>s for x in range(x0,x1))]
    return (l[0],l[-1]) if l else None
def runs(im,x0,x1,y0,y1,s=60):
    px=im.load(); act=[any(sum(px[x,y])/3>s for x in range(x0,x1)) for y in range(y0,y1)]
    r=[];d=None
    for i,a in enumerate(act):
        if a and d is None: d=i
        elif not a and d is not None: r.append((y0+d,y0+i-1,i-d)); d=None
    return r
print("\n-- carte de site : bords, encre, retraits --")
for k,haut,bas,xa,xb in [("REF149",1070,1217,88,700),("CAP2400",995,1159,83,700),("CAPBAS1920",726,848,83,700)]:
    im=o[k]; e=encre(im,xa,xb,haut+4,bas-4)
    print(f"  {k:11s} carte[{haut},{bas}] h={bas-haut}  encre={e} retrait_haut={e[0]-haut} retrait_bas={bas-e[1]}")
    print(f"              lignes d'encre = {runs(im,xa,xb,haut+4,bas-4)}")
print("\n-- hauteur de capitale du nom de site (1re lettre) --")
for k,box in [("REF149",(88,104,1100,1145)),("CAP2400",(83,118,1035,1080)),("CAPBAS1920",(83,118,750,800))]:
    print(f"  {k:11s} {box} -> {encre(o[k],box[0],box[1],box[2],box[3],90)}")
print("\n-- ascenseur : nombre de pixels clairs par colonne (zone de liste) --")
for k,y0,y1 in [("CAP2400",940,1900),("CAPBAS1920",600,1430)]:
    px=o[k].load()
    print(f"  {k:11s} " + " ".join(f"x{x}:{sum(1 for y in range(y0,y1) if sum(px[x,y])/3>55)}" for x in range(1058,1080,2)))
