"""HA04-09 neutral and temporary left-side pose checks. No rig or skin weights."""
import bpy, numpy as np, sys, math
from pathlib import Path
from mathutils import Vector
from mathutils.bvhtree import BVHTree
sys.dont_write_bytecode = True
sys.path.insert(0, str(Path(__file__).resolve().parent))
assert bpy.app.background
w = Path(sys.argv[sys.argv.index('--') + 1])
w.mkdir(parents=True, exist_ok=False)
from clean_token import audit
s = bpy.context.scene
b, h = [bpy.data.objects[n] for n in ('Token_Body', 'Token_Hair')]

def validate(obj):
    """Check closed, connected parts in the saved A-pose before any deformations."""
    assert not obj.modifiers and obj.type == 'MESH' and (obj.parent is None)
    assert tuple(obj.scale) == (1, 1, 1) and obj.location.length < 1e-06 and (obj.rotation_euler.to_quaternion().angle < 1e-06)
    info = audit(obj)
    assert info['euler'] == 2 and info['volume'] > 0
    assert not any((info[key] for key in ['bad_edges', 'bad_vertices', 'zero_area', 'overlaps']))
    m = obj.data
    links = [set() for v in m.vertices]
    for e in m.edges:
        i, j = e.vertices
        links[i].add(j)
        links[j].add(i)
    queue = [0]
    seen = {0}
    for i in queue:
        queue.extend(links[i] - seen)
        seen.update(links[i])
    assert len(seen) == len(links)
    m.calc_loop_triangles()
    triangles = [{tuple(m.vertices[i].co) for i in t.vertices} for t in m.loop_triangles]
    tree = BVHTree.FromPolygons([v.co for v in m.vertices], [t.vertices[:] for t in m.loop_triangles], all_triangles=True)
    return (tree, triangles)
assert len(s.objects) == 2
tb, body_faces = validate(b)
th, hair_faces = validate(h)
assert all((body_faces[i] & hair_faces[j] for i, j in tb.overlap(th)))
assert len({tuple(v.co) for v in b.data.vertices} & {tuple(v.co) for v in h.data.vertices}) == 141
height = max((v.co.z for v in h.data.vertices))
total = len(body_faces) + len(hair_faces)
print('Height', height, 'triangles', total)
assert abs(height - 1.8) < 0.005 and total < 122688
assert all((abs(min((v.co.z for v in b.data.vertices if v.co.x * k > 0))) < 1e-06 for k in (-1, 1)))
print('ground', [min((v.co.z for v in b.data.vertices if v.co.x * k > 0)) for k in [-1, 1]])
p = np.array([tuple(v.co) for v in b.data.vertices]) * 1000
b.data.calc_loop_triangles()
f = np.array([tuple(t.vertices) for t in b.data.loop_triangles])
adj = [set() for _ in p]
for e in b.data.edges:
    i, j = e.vertices
    adj[i].add(j)
    adj[j].add(i)

def overhead(q):
    """Incremental shoulder rotation and lift in mm. Keep the distal hand rigid."""
    X, Y, Z = p.T
    X = X.copy()
    Z = Z.copy()
    for step in range(96):
        factor = np.clip((X - 132) / 114, 0, 1) * np.clip((Z - 1155) / 161 + (X - 233) / 93, 0, 1)
        factor[p[:, 0] > 338] = 1
        angle = factor * np.radians(130 / 96)
        u = X - 200
        v = Z - 1403
        X = 200 + u * np.cos(angle) - v * np.sin(angle)
        Z = 1403 + u * np.sin(angle) + v * np.cos(angle) + factor * 0.31
    q[:, 0] = X
    q[:, 2] = Z
    return

def unit(a):
    return np.array(a) / np.linalg.norm(a)

def bend(q, c, d, axis, degrees, start, end, radius, digit=False):
    """Use a connected region to avoid moving adjacent limbs in the same plane."""
    c = np.array(c)
    d = unit(d)
    a = unit(axis)
    x = p - c
    l = x @ d
    radial = np.linalg.norm(x - l[:, None] * d, axis=1)
    allowed = (l > start) & ((radial < radius) | (l > end + 10))
    if digit:
        allowed = (l > start) & (radial < radius)
    seed = np.argmin(np.linalg.norm(x - d * end, axis=1) + 1000000.0 * ~allowed)
    queue = [seed]
    use = {seed}
    for i in queue:
        for j in adj[i]:
            if allowed[j] and j not in use:
                use.add(j)
                queue.append(j)
    ids = np.array(queue)
    t = np.clip((l[ids] - start) / (end - start), 0.0, 1.0)[:, None]
    if digit:
        t = np.clip((l[ids] + 5) / 29, 0.0, 1.0)[:, None]
    angle = np.radians(degrees) * t
    u = x[ids]
    q[ids] = c + u * np.cos(angle) + np.cross(a, u) * np.sin(angle) + (u @ a)[:, None] * a * (1 - np.cos(angle))
    return len(ids)

