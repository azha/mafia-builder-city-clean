#!/usr/bin/env python3
# HUD (encre) ; hauteur de la fenêtre du panneau central 2400 vs 1920 et dernière encre visible
exec(open(__file__.replace('hud_et_coupe','mesures')).read().split('for v,(r,j,k)')[0])
r,j,k=pairs['Vide']
for n,a,b in (('montant',(40,66,330,130),(40,64,330,110)),('libellé ARGENT',(40,35,330,68),(40,20,330,52)),('heure (droite)',(720,70,1040,125),(760,55,1040,105))):
    print('HUD',n,'ref',encre(r,a,60),'jeu',encre(j,b,60))
for v,(r,j,k) in pairs.items():
    for t,im,top in (('2400',j,951),('1920',k,849)):
        # bas du panneau = dernière rangée portant son trait latéral
        x=next(x for x in range(30,70) if sum(im.getpixel((x,top+100)))>100)
        y=top+100
        while y<im.height-1 and sum(im.getpixel((x,y+1)))>60: y+=1
        print(v,t,'panneau central : haut',top,'trait latéral x',x,'jusqu à y',y,'hauteur',y-top)
