# Point 1, mesure serree : l'anneau du retour, isole par composantes connexes de pixels dores
# dans le coin haut-gauche (x 0..260, y 120..300). On imprime CHAQUE composante >= 60 px.
# Controle positif : l'anneau doit etre un disque creux -> sa bbox est quasi carree (|w-h| <= 3).
# Controle negatif : la meme detection sur la bande x 0..260, y 420..600 (sous la bande de retour)
#   doit rendre 0 composante sur g1_famille (fond uni).
import os
from collections import deque
from PIL import Image
D = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'captures')

def dore(p):
    r, g, b = p
    return r > 110 and g > 80 and (r - b) > 55 and g >= b

def composantes(im, box, mini=60):
    px = im.load(); x0,y0,x1,y1 = box
    vu = set(); out = []
    for yy in range(y0,y1):
        for xx in range(x0,x1):
            if (xx,yy) in vu or not dore(px[xx,yy]): continue
            q = deque([(xx,yy)]); vu.add((xx,yy)); pts=[]
            while q:
                a,b = q.popleft(); pts.append((a,b))
                for da,db in ((1,0),(-1,0),(0,1),(0,-1),(1,1),(1,-1),(-1,1),(-1,-1)):
                    c,d = a+da,b+db
                    if x0<=c<x1 and y0<=d<y1 and (c,d) not in vu and dore(px[c,d]):
                        vu.add((c,d)); q.append((c,d))
            if len(pts) >= mini:
                xs=[p[0] for p in pts]; ys=[p[1] for p in pts]
                out.append((len(pts),(min(xs),min(ys),max(xs),max(ys))))
    return sorted(out, reverse=True)

for n in ['g0_district_1080x1920.png','g0_district_1080x2400.png',
          'g1_famille_1080x1920.png','g1_famille_1080x2400.png',
          'g2_acheter_1080x1920.png','g2_acheter_1080x2400.png',
          'g3_fiche_labo_1080x1920.png','g3_fiche_labo_1080x2400.png',
          'g4_apres_cuire_1080x1920.png','g4_apres_cuire_1080x2400.png']:
    im = Image.open(os.path.join(D,n)).convert('RGB')
    print(f"\n== {n} ouverte en {im.size}")
    for cnt,(a,b,c,d) in composantes(im,(0,120,260,300)):
        w,h = c-a+1, d-b+1
        print(f"   composante doree : {cnt} px  bbox=({a},{b},{c},{d})  {w}x{h}  centre=({(a+c)/2:.1f},{(b+d)/2:.1f})  carre? |w-h|={abs(w-h)}")
    neg = composantes(im,(0,430,260,600))
    print(f"   CONTROLE NEGATIF (x0..260, y430..600) : {len(neg)} composante(s)" + (f" {neg}" if neg else " -> 0"))
