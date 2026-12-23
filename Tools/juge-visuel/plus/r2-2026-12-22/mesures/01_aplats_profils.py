from commun import *
r,a,b=load(R),load(A),load(B)
print('-- controle positif (chrome) / negatif (carte)')
print('brun sous-bureau ref',med(r,(20,700,28,760)),'cap1920',med(a,(10,1000,20,1040)),'cap2400',med(b,(10,1000,20,1040)))
print('neg: centre carte ref',med(r,(700,1290,800,1310)),'cap bouton',med(a,(60,490,100,520)))
for n,im,x,y0,y1 in (('ref',r,20,255,460),('cap',a,10,225,480)):
    print('profil',n,'x=',x,[(y,im.getpixel((x,y))) for y in range(y0,y1,6)])
print('bord haut bureau ref(6css)',med(r,(10,266,40,280)),'cap juste au-dessus',med(a,(10,395,40,403)),'juste dessous',med(a,(10,407,40,412)))
print('lumiere lampe: ref x=950 y=300',med(r,(1000,300,1040,320)),' gauche',med(r,(40,300,80,320)),'| cap droite',med(a,(1040,407,1070,420)),'gauche',med(a,(10,407,30,420)))
print('-- cuir: centre vs bords')
print('ref haut centre',med(r,(600,495,800,520)),'ref bas bord',med(r,(60,1700,66,1730)))
for y in (500,940,1150,1400,1650): print(' cap y',y,med(a,(4,y,28,y+10)),med(a,(1052,y,1076,y+10)))
