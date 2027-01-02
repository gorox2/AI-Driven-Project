"""Blender 5.2.2, background --factory-startup -P this_file -- NEW_DIRECTORY.
Produces an editable static bracing study. Coordinates in soldier bind units
until the final uniform scale. Local -Y is forward and Z is up.
"""
import math
import sys
from pathlib import Path

import bpy
from mathutils import Matrix, Quaternion as Q, Vector as V

out = Path(sys.argv[-1]).resolve()
out.mkdir(exist_ok=False)
base = Path(__file__).resolve().parents[2] / 'ArtSource/Characters/Soldier/Blender/v03/RifleFit03/Rifle.blend'
bpy.ops.wm.open_mainfile(filepath=str(base), use_scripts=False)
scene = bpy.context.scene
scene.frame_set(26)
rig = scene.objects['SK_Soldier']
rig.name = 'SK_IronWarden'
B = rig.pose.bones
update = bpy.context.view_layer.update
for obj in list(scene.objects):
    if obj.name not in (rig.name, 'Uniform', 'Harness', 'Face', 'Eyes'):
        bpy.data.objects.remove(obj, do_unlink=True)
for data in (rig, scene.objects['Face'].data.shape_keys):
    data.animation_data_clear()
for action in list(bpy.data.actions):
    bpy.data.actions.remove(action)
update()


def surface(name, color, metal=.55, rough=.38):
    m = bpy.data.materials.new(name)
    m.diffuse_color = (*color, 1)
    p = m.node_tree.nodes.get('Principled BSDF')
    p.inputs['Base Color'].default_value = m.diffuse_color
    p.inputs['Metallic'].default_value = metal
    p.inputs['Roughness'].default_value = rough
    return m


steel = surface('Warden | blued steel', (.012, .016, .021), .48, .49)
edge = surface('Warden | brushed edges', (.043, .052, .064), .57, .42)
dark = surface('Warden | black oxide', (.005, .007, .009), .33, .56)
rubber = surface('Warden | rubber', (.003, .004, .005), .05, .68)
brass = surface('Feed | tarnished brass', (.38, .215, .072), .62)
red = bpy.data.materials['Crimson']
glass = surface('Visor | live', (.366, .027, .04), .18, .21)
shader = glass.node_tree.nodes.get('Principled BSDF')
shader.inputs['Emission Color'].default_value = glass.diffuse_color
shader.inputs['Emission Strength'].default_value = 1.15


def empty(name, parent, xyz):
    o = bpy.data.objects.new(name, None)
    scene.collection.objects.link(o)
    o.empty_display_size = .032
    o.parent = parent
    o.location = xyz
    return o


def mount(name, bone, point, posed=False):
    o = empty(name, rig, (0, 0, 0))
    o.parent_type = 'BONE'
    o.parent_bone = bone
    update()
    transform = Matrix.Translation(point)
    if not posed:
        transform = B[bone].matrix @ B[bone].bone.matrix_local.inverted() @ transform
    o.matrix_world = transform
    update()
    return o


def mesh(name, verts, faces, mat, bevel=0):
    data = bpy.data.meshes.new(name)
    data.from_pydata(verts, [], faces)
    obj = bpy.data.objects.new(name, data)
    scene.collection.objects.link(obj)
    obj.parent = group
    data.materials.append(mat)
    if bevel:
        mod = obj.modifiers.new('Edge light', 'BEVEL')
        mod.width = bevel
        rounded = name in {'Enclosed shell', 'Faceplate', 'Brow', 'Breastplate',
                           'Spaulder', 'Pauldron rim', 'Padded cuirass', 'Greave'}
        mod.segments = 1 if rounded or group.name in ('Minigun','BarrelAssembly') else 2
        mod.harden_normals = not rounded
        if rounded:
            mod.limit_method = 'ANGLE'
            mod.angle_limit = math.radians(57)
            sub = obj.modifiers.new('Forged curvature', 'SUBSURF')
            sub.levels = sub.render_levels = 1
            for face in data.polygons:
                face.use_smooth = True
    return obj


