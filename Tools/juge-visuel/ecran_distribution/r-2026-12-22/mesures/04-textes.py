# -*- coding: utf-8 -*-
# Textes : hauteurs de capitale, alignements, contrastes ; geste ; chrome HUD.
# Controle positif : fond du bandeau de titre (REF 32,24,15 / CAP 34,22,13) deja mesure en 02/03.
from PIL import Image
BASE="/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel/"
P={"ref":BASE+"ecran_distribution/reference-1080x2102.png",
   "cap":BASE+"planches-client2-2026-12-22/E04_Distribution_1080x2400.png"}
im={}
for k,p in P.items():
    im[k]=Image.open(p).convert("RGB"); print("OUVERT %-4s %-46s %s"%(k,p.split('/')[-1],im[k].size))
def L(v): return 0.2126*v[0]+0.7152*v[1]+0.0722*v[2]
def rl(v):
    c=[]
    for x in v:
        x/=255.0
        c.append(x/12.92 if x<=0.04045 else ((x+0.055)/1.055)**2.4)
    return 0.2126*c[0]+0.7152*c[1]+0.0722*c[2]
def ratio(a,b):
    la,lb=rl(a)+0.05,rl(b)+0.05
    return round(max(la,lb)/min(la,lb),2)
def css(p): return round(p/3.6,1)
def med(k,x0,y0,x1,y1):
    px=im[k].load(); ch=[[],[],[]]
    for y in range(y0,y1):
        for x in range(x0,x1):
            v=px[x,y]
            for i in range(3): ch[i].append(v[i])
    return tuple(sorted(c)[len(c)//2] for c in ch)
def dark_on_paper(k,x0,y0,x1,y1):
    "lignes d'encre sombre a l'INTERIEUR du papier, ligne a ligne (tolere la rotation)"
    px=im[k].load(); res=[]
    for y in range(y0,y1):
        pap=[x for x in range(x0,x1) if px[x,y][0]>205 and px[x,y][1]>195 and px[x,y][2]>170]
        if len(pap)<40: res.append((y,None,0,None)); continue
        a,b=pap[0]+6,pap[-1]-6
        ink=[x for x in range(a,b) if L(px[x,y])<150]
        res.append((y,(a,b),len(ink),(min(ink),max(ink)) if ink else None))
    return res
def bands(res):
    out=[];cur=None
    for y,pap,n,ix in res:
        if n>0 and cur is None: cur=[y,y,ix[0],ix[1],pap]
        elif n>0:
            cur[1]=y; cur[2]=min(cur[2],ix[0]); cur[3]=max(cur[3],ix[1])
        elif cur is not None:
            if cur[1]-cur[0]>=5: out.append(cur)
            cur=None
    if cur and cur[1]-cur[0]>=5: out.append(cur)
    return out

print("\n== 6bis. ETIQUETTE : lignes, alignement dans le papier ==")
for k,x0,y0,x1,y1 in (("ref",40,660,870,870),("cap",100,780,980,915)):
    r=dark_on_paper(k,x0,y0,x1,y1); bs=bands(r)
    print("  %s : %d ligne(s)"%(k,len(bs)))
    for i,(a,b,ia,ib,pap) in enumerate(bs):
        pa=[p for (yy,p,n,ix) in r if p and a<=yy<=b]
        pg,pd=pa[len(pa)//2]
        print("    ligne%d y=%d..%d (h=%d px / %s CSS) encre x=%d..%d ; papier x=%d..%d ; marge G=%d px (%s CSS) D=%d px (%s CSS)"
              %(i,a,b,b-a+1,css(b-a+1),ia,ib,pg,pd,ia-pg,css(ia-pg),pd-ib,css(pd-ib)))
print("\n== 7bis. TITRE DE ZONE : capitale et sous-titre ==")
def ink_on_dark(k,x0,y0,x1,y1,th=110):
    px=im[k].load(); out=[]
    for y in range(y0,y1):
        xs=[x for x in range(x0,x1) if L(px[x,y])>th]
        out.append((y,len(xs),(min(xs),max(xs)) if xs else None))
    return out
def band2(res,minn=1):
    o=[];cur=None
    for y,n,ix in res:
        if n>=minn and cur is None: cur=[y,y,ix[0],ix[1]]
        elif n>=minn: cur[1]=y; cur[2]=min(cur[2],ix[0]); cur[3]=max(cur[3],ix[1])
        elif cur is not None:
            if cur[1]-cur[0]>=4: o.append(cur)
            cur=None
    if cur and cur[1]-cur[0]>=4: o.append(cur)
    return o
# 1re lettre du titre : REF "L" (x 52..), CAP "P" (x 60..)
for k,x0,y0,x1,y1 in (("ref",40,450,120,540),("cap",40,520,120,610)):
    b=band2(ink_on_dark(k,x0,y0,x1,y1,120))
    print("  %s 1re capitale du titre : %s -> hauteur %s px (%s CSS)"%(k,b,(b[0][1]-b[0][0]+1) if b else None,css(b[0][1]-b[0][0]+1) if b else None))
for k,x0,y0,x1,y1,nm in (("ref",40,540,900,600,"REF sous-titre"),("cap",40,610,1000,670,"CAP sous-titre")):
    b=band2(ink_on_dark(k,x0,y0,x1,y1,80))
    print("  %s bandes=%s"%(nm,b))
print("  couleur sous-titre REF",med("ref",60,566,64,578)," fond",med("ref",60,545,120,552))
print("  couleur sous-titre CAP",med("cap",62,631,66,643)," fond",med("cap",62,612,120,619))
print("\n== 8bis. GESTE : cadre or, fond, texte ==")
def frame_rows(k,x,y0,y1,th=10):
    px=im[k].load(); prev=None; o=[]
    for y in range(y0,y1):
        v=px[x,y]
        if prev is None or max(abs(v[i]-prev[i]) for i in range(3))>=th: o.append((y,v)); prev=v
    return o
print("  REF colonne x=200 (1900..2070):",frame_rows("ref",200,1900,2070))
print("  CAP colonne x=200 (1960..2130):",frame_rows("cap",200,1960,2130))
print("\n== 9bis. CHROME HUD ==")
for k,ya,yb in (("ref",20,80),("cap",10,70)):
    b=band2(ink_on_dark(k,60,ya,300,yb,90))
    print("  %s ARGENT : %s -> h=%s px (%s CSS)"%(k,b,(b[0][1]-b[0][0]+1) if b else None,css(b[0][1]-b[0][0]+1) if b else None))
for k,ya,yb in (("ref",80,140),("cap",40,110)):
    b=band2(ink_on_dark(k,60,ya,300,yb,90))
    print("  %s valeur argent : %s -> h=%s px (%s CSS)"%(k,b,(b[0][1]-b[0][0]+1) if b else None,css(b[0][1]-b[0][0]+1) if b else None))
for k,ya,yb in (("ref",20,80),("cap",10,70)):
    b=band2(ink_on_dark(k,760,ya,1040,yb,90))
    print("  %s JOUR n : %s -> h=%s px (%s CSS)"%(k,b,(b[0][1]-b[0][0]+1) if b else None,css(b[0][1]-b[0][0]+1) if b else None))
def gold_bbox(k,x0,y0,x1,y1):
    px=im[k].load(); pts=[(x,y) for y in range(y0,y1) for x in range(x0,x1)
        if px[x,y][0]>130 and px[x,y][0]-px[x,y][2]>50]
    xs=[p[0] for p in pts]; ys=[p[1] for p in pts]
    return (min(xs),min(ys),max(xs),max(ys)) if pts else None
print("  medaillon REF",gold_bbox("ref",400,0,700,300)," CAP",gold_bbox("cap",400,0,700,300))
