"""Build the two local HUD faces from the approved variable font."""
from pathlib import Path
from shutil import copyfile
from fontTools.ttLib import TTFont
from fontTools.varLib.instancer import instantiateVariableFont

source = Path('ArtSource/UI/Fonts/v01')
target = Path('AI_Driven_CaveOfGold/Assets/Art/UI/Fonts')
copyfile(source / 'OFL.txt', target / 'OFL.txt')
for weight, style in [(400, 'Regular'), (600, 'SemiBold')]:
    font = instantiateVariableFont(TTFont(source / 'SourceSans3[wght].ttf'), {'wght': weight})
    family = 'Kroskow Sans'
    full = family + ' ' + style
    postscript = 'KroskowSans-' + style
    names = {1: family, 2: style, 3: postscript, 4: full, 6: postscript, 16: family, 17: style}
    for record in font['name'].names:
        if record.nameID in names:
            record.string = names[record.nameID].encode(record.getEncoding())
    font.save(target / (postscript + '.ttf'))
