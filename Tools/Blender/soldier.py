"""Blender 5.2 background job. Run from the project root with -- <new output directory>.
Tactical_Beard, WW2 German Wehrmacht Soldier, CC BY 4.0. See AssetLog.md.
Input coordinates below use the source's Y-up frame, centred at waist height.
"""
from pathlib import Path
import sys, json, struct, math, zipfile, tempfile, hashlib
import numpy as np
import bpy
from mathutils import Vector, Matrix, Quaternion

sys.path.insert(0, str(Path(__file__).parent))
sys.dont_write_bytecode=True
from blender_common import reset_scene, material

scene = reset_scene()
out = Path(sys.argv[sys.argv.index('--')+1]).resolve()
out.mkdir(parents=True, exist_ok=True)
if (out/'Soldier.blend').exists():
    raise FileExistsError('Choose a new milestone directory')
source = Path('ArtSource/Characters/Soldier/Tactical_Beard/Originals/v01')
b = next(source.glob('*.glb')).read_bytes()
assert hashlib.sha256(b).hexdigest() == 'e5a652f41a4f4ae211c4bbec41174b4e3945dc1ca5631eab2586de7c3b40c04b'
assert hashlib.sha256((source/'model.zip').read_bytes()).hexdigest() == 'b6f386a58637c36c7e96969a428b5c5c5b090c0469e3df7454835e4716a562a4'
n = struct.unpack_from('<I', b, 12)[0]
g = json.loads(b[20:20+n])
def read(i):
    a=g['accessors'][i];v=g['bufferViews'][a['bufferView']];typ={5126:'f',5125:'I',5123:'H'}[a['componentType']]
    return np.frombuffer(b,typ,count=a['count']*{'VEC3':3,'VEC2':2,'SCALAR':1}[a['type']],offset=28+n+v.get('byteOffset',0)+a.get('byteOffset',0)).reshape(a['count'],-1)
def meshes():
    for x in g['meshes'][::-1]:
        p=x['primitives'][0];a=p['attributes'];yield read(a['POSITION']),read(p['indices']).reshape(-1,3),read(a['TEXCOORD_0'])
def islands(v,f):
    w,idx=np.unique(v,axis=0,return_inverse=True);t=idx.ravel()[f]
    root=np.arange(len(w))
    for a,j in np.vstack([t[:,[0,1]],t[:,[1,2]]]):
        while root[a]!=a:a=root[a]
        while root[j]!=j:j=root[j]
        root[a]=j
    while np.any(root[root]!=root): root=root[root]
    return root[t[:,0]]

def pos(x,y,z):
    return Vector((x*.9,-z*.9,(1+y)*.9))

def ramp(x,a,h):
    t=max(0,min(1,(x-a)/(h-a)))
    return t*t*(3-2*t)

def texture(name,base):
    mat=material(name,'ffffff',0,.69)
    with tempfile.TemporaryDirectory() as temp:
        with zipfile.ZipFile(source/'model.zip') as archive:
            path=archive.extract('model/textures/'+base+'_albedo.jpg',temp)
        img=bpy.data.images.load(path)
        img.scale(1024,1024)
        if base=='Wermarcht':
            # Replace insignia and rank regions with plain fabric before tinting.
            pixels=np.empty(1024*1024*4,dtype='f')
            img.pixels.foreach_get(pixels)
            light=pixels.reshape(1024,1024,4)[::-1,:,:3].mean(2)
            for x,y,w,h in [(284,419,20,10),(165,226,25,29),(184,330,39,49)]:
                light[int((y-h)*1.707):int((y+h)*1.707),int((x-w)*1.707):int((x+w)*1.707)]=.06
            rgb=np.clip(.97+5.5*(light-.055),.42,1.55)[:,:,None]*np.array([.055,.088,.051])
            pixels.reshape(1024,1024,4)[::-1,:,:3]=rgb
            img.pixels.foreach_set(pixels)
        img.name=name+'_BaseColor'
        img.filepath_raw='//'+img.name+'.png'
        img.file_format='PNG'
        img.pack()
    node=mat.node_tree.nodes.new('ShaderNodeTexImage')
    node.image=img
    mat.node_tree.links.new(node.outputs[0],mat.node_tree.nodes['Principled BSDF'].inputs['Base Color'])
    return mat

