"""Kroskow rooftop study. Run from the project checkout with Blender 5.2 in background mode."""
import bpy, bmesh, math, random, sys
from pathlib import Path
from mathutils import Vector, Matrix, Quaternion
from math import radians, sin, cos, pi
sys.dont_write_bytecode=True
root=Path.cwd()
out=Path(sys.argv[-3]).resolve()
out.mkdir(parents=True, exist_ok=False)
sys.path.insert(0,str(root/'Tools/Blender'))
import blender_common as bc
s=bc.reset_scene()
rng=random.Random(87)
rand=rng.uniform
pick=rng.choice
art=root/'AI_Driven_CaveOfGold/Assets/Art'
kit=root/'ArtSource/Environments/Kroskow/Trial/v03/Kroskow.blend'
with bpy.data.libraries.load(str(kit)) as (src,dst):
    dst.objects=[name for name in src.objects if name.startswith('SM_') and '.' not in name]
modules={obj.name[3:]:obj.data for obj in dst.objects}
def color(hex):
    return tuple((int(hex[i:i+2],16)/255)**2.2 for i in (0,2,4))+(1,)
def mat(name,c,metal=0,rough=.78,emission=0):
    m=bc.material(name,c,metal,rough)
    if emission:
        bs=m.node_tree.nodes.get('Principled BSDF')
        bs.inputs['Emission Color'].default_value=color(c)
        bs.inputs['Emission Strength'].default_value=emission
    return m
def obj(name,mesh,loc=(0,0,0)):
    ob=bpy.data.objects.new(name,mesh)
    s.collection.objects.link(ob)
    ob.location=loc
    return ob
def module(name,x,y,z,scale=(1,1,1),angle=0):
    ob=obj(name,modules[name],(x,y,z))
    ob.scale=scale
    ob.rotation_euler.z=angle
    return ob
def shader(m):
    return m.node_tree.nodes.get('Principled BSDF')
def weather(m,scale=3,amount=.35):
    nodes=m.node_tree.nodes
    links=m.node_tree.links
    tex=nodes.new('ShaderNodeTexNoise')
    tex.inputs['Scale'].default_value=scale
    tex.inputs['Detail'].default_value=5
    tex.inputs['Roughness'].default_value=.61
    pos=nodes.new('ShaderNodeTexCoord')
    links.new(pos.outputs['Object'],tex.inputs['Vector'])
    bs=shader(m)
    mix=nodes.new('ShaderNodeMixRGB')
    mix.blend_type='MULTIPLY'
    mix.inputs[0].default_value=amount
    mix.inputs[1].default_value=bs.inputs['Base Color'].default_value
    if bs.inputs['Base Color'].is_linked:
        links.new(bs.inputs['Base Color'].links[0].from_socket,mix.inputs[1])
    links.new(tex.outputs['Fac'],mix.inputs[2])
    links.new(mix.outputs[0],bs.inputs['Base Color'])
    bump=nodes.new('ShaderNodeBump')
    bump.inputs['Strength'].default_value=.28
    bump.inputs['Distance'].default_value=.045
    links.new(tex.outputs['Fac'],bump.inputs['Height'])
    if bs.inputs['Normal'].is_linked:
        links.new(bs.inputs['Normal'].links[0].from_socket,bump.inputs['Normal'])
    links.new(bump.outputs['Normal'],bs.inputs['Normal'])
for name in ('Tile','Plaster','Brick','Stone','Shutter'):
    weather(bpy.data.materials[name],2.3,.31)
glass=bpy.data.materials['Glass']
shader(glass).inputs['Emission Color'].default_value=color('FFAB4C')
shader(glass).inputs['Emission Strength'].default_value=1.15
dark=mat('Iron','323638',.53,.48)
brass=mat('Brass','C78E38',.7,.28)
stone=mat('Weathered ashlar','A49B8B')
brick=mat('Fired brick','935749')
timber=mat('Smoked oak','604135')
terracotta=mat('Terracotta','984832')
glint=mat('Lamp glass','FFAE52',0,.32,2.25)
for m in [stone,brick,timber,terracotta,dark]: weather(m,5,.48)
# Reusable low-poly parts are batched by material for the distant town.
groups={}
def meshdata(material):
    return groups.setdefault(material,([],[]))
def shape(material,coords,faces):
    vs,fs=meshdata(material)
    n=len(vs)
    vs.extend(coords)
    fs.extend([tuple(i+n for i in f) for f in faces])
