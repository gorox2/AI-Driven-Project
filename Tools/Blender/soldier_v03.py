"""Run in factory Blender 5.2 from the parent workspace. Pass -- NEW_FOLDER SOLVE_FOLDER.
Review inputs stay external. Never write into v02, the solve or the animation library.
"""
import bpy, bmesh, sys, math, hashlib, json
import numpy as np
from pathlib import Path
from mathutils import Vector as V, Matrix, Quaternion as Q

work, solve = [Path(s).resolve() for s in sys.argv[sys.argv.index('--')+1:]]
work.mkdir(exist_ok=False)
src = Path('AI-Driven-Project/ArtSource/Characters/Soldier/Blender/v02/Soldier.blend').resolve()
assert hashlib.sha256(src.read_bytes()).hexdigest() == json.loads((solve/'report.json').read_text())['source_sha256']
assert hashlib.sha256((solve/'source.blend').read_bytes()).digest()==hashlib.sha256(src.read_bytes()).digest()
bpy.ops.wm.open_mainfile(filepath=str(solve/'source.blend'))
bpy.context.preferences.filepaths.file_preview_type = 'NONE'
scene = bpy.context.scene
rig = bpy.data.objects['SK_Soldier']
B = rig.pose.bones
assert len(B)==30
rig.data.pose_position='REST'
bpy.ops.object.select_all(action='DESELECT')
ratios={'Face':.303,'Uniform':.571,'Harness':.343,'Helmet':.537,'Eyes':.24}
counts={}
for o in rig.children:
    if o.name in ratios:
        bpy.context.view_layer.objects.active=o
        bm=bmesh.new()
        bm.from_mesh(o.data)
        # Join split normals before edge collapse. UVs remain per face corner.
        bmesh.ops.remove_doubles(bm,verts=list(bm.verts),dist=.000001)
        bm.to_mesh(o.data)
        bm.free()
        mod=o.modifiers.new('Reduce','DECIMATE')
        mod.ratio=ratios[o.name]
        mod.use_collapse_triangulate=True
        bpy.ops.object.modifier_move_to_index(modifier=mod.name,index=0)
        bpy.ops.object.modifier_apply(modifier=mod.name)
        if o.name in ('Face','Uniform','Eyes','Harness'):
            assert o.data.uv_layers.active
        # Restore the contact envelope at the left heel and jacket after collapse.
        if o.name=='Uniform':
            for pt in [(-.150979,.120867,.006881),(.002717,.145914,.879889)]:
                vertex=min(o.data.vertices,key=lambda v:(v.co-V(pt)).length)
                assert (vertex.co-V(pt)).length<.00001
                vertex.co.y-=.00054
            o.data.update()
        for v in o.data.vertices:
            ws=sorted(v.groups,key=lambda w:w.weight,reverse=True)
            total=sum(w.weight for w in ws[:4])
            assert total>0
            weights=[(w.group,w.weight/total) for w in ws[:4]]
            for index in [w.group for w in ws[4:]]:
                o.vertex_groups[index].remove([v.index])
            for index,w in weights:
                o.vertex_groups[index].add([v.index],w,'REPLACE')
    assert all(0<len(v.groups)<=4 and abs(sum(w.weight for w in v.groups)-1)<.0001 for v in o.data.vertices)
    counts[o.name]=len(o.evaluated_get(bpy.context.evaluated_depsgraph_get()).data.loop_triangles)
print('TRIS',counts,sum(counts.values()))
points=[v.co.z for o in rig.children for v in o.data.vertices]
print('REST',min(points),max(points))
assert sum(counts.values())<=15000 and abs(max(points)-min(points)-1.80)<.002
rig.data.pose_position='POSE'
bpy.context.view_layer.objects.active=rig
rig.select_set(True)
scene.frame_set(1)
bpy.ops.wm.save_as_mainfile(filepath=str(work/'Soldier.blend'),compress=True,copy=True)

def action_from(path):
    with bpy.data.libraries.load(str(path),link=False) as (available,loaded):
        assert len(available.actions)==1
        loaded.actions=available.actions
    act=loaded.actions[0]
    act.use_fake_user=True
    return act

def activate(act):
    rig.animation_data.action=act
    rig.animation_data.action_slot=act.slots[0]
    scene.frame_end=int(act.frame_range.y)
    scene.frame_set(1)

def coords(o):
    me=o.evaluated_get(bpy.context.evaluated_depsgraph_get()).data
    out=np.empty(len(me.vertices)*3,dtype='f')
    me.vertices.foreach_get('co',out)
    return out.reshape(-1,3)

