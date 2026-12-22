"""Ombre de la carte (profils), feutre (texture, couleurs). Repère : offsets par rapport au bord de la carte.
Contrôle positif : crème de carte et or du filet. Contrôle négatif : écart-type ref (rayé) vs zone crème."""
from lib import *
from PIL import ImageStat
R,A=load()
print('créme carte',med(R,400,1000),med(A,400,1300),'filet or',med(R,540,681),med(A,540,948))
print('PROFIL gauche de la carte, à mi-hauteur : (dist px du bord crème, ref, jeu)')
for d in (8,15,25,40,55,70,82):
    a=med(R,90-d,1216,3);b=med(A,92-d,1468,3);print(d,a,b,'L',round(sum(a)/3),round(sum(b)/3))
print('PROFIL droite de la carte')
for d in (8,20,40,60,90,130,200):
    a=med(R,717+d,1100,3);b=med(A,717+d,1350,3);print(d,a,b,'L',round(sum(a)/3),round(sum(b)/3))
print('SOUS la carte (x=400), dist du bas de carte')
for d in (6,10,14,18):
    a=med(R,400,1594+d,2);b=med(A,400,1845+d,2);print(d,a,b,'L',round(sum(a)/3),round(sum(b)/3))
print('BORDS VERTICAUX sous la carte (y jeu=1862) : L à x=',end='')
for x in (85,90,93,96,99,105,400,722,727,731,735,745): print(x,round(sum(med(A,x,1862,1))/3),end='; ')
print('\nmême lignes ref (y=1612)',[round(sum(med(R,x,1612,1))/3) for x in (85,90,96,105,400,722,731,745)])
def saut(im,y,x0,x1):
    v=[sum(med(im,x,y,0))/3 for x in range(x0,x1)];return max(abs(v[i+1]-v[i]) for i in range(len(v)-1))
print('plus grand saut 1 px autour du bord gauche : jeu',saut(A,1866,85,110),'ref',saut(R,1612,85,110))
print('FEUTRE couleurs (x, dy depuis haut panneau)')
for x,dy in ((30,200),(30,500),(30,800),(540,40),(880,250),(880,450),(1050,500),(30,1050)):
    a=med(R,x,677+dy,5);b=med(A,x,943+dy,5);print((x,dy),a,b,'d',[b[i]-a[i] for i in range(3)])
def hf(im,box):
    g=im.crop(box).convert('L');w,h=g.size;p=g.load()
    s=[abs(p[x,y]-(p[x-5,y]+p[x+5,y])/2) for y in range(h) for x in range(5,w-5)]
    return round(sum(s)/len(s),3)
print('TEXTURE (résidu moyen à ±5 px) zone nue droite du feutre : ref',hf(R,(800,900,1040,1200)),'jeu',hf(A,(800,1160,1040,1460)))
print('TEXTURE contrôle aplat crème : ref',hf(R,(250,900,550,1000)),'jeu',hf(A,(250,1160,550,1260)))
