import argparse
import json
import math
import os
import sys

import bpy
import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))

import wm_city
import wm_geo
import wm_lod
import wm_scene
import wm_state
from wm_field import Heightfield
from wm_geo import merge
from wm_place import build_props
from wm_util import Projection, load_json, lin, palette, script_args


def parse():
    parser = argparse.ArgumentParser()
    parser.add_argument("--config", required=True)
    parser.add_argument("--dem", required=True)
    parser.add_argument("--out", required=True)
    parser.add_argument("--mode", required=True)
    parser.add_argument("--level", default="")
    parser.add_argument("--scale", type=float, default=1.0)
    return parser.parse_args(script_args())


def ink_material(code):
    material = bpy.data.materials.new("label_ink")
    material.node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = (*lin(code), 1.0)
    return material


def build_level(cfg, dem, name):
    shot = wm_lod.level_shot(cfg, name)
    level = cfg["zoom"]["levels"][name]
    proj = Projection(cfg["origin"]["lon"], cfg["origin"]["lat"])
    bpy.ops.wm.read_factory_settings(use_empty=True)
    world = wm_state.resolve(cfg, cfg["zoom"]["state"])
    hf = Heightfield(cfg, dem, proj, shot)
    wm_city.apply_state(hf, cfg, proj, shot, world)
    pc = palette(cfg["prop_colors"])
    wm_geo.STATS["instances"] = 0
    parts = [p for p in [build_props(hf, pc, shot, proj, cfg, world)] if p is not None]
    if level["border_km"]:
        parts += wm_lod.border_parts(hf, proj, pc, cfg, level["border_km"])
    props = merge(parts) if parts else None
    scene = wm_scene.WorldMap(cfg, shot, hf, props, proj)
    if level["label_km"]:
        material = ink_material(cfg["zoom"]["label_color"])
        for text, x, y, size in wm_lod.label_specs(cfg, proj, level["label_km"]):
            near = np.linspace(-size * 2, size * 2, 5)
            top = float(max(hf.z_at(min(max(x + dx, hf.x[0]), hf.x[-1]), min(max(y + dy, hf.y[0]), hf.y[-1])) for dx in near for dy in near))
            wm_scene.add_text(text, (x, y, top + level["label_km"] * 0.3), size, material)
    return scene, hf, props, shot


def level_stats(scene, hf, props):
    depsgraph = bpy.context.evaluated_depsgraph_get()
    tris, objects = 0, 0
    for obj in bpy.context.scene.objects:
        if obj.type in ("MESH", "FONT"):
            mesh = obj.evaluated_get(depsgraph).to_mesh()
            mesh.calc_loop_triangles()
            tris += len(mesh.loop_triangles)
            objects += 1
    return {"triangles": tris, "terrain_triangles": 2 * (hf.elev.shape[0] - 1) * (hf.elev.shape[1] - 1), "objects": objects, "placed_instances": wm_geo.STATS["instances"]}


def still(cfg, dem, out, name, scale):
    scene, hf, props, shot = build_level(cfg, dem, name)
    wm_scene.setup_cycles(bpy.context.scene, shot, scale)
    stats = level_stats(scene, hf, props)
    scene.render(os.path.join(out, f"zoom_{name}.png"))
    with open(os.path.join(out, f"zoom_{name}_stats.json"), "w", encoding="utf-8") as handle:
        json.dump(stats, handle, indent=1)
    print(name, json.dumps(stats), flush=True)


def smooth(t):
    return t * t * (3 - 2 * t)


def frame_width(anim, i):
    first, last = anim["scenes"][0][1], anim["width_final"]
    return math.exp(math.log(first) + (math.log(last) - math.log(first)) * smooth(i / (anim["frames"] - 1)))


def frame_camera(cfg, w):
    zoom = cfg["zoom"]
    a, b = zoom["levels"]["Z1"]["camera"], zoom["levels"]["Z4"]["camera"]
    s = (math.log(zoom["animation"]["scenes"][0][1]) - math.log(w)) / (math.log(zoom["animation"]["scenes"][0][1]) - math.log(zoom["animation"]["width_final"]))
    return {"lon": a["lon"] + (b["lon"] - a["lon"]) * s, "lat": a["lat"] + (b["lat"] - a["lat"]) * s, "width_km": w, "tilt": wm_lod.tilt_for(cfg, w), "focal": zoom["focal"]}


