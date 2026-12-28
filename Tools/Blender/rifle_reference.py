"""Apply the supplied upper-body reference to the hybrid v03 study on a disposable copy.
Run Blender background from parent workspace with -- NEW_DIRECTORY [render].
"""
import bpy,sys,math,json
from pathlib import Path
import numpy as np
from mathutils import Vector as V, Matrix, Quaternion as Q
args=sys.argv[sys.argv.index('--')+1:]
out=Path(args[0]).resolve()
out.mkdir(exist_ok=False)
bpy.ops.wm.open_mainfile(filepath=str(Path('T08A/v03/verified/Study_Rifle.blend').resolve()),use_scripts=False)
sc=bpy.context.scene
bpy.context.preferences.filepaths.file_preview_type='NONE'
rig=bpy.data.objects['SK_Soldier']
B=rig.pose.bones
rig.animation_data.action.name='Rifle_Reference'
face=bpy.data.objects['Face']
face.shape_key_add(name='Basis')
def smooth(t):
    t=max(0,min(1,t))
    return t*t*(3-2*t)
def rot(axis,angle):
    return Q(axis,math.radians(angle))
X=lambda angle:rot((1,0,0),angle)
Y=lambda angle:rot((0,1,0),angle)
Z=lambda angle:rot((0,0,1),angle)
def frame(a,b):
    a=V(a).normalized()
    c=a.cross(V(b)).normalized()
    return Matrix([a,c.cross(a),c]).transposed()
# Coordinates relative to the proxy. X points to character left, -Y down barrel.
data={}
for side,sign in [('r',-1),('l',1)]:
    left=side=='l'
    shape=face.shape_key_add(from_mix=False,name='Fore-end cradle' if left else 'Rear grip')
    shape.value=1
    origin=B['hand_'+side].bone.head_local
    raw=frame((sign*.56,-.31,-.77),(-sign*.49,-.87,0))
    F,W,N=(V((-1,0,0)),V((0,-1,0)),V((0,0,1))) if left else (V((0,-1,0)),V((0,0,1)),V((1,0,0)))
    target=frame(F,W)
    orientation=(target@raw.transposed()).to_quaternion()
    if left:orientation=F.rotation_difference(V((-.49,-.52,.70)).normalized())@orientation
    center=V((0,-.493,-.009)) if left else V((0,-.253,-.095))
    wrist=center-.095*F-.040*N-.012*W
    if left:wrist+=V((-.007,.058,-.037))
    ids=[]
    for vertex in face.data.vertices:
        if face.vertex_groups[vertex.groups[0].group].name!='hand_'+side: continue
        ids.append(vertex.index)
        a,w,h=raw.transposed()@((vertex.co-origin)*1000)
        h*=sign
        # Unroll the existing relaxed hand before curving the fingers about each contact.
        base=np.interp(a,[0,65,110,145,180,220,245],[0,-8,-11,-14,-5,3,6])
        h-=base+max(0,-w-5)*smooth((a-75)/80)*.39
        across=(w+6)*.85
        d=a-110
        radius=39 if left else 34
        theta=max(0,d)/(47 if left else 38)
        if left:theta=min(2.32,theta)
        # Keep the index distinct along the receiver.
        index=smooth((w-7)/14)*smooth((a-137)/25)
        if not left:theta*=1-.82*index
        r=radius-.70*h
        u=(d*.87 if d<0 else r*math.sin(theta))
        v=-r*math.cos(theta)
        if not left:u+=index*max(0,d)*.45
        # Thumb passes on the opposite side of the proxy.
        thumb=smooth((w-42)/22)*smooth((a-43)/53)
        if thumb:
            u=(1-thumb)*u+thumb*(-79+(.279 if left else .36)*a+.64*(w-78))
            v=(1-thumb)*v+thumb*((.285 if left else .4)*a-19+.83*(h-12))
            across=(1-thumb)*across+thumb*(27+.79*(w-78))
        pt=center+(F*u+N*v+W*across)*.001
        if left:pt.y+=.058*(1-smooth((a-10)/110))
        blend=smooth((a+6)/78) if left else smooth((a-10)/70)
        # Fit the palm pad and inner digits to the rounded test grips.
        radial=pt-center
        radial-=W*radial.dot(W)
        radius=.027 if left else .021
        if radial.length<radius+.0006:
            pt+=radial.normalized()*(radius+.0006-radial.length)
        if left and pt.z>.009 and abs(pt.x)<.019 and pt.y<-.43:
            pt.x=math.copysign(.019,pt.x)
        local=orientation.inverted()@(pt-wrist)
        shape.data[vertex.index].co=vertex.co.lerp(origin+local,blend)
    # A coarse polygon can cut across a round handle even if every vertex clears.
    # Support each affected triangle with a common tangent in the grip cross-section.
    radial={}
    for i in ids:
        vec=wrist+orientation@(shape.data[i].co-origin)-center
        radial[i]=vec-W*vec.dot(W)
    faces=[tuple(p.vertices) for p in face.data.polygons if p.vertices[0] in radial]
    for _ in range(3):
        for triangle in faces:
            a,b,c=[radial[i] for i in triangle]
            nearest=[]
            for start,end in [(a,b),(b,c),(c,a)]:
                line=end-start
                nearest.append(start+line*max(0,min(1,-start.dot(line)/max(1e-12,line.length_squared))))
            near=min(nearest,key=lambda pt:pt.length)
            if near.length>=radius+.0001:continue
            normal=near.normalized()
            for i in triangle:
                change=normal*max(0,radius+.00015-normal.dot(radial[i]))
                radial[i]+=change
                shape.data[i].co+=orientation.inverted()@change
    data[side]=(wrist,orientation,ids)
