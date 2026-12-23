from PIL import Image
D='..'
O=lambda n:Image.open(D+'/'+n).convert('RGB')
r=O('reference-1080x2102.png'); c=O('captures/carte-1080x2400.png'); s=O('captures/carte-1080x1920.png'); s2=O('captures/chez-vous-1080x1920.png')
for i in (r,c,s,s2): print(i.size,end=' ')
print()
txt=lambda v: v[0]>140 and v[1]>130 and 110<v[2]<v[0]-10
def bbox(i,box):
    cr=i.crop(box); d=cr.load(); P=[(x,y) for x in range(cr.width) for y in range(cr.height) if txt(d[x,y])]
    xs=[p[0] for p in P]; ys=[p[1] for p in P]
    return (min(xs)+box[0],min(ys)+box[1],max(xs)+box[0],max(ys)+box[1])
for n,a,b,d in [('LE TREILLIS',(30,1345,315,1400),(10,1390,330,1450),(100,1090,400,1155)),
 ('ORSEL',(80,1625,240,1670),(60,1665,250,1725),(160,1300,350,1360)),
  ]:
    A=bbox(r,a);B=bbox(c,b);C=bbox(s,d)
    w=lambda t:(t[2]-t[0]+1,t[3]-t[1]+1)
    print(f'{n}: ref {w(A)} 2400 {w(B)} 1920 {w(C)} | %ville ref {w(A)[0]/1073:.1%} 2400 {w(B)[0]/1104:.1%} 1920 {w(C)[0]/830:.1%}')
s.crop((125,540,955,830)).resize((1660,580)).save('p_1920_coll.png')
s2.crop((0,780,1080,1220)).save('p_1920_chez.png')
