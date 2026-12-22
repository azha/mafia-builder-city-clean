# -*- coding: utf-8 -*-
# Chrome HUD (compte a part), fond de zone, et tenue en 1080x1920.
# Controle positif : or du geste (217,171,76/77) deja egal ; ici la largeur 1080 des trois images.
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
def med(k,x0,y0,x1,y1):
    px=im[k].load(); ch=[[],[],[]]
    for y in range(y0,y1):
        for x in range(x0,x1):
            v=px[x,y]
            for i in range(3): ch[i].append(v[i])
    return tuple(sorted(c)[len(c)//2] for c in ch)
def isgold(v): return v[0]>120 and v[0]-v[2]>45 and v[1]>v[2]
print("\n== 10. HUD : trait or traversant (nb de px or par ligne, x hors medaillon 60..420) ==")
for k in ("ref","cap"):
    px=im[k].load()
    for y in range(0,260):
        n=sum(1 for x in range(60,420) if isgold(px[x,y]))
        if n>120: print("   %s y=%4d  %d px or  couleur=%s"%(k,y,n,px[300,y]))
print("\n== 11. HUD : medaillon (colonne x=540, anneau or) ==")
for k in ("ref","cap"):
    px=im[k].load(); ys=[y for y in range(0,300) if isgold(px[540,y])]
    print("   %s or sur x=540 : y=%s..%s  (diametre ext. %s px / %s CSS)"%(k,ys[0] if ys else None,ys[-1] if ys else None,(ys[-1]-ys[0]+1) if ys else None,css(ys[-1]-ys[0]+1) if ys else None))
print("\n== 12. HUD : textes (fenetre elargie x>=10) ==")
def band(k,x0,y0,x1,y1,th):
    px=im[k].load(); o=[];cur=None
    for y in range(y0,y1):
        xs=[x for x in range(x0,x1) if L(px[x,y])>th]
        if xs and cur is None: cur=[y,y,min(xs),max(xs)]
        elif xs: cur[1]=y; cur[2]=min(cur[2],min(xs)); cur[3]=max(cur[3],max(xs))
        elif cur is not None:
            if cur[1]-cur[0]>=4: o.append(cur)
            cur=None
    if cur and cur[1]-cur[0]>=4: o.append(cur)
    return o
print("   REF ARGENT :",band("ref",10,20,400,75,90))
print("   CAP ARGENT :",band("cap",10,10,400,52,90))
print("   REF valeur :",band("ref",10,76,400,140,90))
print("   CAP valeur :",band("cap",10,55,400,110,90))
print("\n== 13. GESTE : hauteur de capitale du libelle ==")
def gold_band(k,x0,y0,x1,y1):
    px=im[k].load(); o=[];cur=None
    for y in range(y0,y1):
        xs=[x for x in range(x0,x1) if isgold(px[x,y]) and px[x,y][0]>170]
        if xs and cur is None: cur=[y,y,min(xs),max(xs)]
        elif xs: cur[1]=y; cur[2]=min(cur[2],min(xs)); cur[3]=max(cur[3],max(xs))
        elif cur is not None:
            if cur[1]-cur[0]>=4: o.append(cur)
            cur=None
    if cur and cur[1]-cur[0]>=4: o.append(cur)
    return o
br=gold_band("ref",60,1945,700,2038); bc=gold_band("cap",60,2010,700,2092)
print("   REF 'ENVOYER CE SOIR' :",br," h=%s px (%s CSS)"%((br[0][1]-br[0][0]+1),css(br[0][1]-br[0][0]+1)))
print("   CAP 'ACHETER UN RELAIS':",bc," h=%s px (%s CSS)"%((bc[0][1]-bc[0][0]+1),css(bc[0][1]-bc[0][0]+1)))
print("\n== 14. FOND DE ZONE autour du liege (luminance mediane) ==")
# REF : aplat a gauche du liege n'existe pas (liege pleine largeur) -> on prend sous le liege, au-dessus de .lecture
print("   REF sous le liege y=1430..1450 :",med("ref",100,1432,980,1450)," L=%.0f"%L(med("ref",100,1432,980,1450)))
print("   CAP a gauche du liege x=5..50  :",med("cap",5,850,50,1100)," L=%.0f"%L(med("cap",5,850,50,1100)))
print("   CAP sous le liege y=1200..1700 :",med("cap",60,1200,1020,1700)," L=%.0f"%L(med("cap",60,1200,1020,1700)))
print("   REF bandeau de titre (temoin)  :",med("ref",600,520,660,560)," CAP :",med("cap",700,560,760,600))
print("\n== 15. 1080x1920 : memes reperes ==")
def scanv(k,x,y0,y1,th=12):
    px=im[k].load(); prev=None; o=[]
    for y in range(y0,y1):
        v=px[x,y]
        if prev is None or max(abs(v[i]-prev[i]) for i in range(3))>=th: o.append((y,v)); prev=v
    return o
print("   c19 colonne x=900, 600..1200 :",scanv("c19",900,600,1200))
print("   c19 colonne x=200, 1500..1700 :",scanv("c19",200,1500,1700))
px=im["c19"].load()
ys=[y for y in range(1400,1920) if isgold(px[200,y])]
print("   c19 or colonne x=200 sous 1400 :",ys[:6],"...",ys[-6:] if ys else None)
print("   c19 bas de l'image (y=1915) :",[px[x,1915] for x in range(100,1000,200)])
