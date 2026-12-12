import math

import numpy as np

import ev_fx
import ev_util
from ev_util import lerp, ramp, smooth


def bus_points(stage, silo_xy, aim_xy, peak, u, samples=32):
    count = max(2, int(samples * max(u, 0.02)))
    return np.array([ev_util.arc_point(silo_xy, aim_xy, peak, u * i / (count - 1), stage.ground) for i in range(count)])


def mirv_points(stage, split_pos, tgt_xy, peak, v, samples=26):
    count = max(2, int(samples * max(v, 0.02)))
    p0 = np.asarray(split_pos, float)
    p2 = np.array([tgt_xy[0], tgt_xy[1], stage.ground(*tgt_xy)], float)
    p1 = np.array([lerp(p0[0], p2[0], 0.42), lerp(p0[1], p2[1], 0.42), max(p0[2], p2[2]) + peak * 0.22], float)
    out = []
    for i in range(count):
        s = v * i / (count - 1)
        out.append(((1 - s) ** 2) * p0 + 2 * s * (1 - s) * p1 + (s ** 2) * p2)
    return np.array(out, float)


def draw_launch_site(stage, pos, color, kind, t, launch_t):
    ev = stage.ev
    r = ev["icon"]
    if kind == "sub":
        ring_u = (t % 1.4) / 1.4
        if t >= launch_t - 0.6:
            stage.canvas.ring(pos, r * (0.8 + 1.8 * ring_u), r * 0.16, color, 0.75 * (1 - ring_u))
        ev_fx.site_icon(stage, pos, color, r * 0.85)
        stage.solids.prism((*pos, stage.ground(*pos) + 5.0), [(r * 1.1, 0), (r * 0.2, r * 0.55), (-r * 1.1, r * 0.35), (-r * 1.1, -r * 0.35), (r * 0.2, -r * 0.55)], r * 0.6, 0.2, (*color, 1.0), outline=r * 0.12)
        return
    ev_fx.site_icon(stage, pos, color, r)
    stage.solids.prism((*pos, stage.ground(*pos) + 5.0), [(r * 0.75, 0), (-r * 0.65, r * 0.55), (-r * 0.65, -r * 0.55)], r * 0.85, 1.57, (*color, 1.0), outline=r * 0.14)


def draw_strike(stage, strike, t):
    ev, cv = stage.ev, stage.canvas
    col = stage.color(strike["color"])
    silo = stage.point(strike["silo"])
    targets = [dict(w, xy=stage.point(w["at"])) for w in strike["targets"]]
    aim = (sum(w["xy"][0] for w in targets) / len(targets), sum(w["xy"][1] for w in targets) / len(targets))
    draw_launch_site(stage, silo, col, strike.get("kind", "silo"), t, strike["launch"])
    for w in targets:
        if t < w["impact"]:
            ev_fx.site_icon(stage, w["xy"], stage.color("paper"), ev["icon"] * 0.72, 0.88)

    u = ramp(t, strike["launch"], strike["split"])
    last_impact = max(w["impact"] for w in targets)
    bus_fade = 1.0 - smooth(ramp(t, strike["split"] + 0.4, last_impact + 0.4))
    if u > 0 and bus_fade > 0.01:
        pts = bus_points(stage, silo, aim, strike["peak"], u * strike["split_u"])
        ev_fx.trail_tube(stage, pts, ev["bus_width"], col, 18, bus_fade)
        cv.line(pts[:, :2], ev["bus_width"] * 0.65, stage.color("ink"), 0.45 * bus_fade, dash=(ev["bus_width"] * 1.4, ev["bus_width"] * 1.4))
        if u < 1.0:
            ev_fx.sphere_marker(stage, pts[-1], stage.color("paper"), ev["bus_width"] * 1.55, 1.0, ev["bus_width"] * 0.45)

    split_pos = ev_util.arc_point(silo, aim, strike["peak"], strike["split_u"], stage.ground)
    split_age = t - strike["split"]
    if 0 <= split_age < 0.75:
        ev_fx.sky_burst(stage, split_pos, split_age, ev["bus_width"] * 3.8, 0.75)

    for w in targets:
        v = ramp(t, strike["split"], w["impact"])
        fade = 1.0 - smooth(ramp(t, w["impact"], w["impact"] + 1.0))
        if v > 0 and fade > 0.01:
            m_pts = mirv_points(stage, split_pos, w["xy"], strike["peak"], v)
            ev_fx.trail_tube(stage, m_pts, ev["mirv_width"], stage.color("fire") if strike["color"] == "side_a" else col, 14, fade)
            cv.line(m_pts[:, :2], ev["mirv_width"] * 0.6, stage.color("ink"), 0.38 * fade, dash=(ev["mirv_width"] * 1.2, ev["mirv_width"] * 1.4))
            if v < 1.0:
                ev_fx.sphere_marker(stage, m_pts[-1], stage.color("paper"), ev["mirv_width"] * 1.7, 1.0, ev["mirv_width"] * 0.45)


