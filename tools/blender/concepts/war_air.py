import math

from mathutils import Euler, Vector

from cc_scene import UNIT
from war_core import catmull, ground, to_map, world
from war_fx import Trail, follow
from war_mesh import card
from war_units import make
from war_weapons import burst_at, explosion, flash, shell, splash

TRACK = {}
TAKEOFF = 0.6


class Jet:
    def __init__(self, spec, carrier, team):
        self.spec, self.carrier = spec, carrier
        self.obj = make("jet", spec["id"], team)
        self.launch = spec["launch"]
        lift_off = self.deck(self.launch + TAKEOFF, 1.0)
        self.points = [lift_off] + [world(*p) for p in spec["path"]]
        self.times = [self.launch + TAKEOFF] + spec["times"]

    def deck(self, t, u):
        return self.carrier.local(t, -6.0 + 15.0 * u * u, 1.0, 1.6 + 0.8 * u * u)

    def pos(self, t):
        if t < self.launch:
            return self.deck(t, 0.0)
        if t < self.launch + TAKEOFF:
            return self.deck(t, (t - self.launch) / TAKEOFF)
        return catmull(self.points, self.times, t)

    def heading(self, t):
        if t < self.launch + TAKEOFF:
            return self.carrier.heading
        step = self.pos(t + 0.03) - self.pos(t - 0.03)
        return math.atan2(step.y, step.x)

    def apply(self, t):
        self.obj.location = self.pos(t)
        turn = self.heading(t + 0.1) - self.heading(t - 0.1)
        turn = (turn + math.pi) % (2 * math.pi) - math.pi
        roll = max(min(-turn * 2.2, 0.9), -0.9)
        climb = (self.pos(t + 0.05).z - self.pos(t - 0.05).z) / (0.1 * UNIT)
        self.obj.rotation_euler = Euler((roll, -max(min(climb * 0.05, 0.4), -0.4), self.heading(t)), "XYZ")

    def wingtip(self, t, side):
        if t < self.launch + TAKEOFF + 0.25:
            return None
        h = self.heading(t)
        return self.pos(t) + Vector((-math.sin(h) * side - math.cos(h) * 1.5, math.cos(h) * side - math.sin(h) * 1.5,
                                     0)) * UNIT


def contrails(mats, jet):
    for side in (-2.6, 2.6):
        Trail(mats, {"kind": "trail", "path": lambda tt, s=side: jet.wingtip(tt, s), "history": 1.5, "samples": 20,
                     "width": (0.35, 1.6), "colour": "#FFFFFF", "alpha": (0.85, 0.0)})


def jet_shadow(mats, jet):
    obj = card("shadow_" + jet.spec["id"], mats["shadow"])

    def place(t):
        spot = jet.pos(t)
        px, py = to_map(spot)
        height = max(spot.z / UNIT, 0.0)
        gz = max(ground(px + height * 0.3, py - height * 0.35), 0.0)
        obj.location = Vector((spot.x + height * 0.3 * UNIT, spot.y + height * 0.35 * UNIT, gz + 0.06 * UNIT))
        obj.rotation_euler = (0.0, 0.0, jet.heading(t))
        obj.scale = (6.5 * UNIT, 5.5 * UNIT, 1.0)
        obj.color = (0, 0, 0, 0.32)

    follow(place)


def strafe(mats, jet, target):
    s0, s1 = jet.spec["strafe"]
    count = int((s1 - s0) / 0.09)
    for i in range(count):
        t0 = s0 + i * 0.09
        nose = jet.pos(t0)
        hit = target.pos(t0 + 0.16, 0.6) + burst_at(17, i, 2.6)
        shell(mats, t0, 0.16, nose, hit, {"apex": 0.0, "width": 0.4, "history": 0.08, "colour": "#FFE9A0"})
        if i % 2:
            flash(mats, t0 + 0.16, hit, 1.8, ("#FFFFFF", "#FFB24A"), 0.1)
        else:
            splash(mats, t0 + 0.16, target.pos(t0 + 0.16) + burst_at(19, i, 3.4), 2.0)


def bomb(mats, jet, cities):
    name = jet.spec["target"].split(":", 1)[1]
    city = next(c for c in cities if c["name"] == name)
    t_hit = jet.spec["bomb"] + 0.45
    spot = world(*city["at"])
    px, py = city["at"]
    offset = Vector((len(TRACK) % 2 * 4.0 - 2.0, 1.5, 0)) * UNIT
    spot = Vector((spot.x, spot.y, ground(px, py))) + offset
    explosion(mats, t_hit, spot, 5.5)
    jet.spec["impact"] = t_hit
    jet.spec["impact_at"] = spot


def build(mats, cfg, ships):
    for spec in cfg["sorties"]:
        carrier = ships[spec["from"]]
        jet = Jet(spec, carrier, cfg["countries"][carrier.fleet["owner"]])
        TRACK[spec["id"]] = jet
        follow(jet.apply)
        contrails(mats, jet)
        jet_shadow(mats, jet)
        if "strafe" in spec:
            strafe(mats, jet, ships[spec["target"]])
        if "bomb" in spec:
            bomb(mats, jet, cfg["cities"])
    return TRACK
