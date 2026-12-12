import math

import numpy as np

import ev_fx
import ev_util
from ev_util import lerp, ramp, smooth


def setup(stage):
    ev, cv = stage.ev, stage.canvas
    stage.urban = stage.hf.sample(stage.hf.urban, cv.X, cv.Y).astype(np.float32)
    stage.supply = [stage.point(p) for p in ev["supply"]["path"]]
    stage.supply_len = ev_util.path_length(stage.supply)


def ring_radius(stage, t):
    ev = stage.ev
    shrink = smooth(ramp(t, ev["tighten"][0], ev["tighten"][1]))
    return lerp(ev["ring_start"], ev["ring_end"], shrink)


def draw(stage, t):
    ev = stage.ev
    ev_fx.veil(stage, ev["veil"])
    c = stage.point(ev["city"])
    draw_ruins(stage, c, t)
    draw_siege_ring(stage, c, t)
    draw_supply(stage, t)
    draw_arrows(stage, t)
    draw_batteries_and_shells(stage, c, t)
    ev_fx.site_icon(stage, c, stage.color("side_b"), ev["icon"])


def draw_ruins(stage, c, t):
    ev, cv = stage.ev, stage.canvas
    k = smooth(ramp(t, ev["bombard_start"], ev["duration"] - 0.5))
    if k <= 0.01:
        return
    r = ev["city_ruin"] * k
    sl = cv.box_window(c, r + cv.px * 2)
    d = np.hypot(cv.X[sl] - c[0], cv.Y[sl] - c[1])
    cov = np.clip((r - d) / cv.px + 0.5, 0, 1).astype(np.float32) * np.clip(stage.urban[sl] * 3.0 + 0.35, 0, 1)
    cv.over(cov, stage.color("ruin"), 0.58, sl)
    cv.hatch(cov, stage.color("ink"), 0.72, 1.4, 0.45, 45.0, sl=sl)


def draw_siege_ring(stage, c, t):
    ev, cv = stage.ev, stage.canvas
    form = smooth(ramp(t, ev["ring_form"][0], ev["ring_form"][1]))
    if form <= 0.02:
        return
    r = ring_radius(stage, t)
    band = ev["ring_band"]
    sl = cv.box_window(c, r + band + cv.px * 2)
    d = np.hypot(cv.X[sl] - c[0], cv.Y[sl] - c[1])
    land = stage.land[sl]
    inner = np.clip((r - d) / cv.px + 0.5, 0, 1).astype(np.float32) * land
    cv.over(inner, stage.color("side_b"), 0.22 * form, sl)
    outer = (np.clip((r + band - d) / cv.px + 0.5, 0, 1) * np.clip((d - r) / cv.px + 0.5, 0, 1)).astype(np.float32) * land
    cv.over(outer, stage.color("side_a"), 0.30 * form, sl)
    cv.hatch(outer, stage.color("side_a"), 0.72 * form, 2.2, 0.85, 45.0, sl=sl)
    arc_ang = np.linspace(0, 2 * math.pi, 72)
    ring_pts = [(c[0] + r * math.cos(a), c[1] + r * math.sin(a)) for a in arc_ang]
    cv.inked(ring_pts, 0.85, stage.color("side_a"), stage.color("ink"), 0.92 * form, outline=0.25, dash=(2.6, 1.8), offset=t * 2.5)
    cv.ring(c, r * 0.94, 0.45, stage.color("paper"), 0.82 * form)


def draw_supply(stage, t):
    cfg, cv = stage.ev["supply"], stage.canvas
    cut_s = stage.supply_len * cfg["cut_at"]
    cut_u = smooth(ramp(t, cfg["cut_time"], cfg["cut_time"] + 0.45))
    if cut_u < 0.98:
        cv.inked(stage.supply, cfg["width"], stage.color("side_b"), stage.color("ink"), 0.92 * (1 - cut_u), outline=0.28)
        ev_fx.flow_dots(stage, stage.supply, stage.color("paper"), t, cfg["speed"], cfg["spacing"], cfg["width"] * 0.48, 0.95 * (1 - cut_u))
    if cut_u > 0.02:
        near = ev_util.sub_path(stage.supply, 0, cut_s - cfg["gap"])
        far = ev_util.sub_path(stage.supply, cut_s + cfg["gap"], stage.supply_len)
        for part in (near, far):
            cv.line(part, cfg["width"] * 0.85, stage.color("warn"), 0.9 * cut_u, dash=(2.4, 2.0))
        cut_pt = ev_util.along(stage.supply, cut_s)
        ev_fx.cross(stage, cut_pt, cfg["cross"], stage.color("warn"), cfg["width"] * 0.85, cut_u)
        pulse_u = ((t - cfg["cut_time"]) % 1.3) / 1.3
        cv.ring(cut_pt, cfg["cross"] * (0.9 + 1.5 * pulse_u), cfg["width"] * 0.45, stage.color("warn"), 0.85 * (1 - pulse_u) * cut_u)


def draw_arrows(stage, t):
    for a in stage.ev["arrows"]:
        pts = ev_util.bulge(stage.point(a["from"]), stage.point(a["to"]), a["bend"])
        k = smooth(ramp(t, a["start"], a["end"])) * (1.0 - smooth(ramp(t, a["end"] + 0.25, a["end"] + 1.0)))
        if k > 0.02:
            stage.canvas.arrow(pts, smooth(ramp(t, a["start"], a["end"])), a["width"], stage.color("side_a"), stage.color("ink"), k, head=a["width"] * 2.5)


def draw_batteries_and_shells(stage, c, t):
    ev = stage.ev
    appear = smooth(ramp(t, ev["ring_form"][0] + 0.2, ev["ring_form"][1] + 0.2))
    r = ring_radius(stage, t) + ev["ring_band"] * 0.38
    n = ev["batteries"]
    positions = []
    for i in range(n):
        ang = ev["angle_offset"] + i * (2 * math.pi / n)
        p = (c[0] + r * math.cos(ang), c[1] + r * math.sin(ang))
        positions.append((p, ang + math.pi))
        if appear > 0.05 and stage.hf.elev_at(*p) > 0:
            ev_fx.token(stage, p, stage.color("side_a"), size=ev["token_size"] * appear, height=ev["token_height"] * appear, yaw=ang + math.pi, alpha=appear)

    for s in ev["shells"]:
        p, _ = positions[s["battery"] % n]
        tgt = (c[0] + s["dx"], c[1] + s["dy"])
        u = ramp(t, s["time"], s["time"] + s["flight"])
        end = s["time"] + s["flight"]
        alive = 1.0 - smooth(ramp(t, end, end + 0.7))
        if u > 0 and alive > 0.01:
            ev_fx.flight(stage, p, tgt, ev["shell_peak"], min(u, 1.0), stage.color("fire"), ev["shell_width"], fade_pts=10, track_alpha=0.25, trail_fade=alive, head=u < 1.0)
        age = t - end
        ev_fx.blast(stage, tgt, age, s["radius"], 0.85)
        if age >= 0:
            ev_fx.rising_smoke(stage, tgt, age, 3, s["radius"] * 0.45, s["radius"] * 2.2, life=2.2)
