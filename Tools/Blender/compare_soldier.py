"""Side-by-side orthographic previews. Run in offline factory mode from workspace."""
import bpy,sys,math
from pathlib import Path
from mathutils import Vector as V
folder,mode,output=sys.argv[sys.argv.index('--')+1:]
folder=Path(folder).resolve()
dest=Path(output).resolve()
dest.mkdir(exist_ok=False)
combat=mode.startswith('combat')
bpy.ops.wm.open_mainfile(filepath=str(folder/('Combat.blend' if combat else 'Soldier.blend')))
scene=bpy.context.scene
right=bpy.data.objects['SK_Soldier']
if combat:
    left=bpy.data.objects['RifleStudy']
else:
    with bpy.data.libraries.load(str(Path('AI-Driven-Project/ArtSource/Characters/Soldier/Blender/v02/Soldier.blend').resolve())) as (a,b):
        b.objects=a.objects
    for obj in b.objects:
        scene.collection.objects.link(obj)
    left=next(o for o in b.objects if o.type=='ARMATURE')
scene.world=bpy.data.worlds.new('Backdrop')
scene.world.color=(.34,.4,.48)
def lamp(xyz,power,rgb):
    bpy.ops.object.light_add(type='AREA',location=xyz)
    o=bpy.context.object
    o.rotation_euler=(V((0,0,1))-o.location).to_track_quat('-Z','Y').to_euler()
    o.data.energy=power
    o.data.size=4
    o.data.color=rgb
lamp((-3,-4,5),660,(1,.9,.79))
lamp((4,-3,3),370,(.77,.88,1))
lamp((2,3,5),820,(.8,.91,1))
bpy.ops.mesh.primitive_plane_add(size=40)
mat=bpy.data.materials.new('Ground')
mat.diffuse_color=(.16,.2,.24,1)
bpy.context.object.data.materials.append(mat)
bpy.ops.object.camera_add(location=(0,-10,1.76))
scene.camera=bpy.context.object
scene.camera.rotation_euler=V((0,10,-.86)).to_track_quat('-Z','Y').to_euler()
scene.camera.data.type='ORTHO'
scene.camera.data.ortho_scale=4.48
scene.render.engine='CYCLES'
scene.cycles.samples=3
scene.cycles.max_bounces=1
scene.cycles.use_denoising=True
scene.render.use_persistent_data=True
scene.render.resolution_x=720
scene.render.resolution_y=336
scene.render.resolution_percentage=100
scene.render.image_settings.file_format='PNG'
scene.render.fps=30
scene.render.fps_base=1
scene.render.image_settings.color_mode='RGB'
def position(rig,x,yaw):
    rig.rotation_mode='XYZ'
    rig.rotation_euler.z=math.radians(yaw)
    rig.location.x=x

for name in (['Combat'] if combat else ['Idle','Jogging','Crouch','Death']):
    if combat:
        position(left,-1.35,80)
        position(right,.97,63)
        for obj in scene.objects:
            if 'study' in obj:
                root=left if obj['study']=='Rifle' else right
                obj.parent=root
        end=91
    else:
        with bpy.data.libraries.load(str(Path('Marionette-Phase1/Review/Soldier_'+name+'.blend').resolve())) as (a,b):
            b.actions=a.actions
        act=b.actions[0]
        for sign,rig in [(-1,left),(1,right)]:
            rig.animation_data.action=act
            rig.animation_data.action_slot=act.slots[0]
            position(rig,sign*1.12+(.34 if name=='Death' else 0),65 if name!='Idle' else 34)
        end=int(act.frame_range.y)
    if mode.endswith('test'):
        frames=[1,24,58] if combat else [{'Idle':1,'Jogging':6,'Crouch':41,'Death':45}[name]]
    else:
        frames=range(1,end+1,1 if name=='Jogging' else 2)
    for frame in frames:
        scene.frame_set(frame)
        scene.render.filepath=str(dest/f'{name}{frame:03}.png')
        bpy.ops.render.render(write_still=True)

