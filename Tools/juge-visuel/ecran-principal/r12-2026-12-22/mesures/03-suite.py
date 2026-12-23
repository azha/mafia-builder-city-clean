from PIL import Image
R="/home/erutheone/project/mafia-builder-city-clean/Tools/juge-visuel/ecran-principal/r12-2026-12-22/"
ref=Image.open(R+"ecran-canon-propre.png").convert("RGB"); c24=Image.open(R+"captures/district-1080x2400.png").convert("RGB"); c19=Image.open(R+"captures/district-1080x1920.png").convert("RGB")
print("TAILLES",ref.size,c24.size,c19.size)
def rl(c):
    c=c/255.0
    return c/12.92 if c<=0.04045 else ((c+0.055)/1.055)**2.4
def L(p): return 0.2126*rl(p[0])+0.7152*rl(p[1])+0.0722*rl(p[2])
def ctr(a,b):
    la,lb=L(a),L(b)
    if la<lb: la,lb=lb,la
    return (la+0.05)/(lb+0.05)
def med(im,x0,y0,x1,y1):
    px=im.load(); ch=[[],[],[]]
    for y in range(y0,y1):
        for x in range(x0,x1):
            p=px[x,y]
            for i in range(3): ch[i].append(p[i])
    return tuple(sorted(c)[len(c)//2] for c in ch)
def lum8(p): return 0.2126*p[0]+0.7152*p[1]+0.0722*p[2]
def bb(im,box,seuil,clair=True):
    px=im.load(); x0,y0,x1,y1=box; mnx=mny=10**9; mxx=mxy=-1; n=0
    for y in range(y0,y1):
        for x in range(x0,x1):
            v=lum8(px[x,y])
            if (v>seuil) if clair else (v<seuil):
                n+=1; mnx=min(mnx,x); mxx=max(mxx,x); mny=min(mny,y); mxy=max(mxy,y)
    return (mnx,mny,mxx,mxy,mxx-mnx+1,mxy-mny+1,n) if n else None

print("\n== 1. LIGNE OR sous la barre haute (profil de ligne, x=50) ==")
for nom,im,ymax in (("ref",ref,260),("c24",c24,300),("c19",c19,300)):
    px=im.load(); best=None
    for y in range(0,ymax):
        p=med(im,20,y,120,y+1)
        d=p[0]-p[2]
        if best is None or d>best[1]: best=(y,d,p)
    print(nom,"y le plus 'or' =",best[0],"R-B=",best[1],"RGB=",best[2],"-> y/W = %.3f%%"%(100*best[0]/im.size[0]))

print("\n== 2. TRACKING des capitales du chrome (encre) ==")
for nom,im,box,W in (("ref ARGENT",ref,(40,28,420,60),1176),("c24 ARGENT",c24,(30,20,420,50),1080),
                     ("ref CHALEUR",ref,(480,140,720,170),1176),("c24 CHALEUR",c24,(440,155,660,185),1080)):
    b=bb(im,box,100); print(nom,b,"-> largeur %.2f%% W  hauteur %.2f%% W"%(100*b[4]/W,100*b[5]/W))
print("-- dock : EMPIRE --")
b=bb(ref,(200,2030,400,2070),100); print("ref EMPIRE",b,"larg %.2f%% W cap %.2f%% W"%(100*b[4]/1176,100*b[5]/1176))
b=bb(c24,(170,2330,330,2370),100); print("c24 EMPIRE",b,"larg %.2f%% W cap %.2f%% W"%(100*b[4]/1080,100*b[5]/1080))

print("\n== 3. CONTRASTES (seuil 4,5:1) ==")
# "La Lisiere" c24 : texte clair sur bande
t=med(c24,18,243,22,252); f=med(c24,300,240,420,258)
print("c24 'La Lisiere' texte",t,"fond bande",f,"contraste %.2f:1"%ctr(t,f))
# "Acheter un local" : texte or sur fond ciel
t=med(c24,44,288,52,308); f=med(c24,330,290,420,312)
print("c24 'Acheter un local' encre",t,"fond",f,"contraste %.2f:1"%ctr(t,f))
# libelle 'Reserve' blanc sur immeuble
t=med(c24,762,856,772,868); f=med(c24,700,845,730,875)
print("c24 libelle 'Reserve' encre",t,"fond",f,"contraste %.2f:1"%ctr(t,f))
# dock labels
t=med(c24,212,2345,232,2355); f=med(c24,120,2340,170,2360)
print("c24 'EMPIRE' encre",t,"fond",f,"contraste %.2f:1"%ctr(t,f))
t=med(ref,232,2042,252,2052); f=med(ref,120,2035,180,2060)
print("ref 'EMPIRE' encre",t,"fond",f,"contraste %.2f:1"%ctr(t,f))

print("\n== 4. MARQUES flottantes (couleurs au centre du trait) ==")
for nom,xy in (("hexagone vert",(469,633)),("hexagone violet",(886,772)),("fleche blanche",(297,845)),("goutte orange",(578,905))):
    x,y=xy; print(nom, med(c24,x-2,y-2,x+3,y+3))
b=bb(c24,(440,600,540,690),80); print("bbox hexagone vert",b,"-> %.2f%% W de large"%(100*b[4]/1080))

print("\n== 5. LUMINANCE / palette globale (zone 3D) ==")
def glob(im,box,nom):
    sub=im.crop(box).resize((160,160))
    px=list(sub.getdata()); n=len(px)
    moy=sum(lum8(p) for p in px)/n
    q=sub.quantize(colors=6).convert("RGB")
    cols=sorted(q.getcolors(),reverse=True)[:5]
    print(nom,"luminance moyenne %.1f/255"%moy,"| top couleurs",[(c,"%.0f%%"%(100*k/n)) for k,c in cols])
glob(ref,(0,170,1176,1270),"ref zone 3D  ")
glob(c24,(0,330,1080,1700),"c24 zone 3D  ")

print("\n== 6. LIBELLE vs BADGE : recouvrement (c24) ==")
# 'Labo' : texte blanc y~780-800 ; badge cercle or ~ (487,765)
b=bb(c24,(455,775,530,805),150); print("encre 'Labo'",b)
bbadge=bb(c24,(470,750,510,785),120); print("badge au-dessus/au milieu",bbadge)
