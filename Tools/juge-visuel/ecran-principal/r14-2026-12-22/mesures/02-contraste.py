from lib import *
# contraste encre/fond : encre = pixels clairs ; fond = anneau a 4-7 px de l'encre
def contraste(im,box,seuil):
    c=im.crop(box); W,H=c.size
    m=Image.new('L',(W,H)); m.putdata([255 if min(p)>seuil[0] and p[0]>seuil[1] else 0 for p in c.getdata()])
    near=m.filter(ImageFilter.MaxFilter(7)); far=m.filter(ImageFilter.MaxFilter(15))
    px=list(c.getdata()); md=list(m.getdata()); n=list(near.getdata()); f=list(far.getdata())
    E=[p for p,k in zip(px,md) if k]; F=[p for p,a,b in zip(px,n,f) if b and not a]
    Ec=tuple(int(st.median(p[i] for p in E)) for i in range(3))
    Fl=sorted(F,key=L); Fm=Fl[len(Fl)//2]; F90=Fl[int(len(Fl)*.9)]
    bb=m.getbbox()
    return Ec,Fm,cr(Ec,Fm),F90,cr(Ec,F90),(bb[0]+box[0],bb[1]+box[1],bb[2]+box[0],bb[3]+box[1])
a=A()
for n,box,s in [('Labo',(455,560,530,595),(180,180)),('Commerce-ecran',(185,658,410,695),(180,180)),('Coin de vente',(485,722,668,757),(180,180)),
 ('Reserve',(748,630,860,665),(180,180)),('Planque',(850,686,962,720),(180,180)),('La Lisiere',(10,238,115,261),(130,160)),('Acheter',(50,300,480,343),(150,180)),
 ('EMPIRE',(200,1838,320,1868),(90,130)),('PLUS',(775,1838,870,1868),(90,130))]:
    E,F,c,F9,c9,bb=contraste(a,box,s)
    print(f'{n:15s} encre {E} fond med {F} {c:.2f}:1 | fond p90 {F9} {c9:.2f}:1 | bbox {bb} h={bb[3]-bb[1]}')
print('controle positif noir/blanc',round(cr((0,0,0),(255,255,255)),2),'negatif meme couleur',round(cr((90,90,90),(90,90,90)),2))