def material(name,c):
    m=bpy.data.materials.new(name)
    m.use_nodes=True
    m.diffuse_color=(*c,1)
    sh=m.node_tree.nodes['Principled BSDF']
    sh.inputs['Base Color'].default_value=(*c,1)
    sh.inputs['Roughness'].default_value=.52
    return m
metal=material('Gunmetal',(.063,.082,.09))
dark=material('Grip',(.026,.033,.035))
trim=material('Sight',(.19,.22,.23))
weapon=bpy.data.objects.new('Review rifle',None)
sc.collection.objects.link(weapon)
weapon.rotation_mode='QUATERNION'
def box(name,loc,size,mat,bevel=.006):
    bpy.ops.mesh.primitive_cube_add(size=1,location=loc)
    o=bpy.context.object
    o.name=name
    o.parent=weapon
    o.dimensions=size
    bpy.ops.object.transform_apply(location=False,rotation=False,scale=True)
    o.data.materials.append(mat)
    m=o.modifiers.new('Rounded','BEVEL')
    m.width=bevel
    m.segments=3
def rod(name,loc,r,length,mat,horizontal):
    bpy.ops.mesh.primitive_cylinder_add(vertices=24,radius=r,depth=length,location=loc,rotation=(math.pi/2 if horizontal else 0,0,0))
    o=bpy.context.object
    o.name=name
    o.parent=weapon
    o.data.materials.append(mat)
    for p in o.data.polygons:p.use_smooth=len(p.vertices)==4
box('Stock',(0,-.112,-.028),(.045,.224,.074),dark,.012)
box('Butt',(0,-.012,-.043),(.052,.03,.103),dark)
box('Receiver',(0,-.298,0),(.048,.212,.067),metal)
box('Rear sight',(0,-.257,.05),(.023,.024,.041),metal)
rod('Grip',(0,-.253,-.09),.021,.135,dark,False)
box('Magazine',(0,-.357,-.074),(.048,.065,.147),dark)
rod('Fore-end',(0,-.51,-.009),.027,.222,dark,True)
box('Rail',(0,-.513,.023),(.034,.236,.021),metal)
rod('Barrel',(0,-.816,.005),.012,.417,metal,True)
rod('Muzzle',(0,-1.012,.005),.018,.048,dark,True)
box('Front sight',(0,-.658,.039),(.016,.015,.064),trim)
def orient(p,q):
    b=p.bone.matrix_local.to_quaternion()
    par=p.parent.matrix.to_quaternion()@p.parent.bone.matrix_local.to_quaternion().inverted()
    p.rotation_quaternion=b.inverted()@par.inverted()@q@b
    bpy.context.view_layer.update()
def reach(side,point,angle,pole):
    up,lo,hand=[B[n+'_'+side] for n in ['upperarm','lowerarm','hand']]
    offset=point-up.head
    axis=offset.normalized()
    length=min(offset.length,up.length+lo.length-.001)
    normal=(V(pole)-axis*axis.dot(V(pole))).normalized()
    d=(length**2+up.length**2-lo.length**2)/(2*length)
    elbow=axis*d+normal*math.sqrt(up.length**2-d*d)
    for p,vec in [(up,elbow),(lo,axis*length-elbow)]:
        orient(p,(p.bone.tail_local-p.bone.head_local).rotation_difference(vec))
    orient(hand,angle)
    return (point-hand.head).length
