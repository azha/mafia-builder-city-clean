from lib import *
from PIL import ImageChops,ImageStat
# ajuste (s,dx,dy) : cap(x,y) = s*ref(x,y)+(dx,dy) ; diff moyenne de luminance au 1/4
def fit(rk,ck,box,srng,dxr,dyr):
    R=op(rk).convert('L').resize((270,525),1); im=op(ck); C=im.convert('L').resize((270,im.height//4),1)
    crop=C.crop(tuple(v//4 for v in box)); ox,oy=box[0]//4,box[1]//4
    def score(s,dx,dy):
        T=R.transform(crop.size,Image.AFFINE,(1/s,0,(ox-dx/4)/s,0,1/s,(oy-dy/4)/s),2)
        return ImageStat.Stat(ImageChops.difference(T,crop)).mean[0]
    best=min((score(s/100,dx,dy),s/100,dx,dy) for s in range(*srng,1) for dx in range(*dxr,8) for dy in range(*dyr,8))
    b=best
    fine=min((score(b[1]+i/400,b[2]+dx,b[3]+dy),b[1]+i/400,b[2]+dx,b[3]+dy) for i in range(-4,5) for dx in range(-8,9,2) for dy in range(-8,9,2))
    print(ck,'vs',rk,'residu=%.2f s=%.4f dx=%d dy=%d'%fine)
fit('r','c',(0,300,1080,1700),(96,110),(-80,40),(-60,120))
fit('rv','v',(0,300,1080,1700),(85,135),(-360,200),(-500,300))
fit('r','c9',(130,300,950,1500),(68,86),(40,240),(30,200))
