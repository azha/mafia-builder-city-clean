exec(open(__file__.replace('geo.py','mesures.py')).read().split("def t(")[0])
from collections import deque
def comp(im,seed,tol=60):
    px=im.load(); c=px[seed]; q=deque([seed]); s={seed}
    while q:
        x,y=q.popleft()
        for n in ((x+1,y),(x-1,y),(x,y+1),(x,y-1)):
            if 0<=n[0]<im.width and 0<=n[1]<im.height and n not in s and sum(abs(px[n][k]-c[k]) for k in range(3))<tol:
                s.add(n); q.append(n)
    xs=[a for a,b in s]; ys=[b for a,b in s]
    return (min(xs),min(ys),max(xs)+1,max(ys)+1),'w=%d h=%d'%(max(xs)-min(xs)+1,max(ys)-min(ys)+1)
def near(p,c,t): return sum(abs(p[k]-c[k]) for k in range(3))<t
def gold_run(im,x,y0,y1,test):
    ys=[y for y in range(y0,y1) if test(im.getpixel((x,y)))]
    return (ys[0],ys[-1]+1,ys[-1]-ys[0]+1) if ys else None
cta=lambda p:p[0]>95 and p[0]>p[2]+50 and p[1]>70
print('CTA y ref',gold_run(R,80,1790,2070,cta),' jeu',gold_run(G,70,1945,2150,cta))
def xr(im,y,test):
    xs=[x for x in range(im.width) if test(im.getpixel((x,y)))]; return (xs[0],xs[-1]+1,xs[-1]-xs[0]+1)
print('CTA x ref',xr(R,1850,cta),' jeu',xr(G,1990,cta))
cream=lambda p:p[0]>190 and p[1]>170 and p[2]>130
print('carte x (y centre) ref',xr(R,1250,cream),' jeu',xr(G,1550,cream))
print('pastille pip plein ref',comp(R,(168,1492)),' jeu',comp(G,(171,1775)))
print('cachet ref',comp(R,(635,845),130),' jeu',comp(G,(635,1108),130))
# lettre C initiale du titre
def letter(im,box):
    c=im.crop(box); px=c.load()
    pts=[(x,y) for x in range(c.width) for y in range(c.height) if px[x,y][0]>170 and px[x,y][2]<160]
    xs=[a for a,b in pts]; ys=[b for a,b in pts]; return (box[0]+min(xs),box[1]+min(ys),box[0]+max(xs)+1,box[1]+max(ys)+1),'w=%d h=%d'%(max(xs)-min(xs)+1,max(ys)-min(ys)+1)
print('C titre ref',letter(R,(110,735,148,790)),' jeu',letter(G,(45,1015,85,1070)))
# lisere gold du manometre
g=lambda p:p[0]>130 and 100<p[1]<190 and p[2]<110 and p[0]-p[2]>60
for n,im,y in (('ref',R,121),('jeu',G,110)):
    xs=[x for x in range(380,700) if g(im.getpixel((x,y)))]; print('mano anneau',n,'x',xs[0],xs[-1]+1,'d=',xs[-1]-xs[0]+1)
# cachet / titre : pixels or du titre dans la boite du cachet
red=lambda p:p[0]>100 and p[1]<80 and p[2]<60
for n,im,b in (('ref',R,(610,735,745,800)),('jeu',G,(610,1020,745,1062))):
    rows=[y for y in range(b[1],b[1]+80) for x in range(b[0],b[2]) if red(im.getpixel((x,y)))]
    print(n,'haut du cachet y=',min(rows))
print('HUD fond (x=300,y=12/100/135) ref',[med(R,300,y) for y in (12,100,135,170)],' jeu',[med(G,300,y) for y in (12,100,135,170)])
print('scene (900,400) ref',med(R,900,400),'jeu',med(G,900,400+0))
