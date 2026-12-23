# -*- coding: utf-8 -*-
# Etiquette (inclinaison, alignement du texte), bandeau de titre, geste, chrome HUD.
# Controle positif : hauteur de capitale du sous-titre D'OU CA PART ; couleur or du geste.
from PIL import Image
BASE="/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel/"
P={"ref":BASE+"ecran_distribution/reference-1080x2102.png",
   "cap":BASE+"planches-client2-2026-12-22/E04_Distribution_1080x2400.png"}
im={}
for k,p in P.items():
    im[k]=Image.open(p).convert("RGB"); print("OUVERT %-4s %-46s %s"%(k,p.split('/')[-1],im[k].size))
def lum(v): return 0.2126*v[0]+0.7152*v[1]+0.0722*v[2]
def css(p): return round(p/3.6,1)
def med(k,x0,y0,x1,y1):
    px=im[k].load(); ch=[[],[],[]]
    for y in range(y0,y1):
        for x in range(x0,x1):
            v=px[x,y]
            for i in range(3): ch[i].append(v[i])
    return tuple(sorted(c)[len(c)//2] for c in ch)
def top_paper(k,x,y0,y1):
    px=im[k].load()
    for y in range(y0,y1):
        v=px[x,y]
        if v[0]>205 and v[1]>195 and v[2]>175: return y
    return None
def lines(k,x0,y0,x1,y1,th=150):
    "bandes de lignes de texte sombre dans une boite claire"
    px=im[k].load(); rows=[]
    for y in range(y0,y1):
        n=sum(1 for x in range(x0,x1) if lum(px[x,y])<th)
        rows.append((y,n))
    bands=[];cur=None
    for y,n in rows:
        if n>0 and cur is None: cur=[y,y,n]
        elif n>0: cur[1]=y; cur[2]=max(cur[2],n)
        elif cur is not None:
            if cur[1]-cur[0]>=4: bands.append(tuple(cur))
            cur=None
    if cur and cur[1]-cur[0]>=4: bands.append(tuple(cur))
    return bands
def inkx(k,x0,y0,x1,y1,th=150):
    px=im[k].load(); xs=[x for x in range(x0,x1) if any(lum(px[x,y])<th for y in range(y0,y1))]
    return (min(xs),max(xs)) if xs else None
def glyph_h(k,x0,y0,x1,y1,th=150):
    "hauteur d'encre de la 1re grappe de colonnes (1re lettre)"
    px=im[k].load()
    cols=[x for x in range(x0,x1) if any(lum(px[x,y])<th for y in range(y0,y1))]
    if not cols: return None
    a=cols[0]; b=a
    for x in cols:
        if x-b<=2: b=x
        else: break
    ys=[y for y in range(y0,y1) for x in range(a,b+1) if lum(px[x,y])<th]
    return (a,b,min(ys),max(ys),max(ys)-min(ys)+1)

print("\n== 5. ETIQUETTE : inclinaison (y du bord haut du papier) ==")
for k,x0,x1,y0,y1 in (("ref",60,840,660,780),("cap",120,960,760,820)):
    a=top_paper(k,x0+30,y0,y1); b=top_paper(k,x1-30,y0,y1)
    print("  %s  bord haut x=%d -> y=%s ; x=%d -> y=%s ; denivele=%s px sur %d px de large"%(k,x0+30,a,x1-30,b,(None if a is None or b is None else b-a),x1-x0-60))
print("\n== 6. ETIQUETTE : lignes de texte et alignement ==")
for k,bx0,bx1,by0,by1 in (("ref",45,855,690,850),("cap",112,968,790,906)):
    bd=lines(k,bx0,bx1-1,bx1,by1) if False else lines(k,bx0,by0,bx1,by1)
    print("  %s bandes de texte (y0,y1,max px/ligne) :"%k,bd)
    for i,(a,b,n) in enumerate(bd):
        ix=inkx(k,bx0,a,bx1,b+1)
        print("     ligne%d y=%d..%d  encre x=%s  marge G=%d px (%s CSS)  marge D=%d px (%s CSS)"%(i,a,b,ix,ix[0]-bx0,css(ix[0]-bx0),bx1-ix[1],css(bx1-ix[1])))
    g=glyph_h(k,bx0,bd[0][0],bx1,bd[0][1]+1)
    print("     1re capitale (A) x=%d..%d  hauteur=%s px (%s CSS)"%(g[0],g[1],g[4],css(g[4])))
print("\n== 7. BANDEAU DE TITRE DE ZONE ==")
def band_rows(k,x,y0,y1,th=14):
    px=im[k].load(); prev=None; out=[]
    for y in range(y0,y1):
        v=px[x,y]
        if prev is None or max(abs(v[i]-prev[i]) for i in range(3))>=th: out.append((y,v)); prev=v
    return out
print("  REF colonne x=8 :",band_rows("ref",8,400,640))
print("  CAP colonne x=8 :",band_rows("cap",8,460,760))
print("  fond bandeau REF",med("ref",600,520,660,560),"  CAP",med("cap",700,560,760,600))
print("\n== 8. GESTE (CTA) ==")
def box_gold(k,y0,y1,x0=0,x1=1080):
    px=im[k].load(); pts=[(x,y) for y in range(y0,y1) for x in range(x0,x1,2)
         if px[x,y][0]>120 and px[x,y][1]>85 and px[x,y][2]<110 and px[x,y][0]-px[x,y][2]>55]
    xs=[p[0] for p in pts]; ys=[p[1] for p in pts]
    return (min(xs),min(ys),max(xs),max(ys))
gr=box_gold("ref",1930,2070); gc=box_gold("cap",1950,2120)
print("  REF geste bbox or",gr,"-> %dx%d px (%s x %s CSS)"%(gr[2]-gr[0]+1,gr[3]-gr[1]+1,css(gr[2]-gr[0]+1),css(gr[3]-gr[1]+1)))
print("  CAP geste bbox or",gc,"-> %dx%d px (%s x %s CSS)"%(gc[2]-gc[0]+1,gc[3]-gc[1]+1,css(gc[2]-gc[0]+1),css(gc[3]-gc[1]+1)))
print("  bord or REF",med("ref",500,gr[1],560,gr[1]+3),"  CAP",med("cap",500,gc[1],560,gc[1]+3))
print("  fond geste REF",med("ref",520,gr[1]+30,580,gr[1]+60),"  CAP",med("cap",520,gc[1]+30,580,gc[1]+60))
print("\n== 9. CHROME HUD (compte a part) ==")
for k,ya,yb in (("ref",20,70),("cap",10,60)):
    g=glyph_h(k,30,ya,300,yb,th=200) if k else None
print("  ARGENT  REF",glyph_h("ref",28,20,300,70,th=999) )
