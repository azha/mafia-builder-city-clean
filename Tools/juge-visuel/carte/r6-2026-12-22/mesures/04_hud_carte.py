from m import *
def ink(im,box,test):
    c=im.crop(box); pts=[(x,y) for y in range(c.height) for x in range(c.width) if test(c.getpixel((x,y)))]
    if not pts: return None
    xs,ys=zip(*pts); return (min(xs)+box[0],min(ys)+box[1],max(xs)+box[0]+1,max(ys)+box[1]+1)
gold=lambda p:p[0]>150 and p[1]>110 and p[2]<150 and p[0]-p[2]>60
cream=lambda p:p[0]>110 and p[1]>100 and p[2]>80 and p[0]>=p[2]
def pr(l,a,b): print(f'{l:28s} ref {a} h={a and a[3]-a[1]} | jeu {b} h={b and b[3]-b[1]}')
pr('montant (or)',ink(R,(40,70,330,135),gold),ink(G,(40,62,330,110),gold))
pr('ARGENT (lib)',ink(R,(40,30,300,70),cream),ink(G,(40,20,300,55),cream))
pr('JOUR (lib)',ink(R,(780,30,1040,70),cream),ink(G,(780,20,1040,52),cream))
pr('Nuit/Aube (val)',ink(R,(780,72,1040,135),cream),ink(G,(780,62,1040,110),cream))
pr('mano val',ink(R,(460,133,620,170),cream),ink(G,(470,121,610,150),cream))
pr('mano lib CHALEUR',ink(R,(455,171,625,195),cream),ink(G,(470,155,610,180),cream))
pr('anneau laiton',ink(R,(420,10,660,235),gold),ink(G,(420,0,660,212),gold))
print('artefact gris sous ARGENT (boite des pixels gris (50..100) x<85):',ink(G,(5,45,90,90),lambda p:max(p)-min(p)<18 and 45<p[0]<110))
print('filet or y=141 jeu:',[G.getpixel((x,141)) for x in (20,200,400,700,1000)],' ref meme hauteur relative:',[R.getpixel((x,150)) for x in (20,200,400,700,1000)])
print('losange sous la jauge (540,223):',G.getpixel((540,223)))
print('bas de bandeau: ref 219  jeu 232 ; fond bandeau ref',med(R,330,60),med(R,750,190),' jeu',med(G,330,60),med(G,750,190))
print('-- carte de pied')
def card(n):
    im=IM[n]; bot={'C':2100,'Z':2152,'Y':1672}[n]
    border=lambda p: 55<p[0]<140 and 45<p[1]<125 and p[2]<95 and p[0]>p[2]
    col=[y for y in range(bot-700,bot) if border(im.getpixel((540,y)))]
    row=[x for x in range(0,1080) if border(im.getpixel((x,(col[0]+col[-1])//2)))]
    return (row[0],col[0],row[-1]+1,col[-1]+1)
B={n:card(n) for n in 'CZY'}
for n,b in B.items(): print(n,'bbox',b,'w',b[2]-b[0],'h',b[3]-b[1],'marge bas',{'C':2085,'Z':2152,'Y':1672}[n]-b[3])
pr('titre ligne1',ink(C,(60,1710,620,1785),gold),ink(Z,(60,1820,620,1885),gold))
pr('titre ligne2',ink(C,(60,1790,620,1860),gold),ink(Z,(60,1882,620,1940),gold))
desc=lambda p:p[0]>110 and p[1]>100 and p[2]>80 and p[0]>=p[2]
pr('desc ligne1',ink(C,(72,1868,630,1903),desc),ink(Z,(66,1942,630,1977),desc))
pr('desc ligne2',ink(C,(72,1907,630,1943),desc),ink(Z,(66,1978,630,2012),desc))
pr('ENTRER',ink(C,(660,1815,990,1878),gold),ink(Z,(695,1910,985,1965),gold))
pr('dans le district',ink(C,(665,1885,985,1925),desc),ink(Z,(700,1963,975,1992),desc))
print('-- translucidite: fond de la carte hors texte (bande entre texte et bord bas / a droite)')
for n,box in [('C',(620,1975,1020,2045)),('Z',(650,2045,1020,2100)),('Y',(650,1565,1020,1620))]:
    d=list(IM[n].crop(box).getdata()); L=[sum(p)/3 for p in d]
    q=sorted(d,key=sum); print(n,'fond med',q[len(q)//2],'p99.5',q[int(len(q)*.995)],'max',q[-1])
for n,box in [('Y',(555,1488,880,1528)),('Y',(40,1488,190,1540)),('C',(40,1700,70,1760))]:
    d=sorted(IM[n].crop(box).getdata(),key=sum); print(n,box,'med',d[len(d)//2],'p90',d[int(len(d)*.9)],'p99',d[int(len(d)*.99)])
# contraste texte desc contre encre fantome
ink_=(185,173,146); gh=sorted(Y.crop((555,1488,880,1528)).getdata(),key=sum)[int(325*40*.93)]
print('creme-2 contre fantome PONT-GRIS',gh,'contraste',round(cr(ink_,gh),2),'| contre fond',round(cr(ink_,(16,14,28)),2))
print('pastille Chaleur: fond',med(G,30,2121),'bbox',ink(G,(0,2095,230,2145),lambda p:p[0]>45 and p[2]>60),'contraste blanc',round(cr((255,255,255),med(G,30,2121)),2))
