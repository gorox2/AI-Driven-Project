"""Blender offline review. Reopen v03, verify combat contacts, and round trip only the Actions."""
import bpy, sys,json
from pathlib import Path
from mathutils import Vector
import numpy as np

folder,out=[Path(x).resolve() for x in sys.argv[sys.argv.index('--')+1:]]
out.mkdir(exist_ok=False)
bpy.context.preferences.filepaths.file_preview_type='NONE'
report=json.loads((folder/'checks.json').read_text())
assert sum(c['frames'] for c in report['clips'].values())==248
assert all(c['lowest_mm']>=-.1 for c in report['clips'].values())
def load(path):
    bpy.ops.wm.open_mainfile(filepath=str(path),use_scripts=False)
    return bpy.context.scene

def sample(r):
    return {p.name:(r.matrix_world@p.head,p.matrix.to_quaternion()) for p in r.pose.bones}

def measure(ref,test):
    assert ref.keys()==test.keys() and len(ref)==30
    err=max((ref[k][0]-test[k][0]).length for k in ref)
    dot=min(abs(ref[k][1].dot(test[k][1])) for k in ref)
    assert err<.0001 and dot>.99999,(err,dot)
    return err*1000

def cloud(o):
    mesh=o.evaluated_get(bpy.context.evaluated_depsgraph_get()).data
    points=np.empty(len(mesh.vertices)*3,dtype='f')
    mesh.vertices.foreach_get('co',points)
    return points.reshape(-1,3)

for role in ('Rifle','Guard'):
    s=load(folder/'Combat.blend')
    rig=bpy.data.objects['RifleStudy' if role=='Rifle' else 'SK_Soldier']
    gauge=bpy.data.objects[role+' gauge']
    act=rig.animation_data.action
    assert act.name=='Study_'+role and s.render.fps==30
    contacts={'Grip_l':(0,-.395,-.064),'Grip_r':(0,-.285,-.085)} if role=='Rifle' else {'Grip_l':(.091,.118,.166)}
    grip=[]
    clearance=[]
    floor=[]
    for f in range(1,92):
        s.frame_set(f)
        for key,pt in contacts.items():
            grip.append((rig.matrix_world@rig.pose.bones[key].head-gauge.matrix_world@Vector(pt)).length)
        helmet=next(o for o in rig.children if o.name.startswith('Helmet') and 'Mark' not in o.name)
        helmet_points=cloud(helmet)
        uniform=next(o for o in rig.children if o.name.startswith('Uniform'))
        floor.append(cloud(uniform)[:,2].min())
        # Conservative minimum gap to top of rifle or back surface of shield.
        mat=np.array(gauge.matrix_world.inverted()@rig.matrix_world)
        h=helmet_points@mat[:3,:3].T+mat[:3,3]
        clearance.append(h[:,2].min()-.068 if role=='Rifle' else h[:,1].min()-.023)
    print(role,'mm grip, floor, helmet',max(grip)*1000,min(floor)*1000,min(clearance)*1000,flush=True)
    assert max(grip)<.0001 and min(floor)>-.0001 and min(clearance)>0
    # Append only the corrected Action to a clean master. Proxies remain in Combat.blend.
    s=load(folder/'Soldier.blend')
    rig=bpy.data.objects['SK_Soldier']
    assert len(rig.children)==8 and len(rig.data.bones)==30
    for a in list(bpy.data.actions):
        bpy.data.actions.remove(a,do_unlink=True)
    with bpy.data.libraries.load(str(folder/'Combat.blend')) as (a,b):
        b.actions=['Study_'+role]
    act=b.actions[0]
    rig.animation_data_create()
    rig.animation_data.action=act
    rig.animation_data.action_slot=act.slots[0]
    s.render.fps=30
    s.frame_end=91
    s.timeline_markers.clear()
    refs=[]
    for frame in range(1,92):
        s.frame_set(frame)
        refs.append(sample(rig))
    measure(refs[0],refs[-1])
    s.frame_set(1)
    path=out/act.name
    bpy.ops.wm.save_as_mainfile(filepath=str(path)+'.blend',copy=True,compress=True)
    bpy.ops.object.select_all(action='DESELECT')
    rig.select_set(True)
    bpy.context.view_layer.objects.active=rig
    bpy.ops.export_scene.fbx(filepath=str(path)+'.fbx',use_selection=True,object_types={'ARMATURE'},
        add_leaf_bones=False,use_armature_deform_only=False,bake_anim=True,bake_anim_use_nla_strips=False,
        bake_anim_use_all_actions=False,bake_anim_simplify_factor=0,bake_anim_step=1,axis_forward='-Z',
        axis_up='Y',apply_scale_options='FBX_SCALE_UNITS')
    checks=dict(max_marker_drift_mm=max(grip)*1000,min_helmet_clearance_mm=float(min(clearance))*1000)
    for ext in ['blend','fbx']:
        if ext=='blend':
            s=load(str(path)+'.blend')
        else:
            for group in (bpy.data.objects,bpy.data.actions,bpy.data.meshes,bpy.data.armatures):
                for item in list(group):
                    group.remove(item,do_unlink=True)
            bpy.ops.import_scene.fbx(filepath=str(path)+'.fbx',anim_offset=0)
            assert not bpy.data.meshes
        rig,=[o for o in s.objects if o.type=='ARMATURE']
        act,=bpy.data.actions
        assert rig.animation_data.action==act and tuple(act.frame_range)==(1,91) and s.render.fps==30
        errors=[]
        for i,ref in enumerate(refs):
            s.frame_set(i+1)
            errors.append(measure(ref,sample(rig)))
        checks[ext+'_mm']=max(errors)
    print(role,checks)
    report[role]=checks
(out/'report.json').write_text(json.dumps(report,indent=2))

