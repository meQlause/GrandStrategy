import argparse
import importlib
import os
import sys
import time

import bpy

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))

import ev_scene
from wm_util import load_json, script_args


def parse():
    p = argparse.ArgumentParser()
    p.add_argument("--config", required=True)
    p.add_argument("--dem", required=True)
    p.add_argument("--event", required=True)
    p.add_argument("--out", required=True)
    p.add_argument("--scale", type=float, default=1.0)
    p.add_argument("--mode", default="all")
    return p.parse_args(script_args())


def merged(base, extra):
    out = dict(base)
    for k, v in extra.items():
        out[k] = merged(out[k], v) if isinstance(v, dict) and isinstance(out.get(k), dict) else v
    return out


def resolve_item(events, name):
    item = events["items"][name]
    if "extends" in item:
        item = merged(resolve_item(events, item["extends"]), {k: v for k, v in item.items() if k != "extends"})
    return merged(events["defaults"], item)


def key_frames(ev):
    last = bpy.context.scene.frame_end
    return [1 + round((last - 1) * f) for f in ev["keys"]]


def render_keys(stage, module, ev, out, name):
    scene, paths = bpy.context.scene, []
    for i, frame in enumerate(key_frames(ev)):
        scene.frame_set(frame)
        stage.update(module, (frame - 1) / ev["render"]["fps"])
        paths.append(os.path.join(out, f"_{name}_k{i}.png"))
        scene.render.filepath = paths[-1]
        bpy.ops.render.render(write_still=True)
    ev_scene.contact_sheet(paths, os.path.join(out, f"{name}_keys.png"))
    for p in paths:
        os.remove(p)


def render_still(stage, module, ev, out, name):
    stage.update(module, ev["still_time"])
    bpy.context.scene.render.filepath = os.path.join(out, name + ".png")
    bpy.ops.render.render(write_still=True)


def render_video(stage, module, ev, out, name):
    scene = bpy.context.scene

    def handler(sc, *_):
        stage.update(module, (sc.frame_current - 1) / ev["render"]["fps"])

    bpy.app.handlers.frame_change_pre.append(handler)
    scene.render.image_settings.media_type = "VIDEO"
    scene.render.image_settings.file_format = "FFMPEG"
    scene.render.ffmpeg.format, scene.render.ffmpeg.codec = "MPEG4", "H264"
    scene.render.ffmpeg.constant_rate_factor = "HIGH"
    scene.render.filepath = os.path.join(out, name + ".mp4")
    bpy.ops.render.render(animation=True)
    bpy.app.handlers.frame_change_pre.remove(handler)


def main():
    args = parse()
    cfg = load_json(args.config)
    ev = resolve_item(cfg["events"], args.event)
    ev["render"] = {**cfg["events"]["defaults"]["render"], **ev.get("render", {})}
    module = importlib.import_module(ev["module"])
    os.makedirs(args.out, exist_ok=True)
    began = time.time()
    stage = ev_scene.Stage(cfg, ev, args.dem)
    ev_scene.configure_render(bpy.context.scene, ev, args.scale)
    print("built", round(time.time() - began, 1), "s", flush=True)
    if hasattr(module, "setup"):
        module.setup(stage)
    if args.mode == "still":
        render_still(stage, module, ev, args.out, args.event)
    if args.mode in ("all", "keys"):
        render_keys(stage, module, ev, args.out, args.event)
    if args.mode in ("all", "video"):
        render_video(stage, module, ev, args.out, args.event)
    print("RESULT", args.event, "seconds", round(time.time() - began, 1), "peak_mb", round(ev_scene.peak_ram_mb()), flush=True)


main()
