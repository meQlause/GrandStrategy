import json
import os
import sys

import bpy

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))

import ck_kit
import ck_props
from ck_blender import export_fbx, mesh_object, script_args, vertex_material


def build(cfg, out_dir):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    mat = vertex_material()
    manifest = {}
    os.makedirs(out_dir, exist_ok=True)
    for name, part, anim in ck_props.prop_assets(cfg):
        obj = mesh_object(f"{name}_LOD0", part)
        obj.data.materials.append(mat)
        export_fbx([obj], os.path.join(out_dir, name + ".fbx"))
        size = (part.v.max(0) - part.v.min(0)).round(4).tolist()
        manifest[name] = {"triangles": int(part.tris), "size": size, "anim": anim}
        bpy.data.objects.remove(obj)
    with open(os.path.join(out_dir, "propkit_manifest.json"), "w", encoding="utf-8") as handle:
        json.dump(manifest, handle, indent=2)
    return manifest


def main():
    args = script_args()
    print(json.dumps({k: v["triangles"] for k, v in build(ck_kit.load(args[0]), args[1]).items()}))


if __name__ == "__main__":
    main()
