#!/usr/bin/env python3
# 17 - Garde du constat A1 : le 3e compteur n'est pas AILLEURS dans l'image. On cherche TOUS les
# pixels cyan (la couleur des chiffres de compteur, (127,212,217) mesuree en 12) dans l'image
# entiere, et on donne leur bbox par groupe de lignes.
# Controle positif : restreinte aux lignes des tuiles (y_panneau 260..320, soit REF y 712..772 et
# JEU-2400 y 991..1051 / JEU-1920 y 511..571), la reference doit rendre TROIS groupes de cyan en x.
# Sur l'image ENTIERE la reference en rend davantage : le medaillon de chaleur du bandeau haut en
# porte aussi (y des 141) - c'est pourquoi la garde se lit sur la bande des tuiles.
# Controle negatif : aucune autre couleur ne doit passer le test (on imprime la couleur mediane
# des pixels retenus : elle doit etre le cyan).
from PIL import Image
R = "/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel"
for nom, chemin, y0 in [("REF-nominal", R+"/reputation/reference-1080x2102.png", 452),
                    ("JEU-2400", R+"/passe-complete-2026-12-22/002-screen-b3-reputation-1080x2400.png", 731),
                    ("JEU-1920", R+"/passe-complete-2026-12-22/002-screen-b3-reputation-1080x1920.png", 251)]:
  for etiq, ya, yb in (("IMAGE ENTIERE", 0, None), ("bande des tuiles", y0+260, y0+320)):
      im = Image.open(chemin).convert("RGB"); px = im.load(); w, h = im.size
      yb = yb or h
      pts = [(x, y) for y in range(ya, yb) for x in range(0, w, 2)
             if px[x, y][1] > 140 and px[x, y][2] > 140 and px[x, y][0] < px[x, y][1] - 50]
      print(f"=== {nom} [{etiq}] taille={im.size} y=[{ya},{yb}] : {len(pts)} px cyan")
      if not pts:
          print('   aucun'); continue
      cols = [px[x, y] for x, y in pts]
      med = tuple(sorted(c[i] for c in cols)[len(cols)//2] for i in range(3))
      print(f"   couleur mediane des pixels retenus = {med}")
      ys = sorted(set(y for _, y in pts)); print(f"   etendue y = [{ys[0]},{ys[-1]}]")
      xs = sorted(set(x for x, _ in pts)); groupes, cur = [], None
      for x in xs:
          if cur is None or x > cur[1] + 30: 
              if cur: groupes.append(tuple(cur))
              cur = [x, x]
          else: cur[1] = x
      if cur: groupes.append(tuple(cur))
      print(f"   groupes en x ({len(groupes)}) : {groupes}")