def box(m,x,y,z,w,d,h):
    verts=[(x+a*w*.5,y+b*d*.5,z+c*h*.5) for c in (-1,1) for a,b in [(-1,-1),(1,-1),(1,1),(-1,1)]]
    shape(m,verts,[(0,3,2,1),(4,5,6,7),(0,1,5,4),(1,2,6,5),(2,3,7,6),(3,0,4,7)])
def batch(name,bevel=0):
    for m,(vs,fs) in groups.items():
        me=bpy.data.meshes.new(name)
        me.from_pydata(vs,[],fs)
        me.materials.append(m)
        ob=obj(name+' • '+m.name,me)
        if bevel:
            edge=ob.modifiers.new('Soft edges','BEVEL')
            edge.width=bevel
            edge.segments=2
    groups.clear()
def bar(m,p,q,r,n=10):
    p,q=Vector(p),Vector(q)
    axis=(q-p).normalized()
    u=axis.orthogonal().normalized()
    v=axis.cross(u)
    ring=[r*(cos(i*2*pi/n)*u+sin(i*2*pi/n)*v) for i in range(n)]
    shape(m,[tuple(a+b) for a in [p,q] for b in ring],[tuple(range(n-1,-1,-1)),tuple(range(n,2*n))]+[(i,(i+1)%n,(i+1)%n+n,i+n) for i in range(n)])
def light(name,position,energy,tint,kind='POINT',radius=.4,aim=None):
    data=bpy.data.lights.new(name,kind)
    data.color=color(tint)[:3]
    data.energy=energy
    if kind=='POINT': data.shadow_soft_size=radius
    if kind=='AREA': data.shape='DISK';data.size=radius
    if kind=='SUN': data.angle=radius
    ob=obj(name,data,position)
    if aim: ob.rotation_euler=(Vector(aim)-ob.location).to_track_quat('-Z','Y').to_euler()
    return ob
leafm=[mat('Autumn '+str(i),c) for i,c in enumerate(['A75829','BD7130','7F4126','C38A42'])]
# Choose the camera from the Kroskow gameplay pose, using Blender Z as Unity Y.
cam=obj('Gameplay camera',bpy.data.cameras.new('Gameplay camera'),(0,-9.14,5.52))
cam.rotation_euler=(radians(75),0,0)
cam.data.type='ORTHO'
cam.data.ortho_scale=40
cam.data.clip_end=170
s.camera=cam

# The street falls away below the gap. Each row has its own elevation, angle and spacing.
plasters=[mat('Limewash '+str(i),c) for i,c in enumerate(['B5A28E','A69B8D','C6AA80','958372','C0B5A4'])]
tiles=[mat('Fired clay '+str(i),c) for i,c in enumerate(['844632','734338','8A5944','644337','534749'])]
for m in plasters+tiles:weather(m,1.9,.44)
shade=mat('Window recess','252830')
amber=mat('Amber panes','F6A449',0,.42,2.1)
dim=mat('Distant lamps','FFAB58',0,.46,1.15)
def house(x,y,top,w,h,depth,angle,near):
    wall=pick(plasters)
    roof=pick(tiles)
    c,sn=cos(angle),sin(angle)
    def trans(u,v,z):
        return (x+c*u-sn*v,y+sn*u+c*v,z)
    def part(m,u,v,z,ww,dd,hh):
        pts=[trans(u+a*ww/2,v+b*dd/2,z+t*hh/2) for t in (-1,1) for a,b in [(-1,-1),(1,-1),(1,1),(-1,1)]]
        shape(m,pts,[(0,3,2,1),(4,5,6,7),(0,1,5,4),(1,2,6,5),(2,3,7,6),(3,0,4,7)])
    part(wall,0,0,top-h/2,w,depth,h)
    part(stone,0,0,top-.14,w+.13,depth+.13,.23)
    r=rand(.22,.42)*min(w,depth)
    e=w*.5+.16
    f=depth*.5+.16
    g=rand(.15,.37)*w
    verts=[trans(u,v,z) for u,v,z in [(-e,-f,top),(e,-f,top),(e,f,top),(-e,f,top),(-g,0,top+r),(g,0,top+r)]]
    shape(roof,verts,[(0,1,5,4),(1,2,5),(2,3,4,5),(3,0,4)])
    if near:
        for i in range(5):
            q=i/5
            bar(roof,trans(-e+(e-g)*q,-f*(1-q),top+r*q),trans(e-(e-g)*q,-f*(1-q),top+r*q),.036,6)
    for i in range(rng.randrange(1,3)):
        u=rand(-g,g)
        part(brick,u,0,top+r+.23,.34,.44,.97)
        part(stone,u,0,top+r+.72,.43,.52,.1)
        part(dark,u,0,top+r+.83,.24,.28,.16)
    for row in range(min(4,int(h/1.8))):
        z=top-1.08-row*1.84
        cols=max(2,int(w/1.35))
        for i in range(cols):
            u=(i+.5)*w/cols-w/2
            win=pick([amber,dim]) if rand(0,1)<.28 else shade
            part(shade,u,-depth/2-.025,z,.65,.06,.94)
            part(win,u,-depth/2-.065,z,.51,.03,.79)
            if near:
                part(timber,u,-depth/2-.095,z,.044,.025,.85)
                part(timber,u,-depth/2-.1,z+.16,.55,.025,.055)
                part(stone,u,-depth/2-.12,z-.47,.85,.27,.11)
                for side in [-1,1]:part(timber,u+.49*side,-depth/2-.06,z,.25,.08,.88)
    if near:
        for side in [-1,1]:
            part(stone,side*(w/2-.14),-depth/2-.04,top-h/2,.26,.1,h)
        part(dark,0,-depth/2-.11,top-.035,w+.26,.14,.11)
