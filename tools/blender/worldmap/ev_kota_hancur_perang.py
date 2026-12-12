import math

import numpy as np

import ev_fx
import ev_ruin
import ev_util
from ev_util import ramp, smooth


def setup(stage):
    ev_ruin.prepare(stage)
    cv = stage.canvas
    stage.recover = smooth_noise(stage)
    stage.peak = damage(stage, 1e9, False)


def smooth_noise(stage):
    return stage.noise * 0.7 + stage.lights.district * 0.3 if stage.lights else stage.noise


def damage(stage, t, rebuilding=True):
    ev, cv = stage.ev, stage.canvas
    total = np.zeros(cv.X.shape, np.float32)
    for h in ev["hits"]:
        c = stage.point(h["at"])
        d = np.hypot(cv.X - c[0], cv.Y - c[1])
        total += h["power"] * np.exp(-(d / h["radius"]) ** 2) * smooth(ramp(t, h["time"], h["time"] + 0.4))
    dmg = np.clip(total, 0, 1) * np.clip(stage.urban * 4, 0, 1)
    if not rebuilding:
        return dmg
    rb = ev["rebuild"]
    done = np.clip((t - rb[0] - stage.recover * (rb[1] - rb[0]) * 0.6) / ((rb[1] - rb[0]) * 0.4), 0, 1)
    return dmg * (1 - done)


def draw(stage, t):
    ev, cv = stage.ev, stage.canvas
    ev_fx.veil(stage, ev["veil"])
    centre = stage.point(ev["centre"])
    dmg = damage(stage, t)
    paint_ruins(stage, dmg)
    rebuilt(stage, centre, t, dmg)
    for h in ev["hits"]:
        shell(stage, h, t)
    for a in ev["arrows"]:
        arrow(stage, a, t)
    if stage.lights:
        power = (1 - dmg) ** 1.5 * stage.lights.city_power(stage, ev["energy"])
        stage.lights.paint(stage, power.astype(np.float32))


def paint_ruins(stage, dmg):
    cv = stage.canvas
    cv.flat(np.clip(dmg * 1.4, 0, 1), stage.color("ruin"), 0.65)
    cv.hatch(np.clip(dmg * 1.6 - 0.2, 0, 1), stage.color("ink"), 0.8, stage.ev["hatch"], stage.ev["hatch"] * 0.3, 45.0)
    cv.hatch(np.clip(dmg * 2.0 - 0.9, 0, 1), stage.color("ink"), 0.7, stage.ev["hatch"], stage.ev["hatch"] * 0.3, -45.0)


def shell(stage, h, t):
    c = stage.point(h["at"])
    age = t - h["time"]
    ev_fx.blast(stage, c, age, h["radius"] * 0.7, 0.9)
    if 0 <= age:
        ev_fx.rising_smoke(stage, c, age, 3, h["radius"] * 0.4, h["radius"] * 2.2, life=stage.ev["smoke_life"])


def arrow(stage, a, t):
    start, end = stage.point(a["from"]), stage.point(a["to"])
    k = smooth(ramp(t, *a["time"])) * (1 - smooth(ramp(t, *a["leave"])))
    stage.canvas.arrow(ev_util.bulge(start, end, a["bend"]), k, a["width"], stage.color("side_a"), stage.color("ink"), 0.95)


def rebuilt(stage, centre, t, dmg):
    ev = stage.ev
    cell = ev["cell"]
    n = int(ev["radius"] / cell)
    for i in range(-n, n + 1):
        for j in range(-n, n + 1):
            p = (centre[0] + i * cell, centre[1] + j * cell)
            x, y = int((p[0] - stage.canvas.x0) / stage.canvas.px), int((p[1] - stage.canvas.y0) / stage.canvas.px)
            if not (0 <= y < stage.canvas.h and 0 <= x < stage.canvas.w):
                continue
            was, now = stage.peak[y, x], dmg[y, x]
            if was > 0.45 and now < 0.2 and t > ev["rebuild"][0]:
                grow = smooth(ramp(t - ev["rebuild"][0], 0, 1.5))
                stage.solids.prism((p[0], p[1], stage.ground(*p)), [(cell * .33, cell * .33), (-cell * .33, cell * .33), (-cell * .33, -cell * .33), (cell * .33, -cell * .33)], ev["block_height"] * grow * (0.5 + (i * 7 + j * 13) % 5 / 8), 0.3, (*stage.color("paper"), 1.0), outline=cell * 0.06)
