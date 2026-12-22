from PIL import Image
R="/home/erutheone/project/mafia-builder-city-clean/Tools/juge-visuel/ecran-principal/r12-2026-12-22/"
ref=Image.open(R+"ecran-canon-propre.png").convert("RGB")
c24=Image.open(R+"captures/district-1080x2400.png").convert("RGB")
c19=Image.open(R+"captures/district-1080x1920.png").convert("RGB")
print("TAILLES ref",ref.size,"c2400",c24.size,"c1920",c19.size)
def lum(p): return 0.2126*p[0]+0.7152*p[1]+0.0722*p[2]
def rl(c):
    c=c/255.0
    return c/12.92 if c<=0.04045 else ((c+0.055)/1.055)**2.4
def L(p): return 0.2126*rl(p[0])+0.7152*rl(p[1])+0.0722*rl(p[2])
def contraste(a,b):
    la,lb=L(a),L(b)
    if la<lb: la,lb=lb,la
    return (la+0.05)/(lb+0.05)
def bbox_encre(im,box,seuil,clair=True):
    px=im.load(); x0,y0,x1,y1=box; bx=[None]*4
    mnx=mny=10**9; mxx=mxy=-1; n=0
    for y in range(y0,y1):
        for x in range(x0,x1):
            v=lum(px[x,y])
            if (v>seuil) if clair else (v<seuil):
                n+=1
                mnx=min(mnx,x); mxx=max(mxx,x); mny=min(mny,y); mxy=max(mxy,y)
    if n==0: return None
    return (mnx,mny,mxx,mxy,mxx-mnx+1,mxy-mny+1,n)
def med(im,cx,cy,r=4):
    px=im.load(); L_=[[],[],[]]
    for y in range(cy-r,cy+r+1):
        for x in range(cx-r,cx+r+1):
            p=px[x,y]
            for i in range(3): L_[i].append(p[i])
    return tuple(sorted(c)[len(c)//2] for c in L_)

print("\n== CONTROLE POSITIF : largeurs et reperes ==")
print("ref W=1176 (392 CSS x3) ; captures W=1080 ; facteur jeu/ref = %.5f"%(1080/1176))
# ligne or sous la barre haute : derniere ligne 'or' (R>150,G>110,B<110) pleine largeur
def ligne_or(im,ymax):
    px=im.load(); W=im.size[0]; out=[]
    for y in range(0,ymax):
        n=sum(1 for x in range(0,W,4) if px[x,y][0]>120 and px[x,y][1]>85 and px[x,y][2]<110 and px[x,y][0]-px[x,y][2]>45)
        if n> (W/4)*0.80: out.append(y)
    return out
lo_r=ligne_or(ref,260); lo_24=ligne_or(c24,300); lo_19=ligne_or(c19,300)
print("ligne or barre haute  ref y=",lo_r," -> %.3f%% de W"%(100*(lo_r[0] if lo_r else -1)/1176))
print("ligne or barre haute c24 y=",lo_24," -> %.3f%% de W"%(100*(lo_24[0] if lo_24 else -1)/1080))
print("ligne or barre haute c19 y=",lo_19," -> %.3f%% de W"%(100*(lo_19[0] if lo_19 else -1)/1080))

print("\n== ARGENT (libelle) : encre ==")
b=bbox_encre(ref,(40,20,420,70),110); print("ref ARGENT",b,"larg %.2f%% W, cap %.2f%% W"%(100*b[4]/1176,100*b[5]/1176))
b2=bbox_encre(c24,(20,18,420,62),110); print("c24 ARGENT",b2,"larg %.2f%% W, cap %.2f%% W"%(100*b2[4]/1080,100*b2[5]/1080))

print("\n== MONTANT : encre (or) ==")
def bbox_or(im,box):
    px=im.load(); x0,y0,x1,y1=box; mnx=mny=10**9; mxx=mxy=-1; n=0
    for y in range(y0,y1):
        for x in range(x0,x1):
            p=px[x,y]
            if p[0]>150 and p[1]>110 and p[0]-p[2]>60:
                n+=1; mnx=min(mnx,x); mxx=max(mxx,x); mny=min(mny,y); mxy=max(mxy,y)
    return (mnx,mny,mxx,mxy,mxx-mnx+1,mxy-mny+1,n) if n else None
b=bbox_or(ref,(40,60,560,145)); print("ref montant",b,"haut %.2f%% W"%(100*b[5]/1176))
b2=bbox_or(c24,(40,55,560,125)); print("c24 montant",b2,"haut %.2f%% W"%(100*b2[5]/1080))

print("\n== JOUR / phase (droite) ==")
b=bbox_encre(ref,(850,20,1170,70),110); print("ref JOUR",b,"cap %.2f%% W"%(100*b[5]/1176))
b2=bbox_encre(c24,(800,18,1075,62),110); print("c24 JOUR",b2,"cap %.2f%% W"%(100*b2[5]/1080))
b=bbox_encre(ref,(850,65,1170,135),110); print("ref phase",b,"haut %.2f%% W"%(100*b[5]/1176))
b2=bbox_encre(c24,(800,60,1075,125),110); print("c24 phase",b2,"haut %.2f%% W"%(100*b2[5]/1080))

print("\n== MEDAILLON chaleur : anneau or, bbox ==")
def bbox_anneau(im,box):
    px=im.load(); x0,y0,x1,y1=box; mnx=mny=10**9; mxx=mxy=-1; n=0
    for y in range(y0,y1):
        for x in range(x0,x1):
            p=px[x,y]
            if p[0]>120 and p[1]>90 and p[0]-p[2]>45:
                n+=1; mnx=min(mnx,x); mxx=max(mxx,x); mny=min(mny,y); mxy=max(mxy,y)
    return (mnx,mny,mxx,mxy,mxx-mnx+1,mxy-mny+1,n) if n else None
b=bbox_anneau(ref,(420,0,760,240)); print("ref medaillon",b,"diam %.2f%% W, centre x=%.2f%%"%(100*b[4]/1176,100*((b[0]+b[2])/2)/1176))
b2=bbox_anneau(c24,(380,0,700,240)); print("c24 medaillon",b2,"diam %.2f%% W, centre x=%.2f%%"%(100*b2[4]/1080,100*((b2[0]+b2[2])/2)/1080))
