# Juge visuel - carte r5 - m1 : chrome, bandeau, jauge, bas d'ecran, nappes
from PIL import Image, ImageStat
import statistics as st
D="/home/erutheone/project/mafia-builder-city-clean/Tools/juge-visuel/carte/r5-2026-12-22/"
ref=Image.open(D+"reference-1080x2102.png").convert("RGB")
pres=Image.open(D+"reference-presence-1080x2102.png").convert("RGB")
cap=Image.open(D+"captures/carte-1080x2400.png").convert("RGB")
cz_r=Image.open(D+"reference-chez-vous-1080x2102.png").convert("RGB")
cz_c=Image.open(D+"captures/chez-vous-1080x2400.png").convert("RGB")
for n,i in [("ref",ref),("presence",pres),("cap carte 2400",cap),("ref chez-vous",cz_r),("cap chez-vous 2400",cz_c)]:
    print("OUVERT",n,i.size)

def med(im,x,y,w=9):
    px=[im.getpixel((a,b)) for a in range(x-w//2,x+w//2+1) for b in range(y-w//2,y+w//2+1)]
    return tuple(int(st.median([p[c] for p in px])) for c in range(3))
def lum(c): 
    r,g,b=[v/255 for v in c]
    f=lambda u:u/12.92 if u<=0.04045 else ((u+0.055)/1.055)**2.4
    return 0.2126*f(r)+0.7152*f(g)+0.0722*f(b)
def contrast(a,b):
    la,lb=lum(a),lum(b); 
    return round((max(la,lb)+0.05)/(min(la,lb)+0.05),2)

print("\n== 1. BAS DU BANDEAU (colonne x=20, 1ere rupture de luminance) ==")
def band(im,label):
    prev=None
    for y in range(2,340):
        c=med(im,20,y,5); L=lum(c)
        if prev is not None and abs(L-prev)>0.012:
            print(f"  {label}: rupture y={y} {prev:.4f}->{L:.4f} couleur={c}")
        prev=L
band(ref,"REF")
band(cap,"CAP2400")

print("\n== 2. JAUGE CHALEUR : diametre de l'anneau (ligne horizontale au centre du disque) ==")
def disc(im,ycen,label,thr=90):
    xs=[x for x in range(380,700) if sum(med(im,x,ycen,3))/3>thr]
    if xs: print(f"  {label}: y={ycen} anneau x={min(xs)}..{max(xs)} diam={max(xs)-min(xs)}px = {100*(max(xs)-min(xs))/1080:.2f}% largeur")
disc(ref,100,"REF")
disc(cap,85,"CAP2400")

print("\n== 3. LIGNE D'OR PLEINE LARGEUR SOUS LE BANDEAU (capture) ==")
for y in range(140,175):
    c=med(cap,900,y,3)
    if c[0]>90 and c[2]<c[0]-20: print(f"  CAP2400 y={y} {c}")
print("  REF, meme zone x=900 y=140..175:", [med(ref,900,y,3) for y in (145,150,155,160,165)])

print("\n== 4. LEGENDE DE BAS DE CARTE (2 lignes italiques) ==")
def inkrow(im,y0,y1,x0,x1,label,thr=120):
    tot=0
    for y in range(y0,y1,2):
        for x in range(x0,x1,3):
            if sum(im.getpixel((x,y)))/3>thr: tot+=1
    print(f"  {label}: pixels clairs(>{thr}) dans [{x0}-{x1}]x[{y0}-{y1}] = {tot}")
inkrow(ref,1985,2085,120,960,"REF bas de carte (legende presente)")
inkrow(cap,2050,2150,120,960,"CAP2400 meme bande % (bas de carte)")
inkrow(cap,2155,2400,120,960,"CAP2400 barre d'onglets")

print("\n== 5. NAPPE DU QUARTIER DE PRESENCE (La Lisiere) ==")
print("  PRESENCE ref  nappe La Lisiere (900,1580) =",med(pres,900,1580,15))
print("  REF(etat) ref nappe La Lisiere (980,1660) =",med(ref,980,1660,15))
print("  CAP2400   La Lisiere        (930,1760) =",med(cap,930,1760,15))
print("  CAP2400   voisin Le Verre   (930,1420) =",med(cap,930,1420,15))
print("  PRESENCE  voisin Le Verre   (900,1380) =",med(pres,900,1380,15))

print("\n== 6. CONTROLES POSITIFS ==")
print("  fleuve Threnny  REF(540,1100)=",med(ref,540,1100,15)," CAP(540,1130)=",med(cap,540,1130,15))
print("  or du titre JOUR REF(960,47)=",med(ref,960,47,5)," CAP(995,38)=",med(cap,995,38,5))
print("  argent or       REF(100,98)=",med(ref,100,98,5)," CAP(100,85)=",med(cap,100,85,5))
