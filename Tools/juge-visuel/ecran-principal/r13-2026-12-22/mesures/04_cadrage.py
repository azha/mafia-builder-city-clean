from commun import *
S='/home/erutheone/.cache/claude-tmp/claude-1000/s/576917120918/scratchpad/'
b=ouvre('b').convert('L'); f=Image.open(S+'fond_jour.png').convert('L'); print('fond_jour',f.size)
box=(330,300,1010,1150)   # bloc Verge d'Or + cheminee dans le fond canon
def score(t,x,y):
    d=ImageChops.difference(b.crop((x,y,x+t.width,y+t.height)),t); return ImageStat.Stat(d).mean[0]
best=None
for k in range(36,51):
    s=k/100.0
    t=f.crop(box).resize((round((box[2]-box[0])*s),round((box[3]-box[1])*s)),Image.LANCZOS)
    c=min((score(t,x,y),x,y) for x in range(400,520,3) for y in range(620,860,3))
    c=min((score(t,x,y),x,y) for x in range(c[1]-3,c[1]+4) for y in range(c[2]-3,c[2]+4))
    if best is None or c[0]<best[0]: best=(c[0],s,c[1],c[2],t.width,t.height)
print('meilleur: diff moy %.2f/255, echelle %.2f, origine (%d,%d), taille %dx%d'%best)
w=best[4]; print('largeur du bloc heros: canon %.1f%% de l ecran, jeu %.1f%%'%(100*(box[2]-box[0])/1080,100*w/1080))
