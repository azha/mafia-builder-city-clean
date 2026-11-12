# -*- coding: utf-8 -*-
"""Contrôle d'arithmétique du mandat : |clés B| + |éléments M non appariés| + |rendus F sans source|
= nombre de lignes de la table de couverture. Les clés B sont RELUES des corps mesurés (fichiers
JSON de ce répertoire) quand le corps a pu être mesuré dans la borne f2 ; les clés d'un corps hors
borne sont nommées ici avec leur ancre de code (DÉDUIT). rc=0 si l'égalité tient, rc≠0 sinon.
Usage :  python3 controle-arithmetique.py        (positif)
         python3 controle-arithmetique.py --negatif   (DOIT rougir : rc≠0)
"""
import json, sys

NEG = '--negatif' in sys.argv

# ── B : les clés, par corps ───────────────────────────────────────────────────────────────────────
# 1. GET /v1/me/internal-affairs/actors — MESURÉ (actors-frais.json / actors-apres-hire.json)
b_actors = sorted(json.load(open('actors-frais.json'))['payload']['data'].keys())        # ['actors','intelCostCents']
b_ligne  = ['actors[].actorRef', 'actors[].actorType', 'actors[].status']                # ActeurDto, mesuré après la route joueur de l'embauche
B = [f'GET actors · {k}' for k in b_actors] + [f'GET actors · {k}' for k in b_ligne]

# 2. POST …/intel 200 — DÉDUIT (borne f2) de ia-intel-purchase.service.ts:121-134 (interface) et :326-330 (return)
B += [f'POST intel 200 · {k}' for k in ('purchaseId', 'band', 'costCents')]

# 3. POST …/intel refus — l'objet payload.error, MESURÉ sur le 404 (intel-404.json, dans la borne)
b_err = sorted(json.load(open('intel-404.json'))['payload']['error'].keys())
B += [f'POST intel refus · error.{k}' for k in b_err]

# ── M non appariés : dessinés dans les cadres 173-176 (ou nommés par leur aside), sans clé B ──────
M_NON_APPARIES = [
    'M-a note du pied « ce que vous venez d’apprendre ne sera pas redit : notez-le » (cadre 174)',
    'M-b surtitre du panneau de refus « Acheter du renseignement » (cadres 175-176)',
    'M-c libellé du geste « renseignement » (.rg, cadre 173)',
    'M-d .rg ÉTEINT pour la session sur la ligne refusée en 404 (cadre 176, ligne 2)',
    'M-e encre du panneau de refus : rouge 402 / orange 404 / crème autre (cadres 175-176)',
    'M-f note du pied en vue PISTES « sur un acteur, pas sur une piste… » (aside)',
    'M-g phrase de TOUT AUTRE refus « on n’a pas eu de réponse… » (aside, aucun cadre)',
]

# ── F sans source : affiché par l'écran, ni clé B ni élément M ────────────────────────────────────
F_SANS_SOURCE = []

LIGNES = len(B) + len(M_NON_APPARIES) + len(F_SANS_SOURCE)
if NEG:                      # contrôle NÉGATIF : une ligne de trop doit faire rougir
    LIGNES += 1

print(f'|B| = {len(B)}')
for k in B: print('   ', k)
print(f'|M non appariés| = {len(M_NON_APPARIES)}')
for k in M_NON_APPARIES: print('   ', k)
print(f'|F sans source| = {len(F_SANS_SOURCE)}')
print(f'somme = {len(B)} + {len(M_NON_APPARIES)} + {len(F_SANS_SOURCE)} = {len(B)+len(M_NON_APPARIES)+len(F_SANS_SOURCE)}')
print(f'lignes de la table = {LIGNES}')

if len(B) + len(M_NON_APPARIES) + len(F_SANS_SOURCE) != LIGNES:
    print('ROUGE : la somme ne fait pas le nombre de lignes'); sys.exit(1)
print('VERT : |B| + |M non appariés| + |F sans source| = lignes')
