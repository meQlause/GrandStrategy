import math

import numpy as np

import ev_fx
import ev_util
from ev_util import lerp, ramp, smooth


def setup(stage):
    ev, cv = stage.ev, stage.canvas
    stage.lights.harbours = []
    nodes = [dict(n, xy=stage.point(n["at"])) for n in ev["grid_nodes"]]
    stage.grid_nodes = nodes
    stage.node_map = {n["name"]: n for n in nodes}

    best = np.full(cv.X.shape, np.inf, np.float32)
    node_trip = np.zeros(cv.X.shape, np.float32)
    node_idx = np.zeros(cv.X.shape, np.int32)
    for idx, n in enumerate(nodes):
        x, y = n["xy"]
        d = np.hypot(cv.X - x, cv.Y - y)
        closer = d < best
        best[closer] = d[closer]
        node_trip[closer] = n["trip"]
        node_idx[closer] = idx
    stage.node_trip = node_trip
    stage.node_idx = node_idx


def node_state(t, trip, flicker_dur, idx):
    if t < trip - flicker_dur:
        return 1.0, False
    if t < trip:
        u = ramp(t, trip - flicker_dur, trip)
        wave = math.sin(t * 34.0 + idx * 2.3) * math.cos(t * 21.0 - idx * 1.7)
        lvl = (1.0 - 0.55 * u) * (0.55 + 0.45 * wave)
        return max(0.08, min(1.0, lvl)), True
    fade = 1.0 - smooth(ramp(t, trip, trip + 0.75))
    flick = 0.5 + 0.5 * math.sin(t * 28.0 + idx * 1.9)
    return fade * (0.25 + 0.75 * flick), False


def city_power_grid(stage, t):
    ev, cv = stage.ev, stage.canvas
    trip = stage.node_trip
    fd = ev["flicker_dur"]
    dist_jit = stage.lights.district * 0.45
    before = t < (trip - fd)
    flick_win = (t >= (trip - fd)) & (t < trip + dist_jit)
    u = np.clip((t - (trip - fd)) / (fd + 0.45), 0, 1)
    osc = 0.5 + 0.5 * np.sin(t * 32.0 + stage.lights.district * 19.0 + stage.node_idx * 2.1)
    flick_val = np.clip((1.0 - 0.65 * u) * (0.35 + 0.85 * osc), 0.0, 1.0)
    after = 1.0 - np.clip((t - (trip + dist_jit)) / 0.55, 0, 1)
    power = np.where(before, 1.0, np.where(flick_win, flick_val, after)).astype(np.float32)
    return power


def draw(stage, t):
    ev = stage.ev
    ev_fx.veil(stage, ev["veil"])
    power = city_power_grid(stage, t)
    stage.lights.paint(stage, power)
    draw_power_grid(stage, t)
    draw_aurora_2d(stage, t)
    draw_aurora_3d(stage, t)


def draw_power_grid(stage, t):
    ev, cv = stage.ev, stage.canvas
    fd = ev["flicker_dur"]
    for e_idx, edge in enumerate(ev["grid_edges"]):
        a = stage.node_map[edge["from"]]
        b = stage.node_map[edge["to"]]
        pts = ev_util.bulge(a["xy"], b["xy"], edge.get("bend", 0.0))
        t_a, t_b = a["trip"], b["trip"]
        s_a, f_a = node_state(t, t_a, fd, e_idx)
        s_b, f_b = node_state(t, t_b, fd, e_idx + 3)

        if t < t_a:
            lvl = min(s_a, 1.0) if not f_a else s_a
            col = stage.color("paper") if f_a and math.sin(t * 38.0 + e_idx) > 0.2 else stage.color("lamp")
            cv.inked(pts, ev["grid_width"], col, stage.color("ink"), 0.92 * max(0.35, lvl), outline=0.6)
            ev_fx.flow_dots(stage, pts, stage.color("lamp_core"), t, 28.0, 22.0, ev["grid_width"] * 0.62, 0.95 * lvl)
        elif t < t_b:
            cut_u = smooth(ramp(t, t_a, t_b))
            total = ev_util.path_length(pts)
            cut_s = total * cut_u
            dead = ev_util.sub_path(pts, 0.0, max(1.0, cut_s))
            live = ev_util.sub_path(pts, min(cut_s, total - 1.0), total)
            cv.line(dead, ev["grid_width"] * 0.85, stage.color("warn"), 0.85, dash=(4.5, 4.5))
            if total - cut_s > 2.0:
                flick = 0.55 + 0.45 * math.sin(t * 36.0 + e_idx * 2.0)
                cv.inked(live, ev["grid_width"], stage.color("lamp"), stage.color("ink"), 0.9 * flick, outline=0.6)
            pulse_pt = ev_util.along(pts, cut_s)
            cv.disc(pulse_pt, ev["grid_width"] * 2.3, stage.color("warn"), 0.95)
            cv.disc(pulse_pt, ev["grid_width"] * 1.15, stage.color("paper"), 0.98)
        else:
            fade = 1.0 - 0.55 * smooth(ramp(t, t_b, t_b + 1.2))
            cv.line(pts, ev["grid_width"] * 0.78, stage.color("warn"), 0.52 * fade, dash=(4.0, 5.0))

    for idx, n in enumerate(stage.grid_nodes):
        c = n["xy"]
        lvl, flick = node_state(t, n["trip"], fd, idx)
        r = ev["icon"]
        if t < n["trip"] - fd:
            ev_fx.site_icon(stage, c, stage.color("lamp"), r * 0.85)
        elif t < n["trip"]:
            col = stage.color("aurora_cyan") if math.sin(t * 42.0 + idx) > 0 else stage.color("warn")
            ev_fx.site_icon(stage, c, col, r * 1.05)
            pu = ((t - (n["trip"] - fd)) % 0.4) / 0.4
            cv.ring(c, r * (1.2 + 2.6 * pu), 1.8, stage.color("aurora_cyan"), 0.9 * (1 - pu))
        else:
            ev_fx.site_icon(stage, c, stage.color("warn"), r * 0.9)
            ev_fx.cross(stage, c, r * 0.78, stage.color("paper"), 1.3, 0.95)
            age = t - n["trip"]
            if age < 1.4:
                su = age / 1.4
                cv.ring(c, r * (1.0 + 3.2 * su), 1.8, stage.color("warn"), 0.9 * (1 - su))


