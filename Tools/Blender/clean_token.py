"""Blender 5.2.2: non-destructive HA04-09 shape review, before retopology."""
import hashlib
import json
import sys
from math import cos, sin, radians
from pathlib import Path

import bmesh
import bpy
import numpy as np
from mathutils import Vector
from mathutils.bvhtree import BVHTree

SOURCE = 'ee6ef521534bcfc49d6f9bc206dcbd3529f40dac9c392f6220a91583c3e87882'

# Non-separating edge loops on the pinned GLB import, in Blender vertex order.
# Derived from independent mesh cycles, excluding contractible finger/limb rings.
# Protect the complete original head including the fused hair and upper neck.
HEAD_Z = .640
CUTS = [
    [43164, 42411, 42423],
    [44106, 44065, 43879, 43940],
    [17222, 17489, 17265, 17255],
    [17031, 17086, 16909, 16814],
    [43808, 43725, 43702, 43567, 43375, 43649],
    [10006, 10011, 9830, 9594, 9397, 9360, 9439, 9785],
    [52171, 52517, 52407, 52483, 52105, 51832, 51734],
    [38598, 38083, 38009, 38042, 38184, 37747, 37818, 38664, 39157, 39364, 39371, 39389, 39159],
    [46070, 45694, 45289, 44875, 44498, 44516, 44639, 44793, 44782, 44943, 45310, 45687, 45731, 46254, 46556, 46469, 46480, 46087, 46369, 46409],
    [14026, 14831, 15053, 15341, 15726, 16176, 16658, 17188, 17042, 17469, 17078, 17448, 17776, 16900, 16835, 16948, 16575, 16192, 16209, 16059, 15955, 15416, 14992, 15056, 14781, 14419, 13979, 13907, 13829],
    [44472, 44960, 45505, 46578, 47456, 48560, 48993, 49159, 49218, 49358, 49122, 48783, 48272, 47932, 47865, 47918, 48016, 47990, 47887, 47587, 47239, 46606, 45727, 45321, 44489, 44288],
]


def soften(bm, verts, count, strength=0.5):
    for _ in range(count):
        bmesh.ops.smooth_vert(bm, verts=[v for v in verts if v.co.z < HEAD_Z], factor=strength,
                              use_axis_x=True, use_axis_y=True, use_axis_z=True)


def close_tunnels(bm):
    # Cut each thin bridge across its neck, then relax the two new caps
    # independently into the surrounding surface. Never fill arbitrary holes.
    bm.verts.ensure_lookup_table()
    points = list(bm.verts)
    edges = []
    for loop in CUTS:
        for i, j in zip(loop, loop[1:] + loop[:1]):
            edge = bm.edges.get((points[i], points[j]))
            if not edge or not edge.is_manifold:
                raise ValueError('Unexpected source indexing')
            edges.append(edge)
    bmesh.ops.split_edges(bm, edges=edges)
    borders = [e for e in bm.edges if e.is_boundary]
    caps = bmesh.ops.holes_fill(bm, edges=borders, sides=0)['faces']
    assert len(caps) == 2 * len(CUTS)
    rim = {v for f in caps for v in f.verts}
    patches = bmesh.ops.poke(bm, faces=caps)['verts']
    ring = rim | set(patches)
    soften(bm, ring, 9)
    for passes in [7, 4]:
        ring |= {e.other_vert(v) for v in ring for e in v.link_edges}
        soften(bm, ring, passes)


def ramp(x):
    t = np.clip(x, 0, 1)
    return t * t * (3 - 2 * t)


