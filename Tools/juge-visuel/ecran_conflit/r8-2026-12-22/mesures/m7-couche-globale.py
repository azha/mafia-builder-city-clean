"""m7 — Couche globale : palette quantifiée, luminance moyenne, densité d'encre, rythme.

Zone comparée = le CORPS de l'écran seul (sous le décor/HUD, au-dessus de la barre d'onglets
du jeu / du bord du gabarit .tel) : réf y 434..2090, jeu y 504..2150. Hors chrome : le HUD, le
décor de scène et la barre d'onglets ne sont pas du contenu d'écran.

Contrôle positif : la part du crème (242,236,224) — le panneau de réplique a la même boîte
                   des deux côtés (980x198 vs 978x198, m1), donc la même part d'aire.
Contrôle négatif : la part du bleu de la barre basse, que la réf porte sur 317 px de haut et
                   le jeu sur 259 px (citation sur 2 lignes vs 1) — doit différer.
"""
import outils as O

print("== m7 — couche globale du CORPS ==")

ZONES = [("RÉFÉRENCE", O.REF, 434, 2090), ("JEU (128-2400)", O.C128_2400, 504, 2150)]


def palette(chemin, y0, y1, n=8):
    im, px = O.ouvrir(chemin)
    sous = im.crop((0, y0, 1080, y1))
    q = sous.quantize(colors=n, method=2).convert("RGB")
    cnt = q.getcolors(1 << 20)
    tot = sum(c for c, _ in cnt)
    cnt.sort(reverse=True)
    return [(col, 100.0 * c / tot) for c, col in cnt], tot


for lab, p, y0, y1 in ZONES:
    pal, tot = palette(p, y0, y1)
    im, px = O.ouvrir(p)
    lums = sorted(O.lum(px[x, y]) for y in range(y0, y1, 3) for x in range(0, 1080, 3))
    encre = sum(1 for v in lums if v > 60)
    print("\n   %s  (y %d..%d, %d px)" % (lab, y0, y1, tot))
    print("      palette : %s"
          % "  ".join("%s %.1f%%" % (c, pc) for c, pc in pal))
    print("      luminance moyenne %.2f   médiane %.2f   densité d'encre (lum>60) %.2f %%"
          % (sum(lums) / len(lums), lums[len(lums) // 2], 100.0 * encre / len(lums)))

print("\n-- rythme vertical : grandes frontières, en %% de la hauteur du corps --")
FRONT = [
    ("haut de la bande de titre", 434, 504),
    ("filet sous la bande",       604, 674),
    ("haut du panneau crème",     643, 714),
    ("bas du panneau crème",      840, 911),
    ("intitulé de section",       874, 948),
    ("haut carte 1",              922, 997),
    ("bas carte 4",              1633, 1698),
    ("filet haut barre basse",   1780, 1893),
    ("haut du bouton",           1938, 1994),
]
HR, HC = 2090 - 434, 2150 - 504
print("   %-28s réf y (%% corps)        jeu y (%% corps)      delta %%" % "frontière")
for lab, ry, cy in FRONT:
    pr = 100.0 * (ry - 434) / HR
    pc = 100.0 * (cy - 504) / HC
    print("   %-28s %5d (%5.1f %%)        %5d (%5.1f %%)     %+5.1f"
          % (lab, ry, pr, cy, pc, pc - pr))

print("\n-- contrôles --")
im, px = O.ouvrir(O.REF)
nr = sum(1 for y in range(434, 2090, 2) for x in range(0, 1080, 2)
         if px[x, y][0] > 230 and px[x, y][2] > 210)
im2, px2 = O.ouvrir(O.C128_2400)
nc = sum(1 for y in range(504, 2150, 2) for x in range(0, 1080, 2)
         if px2[x, y][0] > 230 and px2[x, y][2] > 210)
tr = len(range(434, 2090, 2)) * len(range(0, 1080, 2))
tc = len(range(504, 2150, 2)) * len(range(0, 1080, 2))
print("   part du crème : réf %.2f %%   jeu %.2f %%   delta %+.2f pt -> %s"
      % (100.0 * nr / tr, 100.0 * nc / tc, 100.0 * nc / tc - 100.0 * nr / tr,
         "OK" if abs(100.0 * nc / tc - 100.0 * nr / tr) < 0.6 else "DISCRIMINE"))
hr, hc = 2090 - 1780, 2150 - 1893
print("   contrôle NÉGATIF hauteur de la barre basse : réf %d px, jeu %d px -> %s"
      % (hr, hc, "DISCRIMINE" if abs(hr - hc) > 10 else "INSTRUMENT MUET"))
