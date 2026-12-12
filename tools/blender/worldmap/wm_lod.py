import copy
import math

import numpy as np

import wm_net
from wm_geo import ribbon


def tilt_for(cfg, width):
    t = cfg["zoom"]["tilt"]
    f = (math.log(t["width_far"]) - math.log(width)) / (math.log(t["width_far"]) - math.log(t["width_near"]))
    return t["far"] + (t["near"] - t["far"]) * min(1.0, max(0.0, f)) ** t["power"]


def level_shot(cfg, name):
    level = cfg["zoom"]["levels"][name]
    shot = copy.deepcopy(cfg["shots"][level["base"]])
    shot.update(copy.deepcopy(level["override"]))
    shot["draw"] = level["draw"]
    shot["camera"] = dict(shot["camera"], **level["camera"], focal=cfg["zoom"]["focal"], tilt=tilt_for(cfg, level["camera"]["width_km"]))
    return shot


def border_parts(hf, proj, pc, cfg, width):
    out = []
    for line in cfg["zoom"]["borders"]:
        for pts in wm_net.land_runs(hf, proj, line, width * 3, width * 0.3):
            out.append(ribbon(pts, width, pc["road"], 4.0))
    return out


def label_specs(cfg, proj, size):
    zoom = cfg["zoom"]
    marks = [(c["name"], *proj.xy(c["lon"], c["lat"]), size) for c in cfg["cities"] if c["size"] != "small" or size < 10]
    marks += [(m["text"], *proj.xy(m["lon"], m["lat"]), size * 2.2) for m in zoom["island_labels"]]
    return marks
