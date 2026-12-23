# Point 1 (b) : la rangee du retour est-elle posee sur une BANDE opaque, ou directement sur le
# decor ? Test : une bande opaque rend la ligne y=185 (hauteur du centre de l'anneau) UNIFORME
# en x ; le decor, non. On mesure l'ecart-type et l'etendue sur x 150..1000 (hors anneau, hors jauge
# centrale : on exclut x 400..680).
# CONTROLE POSITIF : g1_famille, dont le fond a cette hauteur est un aplat UI connu, doit rendre
#   un ecart-type ~0 aux deux resolutions.
# CONTROLE NEGATIF : la meme mesure 400 px plus bas dans g0 (plein decor 3D) doit rendre un
#   ecart-type eleve.
import os, statistics
from PIL import Image
D = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'captures')
def luma(p): return 0.2126*p[0]+0.7152*p[1]+0.0722*p[2]
def stat(im,y):
    px=im.load()
    v=[luma(px[x,y]) for x in range(150,1000) if not (400<=x<=680)]
    return statistics.mean(v), statistics.pstdev(v), min(v), max(v)
for nom in ['g1_famille_1080x1920.png','g1_famille_1080x2400.png',
            'g0_district_1080x1920.png','g0_district_1080x2400.png',
            'g3_fiche_labo_1080x1920.png','g3_fiche_labo_1080x2400.png',
            'g4_apres_cuire_1080x1920.png','g4_apres_cuire_1080x2400.png']:
    im=Image.open(os.path.join(D,nom)).convert('RGB')
    m,s,mn,mx = stat(im,185)
    m2,s2,_,_ = stat(im,585)
    print(f"{nom} ouverte en {im.size}")
    print(f"   y=185 (rangee du retour) : moyenne={m:6.1f} ecart-type={s:6.2f} min={mn:.0f} max={mx:.0f}  -> {'BANDE OPAQUE' if s<2 else 'DECOR VISIBLE'}")
    print(f"   CONTROLE y=585 (plus bas)  : moyenne={m2:6.1f} ecart-type={s2:6.2f}")
    # ou se termine la bande ? premiere ligne sous y=150 dont l'ecart-type explose
    for y in range(150,320):
        _,s3,_,_ = stat(im,y)
        if s3>2:
            print(f"   premiere ligne non uniforme sous le bandeau : y={y} (ecart-type={s3:.1f}) -> bas de bande = y{y-1}")
            break
    else:
        print("   bande uniforme jusqu'a y=319 au moins")
