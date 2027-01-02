"""Verify the saved grip geometry against both cylindrical contacts and reimport the motion."""
import bpy,sys,numpy as np,json
from pathlib import Path
folder=Path(sys.argv[-1]).resolve()
path=folder/'Rifle.fbx'
assert not path.exists()
bpy.ops.wm.open_mainfile(filepath=str(folder/'Rifle.blend'),use_scripts=False)
s=bpy.context.scene
rig=bpy.data.objects['SK_Soldier']
face=bpy.data.objects['Face']
weapon=bpy.data.objects['Review rifle']
assert len(face.data.shape_keys.key_blocks)==3 and len(rig.pose.bones)==30
def sample(obj):
    return {p.name:(obj.matrix_world@p.head,p.matrix.to_quaternion()) for p in obj.pose.bones}
ids={}
for side in 'lr':
    ids[side]=np.array([v.index for v in face.data.vertices if face.vertex_groups[v.groups[0].group].name=='hand_'+side])
tri=np.array([p.vertices[:] for p in face.data.polygons])
faces={side:tri[np.isin(tri,indices).all(axis=1)] for side,indices in ids.items()}
refs=[]
initial={}
report={}
for side in 'lr':
    report[side]=dict(max_drift_mm=0,closest_vertex_mm=1e3,closest_sample_mm=1e3)
for f in range(1,92):
    s.frame_set(f)
    refs.append(sample(rig))
    me=face.evaluated_get(bpy.context.evaluated_depsgraph_get()).data
    a=np.empty(len(me.vertices)*3,dtype='f')
    me.vertices.foreach_get('co',a)
    mat=np.array(weapon.matrix_world.inverted())
    xyz=(a.reshape(-1,3)@mat[:3,:3].T+mat[:3,3])*1000
    for side in 'lr':
        pts=xyz[ids[side]]
        if f==1:initial[side]=pts.copy()
        drift=np.linalg.norm(pts-initial[side],axis=1).max()
        tr=xyz[faces[side]]
        # Find the closest point on each projected edge to the proxy centreline.
        origin=np.array([0,-493,-9]) if side=='l' else np.array([0,-253,-95])
        axes=[0,2] if side=='l' else [0,1]
        delta=np.roll(tr,1,axis=1)-tr
        line=delta[:,:,axes]
        t=np.clip(-((tr-origin)[:,:,axes]*line).sum(2)/np.maximum(1e-12,(line*line).sum(2)),0,1)
        edge=tr+t[:,:,None]*delta
        cross=(tr-origin)[:,:,axes]
        signs=cross[:,:,0]*line[:,:,1]-cross[:,:,1]*line[:,:,0]
        assert not ((signs.min(1)>0)|(signs.max(1)<0)).any()
        q=np.concatenate((pts,tr.mean(1),edge.reshape(-1,3)))
        x,y,z=q.T
        dist=np.hypot(x,z+9)-27 if side=='l' else np.hypot(x,y+253)-21
        r=report[side]
        r['max_drift_mm']=max(r['max_drift_mm'],float(drift))
        r['closest_vertex_mm']=min(r['closest_vertex_mm'],float(dist[:len(pts)].min()))
        r['closest_sample_mm']=min(r['closest_sample_mm'],float(dist.min()))
print(report,flush=True)
assert all(q['max_drift_mm']<.1 and abs(q['closest_vertex_mm'])<1 and q['closest_sample_mm']>=0 for q in report.values())
bpy.ops.object.select_all(action='DESELECT')
rig.select_set(True)
bpy.context.view_layer.objects.active=rig
bpy.ops.export_scene.fbx(filepath=str(path),use_selection=True,object_types={'ARMATURE'},
    add_leaf_bones=False,use_armature_deform_only=False,bake_anim=True,bake_anim_use_nla_strips=False,
    bake_anim_use_all_actions=False,bake_anim_simplify_factor=0,bake_anim_step=1,axis_forward='-Z',
    axis_up='Y',apply_scale_options='FBX_SCALE_UNITS')
for group in (bpy.data.objects,bpy.data.actions,bpy.data.meshes,bpy.data.armatures):
    for item in list(group):
        group.remove(item,do_unlink=True)
bpy.ops.import_scene.fbx(filepath=str(path),anim_offset=0)
rig,=[o for o in s.objects if o.type=='ARMATURE']
assert not bpy.data.meshes and tuple(rig.animation_data.action.frame_range)==(1,91) and s.render.fps==30
errs=[]
for frame,ref in enumerate(refs,1):
    s.frame_set(frame)
    now=sample(rig)
    assert now.keys()==ref.keys() and min(abs(now[k][1].dot(ref[k][1])) for k in ref)>.99999
    errs.append(max((ref[k][0]-now[k][0]).length for k in ref)*1000)
assert max(errs)<.1
report['fbx_max_mm']=max(errs)
report['frames']=len(errs)
print(report)
(folder/'checks.json').write_text(json.dumps(report,indent=2))

