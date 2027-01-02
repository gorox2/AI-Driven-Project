"""Render evaluated Blender pose samples without changing the saved model."""
import bpy,sys,math,numpy as np
from pathlib import Path
from mathutils import Vector,Matrix
folder=Path(sys.argv[sys.argv.index('--')+1]).resolve()
if (folder/'Poses.png').exists():
    raise FileExistsError('Preserve previous review renders')
corrected='--rifle-fit' in sys.argv
base=Path(__file__).resolve().parents[2]/'ArtSource/Characters/Soldier/Blender/v03'
source=base/'RifleFit03/Rifle.blend' if corrected else folder/'Soldier.blend'
bpy.ops.wm.open_mainfile(filepath=str(source),use_scripts=False)
scene=bpy.context.scene
rig=bpy.data.objects['SK_Soldier']
meshes=list(rig.children)
if corrected:
    folder.mkdir(exist_ok=False)
    with bpy.data.libraries.load(str(base/'Soldier.blend'),link=False) as (_,loaded):
        loaded.actions=['Review poses only']
    action=loaded.actions[0]
    rig.animation_data.action=action
    rig.animation_data.action_slot=action.slots[0]
    keys=bpy.data.objects['Face'].data.shape_keys
    keys.animation_data_clear()
    for key in keys.key_blocks:
        key.value=0
    for obj in scene.objects:
        if obj not in meshes and obj!=rig:
            obj.hide_render=True
for img in bpy.data.images:
    print('MAP',img.name,img.size[:],bool(img.packed_file))
def preview(frame,angle,x,z):
    rig.data.pose_position='POSE' if frame else 'REST'
    scene.frame_set(frame or 1)
    bpy.context.view_layer.update()
    deps=bpy.context.evaluated_depsgraph_get()
    rotation=Matrix.Rotation(math.radians(angle),4,'Z')
    if frame==50:rotation=Matrix.Rotation(math.radians(18),4,'X')@rotation
    parts=[]
    for o in meshes:
        me=bpy.data.meshes.new_from_object(o.evaluated_get(deps))
        assert all(v.co.length<4 for v in me.vertices)
        if frame==50 and o.name=='Helmet':
            gap=min(v.co.z for v in me.vertices)
            print('HELMET GAP',gap)
        me.transform(rotation)
        parts.append(me)
    pts=np.concatenate([np.array([v.co[:] for v in me.vertices]) for me in parts])
    lo,hi=pts.min(0),pts.max(0)
    print('BOUNDS',frame,lo.round(3),hi.round(3),round(hi[2]-lo[2],4))
    for me in parts:
        obj=bpy.data.objects.new('Proof',me)
        scene.collection.objects.link(obj)
        obj.location=(x-(lo[0]+hi[0])/2,-(lo[1]+hi[1])/2,z-lo[2])
rig.data.pose_position='REST'
bpy.context.view_layer.update()
rest=[v.co.z for o in meshes for v in o.data.vertices]
print('EQUIPPED REST',min(rest),max(rest))
assert abs(max(rest)-min(rest)-1.80)<.001
assert sum(bool(img.packed_file) for img in bpy.data.images)==3
for frame,angle,x,z in [(1,-26,-1.77,2.26),(1,-90,-.6,2.26),(1,139,.56,2.26),(10,-83,1.7,2.26),
    (20,-85,-1.74,.195),(30,-65,-.6,.195),(40,-84,1.04,.965),(50,-87,1.04,.195)]:
    preview(frame,angle,x,z)
for o in meshes:o.hide_render=True
def caption(word,x,z):
    bpy.ops.object.text_add(location=(x,-1.6,z),rotation=(math.pi/2,0,0))
    text=bpy.context.object.data
    text.body=word
    text.size=.066
    text.space_character=1.17
    text.align_x='CENTER'
    text.align_y='CENTER'
for word,x,z in [('01   /   READY',-1.77,2.15),('PROFILE',-.60,2.15),('REVERSE',.56,2.15),
    ('10   /   JOG',1.70,2.15),('20   /   AIM',-1.74,.09),('30   /   GUARD',-.6,.09),
    ('40   /   KNEEL',1.04,.86),('50   /   DEATH',1.04,.09)]:
    caption(word,x,z)
scene.world=bpy.data.worlds.new('Studio')
scene.world.color=(.32,.38,.46)
def lamp(loc,color,power):
    bpy.ops.object.light_add(type='AREA',location=loc)
    light=bpy.context.object
    light.rotation_euler=(Vector((0,0,1.85))-light.location).to_track_quat('-Z','Y').to_euler()
    light.data.energy=power
    light.data.color=color
    light.data.shape='DISK'
    light.data.size=4
lamp((-3,-4,5),(1,.89,.77),540)
lamp((4,-3,3),(.78,.86,1),330)
lamp((1,2,5),(.8,.91,1),760)
bpy.ops.object.camera_add(location=(0,-10,2.055),rotation=(math.pi/2,0,0))
scene.camera=bpy.context.object
scene.camera.data.type='ORTHO'
scene.camera.data.ortho_scale=4.78
scene.render.engine='CYCLES'
scene.cycles.samples=6
scene.cycles.max_bounces=2
scene.cycles.use_denoising=True
scene.render.resolution_x=1600
scene.render.resolution_y=1380
scene.render.resolution_percentage=int(sys.argv[-1]) if sys.argv[-1].isdigit() else 100
scene.render.filepath=str(folder/'Poses.png')
scene.render.image_settings.file_format='PNG'
bpy.ops.render.render(write_still=True)
