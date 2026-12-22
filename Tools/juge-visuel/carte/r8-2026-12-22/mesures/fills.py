# aplats : meme point ville, ref (x,y) -> jeu s*(x,y)+d  (ajustement fit.py)
from lib import *
from PIL import ImageDraw
def run(rk,ck,dx,dy,pts,s=1.0225):
    R=op(rk); C=op(ck)
    for n,x,y in pts:
        a=med(R,x,y,2); b=med(C,round(s*x+dx),round(s*y+dy),2)
        print(f'{n:22s} ref{(x,y)} {a} jeu {b} d={tuple(q-p for p,q in zip(a,b))}')
run('r','c',-12,8,[('TEMOIN fleuve',540,1100),('TEMOIN fleuve2',200,1180),('TEMOIN mer',600,235),('TEMOIN pont',322,1060),('bloc entrepots',525,862),('bloc saintbrand',125,975),('bloc marne(mien ref)',372,1300),('bloc verre',900,1345),('bloc orsel',45,1520),('bloc friches',445,1845),('bloc comptes',560,1590),('bloc colonne',100,745),('bloc hautes(nappe)',640,770),('bloc bassins(nappe)',60,420),('bloc quainord',640,540),('parc',470,1420)])
