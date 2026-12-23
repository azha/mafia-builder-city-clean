"""m5 — La planche nommée par le dossier : 122-le-conflit-1080x2400.png.

`dossier.md` et `mandat.md` nomment `planche_le_conflit_1080x2400.png` comme LA capture en
jeu attendue de ㉙. L'INDEX de la passe la rattache à
Shell.Tests.PlancheChantierCCapturePlayModeTests.Capture_PlancheChantierC_1080x2400 (PASSED).

On ne juge pas « ça a l'air vide » : on COMPTE. Zone de corps = sous le décor, au-dessus de
la barre d'onglets du shell (y 500..2150), là où la capture 128 pose titre, réplique,
quatre cartes et barre d'action.

Contrôle positif : la même zone sur 128-…-1080x2400 — l'instrument DOIT y trouver de l'encre.
Contrôle négatif : implicite, c'est le même compteur sur les deux images.
"""
import outils as O

print("== m5 — la planche 122 (capture nommée par le dossier) ==")

ZONE = (0, 500, 1080, 2150)


def compte(chemin, seuil=70):
    im, px = O.ouvrir(chemin)
    x0, y0, x1, y1 = ZONE
    n = tot = 0
    pire = (0, None)
    for y in range(y0, y1):
        for x in range(x0, x1, 2):
            tot += 1
            c = px[x, y]
            L = O.lum(c)
            if L > seuil:
                n += 1
            if L > pire[0]:
                pire = (L, (x, y, c))
    return n, tot, pire


print("\n-- encre dans la zone de corps y %d..%d (lum > 70) --" % (ZONE[1], ZONE[3]))
for lab, p in (("122 (planche nommée)", O.C122_2400), ("128 (témoin plein)", O.C128_2400)):
    n, tot, pire = compte(p)
    print("   %-24s %7d / %7d px échantillonnés = %6.3f %%   pixel le plus clair : %s"
          % (lab, n, tot, 100.0 * n / tot, pire))

print("\n-- ossature de 122 : frontières horizontales (médiane de rangée) --")
im, px = O.ouvrir(O.C122_2400)
prev = None
for y in range(480, 2250):
    s = sorted(px[x, y] for x in range(20, 1060, 8))
    m = s[len(s) // 2]
    if prev is None or max(abs(m[i] - prev[i]) for i in range(3)) > 3:
        print("      y=%d  %s" % (y, m))
        prev = m

print("\n-- les parties attendues, une par une (présence d'encre dans leur boîte 128) --")
PARTIES = [
    ("titre de l'écran",        (40, 536, 1040, 601)),
    ("sous-titre",              (40, 605, 1040, 650)),
    ("panneau crème (réplique)",(40, 705, 1040, 920)),
    ("intitulé de section",     (40, 940, 1040, 980)),
    ("carte 1 (choisie)",       (40, 990, 1040, 1165)),
    ("carte 2",                 (40, 1170, 1040, 1345)),
    ("carte 3",                 (40, 1350, 1040, 1525)),
    ("carte 4",                 (40, 1530, 1040, 1705)),
    ("citation du lieutenant",  (40, 1905, 1040, 1985)),
    ("bouton d'envoi",          (40, 1990, 1040, 2100)),
]
for lab, box in PARTIES:
    out = []
    for nom, p in (("122", O.C122_2400), ("128", O.C128_2400)):
        im, px = O.ouvrir(p)
        x0, y0, x1, y1 = box
        n = sum(1 for y in range(y0, y1) for x in range(x0, x1, 2) if O.lum(px[x, y]) > 70)
        out.append((nom, n))
    print("   %-26s 122 : %6d px clairs   128 : %6d px clairs   -> %s"
          % (lab, out[0][1], out[1][1], "ABSENT EN JEU" if out[0][1] == 0 else "présent"))

print("\n-- contrôle positif --")
n122, _, _ = compte(O.C122_2400)
n128, _, _ = compte(O.C128_2400)
print("   l'instrument trouve %d px clairs sur 128 -> %s"
      % (n128, "DISCRIMINE" if n128 > 10000 else "INSTRUMENT MUET"))
print("   et %d px clairs sur 122." % n122)
