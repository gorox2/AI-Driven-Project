"""HA04-06 finish review. Design coordinates in mm, Blender scene in metres."""
import json
import math
from pathlib import Path
import sys

import bpy
from mathutils import Vector

HERE = Path(__file__).resolve().parent
sys.dont_write_bytecode = True
sys.path.insert(0, str(HERE))
import blender_common as bc
import launcher_finish as finish

LENGTH, WIDTH, HEIGHT = 200, 65, 40
OVERALL, SETBACK = 290, 25
WRIST = 230 + SETBACK
STRAPS = (42, LENGTH - 36)
BAND_WIDTH = 24
# Half-width and depth at the rear and wrist. Temporary fit assumptions.
REAR, END = (46, 43), (30, 25)


def metres(point):
    return Vector(point) * .001


def solid(name, rings, mat, bevel=0, loop=False):
    """Connect cross sections, optionally closing the path for a strap."""
    n = len(rings[0])
    faces = []
    for i in range(len(rings) if loop else len(rings) - 1):
        a, b = i*n, (i+1) % len(rings)*n
        for j in range(n):
            k = (j+1) % n
            faces.append((a+j, a+k, b+k, b+j))
    if not loop:
        faces.extend([list(reversed(range(n))), list(range(len(rings)*n-n, len(rings)*n))])
    mesh = bpy.data.meshes.new(name)
    mesh.from_pydata([metres(p) for ring in rings for p in ring], [], faces)
    mesh.update()
    obj = bpy.data.objects.new(name, mesh)
    bpy.context.collection.objects.link(obj)
    obj.data.materials.append(mat)
    bpy.ops.object.select_all(action='DESELECT')
    obj.select_set(True)
    bpy.context.view_layer.objects.active = obj
    bpy.ops.object.mode_set(mode='EDIT')
    bpy.ops.mesh.select_all(action='SELECT')
    bpy.ops.mesh.normals_make_consistent(inside=False)
    bpy.ops.object.mode_set(mode='OBJECT')
    if bevel:
        round_edges(obj, bevel)
    return obj


def profile(name, points, width, mat, bevel=0):
    return solid(name, [[(x, y, z) for x, z in points] for y in (-width/2, width/2)], mat, bevel)


def ellipse(x, w, h, center, steps=16):
    return [(x, w*math.cos(i*math.tau/steps), center+h*math.sin(i*math.tau/steps)) for i in range(steps)]


def arm(x, extra=0):
    w, h = [a+(b-a)*x/WRIST for a, b in zip(REAR, END)]
    return ellipse(x, w+extra, h+extra, -h, 32)


def marker(name, pos, parent):
    obj = bpy.data.objects.new(name, None)
    bpy.context.collection.objects.link(obj)
    obj.empty_display_size = .012
    obj.rotation_euler.y = math.pi/2
    obj.parent = parent
    obj.location = metres(pos) - parent.location
    return obj


def cut(part, tool):
    bc.apply_modifier(part, 'BOOLEAN', operation='DIFFERENCE', object=tool)
    bpy.data.objects.remove(tool, do_unlink=True)


def round_edges(part, width):
    edge = -1
    if part.active_material.name == "M_Gunmetal":
        part.data.materials.append(bpy.data.materials["M_WornEdges"])
        edge = 1
    steps = 2 if part.name in ("Housing", "Crown", "Upper", "Lower") else 1
    bc.apply_modifier(part, 'BEVEL', width=width*.001, segments=steps, material=edge)


def bevel(part, width):
    round_edges(part, width)
    return part


def box(name, pos, size, mat, radius):
    return bevel(bc.primitive(name, metres(pos), metres(size), mat), radius)


def pin(name, pos, diameter, depth, mat):
    steps = 10 if name.startswith("Eye") else 20
    rings = [[(pos[0]+u, pos[1]+dy, pos[2]+v) for _, u, v in
              ellipse(0, diameter/2, diameter/2, 0, steps)] for dy in (-depth/2, depth/2)]
    obj = solid(name, rings, mat)
    bc.set_pivot(obj, metres(pos))
    return obj


