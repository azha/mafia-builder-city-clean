from PIL import Image
D='..'
a=Image.open(D+'/captures/district-1080x1920.png').convert('RGB');b=Image.open(D+'/captures/district-1080x2400.png').convert('RGB');r=Image.open(D+'/ecran-canon-propre.png').convert('RGB')
print(a.size,b.size,r.size)
a.crop((0,200,620,520)).resize((1860,960),0).save('c-bouton.png')
a.crop((150,480,1020,780)).resize((1740,600),3).save('c-ancres.png')
a.crop((0,0,1080,300)).save('c-haut.png')
b.crop((0,0,1080,400)).save('c-haut2400.png')
