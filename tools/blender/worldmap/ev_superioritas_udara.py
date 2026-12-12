import math

import numpy as np

import ev_fx
import ev_util
from ev_front import Territory
from ev_util import lerp, ramp, smooth


def setup(stage):
    stage.territory = Territory(stage, stage.ev["territory"])


def draw(stage, t):
    ev = stage.ev
    ev_fx.veil(stage, ev["veil"])
    stage.territory.paint(t)
    radars(stage, t)
    patrol_zone(stage, t)
    bases(stage, t)
    dogfight(stage, t)
    cap_patrol(stage, t)


def bases(stage, t):
    ev = stage.ev
    a = stage.point(ev["base_a"])
    b = stage.point(ev["base_b"])
    ev_fx.site_icon(stage, a, stage.color("side_a"), ev["icon"])
    b_dead = smooth(ramp(t, ev["shift"][0], ev["shift"][1]))
    ev_fx.site_icon(stage, b, stage.color("dark") if b_dead > 0.6 else stage.color("side_b"), ev["icon"])
    if b_dead > 0.5:
        ev_fx.cross(stage, b, ev["icon"] * 0.85, stage.color("warn"), 1.3, b_dead)


def radars(stage, t):
    ev, cv = stage.ev, stage.canvas
    shift = smooth(ramp(t, ev["shift"][0], ev["shift"][1]))
    a, b = stage.point(ev["base_a"]), stage.point(ev["base_b"])
    b_alpha = 1.0 - shift * 0.85
    if b_alpha > 0.08:
        radar_dish(stage, b, ev["radar_b"] * (1.0 - 0.3 * shift), t, stage.color("side_b"), b_alpha, -1.0)
    r_a = lerp(ev["radar_a"][0], ev["radar_a"][1], shift)
    radar_dish(stage, a, r_a, t, stage.color("side_a"), 0.9, 1.0)


def radar_dish(stage, c, radius, t, color, alpha, spin):
    cv = stage.canvas
    cv.ring(c, radius, 0.9, color, 0.75 * alpha)
    cv.ring(c, radius * 0.55, 0.5, color, 0.45 * alpha)
    ang = t * ev_speed(stage) * spin
    tip = (c[0] + radius * math.cos(ang), c[1] + radius * math.sin(ang))
    cv.line([c, tip], 1.1, color, 0.85 * alpha)
    wedge = np.hypot(cv.X - c[0], cv.Y - c[1])
    theta = np.arctan2(cv.Y - c[1], cv.X - c[0])
    diff = (ang - theta) % (2 * math.pi) if spin > 0 else (theta - ang) % (2 * math.pi)
    cov = ((wedge < radius) & (diff < 0.75)).astype(np.float32) * np.clip(1.0 - diff / 0.75, 0, 1)
    cv.flat(cov, color, 0.22 * alpha)


def ev_speed(stage):
    return stage.ev["sweep_speed"]


def patrol_zone(stage, t):
    ev, cv = stage.ev, stage.canvas
    k = smooth(ramp(t, ev["shift"][0] + 0.4, ev["shift"][1] + 0.6))
    if k <= 0.01:
        return
    c = stage.point(ev["air_centre"])
    r = ev["air_radius"] * k
    cover = np.clip((r - np.hypot(cv.X - c[0], cv.Y - c[1])) / cv.px + 0.5, 0, 1).astype(np.float32)
    cv.flat(cover, stage.color("side_a"), 0.14 * k)
    cv.ring(c, r, 1.2, stage.color("side_a"), 0.85 * k)
    cv.line([(c[0] + r * 0.88 * math.cos(a), c[1] + r * 0.88 * math.sin(a)) for a in np.linspace(0, 6.3, 48)], 0.6, stage.color("ink"), 0.55 * k, dash=(2.5, 2.5), offset=-t * 7)
    for i in range(3):
        y = c[1] - 4.5 + i * 4.5
        cv.inked([(c[0] - 7.5, y - 3.2), (c[0], y + 1.6), (c[0] + 7.5, y - 3.2)], 2.2, stage.color("side_a"), stage.color("ink"), 0.95 * k, outline=0.45)


