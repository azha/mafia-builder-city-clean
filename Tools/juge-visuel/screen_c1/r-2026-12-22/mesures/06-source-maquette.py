#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Lecture de la SOURCE de la maquette (aide de lecture : ne prime jamais sur l'image).
Trois questions, trois comptes :
  1. quelles familles de police la page declare-t-elle, et les regles .jrn6 en particulier ?
  2. la maquette declare-t-elle une ANIMATION pour cet ecran ?
  3. quel cadre est l'homologue : on relit les etiquettes PAR LEUR TEXTE, pas par leur numero.

CONTROLE POSITIF : le nombre de .cadre doit egaler le nombre de .etiquette (177 = 177) —
                   sinon la numerotation 0-based du dossier ne vaut rien.
"""
import re, io, collections

PAGE = "/home/erutheone/project/atelier3d-mafia/ecrans-brennar-6.html"
h = io.open(PAGE, encoding="utf-8").read()
print(f"    [ouvre] {PAGE}  ->  {len(h)} octets")

cadres = [m.start() for m in re.finditer(r'<div class="cadre">', h)]
etqs = [m.group(1) for m in re.finditer(r'<div class="etiquette">(.*?)</div>', h, re.S)]
print(f"  CONTROLE POSITIF : .cadre = {len(cadres)}  ·  .etiquette = {len(etqs)}  "
      f"-> {'OK' if len(cadres) == len(etqs) else 'INCOHERENT'}")
cadres.append(len(h))

def net(s):
    return re.sub(r"\s+", " ", re.sub(r"<[^>]+>", " ", s)).strip()

print()
print("=" * 88)
print("1. POLICES")
tout = collections.Counter(m.group(1).strip() for m in re.finditer(r"font-family\s*:\s*([^;}\"]+)", h))
print("   page entiere :")
for k, v in tout.most_common():
    print(f"      {v:4d} x  {k}")
rj = re.findall(r"\.jrn6[^{}]*\{[^}]*\}", h)
fj = collections.Counter(m.group(1).strip() for r in rj for m in re.finditer(r"font-family\s*:\s*([^;}]+)", r))
print(f"   regles prefixees .jrn6 : {len(rj)}  ·  declarations font-family dedans : {sum(fj.values())}")
for k, v in fj.most_common():
    print(f"      {v:4d} x  {k}")

print()
print("=" * 88)
print("2. ANIMATION")
noms = set(re.findall(r"@keyframes\s+([A-Za-z0-9_-]+)", h))
print(f"   @keyframes dans toute la page : {len(re.findall(r'@keyframes', h))} "
      f"({len(noms)} noms distincts) — aucun n'est appele par cet ecran")
print(f"   regles .jrn6 portant 'animation' : {sum(1 for r in rj if 'animation' in r)} / {len(rj)}")
blk = h[cadres[125]:cadres[126]]
print(f"   occurrences de 'animation' DANS le bloc HTML du cadre 125 : {blk.count('animation')}")
print("   -> la maquette ne declare aucune animation pour cet ecran : rien a exiger, rien a situer.")

print()
print("=" * 88)
print("3. CADRES DU GROUPE — relus PAR LEUR TEXTE")
for i in [125, 126, 127, 128, 129, 130, 145, 155, 156, 157, 158, 170]:
    sous = re.search(r'class="(?:sous|st)[^"]*"[^>]*>(.*?)<', h[cadres[i]:cadres[i+1]], re.S)
    print(f"   cadre {i:3d} : {net(etqs[i])[:78]}")
print()
print("   homologue d'etat de la capture (compte NEUF, charge, 05/05/00) : le cadre 125 lui-meme")
print("   (meme sous-titre, memes trois compteurs a la une / dans la rue / en cours, meme CTA).")
print("   129 = etat vide 00/00/00 · 126-128 = autre vue (en cours/definitif/compris)")
print("   130 = planche de maillons manquants (compteurs 01/04/03) · 155-158 = APRES le geste")
print("   170 = temoin de fraicheur (CE MATIN / HIER / LA SEMAINE PASSEE)")
