from PIL import Image
import os
os.chdir(os.path.join(os.path.dirname(os.path.abspath(__file__)),'..'))
def o(n):
    im=Image.open('captures/'+n+'.png').convert('RGB'); print(n,im.size); return im
def L(c):
    def f(v):
        v/=255; return v/12.92 if v<=.04045 else ((v+.055)/1.055)**2.4
    return .2126*f(c[0])+.7152*f(c[1])+.0722*f(c[2])
def cr(a,b):
    x,y=sorted([L(a),L(b)],reverse=True); return (x+.05)/(y+.05)
def crop(n,box,out,z=2):
    c=o(n).crop(box); c.resize((c.width*z,c.height*z)).save('mesures/'+out)
def gold(p): return p[0]>180 and p[1]>140 and p[2]<150
# g5 : bord haut du cadre du geste, et encre du surtitre
for n in ('g5_revue_vide_1080x1920','g5_revue_vide_1080x2400'):
    im=o(n); W,H=im.size
    top=next(y for y in range(H//2,H) if sum(gold(im.getpixel((x,y))) for x in range(200,900))>500)
    ink=[y for y in range(top-45,top+1) if any((lambda p:p[0]>110 and p[1]>100 and p[2]>80 and not gold(p))(im.getpixel((x,y))) for x in range(85,615))]
    print(' cadre or y=',top,'| encre surtitre y=',ink[0],'..',ink[-1])
    crop(n,(60,top-60,700,top+60),'g5_surtitre_%d.png'%H)
# g6 : bord du bouton Accrocher ici, haut vs bas
for n,t,b in (('g6_filiere_feuille_1080x1920',1430,1545),('g6_filiere_feuille_1080x2400',1910,2025)):
    im=o(n)
    rows={y:im.getpixel((300,y)) for y in range(t,b)}
    br=[(y,p) for y,p in rows.items() if p[0]-p[2]>10]
    print(' traits or (x=300):',[(y,p) for y,p in br])
    bg=im.getpixel((300,t+90))
    for y,p in br: print('   y',y,'contraste/fond %.2f'%cr(p,bg))
    crop(n,(20,t-20,560,b+10),'g6_bouton_%s.png'%n[-4:])
    px=list(im.crop((470,b+30,610,b+90)).getdata()); bg=max(set(px),key=px.count); ink=max(px,key=L)
    print(' Annuler encre',ink,'fond',bg,'contraste %.2f'%cr(ink,bg))
# g2 : titre La Lisiere sous le panneau
for n in ('g2_acheter_1080x1920','g2_acheter_1080x2400','g0_district_1080x1920'):
    crop(n,(0,225,500,300),'titre_'+n+'.png',3)

print('--- controles')
import hashlib
from PIL import ImageChops
print('cr blanc/noir',cr((255,255,255),(0,0,0)))
ref=o('g1_famille_1080x1920').crop((62,161,109,208))
for n in ('g0_district_1080x1920','g0_district_1080x2400','g1_famille_1080x2400','g5_revue_vide_1080x1920','g5_revue_vide_1080x2400'):
    d=ImageChops.difference(ref,o(n).crop((62,161,109,208))).convert('L')
    px=list(d.getdata()); print(' retour vs g1: ecart moyen %.1f, pixels >40 : %d/%d'%(sum(px)/len(px),sum(v>40 for v in px),len(px)))
for n in ('g2_acheter','g2_acheter_bas'):
    for h in (1920,2400):
        f='captures/%s_1080x%d.png'%(n,h); print(f,hashlib.sha256(open(f,'rb').read()).hexdigest()[:16])
# panneau g2 contre haut du dock (1er rond)
def runs(n,x,pred):
    im=o(n); r=[];s=None
    for y in range(im.height):
        if pred(im.getpixel((x,y))):
            s=y if s is None else s
        elif s is not None: r.append((s,y-1)); s=None
    return r
for n in ('g2_acheter_1080x1920','g2_acheter_1080x2400'):
    r=max(runs(n,50,lambda p:p==o_px),key=lambda a:a[1]-a[0]) if False else None
    im=o(n); o_px=im.getpixel((50,im.height//2))
    r=max(runs(n,50,lambda p:sum(abs(a-b) for a,b in zip(p,o_px))<6),key=lambda a:a[1]-a[0])
    print(' panneau y',r,'; haut du dock (ronds) y=',1700 if im.height==1920 else 2180,'(lu a l oeil)')
# rangees g6 : ecarts verticaux a x=300
for n in ('g6_filiere_feuille_1080x1920','g6_filiere_feuille_1080x2400'):
    im=o(n); bg=(22,22,28)
    r=runs(n,300,lambda p:(p[2]-p[0]>10 and p[2]>45) or p[0]-p[2]>10)
    r=[a for a in r if im.height*.45<a[0]<im.height*.85 and a[1]-a[0]<8]
    print(' traits horizontaux (x=300):',r)
