import math

import numpy as np

import ev_fx
import ev_util
from ev_util import lerp, ramp, smooth


def setup(stage):
    ev, cv = stage.ev, stage.canvas
    nodes = [dict(n, xy=stage.point(n["at"])) for n in ev["hubs"]]
    stage.hubs = nodes
    stage.hub_map = {n["name"]: n for n in nodes}

    best = np.full(cv.X.shape, np.inf, np.float32)
    hub_hit = np.zeros(cv.X.shape, np.float32)
    hub_idx = np.zeros(cv.X.shape, np.int32)
    for idx, n in enumerate(nodes):
        x, y = n["xy"]
        d = np.hypot(cv.X - x, cv.Y - y)
        closer = d < best
        best[closer] = d[closer]
        hub_hit[closer] = n["hit"]
        hub_idx[closer] = idx
    stage.hub_hit = hub_hit
    stage.hub_idx = hub_idx


def hub_status(t, hit, idx):
    if t < hit:
        return 0.0, False
    age = t - hit
    glitch = smooth(ramp(age, 0.0, 0.5))
    blink = math.sin(t * 28.0 + idx * 2.7) * math.cos(t * 17.0 - idx * 1.3) > 0.0
    return glitch, blink


def grid_power(stage, t):
    dist_jit = stage.lights.district
    age = t - stage.hub_hit
    brownout = ((dist_jit * 13.0 + stage.hub_idx * 0.37) % 1.0) < 0.45
    strobe = 0.5 + 0.5 * np.sin(t * 34.0 + dist_jit * 29.0 + stage.hub_idx * 2.3)
    flick_lvl = np.where(brownout, 0.12 + 0.25 * strobe, 0.35 + 0.65 * strobe)
    k = np.clip(age / 0.45, 0.0, 1.0)
    return (1.0 - k + k * flick_lvl).astype(np.float32)


def draw(stage, t):
    ev = stage.ev
    ev_fx.veil(stage, ev["veil"])
    stage.lights.paint(stage, grid_power(stage, t))
    draw_cables(stage, t)
    draw_data_centers(stage, t)


def draw_cables(stage, t):
    ev, cv = stage.ev, stage.canvas
    for idx, edge in enumerate(ev["cables"]):
        a = stage.hub_map[edge["from"]]
        b = stage.hub_map[edge["to"]]
        pts = ev_util.bulge(a["xy"], b["xy"], edge.get("bend", 0.0))
        total = ev_util.path_length(pts)
        t_a, t_b = a["hit"], b["hit"]

        if t < t_a:
            cv.inked(pts, ev["cable_width"], stage.color("ai_cyan"), stage.color("ink"), 0.85, outline=0.5)
            ev_fx.flow_dots(stage, pts, stage.color("paper"), t, 24.0, 20.0, ev["cable_width"] * 0.52, 0.92)
            continue

        u = smooth(ramp(t, t_a, max(t_a + 0.35, t_b)))
        glitch_s = total * u
        broken = ev_util.sub_path(pts, 0.0, max(1.0, glitch_s))
        blink = math.sin(t * 30.0 + idx * 2.1) > 0.0
        col = stage.color("warn") if blink else stage.color("ai_cyan")

        cv.inked(pts, ev["cable_width"], stage.color("ai_cyan"), stage.color("ink"), 0.55, outline=0.45)
        if glitch_s > 2.0:
            cv.line(broken, ev["cable_width"] * 1.15, col, 0.92, dash=(5.5, 3.0), offset=-t * 28.0)
            ev_fx.flow_dots(stage, broken, stage.color("warn"), t, 58.0, 15.0, ev["cable_width"] * 0.65, 0.95)
            ev_fx.flow_dots(stage, broken[::-1], stage.color("ai_cyan"), t * 1.3, 46.0, 19.0, ev["cable_width"] * 0.55, 0.9)

        if t < t_b:
            pulse_pt = ev_util.along(pts, glitch_s)
            cv.disc(pulse_pt, ev["cable_width"] * 2.5, stage.color("warn"), 0.95)
            cv.disc(pulse_pt, ev["cable_width"] * 1.25, stage.color("paper"), 0.98)

        pts3 = np.array([(*p, stage.ground(*p) + 1.4 + 2.5 * math.sin(math.pi * i / (len(pts) - 1))) for i, p in enumerate(pts)])
        cols = np.array([(*(stage.color("warn") if (i + int(t * 14)) % 3 == 0 else stage.color("ai_cyan")), 0.65 * u) for i in range(len(pts))])
        stage.solids.tube(pts3, np.full(len(pts), ev["cable_width"] * 0.38), cols)


def draw_data_centers(stage, t):
    ev, cv = stage.ev, stage.canvas
    sz = ev["dc_size"]
    for idx, hub in enumerate(stage.hubs):
        c = hub["xy"]
        g = stage.ground(*c) + 0.35
        glitch, blink = hub_status(t, hub["hit"], idx)

        if glitch > 0.02:
            r = hub["radius"] * (0.4 + 0.6 * glitch)
            sl = cv.box_window(c, r * 1.35 + cv.px * 2)
            d = np.hypot(cv.X[sl] - c[0], cv.Y[sl] - c[1])
            cov = np.clip((r - d) / cv.px + 0.5, 0, 1).astype(np.float32) * stage.land[sl]
            zone_col = stage.color("warn") if blink else stage.color("ai_cyan")
            cv.over(cov, zone_col, 0.24 * glitch, sl)
            cv.hatch(cov, stage.color("warn"), 0.52 * glitch, 4.6, 1.3, 45.0 if blink else -45.0, sl=sl)
            cv.ring(c, r, 1.9, zone_col, 0.92 * glitch)
            for w in range(2):
                pu = ((t - hub["hit"] + w * 0.45) % 0.9) / 0.9
                pcol = stage.color("warn") if w == 0 else stage.color("ai_cyan")
                cv.ring(c, r * (0.35 + 1.15 * pu), 1.6, pcol, 0.9 * (1 - pu) * glitch)

        beacon_col = (stage.color("warn") if blink else stage.color("ai_cyan")) if glitch > 0.05 else stage.color("ai_cyan")
        ev_fx.site_icon(stage, c, beacon_col, ev["icon"])
        if glitch > 0.45 and blink:
            ev_fx.cross(stage, c, ev["icon"] * 0.85, stage.color("warn"), 1.5, glitch)

        for ox, oy, h_mul in ((-sz * 1.2, -sz * 0.4, 0.85), (0.0, sz * 0.5, 1.25), (sz * 1.2, -sz * 0.3, 0.95)):
            bx, by = c[0] + ox, c[1] + oy
            bz = stage.ground(bx, by) + 0.3
            h = hub["height"] * h_mul
            poly = [(sz * 0.72, sz * 0.72), (-sz * 0.72, sz * 0.72), (-sz * 0.72, -sz * 0.72), (sz * 0.72, -sz * 0.72)]
            stage.solids.prism((bx, by, bz), poly, h, 0.15, (*stage.color("dc_body"), 0.98), outline=sz * 0.14)
            stage.solids.prism((bx, by, bz + h), poly, h * 0.18, 0.15, (*beacon_col, 1.0), outline=sz * 0.1)

        if glitch > 0.25:
            orb_z = g + hub["height"] * 1.65 + 2.2 * math.sin(t * 7.0 + idx)
            stage.solids.sphere(np.array([c[0], c[1], orb_z]), sz * 0.85 * glitch, (*beacon_col, 0.98), outline=sz * 0.14)
