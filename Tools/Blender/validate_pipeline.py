"""Disposable static-mesh validation. Run only via Blender in background mode."""
import json
import math
from pathlib import Path
import sys

import bpy
from mathutils import Quaternion, Vector

HERE = Path(__file__).resolve().parent
sys.dont_write_bytecode = True
sys.path.insert(0, str(HERE))
import blender_common as bc


def build():
    navy = bc.material("Navy", "172536", .32, .34)
    brass = bc.material("Brass", "D2A354", .65, .29)
    body = bc.primitive("Housing", (0, 0, .08), (.32, .12, .16), navy)
    cut = bc.primitive("Tool", (-.066, -.06, .08), (.10, .044, .064), navy)
    bc.apply_modifier(body, 'BOOLEAN', operation='DIFFERENCE', object=cut)
    bpy.data.objects.remove(cut, do_unlink=True)
    bc.apply_modifier(body, 'BEVEL', width=.005, segments=3)
    bc.set_pivot(body, (-.08, 0, 0))
    roller = bc.primitive("Roller", (.08, 0, .08), (.108, .158, .108), brass, True)
    bc.apply_modifier(roller, 'BEVEL', width=.004, segments=3)
    bpy.ops.object.empty_add(type='PLAIN_AXES')
    marker = bpy.context.object
    marker.name = "Attachment"
    marker.rotation_euler.y = math.pi / 2  # Local +Z points along the housing's +X.
    marker.parent = body
    marker.location = (.24, 0, .08)
    bc.primitive("Metre", (1, 0, .5), (1, 1, 1), navy)


def compare(before, after):
    if set(before) != set(after):
        raise ValueError(f"Object mismatch: {set(before) ^ set(after)}")
    errors = {}
    for name, a in before.items():
        b = after[name]
        for key in ('kind', 'parent', 'triangles', 'slots'):
            if a.get(key) != b.get(key):
                raise ValueError(f"{name} {key}: {a.get(key)} -> {b.get(key)}")
        shift = (Vector(a['origin']) - Vector(b['origin'])).length
        angle = Quaternion(a['rotation']).rotation_difference(Quaternion(b['rotation'])).angle
        angle = math.degrees(min(angle, abs(2 * math.pi - angle)))
        dims = [abs(y / x - 1) for x, y in zip(a.get('dimensions', []), b.get('dimensions', []))]
        error = max(dims, default=0)
        errors[name] = dict(shift_mm=1000*shift, degrees=angle, size_percent=100*error)
        if shift > .001 or angle > .1 or error > .001:
            raise ValueError(f"{name} outside tolerance: {errors[name]}")
    return errors


def preview(folder, imported=False):
    scene = bpy.context.scene
    bpy.data.objects['Metre'].hide_render = True
    scene.render.engine = 'CYCLES'
    scene.cycles.samples = 12
    scene.cycles.use_denoising = True
    scene.render.resolution_x = 800
    scene.render.resolution_y = 540
    scene.render.resolution_percentage = 100
    scene.world = bpy.data.worlds.new("Studio")
    scene.world.color = (.11, .15, .21)
    center = Vector((0, 0, .08))

    def orient(obj, direction):
        obj.location = center + Vector(direction)
        obj.rotation_euler = (-Vector(direction)).to_track_quat('-Z', 'Y').to_euler()

    for pos, power in [((-.4, -.45, .6), 14), ((.3, .35, .45), 22), ((.5, -.3, .1), 5)]:
        bpy.ops.object.light_add(type='AREA')
        light = bpy.context.object
        orient(light, pos)
        light.data.energy = power
        light.data.size = .48
    bpy.ops.object.camera_add()
    cam = scene.camera = bpy.context.object
    cam.data.type = 'ORTHO'
    cam.data.ortho_scale = .47
    cam.data.clip_start = .01

    def render(label, direction):
        orient(cam, direction)
        scene.render.filepath = str(folder / (label + '.png'))
        bpy.ops.render.render(write_still=True)

    view = (.55, -1, .48)
    if imported:
        render('reimport', view)
        return
    render('three-quarter', view)
    render('front', (0, -1, 0))
    render('side', (1, 0, 0))
    cam.data.ortho_scale = .36
    render('material', (-.3, -1, .22))
    cam.data.ortho_scale = .47
    for mat in bpy.data.materials:
        if not mat.node_tree:
            continue
        nodes = mat.node_tree.nodes
        shader = nodes.get("Principled BSDF")
        if shader:
            wire = nodes.new("ShaderNodeWireframe")
            wire.use_pixel_size = True
            wire.inputs["Size"].default_value = 1
            mat.node_tree.links.new(wire.outputs[0], shader.inputs["Base Color"])
    render('wireframe', view)


def main():
    folder = Path(sys.argv[sys.argv.index('--') + 1]).resolve()
    if folder.is_relative_to(HERE.parents[1]):
        raise ValueError("Choose a new output folder outside the repository")
    if not bpy.app.background or bpy.data.filepath:
        raise RuntimeError('Start a clean background session')
    folder.mkdir(parents=True, exist_ok=False)
    bc.reset_scene()
    path = folder / 'Fixture.fbx'
    build()
    before = bc.inspect_scene()
    if before['Metre']['dimensions'] != [1, 1, 1]:
        raise ValueError("Invalid reference cube")
    for name, point in [('Housing', (-.08, 0, 0)), ('Attachment', (.16, 0, .08))]:
        if (Vector(before[name]['origin']) - Vector(point)).length > .001:
            raise ValueError(f"Invalid initial pivot on {name}")
    bc.export_fbx(path, list(bpy.context.scene.objects))
    preview(folder)
    bc.reset_scene()
    if 'FINISHED' not in bpy.ops.wm.fbx_import(filepath=str(path)):
        raise RuntimeError("FBX import failed")
    after = bc.inspect_scene()
    errors = compare(before, after)
    preview(folder, imported=True)
    report = dict(blender=bpy.app.version_string, python=sys.version, export=str(path),
                  forward='-Z', up='Y', units='metres', before=before, after=after, errors=errors)
    (folder / 'report.json').write_text(json.dumps(report, indent=2), encoding='utf-8')
    print("PASS", folder, errors)


if __name__ == '__main__':
    main()
