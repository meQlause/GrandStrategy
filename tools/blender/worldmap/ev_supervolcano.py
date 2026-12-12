import math

import numpy as np

import ev_fx
import ev_ruin
from ev_util import lerp, ramp, smooth
from wm_field import fbm


def setup(stage):
    ev, cv = stage.ev, stage.canvas
    ev_ruin.prepare(stage)
    c = stage.point(ev["caldera"])
    stage.caldera_xy = c
    stage.caldera_d = np.hypot(cv.X - c[0], cv.Y - c[1]).astype(np.float32)
    stage.ash_noise = fbm(cv.X.shape, ev["ash_cells"], ev["ash_seed"]).astype(np.float32)


def draw(stage, t):
    ev = stage.ev
    c = stage.caldera_xy
    ev_fx.veil(stage, ev["veil"])
    ash_blanket(stage, c, t)
    hazard_and_caldera(stage, c, t)
    pyroclastic_surges(stage, c, t)
    shockwaves(stage, c, t)
    umbrella_cloud(stage, c, t)
    screen_flash(stage, t)


def ash_blanket(stage, c, t):
    ev, cv = stage.ev, stage.canvas
    age = t - ev["erupt"]
    if age <= 0.15:
        return
    k = smooth(ramp(age, 0.15, ev["ash_spread_time"]))
    wind = np.array(ev["wind"], float)
    wind /= np.hypot(*wind)
    dx, dy = cv.X - c[0], cv.Y - c[1]
    along = dx * wind[0] + dy * wind[1]
    perp = dx * wind[1] - dy * wind[0]
    rx_fwd = ev["ash_fwd_r"] * k
    rx_back = ev["ash_back_r"] * k
    ry = ev["ash_side_r"] * k
    sx = np.where(along >= 0, along / max(rx_fwd, 1.0), -along / max(rx_back, 1.0))
    ell = np.hypot(sx, perp / max(ry, 1.0))
    wobble = (stage.ash_noise - 0.5) * 0.34
    cov = np.clip((1.0 - (ell + wobble)) * 3.8, 0, 1).astype(np.float32)
    core = np.clip((0.68 - (ell + wobble * 0.6)) * 3.6, 0, 1).astype(np.float32)
    dens = (0.65 + 0.35 * stage.ash_noise) * (0.4 + 0.6 * k)
    cv.flat(cov * dens, stage.color("ash"), 0.84)
    cv.flat(core * dens, stage.color("dark"), 0.72)
    cv.hatch(cov * dens, stage.color("ink"), 0.45 * k, 6.5, 1.8, 25.0)
    rim = np.clip(cov * (1.0 - cov) * 4.2, 0, 1).astype(np.float32)
    cv.flat(rim, stage.color("char"), 0.78 * k)


def hazard_and_caldera(stage, c, t):
    ev, cv = stage.ev, stage.canvas
    erupt = ev["erupt"]
    pre = smooth(ramp(t, 0.0, erupt))
    grow = smooth(ramp(t, erupt, erupt + 1.4))
    blast_r = ev["blast_radius"] * (0.28 * pre + 0.72 * grow)
    sl = cv.box_window(c, blast_r + cv.px * 3)
    d = stage.caldera_d[sl]
    zone = np.clip((blast_r - d) / cv.px + 0.5, 0, 1).astype(np.float32)
    if t < erupt + 0.8:
        warn_fade = 1.0 - smooth(ramp(t, erupt + 0.2, erupt + 0.8))
        cv.over(zone, stage.color("warn"), 0.28 * warn_fade, sl)
        cv.ring(c, blast_r, 2.2, stage.color("warn"), 0.92 * warn_fade)
    if t >= erupt:
        cv.over(zone, stage.color("scorch"), 0.72 * grow, sl)
        cv.hatch(zone, stage.color("ink"), 0.65 * grow, 5.0, 1.6, -40.0, sl=sl)
        cal_r = ev["caldera_radius"] * smooth(ramp(t, erupt, erupt + 0.9))
        pit = np.clip((cal_r - d) / cv.px + 0.5, 0, 1).astype(np.float32)
        cv.over(pit, stage.color("char"), 0.94, sl)
        rim = np.clip((cal_r * 1.18 - d) / cv.px + 0.5, 0, 1) * np.clip((d - cal_r * 0.78) / cv.px + 0.5, 0, 1)
        cv.over(rim.astype(np.float32), stage.color("fire"), 0.9, sl)
        cv.ring(c, cal_r, 2.8, stage.color("warn"), 0.95)
        cv.ring(c, cal_r * 0.52, 1.8, stage.color("paper"), 0.85 * (0.6 + 0.4 * math.sin(t * 7.0)))
    else:
        pu = (t % 0.65) / 0.65
        cv.ring(c, ev["caldera_radius"] * (0.5 + 1.4 * pu), 2.0, stage.color("fire"), 0.9 * (1 - pu))
        ev_fx.site_icon(stage, c, stage.color("warn"), ev["icon"])
        g = stage.ground(*c)
        stage.solids.sphere(np.array([c[0], c[1], g + 2.0]), 5.5 + 1.8 * math.sin(t * 10.0), (*stage.color("fire"), 0.95), outline=1.0)


