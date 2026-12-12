import math
import zlib

from mathutils import Euler, Vector

from cc_scene import UNIT
from war_core import ramp, world
from war_fx import Emitter, Trail, follow
from war_mesh import card
from war_units import make
from war_weapons import explosion

SHIPS = {}
WAKE = {"carrier": (4.0, 11.0, 6.5), "destroyer": (2.6, 8.0, 5.5), "submarine": (1.2, 3.6, 3.5)}
LENGTH = {"carrier": 21.6, "destroyer": 13.2, "submarine": 10.8}


class Ship:
    def __init__(self, fleet, spec, team, loss):
        self.fleet, self.spec, self.loss = fleet, spec, loss
        self.key = f"{fleet['id']}/{spec['id']}"
        self.kind = spec["kind"]
        self.obj = make(self.kind, self.key, team)
        self.phase = (zlib.crc32(self.key.encode()) % 100) / 100.0 * 6.283
        cx, cy = fleet["course"]
        self.heading = math.atan2(-cy, cx)

    def eff_time(self, t):
        if self.loss is None or t < self.loss["t"]:
            return t
        return self.loss["t"] + (1.0 - math.exp(-(t - self.loss["t"]) / 1.2)) * 1.2

    def sink(self, t):
        if self.loss is None:
            return 0.0
        return ramp(t, self.loss["t"] + self.loss["sink_after"], self.loss["sink_time"])

    def map_pos(self, t):
        te = self.eff_time(t)
        ax, ay = self.fleet["anchor"]
        ox, oy = self.spec["offset"]
        cx, cy = self.fleet["course"]
        return ax + ox + cx * te, ay + oy + cy * te

    def pos(self, t, z_px=0.0):
        px, py = self.map_pos(t)
        return world(px, py, z_px)

    def local(self, t, forward, side=0.0, z_px=1.0):
        base = self.pos(t, z_px)
        h = self.heading
        return base + Vector((math.cos(h) * forward - math.sin(h) * side,
                              math.sin(h) * forward + math.cos(h) * side, 0.0)) * UNIT

    def apply(self, t):
        wave = 2 * math.pi * 0.35 * t + self.phase
        sunk = self.sink(t)
        z = 0.12 * math.sin(wave) - (3.4 if self.kind != "carrier" else 4.0) * sunk
        self.obj.location = self.pos(t, z)
        roll = math.radians(2.2 * math.sin(wave) + 11.0 * sunk)
        pitch = math.radians(1.0 * math.sin(wave * 0.8 + 1.0) - 13.0 * sunk)
        self.obj.rotation_euler = Euler((roll, pitch, self.heading), "XYZ")


def wake(mats, ship):
    w0, w1, hist = WAKE[ship.kind]
    half = LENGTH[ship.kind] * 0.45

    def path(time):
        alive = 1.0 - ship.sink(time)
        if alive <= 0.0:
            return None
        return ship.local(time, -half, 0.0, 0.05)

    Trail(mats, {"kind": "wake", "path": path, "history": hist, "samples": 24, "width": (w0, w1),
                 "colour": "#FFFFFF", "alpha": (1.0, 0.0)})
    Emitter(mats, {"kind": "ring", "source": lambda tt: ship.local(tt, half * 0.95, 0, 0.05),
                   "start": -1.0, "end": 12.0, "period": 0.35, "life": 1.2, "size": (w0 * 0.8, w0 * 2.4),
                   "colour": ("#FFFFFF", "#FFFFFF"), "alpha": 0.55, "flat": True, "seed": zlib.crc32(ship.key.encode()) % 997})


def shadow(mats, ship):
    obj = card("shadow_" + ship.key, mats["shadow"])
    length = LENGTH[ship.kind]
    alpha = 0.55 if ship.kind == "submarine" else 0.3

    def place(t):
        obj.location = ship.local(t, 0.0, 0.0, 0.02) + Vector((0.6, 0.5, 0)) * UNIT
        obj.rotation_euler = (0.0, 0.0, ship.heading)
        fade = 1.0 - ship.sink(t)
        obj.scale = (length * 1.25 * UNIT, length * 0.42 * UNIT, 1.0)
        obj.color = (0, 0, 0, alpha * fade)

    follow(place)


def burning(mats, ship):
    t0 = ship.loss["t"]
    explosion(mats, t0, ship.local(t0, 0.5, 0, 1.0), 5.0)

    def deck(tt):
        return ship.local(tt, (rnd_of(tt) - 0.5) * 6.0, 0.0, max(1.4 - 3.4 * ship.sink(tt), 0.1))

    Emitter(mats, {"kind": "fire", "source": deck, "start": t0 + 0.1, "end": 12.0, "period": 0.07, "life": 0.55,
                   "size": (2.2, 3.6), "colour": ("#FFFFFF", "#FF6A1A"), "vel": (0, 0, 3.5), "jitter": 1.0,
                   "spin": 0.06, "seed": 41})
    Emitter(mats, {"kind": "smoke", "source": deck, "start": t0 + 0.2, "end": 12.0, "period": 0.1, "life": 3.6,
                   "size": (3.5, 15.0), "colour": ("#1E1C1E", "#4E4A4C"), "vel": (0, 0, 5.5), "jitter": 1.0,
                   "alpha": 0.9, "wind": 1.0, "seed": 43})
    Emitter(mats, {"kind": "ring", "source": lambda tt: ship.local(tt, 0, 0, 0.04),
                   "start": t0 + ship.loss["sink_after"], "end": 12.0, "period": 0.45, "life": 1.6,
                   "size": (6.0, 16.0), "colour": ("#FFFFFF", "#FFFFFF"), "alpha": 0.6, "flat": True, "seed": 47})


def rnd_of(value):
    return (math.sin(value * 91.7) * 43758.5453) % 1.0


def build(mats, cfg):
    losses = {loss["ship"]: loss for loss in cfg["losses"]}
    for fleet in cfg["fleets"]:
        team = cfg["countries"][fleet["owner"]]
        for spec in fleet["ships"]:
            ship = Ship(fleet, spec, team, losses.get(f"{fleet['id']}/{spec['id']}"))
            SHIPS[ship.key] = ship
            follow(ship.apply)
            wake(mats, ship)
            shadow(mats, ship)
            if ship.loss is not None:
                burning(mats, ship)
    return SHIPS
