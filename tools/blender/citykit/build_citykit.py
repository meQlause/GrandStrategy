import json
import os
import sys

import bpy
import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))

import ck_kit


from ck_blender import export_fbx, mesh_object, script_args, vertex_material


def build(cfg, out_dir):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    mat = vertex_material()
    manifest = {}
    os.makedirs(out_dir, exist_ok=True)
    for name, lods, radius in ck_kit.all_assets(cfg):
        objs = [mesh_object(f"{name}_LOD{k}", part) for k, part in enumerate(lods)]
        for obj in objs:
            obj.data.materials.append(mat)
        export_fbx(objs, os.path.join(out_dir, name + ".fbx"))
        manifest[name] = {"triangles": [int(p.tris) for p in lods], "radius": radius,
                          "height": float(lods[0].v[:, 2].max())}
        for obj in objs:
            bpy.data.objects.remove(obj)
    with open(os.path.join(out_dir, "citykit_manifest.json"), "w", encoding="utf-8") as handle:
        json.dump(manifest, handle, indent=2)
    return manifest


def main():
    args = script_args()
    cfg = ck_kit.load(args[0])
    manifest = build(cfg, args[1])
    print(json.dumps({k: v["triangles"] for k, v in manifest.items()}))


if __name__ == "__main__":
    main()
