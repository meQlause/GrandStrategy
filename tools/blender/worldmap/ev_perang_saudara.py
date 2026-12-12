import math

import numpy as np

import ev_fx
import ev_util
from ev_front import Territory
from ev_util import ramp, smooth


def setup(stage):
    stage.territory = Territory(stage, stage.ev["territory"])


def draw(stage, t):
    ev = stage.ev
    ev_fx.veil(stage, ev["veil"])
    stage.territory.paint(t)
    draw_broken_links(stage, t)
    draw_arrows(stage, t)
    draw_clashes(stage, t)


def draw_broken_links(stage, t):
    ev, cv = stage.ev, stage.canvas
    for link in ev["broken_links"]:
        pts = [stage.point(p) for p in link["path"]]
        cut_u = smooth(ramp(t, link["cut"], link["cut"] + 0.5))
        cv.inked(pts, link["width"], stage.color("trade"), stage.color("ink"), 0.85 * (1 - cut_u), outline=0.6)
        if cut_u > 0.02:
            cv.line(pts, link["width"], stage.color("warn"), 0.9 * cut_u, dash=(5.0, 4.0))
            mid = ev_util.along(pts, ev_util.path_length(pts) * 0.5)
            ev_fx.cross(stage, mid, link["cross"], stage.color("warn"), link["width"] * 0.9, cut_u)


def draw_arrows(stage, t):
    for a in stage.ev["arrows"]:
        pts = ev_util.bulge(stage.point(a["from"]), stage.point(a["to"]), a["bend"])
        k = smooth(ramp(t, a["start"], a["end"]))
        if "retreat" in a:
            k *= 1.0 - smooth(ramp(t, *a["retreat"]))
        if k > 0.02:
            stage.canvas.arrow(pts, smooth(ramp(t, a["start"], a["end"])), a["width"], stage.color(a["color"]), stage.color("ink"), 0.95 * k)


def draw_clashes(stage, t):
    ev, cv = stage.ev, stage.canvas
    for cl in ev["clashes"]:
        c = stage.point(cl["at"])
        k = smooth(ramp(t, cl["start"], cl["start"] + 0.7))
        if k <= 0.02:
            ev_fx.site_icon(stage, c, stage.color(cl["color"]), ev["icon"] * 0.85)
            continue
        r = cl["radius"] * k
        sl = cv.box_window(c, r * 1.4 + cv.px * 2)
        d = np.hypot(cv.X[sl] - c[0], cv.Y[sl] - c[1])
        cov = np.clip((r - d) / cv.px + 0.5, 0, 1).astype(np.float32) * stage.land[sl]
        cv.over(cov, stage.color("warn"), 0.25 * k, sl)
        cv.ring(c, r, 2.6, stage.color("warn"), 0.94 * k)
        pulse_u = ((t - cl["start"]) % 1.2) / 1.2
        cv.ring(c, r * (0.4 + 0.95 * pulse_u), 1.8, stage.color("paper"), 0.9 * (1 - pulse_u) * k)
        ev_fx.site_icon(stage, c, stage.color(cl["color"]), ev["icon"])
        ev_fx.puffs(stage, c, t - cl["start"], ev["puff_period"], ev["puff_life"], ev["puff_size"])
        ev_fx.rising_smoke(stage, c, t - cl["start"], 3, ev["smoke_size"], ev["smoke_height"], life=2.4)
        for idx, (side, ang) in enumerate((("side_a", 0.35), ("side_b", 0.35 + math.pi))):
            off = cl["radius"] * 0.52
            p = (c[0] + math.cos(ang) * off, c[1] + math.sin(ang) * off)
            ev_fx.token(stage, p, stage.color(side), size=ev["token_size"] * k, height=ev["token_height"] * k, yaw=ang + math.pi, alpha=k)
        for burst_t in cl.get("bursts", []):
            ev_fx.blast(stage, c, t - burst_t, cl["radius"] * 0.72, 0.85)
