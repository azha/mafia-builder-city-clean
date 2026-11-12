import re
s = open('maquette-ecrans-brennar-6.html', encoding='utf-8').read()
deb = [m.start() for m in re.finditer(r'<div class="cadre">', s)]
for i in (151, 173, 174, 175, 176):
    fin = deb[i+1] if i+1 < len(deb) else len(s)
    open(f'cadre-{i}.html', 'w', encoding='utf-8').write(s[deb[i]:fin])
    print(i, fin-deb[i], 'octets')
