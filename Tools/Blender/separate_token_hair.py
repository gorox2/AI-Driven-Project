"""Stage C for the approved Token GLB. Run in an isolated Blender process."""
import hashlib
import json
from pathlib import Path
import sys

import bpy
import numpy as np
from mathutils import Vector
from mathutils.bvhtree import BVHTree as Tree
from mathutils.kdtree import KDTree

sys.dont_write_bytecode = True
sys.path.insert(0, str(Path(__file__).resolve().parent))
from clean_token import audit, SOURCE

# Ordered paths from the approved read-only study, in original GLB import order.
BOUNDARY = [
    24311, 25000, 24791, 25572, 26892, 27794, 28343, 28812, 29863, 30815, 31399, 31717,
    32283, 32819, 33627, 34107, 34629, 35102, 35702, 36727, 36603, 37122, 37127, 38094,
    37645, 37780, 38269, 38328, 39382, 39832, 39983, 39969, 39967, 39720, 40042, 40289,
    40479, 41011, 41332, 41672, 41930, 42165, 42586, 42636, 42683, 42689, 42571, 42341,
    42480, 42378, 42296, 41686, 40736, 40611, 40297, 40203, 40049, 40164, 40090, 39776,
    39948, 40323, 40593, 40856, 40988, 40895, 41004, 40955, 40938, 40173, 39482, 39349,
    38921, 38533, 37924, 37281, 36722, 36355, 35961, 35445, 34991, 34205, 33185, 32605,
    32180, 31294, 30923, 30486, 29712, 29134, 28316, 27553, 26578, 25827, 25290, 25055,
    24234, 24306, 23500, 23045, 22765, 22394, 22247, 22312, 21325, 21381, 21761, 21601,
    21303, 21292, 21470, 21513, 22244, 22137, 22216, 21681, 20402, 20029, 19788, 19414,
    19317, 19396, 19237, 18978, 18835, 18850, 18950, 19096, 19497, 19770, 20087, 20481,
    20631, 21013, 21190, 20752, 20933, 21723, 21826, 22763, 23515
]
HANDLES = [
    [36400, 36326, 36391],
    [30529, 30447, 30347, 30331, 30345, 30457],
    [33951, 33940, 33799, 33809],
    [36465, 36594, 36479, 36126, 35875, 35846, 36223],
    [34163, 34381, 34200],
    [25628, 26151, 26541, 26728, 26839, 26607, 26238, 25804],
    [26182, 26260, 26321, 26654, 26768, 26529],
    [32787, 32827, 32835, 32752],
    [40040, 40121, 40235, 40163],
    [37985, 38459, 38895, 38897, 38620, 38036],
    [24136, 24075, 23649, 23738],
    [26191, 26228, 26178, 26147],
]


def cycle(ids):
    return {tuple(sorted(pair)) for pair in zip(ids, ids[1:] + ids[:1])}


def separate(faces, boundary):
    # Flood only across unmarked edges. Work on triangle IDs, never mesh operators.
    seam = cycle(boundary)
    assert len(seam) == len(set(boundary)) == 141
    incidence = {}
    for i, tri in enumerate(faces.tolist()):
        for edge in cycle(tri):
            incidence.setdefault(edge, []).append(i)
    assert seam <= incidence.keys()
    links = [[] for _ in faces]
    for edge, (a, b) in incidence.items():
        if edge not in seam:
            links[a].append(b)
            links[b].append(a)
    def flood(seed):
        queue = [seed]
        seen = {seed}
        for i in queue:
            for j in links[i]:
                if j not in seen:
                    queue.append(j)
                    seen.add(j)
        return seen
    first = flood(0)
    second = flood(next(i for i in range(len(faces)) if i not in first))
    assert len(first) + len(second) == len(faces)
    body, hair = sorted((first, second), key=len, reverse=True)
    assert len(hair) == 15305
    return np.array(sorted(body)), np.array(sorted(hair))


