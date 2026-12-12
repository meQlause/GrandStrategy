import math

import cc_props

from mathutils import Vector

from cc_scene import UNIT
from war_core import on_ground, rnd, world
from war_fx import Emitter
from war_land import ARMY
from war_weapons import flash, puff, shell

SHELL = {"apex": 0.35, "width": 0.85, "history": 0.2, "colour": "#FFE3A0"}
TANK_GUN = {"apex": 0.02, "width": 0.7, "history": 0.1, "colour": "#FFF0B0"}


def impact(mats, t, spot, size):
    flash(mats, t, spot + Vector((0, 0, size * 0.3 * UNIT)), size * 1.2, ("#FFFFFF", "#FF9A30"), 0.16)
    puff(mats, t + 0.03, spot, size * 0.8, ("#6B5A48", "#B8A890"), 1.4, 2)


def fire_units(mats, cfg, seconds):
    for name, (army, kind, track, heading) in ARMY.items():
        if kind == "infantry":
            continue
        period = (30.0 if kind == "artillery" else 52.0) / army["strength"]
        reach = (16.0, 30.0) if kind == "artillery" else (9.0, 16.0)
        k, seed = 0, sum(map(ord, name))
        t = 0.15 + rnd(seed, 0) * period
        while t < seconds:
            px, py = track(t)
            fwd = Vector((math.cos(heading), -math.sin(heading)))
            dist = reach[0] + (reach[1] - reach[0]) * rnd(seed, k, 1)
            tx, ty = px + fwd.x * dist, py + fwd.y * dist + (rnd(seed, k, 2) - 0.5) * 10.0
            muzzle = on_ground(px + fwd.x * 6.0, py + fwd.y * 6.0, 2.2 if kind == "artillery" else 1.6)
            target = on_ground(tx, ty, 0.2)
            flight = 1.0 if kind == "artillery" else 0.22
            flash(mats, t, muzzle, 6.5 if kind == "artillery" else 4.5, life=0.18)
            puff(mats, t + 0.03, muzzle, 1.8, life=1.0, burst=1)
            shell(mats, t, flight, muzzle, target, SHELL if kind == "artillery" else TANK_GUN)
            impact(mats, t + flight, target, 3.4 if kind == "artillery" else 2.4)
            k += 1
            t += period * (0.8 + 0.4 * rnd(seed, k, 3))


def front_flashes(mats, cfg, pts, normal):
    rate = 0.16 / cfg["front"]["intensity"]

    def spot(spawn):
        idx = int(round(spawn * 1000))
        i = int(rnd(77, idx) * (len(pts) - 1))
        side = (3.0 + 9.0 * rnd(78, idx)) * (1 if rnd(79, idx) > 0.5 else -1)
        x, y = pts[i] + normal[i] * side
        return on_ground(float(x), float(y), 1.0)

    Emitter(mats, {"kind": "flash", "source": spot, "start": 0.0, "end": 12.0, "period": rate, "life": 0.16,
                   "size": (3.5, 6.0), "colour": ("#FFFFFF", "#FF9A30"), "fade_in": 0.05, "seed": 81})
    Emitter(mats, {"kind": "dust", "source": spot, "start": 0.0, "end": 12.0, "period": rate, "life": 1.3,
                   "size": (2.0, 6.0), "colour": ("#5E5044", "#A89880"), "vel": (0, 0, 1.4), "alpha": 0.7,
                   "wind": 0.5, "seed": 82})


def plume(mats, spot, start, seed, strength):
    Emitter(mats, {"kind": "smoke", "source": lambda _t: spot, "start": start, "end": 12.0, "period": 0.13,
                   "life": 3.6, "size": (2.5 * strength, 11.0 * strength), "colour": ("#2C282A", "#7E7876"),
                   "vel": (0, 0, 6.0), "jitter": 1.0, "spread": 0.8, "alpha": 0.85, "wind": 1.3, "seed": seed})
    Emitter(mats, {"kind": "fire", "source": lambda _t: spot, "start": start, "end": 12.0, "period": 0.08,
                   "life": 0.5, "size": (1.8 * strength, 3.2 * strength), "colour": ("#FFFFFF", "#FF5A14"),
                   "vel": (0, 0, 3.5), "jitter": 0.8, "spread": 1.0, "spin": 0.06, "seed": seed + 1})
    Emitter(mats, {"kind": "glow", "source": lambda _t: spot, "start": start, "end": 12.0, "period": 0.2,
                   "life": 0.7, "size": (8.0 * strength, 10.0 * strength), "colour": ("#FF9A3A", "#FF6A1A"),
                   "alpha": 0.45, "fade_in": 0.4, "seed": seed + 2})


def city(mats, cfg, jets):
    for spec in cfg["cities"]:
        cx, cy = spec["at"]
        count = 1 + round(3 * spec["under_attack"])
        for i in range(count):
            ox, oy = (rnd(90, i) - 0.5) * 14.0, (rnd(91, i) - 0.5) * 9.0
            plume(mats, on_ground(cx + ox, cy + oy, 0.8), -4.0, 100 + i * 7, 0.8 + 0.3 * rnd(92, i))
        for name in spec["strikes"]:
            jet = jets[name]
            plume(mats, jet.spec["impact_at"], jet.spec["impact"] + 0.1, 200 + len(name), 1.05)


def build(mats, cfg, jets, pts, normal):
    fire_units(mats, cfg, cfg["seconds"])
    front_flashes(mats, cfg, pts, normal)
    city(mats, cfg, jets)


def extra_cities(cfg, style):
    for spec in cfg["map"].get("extra_cities", []):
        cx, cy = spec["at"]
        verts, faces, colours = [], [], []
        roofs = style["house"]["roofs"]
        for i in range(spec["houses"]):
            ang, rad = rnd(5, i) * 6.283, spec["radius"] * math.sqrt(rnd(6, i)) * (0.4 + 0.6 * rnd(7, i))
            px, py = cx + math.cos(ang) * rad * 1.3, cy + math.sin(ang) * rad
            spot = on_ground(px, py)
            size = 0.0085 * (0.7 + 0.5 * rnd(8, i))
            dims = (size, size * 0.7, size * (0.9 + 1.6 * (1 - rad / spec["radius"]) * rnd(9, i)), size * 0.7)
            v, f = cc_props.house_geometry(spot.x, spot.y, spot.z, dims, rnd(10, i) * math.pi)
            faces += [tuple(k + len(verts) for k in face) for face in f]
            verts += v
            roof = cc_props.hex_rgb(roofs[int(rnd(11, i) * len(roofs))])
            wall = cc_props.hex_rgb(style["house"]["wall"])
            colours += [wall] * 4 + [roof] * 2 + [wall] * 2
        cc_props.build_mesh("houses_" + spec["name"], verts, faces, colours, style)
        spot = world(cx - 27, cy + 3)
        spot.z = on_ground(cx, cy).z + 0.03
        cc_props.label(spec["name"], tuple(spot), 0.125, style["label"], "city")
    for spec in cfg["map"].get("extra_labels", []):
        spot = on_ground(*spec["at"], 3.0)
        cc_props.label(spec["text"], tuple(spot), spec["size"], style["label"], "country")
