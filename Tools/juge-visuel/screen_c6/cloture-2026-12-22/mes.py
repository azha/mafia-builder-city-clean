from PIL import Image
import glob
R='/home/erutheone/project/mafia-builder-city-clean/'
def box(im,zone,pred):
    x0,y0,x1,y1=zone
    pts=[(x,y) for y in range(y0,y1) for x in range(x0,x1) if pred(im.getpixel((x,y)))]
    if not pts: return None
    xs=[p[0] for p in pts]; ys=[p[1] for p in pts]
    return (min(xs),min(ys),max(xs),max(ys))
gold=lambda p:p[0]>200 and p[1]>150 and p[2]<140
cyan=lambda p:p[1]>190 and p[2]>190 and p[0]<150
grey=lambda p:110<p[0]<165 and p[2]>=p[0] and p[1]>120
files={'ref':(R+'Tools/juge-visuel/screen_c6/reference-1080x2102.png',460,21)}
for f in glob.glob(R+'Logs/pixel-12-22/planches-final/J03_*.png'):
    files[f[-13:-4]]=(f,529 if '2400' in f else 429,18)
for n,(f,oy,ox) in sorted(files.items()):
    im=Image.open(f).convert('RGB')
    t=box(im,(250,oy+30,830,oy+115),gold)
    d=box(im,(60,oy+225,300,oy+295),cyan)
    l=box(im,(60,oy+292,340,oy+325),grey)
    # filets or du bouton : lignes horizontales (b08d3e) sous la liste
    rows=[y for y in range(oy+1150,min(oy+1650,im.height)) if abs(im.getpixel((200,y))[0]-176)<14 and abs(im.getpixel((200,y))[1]-141)<14 and abs(im.getpixel((200,y))[2]-62)<18]
    print(n,'titre haut y_rel',t[1]-oy,'| chiffres',d[1]-oy,d[3]-oy,'| libelle haut',l[1]-oy if l else None,'| bord CTA',[r-oy for r in rows])

cream=lambda p:150<p[0]<215 and 140<p[1]<200 and 100<p[2]<175 and p[0]>p[2]+20
for n,(f,oy,ox) in sorted(files.items()):
    im=Image.open(f).convert('RGB')
    b=box(im,(200,oy+115,880,oy+160),cream)
    print(n,'sous-titre y_rel',(b[1]-oy,b[3]-oy) if b else None)

# condition : 1re colonne or (puce) et 1re colonne crème (texte) depuis le bord de carte ; bouton : bords par lignes dorées
for n,(f,oy,ox) in sorted(files.items()):
    im=Image.open(f).convert('RGB')
    if n=='ref': continue
    puce=box(im,(90,oy+545,135,oy+575),lambda p:p[0]>180 and 130<p[1]<200 and p[2]<110)
    txt=box(im,(135,oy+540,600,oy+580),cream)
    rows=[y for y in range(oy+950,min(oy+1500,im.height)) if abs(im.getpixel((100,y))[0]-176)<14 and abs(im.getpixel((100,y))[1]-141)<14 and abs(im.getpixel((100,y))[2]-62)<18]
    print(n,'puce x',puce[0] if puce else None,'texte x',txt[0] if txt else None,'| bords CTA y_rel',[r-oy for r in rows])
