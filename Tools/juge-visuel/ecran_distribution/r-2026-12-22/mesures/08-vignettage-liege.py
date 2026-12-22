# -*- coding: utf-8 -*-
# Le liege est-il TEINTE differemment, ou porte-t-il une ombre interne (vignettage) ?
# Profil du canal R median par bandes de 20 px, a distance croissante du bord du liege.
# Controle positif : le token du cadre (74,55,34) est identique aux deux images (mesure 02).
from PIL import Image
BASE="/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel/"
P={"ref":BASE+"ecran_distribution/reference-1080x2102.png",
   "cap":BASE+"planches-client2-2026-12-22/E04_Distribution_1080x2400.png"}
im={}
for k,p in P.items():
    im[k]=Image.open(p).convert("RGB"); print("OUVERT %-4s %-46s %s"%(k,p.split('/')[-1],im[k].size))
def medR(k,x0,y0,x1,y1):
    px=im[k].load(); v=[px[x,y][0] for y in range(y0,y1) for x in range(x0,x1)]
    return sorted(v)[len(v)//2]
# liege (interieur du cadre) : REF x 42..1025 y 647..1385 ; CAP x 93..1004 y 772..1132
cfg={"ref":(42,1025,1050,1150),"cap":(93,1004,950,1050)}
print("\n== 20. PROFIL HORIZONTAL depuis le bord GAUCHE du liege (R median, bande de 20 px) ==")
for k in ("ref","cap"):
    x0,x1,ya,yb=cfg[k]
    out=[(d,medR(k,x0+d,ya,x0+d+20,yb)) for d in (2,12,30,60,110,200,330,460)]
    print("   %s  d(px)->R : %s"%(k,out))
print("\n== 21. PROFIL VERTICAL depuis le bord HAUT du liege (R median, bande de 20 px, x milieu) ==")
cv={"ref":(647,1385,450,750),"cap":(772,1132,400,700)}
for k in ("ref","cap"):
    y0,y1,xa,xb=cv[k]
    out=[(d,medR(k,xa,y0+d,xb,y0+d+20)) for d in (2,12,30,60,110,200)]
    print("   %s  d(px)->R : %s"%(k,out))
print("\n== 22. SOUS-ETIQUETTE  D'OU CA PART : hauteur du D ==")
def glyph(k,x0,x1,y0,y1,th=150):
    px=im[k].load()
    L=lambda v:0.2126*v[0]+0.7152*v[1]+0.0722*v[2]
    ys=[y for y in range(y0,y1) for x in range(x0,x1) if L(px[x,y])<th]
    return min(ys),max(ys),max(ys)-min(ys)+1
print("   REF D (x 88..110, y 765..800) :",glyph("ref",88,112,765,800))
print("   CAP D (x 457..479, y 850..880):",glyph("cap",457,481,850,880))

print("\n== 23. ENCRE des deux lignes de l'etiquette (median des px L<120) et contraste sur le papier ==")
def inkcol(k,x0,y0,x1,y1,th=120):
    px=im[k].load()
    L=lambda v:0.2126*v[0]+0.7152*v[1]+0.0722*v[2]
    s=[[],[],[]]
    for y in range(y0,y1):
        for x in range(x0,x1):
            v=px[x,y]
            if L(v)<th:
                for i in range(3): s[i].append(v[i])
    return tuple(sorted(c)[len(c)//2] for c in s), len(s[0])
def rl(v):
    c=[]
    for x in v:
        x/=255.0
        c.append(x/12.92 if x<=0.04045 else ((x+0.055)/1.055)**2.4)
    return 0.2126*c[0]+0.7152*c[1]+0.0722*c[2]
def ratio(a,b):
    la,lb=rl(a)+0.05,rl(b)+0.05
    return round(max(la,lb)/min(la,lb),2)
pap={"ref":(239,230,212),"cap":(234,224,200)}
for k,box,nm in (("ref",(88,765,290,800),"REF sous-etq"),("cap",(455,848,630,878),"CAP sous-etq"),
                 ("ref",(84,720,820,760),"REF titre etq"),("cap",(195,812,880,850),"CAP titre etq")):
    c,n=inkcol(k,*box)
    print("   %-14s encre=%s (%d px)  papier=%s  contraste=%s:1"%(nm,c,n,pap[k],ratio(c,pap[k])))
