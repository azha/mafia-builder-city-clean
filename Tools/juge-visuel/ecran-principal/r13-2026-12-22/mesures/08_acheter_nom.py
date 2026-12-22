from commun import *
b=ouvre('b')
def ink(box,seuil=150):
    p=b.load(); s=[(x,y) for x in range(box[0],box[2]) for y in range(box[1],box[3]) if p[x,y][0]>seuil and p[x,y][1]>seuil-10]
    return (min(q[0] for q in s),min(q[1] for q in s),max(q[0] for q in s)+1,max(q[1] for q in s)+1)
print('boite Acheter : bords mesures par le script 10')
c=ink((36,280,48,307)); print('A capitale',c,'h',c[3]-c[1],'px = %.1f CSS'%((c[3]-c[1])/2.755))
c=ink((13,240,26,258),120); print('L de La Lisiere',c,'h',c[3]-c[1],'px = %.1f CSS'%((c[3]-c[1])/2.755))
print('CR Acheter',cr((234,224,200),med(b,400,285,460,305)),'CR La Lisiere',cr((234,224,200),med(b,130,240,200,258)))
print('cap H ARGENT jeu:',(lambda c:c[3]-c[1])(ink((44,26,62,48),120)))
