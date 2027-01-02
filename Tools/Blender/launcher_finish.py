"""Procedural finish samples and UV diagnostics for EQP-01. No external maps."""
import math

import bpy
import bmesh
from mathutils import Vector

import blender_common as bc


def palette():
    # Mix the existing Style K swatches in linear light. Samples pending review.
    def swatch(code):
        mat = bc.material("Swatch", code, 0, 1)
        value = Vector(mat.diffuse_color[:3])
        bpy.data.materials.remove(mat)
        return value

    navy, mist, ivory, brass, red = map(swatch, ("172536", "91A8B8", "EFE6D2", "D2A354", "A32E38"))
    iron = navy*.70 + ivory*.070 + brass*.022
    leather = brass*.075 + red*.070 + navy*.23
    return {
        "core": finish("DarkSteel", iron*.43, .76, .46, 1400),
        "shell": finish("Gunmetal", iron, .83, .38, 1800),
        "edge": finish("WornEdges", iron*2.1 + brass*.06, .82, .34, 2100),
        "steel": finish("BrushedSteel", mist*.38 + ivory*.21, .90, .30, 2400, brushed=True),
        "leather": finish("Leather", leather, 0, .59, 1750),
        "strap": finish("Straps", leather, 0, .59, 1750, thread=brass*.34),
        "rope": finish("Braid", leather*1.45, 0, .78, 3200),
    }


def finish(name, color, metal, roughness, frequency, brushed=False, thread=None):
    mat = bc.material("M_" + name, "172536", metal, roughness)
    mat.diffuse_color = (*color, 1)
    tree = mat.node_tree
    link = tree.links.new
    shader = tree.nodes["Principled BSDF"]
    shader.location = (670, 100)
    tree.nodes["Material Output"].location = (1020, 100)

    def node(kind, x, y):
        item = tree.nodes.new("ShaderNode" + kind)
        item.location = (x, y)
        return item

    coords = node("TexCoord", -1220, 200)
    vector = coords.outputs["Object"]
    if brushed:
        scale = node("VectorMath", -990, -160)
        scale.operation = 'MULTIPLY'
        link(vector, scale.inputs[0])
        scale.inputs[1].default_value = (.055, 1, 1)
        vector = scale.outputs[0]
    grain = node("TexNoise", -750, -200)
    link(vector, grain.inputs["Vector"])
    grain.inputs["Scale"].default_value = frequency
    grain.inputs["Detail"].default_value = 2
    bump = node("Bump", 380, -280)
    bump.inputs["Strength"].default_value = .17 if metal else .39
    bump.inputs["Distance"].default_value = .000045 if metal else .00016
    link(grain.outputs["Fac"], bump.inputs["Height"])
    link(bump.outputs[0], shader.inputs["Normal"])

    patina = node("TexNoise", -740, 430)
    link(coords.outputs["Object"], patina.inputs["Vector"])
    patina.inputs["Scale"].default_value = 150 if metal else 260
    patina.inputs["Detail"].default_value = 5
    ramp = node("ValToRGB", -460, 440)
    contrast = .13 if metal else .29
    for stop, pos, mult in zip(ramp.color_ramp.elements, (.25, .77), (1-contrast, 1+contrast)):
        stop.position = pos
        stop.color = (*(color*mult), 1)
    link(patina.outputs["Fac"], ramp.inputs[0])
    base = ramp.outputs[0]
    variation = node("MapRange", 40, -270)
    variation.inputs["To Min"].default_value = roughness-.065
    variation.inputs["To Max"].default_value = roughness+.065
    link(patina.outputs["Fac"], variation.inputs["Value"])
    link(variation.outputs[0], shader.inputs["Roughness"])
    if thread is not None:
        # Two stitch rows, following the elliptical band in generated space.
        split = node("SeparateXYZ", -990, 1020)
        link(coords.outputs["Generated"], split.inputs[0])

        def calc(op, a, b, x, y):
            value = node("Math", x, y)
            value.operation = op
            link(a, value.inputs[0])
            if isinstance(b, (float, int)):
                value.inputs[1].default_value = b
            elif b is not None:
                link(b, value.inputs[1])
            return value.outputs[0]

        u, v, w = split.outputs
        u = calc('SUBTRACT', u, .5, -760, 1470)
        row = calc('ABSOLUTE', u, None, -560, 1470)
        match = calc('COMPARE', row, .402, -330, 1470)
        match.node.inputs[2].default_value = .016
        y = calc('SUBTRACT', v, .5, -760, 1150)
        z = calc('SUBTRACT', w, .5, -760, 870)
        angle = calc('ARCTAN2', z, y, -540, 1050)
        wave = calc('MULTIPLY', angle, 58, -330, 1050)
        dash = calc('SINE', wave, None, -130, 1050)
        mask = calc('GREATER_THAN', dash, -.32, 60, 1050)
        stitch = calc('MULTIPLY', mask, match, 250, 1250)
        mix = node("MixRGB", 410, 520)
        link(stitch, mix.inputs[0])
        link(base, mix.inputs[1])
        mix.inputs[2].default_value = (*thread, 1)
        base = mix.outputs[0]
    link(base, shader.inputs["Base Color"])
    return mat


