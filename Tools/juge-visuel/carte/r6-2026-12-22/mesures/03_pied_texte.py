from m import *
def cream(im,box):
    d=im.crop(box); return sum(1 for r,g,b in d.getdata() if r>125 and g>115 and b>90 and r>=g>=b and r-b<75)
for n in 'RPGS':
    bottom={'R':2085,'P':2085,'G':2152,'S':1672}[n]
    print(n,'encre creme bande pied (105px au-dessus du bas de carte, x 100..980):',cream(IM[n],(100,bottom-140,980,bottom-25)))
print('-- ancres des 18 noms + port dans le repere 1920 (viewport y 232..1672)')
seg22=seg
for m_ in re.finditer(r'<text class="(nomq|mer-t)" x="([\d.]+)" y="([\d.]+)"[^>]*>([^<]+)<',seg22):
    _,x,y,t=m_.groups(); X,Y_=px('S',float(x),float(y)); X2,Y2=px('G',float(x),float(y))
    print(f'{t:22s} 1920:y={Y_:7.0f} {"HORS CADRE" if not 232<Y_<1672 else ""}   2400:y={Y2:6.0f}')
for l,v in [('ponts du port (haut)',13),('bateaux',14)]:
    print(l,'1920 y=',round(px('S',0,v)[1]))
