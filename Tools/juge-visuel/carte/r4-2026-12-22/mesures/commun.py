# commun — reperes et outils partages. Tout script importe ceci et imprime la taille des images ouvertes.
from PIL import Image
import os
D=os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
# repere etabli par 04-reperes-fin.py (extremites du pont A, vb y=220.0 / 288.6) et verifie par 05
REPERES={
 'reference-1080x2102.png'            : (3.6120, -2.35, 218.17),
 'reference-presence-1080x2102.png'   : (3.6120, -2.35, 218.17),
 'reference-chez-vous-1080x2102.png'  : (3.6120, -2.35, 218.17),
 'captures/hors-chrome-2026-12-21.png': (3.6926,-14.28, 231.13),
 'captures/sous-chrome-2026-09-26.png': (3.6926,-14.28, 231.13),
}
def op(rel):
    im=Image.open(os.path.join(D,rel)).convert('RGB')
    print('OUVERT %-46s %s'%(rel,im.size))
    return im
class Vue:
    def __init__(self,rel):
        self.rel=rel; self.im=op(rel); self.px=self.im.load()
        self.s,self.ox,self.oy=REPERES[rel]
        self.w,self.h=self.im.size
    def X(self,vbx): return self.ox+vbx*self.s
    def Y(self,vby): return self.oy+vby*self.s
    def dans(self,vbx,vby):
        x,y=self.X(vbx),self.Y(vby); return 0<=x<self.w and 0<=y<self.h
    def pix(self,vbx,vby):
        return self.px[int(round(self.X(vbx))),int(round(self.Y(vby)))]
    def mediane(self,vbx,vby,rayon_vb=1.2):
        """mediane par canal d'une fenetre carree centree en (vbx,vby)"""
        r=max(1,int(round(rayon_vb*self.s)))
        cx,cy=int(round(self.X(vbx))),int(round(self.Y(vby)))
        ech=[]
        for y in range(cy-r,cy+r+1):
            for x in range(cx-r,cx+r+1):
                if 0<=x<self.w and 0<=y<self.h: ech.append(self.px[x,y])
        if not ech: return None
        out=[]
        for k in range(3):
            v=sorted(c[k] for c in ech); out.append(v[len(v)//2])
        return tuple(out),len(ech)
def lum(c): return 0.2126*c[0]+0.7152*c[1]+0.0722*c[2]
def lin(u):
    u=u/255.0
    return u/12.92 if u<=0.04045 else ((u+0.055)/1.055)**2.4
def Lrel(c): return 0.2126*lin(c[0])+0.7152*lin(c[1])+0.0722*lin(c[2])
def contraste(a,b):
    la,lb=Lrel(a),Lrel(b)
    if la<lb: la,lb=lb,la
    return (la+0.05)/(lb+0.05)
def hexa(c): return '#%02x%02x%02x'%c
def dmax(a,b): return max(abs(a[i]-b[i]) for i in range(3))
