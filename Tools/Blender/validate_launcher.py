"""Export approved EQP-01 parts in isolation. Run with Blender --background."""
import hashlib
import json
from pathlib import Path
import sys

import bpy
from mathutils import Vector

HERE = Path(__file__).resolve().parent
sys.dont_write_bytecode = True
sys.path.insert(0, str(HERE))
import blender_common as bc
from validate_pipeline import compare

ROOT = HERE.parents[1]
SOURCE = ROOT / "ArtSource/Equipment/Grapple/Originals/v01/Launcher-Finish.blend"
SOURCE_SHA = "0601968c8d48b94beb7eecc478fc824f910d61e0e809b693b0a7ca4309f93bf8"
HOOK = {"Hook", "RopeAttachment", "Upper", "Lower", "Axle", "AxleCap", "Collar"}
LAUNCHER = {"Housing", "Mount", "HookDock", "RopeExit", "Saddle", "MountPlate",
            "Crown", "Guide", "Fairlead", "Band_1", "Band_2"}
LAUNCHER.update(f"SeatedLine_{i}" for i in range(3))
for side in (-1, 1):
    LAUNCHER.update((f"Shoulder_{side}", f"Cheek_{side}", f"Screw_{side}_20", f"Screw_{side}_183"))
for i in range(2):
    LAUNCHER.update(f"{part}_{i}" for part in ("Rail-1", "Rail1", "Bar-1", "Bar1", "Tongue"))
    LAUNCHER.update(f"Eye_{i}_{j}" for j in range(3))


def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def prepare(names, root_name):
    scene = bc.reset_scene()
    with bpy.data.libraries.load(str(SOURCE), link=False) as (library, selected):
        if names - set(library.objects):
            raise ValueError(f"Missing source parts: {names-set(library.objects)}")
        selected.objects = sorted(names)
    for obj in selected.objects:
        scene.collection.objects.link(obj)
    bpy.context.view_layer.update()
    root = scene.objects[root_name]
    # Preserve each part in world space while grouping loose pieces under its pivot.
    for obj in scene.objects:
        if obj != root and not obj.parent:
            world = obj.matrix_world.copy()
            obj.parent = root
            obj.matrix_world = world
    root.location = (0, 0, 0)
    bpy.context.view_layer.update()
    # Keep the original node graphs in the .blend. Supply representative constants
    # to FBX in the disposable scene instead of exporting unconnected defaults.
    for mat in bpy.data.materials:
        if not mat.name.startswith("M_"):
            continue
        tree = mat.node_tree
        shader = tree.nodes["Principled BSDF"]
        for key in ("Base Color", "Roughness", "Normal"):
            socket = shader.inputs[key]
            for edge in list(socket.links):
                tree.links.remove(edge)
        shader.inputs["Base Color"].default_value = mat.diffuse_color
    return scene


def inspect(names, root):
    records = bc.inspect_scene()
    if set(records) != names:
        raise ValueError(f"Unexpected contents: {set(records)^names}")
    for name, rec in records.items():
        if rec["parent"] != (None if name == root else root):
            raise ValueError(f"Unexpected parent for {name}")
        obj = bpy.context.scene.objects[name]
        if obj.type == 'MESH':
            mesh = obj.data
            layer = mesh.uv_layers.active
            if not layer or not rec['slots']:
                raise ValueError(f"Missing UV or material on {name}")
            rec["uv_corners"] = len(layer.data)
            rec["faces_per_slot"] = [sum(p.material_index == i for p in mesh.polygons)
                                     for i in range(len(rec['slots']))]
            for tri in mesh.loop_triangles:
                a, b, c = (layer.data[i].uv.copy() for i in tri.loops)
                if not abs((b-a).cross(c-a)) > 2e-13:
                    raise ValueError(f"Collapsed UV on {name}")
        elif obj.type != 'EMPTY':
            raise ValueError(f"Unexpected object type on {name}")
    origin = Vector(records[root]["origin"])
    if origin.length > .00001:
        raise ValueError(f"Off-center root: {root}")
    sockets = {"RopeAttachment": (0, 0, 0)} if root == "Hook" else {
        "Mount": (0, 0, 0), "HookDock": (.137, 0, .03), "RopeExit": (.1, 0, .03)}
    for name, pos in sockets.items():
        obj = bpy.context.scene.objects[name]
        axis = obj.matrix_world.to_3x3() @ Vector((0, 0, 1))
        if (obj.matrix_world.translation-Vector(pos)).length > .001 or axis.normalized().x < .999999:
            raise ValueError(f"Bad socket: {name}")
    return records