def loft(name, rows, mat, bevel=.004, n=12):
    # Height, half-width, half-depth, fore/aft offset
    verts = []
    for z, w, d, y in rows:
        for i in range(n):
            a = (i+.5)*math.tau/n
            verts.append((w*math.sin(a), y-d*math.cos(a), z))
    faces = [tuple(reversed(range(n))), tuple(range(len(verts)-n, len(verts)))]
    for j in range(0, len(verts)-n, n):
        for i in range(n):
            a, b = j+i, j+(i+1)%n
            faces.append((a,b,b+n,a+n))
    obj = mesh(name, verts, faces, mat, bevel)
    if n >= 10:
        for face in obj.data.polygons[2:]:
            face.use_smooth = True
    return obj


def box(name, pos, size, mat, bevel=.005, tilt=0):
    x,y,z = (v/2 for v in size)
    verts = [(a*x,b*y,c*z) for c in (-1,1) for a,b in ((-1,-1),(1,-1),(1,1),(-1,1))]
    obj = mesh(name, verts, [(3,2,1,0),(4,5,6,7),(0,1,5,4),(1,2,6,5),
                             (2,3,7,6),(3,0,4,7)], mat, bevel)
    obj.location = pos
    obj.rotation_euler.y = tilt
    return obj


def rod(name, start, end, r, mat, n=10, bevel=0):
    v = V(end)-V(start)
    obj = loft(name, [(0,r,r,0),(v.length,r,r,0)], mat, bevel, n)
    obj.location = start
    obj.rotation_euler = v.to_track_quat('Z','Y').to_euler()
    return obj


def insignia(pos, size, side=0):
    # T08-C master split hexagon, scaled for each plate.
    for sign in (-1,1,0):
        pts = ([(sign*x,z) for x,z in ((.14,.51),(.43,.51),(.76,0),(.43,-.51),(.14,-.51),(.48,0))]
               if sign else [(0,.23),(.23,0),(0,-.23),(-.23,0)])
        verts = [V(pos)+V((0,side*x,z) if side else (x,0,z))*size for x,z in pts]
        order = list(range(len(pts)))
        mesh('Split hexagon', verts, [order if sign==-1 else order[::-1]], red)


# Retain the original staggered legs and hand shapes. Solve the two arms
# with the same pole-vector construction as the soldier fitting studies.
def reach(side, target, pole, roll):
    up, low, hand, grip = [B[k+'_'+side] for k in ('upperarm','lowerarm','hand','Grip')]
    direction = (grip.head-hand.head).normalized()
    rot = Q(direction, roll) @ hand.matrix.to_quaternion() @ hand.bone.matrix_local.to_quaternion().inverted()
    line = V(target)-rot@(grip.bone.head_local-hand.bone.head_local)-up.head
    axis = line.normalized()
    normal = (V(pole)-axis*axis.dot(V(pole))).normalized()
    d = (up.length**2-low.length**2+line.length_squared)/(2*line.length)
    elbow = axis*d+normal*math.sqrt(max(0,up.length**2-d*d))
    for p, dest in ((up,elbow),(low,line-elbow),(hand,None)):
        q = rot if dest is None else (p.bone.tail_local-p.bone.head_local).rotation_difference(dest)
        p.matrix = Matrix.Translation(p.head) @ q.to_matrix().to_4x4() @ p.bone.matrix_local.to_3x3().to_4x4()
        update()
    print(side, 'grip error mm', (grip.head-V(target)).length*1000)
    assert (grip.head-V(target)).length < .0001


rear = (-.193,-.324,1.171)
support = (.018,-.54,1.19)
reach('r', rear, (-1,0,-.75), 0)
reach('l', support, (1,0,-.5), math.pi)
group = helmet = mount('Helmet','Head',(0,0,1.66))
loft('Enclosed shell',[(-.135,.107,.142,-.011),(-.04,.139,.163,-.006),
     (.085,.145,.16,0),(.143,.104,.122,0),(.164,.061,.081,0)],steel)
