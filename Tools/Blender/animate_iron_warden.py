"""Run in Blender 5.2 on a copy of IronWarden v03, -- NEW_OUTPUT.blend.
Adapt the archived hybrid Idle and preserve the v03 brace and hand sockets.
Angles are degrees around rig X, distances in unscaled soldier units.
"""
import sys
import math
from pathlib import Path
import bpy
from mathutils import Vector as V, Quaternion as Q, Matrix as M

out = Path(sys.argv[-1]).resolve()
assert not out.exists()
s = bpy.context.scene
r = s.objects['SK_IronWarden']
B = r.pose.bones
assert len(B) == 30 and not r.animation_data
update = bpy.context.view_layer.update
idle = Path(__file__).resolve().parents[2] / 'ArtSource/Characters/Soldier/Animations/v01/AN_Soldier_Idle.fbx'
# Read the breathing delta only. Keep imported objects out of the working scene.
existing = set(bpy.data.objects)
bpy.ops.import_scene.fbx(filepath=str(idle), anim_offset=0)
source, = [o for o in set(bpy.data.objects)-existing if o.type == 'ARMATURE']
breath = []
for f in range(1, 92):
    s.frame_set(f)
    a = source.pose.bones
    breath.append((a['neck_01'].head-a['pelvis'].head).normalized().y)
for o in set(bpy.data.objects)-existing:
    bpy.data.objects.remove(o, do_unlink=True)
for a in list(bpy.data.actions):
    bpy.data.actions.remove(a)
print('Idle range', min(breath), max(breath))
update()
base = {p.name:p.matrix.copy() for p in B}
pos = {k:m.translation for k,m in base.items()}
inlet = r.matrix_world.inverted() @ s.objects['Belt inlet'].matrix_world.translation
T = M.Translation
def pitch(angle):
    return M.Rotation(math.radians(angle), 4, 'X')

def pivot(at, angle):
    return T(at) @ pitch(angle) @ T(-at)

def ease(x):
    x = max(0, min(1, x))
    return x*x*(3-2*x)

def ramp(i, start, end):
    return ease((i-start)/(end-start))

def aim(k, direction, weight=1):
    v = base[k].to_3x3().col[1]
    q = Q().slerp(v.rotation_difference(V(direction)), weight)
    return q.to_matrix().to_4x4() @ base[k]

def orient(k, m):
    # Rotation only, so connected joints and bone lengths stay exact.
    p = B[k]
    local = p.bone.matrix_local.inverted() @ p.parent.bone.matrix_local
    p.rotation_quaternion = (local @ p.parent.matrix.inverted() @ m).to_quaternion()

def solve(top, mid, end, goal, pole):
    h = B[top].head
    v = goal.translation-h
    axis = v.normalized()
    n = (pole-axis*axis.dot(pole)).normalized()
    a, b = B[top].length, B[mid].length
    d = (a*a-b*b+v.length_squared)/(2*v.length)
    bend = axis*d+n*math.sqrt(max(0,a*a-d*d))
    orient(top, aim(top,bend))
    update()
    orient(mid, aim(mid,v-bend))
    update()
    orient(end,goal)
    update()

def kneel(frame):
    # Soften the knees, suspend the weight for one second, then drop.
    i = 12+29*max(0,min(1,(frame-48)/16))
    if frame >= 67:
        i = 47+(frame-67)*27/21
    weak = (.88*ramp(frame,0,18)+.12*ramp(frame,18,48))*(1-ramp(frame,48,64))
    # Roll onto the toes, settle on both knee guards, then pivot over them.
    down = ramp(i,12,41)
    fall = ramp(i,47,74)
    impact = ramp(i,74,78)-ramp(i,78,86)
    knees, feet, hips = {}, {}, []
    for side, delay in [('r',0),('l',5)]:
        k = 'calf_'+side
        f = 'foot_'+side
        t = 'thigh_'+side
        w = ramp(i,12+delay,36+delay)
        toe = pos['ball_'+side].copy()
        toe.z = 0
        feet[side] = pivot(toe, 42*w-19*fall) @ base[f]
        ankle = feet[side].translation
        v = pos[k]-pos[f]
        # Flatten the shin as weight transfers to the knees.
        angle = math.atan2(-v.y,v.z)
        target = math.acos((.142-ankle.z)/math.hypot(v.y,v.z))
        knee = ankle + pitch(math.degrees((target-angle)*w)).to_3x3() @ v
        knees[side] = knee
        u = pos['pelvis']-pos[k]
        ang = math.atan2(-u.y,u.z)
        lean = -18*math.sin(math.pi*down)-9*down+83*fall-3*impact
        hips.append(knee + pitch(lean-math.degrees(ang)*down).to_3x3() @ u)
    hip = sum(hips,V())/2
    hip += V((.045,.012,-.103))*weak
    hip.z += .001*fall
    B['pelvis'].matrix = T(hip) @ pitch(75*fall+8*down) @ T(-pos['pelvis']) @ base['pelvis']
    update()
    for side in feet:
        solve('thigh_'+side,'calf_'+side,'foot_'+side,feet[side],
              knees[side]-B['thigh_'+side].head)
        # Resolve the last part in FK. Two staggered ankle targets would
        # force the leading knee through the floor during the prone landing.
        for bone, direction in [('thigh_',(.06 if side=='l' else -.06,
                                math.sin(math.radians(lean)),-math.cos(math.radians(lean)))),
                                ('calf_',(.04 if side=='l' else -.04,1,.10-.13*fall))]:
            k = bone+side
            old = B[k].matrix.to_quaternion()
            new = old.slerp(aim(k,direction).to_quaternion(),ramp(i,29,41))
            orient(k,new.to_matrix().to_4x4())
            update()
        orient('foot_'+side,pitch(-17*ramp(i,13,35)) @ feet[side])
        update()
    return hip, down, fall, impact

