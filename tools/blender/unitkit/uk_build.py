import argparse
import json
import sys
import time
from pathlib import Path

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE))

import bpy  # noqa: E402
import uk_bake  # noqa: E402
import uk_shader  # noqa: E402
import uk_tank  # noqa: E402


def parse():
    argv = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
    parser = argparse.ArgumentParser()
    parser.add_argument("--out", required=True)
    parser.add_argument("--only", default="")
    return parser.parse_args(argv)


def export_fbx(obj, path):
    bpy.ops.object.select_all(action="DESELECT")
    obj.select_set(True)
    bpy.context.view_layer.objects.active = obj
    bpy.ops.export_scene.fbx(filepath=str(path), use_selection=True, object_types={"MESH"},
                             mesh_smooth_type="OFF", use_tspace=True, use_triangles=True,
                             axis_forward="-Z", axis_up="Y", path_mode="STRIP", use_custom_props=False)


def main():
    args = parse()
    style = json.loads((HERE / "unit_style.json").read_text(encoding="utf-8"))
    spec = style["tank"]
    out = Path(args.out)
    out.mkdir(parents=True, exist_ok=True)
    bpy.ops.wm.read_factory_settings(use_empty=True)
    print("[uk] device", uk_bake.use_gpu(), flush=True)
    started = time.time()
    objs = {key: uk_tank.build(f"{spec['name']}_{key}", lv, style) for key, lv in spec["levels"].items()}
    stats = {"tris": {k: uk_tank.tri_count(o) for k, o in objs.items()}, "tex": spec["tex"]}
    print("[uk] tris", stats["tris"], f"{time.time() - started:.0f}s", flush=True)
    if args.only == "mesh":
        bpy.ops.wm.save_as_mainfile(filepath=str(out / "tank_mesh.blend"), compress=True)
        return
    for key in ("lod0", "lod1", "lod2"):
        low = objs[key]
        uk_bake.unwrap(low)
        paths = uk_bake.bake_all(objs["src"], low, spec["tex"][key], style["bake"], out, f"{spec['name']}_{key}")
        print(f"[uk] baked {key} {time.time() - started:.0f}s", flush=True)
        low.data.materials.clear()
        low.data.materials.append(uk_shader.preview(f"{spec['name']}_{key}", paths, style, spec["era"],
                                                    style["team_examples"]["orange"]["colour"], "field"))
        export_fbx(low, out / f"{spec['name']}_{key}.fbx")
        stats.setdefault("paths", {})[key] = {k: str(v) for k, v in paths.items()}
    (out / "stats.json").write_text(json.dumps(stats, indent=1), encoding="utf-8")
    bpy.ops.wm.save_as_mainfile(filepath=str(out / "tank.blend"), compress=True)
    print(f"[uk] done {time.time() - started:.0f}s", flush=True)


if __name__ == "__main__":
    main()
