from lib import *
exec(open('labels.py').read().split("L=[")[0])
for n,b1,b2,g in (('verre',(575,570,930,735),(575,615,930,780),False),('comptes',(0,1190,340,1345),(0,1235,340,1385),False),('basse',(0,655,270,712),(0,690,270,760),False),('lisiere',(505,1105,960,1225),(505,1160,960,1270),True)):
    print(n,'REF',m('rv',b1,g)); print(n,'JEU',m('v',b2,g))
