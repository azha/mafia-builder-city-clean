# Point 3b, mesure serree : le titre de la fiche reste VISIBLE, tronque, au-dessus du pupitre.
# Le fantome est voile : on ne le cherche donc pas par sa couleur mais par son CONTRASTE
# avec le fond du panneau (mediane de la ligne). Encre = pixel dont la luma depasse
# la mediane de sa ligne de +12 ET qui est plus chaud que froid (r-b > 8).
# CONTROLE POSITIF : la meme mesure sur la ligne du titre BLANC du pupitre (connu present)
#   doit rendre une bande d'encre nette.
# CONTROLE NEGATIF : la meme mesure sur une bande vide du panneau (sous le titre blanc,
#   avant la vignette) doit rendre ~0 px d'encre.
import os
from PIL import Image
D = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'captures')

def luma(p): return 0.2126*p[0]+0.7152*p[1]+0.0722*p[2]

def profil(im, x0, x1, y0, y1, chaud=None):
    px = im.load(); out=[]
    for y in range(y0,y1):
        row = [px[x,y] for x in range(x0,x1)]
        lum = sorted(luma(p) for p in row)
        med = lum[len(lum)//2]
        n=0; ech=[]
        for p in row:
            if luma(p) > med+12 and (chaud is None or (p[0]-p[2]) > chaud):
                n+=1; ech.append(p)
        out.append((y,n,med,ech[len(ech)//2] if ech else None))
    return out

for n, label, bandes in [
 ('g4_apres_cuire_1080x2400.png','g4 2400',
   [('FANTOME (entre bord du panneau et titre blanc)',(260,820,1665,1715),8),
    ('CONTROLE POSITIF titre blanc du pupitre',(260,820,1715,1760),None),
    ('CONTROLE NEGATIF bande vide du panneau',(260,820,1790,1820),None)]),
 ('g4_apres_cuire_1080x1920.png','g4 1920',
   [('FANTOME (entre bord du panneau et titre blanc)',(260,820,1185,1235),8),
    ('CONTROLE POSITIF titre blanc du pupitre',(260,820,1235,1280),None),
    ('CONTROLE NEGATIF bande vide du panneau',(260,820,1310,1340),None)]),
]:
    im = Image.open(os.path.join(D,n)).convert('RGB')
    print(f"\n==== {label} — {n} ouverte en {im.size}")
    for titre,(x0,x1,y0,y1),chaud in bandes:
        print(f"  -- {titre}  x {x0}..{x1}, y {y0}..{y1}, filtre chaud={chaud}")
        pr = profil(im,x0,x1,y0,y1,chaud)
        enc = [(y,c,m,e) for y,c,m,e in pr if c>=3]
        if enc:
            print(f"     encre : y {enc[0][0]}..{enc[-1][0]}  hauteur={enc[-1][0]-enc[0][0]+1} px  total={sum(c for _,c,_,_ in enc)} px")
            print(f"     fond median de la bande = {sum(m for _,_,m,_ in pr)/len(pr):.1f} ; echantillon d'encre = {enc[len(enc)//2][3]}")
            print(f"     lignes : " + " ".join(f"{y}:{c}" for y,c,_,_ in enc[:60]))
        else:
            print("     aucune encre (0 ligne >= 3 px)")