def areas(x):
    a, b, c = x[f].transpose(1, 0, 2)
    return np.linalg.norm(np.cross(b - a, c - a), axis=1)

def pose(kind):
    q = p.copy()
    if kind == 'knee':
        bend(q, [135, 60, 477], [0, 0.22, -1], [1, 0, 0], 90, -107, 108, 120)
    if kind == 'elbow':
        bend(q, [336, 42, 1205], [0.68, -0.34, -0.73], [-0.73, 0, -0.68], 90, -89, 85, 98)
    if kind == 'reach':
        overhead(q)
    if kind == 'grip':
        for x, y, z, dx in [(413, -68, 923, 0.45), (447, -79, 901, 0), (475, -79, 900, -0.13), (503, -78, 900, -0.3), (525, -68, 914, -0.52)]:
            d = unit([-dx, -0.33, -1])
            bend(q, [x, y, z], d, np.cross(d, [0.72 if x == 413 else 0, 1, -0.33]), 37 if x == 413 else 64, -6, 36, 19, digit=True)
    t = BVHTree.FromPolygons(q * 0.001, f, all_triangles=True)
    pairs = [(i, j) for i, j in t.overlap(t) if i < j and (not set(f[i]) & set(f[j]))]
    print(kind, 'moved', sum(np.linalg.norm(q - p, axis=1) > 0.01), 'overlaps', len(pairs), 'min area ratio', min(areas(q) / areas(p)), 'bounds', q.min(0), q.max(0))
    if pairs:
        print('problem', np.unique(np.round(p[f[np.array(pairs)[:, 0]]].mean(1), -1), axis=0)[:6])
    assert not pairs and min(areas(q)) > 1e-07
    assert np.max(np.linalg.norm(q - p, axis=1)) > 10
    assert all((set(map(tuple, (q[f[i]] * 0.001).astype('f'))) & hair_faces[j] for i, j in t.overlap(th)))
    return q

# Work on a disposable mesh in the background session. Never save the scene.
s.render.engine = 'BLENDER_WORKBENCH'
d = s.display.shading
d.light = 'STUDIO'
d.color_type = 'SINGLE'
d.single_color = (0.65, 0.7, 0.77)
d.show_cavity = True
d.cavity_type = 'BOTH'
d.show_shadows = False
d.show_specular_highlight = False
s.display.render_aa = '16'
s.world = bpy.data.worlds.new('Review')
s.world.color = (0.022, 0.034, 0.05)
bpy.ops.object.camera_add()
s.camera = cam = bpy.context.object
cam.data.type = 'ORTHO'

def shot(name, deg, ctr, width, x, y):
    t = math.radians(deg)
    cam.location = Vector(ctr) + Vector((4 * math.sin(t), -4 * math.cos(t), 0))
    cam.rotation_euler = (Vector(ctr) - cam.location).to_track_quat('-Z', 'Y').to_euler()
    cam.data.ortho_scale = width
    s.render.resolution_x = x
    s.render.resolution_y = y
    s.render.resolution_percentage = 100
    s.render.filepath = str(w / (name + '.png'))
    bpy.ops.render.render(write_still=True)
for o in (b, h):
    o.hide_render = False
b.data = b.data.copy()
bpy.context.view_layer.objects.active = b
bpy.ops.mesh.customdata_custom_splitnormals_clear()
for kind, ang, c, scale in [('reach', 0, (0.08, 0, 1.39), 1.49), ('elbow', 55, (0.3, -0.08, 1.24), 0.68), ('grip', 65, (0.47, -0.06, 0.94), 0.205), ('knee', 90, (0.14, 0.22, 0.45), 0.8)]:
    q = pose(kind)
    b.data.vertices.foreach_set('co', (q * 0.001).astype('f').ravel())
    b.data.update()
    shot(kind, ang, c, scale, 540, 540)
b.data.vertices.foreach_set('co', (p * 0.001).astype('f').ravel())
b.data.update()

# Highlight the quad bands. Transition triangles are omitted.
curve = bpy.data.curves.new('Joint loops', 'CURVE')
curve.dimensions = '3D'
curve.bevel_depth = 0.00047
curve.bevel_resolution = 0
lines = bpy.data.objects.new('Loops', curve)
s.collection.objects.link(lines)
lines.color = (0.01, 0.13, 0.17, 1)
d.color_type = 'OBJECT'
b.color = h.color = (0.63, 0.7, 0.74, 1)
for e in {key for poly in b.data.polygons if len(poly.vertices) == 4 for key in poly.edge_keys}:
    sp = curve.splines.new('POLY')
    sp.points.add(1)
    for pt, i in zip(sp.points, e):
        pt.co = (*b.data.vertices[i].co, 1)
shot('arm-loops', 0, (0.348, 0, 1.17), 0.66, 750, 810)
shot('leg-loops', 0, (0, 0, 0.64), 0.68, 650, 650)
curve.bevel_depth = 0.00025
shot('hand-loops', 0, (0.47, 0, 0.94), 0.215, 570, 570)
