import math

import numpy as np

import ev_fx
import ev_util
from ev_util import ramp, smooth


def setup(stage):
    ev = stage.ev
    stage.route = [stage.point(p) for p in ev["route"]]
    stage.total = ev_util.path_length(stage.route)
    stage.block_s = ev_util.path_length(stage.route[:ev["block_index"] + 1])


def draw(stage, t):
    ev, cv = stage.ev, stage.canvas
    ev_fx.veil(stage, ev["veil"])
    zone(stage, t)
    route(stage, t)
    cargo(stage, t)
    squadron(stage, t)


def zone(stage, t):
    ev, cv = stage.ev, stage.canvas
    k = smooth(ramp(t, ev["arrive"][1] - 0.6, ev["arrive"][1] + 0.4))
    a, b = (stage.point(p) for p in ev["line"])
    c = ev_util.lerp_point(a, b, 0.5)
    r = ev["zone_radius"] * k
    cover = np.clip((r - np.hypot(cv.X - c[0], (cv.Y - c[1]) * 1.6)) / cv.px + 0.5, 0, 1).astype(np.float32)
    cv.flat(cover, stage.color("warn"), 0.18)
    cv.hatch(cover, stage.color("warn"), 0.55, 4.0, 1.4, 45.0)
    cv.line([a, b], 1.4, stage.color("warn"), 0.9 * k, dash=(3, 2.5), offset=-t * 4)
    cv.ring(c, r, 1.0, stage.color("warn"), 0.8 * k)


def route(stage, t):
    ev, cv = stage.ev, stage.canvas
    red = smooth(ramp(t, ev["red"][0], ev["red"][1]))
    gap = ev["gap"]
    near = ev_util.sub_path(stage.route, 0, stage.block_s - gap)
    far = ev_util.sub_path(stage.route, stage.block_s + gap, stage.total)
    cv.inked(stage.route, ev["route_width"], stage.color("trade"), stage.color("ink"), 0.9 * (1 - red), outline=0.4)
    for part in (near, far):
        cv.line(part, ev["route_width"], stage.color("warn"), 0.95 * red, dash=(4, 3))
    if red > 0.3:
        ev_fx.cross(stage, ev_util.along(stage.route, stage.block_s), gap * 0.9, stage.color("warn"), 1.6, red)


def ship_poly(scale):
    return [(2.6 * scale, 0), (1.4 * scale, 1.1 * scale), (-2.2 * scale, 1.1 * scale), (-2.2 * scale, -1.1 * scale), (1.4 * scale, -1.1 * scale)]


def ship(stage, p, yaw, color, scale, alpha=1.0, bob=0.0):
    z = stage.ground(*p) + 0.2 + bob
    stage.solids.prism((p[0], p[1], z), ship_poly(scale), scale * 0.9, yaw, (*color, alpha), outline=scale * 0.18)
    stage.solids.prism((p[0] - scale * 0.5, p[1], z + scale * 0.9), [(0.8 * scale, 0.5 * scale), (-0.8 * scale, 0.5 * scale), (-0.8 * scale, -0.5 * scale), (0.8 * scale, -0.5 * scale)], scale * 0.7, yaw, (*stage.color("paper"), alpha), outline=scale * 0.12)


def cargo(stage, t):
    ev = stage.ev
    n = ev["cargo"]
    spacing = stage.total / n
    block_t = ev["arrive"][1]
    base = [(k * spacing + ev["speed"] * t) % stage.total for k in range(n)]
    start = [(k * spacing + ev["speed"] * block_t) % stage.total for k in range(n)]
    queue = sorted([k for k in range(n) if start[k] < stage.block_s], key=lambda k: -start[k])
    for k in range(n):
        s = base[k]
        if t >= block_t and k in queue:
            s = min(s, stage.block_s - ev["queue_gap"] * (queue.index(k) + 1))
            s = max(s, start[k]) if s < start[k] else s
        p = ev_util.along(stage.route, s)
        q = ev_util.along(stage.route, min(stage.total, s + 2.0))
        ship(stage, p, math.atan2(q[1] - p[1], q[0] - p[0]), stage.color("paper"), ev["cargo_size"], bob=0.05 * math.sin(t * 3 + k))


def squadron(stage, t):
    ev, cv = stage.ev, stage.canvas
    a, b = (stage.point(p) for p in ev["line"])
    u = smooth(ramp(t, *ev["arrive"]))
    for i in range(ev["ships"]):
        slot = ev_util.lerp_point(a, b, (i + 0.5) / ev["ships"])
        start = stage.point(ev["squadron_from"])
        lag = ev_util.smooth(ramp(t, ev["arrive"][0] + i * 0.12, ev["arrive"][1]))
        pts = ev_util.bulge(start, slot, ev["bend"])
        p = ev_util.along(pts, ev_util.path_length(pts) * lag)
        q = ev_util.along(pts, ev_util.path_length(pts) * min(1.0, lag + 0.02))
        yaw = math.atan2(q[1] - p[1], q[0] - p[0]) if lag < 0.98 else math.atan2(b[1] - a[1], b[0] - a[0]) - math.pi / 2
        tail = ev_util.sub_path(pts, 0, ev_util.path_length(pts) * lag)
        cv.line(tail, 0.9, stage.color("paper"), 0.55, dash=(2, 1.5))
        ship(stage, p, yaw, stage.color("side_a"), ev["ship_size"])
