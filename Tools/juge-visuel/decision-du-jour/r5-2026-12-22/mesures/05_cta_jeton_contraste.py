"""Relief du CTA, ombres de texte, couleurs et contrastes. Contrôle positif : dégradé du CTA."""
from lib import *
R,A=load()
print('CTA dégradé (x=80) : (fraction, ref, jeu)')
for f in (0.08,0.3,0.55,0.8,0.93):
    a=med(R,80,int(1802+252*f),3);b=med(A,80,int(1878+252*f),3);print(f,a,b)
for dy in (2,4,5,6,8,12): print('CTA haut +%d'%dy,med(R,300,1802+dy,0),med(A,300,1878+dy,0))
for dy in (-12,-9,-7,-5,-3): print('CTA bas %d'%dy,med(R,300,2054+dy,0),med(A,300,2130+dy,0))
for dy in (4,10,20): print('sous CTA +%d'%dy,med(R,300,2054+dy,1),med(A,300,2130+dy,1))
def count(im,box,pred):
    p=im.crop(box).getdata();return sum(1 for c in p if pred(c))
hi=lambda p:p[0]>205 and p[1]>185 and p[2]>130
print('rehaut clair sous le titre CTA (px)',count(R,(130,1890,950,1902),hi),count(A,(130,1994,950,2006),hi))
sh=lambda p:sum(p)<90
print('ombre sombre sous le ruban (px)',count(R,(110,740,970,790),sh),count(A,(40,985,1040,1040),sh))
def ink(im,box,key):
    return sorted(im.crop(box).getdata(),key=key)
def fg_bg(im,box,light=True):
    d=ink(im,box,lum);n=len(d)
    bg=d[n//2];fg=d[int(n*0.96)] if light else d[int(n*0.04)]
    return fg,bg,round(cr(fg,bg),2)
for n,rb,jb,l in (('ruban',(120,748,950,776),(55,998,1025,1026),True),
 ('desc jeton',(810,1489,955,1506),(805,1773,958,1791),True),('LIBRE',(830,1447,930,1468),(840,1741,925,1760),True),
 ('cta sous-titre',(140,1937,940,1955),(95,2026,988,2045),False),('cta titre',(140,1863,935,1895),(145,1967,935,1999),False),
 ('TACTIQUE',(117,927,240,942),(111,1191,216,1204),False),('PORTEE',(155,1442,255,1460),(150,1710,263,1730),False),('URGENCE',(546,1433,670,1449),(534,1696,678,1715),False)):
    print(n,'ref',fg_bg(R,rb,l),'jeu',fg_bg(A,jb,l))
print('onglets : écart max de luminance DANS les 4 médaillons (cercle r=40) ')
for cx in (259,446,633,821):
    g=A.crop((cx-28,2243-28,cx+28,2243+28)).convert('L');print(cx,g.getextrema())
print('1920, idem',[A.load() and Image.open('captures/decision-1080x1920.png').convert('L').crop((cx-28,1735,cx+28,1791)).getextrema() for cx in (259,446,633,821)])
print('trait parasite bandeau : boîte gris neutre x<80',bbox(A,(0,45,80,90),lambda p:abs(p[0]-p[1])<12 and 50<p[0]<130 and abs(p[2]-p[1])<14))
