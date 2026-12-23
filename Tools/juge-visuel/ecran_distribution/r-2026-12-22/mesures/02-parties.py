# -*- coding: utf-8 -*-
# Juge visuel - ecran_distribution - r 2026-12-22
# Mesures des parties COMPARABLES entre cadre 54 (reference) et la capture compte neuf.
# Echelle : REF 1080 px = 300 CSS (x3,6) ; CAPTURE 1080 px = 300 CSS (x3,6)  => rapport X = 1,000.
# Controle positif integre : bande interne du cadre du liege et trait sombre du cadre.
from PIL import Image
BASE="/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel/"
REF=BASE+"ecran_distribution/reference-1080x2102.png"
CAP=BASE+"planches-client2-2026-12-22/E04_Distribution_1080x2400.png"
CAP19=BASE+"planches-client2-2026-12-22/E04_Distribution_1080x1920.png"
ims={}
for k,p in (("ref",REF),("cap",CAP),("cap19",CAP19)):
    im=Image.open(p).convert("RGB"); ims[k]=im
    print("OUVERT %-6s %-46s %s"%(k,p.split('/')[-1],im.size))
print()
def med(k,x0,y0,x1,y1):
    px=ims[k].load(); ch=[[],[],[]]
    for y in range(y0,y1):
        for x in range(x0,x1):
            v=px[x,y]
            for i in range(3): ch[i].append(v[i])
    return tuple(sorted(c)[len(c)//2] for c in ch)
def lum(c): return 0.2126*c[0]+0.7152*c[1]+0.0722*c[2]
def inkbbox(k,x0,y0,x1,y1,bg,th):
    px=ims[k].load(); X0=Y0=10**6; X1=Y1=-1
    for y in range(y0,y1):
        for x in range(x0,x1):
            v=px[x,y]
            if max(abs(v[i]-bg[i]) for i in range(3))>th:
                X0=min(X0,x);X1=max(X1,x);Y0=min(Y0,y);Y1=max(Y1,y)
    return (X0,Y0,X1,Y1)
def css(p): return round(p/3.6,1)

print("== 1. CONTROLE POSITIF : couleurs du cadre du liege (echantillon 8x8, median) ==")
print("  bande interne  REF(x=28,y=1300)",med("ref",24,1296,32,1304)," CAP(x=84,y=1100)",med("cap",80,1096,88,1104))
print("  trait sombre   REF(x=19,y=1300)",med("ref",17,1298,21,1302)," CAP(x=73,y=1100)",med("cap",71,1098,75,1102))
print()
print("== 2. LIEGE : boite et cadre ==")
# bords mesures par transition (voir 01-reperes / scans) : on re-mesure ici par predicat
def board_box(k,yprobe,xprobe):
    px=ims[k].load(); W,H=ims[k].size
    def isframe(v): return abs(v[0]-74)<46 and abs(v[1]-55)<40 and abs(v[2]-34)<34 and v[0]>v[2]+28
    x0=0
    for x in range(0,W):
        if isframe(px[x,yprobe]): x0=x; break
    x1=W-1
    for x in range(W-1,0,-1):
        if isframe(px[x,yprobe]): x1=x; break
    y0=0
    for y in range(0,H):
        if isframe(px[xprobe,y]): y0=y; break
    y1=H-1
    for y in range(H-1,0,-1):
        if isframe(px[xprobe,y]): y1=y; break
    return x0,y0,x1,y1
br=board_box("ref",1300,900); bc=board_box("cap",1100,900)
print("  REF liege bbox",br,"-> largeur %d px / %s CSS, hauteur %d px"%(br[2]-br[0]+1,css(br[2]-br[0]+1),br[3]-br[1]+1))
print("  CAP liege bbox",bc,"-> largeur %d px / %s CSS, hauteur %d px"%(bc[2]-bc[0]+1,css(bc[2]-bc[0]+1),bc[3]-bc[1]+1))
print("  marge gauche  REF %d px (%s CSS)  CAP %d px (%s CSS)"%(br[0],css(br[0]),bc[0],css(bc[0])))
print("  marge droite  REF %d px (%s CSS)  CAP %d px (%s CSS)"%(1079-br[2],css(1079-br[2]),1079-bc[2],css(1079-bc[2])))
print()
print("== 3. LIEGE : teinte du liege (median de 4 fenetres 30x30 hors etiquettes/ficelle) ==")
print("  REF (haut-g,haut-d,bas-g,bas-d) :",med("ref",80,980,110,1010),med("ref",960,700,990,730),med("ref",80,1330,110,1360),med("ref",980,1180,1010,1210))
print("  CAP (haut-g,haut-d,bas-g,bas-d) :",med("cap",110,960,140,990),med("cap",960,800,990,830),med("cap",110,1090,140,1120),med("cap",960,1090,990,1120))
print()
print("== 4. ETIQUETTE  D'OU CA PART  (temoin : 1re etiquette du cadre 54) ==")
er=inkbbox("ref",40,680,900,860,med("ref",300,920,330,950),40)
ec=inkbbox("cap",100,770,1000,930,med("cap",110,960,140,990),40)
print("  REF etq bbox",er,"  l=%d h=%d px (%s x %s CSS)"%(er[2]-er[0],er[3]-er[1],css(er[2]-er[0]),css(er[3]-er[1])))
print("  CAP etq bbox",ec,"  l=%d h=%d px (%s x %s CSS)"%(ec[2]-ec[0],ec[3]-ec[1],css(ec[2]-ec[0]),css(ec[3]-ec[1])))
print("  papier REF",med("ref",300,730,330,760)," CAP",med("cap",300,800,330,830))
