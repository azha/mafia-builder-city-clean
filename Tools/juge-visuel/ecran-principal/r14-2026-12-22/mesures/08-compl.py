from lib import *
r=R(); a=A(); b=B()
for s in (110,130,150):
    t=ink(r,(515,145,665,185),lambda p:p[0]>s and p[1]>s-15 and p[0]>p[2]+10); print('CHALEUR seuil',s,t,'cap',t[3]-t[1],'px = %.2f%%W'%((t[3]-t[1])/11.76))
# bords exterieurs du bouton : pixels proches du fond ou du bord
def btn(p): return all(abs(p[i]-(52,59,69)[i])<10 for i in range(3)) or all(abs(p[i]-(13,22,34)[i])<6 for i in range(3))
xs=[x for x in range(0,600) if btn(a.getpixel((x,345)))]; ys=[y for y in range(262,385) if btn(a.getpixel((40,y)))]
print('bouton ext x',xs[0],xs[-1],'= %.2f%%W'%((xs[-1]-xs[0]+1)/10.8),'y',ys[0],ys[-1],'= %.2f%%W'%((ys[-1]-ys[0]+1)/10.8))
s=ImageStat.Stat(a.crop((600,160,700,215))); print('bloc 1920',[int(v) for v in s.mean],[round(v,1) for v in s.stddev])
for n,im in [('2400 bande haute',b)]:
    col=[im.getpixel((200,y)) for y in range(130,290)]
    print(n,'transitions y',[130+i for i in range(1,len(col)) if sum(abs(col[i][c]-col[i-1][c]) for c in range(3))>12])
    col=[im.getpixel((100,y)) for y in range(2120,2200)]; print('bande basse transitions',[2120+i for i in range(1,len(col)) if sum(abs(col[i][c]-col[i-1][c]) for c in range(3))>12])
