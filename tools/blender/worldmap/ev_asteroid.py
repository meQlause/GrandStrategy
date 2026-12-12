import math

import numpy as np

import ev_fx
import ev_ruin
from ev_util import lerp, ramp, smooth
from wm_field import fbm


def setup(stage):
    ev, cv = stage.ev, stage.canvas
    ev_ruin.prepare(stage)
    c = stage.point(ev["target"])
    stage.tgt_xy = c
    stage.tgt_d = np.hypot(cv.X - c[0], cv.Y - c[1]).astype(np.float32)
    stage.tgt_ang = np.arctan2(cv.Y - c[1], cv.X - c[0]).astype(np.float32)
    stage.dust_noise = fbm(cv.X.shape, ev["dust_cells"], ev["dust_seed"]).astype(np.float32)


def draw(stage, t):
    ev = stage.ev
    c = stage.tgt_xy
    ev_fx.veil(stage, ev["veil"])
    draw_dust_blanket(stage, c, t)
    draw_crater_and_ejecta(stage, c, t)
    draw_concentric_shocks(stage, c, t)
    draw_meteor_streak(stage, c, t)
    draw_impact_plume(stage, c, t)
    draw_flash(stage, c, t)


def draw_meteor_streak(stage, c, t):
    ev, cv = stage.ev, stage.canvas
    start_xy = stage.point(ev["entry_from"])
    if t < ev["impact"]:
        pu = (t % 0.55) / 0.55
        ev_fx.site_icon(stage, c, stage.color("warn"), ev["icon"])
        cv.ring(c, ev["crater_radius"] * (0.4 + 1.1 * pu), 1.8, stage.color("warn"), 0.85 * (1 - pu))

    raw_u = ramp(t, ev["entry_start"], ev["impact"])
    if raw_u <= 0.0:
        return
    u = raw_u ** 1.25
    fade = 1.0 - smooth(ramp(t, ev["impact"], ev["impact"] + 1.0))
    if fade <= 0.01:
        return

    z0 = ev["entry_alt"]
    z1 = stage.ground(*c)
    p0 = np.array([start_xy[0], start_xy[1], z0], float)
    p1 = np.array([c[0], c[1], z1], float)

    head_u = min(u, 1.0)
    tail_u = max(0.0, head_u - 0.52)
    samples = 28
    us = np.linspace(tail_u, head_u, samples)
    pts = np.array([p0 + (p1 - p0) * s for s in us], float)
    w0 = ev["meteor_radius"]
    rads = np.array([w0 * (0.18 + 0.82 * (i / (samples - 1)) ** 1.3) for i in range(samples)], float)
    cols = []
    for i in range(samples):
        f = i / (samples - 1)
        col = lerp(np.array(stage.color("warn")), np.array(stage.color("fire")), f) if f < 0.6 else lerp(np.array(stage.color("fire")), np.array(stage.color("paper")), (f - 0.6) / 0.4)
        cols.append((*col, fade * (0.25 + 0.75 * f)))
    stage.solids.tube(pts, rads, np.array(cols, float), outline=w0 * 0.14)
    cv.line([(p0[0], p0[1]), (pts[-1][0], pts[-1][1])], w0 * 0.55, stage.color("ink"), 0.35 * fade, dash=(6.0, 6.0))

    if raw_u < 1.0:
        head = pts[-1]
        stage.solids.sphere(head, w0 * 1.45, (*stage.color("fire"), 0.96), outline=w0 * 0.25)
        stage.solids.sphere(head, w0 * 0.95, (*stage.color("paper"), 1.0))
        for k in range(4):
            s_back = max(0.0, head_u - 0.06 * (k + 1))
            sp = p0 + (p1 - p0) * s_back + np.array([math.sin(k * 3.1 + t * 18.0) * w0 * 1.4, math.cos(k * 2.7 + t * 15.0) * w0 * 1.4, w0 * 0.8])
            stage.solids.sphere(sp, w0 * (0.48 - 0.08 * k), (*stage.color("fire"), 0.9), outline=w0 * 0.1)


def draw_crater_and_ejecta(stage, c, t):
    ev, cv = stage.ev, stage.canvas
    age = t - ev["impact"]
    if age < 0:
        return
    k = smooth(ramp(age, 0.05, 0.85))
    ejecta_r = ev["ejecta_radius"] * k
    sl = cv.box_window(c, ejecta_r + cv.px * 4)
    d = stage.tgt_d[sl]
    ang = stage.tgt_ang[sl]

    rays = 0.5 + 0.5 * np.cos(ang * 9.0 + stage.dust_noise[sl] * 3.5)
    ej_cov = np.clip((ejecta_r * (0.68 + 0.36 * rays) - d) / 14.0 + 0.5, 0, 1).astype(np.float32)
    cv.over(ej_cov, stage.color("scorch"), 0.65 * k, sl)
    cv.hatch(ej_cov, stage.color("ink"), 0.55 * k, 5.2, 1.5, 40.0, sl=sl)

    cr_r = ev["crater_radius"] * smooth(ramp(age, 0.0, 0.45))
    pit = np.clip((cr_r - d) / cv.px + 0.5, 0, 1).astype(np.float32)
    cv.over(pit, stage.color("char"), 0.95, sl)
    rim = np.clip((cr_r * 1.24 - d) / cv.px + 0.5, 0, 1) * np.clip((d - cr_r * 0.82) / cv.px + 0.5, 0, 1)
    cool = smooth(ramp(age, 0.6, 3.6))
    rim_col = tuple(lerp(a, b, cool) for a, b in zip(stage.color("fire"), stage.color("ruin")))
    cv.over(rim.astype(np.float32), rim_col, 0.92, sl)
    cv.ring(c, cr_r * 1.05, 2.4, stage.color("ink"), 0.88)
    cv.ring(c, cr_r * 0.96, 1.4, stage.color("warn"), 0.92 * (1.0 - 0.35 * cool))

    rim_pts = []
    segs = 32
    for i in range(segs + 1):
        a = i * (2 * math.pi / segs)
        px = c[0] + cr_r * math.cos(a)
        py = c[1] + cr_r * math.sin(a)
        rim_pts.append((px, py, stage.ground(px, py) + 2.6 * k))
    cols = np.tile((*rim_col, 0.95), (len(rim_pts), 1))
    stage.solids.tube(np.array(rim_pts, float), np.full(len(rim_pts), 2.4 * k), cols, outline=0.65)


