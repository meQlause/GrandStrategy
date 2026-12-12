import math

import numpy as np

import ev_fx
import ev_util
from ev_util import lerp, ramp, smooth


def setup(stage):
    pass


def trajectory(stage, u):
    ev = stage.ev
    a = stage.point(ev["pad"])
    b = stage.point(ev["downrange"])
    horiz = u ** 1.85
    x = lerp(a[0], b[0], horiz)
    y = lerp(a[1], b[1], horiz)
    z = stage.ground(*a) + ev["apogee"] * (u ** 1.15)
    return np.array([x, y, z], float)


def draw(stage, t):
    ev = stage.ev
    ev_fx.veil(stage, ev["veil"])
    draw_pad_and_tracking(stage, t)
    draw_exhaust_plume(stage, t)
    draw_rocket_flight(stage, t)


def draw_pad_and_tracking(stage, t):
    ev, cv = stage.ev, stage.canvas
    pad = stage.point(ev["pad"])
    g = stage.ground(*pad) + 0.25
    sz = ev["pad_size"]
    s = stage.solids

    apron = [(sz * 1.8, sz * 1.8), (-sz * 1.8, sz * 1.8), (-sz * 1.8, -sz * 1.8), (sz * 1.8, -sz * 1.8)]
    s.prism((pad[0], pad[1], g), apron, sz * 0.45, 0.2, (*stage.color("ash"), 0.98), outline=sz * 0.14)
    gantry = [(sz * 0.45, sz * 0.45), (-sz * 0.45, sz * 0.45), (-sz * 0.45, -sz * 0.45), (sz * 0.45, -sz * 0.45)]
    s.prism((pad[0] - sz * 0.9, pad[1] + sz * 0.7, g + sz * 0.45), gantry, sz * 3.6, 0.2, (*stage.color("side_a"), 0.98), outline=sz * 0.12)
    ev_fx.site_icon(stage, pad, stage.color("gold") if t < ev["liftoff"] else stage.color("fire"), ev["icon"])

    u = ramp(t, ev["liftoff"], ev["duration"])
    for st in ev["tracking"]:
        sc = stage.point(st["at"])
        active = smooth(ramp(t, st["on"], st["on"] + 0.5))
        ev_fx.site_icon(stage, sc, stage.color("gold") if active > 0.3 else stage.color("trade"), ev["icon"] * 0.8)
        if active > 0.05:
            pu = ((t - st["on"]) % 1.1) / 1.1
            cv.ring(sc, st["radius"] * (0.25 + 0.85 * pu), 1.4, stage.color("trade"), 0.82 * (1 - pu) * active)
            if u > 0.05:
                cv.line([sc, tuple(trajectory(stage, u)[:2])], 1.1, stage.color("trade"), 0.45 * active, dash=(3.5, 3.0))


def draw_exhaust_plume(stage, t):
    ev, cv = stage.ev, stage.canvas
    pad = stage.point(ev["pad"])
    age = t - ev["ignite"]
    if age <= 0.0:
        return
    env = math.sin(math.pi * ramp(t, ev["ignite"], ev["smoke_end"]))
    if env <= 0.01:
        return

    g = stage.ground(*pad) + 0.5
    r = ev["smoke_radius"] * smooth(ramp(age, 0.0, 1.35)) * (0.55 + 0.45 * env)
    cv.disc(pad, r * 1.05, stage.color("ink"), 0.45 * env)
    cv.disc(pad, r, stage.color("smoke"), 0.85 * env)
    if age < 1.4:
        flame_r = r * 0.45 * (1.0 - age / 1.4)
        cv.disc(pad, flame_r, stage.color("fire"), 0.95)
        cv.disc(pad, flame_r * 0.55, stage.color("paper"), 0.98)

    s = stage.solids
    for i in range(10):
        ang = i * 0.628 + age * 0.3
        dist = r * (0.25 + 0.55 * ((i % 3) / 2.0)) * smooth(ramp(age, 0.0, 1.6))
        px = pad[0] + math.cos(ang) * dist + ev["wind"][0] * age * 2.2
        py = pad[1] + math.sin(ang) * dist + ev["wind"][1] * age * 2.2
        pz = g + (0.6 + 1.8 * (i % 4)) * (0.3 + 0.7 * env)
        pr = ev["pad_size"] * (1.1 + 0.55 * (i % 3)) * (0.4 + 0.6 * env)
        col = stage.color("smoke") if i % 2 == 0 else stage.color("paper")
        s.sphere(np.array([px, py, pz]), (pr, pr, pr * 0.72), (*col, 0.92 * env), outline=pr * 0.1)


