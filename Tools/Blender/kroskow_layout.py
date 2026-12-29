"""Shared residential layout for Blender and the temporary Unity review."""
from math import radians

def layout():
    parts = {'Street': [], 'Rooftop': []}
    section = 'Street'

    def place(name, x, y, z, width=1, yaw=0):
        # A shared six-metre material runs across the seams of each building.
        # Each depth plane starts at a different point on the tile.
        u = (z if yaw else x) + (z*.41 if not yaw else x*.31)
        v = y + (x*.17 if yaw else z*.23)
        if section == 'Rooftop':
            u += 2.1
            v += .37
        parts[section].append([name, x, y, z, width, yaw, u/6, v/6])

    def returns(start, end, depth, height, length):
        for x in (start+.4, end):
            for j in range(height):
                for i in range(length):
                    place('Wall', x, j, depth+i, yaw=90)
            for j in range(height):
                place('CornerStone', x-.4, j, depth)
        for x in (start, end-.18):
            place('Gable', x, height+.4, depth+.35)
            for i in range(2):
                place('RoofSide', x, height, depth+.35+i)

    def building(start, depth, bays, height):
        end = start+3*len(bays)
        returns(start, end, depth, height, 4)
        for index, kind in enumerate(bays):
            x = start+3*index
            if kind == 'Door':
                place('DoorBay', x, 0, depth)
                place('Door', x+.9, 0, depth)
            elif kind == 'Window':
                place('WindowBay', x, 0, depth)
                place('Window', x+.94, 1, depth)
            else:
                for j in range(3):
                    for dx in range(3):
                        place('Wall', x+dx, j, depth)

            if height == 7:
                place('WindowBay', x, 3, depth)
                place('Window', x+.94, 4, depth)
            for dx in range(3):
                place('Wall', x+dx, height-1, depth)
                place('Cornice', x+dx, height, depth)
                place('Parapet', x+dx, height, depth)
                place('Roof', x+dx, height+.4, depth+.35)
        place('Chimney', end-1.1, height+.85, depth+1.05)


    for i in range(-9,15):
        place('Street', i, 0, -1.5)
        for z in (1.5,2.5,3.5,4.5,5.5,6.5,7.5):
            place('Pavement', i, 0, z)
    # Recessed alley walls terminate the view at the back of each gap.
    for x in (-3,-2,8):
        for j in range(6):
            place('Wall',x,j,7.5)
    building(-9, 2.5, ['Window','Door'], 7)
    building(-1, 3.5, ['Door','Window','Window'], 7)
    building(9, 2.5, ['Window','Door'], 4)

    place('Pipe', 1.75, 0, 3.5)
    place('Pipe', 1.75, 3.2, 3.5)
    section = 'Rooftop'
    for i in range(-7,11):
        place('Street', i, 0, -1.5)
        for z in (1.5,2.5,3.5):
            place('Pavement',i,0,z)
    for i in range(9):
        x = i+2.2
        width = .8 if i==8 else 1
        place('LandingEnd' if i==8 else 'Landing',x,3.7,-1.5)
        place('Cornice',x,3.2,-1.5,width)
        place('Parapet',x,3.7,1.49,width)
        place('Roof',x,4.1,1.85,width)
    for x in (2.6,11):
        for j in range(3):
            for i in range(5):
                place('Wall',x,j,-1.5+i,yaw=90)
            place('CornerStone',x-.4,j,-1.5)
        for i in range(5):
            place('WallCap',x,3,-1.5+i,yaw=90)
        for i in range(3):
            place('Cornice',x,3.2,-1.5+i,yaw=90)
        for i in range(3,5):
            place('Edge',x,3.7,-1.5+i,yaw=90)
        side = 2.2 if x==2.6 else x-.18
        place('Gable',side,4.1,1.85)
        for i in range(2):
            place('RoofSide',side,3.7,1.85+i)
    place('DoorBay', 2.2, 0, -1.5)
    place('Door', 3.1, 0, -1.5)
    place('WindowBay', 5.2, 0, -1.5)
    place('Window', 6.14, 1, -1.5)
    for i in range(3):
        place('Wall', 8.2, i, -1.5)
        place('Wall', 9.2, i, -1.5)
        place('Joiner', 10.2, i, -1.5)
    place('Chimney', 8.8, 4.7, 2.8)
    place('Pipe', 9.87, 0, -1.5)

    return parts


def assemble(modules, out, parts):
    import bpy
    from mathutils import Euler
    for obj in modules.values():
        bpy.context.scene.collection.objects.unlink(obj)
    for section, elements in parts.items():
        collection = bpy.data.collections.new(section)
        bpy.context.scene.collection.children.link(collection)
        for name,x,y,z,width,yaw,u,v in elements:
            mesh = modules[name].data
            if any(mat.name == 'Plaster' for mat in mesh.materials):
                mesh = mesh.copy()
                uv = mesh.uv_layers.active.data
                for face in mesh.polygons:
                    if mesh.materials[face.material_index].name == 'Plaster':
                        for index in face.loop_indices:
                            uv[index].uv.x += u
                            uv[index].uv.y += v
            obj = bpy.data.objects.new(name, mesh)
            collection.objects.link(obj)
            obj.location = (x+(20 if section=='Rooftop' else 0),z,y)
            obj.rotation_euler.z = radians(yaw)
            obj.scale.x = width
    for screen in bpy.data.screens:
        for area in screen.areas:
            if area.type != 'VIEW_3D':
                continue
            view = area.spaces.active
            view.shading.type = 'SOLID'
            view.shading.color_type = 'TEXTURE'
            view.shading.show_cavity = True
            view.overlay.show_overlays = False
            view.region_3d.view_rotation = Euler((1.15,0,.32)).to_quaternion()
            view.region_3d.view_distance = 29
            view.region_3d.view_location = (11,1,4.5)
            view.region_3d.view_perspective = 'ORTHO'
    bpy.ops.wm.save_as_mainfile(filepath=str(out/'Kroskow-Assembly.blend'),compress=True)
