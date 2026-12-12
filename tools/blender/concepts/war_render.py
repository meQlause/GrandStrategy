import argparse
import json
import math
import sys
import time
from pathlib import Path

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE))

import bpy  # noqa: E402
import cc_layers  # noqa: E402
import cc_props  # noqa: E402
import cc_scene  # noqa: E402
import war_air  # noqa: E402
import war_battle  # noqa: E402
import war_city  # noqa: E402
import war_core  # noqa: E402
import war_fx  # noqa: E402
import war_land  # noqa: E402
import war_mat  # noqa: E402
import war_naval  # noqa: E402
import war_tex  # noqa: E402
import war_tokens  # noqa: E402
from cc_np import hex_rgb  # noqa: E402
from cc_paint import paint  # noqa: E402


def parse():
    argv = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
    parser = argparse.ArgumentParser()
    parser.add_argument("--kit", required=True)
    parser.add_argument("--out", required=True)
    parser.add_argument("--mode", default="anim", choices=["anim", "stills", "far"])
    parser.add_argument("--frames", default="")
    parser.add_argument("--step", type=int, default=1)
    parser.add_argument("--scale", type=float, default=1.0)
    return parser.parse_args(argv)


def build_map(cfg, style, region_cfg, kit):
    layers = cc_layers.build(kit, cfg["region"], region_cfg["scale"])
    arrays, _ = cc_layers.load_kit(kit, cfg["region"])
    layers["urban_base"] = arrays["id"][..., 2] / 255.0
    layers["zfield"] = cc_scene.height_field(layers["base"], layers["meta"]["kmPerPx"], region_cfg["relief"])
    cc_scene.reset()
    rgb = paint(layers, style, region_cfg)
    terrain = cc_scene.terrain(layers["zfield"], region_cfg["mesh_step"])
    terrain.data.materials.append(cc_scene.emission_material("map", image=cc_scene.image_from_rgb(rgb, "map")))
    del rgb
    cc_props.houses(layers["base"], layers["urban_base"], layers["zfield"], style, region_cfg["houses"])
    cc_props.labels(layers["meta"], layers["zfield"], style, region_cfg)
    return layers["zfield"]


def build_war(cfg, mats, far, style):
    war_city.extra_cities(cfg, style)
    ships = war_naval.build(mats, cfg)
    jets = war_air.build(mats, cfg, ships)
    if far:
        far_cfg = {**cfg, "front": {**cfg["front"], "width_px": cfg["front"]["width_px"] * 2.2}}
        war_land.front(mats, far_cfg)
        war_land.place_units(mats, cfg)
        return ships, jets
    war_battle.build(mats, cfg, ships, jets)
    pts, normal = war_land.front(mats, cfg)
    war_land.place_units(mats, cfg)
    war_city.build(mats, cfg, jets, pts, normal)
    return ships, jets


def camera_rig():
    cam_data = bpy.data.cameras.new("cam")
    cam_data.sensor_width, cam_data.clip_end = 36.0, 500.0
    cam = bpy.data.objects.new("cam", cam_data)
    bpy.context.scene.collection.objects.link(cam)
    bpy.context.scene.camera = cam
    return cam


def aim(cam, cam_cfg, width_px, target):
    tilt = math.radians(cam_cfg["tilt"])
    dist = width_px * cc_scene.UNIT * cam_cfg["focal"] / 36.0
    spot = war_core.world(target[0], target[1])
    cam.data.lens = cam_cfg["focal"]
    cam.location = (spot.x, spot.y - dist * math.sin(tilt), dist * math.cos(tilt))
    cam.rotation_euler = (tilt, 0.0, 0.0)


def push_in(cam, cfg, t):
    c = cfg["camera"]
    u = war_core.smooth(t / cfg["seconds"]) * 0.85 + 0.15 * t / cfg["seconds"]
    width = c["width_from"] + (c["width_to"] - c["width_from"]) * u
    aim(cam, c, width, (c["target"][0] + c["drift"][0] * u, c["target"][1] + c["drift"][1] * u))