loft('Faceplate',[(-.125,.086,.077,-.102),(-.044,.136,.09,-.092),
     (.055,.133,.088,-.091)], dark)
loft('Brow',[ (.037,.159,.192,-.009),(.065,.151,.18,-.006)],steel)
box('Jaw',(0,-.171,-.079),(.13,.054,.094),steel,.019)
for i in range(3):
    box('Intake',(0,-.199,-.101+i*.021),(.078,.005,.009),rubber,.002)
for s in (-1,1):
    rod('Temple',(s*.11,0,-.017),(s*.149,0,-.017),.064,dark,12,.005)
    rod('Temple cap',(s*.146,0,-.017),(s*.155,0,-.017),.045,steel)
    rod('Fastener',(s*.154,0,-.017),(s*.163,0,-.017),.017,edge,6)
    box('Cheek',(s*.094,-.124,-.064),(.044,.087,.098),steel,.013,-s*.27)
insignia((0,-.155,.089),.037)
group = empty('Visor',helmet,(0,0,0))
loft('Crimson slit',[(-.012,.134,.101,-.093),(.009,.136,.101,-.093)],glass,.002,16)

group = mount('Underplate','spine_03',(0,0,1.36))
loft('Padded cuirass',[(-.132,.166,.174,.003),(.014,.219,.196,.017),
    (.123,.192,.156,.024),(.164,.127,.133,.019)],dark)
loft('Neck seal',[(.11,.156,.15,.015),(.177,.147,.145,.008)],rubber)
for i in range(3):
    box('Harness rib',(0,-.169,-.057+i*.051),(.208,.037,.035),steel,.008)
group = chest = mount('Chest','spine_03',(0,0,1.36))
loft('Breastplate',[(-.156,.165,.102,-.116),(-.016,.254,.14,-.114),
    (.094,.238,.122,-.091),(.163,.147,.085,-.065)],steel,.009,8)
box('Central boss',(0,-.242,-.014),(.151,.022,.134),dark,.01)
insignia((0,-.255,-.014),.084)
plates = [chest]
for s in (-1,1):
    for z in (-.069,.036):
        rod('Stud',(s*.12,-.183,z),(s*.12,-.222,z),.012,edge,6)
    box('Chevron',(s*.128,-.184,.085),(.104,.021,.024),red,.004,-s*.32)
group = pack = mount('Pack','spine_03',(0,.254,1.337))
box('Ammo case',(0,0,0),(.392,.219,.492),dark,.034)
box('Lid',(0,0,.198),(.409,.237,.113),steel,.022)
box('Back panel',(0,.107,-.014),(.315,.041,.308),steel,.014)
for i in range(5):
    box('Vent',(0,.13,.04-i*.029),(.225,.008,.014),dark,.003)
for s in (-1,1):
    box('Band',(s*.149,0,-.02),(.034,.259,.471),edge,.007)
    box('Latch',(s*.194,0,.123),(.036,.126,.055),red)
    box('Armored side',(s*.193,0,-.037),(.029,.167,.205),steel,.009)