def draw_detonation(stage, w, t):
    ev, cv = stage.ev, stage.canvas
    age = t - w["impact"]
    if age < 0:
        return
    c = stage.point(w["at"])
    k = smooth(ramp(age, 0.15, 0.9))
    d = np.hypot(cv.X - c[0], cv.Y - c[1])
    sl = cv.box_window(c, ev["ruin_radius"] + cv.px * 2)
    ds = d[sl]
    ruin_cov = np.clip((ev["ruin_radius"] * k - ds) / cv.px + 0.5, 0, 1).astype(np.float32)
    cv.over(ruin_cov, stage.color("ruin"), 0.72, sl)
    cv.hatch(ruin_cov, stage.color("ink"), 0.72, ev["ruin_radius"] * 0.16, ev["ruin_radius"] * 0.055, 45.0, sl=sl)
    core_cov = np.clip((ev["ruin_radius"] * 0.42 * k - ds) / cv.px + 0.5, 0, 1).astype(np.float32)
    cv.over(core_cov, stage.color("dark"), 0.85, sl)

    su = ramp(age, 0.02, ev["shock_time"])
    if 0 < su < 1:
        r = ev["shock_radius"] * math.sqrt(su)
        fade = (1.0 - su) ** 0.7
        cv.ring(c, r, ev["mirv_width"] * 0.9, stage.color("ink"), 0.85 * fade)
        cv.ring(c, r, ev["mirv_width"] * 0.55, stage.color("paper"), 0.96 * fade)
        cv.ring(c, r * 0.78, ev["mirv_width"] * 0.38, stage.color("fire"), 0.75 * fade)

    flash_u = 1.0 - smooth(ramp(age, 0.0, ev["flash_time"]))
    if flash_u > 0:
        fr = ev["shock_radius"] * 0.95 * (0.35 + 0.65 * (1 - flash_u))
        fsl = cv.box_window(c, fr + cv.px * 2)
        fds = np.hypot(cv.X[fsl] - c[0], cv.Y[fsl] - c[1])
        halo = np.clip(1.0 - fds / max(fr, 1.0), 0, 1).astype(np.float32) ** 1.6
        core = np.clip(1.0 - fds / max(fr * 0.45, 1.0), 0, 1).astype(np.float32)
        cv.over(halo, stage.color("fire"), 0.85 * flash_u, fsl)
        cv.over(core, stage.color("paper"), 0.98 * flash_u, fsl)

    rise = smooth(ramp(age, 0.0, ev["rise_time"]))
    cfade = 1.0 - smooth(ramp(age, *ev["cloud_fade"]))
    if rise > 0 and cfade > 0:
        g = stage.ground(*c)
        h = ev["stem_height"] * rise
        rc = ev["cap_radius"] * (0.32 + 0.68 * rise)
        ink = rc * 0.08
        s = stage.solids
        s.sphere(np.array([c[0], c[1], g + 18.0]), (rc * 0.9, rc * 0.9, rc * 0.14), (*stage.color("ash"), 0.82 * cfade), outline=ink)
        s.frustum((c[0], c[1], g + 10.0), rc * 0.28, rc * 0.17, h, (*stage.color("ash"), cfade), outline=ink)
        top = np.array([c[0], c[1], g + 10.0 + h])
        for dz, sc, col in ((-0.05, 0.82, "ash"), (0.28, 1.0, "fire"), (0.65, 0.68, "paper")):
            s.sphere(top + (0, 0, rc * dz), (rc * sc, rc * sc, rc * 0.36 * sc), (*stage.color(col), cfade), outline=ink)


def draw_fallout(stage, w, t):
    ev, cv = stage.ev, stage.canvas
    age = t - w["impact"]
    if age <= ev["plume_start"]:
        return
    c = stage.point(w["at"])
    length = ev["plume_length"] * smooth(ramp(age, ev["plume_start"], ev["plume_end"]))
    if length <= 10:
        return
    d = np.array(ev["wind"], float)
    d /= np.hypot(*d)
    pad = ev["plume_length"] + ev["plume_width"]
    sl = cv.window(c[0] - pad, c[0] + pad, c[1] - pad, c[1] + pad)
    px, py = cv.X[sl] - c[0], cv.Y[sl] - c[1]
    s, n = px * d[0] + py * d[1], px * d[1] - py * d[0]
    half = ev["plume_width"] * (0.14 + 0.86 * np.clip(s / ev["plume_length"], 0, 1) ** 0.6)
    inside = ((s > 0) & (s < length) & (np.abs(n) < half)).astype(np.float32)
    soft = cv.blur(inside, ev["plume_width"] * 0.12)
    dens = np.clip(1.0 - s / ev["plume_length"] * 0.55, 0.3, 1.0)
    cv.over(soft, stage.color("fallout"), 0.34, sl)
    cv.hatch(soft * dens, stage.color("fallout"), 0.85, ev["plume_width"] * 0.25, ev["plume_width"] * 0.1, 35.0, sl=sl)


def screen_flash(stage, t):
    ev = stage.ev
    peak = 0.0
    for strike in stage.ev["strikes"]:
        for w in strike["targets"]:
            age = t - w["impact"]
            if 0 <= age < ev["flash_time"]:
                peak = max(peak, (1.0 - smooth(ramp(age, 0.0, ev["flash_time"]))) ** 1.6)
    if peak > 0.01:
        ev_fx.veil(stage, ev["flash_veil"] * peak, "paper")


def night_lights(stage, t):
    ev, cv = stage.ev, stage.canvas
    lit = np.ones(cv.X.shape, np.float32)
    for strike in ev["strikes"]:
        for w in strike["targets"]:
            age = t - w["impact"]
            if age > 0:
                c = stage.point(w["at"])
                reach = ev["blackout_radius"] * smooth(ramp(age, 0.0, ev["blackout_time"]))
                lit *= (np.hypot(cv.X - c[0], cv.Y - c[1]) > reach).astype(np.float32)
    stage.lights.paint(stage, lit)


def draw(stage, t):
    ev = stage.ev
    ev_fx.veil(stage, ev["veil"])
    if stage.lights:
        night_lights(stage, t)
    for strike in ev["strikes"]:
        for w in strike["targets"]:
            draw_fallout(stage, w, t)
    for strike in ev["strikes"]:
        draw_strike(stage, strike, t)
    for strike in ev["strikes"]:
        for w in strike["targets"]:
            draw_detonation(stage, w, t)
    screen_flash(stage, t)
