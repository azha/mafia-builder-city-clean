from commun import *
m=lambda p:all(abs(p[i]-(16,21,33)[i])<=4 for i in range(3))
for n,f,h in (('1920',A,1672),('2400',B,2152)):
    im=load(f); tot=0
    for nom,x in (('gauche+pleines',70),('droite',590)):
        s=None;runs=[]
        for y in range(240,h+1):
            ok=y<h and m(im.getpixel((x,y)))
            if ok and s is None:s=y
            if not ok and s is not None:
                if y-s>40: runs.append((s,y-1,y-s))
                s=None
        print(n,nom,len(runs),runs); tot+=len(runs)
    # pleine largeur : marine aussi au milieu de la gouttiere x=540
    full=0
    s=None
    for y in range(240,h):
        ok=m(im.getpixel((540,y)))
        if ok and s is None:s=y
        if not ok and s is not None:
            full+= (y-s>5 and m(im.getpixel((535,s+8)))); s=None
    g=[y for y in range(240,h) if sum(abs(im.getpixel((x,y))[i]-(176,141,61)[i])<20 for x in range(36,360) for i in [0])>0 and any(all(abs(im.getpixel((x,y))[i]-(176,141,61)[i])<=20 for i in range(3)) for x in range(36,360))]
    groups=[];
    for y in g:
        if groups and y-groups[-1][1]<=8: groups[-1][1]=y
        else: groups.append([y,y])
    print(n,'total boutons',tot,'titres de section',len(groups),groups)
