# outils communs — chaque script imprime la taille des images qu'il ouvre.
from PIL import Image
REF68="/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel/ecran_loi/reference-avocat-1080x2102.png"
REF67="/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel/ecran_loi/reference-1080x2102.png"
CAP24="/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel/planches-client2-2026-12-22/E05_Loi_1080x2400.png"
CAP19="/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel/planches-client2-2026-12-22/E05_Loi_1080x1920.png"
CAP19B="/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel/planches-client2-2026-12-22/E05_Loi_bas_1080x1920.png"
def ouvrir(p):
    im=Image.open(p).convert("RGB"); print(f"  [ouvert] {p.split('/')[-1]} {im.size[0]}x{im.size[1]}"); return im
def med(im,x0,y0,x1,y1):
    "mediane par canal d'une fenetre"
    px=im.crop((x0,y0,x1,y1)).getdata(); n=len(px)
    return tuple(sorted(p[c] for p in px)[n//2] for c in range(3))
def lum(c):
    def f(v):
        v/=255.0
        return v/12.92 if v<=0.04045 else ((v+0.055)/1.055)**2.4
    return 0.2126*f(c[0])+0.7152*f(c[1])+0.0722*f(c[2])
def contraste(a,b):
    la,lb=lum(a),lum(b); hi,lo=max(la,lb),min(la,lb); return (hi+0.05)/(lo+0.05)
def profil_lignes(im,x0,x1):
    "moyenne de luminosite par ligne sur [x0,x1)"
    g=im.convert("L").crop((x0,0,x1,im.size[1])); w=x1-x0; d=list(g.getdata())
    return [sum(d[y*w:(y+1)*w])/w for y in range(im.size[1])]
def frontieres(prof,seuil=3.0):
    "lignes ou la moyenne saute de plus de `seuil`"
    return [(y, round(prof[y-1],1), round(prof[y],1)) for y in range(1,len(prof)) if abs(prof[y]-prof[y-1])>=seuil]
def bbox_encre(im,x0,y0,x1,y1,fond,tol=18):
    "bbox des pixels qui s'ecartent du fond de plus de tol (somme |d| par canal)"
    px=im.crop((x0,y0,x1,y1)).load(); W,H=x1-x0,y1-y0
    mnx,mny,mxx,mxy=10**9,10**9,-1,-1; n=0
    for y in range(H):
        for x in range(W):
            p=px[x,y]
            if abs(p[0]-fond[0])+abs(p[1]-fond[1])+abs(p[2]-fond[2])>tol:
                n+=1
                if x<mnx:mnx=x
                if x>mxx:mxx=x
                if y<mny:mny=y
                if y>mxy:mxy=y
    if n==0: return None
    return (x0+mnx,y0+mny,x0+mxx,y0+mxy,n)
