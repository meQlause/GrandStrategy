import math

import numpy as np

import ev_fx
import ev_util
from ev_util import lerp, ramp, smooth


def setup(stage):
    ev = stage.ev
    stage.pipes = [(p, [stage.point(q) for q in p["path"]], ev_util.path_length([stage.point(q) for q in p["path"]])) for p in ev["pipelines"]]
    stage.lanes = [(ln, [stage.point(q) for q in ln["path"]], ev_util.path_length([stage.point(q) for q in ln["path"]])) for ln in ev["sea_lanes"]]


def draw(stage, t):
    ev = stage.ev
    ev_fx.veil(stage, ev["veil"])
    draw_sea_lanes(stage, t)
    draw_pipelines(stage, t)
    draw_refineries(stage, t)


def tanker_ship(stage, p, yaw, color, scale, bob=0.0):
    z = stage.ground(*p) + 0.25 + bob
    hull = [(2.6 * scale, 0), (1.5 * scale, 1.0 * scale), (-2.3 * scale, 1.0 * scale), (-2.3 * scale, -1.0 * scale), (1.5 * scale, -1.0 * scale)]
    deck = [(0.6 * scale, 0.55 * scale), (-1.4 * scale, 0.55 * scale), (-1.4 * scale, -0.55 * scale), (0.6 * scale, -0.55 * scale)]
    bridge = [(-1.2 * scale, 0.48 * scale), (-2.0 * scale, 0.48 * scale), (-2.0 * scale, -0.48 * scale), (-1.2 * scale, -0.48 * scale)]
    stage.solids.prism((p[0], p[1], z), hull, scale * 0.85, yaw, (*color, 0.98), outline=scale * 0.16)
    stage.solids.prism((p[0], p[1], z + scale * 0.85), deck, scale * 0.28, yaw, (*stage.color("warn"), 0.95), outline=scale * 0.1)
    stage.solids.prism((p[0], p[1], z + scale * 0.85), bridge, scale * 0.72, yaw, (*stage.color("paper"), 0.98), outline=scale * 0.12)


def draw_sea_lanes(stage, t):
    ev, cv = stage.ev, stage.canvas
    for ln, pts, total in stage.lanes:
        halt_t = ln["halt"]
        halt_u = smooth(ramp(t, halt_t, halt_t + 0.6))
        stop_s = total * ln["stop_at"]
        if halt_u < 0.96:
            cv.inked(pts, ln["width"], stage.color("trade"), stage.color("ink"), 0.88 * (1 - halt_u), outline=0.45)
        if halt_u > 0.04:
            cv.line(pts, ln["width"] * 0.85, stage.color("warn"), 0.88 * halt_u, dash=(5.0, 3.8))
            stop_pt = ev_util.along(pts, stop_s)
            ev_fx.cross(stage, stop_pt, ln["cross"], stage.color("warn"), ln["width"] * 0.95, halt_u)
            pu = ((t - halt_t) % 1.25) / 1.25
            cv.ring(stop_pt, ln["cross"] * (0.9 + 1.45 * pu), ln["width"] * 0.45, stage.color("paper"), 0.85 * (1 - pu) * halt_u)

        n = ln["tankers"]
        spacing = total / n
        base = [(k * spacing + ln["speed"] * t) % total for k in range(n)]
        frozen = [(k * spacing + ln["speed"] * halt_t) % total for k in range(n)]
        queued = sorted([k for k in range(n) if frozen[k] < stop_s], key=lambda k: -frozen[k])
        for k in range(n):
            s = base[k]
            if t >= halt_t and k in queued:
                limit = max(6.0, stop_s - ln["queue_gap"] * (queued.index(k) + 1))
                s = min(s, limit)
                if s < frozen[k]:
                    s = frozen[k]
            p = ev_util.along(pts, s)
            q = ev_util.along(pts, min(total, s + 2.5))
            yaw = math.atan2(q[1] - p[1], q[0] - p[0])
            tanker_ship(stage, p, yaw, stage.color("char"), ev["tanker_size"], bob=0.06 * math.sin(t * 3.0 + k))


def draw_pipelines(stage, t):
    ev, cv = stage.ev, stage.canvas
    for p, pts, total in stage.pipes:
        cut_u = smooth(ramp(t, p["cut"], p["cut"] + 0.55))
        if cut_u < 0.96:
            cv.inked(pts, p["width"], stage.color("trade"), stage.color("ink"), 0.92 * (1 - cut_u), outline=0.45)
            ev_fx.flow_dots(stage, pts, stage.color("gold"), t, p["speed"], p["spacing"], p["width"] * 0.46, 0.95 * (1 - cut_u))
        if cut_u > 0.04:
            cv.line(pts, p["width"] * 0.85, stage.color("warn"), 0.9 * cut_u, dash=(4.6, 3.6))
            mid = ev_util.along(pts, total * p["cut_at"])
            ev_fx.cross(stage, mid, p["cross"], stage.color("warn"), p["width"] * 0.95, cut_u)
            pu = ((t - p["cut"]) % 1.3) / 1.3
            cv.ring(mid, p["cross"] * (0.85 + 1.35 * pu), p["width"] * 0.45, stage.color("paper"), 0.85 * (1 - pu) * cut_u)


