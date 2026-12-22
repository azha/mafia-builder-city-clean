#!/usr/bin/env python3
# 11 - compléments : toutes les grandeurs citées en §3 qui n'avaient pas de script à elles,
#      et reprise des trois mesures fautives signalées à la relecture :
#      (a) chiffres du bandeau au canon — la fenetre mordait sur la barre d'argent (y122..127) ;
#      (b) profil de la lueur cyan — x0 recevait une valeur de y ;
#      (c) hauteurs comparees capitale vs encre de ligne — on ne compare plus que capitale a
#          capitale, et hauteur d'x a hauteur d'x.
# Controle positif : la capitale « L » de « L'horizon », 45 px des deux cotes (deja vu en 05).
# Controle negatif : la capitale « D » du titre de carte, qui DOIT differer de la « L » de la ref.
from PIL import Image
import os

D = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
def op(rel):
    p = os.path.join(D, rel)
    im = Image.open(p).convert("RGB")
    print(f"--- {os.path.basename(p)} {im.size[0]}x{im.size[1]}")
    return im
def lum(p): return 0.2126*p[0]+0.7152*p[1]+0.0722*p[2]

def glyphe(im, x0, x1, y0, y1, nom, s=30):
    """extent vertical d'encre dans une fenetre etroite = un seul glyphe"""
    px = im.load()
    v = sorted(lum(px[x, y]) for y in range(y0, y1) for x in range(x0, x1))
    bg = v[len(v)//2]
    ys = [y for y in range(y0, y1) if any(lum(px[x, y]) > bg+s for x in range(x0, x1))]
    xs = [x for x in range(x0, x1) if any(lum(px[x, y]) > bg+s for y in range(y0, y1))]
    if not ys:
        print(f"     {nom}: AUCUNE ENCRE (fond={bg:.1f})"); return None
    print(f"     {nom}: y {ys[0]}..{ys[-1]}  HAUTEUR={ys[-1]-ys[0]+1} px  x {xs[0]}..{xs[-1]} (fond={bg:.1f})")
    return ys[-1]-ys[0]+1

def profil_or(im, x0, x1, y0, y1, nom):
    """compte de pixels dores par ligne : montre ou s'arrete un chiffre et ou commence autre chose"""
    px = im.load()
    print(f"     {nom} (x{x0}..{x1}) :")
    cur = None
    for y in range(y0, y1):
        n = sum(1 for x in range(x0, x1) if px[x, y][0] > 150 and px[x, y][0]-px[x, y][2] > 55)
        if n >= 2:
            cur = [y, y, n] if cur is None else [cur[0], y, max(cur[2], n)]
        else:
            if cur: print(f"        bande y {cur[0]}..{cur[1]} h={cur[1]-cur[0]+1} (max {cur[2]} px/ligne)")
            cur = None
    if cur: print(f"        bande y {cur[0]}..{cur[1]} h={cur[1]-cur[0]+1} (max {cur[2]} px/ligne)")

def med(im, x0, x1, y0, y1):
    px = im.load()
    v = [px[x, y] for y in range(y0, y1) for x in range(x0, x1)]
    return tuple(sorted(c[i] for c in v)[len(v)//2] for i in range(3))

REF = op("reference-1080x2102.png")
J03 = op("captures/J03_HorizonPied_cbdae41a5_b64537793ca928205ab61b50e3226110b6f21e243_1080x2400.png")
J05 = op("captures/J05_HorizonVide_cbdae41a5_b64537793ca928205ab61b50e3226110b6f21e243_1080x2400.png")
HUD = op("hud-canon-1176.png")

print("A. (a) BANDEAU : bandes dorees ligne a ligne, pour separer chiffres et barre d'argent")
profil_or(HUD, 92, 180, 40, 150, "canon, colonne des chiffres « 24 »")
profil_or(HUD, 48, 270, 40, 150, "canon, bloc entier (chiffres + barre)")
profil_or(J03, 96, 170, 40, 140, "jeu, colonne des chiffres « 00 »")
print("   aile droite : un seul glyphe, hors de la ligne du dessus")
glyphe(HUD, 1023, 1052, 64, 125, "canon, « 2 » de 21:40")
glyphe(J03, 935, 968, 62, 108, "jeu, « A » de Aube")
glyphe(HUD, 836, 866, 30, 66, "canon, « J » de JOUR")
glyphe(J03, 955, 982, 20, 56, "jeu, « J » de JOUR")
print()

print("B. (b) LUEUR CYAN des compteurs : grille de points DANS le compteur 1, loin du texte")
print("   REF  compteur 1 : boite y679..792 ; JEU : boite y767..917 ; meme x (echelle 1:1)")
#   bande homologue : juste SOUS les chiffres (REF chiffres 701..741 ; JEU 812..852)
for lab, im, yb, ytext in (("REF", REF, 792, (746, 754)), ("JEU", J03, 917, (855, 861))):
    px = im.load()
    print(f"   {lab} : bande sans texte y{ytext[0]}..{ytext[1]}")
    print("      x+6 du bord gauche :", med(im, 57, 65, ytext[0], ytext[1]),
          " x+30 :", med(im, 81, 89, ytext[0], ytext[1]),
          " centre (x204) :", med(im, 200, 208, ytext[0], ytext[1]),
          " x-6 du bord droit :", med(im, 352, 360, ytext[0], ytext[1]))
    print("      juste au-dessus du bord bas (y-8) :", med(im, 150, 260, yb-9, yb-5),
          " ; milieu de boite, colonne vide (x=330) :", med(im, 326, 334, ytext[0], ytext[1]))
print()

print("C. (c) CAPITALE contre CAPITALE, hauteur d'x contre hauteur d'x")
print("   capitales :")
glyphe(REF, 332, 360, 500, 570, "REF  « L » de L'horizon (titre d'ecran)")
glyphe(J03, 331, 362, 590, 660, "JEU  « L » de L'horizon (titre d'ecran)")
glyphe(REF, 117, 145, 870, 925, "REF  « L » de Le second couteau (titre de carte)")
glyphe(J03, 123, 160, 1015, 1075, "JEU  « D » de Des consignes (titre de carte)")
glyphe(J03, 120, 160, 1080, 1125, "JEU  « V » de Vos ordres (description)")
glyphe(J03, 155, 196, 1170, 1215, "JEU  « V » de Vous avez (condition)")
glyphe(J03, 85, 130, 1665, 1725, "JEU  « C » de Ce qui s'ouvre (titre de panneau)")
glyphe(J05, 85, 130, 1885, 1945, "JEU  « L » de Les cartes (titre de panneau)")
glyphe(J05, 150, 190, 1140, 1185, "JEU  « P » de Palier 2")
glyphe(REF, 326, 356, 1925, 1975, "REF  « P » de PRENDRE (libelle du CTA)")
glyphe(J03, 433, 462, 1940, 1990, "JEU  « L » de La prendre (libelle du CTA)")
print("   hauteurs d'x (lettre ronde sans jambage) :")
glyphe(REF, 148, 164, 965, 1000, "REF  « u » de « un lieutenant » (condition)")
glyphe(J03, 196, 216, 1168, 1215, "JEU  « o » de « Vous » (condition)")
glyphe(REF, 126, 142, 1008, 1040, "REF  « d » ? fenetre de controle, ligne 2 de la carte 1")
print("   encre de ligne entiere (hampe haute -> jambage bas), condition :")
glyphe(REF, 148, 590, 965, 1000, "REF  « un lieutenant qui tient depuis dix jours »")
glyphe(J03, 155, 790, 1168, 1215, "JEU  « Vous avez traite assez d'exceptions. »")
print()

print("D. boite des PALIERS (J05) et centrage du bloc de l'etat vide")
px = J05.load()
ys = [y for y in range(956, 1786) if abs(px[500, y][0]-13) < 4 and abs(px[500, y][1]-22) < 5
      and abs(px[500, y][2]-34) < 6]
xs = [x for x in range(55, 1035) if abs(px[x, 1250][0]-13) < 4 and abs(px[x, 1250][1]-22) < 5
      and abs(px[x, 1250][2]-34) < 6]
print(f"   fond (13,22,34) sur x=500 : y {ys[0]}..{ys[-1]} (h={ys[-1]-ys[0]+1}) ; sur y=1250 : "
      f"x {xs[0]}..{xs[-1]} (l={xs[-1]-xs[0]+1})")
print(f"   .elast interieur 956..1786, centre 1371 ; bloc 979..{ys[-1]} centre {(979+ys[-1])//2} ;"
      f" vide sous le bloc = {1786-ys[-1]} px")
print()

print("E. 1080x1920 : piles verticales et fondu du bas de la fenetre de liste")
def rle(im, x, y0, y1, tol=4):
    px = im.load(); out = []; cur = px[x, y0]; s = y0; acc = [cur]
    for y in range(y0+1, y1):
        p = px[x, y]
        if max(abs(p[i]-cur[i]) for i in range(3)) <= tol: acc.append(p)
        else:
            m = tuple(sorted(c[i] for c in acc)[len(acc)//2] for i in range(3))
            out.append((s, y-1, y-s, m)); s = y; cur = p; acc = [p]
    m = tuple(sorted(c[i] for c in acc)[len(acc)//2] for i in range(3))
    out.append((s, y1-1, y1-s, m)); return out
for nom, rel, x, a, b in (
        ("J03_1920 x=62", "captures/J03_HorizonPied_cbdae41a5_b64537793ca928205ab61b50e3226110b6f21e243_1080x1920.png", 62, 840, 1230),
        ("J03_1920 x=90 (sur la carte, fondu)", "captures/J03_HorizonPied_cbdae41a5_b64537793ca928205ab61b50e3226110b6f21e243_1080x1920.png", 90, 1080, 1130),
        ("J03_1920B x=90", "captures/J03_HorizonPiedBas_cbdae41a5_b64537793ca928205ab61b50e3226110b6f21e243_1080x1920.png", 90, 840, 1230),
        ("J05_1920 x=62", "captures/J05_HorizonVide_cbdae41a5_b64537793ca928205ab61b50e3226110b6f21e243_1080x1920.png", 62, 840, 1919)):
    im = Image.open(os.path.join(D, rel)).convert("RGB")
    print(f"   {nom}  ({im.size[0]}x{im.size[1]})")
    for s, e, n, m in rle(im, x, a, b):
        if n >= 2: print(f"      y {s:5d}..{e:5d} n={n:4d} rgb={m}")
