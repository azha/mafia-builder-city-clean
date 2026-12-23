from lib import *
# appariement d'echelle : fond-jour du canon (1080x1920) contre capture 1920
a=A(); f=Image.open('fond-jour.png').convert('RGB'); print(f.size)
def best(tbox):
    t=f.crop(tbox); res=(1e9,)
    half=a.resize((540,960),1)
    for i in range(36,50):
        s=i/100
        tt=t.resize((max(1,round(t.width*s/2)),max(1,round(t.height*s/2))),1)
        for y in range(380,620,2):
            for x in range(150,420,2):
                pass
        res_i=search(half,tt,(200,320,260,370),2)
        d,x,y=res_i; d2,x2,y2=search(half,tt,(x-2,y-2,x+3,y+3),1)
        if d2<res[0]: res=(d2,s,x2*2,y2*2)
    return res
def search(img,t,rng,step):
    b=(1e9,0,0)
    for y in range(rng[1],rng[3],step):
        for x in range(rng[0],rng[2],step):
            d=sum(ImageStat.Stat(ImageChops.difference(img.crop((x,y,x+t.width,y+t.height)),t)).mean)/3
            if d<b[0]: b=(d,x,y)
    return b
d,s,x,y=best((330,300,985,1130))
print(f'Verge d Or (fond-jour 330,300,985,1130) -> echelle capture {s}, pos ({x},{y}), ecart moyen {d:.1f}/255')
print('largeur batiment : canon',round(655/1080*100,1),'% ; jeu',round(655*s/1080*100,1),'% ; rapport',round(1/s,2))
