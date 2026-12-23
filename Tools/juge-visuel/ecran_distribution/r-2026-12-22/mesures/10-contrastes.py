# -*- coding: utf-8 -*-
# Contrastes des petits textes (doctrine : >= 4,5:1) : sous-titre de zone, regle d'achat.
# Controle positif : le titre de zone, blanc sur brun, doit sortir tres au-dessus de 4,5:1 des deux cotes.
from PIL import Image
B="/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel/"
im={"ref":Image.open(B+"ecran_distribution/reference-1080x2102.png").convert("RGB"),
    "cap":Image.open(B+"planches-client2-2026-12-22/E04_Distribution_1080x2400.png").convert("RGB")}
for k,v in im.items(): print("OUVERT",k,v.size)
def Lv(v): return 0.2126*v[0]+0.7152*v[1]+0.0722*v[2]
def rl(v):
    c=[]
    for x in v:
        x/=255.0; c.append(x/12.92 if x<=0.04045 else ((x+0.055)/1.055)**2.4)
    return 0.2126*c[0]+0.7152*c[1]+0.0722*c[2]
def ratio(a,b):
    la,lb=rl(a)+0.05,rl(b)+0.05; return round(max(la,lb)/min(la,lb),2)
def ink(k,x0,y0,x1,y1,th):
    px=im[k].load(); s=[[],[],[]]
    for y in range(y0,y1):
        for x in range(x0,x1):
            v=px[x,y]
            if Lv(v)>th:
                for i in range(3): s[i].append(v[i])
    return tuple(sorted(c)[len(c)//2] for c in s), len(s[0])
def fond(k,x0,y0,x1,y1):
    px=im[k].load(); s=[[],[],[]]
    for y in range(y0,y1):
        for x in range(x0,x1):
            v=px[x,y]
            for i in range(3): s[i].append(v[i])
    return tuple(sorted(c)[len(c)//2] for c in s)
cas=[("REF titre de zone","ref",(50,478,700,515),110,(600,445,700,470)),
     ("CAP titre de zone","cap",(55,554,760,592),110,(800,515,900,545)),
     ("REF sous-titre","ref",(50,540,720,570),70,(600,580,700,600)),
     ("CAP sous-titre","cap",(55,610,840,642),70,(880,610,980,640)),
     ("REF indice du geste","ref",(600,1976,960,2002),70,(600,1950,960,1970)),
     ("CAP regle d'achat","cap",(50,1890,1000,1990),70,(50,1860,1000,1880))]
for nm,k,bx,th,fx in cas:
    c,n=ink(k,*bx,th); f=fond(k,*fx)
    print("  %-20s encre=%s (%4d px)  fond=%s  contraste=%s:1"%(nm,c,n,f,ratio(c,f)))

print("\n== affinage : coeur du glyphe (decile le plus clair) ==")
def coeur(k,x0,y0,x1,y1):
    px=im[k].load(); v=[]
    for y in range(y0,y1):
        for x in range(x0,x1): v.append(px[x,y])
    v.sort(key=Lv); top=v[int(len(v)*0.985):]
    return tuple(sorted([c[i] for c in top])[len(top)//2] for i in range(3)), len(top)
for nm,k,bx,fx in (("REF sous-titre","ref",(50,540,720,570),(600,580,700,600)),
                   ("CAP sous-titre","cap",(55,610,840,642),(880,610,980,640))):
    c,n=coeur(k,*bx); f=fond(k,*fx)
    print("  %-14s coeur=%s (%d px)  fond=%s  contraste=%s:1"%(nm,c,n,f,ratio(c,f)))

print("\n== affinage : coeur des glyphes SOMBRES de l'etiquette (decile le plus sombre) ==")
def coeur_sombre(k,x0,y0,x1,y1,q=0.015):
    px=im[k].load(); v=[]
    for y in range(y0,y1):
        for x in range(x0,x1): v.append(px[x,y])
    v.sort(key=Lv); bot=v[:max(30,int(len(v)*q))]
    return tuple(sorted([c[i] for c in bot])[len(bot)//2] for i in range(3)), len(bot)
pap={"ref":(239,230,212),"cap":(234,224,200)}
for nm,k,bx in (("REF sous-etq","ref",(88,768,290,798)),("CAP sous-etq","cap",(455,850,630,876)),
                ("REF titre etq","ref",(84,722,820,758)),("CAP titre etq","cap",(195,814,880,846))):
    c,n=coeur_sombre(k,*bx)
    print("  %-14s coeur=%s (%d px)  papier=%s  contraste=%s:1"%(nm,c,n,pap[k],ratio(c,pap[k])))
