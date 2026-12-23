from lib import *
r=R(); a=A()
kr=100/r.width; ka=100/a.width
def bright(s): return lambda p: p[0]>s and p[1]>s-15
# libelles dock
for n,rb,ab in [('EMPIRE',(200,2000,360,2036),(190,1838,330,1868)),('PLUS',(830,2000,960,2036),(775,1838,870,1868))]:
    x=ink(r,rb,bright(90)); y=ink(a,ab,bright(90))
    for t,b,k,H,W in (('ref',x,kr,r.height,r.width),('jeu',y,ka,a.height,a.width)):
        print(n,t,'cx %.2f%% larg %.2f%% cap %dpx=%.2f%% centre depuis bas %.2f%%W'%((b[0]+b[2])/2*k,(b[2]-b[0])*k,b[3]-b[1],(b[3]-b[1])*k,(H-(b[1]+b[3])/2)*k))
    print(n,'couleur encre ref',med_ink if False else '')
# couleurs ronds / encres
print('rond centre ref',med(r,(272,1906,292,1926)),'jeu',med(a,(249,1752,269,1772)))
print('pointe laiton ref',med(r,(264,1989,300,1993)),'jeu',med(a,(244,1833,274,1836)))
# diametre des ronds : profil horizontal/vertical
for n,im,x0,x1,y in [('ref',r,190,372,1917),('jeu',a,170,345,1762)]:
    px=[im.getpixel((x,y)) for x in range(x0,x1)]
    d=[(x0+i,sum(abs(px[i][c]-px[i-1][c]) for c in range(3))) for i in range(1,len(px))]
    e=[x for x,v in d if v>12]; print(n,'bords rond',e[:4],e[-4:],'bg hors rond',im.getpixel((x0,y)))
print('fond dock entre ronds : ref',med(r,(375,1900,395,1930)),'jeu',med(a,(343,1747,361,1777)))
print('fond sous libelles : ref',med(r,(560,2030,600,2045)),'jeu',med(a,(520,1880,570,1900)))
for y in range(1500,1920,30): print(' profil jeu x=30 y',y,a.getpixel((30,y)))