def casing(shell, panel, steel):
    # Recess the side plates within the approved envelope. The dark inner wall
    # stays continuous behind each through-cut in the outer plate.
    l, top = LENGTH, HEIGHT+9
    core = profile("Housing", [(0, 20), (11, 9), (l-10, 9), (l, 19),
                               (l, top-17), (l-15, top-3), (17, top-3), (0, top-15)],
                   WIDTH-5, shell, 2)
    profile("Crown", [(1, 32), (16, top-5), (l-15, top-5), (l-1, top-19),
                      (l-1, top-15), (l-16, top), (17, top), (1, 34)], WIDTH-7, panel, 1)
    for side in (-1, 1):
        y = side*(WIDTH/2-1.5)
        plate = profile(f"Cheek_{side}", [(71, 12), (l-11, 12), (l-1, 21),
                        (l-1, 29), (l-9, 37), (92, 37)], 3, panel)
        plate.location.y = y*.001
        cap = profile(f"Shoulder_{side}", [(3, 23), (13, 14), (69, 14), (89, 39),
                      (98, 39), (101, 42), (162, 42), (156, 46), (18, 46)], 3, panel)
        cap.location.y = y*.001
        for x in (94, 104, 114):
            tool = profile("Slot", [(x-6, 18), (x-2, 18), (x+7, 31), (x+3, 31)], 9, panel)
            tool.location.y = y*.001
            cut(plate, tool)
        for x, part in [(20, cap), (l-17, plate)]:
            cut(part, pin("Seat", (x, y, 25), 11, 9, panel))
            screw = pin(f"Screw_{side}_{x}", (x, y-side*.7, 25), 9, 3, steel)
            slot = bc.primitive("Driver", metres((x, y+side*.9, 25)), metres((12, 2, 1.4)), steel)
            slot.rotation_euler.y = .84
            cut(screw, slot)
            bevel(screw, .3)
        bevel(plate, .48)
        bevel(cap, .55)
    return core


def buckle(i, x, steel, dark):
    _, w, z = arm(x, 4)[0]
    # Rectangular open frame, crossbar and tongue on the outside of the band.
    def part(label, dx, dy, dz, size, mat, radius):
        pos = (x+dx, -w+dy+dx*(REAR[0]-END[0])/WRIST, z+dz)
        obj = box(f"{label}_{i}", pos, size, mat, radius)
        obj.rotation_euler.z = math.atan2(REAR[0]-END[0], WRIST)
        return obj

    for s in (-1, 1):
        part(f"Rail{s}", s*14, 0, 0, (4, 5, 28), steel, 1.5)
        part(f"Bar{s}", 0, 0, s*12, (30, 5, 4), steel, 1.6)
    part("Tongue", 0, -2, 6, (3, 4, 16), steel, 1.2)
    for j, dz in enumerate((-3, -19, -26)):
        # Dark inset markers follow the band.
        if abs(dz) >= -z+4:
            continue
        theta = math.asin(dz/(-z+4))
        hole = pin(f"Eye_{i}_{j}", (x, -(w+.1)*math.cos(theta), z+dz), 3, 1, dark)
        hole.rotation_euler.x = -theta



def braid(start, end, mat):
    # Three twisted strands, each capped, with the hook pivot on their axis.
    for strand in range(3):
        rings = []
        for i in range(31):
            phase = math.tau*(strand/3 + 2.5*i/30)
            x = start+(end-start)*i/30
            rings.append([(x, 2.2*math.cos(phase)+2.3*math.cos(j*math.tau/6),
                           30+2.2*math.sin(phase)+2.3*math.sin(j*math.tau/6)) for j in range(6)])
        solid(f"SeatedLine_{strand}", rings, mat)


def wrist_checks():
    from mathutils.bvhtree import BVHTree

    def tree(obj):
        return BVHTree.FromPolygons([obj.matrix_world @ v.co for v in obj.data.vertices],
                                    [p.vertices[:] for p in obj.data.polygons])

    hand = bpy.data.objects["Proxy_Hand"]
    parts = {obj.name: tree(obj) for obj in bpy.context.scene.objects
             if obj.type == 'MESH' and not obj.name.startswith("Proxy_")}
    results = {}
    labels = {-10: "relaxed", 0: "neutral", 15: "grip", 40: "extended"}
    for degrees in [-10, *range(41)]:
        pose = labels.get(degrees, str(degrees))
        hand.rotation_euler.y = -math.radians(degrees)
        bpy.context.view_layer.update()
        surface = tree(hand)
        hits = [name for name, part in parts.items() if surface.overlap(part)]
        results[pose] = dict(extension_deg=degrees, intersections=hits)
    hand.rotation_euler.y = 0
    bpy.context.view_layer.update()
    return results


