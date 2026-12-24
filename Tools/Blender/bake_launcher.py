"""Bake EQP-01 from the untouched Blender source. Use a fresh external folder."""
import json
import math
from pathlib import Path
import sys

import bpy
import numpy as np

HERE = Path(__file__).resolve().parent
sys.dont_write_bytecode = True
sys.path.insert(0, str(HERE))
import blender_common as bc
import validate_launcher as export

PARTS = export.LAUNCHER | export.HOOK
FBX = export.SOURCE.parents[2] / "Exports/v01"
SIZE = 1024


def load_source():
    scene = bc.reset_scene()
    with bpy.data.libraries.load(str(export.SOURCE), link=False) as (_, loaded):
        loaded.objects = sorted(PARTS)
    for obj in loaded.objects:
        scene.collection.objects.link(obj)
    bpy.context.view_layer.update()
    return scene


def faces(scene):
    result = []
    for name in sorted(PARTS):
        obj = scene.objects[name]
        if obj.type != 'MESH':
            continue
        mesh = obj.data
        uv = mesh.uv_layers.active.data
        for tri in mesh.loop_triangles:
            pts = tuple(tuple(uv[i].uv) for i in tri.loops)
            if not all(0 <= x <= 1 for p in pts for x in p):
                raise ValueError(f"UV outside atlas: {name} {pts}")
            result.append((name, tri.index, pts))
    return result


def area2(a, b, c):
    return (b[0]-a[0])*(c[1]-a[1]) - (b[1]-a[1])*(c[0]-a[0])


def intersect(a, b):
    # Separating axes of both triangles. Shared edges and points are allowed.
    for p, q in ((a, b), (b, a)):
        sign = 1 if area2(*p) > 0 else -1
        for i in range(3):
            if all(sign*area2(p[i-1], p[i], v) <= 1e-14 for v in q):
                return False
    return True


def audit(triangles):
    active = []
    collisions = []
    coverage = 0
    for name, index, pts in sorted(triangles, key=lambda t: min(p[0] for p in t[2])):
        x, y = zip(*pts)
        bottom, top = min(y), max(y)
        size = abs(area2(*pts))*.5
        if not math.isfinite(size) or size < 1e-13:
            raise ValueError(f"Collapsed face {name} {index}")
        coverage += size
        active = [row for row in active if row[0] > min(x)]
        for _, low, high, other, j, prev in active:
            if low < top and bottom < high and intersect(pts, prev):
                collisions.append((name, index, other, j))
        active.append((max(x), bottom, top, name, index, pts))
    return dict(triangles=len(triangles), area=coverage, overlaps=len(collisions),
                examples=collisions[:12])


def imported():
    scene = bc.reset_scene()
    for name in ("Launcher", "Hook"):
        export.read_fbx(FBX / f"SM_{name}.fbx")
    scene.objects["Hook"].location = scene.objects["HookDock"].matrix_world.translation
    bpy.context.view_layer.update()
    return scene


def bake_pass(kind):
    scene = load_source()
    scene.render.engine = 'CYCLES'
    scene.cycles.samples = 1
    scene.cycles.device = 'CPU'
    mats = set()
    for obj in scene.objects:
        if obj.type == 'MESH':
            obj.select_set(True)
            bpy.context.view_layer.objects.active = obj
            mats.update(obj.data.materials)
    image = bpy.data.images.new(kind, SIZE*2, SIZE*2, alpha=True, float_buffer=True)
    image.colorspace_settings.name = 'Non-Color'
    for mat in mats:
        tree = mat.node_tree
        nodes = tree.nodes
        shader = nodes["Principled BSDF"]
        link = tree.links.new
        if kind != "Normal":
            # Emission isolates the procedural values from scene lighting.
            emit = nodes.new("ShaderNodeEmission")
            if kind == "BaseColor":
                value = shader.inputs["Base Color"].links[0].from_socket
            else:
                pack = nodes.new("ShaderNodeCombineXYZ")
                pack.inputs[0].default_value = shader.inputs["Metallic"].default_value
                link(shader.inputs["Roughness"].links[0].from_socket, pack.inputs[1])
                pack.inputs[2].default_value = 1
                value = pack.outputs[0]
            link(value, emit.inputs["Color"])
            link(emit.outputs[0], nodes["Material Output"].inputs["Surface"])
        target = nodes.new("ShaderNodeTexImage")
        target.image = image
        nodes.active = target
    # Preserve per-object coordinates and generated stitch masks. Apply padding
    # only after all 41 objects have contributed to the shared image.
    result = bpy.ops.object.bake(type='NORMAL' if kind == "Normal" else 'EMIT',
                                 normal_space='TANGENT', margin=0, use_clear=True)
    if 'FINISHED' not in result:
        raise ValueError(f"Bake failed: {kind}")
    pixels = np.empty(SIZE*SIZE*16, dtype=np.float32)
    image.pixels.foreach_get(pixels)
    samples = pixels.reshape(SIZE, 2, SIZE, 2, 4)
    valid = samples[..., 3] > .5
    hits = valid.sum(axis=(1, 3))
    print(kind, "coverage", valid.mean(), "range", pixels.min(), pixels.max(), flush=True)
    if not np.isfinite(pixels).all() or not .51 < valid.mean() < .56:
        raise ValueError(f"Unexpected coverage for {kind}")
    rgb = (samples[..., :3]*valid[..., None]).sum(axis=(1, 3))/np.maximum(hits[..., None], 1)
    if kind == "BaseColor":
        rgb = np.where(rgb <= .0031308, 12.92*rgb, 1.055*np.maximum(rgb, 0)**(1/2.4)-.055)
    elif kind == "Normal":
        normal = rgb*2-1
        rgb = .5+.5*normal/np.maximum(np.linalg.norm(normal, axis=2, keepdims=True), 1e-8)
    else:
        smooth = 1-rgb[..., 1]
        rgb = np.stack([rgb[..., 0], np.zeros_like(smooth), np.zeros_like(smooth), smooth], axis=2)
    return rgb, hits > 0


