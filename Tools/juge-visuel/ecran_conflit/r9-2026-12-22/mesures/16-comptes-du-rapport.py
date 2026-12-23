#!/usr/bin/env python3
# 16 - Auto-audit : les comptes annonces en tete de rapport sont-ils ceux de la table ?
#      (compte par script, jamais a l'oeil - regle du socle)
import os
import re

ICI = os.path.dirname(os.path.abspath(__file__))
D = os.path.dirname(ICI) + "/"
txt = open(D + "rapport.md", encoding="utf-8").read()
print("rapport.md :", len(txt), "octets,", txt.count("\n") + 1, "lignes")

lignes = [l for l in txt.split("\n") if l.startswith("| **A") or l.startswith("| **C")
          or l.startswith("| **S") or l.startswith("| **R")]
print("\nlignes de la table des ecarts :", len(lignes))
cl = {}
for l in lignes:
    champs = [c.strip() for c in l.split("|")]
    ident, classe = champs[1].replace("**", ""), champs[2].replace("**", "")
    cl.setdefault(classe, []).append(ident)
for k in sorted(cl):
    print(f"  {k:10s} : {len(cl[k]):2d}  {cl[k]}")

ab = len(cl.get("A/B", []))
c = len(cl.get("C", []))
a = len(cl.get("ASSUMÉ", []))
b = len(cl.get("ARBITRAGE", []))
print(f"\nCOMPTES MESURES : A/B={ab}  C={c}  ASSUME={a}  ARBITRAGE={b}")

tete = txt.split("**Comptes**")[1].split("\n\n")[0]
ann = {k: int(re.search(r"(\d+)[^·|]{0,12}\*\*" + re.escape(k) + r"\*\*", tete).group(1))
       for k in ["A/B", "C", "ASSUMÉ", "ARBITRAGE"]}
print("COMPTES ANNONCES :", ann)
ok = (ann["A/B"], ann["C"], ann["ASSUMÉ"], ann["ARBITRAGE"]) == (ab, c, a, b)
print("ACCORD tete/table :", "OUI" if ok else "NON")

# controle positif : nombre de lignes de la table du controle positif
cp = [l for l in txt.split("\n") if re.match(r"^\| \d+ \|", l)]
m2 = re.search(r"Grandeurs trouvées ÉGALES et chiffrées : \*\*(\d+)\*\*", txt)
print(f"\nlignes numerotees du controle positif : {len(cp)}  | annonce : {m2.group(1) if m2 else '?'}"
      f"  -> {'ACCORD' if m2 and int(m2.group(1)) == len(cp) else 'DESACCORD'}")

print("\n=== fichiers ecrits dans le dossier de sortie ===")
for racine, _, fics in os.walk(D):
    for f in sorted(fics):
        p = os.path.join(racine, f)
        print(f"  {os.path.getsize(p):8d}  {p.replace(D, '')}")
print("(aucune image : les crops de lecture sont restes dans le repertoire temporaire de session)")
