import math

import numpy as np

import ev_fx
import ev_grid
import ev_util
from ev_front import Territory
from ev_util import ramp, smooth


def setup(stage):
    stage.territory = Territory(stage, stage.ev["territory"])


def night_lights(stage, t):
    ev, cv = stage.ev["blackout"], stage.canvas
    p = stage.point(ev["origin"])
    off = ev["start"] + np.hypot(cv.X - p[0], cv.Y - p[1]) / ev["speed"] + stage.lights.district * ev["jitter"]
    stage.lights.paint(stage, (t < off).astype(np.float32) * stage.lights.city_power(stage, stage.ev["energy"]))


def draw(stage, t):
    ev = stage.ev
    ev_fx.veil(stage, ev["veil"])
    stage.territory.paint(t)
    if stage.lights:
        night_lights(stage, t)
    air_symbol(stage, t)
    grid(stage, t)
    for strike in ev["strikes"]:
        strike_fx(stage, strike, t)
    bombers(stage, t)


def air_symbol(stage, t):
    ev, cv = stage.ev, stage.canvas
    c, r = stage.point(ev["air_centre"]), ev["air_radius"]
    k = smooth(ramp(t, 0.0, 0.6))
    cv.ring(c, r * k, 1.0, stage.color("side_a"), 0.8)
    cv.line([(c[0] + r * math.cos(a), c[1] + r * math.sin(a)) for a in np.linspace(0, 6.3, 40)], 0.5, stage.color("ink"), 0.5, dash=(2, 3), offset=-t * 6)
    for i in range(3):
        y = c[1] - 4 + i * 4.2
        cv.inked([(c[0] - 7, y - 3), (c[0], y + 1.5), (c[0] + 7, y - 3)], 2.0, stage.color("side_a"), stage.color("ink"), 0.95 * k, outline=0.4)
    for j in range(2):
        a = t * 1.1 + j * math.pi
        p = (c[0] + r * 0.75 * math.cos(a), c[1] + r * 0.75 * math.sin(a))
        stage.solids.prism((p[0], p[1], stage.ground(*p) + ev["fighter_alt"]), scaled([(1.7, 0), (-1, 1), (-1, -1)], ev["plane_scale"]), 0.5, a + math.pi / 2, (*stage.color("side_a"), k), outline=0.3)


def grid(stage, t):
    ev = stage.ev
    for line in ev["lines"]:
        ev_grid.paint_line(stage, line, t)
        for dot in range(line.get("dots", 0)):
            path = [stage.point(p) for p in line["path"]]
            s = (dot * ev_util.path_length(path) / line["dots"] + t * 9) % ev_util.path_length(path)
            if ev_grid.lit(line, s, t):
                stage.canvas.disc(ev_util.along(path, s), 0.9, stage.color("paper"), 0.95)
    for city in ev["cities"]:
        line = ev["lines"][city["line"]]
        ev_grid.paint_city(stage, stage.cities[city["name"]], ev_grid.lit(line, city["s"], t), ev["city_radius"])
    for strike in ev["strikes"]:
        site(stage, strike, t)


def site(stage, strike, t):
    c = stage.point(strike["at"])
    hit = t >= strike["time"] + strike["fall"]
    ev_fx.site_icon(stage, c, stage.color("dark") if hit else stage.color("lamp"), stage.ev["icon"])
    if hit:
        ev_fx.cross(stage, c, stage.ev["icon"] * 0.7, stage.color("warn"), 1.3)


def strike_fx(stage, strike, t):
    c = stage.point(strike["at"])
    age = t - strike["time"]
    for i in range(strike["bombs"]):
        a = age - i * 0.12
        if 0 <= a < strike["fall"]:
            u = a / strike["fall"]
            p = np.array([c[0] + (i - 1) * 2.0 - 4 * (1 - u), c[1] + (i - 1) * 1.5, stage.ground(*c) + stage.ev["bomber_alt"] * (1 - u * u)])
            stage.solids.sphere(p, 0.9, (*stage.color("ink"), 1.0), outline=0.25)
    ev_fx.blast(stage, c, age - strike["fall"], strike["radius"], 1.4)
    ev_fx.rising_smoke(stage, c, age - strike["fall"], 4, strike["radius"] * 0.45, strike["radius"] * 2.4)


def bombers(stage, t):
    ev = stage.ev
    a, b = stage.point(ev["bomber_path"][0]), stage.point(ev["bomber_path"][1])
    u = ramp(t, *ev["bomber_time"])
    if not 0 < u < 1:
        return
    d = np.array(b) - np.array(a)
    yaw = math.atan2(d[1], d[0])
    side = np.array([-d[1], d[0]]) / np.hypot(*d)
    for k, (lag, off) in enumerate([(0, 0), (0.05, 1), (0.05, -1), (0.1, 2), (0.1, -2)]):
        p = np.array(a) + d * (u - lag) + side * off * ev["bomber_spacing"]
        z = stage.ground(*p) + ev["bomber_alt"]
        stage.solids.prism((p[0], p[1], z), scaled([(2.4, 0), (-1.6, 1.8), (-1.6, -1.8)], ev["plane_scale"]), 0.8, yaw, (*stage.color("side_a"), 1), outline=0.4)
        stage.canvas.disc((p[0], p[1]), 1.4, stage.color("ink"), 0.35)


def scaled(poly, k):
    return [(x * k, y * k) for x, y in poly]
