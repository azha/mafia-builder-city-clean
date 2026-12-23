# Temps 0 : prouver quels fichiers sont lus, leur taille, et l'identite eventuelle de deux captures.
# Controle positif : les deux captures d'une meme planche a deux resolutions doivent differer
#   en HAUTEUR (1920 vs 2400) et avoir la MEME largeur (1080).
# Controle negatif : deux planches differentes (g1_famille vs g0_district) a la meme resolution
#   doivent avoir des octets differents.
import hashlib, os
from PIL import Image

D = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'captures')
noms = sorted(f for f in os.listdir(D) if f.endswith('.png'))
info = {}
for n in noms:
    p = os.path.join(D, n)
    im = Image.open(p)
    h = hashlib.md5(open(p,'rb').read()).hexdigest()
    info[n] = (im.size, im.mode, h)
    print(f"{n:34s} taille={im.size} mode={im.mode} md5={h[:12]}")

print()
print("-- controle positif : largeur 1080 partout, hauteur 1920 ou 2400 --")
ok = all(s[0][0]==1080 and s[0][1] in (1920,2400) for s in info.values())
print("OK" if ok else "ECHEC", {n: s[0] for n, s in info.items() if s[0][0]!=1080})

print()
print("-- controle negatif : planches differentes => md5 differents --")
a = info['g1_famille_1080x1920.png'][2]; b = info['g0_district_1080x1920.png'][2]
print("g1_famille vs g0_district 1920 :", "DIFFERENT (instrument discrimine)" if a!=b else "IDENTIQUE (instrument casse)")

print()
print("-- doublons d'octets parmi TOUTES les captures --")
par_hash = {}
for n,(s,m,h) in info.items():
    par_hash.setdefault(h, []).append(n)
trouve = False
for h, l in par_hash.items():
    if len(l) > 1:
        trouve = True
        print("  IDENTIQUES :", ", ".join(sorted(l)), "md5=", h)
if not trouve:
    print("  aucun")