def sculpt(bm):
    soften(bm, bm.verts, 2, 0.23)
    pts = [v for v in bm.verts if v.co.z < HEAD_Z]
    p = np.array([tuple(v.co) for v in pts])*1000
    x,y,z = p.T
    a = abs(x)
    # Keep the watch and wrist anchors fixed. Give the thin palm more depth,
    # shorten the distal fingers slightly and relax the exaggerated spread.
    hand = ramp((a-361)/37)*ramp((102-z)/70)
    x -= np.sign(x)*(a-486)*.105*hand
    y += hand*(.24*(y-(-80+.31*z)) - 10*ramp((12-z)/81)
               - 9*ramp((457-a)/40))
    z += hand*(60-z)*.068
    # Add a small amount of forearm volume between cuff and wrist.
    axis_x=np.interp(z,[90,160,200,250,280],[488,465,441,403,386])
    axis_y=np.interp(z,[90,160,200,250,280],[-53,-36,-18,8,18])
    bulk=.08*ramp((z-115)/70)*ramp((280-z)/45)*ramp((a-295)/42)
    x+=(x-np.sign(x)*axis_x)*bulk
    y+=(y-axis_y)*bulk
    for v, co in zip(pts, p):
        v.co = co*.001

    for attempt in range(10):
        bm.faces.index_update()
        bm.faces.ensure_lookup_table()
        tree=BVHTree.FromBMesh(bm)
        hits=[(i,j) for i,j in tree.overlap(tree) if i<j and
              set(bm.faces[i].verts).isdisjoint(bm.faces[j].verts)]
        if not hits:
            break
        print("local intersections",len(hits),flush=True)
        patch={v for pair in hits for i in pair for v in bm.faces[i].verts}
        for _ in range(2+attempt//3):
            patch.update({e.other_vert(v) for v in patch for e in v.link_edges})
        soften(bm,patch,14,.65)
    bm.normal_update()


def head_signature(mesh, threshold):
    # Compare the coordinates and triangle connectivity independent of indexing.
    points = [tuple(v.co) for v in mesh.vertices]
    verts = sorted(p for p in points if p[2] >= threshold)
    faces = sorted(tuple(sorted(points[i] for i in f.vertices)) for f in mesh.polygons
                   if all(points[i][2] >= threshold for i in f.vertices))
    return verts, faces


def audit(obj):
    bm=bmesh.new()
    bm.from_mesh(obj.data)
    bmesh.ops.triangulate(bm,faces=list(bm.faces))
    bm.faces.index_update()
    bm.faces.ensure_lookup_table()
    tree=BVHTree.FromBMesh(bm)
    pairs=[(i,j) for i,j in tree.overlap(tree) if i<j and
           set(bm.faces[i].verts).isdisjoint(bm.faces[j].verts)]
    result=dict(vertices=len(bm.verts), triangles=len(bm.faces),
                euler=len(bm.verts)-len(bm.edges)+len(bm.faces),
                bad_edges=sum(not e.is_contiguous for e in bm.edges),
                bad_vertices=sum(not v.is_manifold for v in bm.verts),
                zero_area=sum(f.calc_area()<1e-13 for f in bm.faces),
                overlaps=len(pairs), volume=bm.calc_volume(signed=True))
    print(obj.name,result,flush=True)
    if pairs:
        centers=[tuple(bm.faces[i].calc_center_median()) for i,j in pairs]
        print('Intersections mm',np.unique(np.round(np.array(centers)*1000,-1),axis=0)[-12:].tolist())
    bm.free()
    return result


def previews(folder, body, original):
    scene=bpy.context.scene
    scene.render.engine='BLENDER_WORKBENCH'
    d=scene.display.shading
    d.light='STUDIO'
    d.color_type='SINGLE'
    d.single_color=(.63,.67,.71)
    d.show_cavity=True
    d.cavity_type='BOTH'
    d.show_shadows=True
    d.show_specular_highlight=False
    scene.display.render_aa='8'
    scene.world=bpy.data.worlds.new('Review')
    scene.world.color=(.035,.041,.05)
    bpy.ops.object.camera_add()
    scene.camera=cam=bpy.context.object
    cam.data.type='ORTHO'

    def render(name,center,angle,size,width,height):
        t=radians(angle)
        cam.location=Vector(center)+Vector((4*sin(t),-4*cos(t),0))
        cam.rotation_euler=(Vector(center)-cam.location).to_track_quat('-Z','Y').to_euler()
        cam.data.ortho_scale=size
        scene.render.resolution_x=width
        scene.render.resolution_y=height
        scene.render.resolution_percentage=100
        scene.render.filepath=str(folder/(name+'.png'))
        bpy.ops.render.render(write_still=True)

    # Matched two-up views with the original on the left. Same scale, lighting
    # and camera for both. Translation is only applied after saving the file.
    def compare(name,angle,center,separation,width,height,span):
        t=radians(angle)
        offset=Vector((cos(t),sin(t),0))*separation/2
        original.location=-offset
        body.location=offset
        render(name,center,angle,span,width,height)
        for obj in (body,original):
            obj.location=(0,0,0)

    compare('comparison',0,(0,0,.9),1.23,1280,984,2.54)
    compare('portrait',24,(0,0,1.65),.31,1000,516,.65)
    compare('profile',90,(0,0,.9),.56,700,980,1.96)
    original.hide_render=True
    render('face',(0,0,1.65),24,.325,560,560)
    render('front',(0,0,.90),0,1.94,690,1040)
    render('side',(0,0,.90),90,1.94,360,1040)
    render('hand',(.463,-.07,.93),-28,.30,510,510)
    render('back',(0,0,.9),180,1.94,690,1040)


def main():
    source,folder=map(Path,sys.argv[sys.argv.index('--')+1:])
    if hashlib.sha256(source.read_bytes()).hexdigest()!=SOURCE:
        raise ValueError('Expected the approved Meshy GLB working copy')
    folder.mkdir(exist_ok=False)
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.gltf(filepath=str(source))
    body,=bpy.context.scene.objects
    body.name='Token_Body'
    bm=bmesh.new()
    bm.from_mesh(body.data)
    bm.transform(body.matrix_world)
    body.matrix_world.identity()
    assert (len(bm.verts),len(bm.faces))==(61300,122688)
    bm.to_mesh(body.data)
    ref=body.copy()
    ref.data=body.data.copy()
    close_tunnels(bm)
    sculpt(bm)
    bm.to_mesh(body.data)
    bm.free()
    high=max(v.co.z for v in body.data.vertices)
    low=min(v.co.z for v in body.data.vertices)
    scale=1.80/(high-low)
    report={}
    for obj in (body,ref):
        for v in obj.data.vertices:
            v.co=(v.co+Vector((.0018,.004,-low)))*scale
            if obj==body and v.co.z<.002:
                v.co.z=0
        for face in obj.data.polygons:
            face.use_smooth=True
        obj.data.update()
        if obj!=ref:
            report[obj.name]=audit(obj)
    bpy.context.view_layer.update()
    report['height']=max(v.co.z for v in body.data.vertices)
    report['soles']=[min(v.co.z for v in body.data.vertices if v.co.x*s>0) for s in [-1,1]]
    threshold=(HEAD_Z+.010-low)*scale  # Exclude the shoulder transition band.
    expected=head_signature(ref.data,threshold)
    actual=head_signature(body.data,threshold)
    assert expected==actual
    report['unchanged_head_vertices'], report['unchanged_head_faces']=map(len,expected)
    check=report[body.name]
    assert check['euler']==-44+2*len(CUTS) and check['volume']>0
    assert not any(check[k] for k in ('bad_edges','bad_vertices','zero_area','overlaps'))
    (folder/'checks.json').write_text(json.dumps(report,indent=2))
    assert abs(report['height']-1.8)<1e-5 and report['soles']==[0,0]
    bpy.context.preferences.filepaths.file_preview_type = "NONE"
    bpy.ops.wm.save_as_mainfile(filepath=str(folder/'Token-review.blend'))
    bpy.context.scene.collection.objects.link(ref)
    previews(folder,body,ref)


if __name__=='__main__':
    main()
