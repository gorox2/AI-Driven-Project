"""Blender 5.2.2 -b --factory-startup -P this_file -- NEW_OUTPUT_FOLDER.
Export the v03 visual modules in soldier units and a static fit table.
The Unity visual root supplies uniform scale. No gameplay data or motion.
"""
import sys
from pathlib import Path

import bpy
from mathutils import Vector

sys.dont_write_bytecode = True
sys.path.insert(0, str(Path(__file__).resolve().parent))
import export_soldier_variants as equipment

out = equipment.output
source = Path(__file__).resolve().parents[2] / 'ArtSource/Characters/IronWarden/Blender/v03/IronWarden.blend'
bpy.ops.wm.open_mainfile(filepath=str(source), use_scripts=False)
objects = bpy.context.scene.objects
rig = objects['SK_IronWarden']
scale = rig.scale.x
rig.scale = (1, 1, 1)
bpy.context.view_layer.update()
rows = []
colors = {}
names = {
    'Thigh l': 'ThighL', 'Thigh r': 'ThighR', 'Knee l': 'GreaveL', 'Knee r': 'GreaveR',
    'Bracer l': 'BracerL', 'Bracer r': 'BracerR', 'Belt outlet': 'BeltOutlet',
    'Belt inlet': 'BeltInlet'
}


def record(kind, name, parent, matrix, bone=False):
    values = [matrix.translation, matrix.to_3x3() @ Vector((0, 1 if bone else -1, 0)),
              matrix.to_3x3() @ Vector((0, 0, 1))]
    numbers = [str(x) for v in values for x in equipment.unity_vector(v)]
    rows.append(' '.join([kind, name, parent] + numbers))


for bone in rig.pose.bones:
    record('bone', bone.name, '-', bone.matrix, True)

for obj in list(objects):
    if obj.type != 'EMPTY':
        continue
    name = names.get(obj.name, obj.name)
    parent = obj.parent_bone or names.get(obj.parent.name, obj.parent.name)
    parts = [p for p in obj.children if p.type == 'MESH']
    weapon = name in ('Minigun', 'BarrelAssembly', 'FeedBelt')
    file = 'SM_' + ('' if weapon else 'Warden_') + name
    record(file if parts else 'socket', name, parent, obj.matrix_world)
    if not parts:
        continue
    for part in parts:
        for mat in part.data.materials:
            if ' | ' in mat.name:
                mat.name = 'Warden_' + mat.name.split(' | ')[1].replace(' ', '')
            if mat.name == 'Crimson':
                continue
            shader = mat.node_tree.nodes.get('Principled BSDF').inputs
            values = [*shader['Base Color'].default_value[:3], shader['Metallic'].default_value,
                      1-shader['Roughness'].default_value, shader['Emission Strength'].default_value
                      if name == 'Visor' else 0]
            colors[mat.name] = ' '.join(map(str, values))
    equipment.gear(obj, file)

(out/'fit.txt').write_text(str(scale)+'\n'+'\n'.join(rows))
(out/'colors.txt').write_text('\n'.join(k+' '+v for k,v in colors.items()))
