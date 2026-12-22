#!/usr/bin/env python3
# m02 — profil vertical : mediane de la ligne sur x in [bande], decoupee en runs de couleur stable.
# Donne les frontieres horizontales (decor / tete / corps / cartes / bande basse) et la couleur de chaque aplat.
# Controle positif : la largeur imprimee doit valoir 1080 px pour toutes les images.
# Controle negatif : le run du haut (decor) et celui de la bande basse ne doivent PAS avoir la meme couleur.
from PIL import Image
import sys

BASE = "/home/erutheone/project/mafia-unity-client2-pixel/Tools/juge-visuel"
CIBLES = {
    "REF-79":      f"{BASE}/ecran_demolition/reference-1080x2102.png",
    "REF-SITES":   f"{BASE}/ecran_demolition/reference-sites-1080x2102.png",
    "CAP-2400":    f"{BASE}/passe-complete-2026-12-22/015-ecran-demolition-1080x2400.png",
    "CAP-1920":    f"{BASE}/passe-complete-2026-12-22/015-ecran-demolition-1080x1920.png",
    "E06-2400":    f"{BASE}/passe-complete-2026-12-22/139-e06-dmolition-nominal-1080x2400.png",
    "E06-1920":    f"{BASE}/passe-complete-2026-12-22/139-e06-dmolition-nominal-1080x1920.png",
    "E06-BAS-1920":f"{BASE}/passe-complete-2026-12-22/140-e06-dmolition-bas-1080x1920.png",
    "PLANCHE-030": f"{BASE}/passe-complete-2026-12-22/030-raser-un-site-1080x2400.png",
}
X0, X1 = 60, 90      # colonne etroite : dans la carte, a gauche du texte

def med(vals):
    vals = sorted(vals)
    return vals[len(vals) // 2]

def profil(path, nom, x0=X0, x1=X1, tol=5):
    im = Image.open(path).convert("RGB")
    w, h = im.size
    px = im.load()
    print(f"\n=== {nom} : {path.split('/')[-1]}  {w}x{h} px  (colonne x={x0}..{x1}) ===")
    lignes = []
    for y in range(h):
        r = med([px[x, y][0] for x in range(x0, x1)])
        g = med([px[x, y][1] for x in range(x0, x1)])
        b = med([px[x, y][2] for x in range(x0, x1)])
        lignes.append((r, g, b))
    runs = []
    deb = 0
    for y in range(1, h + 1):
        if y == h or max(abs(lignes[y][k] - lignes[deb][k]) for k in range(3)) > tol:
            if y - deb >= 4:
                runs.append((deb, y - 1, lignes[(deb + y - 1) // 2]))
            deb = y
    for a, b_, c in runs:
        print(f"   y {a:5d}..{b_:5d}  ({b_-a+1:4d} px, {100*(b_-a+1)/w:6.2f} % de la largeur)  rgb{c}")

if __name__ == "__main__":
    noms = sys.argv[1:] or list(CIBLES)
    for n in noms:
        profil(CIBLES[n], n)
