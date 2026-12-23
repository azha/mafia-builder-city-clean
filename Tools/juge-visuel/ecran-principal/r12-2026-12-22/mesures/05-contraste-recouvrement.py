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
def lum8(p): return 0.2126*p[0]+0.7152*p[1]+0.0722*p[2]
def encre_fond(im,box,part=0.12):
    """encre = mediane des 12% pixels les plus clairs ; fond = mediane des 50% les plus sombres"""
    px=im.load(); x0,y0,x1,y1=box; pts=[]
    for y in range(y0,y1):
        for x in range(x0,x1): pts.append(px[x,y])
    pts.sort(key=lum8)
    n=len(pts); k=max(1,int(n*part))
    hi=pts[-k:]; lo=pts[:n//2]
    m=lambda L_: tuple(sorted(p[i] for p in L_)[len(L_)//2] for i in range(3))
    return m(hi),m(lo),n
print("\n== CONTRASTE encre/fond (encre = 12% px les + clairs de la boite du texte) ==")
cas=[("ref 'ARGENT'",ref,(51,34,185,53)),("c24 'ARGENT'",c24,(44,27,151,46)),
     ("ref 'EMPIRE' (dock)",ref,(225,2018,336,2032)),("c24 'EMPIRE' (dock)",c24,(208,2322,311,2342)),
     ("c24 'La Lisiere'",c24,(10,238,115,258)),
     ("c24 'Acheter un local'",c24,(35,280,300,318)),
     ("c19 'Acheter un local'",c19,(35,282,300,320)),
     ("c24 libelle 'Reserve'",c24,(755,848,857,874)),
     ("c24 libelle 'Commerce-ecran'",c24,(193,880,405,906)),
     ("ref 'Sal a un rapport'",ref,(265,265,910,305)),
    ]
for nom,im,b in cas:
    hi,lo,n=encre_fond(im,b)
    print("%-30s boite=%s encre=%s fond=%s contraste=%s:1"%(nom,b,hi,lo,ctr(hi,lo)))

print("\n== RECOUVREMENT libelle / badge (c24) ==")
def badge_or(im,box):
    px=im.load(); x0,y0,x1,y1=box; pts=[]
    mnx=mny=10**9; mxx=mxy=-1; n=0
    for y in range(y0,y1):
        for x in range(x0,x1):
            p=px[x,y]
            if p[0]>120 and p[1]>80 and p[0]-p[2]>45:
                n+=1; mnx=min(mnx,x); mxx=max(mxx,x); mny=min(mny,y); mxy=max(mxy,y)
    return (mnx,mny,mxx,mxy,mxx-mnx+1,mxy-mny+1,n) if n else None
def texte_blanc(im,box):
    px=im.load(); x0,y0,x1,y1=box
    mnx=mny=10**9; mxx=mxy=-1; n=0
    for y in range(y0,y1):
        for x in range(x0,x1):
            p=px[x,y]
            if min(p)>165 and max(p)-min(p)<28:
                n+=1; mnx=min(mnx,x); mxx=max(mxx,x); mny=min(mny,y); mxy=max(mxy,y)
    return (mnx,mny,mxx,mxy,mxx-mnx+1,mxy-mny+1,n) if n else None
for nom,bt,bb_ in (("Labo",(455,775,535,805),(465,750,520,800)),
                   ("Reserve",(752,848,860,876),(880,890,935,925)),
                   ("Planque",(855,898,960,928),(890,900,930,930)),
                   ("Coin de vente",(495,938,665,968),(560,935,600,970))):
    t=texte_blanc(c24,bt); g=badge_or(c24,bb_)
    print(nom,"| texte",t,"| badge or",g)
    if t and g:
        ox=max(0,min(t[2],g[2])-max(t[0],g[0])+1); oy=max(0,min(t[3],g[3])-max(t[1],g[1])+1)
        print("   recouvrement = %dx%d px (%.1f%% de la largeur du libelle)"%(ox,oy,100*ox/t[4]))
