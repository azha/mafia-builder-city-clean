# -*- coding: utf-8 -*-
# Complements : capitale du titre d'etiquette, anneau du medaillon (hors losange),
# losange or, texture du liege (periode et contraste des points), barre d'onglets.
from PIL import Image
BASE="/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel/"
P={"ref":BASE+"ecran_distribution/reference-1080x2102.png",
   "cap":BASE+"planches-client2-2026-12-22/E04_Distribution_1080x2400.png",
   "c19":BASE+"planches-client2-2026-12-22/E04_Distribution_1080x1920.png"}
im={}
for k,p in P.items():
    im[k]=Image.open(p).convert("RGB"); print("OUVERT %-4s %-46s %s"%(k,p.split('/')[-1],im[k].size))
def L(v): return 0.2126*v[0]+0.7152*v[1]+0.0722*v[2]
def css(p): return round(p/3.6,1)
def isgold(v): return v[0]>120 and v[0]-v[2]>45 and v[1]>v[2]
print("\n== 16. ETIQUETTE : capitale A du titre (1re grappe de colonnes) ==")
for k,x0,x1,y0,y1 in (("ref",80,140,690,770),("cap",190,250,805,855)):
    px=im[k].load()
    ys=[y for y in range(y0,y1) for x in range(x0,x1) if L(px[x,y])<140]
    print("   %s  A : y=%d..%d  h=%d px (%s CSS)"%(k,min(ys),max(ys),max(ys)-min(ys)+1,css(max(ys)-min(ys)+1)))
print("\n== 17. MEDAILLON : trous de l'or sur x=540 (anneau vs losange) ==")
for k in ("ref","cap"):
    px=im[k].load(); ys=[y for y in range(0,300) if isgold(px[540,y])]
    seg=[];cur=[ys[0],ys[0]]
    for y in ys[1:]:
        if y-cur[1]<=2: cur[1]=y
        else: seg.append(tuple(cur)); cur=[y,y]
    seg.append(tuple(cur))
    print("   %s segments or x=540 :"%k,seg)
print("\n== 18. LIEGE : points de la texture (profil horizontal, ecart au liege) ==")
for k,y,x0,x1 in (("ref",1150,120,520),("cap",1000,160,560)):
    px=im[k].load()
    vals=[px[x,y][0] for x in range(x0,x1)]
    base=sorted(vals)[len(vals)//2]
    lo=[x0+i for i,v in enumerate(vals) if v<base-6]
    grp=[];cur=None
    for x in lo:
        if cur is None: cur=[x,x]
        elif x-cur[1]<=2: cur[1]=x
        else: grp.append(cur); cur=[x,x]
    if cur: grp.append(cur)
    cen=[(a+b)/2 for a,b in grp]
    per=[round(cen[i+1]-cen[i],1) for i in range(len(cen)-1)]
    prof=min(vals)-base
    print("   %s y=%d base R=%d  %d points  periodes=%s  creux max=%d"%(k,y,base,len(grp),per[:8],prof))
print("\n== 19. BARRE D'ONGLETS (bas) ==")
for k,H in (("cap",2400),("c19",1920)):
    px=im[k].load(); prev=None; o=[]
    for y in range(H-320,H):
        v=px[60,y]
        if prev is None or max(abs(v[i]-prev[i]) for i in range(3))>=10: o.append((y,v)); prev=v
    print("   %s colonne x=60 :"%k,o)
    ys=[y for y in range(H-320,H) if L(px[300,y])>70]
    print("   %s encre claire (libelles) x=300 : y=%s..%s ; derniere ligne non vide=%s"%(k,ys[0] if ys else None,ys[-1] if ys else None,max(y for y in range(H-40,H) if any(L(px[x,y])>40 for x in range(0,1080,10)))))
