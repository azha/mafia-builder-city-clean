from m import *
# fenetre sans texte de carte : entre la fin de la ligne "le" et le bord du tampon
b=(600,1470,668,1512)
d=sorted(Y.crop(b).getdata(),key=sum); bg=d[len(d)//2]; hi=d[int(len(d)*.93)]
print('jeu1920 fenetre',b,'fond',bg,'trait fantome p93',hi,'ecart luma',round((sum(hi)-sum(bg))/3),'| creme-2 (185,173,146) contre fantome',round(cr((185,173,146),hi),2),'contre fond',round(cr((185,173,146),bg),2))
Y.crop(b).resize((408,252),0).save(D+'/mesures/z-fantome.png')
r=sorted(C.crop((650,1975,1020,2045)).getdata(),key=sum); print('ref, zone sans texte: med',r[len(r)//2],'max',r[-1],'ecart luma',round((sum(r[-1])-sum(r[len(r)//2]))/3))
