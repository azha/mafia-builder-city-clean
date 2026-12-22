# 10 — planche visuelle de la difference (reference | capture alignee | difference amplifiee)
from commun import Vue, dmax
from PIL import Image
import os
D=os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
ref=Vue('reference-1080x2102.png')
ali=Image.open(os.path.join(D,'mesures','capture-alignee.png')).convert('RGB')
print('OUVERT %-46s %s'%('mesures/capture-alignee.png',ali.size))
ap=ali.load()
dif=Image.new('RGB',ref.im.size)
dp=dif.load()
for y in range(ref.h):
    for x in range(ref.w):
        d=dmax(ref.px[x,y],ap[x,y])
        v=min(255,d*4)
        dp[x,y]=(v,v//2,0) if d>22 else (0,0,v)
dif.save(os.path.join(D,'mesures','diff-amplifiee.png'))
print('  ECRIT mesures/diff-amplifiee.png (orange = ecart>22/255, bleu = ecart faible x4)')
# planche reduite cote a cote
W=360
a=ref.im.resize((W,int(2102*W/1080)),Image.LANCZOS)
b=ali.resize((W,int(2102*W/1080)),Image.LANCZOS)
c=dif.resize((W,int(2102*W/1080)),Image.LANCZOS)
m=Image.new('RGB',(W*3+16,a.size[1]),(20,20,20))
m.paste(a,(0,0)); m.paste(b,(W+8,0)); m.paste(c,(2*W+16,0))
m.save(os.path.join(D,'mesures','planche-01-vue-densemble.png'))
print('  ECRIT mesures/planche-01-vue-densemble.png %s (gauche=maquette #22, milieu=jeu aligne, droite=diff)'%(m.size,))
