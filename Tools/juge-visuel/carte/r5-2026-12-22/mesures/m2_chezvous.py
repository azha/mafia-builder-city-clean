# m2 : bandeau, nappe de presence, panneau CarteChezVous, CTA, contrastes
from PIL import Image
import statistics as st
D="/home/erutheone/project/mafia-builder-city-clean/Tools/juge-visuel/carte/r5-2026-12-22/"
ref=Image.open(D+"reference-1080x2102.png").convert("RGB")
pres=Image.open(D+"reference-presence-1080x2102.png").convert("RGB")
cap=Image.open(D+"captures/carte-1080x2400.png").convert("RGB")
czr=Image.open(D+"reference-chez-vous-1080x2102.png").convert("RGB")
czc=Image.open(D+"captures/chez-vous-1080x2400.png").convert("RGB")
czc19=Image.open(D+"captures/chez-vous-1080x1920.png").convert("RGB")
cap19=Image.open(D+"captures/carte-1080x1920.png").convert("RGB")
for n,i in [("ref",ref),("pres",pres),("cap2400",cap),("czref",czr),("czcap2400",czc),("czcap1920",czc19),("cap1920",cap19)]: print("OUVERT",n,i.size)
def med(im,x,y,w=11):
    px=[im.getpixel((a,b)) for a in range(x-w//2,x+w//2+1) for b in range(y-w//2,y+w//2+1)]
    return tuple(int(st.median([p[c] for p in px])) for c in range(3))
def L(c):
    f=lambda u:(u/255)/12.92 if u/255<=0.04045 else (((u/255)+0.055)/1.055)**2.4
    return 0.2126*f(c[0])+0.7152*f(c[1])+0.0722*f(c[2])
def K(a,b): return round((max(L(a),L(b))+0.05)/(min(L(a),L(b))+0.05),2)

print("\n== A. BAS DU BANDEAU (passage au degrade teal de la carte), colonne x=540 hors jauge -> x=120 ==")
def hdr(im,lab):
    for y in range(120,330):
        c=med(im,120,y,5); n=med(im,120,y+6,5)
        if n[2]-n[1]<14 and c[2]-c[1]>=14: pass
    prev=None
    for y in range(100,330):
        c=med(im,120,y,5)
        if prev and (abs(c[0]-prev[0])+abs(c[1]-prev[1])+abs(c[2]-prev[2]))>18:
            print(f"  {lab} y={y}: {prev} -> {c}")
        prev=c
hdr(ref,"REF   ")
hdr(cap,"CAP2400")

print("\n== B. NAPPE DE PRESENCE (quartier du joueur) : biais chaud R-B ==")
def warm(im,pts,lab):
    for (x,y) in pts:
        c=med(im,x,y,15); print(f"  {lab} ({x},{y}) {c}  R-B={c[0]-c[2]:+d}")
warm(pres,[(880,1600),(960,1700),(1010,1580)],"PRESENCE La Lisiere")
warm(pres,[(900,1360),(980,1440)],"PRESENCE Le Verre (temoin froid)")
warm(cap,[(880,1700),(960,1780),(1010,1640)],"CAP2400 La Lisiere ")
warm(cap,[(900,1420),(980,1480)],"CAP2400 Le Verre (temoin)")

print("\n== C. PANNEAU CarteChezVous : emprise ==")
# bord gauche du panneau dans la capture : rupture nette sur une ligne horizontale
y=1200
prev=None
for x in range(600,1080):
    c=med(czc,x,y,5)
    if prev and abs(sum(c)-sum(prev))>40: print(f"  CZ-CAP2400 y={y} bord x={x}: {prev}->{c}")
    prev=c
xs=[x for x in range(600,1080)]
print("  CZ-CAP2400 panneau suppose x=748..1080 =",f"{100*(1080-748)/1080:.1f}% de la largeur")
# hauteur : scanner colonne x=900 pour le haut et le bas du panneau
col=[(y,med(czc,900,y,5)) for y in range(230,2260,10)]
print("  CZ-CAP2400 x=900 : haut y=240 ->",med(czc,900,245,5)," bas y=2150 ->",med(czc,900,2150,5))
print("  hauteur panneau ~ 240..2160 = 1920px = %.1f%% de la hauteur d'ecran"%(100*1920/2400))
# reference : carte d'info en bas
print("  CZ-REF carte d'info : haut y~1655, bas y~2075 => hauteur %dpx = %.1f%% de 2102"%(2075-1655,100*(2075-1655)/2102))

print("\n== D. CTA 'ENTRER' ==")
print("  CZ-REF cadre or (820,1880)=",med(czr,820,1880,5)," texte ENTRER (800,1905)=",med(czr,800,1905,3)," fond (700,1960)=",med(czr,700,1960,9))
print("  CZ-CAP bouton Entrer : fond (905,2144)=",med(czc,905,2144,9)," texte (905,2144) echantillon clair=",max([czc.getpixel((x,2144)) for x in range(880,935)],key=sum))
b=med(czc,905,2135,7); t=max([czc.getpixel((x,2144)) for x in range(880,935)],key=sum)
print("  contraste texte/fond bouton CAP =",K(b,t)," | REF cadre or vs fond =",K(med(czr,820,1880,5),med(czr,700,1960,9)))

print("\n== E. BOUTON 'Chaleur : affichee' (carte) ==")
print("  CAP2400 fond (100,2113)=",med(cap,100,2113,9))
tx=max([cap.getpixel((x,2113)) for x in range(45,175)],key=sum)
print("  CAP2400 texte le plus clair=",tx," contraste=",K(med(cap,100,2113,9),tx))

print("\n== F. TITRE DU PANNEAU ==")
print("  CZ-REF 'La Lisiere - chez vous' or (120,1730)=",max([czr.getpixel((x,1730)) for x in range(80,560)],key=sum))
print("  CZ-CAP 'La Lisiere' (760..860,268)=",max([czc.getpixel((x,268)) for x in range(757,860)],key=sum))

print("\n== G. 1920 : rien de coupe ? ==")
for nm,im in [("carte-1920",cap19),("chez-vous-1920",czc19)]:
    w,h=im.size
    print(f"  {nm} {w}x{h} derniere ligne de carte y={h-1} :",med(im,540,h-6,5))
