"""Build the residential trial in a fresh Blender background process."""
import json
import math
from pathlib import Path
import random
import sys

import bpy

sys.dont_write_bytecode = True
sys.path.insert(0, str(Path(__file__).parent))
import blender_common as bc
import kroskow_layout
import kroskow_expansion
import kroskow_families

out = Path(sys.argv[-1]).resolve()
assert not (out / "Kroskow.blend").exists()
expansion = sys.argv[-2] == '--expansion'
if expansion:
    out.mkdir(parents=True)
texture_dir = (Path(__file__).resolve().parents[2] / 'ArtSource/Environments/Kroskow/Trial/v03/Textures'
               if expansion else out / 'Textures')
assert texture_dir.is_dir()
bc.reset_scene()
rng = random.Random(9)
palette = {
    "Plaster": "B4A28A", "Brick": "985F47", "Stone": "86837F",
    "Cobbles": "676565", "Trim": "453C34", "Shutter": "66452F",
    "Tile": "A4553A", "Glass": "D2A354", "Recess": "172536"
}
mats = {key: bc.material(key, value, 0, .86) for key, value in palette.items()}
textures = {name: name for name in ('Brick', 'Plaster', 'Stone', 'Cobbles', 'Tile')}
textures['Shutter'] = 'Timber'
for key, tile in textures.items():
    mat = mats[key]
    nodes = mat.node_tree.nodes
    links = mat.node_tree.links
    shader = nodes.get('Principled BSDF')
    for suffix in ('Albedo', 'Normal'):
        image = bpy.data.images.load(str(texture_dir / f'T_Kroskow_{tile}_{suffix}.png'))
        image.pack()
        tex = nodes.new('ShaderNodeTexImage')
        tex.image = image
        if suffix == 'Albedo':
            links.new(tex.outputs['Color'], shader.inputs['Base Color'])
            nodes.active = tex
        else:
            image.colorspace_settings.name = 'Non-Color'
            normal = nodes.new('ShaderNodeNormalMap')
            normal.inputs['Strength'].default_value = .65
            links.new(tex.outputs['Color'], normal.inputs['Color'])
            links.new(normal.outputs['Normal'], shader.inputs['Normal'])
mats['Glass'].node_tree.nodes['Principled BSDF'].inputs['Emission Color'].default_value = mats['Glass'].diffuse_color
parts = []
modules = {}
data = {}


def box(mat, x, y, z, width, depth, height, bevel=.008, pitch=0):
    obj = bc.primitive(mat, (x+width/2, y+depth/2, z+height/2),
                       (width, depth, height), mats[mat])
    obj.rotation_euler.x = pitch
    if pitch:
        bpy.ops.object.transform_apply(location=False, rotation=True, scale=False)
    if bevel:
        bc.apply_modifier(obj, 'BEVEL', width=bevel, segments=1)
    parts.append(obj)


def finish(name):
    bpy.ops.object.select_all(action='DESELECT')
    for obj in parts:
        obj.select_set(True)
    bpy.context.view_layer.objects.active = parts[0]
    bpy.ops.object.join()
    obj = bpy.context.object
    obj.name = 'SM_' + name
    bc.set_pivot(obj, (0, 0, 0))
    mesh = obj.data
    mesh.name = obj.name
    mesh.update()
    # Project onto the nearest principal plane. Metre scale keeps adjacent tiles continuous.
    while mesh.uv_layers:
        mesh.uv_layers.remove(mesh.uv_layers[0])
    layer = mesh.uv_layers.new(name='UVMap')
    for face in mesh.polygons:
        axis = max(range(3), key=lambda i: abs(face.normal[i]))
        mat = mesh.materials[face.material_index].name
        for index in face.loop_indices:
            x, y, z = mesh.vertices[mesh.loops[index].vertex_index].co
            u, v = [(y,z), (x,z), (x,y)][axis]
            if mat == 'Plaster':
                u, v = u/6, v/6
            if mat == 'Tile':
                u, v = u*.7+v*.21, v*.65
            layer.data[index].uv = (u,v)
    mesh.calc_loop_triangles()
    groups = {}
    for tri in mesh.loop_triangles:
        key = mesh.materials[tri.material_index].name
        group = groups.setdefault(key, [])
        for index in reversed(tri.loops):
            x, y, z = mesh.vertices[mesh.loops[index].vertex_index].co
            u, v = layer.data[index].uv
            group.extend(round(n, 5) for n in (x,z,y,u,v))
    data[name] = groups
    modules[name] = obj
    parts.clear()


def surface(name, width, depth, height, rows, count):
    box('Stone', 0, 0, -height, width, depth, height-.045, 0)
    for row in range(rows):
        step = width/count
        cuts = [0] + [(i + .42*(row%2) + rng.uniform(-.08, .08))*step
                      for i in range(1, count)] + [width]
        for a, b in zip(cuts, cuts[1:]):
            box('Cobbles' if name == 'Street' else 'Stone',
                a+.004, row*depth/rows+.004, -.046, b-a-.008,
                depth/rows-.008, .046, .012)
    finish(name)


