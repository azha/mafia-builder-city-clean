"""Bords carte / CTA / jeton / panneau. Contrôle positif : diamètre du jeton."""
from lib import *
R,A=load()
def runs(im,line,axis,a,b,pred):
    r=[v for v in range(a,b) if pred(im.getpixel((v,line) if axis=='x' else (line,v)))]
    return (r[0],r[-1]+1) if r else None
print('carte x (ligne mi-carte) ref',runs(R,1340,'x',40,760,cream),'jeu',runs(A,1600,'x',40,760,cream))
print('carte y (x=400) ref',runs(R,400,'y',800,1620,cream),'jeu',runs(A,400,'y',1050,1875,cream))
g=lambda p:p[0]>140 and p[1]>95 and p[2]<p[1]-20 and p[0]>p[1]
print('jeton x ref',runs(R,1342,'x',760,1010,g),'jeu',runs(A,1656,'x',760,1010,g))
print('jeton y ref',runs(R,882,'y',1240,1430,g),'jeu',runs(A,882,'y',1555,1740,g))
brd=lambda p:p[0]>85 and p[1]>55 and p[2]<60
print('CTA x ref',runs(R,1925,'x',10,1075,brd),'jeu',runs(A,2003,'x',10,1075,brd))
print('CTA y (x=300) ref',runs(R,300,'y',1790,2075,brd),'jeu',runs(A,300,'y',1865,2150,brd))
go=lambda p:abs(p[0]-176)<8 and abs(p[1]-141)<8 and abs(p[2]-62)<8
print('filet or haut ref',runs(R,540,'y',650,710,go),'jeu',runs(A,540,'y',920,970,go))
print('filet or (bords arc) : dernière ligne or à x<=20')
for n,im,top in (('ref',R,677),('jeu',A,943)):
    for dy in (0,20,40,60,80,85,90,100):
        xs=[x for x in range(0,200) if g(im.getpixel((x,top+dy)))]
        print(n,'dy',dy,'or x',(xs[0],xs[-1]) if xs else None,'n',len(xs))
