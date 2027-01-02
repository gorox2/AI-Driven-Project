"""Blender 5.2 on WardenActions v02 -- NEW_DIRECTORY. Armature only."""
from pathlib import Path
import bpy
import sys

out = Path(sys.argv[-1]).resolve()
out.mkdir(exist_ok=False)
s = bpy.context.scene
r = s.objects['SK_IronWarden']
r.name = 'SK_Soldier'
r.scale = (1,1,1)
bpy.ops.object.select_all(action='DESELECT')
r.select_set(True)
bpy.context.view_layer.objects.active = r

def sample(rig):
    return {p.name:rig.matrix_world @ p.head for p in rig.pose.bones}

refs = {}
for name in ('Brace','SpinUp','Fire','Recover','Death'):
    act = r.animation_data.action = bpy.data.actions['AN_Warden_'+name]
    s.frame_start,s.frame_end = 1,int(act.frame_end)
    file = out/(act.name+'.fbx')
    refs[file] = []
    for f in range(1,s.frame_end+1):
        s.frame_set(f)
        refs[file].append(sample(r))
    s.frame_set(1)
    bpy.ops.export_scene.fbx(filepath=str(file),use_selection=True,object_types={'ARMATURE'},
        add_leaf_bones=False,use_armature_deform_only=False,bake_anim=True,bake_anim_use_nla_strips=False,
        bake_anim_use_all_actions=False,bake_anim_simplify_factor=.015 if name=='Death' else 0,
        bake_anim_step=1,axis_forward='-Z',axis_up='Y',apply_scale_options='FBX_SCALE_UNITS')
for file,frames in refs.items():
    for obj in list(bpy.data.objects):
        bpy.data.objects.remove(obj,do_unlink=True)
    bpy.ops.import_scene.fbx(filepath=str(file),anim_offset=0)
    rig, = bpy.context.scene.objects
    assert len(rig.pose.bones)==30
    errors = []
    for i,ref in enumerate(frames,1):
        bpy.context.scene.frame_set(i)
        now = sample(rig)
        errors.append(max((now[k]-ref[k]).length for k in ref)*1000)
    print(file.name,len(frames),max(errors),'mm')
    assert max(errors)<.1