def pose(name,i,N):
    low = kick = lift = 0
    if name == 'Brace':
        low = 1
        lift = (breath[i]-breath[0]) / (max(breath)-min(breath))
    if name == 'SpinUp':
        low = 1+.09*ramp(i,0,8)-1.09*ramp(i,8,41)
        lift = .65*math.sin(math.pi*i/N)**2
    if name == 'Fire':
        kick = (.5-.5*math.cos(6*math.pi*i/N))**2
        lift = .35*math.sin(math.pi*i/N)**2
    if name == 'Recover':
        low = ramp(i,6,64)+.05*(ramp(i,43,63)-ramp(i,63,75))
        lift = -.8*math.sin(math.pi*i/N)**2
    down = fall = impact = 0
    hip = pos['pelvis']
    angle = -3*low-1.45*kick-.9*lift
    if name == 'Death':
        hip,down,fall,impact = kneel(i)
        stagger = ramp(i,0,18)
        wait = ramp(i,18,48)
        angle = (-22*stagger+3*wait)*(1-down)+7*down+68*fall-3*impact
    body = T(hip) @ pitch(angle) @ T(-pos['pelvis'])
    if name == 'Death':
        body = T(hip) @ M.Rotation(math.radians(8*stagger*(1-down)),4,'Y') @ pitch(angle) @ T(-pos['pelvis'])
    orient('spine_01',body @ base['spine_01'])
    update()
    head = -angle*.65
    if name == 'Death':
        head = (5*stagger+6*wait)*(1-down)+10*down-13*fall
    orient('Head',pitch(head) @ body @ base['Head'])
    update()
    gun = B['spine_03'].matrix @ base['spine_03'].inverted() @ pivot(inlet,13*low+2.3*kick+.25*lift)
    if name == 'Death':
        # Let the front end dip, then roll the receiver onto its side.
        # The rear hand carries the weight right up to impact.
        rear = pos['Grip_r']
        shoulder = B['upperarm_r'].head
        offset = (rear-pos['upperarm_r']).lerp(V((-.118,-.391,-.272)),stagger)
        offset.z -= .012*wait
        tip = 18*stagger+2*wait-5*down
        roll = ramp(i,70,88)
        rot = (M.Rotation(.27*stagger*(1-roll)-.24*roll,4,'Z') @ pitch(tip*(1-roll)) @
               M.Rotation(-1.48*roll,4,'Y'))
        at = shoulder+offset
        rest = V((-.396,-1.56,.192))+rot.to_3x3() @ (rear-V((-.103,-.484,1.013)))
        at = at.lerp(rest,roll)
        at.z += .012*(ramp(i,80,84)-ramp(i,84,88))
        gun = T(at) @ rot @ T(-rear)
    for side in ('r','l'):
        upper,fore,hand = [k+'_'+side for k in ('upperarm','lowerarm','hand')]
        goal = gun @ base[hand]
        if name == 'Death' and side == 'l' and i>67:
            loose = ramp(i,67,80)
            target = B[upper].head + V((.16,-.20-.13*fall,-.426+.312*fall))
            goal.translation = goal.translation.lerp(target,loose)
            q = goal.to_quaternion().slerp(aim(hand,(-.1,-1,-.6+.56*fall)).to_quaternion(),loose)
            goal = T(goal.translation) @ q.to_matrix().to_4x4()
        if name == 'Death' and side == 'r':
            goal.translation += V((-.012,.049,-.016))*ramp(i,88,98)
        solve(upper,fore,hand,goal,body.to_3x3() @ (pos[fore]-pos[upper]))

s.render.fps = 30
s.render.fps_base = 1
s.timeline_markers.clear()
initial = {p.name:p.matrix_basis.copy() for p in B}
for name,N in [('Brace',90),('SpinUp',45),('Fire',30),('Recover',75),('Death',105)]:
    r.animation_data_clear()
    for p in B:
        p.matrix_basis = initial[p.name]
    update()
    previous = {}
    for i in range(N+1):
        pose(name,i,N)
        for b in B:
            if b.name == 'root' or b.name.startswith(('Grip','Mount','ForearmMount')):
                continue
            if b.name in previous:
                b.rotation_quaternion.make_compatible(previous[b.name])
            previous[b.name] = b.rotation_quaternion.copy()
            b.keyframe_insert('rotation_quaternion',frame=i+1,group=b.name)
        B['pelvis'].keyframe_insert('location',frame=i+1,group='pelvis')
    act = r.animation_data.action
    act.name = 'AN_Warden_'+name
    act.use_fake_user = act.use_frame_range = True
    act.frame_start,act.frame_end = 1,N+1
    act.use_cyclic = name in ('Brace','Fire')
    if name == 'Death':
        for f,title in [(19,'Stagger'),(49,'Knees give way'),(65,'Kneel'),
                        (68,'Left release'),(89,'Impact / right release / visor off')]:
            act.pose_markers.new(title).frame = f
    for fc in act.layers[0].strips[0].channelbags[0].fcurves:
        for key in fc.keyframe_points:
            key.interpolation = 'LINEAR'
    print('Built',act.name,flush=True)
r.animation_data.action = bpy.data.actions['AN_Warden_Brace']
s.frame_start,s.frame_end = 1,91
s.frame_set(1)
bpy.context.preferences.filepaths.file_preview_type = 'NONE'
bpy.ops.wm.save_as_mainfile(filepath=str(out),compress=True)
