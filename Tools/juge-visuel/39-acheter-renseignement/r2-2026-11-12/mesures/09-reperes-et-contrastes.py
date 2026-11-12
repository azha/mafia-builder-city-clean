#!/usr/bin/env python3
"""Correspondance des reperes (offset en Y) + contrastes texte/fond du panneau de refus.
Echelle en X : 1080 px = 300 CSS des DEUX cotes (dossier.md) -> rapport 1,000, aucune
mise a l'echelle n'est appliquee. En Y il n'y a pas de rapport : on pose un OFFSET par
ancrage sur les traits de bordure pleins, et on verifie que deux ancres independantes
donnent le meme offset (sinon l'echelle est fausse et tout le reste avec)."""
import os
from PIL import Image
D=os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
def op(p):
    im=Image.open(p).convert("RGB"); print(f"  OUVERT {os.path.relpath(p,D)} -> {im.size}"); return im
def lr(c):
    def f(v):
        v/=255.0; return v/12.92 if v<=0.04045 else ((v+0.055)/1.055)**2.4
    return .2126*f(c[0])+.7152*f(c[1])+.0722*f(c[2])
def ct(a,b):
    la,lb=lr(a),lr(b); return (max(la,lb)+.05)/(min(la,lb)+.05)
def med(im,x0,y0,x1,y1):
    px=list(im.crop((x0,y0,x1,y1)).getdata()); n=len(px)
    return tuple(sorted(c[k] for c in px)[n//2] for k in range(3))

print("=== CORRESPONDANCE DES REPERES (annexe 3) ===")
print("  X : 1080 px <-> 300 CSS des deux cotes  =>  rapport 1,000 ; aucune mise a l'echelle.")
print("  Y : offsets, par ancrage sur les traits pleins (42,54,72)/(42,53,73)")
anc = {
 "haut du hublot":        (825, 849, 951),
 "haut de la rangee 1":   (854, 875, 976),
 "bas de la rangee 3":    (1196, 1192, 1293),
 "bas du hublot (refus)": (1769, 1369, 1849),
 "haut du panneau refus": (1805, 1405, 1885),
 "bas du panneau refus":  (1961, 1559, 2039),
}
print(f"  {'ancre':24s} {'ref':>6s} {'1920':>6s} {'off':>6s} {'2400':>6s} {'off':>6s}")
o19=[];o24=[]
for k,(r,a,b) in anc.items():
    o19.append(a-r); o24.append(b-r)
    print(f"  {k:24s} {r:6d} {a:6d} {a-r:+6d} {b:6d} {b-r:+6d}")
print(f"  offsets 1920 : min={min(o19)} max={max(o19)} -> dispersion {max(o19)-min(o19)} px")
print(f"  offsets 2400 : min={min(o24)} max={max(o24)} -> dispersion {max(o24)-min(o24)} px")
print("  (la dispersion est le CUMUL des rangees -8 % assume ; les deux ancres du PANNEAU")
print("   de refus, elles, doivent concorder a quelques px : c'est ce qui valide la paire)")
for res,i in (("1920",1),("2400",2)):
    a=anc['bas du hublot (refus)'][i]-anc['bas du hublot (refus)'][0]
    b=anc['haut du panneau refus'][i]-anc['haut du panneau refus'][0]
    cc=anc['bas du panneau refus'][i]-anc['bas du panneau refus'][0]
    print(f"  {res} : offsets du bloc du bas (bas hublot / haut panneau / bas panneau) = "
          f"{a:+d} / {b:+d} / {cc:+d} -> dispersion {max(a,b,cc)-min(a,b,cc)} px "
          f"(c'est la paire panneau+hublot qui est validee par cette concordance)")

print("\n=== CONTRASTES texte/fond du panneau de refus ===")
r=op(f"{D}/reference/cadre-175.png"); c=op(f"{D}/captures/E14c_Renseignement_1080x1920.png")
d=op(f"{D}/reference/cadre-176.png"); e=op(f"{D}/captures/E14d_Renseignement_1080x1920.png")
fr=med(r,600,1940,900,1955); fj=med(c,600,1540,900,1552)
fd=med(d,600,1940,900,1955); fe=med(e,600,1540,900,1552)
print(f"  fond du panneau : ref175={fr} jeu E14c={fj}   |  ref176={fd} jeu E14d={fe}")
for lib,enc,fond in (("phrase rouge  ref175",(255,90,77),fr),("phrase rouge  E14c  ",(255,90,77),fj),
                     ("phrase orange ref176",(255,158,61),fd),("phrase orange E14d  ",(255,158,61),fe),
                     ("surtitre      ref175",(138,151,156),fr),("surtitre      E14c  ",(138,151,156),fj)):
    print(f"  {lib} : contraste WCAG = {ct(enc,fond):.2f}:1")
