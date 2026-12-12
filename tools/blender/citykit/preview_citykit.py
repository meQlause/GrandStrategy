import math
import os
import sys

import bpy
from mathutils import Vector

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))


def script_args():
    argv = sys.argv
    return argv[argv.index("--") + 1:] if "--" in argv else []


def color_material(layer):
    mat = bpy.data.materials.new("vc_" + layer)
    mat.use_nodes = True
    nodes = mat.node_tree.nodes
    node = nodes.new("ShaderNodeVertexColor")
    node.layer_name = layer
    mat.node_tree.links.new(node.outputs["Color"], nodes["Principled BSDF"].inputs["Base Color"])
    nodes["Principled BSDF"].inputs["Roughness"].default_value = 0.85
    return mat


def import_asset(fbx_dir, name, x, y):
    bpy.ops.import_scene.fbx(filepath=os.path.join(fbx_dir, name + ".fbx"))
    for other in bpy.context.selected_objects:
        if other.name.split(".")[0].endswith("_LOD1"):
            bpy.data.objects.remove(other)
    obj = [o for o in bpy.context.scene.objects if o.select_get()][0]
    obj.location = (x, y, 0)
    layer = obj.data.color_attributes[0].name
    obj.data.materials.clear()
    obj.data.materials.append(color_material(layer))
    return obj


def ground(size, color):
    bpy.ops.mesh.primitive_plane_add(size=size)
    plane = bpy.context.active_object
    mat = bpy.data.materials.new("ground")
    mat.use_nodes = True
    nodes = mat.node_tree.nodes
    noise = nodes.new("ShaderNodeTexNoise")
    noise.inputs["Scale"].default_value = 6.0
    ramp = nodes.new("ShaderNodeValToRGB")
    ramp.color_ramp.elements[0].color = (color[0] * 0.75, color[1] * 0.75, color[2] * 0.7, 1)
    ramp.color_ramp.elements[1].color = (color[0] * 1.1, color[1] * 1.1, color[2], 1)
    links = mat.node_tree.links
    links.new(noise.outputs["Fac"], ramp.inputs["Fac"])
    links.new(ramp.outputs["Color"], nodes["Principled BSDF"].inputs["Base Color"])
    nodes["Principled BSDF"].inputs["Roughness"].default_value = 1.0
    plane.data.materials.append(mat)


def lights(scene):
    sun = bpy.data.lights.new("sun", "SUN")
    sun.energy = 4.2
    sun.color = (1.0, 0.95, 0.86)
    sun.angle = math.radians(3)
    obj = bpy.data.objects.new("sun", sun)
    scene.collection.objects.link(obj)
    obj.rotation_euler = (math.radians(48), 0, math.radians(35))
    world = bpy.data.worlds.new("sky")
    world.use_nodes = True
    world.node_tree.nodes["Background"].inputs["Color"].default_value = (0.55, 0.68, 0.85, 1)
    world.node_tree.nodes["Background"].inputs["Strength"].default_value = 0.9
    scene.world = world


def camera(scene, target, distance, pitch_deg, yaw_deg, lens):
    cam = bpy.data.cameras.new("cam")
    cam.lens = lens
    cam.clip_start = 0.01
    obj = bpy.data.objects.new("cam", cam)
    scene.collection.objects.link(obj)
    pitch, yaw = math.radians(pitch_deg), math.radians(yaw_deg)
    offset = Vector((math.sin(yaw) * math.cos(pitch), -math.cos(yaw) * math.cos(pitch), math.sin(pitch))) * distance
    obj.location = Vector(target) + offset
    obj.rotation_euler = (-offset).to_track_quat("-Z", "Y").to_euler()
    scene.camera = obj
    return obj


def setup(scene, width, height):
    scene.render.engine = "BLENDER_EEVEE"
    scene.render.resolution_x, scene.render.resolution_y = width, height
    scene.eevee.taa_render_samples = 32
    scene.view_settings.view_transform = "AgX"
    scene.render.image_settings.file_format = "PNG"


def render_sheet(fbx_dir, out_path, names, view):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    scene = bpy.context.scene
    setup(scene, 1800, 1000)
    lights(scene)
    ground(40, (0.24, 0.36, 0.16))
    for name, (x, y) in names:
        import_asset(fbx_dir, name, x, y)
    camera(scene, view["target"], view["distance"], view["pitch"], view["yaw"], view["lens"])
    scene.render.filepath = out_path
    bpy.ops.render.render(write_still=True)


REGIONS = ["nusantara", "europe", "mena", "east_asia", "americas", "south", "future"]
SHEET = {"target": (0.4, 0.2, 0), "distance": 5.6, "pitch": 48, "yaw": 12, "lens": 50}
CLOSE = {"target": (0.0, 0.0, 0.03), "distance": 1.0, "pitch": 40, "yaw": 20, "lens": 50}
FOREST = {"target": (0.0, 0.0, 0), "distance": 2.2, "pitch": 45, "yaw": 15, "lens": 50}
FOREST_CLOSE = {"target": (0.0, 0.0, 0.02), "distance": 0.55, "pitch": 38, "yaw": 25, "lens": 50}
BIOMES = {"forest_tropical": 3, "forest_temperate": 3, "forest_boreal": 3, "plantation_palm": 2}


def tiled(biome, variants, tile):
    cells = []
    for i in range(-1, 2):
        for j in range(-1, 2):
            cells.append((f"{biome}_v{(i * 2 + j * 5) % variants}", (i * tile, j * tile)))
    return cells


def main():
    fbx_dir, out_dir = script_args()[:2]
    os.makedirs(out_dir, exist_ok=True)
    for region in REGIONS:
        trio = [(f"city_{region}_small", (-1.6, 0.0)), (f"city_{region}_medium", (-0.4, 0.0)),
                (f"city_{region}_large", (1.5, 0.0))]
        render_sheet(fbx_dir, os.path.join(out_dir, f"{region}_sizes.png"), trio, SHEET)
        render_sheet(fbx_dir, os.path.join(out_dir, f"{region}_close.png"), [(f"city_{region}_large", (0, 0))], CLOSE)
    for biome, variants in BIOMES.items():
        render_sheet(fbx_dir, os.path.join(out_dir, f"{biome}_tiled.png"), tiled(biome, variants, 0.5), FOREST)
        render_sheet(fbx_dir, os.path.join(out_dir, f"{biome}_close.png"), [(f"{biome}_v0", (0, 0))], FOREST_CLOSE)


if __name__ == "__main__":
    main()