for depth,elevation in [(9,-5.8),(14,-5.1),(19,-5.5),(25,-5.8),(32,-7.4)]:
    if depth==19: batch('Near town')
    x=-23
    while x<23:
        w=rand(2.2,3.7)
        y=depth+rand(-.6,.8)
        z=elevation+rand(-.84,.84)+min(abs(x),12)*.08
        if depth==9 and 1<x<5:
            x+=w
            continue
        house(x,y,z,w,rand(5,9),rand(2.8,4.1),rand(-.53,.57),depth<=14)
        x+=w+rand(.2,.8)
batch('Near town')
house(3.35,16,-3.1,2.95,6,3.75,-.35,True)
house(5.83,22,-3.25,3.1,6,3.8,.46,True)
batch('Town')
# Clock tower with a copper spire and deep stone reveals.
cx,cy=-2.14,21
base=-4.8
box(stone,cx,cy,-1.25,2.28,2.32,7.1)
box(stone,cx,cy,2.72,1.45,1.51,.85)
for z in [-2.1,-.5,1.4,2.24,3.1]:
    box(stone,cx,cy,z,2.46,2.48,.15)
    box(dark,cx,cy,z-.09,2.39,2.39,.05)
for side in [-1,1]:
    for d in [-1,1]:
        box(stone,cx+side*1.04,cy+d*1.04,-1.4,.29,.32,7.35)
    box(shade,cx+side*.42,cy-1.185,-1.26,.42,.08,1.2)
    box(dim,cx+side*.42,cy-1.245,-1.26,.22,.036,.92)
    box(stone,cx+side*.96,cy-1.04,2.82,.32,.31,1.1)
    bar(dark,(cx+side*.96,cy-1.04,3.34),(cx+side*.96,cy-1.04,3.95),.15,6)
copper=mat('Aged copper','345D60',.36,.58)
weather(copper,2)
def spire(m,x,y,z,r,h,tip=.01,n=8):
    verts=[(x+q*cos(i*2*pi/n),y+q*sin(i*2*pi/n),z+dz) for q,dz in [(r,0),(tip,h)] for i in range(n)]
    shape(m,verts,[(i,(i+1)%n,(i+1)%n+n,i+n) for i in range(n)]+[tuple(range(n,2*n))])
spire(copper,cx,cy,3.16,1.34,1.26,.43)
spire(copper,cx,cy,4.42,.43,.68,.22)
bar(brass,(cx,cy,5.04),(cx,cy,5.62),.031)
for z,r in [(3.15,1.41),(4.44,.46)]:bar(dark,(cx,cy,z),(cx,cy,z+.07),r,8)
for y,r,m in [(1.19,.88,dark),(1.24,.80,brass),(1.29,.73,shade),(1.34,.66,glint)]:
    bar(m,(cx,cy-y,.98),(cx,cy-y-.05,.98),r,48)
for i in range(12):
    a=i*pi/6
    bar(dark,(cx+.51*sin(a),cy-1.4,.98+.51*cos(a)),(cx+.625*sin(a),cy-1.4,.98+.625*cos(a)),.022,6)