cloth=texture('Forest','Wermarcht')
skin=texture('FaceHands','Skin')
eyes=texture('Eyes','Eye')
leather=material('Black leather','242322',0,.47)
iron=material('Oxidized steel','494b46',.66,.45)
red=material('Crimson','A32E38',0,.62)
black=material('Insignia','111518',0,.65)
green=material('Field steel','3D4E39',.22,.57)
rim=material('Rim wear','68705C',.48,.48)

arm=bpy.data.armatures.new('Military')
rig=bpy.data.objects.new('SK_Soldier',arm)
scene.collection.objects.link(rig)
bpy.context.view_layer.objects.active=rig
bpy.ops.object.mode_set(mode='EDIT')
def bone(name,start,end,parent=None,deform=True):
    k=arm.edit_bones.new(name)
    k.head=pos(*start)
    k.tail=pos(*end)
    if parent:k.parent=arm.edit_bones[parent]
    k.use_deform=deform
bone('root',(0,-1,0),(0,-.9,0),deform=False)
names=['pelvis','spine_01','spine_02','spine_03','neck_01','Head']
centers=[(.065,-.012),(.215,-.025),(.365,-.03),(.49,-.043),(.675,-.032),(.748,-.006),(.976,0)]
for i,key in enumerate(names):
    bone(key,(0,*centers[i]),(0,*centers[i+1]),names[i-1] if i else 'root')
bone('Mount_Helmet',(0,.9,0),(0,.96,0),'Head',False)
bone('Mount_Back',(0,.49,-.19),(0,.56,-.19),'spine_03',False)
bone('Mount_Chest',(0,.46,.16),(0,.53,.16),'spine_03',False)
for s,suffix in [(1,'_l'),(-1,'_r')]:
    for parent,keys,joints in [
    ('spine_03',['clavicle','upperarm','lowerarm','hand'],[(.037,.613,-.04),(.218,.596,-.064),(.415,.36,-.091),(.59,.2,.025),(.686,.056,.092)]),
    ('pelvis',['thigh','calf','foot','ball'],[(.108,.042,-.01),(.153,-.421,.018),(.18,-.895,-.046),(.19,-.955,.11),(.19,-.962,.2)])]:
        for key,j1,j2 in zip(keys,joints,joints[1:]):
            bone(key+suffix,(s*j1[0],*j1[1:]),(s*j2[0],*j2[1:]),parent)
            parent=key+suffix
    bone('Grip'+suffix,(s*.643,.131,.072),(s*.643,.19,.072),'hand'+suffix,False)
    bone('ForearmMount'+suffix,(s*.54,.29,-.03),(s*.52,.33,-.06),'lowerarm'+suffix,False)
bpy.ops.object.mode_set(mode='OBJECT')

def weights(point,role):
    x,y,z=point
    side='_l' if x>0 else '_r'
    x=abs(x)
    if role=='Head' or role=='Eyes': return {'Head':1}
    if role=='Hands':return {'hand'+side:1}
    if role=='Face':
        h=ramp(y,.68,.756)
        return {'Head':h,'neck_01':1-h}
    if role=='Pouches':return {'spine_01':1}
    if role.endswith(('_l','_r')): return {role:1}
    # Partition the A-pose into longitudinal bands with continuous joint transitions.
    w={}
    def blend(keys,values):
        prev=1
        for key,t in zip(keys,values+[0]):
            w[key]=prev-t
            prev=t
    if role=='Uniform' and x>.154 and y>.06 and x+.57*y>.493:
        shoulder=ramp(x+.15*(.59-y),.163,.304)
        elbow=ramp(.73*(x-.415)-.68*(y-.36),-.102,.102)
        wrist=ramp(.7*(x-.59)-.7*(y-.2),-.045,.048)
        clav=ramp(x,.154,.21)
        blend(['spine_03','clavicle'+side,'upperarm'+side,'lowerarm'+side,'hand'+side],
                                [clav,max(0,min(clav,shoulder)),elbow,wrist*.55])
    elif y<.154:
        hip=ramp(y,.145,-.076)*ramp(x+.55*max(0,-y),.012,.095)
        blend(['pelvis','thigh'+side,'calf'+side,'foot'+side,'ball'+side],
                                [hip,ramp(y,-.309,-.531),ramp(y,-.8,-.925),ramp(z,.077,.15)*ramp(y,-.88,-.948)])
    else:
        blend(names[:5],[ramp(y,.145,.25),ramp(y,.29,.41),ramp(y,.413,.55),.45*ramp(y,.627,.746)])
    return {k:t for k,t in w.items() if t>.0001}

