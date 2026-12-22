from m import *
def rot(n,u,v,ang,w=104,h=13):
    k=F[n][0];x,y=px(n,u,v); r=int(w*k/2)+40
    c=IM[n].crop((int(x)-r,int(y)-r,int(x)+r,int(y)+r)).rotate(ang,Image.BICUBIC,center=(x-int(x)+r,y-int(y)+r))
    return c.crop((int(r-w*k/2),int(r-h*k*.72),int(r+w*k/2),int(r+h*k*.28)))
L=[('QUAI-NORD',0,0,0,'R'),('LA COLONNE',0,0,0,'R'),('ORSEL',0,0,0,'R'),('LES BASSINS',48.9,70.5,-10,'R'),('SAINT-BRAND',52.7,208,4,'R'),('HAUTES-MARCHES',160.2,142.6,3,'R'),('MARNE-BASSE',153,324,0,'R'),('DEPOT-EST',255,208,7,'R'),('LA LISIERE',252.3,391.1,-7,'P')]
ims=[]
for t,u,v,a,rn in L:
    for m_ in re.finditer(r'<text class="nomq" x="([\d.]+)" y="([\d.]+)" transform="rotate\((-?\d+) [\d.]+ ([\d.]+)\)">([^<]+)<',seg):
        if m_.group(5).replace('Ô','O').replace('È','E')==t: u,v,a=float(m_.group(1)),float(m_.group(2)),float(m_.group(3))
    A=rot(rn,u,v,a); B=rot('G',u,v,a)
    def box(im):
        mk=im.point(lambda z:z).load(); pts=[(x,y) for y in range(im.height) for x in range(im.width) if (lambda p:p[0]>130 and p[1]>110 and p[2]>60 and p[0]>=p[2])(mk[x,y])]
        return pts
    for nm,im in (('ref',A),('jeu',B)):
        pts=box(im)
        cols=sorted(set(x for x,y in pts))
        runs=[]
        for x in cols:
            if runs and x-runs[-1][1]<=2: runs[-1][1]=x
            else: runs.append([x,x])
        gaps=[runs[i+1][0]-runs[i][1]-1 for i in range(len(runs)-1)]
        # fond immediat autour des glyphes (anneau 3 px)
        S_=set(pts); ring=[]
        for x,y in pts:
            for dx,dy in ((4,0),(-4,0),(0,4),(0,-4)):
                q=(x+dx,y+dy)
                if 0<=q[0]<im.width and 0<=q[1]<im.height and q not in S_: ring.append(im.getpixel(q))
        ring.sort(key=sum); P_=sorted((im.getpixel(p) for p in pts),key=sum)
        ys=[y for x,y in pts]
        halo=ring[len(ring)//2]; hi=ring[int(len(ring)*.9)]; fg=P_[int(len(P_)*.7)]
        print(f'{t:15s} {nm}: largeur encre {cols[-1]-cols[0]} | pourtour med {halo} p90 {hi} | encre p70 {fg} | contraste/pourtour med {cr(fg,halo):.1f} p90 {cr(fg,hi):.1f} | trous {gaps}')
    ims+= [A,B]
    for nm,im in (('ref',A),('jeu',B)):
        g=[(x,y) for y in range(im.height) for x in range(im.width) if (lambda p:p[0]>135 and p[1]>120 and p[0]>=p[2])(im.getpixel((x,y)))]
        # colonnes/lignes avec au moins 3 px d'encre (ecarte les points de lumiere isoles)
        from collections import Counter
        cy=Counter(y for x,y in g); rows=sorted(y for y,c in cy.items() if c>=12)
        cx=Counter(x for x,y in g if rows and rows[0]<=y<=rows[-1]); cs=sorted(x for x,c in cx.items() if c>=4)
        print(f'   {nm}: chasse totale {cs[-1]-cs[0]+1}px hauteur capitale(+accent) {rows[-1]-rows[0]+1}px')
W=max(i.width for i in ims); out=Image.new('RGB',(W,sum(i.height+6 for i in ims)),(255,0,255)); y=0
for i in ims: out.paste(i,(0,y)); y+=i.height+6
out.resize((out.width*3,out.height*3),0).save(D+'/mesures/z-rot.png')