def aurora_center_x(stage, t):
    ev = stage.ev
    u = smooth(ramp(t, *ev["sweep_time"]))
    return lerp(stage.canvas.x0 - 80.0, stage.canvas.x0 + stage.canvas.w * stage.canvas.px + 80.0, u)


def draw_aurora_2d(stage, t):
    ev, cv = stage.ev, stage.canvas
    cx = aurora_center_x(stage, t)
    env = math.sin(math.pi * ramp(t, ev["sweep_time"][0] - 0.3, ev["sweep_time"][1] + 0.3))
    if env <= 0.02:
        return
    w = ev["aurora_width"]
    sl = cv.window(cx - w * 2.2, cx + w * 2.2, cv.y0, cv.y0 + cv.h * cv.px)
    if sl[0].start >= sl[0].stop or sl[1].start >= sl[1].stop:
        return
    x, y = cv.X[sl], cv.Y[sl]
    wave = np.sin(y * 0.028 + t * 2.4) * 28.0 + np.cos(y * 0.055 - t * 1.8) * 14.0
    dx = x - (cx + wave + (y - cv.y0) * 0.22)
    band_a = np.exp(-((dx) / (w * 0.42)) ** 2).astype(np.float32)
    band_b = np.exp(-((dx + w * 0.55) / (w * 0.36)) ** 2).astype(np.float32)
    band_c = np.exp(-((dx - w * 0.52) / (w * 0.28)) ** 2).astype(np.float32)
    cv.over(band_a, stage.color("aurora_green"), 0.52 * env, sl)
    cv.over(band_b, stage.color("aurora_violet"), 0.42 * env, sl)
    cv.over(band_c, stage.color("aurora_cyan"), 0.48 * env, sl)
    core = np.exp(-((dx) / (w * 0.12)) ** 2).astype(np.float32)
    cv.over(core, stage.color("paper"), 0.45 * env, sl)


def draw_aurora_3d(stage, t):
    ev, cv = stage.ev, stage.canvas
    cx = aurora_center_x(stage, t)
    env = math.sin(math.pi * ramp(t, ev["sweep_time"][0] - 0.3, ev["sweep_time"][1] + 0.3))
    if env <= 0.03:
        return
    y0, y1 = cv.y0 + 15.0, cv.y0 + cv.h * cv.px - 15.0
    ys = np.linspace(y0, y1, 34)
    ribbons = ((0.0, "aurora_green", 24.0, 5.2), (-32.0, "aurora_violet", 32.0, 4.4), (28.0, "aurora_cyan", 19.0, 3.8))
    for off, col_name, alt, rad in ribbons:
        pts = []
        cols = []
        col = stage.color(col_name)
        for i, y in enumerate(ys):
            f = math.sin(math.pi * i / (len(ys) - 1))
            wave = math.sin(y * 0.028 + t * 2.4 + off * 0.05) * 28.0 + math.cos(y * 0.055 - t * 1.8) * 14.0
            x = cx + off + wave + (y - cv.y0) * 0.22
            z = max(0.0, stage.ground(np.clip(x, stage.hf.x[0], stage.hf.x[-1]), y)) + alt + 4.0 * math.sin(i * 0.4 + t * 3.0)
            pts.append((x, y, z))
            cols.append((*col, 0.72 * env * f))
        stage.solids.tube(np.array(pts, float), np.full(len(pts), rad), np.array(cols, float))
