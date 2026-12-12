import math

import numpy as np

import ev_fx
import ev_util
from ev_util import ramp, smooth


def draw(stage, t):
    ev = stage.ev
    ev_fx.veil(stage, ev["veil"])
    silo, target = stage.point(ev["silo"]), stage.point(ev["target"])
    ev_fx.site_icon(stage, silo, stage.color("side_a"), ev["icon"])
    stage.solids.prism((*silo, stage.ground(*silo)), [(1, 0), (-1, 0.6), (-1, -0.6)], ev["icon"], 1.57, (*stage.color("side_a"), 1), outline=0.6)
    ev_fx.site_icon(stage, target, stage.color("paper"), ev["icon"])
    launch = ev["launch"]
    u = ramp(t, launch, ev["impact"])
    if 0 < u < 1 or t < ev["impact"] + 1.0:
        ev_fx.flight(stage, silo, target, ev["peak"], u, stage.color("warn"), ev["width"], trail_fade=1 - smooth(ramp(t, ev["impact"], ev["impact"] + 1.2)), head=u < 1)
    age = t - ev["impact"]
    if stage.lights:
        night_lights(stage, target, age)
    if age >= 0:
        aftermath(stage, target, age)


def aftermath(stage, c, age):
    ev, cv = stage.ev, stage.canvas
    flash = (1 - smooth(ramp(age, 0.0, ev["flash_time"]))) ** 1.5
    if flash > 0:
        ev_fx.veil(stage, 0.85 * flash, "paper")
    ruins(stage, c, age)
    shock(stage, c, age)
    fallout(stage, c, age)
    mushroom(stage, c, age)


def ruins(stage, c, age):
    ev, cv = stage.ev, stage.canvas
    k = smooth(ramp(age, 0.3, 1.5))
    cover = np.clip((ev["ruin_radius"] * k - np.hypot(cv.X - c[0], cv.Y - c[1])) / cv.px + 0.5, 0, 1).astype(np.float32)
    cv.flat(cover, stage.color("ruin"), 0.7)
    cv.hatch(cover, stage.color("ink"), 0.8, 3.0, 1.0, 45.0)
    cv.hatch(cover, stage.color("ink"), 0.6, 3.0, 1.0, -45.0)
    cv.flat(np.clip((ev["ruin_radius"] * 0.4 * k - np.hypot(cv.X - c[0], cv.Y - c[1])) / cv.px + 0.5, 0, 1).astype(np.float32), stage.color("dark"), 0.8)


def shock(stage, c, age):
    ev, cv = stage.ev, stage.canvas
    u = ramp(age, 0.05, ev["shock_time"])
    if 0 < u < 1:
        r, fade = ev["shock_radius"] * math.sqrt(u), (1 - u) ** 0.7
        cv.ring(c, r, 2.6, stage.color("ink"), 0.9 * fade)
        cv.ring(c, r, 1.2, stage.color("paper"), 0.95 * fade)
        cv.ring(c, r * 0.82, 0.9, stage.color("paper"), 0.6 * fade)


def fallout(stage, c, age):
    ev, cv = stage.ev, stage.canvas
    length = ev["plume_length"] * smooth(ramp(age, ev["plume_start"], ev["plume_end"]))
    if length <= 1:
        return
    d = np.array(ev["wind"], float)
    d /= np.hypot(*d)
    px, py = cv.X - c[0], cv.Y - c[1]
    s, n = px * d[0] + py * d[1], px * d[1] - py * d[0]
    half = ev["plume_width"] * (0.12 + 0.88 * np.clip(s / ev["plume_length"], 0, 1) ** 0.6)
    inside = ((s > 0) & (s < length) & (np.abs(n) < half)).astype(np.float32)
    soft = cv.blur(inside, 2.0)
    dens = np.clip(1 - s / ev["plume_length"] * 0.6, 0.3, 1)
    cv.flat(soft, stage.color("fallout"), 0.32)
    cv.hatch(soft * dens, stage.color("fallout"), 0.9, 5.0, 2.2, 35.0)
    edge = np.clip(soft * (1 - soft) * 4, 0, 1)
    cv.flat(edge, stage.color("ink"), 0.55)


def mushroom(stage, c, age):
    ev = stage.ev
    rise = smooth(ramp(age, 0.0, ev["rise_time"]))
    fade = 1 - smooth(ramp(age, ev["cloud_fade"][0], ev["cloud_fade"][1]))
    if rise <= 0 or fade <= 0:
        return
    g = stage.ground(*c)
    h = ev["stem_height"] * rise
    r_cap = ev["cap_radius"] * (0.3 + 0.7 * rise)
    ink = r_cap * 0.07
    s = stage.solids
    s.sphere(np.array([c[0], c[1], g + 1.0]), (r_cap * 0.9, r_cap * 0.9, 2.5), (*stage.color("ash"), 0.85 * fade), outline=ink)
    s.frustum((c[0], c[1], g), r_cap * 0.28, r_cap * 0.16, h, (*stage.color("ash"), fade), outline=ink)
    top = np.array([c[0], c[1], g + h])
    for dz, scale, col in ((-0.05, 0.8, "ash"), (0.3, 1.0, "fire"), (0.7, 0.7, "paper")):
        s.sphere(top + (0, 0, r_cap * dz), (r_cap * scale, r_cap * scale, r_cap * 0.36 * scale), (*stage.color(col), fade), outline=ink)


def night_lights(stage, target, age):
    ev, cv = stage.ev, stage.canvas
    reach = ev["blackout_radius"] * smooth(ramp(age, 0.0, ev["blackout_time"]))
    lit = (np.hypot(cv.X - target[0], cv.Y - target[1]) > reach).astype(np.float32)
    stage.lights.paint(stage, lit * stage.lights.city_power(stage, ev["energy"]))
