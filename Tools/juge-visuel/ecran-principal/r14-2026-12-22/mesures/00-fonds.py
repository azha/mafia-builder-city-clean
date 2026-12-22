import re,base64,io
from PIL import Image
D='..'
for f in ['ecran-canon-propre.png','captures/district-1080x2400.png','captures/district-1080x1920.png']:
    im=Image.open(f'{D}/{f}'); print(f,im.size,im.height/im.width)
s=open('/home/erutheone/project/atelier3d-mafia/hud-brennar-canon.html').read()
for i in ['fond-nuit','fond-jour']:
    m=re.search('id="%s"[^>]*base64,([A-Za-z0-9+/=]+)'%i,s)
    im=Image.open(io.BytesIO(base64.b64decode(m.group(1)))); im.save(i+'.png'); print(i,im.size)
