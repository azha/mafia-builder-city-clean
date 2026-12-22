# -*- coding: utf-8 -*-
# Marque grise en haut a gauche (x<90, y 45..80) : presente ? sur quels ecrans ? absente de la maquette ?
# Controle positif : la meme fenetre sur la REFERENCE doit etre vide (fond uni du HUD).
from PIL import Image
BASE="/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel/"
F=[("REF cadre54",BASE+"ecran_distribution/reference-1080x2102.png"),
   ("E04 2400",BASE+"planches-client2-2026-12-22/E04_Distribution_1080x2400.png"),
   ("E04 1920",BASE+"planches-client2-2026-12-22/E04_Distribution_1080x1920.png"),
   ("E01 Journal",BASE+"planches-client2-2026-12-22/E01_Journal_1080x2400.png"),
   ("E05 Loi",BASE+"planches-client2-2026-12-22/E05_Loi_1080x2400.png")]
for nm,p in F:
    im=Image.open(p).convert("RGB"); px=im.load()
    print("OUVERT %-12s %-42s %s"%(nm,p.split('/')[-1],im.size))
    fond=[]
    for y in range(45,85):
        for x in range(200,300): fond.append(px[x,y])
    f=tuple(sorted([c[i] for c in fond])[len(fond)//2] for i in range(3))
    pts=[(x,y) for y in range(40,95) for x in range(0,120)
         if max(abs(px[x,y][i]-f[i]) for i in range(3))>22]
    if pts:
        xs=[p[0] for p in pts]; ys=[p[1] for p in pts]
        c=[sorted([px[a,b][i] for a,b in pts])[len(pts)//2] for i in range(3)]
        print("    fond=%s  %d px hors fond  bbox=(%d,%d,%d,%d)  couleur mediane=%s"%(f,len(pts),min(xs),min(ys),max(xs),max(ys),tuple(c)))
    else:
        print("    fond=%s  AUCUN px hors fond dans x0..120 y40..95"%(f,))

print("\n== marque GRISE seule (gris : max-min canal < 28, L>45) ==")
def Lv(v): return 0.2126*v[0]+0.7152*v[1]+0.0722*v[2]
for nm,p in F:
    im=Image.open(p).convert("RGB"); px=im.load()
    pts=[(x,y) for y in range(40,100) for x in range(0,150)
         if max(px[x,y])-min(px[x,y])<28 and Lv(px[x,y])>45]
    if pts:
        xs=[q[0] for q in pts]; ys=[q[1] for q in pts]
        c=[sorted([px[a,b][i] for a,b in pts])[len(pts)//2] for i in range(3)]
        print("  %-12s %s : %4d px gris  bbox=(%d,%d,%d,%d)  mediane=%s"%(nm,im.size,len(pts),min(xs),min(ys),max(xs),max(ys),tuple(c)))
    else:
        print("  %-12s %s : AUCUN px gris"%(nm,im.size))
