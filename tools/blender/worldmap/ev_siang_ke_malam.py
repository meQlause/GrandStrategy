import numpy as np

import ev_fx
import ev_util
from ev_util import lerp, ramp, smooth


def setup(stage):
    cv, names = stage.canvas, list(stage.cities)
    best = np.full(cv.X.shape, np.inf, np.float32)
    on = np.zeros(cv.X.shape, np.float32)
    for rank, name in enumerate(sorted(names, key=lambda n: stage.ev["order"].index(n) if n in stage.ev["order"] else 99)):
        x, y = stage.cities[name]
        d = np.hypot(cv.X - x, cv.Y - y)
        closer = d < best
        best[closer] = d[closer]
        on[closer] = stage.ev["lights_on"][0] + rank * stage.ev["lights_on"][1]
    stage.on_time = on + stage.lights.district * stage.ev["jitter"]


def dusk(stage, t):
    ev = stage.ev
    return smooth(ramp(t, *ev["dusk"]))


def draw(stage, t):
    ev = stage.ev
    k = dusk(stage, t)
    ev_fx.veil(stage, ev["veil_max"] * k, "veil")
    warm = np.sin(np.pi * ramp(t, ev["dusk"][0], ev["dusk"][1]))
    ev_fx.veil(stage, ev["warm_alpha"] * warm, "dusk")
    power = np.clip((t - stage.on_time) / 0.6, 0, 1).astype(np.float32)
    stage.lights.paint(stage, power * stage.lights.city_power(stage, ev["energy"]))


def look(stage, t):
    ev = stage.ev
    k = dusk(stage, t)
    sun = stage.wm.sun.data
    sun.energy = lerp(ev["sun_day"], ev["sun_night"], k)
    sun.color = tuple(lerp(a, b, k) for a, b in zip(stage.color("sun_day"), stage.color("sun_night")))
    bg = stage.wm.scene.world.node_tree.nodes["Background"]
    bg.inputs["Strength"].default_value = lerp(ev["world_day"], ev["world_night"], k)
    bg.inputs["Color"].default_value = (*(lerp(a, b, k) for a, b in zip(stage.color("world_day"), stage.color("world_night"))), 1.0)
