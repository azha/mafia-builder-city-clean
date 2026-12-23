from commun import *
r,a,b=ouvre('ref'),ouvre('a'),ouvre('b'); k=1080/1176
def ink(i,box,t):
    p=i.load(); s=[(x,y) for x in range(box[0],box[2]) for y in range(box[1],box[3]) if t(p[x,y])]
    return (min(q[0] for q in s),min(q[1] for q in s),max(q[0] for q in s)+1,max(q[1] for q in s)+1)
cl=lambda c:c[0]>110 and c[1]>100
# 1re lettre de chaque mot = capitale sans accent
for n,i,box,f in (('ref C de CHALEUR',r,(522,145,538,180),k),('jeu C de CHALEUR',b,(493,157,505,178),1),('ref A de ARGENT',r,(50,30,66,58),k),('jeu A de ARGENT',b,(44,22,62,52),1),('jeu L de La Lisiere',b,(13,238,24,262),1),('jeu A de Acheter',b,(36,276,62,307),1)):
    x=ink(i,box,cl); h=(x[3]-x[1])*f; print(f'{n}: encre {x} capitale {h:.1f} px1080 = {h/10.8:.2f}% de la largeur = {h/2.755:.1f} CSS')
def sauts(vals,o,s=6): return [o+j+1 for j in range(len(vals)-1) if sum(abs(p-q) for p,q in zip(vals[j],vals[j+1]))>s]
print('Acheter: sauts horizontaux y=315 x[0,500]:',sauts([b.getpixel((x,315)) for x in range(0,500)],0))
print('Acheter: sauts verticaux x=400 y[255,340]:',sauts([b.getpixel((400,y)) for y in range(255,340)],255))
def bords(i,y,c,f):
    L=[lum(i.getpixel((x,y))) for x in range(i.width)]
    g=lambda x0,x1:max((abs(L[x+1]-L[x-1]),x) for x in range(x0,x1))[1]
    return (round(g(int(c-75),int(c-50))*f,1),round(g(int(c+50),int(c+75))*f,1))
for n,i,y,cs,f in (('ref',r,1916,(282,486,690,894),k),('jeu',b,1762,(259,446,633,820),1)):
    if n=='ref':
        L=[lum(i.getpixel((x,y))) for x in range(i.width)]
        e=[[max((abs(L[x+1]-L[x-1]),x) for x in range(c+d0,c+d1))[1] for d0,d1 in ((-80,-55),(55,80))] for c in cs]
    else:
        L=[lum(i.getpixel((x,y))) for x in range(i.width)]
        e=[[max((abs(L[x+1]-L[x-1]),x) for x in range(c+d0,c+d1))[1] for d0,d1 in ((-75,-50),(50,75))] for c in cs]
    ct=[(p+q)/2*f for p,q in e]
    print(n,'ronds: diametres',[round((q-p)*f,1) for p,q in e],'centres',[round(v,1) for v in ct],'pas',[round(ct[j+1]-ct[j],1) for j in range(3)])
