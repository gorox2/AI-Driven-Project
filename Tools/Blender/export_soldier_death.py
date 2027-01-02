"""Run on the Phase 1 Soldier_Death.blend copy with -- <new target FBX>. Remove numerical noise by key reduction."""
import bpy,sys
from pathlib import Path
out=Path(sys.argv[-1]).resolve()
assert not out.exists()
s=bpy.context.scene
rig=bpy.data.objects['SK_Soldier']
def sample(r):
    return {p.name:(r.matrix_world@p.head,p.matrix.to_quaternion()) for p in r.pose.bones}
refs=[]
for i in range(1,56):
    s.frame_set(i)
    refs.append(sample(rig))
bpy.ops.object.select_all(action='DESELECT')
rig.select_set(True)
bpy.context.view_layer.objects.active=rig
bpy.ops.export_scene.fbx(filepath=str(out),use_selection=True,object_types={'ARMATURE'},
    add_leaf_bones=False,use_armature_deform_only=False,bake_anim=True,bake_anim_use_nla_strips=False,
    bake_anim_use_all_actions=False,bake_anim_simplify_factor=.015,bake_anim_step=1,axis_forward='-Z',
    axis_up='Y',apply_scale_options='FBX_SCALE_UNITS')
for db in (bpy.data.objects,bpy.data.meshes,bpy.data.actions,bpy.data.armatures):
    for item in list(db):db.remove(item,do_unlink=True)
bpy.ops.import_scene.fbx(filepath=str(out),anim_offset=0)
r,=[o for o in s.objects if o.type=='ARMATURE']
errs=[]
for i,ref in enumerate(refs,1):
    s.frame_set(i)
    now=sample(r)
    assert now.keys()==ref.keys() and min(abs(now[k][1].dot(ref[k][1])) for k in ref)>.99999
    errs.append(max((ref[k][0]-now[k][0]).length for k in ref)*1000)
print('Error mm',max(errs))
assert max(errs)<.1
