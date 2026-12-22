from lib import *
a=A(); b=B()
# disque sombre des badges : bbox des pixels max<35
for n,box in [('badge Commerce',(281,629,313,659)),('badge Reserve',(788,600,820,631)),('badge Planque',(890,656,922,687)),('mini Labo G',(468,510,489,532))]:
    t=ink(a,box,lambda p:max(p)<35); print(n,(t[2]-t[0],t[3]-t[1]),'px = %.1f px CSS'%((t[2]-t[0])/(1080/392)))
a.crop((466,508,516,556)).resize((400,384),0).save('c-badge.png')
# marche d'escalier des marques : longueurs des paliers du bord haut
px=a.load()
top=[]
for x in range(458,491):
    ys=[y for y in range(360,400) if px[x,y][1]>170 and px[x,y][0]<110]; top.append(ys[0] if ys else None)
print('hexagone bord haut y par x',top)
print('hex voisins bouton : bas bouton 374, haut hexagone',min(t for t in top if t),'(1920)')
# nuages (2400)
for n,box in [('nuage 1',(290,470,510,580)),('nuage 2',(630,480,800,570))]:
    t=ink(b,box,lambda p:p[2]>215 and p[1]>190 and p[0]>165); print(n,t,'larg %.1f%%W'%((t[2]-t[0])/10.8))
# Coin de vente en 2400 : fond local
print('toit sous Coin de vente 1920',med(a,(470,750,490,765)),'->',round(cr((227,227,227),med(a,(470,750,490,765))),2))
print('toit sous Coin de vente 2400',med(b,(470,990,490,1005)),'->',round(cr((227,227,227),med(b,(470,990,490,1005))),2))
# dock attendu sRGB
bg=(85,135,157); e=tuple(round(.152*c+.848*d) for c,d in zip(bg,(7,11,18))); print('dock attendu sRGB',e,'jeu (21,35,46)')
for n,v in [('CTA largeur',(497/1080,313/1176)),('CTA hauteur',(102/1080,118/1176)),('rond dock diam',(124/1080,138/1176)),('pas dock',(187.3/1080,204/1176)),('medaillon',(186/1080,192/1176))]:
    print(n,'jeu %.2f%% ref %.2f%% ecart %.1f%%'%(v[0]*100,v[1]*100,(v[0]/v[1]-1)*100))
