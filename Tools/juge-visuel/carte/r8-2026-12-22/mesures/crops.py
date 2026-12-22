import sys; from lib import *
S=sys.argv[1]
def pair(name,a,ba,b,bb,z=3):
    A=op(a).crop(ba); B=op(b).crop(bb)
    A=A.resize((A.width*z,A.height*z),0); B=B.resize((B.width*z,B.height*z),0)
    o=Image.new('RGB',(max(A.width,B.width),A.height+B.height+10),(255,0,255)); o.paste(A,(0,0)); o.paste(B,(0,A.height+10)); o.save(S+'/'+name+'.png')
pair('lab1','rp',(400,1360,710,1440),'c',(400,1410,710,1490))
pair('lab2','r',(40,660,320,720),'c',(40,695,320,755))
pair('lis','rp',(730,1520,1080,1760),'c',(730,1550,1080,1800),2)
