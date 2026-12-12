import math

import numpy as np

import ev_fx
import ev_util
from ev_util import lerp, ramp, smooth


def setup(stage):
    cv, hf = stage.canvas, stage.hf
    stage.elev = hf.sample(hf.elev, cv.X, cv.Y).astype(np.float32)
    stage.coast = hf.sample(hf.coast, cv.X, cv.Y).astype(np.float32)
    stage.urban = hf.sample(hf.urban, cv.X, cv.Y).astype(np.float32)
    epi = stage.point(stage.ev["epicenter"])
    stage.epi_dist = np.hypot(cv.X - epi[0], cv.Y - epi[1]).astype(np.float32)
    south_y = stage.point([stage.ev["epicenter"][0], stage.ev["south_lat"]])[1]
    low = (stage.elev > 0.0) & (stage.elev < stage.ev["max_elev_m"]) & (cv.Y < south_y)
    stage.inundation_dist = np.where(low, np.maximum(0.0, -stage.coast), 1e6).astype(np.float32)


def draw(stage, t):
    ev = stage.ev
    ev_fx.veil(stage, ev["veil"])
    draw_fault_and_seismic(stage, t)
    draw_tsunami_wave(stage, t)
    draw_coastal_impact(stage, t)


def draw_fault_and_seismic(stage, t):
    ev, cv = stage.ev, stage.canvas
    epi = stage.point(ev["epicenter"])
    fault = [stage.point(p) for p in ev["fault"]]
    rup_u = smooth(ramp(t, ev["quake_start"], ev["quake_start"] + 0.7))
    fade = 1.0 - 0.55 * smooth(ramp(t, ev["quake_end"], ev["quake_end"] + 1.2))
    if rup_u > 0.01:
        cv.inked(fault, 3.0, stage.color("fire"), stage.color("ink"), 0.9 * rup_u * fade, outline=0.6, upto=ev_util.path_length(fault) * rup_u)
        ev_fx.site_icon(stage, epi, stage.color("warn"), ev["icon"] * 0.95, fade)
        ev_fx.cross(stage, epi, ev["icon"] * 0.75, stage.color("paper"), 1.4, fade)

    for i in range(ev["seismic_waves"]):
        wt = ev["quake_start"] + i * ev["seismic_step"]
        age = t - wt
        if 0 <= age < ev["seismic_life"]:
            u = age / ev["seismic_life"]
            r = ev["seismic_max_r"] * u
            a = (1.0 - u) ** 0.75 * 0.92
            col = stage.color("paper") if i % 2 == 0 else stage.color("fire")
            cv.ring(epi, r, 2.2, stage.color("ink"), a * 0.65)
            cv.ring(epi, r, 1.3, col, a)

    for city in ev["quake_cities"]:
        c = stage.point(city["at"])
        hit_t = ev["quake_start"] + math.dist(epi, c) / (ev["seismic_max_r"] / ev["seismic_life"])
        ev_fx.site_icon(stage, c, stage.color("warn") if t >= hit_t else stage.color("paper"), ev["icon"] * 0.8)
        shake = 1.0 - smooth(ramp(t, hit_t, hit_t + 1.4))
        if t >= hit_t and shake > 0.02:
            pu = ((t - hit_t) % 0.6) / 0.6
            cv.ring(c, ev["icon"] * (1.2 + 2.4 * pu), 1.4, stage.color("fire"), shake * (1.0 - pu))


def wave_front_radius(stage, t):
    ev = stage.ev
    u = ramp(t, ev["wave_start"], ev["wave_end"])
    return lerp(ev["wave_r0"], ev["wave_r1"], u ** 0.92)


