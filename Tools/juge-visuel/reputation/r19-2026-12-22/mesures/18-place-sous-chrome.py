#!/usr/bin/env python3
# 18 - Y a-t-il la PLACE pour le panneau de ㊲ sous le chrome a 1080x1920 ?
# Le panneau mesure 1627 px (01) et se pose a 43 px du bas (01) => il occupe 1670 px et ne laisse
# que 1920-1670 = 250 px au-dessus. On mesure, sur les captures SOUS CHROME de la meme passe,
# jusqu'ou descend l'encre du bandeau haut et jusqu'ou remonte celle d'une barre basse.
# Encre = lum > 70 sur au moins 8 colonnes de la ligne (evite un pixel isole du decor).
# Controle positif : sur 002 (㊲, ecran seul) la meme mesure doit rendre "aucune encre haute".
# Controle negatif : la ligne du milieu de l'image (contenu) doit, elle, porter de l'encre.
from PIL import Image
R = "/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel/passe-complete-2026-12-22"
def lum(p): return (p[0]*299+p[1]*587+p[2]*114)//1000
for nom in ["040-screen-2-carte-sous-chrome-1080x1920.png",
            "040-screen-2-carte-sous-chrome-1080x2400.png",
            "039-screen-2a-fiche-sous-chrome-1080x2400.png",
            "017-la-famille-1080x2400.png",
            "002-screen-b3-reputation-1080x1920.png"]:
    im = Image.open(R+"/"+nom).convert("RGB"); px = im.load(); w, h = im.size
    def encree(y): return sum(1 for x in range(0, w, 4) if lum(px[x, y]) > 70) >= 8
    bas_du_bandeau = None
    for y in range(0, h//2):
        if encree(y): bas_du_bandeau = y
        elif bas_du_bandeau is not None and y - bas_du_bandeau > 40: break
    haut_barre_basse = None
    for y in range(h-1, h//2, -1):
        if encree(y): haut_barre_basse = y
        elif haut_barre_basse is not None and haut_barre_basse - y > 40: break
    print(f"{nom:48s} taille={im.size}")
    print(f"   bandeau haut : encre jusqu'a y={bas_du_bandeau} | barre basse : encre a partir de "
          f"y={haut_barre_basse} (hauteur {h-haut_barre_basse if haut_barre_basse else 0} px)")
    print(f"   controle- ligne mediane y={h//2} encree ? {encree(h//2)}")

# --- complement : la capture 037, laissee par le test SOUS CHROME de ㊲ lui-meme (FAIL),
# donne le chrome EXACT du chemin joueur Plus -> LA REPUTATION.
print()
print("--- 037 (menu Plus, laisse par Capture_EcranReputation_SousChrome en FAIL) ---")
im = Image.open(R + "/037-menu-plus-1080x2400.png").convert("RGB")
px = im.load(); w, h = im.size
def enc(y): return sum(1 for x in range(0, w, 4) if lum(px[x, y]) > 70)
print(f"taille={im.size}")
bas = max(y for y in range(0, 500) if enc(y) >= 8)
# barre d'onglets du bas : premiere ligne, en remontant, d'une zone continue d'encre
haut = None
for y in range(h - 1, h // 2, -1):
    if enc(y) >= 8: haut = y
    elif haut is not None and haut - y > 60: break
print(f"   bandeau haut : encre jusqu'a y={bas} ; barre d'onglets : a partir de y={haut} "
      f"(hauteur {h-haut} px)")
print(f"   place libre entre les deux = {haut-bas} px ; le panneau de ㊲ en demande 1627 (+43 de marge)")
