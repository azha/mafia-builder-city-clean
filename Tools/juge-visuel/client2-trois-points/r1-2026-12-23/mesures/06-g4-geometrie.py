# Point 3b : geometrie de l'arrivee du pupitre.
# 1) bbox du panneau du pupitre : aplat exact (22,22,28).
# 2) bbox de la fiche dessous : en g3 son bord superieur dore (176,141,61) ; en g4 le meme
#    bord VOILE (74,59,26).
# 3) hauteur de la bande orpheline = (haut du pupitre) - (haut de la fiche).
# 4) facteur du voile = couleur g4 / couleur g3 sur le MEME pixel (decor et bord dore).
# CONTROLE POSITIF : le bord dore de la fiche doit etre a la MEME ligne y en g3 et en g4
#   (meme fiche, meme place) -> prouve qu'on compare bien le meme objet.
# CONTROLE NEGATIF : l'aplat (22,22,28) ne doit PAS exister dans g3 (pas de pupitre) ->
#   si on en trouve, l'instrument confond deux choses.
import os
from PIL import Image
D = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'captures')

def bbox_couleur(im, c, tol=2, box=None):
    px = im.load(); W,H = im.size
    x0,y0,x1,y1 = box or (0,0,W,H)
    xs=[];ys=[];n=0
    for y in range(y0,y1):
        for x in range(x0,x1,1):
            p=px[x,y]
            if abs(p[0]-c[0])<=tol and abs(p[1]-c[1])<=tol and abs(p[2]-c[2])<=tol:
                xs.append(x);ys.append(y);n+=1
    return ((min(xs),min(ys),max(xs),max(ys)),n) if xs else (None,0)

for res,(yf3,yf4) in [('2400',(1652,1652)),('1920',(1172,1172))]:
    g3 = Image.open(os.path.join(D,f'g3_fiche_labo_1080x{res}.png')).convert('RGB')
    g4 = Image.open(os.path.join(D,f'g4_apres_cuire_1080x{res}.png')).convert('RGB')
    print(f"\n======== {res} : g3 ouverte en {g3.size}, g4 ouverte en {g4.size}")
    bp,np_ = bbox_couleur(g4,(22,22,28),1)
    print(f"  pupitre (aplat 22,22,28) : bbox={bp} -> {bp[2]-bp[0]+1}x{bp[3]-bp[1]+1} px, {np_} px")
    bn,nn = bbox_couleur(g3,(22,22,28),1)
    print(f"  CONTROLE NEGATIF meme aplat dans g3 : {nn} px" + (f" bbox={bn}" if bn else " -> 0, le pupitre n'est que dans g4"))
    b3,n3 = bbox_couleur(g3,(176,141,61),6)
    print(f"  fiche, bord dore en g3 (176,141,61) : bbox={b3} ({n3} px)")
    b4,n4 = bbox_couleur(g4,(74,59,26),4)
    print(f"  fiche, MEME bord voile en g4 (74,59,26) : bbox={b4} ({n4} px)")
    print(f"  CONTROLE POSITIF meme ligne de bord ? g3 y={b3[1]}  g4 y={b4[1]}  ecart={abs(b3[1]-b4[1])} px")
    orph = bp[1]-b4[1]
    H = g4.size[1]
    print(f"  >> bande orpheline de la fiche au-dessus du pupitre : {orph} px = {100*orph/H:.2f} % de la hauteur d'ecran")
    # sommet des lettres du titre qui depasse
    px3=g3.load(); px4=g4.load()
    def titre_ink(im, x0,x1, y0,y1, seuil):
        p=im.load(); ys=[]
        for y in range(y0,y1):
            n=sum(1 for x in range(x0,x1) if (p[x,y][0]-p[x,y][2])>seuil and p[x,y][0]>40)
            if n>=3: ys.append((y,n))
        return ys
    t3 = titre_ink(g3,320,780,yf3+40,yf3+110,40)
    t4 = titre_ink(g4,320,780,yf4+40,yf4+110,15)
    print(f"  titre dore de la fiche : g3 encre y {t3[0][0]}..{t3[-1][0]} ({t3[-1][0]-t3[0][0]+1} px de haut)")
    print(f"                           g4 encre y {t4[0][0]}..{t4[-1][0]} ({t4[-1][0]-t4[0][0]+1} px de haut) -> reste {100*(t4[-1][0]-t4[0][0]+1)/(t3[-1][0]-t3[0][0]+1):.0f} % du titre visible")
    # voile
    for (x,y,lab) in [(40,yf3-12,'decor hors fiche'),(540,yf3+1,'bord dore de la fiche'),(540,yf3+50,'interieur de la fiche')]:
        a=px3[x,y]; b=px4[x,y]
        r=[(b[i]+0.5)/(a[i]+0.5) for i in range(3)]
        print(f"  voile @({x},{y}) {lab:24s} g3={a} g4={b}  facteur={r[0]:.2f},{r[1]:.2f},{r[2]:.2f}")
