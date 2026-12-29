"""Local placements for the three Kroskow families. Coordinates are Unity metres."""
from math import ceil


def layout():
    families = {key: [] for key in ('B', 'C', 'D')}
    family = 'B'

    def place(name, x, y, z=0, width=1, height=1, yaw=0, facing='', depth=1):
        part = [name, x, y, z, width, height, yaw, facing]
        if depth != 1:
            part.append(depth)
        families[family].append(part)

    def span(name, start, length, y, z=0, height=1, facing=''):
        for i in range(ceil(length)):
            place(name, start+i, y, z, min(1, length-i), height, facing=facing)

    def wall(start, length, bottom, height, depth=0, facing=''):
        for j in range(ceil(height)):
            span('Wall', start, length, bottom+j, depth, min(1, height-j), facing)

    def sides(length, height, depth, facing=''):
        for x in (.4, length):
            for i in range(depth):
                for j in range(ceil(height)):
                    place('Wall', x, j, i, height=min(1,height-j), yaw=90, facing=facing)
            for j in range(ceil(height)):
                place('CornerStone', x-.4, j, height=min(1,height-j))

    # Commercial frontage. The two bays share a narrow masonry pier.
    width = 7.2
    sides(width, 5.2, 4)
    place('Shopfront', .6, 0)
    place('DoorBay', 3.6, 0)
    place('Door', 4.5, 0)
    for x in (.6,3.6):
        place('Window', x+.94, 3.32,-.23)
    for x in (0,6.6):
        wall(x,.6,0,3)
    wall(0,width,3,2.2)
    span('Cornice',0,width,3.06)
    span('Cornice',0,width,5.2)
    span('Parapet',0,width,5.2)
    span('Roof',0,width,5.6,.35)
    for x in (0,width-.18):
        place('Gable', x,5.6,.35)
        for i in range(2):
            place('RoofSide',x,5.2,.35+i)
    place('Chimney',5.9,6.1,1.2)
    place('Pipe',6.65,0)
    place('Pipe',6.65,3.2,height=.625)

    # Historic frontage. Each arch is a separate surround on the shared window.
    family = 'C'
    sides(11,4.6,3,'Stone')
    for x in (1,4,7):
        place('WindowBay',x,0,facing='Stone')
        place('Window',x+.94,1)
        place('StoneArch',x+.94,1,-.075)
    for x in (0,10):
        wall(x,1,0,3,facing='Stone')
    wall(0,11,3,1.6,facing='Stone')
    # Raised masonry courses and belt trim around the arched windows.
    for j in range(2):
        for i in range(11):
            place('Wall',i,.38*j,-.035,width=.986,height=.36,facing='Stone')
    for x in (3.8,6.8):
        for j in range(4):
            place('CornerStone',x,j,-.06)
    span('FlatEdge',0,11,.82,-.08)
    span('Cornice',0,11,4.6)
    span('Parapet',0,11,4.6)
    span('Roof',0,11,5,.35)
    for x in (0,10.82):
        place('Gable',x,5,.35)
        for i in range(2):
            place('RoofSide',x,4.6,.35+i)
    place('Chimney',9.65,5.5,1.2)
    place('Pipe',10.36,0)
    place('Pipe',10.36,3.2,height=.4375)

    # Service court. The rear wall sits at z=1.85 in the level. The foreground
    # roof begins seven metres from that wall's left edge, at z=-1.5.
    family = 'D'
    # The coping occupies the last 140 mm of the rear wall.
    cap_base = 4.5 - .14
    wall(0,19.5,3,cap_base-3,facing='Brick')
    wall(18,1.5,0,3,facing='Brick')
    span('FlatEdge',0,19.5,4.5)
    for x in (0,6,12):
        place('ServiceBay',x,0)
    for x in (3,9,15):
        place('WindowBay',x,0,facing='Brick')
        place('Window',x+.94,1)
    for x in (0,3,6,9,12,15,18):
        place('CornerStone',x,3)
        place('CornerStone',x,4,height=cap_base-4)
    # The belt course sits in front of the furthest projecting stone.
    for i in range(20):
        place('FlatEdge',i,3.14,-.27,min(1,19.5-i),depth=.4)
    for x in (3,9,15,18):
        for j in range(3):
            place('CornerStone',x,j,-.06)
    for x in (.4,19.5):
        for j in range(5):
            place('Wall',x,j,.4,width=.6,height=min(1,cap_base-j),yaw=90,facing='Brick')
    front = -3.35
    for x in (7,13):
        place('ServiceBay',x,0,front)
    for x in (10,16):
        place('WindowBay',x,0,front,facing='Brick')
        place('Window',x+.94,1,front)
    wall(19,.5,0,3,front,'Brick')
    # The 250 mm deck sits on the 3 m service bays without entering them.
    roof = 3.25
    for i in range(13):
        place('Landing',7+i,roof,front,min(1,12.5-i),height=.5)
    for x, start in ((7.4,.32),(19.5,.4)):
        for i in range(3):
            for j in range(3):
                place('Wall',x,j,front+i+start,width=min(1,3-start-i),
                      yaw=90,facing='Brick')

    # FlatEdge extends from -0.055 to +0.3 m along its depth axis.
    # Keep the fascia outside the slab and close the two front corners.
    depth = .4
    inset = .3*depth
    lip = .055*depth
    band = inset+lip
    for i in range(ceil(12.5+2*band)):
        place('FlatEdge',7-band+i,roof,front-inset,
              min(1,12.5+2*band-i),depth=depth)
    for i in range(3):
        place('FlatEdge',7-lip,roof,front+i,yaw=90,depth=depth)
        place('FlatEdge',19.5+lip,roof,front+i+1,yaw=-90,depth=depth)
    place('Pipe',18.76,0,front,height=3/3.2)
    place('Pipe',6.45,0,-.1,height=3/3.2)
    return families