def plan(cfg):
    anim = cfg["zoom"]["animation"]
    scenes = anim["scenes"]
    frames = []
    for i in range(anim["frames"]):
        w = frame_width(anim, i)
        layers = [[name, 1.0] for name, hi, lo in scenes if lo <= w * 1.001 and w <= hi * 1.001]
        for k in range(1, len(scenes)):
            hi_k, lo_prev = scenes[k][1], scenes[k - 1][2]
            if lo_prev <= w <= hi_k and k:
                a = smooth((math.log(hi_k) - math.log(w)) / (math.log(hi_k) - math.log(lo_prev)))
                layers = [[scenes[k - 1][0], 1.0], [scenes[k][0], a]]
        frames.append({"i": i + 1, "width": w, "layers": layers})
    return frames


def frames(cfg, dem, out, name):
    anim = cfg["zoom"]["animation"]
    scene, hf, props, shot = build_level(cfg, dem, name)
    wm_scene.setup_eevee(bpy.context.scene, *anim["resolution"], anim["samples"])
    folder = os.path.join(out, "frames", name)
    os.makedirs(folder, exist_ok=True)
    fstop = cfg["zoom"]["levels"][name]["camera"]["fstop"]
    for item in plan(cfg):
        target = os.path.join(folder, f"f{item['i']:04d}.png")
        if any(layer[0] == name for layer in item["layers"]) and not os.path.exists(target):
            wm_scene.place_camera(scene.camera, dict(frame_camera(cfg, item["width"]), fstop=fstop), scene.proj)
            scene.render(target)


def load_pixels(path):
    image = bpy.data.images.load(path)
    pixels = np.empty(len(image.pixels), np.float32)
    image.pixels.foreach_get(pixels)
    size = tuple(image.size)
    bpy.data.images.remove(image)
    return pixels, size


def blend_frames(cfg, out):
    anim = cfg["zoom"]["animation"]
    folder = os.path.join(out, "blend")
    os.makedirs(folder, exist_ok=True)
    for item in plan(cfg):
        target = os.path.join(folder, f"f{item['i']:04d}.png")
        if os.path.exists(target):
            continue
        total, size = None, None
        for name, alpha in item["layers"]:
            pixels, size = load_pixels(os.path.join(out, "frames", name, f"f{item['i']:04d}.png"))
            total = pixels if total is None else total * (1 - alpha) + pixels * alpha
        image = bpy.data.images.new("blend", *size)
        image.pixels.foreach_set(total)
        image.filepath_raw = target
        image.file_format = "PNG"
        image.save()
        bpy.data.images.remove(image)
    return folder


def encode(cfg, out):
    anim = cfg["zoom"]["animation"]
    folder = blend_frames(cfg, out)
    bpy.ops.wm.read_factory_settings(use_empty=True)
    scene = bpy.context.scene
    scene.render.resolution_x, scene.render.resolution_y = anim["resolution"]
    scene.render.fps = anim["fps"]
    scene.frame_start, scene.frame_end = 1, anim["frames"]
    editor = scene.sequence_editor_create()
    names = sorted(f for f in os.listdir(folder) if f.endswith(".png"))
    strip = editor.strips.new_image("zoom", os.path.join(folder, names[0]), 1, 1)
    for name in names[1:]:
        strip.elements.append(name)
    scene.render.image_settings.media_type = "VIDEO"
    scene.render.image_settings.file_format = "FFMPEG"
    scene.render.ffmpeg.format = "MPEG4"
    scene.render.ffmpeg.codec = "H264"
    scene.render.ffmpeg.constant_rate_factor = "MEDIUM"
    scene.render.filepath = os.path.join(out, "zoom_in_out.mp4")
    bpy.ops.render.render(animation=True)


def main():
    args = parse()
    cfg = load_json(args.config)
    os.makedirs(args.out, exist_ok=True)
    if args.mode == "still":
        still(cfg, args.dem, args.out, args.level, args.scale)
    if args.mode == "frames":
        frames(cfg, args.dem, args.out, args.level)
    if args.mode == "encode":
        encode(cfg, args.out)


main()
