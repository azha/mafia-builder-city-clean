# -*- coding: utf-8 -*-
# Couche globale + reperes consolides (remplace 06, qui s'est interrompu sur une erreur).
# Controles : (+) le token du cadre du liege (74,55,34) identique aux deux images ;
#             (-) la bande basse du jeu (22,28,34) n'existe pas dans la reference.
from PIL import Image
B="/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel/"
F={"ref":B+"ecran_distribution/reference-1080x2102.png",
   "cap":B+"planches-client2-2026-12-22/E04_Distribution_1080x2400.png",
   "c19":B+"planches-client2-2026-12-22/E04_Distribution_1080x1920.png",
   "E01":B+"planches-client2-2026-12-22/E01_Journal_1080x2400.png",
   "E05":B+"planches-client2-2026-12-22/E05_Loi_1080x2400.png",
   "E06":B+"planches-client2-2026-12-22/E06_Dmolition_1080x2400.png"}
im={}
for k,p in F.items():
    im[k]=Image.open(p).convert("RGB"); print("OUVERT %-4s %-42s %s"%(k,p.split('/')[-1],im[k].size))
def Lv(v): return 0.2126*v[0]+0.7152*v[1]+0.0722*v[2]
def css(p): return round(p/3.6,1)
def trans(k,x=None,y=None,a=0,b=0,th=12):
    px=im[k].load(); prev=None; o=[]
    rng=range(a,b)
    for t in rng:
        v=px[x,t] if x is not None else px[t,y]
        if prev is None or max(abs(v[i]-prev[i]) for i in range(3))>=th: o.append((t,v)); prev=v
    return o
print("\n== R1. REPERES : bords du liege (transitions, seuil 12/255) ==")
print("  ref  ligne y=1300, x 0..130   :",trans("ref",y=1300,a=0,b=130))
print("  ref  ligne y=1300, x 1010..1080:",trans("ref",y=1300,a=1010,b=1080))
print("  cap  ligne y=1100, x 0..130   :",trans("cap",y=1100,a=0,b=130))
print("  cap  ligne y=1100, x 990..1080 :",trans("cap",y=1100,a=990,b=1080))
print("  ref  colonne x=900, y 595..660 :",trans("ref",x=900,a=595,b=660))
print("  ref  colonne x=900, y 1395..1440:",trans("ref",x=900,a=1395,b=1440))
print("  cap  colonne x=900, y 725..790 :",trans("cap",x=900,a=725,b=790))
print("  cap  colonne x=900, y 1140..1185:",trans("cap",x=900,a=1140,b=1185))
print("  >> liege REF x 3..1076 (%s CSS) y 607..1424 ; CAP x 57..1022 (%s CSS) y 737..1168"%(css(1074),css(966)))
print("\n== R2. REPERES : geste et bande basse ==")
print("  ref  ligne y=1990, x 40..70 / 1015..1045 :",trans("ref",y=1990,a=40,b=70),trans("ref",y=1990,a=1015,b=1045))
print("  cap  ligne y=2050, x 30..60 / 1020..1050 :",trans("cap",y=2050,a=30,b=60),trans("cap",y=2050,a=1020,b=1050))
print("  cap  colonne x=20, y 1800..2170 (bande basse) :",trans("cap",x=20,a=1800,b=2170))
print("  ref  colonne x=20, y 1850..2102 (pas de bande) :",trans("ref",x=20,a=1850,b=2102))
print("\n== R3. HAUTEUR DU LIEGE, en % de la largeur d'ecran ==")
print("  ref  818 px = %.0f%% de 1080 ; cap 432 px = %.0f%%"%(100*818/1080.0,100*432/1080.0))
print("\n== G1. COUCHE GLOBALE de la zone (sous le bandeau de titre, au-dessus du geste/bande basse) ==")
def couche(k,y0,y1,nm):
    px=im[k].load(); n=0; fam={}; lums=[]
    for y in range(y0,y1,2):
        for x in range(0,1080,2):
            v=px[x,y]; n+=1; l=Lv(v); lums.append(l)
            if v[0]>v[2]+25 and v[0]>70: f="brun/liege"
            elif l<28: f="noir"
            elif v[2]>=v[0]: f="bleu nuit"
            else: f="autre"
            fam[f]=fam.get(f,0)+1
    lums.sort()
    print("  %-26s y %d..%d  n=%d  L moy=%.0f  p95=%.0f  p99=%.0f  part L>60 : %.1f%%"
          %(nm,y0,y1,n,sum(lums)/n,lums[int(n*.95)],lums[int(n*.99)],100.0*sum(1 for l in lums if l>60)/n))
    print("      familles :",{a:"%.0f%%"%(100.0*b/n) for a,b in sorted(fam.items(),key=lambda t:-t[1])})