def smooth_weights(verts,faces):
    # Average across UV seams using coincident positions. Keep the centre of the torso stable.
    coords,idx=np.unique(verts,axis=0,return_inverse=True)
    idx=idx.ravel()
    edges=idx[np.array(faces)]
    a,b=np.vstack((edges[:,[0,1]],edges[:,[1,2]],edges[:,[2,0]])).T
    a,b=np.r_[a,b],np.r_[b,a]
    names=list(arm.bones.keys())
    data=np.zeros((len(coords),len(names)))
    for j,q in enumerate(coords):
        for key,w in weights(q,'Uniform').items():data[j,names.index(key)]=w
    x,y,z=coords.T
    factor=np.where((np.abs(x)>.125)&(np.abs(x)<.37)&(y>.28),.7,
                                                                    np.where((y<.13)&(y>-.16),.26,0))[:,None]
    degree=np.maximum(1,np.bincount(a))[:,None]
    for _ in range(9):
        sums=np.zeros_like(data)
        np.add.at(sums,a,data[b])
        data+=(sums/degree-data)*factor
    return [{names[j]:row[j] for j in row.argsort()[-4:] if row[j]>.001} for row in data[idx]]

def paint_badges(v,f,u):
    # Rasterize the emblem into the existing UV islands so the cloth and patch always bend together.
    img=bpy.data.images['Forest_BaseColor']
    buf=np.empty(1024*1024*4,dtype='f')
    img.pixels.foreach_get(buf)
    pixels=buf.reshape(1024,1024,4)[::-1]
    for face in f:
        tri=v[face]
        x,y,z=tri.mean(0)
        if abs(x)<.185 or not .32<y<.70:continue
        uv=u[face]*1024
        lo=np.floor(uv.min(0)).astype(int).clip(0,1023)
        hi=np.ceil(uv.max(0)).astype(int).clip(0,1023)
        j,i=np.mgrid[lo[1]:hi[1]+1,lo[0]:hi[0]+1]
        st=np.stack((i.ravel(),j.ravel()),1)+.5
        ab=(st-uv[0])@np.linalg.inv(uv[1:]-uv[0])
        inside=(ab.min(1)>=-.025)&(ab.sum(1)<=1.025)
        X,Y,Z=(tri[0]+ab@(tri[1:]-tri[0])).T
        X=abs(X)-.315
        Y-=.504
        a=abs(Z+.087)/.058
        h=abs(.778*Y-.628*X)/.070
        radius=np.sqrt(a*a+h*h)
        patch=inside&(radius<1)&(.778*X+.628*Y>-.015)
        ink=(radius>.937)|((h<.54)&(a+.65*h<.77)&(a+.65*h>.47))|(a+h<.22)
        pixels[j.ravel()[patch],i.ravel()[patch],:3]=red.diffuse_color[:3]
        pixels[j.ravel()[patch&ink],i.ravel()[patch&ink],:3]=black.diffuse_color[:3]
    img.pixels.foreach_set(buf)
    img.update()
    img.pack()