if expansion:
    kroskow_expansion.build(box, finish, parts, mats)
else:
    surface('Street', 1, 3, .5, 15, 4)
    surface('Pavement', 1, 1, .12, 3, 2)
    surface('Landing', 1, 3, .5, 4, 2)
    surface('LandingEnd', .8, 3, .5, 4, 2)

    # Returns use the same metre wall in a 90-degree orientation. A full-depth window
    # bay leaves a 220 mm reveal and returns the masonry around the opening.
    for name, width in [('Wall', 1), ('Joiner', .8)]:
        box('Plaster', 0, 0, 0, width, .4, 1, 0)
        if name == 'Joiner':
            for row in range(2):
                box('Stone', 0, -.09, row*.5, .43-row*.13, .095, .49, .016)
        finish(name)

    box('Plaster', 0, 0, 0, 3, .4, 1, 0)
    box('Plaster', 0, 0, 1, .94, .4, 1.48, 0)
    box('Plaster', 2.06, 0, 1, .94, .4, 1.48, 0)
    box('Plaster', 0, 0, 2.48, 3, .4, .52, 0)
    finish('WindowBay')
    box('Plaster', 0, 0, 0, 1, .4, .2, 0)
    finish('WallCap')

    for row in range(3):
        box('Stone', -.04, -.09, row/3, .38 if row%2 else .46, .46, .321, .012)
    finish('CornerStone')

    # Window frame and glass sit inside the opening. The projecting stone sill,
    # curved lintel, shutters and hinges are visible from an oblique angle.
    box('Recess', 0, .19, 0, 1.12, .03, 1.48)
    box('Glass', .065, .17, .055, .99, .025, 1.32)
    for x in (0, 1.055):
        box('Trim', x, .115, 0, .065, .09, 1.48)
    for z in (0,.46,.91,1.37):
        box('Trim', 0, .105, z, 1.12, .085, .06)
    box('Trim', .53, .095, 0, .06, .09, 1.4)
    box('Stone', -.15, -.235, -.125, 1.42, .36, .125, .018)
    for x in (-.12, 1.12):
        box('Stone', x, -.10, 0, .12, .13, 1.48)
    for i in range(9):
        x = -.12+i*.15
        rise = .16*(1-((x+.075-.56)/.68)**2)
        box('Stone', x, -.125, 1.48+rise, .146, .155, .145, .009)
        if rise > .02:
            box('Trim', x, -.01, 1.47, .146, .04, rise)
    for x in (-.64,1.24):
        for i in range(5):
            box('Shutter', x+i*.1, -.155, .02, .096, .085, 1.42, .009)
        for z in (.20,1.21):
            box('Trim', x-.01, -.19, z, .52, .045, .072)
            for dx in (.04,.42):
                box('Recess', x+dx, -.205, z+.014, .038, .02, .038)
    finish('Window')

    box('Recess', 0, .16, 0, 1.2, .05, 2.24)
    for x in (-.12,1.2):
        box('Stone', x, -.14, 0, .12, .26, 2.24)
    box('Stone', -.14, -.19, 2.24, 1.48, .3, .16)
    box('Trim', .05, .10, .02, 1.10, .07, 2.19)
    for x in (.13,.64):
        for z in (.15,1.02):
            box('Shutter', x, .065, z, .43, .05, .76)
    box('Stone', .94, -.02, 1.04, .07, .09, .07)
    finish('Door')
    box('Plaster', 0, 0, 0, .9, .4, 2.24, 0)
    box('Plaster', 2.1, 0, 0, .9, .4, 2.24, 0)
    box('Plaster', 0, 0, 2.24, 3, .4, .76, 0)
    finish('DoorBay')

    box('Stone', 0, 0, 0, 1, .3, .34, 0)
    box('Tile', 0, -.04, .34, 1, .38, .095, 0)
    finish('Parapet')
    box('Stone', 0, -.14, -.19, 1, .5, .19, .016)
    for x in (.11,.74):
        box('Stone', x, -.085, -.43, .15, .23, .25, .018)
    finish('Cornice')
    box('Stone', 0, 0, -.5, 1, .4, .496, .012)
    finish('Edge')

    for radius, z, height in [(.064,0,3.2),(.08,.25,.075),(.08,1.58,.075),(.08,3.06,.075)]:
        bpy.ops.mesh.primitive_cylinder_add(vertices=16, radius=radius, depth=height,
                                            location=(0,-.17,z+height/2))
        pipe = bpy.context.object
        pipe.data.materials.append(mats['Recess'])
        parts.append(pipe)
    for z in (.25,1.58,3.06):
        box('Trim', -.035, -.17, z, .07, .18, .08)
    finish('Pipe')
    box('Brick', 0, 0, 0, .54, .58, 1.78, .012)
    box('Stone', -.068, -.065, 1.78, .676, .71, .15, .018)
    box('Trim', .08, .09, 1.93, .38, .4, .21)
    box('Stone', .02, .025, 2.14, .5, .53, .09)
    finish('Chimney')

    # Open-backed gable cap for the visible roof sides.
    mesh = bpy.data.meshes.new('Gable')
    verts = [(x,y,z) for x in (0,.18) for y,z in [(0,0),(2,0),(2,2.1)]]
    mesh.from_pydata(verts, [], [(0,2,1),(3,4,5),(0,1,4,3),(1,2,5,4),(2,0,3,5)])
    obj = bpy.data.objects.new('Gable',mesh)
    bpy.context.scene.collection.objects.link(obj)
    mesh.materials.append(mats['Plaster'])
    parts.append(obj)
    finish('Gable')
    box('Stone',0,0,0,.18,1,.4,0)
    finish('RoofSide')

    pitch = math.atan(1.05)
    length = math.hypot(2, 2.1)
    box('Trim', 0, 1-length/2, 1.05-.145, 1, length, .16, 0, pitch)
    # Closed, curved clay tiles with rolled lips. Each course overlaps the next
    # along the pitch. Profile and colour variation are shared by the metre module.
    def pantile(col, row):
        center = .1 + .2*col
        length = .41
        foot = row*math.hypot(.25,.2625)-.067
        thickness = .018
        profile = [(-.099,.027),(-.092,.009),(-.067,.002),(-.03,.007),
                   (.008,.035),(.035,.068),(.059,.075),(.082,.064),(.099,.027)]
        offset = rng.uniform(-.003,.003)
        profile += [(u,z-thickness) for u,z in reversed(profile)]
        vertices = []
        for d, lift in ((foot,.03),(foot+length,0)):
            for u, z in profile:
                n = z+lift+offset+.026
                vertices.append((center+u, d*math.cos(pitch)-n*math.sin(pitch),
                                 d*math.sin(pitch)+n*math.cos(pitch)))
        count = len(profile)
        faces = [tuple(range(count)),tuple(reversed(range(count,2*count)))]
        for i in range(count):
            j = (i+1)%count
            faces.append((i,i+count,j+count,j))
        mesh = bpy.data.meshes.new('Pantile')
        mesh.from_pydata(vertices, [], [tuple(reversed(face)) for face in faces])
        mesh.update()
        obj = bpy.data.objects.new('Pantile',mesh)
        bpy.context.scene.collection.objects.link(obj)
        mesh.materials.append(mats['Tile'])
        parts.append(obj)


    for row in range(8):
        for col in range(5):
            pantile(col,row)
    box('Tile', 0, 1.92, 2.08, 1, .18, .16, .025)
    finish('Roof')

