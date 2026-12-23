from PIL import Image, ImageStat
def load():
    R=Image.open('reference-1080x2102.png').convert('RGB');A=Image.open('captures/decision-1080x2400.png').convert('RGB')
    print('tailles ref',R.size,'jeu',A.size);return R,A
def med(im,x,y,r=4):
    return tuple(int(v) for v in ImageStat.Stat(im.crop((x-r,y-r,x+r+1,y+r+1))).median)
def lum(c):
    def f(v):
        v/=255;return v/12.92 if v<=0.04045 else ((v+.055)/1.055)**2.4
    return .2126*f(c[0])+.7152*f(c[1])+.0722*f(c[2])
def cr(a,b):
    a,b=lum(a),lum(b);return (max(a,b)+.05)/(min(a,b)+.05)
def bbox(im,box,pred):
    xs=[];ys=[]
    px=im.load()
    for y in range(box[1],box[3]):
        for x in range(box[0],box[2]):
            if pred(px[x,y]): xs.append(x);ys.append(y)
    return (min(xs),min(ys),max(xs)+1,max(ys)+1) if xs else None
gold=lambda p:p[0]>190 and p[1]>150 and p[2]<150 and p[0]-p[2]>80
dark=lambda p:p[0]<110 and p[1]<90 and p[2]<70
cream=lambda p:p[0]>240 and p[1]>230 and p[2]>200
def diff(im,bg):
    def f(p): return sum(abs(a-b) for a,b in zip(p,bg))>60
    return f