def interior(v, body, hair, boundary):
    """Fit a disk between the inner head shell and the hair in source mm."""
    origin = np.array([0, 13, 805])
    axis = np.array([0, .65, .76])
    axis /= np.linalg.norm(axis)
    front = np.array([0, -axis[2], axis[1]])
    p = v[boundary] - origin
    theta = np.unwrap(np.arctan2(p[:, 0], p @ front))
    count, rows = len(boundary), 48
    even = np.linspace(theta[0], theta[0] + 2*np.pi, count, endpoint=False)
    even += np.mean(theta - even)
    phi = np.arctan2(p @ axis, np.linalg.norm(p - (p @ axis)[:, None]*axis, axis=1))
    t = np.arange(rows)[:, None] / rows
    angle = theta + (even - theta) * np.minimum(1, t*3)**.75
    elevation = phi*(1-t) + t*np.pi/2
    radial = np.sin(angle)[:, :, None]*[1, 0, 0] + np.cos(angle)[:, :, None]*front
    rays = np.cos(elevation)[:, :, None]*radial + np.sin(elevation)[:, :, None]*axis
    rays = np.vstack((rays.reshape(-1, 3), axis))

    def distances(faces):
        tree = Tree.FromPolygons(v.tolist(), faces.tolist(), all_triangles=True)
        result = []
        for ray in rays:
            hit = tree.ray_cast(origin + ray*250, -ray, 250)
            result.append(0 if hit[0] is None else 250-hit[3])
        return np.array(result)

    def smooth(x):
        grid = x[:-1].reshape(rows, count)
        out = .25*sum(np.roll(grid, i, axis=j) for i in (-1, 1) for j in (0, 1))
        out[0] = grid[0]
        out[-1] += .25*(x[-1]-grid[0])
        return np.r_[out.flatten(), grid[-1].mean()]

    lo, hi = distances(body), distances(hair)
    valid = (hi > lo) & (lo > 30)
    radius = np.where(valid, lo*.48 + hi*.52, 94.)
    radius[:count] = np.linalg.norm(p, axis=1)
    for _ in range(130):
        radius = .3*radius + .7*smooth(radius)
        limit = np.clip(radius, lo+.38*(hi-lo), hi-.26*(hi-lo))
        radius[count:] = np.where(valid, limit, radius)[count:]
    xyz = origin + radius[:, None]*rays
    xyz[:count] = v[boundary]
    target = xyz.copy()
    row, sector = np.divmod(np.arange(len(radius)), count)
    for _ in range(7):
        for j in range(3):
            xyz[:, j] = smooth(xyz[:, j])
        xyz += np.minimum(.1, row**2*.00075)[:, None]*(target-xyz)
    # Clear the undercut below loop 11. Zero weight on the original boundary.
    bias = np.exp(-((sector-96)/4)**2-(row/6)**2)*np.minimum(1, row/2)
    xyz[:, 1] -= 15*bias
    xyz[:, 2] -= 3*bias
    assert np.array_equal(xyz[:count], v[boundary])
    tris = []
    for r in range(rows):
        for k in range(count):
            i, j = r*count+k, r*count+(k+1)%count
            if r < rows-1:
                tris.extend([(i, j, i+count), (j, j+count, i+count)])
            else:
                tris.append((i, j, rows*count))
    return xyz, np.array(tris)


def read(obj):
    return (np.array([tuple(obj.matrix_world @ p.co) for p in obj.data.vertices]),
            np.array([tuple(t.vertices) for t in obj.data.polygons]))