def part(name,verts,faces,mats,indices,roles,uv=None,smooth=True):
    mesh=bpy.data.meshes.new(name)
    mesh.from_pydata([pos(*q) for q in verts],[],faces)
    mesh.update()
    obj=bpy.data.objects.new(name,mesh)
    scene.collection.objects.link(obj)
    for mat in mats:mesh.materials.append(mat)
    if uv is not None:
        layer=mesh.uv_layers.new()
        coords=uv[np.array(faces).ravel()].copy()
        coords[:,1]=1-coords[:,1]
        layer.data.foreach_set('uv',coords.ravel())
    for i,p in enumerate(mesh.polygons):
        p.use_smooth=smooth
        p.material_index=indices[i]
    corrected=smooth_weights(verts,faces) if name=="Uniform" else None
    for i,q in enumerate(verts):
        ws=corrected[i] if corrected else weights(q,roles if isinstance(roles,str) else roles[i])
        total=sum(ws.values())
        for key,t in ws.items():
            if t>0:
                group=obj.vertex_groups.get(key) or obj.vertex_groups.new(name=key)
                group.add([i],float(t/total),'REPLACE')
    obj.parent=rig
    mod=obj.modifiers.new('Military skin','ARMATURE')
    mod.object=rig
    return obj


# Classify disconnected hardware before compacting the vertex arrays.
for i,(v,f,u) in enumerate(meshes()):
    ids=islands(v,f)
    mats=[[cloth,leather,iron,red],[leather,iron],[skin],[eyes]][i]
    labels=np.full(len(f),-1,dtype=int)
    roles=['Uniform','Harness','Face','Eyes']
    groups=[roles[i]]*len(v)
    for key in np.unique(ids):
        mask=ids==key
        verts=np.unique(f[mask])
        x,y,z=v[verts].mean(0)
        count=int(mask.sum())
        if i==0:
            if count==564 or (count==58 and y>.63):continue
            labels[mask]=3 if count==124 else 2 if count in (58,78,192,28,12) else 0
        elif i==1:
            if y>.75:continue
            labels[mask]=1 if count in (53,192,28,12) else 0
            if y<.32:
                for j in verts:groups[j]='Pouches'
        else:
            labels[mask]=0
            if i==2 and y<.5:
                for j in verts:groups[j]='Hands'
    if not i: labels[v[f,1].mean(1)<-.655]=1
    keep=labels>=0
    vid,faces=np.unique(f[keep],return_inverse=True)
    obj=part(roles[i],v[vid],faces.reshape(-1,3).tolist(),mats,labels[keep],[groups[j] for j in vid],u[vid])
    if not i:
        paint_badges(v,f,u)

# Separate rolled steel shell, worn edge and chin strap. All fit one head mount.
rings=[(.878,.105,.126),(.852,.126,.148),(.856,.128,.15),(.861,.127,.148),
                            (.872,.111,.132),(.901,.105,.127),(.93,.1,.119),(.954,.091,.108),
                            (.975,.073,.086),(.991,.048,.057),(.998,.024,.028),(1,.003,.003)]
shell=[]; panels=[]; colors=[]
N=48
for j,(y,rx,rz) in enumerate(rings):
    for i in range(N):
        a=math.tau*i/N
        shell.append((.003+rx*math.sin(a),y+.025*max(0,math.cos(a))**2*max(0,1-j/7),rz*math.cos(a)))
        if j:
            k=(j-1)*N+i
            h=(j-1)*N+(i+1)%N
            panels.append((k,h,h+N,k+N))
            colors.append(1 if j==2 else 2 if j==1 else 0)
panels.extend([tuple(range(N-1,-1,-1)),tuple(range(len(shell)-N,len(shell)))])
colors.extend([2,0])
part('Helmet',shell,panels,[green,rim,leather],colors,'Head')
for s in (-1,1):
    points=[(.105,.876,.017),(.096,.818,.033),(.077,.754,.051),(.05,.704,.069),(.024,.693,.071),(0,.692,.071)]
    strap=[(.003+s*x,y,z+offset) for x,y,z in points for offset in [-.011,.011]]
    strip=part('ChinStrap',strap,[(i,i+1,i+3,i+2) for i in range(0,10,2)],[leather],[0]*5,'Head')
    strip.modifiers.new('Leather thickness','SOLIDIFY').thickness=.002

