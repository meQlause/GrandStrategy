import argparse
import json
import math
import sys
from pathlib import Path

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE))

import bpy  # noqa: E402
import uk_bake  # noqa: E402
from uk_bake import new_material, new_world  # noqa: E402
from mathutils import Vector  # noqa: E402

TARGET = Vector((0.9, 0.0, 1.15))
VIEWS = {"front34": (32, 20, 15.5), "side": (90, 6, 15.5), "rear34": (212, 24, 15.5), "game": (-58, 50, 22.0)}


def parse():
    argv = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
    parser = argparse.ArgumentParser()
    parser.add_argument("--work", required=True)
    parser.add_argument("--mode", required=True)
    parser.add_argument("--samples", type=int, default=96)
    return parser.parse_args(argv)


def stage(res, samples):
    scene = bpy.context.scene
    uk_bake.use_gpu()
    scene.cycles.samples = samples
    scene.cycles.use_denoising = True
    scene.render.resolution_x, scene.render.resolution_y = res
    scene.render.film_transparent = False
    scene.view_settings.view_transform = "Standard"
    world = scene.world or new_world()
    scene.world = world
    world.color = (0.42, 0.46, 0.52)
    bg = world.node_tree.nodes.get("Background") if world.node_tree else None
    if bg is not None:
        bg.inputs["Color"].default_value = (0.42, 0.46, 0.52, 1.0)
        bg.inputs["Strength"].default_value = 0.38
    sun = bpy.data.objects.get("sun") or bpy.data.objects.new("sun", bpy.data.lights.new("sun", "SUN"))
    if sun.name not in scene.collection.objects:
        scene.collection.objects.link(sun)
    sun.data.energy, sun.data.angle = 2.3, math.radians(3.0)
    sun.rotation_euler = (math.radians(42), 0.0, math.radians(-35))
    ground()


def ground():
    if bpy.data.objects.get("ground"):
        return
    mesh = bpy.data.meshes.new("ground")
    s = 80.0
    mesh.from_pydata([(-s, -s, 0), (s, -s, 0), (s, s, 0), (-s, s, 0)], [], [(0, 1, 2, 3)])
    obj = bpy.data.objects.new("ground", mesh)
    bpy.context.scene.collection.objects.link(obj)
    mat = new_material("ground")
    bsdf = mat.node_tree.nodes.get("Principled BSDF")
    bsdf.inputs["Base Color"].default_value = (0.2, 0.2, 0.19, 1.0)
    bsdf.inputs["Roughness"].default_value = 0.95
    mesh.materials.append(mat)


def camera(view, focal=50.0, target=TARGET):
    az, el, dist = view
    scene = bpy.context.scene
    cam = scene.camera
    if cam is None:
        cam = bpy.data.objects.new("cam", bpy.data.cameras.new("cam"))
        scene.collection.objects.link(cam)
        scene.camera = cam
    cam.data.lens = focal
    a, e = math.radians(az), math.radians(el)
    cam.location = target + Vector((math.cos(e) * math.cos(a), math.cos(e) * math.sin(a), math.sin(e))) * dist
    cam.rotation_euler = (target - cam.location).to_track_quat("-Z", "Y").to_euler()


def shoot(path):
    bpy.context.scene.render.filepath = str(path)
    bpy.ops.render.render(write_still=True)
    print("[uk] wrote", Path(path).name, flush=True)


def only(*names):
    for obj in bpy.data.objects:
        if obj.type == "MESH" and obj.name != "ground":
            obj.hide_render = obj.name not in names


def clay(obj):
    mat = new_material("clay")
    mat.node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = (0.5, 0.5, 0.48, 1.0)
    obj.data.materials.clear()
    obj.data.materials.append(mat)


def context(args):
    style = json.loads((HERE / "unit_style.json").read_text(encoding="utf-8"))
    work = Path(args.work)
    return style, work, style["tank"]["name"]
