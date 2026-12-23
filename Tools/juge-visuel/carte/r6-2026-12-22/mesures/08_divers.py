from m import *
def box(im,b,test):
    c=im.crop(b); p=[(x,y) for y in range(c.height) for x in range(c.width) if test(c.getpixel((x,y)))]
    xs,ys=zip(*p); return (min(xs)+b[0],min(ys)+b[1],max(xs)+b[0]+1,max(ys)+b[1]+1,'w',max(xs)-min(xs)+1,'h',max(ys)-min(ys)+1)
blue=lambda p:p[2]>165 and p[1]>150 and p[0]>110
print('LE THRENNY ref',box(R,(380,1110,700,1165),blue),'jeu',box(G,(390,1145,700,1200),blue))
sea=lambda p:p[1]>75 and p[2]>85 and p[0]>55
print('LE PORT ref',box(R,(750,250,950,288),sea),'jeu',box(G,(760,265,950,302),sea))
for l,u,v in [('avenue or (spine)',150,(656-219)/3.59)]:
    for n in 'RG':
        x,y=px(n,u,v); col=max((IM[n].getpixel((int(x),int(y)+d)) for d in range(-8,9)),key=lambda p:p[0]+p[1]-p[2]); print(l,n,col)
print('fond carte haut: ref',med(C,1000,1700),' jeu',med(Z,1000,1815))
# fantomes sous la carte 1920 : zone sans texte de la carte (entre description et tampon)
for n,im,b in [('jeu1920',Y,(520,1484,665,1530)),('jeu2400',Z,(510,1765+205,665,2010)),('ref',C,(580,1910,635,2040))]:
    d=sorted(im.crop(b).getdata(),key=sum); bg=d[len(d)//2]; hi=d[int(len(d)*.97)]
    print(n,b,'fond',bg,'fantome p97',hi,'ecart de luma',round((sum(hi)-sum(bg))/3),'| creme-2 contre fantome',round(cr((185,173,146),hi),2),'contre fond',round(cr((185,173,146),bg),2))
im=Y.crop((0,1300,1080,1660)); im.save('z-card1920.png')
print('pastille Chaleur: largeur/hauteur', box(G,(5,2095,230,2150),lambda p:40<p[0]<90 and 45<p[1]<95 and 55<p[2]<110))
