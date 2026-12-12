import argparse
import os
import sys
import time

import bpy

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))

import wm_city
import wm_scene
import wm_state
from wm_field import Heightfield
from wm_place import build_props
from wm_util import Projection, load_json, palette, script_args


def parse():
    parser = argparse.ArgumentParser()
    parser.add_argument("--config", required=True)
    parser.add_argument("--dem", required=True)
    parser.add_argument("--shot", required=True)
    parser.add_argument("--out", required=True)
    parser.add_argument("--state", required=True)
    parser.add_argument("--scale", type=float, default=1.0)
    return parser.parse_args(script_args())


def main():
    args = parse()
    cfg = load_json(args.config)
    shot = cfg["shots"][args.shot]
    proj = Projection(cfg["origin"]["lon"], cfg["origin"]["lat"])
    bpy.ops.wm.read_factory_settings(use_empty=True)
    started = time.time()
    world = wm_state.resolve(cfg, args.state)
    hf = Heightfield(cfg, args.dem, proj, shot)
    wm_city.apply_state(hf, cfg, proj, shot, world)
    props = build_props(hf, palette(cfg["prop_colors"]), shot, proj, cfg, world)
    print("props triangles", props.tris, "terrain verts", hf.elev.size, "build s", round(time.time() - started, 1), flush=True)
    world = wm_scene.WorldMap(cfg, shot, hf, props, proj)
    wm_scene.setup_cycles(bpy.context.scene, shot, args.scale)
    os.makedirs(args.out, exist_ok=True)
    begun = time.time()
    world.render(os.path.join(args.out, f"{args.shot}_state_{args.state}.png"))
    print("rendered", args.state, round(time.time() - begun, 1), "s", flush=True)


main()
