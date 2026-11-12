#!/usr/bin/env python3
"""Planches de lecture : l'ascenseur a sa taille reelle, et le panneau de refus ref/jeu
cote a cote. Aucune mesure ici, seulement de quoi REGARDER ce que les chiffres disent."""
import os
from PIL import Image
D=os.path.dirname(os.path.dirname(os.path.abspath(__file__))); M=os.path.dirname(os.path.abspath(__file__))
def op(p):
    im=Image.open(p).convert("RGB"); print(f"  OUVERT {os.path.relpath(p,D)} -> {im.size}"); return im
# 1) l'ascenseur, bande x 960..1040 des deux planches de E14a/1920 + de E14c/1920 (sans ascenseur)
a=op(f"{D}/captures/E14a_Renseignement_1080x1920.png")
b=op(f"{D}/captures/E14a_Renseignement_bas_1080x1920.png")
c=op(f"{D}/captures/E14c_Renseignement_1080x1920.png")
crops=[a.crop((950,845,1040,1250)), b.crop((950,845,1040,1250)), c.crop((950,845,1040,1375))]
W=sum(x.size[0]+16 for x in crops); H=max(x.size[1] for x in crops)
pl=Image.new("RGB",(W,H),(90,0,0)); x=0
for cr in crops: pl.paste(cr,(x,0)); x+=cr.size[0]+16
pl.save(f"{M}/q2-ascenseur.png"); print("  ecrit mesures/q2-ascenseur.png ->",pl.size)
print("  gauche: E14a/1920 HAUT · milieu: E14a/1920 BAS · droite: E14c/1920 (liste qui tient)")
# 2) panneau de refus ref vs jeu
r=op(f"{D}/reference/cadre-175.png"); j=op(f"{D}/captures/E14c_Renseignement_1080x1920.png")
cr=r.crop((40,1795,1040,1975)); cj=j.crop((40,1395,1040,1575))
pl2=Image.new("RGB",(1000,cr.size[1]+cj.size[1]+18),(90,0,0))
pl2.paste(cr,(0,0)); pl2.paste(cj,(0,cr.size[1]+18))
pl2.save(f"{M}/q3-panneau.png"); print("  ecrit mesures/q3-panneau.png ->",pl2.size)
print("  haut: REF cadre-175 (y 1795..1975) · bas: JEU E14c/1920 (y 1395..1575) — meme echelle en X")