def dilate(data, covered):
    # Eight texels of nearest-edge color without wrapping across atlas borders.
    mask = covered.copy()
    for _ in range(8):
        old = mask.copy()
        for axis, step in ((0, 1), (0, -1), (1, 1), (1, -1)):
            src = [slice(None)]*2
            dst = src.copy()
            src[axis] = slice(None, -1) if step == 1 else slice(1, None)
            dst[axis] = slice(1, None) if step == 1 else slice(None, -1)
            src, dst = tuple(src), tuple(dst)
            fill = old[src] & ~mask[dst]
            data[dst][fill] = data[src][fill]
            mask[dst][fill] = True
    return mask


def save_png(path, data):
    # Write straight RGBA bytes so smoothness cannot premultiply the metal value.
    import struct
    import zlib

    def chunk(key, payload):
        return (struct.pack(">I", len(payload)) + key + payload
                + struct.pack(">I", zlib.crc32(key+payload)))

    pixels = np.rint(np.clip(data, 0, 1)*255).astype(np.uint8)
    header = struct.pack(">IIBBBBB", SIZE, SIZE, 8, 6 if pixels.shape[2] == 4 else 2, 0, 0, 0)
    rows = b''.join(b'\0'+row.tobytes() for row in pixels[::-1])
    path.write_bytes(b'\x89PNG\r\n\x1a\n'+chunk(b'IHDR', header)
                     + chunk(b'IDAT', zlib.compress(rows)) + chunk(b'IEND', b''))


def preview(folder):
    scene = imported()
    mat = bc.material("M_Grapple", "172536", 0, .5)
    tree = mat.node_tree
    shader = tree.nodes["Principled BSDF"]
    link = tree.links.new
    for kind in ("BaseColor", "Mask", "Normal"):
        tex = tree.nodes.new("ShaderNodeTexImage")
        image = bpy.data.images.load(str(folder / f"T_Grapple_{kind}.png"))
        tex.image = image
        if tuple(image.size) != (SIZE, SIZE):
            raise ValueError(f"Wrong image size {image.name}")
        if kind == "BaseColor":
            image.colorspace_settings.name = 'sRGB'
            link(tex.outputs[0], shader.inputs["Base Color"])
            continue
        image.colorspace_settings.name = 'Non-Color'
        if kind == "Normal":
            normal = tree.nodes.new("ShaderNodeNormalMap")
            link(tex.outputs[0], normal.inputs["Color"])
            link(normal.outputs[0], shader.inputs["Normal"])
        else:
            image.alpha_mode = 'CHANNEL_PACKED'
            separate = tree.nodes.new("ShaderNodeSeparateXYZ")
            link(tex.outputs[0], separate.inputs[0])
            link(separate.outputs[0], shader.inputs["Metallic"])
            invert = tree.nodes.new("ShaderNodeMath")
            invert.operation = 'SUBTRACT'
            invert.inputs[0].default_value = 1
            link(tex.outputs["Alpha"], invert.inputs[1])
            link(invert.outputs[0], shader.inputs["Roughness"])
    for obj in scene.objects:
        if obj.type == 'MESH':
            for slot in obj.material_slots:
                slot.material = mat
    export.studio(scene, folder / "baked.png")


def main():
    folder = Path(sys.argv[sys.argv.index('--')+1]).resolve()
    if folder.is_relative_to(export.ROOT) or export.sha(export.SOURCE) != export.SOURCE_SHA:
        raise ValueError("Use the approved source and a fresh external output folder")
    folder.mkdir(parents=True, exist_ok=False)
    src = faces(load_source())
    dst = faces(imported())
    report = dict(source=audit(src), fbx=audit(dst))
    print(report, flush=True)
    (folder / "uv.json").write_text(json.dumps(report, indent=2))
    if report["source"]["overlaps"] or report["fbx"]["overlaps"]:
        raise ValueError("Overlapping UVs")
    if sorted((n, sorted(p)) for n, _, p in src) != sorted((n, sorted(p)) for n, _, p in dst):
        raise ValueError("FBX UVs differ from approved source")
    report["maps"] = {}
    for kind in ("BaseColor", "Mask", "Normal"):
        data, covered = bake_pass(kind)
        valid = data[covered]
        padded = dilate(data, covered)
        if kind == "Normal":
            data[~padded] = (.5, .5, 1)
        path = folder / f"T_Grapple_{kind}.png"
        save_png(path, data)
        report["maps"][kind] = dict(sha256=export.sha(path), min=valid.min(axis=0).tolist(),
                                    max=valid.max(axis=0).tolist(), size=SIZE)
    preview(folder)
    (folder / "report.json").write_text(json.dumps(report, indent=2))
    print("PASS", folder)


if __name__ == "__main__":
    main()
