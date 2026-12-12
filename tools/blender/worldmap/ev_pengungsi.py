import math

import numpy as np

import ev_fx
import ev_ruin
import ev_util
from ev_util import ramp, smooth


def setup(stage):
    ev_ruin.prepare(stage)
    stage.routes = []
    for r in stage.ev["routes"]:
        pts = [stage.point(p) for p in r["path"]]
        stage.routes.append((r, pts, ev_util.path_length(pts)))


def draw(stage, t):
    ev = stage.ev
    ev_fx.veil(stage, ev["veil"])
    conflict_origin(stage, t)
    refugee_streams(stage, t)
    shelter_camps(stage, t)


def conflict_origin(stage, t):
    ev, cv = stage.ev, stage.canvas
    c = stage.point(ev["origin"])
    grow = smooth(ramp(t, 0.0, 1.3))
    r = ev["ruin_radius"] * grow
    d = np.hypot(cv.X - c[0], cv.Y - c[1])
    patch = np.clip((r - d) / 2.5, 0, 1).astype(np.float32) * np.clip(stage.urban * 3.5 + 0.35, 0, 1)
    cv.flat(patch, stage.color("ruin"), 0.72)
    cv.hatch(patch, stage.color("ink"), 0.8, 2.4, 0.85, 45.0)
    cv.hatch(patch, stage.color("ink"), 0.65, 2.4, 0.85, -45.0)
    zone = np.clip((ev["conflict_radius"] * grow - d) / cv.px + 0.5, 0, 1).astype(np.float32)
    cv.flat(zone, stage.color("warn"), 0.16)
    cv.ring(c, ev["conflict_radius"] * grow, 1.1, stage.color("warn"), 0.85 * grow)
    cv.line([(c[0] + ev["conflict_radius"] * grow * math.cos(a), c[1] + ev["conflict_radius"] * grow * math.sin(a)) for a in np.linspace(0, 6.3, 64)], 0.9, stage.color("ink"), 0.7 * grow, dash=(3.0, 2.2), offset=-t * 4.0)
    ev_fx.site_icon(stage, c, stage.color("warn"), ev["icon"])
    ev_fx.cross(stage, c, ev["icon"] * 0.68, stage.color("paper"), 1.1, grow)
    ev_fx.puffs(stage, c, t, ev["puff_period"], ev["puff_life"], ev["puff_size"], count=4, spread=5.0, drift=(0.9, 0.4))
    ev_fx.rising_smoke(stage, c, t, 4, 2.6, 12.0, life=2.8)


def refugee_column(stage, p, yaw, scale, bob):
    z = stage.ground(*p) + 0.25 + bob
    poly = [(1.6 * scale, 0.0), (0.6 * scale, 0.75 * scale), (-1.4 * scale, 0.75 * scale), (-1.4 * scale, -0.75 * scale), (0.6 * scale, -0.75 * scale)]
    stage.solids.prism((p[0], p[1], z), poly, scale * 0.7, yaw, (*stage.color("flow"), 1.0), outline=scale * 0.16)
    top = [(0.5 * scale, 0.45 * scale), (-0.9 * scale, 0.45 * scale), (-0.9 * scale, -0.45 * scale), (0.5 * scale, -0.45 * scale)]
    stage.solids.prism((p[0], p[1], z + scale * 0.7), top, scale * 0.45, yaw, (*stage.color("paper"), 1.0), outline=scale * 0.1)


def refugee_streams(stage, t):
    ev, cv = stage.ev, stage.canvas
    for idx, (r, pts, total) in enumerate(stage.routes):
        cv.line(pts, r["width"] * 0.6, stage.color("ink"), 0.35, dash=(2.5, 2.5))
        prog = smooth(ramp(t, r["start"], r["end"]))
        if prog > 0.02:
            cv.arrow(pts, prog, r["width"], stage.color("flow"), stage.color("ink"), 0.94, head=r["width"] * 2.8)
        if t >= r["stream_start"]:
            flow_u = smooth(ramp(t, r["stream_start"], r["stream_start"] + 0.8))
            ev_fx.flow_dots(stage, pts, stage.color("paper"), t - r["stream_start"], ev["flow_speed"], ev["flow_spacing"], r["width"] * 0.34, 0.9 * flow_u)
            for k in range(r["columns"]):
                s = ((t - r["stream_start"]) * ev["column_speed"] + k * (total / r["columns"])) % total
                if s < total * 0.08 or s > total * 0.93:
                    continue
                p = ev_util.along(pts, s)
                q = ev_util.along(pts, min(total, s + 2.0))
                yaw = math.atan2(q[1] - p[1], q[0] - p[0])
                refugee_column(stage, p, yaw, ev["column_size"], 0.06 * abs(math.sin(t * 5.0 + k + idx)))


def tent_mesh(stage, p, yaw, scale, grow):
    if grow <= 0.05:
        return
    s = scale * grow
    z = stage.ground(*p) + 0.15
    base = [(1.1 * s, 0.8 * s), (-1.1 * s, 0.8 * s), (-1.1 * s, -0.8 * s), (1.1 * s, -0.8 * s)]
    stage.solids.prism((p[0], p[1], z), base, 0.65 * s, yaw, (*stage.color("paper"), 1.0), outline=0.14 * s)
    roof = [(0.95 * s, 0.42 * s), (-0.95 * s, 0.42 * s), (-0.95 * s, -0.42 * s), (0.95 * s, -0.42 * s)]
    stage.solids.prism((p[0], p[1], z + 0.65 * s), roof, 0.45 * s, yaw, (*stage.color("safe"), 1.0), outline=0.1 * s)


def shelter_camps(stage, t):
    ev, cv = stage.ev, stage.canvas
    for camp in ev["camps"]:
        c = stage.point(camp["city"])
        hub = stage.point(camp["at"])
        k = smooth(ramp(t, camp["arrive"], camp["arrive"] + 1.4))
        ev_fx.site_icon(stage, c, stage.color("safe") if k > 0.3 else stage.color("paper"), ev["icon"] * 0.88)
        if k <= 0.02:
            continue
        r = camp["radius"] * k
        cover = np.clip((r - np.hypot(cv.X - hub[0], cv.Y - hub[1])) / cv.px + 0.5, 0, 1).astype(np.float32) * stage.land
        cv.flat(cover, stage.color("safe"), 0.24 * k)
        cv.ring(hub, r, 1.0, stage.color("safe"), 0.85 * k)
        cv.line([(hub[0] + r * 0.86 * math.cos(a), hub[1] + r * 0.86 * math.sin(a)) for a in np.linspace(0, 6.3, 44)], 0.7, stage.color("paper"), 0.85 * k, dash=(2.0, 1.8))
        pulse_u = ((t - camp["arrive"]) % 1.8) / 1.8
        cv.ring(hub, r * (0.55 + 0.65 * pulse_u), 0.7, stage.color("safe"), 0.65 * (1 - pulse_u) * k)
        cols, rows = camp["grid"]
        gap = ev["tent_gap"]
        for i in range(cols):
            for j in range(rows):
                idx = i * rows + j
                appear = smooth(ramp(t, camp["arrive"] + idx * 0.22, camp["arrive"] + idx * 0.22 + 0.55))
                ox = (i - (cols - 1) / 2) * gap
                oy = (j - (rows - 1) / 2) * gap * 0.85
                tent_mesh(stage, (hub[0] + ox, hub[1] + oy), 0.25, ev["tent_size"], appear)
