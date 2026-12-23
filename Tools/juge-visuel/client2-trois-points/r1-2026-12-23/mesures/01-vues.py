# Produit des vues reduites lisibles (largeur 540) pour l'oeil, + bandes zoomees.
import os
from PIL import Image
D = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'captures')
OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), 'vues')
os.makedirs(OUT, exist_ok=True)
for n in sorted(os.listdir(D)):
    if not n.endswith('.png'): continue
    im = Image.open(os.path.join(D, n))
    print(f"{n} ouverte en {im.size}")
    w = 540
    h = round(im.size[1]*w/im.size[0])
    im.resize((w,h), Image.LANCZOS).save(os.path.join(OUT, 'v_'+n))
    print(f"   -> vues/v_{n} {w}x{h}")