bar(dark,(cx,cy-1.42,.98),(cx+.39,cy-1.42,1.11),.032)
bar(dark,(cx,cy-1.43,.98),(cx-.31,cy-1.43,1.43),.023)
batch('Clock tower')
for ob in s.objects:
    if ob.name.startswith('Clock tower'):
        ob.scale=(.59,.59,.59)
        ob.location=(cx*.41,cy*.41,-1.23)
# Wooded ridges and the fortress. Heights follow the camera's 15 degree sightline.
def ridge(name,y,top,amplitude,tree_height,tint):
    base=mat(name,tint)
    weather(base,1.5,.37)
    trees=[mat(name+' pine '+str(i),c) for i,c in enumerate(['24434A','233A3E','374F48','283F41'])]
    def slope(x,d):
        return top+amplitude*(.46*sin(x*.42+y)+.26*sin(x*.91)+.18*cos(x*1.65+d*.17))-.065*d*d
    for i in range(4):
        d=i*1.55
        for j in range(80):
            a=-24+j*.6
            b=a+.6
            shape(base,[(a,y+d,slope(a,d)),(b,y+d,slope(b,d)),(b,y+d+1.55,slope(b,d+1.55)),(a,y+d+1.55,slope(a,d+1.55))],[(0,1,2,3)])
    for i in range(5400):
        x=rand(-21,21)
        d=rand(0,6)
        h=rand(.2,1.3)*tree_height
        m=pick(trees)
        z=slope(x,d)
        for k in range(4):
            spire(m,x,y+d,z+k*h*.17,h*.24*(1-k*.2),h*.41,.005,6)
    for j in range(80):
        a=-24+j*.6
        b=a+.6
        shape(base,[(a,y,slope(a,0)),(b,y,slope(b,0)),(b,y,-32),(a,y,-32)],[(0,1,2,3)])
    batch(name)
ridge('Near wooded ridge',28,-5.65,1.55,.75,'324A45')
ridge('Fortress hill',37,-6.65,1.4,.55,'334F4B')
ridge('Blue hills',50,-9.7,1.5,.58,'354A58')
ridge('Last ridge',66,-13.2,1.85,.41,'475867')
fy=36.5
for i,(x,h) in enumerate([(1.1,1.75),(2.1,1.1),(3.2,1.6),(4.1,2.5),(5.2,1.35),(6.2,1.8)]):
    z=-6.5
    box(stone,x,fy,z-2,1.3,1.5,4.1)
    box(stone,x,fy,z+h*.5,1.24,1.37,h)
    for k in range(6):
        box(stone,x-.53+k*.21,fy-.63,z+h+.09,.13,.19,.21)
    if i in [0,3,5]:
        spire(terracotta,x,fy,z+h+.13,.91,1.05,.03,4)
        bar(dark,(x,fy,z+h+1.16),(x,fy,z+h+1.52),.022,6)
    for k in range(3):
        if rng.random()<.6: box(dim,x-.35+k*.32,fy-.7,z+h-.56,.1,.03,.22)
batch('Fortress')
for ob in s.objects:
    if ob.name.startswith('Fortress •'):
        ob.scale=(.56,.56,.56)
        ob.location=(.18,fy*.44,-2.12)
# Bands of low cloud follow the rising terrain, leaving clear air around the action.
def cloudbank(y,z,thickness,opacity,seed):
    m=bpy.data.materials.new('Low mist')
    m.use_nodes=True
    nodes=m.node_tree.nodes
    links=m.node_tree.links
    nodes.clear()
    coord=nodes.new('ShaderNodeTexCoord')
    noise=nodes.new('ShaderNodeTexNoise')
    noise.noise_dimensions='4D'
    noise.inputs['W'].default_value=seed
    noise.inputs['Scale'].default_value=4.4
    noise.inputs['Detail'].default_value=5.0
    noise.inputs['Roughness'].default_value=.63
    noise.inputs['Distortion'].default_value=.36
    links.new(coord.outputs['Generated'],noise.inputs['Vector'])
    split=nodes.new('ShaderNodeSeparateXYZ')
    links.new(coord.outputs['Generated'],split.inputs[0])
    fade=nodes.new('ShaderNodeValToRGB')
    fade.color_ramp.elements[0].color=(0,0,0,1)
    fade.color_ramp.elements[1].color=(0,0,0,1)
    fade.color_ramp.elements.new(.46).color=(opacity,opacity,opacity,1)
    links.new(split.outputs['Z'],fade.inputs[0])
    mult=nodes.new('ShaderNodeMath')
    mult.operation='MULTIPLY'
    links.new(noise.outputs['Fac'],mult.inputs[0])
    links.new(fade.outputs[0],mult.inputs[1])
    blend=nodes.new('ShaderNodeMixShader')
    links.new(mult.outputs[0],blend.inputs[0])
    links.new(nodes.new('ShaderNodeBsdfTransparent').outputs[0],blend.inputs[1])
    emission=nodes.new('ShaderNodeEmission')
    emission.inputs[0].default_value=color('A6BBD3')
    emission.inputs[1].default_value=.83
    links.new(emission.outputs[0],blend.inputs[2])
    links.new(blend.outputs[0],nodes.new('ShaderNodeOutputMaterial').inputs[0])
    mesh=bpy.data.meshes.new('Mist band')
    mesh.from_pydata([(-23,0,-thickness),(23,0,-thickness),(23,0,thickness),(-23,0,thickness)],[],[(0,1,2,3)])
    mesh.materials.append(m)
    ob=obj('Valley mist '+str(y),mesh,(0,y,z-y*.268))
    ob.visible_shadow=False
    ob.visible_diffuse=False
    ob.visible_glossy=False
