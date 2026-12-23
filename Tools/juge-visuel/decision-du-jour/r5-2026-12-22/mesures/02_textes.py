"""Boîtes d'encre et hauteurs. Contrôle positif : ruban 'CE QUI PÈSE LE PLUS' (même chaîne)."""
from lib import *
R,A=load()
def show(n,rb,jb,pr,pj=None):
    a=bbox(R,rb,pr);b=bbox(A,jb,pj or pr)
    f=lambda q:None if q is None else f'x{q[0]}-{q[2]} y{q[1]}-{q[3]} l={q[2]-q[0]} h={q[3]-q[1]}'
    print(f'{n:14} ref {f(a)} | jeu {f(b)}')
show('ruban',(60,735,1020,790),(30,988,1060,1040),gold)
show('ruban PLUS',(60,735,715,790),(30,988,645,1040),gold)
show('cap C ruban',(100,735,150,790),(40,988,85,1040),gold)
show('cta titre',(60,1850,1020,1905),(60,1960,1020,2007),lambda p:p[0]<80 and p[2]<40)
show('cta cap L',(130,1850,165,1905),(135,1960,175,2007),lambda p:p[0]<80 and p[2]<40)
sub=lambda p:p[0]<125 and p[1]<100 and p[2]<50
show('cta sous-t1',(70,1925,1010,1963),(70,2018,1010,2050),sub)
show('cta sous-t2',(70,1970,1010,2008),(70,2050,1010,2080),sub)
ink=lambda p:p[0]<110 and p[1]<85 and p[2]<60
show('carte titre',(130,1030,670,1290),(130,1355,670,1490),ink)
show('titre cap D',(195,1040,250,1100),(170,1365,225,1420),ink)
red=lambda p:p[0]>100 and p[1]<150 and p[0]-p[1]>40
show('coin losange',(150,870,210,918),(130,1125,200,1175),red)
show('TACTIQUE',(108,920,252,950),(105,1182,230,1210),red)
g=lambda p:sum(p)<420
show('PORTEE',(140,1438,275,1466),(135,1706,285,1735),g)
show('moderee',(125,1515,295,1560),(125,1775,295,1812),g)
show('URGENCE',(530,1428,690,1456),(520,1690,695,1722),g)
show('faible',(550,1505,680,1548),(540,1760,670,1797),g)
show('pip1',(150,1475,188,1510),(157,1742,186,1770),red)
show('pip u1',(553,1464,589,1500),(555,1728,586,1757),red)
show('chiffre 1',(850,1315,910,1370),(850,1630,910,1680),ink)
show('LIBRE',(780,1440,990,1475),(780,1736,990,1766),gold)
desc=lambda p:p[1]>105 and p[0]>95
show('desc l1',(770,1485,995,1509),(760,1770,1000,1794),desc)
show('desc l3',(770,1540,995,1565),(760,1822,1000,1850),desc)
