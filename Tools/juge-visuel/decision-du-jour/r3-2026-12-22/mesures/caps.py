exec(open(__file__.replace('caps.py','mesures.py')).read().split("def t(")[0])
def cap(im,box,thr=50):
    # hauteur d'encre du 1er glyphe (colonnes contigues) dans la boite
    c=im.crop(box); px=c.load(); bg=px[0,0]
    cols={x:[y for y in range(c.height) if sum(abs(px[x,y][k]-bg[k]) for k in range(3))>thr] for x in range(c.width)}
    x=next(x for x in range(c.width) if cols[x]); ys=[]
    x0=x
    while x<c.width and cols[x]: ys+=cols[x]; x+=1
    return (x-x0,max(ys)-min(ys)+1)
for n,rb,gb in [('A argent',(36,36,80,68),(36,22,70,50)),('1er chiffre',(40,72,75,125),(40,62,70,105)),('J jour',(870,36,900,72),(945,24,975,52)),('moment',(850,70,900,125),(925,62,965,102)),('C CTA',(120,1855,170,1905),(125,2000,175,2045)),('a CTA sous',(125,1928,160,1962),(78,2058,112,2092)),('P portee',(145,1436,175,1466),(140,1724,165,1752)),('T tactique',(105,920,135,948),(165,1142,195,1178)),('L libre',(815,1442,850,1476),(830,1752,860,1780)),('v small',(795,1488,822,1510),(792,1791,820,1812)),('1 jeton',(845,1310,920,1365),(845,1648,920,1700))]:
    print('%-12s (w,h) ref %s jeu %s'%(n,cap(R,rb),cap(G,gb)))
for dy in (10,30,60):
    print('sous la carte +%d ref'%dy,med(R,400,1600+dy),'jeu',med(G,400,1873+dy))
for x in (100,500,980):
    print('au-dessus panneau -20 x=%d ref'%x,med(R,x,658),'jeu',med(G,x,953))
