# 05 — VERIFICATION HISTORIQUE du repere sur le libelle ORSEL (177 u au sud du calage).
#      ATTENTION : ORSEL est un objet JUGE (ecarts 5 et 6) ; il ne sert donc pas de repere.
#      Le controle de calage qui fait foi est celui du script 04 (tour vb 80,5..87,5 ; 449,9..457,0).
#      Ce script est conserve parce qu il montre que le DECALAGE d ancre du libelle est le meme
#      des deux cotes (-3,00 u contre -2,98 u), ce qui valide le repere independamment.
#      source : <text class="nomq" x="44.9" y="396.8" transform="rotate(0 ...)">ORSEL</text>  (pas de rotation)
#      repere retenu (script 04, extremites du pont A) :
#        reference : x = -2.35 + 3.6120*vbx ; y = 218.17 + 3.6120*vby
#        capture   : x = -14.28 + 3.6926*vbx ; y = 231.13 + 3.6926*vby
from PIL import Image
import os
D=os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
REP={'reference-1080x2102.png':(3.6120,-2.35,218.17),
     'captures/hors-chrome-2026-12-21.png':(3.6926,-14.28,231.14)}
def op(rel):
    im=Image.open(os.path.join(D,rel)).convert('RGB'); print('OUVERT %-46s %s'%(rel,im.size)); return im
def lum(c): return 0.2126*c[0]+0.7152*c[1]+0.0722*c[2]
def boite_encre(im,x0,y0,x1,y1,seuil):
    """bbox des pixels de luminance > seuil (l'encre claire du libelle) dans la fenetre"""
    px=im.load(); xs=[];ys=[]
    for y in range(y0,y1):
        for x in range(x0,x1):
            if lum(px[x,y])>seuil: xs.append(x);ys.append(y)
    if not xs: return None
    return min(xs),min(ys),max(xs),max(ys),len(xs)
for rel,(s,ox,oy) in REP.items():
    im=op(rel)
    cx=ox+44.9*s; by=oy+396.8*s
    x0,x1=int(cx-120),int(cx+120); y0,y1=int(by-40),int(by+14)
    b=boite_encre(im,x0,y0,x1,y1,110)
    print('   fenetre x=%d..%d y=%d..%d (prevision : centre x=%.1f, ligne de base y=%.1f)'%(x0,x1,y0,y1,cx,by))
    print('   encre ORSEL : bbox=(%d,%d,%d,%d)  %d px ; centre x=%.1f ; bas=%d'%(b[0],b[1],b[2],b[3],b[4],(b[0]+b[2])/2.0,b[3]))
    print('   -> ecart au repere : centre x %+0.2f px (%+0.2f unites) ; base %+0.2f px (%+0.2f unites)'
          %((b[0]+b[2])/2.0-cx, ((b[0]+b[2])/2.0-cx)/s, b[3]-by, (b[3]-by)/s))
    # (la hauteur n'est PAS mesuree ici : la fenetre rogne le haut des capitales ;
    #  la hauteur de capitale est celle du script 20)
