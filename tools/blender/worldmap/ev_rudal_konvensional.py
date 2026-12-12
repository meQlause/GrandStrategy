import numpy as np

import ev_fx
import ev_util
from ev_util import pulse, ramp, smooth


def draw(stage, t):
    ev, cv = stage.ev, stage.canvas
    ev_fx.veil(stage, ev["veil"])
    launcher, defence, target = (stage.point(ev[k]) for k in ("launcher", "defence", "target"))
    ruins(stage, target, t)
    sites(stage, launcher, defence, target, t)
    for shot in ev["missiles"]:
        missile(stage, launcher, target, shot, t)
    for shot in ev["interceptors"]:
        interceptor(stage, defence, launcher, target, shot, t)


def sites(stage, launcher, defence, target, t):
    cv, ev = stage.canvas, stage.ev
    ev_fx.site_icon(stage, launcher, stage.color("side_a"), ev["icon"])
    ev_fx.site_icon(stage, defence, stage.color("side_b"), ev["icon"])
    stage.solids.prism((*launcher, stage.ground(*launcher)), [(1, 0), (-1, 0.5), (-1, -0.5)], ev["icon"] * 0.8, 3.14, (*stage.color("side_a"), 1), outline=0.4)
    cv.ring(defence, ev["defence_range"], 0.5, stage.color("side_b"), 0.6)
    cv.ring(defence, ev["defence_range"] * (0.4 + 0.6 * (t % 1.5) / 1.5), 0.4, stage.color("side_b"), 0.5 * (1 - (t % 1.5) / 1.5))
    ev_fx.site_icon(stage, target, stage.color("paper"), ev["icon"] * 0.9)


def missile(stage, a, b, shot, t):
    ev = stage.ev
    u = ramp(t, shot["launch"], shot["launch"] + shot["flight"])
    stop = shot.get("stop", 1.0)
    u = min(u, stop)
    end = shot["launch"] + shot["flight"] * stop
    alive = 1 - smooth(ramp(t, end, end + 1.1))
    if u > 0 and alive > 0:
        ev_fx.flight(stage, a, b, ev["peak"], u, stage.color("warn"), ev["width"], trail_fade=alive, head=u < stop)
    if stop >= 1.0:
        ev_fx.blast(stage, b, t - end, ev["blast_radius"])
        ev_fx.rising_smoke(stage, b, t - end, 4, ev["blast_radius"] * 0.5, ev["blast_radius"] * 2.6)


def interceptor(stage, defence, a, b, shot, t):
    ev = stage.ev
    hit = ev["missiles"][shot["target"]]
    when = hit["launch"] + hit["flight"] * hit["stop"]
    spot = ev_util.arc_point(a, b, ev["peak"], hit["stop"], stage.ground)
    u = ramp(t, shot["launch"], when)
    if u > 0:
        pts = np.array([ev_util.lerp_point((*defence, stage.ground(*defence)), tuple(spot), u * i / 24) for i in range(25)])
        pts[:, 2] += ev["peak"] * 0.25 * 4 * (np.arange(25) / 24 * u) * (1 - np.arange(25) / 24 * u)
        ev_fx.trail_tube(stage, pts, ev["width"] * 0.8, stage.color("side_b"), 12, 1 - smooth(ramp(t, when, when + 0.8)))
    ev_fx.sky_burst(stage, spot, t - when, ev["blast_radius"] * 0.8)


def ruins(stage, c, t):
    ev, cv = stage.ev, stage.canvas
    k = smooth(ramp(t, ev["ruin_start"], ev["ruin_end"]))
    if k <= 0:
        return
    r = ev["ruin_radius"] * k
    cover = np.clip((r - np.hypot(cv.X - c[0], cv.Y - c[1])) / cv.px + 0.5, 0, 1).astype(np.float32)
    cv.flat(cover, stage.color("ruin"), 0.62)
    cv.hatch(cover, stage.color("ink"), 0.75, 2.6, 0.9, 45.0)
    cv.hatch(cover, stage.color("ink"), 0.55, 2.6, 0.9, -45.0)
    cv.ring(c, r, 0.7, stage.color("ink"), 0.9)
