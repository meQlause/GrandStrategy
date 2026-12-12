import math

import numpy as np

import ev_fx
import ev_util
from ev_util import lerp, ramp, smooth


def setup(stage):
    ev = stage.ev
    stage.route = [stage.point(p) for p in ev["route"]]
    stage.total = ev_util.path_length(stage.route)
    stage.block_s = ev["block_frac"] * stage.total


def draw(stage, t):
    ev = stage.ev
    ev_fx.veil(stage, ev["veil"])
    zone(stage, t)
    route(stage, t)
    port_icon(stage, t)
    convoy(stage, t)
    blockade_ships(stage, t)
    interception(stage, t)


def port_icon(stage, t):
    ev = stage.ev
    c = stage.point(ev["port"])
    cut = smooth(ramp(t, ev["cut_time"], ev["cut_time"] + 0.6))
    col = stage.color("dark") if cut > 0.5 else stage.color("lamp")
    ev_fx.site_icon(stage, c, col, ev["icon"])
    if cut > 0.4:
        ev_fx.cross(stage, c, ev["icon"] * 0.65, stage.color("warn"), 1.2, cut)


def zone(stage, t):
    ev, cv = stage.ev, stage.canvas
    k = smooth(ramp(t, ev["arrive"][1] - 0.7, ev["arrive"][1] + 0.3))
    if k <= 0.01:
        return
    a, b = (stage.point(p) for p in ev["line"])
    c = ev_util.lerp_point(a, b, 0.5)
    r = ev["zone_radius"] * k
    cover = np.clip((r - np.hypot(cv.X - c[0], (cv.Y - c[1]) * 1.55)) / cv.px + 0.5, 0, 1).astype(np.float32)
    cv.flat(cover, stage.color("warn"), 0.2)
    cv.hatch(cover, stage.color("warn"), 0.58, 4.2, 1.5, 45.0)
    cv.line([a, b], 1.6, stage.color("warn"), 0.95 * k, dash=(3.2, 2.2), offset=-t * 5)
    cv.ring(c, r, 1.1, stage.color("warn"), 0.85 * k)


def route(stage, t):
    ev, cv = stage.ev, stage.canvas
    cut = smooth(ramp(t, ev["cut_time"], ev["cut_time"] + 0.6))
    gap = ev["gap"]
    near = ev_util.sub_path(stage.route, 0, max(1.0, stage.block_s - gap))
    far = ev_util.sub_path(stage.route, min(stage.total, stage.block_s + gap), stage.total)
    if cut < 0.99:
        cv.inked(stage.route, ev["route_width"], stage.color("trade"), stage.color("ink"), 0.92 * (1 - cut), outline=0.45)
        ev_fx.flow_dots(stage, stage.route, stage.color("paper"), t, ev["flow_speed"], ev["flow_spacing"], ev["route_width"] * 0.45, 0.95 * (1 - cut))
    if cut > 0.01:
        cv.inked(near, ev["route_width"], stage.color("trade"), stage.color("ink"), 0.75 * cut, outline=0.4)
        cv.line(far, ev["route_width"], stage.color("warn"), 0.95 * cut, dash=(3.5, 3.0))
        spot = ev_util.along(stage.route, stage.block_s)
        ev_fx.cross(stage, spot, gap * 0.95, stage.color("warn"), 1.7, cut)
        ring_u = ramp(t, ev["cut_time"], ev["cut_time"] + 1.1)
        if 0 < ring_u < 1:
            cv.ring(spot, gap * (1.2 + 3.0 * ring_u), 1.3, stage.color("warn"), 0.85 * (1 - ring_u))


def merchant_hull(stage, p, yaw, color, deck_color, scale, bob=0.0):
    z = stage.ground(*p) + 0.2 + bob
    poly = [(2.4 * scale, 0), (1.3 * scale, 1.0 * scale), (-2.2 * scale, 1.0 * scale), (-2.2 * scale, -1.0 * scale), (1.3 * scale, -1.0 * scale)]
    stage.solids.prism((p[0], p[1], z), poly, scale * 0.85, yaw, (*color, 1.0), outline=scale * 0.18)
    cargo_box = [(0.9 * scale, 0.55 * scale), (-1.1 * scale, 0.55 * scale), (-1.1 * scale, -0.55 * scale), (0.9 * scale, -0.55 * scale)]
    stage.solids.prism((p[0], p[1], z + scale * 0.85), cargo_box, scale * 0.55, yaw, (*deck_color, 1.0), outline=scale * 0.12)