def draw_tsunami_wave(stage, t):
    ev, cv = stage.ev, stage.canvas
    if t < ev["wave_start"]:
        return
    epi = stage.point(ev["epicenter"])
    r = wave_front_radius(stage, t)
    fade = 1.0 - smooth(ramp(t, ev["wave_end"] - 0.6, ev["wave_end"] + 0.4))
    if fade <= 0.02:
        return
    sea = (~stage.land).astype(np.float32)
    north_mask = np.clip((cv.Y - (epi[1] - 25.0)) / 30.0, 0, 1).astype(np.float32)
    band_w = ev["wave_width"]
    crest = np.exp(-((stage.epi_dist - r) / (band_w * 0.28)) ** 2) * sea * north_mask
    body = np.clip((r - stage.epi_dist) / (band_w * 0.4) + 0.5, 0, 1) * np.clip((stage.epi_dist - (r - band_w)) / (band_w * 0.5), 0, 1) * sea * north_mask
    cv.flat(body.astype(np.float32), stage.color("ink_blue"), 0.58 * fade)
    cv.flat(body.astype(np.float32), stage.color("sea_wave"), 0.52 * fade)
    cv.hatch(body.astype(np.float32), stage.color("paper"), 0.42 * fade, 4.5, 1.3, 0.0)
    cv.flat(crest.astype(np.float32), stage.color("paper"), 0.92 * fade)

    angs = np.linspace(math.radians(22), math.radians(158), 44)
    runs, cur = [], []
    for a in angs:
        x, y = epi[0] + r * math.cos(a), epi[1] + r * math.sin(a)
        if stage.hf.inside(x, y) and stage.hf.elev_at(x, y) <= 5.0:
            cur.append((x, y, max(0.0, stage.ground(x, y)) + ev["wave_height"] * fade))
        elif len(cur) >= 3:
            runs.append(cur)
            cur = []
        else:
            cur = []
    if len(cur) >= 3:
        runs.append(cur)
    for arc in runs:
        pts = np.array(arc, float)
        n = len(pts)
        cols = np.array([(*stage.color("paper"), 0.9 * fade * math.sin(math.pi * i / (n - 1))) for i in range(n)])
        stage.solids.tube(pts, np.full(n, 2.2), cols, outline=0.65)


def draw_coastal_impact(stage, t):
    ev, cv = stage.ev, stage.canvas
    if t < ev["impact_start"]:
        return
    epi = stage.point(ev["epicenter"])
    r = wave_front_radius(stage, t)
    surge = smooth(ramp(t, ev["impact_start"], ev["impact_peak"]))
    reach = ev["inundation_km"] * surge
    wet = np.clip((reach - stage.inundation_dist) / 3.0 + 0.5, 0, 1).astype(np.float32) * np.clip((r - stage.epi_dist + 12.0) / 14.0, 0, 1).astype(np.float32)
    cv.flat(wet, stage.color("sea_wave"), 0.72)
    cv.flat(wet, stage.color("mud"), 0.32)
    cv.hatch(wet, stage.color("ink_blue"), 0.55, 3.2, 1.0, 15.0)
    rim = np.clip(wet * (1.0 - wet) * 4.5, 0, 1).astype(np.float32)
    cv.flat(rim, stage.color("paper"), 0.88)

    for hit in ev["coastal_hits"]:
        k = smooth(ramp(t, hit["time"], hit["time"] + 0.8))
        if k <= 0.02:
            continue
        c = stage.point(hit["at"])
        cv.ring(c, hit["radius"] * k, 1.6, stage.color("warn"), 0.9 * k)
        pu = ((t - hit["time"]) % 1.2) / 1.2
        cv.ring(c, hit["radius"] * (0.4 + 0.8 * pu), 1.0, stage.color("paper"), 0.8 * (1 - pu) * k)
        ev_fx.site_icon(stage, c, stage.color("warn"), ev["icon"] * 0.9)
        ev_fx.rising_smoke(stage, c, t - hit["time"], 3, 2.5, 10.0, life=2.2)
        to = (c[0] + hit["retreat"][0], c[1] + hit["retreat"][1])
        cv.arrow([c, to], min(1.0, k * 1.2), 2.4, stage.color("warn"), stage.color("ink"), 0.92 * k, head=6.5)
