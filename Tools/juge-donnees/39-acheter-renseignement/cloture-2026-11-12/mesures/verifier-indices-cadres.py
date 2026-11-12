import re, sys
p = 'maquette-ecrans-brennar-6.html'
s = open(p, encoding='utf-8').read()
# Un cadre = <div class="cadre">…, son étiquette = le <div class="etiquette"> qui le suit immédiatement.
cadres = [m.start() for m in re.finditer(r'<div class="cadre">', s)]
etq = re.findall(r'<div class="etiquette">(.*?)</div>', s, re.S)
print('nb cadres =', len(cadres), '  nb etiquettes =', len(etq))
nu = lambda t: re.sub(r'<[^>]+>', '', t).strip()
for i, e in enumerate(etq):           # INDEX 0-BASED : etq[i] est le cadre i
    t = nu(e)
    if '㊴' in t:
        print(f'{i}\t{t}')