box('Feed port',(-.203,0,-.141),(.095,.15,.11),rubber,.012)
port = empty('Belt outlet',pack,(-.249,0,-.141))
for s,side in ((-1,'r'),(1,'l')):
    group = mount('Shoulder'+side.upper(),'upperarm_'+side,(s*.224,.054,1.431))
    plates.append(group)
    loft('Spaulder',[(-.115,.141,.162,0),(-.04,.164,.184,0),
        (.081,.143,.166,0),(.129,.087,.105,0)],steel,.006,8)
    loft('Pauldron rim',[(-.12,.148,.17,0),(-.094,.157,.181,0)],edge,.004,8)
    box('Badge inset',(s*.145,0,0),(.031,.149,.129),dark,.012)
    insignia((s*.162,0,0),.081,s)
    for y in (-.093,.093):
        rod('Bolt',(s*.1,y,0),(s*.142,y,0),.014,edge,6)
    group = mount('Bracer '+side,'lowerarm_'+side,B['lowerarm_'+side].bone.head_local)
    v = B['hand_'+side].bone.head_local-B['lowerarm_'+side].bone.head_local
    rod('Cuff',v*.35,v*.8,.077,dark,10,.006)
    rod('Binding',v*.72,v*.81,.081,steel)
    # Two curved shells per thigh, split at the sides for knee and hip flexion.
    group = mount('Thigh '+side,'thigh_'+side,(s*.116,-.008,.72))
    plates.append(group)
    for z,r in ((-.063,.115),(.069,.124)):
        band = loft('Retention band', [(z-.017,r*.95,r,.001),(z+.017,r*.95,r,.001)],
                    rubber,.003,16)
        band.location.x = -s*z*.11
        box('Buckle',(s*(r*.95-z*.11),0,z),(.021,.068,.043),edge,.006)
    for facing in (-1,1):
        verts, faces = [], []
        for row,(z,w,d) in enumerate([(-.117,.104,.134),(-.07,.117,.142),
                                      (.068,.124,.155),(.115,.119,.159)]):
            for j in range(13):
                a = (j-6)*.22
                trim = max(0,abs(j-6)-4)*.015
                height = z + (trim if row==0 else -trim if row==3 else 0)
                verts.append((-facing*w*math.sin(a)-s*z*.11,
                              facing*d*math.cos(a)+z*.11-.006, height))
                if row and j:
                    k = row*13+j
                    faces.append((k-14,k-13,k,k-1))
        shell = mesh('Front thigh' if facing<0 else 'Rear thigh',verts,faces,steel)
        for face in shell.data.polygons:
            face.use_smooth = True
        solid = shell.modifiers.new('Plate thickness','SOLIDIFY')
        solid.thickness = .015
        rim = shell.modifiers.new('Rolled edge','BEVEL')
        rim.width = .005
        rim.segments = 2
        rim.harden_normals = True
    group = mount('Knee '+side,'calf_'+side,B['calf_'+side].bone.head_local)
    box('Kneecap',(0,-.081,-.028),(.149,.086,.178),steel,.028)
    guard = loft('Greave',[(-.329,.065,.076,.055),(-.171,.09,.096,.031),
                (-.07,.088,.105,.006)],dark,.005,10)
    guard.rotation_euler.y = -s*.059
    box('Shin guard',(s*.012,-.048,-.19),(.12,.061,.231),steel,.017).rotation_euler.x = .24
    rod('Boot band',(s*.018,.05,-.32),(s*.018,.056,-.288),.079,steel,10,.004)
    box('Knee ridge',(0,-.126,-.027),(.103,.01,.027),edge)


origin = V((-.103,-.484,1.013))
group = gun = mount('Minigun','hand_r',origin,True)
for name, pos in [('RearGrip',rear),('SupportGrip',support)]:
    empty(name, gun, V(pos)-origin)
box('Receiver',(0,0,0),(.279,.428,.24),steel,.033)
box('Breech',(0,.199,0),(.231,.124,.182),dark,.026)
box('Top rail',(0,0,.116),(.172,.365,.052),dark,.009)
box('Drive',(-.142,.002,0),(.05,.294,.151),dark,.014)
for i in range(6):
    box('Cooling fin',(-.168,.096-i*.04,.01),(.01,.017,.104),steel,.002,.21)
for side in (-1,1):
    for y in (-.167,.156):
        box('Brace',(side*.131,y,0),(.032,.04,.189),edge,.005)
box('Index stripe',(-.15,-.11,.002),(.017,.037,.146),red)
point = V(rear)-origin+V((.014,0,0))
rod('Rear handle',point+V((0,.018,-.094)),point+V((0,-.014,.065)),.022,rubber)
box('Trigger cap', point+V((0,-.014,.063)),(.055,.065,.019),steel)
for point in (V(support)-origin,):
    for s in (-1,1):
        p = point+V((0,s*.081,0))
        rod('Handle post',p,(p.x,p.y,.081),.019,steel)
    rod('Handle',point-V((0,.09,0)),point+V((0,.09,0)),.023,rubber)
