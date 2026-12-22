# 11 — planches de detail : maquette #22 | jeu aligne | maquette presence, au meme cadrage
from commun import Vue
from PIL import Image
import os
D=os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
ref=Vue('reference-1080x2102.png'); pre=Vue('reference-presence-1080x2102.png')
ali=Image.open(os.path.join(D,'mesures','capture-alignee.png')).convert('RGB')
print('OUVERT %-46s %s'%('mesures/capture-alignee.png',ali.size))
ZONES=[('A-libelles-sud',  (40,1590,560,1700)),
       ('B-place-comptes', (280,1480,760,1800)),
       ('C-la-lisiere',    (740,1480,1080,1800)),
       ('D-pied',          (0,1930,1080,2100)),
       ('E-port',          (0,210,1080,420)),
       ('F-rose',          (900,480,1080,700)),
       ('G-threnny',       (330,1080,760,1220)),
       ('H-verre',         (760,1300,1080,1480))]
for nom,(x0,y0,x1,y1) in ZONES:
    w=x1-x0; h=y1-y0
    m=Image.new('RGB',(w,h*3+16),(90,20,20))
    m.paste(ref.im.crop((x0,y0,x1,y1)),(0,0))
    m.paste(ali.crop((x0,y0,x1,y1)),(0,h+8))
    m.paste(pre.im.crop((x0,y0,x1,y1)),(0,2*h+16))
    p=os.path.join(D,'mesures','planche-%s.png'%nom)
    m.save(p); print('  ECRIT mesures/planche-%s.png %s  (haut=maquette #22, milieu=jeu, bas=maquette presence)'%(nom,m.size))