previous={}
errors=[]
for f in range(1,92):
    sc.frame_set(f)
    t=smooth((f-9)/14)*(1-smooth((f-53)/22))

    yaw=-17-10*t
    lean=12+11*t
    torso=Z(yaw)@X(lean)
    for i,key in enumerate(['spine_01','spine_02','spine_03']):
        p=B[key]
        motion=p.matrix.to_quaternion()@p.bone.matrix_local.to_quaternion().inverted()
        orient(p,motion.slerp(torso,[.28,.64,.94][i]))
    orient(B['neck_01'],Y(-18*t)@X(19+9*t))
    orient(B['Head'],Y(-15*t)@X(5+5*t)@Z(3))
    orient(B['clavicle_l'],Z(yaw-10)@X(lean)@Y(-9))
    orient(B['clavicle_r'],Z(yaw+4)@X(lean)@Y(11+7*t))
    anchor=B['upperarm_r'].head+V((.079,-.085,.021+.016*t))
    angle=Z(13-9*t)@X(28*(1-t))
    weapon.location=anchor
    weapon.rotation_quaternion=angle
    for side,pole in [('r',(-.67,.18,-1)),('l',(.58,.1,-1))]:
        wrist,q,ids=data[side]
        err=reach(side,anchor+angle@wrist,angle@q,pole)
        errors.append(err)
    for p in B:
        if p.name.startswith(('spine','neck','Head','clavicle','upperarm','lowerarm','hand')):
            if p.name in previous:p.rotation_quaternion.make_compatible(previous[p.name])
            previous[p.name]=p.rotation_quaternion.copy()
            p.keyframe_insert('rotation_quaternion',frame=f)
    for k in ('location','rotation_quaternion'):weapon.keyframe_insert(k,frame=f)
    if f in (1,26):print('FIT',f,anchor,B['Head'].head,B['upperarm_l'].head,B['hand_l'].head,err)
print('MAX MISS',max(errors))
assert max(errors)<.0001
sc.frame_set(26)
for area in bpy.context.screen.areas:
    if area.type=='VIEW_3D':
        view=area.spaces.active
        view.overlay.show_overlays=False
        view.shading.color_type='TEXTURE'
        view.region_3d.view_location=(0,-.36,1.33)
        view.region_3d.view_rotation=V((5,1.5,.1)).to_track_quat('-Z','Y')
        view.region_3d.view_distance=1.8
        view.region_3d.view_perspective='ORTHO'
bpy.ops.wm.save_as_mainfile(filepath=str(out/'Rifle.blend'),copy=True,compress=True)

sc.world=bpy.data.worlds.new('Review')
sc.world.color=(.43,.49,.58)
for loc,power,rgb in [((-3,-3,4),560,(1,.87,.77)),((2,-4,3),350,(.77,.89,1)),((2,3,4),720,(.84,.9,1))]:
    bpy.ops.object.light_add(type='AREA',location=loc)
    l=bpy.context.object
    l.rotation_euler=(V((0,0,1.35))-l.location).to_track_quat('-Z','Y').to_euler()
    l.data.energy=power
    l.data.size=3
    l.data.color=rgb
bpy.ops.object.camera_add()
sc.camera=cam=bpy.context.object
cam.data.type='ORTHO'
sc.render.engine='CYCLES'
sc.cycles.samples=4
sc.cycles.max_bounces=1
sc.cycles.use_denoising=True
sc.render.use_persistent_data=True
sc.render.resolution_percentage=100
sc.render.image_settings.file_format='PNG'
def render(f,az,name,zoom=1.52,z=1.392):
    sc.frame_set(f)
    offset=Z(az)@V((-5,0,-.13))
    cam.location=V((0,-.36,z))+offset
    cam.rotation_euler=(-offset).to_track_quat('-Z','Y').to_euler()
    cam.data.ortho_scale=zoom
    sc.render.resolution_x=800
    sc.render.resolution_y=448
    sc.render.filepath=str(out/(name+'.png'))
    bpy.ops.render.render(write_still=True)
render(26,17,'aim')
render(26,161,'reverse')
render(1,17,'ready',1.81,1.28)
if 'render' in args:
    sc.cycles.samples=3
    for f in range(1,91,2):render(f,17,f'frame{f:02}',1.82,1.29)

