import math

from mathutils import Vector

from cc_np import hex_rgb
from cc_scene import UNIT, srgb_to_linear
from war_core import facing, hide, rnd
from war_mesh import card, ribbon_object, set_ribbon

REGISTRY = {"emitters": [], "trails": [], "followers": [], "wind": Vector((0, 0, 0))}


def lin(colour):
    return srgb_to_linear(hex_rgb(colour)) if isinstance(colour, str) else colour


class Emitter:
    def __init__(self, mats, spec):
        self.spec = {"period": 1.0, "burst": 1, "vel": (0, 0, 0), "jitter": 0.0, "spread": 0.0, "alpha": 1.0,
                     "fade_in": 0.1, "wind": 0.0, "flat": False, "seed": 1, "end": None, "lift": 0.0, **spec}
        sp = self.spec
        sp["end"] = sp["start"] if sp["end"] is None else sp["end"]
        self.count = int(math.floor((sp["end"] - sp["start"]) / sp["period"])) + 1
        self.pools = min(int(math.ceil(sp["life"] / sp["period"])) + 1, self.count)
        self.c0, self.c1 = lin(sp["colour"][0]), lin(sp["colour"][1])
        self.objs = [card(f"fx_{sp['kind']}", mats[sp["kind"]]) for _ in range(self.pools * sp["burst"])]
        REGISTRY["emitters"].append(self)

    def update(self, t):
        sp = self.spec
        latest = min(int(math.floor((t - sp["start"]) / sp["period"])), self.count - 1)
        for slot in range(self.pools):
            group = latest - ((latest - slot) % self.pools)
            for b in range(sp["burst"]):
                obj = self.objs[slot * sp["burst"] + b]
                if latest < 0 or group < 0:
                    hide(obj)
                    continue
                self.place(obj, group * sp["burst"] + b, t - (sp["start"] + group * sp["period"]))

    def place(self, obj, pid, age_s):
        sp = self.spec
        age = age_s / sp["life"]
        if age < 0 or age >= 1:
            hide(obj)
            return
        seed = sp["seed"]
        origin = sp["source"](sp["start"] + (pid // sp["burst"]) * sp["period"])
        if origin is None:
            hide(obj)
            return
        jit = Vector((rnd(seed, pid, 1) - 0.5, rnd(seed, pid, 2) - 0.5, rnd(seed, pid, 3) * 0.5))
        vel = Vector(sp["vel"]) + jit * 2.0 * sp["jitter"]
        pos = origin + jit * 2.0 * sp["spread"] * UNIT + vel * UNIT * age_s
        pos += REGISTRY["wind"] * sp["wind"] * age_s * UNIT
        pos.z += sp["lift"] * UNIT * age_s * age_s
        obj.location = pos
        s0, s1 = sp["size"]
        size = (s0 + (s1 - s0) * (1.0 - (1.0 - age) ** 2)) * (0.8 + 0.4 * rnd(seed, pid, 4)) * UNIT
        obj.scale = (size, size * sp.get("stretch", 1.0), size)
        fade = min(age / max(sp["fade_in"], 1e-3), 1.0) * (1.0 - age) ** sp.get("fade_pow", 1.3)
        mix = min(age * sp.get("colour_speed", 1.0), 1.0)
        rgb = [a + (b - a) * mix for a, b in zip(self.c0, self.c1)]
        obj.color = (*rgb, sp["alpha"] * fade)
        spin = rnd(seed, pid, 5) * 6.283 * sp.get("spin", 1.0)
        if sp["flat"]:
            obj.rotation_mode = "XYZ"
            obj.rotation_euler = (0.0, 0.0, spin)
        else:
            facing(obj, spin)


class Trail:
    def __init__(self, mats, spec):
        self.spec = {"samples": 16, "alpha": (1.0, 0.0), "width": (0.5, 0.5), "colour": "#FFFFFF", **spec}
        self.obj = ribbon_object("trail_" + spec["kind"], mats[spec["kind"]])
        self.rgb = lin(self.spec["colour"])
        REGISTRY["trails"].append(self)

    def update(self, t):
        sp = self.spec
        pts, widths, cols = [], [], []
        for j in range(sp["samples"]):
            u = j / (sp["samples"] - 1)
            point = sp["path"](t - sp["history"] * u)
            if point is None:
                continue
            pts.append(tuple(point))
            widths.append((sp["width"][0] + (sp["width"][1] - sp["width"][0]) * u) * UNIT)
            alpha = sp["alpha"][0] + (sp["alpha"][1] - sp["alpha"][0]) * u
            cols.append((*self.rgb, max(alpha * sp.get("gate", lambda _: 1.0)(t), 0.0)))
        set_ribbon(self.obj, pts, widths, cols)


def update_all(t):
    for emitter in REGISTRY["emitters"]:
        emitter.update(t)
    for trail in REGISTRY["trails"]:
        trail.update(t)
    for follower in REGISTRY["followers"]:
        follower(t)


def follow(callback):
    REGISTRY["followers"].append(callback)


def set_wind(px_per_s):
    REGISTRY["wind"] = Vector((px_per_s[0], -px_per_s[1], 0.0))


def hide_all():
    for emitter in REGISTRY["emitters"]:
        for obj in emitter.objs:
            hide(obj)
    for trail in REGISTRY["trails"]:
        set_ribbon(trail.obj, [], [], [])
