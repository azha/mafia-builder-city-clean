from lib import *
r=R(); im=r.crop((515,140,665,190)); im.resize((900,300),0).save('c-chaleur.png')
for y in range(145,185):
    print(y,sum(1 for x in range(515,665) if r.getpixel((x,y))[0]>120 and r.getpixel((x,y))[1]>110))
