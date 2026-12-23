# m08 — les trois objets du haut sont-ils PARTAGES par les autres ecrans de la meme serie ?
# (filet or y=141-142, losange sous la jauge, crochet gris du coin haut-gauche)
# Controle positif : la jauge CHALEUR est au meme endroit sur tous => chrome commun.
# Controle negatif : le titre d'ecran, lui, doit differer d'un ecran a l'autre.
import sys; sys.path.insert(0,"/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel/ecran_loi/r-2026-12-22/mesures")
from outils import *
P="/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel/planches-client2-2026-12-22/"
for f in ("E05_Loi_1080x2400.png","E01_Journal_1080x2400.png","E07_Boutique_1080x2400.png"):
    im=ouvrir(P+f)
    filet=med(im,100,141,400,142)
    los=bbox_encre(im,500,205,580,250,med(im,300,260,700,280))
    cro=bbox_encre(im,0,50,90,85,med(im,200,60,300,80))
    print(f"    filet y141 #%02x%02x%02x | losange {('x %d..%d y %d..%d px=%d'%los[:5]) if los else 'ABSENT'} | crochet {('x %d..%d y %d..%d px=%d'%cro[:5]) if cro else 'ABSENT'}"%filet)