def draw_refineries(stage, t):
    ev, cv = stage.ev, stage.canvas
    for site in ev["refineries"]:
        c = stage.point(site["at"])
        shock = smooth(ramp(t, site["hit"], site["hit"] + 0.85))
        r = site["radius"] * (0.42 + 0.58 * shock)
        sl = cv.box_window(c, r * 1.35 + cv.px * 2)
        d = np.hypot(cv.X[sl] - c[0], cv.Y[sl] - c[1])
        if shock <= 0.05:
            cov = np.clip((site["radius"] * 0.5 - d) / cv.px + 0.5, 0, 1).astype(np.float32) * stage.land[sl]
            cv.over(cov, stage.color("trade"), 0.22, sl)
            cv.ring(c, site["radius"] * 0.5, 1.7, stage.color("gold"), 0.85)
        else:
            cov = np.clip((r - d) / cv.px + 0.5, 0, 1).astype(np.float32)
            cv.over(cov, stage.color("warn"), 0.22 * shock, sl)
            cv.hatch(cov, stage.color("warn"), 0.6 * shock, 4.4, 1.3, 45.0, sl=sl)
            cv.ring(c, r, 2.2, stage.color("warn"), 0.94 * shock)
            pu = ((t - site["hit"]) % 1.15) / 1.15
            cv.ring(c, r * (0.4 + 1.05 * pu), 1.6, stage.color("paper"), 0.88 * (1 - pu) * shock)

        g = stage.ground(*c) + 0.3
        tk = ev["tank_size"]
        for ox, oy in ((-tk * 1.5, 0.0), (tk * 1.5, 0.0)):
            stage.solids.frustum((c[0] + ox, c[1] + oy, g), tk, tk * 0.95, tk * 1.35, (*stage.color("paper"), 0.98), outline=tk * 0.14)
        fx, fy = c[0], c[1] + tk * 1.5
        stage.solids.frustum((fx, fy, g), tk * 0.42, tk * 0.22, tk * 2.8, (*stage.color("char"), 0.98), outline=tk * 0.1)
        if shock < 0.55:
            fl = tk * (0.55 + 0.12 * math.sin(t * 9.0 + site["hit"])) * (1.0 - shock * 0.9)
            stage.solids.sphere(np.array([fx, fy, g + tk * 2.8 + fl]), fl, (*stage.color("fire"), 0.96), outline=tk * 0.08)
        else:
            ev_fx.rising_smoke(stage, (fx, fy), (t - site["hit"]) % 2.4, 2, tk * 0.95, tk * 3.8, color="ash", life=2.2)

        ev_fx.site_icon(stage, c, stage.color("warn") if shock > 0.35 else stage.color("gold"), ev["icon"])
        if shock > 0.5:
            ev_fx.cross(stage, c, ev["icon"] * 0.82, stage.color("warn"), 1.5, shock)

        bx, by = c[0] + ev["spike_offset"][0], c[1] + ev["spike_offset"][1]
        bz = stage.ground(bx, by) + 0.35
        bw = ev["spike_size"]
        h = lerp(site["spike_height"] * 0.22, site["spike_height"], shock)
        col = stage.color("warn") if shock > 0.35 else stage.color("gold")
        poly = [(bw, bw), (-bw, bw), (-bw, -bw), (bw, -bw)]
        stage.solids.prism((bx, by, bz), poly, h, 0.12, (*col, 0.98), outline=bw * 0.16)
        if shock > 0.35:
            bob = 1.8 * math.sin(t * 5.5 + site["hit"])
            stage.solids.sphere(np.array([bx, by, bz + h + bw * 1.4 + bob]), bw * 1.1 * shock, (*stage.color("warn"), 0.98), outline=bw * 0.16)


def look(stage, t):
    ev = stage.ev
    k = smooth(ramp(t, *ev["crisis_look"]))
    stage.wm.sun.data.energy = lerp(ev["sun_day"], ev["sun_crisis"], k)
    stage.wm.sun.data.color = tuple(lerp(a, b, k) for a, b in zip(stage.color("sun_day"), stage.color("sun_crisis")))
    bg = stage.wm.scene.world.node_tree.nodes["Background"]
    bg.inputs["Strength"].default_value = lerp(ev["world_day"], ev["world_crisis"], k)
