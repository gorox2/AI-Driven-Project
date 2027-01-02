"""Generate seamless, dry Kroskow surface tiles. Run with Python, NumPy and Pillow."""
from pathlib import Path
import sys

import numpy as np
from PIL import Image

SIZE = 512
rng = np.random.default_rng(12)
y, x = np.mgrid[0:SIZE, 0:SIZE] / SIZE


def noise(nx, ny=None):
    ny = ny or nx
    field = rng.standard_normal((ny, nx))
    u, v = x*nx, y*ny
    i, j = u.astype(int), v.astype(int)
    a, b = u-i, v-j
    a, b = a*a*(3-2*a), b*b*(3-2*b)
    low = field[j,i]*(1-a) + field[j,(i+1)%nx]*a
    high = field[(j+1)%ny,i]*(1-a) + field[(j+1)%ny,(i+1)%nx]*a
    return low*(1-b) + high*b


def save(name, base, value, height):
    color = np.array(base) * np.clip(value, .5, 1.35)[...,None]
    dx = (np.roll(height, -1, 1)-np.roll(height, 1, 1))*.5
    dy = (np.roll(height, -1, 0)-np.roll(height, 1, 0))*.5
    normal = np.stack((-dx, dy, np.ones_like(dx)), axis=-1)
    normal /= np.linalg.norm(normal, axis=-1, keepdims=True)
    for suffix, pixels in [('Albedo', color), ('Normal', 127.5*(normal+1))]:
        image = Image.fromarray(np.clip(np.rint(pixels), 0, 255).astype('uint8'))
        image.save(out / f'T_Kroskow_{name}_{suffix}.png')


out = Path(sys.argv[1])
out.mkdir(parents=True)
grain = noise(256)*.45 + noise(128)*.4 + noise(64)*.3
wear = noise(4)*.55 + noise(12)*.35 + noise(32)*.2
pits = np.maximum(0, noise(96)+noise(180)*.6-1.2)
stain = np.maximum(0, noise(18,3)*.7 + wear-.45)
save('Stone', (134,128,117), 1+.09*wear+.085*grain-.17*pits,
     2*wear+1.25*grain-1.55*pits)
save('Cobbles', (105,101,98), 1+.095*wear+.07*grain-.14*pits,
     1.8*wear+1.1*grain-1.3*pits)
save('Brick', (156,87,59), 1+.105*wear+.08*grain-.17*pits,
     1.8*wear+1.15*grain-1.75*pits)
wood = noise(36,3)*.5 + noise(110,8)*.33 + noise(230,16)*.22
save('Timber', (102,69,47), 1+.13*wear+.23*wood+.065*grain,
     1.6*wood+.65*grain)
save('Tile', (155,72,49), 1+.16*wear+.09*grain-.18*pits-.07*stain,
     1.65*wear+1.05*grain-1.5*pits)

# One continuous six-metre wall tile. The damage field cuts through the finish
# into real courses, with broken edges, mortar, chipped faces and a shallow lip.
SIZE = 1024
y, x = np.mgrid[0:SIZE, 0:SIZE] / SIZE
grain = noise(512)*.35 + noise(255)*.35 + noise(120)*.32
roughness = noise(12)*.5 + noise(34)*.35 + noise(85)*.2
drips = noise(58,5)*.42 + noise(117,9)*.23 + noise(34,4)*.46
chips = noise(16)*.47 + noise(44)*.28 + noise(96)*.15 + grain*.16
# Periodic distances keep the scars continuous across the edges of the tile.
field = np.full_like(x, -1.0)
for cx, cy, w, h in ((.18,.14,.14,.092),(.52,.62,.099,.17),(.85,.85,.092,.09),
                     (.76,.28,.072,.06),(.34,.89,.056,.1),(.03,.47,.055,.10)):
    dx = (x-cx+.5)%1-.5
    dy = (y-cy+.5)%1-.5
    field = np.maximum(field, 1 - np.hypot(dx/w,dy/h))
field += .48*chips + .23*roughness - .14
exposure = np.clip((field+.022)*30,0,1)
lip = np.exp(-np.abs(field)*18)
stains = np.maximum(0, drips+.4*roughness+.45*noise(5)-.18)
cracks = np.exp(-np.abs(noise(7)+.19*noise(31)+.05*noise(88))*95)
cracks *= np.clip(.25+noise(5)+field*.4,0,1)
plaster = 1+.115*roughness+.07*grain-.17*stains-.19*cracks-.18*lip
plaster -= .12*np.maximum(0,noise(84)+grain-.95)
# Offset every other course, then vary the worn face of each individual brick.
rows, columns = 68, 27
row = np.floor(y*rows).astype(int)
u = x*columns+.5*(row%2)
col = np.floor(u).astype(int)%columns
brick_value = rng.uniform(.78,1.17,(rows,columns))[row,col]
edge = np.minimum(np.abs((u+.5)%1-.5)*2, np.abs((y*rows+.5)%1-.5))
face = np.clip((edge+.024*grain+.02*roughness-.054)*22,0,1)
mortar = np.array([143,127,109])*(.85+.09*grain+.12*roughness)[...,None]
brick = np.array([145,75,52])*(brick_value+.11*grain+.09*roughness)[...,None]
masonry = mortar*(1-face[...,None])+brick*face[...,None]
color = np.array([192,175,149])*plaster[...,None]*(1-exposure[...,None])
color += masonry*exposure[...,None]*(1-.35*lip[...,None])
height = 1.5*grain+1.8*roughness-2.8*cracks-1.8*lip+exposure*(2.4*face-5.8)
save('Plaster', color, 1, height)