def read_fbx(path):
    if 'FINISHED' not in bpy.ops.wm.fbx_import(filepath=str(path)):
        raise RuntimeError(f"Failed to import {path.name}")
    bpy.context.view_layer.update()


def round_trip(folder, label, names, root):
    path = folder / f"SM_{label}.fbx"
    scene = prepare(names, root)
    before = inspect(names, root)
    bc.export_fbx(path, list(scene.objects))
    bc.reset_scene()
    read_fbx(path)
    after = inspect(names, root)
    errors = compare(before, after)
    for name in names:
        for key in ("uv_corners", "faces_per_slot"):
            if before[name].get(key) != after[name].get(key):
                raise ValueError(f"{name} changed {key}")
    summary = dict(bytes=path.stat().st_size, sha256=sha(path), objects=len(names),
                   triangles=sum(row.get("triangles", 0) for row in after.values()),
                   maximum={key: max(row[key] for row in errors.values())
                            for key in ("shift_mm", "degrees", "size_percent")})
    print(label, summary)
    return dict(summary=summary, before=before, after=after, errors=errors)


def assembly(folder):
    scene = bc.reset_scene()
    read_fbx(folder / "SM_Launcher.fbx")
    read_fbx(folder / "SM_Hook.fbx")
    objects = scene.objects
    hook = objects["Hook"]
    dock = objects["HookDock"].matrix_world.translation.copy()
    for travel in (0, .1, 0):
        hook.location = dock + Vector((travel, 0, 0))
        bpy.context.view_layer.update()
        if (objects["RopeAttachment"].matrix_world.translation-hook.location).length > .001:
            raise ValueError("Rope attachment lost during travel")
        if not travel:
            baseline = {o.name: o.matrix_world.translation.copy() for o in objects}
        else:
            for obj in objects:
                delta = obj.matrix_world.translation - baseline[obj.name]
                if (delta-Vector((travel if obj.name in HOOK else 0, 0, 0))).length > .001:
                    raise ValueError(f"Unexpected motion of {obj.name}")
    xs = [(obj.matrix_world @ Vector(p)).x for obj in objects if obj.type == 'MESH'
          for p in obj.bound_box]
    length = max(xs)-min(xs)
    if abs(length-.29) > .00029:
        raise ValueError(f"Incorrect assembled length {length}")
    studio(scene, folder / "reimport.png")
    return dict(length_mm=1000*length, travel_mm=100)


def studio(scene, path):
    """Use matching lighting for the basic and baked FBX previews."""
    target = Vector((.045, 0, -.015))
    scene.world = bpy.data.worlds.new("Studio")
    scene.world.color = (.11, .15, .21)
    for pos, power in [((-.3, -.45, .6), 10), ((.15, .32, .38), 16), ((.48, -.3, .05), 3)]:
        bpy.ops.object.light_add(type='AREA', location=target+Vector(pos))
        light = bpy.context.object
        light.rotation_euler = (-Vector(pos)).to_track_quat('-Z', 'Y').to_euler()
        light.data.energy = power
        light.data.size = .4
    offset = Vector((.22, -1, .5))
    bpy.ops.object.camera_add(location=target+offset)
    cam = scene.camera = bpy.context.object
    cam.rotation_euler = (-offset).to_track_quat('-Z', 'Y').to_euler()
    cam.data.type = 'ORTHO'
    cam.data.ortho_scale = .36
    scene.render.engine = 'CYCLES'
    scene.cycles.samples = 8
    scene.cycles.use_denoising = True
    scene.render.resolution_x, scene.render.resolution_y = 1100, 600
    scene.render.resolution_percentage = 100
    scene.render.filepath = str(path)
    bpy.ops.render.render(write_still=True)


def main():
    folder = Path(sys.argv[sys.argv.index('--')+1]).resolve()
    if folder.is_relative_to(ROOT) or sha(SOURCE) != SOURCE_SHA:
        raise ValueError("Use the approved source and a new output folder outside Git")
    folder.mkdir(parents=True, exist_ok=False)
    report = dict(blender=bpy.app.version_string, python=sys.version, source_sha256=SOURCE_SHA,
                  metres_per_unit=1, forward="-Z", up="Y")
    report["launcher"] = round_trip(folder, "Launcher", LAUNCHER, "Housing")
    report["hook"] = round_trip(folder, "Hook", HOOK, "Hook")
    report["assembly"] = assembly(folder)
    (folder / "report.json").write_text(json.dumps(report, indent=2), encoding="utf-8")
    print("PASS", folder, report["assembly"])


if __name__ == "__main__":
    main()
