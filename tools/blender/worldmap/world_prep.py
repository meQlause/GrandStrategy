import argparse
import json
import os
import sys
import time

import numpy as np

import world_data as wd
import world_field
from world_proj import EqualEarth


def parse():
    p = argparse.ArgumentParser()
    p.add_argument("--config", default=os.path.join(os.path.dirname(os.path.abspath(__file__)), "world.json"))
    p.add_argument("--view", required=True)
    p.add_argument("--out", required=True)
    return p.parse_args()


def vector_bundle(cfg, proj, view, ext, cities, countries, seams):
    margin = 400.0
    borders = wd.land_borders(countries)
    pr = lambda lines: [p.tolist() for p in wd.project_lines(proj, lines, ext, margin)]
    plain = pr([l for line, dep in borders if not dep for l in wd.lines_of(line)])
    dashed = pr([l for line, dep in borders if dep for l in wd.lines_of(line)])
    provinces = pr(wd.province_lines(cfg, seams, view["province_tolerance"]))
    labels = wd.labels_for(cfg, proj, countries, view, ext)
    return {"extent": list(ext), "borders": plain, "dependent_borders": dashed, "provinces": provinces, "labels": labels, "cities": cities[:400]}


def main():
    args = parse()
    cfg = json.load(open(args.config, encoding="utf-8"))
    view = cfg["views"][args.view]
    proj = EqualEarth(view["lon0"])
    os.makedirs(args.out, exist_ok=True)
    t = time.time()
    fields, ext, cities = world_field.build(cfg, proj, view, args.view)
    np.savez_compressed(os.path.join(args.out, f"{args.view}_fields.npz"), **fields)
    print("fields", {k: v.shape for k, v in fields.items() if k in ("elev",)}, round(time.time() - t, 1), "s", flush=True)
    countries, seams = wd.build_countries(cfg)
    vec = vector_bundle(cfg, proj, view, ext, cities, countries, seams)
    with open(os.path.join(args.out, f"{args.view}_vec.json"), "w", encoding="utf-8") as h:
        json.dump(vec, h, separators=(",", ":"))
    print("vec", {k: len(v) for k, v in vec.items() if isinstance(v, list)}, round(time.time() - t, 1), "s", flush=True)


main()