rod('Stator',(0,-.166,0),(0,-.272,0),.145,dark,16,.006)
rod('Stator lip',(0,-.249,0),(0,-.274,0),.15,edge,16,.003)
inlet = empty('Belt inlet',gun,(-.144,.176,-.012))
box('Feed gate',inlet.location,(.086,.132,.109),steel,.012)
group = rotor = empty('BarrelAssembly',gun,(0,-.274,0))
empty('Muzzle',gun,(0,-.986,0))
rod('Spindle',(0,0,0),(0,-.64,0),.034,dark)
for i in range(6):
    a = i*math.tau/6
    x,z = .077*math.cos(a),.077*math.sin(a)
    rod('Barrel',(x,0,z),(x,-.711,z),.026,steel,12,.002)
    rod('Crown',(x,-.683,z),(x,-.711,z),.029,edge,12)
    rod('Bore',(x,-.711,z),(x,-.712,z),.019,rubber,12)
for y in (-.052,-.394,-.62):
    rod('Rotor collar',(0,y,0),(0,y-.05,0),.119,dark,16,.004)
    rod('Steel ring',(0,y-.031,0),(0,y-.045,0),.122,edge,16)
update()
# Fixed curved belt for the static brace. Endpoints are separate sockets.
group = belt = mount('FeedBelt','spine_03',port.matrix_world.translation,True)
a = port.matrix_world.translation
b = inlet.matrix_world.translation
p = V((-.573,a.y,.688))
q = V((-.564,b.y,.643))


def curve(t):
    u = 1-t
    return u**3*a+3*u*u*t*p+3*u*t*t*q+t**3*b-a


# Space the fixed links by arc length to keep them together at the outlet.
steps = [0]
for i in range(1,501):
    if (curve(i/500)-curve(steps[-1])).length >= .039:
        steps.append(i/500)
steps[-1] = 1
for start,end in zip(steps,steps[1:]):
    t = (start+end)/2
    tangent = (curve(t+.001)-curve(t-.001)).normalized()
    cross = (V((0,1,0))-tangent*tangent.y).normalized()
    center = curve(t)
    rod('Cartridge',center-cross*.056,center+cross*.049,.018,brass,8)
    rod('Link',center-cross*.027,center+cross*.024,.022,dark,8)
    rod('Tip',center-cross*.071,center-cross*.056,.013,steel,8)
    rod('Web',curve(start),curve(end),.02,rubber,6)

# A single visibility toggle preserves the five independent bone mounts.
armor = bpy.data.collections.new('Detachable armor')
scene.collection.children.link(armor)
for mount_root in plates:
    for part in [mount_root, *mount_root.children_recursive]:
        armor.objects.link(part)
        scene.collection.objects.unlink(part)

# Measure the evaluated crown because subdivision slightly lowers its top.
rig.data.pose_position = 'REST'
update()
shell = bpy.data.objects['Enclosed shell'].evaluated_get(bpy.context.evaluated_depsgraph_get())
height = max((shell.matrix_world @ v.co).z for v in shell.data.vertices)
rig.data.pose_position = 'POSE'
rig.scale = (2.10/height,)*3
update()
rig.hide_render = False
bpy.ops.object.select_all(action='DESELECT')
bpy.context.view_layer.objects.active = rig
for area in bpy.context.screen.areas:
    if area.type == 'VIEW_3D':
        area.spaces.active.overlay.show_overlays = False
        area.spaces.active.region_3d.view_location = (0,-.28,1.04)
        area.spaces.active.region_3d.view_distance = 3.7
        area.spaces.active.region_3d.view_rotation = V((4,3,-1)).to_track_quat('-Z','Y')
        area.spaces.active.shading.color_type = 'MATERIAL'
bpy.context.preferences.filepaths.file_preview_type = 'NONE'
bpy.ops.wm.save_as_mainfile(filepath=str(out/'IronWarden.blend'),compress=True)
