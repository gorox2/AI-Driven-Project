"""Validate the preview trace and render two animated review GIFs."""
from pathlib import Path
import sys
import numpy as np
from PIL import Image, ImageDraw, ImageFont, ImageSequence
p = Path(sys.argv[1])
a = np.genfromtxt(p / 'trace.csv', names=True, delimiter=',')
gold = '#ffc779'
mint = '#65ffdf'
bg = '#111e30'
white = '#f5f9fd'
soft = '#c0cee4'

def font(n, b=False):
    return ImageFont.truetype('C:/Windows/Fonts/segoeui' + ('b' if b else '') + '.ttf', n)
bold = font(18, True)
label = font(16, True)
small = font(15)
for h, name in enumerate(['Intact', 'Armor-removed']):
    b = a[h::2]
    if len(b) != 331 or not np.array_equal(b['frame'], np.arange(331)) or (not np.all(b['armor'] == h)) or (not np.all(np.isfinite(b.tolist()))) or (b['turn'][0] != 0) or (b['turn'][-1] != 180) or np.any(np.diff(b['turn']) < 0):
        raise ValueError(name + ' invalid sample sequence')
    if max(b['grip']) > 0.1 or max(b['belt']) > 0.1 or max(b['miss']) > 0.004:
        raise ValueError(name + ' grip, belt or aim exceeds reference tolerance')
    frames = []
    for i in range(0, 330, 2):
        r = b[i]
        off = 45 + h * 910
        im = Image.new('RGB', (820, 626), bg)
        d = ImageDraw.Draw(im)
        im.paste(Image.open(p / f'{i}.png').crop((off, 12, off + 820, 546)), (0, 47))

        def xy(x, y):
            return (int(round(x - off)), int(round(593 - y)))
        path = [xy(b[k]['tx'], b[k]['ty']) for k in range(63, 280, 4)]
        for j, (x, y) in enumerate(path):
            d.ellipse((x - 1, y - 1, x + 1, y + 1), fill='#85b8c0' if 63 + j * 4 <= i else '#5d7b98')
        start = xy(r['mx'], r['my'])
        end = xy(r['ex'], r['ey'])
        d.line((start, end), fill=gold, width=2)
        x, y = xy(r['tx'], r['ty'])
        d.ellipse((x - 13, y - 13, x + 13, y + 13), outline=mint, width=3)
        d.ellipse((x - 4, y - 4, x + 4, y + 4), fill=mint)
        d.text((19, 10), 'IRON WARDEN    /    ' + ('SPIN-UP' if i < 90 else 'SUSTAINED FIRE'), font=bold, fill=gold)
        d.text((799, 10), 'INTACT' if not h else 'ARMOR REMOVED', font=bold, fill=white, anchor='ra')
        d.rectangle((0, 43, 819, 46), fill='#2e435f')
        d.rectangle((0, 43, int(819 * (i + 2) / 330), 46), fill=gold)
        d.text((18, 592), '●  Target', font=label, fill=mint)
        d.line((122, 604, 144, 604), fill=gold, width=2)
        d.text((153, 592), 'Muzzle axis', font=label, fill=gold)
        d.text((495, 592), 'Facing change', font=label, fill=soft)
        d.text((669, 592), f'{r['turn']:.0f}°', anchor='ra', font=label, fill=white)
        d.text((798, 592), f'{i / 60:.2f} s', anchor='ra', font=label, fill=white)
        frames.append(im.quantize(220, method=Image.Quantize.FASTOCTREE, dither=Image.Dither.NONE))
    out = p / (name + '.gif')
    frames[0].save(out, save_all=True, append_images=frames[1:], loop=0, duration=[30, 40, 30] * 55, optimize=False)
    with Image.open(out) as img:
        duration = sum((f.info['duration'] for f in ImageSequence.Iterator(img)))
    if duration != 5500:
        raise ValueError('Unexpected duration')
    print(name, duration, 'ms. Peak errors in mm (aim, grip, belt)', 1000 * max(b['miss']), max(b['grip']), max(b['belt']))
