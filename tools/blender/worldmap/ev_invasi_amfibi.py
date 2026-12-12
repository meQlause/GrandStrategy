import math

import numpy as np

import ev_fx
import ev_util
from ev_front import Territory
from ev_util import ramp, smooth


def setup(stage):
    stage.territory = Territory(stage, stage.ev["territory"])


def draw(stage, t):
    ev = stage.ev
    ev_fx.veil(stage, ev["veil"])
    stage.territory.paint(t)
    beachheads(stage, t)
    push_arrows(stage, t)
    bombardment(stage, t)
    escorts(stage, t)
    landing_craft(stage, t)
    front_puffs(stage, t)


def beachheads(stage, t):
    ev, cv = stage.ev, stage.canvas
    for bh in ev["beachheads"]:
        k = smooth(ramp(t, bh["time"], bh["time"] + 1.0))
        if k <= 0.01:
            continue
        c = stage.point(bh["at"])
        r = bh["radius"] * k
        cover = np.clip((r - np.hypot(cv.X - c[0], cv.Y - c[1])) / cv.px + 0.5, 0, 1).astype(np.float32) * stage.land
        cv.flat(cover, stage.color("side_a"), 0.28 * k)
        cv.ring(c, r, 1.3, stage.color("paper"), 0.9 * k)
        cv.ring(c, r * 0.92, 0.8, stage.color("side_a"), 0.95 * k)
        ev_fx.site_icon(stage, c, stage.color("side_a"), ev["icon"] * k, k)


def push_arrows(stage, t):
    for a in stage.ev["arrows"]:
        path = ev_util.bulge(stage.point(a["from"]), stage.point(a["to"]), a["bend"])
        k = smooth(ramp(t, a["start"], a["end"]))
        if k > 0.01:
            stage.canvas.arrow(path, k, a["width"], stage.color("side_a"), stage.color("ink"), 0.95)


def bombardment(stage, t):
    ev = stage.ev
    for s in ev["shells"]:
        a = stage.point(s["from"])
        b = stage.point(s["to"])
        u = ramp(t, s["time"], s["time"] + s["flight"])
        if 0 < u < 1:
            ev_fx.flight(stage, a, b, ev["shell_peak"], u, stage.color("fire"), 0.9, fade_pts=10, track_alpha=0.25)
        age = t - (s["time"] + s["flight"])
        ev_fx.blast(stage, b, age, s["radius"], 1.0)
        if age >= 0:
            ev_fx.rising_smoke(stage, b, age, 3, s["radius"] * 0.45, s["radius"] * 2.2, life=2.4)


def escort_hull(stage, p, yaw, color, scale):
    z = stage.ground(*p) + 0.25
    poly = [(2.9 * scale, 0), (0.8 * scale, 0.95 * scale), (-2.2 * scale, 0.85 * scale), (-2.2 * scale, -0.85 * scale), (0.8 * scale, -0.95 * scale)]
    stage.solids.prism((p[0], p[1], z), poly, scale * 0.9, yaw, (*color, 1.0), outline=scale * 0.18)
    bridge = [(0.3 * scale, 0.45 * scale), (-0.9 * scale, 0.45 * scale), (-0.9 * scale, -0.45 * scale), (0.3 * scale, -0.45 * scale)]
    stage.solids.prism((p[0], p[1], z + scale * 0.9), bridge, scale * 0.7, yaw, (*stage.color("paper"), 1.0), outline=scale * 0.12)


def lander_hull(stage, p, yaw, color, scale):
    z = stage.ground(*p) + 0.22
    poly = [(2.1 * scale, 0.85 * scale), (2.1 * scale, -0.85 * scale), (-2.0 * scale, -0.95 * scale), (-2.0 * scale, 0.95 * scale)]
    stage.solids.prism((p[0], p[1], z), poly, scale * 0.75, yaw, (*color, 1.0), outline=scale * 0.18)
    deck = [(0.6 * scale, 0.5 * scale), (-1.4 * scale, 0.5 * scale), (-1.4 * scale, -0.5 * scale), (0.6 * scale, -0.5 * scale)]
    stage.solids.prism((p[0], p[1], z + scale * 0.75), deck, scale * 0.45, yaw, (*stage.color("paper"), 1.0), outline=scale * 0.12)


def escorts(stage, t):
    ev = stage.ev
    for i, e in enumerate(ev["escorts"]):
        p0 = stage.point(e["at"])
        p = (p0[0] + math.sin(t * 1.1 + i * 2.0) * 1.8, p0[1] + 0.3 * math.cos(t * 1.3 + i))
        escort_hull(stage, p, e["yaw"], stage.color("side_a"), ev["escort_size"])


def landing_craft(stage, t):
    ev, cv = stage.ev, stage.canvas
    for c in ev["craft"]:
        a, b = stage.point(c["from"]), stage.point(c["to"])
        pts = ev_util.bulge(a, b, c.get("bend", 0.0))
        plen = ev_util.path_length(pts)
        u = smooth(ramp(t, c["start"], c["land"]))
        p = ev_util.along(pts, plen * u)
        q = ev_util.along(pts, plen * min(1.0, u + 0.03))
        yaw = math.atan2(q[1] - p[1], q[0] - p[0]) if u < 0.97 else math.atan2(b[1] - a[1], b[0] - a[0])
        if u > 0.02:
            tail = ev_util.sub_path(pts, max(0.0, plen * u - 14.0), plen * u)
            cv.line(tail, 0.8, stage.color("paper"), 0.55, dash=(2.2, 1.6))
            full_lane = ev_util.sub_path(pts, 0.0, plen * u)
            cv.line(full_lane, 0.6, stage.color("side_a"), 0.38, dash=(3.0, 2.5))
        lander_hull(stage, p, yaw, stage.color("side_a"), ev["craft_size"])


def front_puffs(stage, t):
    ev = stage.ev
    for c in ev["contacts"]:
        if t >= c["start"]:
            ev_fx.puffs(stage, stage.point(c["at"]), t - c["start"], ev["puff_period"], ev["puff_life"], ev["puff_size"])
