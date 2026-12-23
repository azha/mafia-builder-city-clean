from lib import *
a=A(); b=B(); r=R()
# boite du bouton
px=a.load()
def cible(p): return abs(p[0]-13)<6 and abs(p[1]-22)<6 and abs(p[2]-34)<6
xs=[x for x in range(0,700) if cible(px[x,360])]; ys=[y for y in range(250,400) if cible(px[40,y])]
print('bouton x',xs[0],xs[-1],'y',ys[0],ys[-1],'-> marge g %.2f%% larg %.2f%% haut %.2f%%'%(xs[0]/10.8,(xs[-1]-xs[0])/10.8,(ys[-1]-ys[0])/10.8))
print('bouton fond',med(a,(30,345,60,360)),'bord',px[14,320],px[15,320])
print('canon .btn.ligne fond',med(r,(445,1700,465,1720)),'bord',r.getpixel((432,1676)),r.getpixel((433,1676)))
t=ink(r,(450,1650,730,1700),lambda p:p[0]>150); print('BLANCHIR cap',t[3]-t[1],'px = %.2f%%W'%((t[3]-t[1])/11.76))
t=ink(r,(340,1395,850,1440),lambda p:p[0]>120); print('sous-titre fiche cap',t[3]-t[1],'= %.2f%%W'%((t[3]-t[1])/11.76))
print('La Lisiere : cap L (jeu 1920)')
t=ink(a,(13,240,24,262),lambda p:p[0]>130); print('  L h=%dpx = %.2f%%W = %.1f px CSS'%(t[3]-t[1],(t[3]-t[1])/10.8,(t[3]-t[1])/(1080/392)))
# hexagones et badges
def bbox_col(im,box,f): return ink(im,box,f)
h=ink(a,(440,355,545,460),lambda p:p[1]>170 and p[0]<110); print('hexagone turquoise',h,(h[2]-h[0],h[3]-h[1]))
h=ink(a,(865,500,945,585),lambda p:p[2]>200 and p[0]>150 and p[1]<190); print('hexagone mauve',h,(h[2]-h[0],h[3]-h[1]))
for n,box in [('badge Commerce',(280,628,314,660)),('badge Labo',(474,528,508,560)),('mini badge Labo',(468,510,488,531))]:
    t=ink(a,box,lambda p:max(p)<40 or (p[0]>140 and p[2]<90)); print(n,t,'taille',(t[2]-t[0],t[3]-t[1]),'= %.1f px CSS'%((t[2]-t[0])/(1080/392)))
# blocs gris et nuages (capture 2400, zone haute)
for n,box in [('bloc gris central',(580,330,780,460)),('bloc gris droite',(1000,450,1070,560))]:
    s=ImageStat.Stat(b.crop(box)); print(n,'moy',[int(v) for v in s.mean],'ecart-type',[round(v,1) for v in s.stddev])
s=ImageStat.Stat(b.crop((480,1150,620,1250))); print('controle : toit texture ecart-type',[round(v,1) for v in s.stddev])
def nuage(p): return p[2]>225 and p[1]>215 and p[0]>190
m=sum(nuage(p) for p in b.crop((0,370,1080,600)).getdata()); print('pixels nuage blanc 2400 y370-600:',m,'= %.2f%% de l ecran'%(m/(1080*2400)*100))
# controle positif chrome
print('CP barre hauteur : ref %.2f%%W jeu %.2f%%W'%(157/11.76,142/10.8))
print('CP creme JOUR/Aube ref',ink(r,(960,75,1140,120),lambda p:p[0]>200),'jeu',ink(a,(920,60,1050,105),lambda p:p[0]>200))
