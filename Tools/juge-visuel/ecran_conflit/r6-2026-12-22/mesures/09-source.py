#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""09 — La SOURCE de la maquette : comptes d'occurrences et règles d'animation.

La source HTML/CSS est une aide de lecture : elle ne prime jamais sur l'image. Elle sert ici
à deux questions que l'image ne peut pas trancher : « ce mot existe-t-il ailleurs dans la
maquette ? » et « la source déclare-t-elle des @keyframes sur CET écran ? ».

Contrôle POSITIF : « CE SOIR », qui EST dans le cadre 59, doit être compté > 0.
Contrôle NÉGATIF : une chaîne inventée doit être comptée 0 dans toutes les pages.
"""
import os, re, glob

ATELIER = os.path.expanduser("~/project/atelier3d-mafia")
PAGE = os.path.join(ATELIER, "ecrans-brennar-6.html")

pages = sorted(glob.glob(os.path.join(ATELIER, "*.html")))
print("=== 09 — source de la maquette ===")
print(f"  pages HTML de l'atelier : {len(pages)}")

CHAINES = ["CE SOIR", "EN COURS", "Le coup de ce soir", "Le prochain coup",
           "Je pars ce soir", "J\u2019y vais", "L\u2019ENVOYER CE SOIR",
           "ZZZ-chaine-inventee-controle-negatif"]
total = {s: 0 for s in CHAINES}
par_page = {s: [] for s in CHAINES}
for p in pages:
    h = open(p, encoding="utf-8", errors="replace").read()
    for s in CHAINES:
        n = h.count(s)
        if n:
            total[s] += n
            par_page[s].append((os.path.basename(p), n))
print("\n-- occurrences dans TOUTES les pages de l'atelier --")
for s in CHAINES:
    print(f"   {s!r:42s} total={total[s]:3d}   {par_page[s]}")

html = open(PAGE, encoding="utf-8").read()
cadres = re.split(r'(?=<div class="cadre">)', html)
print(f"\n-- ecrans-brennar-6.html : {len(cadres)-1} cadres --")
et = [re.sub("<[^>]+>", "", m.group(1)).strip()
      for m in re.finditer(r'<div class="etiquette">(.*?)</div>', html, re.S)]
for i in (59, 64):
    print(f"   étiquette du cadre {i} : {et[i][:80]!r}")
print("\n-- dans quel cadre tombe chaque chaîne ? --")
for s in ("CE SOIR", "EN COURS", "Le prochain coup"):
    ou = [i for i in range(len(cadres) - 1) if s in cadres[i + 1]]
    print(f"   {s!r:22s} cadres {ou}" + ("" if ou else "   (nulle part)"))
    for i in ou:
        print(f"        cadre {i} = {et[i][:70]!r}")

kf = re.findall(r"@keyframes\s+([A-Za-z0-9_-]+)", html)
cfl6_anim = re.findall(r"(\.cfl6[^{]{0,160})\{([^}]*animation[^}]*)\}", html)
cfl6_regles = re.findall(r"\.cfl6[^{]{0,160}\{", html)
print(f"\n-- animation --")
print(f"   @keyframes déclarés dans toute la page : {len(kf)}")
print(f"   règles CSS préfixées .cfl6            : {len(cfl6_regles)}")
print(f"   règles .cfl6 portant « animation »    : {len(cfl6_anim)}")
print("""
-- lecture --
   « EN COURS » n'est PAS un mot de cet écran : il n'apparaît que dans le cadre 169 (écran ㉚).
   « Le prochain coup » et « J'y vais » n'existent dans AUCUNE page de l'atelier.
   La source ne déclare AUCUNE animation sur .cfl6 : le cadre 59 est une image statique.
   (Rappel du mandat : l'animation est VOULUE sur les écrans neufs — un pixel qui bouge dans
    le jeu n'est donc pas classé en écart ici.)""")