for y,z,w,a in [(12,.4,1.1,.4),(17,1.6,1.35,.5),(24,2.85,1.2,.54),(33,3.25,1.4,.7),(45,4.1,1.35,.68),(58,5.2,1.2,.45)]:
    cloudbank(y,z,w,a,y)
bark=mat('Bark','3A2C28')
def branch(p,d,length,depth):
    q=p+d*length
    bar(bark,p,q,.009*depth+.006,6)
    if depth==0:
        for i in range(5):
            c=q+Vector((rand(-.11,.11),rand(-.08,.08),rand(-.11,.11)))
            shape(pick(leafm),[c,c+Vector((.035,0,.025)),c+Vector((.02,.017,.07)),c+Vector((-.028,0,.04))],[(0,1,2,3)])
        return
    for side in [-1,1]:
        direction=(d+Vector((side*rand(.18,.48),rand(-.41,.41),rand(-.18,.16)))).normalized()
        branch(q,direction,length*rand(.59,.77),depth-1)
for x,y,z,h in [(1.35,6,-6.6,2.78),(7.26,6,-7.3,2.83),(-7.4,5,-2.8,2.65)]:
    branch(Vector((x,y,z)),Vector((0,0,1)),h,7)
batch('Bare autumn trees')
# Sky and altitude-dependent cloud texture.
sky=bpy.data.materials.new('Overcast evening')
sky.use_nodes=True
nodes=sky.node_tree.nodes
nodes.clear()
links=sky.node_tree.links
coord=nodes.new('ShaderNodeTexCoord')
noise=nodes.new('ShaderNodeTexNoise')
noise.inputs['Scale'].default_value=4
noise.inputs['Detail'].default_value=7
noise.inputs['Roughness'].default_value=.63
noise.inputs['Distortion'].default_value=.19
links.new(coord.outputs['Generated'],noise.inputs['Vector'])
ramp=nodes.new('ShaderNodeValToRGB')
ramp.color_ramp.elements[0].position=.26
ramp.color_ramp.elements[0].color=color('263B55')
ramp.color_ramp.elements[1].position=.75
ramp.color_ramp.elements[1].color=color('8198B1')
links.new(noise.outputs['Fac'],ramp.inputs['Fac'])
emit=nodes.new('ShaderNodeEmission')
emit.inputs['Strength'].default_value=.72
links.new(ramp.outputs['Color'],emit.inputs['Color'])
links.new(emit.outputs[0],nodes.new('ShaderNodeOutputMaterial').inputs['Surface'])
me=bpy.data.meshes.new('Sky')
me.from_pydata([(-24,0,-19),(24,0,-19),(24,0,19),(-24,0,19)],[],[(0,1,2,3)])
me.materials.append(sky)
back=obj('Sky',me,(0,90,-22))
back.visible_shadow=False
back.visible_diffuse=False
back.visible_glossy=False
s.world=bpy.data.worlds.new('Evening')
s.world.use_nodes=True
world=s.world.node_tree.nodes.get('Background')
world.inputs[0].default_value=color('A1BCE2')
world.inputs[1].default_value=.66
light('Blue hour',(-5,-9,13),1.8,'D2DFFF','SUN',.39,(0,0,0))
light('Last light',(6,7,10),820,'FFE2BA','AREA',6,(0,0,1))
light('Key',(-3,-5,6),315,'FFE2BD','AREA',4,(0,0,1))
s.render.engine='CYCLES'
s.cycles.samples=int(sys.argv[-1])
s.cycles.use_denoising=True
s.cycles.max_bounces=3
s.cycles.diffuse_bounces=2
s.cycles.glossy_bounces=2
s.cycles.transparent_max_bounces=12
s.cycles.use_adaptive_sampling=True
s.cycles.adaptive_threshold=.035
prefs=bpy.context.preferences.addons['cycles'].preferences
prefs.compute_device_type='CUDA'
prefs.refresh_devices()
for device in prefs.devices:device.use=device.type=='CUDA'
s.cycles.device='GPU'
s.render.resolution_x=int(sys.argv[-2])
s.render.resolution_y=round(s.render.resolution_x*24/40)
s.render.resolution_percentage=100
s.render.image_settings.file_format='PNG'
s.render.image_settings.color_mode='RGBA'
s.view_settings.view_transform='AgX'
s.view_settings.look='AgX - Medium High Contrast'
s.view_settings.exposure=-.08
s.view_layers[0].use_pass_mist=True
s.world.mist_settings.start=10
s.world.mist_settings.depth=80
s.world.mist_settings.falloff='LINEAR'
tree=bpy.data.node_groups.new('Atmosphere','CompositorNodeTree')
s.compositing_node_group=tree
tree.interface.new_socket(name='Image',in_out='OUTPUT',socket_type='NodeSocketColor')
nodes=tree.nodes
links=tree.links
rl=nodes.new('CompositorNodeRLayers')
mix=nodes.new('ShaderNodeMix')
mix.data_type='RGBA'
links.new(rl.outputs['Image'],mix.inputs[6])
mix.inputs[7].default_value=color('758CA8')
ramp=nodes.new('ShaderNodeValToRGB')
ramp.color_ramp.elements[0].position=.02
ramp.color_ramp.elements[0].color=(0,0,0,1)
ramp.color_ramp.elements[1].position=.79
ramp.color_ramp.elements[1].color=(.68,.68,.68,1)
ramp.color_ramp.elements.new(.25).color=(.18,.18,.18,1)
ramp.color_ramp.elements.new(.94).color=(.04,.04,.04,1)
links.new(rl.outputs['Mist'],ramp.inputs[0])
links.new(ramp.outputs[0],mix.inputs[0])
output=nodes.new('NodeGroupOutput')
links.new(mix.outputs[2],output.inputs[0])
alpha=nodes.new('CompositorNodeSetAlpha') if hasattr(bpy.types,'CompositorNodeSetAlpha') else None
if alpha:
    alpha.inputs['Type'].default_value='Replace Alpha'
    factor=nodes.new('ShaderNodeMath')
    factor.operation='MULTIPLY'
    links.new(ramp.outputs[0],factor.inputs[0])
    links.new(rl.outputs['Alpha'],factor.inputs[1])
    links.new(factor.outputs[0],mix.inputs[0])
    links.new(mix.outputs[2],alpha.inputs[0])
    links.new(rl.outputs['Alpha'],alpha.inputs[1])
    links.new(alpha.outputs[0],output.inputs[0])

