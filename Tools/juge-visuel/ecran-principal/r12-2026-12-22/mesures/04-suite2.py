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
    return round((la+0.05)/(lb+0.05),2)
def med(im,x0,y0,x1,y1):
    px=im.load(); ch=[[],[],[]]
    for y in range(y0,y1):
        for x in range(x0,x1):
            p=px[x,y]
            for i in range(3): ch[i].append(p[i])
    return tuple(sorted(c)[len(c)//2] for c in ch)
def lum8(p): return 0.2126*p[0]+0.7152*p[1]+0.0722*p[2]
def bb(im,box,seuil):
    px=im.load(); x0,y0,x1,y1=box; mnx=mny=10**9; mxx=mxy=-1; n=0
    for y in range(y0,y1):
        for x in range(x0,x1):
            if lum8(px[x,y])>seuil:
                n+=1; mnx=min(mnx,x); mxx=max(mxx,x); mny=min(mny,y); mxy=max(mxy,y)
    return (mnx,mny,mxx,mxy,mxx-mnx+1,mxy-mny+1,n) if n else None

print("\n== 1bis. profil de la ligne or (lignes voisines, x 20..120) ==")
for nom,im,ys in (("ref",ref,range(118,135)),("c24",c24,range(134,150)),("c19",c19,range(134,150))):
    for y in ys:
        p=med(im,20,y,120,y+1)
        if p[0]-p[2]>30: print(nom,"y=",y,p)

print("\n== 2bis. DOCK : libelles, ronds, indicateur ==")
b=bb(ref,(210,2020,420,2080),90); print("ref EMPIRE encre",b)
b2=bb(c24,(180,2320,360,2390),90); print("c24 EMPIRE encre",b2)
if b and b2: print("  larg ref %.2f%% W / jeu %.2f%% W ; cap ref %.2f%% / jeu %.2f%%"%(100*b[4]/1176,100*b2[4]/1080,100*b[5]/1176,100*b2[5]/1080))
# ronds du dock : centres par detection de disque sombre -> on mesure la bande du dock
print("ref rond1 fond",med(ref,250,1920,290,1960)," c24 rond1 fond",med(c24,250,2240,290,2280))
# indicateur de page : ref = point or au-dessus du 1er rond
b=bb(ref,(500,1860,600,1900),110); print("ref point or au-dessus (bbox)",b, med(ref,540,1872,552,1884))
b=bb(c24,(200,2358,300,2375),110); print("c24 soulignement sous EMPIRE (bbox)",b, med(c24,215,2363,245,2368))

print("\n== 3bis. CONTRASTES ==")
print("c24 'La Lisiere'  texte",med(c24,16,242,24,254),"fond",med(c24,300,240,420,258),"->",ctr(med(c24,16,242,24,254),med(c24,300,240,420,258)),":1")
print("c24 'Acheter un local' encre",med(c24,44,290,54,306),"fond",med(c24,320,290,430,312),"->",ctr(med(c24,44,290,54,306),med(c24,320,290,430,312)),":1")
print("c24 'Reserve' encre",med(c24,764,855,774,867),"fond",med(c24,700,848,728,872),"->",ctr(med(c24,764,855,774,867),med(c24,700,848,728,872)),":1")
print("c24 'EMPIRE' encre",med(c24,212,2344,230,2352),"fond",med(c24,120,2338,170,2360),"->",ctr(med(c24,212,2344,230,2352),med(c24,120,2338,170,2360)),":1")
print("ref 'EMPIRE' encre",med(ref,236,2040,254,2050),"fond",med(ref,120,2034,180,2060),"->",ctr(med(ref,236,2040,254,2050),med(ref,120,2034,180,2060)),":1")

print("\n== 4bis. MARQUES flottantes ==")
for nom,x,y in (("hexa vert",469,633),("hexa violet",886,772),("fleche blanche",297,845),("goutte orange",578,905),("carres gris",800,800)):
    print(nom,med(c24,x-2,y-2,x+3,y+3))
b=bb(c24,(440,600,545,695),70); print("bbox hexa vert",b,"-> %.2f%% W"%(100*b[4]/1080) if b else "")

print("\n== 5bis. LUMINANCE / palette ==")
def glob(im,box,nom):
    sub=im.crop(box).resize((160,160)); px=list(sub.getdata()); n=len(px)
    moy=sum(lum8(p) for p in px)/n
    q=sub.quantize(colors=6).convert("RGB"); cols=sorted(q.getcolors(),reverse=True)[:5]
    print(nom,"lum moy %.1f/255"%moy,[(c,"%.0f%%"%(100*k/n)) for k,c in cols])
glob(ref,(0,170,1176,1270),"ref 3D ")
glob(c24,(0,330,1080,1700),"c24 3D ")
glob(ref,(0,0,1176,160),"ref barre haute ")
glob(c24,(0,0,1080,140),"c24 barre haute ")