couche("ref",604,1938,"REF zone (titre->geste)")
couche("cap",683,1866,"CAP zone (titre->bande)")
print("\n== G2. FOND NU : le decor que la maquette montre vs celui du jeu ==")
couche("ref",232,430,"REF fond nu sous le HUD")
couche("cap",240,500,"CAP fond nu sous le HUD")
couche("cap",1200,1850,"CAP decor nu sous le liege")
print("\n== X. CHROME PARTAGE : trait or y=141 et marque grise du coin ==")
for k in ("ref","cap","c19","E01","E05","E06"):
    px=im[k].load()
    oro=sum(1 for x in range(60,420) if px[x,141][0]>120 and px[x,141][0]-px[x,141][2]>45)
    gris=sum(1 for y in range(35,110) for x in range(0,47) if Lv(px[x,y])>42 and max(px[x,y])-min(px[x,y])<20)
    print("  %-4s %s  or sur y=141 (x 60..420) : %3d px   marque grise (x<47, y 35..110) : %3d px"%(k,im[k].size,oro,gris))

print("\n== X2. CHROME : glyphes isoles (et non bandes de ligne) ==")
def glyphe(k,x0,x1,y0,y1,th=90):
    px=im[k].load()
    ys=[y for y in range(y0,y1) for x in range(x0,x1) if Lv(px[x,y])>th]
    xs=[x for x in range(x0,x1) for y in range(y0,y1) if Lv(px[x,y])>th]
    return (min(xs),max(xs),min(ys),max(ys),max(ys)-min(ys)+1) if ys else None
# J de JOUR : 1re grappe a droite ; chiffre 1 de la valeur (REF "24 850" -> le 2 ; CAP "10 000" -> le 1)
print("  REF 'J' de JOUR (x 880..910, y 35..75) :",glyphe("ref",880,912,35,75))
print("  CAP 'J' de JOUR (x 955..985, y 20..60) :",glyphe("cap",955,987,20,60))
print("  REF 1er chiffre (x 50..95,  y 70..125):",glyphe("ref",50,96,70,125))
print("  CAP 1er chiffre (x 49..80,  y 60..105):",glyphe("cap",49,81,60,105))
print("  REF 'A' de ARGENT (x 47..70, y 35..70):",glyphe("ref",47,71,35,70))
print("  CAP 'A' de ARGENT (x 44..62, y 20..55):",glyphe("cap",44,63,20,55))

print("\n== R4. BANDEAU DE TITRE : etendue en x (predicat sur le fond du bandeau) ==")
def ext(k,y,pred):
    px=im[k].load(); xs=[x for x in range(1080) if pred(px[x,y])]
    return (min(xs),max(xs),len(xs))
pl=lambda v: abs(v[0]-33)<9 and abs(v[1]-23)<9 and abs(v[2]-14)<9
print("  ref y=470 :",ext("ref",470,pl),"  cap y=540 :",ext("cap",540,pl))
print("\n== R5. DECOR NU entre le liege et la bande basse (jeu) ==")
print("  cap : y 1169..1835 = %d px = %.0f%% de 2400"%(1836-1169,100.0*(1836-1169)/2400))
print("  c19 : liege bas 1067, bande basse 1618 -> %d px = %.0f%% de 1920"%(1618-1068,100.0*(1618-1068)/1920))