def unwrap():
    bpy.ops.object.select_all(action='DESELECT')
    parts = [o for o in bpy.context.scene.objects
             if o.type == 'MESH' and not o.name.startswith("Proxy_")]
    for obj in parts:
        obj.select_set(True)
        bm = bmesh.new()
        bm.from_mesh(obj.data)
        bmesh.ops.triangulate(bm, faces=list(bm.faces), quad_method='BEAUTY')
        bmesh.ops.dissolve_degenerate(bm, dist=1e-7, edges=list(bm.edges))
        bm.to_mesh(obj.data)
        bm.free()
    bpy.context.view_layer.objects.active = parts[0]
    bpy.ops.object.mode_set(mode='EDIT')
    bpy.ops.mesh.select_all(action='SELECT')
    bpy.ops.uv.smart_project(angle_limit=math.radians(45), island_margin=.0015, correct_aspect=False)
    bpy.ops.object.mode_set(mode='OBJECT')
    for obj in parts:
        obj.data.shade_smooth()
        obj.data.set_sharp_from_angle(angle=math.radians(52))
        if not obj.name.startswith("SeatedLine"):
            bc.apply_modifier(obj, 'WEIGHTED_NORMAL', keep_sharp=True, weight=60)
    bpy.ops.object.select_all(action='DESELECT')
    area = 0
    count = 0
    for obj in parts:
        mesh = obj.data
        uv = mesh.uv_layers.active
        uv.name = "UVMap"
        for tri in mesh.loop_triangles:
            a, b, c = (uv.data[i].uv.copy() for i in tri.loops)
            size = abs((b-a).cross(c-a))*.5
            if not math.isfinite(size) or size < 1e-13 or any(
                    v < -.00001 or v > 1.00001 for p in (a, b, c) for v in p):
                raise ValueError(f"Invalid UV triangle on {obj.name}: {tuple(a)}, {tuple(b)}, {tuple(c)}, {tri.area}")
            count += 1
            area += size
    return dict(meshes=len(parts), triangles=count, summed_uv_area=area)


def diagnostic_views(render):
    scene = bpy.context.scene
    layer = bpy.context.view_layer
    mat = bc.material("Diagnostic", "91A8B8", 0, .65)
    tree = mat.node_tree
    uv = tree.nodes.new("ShaderNodeTexCoord")
    checker = tree.nodes.new("ShaderNodeTexChecker")
    checker.inputs["Scale"].default_value = 80
    tree.links.new(uv.outputs["UV"], checker.inputs["Vector"])
    base = tree.nodes["Principled BSDF"].inputs["Base Color"]
    tree.links.new(checker.outputs[0], base)
    proxies = [o for o in scene.objects if o.name.startswith("Proxy_")]
    for obj in proxies:
        obj.hide_render = True
    layer.material_override = mat
    render("checker", (.22, -1, .5), .36, 1240, 650)
    wire = tree.nodes.new("ShaderNodeWireframe")
    wire.use_pixel_size = True
    wire.inputs["Size"].default_value = .8
    tree.links.new(wire.outputs[0], base)
    render("wireframe", (.22, -1, .5), .36, 1240, 650)
    layer.material_override = None
    for obj in proxies:
        obj.hide_render = False
    bpy.data.materials.remove(mat)