def layer(ob):
    n=ob.name
    if n.startswith(('Near town','Bare autumn','Valley mist 12','Valley mist 17')):return 'Near'
    if n.startswith(('Town','Near wooded','Valley mist 24','Valley mist 33')):return 'Mid'
    if n.startswith('Clock tower'):return 'Clock'
    if n.startswith('Fortress •'):return 'Fortress'
    return 'Far'
# Additional valley slopes are isolated for the bridge.
ridge('Ravine near',9,-4.45,2.15,1.95,'273E43')
ridge('Ravine middle',19,-4.85,1.9,1.35,'384E50')
for band in ['Far','Mid','Near','Clock','Fortress','RavineNear','RavineMid']:
    for ob in s.objects:
        if ob.type!='MESH': continue
        if ob.name.startswith('Ravine near'): ob.hide_render=band!='RavineNear'
        elif ob.name.startswith('Ravine middle'): ob.hide_render=band!='RavineMid'
        elif band.startswith('Ravine'):
            ob.hide_render=not ob.name.startswith('Valley mist '+('12' if band=='RavineNear' else '24'))
        else: ob.hide_render=layer(ob)!=band
    s.render.film_transparent=band!='Far'
    s.render.filepath=str(out/('BG_Roof_'+band+'.png'))
    bpy.ops.render.render(write_still=True)
