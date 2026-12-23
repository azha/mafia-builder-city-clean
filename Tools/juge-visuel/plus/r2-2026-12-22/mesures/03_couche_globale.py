from commun import *
for n,f,box in (('ref corps',R,(0,284,1080,2060)),('cap1920 corps',A,(0,232,1080,1672)),('cap2400 corps',B,(0,232,1080,2152))):
    c=load(f).crop(box); W,H=c.size; px=list(c.getdata()); N=len(px)
    q=c.quantize(8).convert('RGB'); cols=sorted(q.getcolors(64),reverse=True)[:6]
    print(n,'lum moy %.3f'%(sum(lum(p) for p in px[::17])/len(px[::17])),'palette',[(round(100*k/N),v) for k,v in cols])
    print('  part creme %.1f%%'%(100*sum(1 for p in px if p[0]>195 and p[1]>185 and p[2]>140)/N))