def draw_rocket_vehicle(stage, pos, fwd, size):
    s = stage.solids
    tail = pos - fwd * size * 1.4
    mid = pos + fwd * size * 0.8
    nose = pos + fwd * size * 2.1
    flame_tip = tail - fwd * size * 2.4
    pts = np.array([tail, mid, nose])
    radii = np.array([size * 0.46, size * 0.42, size * 0.06])
    cols = np.array([(*stage.color("paper"), 1.0), (*stage.color("paper"), 1.0), (*stage.color("side_a"), 1.0)])
    s.tube(pts, radii, cols, sides=8, outline=size * 0.1)
    f_pts = np.array([flame_tip, tail])
    f_radii = np.array([size * 0.06, size * 0.52])
    f_cols = np.array([(*stage.color("fire"), 0.85), (*stage.color("paper"), 1.0)])
    s.tube(f_pts, f_radii, f_cols, sides=8)


def draw_rocket_flight(stage, t):
    ev, cv = stage.ev, stage.canvas
    pad = stage.point(ev["pad"])
    g = stage.ground(*pad) + 0.7
    sz = ev["rocket_size"]
    if t < ev["liftoff"]:
        pos = np.array([pad[0], pad[1], g + sz * 1.5])
        draw_rocket_vehicle(stage, pos, np.array([0.0, 0.0, 1.0]), sz)
        return

    u = ramp(t, ev["liftoff"], ev["duration"])
    count = max(3, int(52 * u))
    pts = np.array([trajectory(stage, u * i / (count - 1)) for i in range(count)])

    cv.line(pts[:, :2], ev["trail_width"] * 0.9, stage.color("trade"), 0.72, dash=(4.5, 3.5))
    cv.disc(tuple(pts[-1, :2]), ev["trail_width"] * 1.2, stage.color("gold"), 0.85)

    n = len(pts)
    cols = []
    radii = []
    for i in range(n):
        f = i / max(1, n - 1)
        col = lerp(np.array(stage.color("smoke")), np.array(stage.color("fire")), f ** 1.4)
        alpha = min(1.0, 0.3 + 0.7 * (f ** 0.7))
        cols.append((*col, alpha))
        radii.append(ev["trail_width"] * (0.85 - 0.35 * f))
    stage.solids.tube(pts, np.array(radii), np.array(cols), sides=8, outline=ev["trail_width"] * 0.12)

    pos = pts[-1]
    prev = trajectory(stage, max(0.0, u - 0.02))
    fwd = pos - prev
    fwd /= max(np.linalg.norm(fwd), 1e-6)
    draw_rocket_vehicle(stage, pos, fwd, sz)

    sep_age = t - ev["stage_sep"]
    if 0.0 <= sep_age < 0.9:
        sep_pos = trajectory(stage, ramp(ev["stage_sep"], ev["liftoff"], ev["duration"]))
        ev_fx.sky_burst(stage, tuple(sep_pos), sep_age, sz * 2.4, life=0.85)


def look(stage, t):
    ev = stage.ev
    k = smooth(ramp(t, ev["liftoff"], ev["duration"]))
    stage.wm.sun.data.energy = lerp(ev["sun_day"], ev["sun_high"], k)
    stage.wm.sun.data.color = tuple(lerp(a, b, k) for a, b in zip(stage.color("sun_day"), stage.color("sun_high")))
    bg = stage.wm.scene.world.node_tree.nodes["Background"]
    bg.inputs["Strength"].default_value = lerp(ev["world_day"], ev["world_high"], k)
