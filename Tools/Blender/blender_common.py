"""Helpers for isolated Blender 5.2 background jobs. All lengths are metres."""
import math
from pathlib import Path

import bmesh
import bpy
from mathutils import Vector


def reset_scene():
    if not bpy.app.background or bpy.data.filepath:
        raise RuntimeError("Use a new background process without an input file")
    bpy.ops.wm.read_factory_settings(use_empty=True)
    scene = bpy.context.scene
    scene.unit_settings.system = 'METRIC'
    scene.unit_settings.scale_length = 1.0
    return scene


def material(name, hex_color, metal, roughness):
    color = [int(hex_color[i:i+2], 16) / 255 for i in (0, 2, 4)]
    rgba = [v / 12.92 if v <= .04045 else ((v + .055) / 1.055) ** 2.4 for v in color] + [1]
    mat = bpy.data.materials.new(name)
    mat.use_nodes = True
    mat.diffuse_color = rgba
    shader = mat.node_tree.nodes.get("Principled BSDF")
    shader.inputs["Base Color"].default_value = rgba
    shader.inputs["Metallic"].default_value = metal
    shader.inputs["Roughness"].default_value = roughness
    return mat


def primitive(name, center, size, mat=None, cylinder=False):
    if cylinder:
        bpy.ops.mesh.primitive_cylinder_add(vertices=48, rotation=(math.pi / 2, 0, 0))
    else:
        bpy.ops.mesh.primitive_cube_add()
    obj = bpy.context.object
    obj.name = name
    obj.location = center
    bpy.ops.object.transform_apply(location=False, rotation=True, scale=False)
    obj.dimensions = size
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    if mat:
        obj.data.materials.append(mat)
    return obj


def apply_modifier(obj, kind, **settings):
    bpy.context.view_layer.objects.active = obj
    mod = obj.modifiers.new(kind, kind)
    for key, value in settings.items():
        setattr(mod, key, value)
    bpy.ops.object.modifier_apply(modifier=mod.name)


def set_pivot(obj, point):
    offset = obj.matrix_world.inverted() @ Vector(point)
    for vertex in obj.data.vertices:
        vertex.co -= offset
    obj.location = point
    obj.data.update()


def inspect_scene():
    bpy.context.view_layer.update()
    records = {}
    for obj in bpy.context.scene.objects:
        world = obj.matrix_world
        if min(obj.scale) <= 0 or world.to_3x3().determinant() <= 0:
            raise ValueError(f"Invalid scale on {obj.name}")
        row = records[obj.name] = dict(
            kind=obj.type, parent=obj.parent.name if obj.parent else None,
            origin=list(world.translation), rotation=list(world.to_quaternion()))
        if obj.type != 'MESH':
            continue
        mesh = obj.data
        bm = bmesh.new()
        try:
            bm.from_mesh(mesh)
            if (not bm.faces or any(not v.is_manifold for v in bm.verts)
                    or any(not e.is_manifold or not e.is_contiguous for e in bm.edges)
                    or any(f.calc_area() < 1e-12 for f in bm.faces)
                    or bm.calc_volume(signed=True) <= 0):
                raise ValueError(f"Invalid topology on {obj.name}")
        finally:
            bm.free()
        if any(not slot.material for slot in obj.material_slots):
            raise ValueError(f"Missing material on {obj.name}")
        row.update(dimensions=list(obj.dimensions), triangles=len(mesh.loop_triangles),
                   slots=[slot.material.name for slot in obj.material_slots])
    for image in bpy.data.images:
        if image.source == 'FILE' and not image.packed_file and not Path(bpy.path.abspath(image.filepath)).is_file():
            raise ValueError(f"Unresolved image {image.name}")
    return records


def export_fbx(path, objects):
    bpy.ops.object.select_all(action='DESELECT')
    for obj in objects:
        obj.select_set(True)
    result = bpy.ops.export_scene.fbx(
        filepath=str(path), use_selection=True, bake_anim=False,
        axis_forward='-Z', axis_up='Y', apply_unit_scale=True,
        apply_scale_options='FBX_SCALE_UNITS', use_triangles=True)
    if 'FINISHED' not in result:
        raise RuntimeError("FBX export failed")
