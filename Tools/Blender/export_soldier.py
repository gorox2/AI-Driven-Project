"""Export the approved RifleFit03 copy using factory Blender 5.2. Pass -- NEW_STAGING_FOLDER."""
import bpy,sys,json
from pathlib import Path
from mathutils import Matrix
out, = [Path(arg).resolve() for arg in sys.argv[sys.argv.index('--')+1:]]
source=Path(__file__).resolve().parents[2]/'ArtSource/Characters/Soldier/Blender/v03/RifleFit03/Rifle.blend'
bpy.ops.wm.open_mainfile(filepath=str(source),use_scripts=False)
keys=bpy.data.objects['Face'].data.shape_keys
if not keys or set(keys.key_blocks.keys()) != {'Basis','Rear grip','Fore-end cradle'}:
    raise ValueError("Expected the approved RifleFit03 hand shapes")
out.mkdir(exist_ok=False)
rig=bpy.data.objects['SK_Soldier']
rig.animation_data_clear()
for p in rig.pose.bones:
    p.matrix_basis=Matrix.Identity(4)
rig.data.pose_position='REST'
bpy.context.view_layer.update()
bpy.ops.object.select_all(action='DESELECT')
mats={}
for o in rig.children:
    o.select_set(True)
    bpy.context.view_layer.objects.active=o
    if o.name.startswith('ChinStrap'):
        bpy.ops.object.modifier_move_to_index(modifier='Leather thickness',index=0)
        bpy.ops.object.modifier_apply(modifier='Leather thickness')
    if o.data.shape_keys:
        for block in o.data.shape_keys.key_blocks:
            block.value=0
            if block.name!='Basis':
                block.name={'Rear grip':'RifleRear','Fore-end cradle':'RifleSupport'}[block.name]
    for m in o.data.materials:
        sh=m.node_tree.nodes.get('Principled BSDF')
        mats[m.name]={'color':list(sh.inputs['Base Color'].default_value),
                      'metal':sh.inputs['Metallic'].default_value,'smooth':1-sh.inputs['Roughness'].default_value}
        for node in m.node_tree.nodes:
            if node.type=='TEX_IMAGE':
                img=node.image
                name='T_Soldier_'+img.name+'.png'
                img.filepath_raw=str(out/name)
                img.file_format='PNG'
                img.save()
                mats[m.name]['map']=name
                m.node_tree.nodes.remove(node)
rig.select_set(True)
bpy.context.view_layer.objects.active=rig
assert len(bpy.context.selected_objects)==9
print(mats)
(out/'materials.json').write_text(json.dumps(mats,indent=2))
file=str(out/'SK_Soldier.fbx')
bpy.ops.export_scene.fbx(filepath=file,use_selection=True,object_types={'ARMATURE','MESH'},
    use_mesh_modifiers=False,bake_anim=False,add_leaf_bones=False,axis_forward='-Z',axis_up='Y',
    apply_scale_options='FBX_SCALE_UNITS',path_mode='STRIP',use_triangles=True)
for pool in (bpy.data.objects,bpy.data.actions,bpy.data.meshes,bpy.data.armatures):
    for item in list(pool):
        pool.remove(item,do_unlink=True)
bpy.ops.import_scene.fbx(filepath=file)
rig,=[o for o in bpy.context.scene.objects if o.type=='ARMATURE']
mesh=bpy.data.objects['Face'].data
assert len(rig.data.bones)==30 and set(mesh.shape_keys.key_blocks.keys())=={'Basis','RifleRear','RifleSupport'}
print('Reimport',len(rig.data.bones),mesh.shape_keys.key_blocks.keys(),sum(len(o.data.loop_triangles) for o in rig.children if o.type=='MESH'))

