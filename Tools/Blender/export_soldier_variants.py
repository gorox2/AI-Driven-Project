"""Export modular soldier equipment and the shield motion with Blender 5.2.2.

Run from the repository root with -- NEW_OUTPUT_FOLDER. The two transfer
FBXs are intermediate inputs for the standalone Unity clip and grip mesh.
"""
import sys
from pathlib import Path

import bpy
from mathutils import Vector

source = (Path(__file__).resolve().parents[2] / "ArtSource/Characters/Soldier"
          / "Blender/v04/Variants")
output = Path(sys.argv[sys.argv.index("--") + 1]).resolve()
output.mkdir(exist_ok=False)


def select(objects):
    bpy.ops.object.select_all(action="DESELECT")
    for obj in objects:
        obj.select_set(True)
    bpy.context.view_layer.objects.active = objects[0]


def export(name, types, animation=False):
    bpy.ops.export_scene.fbx(
        filepath=str(output / (name + ".fbx")), use_selection=True,
        object_types=types, use_mesh_modifiers=False, add_leaf_bones=False,
        axis_forward="-Z", axis_up="Y", apply_scale_options="FBX_SCALE_UNITS",
        path_mode="STRIP", use_triangles=True, bake_anim=animation,
        bake_anim_use_nla_strips=False, bake_anim_use_all_actions=False,
        bake_anim_simplify_factor=0, bake_anim_step=1)


def gear(root, name):
    # Evaluate bevels and thickness in the equipment pivot's local space.
    deps = bpy.context.evaluated_depsgraph_get()
    parts = []
    for child in root.children:
        if child.type != "MESH":
            continue
        obj = child.evaluated_get(deps)
        mesh = bpy.data.meshes.new_from_object(obj)
        mesh.transform(root.matrix_world.inverted() @ obj.matrix_world)
        part = bpy.data.objects.new(child.name + " export", mesh)
        bpy.context.scene.collection.objects.link(part)
        parts.append(part)
    select(parts)
    if len(parts) > 1:
        bpy.ops.object.join()
    obj = bpy.context.object
    obj.name = obj.data.name = name
    print(name, len(obj.data.loop_triangles), flush=True)
    export(name, {"MESH"})
    bpy.data.objects.remove(obj, do_unlink=True)


def unity_vector(vector):
    return [-vector.x, vector.z, -vector.y]


def targets(rig, root, bone, name):
    # Position, forward and up for the equipment and its bone at each frame.
    frames = []
    for frame in range(1, 92):
        bpy.context.scene.frame_set(frame)
        row = []
        for matrix, forward in [(root.matrix_world, (0, -1, 0)),
                                (rig.pose.bones[bone].matrix, (0, 1, 0))]:
            row.extend(unity_vector(matrix.translation))
            row.extend(unity_vector(matrix.to_3x3() @ Vector(forward)))
            row.extend(unity_vector(matrix.to_3x3() @ Vector((0, 0, 1))))
        frames.append(" ".join(map(str, row)))
    (output / (name + ".txt")).write_text("\n".join(frames))


def load(name):
    bpy.ops.wm.open_mainfile(filepath=str(source / (name + ".blend")), use_scripts=False)
    bpy.context.scene.frame_set(1)
    return bpy.data.objects["SK_Soldier"]


def main():
    rig = load("Rifle")
    rifle = bpy.data.objects["Review rifle"]
    gear(rifle, "SM_BattleRifle")
    targets(rig, rifle, "hand_r", "Rifle")

    rig = load("Shield")
    shield = bpy.data.objects["Shield handle"]
    gear(shield, "SM_Shield")
    targets(rig, shield, "hand_l", "Shield")
    visor = bpy.data.objects["Visor mount"]
    gear(visor, "SM_Soldier_Visor")
    targets(rig, visor, "Head", "Visor")

    scene = bpy.context.scene
    scene.frame_start, scene.frame_end = 1, 91
    scene.frame_set(1)
    select([rig])
    export("AN_Soldier_GuardBreak", {"ARMATURE"}, animation=True)

    face = bpy.data.objects["Face"]
    rig.animation_data_clear()
    rig.data.pose_position = "REST"
    bpy.context.view_layer.update()
    shape = face.data.shape_keys.key_blocks["Shield grip"]
    shape.value = 0
    shape.name = "ShieldGrip"
    select([rig, face])
    export("SK_ShieldGrip", {"ARMATURE", "MESH"})


if __name__ == "__main__":
    main()
