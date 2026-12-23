"""m2 — Couleurs : aplats, bords, encres, contrastes.

Toutes les fenêtres sont prises à >= 3 px de tout bord (frange d'anti-crénelage).
Aplats : MÉDIANE d'une fenêtre. Encres : cœur du glyphe (2e centile le plus clair/sombre).

Contrôle positif : le fond de corps (39,28,19) et le bord de carte inactive (61,48,36) —
                   deux valeurs qu'on SAIT recopiées du même jeton.
Contrôle négatif : encre du titre (claire) vs fond de bande (sombre) — l'instrument doit
                   les séparer de plus de 150/255, sinon il ne lit pas les glyphes.

Offset vertical utilisé (repères m1) : panneau crème REF 643 -> JEU 714 (+71) ;
cartes REF 922 -> JEU 997 (+75) ; barre basse REF 1780 -> JEU 1893 (+113).
"""
import outils as O

print("== m2 — couleurs ==")

APLATS = [
    # (libellé, box REF, box CAP2400)
    ("panneau crème (réplique)",      (600, 700, 900, 780),   (600, 771, 900, 851)),
    ("disque avatar",                 (100, 735, 120, 745),   (101, 806, 121, 816)),
    ("fond de corps (haut)",          (300, 615, 700, 635),   (300, 686, 700, 706)),
    ("fond de corps (bas)",           (300, 1700, 700, 1740), (300, 1800, 700, 1840)),
    ("bande de titre",                (700, 470, 1000, 520),  (700, 541, 1000, 591)),
    ("carte 1 (choisie) fond",        (300, 935, 600, 960),   (300, 1010, 600, 1035)),
    ("carte 2 (normale) fond",        (300, 1140, 600, 1170), (300, 1212, 600, 1242)),
    ("écusson c1 fond",               (110, 1000, 155, 1030), (110, 1074, 155, 1104)),
    ("écusson c2 fond",               (110, 1183, 155, 1213), (110, 1254, 155, 1284)),
    ("barre basse fond",              (300, 1800, 700, 1825), (300, 1905, 700, 1930)),
    ("bouton d'envoi fond",           (300, 1950, 700, 2030), (300, 2005, 700, 2085)),
]

BORDS = [
    ("bord carte 1 (choisie)",        (300, 922, 700, 925),   (300, 997, 700, 1000)),
    ("bord carte 2 (normale)",        (300, 1105, 700, 1108), (300, 1177, 700, 1180)),
    ("bord haut du badge",            (860, 979, 960, 982),   (850, 1054, 950, 1057)),
    ("bord haut du bouton d'envoi",   (300, 1938, 700, 1941), (300, 1994, 700, 1997)),
    ("filet sous la bande de titre",  (300, 604, 700, 607),   (300, 674, 700, 677)),
    ("filet haut de la barre basse",  (300, 1780, 700, 1783), (300, 1893, 700, 1896)),
]

ENCRES = [
    ("titre",                  (48, 478, 520, 522),   (48, 549, 480, 595),   False),
    ("sous-titre de l'écran",  (48, 541, 890, 568),   (48, 613, 890, 641),   False),
    ("intitulé de section",    (48, 872, 700, 897),   (48, 946, 700, 971),   False),
    ("nom de famille (c2)",    (210, 1150, 500, 1185),(210, 1222, 500, 1257),False),
    ("quartier (c2)",          (210, 1188, 500, 1218),(210, 1260, 500, 1292),False),
    ("statut rival (c2)",      (650, 1177, 1000, 1203),(650, 1246, 1000, 1272),False),
    ("libellé du badge",       (840, 990, 980, 1020), (825, 1066, 975, 1092),False),
    ("citation du lieutenant", (48, 1826, 1000, 1856),(48, 1930, 1000, 1960),False),
    ("libellé du bouton",      (85, 1965, 560, 2015), (85, 2020, 400, 2070), False),
    ("note du bouton",         (700, 1970, 1000, 2010),(700, 2025, 1000, 2065),False),
    ("texte de la réplique",   (250, 700, 900, 729),  (250, 771, 900, 800),  True),
]

