import argparse
import json
import os
import sys

import bpy

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))

import wm_props
import wm_scene
from wm_util import load_json, palette, script_args


def templates(cfg, pc):
    houses, blocks, towers, spires = wm_props.building_set(pc)
    return {"tree_broadleaf": wm_props.broadleaf(pc), "tree_conifer": wm_props.conifer(pc), "tree_palm": wm_props.palm(pc),
            "monas": wm_props.monas(pc), "borobudur": wm_props.borobudur(pc), "harbour_small": wm_props.harbour(pc, 3), "harbour_large": wm_props.harbour(pc, 9),
            "factory": wm_props.factory(pc), "smoke_plume": wm_props.smoke(pc, (0, 0, 0), 14, 0.1, 0.14, 0.1, (0.5, 0.3), 3),
            "building_house": houses, "building_block": blocks, "building_tower": towers, "building_spire": spires}


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--config", required=True)
    parser.add_argument("--out", required=True)
    args = parser.parse_args(script_args())
    cfg = load_json(args.config)
    pc = palette(cfg["prop_colors"])
    os.makedirs(args.out, exist_ok=True)
    counts = {}
    for name, part in templates(cfg, pc).items():
        bpy.ops.wm.read_factory_settings(use_empty=True)
        obj = wm_scene.part_object(name, part)
        obj.data.materials.append(wm_scene.vertex_color_material())
        bpy.context.view_layer.objects.active = obj
        obj.select_set(True)
        bpy.ops.export_scene.gltf(filepath=os.path.join(args.out, name + ".glb"), export_format="GLB", use_selection=True)
        counts[name] = {"triangles": int(part.tris), "vertices": int(len(part.v))}
    with open(os.path.join(args.out, "triangle_counts.json"), "w", encoding="utf-8") as handle:
        json.dump(counts, handle, indent=2)
    print(json.dumps(counts))


main()
