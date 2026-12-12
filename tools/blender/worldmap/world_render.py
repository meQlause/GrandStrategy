import argparse
import copy
import ctypes
import json
import os
import sys
import time
from ctypes import wintypes

import bpy

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))

import wm_scene
import wm_world
from world_proj import EqualEarth
from wm_util import load_json, palette, script_args


def parse():
    p = argparse.ArgumentParser()
    p.add_argument("--base", required=True)
    p.add_argument("--world", required=True)
    p.add_argument("--view", required=True)
    p.add_argument("--bundle", required=True)
    p.add_argument("--out", required=True)
    p.add_argument("--scale", type=float, default=1.0)
    return p.parse_args(script_args())


class Counters(ctypes.Structure):
    _fields_ = [("cb", wintypes.DWORD), ("faults", wintypes.DWORD), ("peak", ctypes.c_size_t), ("ws", ctypes.c_size_t), ("a", ctypes.c_size_t), ("b", ctypes.c_size_t), ("c", ctypes.c_size_t), ("d", ctypes.c_size_t), ("pf", ctypes.c_size_t), ("peakpf", ctypes.c_size_t)]


def peak_mb():
    c = Counters()
    c.cb = ctypes.sizeof(c)
    kernel = ctypes.WinDLL("kernel32", use_last_error=True)
    kernel.GetCurrentProcess.restype = wintypes.HANDLE
    psapi = ctypes.WinDLL("psapi", use_last_error=True)
    psapi.GetProcessMemoryInfo.argtypes = [wintypes.HANDLE, ctypes.POINTER(Counters), wintypes.DWORD]
    psapi.GetProcessMemoryInfo(kernel.GetCurrentProcess(), ctypes.byref(c), c.cb)
    return round(c.peak / 1048576)


def triangles():
    depsgraph = bpy.context.evaluated_depsgraph_get()
    total, terrain = 0, 0
    for obj in bpy.context.scene.objects:
        if obj.type in ("MESH", "FONT"):
            mesh = obj.evaluated_get(depsgraph).to_mesh()
            mesh.calc_loop_triangles()
            total += len(mesh.loop_triangles)
            terrain += len(mesh.loop_triangles) if obj.name == "terrain" else 0
    return total, terrain


def shot_for(base, world, view):
    shot = copy.deepcopy(base["shots"]["wide"])
    shot.update({k: view[k] for k in ("exaggeration", "ink_km", "contour_minor", "contour_index", "coast_lines_km", "hatch_km", "hatch_hw", "stipple_scale", "stipple_band_km")})
    shot["camera"], shot["render"] = view["camera"], view["render"]
    if view["props"]:
        shot["trees"] = dict(shot["trees"], spacing=view["props"]["tree_spacing"], height=view["props"]["tree_height"], palm_chance=0.0, pine_elev=1800, thin=view["props"]["tree_thin"])
        shot.update({k: view["props"][k] for k in ("city_cell", "block_height", "tower_height", "street_every")})
    return shot


def main():
    args = parse()
    base, world = load_json(args.base), load_json(args.world)
    view = world["views"][args.view]
    base["palette"]["extra"] = world["palette_extra"]
    base["look"]["world"] = world["look_override"]["world"]
    proj = EqualEarth(view["lon0"])
    shot = shot_for(base, world, view)
    bpy.ops.wm.read_factory_settings(use_empty=True)
    started = time.time()
    hf = wm_world.WorldField(os.path.join(args.bundle, f"{args.view}_fields.npz"), view["exaggeration"], world["sea_flatten"])
    with open(os.path.join(args.bundle, f"{args.view}_vec.json"), encoding="utf-8") as h:
        vec = json.load(h)
    props = wm_world.region_props(hf, palette(base["prop_colors"]), shot, base["seed"]) if view["props"] else None
    props = wm_world.vector_props(hf, vec, view, props)
    scene = wm_scene.WorldMap(base, shot, hf, props, proj, wm_world.frame_finish(base["palette"], shot))
    wm_world.add_labels(hf, vec, view, base)
    wm_scene.setup_cycles(bpy.context.scene, shot, args.scale)
    tris, terrain = triangles()
    print("STATS", json.dumps({"view": args.view, "triangles": tris, "terrain_triangles": terrain, "grid": list(hf.elev.shape), "build_s": round(time.time() - started, 1), "peak_mb_pre_render": peak_mb()}), flush=True)
    os.makedirs(args.out, exist_ok=True)
    begun = time.time()
    scene.render(os.path.join(args.out, f"{args.view}.png"))
    print("STATS", json.dumps({"render_s": round(time.time() - begun, 1), "peak_mb": peak_mb()}), flush=True)


main()
