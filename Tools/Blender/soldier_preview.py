"""Encode Cycles comparison frames at source timing. Run with Python 3 and Pillow."""
from pathlib import Path
from PIL import Image,ImageDraw,ImageFont
import sys
src,dest=map(Path,sys.argv[1:])
combat=src.name.startswith('combat')
names={'Combat':91} if combat else {'Idle':91,'Jogging':21,'Crouch':81,'Death':55}
frames=[]
delays=[]
title=ImageFont.truetype('segoeuib.ttf',16)
label=ImageFont.truetype('segoeui.ttf',14)
bg='#152331'
accent='#f1c480'
for name,end in names.items():
    step=1 if name=='Jogging' else 2
    loops=3 if name=='Jogging' else 1
    for _ in range(loops):
        for f in range(1,end,step):
            with Image.open(src/f'{name}{f:03}.png') as im:
                sheet=Image.new('RGB',(720,416),bg)
                sheet.paste(im,(0,42))
            d=ImageDraw.Draw(sheet)
            a,b=('RIFLE     /     LOW READY TO AIM','SHIELD     /     ONE-HANDED GUARD') if combat else ('v02     /     ORIGINAL','v03     /     OPTIMIZED')
            for x,t in [(180,a),(540,b)]:
                d.text((x,20),t,font=title,anchor='mm',fill='#f4eee1')
            d.line((360,0,360,378),fill='#70818a')
            phase=('Low ready' if f<=9 else 'Raise' if f<23 else 'Hold' if f<=53 else 'Lower' if f<75 else 'Low ready') if combat else name
            d.text((16,395),phase,font=title,anchor='lm',fill=accent)
            d.text((703,395),f'Frame {f:02d}   /   {end}',font=label,anchor='rm',fill='#dae4e9')
            d.rounded_rectangle((128,394,565,398),radius=2,fill='#425361')
            d.rounded_rectangle((128,394,128+int(437*f/end),398),radius=2,fill=accent)
            frames.append(sheet.quantize(colors=224,method=Image.Quantize.MEDIANCUT,dither=Image.Dither.NONE))
            delays.append(10*(round((f-1+step)*100/30)-round((f-1)*100/30)))
    if name in ('Crouch','Death'):
        delays[-1]+=350 if name=='Crouch' else 700
with dest.open('xb') as stream:
    frames[0].save(stream,format='GIF',save_all=True,append_images=frames[1:],duration=delays,
                   loop=0,optimize=False,disposal=1)
with Image.open(dest) as gif:
    assert gif.n_frames==len(frames)
    for i in range(gif.n_frames):
        gif.seek(i)
        gif.load()
    print(dest,len(frames),sum(delays),dest.stat().st_size)