def build():
    materials = finish.palette()
    shell, panel = materials["core"], materials["shell"]
    steel, backing = materials["steel"], materials["leather"]
    clay = bc.material("Proxy_Ivory", "EFE6D2", 0, .78)
    solid("Proxy_Forearm", [arm(x) for x in (-65, WRIST)], clay)
    hand = solid("Proxy_Hand", [ellipse(WRIST, *END, -END[1]),
                         ellipse(WRIST+47, 42, 23, -26),
                         ellipse(WRIST+91, 44, 29, -29),
                         ellipse(WRIST+112, 39, 25, -30),
                         ellipse(WRIST+121, 30, 18, -30)], clay, 4)
    bc.set_pivot(hand, metres((WRIST, 0, -END[1])))
    for i, x in enumerate(STRAPS):
        a, b = x-BAND_WIDTH/2, x+BAND_WIDTH/2
        solid(f"Band_{i+1}", [arm(a), arm(b), arm(b, 4), arm(a, 4)], materials["strap"], .7, True)
        buckle(i, x, steel, shell)

    def saddle_section(x):
        _, w, z = arm(x)[0]
        half = min(WIDTH/2, w*.50)
        lower = [(x, y, z*(1-math.sqrt(1-(y/w)**2))) for y in
                 (half*i/6 for i in range(-6, 7))]
        lip = WIDTH/2-2
        return lower + [(x, lip, 4), (x, lip-2, 6), (x, 2-lip, 6), (x, -lip, 4)]

    solid("Saddle", [saddle_section(LENGTH*i/5) for i in range(6)], backing, 1)
    box("MountPlate", (LENGTH/2, 0, 7.5), (LENGTH-18, WIDTH-9, 5), shell, 1.5)
    body = casing(shell, panel, steel)
    bc.set_pivot(body, metres((LENGTH/2, 0, 0)))
    marker("Mount", (LENGTH/2, 0, 0), body)
    marker("RopeExit", (LENGTH, 0, 30), body)
    dock = OVERALL-53
    marker("HookDock", (dock, 0, 30), body)
    profile("Guide", [(LENGTH-8, 11), (LENGTH+2, 12), (LENGTH+11, 17),
                      (dock+7, 17), (dock+10, 22), (LENGTH+6, 22), (LENGTH-8, 26)], 17, steel, 1)
    solid("Fairlead", [ellipse(x, r, r, 30) for x, r in
                       [(LENGTH-3, 8), (LENGTH+2, 8), (LENGTH+4, 6)]], steel, .4)
    braid(LENGTH+3, dock, materials["rope"])
    head = solid("Hook", [ellipse(x, r, r, 30) for x, r in
                          [(dock, 8), (dock+8, 8), (dock+11, 6), (OVERALL-6, 6), (OVERALL, 4)]], steel)
    bc.set_pivot(head, metres((dock, 0, 30)))
    marker("RopeAttachment", (dock, 0, 30), head)
    bpy.context.view_layer.update()
    def attach(obj):
        obj.parent = head
        obj.matrix_parent_inverse = head.matrix_world.inverted()

    attach(bevel(pin("Axle", (OVERALL-7, 0, 30), 9, 15, panel), .7))
    attach(bevel(pin("AxleCap", (OVERALL-7, 0, 30), 5, 16, steel), .5))
    attach(solid("Collar", [ellipse(x, 8.7, 8.7, 30) for x in (dock+2, dock+6)], panel, .5))
    for sign, name in [(1, "Upper"), (-1, "Lower")]:
        arc = [(1, 2), (4, 7), (9, 12), (16, 17), (24, 21), (33, 23.5), (42, 24),
               (38, 21.5), (31, 19), (23, 15), (17, 10), (13, 5), (12, 2)]
        claw = profile(name, [(OVERALL-x, 30+sign*z) for x, z in arc], 9, steel, .6)
        attach(claw)


