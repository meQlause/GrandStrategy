import math

import numpy as np

import ev_fx
import ev_ruin
import ev_util
from ev_util import lerp, ramp, smooth


def setup(stage):
    ev_ruin.prepare(stage)
    stage.flows = []
    for f in stage.ev["flows"]:
        pts = [stage.point(p) for p in f["path"]]
        stage.flows.append((f, pts, ev_util.path_length(pts)))


def draw(stage, t):
    ev = stage.ev
    ev_fx.veil(stage, ev["veil"])
    ash_fallout(stage, t)
    hazard_zone(stage, t)
    lava_lahar_flows(stage, t)
    eruption_column(stage, t)


def hazard_zone(stage, t):
    ev, cv = stage.ev, stage.canvas
    c = stage.point(ev["summit"])
    pre = smooth(ramp(t, 0.0, ev["erupt"]))
    grow = smooth(ramp(t, ev["erupt"], ev["erupt"] + 1.4))
    r = ev["hazard_radius"] * (0.35 * pre + 0.65 * grow)
    if r <= 0.5:
        return
    d = np.hypot(cv.X - c[0], cv.Y - c[1])
    zone = np.clip((r - d) / cv.px + 0.5, 0, 1).astype(np.float32)
    cv.flat(zone, stage.color("warn"), 0.16 + 0.08 * grow)
    cv.hatch(zone, stage.color("warn"), 0.48 * grow, 3.6, 1.2, 45.0)
    cv.ring(c, r, 1.1, stage.color("warn"), 0.9)
    pulse_u = (t % 1.3) / 1.3
    cv.ring(c, r * (0.45 + 0.65 * pulse_u), 0.75, stage.color("fire"), 0.7 * (1 - pulse_u))


def ash_fallout(stage, t):
    ev, cv = stage.ev, stage.canvas
    c = stage.point(ev["summit"])
    k = smooth(ramp(t, ev["ash_start"], ev["ash_end"]))
    if k <= 0.01:
        return
    length = ev["ash_length"] * k
    wind = np.array(ev["wind"], float)
    wind /= np.hypot(*wind)
    px, py = cv.X - c[0], cv.Y - c[1]
    s, n = px * wind[0] + py * wind[1], px * wind[1] - py * wind[0]
    half = ev["ash_width"] * (0.18 + 0.82 * np.clip(s / ev["ash_length"], 0, 1) ** 0.58)
    inside = ((s > -4.0) & (s < length) & (np.abs(n) < half)).astype(np.float32)
    soft = cv.blur(inside, 2.8)
    dens = np.clip(1.0 - s / ev["ash_length"] * 0.55, 0.25, 1.0) * (0.72 + 0.28 * stage.noise)
    cv.flat(soft * dens, stage.color("ash"), 0.72 * k)
    cv.hatch(soft * dens, stage.color("ink"), 0.42 * k, 2.6, 0.75, 25.0)
    edge = np.clip(soft * (1 - soft) * 4.0, 0, 1)
    cv.flat(edge, stage.color("ink"), 0.55 * k)


def lava_lahar_flows(stage, t):
    ev = stage.ev
    for f, pts, total in stage.flows:
        u = smooth(ramp(t, f["start"], f["end"]))
        if u <= 0.01:
            continue
        upto = total * u
        cv = stage.canvas
        cv.inked(pts, f["width"] * 1.45, stage.color("char"), stage.color("ink"), 0.9, outline=0.45, upto=upto)
        cv.line(pts, f["width"] * 0.92, stage.color("warn"), 0.92, upto=upto)
        head_s0 = max(0.0, upto - f["hot_len"])
        hot_pts = ev_util.sub_path(pts, head_s0, upto)
        cv.line(hot_pts, f["width"] * 0.55, stage.color("fire"), 0.98)
        samples = max(3, int(20 * u))
        arc3 = np.array([(*ev_util.along(pts, upto * i / (samples - 1)), stage.ground(*ev_util.along(pts, upto * i / (samples - 1))) + 0.35) for i in range(samples)])
        cols = np.array([(*(lerp(np.array(stage.color("char")), np.array(stage.color("fire")), (i / (samples - 1)) ** 1.6)), 0.95) for i in range(samples)])
        stage.solids.tube(arc3, np.full(samples, f["width"] * 0.42), cols, outline=f["width"] * 0.14)
        tip = ev_util.along(pts, upto)
        stage.solids.sphere(np.array([tip[0], tip[1], stage.ground(*tip) + 0.5]), f["width"] * 0.62, (*stage.color("fire"), 1.0), outline=0.25)
        ev_fx.rising_smoke(stage, tip, max(0.0, t - f["start"] - 0.5), 2, f["width"] * 0.7, 5.5, life=2.0)