def main():
    source, restored, folder = map(Path, sys.argv[sys.argv.index('--')+1:])
    assert hashlib.sha256(source.read_bytes()).hexdigest() == SOURCE
    folder.mkdir(exist_ok=False)
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.gltf(filepath=str(source))
    original, = bpy.context.scene.objects
    src, sf = read(original)
    src *= 1000
    src_body, src_hair = separate(sf, BOUNDARY)
    cap, tris = interior(src, sf[src_body], sf[src_hair], BOUNDARY)

    bpy.ops.wm.open_mainfile(filepath=str(restored), load_ui=False)
    model, = bpy.context.scene.objects
    v, f = read(model)
    assert len(f) == 122936
    # Recover uniform normalization from matching crown samples.
    upper = np.argsort(src[:, 2])[-100:]
    restored_upper = np.argsort(v[:, 2])[-100:]
    scale = np.ptp(v[restored_upper, 2])/np.ptp(src[upper, 2])
    shift = (v[restored_upper] - src[upper]*scale).mean(0)
    kd = KDTree(len(v))
    for i, point in enumerate(v):
        kd.insert(point, i)
    kd.balance()

    def match(path):
        matches = [kd.find(src[i]*scale + shift) for i in path]
        assert max(hit[2] for hit in matches) < .000005
        return [hit[1] for hit in matches]

    boundary = match(BOUNDARY)
    handles = [match(p) for p in HANDLES]
    body, hair = separate(f, boundary)
    assert not set(boundary).intersection(sum(handles, []))
    cap = cap*scale + shift
    k = len(boundary)
    cap[:k] = v[boundary]
    normals = np.array([tuple(p.normal) for p in model.data.vertices])
    # Give the hair underside a small clearance away from the sealed scalp.
    a, b, c = cap[tris].transpose(1, 0, 2)
    normal = np.zeros_like(cap)
    # Equal face weighting keeps tiny rim triangles from being overwhelmed
    # by larger neighbors when the hairline turns at the temples.
    unit = np.cross(b-a, c-a)
    unit /= np.linalg.norm(unit, axis=1)[:, None]
    for col in tris.T:
        np.add.at(normal, col, unit)
    normal /= np.linalg.norm(normal, axis=1)[:, None]
    for _ in range(12):
        cosine = (normal[tris] * unit[:, None, :]).sum(axis=2)
        bad, corners = np.where((cosine < .2) & (tris >= k))
        if not len(bad):
            break
        np.add.at(normal, tris[bad, corners], .22*unit[bad])
        normal /= np.linalg.norm(normal, axis=1)[:, None]
    assert not len(bad)
    if normal[-1, 2] < 0:
        normal *= -1

    def build(name, ids, gap):
        outer = f[ids]
        used, inverse = np.unique(outer.flatten(), return_inverse=True)
        dest = np.full(len(v), -1)
        dest[used] = np.arange(len(used))
        taper = np.minimum(1., (np.arange(k, len(cap)) // k / 5.)**2)
        inside = cap[k:] + (gap*taper[:, None])*normal[k:]
        coords = np.vstack((v[used], inside))
        lookup = np.r_[dest[boundary], np.arange(len(used), len(coords))]
        fill = lookup[tris]
        if any((boundary[0], boundary[1]) in zip(t, t[1:]+t[:1]) for t in outer.tolist()):
            fill = fill[:, ::-1]
        mesh = bpy.data.meshes.new(name)
        mesh.from_pydata(coords.tolist(), [], np.vstack((inverse.reshape(-1, 3), fill)).tolist())
        mesh.update()
        obj = bpy.data.objects.new(name, mesh)
        bpy.context.scene.collection.objects.link(obj)
        obj.vertex_groups.new(name='Approved hairline').add(dest[boundary].tolist(), 1., 'REPLACE')
        obj.vertex_groups.new(name='Hidden interior').add(list(range(len(used), len(coords))), 1., 'REPLACE')
        for poly in mesh.polygons:
            poly.use_smooth = True
        # Preserve smooth shading at the duplicate rim using the unsplit normals.
        mesh.normals_split_custom_set_from_vertices(np.vstack((normals[used], np.zeros_like(inside))).tolist())
        return obj

    model.name = 'Pre-split reference'
    parts = [build('Token_Body', body, 0), build('Token_Hair', hair, .00015)]
    bpy.data.objects.remove(model, do_unlink=True)
    bpy.context.view_layer.update()
    bpy.context.view_layer.objects.active = parts[0]
    bpy.context.preferences.filepaths.file_preview_type = 'NONE'
    out = folder/'Token-Stage-C.blend'
    bpy.ops.wm.save_as_mainfile(filepath=str(out))
    bpy.ops.wm.open_mainfile(filepath=str(out), load_ui=False)
    info = {}
    trees = []
    mapped = []
    for name, ids in [('Token_Body', body), ('Token_Hair', hair)]:
        ob = bpy.data.objects[name]
        coords, faces = read(ob)
        used = np.unique(f[ids])
        assert np.array_equal(coords[:len(used)], v[used])
        assert np.array_equal(used[faces[:len(ids)]], f[ids])
        check = audit(ob)
        assert check['euler'] == -10 and check['volume'] > 0
        assert not any(check[x] for x in ('bad_edges','bad_vertices','zero_area','overlaps'))
        edges = {tuple(sorted(used[list(e.vertices)])) for e in ob.data.edges if max(e.vertices)<len(used)}
        check['handles'] = [i+1 for i, p in enumerate(handles) if cycle(p) <= edges]
        check['original_triangles'] = len(ids)
        info[name] = check
        trees.append(Tree.FromPolygons(coords.tolist(), faces.tolist(), all_triangles=True))
        mapped.append(np.r_[used, np.full(len(coords)-len(used), -1)][faces])
    print(info, flush=True)
    assert sorted(sum((q['handles'] for q in info.values()), [])) == list(range(1,13))
    rim = set(boundary)
    conflicts = [(i,j) for i,j in trees[0].overlap(trees[1])
                 if not rim.intersection(mapped[0][i],mapped[1][j])]
    print('Off-rim contacts',len(conflicts),conflicts[:8])
    assert not conflicts
    (folder/'checks.json').write_text(json.dumps(info, indent=2))


if __name__ == '__main__':
    main()
