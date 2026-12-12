import math

import numpy as np

import ev_fx
import ev_util
from ev_util import lerp, ramp, smooth


def setup(stage):
    ev, cv = stage.ev, stage.canvas
    stage.track = [stage.point(p) for p in ev["track"]]
    stage.track_len = ev_util.path_length(stage.track)
    stage.coast = stage.hf.sample(stage.hf.coast, cv.X, cv.Y).astype(np.float32)


def eye_at(stage, t):
    ev = stage.ev
    u = ramp(t, ev["move"][0], ev["move"][1])
    s = stage.track_len * (0.12 * u + 0.88 * smooth(u))
    return ev_util.along(stage.track, s), s


def draw(stage, t):
    ev = stage.ev
    ev_fx.veil(stage, ev["veil"])
    eye, s = eye_at(stage, t)
    draw_track_and_swath(stage, s, t)
    draw_city_impacts(stage, eye, t)
    draw_cyclone_2d(stage, eye, t)
    draw_cyclone_3d(stage, eye, t)


def draw_track_and_swath(stage, s, t):
    ev, cv = stage.ev, stage.canvas
    passed = ev_util.sub_path(stage.track, 0.0, max(2.0, s))
    ahead = ev_util.sub_path(stage.track, min(s, stage.track_len - 2.0), stage.track_len)
    cv.inked(passed, ev["track_width"] * 1.4, stage.color("warn"), stage.color("ink"), 0.72, outline=0.5)
    cv.line(ahead, ev["track_width"], stage.color("paper"), 0.85, dash=(8.0, 6.0), offset=-t * 14.0)


def draw_city_impacts(stage, eye, t):
    ev, cv = stage.ev, stage.canvas
    for city in ev["cities"]:
        c = stage.point(city["at"])
        dist = math.dist(eye, c)
        hit = smooth(ramp(ev["impact_radius"] - dist, -15.0, 35.0))
        if dist < ev["impact_radius"] or t > city.get("peak_t", 99.0):
            city_hit = max(hit, smooth(ramp(t, city["hit_t"], city["hit_t"] + 0.7)) * 0.75)
        else:
            city_hit = hit
        if city_hit <= 0.03:
            ev_fx.site_icon(stage, c, stage.color("paper"), ev["icon"] * 0.85)
            continue
        r = city["radius"] * (0.5 + 0.5 * city_hit)
        sl = cv.box_window(c, r + cv.px * 2)
        d = np.hypot(cv.X[sl] - c[0], cv.Y[sl] - c[1])
        cov = np.clip((r - d) / cv.px + 0.5, 0, 1).astype(np.float32)
        cv.over(cov * stage.land[sl], stage.color("warn"), 0.24 * city_hit, sl)
        surge = cov * (stage.land[sl] & (stage.coast[sl] > -18.0)).astype(np.float32)
        cv.over(surge, stage.color("storm_blue"), 0.65 * city_hit, sl)
        cv.ring(c, r, 2.6, stage.color("warn"), 0.94 * city_hit)
        pu = (t % 1.1) / 1.1
        cv.ring(c, r * (0.45 + 0.8 * pu), 1.6, stage.color("paper"), 0.85 * (1 - pu) * city_hit)
        ev_fx.site_icon(stage, c, stage.color("warn"), ev["icon"])
        if city_hit > 0.55:
            ev_fx.cross(stage, c, ev["icon"] * 0.65, stage.color("paper"), 1.3, city_hit)


def draw_cyclone_2d(stage, eye, t):
    ev, cv = stage.ev, stage.canvas
    r_out = ev["outer_radius"]
    r_eye = ev["eye_radius"]
    sl = cv.box_window(eye, r_out + cv.px * 4)
    dx = cv.X[sl] - eye[0]
    dy = cv.Y[sl] - eye[1]
    r = np.hypot(dx, dy)
    theta = np.arctan2(dy, dx)
    env = np.clip((r_out - r) / (r_out * 0.38), 0, 1) * np.clip((r - r_eye * 0.85) / (r_eye * 0.65), 0, 1)
    spin = theta + t * ev["spin_speed"] - ev["spiral_twist"] * np.log1p(r / max(r_eye, 1.0))
    arms = (0.5 + 0.5 * np.cos(ev["arms"] * spin)) ** 1.35
    eyewall = np.exp(-((r - r_eye * 1.45) / (r_eye * 0.65)) ** 2)
    storm = np.clip(env * (0.35 + 0.65 * arms) + eyewall * 0.65, 0, 1).astype(np.float32)

    cv.over(storm, stage.color("storm_blue"), 0.62, sl)
    cv.hatch(storm, stage.color("ink_blue"), 0.56, 5.5, 1.8, 35.0, offset=t * 16.0, sl=sl)
    cloud = np.clip(env * arms * 0.85 + eyewall * 0.85, 0, 1).astype(np.float32)
    cv.over(cloud, stage.color("paper"), 0.54, sl)

    cv.ring(eye, r_out * 0.92, 2.4, stage.color("warn"), 0.88)
    cv.ring(eye, r_eye * 1.45, 2.8, stage.color("warn"), 0.96)
    cv.ring(eye, r_eye * 1.15, 1.8, stage.color("paper"), 0.96)
    gale_pts = [(eye[0] + r_out * 0.72 * math.cos(a), eye[1] + r_out * 0.72 * math.sin(a)) for a in np.linspace(0, 2 * math.pi, 64)]
    cv.line(gale_pts, 2.0, stage.color("paper"), 0.82, dash=(10.0, 8.0), offset=t * 26.0)


def draw_cyclone_3d(stage, eye, t):
    ev = stage.ev
    r_eye = ev["eye_radius"]
    r_out = ev["outer_radius"]
    base_z = stage.ground(*eye) + ev["cloud_alt"]
    n_arms = ev["arms"]
    segs = ev["arm_puffs"]
    for a_idx in range(n_arms):
        base_ang = a_idx * (2 * math.pi / n_arms) - t * ev["spin_speed"]
        pts, rads, cols = [], [], []
        for j in range(segs):
            f = j / max(1, segs - 1)
            rr = lerp(r_eye * 1.35, r_out * 0.9, f)
            ang = base_ang + ev["spiral_twist"] * math.log1p(rr / max(r_eye, 1.0))
            pts.append((eye[0] + rr * math.cos(ang), eye[1] + rr * math.sin(ang), base_z + 5.0 * (1 - f)))
            rads.append(lerp(r_eye * 0.24, r_eye * 0.08, f))
            cols.append((*stage.color("paper"), 0.88 * (1.0 - 0.65 * f)))
        stage.solids.tube(np.array(pts, float), np.array(rads, float), np.array(cols, float), outline=r_eye * 0.04)
