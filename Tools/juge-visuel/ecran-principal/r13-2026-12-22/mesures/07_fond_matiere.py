from commun import *
r,a,b=ouvre('ref'),ouvre('a'),ouvre('b')
def std(i,box): s=ImageStat.Stat(i.crop(box).convert('L')); return 'moy %.1f ecart-type %.2f'%(s.mean[0],s.stddev[0])
print('volume gris central (100x100):',std(a,(600,340,700,440)),med(a,600,340,700,440))
print('volume gris gauche:',std(a,(160,340,280,420)),med(a,160,340,280,420))
print('temoin facade texturee jeu (100x100):',std(a,(830,960,930,1060)))
print('temoin facade texturee ref:',std(r,(400,650,500,750)))
# bandes 2400
print('bande opaque 2400 y[143,230] x[0,440]:',std(a,(0,146,440,228)),med(a,0,146,440,228),'=> hauteur 87 px = %.1f%% de la largeur'%(8700/1080))
print('bande du bas 2400: saut y2159->2160', med(a,100,2159,400,2160),'->',med(a,100,2160,400,2161),'CR',cr(med(a,100,2159,400,2160),med(a,100,2160,400,2161)))
def rampe(i,y0,y1,x=100):
    d=[sum(abs(p-q) for p,q in zip(med(i,x-5,y,x+5,y+1),med(i,x-5,y+1,x+5,y+2)))/3 for y in range(y0,y1)]
    return max(d)
print('saut max entre 2 lignes voisines au dock: 2400 %.1f | 1920 %.1f'%(rampe(a,2100,2200),rampe(b,1600,1800)))
# eau
def eau(c): return abs(c[0]-85)<14 and abs(c[1]-134)<18 and abs(c[2]-156)<18
for n,i,h in (('2400',a,2400),('1920',b,1920)):
    d=list(i.getdata()); print('part de l eau (teinte du plan d eau) %s: %.1f%%'%(n,100*sum(map(eau,d))/len(d)))
for n,i in (('ref',r),('2400',a),('1920',b)):
    q=i.resize((196,348)).quantize(6); pal=q.getpalette(); c=sorted(q.getcolors(),reverse=True)
    tot=196*348; print(n,'lum moy %.1f'%ImageStat.Stat(i.convert('L')).mean[0],'palette',[(tuple(pal[3*j:3*j+3]),round(100*m/tot)) for m,j in c])
print('coin hors-carte 2400',med(a,1065,2130,1078,2150),'eau voisine',med(a,980,2130,1000,2150))