# Small matching helmet badge. Shared CON-019 E outline.
def badge(name,project,role):
    pts=[];polys=[];tags=[]
    def poly(xy,layer,tag):
        start=len(pts)
        pts.extend(project(x,y,layer) for x,y in xy)
        polys.append(tuple(range(start,len(pts))))
        tags.append(tag)
    for j in range(32):
        a,beta=[math.tau*k/32 for k in (j,j+1)]
        def edge(t,r):return (r*math.cos(t),r*math.sin(t))
        poly([(0,0),edge(a,.96),edge(beta,.96)],.003,0)
        poly([edge(a,.96),edge(a,1),edge(beta,1),edge(beta,.96)],.003,1)
    for sign in [-1,1]:
        poly([(sign*x,y) for x,y in [(.14,.51),(.43,.51),(.76,0),(.43,-.51),(.14,-.51),(.48,0)]],.008,1)
    poly([(0,.23),(.23,0),(0,-.23),(-.23,0)],.008,1)
    return part(name,pts,polys,[red,black],tags,role,smooth=False)

def on_helmet(x,y,h):
    return (.003+.029*x,.92+.029*y,.123-.010*y-.004*x*x+h*.6)
badge('HelmetMark',on_helmet,'Head')


# Transfer segment rotations in armature space. Quaternius faces -Y in its own local frame.
imported=set(scene.objects)
bpy.ops.import_scene.fbx(filepath=str(Path('ArtSource/Characters/Shared/Quaternius/v01/UAL1_Standard.fbx').resolve()))
library=set(scene.objects)-imported
src=next(o for o in library if o.type=='ARMATURE')
samples={}
for clip,fraction in [('Idle_Loop',.25),('Jog_Fwd_Loop',.12),('Fixing_Kneeling',.46),('Death01',1)]:
    action=next(a for a in bpy.data.actions if a.name.endswith('|'+clip))
    src.animation_data.action=action
    start,end=action.frame_range
    frame=round(start+(end-start)*fraction)
    scene.frame_set(frame)
    samples[clip]={p.name:p.matrix.copy() for p in src.pose.bones}
    print('SAMPLE',clip,frame,tuple(round(x,3) for x in src.pose.bones['pelvis'].head))
rest={k.name:k.matrix_local.copy() for k in src.data.bones}
for obj in library:bpy.data.objects.remove(obj,do_unlink=True)
for action in list(bpy.data.actions):bpy.data.actions.remove(action)
for p in rig.pose.bones:p.rotation_mode='QUATERNION'
def orient(vec,target):
    return vec.normalized().rotation_difference(Vector(target).normalized())

def pose(frame,title,clip,override):
    scene.frame_set(frame)
    scene.timeline_markers.new(title,frame=frame)
    sample=samples[clip]
    for p in rig.pose.bones:
        key=p.name
        basis=p.bone.matrix_local
        parent=p.parent
        loc=parent.matrix@parent.bone.matrix_local.inverted()@basis if parent else basis.copy()
        if key=='pelvis':
            loc.translation=sample[key].translation
        if key in sample and key!='root':
            q=sample[key].to_quaternion()@rest[key].to_quaternion().inverted()
            if key.startswith(('upperarm','lowerarm','hand','calf','thigh')):
                end={'upperarm':'lowerarm','lowerarm':'hand','hand':'middle_01','thigh':'calf','calf':'foot'}[key[:-2]]+key[-2:]
                aim=sample[end].translation-sample[key].translation
                if key in override:aim=override[key]
                q=orient(q@(p.bone.tail_local-p.bone.head_local),aim)@q
            if clip=='Death01' and key in ('spine_03','neck_01','Head'):
                # Account for the shell behind the skull when settling onto the floor.
                q=Quaternion((1,0,0),-.294)@q
            if key in override and key.startswith('foot'):q=Quaternion()
            if key.startswith('hand') and key in override:
                # Place the thumb side up for the grip review.
                q=Quaternion(Vector(aim).normalized(),math.radians(72 if key.endswith('_l') else -72))@q
            loc=Matrix.LocRotScale(loc.translation,q@basis.to_quaternion(),Vector((1,1,1)))
        p.matrix=loc
        bpy.context.view_layer.update()
        p.keyframe_insert('rotation_quaternion',frame=frame)
        if key=='pelvis':p.keyframe_insert('location',frame=frame)
    print(title,[(k,tuple(round(x,2) for x in rig.pose.bones[k].head)) for k in ('Head','hand_l','foot_l','foot_r')])
    # Ground the posed mesh, including the helmet and boot soles.
    scene.frame_set(frame)
    bpy.context.view_layer.update()
    deps=bpy.context.evaluated_depsgraph_get()
    low=min(v.co.z for obj in imported if obj.type=='MESH' for v in obj.evaluated_get(deps).data.vertices)
    pelvis=rig.pose.bones['pelvis']
    m=pelvis.matrix.copy()
    m.translation.z-=low
    pelvis.matrix=m
    pelvis.keyframe_insert('location',frame=frame)