def eruption_column(stage, t):
    ev, cv = stage.ev, stage.canvas
    c = stage.point(ev["summit"])
    g = stage.ground(*c)
    erupt = ev["erupt"]
    if t < erupt + 0.5:
        glow = 0.5 + 0.5 * math.sin(t * 9.0)
        stage.solids.sphere(np.array([c[0], c[1], g + 0.6]), 2.0 + 0.6 * glow, (*stage.color("fire"), 0.95), outline=0.35)
    age = t - erupt
    if age < 0:
        return
    shock_u = ramp(age, 0.0, 1.4)
    if 0 < shock_u < 1:
        r = ev["shock_radius"] * math.sqrt(shock_u)
        fade = (1 - shock_u) ** 0.7
        cv.ring(c, r, 2.0, stage.color("ink"), 0.85 * fade)
        cv.ring(c, r, 1.0, stage.color("paper"), 0.95 * fade)
    ev_fx.sky_burst(stage, (c[0], c[1], g + 2.5), age, 6.5, life=0.8)
    rise = smooth(ramp(age, 0.0, ev["rise_time"]))
    h_max = ev["column_height"] * rise
    wind = ev["wind"]
    s = stage.solids
    steps = ev["column_puffs"]
    for i in range(steps):
        frac = (i + 0.5) / steps
        cycle = (frac + age * 0.18) % 1.0
        z = g + 1.0 + h_max * cycle
        drift = ev["plume_drift"] * (cycle ** 1.4) * rise
        wobble_x = math.sin(i * 2.3 + age * 1.6) * (0.8 + 1.4 * cycle)
        wobble_y = math.cos(i * 1.9 + age * 1.3) * (0.8 + 1.1 * cycle)
        pos = np.array([c[0] + wind[0] * drift + wobble_x, c[1] + wind[1] * drift + wobble_y, z])
        rad = ev["stem_radius"] * (0.55 + 1.45 * (cycle ** 1.25)) * (0.4 + 0.6 * rise)
        col = stage.color("fire") if cycle < 0.16 else stage.color("char") if cycle < 0.45 else stage.color("ash") if cycle < 0.78 else stage.color("smoke")
        s.sphere(pos, (rad, rad, rad * 0.75), (*col, 0.96), outline=rad * 0.1)
    cap_z = g + h_max + 1.5
    cap_x = c[0] + wind[0] * ev["plume_drift"] * rise
    cap_y = c[1] + wind[1] * ev["plume_drift"] * rise
    cap_r = ev["cap_radius"] * (0.35 + 0.65 * rise)
    for k in range(5):
        ang = k * 1.2566 + age * 0.2
        off = cap_r * 0.55
        p = np.array([cap_x + math.cos(ang) * off, cap_y + math.sin(ang) * off, cap_z + (k % 2) * 1.4])
        s.sphere(p, (cap_r * 0.72, cap_r * 0.72, cap_r * 0.42), (*stage.color("ash" if k % 2 else "smoke"), 0.94), outline=cap_r * 0.08)
    s.sphere(np.array([cap_x, cap_y, cap_z + 2.2]), (cap_r * 0.85, cap_r * 0.85, cap_r * 0.46), (*stage.color("smoke"), 0.96), outline=cap_r * 0.08)


def look(stage, t):
    ev = stage.ev
    dim = smooth(ramp(t, ev["erupt"], ev["erupt"] + 1.8)) * 0.45
    stage.wm.sun.data.energy = lerp(ev["sun_day"], ev["sun_ash"], dim)
    bg = stage.wm.scene.world.node_tree.nodes["Background"]
    bg.inputs["Strength"].default_value = lerp(ev["world_day"], ev["world_ash"], dim)
