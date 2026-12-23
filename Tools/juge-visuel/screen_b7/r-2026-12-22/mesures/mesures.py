#!/usr/bin/env python3
# boîtes (lignes de bord), aplats (médiane) et encre des textes, maquette vs capture 1080x2400
import os
from PIL import Image
M=os.path.dirname(os.path.abspath(__file__)); P=os.path.join(M,'../../../planches-client2-2026-12-22')
def op(p):
    im=Image.open(p).convert('RGB'); print('lu',os.path.basename(p),im.size); return im
pairs={v:(op(f'{M}/cadre-{i}.png'),op(f'{P}/E12_Dossier_{v}_1080x2400.png'),op(f'{P}/E12_Dossier_{v}_1080x1920.png')) for v,i in (('Vide',135),('Pistes',150),('Acteurs',151))}
def bords(im,x=56):
    # rangées où la colonne x est un trait de bord (bleu-gris ou or)
    r=[];run=None
    for y in range(300,im.height):
        p=im.getpixel((x,y)); b=(30<=p[0]<=55 and 40<=p[1]<=65 and 55<=p[2]<=85) or (p[0]>130 and p[1]>100 and p[2]<100)
        if b and run is None: run=y
        if not b and run is not None:
            if y-run<=12: r.append((run,y-run))
            run=None
    return r
def med(im,x,y,d=4):
    px=[im.getpixel((i,j)) for i in range(x-d,x+d) for j in range(y-d,y+d)]
    return tuple(sorted(c[k] for c in px)[len(px)//2] for k in range(3))
def encre(im,box,seuil=45):
    c=im.crop(box); bg=c.getpixel((1,1))
    m=Image.new('L',c.size); m.putdata([255 if max(abs(a-b) for a,b in zip(p,bg))>seuil else 0 for p in c.getdata()])
    b=m.getbbox(); return None if not b else (b[0]+box[0],b[1]+box[1],b[2]-b[0],b[3]-b[1])
for v,(r,j,k) in pairs.items():
    for n,im in (('ref',r),('2400',j),('1920',k)): print(v,n,'bords x=56 (y,ép):',bords(im))
r,j,_=pairs['Vide']
print('--- aplats / encres, Vide (dy capture = +70 à +112)')
def cmpc(n,a,b):
    A=med(r,*a);B=med(j,*b); print(f'{n:28s} ref {A} jeu {B} delta max {max(abs(x-y) for x,y in zip(A,B))}')
cmpc('fond panneau central',(120,1000),(120,1120))
cmpc('fond carte note',(900,1860),(900,1885))
cmpc('fond bloc titre',(100,520),(100,590))
cmpc('fond compteur 2',(400,700),(400,800))
cmpc('filet or sous titre',(540,643),(540,731))
def ink(n,a,b,s=60):
    A=encre(r,a,s);B=encre(j,b,s); print(f'{n:28s} ref (x,y,l,h) {A} jeu {B}')
ink('titre Le dossier',(200,500,880,572),(200,578,880,658))
ink('sous-titre',(200,580,880,615),(200,664,880,705))
ink('chiffre 00 compteur 2',(440,685,640,745),(440,795,640,860))
ink('libellé FRANCHIES',(420,750,660,785),(420,860,660,900))
ink('surtitre carte',(70,1845,660,1880),(70,1870,660,1900))
ink('titre carte',(70,1885,800,1945),(70,1910,800,1975))
ink('corps carte 1re ligne',(88,1953,1000,1980),(88,1978,1000,2001))
ink('corps carte (3 lignes)',(70,1953,1000,2060),(70,1978,1000,2075))
ink('italique vide',(100,1230,980,1380),(100,1320,980,1440),30)
for n,x in (('cyan 00',0),):
    for t,im,b in (('ref',r,(150,690,230,740)),('jeu',j,(150,800,230,855))):
        c=im.crop(b); print('couleur max chiffre',t,max(c.getdata(),key=sum))
for t,im,y in (('ref',r,700),('jeu',j,790)):
    print('halo compteur 2 (fond à 12px/60px du bord)',t,med(im,390,y),med(im,430,y+10))
a=pairs['Acteurs']
for t,im,box in (('ref 151',a[0],None),('jeu 2400',a[1],None)):
    y0,y1=(880,940) if t.startswith('ref') else (1000,1070)
    print('RENSEIGNEMENT',t,'encre',encre(im,(720,y0,970,y1),90) )
