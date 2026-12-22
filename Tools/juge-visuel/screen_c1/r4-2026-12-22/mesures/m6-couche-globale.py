# m6 — COUCHE GLOBALE : palette quantifiee, luminance moyenne, densite d'encre, et le DECOR
# au-dessus du panneau (ecart ASSUME au dossier du 08/10 : « aplat au lieu du fond peint »).
# Tout se mesure sur le RECT DU PANNEAU (repere m1) pour que la ref 2102 et la capture 2400
# soient comparables ; le decor se mesure a part, sur la bande au-dessus du panneau.
# Controle POSITIF : part de la couleur de fond dominante dans le rect du panneau.
# Controle NEGATIF : ecart-type des lignes du decor (un APLAT rend ~0, un fond PEINT non).
import sys, os
sys.path.insert(0, os.path.dirname(__file__))
from outils import *

print("== m6 : couche globale ==")

PANNEAU = {"REF125": (21, 457, 1058, 2071), "CAP073": (18, 526, 1061, 2128),
           "CAP013a": (18, 526, 1061, 2377), "CAP013b": (18, 426, 1061, 1897)}
# bande de decor : au-dessus du panneau (hors chrome : REF 0..452 ; capture sous chrome 180..520)
DECOR = {"REF125": (0, 220, 1080, 450), "CAP073": (0, 290, 1080, 520),
         "CAP013a": (0, 290, 1080, 520), "CAP013b": (0, 190, 1080, 420)}

for cle in PANNEAU:
    im = ouvrir(cle)
    x0, y0, x1, y1 = PANNEAU[cle]
    rect = im.crop((x0, y0, x1 + 1, y1 + 1))
    petit = rect.resize((rect.width // 4, rect.height // 4), Image.LANCZOS)
    q = petit.quantize(colors=8, method=Image.MEDIANCUT).convert("RGB")
    cols = sorted(q.getcolors(1 << 20), reverse=True)
    tot = sum(c for c, _ in cols)
    print("   PANNEAU %s (%d x %d) — palette dominante :" % (PANNEAU[cle], x1 - x0 + 1, y1 - y0 + 1))
    for c, rgb in cols[:6]:
        print("      %-16s %5.2f %%" % (str(rgb), 100.0 * c / tot))
    # luminance moyenne + densite d'encre (part des pixels > 2x la luminance du fond dominant)
    fond = cols[0][1]
    lf = luminance(fond)
    px = petit.load()
    n = encre = 0
    somme = 0.0
    for yy in range(petit.height):
        for xx in range(petit.width):
            p = px[xx, yy]
            l = luminance(p)
            somme += l; n += 1
            if l > lf * 2 + 0.004:
                encre += 1
    print("      fond dominant %s | luminance moyenne %.4f | densite d'encre %.2f %%"
          % (str(fond), somme / n, 100.0 * encre / n))

    # --- decor au-dessus du panneau
    dx0, dy0, dx1, dy1 = DECOR[cle]
    dec = im.crop((dx0, dy0, dx1, dy1))
    dpx = dec.load()
    lignes = []
    for yy in range(0, dec.height, 4):
        vals = [sum(dpx[xx, yy]) / 3.0 for xx in range(0, dec.width, 4)]
        moy = sum(vals) / len(vals)
        var = sum((v - moy) ** 2 for v in vals) / len(vals)
        lignes.append((moy, var ** 0.5))
    moy_g = sum(m for m, _ in lignes) / len(lignes)
    ect_g = sum(e for _, e in lignes) / len(lignes)
    mini = min(m for m, _ in lignes); maxi = max(m for m, _ in lignes)
    print("   DECOR   %s : niveau moyen %.2f/255 | ecart-type INTRA-ligne moyen %.2f | min..max des lignes %.2f..%.2f"
          % (DECOR[cle], moy_g, ect_g, mini, maxi))
    print()

print("== controle NEGATIF : un aplat rendrait un ecart-type intra-ligne ~ 0 ==")
print("   (lire la ligne DECOR de chaque image ci-dessus : > 2 niveaux = il y a du dessin)")