pose(1,'Ready' ,'Idle_Loop',{})
pose(10,'Jog','Jog_Fwd_Loop',{})
pose(20,'Rifle aim','Idle_Loop',{'upperarm_r':(.015,-.14,-.205),'lowerarm_r':(.077,-.109,.245),
    'upperarm_l':(-.08,-.24,-.13),'lowerarm_l':(-.089,-.226,.172),'hand_r':(0,-1,.27),'hand_l':(0,-1,.21)})
pose(30,'Guard','Idle_Loop',{'upperarm_l':(.06,-.175,-.21),'lowerarm_l':(-.03,-.202,.15),'hand_l':(0,-.2,1),
    'upperarm_r':(-.02,-.035,-.25),'lowerarm_r':(.17,-.148,.06),'hand_r':(.7,-.5,.2)})
pose(40,'Kneel','Fixing_Kneeling',{'calf_l':(.015,-.11,-.45),'foot_l':1,'thigh_l':(.07,-.46,.035),'thigh_r':(-.055,.025,-.46)})
pose(50,'Death','Death01',{'upperarm_l':(.25,-.11,-.015),'upperarm_r':(-.23,.08,0),'lowerarm_l':(.23,-.08,.015),'lowerarm_r':(-.21,.05,.01),'hand_l':(.22,-.11,-.01),'hand_r':(-.22,.05,-.01)})
rig.animation_data.action.name='Review poses only'
scene.frame_start=1
scene.frame_end=50
for obj in imported:
    if obj.type!='MESH':continue
    for v in obj.data.vertices:
        assert abs(sum(w.weight for w in v.groups)-1)<.0001 and len(v.groups)<=4,(obj.name,v.index)
        assert all(obj.vertex_groups[w.group].name in arm.bones for w in v.groups)
print('CHECK',len(arm.bones),'bones',sum(len(o.data.loop_triangles) for o in imported if o.type=='MESH'),'triangles')
# Retain the bind pose via Armature > Rest Position.
scene.frame_set(1)
scene.render.fps=24
rig['Source']='Tactical_Beard / WW2 German Wehrmacht Soldier / CC BY 4.0 / modified'
rig['Review']='Static samples only: frames 1, 10, 20, 30, 40, 50. Disable action for export.'
rig.show_in_front=False
arm.display_type='STICK'
for area in bpy.context.screen.areas:
    if area.type=='VIEW_3D':
        area.spaces.active.region_3d.view_distance=3.2
        area.spaces.active.region_3d.view_location=(0,0,.94)
        area.spaces.active.shading.color_type='TEXTURE'
        area.spaces.active.overlay.show_extras=False
bpy.context.preferences.filepaths.file_preview_type='NONE'
bpy.ops.object.select_all(action='DESELECT')
rig.select_set(True)
bpy.context.view_layer.objects.active=rig
bpy.ops.wm.save_as_mainfile(filepath=str(out/'Soldier.blend'),compress=True)

