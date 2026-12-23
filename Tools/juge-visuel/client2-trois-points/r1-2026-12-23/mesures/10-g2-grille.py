# Point 2 : COMPTER les rangees et les cases de « Terrain vague », et prouver que la liste
# entiere est atteignable.
# Detection d'une case = segment horizontal continu dont la couleur est le fond de case
# (28,34,42) ou le fond de la case choisie (46,34,22), long d'au moins 100 px.
# CONTROLE POSITIF : a 2400 le panneau tient en entier -> le compte doit etre exactement
#   le meme que l'UNION des deux captures 1920 (haut + bas), sinon une case est inatteignable.
# CONTROLE NEGATIF : la meme detection sur une bande hors grille (le titre du panneau)
#   doit rendre 0 case.
import os
from PIL import Image
D = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'captures')
FOND={(28,34,42),(46,34,22)}
def cases_sur_ligne(px,y,x0=40,x1=1040,mini=100):
    runs=[];deb=None
    for x in range(x0,x1):
        if px[x,y] in FOND:
            if deb is None: deb=x
        else:
            if deb is not None and x-deb>=mini: runs.append((deb,x-1))
            deb=None
    if deb is not None and x1-1-deb>=mini: runs.append((deb,x1-1))
    return runs
def rangees(im,y0,y1,x=160):
    px=im.load(); dans=False; out=[]
    for y in range(y0,y1):
        ok = px[x,y] in FOND
        if ok and not dans: deb=y; dans=True
        elif not ok and dans:
            if y-deb>40: out.append((deb,y-1))
            dans=False
    if dans and y1-deb>40: out.append((deb,y1-1))
    return out

def inventaire(nom,y0,y1,label):
    im=Image.open(os.path.join(D,nom)).convert('RGB')
    print(f"\n-- {label} : {nom} ouverte en {im.size} (bande y {y0}..{y1})")
    px=im.load()
    rr=rangees(im,y0,y1)
    tot=0; etiquettes=[]
    for (a,b) in rr:
        yc=(a+b)//2
        runs=cases_sur_ligne(px,yc)
        tot+=len(runs)
        etiquettes.append((a,b,len(runs),[f"{u}-{v}" for u,v in runs]))
        print(f"   rangee y {a}..{b} (h={b-a+1}) : {len(runs)} cases  x={[f'{u}..{v}' for u,v in runs]}")
    print(f"   => {len(rr)} rangees, {tot} cases")
    return rr, tot, im

print("=== 2400 : panneau entier (une seule capture) ===")
rr24,n24,im24 = inventaire('g2_acheter_1080x2400.png',1180,1900,'g2_acheter 2400')
# controle negatif : bande du titre du panneau
px=im24.load()
print(f"   CONTROLE NEGATIF bande du titre (y 360..400) : {sum(len(cases_sur_ligne(px,y)) for y in range(360,400))} case(s) detectee(s)")

print("\n=== 1920 : haut puis bas ===")
rrH,nH,imH = inventaire('g2_acheter_1080x1920.png',1130,1420,'g2_acheter 1920 (haut)')
rrB,nB,imB = inventaire('g2_acheter_bas_1080x1920.png',900,1340,'g2_acheter_bas 1920 (bas)')

print("\n=== barre de defilement ===")
for nom in ('g2_acheter_1080x1920.png','g2_acheter_bas_1080x1920.png','g2_acheter_1080x2400.png'):
    im=Image.open(os.path.join(D,nom)).convert('RGB'); px=im.load(); H=im.size[1]
    # colonne juste a l'interieur du bord droit du panneau (x 1000..1012)
    best=None
    for x in range(995,1015):
        ys=[y for y in range(300,H-300) if px[x,y][0]>90 and (px[x,y][0]-px[x,y][2])>25]
        if ys and (best is None or len(ys)>best[1]): best=(x,len(ys),min(ys),max(ys))
    print(f"   {nom} ouverte en {im.size} : colonne doree la plus longue x={best[0]} -> {best[1]} px, y {best[2]}..{best[3]}" if best and best[1]>20 else f"   {nom} : aucune barre doree (max {best[1] if best else 0} px)")