def warship_hull(stage, p, yaw, color, scale, bob=0.0):
    z = stage.ground(*p) + 0.25 + bob
    poly = [(3.0 * scale, 0), (0.8 * scale, 0.95 * scale), (-2.3 * scale, 0.85 * scale), (-2.3 * scale, -0.85 * scale), (0.8 * scale, -0.95 * scale)]
    stage.solids.prism((p[0], p[1], z), poly, scale * 0.95, yaw, (*color, 1.0), outline=scale * 0.2)
    bridge = [(0.3 * scale, 0.45 * scale), (-0.9 * scale, 0.45 * scale), (-0.9 * scale, -0.45 * scale), (0.3 * scale, -0.45 * scale)]
    stage.solids.prism((p[0], p[1], z + scale * 0.95), bridge, scale * 0.75, yaw, (*stage.color("paper"), 1.0), outline=scale * 0.14)


def wake(stage, s, length, alpha):
    if alpha <= 0.02 or s <= 1.0:
        return
    pts = ev_util.sub_path(stage.route, max(0.0, s - length), s)
    stage.canvas.line(pts, 0.85, stage.color("paper"), 0.55 * alpha, dash=(2.0, 1.5))


def convoy(stage, t):
    ev = stage.ev
    n = ev["cargo_count"]
    cut_t = ev["cut_time"]
    for i in range(n):
        s0 = ev["lead_start"] - i * ev["convoy_gap"]
        free_s = s0 + ev["convoy_speed"] * t
        stop_s = min(stage.block_s - ev["stop_margin"] - i * ev["stop_gap"], s0 + ev["convoy_speed"] * cut_t)
        if t < cut_t:
            s = free_s
            wake_a = 1.0
        else:
            brake = smooth(ramp(t, cut_t, cut_t + 0.9))
            s = lerp(s0 + ev["convoy_speed"] * cut_t, stop_s, brake)
            wake_a = 1.0 - brake * 0.85
        s = max(0.0, min(stage.total, s))
        p = ev_util.along(stage.route, s)
        q = ev_util.along(stage.route, min(stage.total, s + 2.0))
        yaw = math.atan2(q[1] - p[1], q[0] - p[0])
        side = (-math.sin(yaw), math.cos(yaw))
        lane = ((i % 2) * 2 - 1) * ev["lane_offset"] if i > 0 else 0.0
        pos = (p[0] + side[0] * lane, p[1] + side[1] * lane)
        wake(stage, s, 9.0, wake_a)
        if i == 0:
            warship_hull(stage, pos, yaw, stage.color("side_b"), ev["escort_size"], 0.05 * math.sin(t * 3 + i))
        else:
            merchant_hull(stage, pos, yaw, stage.color("paper"), stage.color("trade"), ev["cargo_size"], 0.04 * math.sin(t * 3 + i))


def blockade_ships(stage, t):
    ev, cv = stage.ev, stage.canvas
    a, b = (stage.point(p) for p in ev["line"])
    start = stage.point(ev["squadron_from"])
    n = ev["ships"]
    for i in range(n):
        slot = ev_util.lerp_point(a, b, (i + 0.5) / n)
        lag = smooth(ramp(t, ev["arrive"][0] + i * 0.14, ev["arrive"][1]))
        pts = ev_util.bulge(start, slot, ev["bend"])
        plen = ev_util.path_length(pts)
        p = ev_util.along(pts, plen * lag)
        q = ev_util.along(pts, plen * min(1.0, lag + 0.02))
        if lag < 0.98:
            yaw = math.atan2(q[1] - p[1], q[0] - p[0])
            patrol_p = p
        else:
            patrol_p = (slot[0] + math.sin(t * 1.4 + i * 1.7) * 2.2, slot[1])
            yaw = math.atan2(b[1] - a[1], b[0] - a[0]) + math.pi / 2
        tail = ev_util.sub_path(pts, 0, plen * lag)
        cv.line(tail, 0.9, stage.color("paper"), 0.5, dash=(2.0, 1.5))
        warship_hull(stage, patrol_p, yaw, stage.color("side_a"), ev["ship_size"], 0.05 * math.cos(t * 2.8 + i))


def interception(stage, t):
    ev = stage.ev
    a, b = (stage.point(p) for p in ev["line"])
    mid = ev_util.lerp_point(a, b, 0.5)
    stop_pt = ev_util.along(stage.route, stage.block_s - ev["stop_margin"])
    for shot in ev["shots"]:
        u = ramp(t, shot["time"], shot["time"] + shot["flight"])
        ship_p = ev_util.lerp_point(a, b, shot["slot"])
        if 0 < u < 1:
            ev_fx.flight(stage, ship_p, stop_pt, ev["shot_peak"], u, stage.color("fire"), 1.0, fade_pts=10, track_alpha=0.25)
        age = t - (shot["time"] + shot["flight"])
        ev_fx.blast(stage, stop_pt, age, 5.5, 0.9)
        if age >= 0:
            ev_fx.rising_smoke(stage, stop_pt, age, 3, 2.2, 11.0, life=2.6)
