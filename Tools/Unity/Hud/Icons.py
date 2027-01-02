"""Export original SVG masters and matching transparent HUD textures."""
from pathlib import Path
from PIL import Image, ImageDraw

masters = Path('ArtSource/UI/Icons/v01')
textures = Path('AI_Driven_CaveOfGold/Assets/Art/UI/Icons')
for folder in (masters, textures):
    folder.mkdir(parents=True, exist_ok=True)

ivory, brass, navy, crimson = '#EFE6D2', '#D2A354', '#172536', '#A32E38'


def export(name, size, shapes):
    svg = ['<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 128 128">']
    image = Image.new('RGBA', (1024, 1024))
    draw = ImageDraw.Draw(image)
    for color, points, width in shapes:
        if len(points) == 3:
            x, y, r = points
            svg.append(f'<circle cx="{x}" cy="{y}" r="{r}" ' +
                       (f'fill="none" stroke="{color}" stroke-width="{width}"/>' if width else f'fill="{color}"/>'))
            bounds = tuple(8 * a for a in (x-r, y-r, x+r, y+r))
            draw.ellipse(bounds, outline=color, width=8*width) if width else draw.ellipse(bounds, fill=color)
        else:
            xy = ' '.join(map(str, points))
            coords = [8 * p for p in points]
            if width:
                svg.append(f'<polyline points="{xy}" fill="none" stroke="{color}" stroke-width="{width}" stroke-linejoin="round"/>')
                draw.line(coords, fill=color, width=8*width, joint='curve')
            else:
                svg.append(f'<polygon points="{xy}" fill="{color}"/>')
                draw.polygon(coords, fill=color)
    (masters / f'{name}.svg').write_text('\n'.join(svg + ['</svg>']), encoding='utf8')
    image.resize((size, size), Image.Resampling.LANCZOS).save(textures / f'ICO_{name}.png')


export('Revolver', 256, [
    (ivory,[7,35,62,35,62,30,75,30,81,36,87,36,93,30,102,30,97,41,104,51,105,64,121,87,117,100,91,102,83,77,73,71,68,61,53,61,48,54,7,54],0),
    (brass,[7,56,47,56,50,61,7,61],0), (navy,[56,41,80,41,80,54,56,54],0),
    (brass,[58,43,78,43,78,52,58,52],0), (ivory,[53,62,57,75,73,75,78,69],4),
    (ivory,[65,61,64,68,68,71],3), (brass,[94,68,101,68,116,91,96,95],0)])
export('SMG', 256, [
    (ivory,[3,46,21,46,21,40,27,40,27,46,54,46,59,39,96,39,102,46,125,46,125,66,112,62,95,60,96,69,107,94,91,97,78,67,67,67,57,98,41,94,50,67,28,67,28,59,3,59],0),
    (ivory,[62,36,62,29,67,29,67,36,85,36,85,30,90,30,90,36],0),
    (brass,[32,49,54,49,54,62,32,62],0), (navy,[60,47,80,47,80,52,60,52],0),
    (ivory,[68,67,69,76,82,76,84,67],3), (brass,[96,50,121,50,121,56,96,56],0)])
compass = [(brass,[64,64,55],4),(brass,[64,64,44],2),
           (brass,[64,3,75,53,125,64,75,75,64,125,53,75,3,64,53,53],0),
           (ivory,[64,3,64,64,53,53],0),(ivory,[125,64,64,64,75,53],0),
           (navy,[64,64,9],0),(brass,[64,64,5],0)]
export('Compass',256,compass)
export('Checkpoint',256,compass)
hook = [(ivory,[64,19,12],7),(ivory,[64,30,64,86,55,103,36,102,24,89,24,68],11),
        (brass,[12,78,24,49,36,78],0),(brass,[53,38,75,38,75,48,53,48],0)]
export('Hook',256,hook)
export('Pull',256,hook + [(brass,[80,62,98,62,98,49,119,68,98,87,98,74,80,74],0)])
export('Faction',256,[(brass,[16,12,112,12,112,78,64,118,16,78,16,12],5),
                      (crimson,[23,19,105,19,105,75,64,109,23,75],0),
                      (ivory,[42,33,88,33,88,44,55,44,55,55,80,55,80,66,55,66,55,77,88,77,88,88,42,88],0)])
export('Aim',128,[(navy,[64,64,47],12),(ivory,[64,64,47],5),(navy,[64,64,11],0),(ivory,[64,64,7],0)])
export('HookTarget',128,[(navy,[64,64,54],8),(brass,[64,64,54],4)] + hook)
export('Mouse',128,[(ivory,[28,43,28,87,38,108,57,117,71,117,90,108,100,87,100,43,92,21,76,11,52,11,36,21,28,43,28,53,100,53],5),
                    (ivory,[64,11,64,53],4),(brass,[34,46,34,38,42,24,58,17,58,46],0)])
export('Keycap',128,[(brass,[8,24,120,24,120,104,8,104,8,24],4)])

vignette = Image.new('RGBA', (256, 256), crimson)
vignette.putalpha(Image.frombytes('L', (256, 256), bytes(
    round(205 * max(0, 1 - min(x, y, 255-x, 255-y) / 53) ** 2)
    for y in range(256) for x in range(256))))
vignette.save(textures / 'T_LowHealth.png')
