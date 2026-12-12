import math

import numpy as np

import ev_fx
import ev_util
from ev_util import lerp, ramp, smooth


def setup(stage):
    ev, cv = stage.ev, stage.canvas
    stage.ice = stage.hf.sample(stage.hf.extra["ice"], cv.X, cv.Y).astype(np.float32)
    stage.coast = stage.hf.sample(stage.hf.coast, cv.X, cv.Y).astype(np.float32)
    stage.rifts = []
    for r in ev["rifts"]:
        pts = [stage.point(p) for p in r["path"]]
        stage.rifts.append((r, pts, ev_util.path_length(pts)))


def draw(stage, t):
    ev = stage.ev
    ev_fx.veil(stage, ev["veil"])
    draw_polar_rifts(stage, t)
    draw_calving_bergs(stage, t)
    draw_ocean_surge_rings(stage, t)
    draw_coastal_warnings(stage, t)


def draw_polar_rifts(stage, t):
    ev, cv = stage.ev, stage.canvas
    for r, pts, total in stage.rifts:
        u = smooth(ramp(t, r["start"], r["end"]))
        if u <= 0.01:
            continue
        upto = total * u
        w = r["width"] * (0.4 + 0.6 * u)
        cv.inked(pts, w * 1.45, stage.color("sea_deep"), stage.color("ink"), 0.94, outline=w * 0.28, upto=upto)
        cv.line(pts, w * 0.55, stage.color("sea_wave"), 0.85, upto=upto)
        tip = ev_util.along(pts, upto)
        if u < 0.98:
            cv.disc(tip, w * 1.1, stage.color("warn"), 0.95)
            cv.disc(tip, w * 0.55, stage.color("paper"), 0.98)
        mid = ev_util.along(pts, total * 0.5)
        pu = ((t - r["start"]) % 1.3) / 1.3
        cv.ring(mid, ev["icon"] * (1.0 + 2.4 * pu), ev["icon"] * 0.18, stage.color("warn"), 0.85 * (1 - pu))
        ev_fx.site_icon(stage, mid, stage.color("warn"), ev["icon"] * 0.85)


def draw_calving_bergs(stage, t):
    ev, cv = stage.ev, stage.canvas
    for b in ev["bergs"]:
        u = smooth(ramp(t, b["detach"], b["detach"] + b["drift_time"]))
        if u <= 0.01:
            continue
        p0 = stage.point(b["from"])
        p1 = (p0[0] + b["drift"][0], p0[1] + b["drift"][1])
        pos = ev_util.lerp_point(p0, p1, u)
        cv.inked([p0, pos], b["size"] * 0.55, stage.color("sea_deep"), stage.color("sea_wave"), 0.72 * min(1.0, u * 2.5), outline=b["size"] * 0.08)
        cv.line([p0, pos], b["size"] * 0.2, stage.color("paper"), 0.78 * min(1.0, u * 2.5), dash=(b["size"] * 0.45, b["size"] * 0.35))

        sz = b["size"]
        ang = b["yaw"] + 0.18 * u
        poly = [(sz * 0.9, -sz * 0.2), (sz * 0.45, sz * 0.7), (-sz * 0.7, sz * 0.55), (-sz * 0.85, -sz * 0.35), (sz * 0.15, -sz * 0.75)]
        z = max(0.0, stage.ground(*pos)) + 18.0
        stage.solids.prism((pos[0], pos[1], z), poly, sz * 0.28, ang, (*stage.color("ice_slab"), 0.98), outline=sz * 0.09)
        cv.ring(pos, sz * (1.2 + 0.35 * math.sin(t * 4.0 + b["yaw"])), sz * 0.12, stage.color("sea_wave"), 0.85)


def draw_ocean_surge_rings(stage, t):
    ev, cv = stage.ev, stage.canvas
    for src in ev["surge_sources"]:
        c = stage.point(src["at"])
        for i in range(src["waves"]):
            wt = src["start"] + i * src["step"]
            age = t - wt
            if 0 <= age < src["life"]:
                u = age / src["life"]
                r = src["max_r"] * (u ** 0.85)
                fade = (1.0 - u) ** 0.65 * 0.88
                cv.ring(c, r, ev["surge_width"] * 1.4, stage.color("ink_blue"), fade * 0.65)
                col = stage.color("sea_wave") if i % 2 == 0 else stage.color("warn")
                cv.ring(c, r, ev["surge_width"], col, fade)


def draw_coastal_warnings(stage, t):
    ev, cv = stage.ev, stage.canvas
    for city in ev["coastal_cities"]:
        k = smooth(ramp(t, city["time"], city["time"] + 0.75))
        if k <= 0.02:
            ev_fx.site_icon(stage, stage.point(city["at"]), stage.color("paper"), ev["icon"] * 0.65, 0.82)
            continue
        c = stage.point(city["at"])
        r = ev["coast_ring_r"] * (0.45 + 0.55 * k)
        sl = cv.box_window(c, r + cv.px * 3)
        d = np.hypot(cv.X[sl] - c[0], cv.Y[sl] - c[1])
        cov = np.clip((r - d) / cv.px + 0.5, 0, 1).astype(np.float32)
        cv.over(cov, stage.color("sea_wave"), 0.35 * k, sl)
        cv.ring(c, r, ev["coast_ring_w"] * 1.5, stage.color("ink"), 0.75 * k)
        cv.ring(c, r, ev["coast_ring_w"], stage.color("warn"), 0.94 * k)
        pu = ((t - city["time"]) % 1.15) / 1.15
        cv.ring(c, r * (0.6 + 0.95 * pu), ev["coast_ring_w"] * 0.8, stage.color("paper"), 0.88 * (1 - pu) * k)
        ev_fx.site_icon(stage, c, stage.color("warn"), ev["icon"] * 0.95)
        z = max(0.0, stage.ground(*c)) + 16.0
        stage.solids.frustum((c[0], c[1], z), ev["icon"] * 0.65, ev["icon"] * 0.25, ev["icon"] * 2.1 * k, (*stage.color("warn"), 0.95), outline=ev["icon"] * 0.1)
