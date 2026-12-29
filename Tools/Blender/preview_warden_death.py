"""Blender 5.2 on v02 WardenActions.blend -- NEW_REVIEW.blend outside Git.
Bake preview-only equipment cues. Preserve the production parent hierarchy.
"""
from bisect import bisect_left
import sys
from pathlib import Path
import bpy
from mathutils import Matrix as M, Vector as V

out = Path(sys.argv[-1]).resolve()
assert not out.exists()
s = bpy.context.scene
o = s.objects
rig = o['SK_IronWarden']
gun = o['Minigun']
belt = o['FeedBelt']
rig.animation_data.action = bpy.data.actions['AN_Warden_Death']
s.frame_end = 106
s.frame_set(1)
links = []
for web in sorted((c for c in belt.children if c.name.startswith('Web')),key=lambda c:c.name):
    suffix = web.name[3:]
    parts = [o[n+suffix] for n in ('Web','Cartridge','Tip','Link')]
    links.append([(c,c.matrix_local.copy()) for c in parts])
assert len(links)*4 == len(belt.children)
anchors = [group[0][1].translation for group in links]
anchors.append(belt.matrix_world.inverted() @ o['Belt inlet'].matrix_world.translation)
lengths = [0]
for a,b in zip(anchors,anchors[1:]):
    lengths.append(lengths[-1]+(a-b).length)

def path(a,b,roll):
    # Redistribute the original links by arc length. As the pack comes
    # down, surplus length moves out to the side instead of under the floor.
    lo,hi = 0,1.4
    for _ in range(14):
        bow = (lo+hi)/2
        p = a + V((-.472*bow,.35*roll,-.57))
        q = b + V((-.317*bow,.20*roll,-.357))
        p.z = max(.085,p.z)
        q.z = max(.085,q.z)
        points = [a]
        dist = [0]
        for j in range(1,97):
            t = j/96
            u = 1-t
            point = u**3*a + 3*u*u*t*p + 3*u*t*t*q + t**3*b
            dist.append(dist[-1]+(points[-1]-point).length)
            points.append(point)
        if dist[-1] < lengths[-1]:
            lo = bow
        else:
            hi = bow
    result = [a]
    for length in lengths[1:-1]:
        d = length*dist[-1]/lengths[-1]
        j = bisect_left(dist,d)
        result.append(points[j-1].lerp(points[j],(d-dist[j-1])/(dist[j]-dist[j-1])))
    return result+[b]

prev = {}
for frame in range(1,107):
    s.frame_set(frame)
    if frame == 89:
        rest = gun.matrix_world.copy()
    if frame >= 89:
        gun.rotation_mode = 'QUATERNION'
        gun.matrix_world = rest
        bpy.context.view_layer.update()
        for prop in ('location','rotation_quaternion'):
            gun.keyframe_insert(prop,frame=frame)
    for key,release in [('Fore-end cradle',68),('Rear grip',89)]:
        shape = o['Face'].data.shape_keys.key_blocks[key]
        shape.value = max(0,min(1,1-(frame-release)/4))
        shape.keyframe_insert('value',frame=frame)
    inv = rig.matrix_world.inverted()
    a,b = [inv @ o[n].matrix_world.translation for n in ('Belt outlet','Belt inlet')]
    t = max(0,min(1,(frame-70)/19))
    local = belt.matrix_world.inverted() @ rig.matrix_world
    pts = [local @ v for v in path(a,b,t*t*(3-2*t))]
    for j,parts in enumerate(links):
        delta = (anchors[j+1]-anchors[j]).rotation_difference(pts[j+1]-pts[j])
        mat = M.Translation(pts[j]) @ delta.to_matrix().to_4x4() @ M.Translation(-anchors[j])
        for c,original in parts:
            c.rotation_mode = 'QUATERNION'
            c.matrix_basis = mat @ original
            if c in prev:
                c.rotation_quaternion.make_compatible(prev[c])
            prev[c] = c.rotation_quaternion.copy()
            for prop in ('location','rotation_quaternion'):
                c.keyframe_insert(prop,frame=frame)
visor = o['Visor']
visor.keyframe_insert('scale',frame=88)
visor.scale = (0,0,0)
visor.keyframe_insert('scale',frame=89)
s.frame_set(1)
bpy.context.preferences.filepaths.file_preview_type = 'NONE'
bpy.ops.wm.save_as_mainfile(filepath=str(out),compress=True)
