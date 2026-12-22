# encre des libelles (blanc) et disques (contour noir + or) sur la capture 1920
from commun import *
b=ouvre('b'); px=b.load()
def bbox(box,test):
    pts=[(x,y) for x in range(box[0],box[2]) for y in range(box[1],box[3]) if test(px[x,y])]
    if not pts: return None
    return (min(p[0] for p in pts),min(p[1] for p in pts),max(p[0] for p in pts)+1,max(p[1] for p in pts)+1),len(pts)
blanc=lambda c:min(c)>200 and max(c)-min(c)<30
disque=lambda c:max(c)<35 or (c[0]>150 and c[1]>100 and c[2]<90)
# fenetres (texte, disque)
F={'Commerce-ecran':((185,638,410,668),(284,632,310,656)),'Labo':((455,536,530,566),(478,531,504,557)),
'Coin de vente':((488,700,668,730),(563,694,591,720)),'Reserve':((752,608,860,638),(791,603,817,628)),'Planque':((853,664,958,694),(893,659,919,685))}
for n,(t,d) in F.items():
    tb=bbox(t,blanc)[0]; db=bbox(d,disque)[0]
    ix=max(0,min(tb[2],db[2])-max(tb[0],db[0])); iy=max(0,min(tb[3],db[3])-max(tb[1],db[1]))
    fond=[px[x,y] for x in range(tb[0],tb[2]) for y in (tb[1]-3,tb[3]+2)]
    m=tuple(sorted(c[i] for c in fond)[len(fond)//2] for i in range(3))
    q=sorted(fond,key=lum)[int(.9*len(fond))]
    print(f'{n}: encre {tb} h={tb[3]-tb[1]} | disque {db} {db[2]-db[0]}x{db[3]-db[1]} | recouvrement {ix}x{iy}px = {100*iy/(tb[3]-tb[1]):.0f}% de la hauteur | fond med {m} CR {cr((245,245,245),m)} ; fond clair p90 {q} CR {cr((245,245,245),q)}')
