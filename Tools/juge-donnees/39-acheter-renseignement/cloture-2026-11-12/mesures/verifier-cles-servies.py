# -*- coding: utf-8 -*-
"""Chaque chaîne que la FONCTION « acheter du renseignement » affiche → sa clé DÉRIVÉE (même règle
que Libelle.Slug, recopiée de Assets/Scripts/I18n/Libelle.cs:165-176) → servie ou non par le bundle
RÉEL de la pile. Contrôle POSITIF et NÉGATIF en bas (rc≠0 si le dérivateur ne voit plus rien)."""
import json, sys, unicodedata

def slug(s):
    out = []
    for c in unicodedata.normalize('NFD', s):
        if unicodedata.category(c) == 'Mn':      # NonSpacingMark
            continue
        if c.isalnum():
            out.append(c.lower())
        elif out and out[-1] != '_':
            out.append('_')
    return ''.join(out).strip('_')

msg = {L: json.load(open(f'bundle-{L}.json'))['payload']['data']['messages'] for L in ('fr', 'en')}

# (site fichier:ligne au commit b2e06399, domaine, rôle, littéral OU clé explicite)
SITES = [
    ('ForensicScreenController.cs:330', 'forensic', 'bloc', 'Acheter du renseignement'),
    ('ForensicScreenController.cs:216', 'forensic', 'bloc', 'vous n’avez pas de quoi le payer'),
    ('ForensicScreenController.cs:222', 'forensic', 'bloc', 'personne n’a rien à dire sur lui'),
    ('ForensicScreenController.cs:229', 'forensic', 'bloc', "on n'a pas eu de réponse. Ce n'est pas « tout va bien » : c'est « on ne sait pas »."),
    ('ForensicScreenController.cs:371+381', 'forensic', 'bloc', 'le renseignement coûte {montant} par acteur'),
    ('ForensicScreenController.cs:383', 'forensic', 'bloc', 'ce que vous venez d’apprendre ne sera pas redit : notez-le'),
    ('ForensicScreenController.cs:525', 'forensic', 'bloc', 'renseignement'),
    ('ForensicScreenController.cs:365', 'forensic', 'bloc', 'le renseignement s’achète {acteur par acteur} — éteint tant que {le prix n’est pas servi} : on n’achète pas sans savoir combien'),
    ('ForensicScreenController.cs:378', 'forensic', 'bloc', 'sur un acteur, pas sur une piste — on n’achète pas un dossier'),
    # MotDeLaBande (1420-1423) : clé = la VALEUR servie (ParValeur), rôle « renseignement »
    ('ForensicScreenController.cs:1420', 'forensic', 'renseignement', 'silent'),
    ('ForensicScreenController.cs:1421', 'forensic', 'renseignement', 'watching'),
    ('ForensicScreenController.cs:1422', 'forensic', 'renseignement', 'investigating'),
    ('ForensicScreenController.cs:1423', 'forensic', 'renseignement', 'revealing'),
]

print('site\tcle_derivee\tfr\ten')
manquantes = []
for site, dom, role, lit in SITES:
    cle = f'{dom}.{role}.{slug(lit)}'
    fr = 'SERVIE' if cle in msg['fr'] else 'ABSENTE'
    en = 'SERVIE' if cle in msg['en'] else 'ABSENTE'
    print(f'{site}\t{cle}\t{fr}\t{en}')
    if fr == 'ABSENTE' or en == 'ABSENTE':
        manquantes.append(cle)

print()
print(f'clés examinées = {len(SITES)}  ·  non servies (fr ou en) = {len(manquantes)}')
for c in manquantes:
    print('  ABSENTE:', c)

# ── contrôle POSITIF : une clé dont on SAIT qu'elle est servie doit l'être par ce dérivateur ───────
temoin_lit, temoin_cle = 'Acheter du renseignement', 'forensic.bloc.acheter_du_renseignement'
assert f'forensic.bloc.{slug(temoin_lit)}' == temoin_cle, 'dérivateur cassé (slug)'
if temoin_cle not in msg['fr']:
    print('CONTROLE POSITIF ROUGE : le témoin', temoin_cle, "n'est pas servi — le bundle ou le dérivateur est faux")
    sys.exit(2)
print('contrôle positif VERT :', temoin_cle, '=', repr(msg['fr'][temoin_cle]))
# ── contrôle NÉGATIF : une clé fabriquée ne doit JAMAIS être trouvée ──────────────────────────────
if 'forensic.bloc.' + slug('un littéral qui n\'existe pas') in msg['fr']:
    print('CONTROLE NEGATIF ROUGE'); sys.exit(3)
print('contrôle négatif VERT : un littéral fabriqué n\'est pas servi')
