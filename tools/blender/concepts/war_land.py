import math

import numpy as np

from cc_routes import catmull as catmull_line
from cc_scene import UNIT
from war_core import on_ground
from war_fx import Emitter, follow, lin
from war_mesh import assemble, prism, ribbon_object, set_ribbon
from war_units import make

ARMY = {}


def front_points(cfg):
    pts = catmull_line(np.array(cfg["front"]["line"], np.float32), 1.0)
    tang = np.gradient(pts, axis=0)
    tang /= np.linalg.norm(tang, axis=1, keepdims=True) + 1e-9
    normal = np.stack([-tang[:, 1], tang[:, 0]], axis=1)
    if normal[:, 0].mean() < 0:
        normal = -normal
    return pts, normal


def band(mats, pts, normal, shift, width, colour, alpha):
    obj = ribbon_object("front", mats["band"])
    moved = pts + normal * shift
    points = [tuple(on_ground(x, y, 0.35)) for x, y in moved]
    set_ribbon(obj, points, [width * UNIT] * len(points), [(*lin(colour), alpha)] * len(points))
    return obj


def front(mats, cfg):
    pts, normal = front_points(cfg)
    width = cfg["front"]["width_px"]
    sides = cfg["front"]["sides"]
    west = cfg["front"]["west"]
    east = next(s for s in sides if s != west)
    layers = [band(mats, pts, normal, -width * 0.3, width * 0.6, cfg["countries"][west]["colour"], 1.0),
              band(mats, pts, normal, -width * 0.85, width * 0.6, cfg["countries"][west]["colour"], 0.5),
              band(mats, pts, normal, width * 0.3, width * 0.6, cfg["countries"][east]["colour"], 1.0),
              band(mats, pts, normal, width * 0.85, width * 0.6, cfg["countries"][east]["colour"], 0.5),
              band(mats, pts, normal, 0.0, 0.7, "#FFFFFF", 0.95)]
    pulse_rate = 0.6 + cfg["front"]["intensity"] * 0.8

    def pulse(t):
        glow = 0.8 + 0.2 * math.sin(2 * math.pi * pulse_rate * t)
        for obj in layers:
            obj.color = (1.0, 1.0, 1.0, glow)

    follow(pulse)
    chevrons(cfg, pts, normal, east, west)
    return pts, normal


def chevrons(cfg, pts, normal, east, west):
    pushing = {a["owner"] for a in cfg["armies"] if a["order"] == "advance"}
    if not pushing:
        return
    attacker = east if east in pushing else west
    sign = 1.0 if attacker == east else -1.0
    parts = []
    for i in range(4, len(pts) - 2, 8):
        px, py = pts[i] + normal[i] * sign * cfg["front"]["width_px"] * 0.55
        spot = on_ground(float(px), float(py), 0.4)
        dx, dy = -normal[i] * sign
        ang = math.atan2(-dy, dx)
        tri = [(1.9, 0.0), (-1.1, -1.6), (-0.4, 0.0), (-1.1, 1.6)]
        cx, cy, ca, sa = spot.x / UNIT, spot.y / UNIT, math.cos(ang), math.sin(ang)
        poly = [(cx + x * ca - y * sa, cy + x * sa + y * ca) for x, y in tri]
        colour = cfg["countries"][attacker]["colour"]
        parts.append(prism(poly, spot.z / UNIT, spot.z / UNIT + 0.4, colour, colour))
    assemble("front_chevrons", parts, "#FFFFFF", 0.3)


def unit_track(army, unit, index):
    kind, px, py = unit
    step = -1.0 if army["order"] == "advance" else 0.0
    heading = math.pi if army["owner"] == "Germany" else 0.0
    return lambda t: (px + step * army["speed"] * t * (1.0 if kind != "artillery" else 0.4), py + 0.0 * index), heading


def place_units(mats, cfg):
    for army in cfg["armies"]:
        team = cfg["countries"][army["owner"]]
        for index, unit in enumerate(army["units"]):
            obj = make(unit[0], f"{army['id']}_{index}", team)
            track, heading = unit_track(army, unit, index)
            ARMY[obj.name] = (army, unit[0], track, heading)
            follow(lambda t, o=obj, tr=track, h=heading: place_one(o, tr, h, t))
            if army["order"] == "advance" and unit[0] != "artillery":
                dust(mats, track, heading, index)


def place_one(obj, track, heading, t):
    px, py = track(t)
    obj.location = on_ground(px, py, 0.1)
    obj.rotation_euler = (0.0, 0.0, heading + 0.04 * math.sin(t * 3.1 + px))


def dust(mats, track, heading, seed):
    back = -math.cos(heading) * 4.5

    def source(t):
        px, py = track(t)
        return on_ground(px + back, py, 0.8)

    Emitter(mats, {"kind": "dust", "source": source, "start": -1.5, "end": 12.0, "period": 0.16, "life": 1.5,
                   "size": (2.5, 8.0), "colour": ("#D8C49A", "#B8A888"), "vel": (0, 0, 1.6), "jitter": 1.2,
                   "alpha": 0.75, "wind": 0.5, "seed": 300 + seed})