records = bc.inspect_scene()
if not expansion:
    assert max(v.co.z for v in modules['Roof'].data.vertices) > 2.1
    for name in ('Street', 'Pavement', 'Landing', 'LandingEnd'):
        mesh = modules[name].data
        width = .8 if name == 'LandingEnd' else 1
        depth = 1 if name == 'Pavement' else 3
        for axis, size in enumerate((width, depth)):
            values = [v.co[axis] for v in mesh.vertices]
            assert abs(min(values)) < 1e-5 and abs(max(values)-size) < 1e-5
        assert abs(max(v.co.z for v in mesh.vertices)) < 1e-5
    assert abs(8*modules['Landing'].dimensions.x + modules['LandingEnd'].dimensions.x - 8.8) < 1e-5
for name, obj in modules.items():
    assert obj.location.length < 1e-6
    bc.export_fbx(out / (obj.name + '.fbx'), [obj])
bpy.ops.wm.save_as_mainfile(filepath=str(out/'Kroskow.blend'), compress=True)
layout = kroskow_families.layout() if expansion else kroskow_layout.layout()
(out/'preview.json').write_text(json.dumps(dict(meshes=data, palette=palette, textures=textures, layout=layout)))
if not expansion:
    kroskow_layout.assemble(modules, out, layout)
bpy.ops.wm.read_factory_settings(use_empty=True)
for name in modules:
    key = 'SM_' + name
    bpy.ops.import_scene.fbx(filepath=str(out/(key+'.fbx')))
    obj = bpy.context.selected_objects[0]
    assert obj.location.length < .0001
    assert obj.data.uv_layers.active
    assert all(math.isfinite(value) for uv in obj.data.uv_layers.active.data for value in uv.uv)
    assert max(abs(a-b) for a,b in zip(obj.dimensions, records[key]['dimensions'])) < .0001
    assert set(slot.material.name.split('.')[0] for slot in obj.material_slots) == set(records[key]['slots'])
print('Validated', len(modules), 'FBX modules')
