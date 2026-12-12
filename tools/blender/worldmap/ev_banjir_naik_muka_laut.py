import math

import numpy as np

import ev_fx
import ev_util
from ev_util import lerp, ramp, smooth
from wm_field import box_blur


def bilinear(field, ny, nx):
    fy = np.linspace(0, field.shape[0] - 1.001, ny)
    fx = np.linspace(0, field.shape[1] - 1.001, nx)
    iy, ix = fy.astype(int), fx.astype(int)
    ty, tx = (fy - iy)[:, None], (fx - ix)[None, :]
    top = field[iy[:, None], ix[None, :]] * (1 - tx) + field[iy[:, None], ix[None, :] + 1] * tx
    bot = field[iy[:, None] + 1, ix[None, :]] * (1 - tx) + field[iy[:, None] + 1, ix[None, :] + 1] * tx
    return (top * (1 - ty) + bot * ty).astype(np.float32)


def setup(stage):
    cv, hf = stage.canvas, stage.hf
    elev = hf.sample(hf.elev, cv.X, cv.Y).astype(np.float32)
    stage.elev = elev
    smooth_elev = np.where(elev > 0.0, np.maximum(0.5, box_blur(elev, 3.0)), elev)
    stage.coast = hf.sample(hf.coast, cv.X, cv.Y).astype(np.float32)
    stage.urban = hf.sample(hf.urban, cv.X, cv.Y).astype(np.float32)
    step = 3
    e_sub = smooth_elev[::step, ::step]
    north_sea = (e_sub <= 0.0) & (cv.Y[::step, ::step] > -30.0)
    f = np.where(north_sea, 0.0, 1e6).astype(np.float32)
    for _ in range(95):
        nb = f.copy()
        nb[1:, :] = np.minimum(nb[1:, :], f[:-1, :])
        nb[:-1, :] = np.minimum(nb[:-1, :], f[1:, :])
        nb[:, 1:] = np.minimum(nb[:, 1:], f[:, :-1])
        nb[:, :-1] = np.minimum(nb[:, :-1], f[:, 1:])
        f = np.minimum(f, np.maximum(e_sub, nb))
    stage.flood_at = bilinear(f, cv.h, cv.w)
    stage.orig_coast = ((elev > 0.0) & (stage.coast > -1.8)).astype(np.float32)
    stage.risk_zone = ((elev > 0.0) & (stage.flood_at <= stage.ev["max_rise_m"])).astype(np.float32)


def draw(stage, t):
    ev = stage.ev
    ev_fx.veil(stage, ev["veil"])
    water_m = ev["max_rise_m"] * smooth(ramp(t, *ev["rise_time"]))
    at_risk_band(stage, water_m, t)
    flood_water(stage, water_m)
    coastline_shift(stage, water_m, t)
    impact_indicators(stage, water_m, t)


def at_risk_band(stage, water_m, t):
    ev, cv = stage.ev, stage.canvas
    ahead = stage.risk_zone * np.clip((stage.flood_at - water_m) / 2.5, 0, 1).astype(np.float32)
    cv.flat(ahead, stage.color("warn"), 0.14)
    cv.hatch(ahead, stage.color("warn"), 0.36, 4.4, 1.2, 45.0, offset=-t * 2.5)


def flood_water(stage, water_m):
    ev, cv = stage.ev, stage.canvas
    if water_m <= 0.1:
        return
    land = stage.elev > 0.0
    cov = np.clip((water_m - stage.flood_at) / 2.2 + 0.5, 0, 1).astype(np.float32) * land
    depth = np.clip((water_m - stage.flood_at) / ev["max_rise_m"], 0, 1).astype(np.float32)
    cv.flat(cov * (1.0 - 0.5 * depth), stage.color("sea_flood"), 0.92)
    cv.flat(cov * depth, stage.color("ink_blue"), 0.78)
    cv.hatch(cov, stage.color("ink_blue"), 0.55, 3.2, 1.0, 0.0)
    urban_hit = cov * np.clip(stage.urban * 3.5, 0, 1)
    cv.hatch(urban_hit, stage.color("warn"), 0.8, 2.8, 1.0, -45.0)


def coastline_shift(stage, water_m, t):
    ev, cv = stage.ev, stage.canvas
    cv.flat(stage.orig_coast, stage.color("paper"), 0.55)
    cv.hatch(stage.orig_coast, stage.color("ink"), 0.6, 3.4, 1.4, 90.0)
    if water_m <= 0.2:
        return
    land = stage.elev > 0.0
    cov = np.clip((water_m - stage.flood_at) / 2.2 + 0.5, 0, 1).astype(np.float32) * land
    rim = np.clip(cov * (1.0 - cov) * 4.5, 0, 1).astype(np.float32)
    cv.flat(rim, stage.color("ink"), 0.96)
    foam = np.clip((1.0 - np.abs(water_m - stage.flood_at) / 2.4), 0, 1).astype(np.float32) * land
    cv.flat(foam * (1.0 - rim * 0.4), stage.color("paper"), 0.72)


def impact_indicators(stage, water_m, t):
    ev, cv = stage.ev, stage.canvas
    rise_frac = water_m / ev["max_rise_m"]
    for item in ev["zones"]:
        c = stage.point(item["at"])
        hit = smooth(ramp(rise_frac, item["trigger"], min(1.0, item["trigger"] + 0.25)))
        col = stage.color("warn") if hit > 0.45 else stage.color("fire")
        ev_fx.site_icon(stage, c, col, ev["icon"])
        if hit > 0.05:
            r = item["radius"] * hit
            cover = np.clip((r - np.hypot(cv.X - c[0], cv.Y - c[1])) / cv.px + 0.5, 0, 1).astype(np.float32)
            cv.flat(cover, stage.color("warn"), 0.16 * hit)
            cv.ring(c, r, 1.2, stage.color("warn"), 0.88 * hit)
            pulse_u = (t % 1.4) / 1.4
            cv.ring(c, r * (0.4 + 0.75 * pulse_u), 0.9, stage.color("paper"), 0.75 * (1 - pulse_u) * hit)
            ev_fx.cross(stage, c, ev["icon"] * 0.65, stage.color("paper"), 1.0, hit)
            retreat_to = (c[0] + item["retreat"][0], c[1] + item["retreat"][1])
            cv.arrow([c, retreat_to], min(1.0, hit * 1.2), 2.4, stage.color("warn"), stage.color("ink"), 0.92 * hit, head=7.0)
            z = stage.ground(*c) + 0.4
            stage.solids.frustum((c[0], c[1], z), 3.6, 1.8, 7.5 * hit, (*stage.color("warn"), 0.95), outline=0.55)
            stage.solids.sphere(np.array([c[0], c[1], z + 7.5 * hit + 1.8]), 2.1 * hit, (*stage.color("paper"), 1.0), outline=0.4)
