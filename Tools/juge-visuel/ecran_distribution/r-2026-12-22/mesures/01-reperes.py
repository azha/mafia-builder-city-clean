# Reperes horizontaux : ou commencent/finissent plaque de titre, liege, bande basse.
# Controle positif : largeur des deux images = 1080 (meme X, facteur x3,6 identique).
from PIL import Image
import sys
BASE="/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel/"
F={"ref54":BASE+"ecran_distribution/reference-1080x2102.png",
   "cap2400":BASE+"planches-client2-2026-12-22/E04_Distribution_1080x2400.png",
   "cap1920":BASE+"planches-client2-2026-12-22/E04_Distribution_1080x1920.png"}
def prof(name):
    im=Image.open(F[name]).convert("RGB"); print(name, F[name].split('/')[-1], im.size)
    px=im.load(); W,H=im.size
    prev=None
    for y in range(H):
        # mediane grossiere : moyenne de 9 points repartis
        s=[0,0,0]
        for x in range(60,1021,120):
            p=px[x,y]
            s[0]+=p[0]; s[1]+=p[1]; s[2]+=p[2]
        c=(s[0]//9,s[1]//9,s[2]//9)
        if prev is None or max(abs(c[i]-prev[i]) for i in range(3))>=14:
            print("   y=%4d  mean=%s"%(y,c))
            prev=c
    print()
for n in sys.argv[1:] or ["ref54","cap2400"]:
    prof(n)
