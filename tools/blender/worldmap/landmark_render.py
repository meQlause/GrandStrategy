import argparse
import json
import math
import os
import sys

import bpy
from mathutils import Vector

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))

import wm_landmark
import wm_mat
import wm_scene
from wm_util import lin, load_json, palette, script_args


def parse():
    parser = argparse.ArgumentParser()
    parser.add_argument("--config", required=True)
    parser.add_argument("--mode", required=True)
    parser.add_argument("--out", required=True)
    return parser.parse_args(script_args())


def sheet_items(cfg):
    items = []
    for style in ("nusantara", "modern", "futuristic"):
        for tech in (1, 2, 3):
            items.append((wm_landmark.resolve(cfg["landmark"], style, tech, 100 * tech + len(style)), f"{style} T{tech}"))
    return items


def choice_items(cfg):
    ch = cfg["landmark"]["choice"]
    return [(wm_landmark.resolve(cfg["landmark"], ch["style"], ch["tech"], seed), f"Opsi {i + 1}  (seed {seed})") for i, seed in enumerate(ch["seeds"])]


def add_label(text, position, size, material):
    obj = wm_scene.add_text(text, position, size, material)
    obj.rotation_euler = (math.radians(68), 0, 0)


def ink_material(code):
    material = bpy.data.materials.new("label_ink")
    shader = material.node_tree.nodes["Principled BSDF"]
    shader.inputs["Base Color"].default_value = (*lin(code), 1.0)
    return material


def set_camera(sheet, cols, rows):
    data = bpy.data.cameras.new("cam")
    data.lens, data.clip_end = sheet["focal"], 500.0
    fov = 2 * math.atan(data.sensor_width / 2 / sheet["focal"])
    width = cols * sheet["spacing"] * sheet["margin"]
    dist = width / (2 * math.tan(fov / 2))
    tilt = math.radians(sheet["tilt"])
    target = Vector((0, 0.0, 0.6))
    obj = bpy.data.objects.new("cam", data)
    obj.location = target - Vector((0, math.sin(tilt), -math.cos(tilt))) * dist
    obj.rotation_euler = (tilt, 0, 0)
    bpy.context.scene.collection.objects.link(obj)
    bpy.context.scene.camera = obj


def ground(sheet):
    mesh = bpy.data.meshes.new("ground")
    mesh.from_pydata([(-80, -80, 0), (80, -80, 0), (80, 80, 0), (-80, 80, 0)], [], [(0, 1, 2, 3)])
    obj = bpy.data.objects.new("ground", mesh)
    obj.data.materials.append(ink_material(sheet["ground"]))
    bpy.context.scene.collection.objects.link(obj)


def render_items(cfg, items, cols, size, path):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    sheet = cfg["landmark"]["sheet"]
    rows = math.ceil(len(items) / cols)
    colors = {s: {t: palette(v) for t, v in d.items()} for s, d in cfg["landmark"]["colors"].items()}
    material = wm_mat.prop_material(cfg["palette"])
    label_mat = ink_material(sheet["label"])
    for index, (spec, label) in enumerate(items):
        x = (index % cols - (cols - 1) / 2) * sheet["spacing"]
        y = (rows - 1) / 2 * sheet["spacing"] - (index // cols) * sheet["spacing"]
        obj = wm_scene.part_object(label, wm_landmark.build(spec, colors))
        obj.location = (x, y, 0)
        obj.data.materials.append(material)
        add_label(label, (x, y - 0.95, 0.02), sheet["label_size"], label_mat)
        print(label, json.dumps(spec), obj.data.polygons.__len__(), flush=True)
    ground(sheet)
    sun = wm_scene.make_sun()
    set_camera(sheet, cols, rows)
    scene = bpy.context.scene
    scene.render.resolution_x, scene.render.resolution_y = size
    wm_scene.setup_cycles(scene, {"render": {"width": size[0], "height": size[1], "samples": sheet["samples"]}}, 1.0)
    wm_scene.apply_look(sun, scene, cfg["look"])
    scene.render.filepath = path
    bpy.ops.render.render(write_still=True)


def export_glb(cfg, out):
    colors = {s: {t: palette(v) for t, v in d.items()} for s, d in cfg["landmark"]["colors"].items()}
    counts = {}
    for spec, label in sheet_items(cfg):
        bpy.ops.wm.read_factory_settings(use_empty=True)
        part = wm_landmark.build(spec, colors)
        obj = wm_scene.part_object(label, part)
        obj.data.materials.append(wm_scene.vertex_color_material())
        bpy.context.view_layer.objects.active = obj
        obj.select_set(True)
        name = label.replace(" ", "_")
        bpy.ops.export_scene.gltf(filepath=os.path.join(out, name + ".glb"), export_format="GLB", use_selection=True)
        counts[name] = {"triangles": int(part.tris), "spec": spec}
    with open(os.path.join(out, "triangle_counts.json"), "w", encoding="utf-8") as handle:
        json.dump(counts, handle, indent=1)
    print({k: v["triangles"] for k, v in counts.items()})


def main():
    args = parse()
    cfg = load_json(args.config)
    sheet, choice = cfg["landmark"]["sheet"], cfg["landmark"]["choice"]
    os.makedirs(os.path.join(args.out, "landmarks"), exist_ok=True)
    if args.mode == "sheet":
        render_items(cfg, sheet_items(cfg), 3, (sheet["width"], sheet["height"]), os.path.join(args.out, "landmarks_sheet.png"))
    if args.mode == "export":
        export_glb(cfg, os.path.join(args.out, "landmarks"))
    if args.mode == "choice":
        render_items(cfg, choice_items(cfg), 3, (choice["width"], choice["height"]), os.path.join(args.out, "landmark_choice_3.png"))


main()