def preview(folder):
    scene = bpy.context.scene
    scene.render.engine = 'CYCLES'
    scene.cycles.samples = 10
    scene.cycles.use_denoising = True
    scene.render.resolution_percentage = 100
    scene.world = bpy.data.worlds.new("Studio")
    scene.world.color = (.11, .15, .21)
    target = metres((150, 0, -15))

    def place(obj, offset):
        obj.location = target + Vector(offset)
        obj.rotation_euler = (-Vector(offset)).to_track_quat('-Z', 'Y').to_euler()

    for offset, watts in [((-.3, -.45, .6), 10), ((.15, .32, .38), 16), ((.48, -.3, .05), 3)]:
        bpy.ops.object.light_add(type='AREA')
        light = bpy.context.object
        place(light, offset)
        light.data.energy = watts
        light.data.size = .4
    bpy.ops.object.camera_add()
    cam = scene.camera = bpy.context.object
    cam.data.type = 'ORTHO'
    cam.data.clip_start = .01

    def render(name, offset, scale=.49, width=1000, height=480):
        place(cam, offset)
        cam.data.ortho_scale = scale
        scene.render.resolution_x = width
        scene.render.resolution_y = height
        scene.render.filepath = str(folder / (name + '.png'))
        bpy.ops.render.render(write_still=True)

    render("three-quarter", (.22, -1, .5), .46, 1380, 720)
    target = metres((145, 0, 4))
    render("detail", (-.22, -1, .34), .35, 1500, 740)
    scene.cycles.samples = 5
    finish.diagnostic_views(render)
    render("profile", (0, -1, 0))
    hand = bpy.data.objects["Proxy_Hand"]
    for angle in (15, 40):
        hand.rotation_euler.y = -math.radians(angle)
        render(f"wrist-{angle}", (0, -1, 0), .49, 1000, 480)
    hand.rotation_euler.y = 0
    render("reverse", (0, 1, 0))
    target = metres((150, 0, -15))
    render("front", (1, 0, 0), .22, 480, 480)
    render("distance", (0, -1, 0), 216/108, 216, 96)
    # Leave the saved review scene framed for a full-size render.
    place(cam, (.22, -1, .5))
    cam.data.ortho_scale = .46
    scene.render.resolution_x, scene.render.resolution_y = 1380, 720
    scene.render.filepath = "//review-"
    for screen in bpy.data.screens:
        for area in screen.areas:
            if area.type == 'VIEW_3D':
                view = area.spaces.active
                view.region_3d.view_location = target
                view.region_3d.view_distance = .39
                view.region_3d.view_perspective = "ORTHO"
                view.region_3d.view_rotation = cam.rotation_euler.to_quaternion()
                view.overlay.show_overlays = False
                view.shading.type = 'MATERIAL'
                view.shading.studio_light = 'studio.exr'


def main():
    folder = Path(sys.argv[sys.argv.index('--')+1]).resolve()
    if folder.is_relative_to(HERE.parents[1]):
        raise ValueError("Use a fresh review folder outside the repository")
    bc.reset_scene()
    folder.mkdir(parents=True, exist_ok=False)
    build()
    stats = finish.unwrap()
    print("Equipment", stats)
    records = bc.inspect_scene()
    for name in ("Housing", "Hook"):
        print(name, records[name])
    objects = bpy.data.objects
    def bounds(names):
        return [objects[name].matrix_world @ Vector(p) for name in names for p in objects[name].bound_box]

    points = bounds(["Housing", "Crown", "Cheek_1", "Cheek_-1"])
    envelope = [max(axis)-min(axis) for axis in zip(*points)]
    if any(abs(v*1000-mm) > .1 for v, mm in zip(envelope, (LENGTH, WIDTH, HEIGHT))):
        raise ValueError(f"Housing size mismatch {envelope}")
    tip = max(p.x for p in bounds(["Hook", "Upper", "Lower"]))
    length = 1000*(tip-min(p.x for p in bounds(["Housing", "Saddle"])))
    if abs(length-OVERALL) > .1:
        raise ValueError("Overall length mismatch")
    head = objects["Hook"]
    start = head.location.copy()
    for travel in (.1, 0):
        head.location = start + Vector((travel, 0, 0))
        bpy.context.view_layer.update()
        for name in ("Upper", "Lower", "RopeAttachment", "Axle", "AxleCap", "Collar"):
            origin = objects[name].matrix_world.translation
            expected = Vector(records[name]["origin"]) + Vector((travel, 0, 0))
            if (origin-expected).length > .0001:
                raise ValueError(f"Hook movement failed for {name}")
    if (objects["HookDock"].matrix_world.translation-head.location).length > .0001:
        raise ValueError("Hook is not seated")
    gap = min(p.z for p in bounds(["Lower"]))-max(p.z for p in bounds(["Proxy_Hand"]))
    poses = wrist_checks()
    contact = next((p for p in poses.values() if p["intersections"]), None)
    print("First sampled wrist contact:", contact)
    report = dict(cleanup=stats, poses=poses, housing_mm=[v*1000 for v in envelope], blender=bpy.app.version_string, python=sys.version, units="m", objects=records,
                  overall_mm=length, setback_mm=SETBACK, overhang_mm=tip*1000-WRIST,
                  neutral_claw_gap_mm=1000*gap, travel_test_mm=100)
    (folder / "report.json").write_text(json.dumps(report, indent=2), encoding="utf-8")
    preview(folder)
    bpy.ops.wm.save_as_mainfile(filepath=str(folder / "Launcher-Finish.blend"))
    print("Geometry and UV checks passed. Review pose contacts in report.json.", folder)


if __name__ == "__main__":
    main()