def fighter_mesh(stage, pos, yaw, color, alpha, scale):
    poly = [(2.2 * scale, 0), (0.3 * scale, 0.5 * scale), (-1.4 * scale, 1.8 * scale), (-1.1 * scale, 0.35 * scale), (-1.8 * scale, 0.55 * scale), (-1.8 * scale, -0.55 * scale), (-1.1 * scale, -0.35 * scale), (-1.4 * scale, -1.8 * scale), (0.3 * scale, -0.5 * scale)]
    stage.solids.prism(pos, poly, 0.55 * scale, yaw, (*color, alpha), outline=0.35 * scale)
    stage.canvas.disc((pos[0], pos[1]), 1.3 * scale, stage.color("ink"), 0.3 * alpha)


def trail_curve(stage, pts, color, width, alpha):
    if len(pts) < 2:
        return
    stage.canvas.line([tuple(p[:2]) for p in pts], width, color, alpha, dash=(2.2, 1.4))


def orbit_pt(c, rx, ry, ang, phase, alt, stage):
    x = c[0] + rx * math.cos(ang + phase)
    y = c[1] + ry * math.sin(ang * 1.3 + phase)
    return (x, y, stage.ground(x, y) + alt)


def dogfight(stage, t):
    ev = stage.ev
    c = stage.point(ev["air_centre"])
    for f in ev["dogfight_b"]:
        die = f["down"]
        if t < die + 0.5:
            fade = 1.0 - smooth(ramp(t, die - 0.15, die + 0.35))
            pts = [orbit_pt(c, f["rx"], f["ry"], ev["dogfight_speed"] * (t - 0.06 * s), f["phase"], ev["fighter_alt"], stage) for s in range(10, -1, -1)]
            trail_curve(stage, pts, stage.color("side_b"), 0.9, 0.65 * fade)
            p, q = pts[-1], pts[-2]
            yaw = math.atan2(p[1] - q[1], p[0] - q[0])
            if t < die:
                fighter_mesh(stage, p, yaw, stage.color("side_b"), fade, ev["plane_scale"])
        ev_fx.sky_burst(stage, orbit_pt(c, f["rx"], f["ry"], ev["dogfight_speed"] * die, f["phase"], ev["fighter_alt"], stage), t - die, ev["burst_radius"], 1.0)
        if t >= die:
            down_p = orbit_pt(c, f["rx"], f["ry"], ev["dogfight_speed"] * die, f["phase"], ev["fighter_alt"], stage)
            ev_fx.rising_smoke(stage, (down_p[0], down_p[1]), t - die, 3, 2.2, 10.0, life=2.2)
    for f in ev["dogfight_a"]:
        end_fade = 1.0 - smooth(ramp(t, ev["shift"][1], ev["shift"][1] + 0.8))
        if end_fade <= 0.02:
            continue
        pts = [orbit_pt(c, f["rx"], f["ry"], ev["dogfight_speed"] * (t - 0.06 * s), f["phase"], ev["fighter_alt"] + 1.5, stage) for s in range(12, -1, -1)]
        trail_curve(stage, pts, stage.color("side_a"), 1.0, 0.7 * end_fade)
        p, q = pts[-1], pts[-2]
        fighter_mesh(stage, p, math.atan2(p[1] - q[1], p[0] - q[0]), stage.color("side_a"), end_fade, ev["plane_scale"])


def cap_patrol(stage, t):
    ev = stage.ev
    fade = smooth(ramp(t, ev["shift"][0] + 0.5, ev["shift"][1] + 0.5))
    if fade <= 0.02:
        return
    c = stage.point(ev["air_centre"])
    r = ev["air_radius"] * 0.78
    for i in range(ev["cap_count"]):
        phase = i * 2 * math.pi / ev["cap_count"]
        pts = []
        for s in range(14, -1, -1):
            a = (t - 0.05 * s) * ev["cap_speed"] + phase
            x, y = c[0] + r * math.cos(a), c[1] + r * math.sin(a)
            pts.append((x, y, stage.ground(x, y) + ev["fighter_alt"] + 2.0))
        trail_curve(stage, pts, stage.color("paper"), 0.85, 0.7 * fade)
        p, q = pts[-1], pts[-2]
        fighter_mesh(stage, p, math.atan2(p[1] - q[1], p[0] - q[0]), stage.color("side_a"), fade, ev["plane_scale"])
