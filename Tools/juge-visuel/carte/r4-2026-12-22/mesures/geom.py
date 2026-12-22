# geom — polygones des 18 quartiers, extraits des <path class="sol"> du cadre #22 de la maquette
import re, os, hashlib
SRC='/home/erutheone/project/atelier3d-mafia/ecrans-brennar-6.html'
CADRE22=(601612,137459)
def source():
    b=open(SRC,'rb').read()
    print('SOURCE %s  %d octets  sha256=%s'%(SRC,len(b),hashlib.sha256(b).hexdigest()[:12]))
    return b.decode('utf-8')
def _bez(p0,p1,p2,p3,n=24):
    out=[]
    for i in range(1,n+1):
        t=i/n; u=1-t
        out.append((u*u*u*p0[0]+3*u*u*t*p1[0]+3*u*t*t*p2[0]+t*t*t*p3[0],
                    u*u*u*p0[1]+3*u*u*t*p1[1]+3*u*t*t*p2[1]+t*t*t*p3[1]))
    return out
def flatten(d):
    toks=re.findall(r'[MCLZz]|-?\d+\.?\d*',d)
    pts=[];i=0;cur=None
    while i<len(toks):
        t=toks[i]
        if t=='M':
            cur=(float(toks[i+1]),float(toks[i+2])); pts.append(cur); i+=3
        elif t=='L':
            cur=(float(toks[i+1]),float(toks[i+2])); pts.append(cur); i+=3
        elif t=='C':
            p1=(float(toks[i+1]),float(toks[i+2])); p2=(float(toks[i+3]),float(toks[i+4])); p3=(float(toks[i+5]),float(toks[i+6]))
            pts+= _bez(cur,p1,p2,p3); cur=p3; i+=7
        elif t in 'Zz': i+=1
        else: i+=1
    return pts
def quartiers():
    s=source(); seg=s[CADRE22[0]:CADRE22[0]+CADRE22[1]]
    qs=list(re.finditer(r'<g class="q ([^"]+)"',seg)); out=[]
    for i,m in enumerate(qs):
        en=qs[i+1].start() if i+1<len(qs) else len(seg)
        body=seg[m.start():en]
        d=re.search(r'<path class="sol" d="([^"]+)"',body).group(1)
        nom=re.search(r'class="nomq"[^>]*>([^<]*)<',body).group(1)
        anc=re.search(r'<text class="nomq" x="([\d.]+)" y="([\d.]+)"',body)
        out.append(dict(i=i,cls=m.group(1),nom=nom,poly=flatten(d),
                        ax=float(anc.group(1)),ay=float(anc.group(2))))
    return out
def dedans(poly,x,y):
    n=len(poly); ins=False; j=n-1
    for i in range(n):
        xi,yi=poly[i]; xj,yj=poly[j]
        if (yi>y)!=(yj>y):
            xx=(xj-xi)*(y-yi)/(yj-yi)+xi
            if x<xx: ins=not ins
        j=i
    return ins
def erode(poly,x,y,marge):
    """vrai si (x,y) est dedans ET a plus de `marge` unites de tout sommet du contour"""
    if not dedans(poly,x,y): return False
    for px,py in poly:
        if (px-x)**2+(py-y)**2 < marge*marge: return False
    return True
