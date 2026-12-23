from PIL import Image
R="/home/erutheone/project/mafia-builder-city-clean/Tools/juge-visuel/ecran-principal/r12-2026-12-22/"
ref=Image.open(R+"ecran-canon-propre.png").convert("RGB"); c24=Image.open(R+"captures/district-1080x2400.png").convert("RGB")
print("TAILLES",ref.size,c24.size)
def lum8(p): return 0.2126*p[0]+0.7152*p[1]+0.0722*p[2]
def profil(im,y,x0,x1,nom):
    px=im.load(); vals=[(x,px[x,y]) for x in range(x0,x1)]
    mx=max(vals,key=lambda v:lum8(v[1]))
    print(nom,"y=%d  pic le + clair x=%d %s (lum %.0f)"%(y,mx[0],mx[1],lum8(mx[1])))
    return mx
print("\n== anneau du rond 1 du dock : bord gauche ==")
profil(ref,1918,195,240,"ref anneau")   # bord gauche rond1 canon
profil(c24,2242,185,230,"c24 anneau")
print("\n== diametre rond 1 (seuil sur le trait) ==")
def diam(im,y,x0,x1,s):
    px=im.load(); xs=[x for x in range(x0,x1) if lum8(px[x,y])>s]
    return (xs[0],xs[-1],xs[-1]-xs[0]+1) if xs else None
print("ref rond1 (y=1918)",diam(ref,1918,190,380,40),"-> %.2f%% W"%(100*(diam(ref,1918,190,380,40)[2])/1176))
print("c24 rond1 (y=2242)",diam(c24,2242,180,350,38),"-> %.2f%% W"%(100*(diam(c24,2242,180,350,38)[2])/1080))
print("\n== point or de pagination au-dessus du dock ==")
def point_or(im,box,nom):
    px=im.load(); x0,y0,x1,y1=box; n=0; mnx=mny=10**9; mxx=mxy=-1
    for y in range(y0,y1):
        for x in range(x0,x1):
            p=px[x,y]
            if p[0]>150 and p[1]>110 and p[0]-p[2]>60:
                n+=1; mnx=min(mnx,x); mxx=max(mxx,x); mny=min(mny,y); mxy=max(mxy,y)
    print(nom,"px or =",n,(mnx,mny,mxx,mxy) if n else "")
point_or(ref,(0,1840,1176,1900),"ref bande au-dessus des ronds")
point_or(c24,(0,2160,1080,2230),"c24 bande au-dessus des ronds")
print("\n== soulignement or sous EMPIRE ==")
point_or(ref,(200,2000,400,2020),"ref souligne EMPIRE")
point_or(c24,(180,2300,360,2325),"c24 souligne EMPIRE")