def draw_concentric_shocks(stage, c, t):
    ev, cv = stage.ev, stage.canvas
    age = t - ev["impact"]
    if age < 0:
        return
    for i in range(ev["shock_count"]):
        su = ramp(age - i * ev["shock_step"], 0.0, ev["shock_life"])
        if 0 < su < 1:
            r = ev["shock_radius"] * (su ** 0.72)
            fade = (1.0 - su) ** 0.65
            cv.ring(c, r, 4.8, stage.color("ink"), 0.82 * fade)
            col = stage.color("paper") if i == 0 else stage.color("fire") if i == 1 else stage.color("warn")
            cv.ring(c, r, 2.8, col, 0.96 * fade)


def draw_dust_blanket(stage, c, t):
    ev, cv = stage.ev, stage.canvas
    age = t - ev["impact"]
    if age <= 0.2:
        return
    k = smooth(ramp(age, 0.2, ev["dust_spread_time"]))
    r_now = ev["dust_radius"] * k
    sl = cv.box_window(c, r_now + 30.0)
    d = stage.tgt_d[sl]
    wobble = (stage.dust_noise[sl] - 0.5) * r_now * 0.28
    cov = np.clip((r_now - (d + wobble)) / 24.0 + 0.5, 0, 1).astype(np.float32)
    tex = 0.62 + 0.38 * stage.dust_noise[sl]
    cv.over(cov * tex, stage.color("mud"), 0.58 * k, sl)
    cv.over(cov * tex, stage.color("ash"), 0.48 * k, sl)
    cv.hatch(cov * tex, stage.color("ink"), 0.36 * k, 6.0, 1.5, -25.0, sl=sl)
    edge = np.clip(cov * (1.0 - cov) * 4.2, 0, 1).astype(np.float32)
    cv.over(edge, stage.color("paper"), 0.52 * (1.0 - 0.4 * k), sl)


def draw_impact_plume(stage, c, t):
    ev = stage.ev
    age = t - ev["impact"]
    if age < 0:
        return
    g = stage.ground(*c)
    rise = smooth(ramp(age, 0.0, ev["plume_rise"]))
    h = ev["plume_height"] * rise
    rc = ev["plume_radius"] * (0.3 + 0.7 * rise)
    s = stage.solids
    fade = 1.0 - smooth(ramp(age, ev["plume_fade"][0], ev["plume_fade"][1]))
    if fade <= 0.02:
        return
    s.frustum((c[0], c[1], g + 1.5), rc * 0.42, rc * 0.22, h, (*stage.color("ash"), 0.94 * fade), outline=rc * 0.08)
    top = np.array([c[0], c[1], g + 1.5 + h])
    for k in range(6):
        ang = k * (2 * math.pi / 6) + age * 0.25
        off = rc * 0.52
        p = top + np.array([math.cos(ang) * off, math.sin(ang) * off, (k % 2) * 3.0])
        col = stage.color("fire") if age < 1.2 and k % 2 == 0 else stage.color("mud") if k % 2 else stage.color("ash")
        s.sphere(p, (rc * 0.58, rc * 0.58, rc * 0.34), (*col, 0.92 * fade), outline=rc * 0.07)
    s.sphere(top + np.array([0, 0, rc * 0.25]), (rc * 0.75, rc * 0.75, rc * 0.4), (*stage.color("smoke"), 0.94 * fade), outline=rc * 0.07)


def draw_flash(stage, c, t):
    ev, cv = stage.ev, stage.canvas
    age = t - ev["impact"]
    if 0 <= age < ev["flash_time"]:
        u = 1.0 - smooth(ramp(age, 0.0, ev["flash_time"]))
        ev_fx.veil(stage, ev["flash_veil"] * (u ** 1.5), "paper")
        fr = ev["shock_radius"] * 0.55 * (0.35 + 0.65 * (1.0 - u))
        sl = cv.box_window(c, fr + cv.px * 2)
        ds = stage.tgt_d[sl]
        halo = np.clip(1.0 - ds / max(fr, 1.0), 0, 1).astype(np.float32) ** 1.5
        cv.over(halo, stage.color("fire"), 0.85 * u, sl)
        core = np.clip(1.0 - ds / max(fr * 0.45, 1.0), 0, 1).astype(np.float32)
        cv.over(core, stage.color("paper"), 0.98 * u, sl)


def look(stage, t):
    ev = stage.ev
    age = t - ev["impact"]
    flash = max(0.0, 1.0 - smooth(ramp(age, 0.0, ev["flash_time"]))) if age >= 0 else 0.0
    dust = smooth(ramp(age, 0.3, 3.2)) if age >= 0 else 0.0
    stage.wm.sun.data.energy = lerp(ev["sun_day"], ev["sun_dust"], dust) + flash * 0.9
    bg = stage.wm.scene.world.node_tree.nodes["Background"]
    bg.inputs["Strength"].default_value = lerp(ev["world_day"], ev["world_dust"], dust)
