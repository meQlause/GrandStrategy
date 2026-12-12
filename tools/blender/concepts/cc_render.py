import argparse
import json
import sys
import time
from pathlib import Path

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE))

import cc_layers  # noqa: E402
import cc_props  # noqa: E402
import cc_scene  # noqa: E402
from cc_np import hex_rgb  # noqa: E402
from cc_paint import paint  # noqa: E402


def parse():
    argv = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
    parser = argparse.ArgumentParser()
    parser.add_argument("--kit", required=True)
    parser.add_argument("--out", required=True)
    parser.add_argument("--region", required=True)
    parser.add_argument("--styles", default="cerah,hangat,kontras")
    parser.add_argument("--preview", action="store_true")
    return parser.parse_args(argv)


def render_style(layers, style_key, style, region_cfg, args):
    started = time.time()
    cc_scene.reset()
    rgb = paint(layers, style, region_cfg)
    cc_scene.terrain(layers["zfield"], region_cfg["mesh_step"]).data.materials.append(
        cc_scene.emission_material("map", image=cc_scene.image_from_rgb(rgb, "map")))
    del rgb
    cc_props.houses(layers["base"], layers["urban_base"], layers["zfield"], style, region_cfg["houses"])
    cc_props.labels(layers["meta"], layers["zfield"], style, region_cfg)
    edges = cc_scene.camera(region_cfg["camera"], layers["zfield"].shape)
    res = (960, 540) if args.preview else (1920, 1080)
    samples = 4 if args.preview else 16
    path = str(Path(args.out) / f"{args.region}_{style_key}{'_preview' if args.preview else ''}.png")
    cc_scene.render_settings(path, res, samples, hex_rgb(style["sea"]["deep"]))
    import bpy
    bpy.ops.render.render(write_still=True)
    print(f"[cc] {path} top/bottom row,width {[(round(a), round(b)) for a, b in edges]} in {time.time() - started:.0f}s", flush=True)


def main():
    args = parse()
    styles = json.loads((HERE / "styles.json").read_text(encoding="utf-8"))
    region_cfg = json.loads((HERE / "regions.json").read_text(encoding="utf-8"))[args.region]
    layers = cc_layers.build(args.kit, args.region, region_cfg["scale"])
    arrays, _ = cc_layers.load_kit(args.kit, args.region)
    layers["urban_base"] = arrays["id"][..., 2] / 255.0
    layers["zfield"] = cc_scene.height_field(layers["base"], layers["meta"]["kmPerPx"], region_cfg["relief"])
    Path(args.out).mkdir(parents=True, exist_ok=True)
    for key in args.styles.split(","):
        render_style(layers, key, styles[key], region_cfg, args)


if __name__ == "__main__":
    main()
