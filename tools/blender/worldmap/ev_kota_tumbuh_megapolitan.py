import math

import numpy as np

import ev_fx
import ev_util
from ev_util import lerp, ramp, smooth


def setup(stage):
    ev, hf = stage.ev, stage.hf
    core = stage.point(ev["core"])
    rng = np.random.default_rng(ev["city_seed"])
    step = ev["block_step"]
    max_r = ev["sprawl_radius"][1]
    n = int(max_r / step)
    blocks = []
    for i in range(-n, n + 1):
        for j in range(-n, n + 1):
            jitter_x = (rng.random() - 0.5) * step * 0.35
            jitter_y = (rng.random() - 0.5) * step * 0.35
            x = core[0] + i * step + jitter_x
            y = core[1] + j * step + jitter_y
            if not hf.inside(x, y, step):
                continue
            elev = hf.elev_at(x, y)
            if elev <= 0.0 or elev > ev["max_elev_m"]:
                continue
            dist = math.hypot(x - core[0], y - core[1])
            if dist > max_r:
                continue
            tier = max(0.0, 1.0 - dist / max_r)
            density_keep = 0.28 + 0.72 * (tier ** 0.7)
            if rng.random() > density_keep:
                continue
            max_h = lerp(ev["edge_height"], ev["core_height"], tier ** 1.35) * (0.65 + 0.7 * rng.random())
            base_h = max_h * (0.35 if dist < ev["sprawl_radius"][0] else 0.0)
            size = ev["block_size"] * (0.75 + 0.45 * tier)
            yaw = 0.18 + (rng.random() - 0.5) * 0.35
            tower = tier > 0.55 and rng.random() < 0.38
            blocks.append((x, y, dist, base_h, max_h, size, yaw, tower))
    stage.blocks = blocks
    stage.core_pt = core
    stage.radials = []
    for r in ev["radials"]:
        pts = [stage.point(p) for p in r["path"]]
        stage.radials.append((r, pts, ev_util.path_length(pts)))


def growth_progress(stage, t):
    return smooth(ramp(t, *stage.ev["grow_time"]))


def draw(stage, t):
    ev = stage.ev
    ev_fx.veil(stage, ev["veil"])
    urban_sprawl(stage, t)
    transit_network(stage, t)
    skyline_growth(stage, t)


def urban_sprawl(stage, t):
    ev, cv = stage.ev, stage.canvas
    k = growth_progress(stage, t)
    c = stage.core_pt
    r0, r1 = ev["sprawl_radius"]
    r_now = lerp(r0, r1, k)
    sl = cv.box_window(c, r_now + 14.0)
    d = np.hypot(cv.X[sl] - c[0], cv.Y[sl] - c[1])
    land = stage.land[sl]
    elev_ok = np.clip((ev["max_elev_m"] - stage.hf.sample(stage.hf.elev, cv.X[sl], cv.Y[sl])) / 80.0, 0, 1).astype(np.float32) * land
    metro = np.clip((r_now - d) / 8.0 + 0.5, 0, 1).astype(np.float32) * elev_ok
    inner = np.clip((r_now * 0.48 - d) / 6.0 + 0.5, 0, 1).astype(np.float32) * elev_ok
    cv.over(metro, stage.color("metro_fill"), 0.58, sl)
    cv.over(inner, stage.color("metro_core"), 0.45, sl)
    cv.hatch(metro, stage.color("ink"), 0.25, 3.2, 0.7, 20.0, sl=sl)
    cv.ring(c, r_now, 1.8, stage.color("trade"), 0.88)
    cv.ring(c, r_now * 0.97, 0.9, stage.color("paper"), 0.88)
    pu = (t % 1.4) / 1.4
    cv.ring(c, r_now * (0.6 + 0.55 * pu), 1.1, stage.color("gold"), 0.78 * (1 - pu))

    for sat in ev["satellites"]:
        sc = stage.point(sat["at"])
        sk = smooth(ramp(t, sat["connect"], sat["connect"] + 1.2))
        sr = sat["radius"] * (0.45 + 0.55 * sk)
        ssl = cv.box_window(sc, sr + 8.0)
        sd = np.hypot(cv.X[ssl] - sc[0], cv.Y[ssl] - sc[1])
        scov = np.clip((sr - sd) / 5.0 + 0.5, 0, 1).astype(np.float32) * stage.land[ssl]
        cv.over(scov, stage.color("metro_fill"), 0.45 * (0.4 + 0.6 * sk), ssl)
        cv.ring(sc, sr, 1.3, stage.color("trade"), 0.82 * (0.4 + 0.6 * sk))
        ev_fx.site_icon(stage, sc, stage.color("gold") if sk > 0.4 else stage.color("trade"), ev["icon"] * 0.78)
    ev_fx.site_icon(stage, c, stage.color("gold"), ev["icon"])


def transit_network(stage, t):
    ev, cv = stage.ev, stage.canvas
    for r, pts, total in stage.radials:
        prog = smooth(ramp(t, r["start"], r["end"]))
        if prog <= 0.02:
            continue
        upto = total * prog
        cv.inked(pts, r["width"], stage.color(r["color"]), stage.color("ink"), 0.92, outline=0.45, upto=upto)
        if upto > 4.0:
            sub = ev_util.sub_path(pts, 0.0, upto)
            ev_fx.flow_dots(stage, sub, stage.color("paper"), t - r["start"], r["speed"], r["spacing"], r["width"] * 0.42, 0.94)


def skyline_growth(stage, t):
    ev = stage.ev
    k = growth_progress(stage, t)
    r0, r1 = ev["sprawl_radius"]
    wave_r = lerp(r0 * 1.1, r1 * 1.12, k)
    for x, y, dist, base_h, max_h, sz, yaw, tower in stage.blocks:
        local = smooth(ramp(wave_r - dist, -4.0, 22.0))
        h = lerp(base_h, max_h, local)
        if h <= 0.25:
            continue
        z = stage.ground(x, y) + 0.15
        poly = [(sz, sz), (-sz, sz), (-sz, -sz), (sz, -sz)]
        col = stage.color("paper") if tower else stage.color("wall_cool")
        stage.solids.prism((x, y, z), poly, h, yaw, (*col, 0.98), outline=sz * 0.16)
        if tower and local > 0.35:
            cap_col = stage.color("gold") if local > 0.8 else stage.color("trade")
            stage.solids.prism((x, y, z + h), [(sz * 0.65, sz * 0.65), (-sz * 0.65, sz * 0.65), (-sz * 0.65, -sz * 0.65), (sz * 0.65, -sz * 0.65)], h * 0.16, yaw, (*cap_col, 1.0), outline=sz * 0.12)
            if 0.2 < local < 0.85:
                stage.solids.sphere(np.array([x, y, z + h * 1.18 + 0.6]), sz * 0.55, (*stage.color("fire"), 0.95), outline=sz * 0.1)


def look(stage, t):
    ev = stage.ev
    k = growth_progress(stage, t)
    stage.wm.sun.data.energy = lerp(ev["sun_day"], ev["sun_metro"], k)
    stage.wm.sun.data.color = tuple(lerp(a, b, k) for a, b in zip(stage.color("sun_day"), stage.color("sun_metro")))