scene.render.fps=30
scene.timeline_markers.clear()
acts={}
for name in ['Idle','Jogging','Crouch','Death']:
    acts[name]=action_from(Path('Marionette-Phase1/Review/Soldier_'+name+'.blend').resolve())
base=action_from(solve/'Soldier_CombatStudy.blend')
activate(base)
for k in ['upperarm_l','lowerarm_l','hand_l','Grip_l','upperarm_r','hand_r','Head']:
    print(k,tuple(round(x,3) for x in B[k].head),round(B[k].length,3))


# Compare every evaluated frame with v02. Both rigs use the same unedited Action.
with bpy.data.libraries.load(str(src),link=False) as (a,b):
    b.objects=a.objects
for obj in b.objects:
    scene.collection.objects.link(obj)
old=next(o for o in b.objects if o.type=='ARMATURE')
assert all((k.matrix_local==old.data.bones[k.name].matrix_local and
            (k.parent.name if k.parent else '')==(old.data.bones[k.name].parent.name if k.parent else ''))
           for k in rig.data.bones)
report={'triangles':counts,'rest_height':max(points)-min(points),'clips':{}}
def box(obj):
    cloud=np.concatenate([coords(o) for o in obj.children])
    assert np.isfinite(cloud).all()
    return np.stack([cloud.min(0),cloud.max(0)])
for name,act in acts.items():
    activate(act)
    old.animation_data.action=act
    old.animation_data.action_slot=act.slots[0]
    errors=[]
    for frame in range(1,scene.frame_end+1):
        scene.frame_set(frame)
        now,prior=box(rig),box(old)
        errors.append([abs(now[0,2]-prior[0,2]),np.abs(now-prior).max(),now[0,2]])
    e=np.asarray(errors)*1000
    report['clips'][name]=dict(frames=len(e),floor_delta_mm=float(e[:,0].max()),
        max_bounds_delta_mm=float(e[:,1].max()),lowest_mm=float(e[:,2].min()))
    print(name,report['clips'][name])
for obj in b.objects:
    bpy.data.objects.remove(obj,do_unlink=True)

# The rig stays unchanged. Helpers below are disposable fit gauges in Combat.blend.
def material(name,color):
    m=bpy.data.materials.new(name)
    m.use_nodes=True
    m.diffuse_color=(*color,1)
    m.node_tree.nodes['Principled BSDF'].inputs['Base Color'].default_value=(*color,1)
    return m
dark=material('Gauge · graphite',(.046,.059,.07))
edge=material('Gauge · steel',(.13,.17,.18))
accent=material('Gauge · ochre',(.68,.32,.08))
def gauge(role):
    obj=bpy.data.objects.new(role+' gauge',None)
    scene.collection.objects.link(obj)
    obj['study']=role
    obj.rotation_mode='QUATERNION'
    return obj
def block(parent,center,size,mat):
    bpy.ops.mesh.primitive_cube_add(size=1,location=center)
    o=bpy.context.object
    o.name='Proxy'
    o.dimensions=size
    bpy.ops.object.transform_apply(location=False,rotation=False,scale=True)
    o.parent=parent
    o.data.materials.append(mat)
    m=o.modifiers.new('Edge','BEVEL')
    m.width=.009
    m.segments=2

weapon=gauge('Rifle')
block(weapon,(0,-.115,-.031),(.056,.23,.095),dark)
block(weapon,(0,-.404,0),(.062,.389,.076),edge)
block(weapon,(0,-.285,-.079),(.042,.052,.121),dark)
block(weapon,(0,-.339,-.083),(.047,.073,.132),dark)
block(weapon,(0,-.545,-.019),(.075,.22,.08),dark)
block(weapon,(0,-.819,.012),(.031,.48,.032),edge)
block(weapon,(0,-.988,.038),(.024,.023,.058),dark)
block(weapon,(0,-1.035,.012),(.039,.022,.039),accent)
shield=gauge('Guard')
# 85 x 145 cm shield with an open viewing slot.
block(shield,(0,0,-.136),(.85,.046,1.178),dark)
for x in (-.327,.327):
    block(shield,(x,0,.545),(.196,.046,.184),dark)
block(shield,(0,0,.681),(.85,.046,.088),dark)
block(shield,(0,-.024,.429),(.85,.007,.024),accent)
block(shield,(.091,.118,.166),(.037,.04,.26),edge)
for z in (.036,.296):
    block(shield,(.091,.069,z),(.039,.127,.035),edge)

def smooth(x):
    t=min(1,max(0,x))
    return t*t*(3-2*t)

