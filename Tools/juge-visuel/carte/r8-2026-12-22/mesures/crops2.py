import sys; from lib import *
S=sys.argv[1]
def side(name,a,ba,b,bb,z=1):
    A=op(a).crop(ba); B=op(b).crop(bb)
    o=Image.new('RGB',(A.width+B.width+10,max(A.height,B.height)),(255,0,255)); o.paste(A,(0,0)); o.paste(B,(A.width+10,0)); o.resize((o.width*z,o.height*z),0).save(S+'/'+name+'.png')
side('card','rv',(0,1650,1080,2085),'v',(0,1735,1080,2140))
side('edge','rv',(300,850,700,1100),'v',(300,900,700,1150),2)
side('btn9','c9',(0,1450,480,1690),'c',(0,1980,480,2150),1)