print("\n-- aplats (médiane de fenêtre) --")
print("   %-32s %-16s %-16s %s" % ("partie", "RÉFÉRENCE", "JEU", "delta max/canal"))
for lab, rb, cb in APLATS:
    a = O.mediane(O.REF, rb)
    b = O.mediane(O.C128_2400, cb)
    d = max(abs(a[i] - b[i]) for i in range(3))
    print("   %-32s %-16s %-16s %d %s" % (lab, a, b, d, "" if d <= 6 else "<< ÉCART"))

print("\n-- bords (médiane sur le trait) --")
for lab, rb, cb in BORDS:
    a = O.mediane(O.REF, rb)
    b = O.mediane(O.C128_2400, cb)
    d = max(abs(a[i] - b[i]) for i in range(3))
    print("   %-32s %-16s %-16s %d %s" % (lab, a, b, d, "" if d <= 6 else "<< ÉCART"))

print("\n-- encres (cœur de glyphe) --")
for lab, rb, cb, sombre in ENCRES:
    a = O.encre(O.REF, rb, sombre)
    b = O.encre(O.C128_2400, cb, sombre)
    d = max(abs(a[i] - b[i]) for i in range(3))
    print("   %-32s %-16s %-16s %d %s" % (lab, a, b, d, "" if d <= 6 else "<< ÉCART"))

print("\n-- contrastes mesurés SUR LA CAPTURE (doctrine : >=4,5:1 petit, >=3:1 grand) --")
PAIRES = [
    ("titre / bande",            (48, 549, 480, 595),   (700, 541, 1000, 591),  False, 3.0),
    ("sous-titre / bande",       (48, 613, 890, 641),   (700, 541, 1000, 591),  False, 4.5),
    ("intitulé section / corps", (48, 946, 700, 971),   (300, 1800, 700, 1840), False, 4.5),
    ("nom famille / carte",      (210, 1222, 500, 1257),(300, 1212, 600, 1242), False, 3.0),
    ("quartier / carte",         (210, 1260, 500, 1292),(300, 1212, 600, 1242), False, 4.5),
    ("statut rival / carte",     (650, 1246, 1000, 1272),(300, 1212, 600, 1242),False, 4.5),
    ("badge / carte choisie",    (825, 1066, 975, 1092),(300, 1010, 600, 1035), False, 4.5),
    ("citation / barre basse",   (48, 1930, 1000, 1960),(300, 1905, 700, 1930), False, 4.5),
    ("libellé bouton / bouton",  (85, 2020, 400, 2070), (300, 2005, 700, 2085), False, 3.0),
    ("note bouton / bouton",     (700, 2025, 1000, 2065),(300, 2005, 700, 2085),False, 4.5),
    ("réplique / crème",         (250, 771, 900, 800),  (600, 771, 900, 851),   True,  4.5),
]
for lab, be, bf, sombre, seuil in PAIRES:
    e = O.encre(O.C128_2400, be, sombre)
    f = O.mediane(O.C128_2400, bf)
    r = O.contraste(e, f)
    print("   %-28s encre %-16s fond %-16s = %5.2f:1  seuil %.1f  %s"
          % (lab, e, f, r, seuil, "OK" if r >= seuil else "SOUS LE SEUIL"))

print("\n-- contrôles --")
corps = O.mediane(O.C128_2400, (300, 686, 700, 706))
bord = O.mediane(O.C128_2400, (300, 1177, 700, 1180))
O.verdict("fond de corps (jeton recopié)", (39, 28, 19), corps, 6)
O.verdict("bord de carte normale (jeton)", (61, 48, 36), bord, 6)
t = O.encre(O.C128_2400, (48, 549, 480, 595))
b = O.mediane(O.C128_2400, (700, 541, 1000, 591))
print("   contrôle NÉGATIF encre/fond du titre : %s vs %s, écart %d/255 -> %s"
      % (t, b, max(abs(t[i] - b[i]) for i in range(3)),
         "DISCRIMINE" if max(abs(t[i] - b[i]) for i in range(3)) > 150 else "INSTRUMENT MUET"))
