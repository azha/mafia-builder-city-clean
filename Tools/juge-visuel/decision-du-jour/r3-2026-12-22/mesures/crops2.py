exec(open(__file__.replace('crops2.py','crops.py')).read().split("pair('hud'")[0])
pair('edge',(60,830,200,930),(55,1100,195,1200),6)
pair('bl',(75,1520,215,1620),(75,1795,215,1895),6)
pair('seam',(0,560,540,760),(0,850,540,1050),1.5)
G.crop((0,30,130,110)).resize((780,480)).save(D+'/mesures/crop_squiggle.png')
for n,y in (('g',1500),('r',1200)):
    im=G if n=='g' else R; print(n,[im.getpixel((x,y)) for x in range(68,106,2)])