def aim_bone(p,q):
    p.rotation_quaternion=p.bone.matrix_local.to_quaternion().inverted() @ (
        p.parent.matrix.to_quaternion() @ p.parent.bone.matrix_local.to_quaternion().inverted()
    ).inverted() @ q @ p.bone.matrix_local.to_quaternion()
    bpy.context.view_layer.update()

def reach(side,contact,direction,twist,pole):
    up,low,hand,grip=[B[name+'_'+side] for name in ('upperarm','lowerarm','hand','Grip')]
    local=grip.bone.head_local-hand.bone.head_local
    direction=V(direction).normalized()
    orientation=Q(direction,math.radians(twist))@local.rotation_difference(direction)
    target=contact-orientation@local
    line=target-up.head
    length=min(line.length,up.length+low.length-.0005)
    along=line.normalized()
    normal=(V(pole)-along*along.dot(V(pole))).normalized()
    d=(up.length**2-low.length**2+length**2)/(2*length)
    elbow=along*d+normal*math.sqrt(max(0,up.length**2-d*d))
    for p,dest in [(up,elbow),(low,along*length-elbow)]:
        aim_bone(p,(p.bone.tail_local-p.bone.head_local).rotation_difference(dest))
    aim_bone(hand,orientation)
    return (grip.head-contact).length*1000

def key(obj,frame):
    obj.keyframe_insert('location',frame=frame)
    obj.keyframe_insert('rotation_quaternion',frame=frame)

for role,proxy in [('Rifle',weapon),('Guard',shield)]:
    act=base.copy()
    act.name='Study_'+role
    act.use_fake_user=True
    activate(act)
    errors=[]
    prior={}
    for f in range(1,92):
        scene.frame_set(f)
        t=smooth((f-9)/14)*(1-smooth((f-53)/22))
        sway=B['pelvis'].head-V((0,.035,.924))
        if role=='Rifle':
            # 14 frame tracking transition, followed by a one second locked hold.
            anchor=V((-.121,-.012,1.38)).lerp(V((-.111,-.025,1.494)),t)+sway*(.9-.7*t)
            rot=Q((0,0,1),math.radians(14-8*t))@Q((1,0,0),math.radians(25*(1-t)))
            errors.append(reach('r',anchor+rot@V((0,-.285,-.085)),rot@V((.2,-1,-.52)),15,(-.53,.21,-1)))
            errors.append(reach('l',anchor+rot@V((0,-.395,-.064)),rot@V((-.51,-1,.09)),-35,(.34,.19,-1)))
        else:
            anchor=V((.04,-.438,.961)).lerp(V((.018,-.497,1.065)),t)+sway*.65
            rot=Q((0,0,1),math.radians(7*(1-t)))
            errors.append(reach('l',anchor+rot@V((.091,.118,.166)),(.07,-1,.54),-8,(.67,.22,-1)))
            reach('r',V((-.091,-.226,1.153))+sway,(.87,-.48,.18),12,(-.55,.22,-1))
        proxy.location=anchor
        proxy.rotation_quaternion=rot
        key(proxy,f)
        for p in B:
            if p.name.startswith(('upperarm','lowerarm','hand')):
                if p.name in prior:
                    p.rotation_quaternion.make_compatible(prior[p.name])
                prior[p.name]=p.rotation_quaternion.copy()
                p.keyframe_insert('rotation_quaternion',frame=f)
    print('GRIP',role,max(errors),np.mean(errors))
    assert max(errors)<.1
    report[role+'_max_grip_mm']=max(errors)
    acts[role]=act
print('STUDY',report)


# Two independent rigs for simultaneous review, with gauges kept out of the master.
activate(acts['Rifle'])
other=rig.copy()
other.data=rig.data.copy()
other.name='RifleStudy'
scene.collection.objects.link(other)
for o in list(rig.children):
    cp=o.copy()
    cp.parent=other
    scene.collection.objects.link(cp)
    for m in cp.modifiers:
        if m.type=='ARMATURE':
            m.object=other
activate(acts['Guard'])
scene.frame_set(1)
for root,gauge_obj,shift in [(other,weapon,-1.25),(rig,shield,1.25)]:
    gauge_obj.parent=root
    root.location.x=shift
for frame,label in [(1,'Low ready'),(9,'Raise'),(23,'Lock'),(53,'Hold complete'),(75,'Reset')]:
    scene.timeline_markers.new(label,frame=frame)
bpy.ops.wm.save_as_mainfile(filepath=str(work/'Combat.blend'),compress=True,copy=True)
(work/'checks.json').write_text(json.dumps(report,indent=2))

