# m00 — les rendus du jour sont-ils identiques aux references ratifiees du dossier ?
# Controle positif : une image comparee a elle-meme => 0 px.
# Controle negatif : cadre 67 vs cadre 68 => doit differer largement.
from PIL import Image, ImageChops
import hashlib, sys
D="/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel/ecran_loi/"
S="/home/erutheone/.cache/claude-tmp/claude-1000/s/689928088923/scratchpad/loi-ref/"
def ouvrir(p):
    im=Image.open(p).convert("RGB"); print("  ouvert", p, im.size, "sha256", hashlib.sha256(open(p,'rb').read()).hexdigest()[:16]); return im
def diff(a,b,label):
    d=ImageChops.difference(a,b).convert("L")
    n=sum(1 for v in d.getdata() if v>0)
    print(f"  {label}: px differents = {n} / {a.size[0]*a.size[1]} ({100*n/(a.size[0]*a.size[1]):.3f} %), max = {max(d.getdata())}")
    return n
print("[identite des references]")
r67=ouvrir(D+"reference-1080x2102.png"); r68=ouvrir(D+"reference-avocat-1080x2102.png")
c67=ouvrir(S+"cadre-67.png"); c68=ouvrir(S+"cadre-68.png")
diff(r67,c67,"reference-1080x2102 vs rendu du jour cadre 67")
diff(r68,c68,"reference-avocat vs rendu du jour cadre 68")
print("[controle positif] ", end=""); diff(r67,r67.copy(),"r67 vs r67")
print("[controle negatif] ", end=""); diff(c67,c68,"cadre 67 vs cadre 68")
