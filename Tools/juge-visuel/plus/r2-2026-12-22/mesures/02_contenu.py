from commun import *
r,a,b=load(R),load(A),load(B)
def bandes(im,pred,x0,x1,y0,y1,frac):
    out=[];s=None
    for y in range(y0,y1):
        row=im.crop((x0,y,x1,y+1)).getdata()
        ok=sum(pred(p) for p in row)>=frac*(x1-x0)
        if ok and s is None:s=y
        if not ok and s is not None: out.append((s,y-1,y-s));s=None
    if s is not None: out.append((s,y1-1,y1-s))
    return out
creme=lambda p:p[0]>195 and p[1]>185 and p[2]>140 and p[0]-p[2]>25
marine=lambda p:abs(p[0]-17)<=4 and abs(p[1]-21)<=4 and abs(p[2]-34)<=5
print('ref cartes creme',bandes(r,creme,70,1010,450,2060,0.5))
for n,im,h in (('1920',a,1665),('2400',b,2150)):
    print(n,'boutons marine',[t for t in bandes(im,marine,40,530,460,h,0.6) if t[2]>10])
    print(n,'creme',bandes(im,creme,0,1080,400,h,0.3))
# zone vide au-dessus du menu
for n,im,y1 in (('1920',a,404),('2400',b,461)):
    c=im.crop((0,234,1080,y1-30)); e=c.getextrema(); print(n,'zone 234-',y1-30,'extrema RGB',e,'hauteur',y1-232)
def extent(im,box,thr=40):
    bg=med(im,box); c=im.crop(box); W,H=c.size; px=c.load()
    xs=[x for x in range(W) for y in range(H) if sum(abs(px[x,y][i]-bg[i]) for i in range(3))>thr]
    ys=[y for x in range(W) for y in range(H) if sum(abs(px[x,y][i]-bg[i]) for i in range(3))>thr]
    ink=[px[x,y] for x in range(W) for y in range(H) if sum(abs(px[x,y][i]-bg[i]) for i in range(3))>thr]
    top=max(ink,key=lambda p:abs(lum(p)-lum(bg)))
    print('  bbox',(box[0]+min(xs),box[1]+min(ys),box[0]+max(xs),box[1]+max(ys)),'h',max(ys)-min(ys)+1,'fond',bg,'encre',top,'CR %.2f'%cr(top,bg))
print('texte: ref section LA VILLE');extent(r,(70,1178,400,1215))
print('ref titre carte L (Le zinc)');extent(r,(215,1550,260,1595))
print('ref sous-titre');extent(r,(215,1600,600,1640))
print('cap section VOUS');extent(a,(30,1368,300,1398))
print('cap section CE QUI SE DIT');extent(a,(30,933,300,962))
print('cap section VOS JOURNEES (sur bois)');extent(a,(30,422,300,453))
print('cap libelle L (LA LOI)');extent(a,(240,1212,330,1248))
print('cap onglet EMPIRE');extent(a,(190,1835,330,1872))
