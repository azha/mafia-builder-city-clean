import re,base64,io,sys
from commun import *
S='/home/erutheone/.cache/claude-tmp/claude-1000/s/576917120918/scratchpad/'
h=open('/home/erutheone/project/atelier3d-mafia/hud-brennar-canon.html',encoding='utf-8').read()
for n in ('nuit','jour'):
    m=re.search(r'id="fond-%s" style="background-image:url\(data:image/png;base64,([^)]+)\)'%n,h)
    i=Image.open(io.BytesIO(base64.b64decode(m.group(1)))).convert('RGB'); print(n,i.size); i.save(S+'fond_%s.png'%n)
