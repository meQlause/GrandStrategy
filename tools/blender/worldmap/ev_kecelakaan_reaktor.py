import math

import numpy as np

import ev_fx
import ev_util
from ev_util import lerp, ramp, smooth


def setup(stage):
    ev = stage.ev
    stage.evac_routes = []
    for r in ev["evac_routes"]:
        pts = [stage.point(p) for p in r["path"]]
        stage.evac_routes.append((r, pts, ev_util.path_length(pts)))


def draw(stage, t):
    ev = stage.ev
    ev_fx.veil(stage, ev["veil"])
    draw_radiation_zones(stage, t)
    draw_evacuation(stage, t)
    draw_reactor_plant(stage, t)


def draw_radiation_zones(stage, t):
    ev, cv = stage.ev, stage.canvas
    c = stage.point(ev["plant"])
    age = t - ev["accident"]
    if age <= 0.0:
        cv.ring(c, ev["inner_radius"] * 0.45, 1.2, stage.color("trade"), 0.85)
        return

    flash = (1.0 - smooth(ramp(age, 0.0, ev["flash_time"]))) ** 1.4
    if flash > 0.01:
        ev_fx.veil(stage, 0.35 * flash, "paper")

    in_k = smooth(ramp(age, 0.0, 1.35))
    out_k = smooth(ramp(age, 0.45, 3.2))
    plume_k = smooth(ramp(age, 0.65, 3.8))

    if plume_k > 0.02:
        length = ev["plume_length"] * plume_k
        d = np.array(ev["wind"], float)
        d /= np.hypot(*d)
        px, py = cv.X - c[0], cv.Y - c[1]
        s, n = px * d[0] + py * d[1], px * d[1] - py * d[0]
        half = ev["plume_width"] * (0.14 + 0.86 * np.clip(s / ev["plume_length"], 0, 1) ** 0.62)
        inside = ((s > 0) & (s < length) & (np.abs(n) < half)).astype(np.float32)
        soft = cv.blur(inside, 1.6)
        dens = np.clip(1.0 - s / ev["plume_length"] * 0.55, 0.28, 1.0)
        cv.flat(soft, stage.color("fallout"), 0.34 * plume_k)
        cv.hatch(soft * dens, stage.color("fallout"), 0.78 * plume_k, 3.8, 1.5, 35.0)
        edge = np.clip(soft * (1 - soft) * 4.0, 0, 1)
        cv.flat(edge, stage.color("ink"), 0.52 * plume_k)

    r_out = ev["outer_radius"] * out_k
    if r_out > 1.0:
        sl = cv.box_window(c, r_out * 1.15 + cv.px * 2)
        dist = np.hypot(cv.X[sl] - c[0], cv.Y[sl] - c[1])
        cov = np.clip((r_out - dist) / cv.px + 0.5, 0, 1).astype(np.float32)
        cv.over(cov, stage.color("fallout"), 0.16 * out_k, sl)
        cv.ring(c, r_out, 1.4, stage.color("warn"), 0.9 * out_k)
        cv.ring(c, r_out * 0.96, 0.7, stage.color("paper"), 0.85 * out_k)

    r_in = ev["inner_radius"] * in_k
    if r_in > 0.8:
        sl = cv.box_window(c, r_in * 1.15 + cv.px * 2)
        dist = np.hypot(cv.X[sl] - c[0], cv.Y[sl] - c[1])
        cov = np.clip((r_in - dist) / cv.px + 0.5, 0, 1).astype(np.float32)
        cv.over(cov, stage.color("warn"), 0.28 * in_k, sl)
        cv.hatch(cov, stage.color("warn"), 0.65 * in_k, 3.0, 1.0, 45.0, sl=sl)
        cv.ring(c, r_in, 1.7, stage.color("warn"), 0.96 * in_k)

    for w_idx in range(2):
        pu = ((age + w_idx * 0.7) % 1.4) / 1.4
        cv.ring(c, ev["outer_radius"] * (0.2 + 0.9 * pu), 1.1, stage.color("paper") if w_idx == 0 else stage.color("warn"), 0.86 * (1 - pu))


def draw_evacuation(stage, t):
    ev, cv = stage.ev, stage.canvas
    c = stage.point(ev["plant"])
    age = t - ev["accident"]
    r_out = ev["outer_radius"] * smooth(ramp(age, 0.45, 3.2)) if age > 0 else 0.0

    for town in ev["towns"]:
        tc = stage.point(town["at"])
        reached = age > 0 and math.hypot(tc[0] - c[0], tc[1] - c[1]) <= r_out
        col = stage.color("warn") if reached else stage.color("gold")
        ev_fx.site_icon(stage, tc, col, ev["icon"] * 0.85)
        if reached:
            pu = ((age) % 1.1) / 1.1
            cv.ring(tc, ev["icon"] * (1.2 + 1.8 * pu), 0.9, stage.color("warn"), 0.8 * (1 - pu))

    for r, pts, total in stage.evac_routes:
        prog = smooth(ramp(t, r["start"], r["end"]))
        if prog <= 0.03:
            continue
        cv.arrow(pts, prog, r["width"], stage.color("warn"), stage.color("ink"), 0.92, head=r["width"] * 3.0)
        upto = total * prog
        if upto > 3.0:
            sub = ev_util.sub_path(pts, 0.0, upto)
            ev_fx.flow_dots(stage, sub, stage.color("paper"), t - r["start"], r["speed"], r["spacing"], r["width"] * 0.45, 0.95)


