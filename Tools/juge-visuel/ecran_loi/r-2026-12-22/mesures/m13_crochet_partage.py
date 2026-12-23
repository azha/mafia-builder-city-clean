# m13 — le crochet, le filet or et le losange sont-ils le MEME objet d'un ecran a l'autre ?
# Diff binaire de la fenetre, d'ecran a ecran. 0 px => chrome partage, pas un defaut de ㉛.
# Controle positif : la fenetre du titre d'ecran, elle, doit differer entre ces memes ecrans.
import sys; sys.path.insert(0,"/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel/ecran_loi/r-2026-12-22/mesures")
from outils import *
from PIL import ImageChops
P="/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel/planches-client2-2026-12-22/"
A=ouvrir(P+"E05_Loi_1080x2400.png"); B=ouvrir(P+"E01_Journal_1080x2400.png"); D=ouvrir(P+"E07_Boutique_1080x2400.png")
def dif(a,b,box,lab):
    x=ImageChops.difference(a.crop(box),b.crop(box)).convert("L"); n=sum(1 for v in x.getdata() if v>0)
    print(f"  {lab:52s} px differents = {n}")
for lab,box in (("crochet (0,40)-(200,110)",(0,40,200,110)),
                ("filet or (200,135)-(900,150)",(200,135,900,150)),
                ("losange (500,205)-(580,245)",(500,205,580,245)),
                ("[controle positif] titre (40,545)-(760,600)",(40,545,760,600))):
    dif(A,B,box,lab+"  Loi vs Journal"); dif(A,D,box,lab+"  Loi vs Boutique")