def use_gpu(scene):
    try:
        prefs = bpy.context.preferences.addons["cycles"].preferences
        prefs.compute_device_type = "CUDA"
        prefs.get_devices()
        cuda = [d for d in prefs.devices if d.type == "CUDA"]
        for dev in prefs.devices:
            dev.use = dev.type == "CUDA"
        if cuda:
            scene.cycles.device = "GPU"
            return "CUDA " + cuda[0].name
    except (KeyError, TypeError, AttributeError):
        pass
    return "CPU"


def settings(cfg, style, res, samples):
    cc_scene.render_settings("//", res, samples, hex_rgb(style["sea"]["deep"]))
    scene = bpy.context.scene
    scene.cycles.max_bounces = 2
    scene.cycles.transparent_max_bounces = 48
    scene.cycles.min_transparent_bounces = 48
    scene.render.use_persistent_data = True
    print("[war] device", use_gpu(scene), flush=True)


def shoot(path):
    started = time.time()
    bpy.context.scene.render.filepath = str(path)
    bpy.ops.render.render(write_still=True)
    print(f"[war] {path.name} {time.time() - started:.1f}s", flush=True)


def frame_list(text, total, step):
    if text:
        lo, hi = (int(v) for v in text.split("-"))
        return range(lo, min(hi, total - 1) + 1, step)
    return range(0, total, step)


def run_anim(cfg, cam, out, args):
    total = int(round(cfg["seconds"] * cfg["fps"]))
    frames_dir = out / "frames"
    frames_dir.mkdir(parents=True, exist_ok=True)
    for frame in frame_list(args.frames, total, args.step):
        path = frames_dir / f"f_{frame:04d}.png"
        if path.exists():
            continue
        t = frame / cfg["fps"]
        war_fx.update_all(t)
        push_in(cam, cfg, t)
        shoot(path)


def run_stills(cfg, cam, out):
    for index, t in enumerate(cfg["stills"]):
        war_fx.update_all(t)
        push_in(cam, cfg, t)
        shoot(out / f"key_{index + 1}_{t:.1f}s.png")


def run_far(cfg, cam, out, ships):
    t = cfg["far_camera"]["time"]
    war_fx.update_all(t)
    for obj in bpy.data.objects:
        if obj.name.startswith(("NL-", "DE-", "trail_", "shadow_", "fx_")):
            obj.hide_render = True
    war_tokens.build(cfg, ships, war_land.ARMY, None)
    fc = cfg["far_camera"]
    aim(cam, fc, fc["width"], fc["target"])
    shoot(out / "far_zoom.png")


def main():
    args = parse()
    cfg = json.loads((HERE / "war.json").read_text(encoding="utf-8"))
    style = json.loads((HERE / "styles.json").read_text(encoding="utf-8"))[cfg["style"]]
    region_cfg = {**json.loads((HERE / "regions.json").read_text(encoding="utf-8"))[cfg["region"]], **cfg["map"]}
    out = Path(args.out)
    out.mkdir(parents=True, exist_ok=True)
    started = time.time()
    zfield = build_map(cfg, style, region_cfg, args.kit)
    tilt = cfg["far_camera"]["tilt"] if args.mode == "far" else cfg["camera"]["tilt"]
    war_core.setup(zfield, cfg["fps"], tilt)
    war_fx.set_wind(cfg["wind"])
    mats = war_mat.build_all(war_tex.build_all())
    ships, _jets = build_war(cfg, mats, args.mode == "far", style)
    print(f"[war] scene built in {time.time() - started:.0f}s, objects {len(bpy.data.objects)}", flush=True)
    cam = camera_rig()
    res = (1920, 1080) if args.mode != "anim" else tuple(cfg["res"])
    settings(cfg, style, tuple(int(v * args.scale) for v in res), cfg["samples"] + (6 if args.mode != "anim" else 0))
    if args.mode == "anim":
        run_anim(cfg, cam, out, args)
    elif args.mode == "stills":
        run_stills(cfg, cam, out)
    else:
        run_far(cfg, cam, out, ships)
    print(f"[war] done in {time.time() - started:.0f}s", flush=True)


if __name__ == "__main__":
    main()