def draw_reactor_plant(stage, t):
    ev = stage.ev
    c = stage.point(ev["plant"])
    g = stage.ground(*c) + 0.25
    age = t - ev["accident"]
    sz = ev["plant_size"]
    s = stage.solids

    hall_p = [(sz * 1.4, sz * 0.8), (-sz * 1.4, sz * 0.8), (-sz * 1.4, -sz * 0.8), (sz * 1.4, -sz * 0.8)]
    s.prism((c[0] - sz * 1.9, c[1], g), hall_p, sz * 1.2, 0.15, (*stage.color("wall_cool"), 0.98), outline=sz * 0.12)

    for ox, oy in ((sz * 2.1, -sz * 1.1), (sz * 2.3, sz * 1.2)):
        tx, ty = c[0] + ox, c[1] + oy
        tz = stage.ground(tx, ty) + 0.25
        s.frustum((tx, ty, tz), sz * 0.9, sz * 0.58, sz * 2.6, (*stage.color("paper"), 0.98), outline=sz * 0.12)
        s.frustum((tx, ty, tz + sz * 2.6), sz * 0.62, sz * 0.62, sz * 0.22, (*stage.color("char"), 0.98), outline=sz * 0.08)
        if age < 0.3:
            ev_fx.rising_smoke(stage, (tx, ty), (t + ox) % 1.8, 2, sz * 0.55, sz * 4.5, color="smoke", life=1.8)

    base_h = sz * 1.1
    s.frustum((c[0], c[1], g), sz * 1.25, sz * 1.18, base_h, (*stage.color("paper"), 0.98), outline=sz * 0.14)
    if age <= 0.0:
        s.sphere(np.array([c[0], c[1], g + base_h]), (sz * 1.15, sz * 1.15, sz * 0.95), (*stage.color("paper"), 0.98), outline=sz * 0.14)
        ev_fx.site_icon(stage, c, stage.color("trade"), ev["icon"])
        return

    crack = smooth(ramp(age, 0.0, 0.45))
    s.sphere(np.array([c[0], c[1], g + base_h]), (sz * 1.15, sz * 1.15, sz * 0.95), (*stage.color("ash"), 0.96), outline=sz * 0.14)
    breach_r = sz * (0.45 + 0.25 * math.sin(t * 9.0)) * crack
    s.sphere(np.array([c[0] + sz * 0.25, c[1] - sz * 0.2, g + base_h + sz * 0.65]), breach_r, (*stage.color("fire"), 0.98), outline=sz * 0.1)
    s.sphere(np.array([c[0] - sz * 0.2, c[1] + sz * 0.15, g + base_h + sz * 0.72]), sz * 0.55 * crack, (*stage.color("char"), 0.98), outline=sz * 0.1)

    ev_fx.sky_burst(stage, (c[0], c[1], g + base_h + sz * 1.2), age, sz * 2.2, life=0.85)
    wind = ev["wind"]
    rise = smooth(ramp(age, 0.0, 2.2))
    h_max = ev["plume_height"] * rise
    steps = ev["plume_puffs"]
    for i in range(steps):
        cyc = ((i + 0.5) / steps + age * 0.26) % 1.0
        pz = g + base_h + sz * 0.8 + h_max * cyc
        drift = ev["plume_drift"] * (cyc ** 1.35) * rise
        px = c[0] + wind[0] * drift + math.sin(i * 2.1 + age * 2.2) * (0.5 + 0.9 * cyc)
        py = c[1] + wind[1] * drift + math.cos(i * 1.7 + age * 1.8) * (0.5 + 0.7 * cyc)
        rad = sz * (0.65 + 1.35 * cyc) * (0.45 + 0.55 * rise)
        col = stage.color("fire") if cyc < 0.14 else stage.color("smoke") if cyc < 0.65 else stage.color("ash")
        s.sphere(np.array([px, py, pz]), (rad, rad, rad * 0.78), (*col, 0.95 * (1.0 - 0.35 * cyc)), outline=rad * 0.1)

    ev_fx.site_icon(stage, c, stage.color("warn"), ev["icon"])
    ev_fx.cross(stage, c, ev["icon"] * 0.85, stage.color("warn"), 1.2, crack)


def look(stage, t):
    ev = stage.ev
    k = smooth(ramp(t, ev["accident"], ev["accident"] + 2.2))
    stage.wm.sun.data.energy = lerp(ev["sun_day"], ev["sun_haze"], k)
    stage.wm.sun.data.color = tuple(lerp(a, b, k) for a, b in zip(stage.color("sun_day"), stage.color("sun_haze")))
    bg = stage.wm.scene.world.node_tree.nodes["Background"]
    bg.inputs["Strength"].default_value = lerp(ev["world_day"], ev["world_haze"], k)
