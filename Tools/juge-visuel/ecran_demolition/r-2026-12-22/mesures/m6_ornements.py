#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""m6 — ornements or du bandeau haut : losange sous la jauge, trait a gauche de l'argent.
Controle : la MEME fenetre est sondee dans la reference ; si l'ornement y existait, il y sortirait.
"""
from PIL import Image
S="/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel/ecran_demolition/reference-sites-1080x2102.png"
P="/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel/planches-client2-2026-12-22/E06_Dmolition_1080x2400.png"
ref=Image.open(S).convert("RGB"); cap=Image.open(P).convert("RGB")
print(f"ouvert cadre-149.png {ref.size}; E06_2400 {cap.size}")
def sonde(im,x0,y0,x1,y1):
    px=im.load(); best=None; bs=-1; n=0
    for y in range(y0,y1):
        for x in range(x0,x1):
            c=px[x,y]
            if c[0]>110 and c[0]-c[2]>40: n+=1
            if sum(c)>bs: bs=sum(c); best=(c,x,y)
    return best,n
for nom,box in [("losange sous la jauge",(515,200,565,245)),("trait a gauche de l'argent",(0,55,60,100))]:
    for k,im in (("REF",ref),("CAP",cap)):
        b,n=sonde(im,*box)
        print(f"  {nom:28s} {k} pixel le plus clair={b[0]} en ({b[1]},{b[2]})  pixels or={n}")

print("\n-- filet or plein cadre : une ligne dont la MEDIANE est or, dans tout le bandeau ? --")
def med(im,y,x0=6,x1=1074):
    px=im.load(); p=[px[x,y] for x in range(x0,x1)]
    return tuple(sorted(c[i] for c in p)[len(p)//2] for i in range(3))
for k,im,y0,y1 in (("REF",ref,3,235),("CAP",cap,3,235)):
    ors=[(y,med(im,y)) for y in range(y0,y1) if med(im,y)[0]>100 and med(im,y)[0]-med(im,y)[2]>40]
    print(f"  {k} lignes or = {len(ors)} {ors[:4]}")
