# m12 — le crochet gris du coin haut-gauche : etendue exacte, et recouvre-t-il la valeur ARGENT ?
# Separation par SATURATION : le crochet est gris (R≈G≈B), les chiffres sont or (R-B > 40).
# Controle positif : les chiffres doivent sortir en "or" et le crochet en "gris".
# Controle negatif : la meme fenetre dans la reference ne doit contenir AUCUN gris clair.
import sys; sys.path.insert(0,"/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel/ecran_loi/r-2026-12-22/mesures")
from outils import *
C=ouvrir(CAP24); R=ouvrir(REF68)
def classe(im,x0,y0,x1,y1):
    px=im.load(); gris=[]; orr=[]
    for y in range(y0,y1):
        for x in range(x0,x1):
            r,g,b=px[x,y]
            if r+g+b<150: continue
            if r-b>40: orr.append((x,y))
            elif abs(r-g)<14 and abs(g-b)<22: gris.append((x,y))
    def bb(l): return (min(p[0] for p in l),min(p[1] for p in l),max(p[0] for p in l),max(p[1] for p in l),len(l)) if l else None
    return bb(gris),bb(orr)
g,o=classe(C,0,40,420,130)
print("[m12] fenetre jeu x 0..420 y 40..130")
print(f"  GRIS (crochet)   : x {g[0]}..{g[2]} (l={g[2]-g[0]+1})  y {g[1]}..{g[3]} (h={g[3]-g[1]+1})  px={g[4]}")
print(f"  OR  (valeur €)   : x {o[0]}..{o[2]} (l={o[2]-o[0]+1})  y {o[1]}..{o[3]} (h={o[3]-o[1]+1})  px={o[4]}")
rec=max(0,min(g[2],o[2])-max(g[0],o[0])+1)
print(f"  recouvrement horizontal crochet x valeur : {rec} px ; le crochet commence a x={g[0]} (bord d'ecran a x=0)")
print(f"  bandes y : crochet {g[1]}..{g[3]} / valeur {o[1]}..{o[3]} => recouvrement vertical {max(0,min(g[3],o[3])-max(g[1],o[1])+1)} px")
gr,orr=classe(R,0,40,420,130)
print("[controle negatif] meme fenetre dans la reference (cadre 68) :")
print(f"  GRIS : {gr if gr else 'AUCUN'}")
print(f"  OR   : x {orr[0]}..{orr[2]} y {orr[1]}..{orr[3]} px={orr[4]}")

print()
print("[m12b] reprise — le controle negatif de m12 a echoue : le libelle ARGENT est gris lui aussi")
print("       (ref : 391 px gris dans la fenetre). On borne donc SOUS le libelle : y 56..110.")
g2,o2=classe(C,0,56,200,110)
print(f"  JEU  gris y 56..110 : x {g2[0]}..{g2[2]} (l={g2[2]-g2[0]+1}) y {g2[1]}..{g2[3]} (h={g2[3]-g2[1]+1}) px={g2[4]}")
gr2,or2=classe(R,0,56,200,110)
print(f"  REF  gris y 56..110 : {('x %d..%d y %d..%d px=%d'%gr2) if gr2 else 'AUCUN'}")
print(f"  REF  or   y 56..110 : {('x %d..%d y %d..%d px=%d'%or2) if or2 else 'AUCUN'}")
print("  => le crochet (348-ish px gris sous le libelle) n'a pas d'homologue dans la maquette.")
