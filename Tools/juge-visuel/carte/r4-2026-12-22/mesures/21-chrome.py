# 21 — le CHROME, vu sur la SEULE capture sous chrome (26/09). Planche + mesures.
#      La maquette porte .barre (hauteur 60px CSS = 216 px) : ARGENT / manometre CHALEUR / JOUR+moment.
from commun import Vue, hexa, lum, contraste
from PIL import Image
import os
D=os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
ref=Vue('reference-1080x2102.png'); sc=Vue('captures/sous-chrome-2026-09-26.png')
m=Image.new('RGB',(1080,220+8+240+8+170),(90,20,20))
m.paste(ref.im.crop((0,0,1080,220)),(0,0))
m.paste(sc.im.crop((0,0,1080,240)),(0,228))
m.paste(sc.im.crop((0,2230,1080,2400)),(0,476))
p=os.path.join(D,'mesures','planche-I-chrome.png'); m.save(p)
print('  ECRIT mesures/planche-I-chrome.png %s (haut = barre de la maquette, milieu = chrome du jeu 26/09, bas = dock du jeu)'%(m.size,))
print('\n  -- hauteur du bandeau --')
def bas_bandeau(v,x=540):
    # premiere ligne, en descendant, ou toute la ligne redevient uniforme (hors bandeau)
    for y in range(120,400):
        s=[v.px[x,y] for x in range(0,1080,8)]
        if max(max(c) for c in s)-min(min(c) for c in s) < 20: return y
    return None
print('     maquette : la barre CSS fait 60px * 3,6 = 216 px ; la carte commence a y=%d (repere script 04)'%(round(ref.oy),))
print('     jeu      : la carte commence a y=%d (repere script 04) -> bandeau de %d px'%(round(sc.oy),round(sc.oy)))
print('\n  -- ARGENT : libelle et valeur --')
for n,v,box in (('maquette',ref,(40,30,460,130)),('jeu 26/09',sc,(30,10,620,160))):
    enc=[v.px[x,y] for y in range(box[1],box[3]) for x in range(box[0],box[2]) if lum(v.px[x,y])>120]
    if enc:
        md=tuple(sorted(c[k] for c in enc)[int(len(enc)*0.8)] for k in range(3))
        print('     %-10s encre dominante %s (n=%d)'%(n,hexa(md),len(enc)))
print('\n  -- fond du bandeau (mediane a 3 points) --')
for n,v,ys in (('maquette',ref,(20,100,180)),('jeu 26/09',sc,(20,100,200))):
    print('     %-10s %s'%(n,' '.join(hexa(tuple(sorted(v.px[x,y][k] for x in range(700,860))[80] for k in range(3))) for y in ys)))
