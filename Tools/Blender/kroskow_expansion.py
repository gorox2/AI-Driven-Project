"""Four architectural additions to the approved Kroskow kit."""
import math

import bpy


def build(box, finish, parts, mats):
    # Shop bay. The jambs and the recessed entrance share a 3 m grid cell.
    for x in (0, 2.8):
        box('Stone', x, 0, 0, .2, .4, 2.54)
        box('Shutter', x, -.09, .29, .2, .11, 2.18)
    box('Plaster', 0, 0, 2.54, 3, .4, .46, 0)
    box('Trim', 0, -.14, 2.4, 3, .18, .36)
    box('Shutter', .06, -.16, 2.46, 2.88, .04, .24)
    for z in (2.39, 2.75):
        box('Stone', 0, -.2, z, 3, .24, .07)
    box('Recess', .2, .25, .03, 2.6, .12, 2.37)
    box('Stone', .2, 0, 0, 2.6, .28, .08)
    box('Shutter', .25, .11, .08, .85, .1, 2.3)
    box('Glass', .33, .08, 1.04, .69, .04, 1.24)
    for z in (.17, .56):
        box('Trim', .33, .07, z, .69, .05, .28)
    box('Stone', .93, .02, 1, .045, .08, .12)
    box('Shutter', 1.17, .03, .08, 1.62, .2, .52)
    box('Stone', 1.13, -.13, .60, 1.67, .32, .09)
    box('Glass', 1.18, .125, .69, 1.61, .05, 1.66)
    for x in (.2, 1.1, 1.93, 2.75):
        box('Trim', x, -.025, .08, .055, .18, 2.32)
    for z in (1.96, 2.32):
        box('Trim', .2, -.04, z, 2.6, .2, .05)
    finish('Shopfront')

    # A full masonry arch frames the existing shuttered window. Its spring
    # line clears the lintel and the projecting keystone breaks the outline.
    for x in (-.31, 1.27):
        for row in range(5):
            box('Stone', x, -.23, -.1+row*.4, .16, .25, .392, .014)
        box('Stone', x-.025, -.26, 1.9, .21, .29, .11)
    for i in range(11):
        a = math.pi*(i+.015)/11
        b = math.pi*(i+.985)/11
        outer = .99 if i==5 else .87
        inner = .69
        points = [(r*math.cos(t)+.56, 2.0+r*math.sin(t))
                  for r,t in ((inner,a),(outer,a),(outer,b),(inner,b))]
        vertices = [(x,y,z) for y in (-.29 if i==5 else -.23, .02) for x,z in points]
        faces = [(0,1,2,3),(7,6,5,4),(0,4,5,1),(1,5,6,2),(2,6,7,3),(3,7,4,0)]
        mesh = bpy.data.meshes.new('Voussoir')
        mesh.from_pydata(vertices, [], faces)
        obj = bpy.data.objects.new('Voussoir',mesh)
        bpy.context.scene.collection.objects.link(obj)
        mesh.materials.append(mats['Stone'])
        parts.append(obj)
    finish('StoneArch')

    # Inset steel service opening with a fixed slatted panel and transom.
    for x in (0, 2.8):
        box('Brick', x, 0, 0, .2, .32, 3)
        box('Recess', x+.02, -.10, 0, .16, .16, 2.94)
        for z in (.12, 1.38, 2.64):
            box('Stone', x+.065, -.12, z, .07, .025, .07)
    box('Recess', .2, .16, 0, 2.6, .12, 2.88)
    for row in range(17):
        box('Trim', .2, .09, .08+row*.128, 2.6, .09, .12)
    for x in (.23, 1.45, 2.67):
        box('Recess', x, -.03, .06, .1, .14, 2.27)
    box('Stone', .2, -.12, 0, 2.6, .3, .075)
    box('Glass', .2, .07, 2.36, 2.6, .1, .48)
    for i in range(5):
        box('Recess', .2+i*.64, -.035, 2.36, .05, .18, .48)
    for z in (2.26,2.84):
        box('Recess', 0, -.12, z, 3, .22, .13)
    finish('ServiceBay')

    # Three adjacent solids. Only the coping contributes a top surface.
    box('Stone', 0, 0, -.14, 1, .3, .126, 0)
    box('Recess', 0, -.055, -.12, 1, .055, .106, .005)
    box('Trim', 0, -.055, -.014, 1, .355, .014, .005)
    finish('FlatEdge')
