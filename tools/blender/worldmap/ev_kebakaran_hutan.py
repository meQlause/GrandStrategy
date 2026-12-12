import math

import numpy as np

import ev_fx
import ev_ruin
from ev_util import lerp, ramp, smooth
from wm_field import fbm


def setup(stage):
    ev, cv = stage.ev, stage.canvas
    ev_ruin.prepare(stage)
    stage.spread_noise = fbm(cv.X.shape, ev["spread_cells"], ev["spread_seed"]).astype(np.float32)
    stage.smoke_noise = fbm(cv.X.shape, 9, 43).astype(np.float32)


def fire_footprint(stage, f, t):
    ev, cv = stage.ev, stage.canvas
    age = t - f["time"]
    if age <= 0:
        return None
    c = stage.point(f["at"])
    grow = smooth(ramp(age, 0.0, f["spread_time"]))
    r_base = f["radius"] * (0.14 + 0.86 * grow)
    wind = np.array(ev["wind"], float)
    wind /= np.hypot(*wind)
    sl = cv.box_window(c, f["radius"] * 1.65 + cv.px * 4)
    dx, dy = cv.X[sl] - c[0], cv.Y[sl] - c[1]
    along = dx * wind[0] + dy * wind[1]
    perp = dx * wind[1] - dy * wind[0]
    rx = np.where(along >= 0, r_base * 1.38, r_base * 0.72)
    ry = r_base * 0.92
    ell = np.hypot(along / max(rx if np.isscalar(rx) else 1.0, 1.0) if np.isscalar(rx) else along / np.maximum(rx, 1.0), perp / max(ry, 1.0))
    noise_wobble = (stage.spread_noise[sl] - 0.45) * 0.42
    fuel = np.clip(stage.forest[sl] * 2.2 + 0.35, 0.25, 1.0)
    dist_norm = (ell + noise_wobble) / np.sqrt(fuel)
    burn = np.clip((1.0 - dist_norm) * 4.2, 0, 1).astype(np.float32) * stage.land[sl]
    return sl, burn, grow, c, r_base


def draw(stage, t):
    ev = stage.ev
    ev_fx.veil(stage, ev["veil"])
    draw_smoke_plumes_2d(stage, t)
    draw_burnt_and_flames(stage, t)
    draw_smoke_columns_3d(stage, t)


def draw_burnt_and_flames(stage, t):
    ev, cv = stage.ev, stage.canvas
    for f in ev["fires"]:
        res = fire_footprint(stage, f, t)
        c = stage.point(f["at"])
        if res is None:
            if t >= f["time"] - 0.35:
                ev_fx.site_icon(stage, c, stage.color("fire"), ev["icon"] * 0.75)
            continue
        sl, burn, grow, _, r_base = res
        cv.over(burn, stage.color("burnt"), 0.86, sl)
        cv.over(burn * np.clip((stage.noise[sl] - 0.3) * 2.5, 0, 1), stage.color("char"), 0.72, sl)
        cv.hatch(burn, stage.color("ink"), 0.58, 3.0, 0.9, -45.0, sl=sl)

        front = np.clip(burn * (1.0 - burn) * 4.8, 0, 1).astype(np.float32)
        flicker = 0.82 + 0.18 * math.sin(t * 14.0 + f["time"] * 7.0)
        cv.over(front, stage.color("warn"), 0.92 * flicker, sl)
        hot = np.clip((front - 0.35) * 2.2, 0, 1).astype(np.float32)
        cv.over(hot, stage.color("fire"), 0.98 * flicker, sl)
        cv.over(np.clip((hot - 0.45) * 2.4, 0, 1).astype(np.float32), stage.color("paper"), 0.88, sl)

        cv.ring(c, r_base * 1.15, 1.3, stage.color("warn"), 0.65 * (1.0 - 0.4 * grow))
        ev_fx.site_icon(stage, c, stage.color("warn"), ev["icon"] * 0.9)
        draw_flame_tongues_3d(stage, f, c, r_base, grow, t)


