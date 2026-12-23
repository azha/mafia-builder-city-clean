# -*- coding: utf-8 -*-
# Reprise de 06 : capitale A DANS le papier ; grain du liege en 2D ; bas d'ecran.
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
print("\n== 16bis. ETIQUETTE : capitale A (encre sombre entouree de papier) ==")
for k,x0,x1,y0,y1 in (("ref",84,132,705,765),("cap",193,246,810,850)):
    px=im[k].load()
    ys=[y for y in range(y0,y1) for x in range(x0,x1) if L(px[x,y])<140]
    print("   %s A : y=%d..%d  h=%d px (%s CSS)  (fenetre x=%d..%d)"%(k,min(ys),max(ys),max(ys)-min(ys)+1,css(max(ys)-min(ys)+1),x0,x1))
print("\n== 18bis. LIEGE : grain (fenetre 120x120, ecart au median) ==")
for k,x0,y0 in (("ref",150,1100),("cap",200,950)):
    px=im[k].load()
    vals=[px[x,y][0] for y in range(y0,y0+120) for x in range(x0,x0+120)]
    m=sorted(vals)[len(vals)//2]
    n=sum(1 for v in vals if v<m-6)
    print("   %s fenetre (%d,%d) median R=%d  px a plus de 6 sous le median : %d/%d (%.1f%%)  min=%d"%(k,x0,y0,m,n,len(vals),100.0*n/len(vals),min(vals)))
print("\n== 19bis. BAS D'ECRAN ==")
for k,H in (("cap",2400),("c19",1920)):
    px=im[k].load(); prev=None; o=[]
    for y in range(H-340,H):
        v=px[60,y]
        if prev is None or max(abs(v[i]-prev[i]) for i in range(3))>=10: o.append((y,v)); prev=v
    ys=[y for y in range(H-340,H) if any(L(px[x,y])>75 for x in range(0,1080,4))]
    print("   %s colonne x=60 : %s"%(k,o))
    print("   %s encre claire : y=%d..%d (derniere ligne d'encre a %d px du bas)"%(k,ys[0],ys[-1],H-1-ys[-1]))
