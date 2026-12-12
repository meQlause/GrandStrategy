import math

import numpy as np

import ev_fx
import ev_util
from ev_util import ramp, smooth


def setup(stage):
    stage.links = []
    for link in stage.ev["links"]:
        pts = [stage.point(p) for p in link["path"]]
        stage.links.append((link, pts, ev_util.path_length(pts)))


def draw(stage, t):
    ev = stage.ev
    ev_fx.veil(stage, ev["veil"])
    draw_routes(stage, t)
    quarantine_zones(stage, t)
    city_outbreaks(stage, t)


def city_quarantined(ev, name, t):
    for q in ev["quarantines"]:
        if q["city"] == name and t >= q["start"]:
            return smooth(ramp(t, q["start"], q["start"] + 0.7))
    return 0.0


def draw_routes(stage, t):
    ev, cv = stage.ev, stage.canvas
    for link, pts, total in stage.links:
        cv.inked(pts, ev["route_width"] * 0.55, stage.color("trade"), stage.color("ink"), 0.45, outline=0.35)
        prog = smooth(ramp(t, link["start"], link["arrive"]))
        if prog <= 0.01:
            continue
        q_src = city_quarantined(ev, link["from"], t)
        q_dst = city_quarantined(ev, link["to"], t)
        block = max(q_src, q_dst)
        upto = total * prog
        cv.inked(pts, ev["route_width"], stage.color("warn"), stage.color("ink"), 0.94 * (1 - 0.35 * block), outline=0.6, upto=upto)
        if block < 0.92:
            sub = ev_util.sub_path(pts, 0.0, max(1.0, upto))
            ev_fx.flow_dots(stage, sub, stage.color("paper"), t - link["start"], ev["pulse_speed"], ev["pulse_spacing"], ev["route_width"] * 0.52, 0.95 * (1 - block))
        if block > 0.1:
            cut_s = total * (0.24 if q_src >= q_dst else 0.76)
            p = ev_util.along(pts, cut_s)
            ev_fx.cross(stage, p, ev["route_width"] * 1.9, stage.color("quarantine"), 2.2, block)


def city_outbreaks(stage, t):
    ev, cv = stage.ev, stage.canvas
    for city in ev["cities"]:
        c = stage.point(city["at"])
        inf = smooth(ramp(t, city["infect"], city["infect"] + 0.8))
        q = city_quarantined(ev, city["name"], t)
        if inf <= 0.01:
            ev_fx.site_icon(stage, c, stage.color("paper"), ev["icon"] * 0.85)
            continue
        r = city["radius"] * inf * (1.0 - 0.15 * q)
        d = np.hypot(cv.X - c[0], cv.Y - c[1])
        haze = np.clip((r - d) / (r * 0.6 + 1.0), 0, 1).astype(np.float32)
        cv.flat(haze, stage.color("warn"), 0.32 * inf)
        cv.ring(c, r, 2.2, stage.color("warn"), 0.92 * inf)
        for p_idx in range(2):
            age = ((t - city["infect"] + p_idx * 0.85) % 1.7) / 1.7
            cv.ring(c, r * (0.35 + 1.05 * age), 1.9, stage.color("fire") if p_idx == 0 else stage.color("paper"), 0.92 * (1 - age) * inf * (1 - 0.35 * q))
        ev_fx.site_icon(stage, c, stage.color("warn"), ev["icon"])
        z = stage.ground(*c) + 0.5
        beacon_h = (8.0 + 5.5 * city["weight"]) * inf * (1 - 0.2 * q)
        stage.solids.frustum((c[0], c[1], z), 5.2, 2.8, beacon_h, (*stage.color("warn"), 0.98), outline=0.75)
        pulse_r = 3.4 + 0.7 * math.sin(t * 5.0 + city["infect"])
        stage.solids.sphere(np.array([c[0], c[1], z + beacon_h + 2.4]), pulse_r * inf, (*stage.color("fire"), 1.0), outline=0.55)


def quarantine_zones(stage, t):
    ev, cv = stage.ev, stage.canvas
    pos_map = {c["name"]: c["at"] for c in ev["cities"]}
    for q in ev["quarantines"]:
        k = smooth(ramp(t, q["start"], q["start"] + 0.8))
        if k <= 0.01:
            continue
        c = stage.point(pos_map[q["city"]])
        r = q["radius"] * k
        d = np.hypot(cv.X - c[0], cv.Y - c[1])
        band = np.clip((r - d) / cv.px + 0.5, 0, 1).astype(np.float32) * np.clip((d - r * 0.62) / cv.px + 0.5, 0, 1).astype(np.float32)
        cv.flat(band, stage.color("quarantine"), 0.26 * k)
        cv.hatch(band, stage.color("quarantine"), 0.78 * k, 5.5, 2.1, 45.0)
        cv.ring(c, r, 2.6, stage.color("ink"), 0.92 * k)
        cv.line([(c[0] + r * math.cos(a), c[1] + r * math.sin(a)) for a in np.linspace(0, 6.3, 64)], 2.0, stage.color("quarantine"), 0.96 * k, dash=(6.0, 4.0), offset=t * 4.0)
        cv.ring(c, r * 0.62, 1.4, stage.color("paper"), 0.85 * k)
