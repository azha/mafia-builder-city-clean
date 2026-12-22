from m import *
# encre creme seule (ecarte les points de lumiere or/teal), composantes >= 25 px
def comps(im):
    W,H=im.size; a=im.load(); ok=lambda p:p[0]>120 and 8<=p[0]-p[2]<=62 and p[0]>=p[1]>=p[2]
    seen=set(); out=[]
    for y in range(H):
        for x in range(W):
            if (x,y) not in seen and ok(a[x,y]):
                st_=[(x,y)]; seen.add((x,y)); c=[]
                while st_:
                    i,j=st_.pop(); c.append((i,j))
                    for di in(-1,0,1):
                        for dj in(-1,0,1):
                            q=(i+di,j+dj)
                            if 0<=q[0]<W and 0<=q[1]<H and q not in seen and ok(a[q]): seen.add(q); st_.append(q)
                if len(c)>=25: out.append(c)
    return out
tiles=[]
for m_ in re.finditer(r'<text class="nomq" x="([\d.]+)" y="([\d.]+)" transform="rotate\((-?\d+) [\d.]+ [\d.]+\)">([^<]+)<',seg):
    u,v,a,t=float(m_.group(1)),float(m_.group(2)),float(m_.group(3)),m_.group(4)
    if t=='LA LISIÈRE': continue
    res={}
    for n in 'RG':
        k=F[n][0];x,y=px(n,u,v); r=260
        c=IM[n].crop((int(x)-r,int(y)-r,int(x)+r,int(y)+r)).rotate(a,Image.BICUBIC,center=(x-int(x)+r,y-int(y)+r))
        # bande: capitales entre la ligne de base et -0.9 corps
        half=(len(t)*6.9*k/2)*1.05
        band=c.crop((int(r-half),int(r-7*k),int(r+half),int(r+1.5*k)))
        cc=[q for q in comps(band) if (max(j for i,j in q)-min(j for i,j in q))>=9]
        if not cc: res[n]=None; continue
        x0=min(i for q in cc for i,j in q); x1=max(i for q in cc for i,j in q)
        hs=sorted(max(j for i,j in q)-min(j for i,j in q)+1 for q in cc)
        res[n]=(x1-x0+1, hs[len(hs)//2], len(cc))
        tiles.append(band)
    R_,G_=res['R'],res['G']
    if R_ and G_: print(f'{t:20s} chasse ref {R_[0]} jeu {G_[0]} ({(G_[0]/R_[0]-1)*100:+.0f}%) | cap mediane ref {R_[1]} jeu {G_[1]} | composantes {R_[2]}/{G_[2]}')
    else: print(t,res)
W=max(i.width for i in tiles); o_=Image.new('RGB',(W,sum(i.height+4 for i in tiles)),(255,0,255)); y=0
for i in tiles: o_.paste(i,(0,y)); y+=i.height+4
o_.save(D+'/mesures/z-bandes.png')