def pyroclastic_surges(stage, c, t):
    ev, cv = stage.ev, stage.canvas
    age = t - ev["erupt"]
    if age <= 0.1:
        return
    u = smooth(ramp(age, 0.1, ev["surge_time"]))
    n = ev["surge_rays"]
    for i in range(n):
        ang = ev["surge_offset"] + i * (2 * math.pi / n) + 0.18 * math.sin(i * 2.7)
        reach = ev["surge_radius"] * (0.82 + 0.24 * math.cos(i * 1.9)) * u
        pts = [(c[0] + reach * (k / 5.0) * math.cos(ang), c[1] + reach * (k / 5.0) * math.sin(ang)) for k in range(6)]
        cv.inked(pts, 4.6, stage.color("char"), stage.color("ink"), 0.88, outline=0.9)
        cv.line(pts, 2.6, stage.color("warn"), 0.9)
        tip = pts[-1]
        hot = [pts[-2], tip]
        cv.line(hot, 2.2, stage.color("fire"), 0.95)
        stage.solids.sphere(np.array([tip[0], tip[1], stage.ground(*tip) + 2.5]), 4.2 * (0.4 + 0.6 * u), (*stage.color("fire"), 0.92), outline=0.7)


def shockwaves(stage, c, t):
    ev, cv = stage.ev, stage.canvas
    age = t - ev["erupt"]
    if age < 0:
        return
    for i in range(ev["shock_count"]):
        su = ramp(age - i * ev["shock_step"], 0.0, ev["shock_life"])
        if 0 < su < 1:
            r = ev["shock_radius"] * (su ** 0.72)
            fade = (1.0 - su) ** 0.65
            cv.ring(c, r, 5.2, stage.color("ink"), 0.78 * fade)
            cv.ring(c, r, 3.0, stage.color("paper") if i == 0 else stage.color("fire"), 0.95 * fade)


def umbrella_cloud(stage, c, t):
    ev = stage.ev
    age = t - ev["erupt"]
    if age < 0:
        return
    g = stage.ground(*c)
    rise = smooth(ramp(age, 0.0, ev["rise_time"]))
    h_max = ev["column_height"] * rise
    wind = ev["wind"]
    s = stage.solids
    steps = ev["column_puffs"]
    for i in range(steps):
        frac = (i + 0.5) / steps
        cycle = (frac + age * 0.16) % 1.0
        z = g + 2.5 + h_max * cycle
        drift = ev["plume_drift"] * (cycle ** 1.35) * rise
        wx = math.sin(i * 2.1 + age * 1.8) * (3.0 + 5.0 * cycle)
        wy = math.cos(i * 1.7 + age * 1.4) * (3.0 + 4.0 * cycle)
        pos = np.array([c[0] + wind[0] * drift + wx, c[1] + wind[1] * drift + wy, z])
        rad = ev["stem_radius"] * (0.65 + 1.35 * (cycle ** 1.15)) * (0.45 + 0.55 * rise)
        col = stage.color("fire") if cycle < 0.22 else stage.color("warn") if cycle < 0.36 else stage.color("char") if cycle < 0.68 else stage.color("ash")
        s.sphere(pos, (rad, rad, rad * 0.72), (*col, 0.97), outline=rad * 0.09)
    cap_z = g + h_max + 4.0
    cap_x = c[0] + wind[0] * ev["plume_drift"] * rise
    cap_y = c[1] + wind[1] * ev["plume_drift"] * rise
    cap_r = ev["cap_radius"] * (0.28 + 0.72 * rise)
    for k in range(7):
        ang = k * (2 * math.pi / 7) + age * 0.12
        off = cap_r * 0.56
        p = np.array([cap_x + math.cos(ang) * off, cap_y + math.sin(ang) * off, cap_z + (k % 2) * 4.5])
        s.sphere(p, (cap_r * 0.66, cap_r * 0.66, cap_r * 0.32), (*stage.color("char" if k % 2 else "ash"), 0.95), outline=cap_r * 0.06)
    s.sphere(np.array([cap_x, cap_y, cap_z - cap_r * 0.08]), (cap_r * 0.74, cap_r * 0.74, cap_r * 0.28), (*stage.color("fire"), 0.85), outline=cap_r * 0.05)
    s.sphere(np.array([cap_x, cap_y, cap_z + 6.0]), (cap_r * 0.88, cap_r * 0.88, cap_r * 0.36), (*stage.color("ash"), 0.97), outline=cap_r * 0.06)


def screen_flash(stage, t):
    ev = stage.ev
    age = t - ev["erupt"]
    if 0 <= age < ev["flash_time"]:
        peak = (1.0 - smooth(ramp(age, 0.0, ev["flash_time"]))) ** 1.6
        ev_fx.veil(stage, ev["flash_veil"] * peak, "paper")


def look(stage, t):
    ev = stage.ev
    dim = smooth(ramp(t, ev["erupt"], ev["erupt"] + 2.4))
    stage.wm.sun.data.energy = lerp(ev["sun_day"], ev["sun_ash"], dim)
    bg = stage.wm.scene.world.node_tree.nodes["Background"]
    bg.inputs["Strength"].default_value = lerp(ev["world_day"], ev["world_ash"], dim)
    bg.inputs["Color"].default_value = (*(lerp(a, b, dim) for a, b in zip(stage.color("world_day"), stage.color("ash"))), 1.0)
    stage.wm.scene.view_settings.exposure = lerp(-0.3, -0.48, dim)