def draw_flame_tongues_3d(stage, f, c, r_base, grow, t):
    ev = stage.ev
    wind = np.array(ev["wind"], float)
    wind /= np.hypot(*wind)
    perp = np.array([-wind[1], wind[0]])
    n = ev["flame_points"]
    for i in range(n):
        ang = i * (2 * math.pi / n) + f["time"] * 1.7
        ca, sa = math.cos(ang), math.sin(ang)
        rx = r_base * (1.28 if ca >= 0 else 0.68)
        ry = r_base * 0.88
        px = c[0] + wind[0] * (ca * rx) + perp[0] * (sa * ry)
        py = c[1] + wind[1] * (ca * rx) + perp[1] * (sa * ry)
        if not stage.hf.inside(px, py) or stage.hf.elev_at(px, py) <= 0:
            continue
        pulse = 0.75 + 0.35 * math.sin(t * 11.0 + i * 2.3)
        sz = ev["flame_size"] * (0.55 + 0.45 * grow) * pulse
        z = stage.ground(px, py) + 0.3
        stage.solids.frustum((px, py, z), sz * 0.75, 0.15, sz * 1.9, (*stage.color("warn"), 0.94), outline=sz * 0.14)
        stage.solids.sphere(np.array([px, py, z + sz * 0.85]), sz * 0.52, (*stage.color("fire"), 0.96), outline=sz * 0.1)


def draw_smoke_plumes_2d(stage, t):
    ev, cv = stage.ev, stage.canvas
    wind = np.array(ev["wind"], float)
    wind /= np.hypot(*wind)
    for f in ev["fires"]:
        age = t - f["time"]
        if age <= 0.25:
            continue
        c = stage.point(f["at"])
        k = smooth(ramp(age, 0.25, f["spread_time"] + 0.6))
        plen = ev["plume_len"] * k
        pw = f["radius"] * 1.15
        pad = plen + pw * 2
        sl = cv.window(c[0] - pad, c[0] + pad, c[1] - pad, c[1] + pad)
        dx, dy = cv.X[sl] - c[0], cv.Y[sl] - c[1]
        s = dx * wind[0] + dy * wind[1]
        n = dx * wind[1] - dy * wind[0]
        half = pw * (0.35 + 0.75 * np.clip(s / max(ev["plume_len"], 1.0), 0, 1) ** 0.6)
        inside = ((s > -4.0) & (s < plen) & (np.abs(n) < half)).astype(np.float32)
        soft = cv.blur(inside, 3.2)
        fade = np.clip(1.0 - s / max(ev["plume_len"], 1.0) * 0.62, 0.22, 1.0)
        tex = 0.65 + 0.35 * stage.smoke_noise[sl]
        cv.over(soft * fade * tex, stage.color("ash"), 0.56 * k, sl)
        cv.hatch(soft * fade * tex, stage.color("ink"), 0.28 * k, 4.2, 1.1, 20.0, sl=sl)


def draw_smoke_columns_3d(stage, t):
    ev = stage.ev
    wind = np.array(ev["wind"], float)
    wind /= np.hypot(*wind)
    for f_idx, f in enumerate(ev["fires"]):
        age = t - f["time"]
        if age <= 0.15:
            continue
        c = stage.point(f["at"])
        g = stage.ground(*c)
        grow = smooth(ramp(age, 0.15, f["spread_time"]))
        puffs = ev["smoke_puffs"]
        for i in range(puffs):
            frac = (i + 0.5) / puffs
            cycle = (frac + age * 0.22) % 1.0
            h = ev["smoke_height"] * cycle * (0.45 + 0.55 * grow)
            drift = ev["smoke_drift"] * (cycle ** 1.35) * (0.35 + 0.65 * grow)
            wx = math.sin(i * 2.4 + f_idx * 1.9 + age * 2.0) * (1.2 + 2.8 * cycle)
            wy = math.cos(i * 1.8 + f_idx * 1.3 + age * 1.7) * (1.2 + 2.4 * cycle)
            pos = np.array([c[0] + wind[0] * drift + wx, c[1] + wind[1] * drift + wy, g + 1.5 + h])
            rad = ev["smoke_radius"] * (0.55 + 1.25 * cycle) * (0.5 + 0.5 * grow)
            alpha = 0.94 * (1.0 - 0.35 * (cycle ** 2))
            col = stage.color("char") if cycle < 0.25 else stage.color("ash") if cycle < 0.62 else stage.color("smoke_dark")
            stage.solids.sphere(pos, (rad, rad, rad * 0.72), (*col, alpha), outline=rad * 0.11)


def look(stage, t):
    ev = stage.ev
    k = smooth(ramp(t, 0.5, 4.2))
    stage.wm.sun.data.energy = lerp(ev["sun_day"], ev["sun_smoke"], k)
    bg = stage.wm.scene.world.node_tree.nodes["Background"]
    bg.inputs["Strength"].default_value = lerp(ev["world_day"], ev["world_smoke"], k)
