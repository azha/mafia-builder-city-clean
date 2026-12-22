# 24 — MARQUES DE PRESENCE DU JOUEUR : nom en or + sous-libelle « N BATIMENTS »
#      (maquette ULTERIEURE du 26/09, ruling user 24/09 : « presence et nombre, sans icone »)
#      Comptage de pixels de la famille OR dans deux bandes tournees suivant chaque libelle :
#        bande NOM         : d in [-6 ; +2] unites autour de la ligne de base
#        bande SOUS-LIBELLE: d in [+3 ; +10]
#      famille or : lum>110, R-B>55, 0.58*R <= G <= 0.92*R  (ecarte le creme #b9ad92 : R-B=39)
from commun import Vue, hexa, lum
import geom, math, re
Q=geom.quartiers()
s=geom.source(); seg=s[geom.CADRE22[0]:geom.CADRE22[0]+geom.CADRE22[1]]
ROT={}
for m in re.finditer(r'<text class="nomq" x="([\d.]+)" y="([\d.]+)" transform="rotate\((-?[\d.]+)',seg):
    ROT[(float(m.group(1)),float(m.group(2)))]=float(m.group(3))
def oro(c): return lum(c)>110 and c[0]-c[2]>55 and 0.58*c[0]<=c[1]<=0.92*c[0]
V=[('maq #22','reference-1080x2102.png'),('presence','reference-presence-1080x2102.png'),('jeu 21/12','captures/hors-chrome-2026-12-21.png')]
VV=[(n,Vue(f)) for n,f in V]
def compte(v,q,a,d0,d1):
    ca,sa=math.cos(a),math.sin(a); demi=2.6*len(q['nom'])/2.0
    n=0;tot=0;t=-demi
    while t<=demi:
        d=d0
        while d<=d1:
            x=q['ax']+t*ca-d*sa; y=q['ay']+t*sa+d*ca
            if v.dans(x,y):
                tot+=1
                if oro(v.pix(x,y)): n+=1
            d+=0.25
        t+=0.25
    return n,tot
print('\n                      bande du NOM (d -6..+2)        bande SOUS-LIBELLE (d +3..+10)')
print('%-18s %8s %8s %8s | %8s %8s %8s'%('quartier','maq #22','presence','jeu','maq #22','presence','jeu'))
for q in Q:
    a=math.radians(ROT[(q['ax'],q['ay'])])
    n1=[compte(v,q,a,-6,2) for _,v in VV]
    n2=[compte(v,q,a,3,10) for _,v in VV]
    print('%-18s %8d %8d %8d | %8d %8d %8d'%(q['nom'],n1[0][0],n1[1][0],n1[2][0],n2[0][0],n2[1][0],n2[2][0]))
print('   (denominateur commun : %d points par bande du nom pour LE TREILLIS)'%compte(VV[0][1],Q[9],0.0,-6,2)[1])
print('\n   CONTROLE POSITIF : la famille or doit compter la lueur de « VOUS ETES ICI » de #22 sur LA LISIERE,')
print('   et le creme des noms (#b9ad92, R-B=39) ne doit PAS y entrer :')
print('   oro(#f2c96b)=%s  oro(#d9ab4e)=%s  oro(#b9ad92)=%s  oro(#e0d6bd)=%s'
      %(oro((0xf2,0xc9,0x6b)),oro((0xd9,0xab,0x4e)),oro((0xb9,0xad,0x92)),oro((0xe0,0xd6,0xbd))))
